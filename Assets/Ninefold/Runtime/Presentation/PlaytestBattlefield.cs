using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Ninefold.Core.Combat;
using Ninefold.Core.Content;
using Ninefold.Core.Flow;
using Ninefold.Core.Views;
using Ninefold.Core.Missions;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace Ninefold.Presentation
{
    /// <summary>Disposable fixture renderer. It never owns simulation state or changes health.</summary>
    internal sealed class PlaytestBattlefield : IDisposable
    {
        // Tactical silhouettes share a consistent visual height regardless of lore-scale.
        // Collision and pathfinding still use the authoritative Core body dimensions.
        private const float StandardTokenHeight = 1.45f;
        private sealed class Token
        {
            public GameObject Body, TargetRing, CarryIcon, ContactShadow;
            public VisualElement Bar, Fill;
            public Label Caption;
            public Vector3 Position;
            public Vector3 Scale;
            public float Height;
            public FrontiersBattleModelMotion ModelMotion;
            public PlayableBondBattleArt.Instance BondVisual;
            public bool Organic;
            // Exact authored Ashbound archetype, never inferred from a spawn
            // ID or a resemblance to another unit's geometry.
            public int AshboundKind = -1;
            // Noncanonical first-contact review pivots (not Unity Animator
            // bones). Cached to avoid per-frame hierarchy lookups and GC.
            public Transform OrganicCore, OrganicHead;
            public Transform OrganicArmLeft, OrganicArmRight;
            public Transform OrganicLegLeft, OrganicLegRight;
            public Transform OrganicElbowLeft, OrganicElbowRight;
            public Transform OrganicKneeLeft, OrganicKneeRight;
            public FirstEncounterBattleArt.WildlifeRig WildlifeRig;
        }
        private sealed class FloatingFeedback
        {
            public Label Label;
            public Vector3 Position;
            public float Born;
            public bool Moves;
        }
        private readonly GameObject world;
        private readonly Camera camera;
        private readonly Dictionary<string, Token> tokens = new Dictionary<string, Token>();
        private readonly Dictionary<string, string> wildlifeActors = new Dictionary<string, string>(StringComparer.Ordinal);
        private readonly Dictionary<string, int> ashboundActors = new Dictionary<string, int>(StringComparer.Ordinal);
        private readonly List<Mesh> organicMeshes = new List<Mesh>();
        private readonly List<Texture2D> organicTextures = new List<Texture2D>();
        private readonly List<Material> materials = new List<Material>();
        private readonly Dictionary<string, Label> objectiveLabels = new Dictionary<string, Label>();
        private readonly Dictionary<string, Vector3> objectivePositions = new Dictionary<string, Vector3>();
        private readonly Dictionary<string, GameObject> objectiveVisuals = new Dictionary<string, GameObject>();
        private readonly List<FloatingFeedback> feedback = new List<FloatingFeedback>();
        private readonly Material friendly, enemy, active, floor, grid, gold, cover, trim, markings, sillrunner, seamstalker;
        private readonly Material avarinSkin, avarinMantle, avarinFabric, avarinGear, avarinWake, avarinShadow;
        private readonly Material foragerSkin, foragerFabric, runnerAccent, stalkerAccent;
        private readonly LineRenderer path, range;
        // Dedicated pooled ability ribbons. The normal movement preview
        // remains an independent tactical guide and never becomes VFX.
        private readonly LineRenderer abilityArc, abilityEcho;
        private readonly Material abilityDamageInk, abilityRecoveryInk, abilityStatusInk;
        private GameObject terrain;
        private readonly BattlefieldScenery scenery;
        private WorldFiveSceneryKit.AmbientField ambientField;
        private readonly FrontiersBattleVisualCatalog approvedModels;
        private readonly PlayableBondBattleArt playableBonds;
        private string drawnSceneStudy = "none";
        public string SceneryStatus => terrain == null ? "not built (open a battle)" :
            "terrain art 03 | " + drawnSceneStudy + " | batched terrain meshes: " + scenery.MeshCount +
            " | visible: " + world.activeInHierarchy;
        private string drawnAttempt;
        private bool worldFiveStage;
        private readonly Material strikerContact, wreckerContact;
        private bool playableBondScope;
        private string rescueSubjectId;
        private readonly GameObject destination, selection, inspection, impact, statusPulse;
        // Separate pooled cues keep the active squad unit, inspected target,
        // and currently actionable mission objective visually distinct.
        private readonly GameObject activeEcho, inspectedEcho, objectiveBeacon;
        private readonly Dictionary<string, bool> objectiveBeaconAvailable =
            new Dictionary<string, bool>(StringComparer.Ordinal);
        private string highlightedObjectiveId;
        private readonly GameObject impactBurst;
        private readonly GameObject abilityRing;
        private readonly GameObject windupRing, shockwaveRing;
        private readonly Transform[] impactShards = new Transform[8];
        private readonly Renderer[] impactShardRenderers = new Renderer[8];
        private readonly Renderer impactRenderer;
        private readonly Mesh markerRingMesh;
        private readonly Texture2D contactShadowTexture;
        private readonly Material contactShadowMaterial;
        private readonly bool translucentContactShadows;
        private readonly Light battlefieldKey, impactLight;
        private Vector2 cameraImpulse;
        private bool isActionPlayback;
        private VisualElement surface;
        private Bounds framing;
        private readonly List<Rect> barRects = new List<Rect>();

        public PlaytestBattlefield(Transform parent, Camera camera, Material template,
            FrontiersBattleVisualCatalog approvedModels = null)
        {
            this.camera = camera;
            this.approvedModels = approvedModels;
            playableBonds=new PlayableBondBattleArt(template);
            world = new GameObject("Abstract battlefield — not canon"); world.transform.SetParent(parent, false);
            Material Make(Color color)
            {
                var m = new Material(template) { color = color }; materials.Add(m); return m;
            }
            friendly = Make(new Color(.14f, .72f, .8f)); enemy = Make(new Color(.94f, .34f, .27f));
            sillrunner = Make(new Color(.43f,.62f,.50f)); seamstalker = Make(new Color(.49f,.35f,.58f));
            Material AshboundMaterial(AshboundWearablePlan.SurfaceRole role)
            {
                var tint=AshboundSurfacePlan.Tint(role);
                return Make(new Color(tint.X,tint.Y,tint.Z));
            }
            avarinSkin = AshboundMaterial(AshboundWearablePlan.SurfaceRole.Skin);
            avarinMantle = AshboundMaterial(AshboundWearablePlan.SurfaceRole.Mantle);
            avarinFabric = AshboundMaterial(AshboundWearablePlan.SurfaceRole.Fabric);
            avarinGear = AshboundMaterial(AshboundWearablePlan.SurfaceRole.Gear);
            avarinWake = AshboundMaterial(AshboundWearablePlan.SurfaceRole.Wake);
            avarinShadow = AshboundMaterial(AshboundWearablePlan.SurfaceRole.Dark);
            foragerSkin=Make(avarinSkin.color);foragerFabric=Make(avarinFabric.color);
            runnerAccent=Make(new Color(.51f,.58f,.52f));
            stalkerAccent=Make(new Color(.43f,.39f,.46f));
            foreach(var m in new[]{sillrunner,seamstalker,avarinSkin,avarinMantle,
                avarinFabric,avarinGear,avarinWake,avarinShadow})
                if(m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness",.24f);
            var hideTexture=WorldFiveBattleOrganics.CreateAshboundAlbedo(AshboundSurfacePlan.Grain.Hide);
            var runnerHide=WorldFiveBattleOrganics.CreateSurfaceTexture(113);
            var stalkerHide=WorldFiveBattleOrganics.CreateSurfaceTexture(197);
            var mantleTexture=WorldFiveBattleOrganics.CreateAshboundAlbedo(AshboundSurfacePlan.Grain.Mantle);
            var equipmentTexture=WorldFiveBattleOrganics.CreateAshboundAlbedo(AshboundSurfacePlan.Grain.Salvage);
            var clothTexture=WorldFiveBattleOrganics.CreateAshboundAlbedo(AshboundSurfacePlan.Grain.Cloth);
            // Keep the previous shared dark surface on wildlife eyes/feet.
            // New Ashbound cloth and metal grain never allocate per actor.
            var sharedDarkTexture=WorldFiveBattleOrganics.CreateSurfaceTexture(73);
            organicTextures.Add(sharedDarkTexture);
            avarinShadow.mainTexture=sharedDarkTexture;
            organicTextures.Add(clothTexture);
            organicTextures.Add(hideTexture);organicTextures.Add(runnerHide);
            organicTextures.Add(stalkerHide);organicTextures.Add(mantleTexture);
            organicTextures.Add(equipmentTexture);
            sillrunner.mainTexture=runnerHide;
            seamstalker.mainTexture=stalkerHide;
            avarinSkin.mainTexture=hideTexture;
            avarinMantle.mainTexture=mantleTexture;
            foragerSkin.mainTexture=hideTexture;
            foragerFabric.mainTexture=clothTexture;
            avarinFabric.mainTexture=clothTexture;
            runnerAccent.mainTexture=runnerHide;
            stalkerAccent.mainTexture=stalkerHide;
            // Real differentiated surface normal response for the three new
            // connected battle assets, using the same source body palettes.
            var runnerNormal=FirstEncounterBattleArt.OrganicNormal(false);
            var stalkerNormal=FirstEncounterBattleArt.OrganicNormal(true);
            organicTextures.Add(runnerNormal);organicTextures.Add(stalkerNormal);
            void SurfaceNormal(Material material,Texture2D tex,float smooth,float scale)
            {
                if(material.HasProperty("_Smoothness"))material.SetFloat("_Smoothness",smooth);
                if(!material.HasProperty("_BumpMap"))return;
                material.SetTexture("_BumpMap",tex);
                if(material.HasProperty("_BumpScale"))material.SetFloat("_BumpScale",scale);
                material.EnableKeyword("_NORMALMAP");
            }
            SurfaceNormal(sillrunner,runnerNormal,.20f,.35f);
            SurfaceNormal(seamstalker,stalkerNormal,.28f,.42f);
            SurfaceNormal(runnerAccent,runnerNormal,.16f,.43f);
            SurfaceNormal(stalkerAccent,stalkerNormal,.25f,.50f);
            SurfaceNormal(foragerSkin,runnerNormal,.24f,.33f);
            SurfaceNormal(foragerFabric,stalkerNormal,.13f,.42f);
            SurfaceNormal(avarinSkin,runnerNormal,.24f,.33f);
            SurfaceNormal(avarinMantle,runnerNormal,.22f,.24f);
            SurfaceNormal(avarinFabric,stalkerNormal,.13f,.42f);
            SurfaceNormal(avarinGear,stalkerNormal,.30f,.26f);
            SurfaceNormal(avarinWake,runnerNormal,.33f,.19f);
            // Existing provisional Ashbound surfaces previously reused the
            // wildlife normal maps. Keep the same shared materials, but give
            // Avarin anatomy, its mantle and salvaged equipment distinct,
            // subtle lighting detail. Four tiny per-battle textures are
            // pooled and destroyed with all other organic resources.
            var avarinDetail=WorldFiveBattleOrganics.CreateAshboundDetailNormal(0);
            var mantleDetail=WorldFiveBattleOrganics.CreateAshboundDetailNormal(1);
            var salvageDetail=WorldFiveBattleOrganics.CreateAshboundDetailNormal(2);
            var clothDetail=WorldFiveBattleOrganics.CreateAshboundDetailNormal(3);
            organicTextures.Add(clothDetail);
            organicTextures.Add(avarinDetail);
            organicTextures.Add(mantleDetail);
            organicTextures.Add(salvageDetail);
            SurfaceNormal(avarinSkin,avarinDetail,.24f,.32f);
            SurfaceNormal(foragerSkin,avarinDetail,.24f,.32f);
            SurfaceNormal(avarinMantle,mantleDetail,.22f,.27f);
            SurfaceNormal(avarinShadow,mantleDetail,.16f,.18f);
            SurfaceNormal(avarinFabric,clothDetail,.13f,.23f);
            SurfaceNormal(foragerFabric,clothDetail,.13f,.23f);
            SurfaceNormal(avarinGear,salvageDetail,.30f,.28f);
            SurfaceNormal(avarinWake,salvageDetail,.33f,.22f);
            var clothResponse=FirstEncounterBattleArt.SurfaceResponse(false);
            var salvageResponse=FirstEncounterBattleArt.SurfaceResponse(true);
            organicTextures.Add(clothResponse);organicTextures.Add(salvageResponse);
            void Response(Material mat,Texture2D map)
            {
                if(!mat.HasProperty("_MetallicGlossMap"))return;
                mat.SetTexture("_MetallicGlossMap",map);
                if(mat.HasProperty("_Metallic"))mat.SetFloat("_Metallic",1f);
                if(mat.HasProperty("_Smoothness"))mat.SetFloat("_Smoothness",1f);
                mat.EnableKeyword("_METALLICSPECGLOSSMAP");
            }
            Response(avarinFabric,clothResponse);Response(foragerFabric,clothResponse);
            Response(avarinGear,salvageResponse);Response(avarinWake,salvageResponse);
            foreach(var m in new[]{avarinGear,avarinWake})
                m.mainTexture=equipmentTexture;
            // A single shader-response hierarchy across all six Ashbound
            // and both wildlife species; no per-enemy material allocation.
            foreach(var m in new[]{sillrunner,seamstalker,runnerAccent,stalkerAccent})
                WorldFiveMaterialFinish210.Organic(m,false,false,false,true);
            foreach(var m in new[]{avarinSkin,foragerSkin})
                WorldFiveMaterialFinish210.Organic(m,false,false,false,false);
            WorldFiveMaterialFinish210.Organic(avarinMantle,false,false,true,false);
            foreach(var m in new[]{avarinFabric,foragerFabric})
                WorldFiveMaterialFinish210.Organic(m,false,true,false,false);
            WorldFiveMaterialFinish210.Organic(avarinGear,true,false,false,false);
            WorldFiveMaterialFinish210.Organic(avarinWake,true,false,false,false);
            WorldFiveMaterialFinish210.Organic(avarinShadow,false,false,true,false);
            // Two battle-owned finishes on existing contact pieces. Same
            // palette, textures and rig; neither material is made per unit.
            Material ContactFinish(Material original,string name,float smoothness,float normal)
            {
                var material=new Material(original){name=name};
                materials.Add(material);
                if(material.HasProperty("_Smoothness"))material.SetFloat("_Smoothness",smoothness);
                if(material.HasProperty("_BumpScale"))material.SetFloat("_BumpScale",normal);
                return material;
            }
            strikerContact=ContactFinish(avarinWake,"Striker contact edge",.48f,.23f);
            wreckerContact=ContactFinish(avarinGear,"Wrecker contact face",.22f,.40f);
            active = Make(new Color(.94f, .85f, .52f)); floor = Make(new Color(.075f, .12f, .17f));
            grid = Make(new Color(.16f, .23f, .29f)); gold = Make(new Color(.9f, .65f, .25f));
            cover = Make(new Color(.26f, .35f, .42f)); trim = Make(new Color(.42f, .52f, .57f));
            markings = Make(new Color(.28f, .24f, .28f));
            trim.color = new Color(.64f,.60f,.58f);
            grid.color = new Color(.23f,.21f,.27f);
            scenery = new BattlefieldScenery(template, floor, cover);
            markerRingMesh = BuildMarkerRingMesh();
            contactShadowTexture = BuildContactShadowTexture();
            var shadowShader = Shader.Find("Sprites/Default");
            if (shadowShader == null) shadowShader = Shader.Find("Unlit/Transparent");
            // A stripped shader must never leave opaque black quads on the map.
            translucentContactShadows = shadowShader != null;
            contactShadowMaterial = shadowShader != null
                ? new Material(shadowShader) : new Material(template);
            contactShadowMaterial.name = "Mobile grounded unit contact shadows";
            contactShadowMaterial.color = Color.white;
            contactShadowMaterial.mainTexture = contactShadowTexture;
            materials.Add(contactShadowMaterial);
            var keyObject = new GameObject("Battlefield art key · presentation only");
            keyObject.transform.SetParent(world.transform,false);
            battlefieldKey = keyObject.AddComponent<Light>();
            battlefieldKey.type = LightType.Directional;
            battlefieldKey.shadows = LightShadows.None;
            // A single shared, mobile-safe directional light: keep unit
            // silhouettes distinguishable on dark World Five battle tiles.
            // No realtime shadow maps or extra light-per-actor costs.
            battlefieldKey.color = new Color(.91f,.94f,1f);
            battlefieldKey.intensity = 1.08f;
            battlefieldKey.transform.localRotation = Quaternion.Euler(43f,-34f,0f);
            var hitLightObject = new GameObject("Pooled ability impact light");
            hitLightObject.transform.SetParent(world.transform,false);
            impactLight = hitLightObject.AddComponent<Light>();
            impactLight.type = LightType.Point;
            impactLight.shadows = LightShadows.None;
            impactLight.range = 3.8f;
            impactLight.intensity = 0f;
            impactLight.enabled = false;
            destination = MarkerRing("Destination preview · open center",gold,.70f);
            selection = MarkerRing("Active unit halo · open center",active,.95f);
            var white = Make(new Color(.9f,.96f,1f));
            inspection = MarkerRing("Inspected unit halo · open center",white,1.15f);
            activeEcho = MarkerRing("Active unit · second quiet rim",active,1.14f);
            inspectedEcho = MarkerRing("Inspected unit · quiet rim",white,1.32f);
            objectiveBeacon = MarkerRing("Active mission objective · rising marker",gold,.70f);
            activeEcho.SetActive(false); inspectedEcho.SetActive(false);
            objectiveBeacon.SetActive(false);
            impact = Primitive("Action impact",PrimitiveType.Sphere,Vector3.zero,Vector3.one*.2f,gold);
            impactRenderer = impact.GetComponent<Renderer>();
            impact.SetActive(false);
            // Pooled, reusable radial strike shards: zero per-frame allocations,
            // no colliders, no scene-object creation when an ability fires.
            impactBurst = new GameObject("Battle impact · eight radial mineral shards");
            impactBurst.transform.SetParent(world.transform,false);
            for(int i=0;i<impactShards.Length;i++)
            {
                var shard=Primitive("Arcana / impact shard "+i,PrimitiveType.Cube,
                    Vector3.zero,new Vector3(.06f,.06f,.22f),gold);
                shard.transform.SetParent(impactBurst.transform,false);
                impactShards[i]=shard.transform;
                impactShardRenderers[i]=shard.GetComponent<Renderer>();
            }
            impactBurst.SetActive(false);
            // A legible ground-plane recovery pulse distinguishes healing from
            // damaging impacts without adding another light or particle system.
            abilityRing = MarkerRing("Committed ability recovery ring",friendly,1f);
            abilityRing.SetActive(false);
            // Pooled, ground-anchored readability cues for a real committed
            // ability; previewing a target never creates these effects.
            windupRing = MarkerRing("Committed source windup",gold,.72f);
            shockwaveRing = MarkerRing("Committed impact shockwave",gold,.85f);
            windupRing.SetActive(false); shockwaveRing.SetActive(false);
            statusPulse = Primitive("Status effect pulse", PrimitiveType.Cylinder, Vector3.zero,
                new Vector3(.5f,.015f,.5f), Make(new Color(.69f,.43f,.95f)));
            statusPulse.SetActive(false);
            var lineObject = new GameObject("Movement preview"); lineObject.transform.SetParent(world.transform, false);
            path = lineObject.AddComponent<LineRenderer>(); path.sharedMaterial = gold;
            path.startWidth = path.endWidth = .045f; path.useWorldSpace = true;
            path.positionCount = 0;
            var rangeObject = new GameObject("Selected ability range"); rangeObject.transform.SetParent(world.transform,false);
            range = rangeObject.AddComponent<LineRenderer>(); range.sharedMaterial = friendly;
            range.startWidth = range.endWidth = .06f; range.useWorldSpace = true; range.positionCount = 0;
            // Source-to-target energy is an art-only ribbon drawn during a
            // committed ability event. It cannot intercept hits or movement.
            var arcObject=new GameObject("Committed ability / curved energy ribbon");
            arcObject.transform.SetParent(world.transform,false);
            abilityArc=arcObject.AddComponent<LineRenderer>();
            abilityArc.useWorldSpace=true;
            abilityArc.positionCount=0;
            abilityArc.startWidth=.08f; abilityArc.endWidth=.024f;
            abilityArc.numCapVertices=3;
            var echoObject=new GameObject("Committed ability / trailing energy echo");
            echoObject.transform.SetParent(world.transform,false);
            abilityEcho=echoObject.AddComponent<LineRenderer>();
            abilityEcho.useWorldSpace=true;
            abilityEcho.positionCount=0;
            abilityEcho.startWidth=.032f; abilityEcho.endWidth=.008f;
            abilityEcho.numCapVertices=2;
            var fxShader=Shader.Find("Universal Render Pipeline/Unlit");
            if(fxShader==null)fxShader=template.shader;
            abilityDamageInk=new Material(fxShader) { color=new Color(.98f,.72f,.35f) };
            abilityRecoveryInk=new Material(fxShader) { color=new Color(.33f,.93f,.85f) };
            abilityStatusInk=new Material(fxShader) { color=new Color(.76f,.55f,.96f) };
            materials.Add(abilityDamageInk);materials.Add(abilityRecoveryInk);
            materials.Add(abilityStatusInk);
            abilityArc.sharedMaterial=abilityDamageInk;
            abilityEcho.sharedMaterial=abilityDamageInk;
            // Unlit tactical lines stay readable independently of the scene's lighting.
            var unlit = Shader.Find("Universal Render Pipeline/Unlit");
            if (unlit != null)
            {
                var routeInk = new Material(unlit) { color = new Color(1f, .79f, .34f) }; materials.Add(routeInk);
                var rangeInk = new Material(unlit) { color = new Color(.33f, .94f, .91f) }; materials.Add(rangeInk);
                path.sharedMaterial = routeInk; range.sharedMaterial = rangeInk;
            }
            camera.orthographic = true; camera.nearClipPlane = .1f; camera.farClipPlane = 100;
            camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = new Color(.12f, .10f, .17f);
            Hide();
        }

        private GameObject Primitive(string name, PrimitiveType type, Vector3 position, Vector3 scale, Material material)
        {
            var g = GameObject.CreatePrimitive(type); g.name = name; g.transform.SetParent(world.transform, false);
            g.transform.position = position; g.transform.localScale = scale;
            g.GetComponent<Renderer>().sharedMaterial = material;
            // Picking is projected into panel coordinates; no physics world is needed for fixture controls.
            Object.Destroy(g.GetComponent<Collider>()); return g;
        }

        // One shared open-center mesh replaces opaque cylinders for tactical
        // selection, destination, inspection and target indications.
        private static Mesh BuildMarkerRingMesh()
        {
            const int count=48;
            var vertices=new Vector3[count*2];
            var normals=new Vector3[count*2];
            var uv=new Vector2[count*2];
            var triangles=new int[count*6];
            for(int i=0;i<count;i++)
            {
                float angle=i*Mathf.PI*2f/count;
                var direction=new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle));
                vertices[i*2]=direction*.5f;
                vertices[i*2+1]=direction*.425f;
                normals[i*2]=normals[i*2+1]=Vector3.up;
                uv[i*2]=uv[i*2+1]=new Vector2((direction.x+1f)*.5f,(direction.z+1f)*.5f);
                int outside=i*2, inside=outside+1;
                int next=((i+1)%count)*2;
                int t=i*6;
                triangles[t]=outside; triangles[t+1]=next+1; triangles[t+2]=next;
                triangles[t+3]=outside; triangles[t+4]=inside; triangles[t+5]=next+1;
            }
            var mesh=new Mesh {
                name="Ninefold shared open-center tactical ring",
                vertices=vertices,normals=normals,uv=uv,triangles=triangles
            };
            mesh.RecalculateBounds();
            return mesh;
        }

        private GameObject MarkerRing(string name,Material material,float diameter)
        {
            var ring=new GameObject(name);
            ring.transform.SetParent(world.transform,false);
            ring.transform.localScale=new Vector3(diameter,1f,diameter);
            ring.AddComponent<MeshFilter>().sharedMesh=markerRingMesh;
            ring.AddComponent<MeshRenderer>().sharedMaterial=material;
            return ring;
        }

        private static Texture2D BuildContactShadowTexture()
        {
            const int dimension=64;
            var texture=new Texture2D(dimension,dimension,TextureFormat.RGBA32,false)
            {
                name="Mobile soft contact shadow · shared",
                filterMode=FilterMode.Bilinear,
                wrapMode=TextureWrapMode.Clamp
            };
            var pixels=new Color[dimension*dimension];
            for(int y=0;y<dimension;y++) for(int x=0;x<dimension;x++)
            {
                float px=(x+.5f-dimension*.5f)/(dimension*.5f);
                float py=(y+.5f-dimension*.5f)/(dimension*.5f);
                float radius=Mathf.Sqrt(px*px+py*py);
                float falloff=Mathf.Pow(Mathf.Clamp01(1f-radius),2f);
                pixels[y*dimension+x]=new Color(0f,0f,0f,.31f*falloff);
            }
            texture.SetPixels(pixels);
            texture.Apply(false,true);
            return texture;
        }

        private GameObject ContactShadow(string id)
        {
            var shadow=Primitive(id+" · grounded contact shadow",PrimitiveType.Quad,
                Vector3.zero,new Vector3(1.65f,1.65f,1f),contactShadowMaterial);
            // Unity Quad faces +Z; -90 X points it upward toward the camera.
            shadow.transform.rotation=Quaternion.Euler(-90f,0f,0f);
            var renderer=shadow.GetComponent<Renderer>();
            renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows=false;
            return shadow;
        }

        public void Show(InteractionView interaction, BattlePlanningView planning, IReadOnlyList<ObjectiveDefinition> objectives, VisualElement target,
            string environmentKey = null,bool proceduralCover=false)
        {
            var view = interaction.Battle; var intent = interaction.Pending;
            surface = target; world.SetActive(true); camera.enabled = true;
            rescueSubjectId = objectives.FirstOrDefault(o=>o.Kind == ObjectiveKind.RescueAndExtract)?.Subjects.FirstOrDefault();
            if (drawnAttempt != view.AttemptId)
            {
                BuildMap(view.Map,objectives,view.MissionId,environmentKey,view.AttemptId,proceduralCover);
                drawnAttempt = view.AttemptId;
            }
            Reconcile(view);
            foreach (var token in tokens.Values) surface.Add(token.Bar);
            foreach (var item in feedback) surface.Add(item.Label);
            var actor = view.Units.FirstOrDefault(u => u.Id == view.Activation?.UnitId && u.Position.HasValue);
            selection.SetActive(actor != null);
            activeEcho.SetActive(actor != null);
            if (actor != null)
            {
                selection.transform.position = Vector(actor.Position.Value) + Vector3.up * .04f;
                activeEcho.transform.position = Vector(actor.Position.Value) + Vector3.up * .031f;
            }
            var inspected = view.Units.FirstOrDefault(u=>u.Id==interaction.SelectedUnitId && u.Position.HasValue && u.IsEligible);
            inspection.SetActive(inspected != null && inspected.Id != actor?.Id);
            inspectedEcho.SetActive(inspected != null && inspected.Id != actor?.Id);
            if (inspected != null)
            {
                inspection.transform.position = Vector(inspected.Position.Value)+Vector3.up*.025f;
                inspectedEcho.transform.position = Vector(inspected.Position.Value)+Vector3.up*.018f;
            }
            highlightedObjectiveId=null;
            objectiveBeaconAvailable.Clear();
            foreach (var pair in objectiveLabels)
            {
                var state = view.Objectives.First(o=>o.Id==pair.Key);
                var available = planning.Objectives.FirstOrDefault(o=>o.Id==pair.Key);
                var definition = objectives.First(o=>o.Id==pair.Key);
                // Only the current required stage is marked. Pending future
                // points cannot masquerade as usable objectives.
                bool multiStage=view.Objectives.Any(o=>o.IsFollowupStage);
                var activeRequired=view.Objectives.Where((o,i)=>i==0||o.IsFollowupStage)
                    .FirstOrDefault(o=>o.Status==ObjectiveStatus.Active);
                bool showMarker=!multiStage || activeRequired?.Id==pair.Key || (!state.IsFollowupStage && pair.Key!=view.Objectives[0].Id);
                pair.Value.style.display=showMarker?DisplayStyle.Flex:DisplayStyle.None;
                if(objectiveVisuals.TryGetValue(pair.Key,out var stageMarker))stageMarker.SetActive(showMarker);
                if (state.Kind == ObjectiveKind.RescueAndExtract &&
                    definition.Zone != null && definition.Interaction != null)
                {
                    var pickup = Vector(definition.Interaction.Point);
                    var exit = (Vector(definition.Zone.Min) + Vector(definition.Zone.Max)) / 2f;
                    exit.y = pickup.y;
                    bool extractionStage = state.Rescued && state.Status == ObjectiveStatus.Active;
                    objectivePositions[pair.Key] = extractionStage ? exit : pickup;
                    if (objectiveVisuals.TryGetValue(pair.Key,out var marker))
                        marker.transform.position = extractionStage ? exit - pickup : Vector3.zero;
                }
                if (state.Kind == ObjectiveKind.Protect && definition.Subjects.Count > 0)
                {
                    var guarded = view.Units.FirstOrDefault(u => u.Id == definition.Subjects[0] &&
                        u.IsEligible && u.Position.HasValue);
                    if (guarded?.Position != null)
                        objectivePositions[pair.Key] = Vector(guarded.Position.Value) + Vector3.up*.65f;
                }
                pair.Value.text = state.Kind == ObjectiveKind.RescueAndExtract && state.Rescued &&
                    state.Status == ObjectiveStatus.Active ? "EXIT" :
                    state.Kind == ObjectiveKind.Secure && state.Status == ObjectiveStatus.Active
                        ? "HOLD " + state.Progress + "/" + state.Required :
                    state.Kind == ObjectiveKind.Protect && state.Status == ObjectiveStatus.Active
                        ? "GUARD " + state.Progress + "/" + state.Required :
                    state.Status == ObjectiveStatus.Active ? "◎" :
                    state.Status == ObjectiveStatus.Completed ? "✓" : "×";
                bool canInteract=available?.CanInteract==true;
                pair.Value.EnableInClassList("objective-ready",canInteract);
                objectiveBeaconAvailable[pair.Key]=canInteract && showMarker &&
                    state.Status==ObjectiveStatus.Active;
                if(highlightedObjectiveId==null && objectiveBeaconAvailable[pair.Key])
                    highlightedObjectiveId=pair.Key;
                surface.Add(pair.Value);
            }
            objectiveBeacon.SetActive(highlightedObjectiveId!=null);
            if(highlightedObjectiveId!=null &&
                objectivePositions.TryGetValue(highlightedObjectiveId,out var beaconPoint))
                objectiveBeacon.transform.position=new Vector3(beaconPoint.x,.075f,beaconPoint.z);
            path.positionCount = 0; destination.SetActive(false);
            if (intent?.Kind == IntentKind.Movement && actor != null)
            {
                var points = new[] { actor.Position.Value }.Concat(intent.Movement.Path).Select(p => Vector(p) + Vector3.up * .08f).ToArray();
                path.positionCount = points.Length; path.SetPositions(points);
                destination.SetActive(true); destination.transform.position = points.Last();
            }
            if (intent?.Kind == IntentKind.Ability && actor != null && tokens.TryGetValue(intent.Target.TargetId,out var aim))
            {
                path.positionCount=2;
                path.SetPositions(new[] { Vector(actor.Position.Value)+Vector3.up,aim.Position });
            }
            // The whole authored arena stays framed; movement never expands or pans the camera.
            var bounds = view.Map.Bounds;
            framing = new Bounds((Vector(bounds.Min)+Vector(bounds.Max))/2,
                new Vector3((float)(bounds.Max.X-bounds.Min.X),2,(float)(bounds.Max.Z-bounds.Min.Z)));
            framing.center = new Vector3(framing.center.x,1,framing.center.z);
            range.positionCount = 0;
            if (actor != null && view.Phase == BattleSessionPhase.PlayerInput)
            {
                Vector3 origin;
                float radius;
                if (interaction.SelectedAbility.HasValue)
                {
                    var ability = actor.Abilities.FirstOrDefault(a => a.Slot == interaction.SelectedAbility.Value);
                    origin = Vector(actor.Position.Value) + Vector(actor.Body.AttackOffset);
                    radius = ability == null ? 0f : (float)ability.Range;
                }
                else
                {
                    // Geometric radius of remaining movement, clipped to the
                    // real arena. Walls and slow ground can further constrain a
                    // path: the authoritative core still validates every tap.
                    origin = Vector(actor.Position.Value) + Vector3.up * .04f;
                    radius = (float)(view.Activation?.MovementRemaining ?? 0m);
                }
                var points = ClippedRange(origin,radius,bounds);
                range.positionCount = points.Length;
                if (points.Length > 0) range.SetPositions(points);
            }
            foreach (var pair in tokens)
            {
                bool pending = intent?.Kind == IntentKind.Ability && intent.Target.TargetId==pair.Key;
                pair.Value.TargetRing.SetActive(
                    interaction.SelectedUnitId == pair.Key ||
                    interaction.Targets.Any(t => t.TargetId == pair.Key && t.IsValid));
                pair.Value.TargetRing.transform.localScale = pending ? new Vector3(1.35f,.025f,1.35f) : new Vector3(.95f,.025f,.95f);
                pair.Value.Bar.EnableInClassList("preview-health",pending);
                if (pending && intent.Target.Effect.Health != null)
                    pair.Value.Caption.text = intent.Target.Effect.Health.HealthBefore+" → "+intent.Target.Effect.Health.HealthAfter;
            }
            foreach (var item in feedback) item.Label.BringToFront();
        }

        private static Vector3[] ClippedRange(Vector3 origin, float radius, FieldBox bounds)
        {
            if (radius <= 0) return Array.Empty<Vector3>();
            var polygon = new List<Vector3>();
            for (int i=0;i<128;i++)
            {
                float angle=i*Mathf.PI*2/128;
                polygon.Add(new Vector3(origin.x+Mathf.Cos(angle)*radius,.34f,origin.z+Mathf.Sin(angle)*radius));
            }
            // Clip the sampled disk to the arena, rather than projecting circle points onto walls.
            // This is geometric range only. The core determines target legality and line of sight.
            void Clip(Func<Vector3,float> distance)
            {
                if (polygon.Count == 0) return;
                var result = new List<Vector3>(); var previous = polygon[polygon.Count-1]; float pd = distance(previous);
                foreach (var point in polygon)
                {
                    float d = distance(point);
                    if ((d >= 0) != (pd >= 0)) result.Add(Vector3.Lerp(previous,point,pd/(pd-d)));
                    if (d >= 0) result.Add(point);
                    previous=point; pd=d;
                }
                polygon=result;
            }
            Clip(p=>p.x-(float)bounds.Min.X); Clip(p=>(float)bounds.Max.X-p.x);
            Clip(p=>p.z-(float)bounds.Min.Z); Clip(p=>(float)bounds.Max.Z-p.z);
            if (polygon.Count > 0) polygon.Add(polygon[0]);
            return polygon.ToArray();
        }

        private void BuildMap(BattlefieldMap map, IReadOnlyList<ObjectiveDefinition> objectives, string missionId,
            string environmentKey,string attempt,bool proceduralCover)
        {
            // Always render the resolved snapshot, including its actual cover;
            // story scenery is stable across retries, optional arenas vary.
            var scene=BattlefieldArtPlan.Build(map,missionId,environmentKey,attempt,proceduralCover);
            drawnSceneStudy=scene.Mood+" · "+scene.Seed.ToString("X8");
            camera.backgroundColor=new Color(scene.Sky.X,scene.Sky.Y,scene.Sky.Z);
            var fill=new Color(scene.Fill.X,scene.Fill.Y,scene.Fill.Z);
            var stage=WorldFiveBattleReadability.ForMood(scene.Mood);
            worldFiveStage=scene.Mood!=BattlefieldArtPlan.Mood.Neutral;
            // Keep the authored tint, but hold contrast and light direction
            // within a shared range across authored and generated encounters.
            battlefieldKey.color=Color.Lerp(fill,Color.white,stage.NeutralMix);
            battlefieldKey.intensity=stage.Key;
            battlefieldKey.transform.localRotation=Quaternion.Euler(stage.Pitch,stage.Yaw,0f);
            foreach (var label in objectiveLabels.Values) label.RemoveFromHierarchy();
            objectiveLabels.Clear(); objectivePositions.Clear(); objectiveVisuals.Clear();
            // Decorative meshes are owned by the active environment;
            // release them on each encounter change, not only on exit.
            ambientField?.Dispose();
            ambientField=null;
            if (terrain != null) { terrain.SetActive(false); Object.Destroy(terrain); }
            terrain = new GameObject("Authored arena"); terrain.transform.SetParent(world.transform,false);
            GameObject Shape(string name, Vector3 position, Vector3 scale, Material material)
            {
                var item = Primitive(name,PrimitiveType.Cube,position,scale,material);
                item.transform.SetParent(terrain.transform,true); return item;
            }
            // The shared surface includes the flat floor, true cover, actual
            // difficult ground, exact rim and all noninteractive exterior relief.
            // No foundation cube, raised boundary walls or stripe GameObjects.
            scenery.Build(terrain.transform,scene);
            if(BattlefieldArtPlan.IsWorldFive(missionId,environmentKey))
                ambientField=WorldFiveSceneryKit.CreateAmbientField(
                    terrain.transform,scene,Vector(map.Bounds.Min),
                    Vector(map.Bounds.Max),trim,
                    scenery.ExteriorShelfMaterial,scenery.ExteriorHazeMaterial);
            // Secure and extraction are AREAS, not point interactions.
            // Previously the renderer only emitted Interaction markers, leaving
            // Mission 004's real Secure zone entirely invisible.
            GameObject OutlineZone(FieldBox zone, string title)
            {
                var group=new GameObject(title+" · zone group");
                group.transform.SetParent(terrain.transform,false);
                var lo=Vector(zone.Min); var hi=Vector(zone.Max);
                float w=hi.x-lo.x,d=hi.z-lo.z;
                if(w<=.1f || d<=.1f) return group;
                float x=(lo.x+hi.x)*.5f,z=(lo.z+hi.z)*.5f;
                GameObject ZoneShape(string label,Vector3 position,Vector3 scale,Material material)
                {
                    var shape=Shape(label,position,scale,material);
                    shape.transform.SetParent(group.transform,true);return shape;
                }
                var foundation=ZoneShape(title+" · field pad",new Vector3(x,.018f,z),
                    new Vector3(w,.028f,d),markings);
                foundation.name=title+" · interior (visual only)";
                ZoneShape(title+" · south boundary",new Vector3(x,.056f,lo.z),
                    new Vector3(w,.075f,.11f),gold);
                ZoneShape(title+" · north boundary",new Vector3(x,.056f,hi.z),
                    new Vector3(w,.075f,.11f),gold);
                ZoneShape(title+" · west boundary",new Vector3(lo.x,.056f,z),
                    new Vector3(.11f,.075f,d),gold);
                ZoneShape(title+" · east boundary",new Vector3(hi.x,.056f,z),
                    new Vector3(.11f,.075f,d),gold);
                foreach(float sx in new[]{lo.x,hi.x})
                    foreach(float sz in new[]{lo.z,hi.z})
                        ZoneShape(title+" · visible corner beacon",
                            new Vector3(sx,.29f,sz),new Vector3(.16f,.50f,.16f),active);
                return group;
            }
            foreach(var o in objectives.Where(o=>o.Zone!=null))
            {
                // Extraction is also a physical destination, not a target
                // that appears only after rescuing the traveler.
                if(o.Kind==ObjectiveKind.Secure || o.Kind==ObjectiveKind.RescueAndExtract)
                {
                    var zoneVisual=OutlineZone(o.Zone,o.Kind==ObjectiveKind.Secure
                        ? "CAPTURE AND HOLD "+o.Id : "EXTRACTION "+o.Id);
                    if(o.Kind==ObjectiveKind.Secure)objectiveVisuals[o.Id]=zoneVisual;
                }
                if(o.Kind==ObjectiveKind.Secure)
                {
                    var lo=Vector(o.Zone.Min);var hi=Vector(o.Zone.Max);
                    var at=new Vector3((lo.x+hi.x)*.5f,.30f,(lo.z+hi.z)*.5f);
                    var label=new Label { pickingMode=PickingMode.Ignore };
                    label.AddToClassList("objective-marker");
                    objectiveLabels.Add(o.Id,label);
                    objectivePositions.Add(o.Id,at);
                }
            }
            foreach(var o in objectives.Where(o=>o.Kind==ObjectiveKind.Protect &&
                o.Subjects.Count>0))
            {
                var label=new Label { pickingMode=PickingMode.Ignore };
                label.AddToClassList("objective-marker");
                objectiveLabels.Add(o.Id,label);
                // Updated from the actual living target position every frame.
                objectivePositions.Add(o.Id,Vector3.zero);
            }
            foreach (var o in objectives.Where(o=>o.Interaction!=null))
            {
                var p = Vector(o.Interaction.Point);
                var group = new GameObject("Objective stage marker · "+o.Id);
                group.transform.SetParent(terrain.transform,false);
                Shape("Objective "+o.Id,p+Vector3.up*.04f,new Vector3(1.05f,.04f,1.05f),gold)
                    .transform.SetParent(group.transform,true);
                Shape("Objective inset",p+Vector3.up*.07f,new Vector3(.78f,.025f,.78f),floor)
                    .transform.SetParent(group.transform,true);
                Shape("Objective cross X",p+Vector3.up*.09f,new Vector3(.58f,.025f,.1f),active)
                    .transform.SetParent(group.transform,true);
                Shape("Objective cross Z",p+Vector3.up*.09f,new Vector3(.1f,.025f,.58f),active)
                    .transform.SetParent(group.transform,true);
                // Existing navigation cue moves with the objective stage.
                // It is decorative and has no collider or tap handler.
                Shape("Objective guide post",p+new Vector3(.65f,.48f,0),
                    new Vector3(.10f,.84f,.10f),gold)
                    .transform.SetParent(group.transform,true);
                Shape("Objective guide tip",p+new Vector3(.65f,.93f,0),
                    new Vector3(.29f,.08f,.29f),active)
                    .transform.SetParent(group.transform,true);
                var label = new Label { pickingMode = PickingMode.Ignore };
                label.AddToClassList("objective-marker");
                objectiveLabels.Add(o.Id,label); objectivePositions.Add(o.Id,p);
                objectiveVisuals.Add(o.Id,group);
            }
        }

        // Only the active mission catalog may assign a wildlife visual. Shared
        // spawn IDs from older studies never imply a particular creature type.
        public void ConfigureWildlifeActors(IEnumerable<ActorSpawn> actors,string missionId=null)
        {
            bool nextBondScope=PlayableBondRig.TrySelect(missionId,
                WorldFivePlayableAbilityStudy.StandardIds[0],true,out _);
            var roster=actors.ToArray();
            var wildlife=roster.Where(actor =>
                actor.UnitId == WorldFiveTutorialWildlifeV1.SillrunnerId ||
                actor.UnitId == WorldFiveTutorialWildlifeV1.SeamstalkerId)
                .ToDictionary(actor=>actor.Id,actor=>actor.UnitId,StringComparer.Ordinal);
            var ashbound=roster.Where(actor =>
                Array.IndexOf(WorldFiveActOnePrototype.EnemyTemplateIds,actor.UnitId)>=0)
                .ToDictionary(actor=>actor.Id,actor=>
                    Array.IndexOf(WorldFiveActOnePrototype.EnemyTemplateIds,actor.UnitId),
                    StringComparer.Ordinal);
            if(nextBondScope==playableBondScope &&
                wildlife.Count==wildlifeActors.Count &&
                wildlife.All(pair=>wildlifeActors.TryGetValue(pair.Key,out var old) &&
                    old==pair.Value) &&
                ashbound.Count==ashboundActors.Count &&
                ashbound.All(pair=>ashboundActors.TryGetValue(pair.Key,out int old) &&
                    old==pair.Value)) return;

            // Model authoring is presentation only. Changing a mission must
            // never leak a creature/enemy skin across reused fixture actor IDs.
            foreach(var token in tokens.Values)
            {
                Object.Destroy(token.Body);
                Object.Destroy(token.TargetRing);
                Object.Destroy(token.ContactShadow);
                token.Bar.RemoveFromHierarchy();
            }
            tokens.Clear();
            playableBondScope=nextBondScope;
            foreach(var mesh in organicMeshes) Object.Destroy(mesh);
            organicMeshes.Clear();
            wildlifeActors.Clear(); ashboundActors.Clear();
            foreach(var pair in wildlife) wildlifeActors.Add(pair.Key,pair.Value);
            foreach(var pair in ashbound) ashboundActors.Add(pair.Key,pair.Value);
        }

        // The two native wildlife use continuous lofted anatomy with small
        // natural reliefs and no abstract Unity primitive assembly. The
        // existing movement-event pose contract is preserved.
        private FirstEncounterBattleArt.WildlifeRig AddWildlifeForm(GameObject root,bool stalker)
        {
            return WorldFiveBattleOrganics.Wildlife(root,stalker,
                stalker ? seamstalker : sillrunner,
                stalker ? stalkerAccent : runnerAccent,avarinShadow,organicMeshes);
        }

        private void AddAshboundForm(GameObject root,int type)
        {
            WorldFiveBattleOrganics.Ashbound(root,type,
                type==0?foragerSkin:avarinSkin,avarinMantle,
                type==0?foragerFabric:avarinFabric,avarinGear,avarinWake,avarinShadow,organicMeshes,
                strikerContact,wreckerContact);
        }

        private void PoseAshbound(Token token,float phase,bool moving,bool attacking,
            float strike)
        {
            // All six anonymous Ashbound Avarin share anatomy but have
            // distinctive cadence, balance and purposeful equipment gestures.
            // Moves remain visual-only and never affect Core hit certainty.
            bool castigator=token.AshboundKind==2;
            bool wrecker=token.AshboundKind==3;
            bool seer=token.AshboundKind==4;
            bool witness=token.AshboundKind==5;
            float cadence=wrecker?13f:castigator?16f:19f;
            if(seer) cadence=17f;
            if(witness) cadence=12f;
            float weight=wrecker ? .69f : castigator ? .87f :
                seer ? .79f : witness ? .62f : 1f;
            float gait=moving?Mathf.Sin(phase*cadence)*weight:0f;
            // Anticipation is visible on the real connected Ashbound meshes
            // before the committed impact frame; recoil resolves to rest.
            // All unit roots/field positions remain Core-owned.
            var layers=WorldFiveMotionLayers214.Sample(phase,attacking);
            float brace=layers.Anticipation*.65f;
            float lunge=layers.FollowThrough;
            float recovery=layers.Recovery;
            var performance=WorldFiveCombatPerformance229.Ashbound(
                token.AshboundKind,phase,attacking,false);
            // Equipment-specific action accents are secondary to the
            // existing layered motion and never shift the .55 hit event.
            float instrumentWindup=performance.Brace*.22f;
            float instrumentRelease=performance.Strike*.25f;
            float instrumentRecover=performance.Recovery*.18f;
            var signature=WorldFiveBattleReadability.ForRole(token.AshboundKind);
            float signatureSettle=attacking?WorldFiveBattleReadability.Settle(signature,phase):0f;
            float contactSettle=signatureSettle*(wrecker?4.4f:2.1f);
            if(token.OrganicCore!=null)
            {
                var core=token.OrganicCore;
                float idle=moving||attacking?0f:Mathf.Sin(Time.unscaledTime*1.65f);
                core.localRotation=Quaternion.Euler(
                    (wrecker?-4.4f:castigator?-6.3f:
                        seer?-5.0f:witness?-3.7f:-8f)*lunge+
                        2.8f*brace+1.7f*gait+
                        recovery*(wrecker?1.7f:2.2f)+
                        instrumentWindup*2f-instrumentRelease*2.2f,
                    (moving?3.0f*gait:idle*.8f),1.5f*gait);
                if(token.OrganicHead!=null)
                    token.OrganicHead.localRotation=Quaternion.Euler(
                        (seer?11f:witness?4f:castigator?8f:5f)*lunge+
                        (seer?-4f:witness?2f:-3f)*brace-2.4f*gait,
                        (seer?-6f:witness?3f:castigator?-4f:-2f)*gait,
                        idle*(seer?2.4f:witness?1.2f:1.7f)+
                        1.7f*lunge-recovery*(seer?1.6f:1.2f)+
                        instrumentRecover*(seer?3.0f:1.4f));
                if(token.OrganicArmLeft!=null)
                    token.OrganicArmLeft.localRotation=Quaternion.Euler(
                        -gait*14f+lunge*(wrecker?6f:seer?17f:witness?20f:11f)+
                        brace*(witness?9f:seer?7f:5f)+
                        instrumentWindup*(witness?8f:3f),
                        witness ? -5f*lunge : 0f,2.4f*gait);
                if(token.OrganicArmRight!=null)
                    token.OrganicArmRight.localRotation=Quaternion.Euler(
                        gait*14f-lunge*(wrecker?20f:castigator?29f:
                            seer?24f:witness?11f:37f)-
                        brace*(wrecker?10f:castigator?17f:seer?11f:8f)-
                        instrumentRelease*(castigator?10f:wrecker?5f:7f)+contactSettle,
                        (castigator?-9f:seer?-7f:-3.5f)*lunge,-2.5f*gait);
                if(token.OrganicLegLeft!=null)
                    token.OrganicLegLeft.localRotation=Quaternion.Euler(gait*21f,0,0);
                if(token.OrganicLegRight!=null)
                    token.OrganicLegRight.localRotation=Quaternion.Euler(-gait*21f,0,0);
                // The step is bounded and returns to the exact rest center
                // when not moving; it cannot change the Core legal position.
                if(token.OrganicLegLeft!=null)
                    token.OrganicLegLeft.localPosition=new Vector3(-.15f,
                        -.32f+(moving?Mathf.Max(0,gait)*.038f:0),-.02f);
                if(token.OrganicLegRight!=null)
                    token.OrganicLegRight.localPosition=new Vector3(.15f,
                        -.32f+(moving?Mathf.Max(0,-gait)*.038f:0),-.02f);
                float distalAction=lunge+brace*.45f+instrumentRelease*.35f;
                // The delayed recoil does not produce a second hit; it
                // simply returns the attached right/left anatomy to rest.
                PoseAshboundDistal(token,gait,distalAction,0f,0f);
                return;
            }
            foreach(Transform part in token.Body.transform)
            {
                if(part.name=="Avarin leg Left")
                    part.localRotation=Quaternion.Euler(gait*19f,0,0);
                else if(part.name=="Avarin leg Right")
                    part.localRotation=Quaternion.Euler(-gait*19f,0,0);
                else if(part.name=="Avarin arm Left")
                    part.localRotation=Quaternion.Euler(-gait*12f+lunge*9f,0,0);
                else if(part.name=="Avarin arm Right")
                    part.localRotation=Quaternion.Euler(gait*12f-lunge*34f,0,0);
                else if(part.name=="Avarin torso")
                    part.localRotation=Quaternion.Euler(lunge*-7f,
                        moving?gait*3f:0f,0f);
                else if(part.name.StartsWith("Living crescent ",StringComparison.Ordinal))
                    part.localRotation=Quaternion.Euler(lunge*4f,0,
                        (part.name.EndsWith("Left",StringComparison.Ordinal)?-1f:1f)
                        *lunge*7f);
            }
        }

        private static void PoseAshboundDistal(Token token,float gait,float attack,
            float hit,float defeat)
        {
            if(token.OrganicElbowLeft==null)return;
            var p=AshboundRosterMotion.Sample(token.AshboundKind,gait,attack,hit,defeat);
            token.OrganicElbowLeft.localRotation=Quaternion.Euler(p.LeftElbow,0,p.LeftTwist);
            token.OrganicElbowRight.localRotation=Quaternion.Euler(p.RightElbow,0,p.RightTwist);
            token.OrganicKneeLeft.localRotation=Quaternion.Euler(p.LeftKnee,0,0);
            token.OrganicKneeRight.localRotation=Quaternion.Euler(p.RightKnee,0,0);
        }

        // Procedural motion on the child pieces only. The authoritative root,
        // placement, footprint, targeting and combat outcome never change.
        private void PoseWildlife(Token token, string species, float phase,
            bool moving, bool attacking, float strike)
        {
            if (species != WorldFiveTutorialWildlifeV1.SillrunnerId &&
                species != WorldFiveTutorialWildlifeV1.SeamstalkerId) return;
            bool stalker = species == WorldFiveTutorialWildlifeV1.SeamstalkerId;
            // Approved external prefabs use their own motion controller.
            // Only our generated weighted native mesh receives these joints.
            token.WildlifeRig?.Pose(phase,moving,attacking,strike);
        }

        private static Bounds MeasureLocalVisualBounds(Transform origin,Renderer[] renderers)
        {
            bool started=false;
            Bounds result=default;
            foreach(var renderer in renderers)
            {
                var r=renderer.bounds;
                for(int i=0;i<8;i++)
                {
                    var corner=new Vector3(
                        (i&1)==0?r.min.x:r.max.x,
                        (i&2)==0?r.min.y:r.max.y,
                        (i&4)==0?r.min.z:r.max.z);
                    var point=origin.InverseTransformPoint(corner);
                    if(!started) { result=new Bounds(point,Vector3.zero); started=true; }
                    else result.Encapsulate(point);
                }
            }
            return result;
        }

        // Battlefield visual handoff: game state and target picking continue to
        // use the actual Core UnitId and the normal token anchor. Only its
        // rendered body is replaced; no prefab component owns gameplay rules.
        private bool TryCreateApprovedVisual(string unitId,out GameObject body)
        {
            body=null;
            if(approvedModels==null ||
                !approvedModels.TryGetApproved(unitId,out var selected))
                return false;
            // An approved battle prefab is art only. Reject live gameplay
            // scripts before Instantiate so OnEnable cannot execute on the
            // battlefield. Animators and renderers remain supported.
            if(!FrontiersBattleVisualCatalog.TryAuditPrefab(selected.Prefab,out var auditIssue))
            {
                Debug.LogWarning("Battle model "+unitId+" rejected: "+auditIssue);
                return false;
            }

            var root=new GameObject(unitId+" · approved combat model");
            root.transform.SetParent(world.transform,false);
            var fitting=new GameObject("Tactical model normalization");
            fitting.transform.SetParent(root.transform,false);
            GameObject instance=null;
            try
            {
                instance=Object.Instantiate(selected.Prefab,fitting.transform,false);
                // Model prefabs may retain authoring components from art review.
                // Disable any physical interaction/embedded scene lighting:
                // the renderer remains cosmetic and never controls battle.
                foreach(var collider in instance.GetComponentsInChildren<Collider>(true))
                    collider.enabled=false;
                foreach(var rigidbody in instance.GetComponentsInChildren<Rigidbody>(true))
                {
                    rigidbody.isKinematic=true;
                    rigidbody.detectCollisions=false;
                }
                foreach(var embeddedCamera in instance.GetComponentsInChildren<Camera>(true))
                    embeddedCamera.enabled=false;
                foreach(var embeddedLight in instance.GetComponentsInChildren<Light>(true))
                    embeddedLight.enabled=false;
                foreach(var animator in instance.GetComponentsInChildren<Animator>(true))
                    animator.applyRootMotion=false;

                var renderers=instance.GetComponentsInChildren<Renderer>(true)
                    .Where(renderer=>renderer.enabled && renderer.gameObject.activeInHierarchy)
                    .ToArray();
                if(renderers.Length==0)
                    throw new InvalidOperationException("Prefab has no active visible renderer.");
                // Renderer bounds are world-space, but fitting takes place in
                // the token's local space. Convert every AABB corner first so
                // review-prefab roots and non-identity scene transforms work.
                var bounds=MeasureLocalVisualBounds(fitting.transform,renderers);
                if(bounds.size.y<=.001f ||
                    Mathf.Max(bounds.size.x,bounds.size.z)<=.001f ||
                    float.IsNaN(bounds.size.y) || float.IsInfinity(bounds.size.y))
                    throw new InvalidOperationException("Prefab has invalid visual bounds.");

                // Preserve the proportions and authored material stack. Both
                // the visual height and footprint are capped independently;
                // exceptional units can get explicit limits in the catalog.
                float maxHeight=Mathf.Clamp(selected.MaximumHeight,.6f,2.5f);
                float maxWidth=Mathf.Clamp(selected.MaximumWidth,.5f,3.5f);
                float factor=Mathf.Min(maxHeight/bounds.size.y,
                    maxWidth/Mathf.Max(bounds.size.x,bounds.size.z));
                if(float.IsNaN(factor) || float.IsInfinity(factor) || factor<=.00001f)
                    throw new InvalidOperationException("Model bounds cannot be fitted.");
                fitting.transform.localScale=Vector3.one*factor;
                fitting.transform.localPosition=new Vector3(
                    -bounds.center.x*factor,
                    -StandardTokenHeight*.5f - bounds.min.y*factor,
                    -bounds.center.z*factor);
                body=root;
                return true;
            }
            catch(Exception error)
            {
                Debug.LogWarning("Battle prefab unavailable for "+unitId+
                    "; keeping abstract token. "+error.Message);
                root.SetActive(false);
                Object.Destroy(root);
                return false;
            }
        }

        private void Reconcile(BattleView view)
        {
            var living = new HashSet<string>(view.HealthOverlays.Select(h => h.UnitId), StringComparer.Ordinal);
            foreach (string id in tokens.Keys.Where(id => !living.Contains(id)).ToArray())
            { Object.Destroy(tokens[id].Body); Object.Destroy(tokens[id].TargetRing);
                Object.Destroy(tokens[id].ContactShadow);
                tokens[id].Bar.RemoveFromHierarchy(); tokens.Remove(id); }
            foreach (var h in view.HealthOverlays)
            {
                if (!tokens.TryGetValue(h.UnitId, out var t))
                {
                    t = new Token(); tokens.Add(h.UnitId, t);
                    wildlifeActors.TryGetValue(h.UnitId, out var creature);
                    bool isSillrunner = creature == WorldFiveTutorialWildlifeV1.SillrunnerId;
                    bool isSeamstalker = creature == WorldFiveTutorialWildlifeV1.SeamstalkerId;
                    bool isAshbound = ashboundActors.TryGetValue(h.UnitId,out int ashboundType);
                    bool hasApprovedPrefab = TryCreateApprovedVisual(h.UnitId,out var modelBody);
                    if(hasApprovedPrefab)
                    {
                        t.Body=modelBody;
                        t.ModelMotion=new FrontiersBattleModelMotion(modelBody);
                    }
                    else if(PlayableBondRig.TrySelect(view.MissionId,h.UnitId,h.IsPlayerSquad,
                        out var bond) && playableBonds.TryBuild(bond,world.transform,StandardTokenHeight,
                            out var playableBody,out var playableRig))
                    {
                        t.Body=playableBody;t.BondVisual=playableRig;
                    }
                    else if(isSillrunner||isSeamstalker||
                        isAshbound)
                    {
                        // Only exact authored species/template IDs receive
                        // this explicitly unapproved runtime geometry candidate.
                        // Never override a real approved battle-model prefab.
                        t.Body=new GameObject(h.UnitId+" · provisional organic mesh");
                        t.Body.transform.SetParent(world.transform,false);
                        t.Organic=true;
                        if(isSillrunner||isSeamstalker)
                            t.WildlifeRig=AddWildlifeForm(t.Body,isSeamstalker);
                        else
                        {
                            AddAshboundForm(t.Body,ashboundType);
                            t.AshboundKind=ashboundType;
                            if(ashboundType>=0 && ashboundType<=5)
                            {
                                t.OrganicCore=t.Body.transform.Find("Ashbound motion core");
                                if(t.OrganicCore==null)
                                    throw new InvalidOperationException("Detailed Ashbound Avarin pivot is missing.");
                                t.OrganicHead=t.OrganicCore.Find("Ashbound motion head");
                                t.OrganicArmLeft=t.OrganicCore.Find("Ashbound motion arm Left");
                                t.OrganicArmRight=t.OrganicCore.Find("Ashbound motion arm Right");
                                t.OrganicLegLeft=t.Body.transform.Find("Ashbound motion leg Left");
                                t.OrganicLegRight=t.Body.transform.Find("Ashbound motion leg Right");
                                if(ashboundType!=0)
                                {
                                    t.OrganicElbowLeft=t.OrganicArmLeft.Find("Ashbound elbow Left");
                                    t.OrganicElbowRight=t.OrganicArmRight.Find("Ashbound elbow Right");
                                    t.OrganicKneeLeft=t.OrganicLegLeft.Find("Ashbound knee Left");
                                    t.OrganicKneeRight=t.OrganicLegRight.Find("Ashbound knee Right");
                                    if(t.OrganicElbowLeft==null||t.OrganicElbowRight==null||
                                        t.OrganicKneeLeft==null||t.OrganicKneeRight==null)
                                        throw new InvalidOperationException("Ashbound distal joints lost.");
                                }
                                if(t.OrganicHead==null || t.OrganicArmLeft==null ||
                                    t.OrganicArmRight==null || t.OrganicLegLeft==null ||
                                    t.OrganicLegRight==null)
                                    throw new InvalidOperationException("Detailed Ashbound model lost its articulated anatomy.");
                            }
                        }
                    }
                    else
                    {
                        // Abstract tutorial / generic enemies remain clearly
                        // marked fixture stand-ins, not counterfeit lore.
                        t.Body=Primitive(h.UnitId,
                            h.IsEnemyControlled ? PrimitiveType.Cube : PrimitiveType.Capsule,
                            Vector3.zero,
                            h.IsEnemyControlled
                                ? new Vector3(.5f,StandardTokenHeight,.5f)
                                : new Vector3(.5f,StandardTokenHeight/2,.5f),
                            h.IsEnemyControlled?enemy:friendly);
                        var footing=Primitive("Unit footing",
                            h.IsEnemyControlled?PrimitiveType.Cube:PrimitiveType.Cylinder,
                            Vector3.down*(StandardTokenHeight/2-.09f),
                            new Vector3(.65f,.07f,.65f),grid);
                        footing.transform.SetParent(t.Body.transform,true);
                        var collar=Primitive("Unit ID collar",PrimitiveType.Cube,
                            new Vector3(0,StandardTokenHeight*.22f,-.02f),
                            new Vector3(.54f,.12f,.54f),active);
                        collar.transform.SetParent(t.Body.transform,true);
                    }
                    t.Scale=t.Body.transform.localScale;
                    t.TargetRing = MarkerRing("Valid target halo · open center",gold,.95f);
                    t.TargetRing.SetActive(false);
                    t.ContactShadow = ContactShadow(h.UnitId);
                    // Floating per-unit health bars obscure the field on
                    // portrait phones. All HP lives in the lower HUD when
                    // the player inspects a unit. Keep this non-rendered
                    // legacy container only to avoid touching battle logic.
                    t.Bar = new VisualElement { pickingMode = PickingMode.Ignore };
                    t.Bar.style.display = DisplayStyle.None;
                    t.Bar.EnableInClassList("enemy-health",h.IsEnemyControlled);
                    t.Caption = new Label { pickingMode = PickingMode.Ignore }; t.Bar.Add(t.Caption);
                    var track = new VisualElement { pickingMode = PickingMode.Ignore }; track.AddToClassList("health-track"); t.Bar.Add(track);
                    t.Fill = new VisualElement { pickingMode = PickingMode.Ignore }; t.Fill.AddToClassList("health-fill");
                    t.Fill.style.backgroundColor = h.IsEnemyControlled ? new Color(.96f, .43f, .32f) : new Color(.25f, .87f, .83f); track.Add(t.Fill);
                }
                // Restore neutral poses after animation and on reduced-motion frames.
                t.BondVisual?.Reset();
                if (wildlifeActors.TryGetValue(h.UnitId,out var species))
                    PoseWildlife(t,species,0f,false,false,0f);
                if(ashboundActors.ContainsKey(h.UnitId) && t.Organic)
                    PoseAshbound(t,0f,false,false,0f);
                bool carried = view.Objectives.Any(o=>o.Kind == ObjectiveKind.RescueAndExtract && o.Rescued &&
                    o.Status == ObjectiveStatus.Active);
                bool pickedUp = carried && h.UnitId == rescueSubjectId;
                // The carried traveler no longer appears to be an independently
                // selectable/stranded NPC at the old pickup site.
                t.Body.SetActive(!pickedUp);
                t.ContactShadow.SetActive(!pickedUp && translucentContactShadows);
                if (carried && h.UnitId == view.RescueCarrierId && t.CarryIcon == null)
                {
                    t.CarryIcon = Primitive("Rescued traveler carried", PrimitiveType.Sphere,
                        Vector3.zero,new Vector3(.56f,.56f,.56f),gold);
                    t.CarryIcon.transform.SetParent(t.Body.transform,false);
                    t.CarryIcon.transform.localPosition = new Vector3(.67f,-.18f,0);
                }
                if ((!carried || h.UnitId != view.RescueCarrierId) && t.CarryIcon != null)
                {
                    Object.Destroy(t.CarryIcon);
                    t.CarryIcon = null;
                }
                t.Height = StandardTokenHeight;
                t.Bar.EnableInClassList("active-health",h.UnitId == view.Activation?.UnitId);
                t.Position = Vector(h.Position) + Vector3.up * t.Height / 2;
                t.TargetRing.transform.position = Vector(h.Position)+Vector3.up*.055f;
                t.ContactShadow.transform.position = Vector(h.Position)+Vector3.up*.019f;
                t.Body.transform.position = t.Position; t.Body.transform.localRotation = Quaternion.identity; t.Body.transform.localScale=t.Scale;
                t.Caption.text = h.CurrentHealth + "/" + h.MaximumHealth;
                t.Fill.style.width = Length.Percent((float)h.Fraction * 100);
            }
        }

        public void Layout(VisualElement target, VisualElement root)
        {
            if (target.worldBound.width <= 1 || target.worldBound.height <= 1 || root.resolvedStyle.width <= 1) return;
            float sx = Screen.width / root.resolvedStyle.width, sy = Screen.height / root.resolvedStyle.height;
            var rect = target.worldBound;
            camera.pixelRect = new Rect(rect.x * sx, Screen.height - rect.yMax * sy, rect.width * sx, rect.height * sy);
            camera.transform.rotation = Quaternion.Euler(58, 0, 0);
            camera.transform.position = framing.center - camera.transform.forward * 30;
            // Tiny bounded art-only recoil, automatically zero outside hits.
            camera.transform.position += camera.transform.right * cameraImpulse.x +
                camera.transform.up * cameraImpulse.y;
            // Bounding box in camera space keeps bodies and objective markers in view.
            float needed = 4;
            for (int i = 0; i < 8; i++)
            {
                var p = framing.center + Vector3.Scale(framing.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                var local = camera.transform.InverseTransformPoint(p);
                needed = Mathf.Max(needed, Mathf.Abs(local.y) + 1.5f, (Mathf.Abs(local.x) + 1) / camera.aspect);
            }
            camera.orthographicSize = needed;
            // Subtle active-unit heartbeat improves instant initiative scanning
            // without adding overhead text or changing hit-testing.
            if(selection.activeSelf)
            {
                float pulse=1f+Mathf.Sin(Time.unscaledTime*2.5f)*.035f;
                selection.transform.localScale=new Vector3(.95f*pulse,1f,.95f*pulse);
            }
            if(destination.activeSelf)
            {
                float pulse=1f+Mathf.Sin(Time.unscaledTime*3.4f)*.045f;
                destination.transform.localScale=new Vector3(.70f*pulse,1f,.70f*pulse);
            }
            // Independent low-amplitude rhythms emphasize selection and the
            // exact interactable objective without overpowering unit silhouettes.
            if(activeEcho.activeSelf)
            {
                float pulse=1f+.045f*Mathf.Sin(Time.unscaledTime*1.9f);
                activeEcho.transform.localScale=new Vector3(1.14f*pulse,1f,1.14f*pulse);
                activeEcho.transform.Rotate(0f,5f*Time.unscaledDeltaTime,0f,Space.World);
            }
            if(inspectedEcho.activeSelf)
            {
                float pulse=1f+.035f*Mathf.Sin(Time.unscaledTime*1.5f+1.2f);
                inspectedEcho.transform.localScale=new Vector3(1.32f*pulse,1f,1.32f*pulse);
            }
            if(objectiveBeacon.activeSelf)
            {
                float pulse=1f+.12f*Mathf.Sin(Time.unscaledTime*2.1f);
                objectiveBeacon.transform.localScale=new Vector3(.72f*pulse,1f,.72f*pulse);
            }
            // Camera/arena bounds remain fixed. Ambient material studies are
            // drawn beyond unit centers and never create gameplay geometry.
            if(!isActionPlayback)
                ambientField?.Update(Time.unscaledTime);
            // Small visible breath and living-mantle reaction exist even when
            // the player is thinking. Apply exclusively to cosmetic children,
            // never the authoritative root/collider/target position.
            foreach(var pair in tokens)
            {
                if(pair.Value.ModelMotion!=null)
                {
                    if(!isActionPlayback && pair.Value.Body.activeSelf)
                        pair.Value.ModelMotion.Tick(Time.unscaledTime);
                    continue;
                }
                if(pair.Value.BondVisual!=null)
                {
                    if(!isActionPlayback && pair.Value.Body.activeSelf)
                    {
                        float idlePhase=Time.unscaledTime*.43f+(pair.Key.GetHashCode()&7)*.071f;
                        pair.Value.BondVisual.Pose(idlePhase,0f,0f,0f,0f,
                            Mathf.Sin(idlePhase*2f*Mathf.PI));
                    }
                    continue;
                }
                if(!pair.Value.Organic || !pair.Value.Body.activeSelf) continue;
                float phase=Time.unscaledTime*(1.35f+
                    (pair.Key.GetHashCode()&3)*.095f);
                float breath=1f+Mathf.Sin(phase)*.018f;
                if(pair.Value.WildlifeRig!=null)
                {
                    if(!isActionPlayback)
                        pair.Value.WildlifeRig.Pose(phase,false,false,0f,true);
                }
                else if(pair.Value.OrganicCore!=null)
                {
                    // One cached spine transform drives restrained quiet breath
                    // across all attached surfaces. The crescent stays a living
                    // environmental sensory mantle, not a combat power.
                    pair.Value.OrganicCore.localScale=new Vector3(
                        1f+.009f*Mathf.Sin(phase),breath,1f);
                    if(pair.Value.OrganicHead!=null)
                    {
                        if(!isActionPlayback)
                        {
                            // Asymmetrical breathing and searching on actual
                            // attached anatomy, never on combat's root actor.
                            var quiet=AshboundRosterMotion.Rest(
                                pair.Value.AshboundKind,phase);
                            pair.Value.OrganicCore.localRotation=Quaternion.Euler(
                                quiet.TorsoPitch,.8f*Mathf.Sin(phase*.59f),0);
                            float uneasy=pair.Value.AshboundKind==4
                                ? .9f*Mathf.Sin(phase*3.8f)*Mathf.Sin(phase*.31f)
                                : 0f;
                            float surveying=pair.Value.AshboundKind==5 ? 3f : 2f;
                            pair.Value.OrganicHead.localRotation=Quaternion.Euler(
                                1.5f*Mathf.Sin(phase*.86f)+uneasy,
                                surveying*Mathf.Sin(phase*.58f)+quiet.HeadYaw,
                                1.2f*Mathf.Sin(phase*.69f)+uneasy*.6f);
                            if(pair.Value.OrganicArmLeft!=null)
                                pair.Value.OrganicArmLeft.localRotation=Quaternion.Euler(
                                    1.3f*Mathf.Sin(phase*.74f)+quiet.LeftArmPitch,0,0);
                            if(pair.Value.OrganicArmRight!=null)
                                pair.Value.OrganicArmRight.localRotation=Quaternion.Euler(
                                    -1.1f*Mathf.Sin(phase*.79f)+quiet.RightArmPitch,0,0);
                        }
                        foreach(Transform child in pair.Value.OrganicHead)
                        {
                            if(child.name.StartsWith("Living crescent ",StringComparison.Ordinal))
                                child.localScale=new Vector3(1f,
                                    1f+.023f*Mathf.Sin(phase+.8f),1f);
                        }
                    }
                }
                else
                {
                    foreach(Transform part in pair.Value.Body.transform)
                    {
                        if(part.name=="Dorsal shell")
                            part.localScale=new Vector3(1f,breath,1f);
                        else if(part.name=="Avarin torso")
                            part.localScale=new Vector3(1f+.009f*Mathf.Sin(phase),breath,1f);
                        else if(part.name.StartsWith("Living crescent ",StringComparison.Ordinal))
                            part.localScale=new Vector3(1f,
                                1f+.025f*Mathf.Sin(phase+.8f),1f);
                    }
                }
            }
            scenery.Animate(Time.unscaledTime);
            barRects.Clear();
            foreach (var pair in objectiveLabels)
            {
                var point = Project(objectivePositions[pair.Key],root)-rect.position;
                // These labels are 180px wide, not 32px. Center them above
                // the actual marker rather than appearing off-map at the edge.
                float left=Mathf.Clamp(point.x-90,0,Mathf.Max(0,rect.width-180));
                float top=Mathf.Clamp(point.y+12,0,Mathf.Max(0,rect.height-32));
                pair.Value.style.left=left;
                pair.Value.style.top=top;
                barRects.Add(new Rect(left,top,Mathf.Min(180,rect.width),32));
            }
            foreach (var item in feedback.ToArray())
            {
                float age=Time.unscaledTime-item.Born;
                if (age>1.5f) { item.Label.RemoveFromHierarchy(); feedback.Remove(item); continue; }
                item.Label.style.opacity=Mathf.Clamp01((1.5f-age)/.4f);
                var point=Project(item.Position+(item.Moves ? Vector3.up*age*.35f : Vector3.zero),root)-rect.position;
                item.Label.style.left=Mathf.Clamp(point.x-65,0,Mathf.Max(0,rect.width-130));
                item.Label.style.top=Mathf.Clamp(point.y-24,0,Mathf.Max(0,rect.height-30));
            }
            // Deliberately no health-label layout. The world view displays
            // units, selection rings and brief combat-number feedback only;
            // vital statistics are housed in the compact lower combat HUD.
        }

        public Vector2 Project(Vector3 position, VisualElement root)
        {
            var p = camera.WorldToScreenPoint(position);
            return RuntimePanelUtils.ScreenToPanel(root.panel, new Vector2(p.x, Screen.height - p.y));
        }
        public string PickUnit(Vector2 panel, VisualElement root)
        {
            // Bounds include the rendered body and its health badge. Closest projected body wins ties.
            string nearest = null; float best = float.MaxValue;
            foreach (var pair in tokens)
            {
                var t = pair.Value;
                if (!t.Body.activeSelf) continue; var center = Project(t.Body.transform.position, root);
                var head = Project(t.Body.transform.position + Vector3.up * t.Height / 2, root);
                var feet = Project(t.Body.transform.position - Vector3.up * t.Height / 2, root);
                var body = new Rect(center.x - 18, Mathf.Min(head.y, feet.y) - 10, 36, Mathf.Abs(head.y - feet.y) + 20);
                float distance = Vector2.SqrMagnitude(center - panel);
                if (body.Contains(panel) && distance < best) { best = distance; nearest = pair.Key; }
            }
            return nearest;
        }
        public bool PickGround(Vector2 panel, VisualElement root, out FieldPoint point)
        {
            var pixel = new Vector2(panel.x * Screen.width / root.resolvedStyle.width, Screen.height - panel.y * Screen.height / root.resolvedStyle.height);
            var ray = camera.ScreenPointToRay(pixel); point = default;
            if (!new Plane(Vector3.up, Vector3.zero).Raycast(ray, out float distance)) return false;
            var hit = ray.GetPoint(distance);
            // Half-unit destination assistance is a fixture UI choice; core still supports free-position paths.
            point = new FieldPoint((decimal)(Mathf.Round(hit.x * 2) / 2), 0, (decimal)(Mathf.Round(hit.z * 2) / 2)); return true;
        }

        public IEnumerator Play(BattleUpdate update, float duration)
        {
            isActionPlayback=true;
            path.positionCount = 0; range.positionCount = 0; destination.SetActive(false);
            abilityArc.positionCount=0; abilityEcho.positionCount=0;
            inspection.SetActive(false); impact.SetActive(false); statusPulse.SetActive(false);
            activeEcho.SetActive(false);inspectedEcho.SetActive(false);
            objectiveBeacon.SetActive(false);
            impactBurst.SetActive(false); abilityRing.SetActive(false);
            windupRing.SetActive(false); shockwaveRing.SetActive(false);
            impactLight.enabled=false; cameraImpulse=Vector2.zero;
            foreach (var t in tokens.Values) t.TargetRing.SetActive(false);
            // Keep before-state bars visible during playback; reconcile authoritative after-state once finished.
            float elapsed = 0;
            var movement = update.Events.FirstOrDefault(e => e.Kind == BattleEventKind.Movement && e.Movement != null);
            var pulse = update.Events.FirstOrDefault(e => e.Kind == BattleEventKind.AbilityUsed);
            if(duration>0 && movement != null &&
                tokens.TryGetValue(movement.UnitId,out var movingToken))
                movingToken.ModelMotion?.BeginMovement();
            // Cache Core snapshots and route geometry once per committed action.
            // No per-frame LINQ roster lookup or route allocation.
            var visibleBefore = update.Before.Units.Where(u => u.Position.HasValue).ToArray();
            var afterById = update.After.Units.ToDictionary(u => u.Id);
            FieldPoint[] movementRoute = null;
            if (movement != null)
            {
                var start = visibleBefore.FirstOrDefault(u => u.Id == movement.UnitId);
                if (start?.Position.HasValue == true)
                    movementRoute = new[] { start.Position.Value }
                        .Concat(movement.Movement.Path).ToArray();
            }
            // Keep anticipation separate from the authoritative impact cue.
            // Only units that actually became defeated this action animate a
            // defeat; previously every already-defeated actor re-fell.
            bool modelAttackSignalled = false;
            bool modelImpactSignalled = false;
            var impactBefore = !string.IsNullOrEmpty(pulse?.TargetId)
                ? visibleBefore.FirstOrDefault(u => u.Id == pulse.TargetId) : null;
            BattleUnitView impactAfter = null;
            if (!string.IsNullOrEmpty(pulse?.TargetId))
                afterById.TryGetValue(pulse.TargetId,out impactAfter);
            bool newlyDefeated = impactAfter?.Health?.IsDefeated == true &&
                impactBefore?.Health?.IsDefeated != true;
            bool shown = false;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime; float t = Mathf.Clamp01(elapsed / duration);
                if (!shown && t>=.55f) { AddFeedback(update,true); shown=true; }
                // Fire the attack at the start of the wind-up instead of at
                // impact, giving an authored clip time to visibly anticipate.
                // Core has already committed the action; triggers are art only.
                if(!modelAttackSignalled && pulse!=null && t>=.16f)
                {
                    if(tokens.TryGetValue(pulse.UnitId,out var sourceToken))
                        sourceToken.ModelMotion?.AttackTarget();
                    modelAttackSignalled=true;
                }
                if(!modelImpactSignalled && pulse!=null && t>=.55f)
                {
                    if(!string.IsNullOrEmpty(pulse.TargetId) &&
                        tokens.TryGetValue(pulse.TargetId,out var targetToken))
                    {
                        var effect=pulse.AbilityEffect;
                        bool recovered=effect?.Health!=null &&
                            effect.Health.HealthAfter>effect.Health.HealthBefore;
                        bool damaged=effect?.Health!=null &&
                            effect.Health.HealthAfter<effect.Health.HealthBefore;
                        if(newlyDefeated) targetToken.ModelMotion?.Fall();
                        else if(recovered)targetToken.ModelMotion?.ReceiveHeal();
                        else if(damaged || effect?.Status?.Applies==true)
                            targetToken.ModelMotion?.ReceiveHit();
                    }
                    modelImpactSignalled=true;
                }
                float moveTime = pulse == null ? t : Mathf.Clamp01(t/.55f);
                float strike = Mathf.Clamp01((t-.55f)/.45f);
                float impactEnvelope = Mathf.Sin(strike*Mathf.PI);
                // Every presentation response must reflect the committed
                // Core outcome. Healing is a gentle upward recovery, status
                // alone is restrained, while actual damage carries weight.
                // No new effects, damage, statuses or gameplay authority.
                var committedEffect=pulse?.AbilityEffect;
                bool healingImpact=committedEffect?.Health!=null &&
                    committedEffect.Health.HealthAfter>committedEffect.Health.HealthBefore;
                bool damageImpact=committedEffect?.Health!=null &&
                    committedEffect.Health.HealthAfter<committedEffect.Health.HealthBefore;
                bool statusOnlyImpact=committedEffect?.Health==null &&
                    committedEffect?.Status?.Applies==true;
                // Small impact-only recoil. Reduced-motion playback uses a zero
                // duration and skips the loop entirely.
                // A cinematic micro-response reflects the REAL committed
                // result. Healing remains calm, status-only reactions subtle,
                // and damage receives the strongest (still bounded) recoil.
                // Reduced-motion playback skips this loop entirely.
                bool recoveryCue=pulse?.AbilityEffect?.Health!=null &&
                    pulse.AbilityEffect.Health.HealthAfter>
                    pulse.AbilityEffect.Health.HealthBefore;
                bool statusCue=pulse?.AbilityEffect?.Status?.Applies==true;
                float cameraWeight=recoveryCue?0f:
                    statusCue && pulse?.AbilityEffect?.Health==null ? .017f : .042f;
                cameraImpulse = pulse == null ? Vector2.zero :
                    new Vector2(Mathf.Sin(strike*31f),Mathf.Cos(strike*24f)) *
                    (cameraWeight*impactEnvelope);
                foreach (var before in visibleBefore)
                {
                    if (!tokens.TryGetValue(before.Id, out var token)) continue;
                    afterById.TryGetValue(before.Id,out var after);
                    Vector3 position = Vector3.Lerp(Vector(before.Position.Value),Vector(after?.Position ?? before.Position.Value),moveTime);
                    if (movementRoute != null && movement.UnitId == before.Id)
                        position = AlongRoute(movementRoute,moveTime);
                    token.Body.transform.position = position + Vector3.up * token.Height / 2;
                    token.ContactShadow.transform.position = position + Vector3.up*.019f;
                    if (before.Id==update.Before.Activation?.UnitId) selection.transform.position=position+Vector3.up*.04f;
                    if (pulse?.UnitId == before.Id && tokens.TryGetValue(pulse.TargetId,out var strikeTarget))
                    {
                        // Anticipation, strike and recovery: move toward the actual target,
                        // then return. Never leave residual transform offsets after playback.
                        var facing = strikeTarget.Body.transform.position - token.Body.transform.position;
                        facing.y = 0;
                        if (facing.sqrMagnitude > .0001f)
                        {
                            var direction = facing.normalized;
                            float windup = Mathf.Sin(Mathf.Clamp01(t/.55f)*Mathf.PI);
                            float thrust = Mathf.Sin(Mathf.Clamp01((t-.55f)/.45f)*Mathf.PI);
                            token.Body.transform.position += direction * (-.11f*windup+.24f*thrust);
                            token.Body.transform.localRotation = Quaternion.Euler(0,
                                Mathf.Atan2(direction.x,direction.z)*Mathf.Rad2Deg,
                                Mathf.Sin(strike*Mathf.PI)*8f);
                        }
                    }
                    if (pulse?.TargetId == before.Id)
                    {
                        float reaction = Mathf.Sin(strike*Mathf.PI);
                        // Resolve the actual outcome before shaping cosmetic
                        // target feedback; do not make healing look like a hit.
                        float lift=healingImpact?.045f:
                            statusOnlyImpact?.032f:damageImpact?.11f:.045f;
                        float swell=healingImpact?.025f:
                            statusOnlyImpact?.018f:damageImpact?.07f:.02f;
                        token.Body.transform.position += Vector3.up * reaction * lift;
                        token.Body.transform.localScale = token.Scale*(1f+swell*reaction);
                    }
                    if (wildlifeActors.TryGetValue(before.Id,out var wildlifeSpecies))
                    {
                        bool travelling = movement?.UnitId == before.Id;
                        if (travelling)
                        {
                            // Orient the visual animal along its actual traversed path.
                            // Never rotate the authoritative collision body in Core.
                            var heading = AlongRoute(movementRoute,
                                Mathf.Min(1f,moveTime+.025f)) - position;
                            heading.y = 0;
                            if (heading.sqrMagnitude > .0001f)
                                token.Body.transform.localRotation = Quaternion.LookRotation(heading);
                        }
                        PoseWildlife(token,wildlifeSpecies,t,travelling,
                            pulse?.UnitId == before.Id,strike);
                    }
                    if(ashboundActors.ContainsKey(before.Id) && token.Organic)
                    {
                        PoseAshbound(token,t,movement?.UnitId == before.Id,
                            pulse?.UnitId == before.Id,strike);
                        if(pulse?.TargetId == before.Id && token.OrganicCore!=null)
                        {
                            // A real authoritative hit produces a bounded
                            // flinch; no damage or status is inferred by art.
                            float flinch=Mathf.Sin(strike*Mathf.PI);
                            // Healing never drives hostile recoil; status-only
                            // reactions remain a restrained acknowledgment.
                            flinch*=healingImpact?0f:statusOnlyImpact?.28f:1f;
                            PoseAshboundDistal(token,0f,0f,flinch,0f);
                            token.OrganicCore.localRotation *= Quaternion.Euler(
                                13f*flinch,0,3f*flinch);
                            if(token.OrganicHead!=null)
                                token.OrganicHead.localRotation *= Quaternion.Euler(
                                    -10f*flinch,0,-4f*flinch);
                        }
                    }
                    if(token.ModelMotion!=null)
                    {
                        var fx=pulse?.AbilityEffect;
                        bool recovered=fx?.Health!=null &&
                            fx.Health.HealthAfter>fx.Health.HealthBefore;
                        token.ModelMotion.PosePlayback(moveTime,strike,
                            movement?.UnitId==before.Id,
                            pulse?.UnitId==before.Id,
                            pulse?.TargetId==before.Id,
                            recovered,
                            newlyDefeated && pulse?.TargetId==before.Id);
                    }
                    if(token.BondVisual!=null)
                    {
                        bool travelling=movement?.UnitId==before.Id;
                        bool acting=pulse?.UnitId==before.Id;
                        bool isImpactTarget=pulse?.TargetId==before.Id;
                        var effect=pulse?.AbilityEffect;
                        bool healed=effect?.Health!=null && effect.Health.HealthAfter>effect.Health.HealthBefore;
                        bool damaged=effect?.Health!=null && effect.Health.HealthAfter<effect.Health.HealthBefore;
                        // This only animates the existing committed action. A
                        // healing cue can unfold Olyra's existing protective
                        // form; it may not give a shield, damage or new effect.
                        bool protect=acting&&healed || isImpactTarget&&healed;
                        float dead=newlyDefeated && isImpactTarget?strike:0f;
                        float movementEnvelope=travelling?Mathf.Sin(moveTime*Mathf.PI):0f;
                        var performance=WorldFiveCombatPerformance229.Bond(
                            token.BondVisual.Kind,t,acting,
                            isImpactTarget&&(damaged||effect?.Status?.Applies==true));
                        token.BondVisual.Pose(moveTime*2.5f,movementEnvelope,
                            performance.Action,
                            performance.Hit,
                            dead,0f,PlayableBondRig.Shelter(t,protect));
                        if(travelling&&!acting)
                        {
                            var heading=AlongRoute(movementRoute,
                                Mathf.Min(1f,moveTime+.025f))-position;
                            heading.y=0;
                            if(heading.sqrMagnitude>.0001f)token.Body.transform.localRotation=Quaternion.LookRotation(heading);
                        }
                    }
                    // Do not collapse every previously fallen actor each time
                    // any unit acts. Only the new knockout receives this cue.
                    if (newlyDefeated && pulse?.TargetId == before.Id)
                    {
                        PoseAshboundDistal(token,0f,0f,0f,strike);
                        token.Body.transform.localScale=token.Scale*(1-strike*.85f);
                        token.Body.transform.localRotation=Quaternion.Euler(0,0,strike*70);
                    }
                }
                // A short expanding source halo makes windup legible even
                // for prefabs with no authored attack animation controller.
                if(pulse!=null && strike<=.07f &&
                    tokens.TryGetValue(pulse.UnitId,out var caster))
                {
                    float charge=Mathf.Sin(Mathf.Clamp01(t/.55f)*Mathf.PI);
                    windupRing.SetActive(true);
                    windupRing.transform.position=caster.Body.transform.position-
                        Vector3.up*(caster.Height*.5f-.04f);
                    float radius=.60f+.29f*charge;
                    windupRing.transform.localScale=new Vector3(radius,.025f,radius);
                }
                else windupRing.SetActive(false);
                if (pulse != null && strike>0 && tokens.TryGetValue(pulse.UnitId,out var source) && tokens.TryGetValue(pulse.TargetId,out var target))
                {
                    // The committed hit has a real, controlled timeline.
                    // Two five-point ribbons convey movement and depth
                    // without drawing a misleading straight targeting line.
                    path.positionCount=0;
                    Vector3 from=source.Body.transform.position+Vector3.up*.12f;
                    Vector3 to=target.Body.transform.position+Vector3.up*.12f;
                    Vector3 delta=to-from;
                    bool healing=pulse.AbilityEffect?.Health!=null &&
                        pulse.AbilityEffect.Health.HealthAfter>
                            pulse.AbilityEffect.Health.HealthBefore;
                    bool hasStatus=pulse.AbilityEffect?.Status?.Applies==true;
                    var ink=healing?abilityRecoveryInk:
                        hasStatus && pulse.AbilityEffect.Health==null?
                            abilityStatusInk:abilityDamageInk;
                    abilityArc.sharedMaterial=ink; abilityEcho.sharedMaterial=ink;
                    float span=Mathf.Clamp(delta.magnitude*.17f,.18f,.73f);
                    float activeWave=Mathf.Clamp01((strike-.04f)/.84f);
                    int count=6;
                    abilityArc.positionCount=count; abilityEcho.positionCount=count;
                    for(int i=0;i<count;i++)
                    {
                        float f=i/(float)(count-1);
                        float bend=Mathf.Sin(f*Mathf.PI)*span;
                        Vector3 point=Vector3.Lerp(from,to,f)+Vector3.up*bend;
                        float shimmer=Mathf.Sin(f*14f+strike*21f)*.045f*
                            Mathf.Sin(f*Mathf.PI);
                        abilityArc.SetPosition(i,point+Vector3.right*shimmer);
                        abilityEcho.SetPosition(i,point+Vector3.right*(shimmer+.075f)-
                            Vector3.up*(.10f*Mathf.Sin(f*Mathf.PI)));
                    }
                    // Role reads come from confirmed damage, not an attempted
                    // action or a new lore/gameplay effect. Reuse the same pool.
                    var signature=worldFiveStage && damageImpact
                        ? WorldFiveBattleReadability.ForRole(source.AshboundKind)
                        : WorldFiveBattleReadability.Signature.None;
                    bool signatureContact=signature!=WorldFiveBattleReadability.Signature.None;
                    float flash=signatureContact
                        ? WorldFiveBattleReadability.Contact(signature,strike):impactEnvelope;
                    float ribbonWeight=signatureContact?.72f:1f;
                    abilityArc.startWidth=(.055f+.075f*Mathf.Sin(activeWave*Mathf.PI))*ribbonWeight;
                    abilityArc.endWidth=.024f*ribbonWeight;
                    abilityEcho.startWidth=(.024f+.026f*Mathf.Sin(activeWave*Mathf.PI))*ribbonWeight;
                    abilityEcho.endWidth=.008f*ribbonWeight;
                    bool contactVisible=!signatureContact || flash>.001f;
                    impact.SetActive(contactVisible);
                    impact.transform.position=target.Body.transform.position;
                    impact.transform.localScale=Vector3.one*(.15f+flash*(signatureContact?.38f:.60f));
                    // Read the authoritative effect, never guess based on a unit name
                    // or author new damage/status outcomes in the renderer.
                    impactRenderer.sharedMaterial = healing ? friendly :
                        hasStatus && pulse.AbilityEffect.Health == null ? markings : gold;
                    // The shock burst reads the same authoritative hit/heal/status
                    // event as floating damage feedback, without affecting rules.
                    var burstMaterial = healing ? friendly :
                        hasStatus && pulse.AbilityEffect.Health == null ? markings : gold;
                    // One reused, shadowless light brightens the existing models
                    // according to a real action event, with no scene allocation.
                    impactLight.enabled = contactVisible;
                    impactLight.color = burstMaterial.color;
                    impactLight.transform.position = target.Body.transform.position + Vector3.up*.35f;
                    impactLight.intensity = (signatureContact?1.08f:1.70f)*flash;
                    impactBurst.SetActive(!healing);
                    impactBurst.transform.position = target.Body.transform.position;
                    abilityRing.SetActive(healing);
                    // Shockwave lies on the target's own ground-plane
                    // anchor and never changes collisions or objective state.
                    shockwaveRing.SetActive(!healing);
                    if(!healing)
                    {
                        shockwaveRing.transform.position=target.Body.transform.position-
                            Vector3.up*(target.Height*.5f-.045f);
                        float wave=.55f+1.10f*strike;
                        shockwaveRing.transform.localScale=new Vector3(wave,.025f,wave);
                    }
                    if (healing)
                    {
                        // Purely decorative: the committed Core health delta is
                        // authoritative; the ring never modifies a unit or zone.
                        abilityRing.transform.position = target.Body.transform.position -
                            Vector3.up * (target.Height*.5f-.07f);
                        float recoveryRadius = .65f + 1.15f * strike;
                        abilityRing.transform.localScale = new Vector3(
                            recoveryRadius,.025f,recoveryRadius);
                    }
                    // Healing uses only the legible recovery ring; do not
                    // animate eight invisible shard renderers on every frame.
                    if (!healing)
                    {
                        float bloom = flash;
                        int countVisible=signatureContact?4:impactShards.Length;
                        for(int i=0;i<impactShards.Length;i++)
                        {
                            var shard=impactShards[i];
                            bool visible=i<countVisible && (!signatureContact || bloom>.001f);
                            if(shard.gameObject.activeSelf!=visible)shard.gameObject.SetActive(visible);
                            if(!visible)continue;
                            float angle = i*Mathf.PI*2f/countVisible;
                            var direction = new Vector3(Mathf.Cos(angle),.12f,
                                Mathf.Sin(angle)).normalized;
                            float spread=signature==WorldFiveBattleReadability.Signature.Wrecker?.41f:.60f;
                            shard.localPosition = direction*(.18f+spread*strike);
                            shard.localRotation = Quaternion.LookRotation(direction);
                            shard.localScale = new Vector3(.045f,.05f,.14f+.38f*bloom);
                            impactShardRenderers[i].sharedMaterial = burstMaterial;
                        }
                    }
                    if (hasStatus)
                    {
                        statusPulse.SetActive(true);
                        statusPulse.transform.position = target.Body.transform.position -
                            Vector3.up * (target.Height*.5f-.04f);
                        float radius = .5f + strike*.9f;
                        statusPulse.transform.localScale = new Vector3(radius,.018f,radius);
                    }
                    else statusPulse.SetActive(false);
                }
                if(pulse==null || strike<=0f || string.IsNullOrEmpty(pulse.TargetId) || !tokens.ContainsKey(pulse.TargetId))
                {
                    abilityArc.positionCount=0;
                    abilityEcho.positionCount=0;
                }
                yield return null;
            }
            if (!shown) AddFeedback(update,false);
            if(movement!=null && tokens.TryGetValue(movement.UnitId,out var finishedToken))
                finishedToken.ModelMotion?.EndMovement();
            path.positionCount=0; abilityArc.positionCount=0;
            abilityEcho.positionCount=0;
            impact.SetActive(false); statusPulse.SetActive(false);
            impactBurst.SetActive(false); abilityRing.SetActive(false);
            windupRing.SetActive(false); shockwaveRing.SetActive(false);
            foreach(var token in tokens.Values)
                token.ModelMotion?.ResetPresentation();
            impactLight.enabled=false; cameraImpulse=Vector2.zero;
            isActionPlayback=false;
            Reconcile(update.After);
        }
        private static Vector3 AlongRoute(FieldPoint[] route, float fraction)
        {
            float total=0; for(int i=1;i<route.Length;i++) total+=Vector3.Distance(Vector(route[i-1]),Vector(route[i]));
            float remaining=total*fraction;
            for(int i=1;i<route.Length;i++)
            {
                float distance=Vector3.Distance(Vector(route[i-1]),Vector(route[i]));
                if (remaining<=distance) return Vector3.Lerp(Vector(route[i-1]),Vector(route[i]),distance==0?1:remaining/distance);
                remaining-=distance;
            }
            return Vector(route[route.Length-1]);
        }
        private void AddFeedback(BattleUpdate update, bool moves)
        {
            void Add(string text, Vector3 position, bool positive)
            {
                var label=new Label(text) { pickingMode=PickingMode.Ignore }; label.AddToClassList("combat-float");
                label.EnableInClassList("healing-float",positive); surface.Add(label);
                feedback.Add(new FloatingFeedback { Label=label,Position=position,Born=Time.unscaledTime,Moves=moves });
            }
            foreach (var after in update.After.Units)
            {
                var before=update.Before.Units.FirstOrDefault(u=>u.Id==after.Id);
                if (before?.Health == null || after.Health == null || !before.Position.HasValue) continue;
                int delta=after.Health.CurrentHealth-before.Health.CurrentHealth;
                if (delta==0) continue;
                Add((delta>0 ? "+"+delta : delta.ToString())+(after.Health.IsDefeated ? " · Defeated" : ""),Vector(after.Position ?? before.Position.Value)+Vector3.up*(float)before.Body.Height,delta>0);
            }
            foreach (var change in update.Events.Where(e=>e.Kind==BattleEventKind.ObjectiveChanged))
                if (objectivePositions.TryGetValue(change.ObjectiveId,out var position)) Add("Objective updated",position+Vector3.up*.8f,true);
        }
        public void Hide()
        {
            isActionPlayback=false;
            foreach(var token in tokens.Values)
            {token.ModelMotion?.ResetPresentation();token.BondVisual?.Reset();}
            foreach (var item in feedback) item.Label.RemoveFromHierarchy(); feedback.Clear();
            impactBurst.SetActive(false); abilityRing.SetActive(false);
            windupRing.SetActive(false); shockwaveRing.SetActive(false);
            activeEcho.SetActive(false); inspectedEcho.SetActive(false);
            objectiveBeacon.SetActive(false); highlightedObjectiveId=null;
            objectiveBeaconAvailable.Clear();
            abilityArc.positionCount=0;abilityEcho.positionCount=0;
            impactLight.enabled=false; cameraImpulse=Vector2.zero;
            world.SetActive(false); camera.enabled = true; camera.rect = new Rect(0, 0, 1, 1);
        }
        public static Vector3 Vector(FieldPoint p) => new Vector3((float)p.X, (float)p.Y, (float)p.Z);
        public void Dispose() { ambientField?.Dispose(); ambientField=null;
            scenery.Dispose(); Object.Destroy(world);
            playableBonds.Dispose();
            foreach(var organicMesh in organicMeshes) Object.Destroy(organicMesh);
            organicMeshes.Clear();
            foreach(var organicTexture in organicTextures) Object.Destroy(organicTexture);
            organicTextures.Clear();
            Object.Destroy(markerRingMesh); Object.Destroy(contactShadowTexture);
            foreach (var material in materials) Object.Destroy(material); }
    }
}
