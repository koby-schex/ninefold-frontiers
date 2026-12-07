using System;
using Ninefold.Core.Content;
using UnityEngine;

namespace Ninefold.Presentation
{
    /// <summary>
    /// Lightweight World Five-inspired environment STUDY resources. Does not
    /// assert a named canon location or own any unit-model assets. The model
    /// production chat remains the sole owner of unit geometry and prefabs.
    /// </summary>
    internal static class WorldFiveSceneryKit
    {
        internal const string AssetRevision = "W5-ENV-01";
        internal readonly struct Style
        {
            internal readonly int FacetCount;
            internal readonly Color RiftStone;
            internal readonly Color MineralHighlights;
            internal readonly Color SeamAccent;

            internal Style(int count, Color stone, Color highlights, Color seam)
            {
                FacetCount=count;
                RiftStone=stone;
                MineralHighlights=highlights;
                SeamAccent=seam;
            }
        }

        internal static bool TryGet(BattlefieldSceneDirection direction, out Style style)
        {
            if (direction.Study == "W5 study · pale survey corridor")
            {
                style=new Style(8,
                    new Color(.38f,.33f,.45f),
                    new Color(.66f,.57f,.71f),
                    new Color(.63f,.54f,.83f));
                return true;
            }
            if (direction.Study == "W5 study · deep mineral fracture")
            {
                style=new Style(15,
                    new Color(.27f,.22f,.39f),
                    new Color(.49f,.39f,.68f),
                    new Color(.55f,.38f,.83f));
                return true;
            }
            style=default;
            return false;
        }

        /// <summary>
        /// Deterministic, tiled mineral grain/strata at modest phone resolution.
        /// This is a rendering texture, not a world/terrain or collision map.
        /// Caller owns its Unity lifetime and may share it between study maps.
        /// </summary>
        internal static Texture2D CreateMineralSurface()
        {
            const int size=256;
            var texture=new Texture2D(size,size,TextureFormat.RGBA32,true)
            {
                name="World Five · fracture mineral study",
                wrapMode=TextureWrapMode.Repeat,
                filterMode=FilterMode.Trilinear,
                anisoLevel=2
            };
            var pixels=new Color[size*size];
            for(int y=0;y<size;y++)
                for(int x=0;x<size;x++)
                {
                    float low=Noise(x/9,y/9), high=Noise(x,y);
                    float offset=Mathf.Sin(y*.057f+Mathf.Sin(x*.026f)*2.4f)*.065f;
                    float bands=Mathf.Sin(x*.12f+y*.017f+offset*17f)*.045f;
                    float hairline=Mathf.Abs(Mathf.Sin(y*.14f+
                        Mathf.Sin(x*.031f+low)*3f));
                    float seam=Mathf.Pow(Mathf.Clamp01(1f-hairline),17f)*.10f;
                    float value=Mathf.Clamp01(.70f+(low-.5f)*.14f+
                        (high-.5f)*.075f+bands+seam);
                    // Violet-gray variation; material palette remains fully
                    // controlled by the authored BattlefieldSceneDirection.
                    pixels[y*size+x]=new Color(value*.96f,value*.94f,value,1f);
                }
            texture.SetPixels(pixels);
            texture.Apply(true,true);
            return texture;
        }

        /// <summary>
        /// A bounded, strictly cosmetic dust/mineral refraction study. The
        /// existing battlefield art plan determines the environment; no new
        /// structures, units, traversable areas or cosmology are introduced.
        /// Children are destroyed with their parent terrain on map changes.
        /// </summary>
        internal sealed class AmbientField
        {
            private readonly Transform[] motes;
            private readonly Vector3[] origins;
            private readonly float[] phases;
            private readonly Transform[] distantShelves;
            private readonly Mesh[] shelfMeshes;
            private readonly float drift,verticality,tectonicPulse;
            internal int Count => motes.Length;
            internal int ShelfCount => distantShelves.Length;

            internal AmbientField(Transform[] motes,Vector3[] origins,float[] phases,
                Transform[] distantShelves,Mesh[] shelfMeshes,
                BattlefieldArtPlan.Mood mood)
            {
                this.motes=motes;this.origins=origins;this.phases=phases;
                this.distantShelves=distantShelves;this.shelfMeshes=shelfMeshes;
                // Existing authored mood controls only the visible movement
                // of scenery OUTSIDE the tactical rectangle.
                drift=mood==BattlefieldArtPlan.Mood.DeepFracture?.062f:
                    mood==BattlefieldArtPlan.Mood.BrokenTerrace?.049f:
                    mood==BattlefieldArtPlan.Mood.MineralBasin?.027f:.038f;
                verticality=mood==BattlefieldArtPlan.Mood.VioletShelves?.155f:
                    mood==BattlefieldArtPlan.Mood.MineralBasin?.068f:.11f;
                tectonicPulse=mood==BattlefieldArtPlan.Mood.DeepFracture?.27f:
                    mood==BattlefieldArtPlan.Mood.BrokenTerrace?.20f:.12f;
            }

            internal void Update(float time)
            {
                for(int i=0;i<motes.Length;i++)
                {
                    var mote=motes[i];
                    if(mote==null)continue;
                    // Very slow, independent refraction: no player camera shake
                    // and no motion large enough to mimic a selectable actor.
                    float phase=time*(.42f+.035f*(i%4))+phases[i];
                    // Different frequencies and amplitudes make Mineral
                    // Basin feel settled while deep fractures remain uneasy.
                    // Drift stays outside the walkable/targetable rectangle.
                    mote.localPosition=origins[i]+new Vector3(
                        drift*Mathf.Sin(phase*.47f+i*.18f),
                        verticality*Mathf.Sin(phase),
                        drift*Mathf.Cos(phase*.39f-i*.13f));
                    mote.localRotation=Quaternion.Euler(
                        0f,phase*11f,14f*Mathf.Sin(phase*.53f));
                }
                // Sway two lightweight exterior strata at different rates.
                // Neither shifts an obstacle, pathfinding surface or objective.
                for(int i=0;i<distantShelves.Length;i++)
                {
                    if(distantShelves[i]==null)continue;
                    float phase=time*(i==0 ? .13f : .19f)+i*1.8f;
                    distantShelves[i].localRotation=Quaternion.Euler(
                        (.28f+tectonicPulse)*Mathf.Sin(phase),
                        (.36f+tectonicPulse)*Mathf.Sin(phase*.73f),0f);
                    distantShelves[i].localPosition=new Vector3(0f,
                        (.025f+tectonicPulse*.08f)*Mathf.Sin(phase*.82f),0f);
                }
            }

            internal void Dispose()
            {
                foreach(var mesh in shelfMeshes)
                    if(mesh!=null)UnityEngine.Object.Destroy(mesh);
            }
        }

        // Two small, instanced exterior-only silhouettes. A material is
        // shared with existing terrain, and all mesh memory is explicitly
        // released when the battle is rebuilt or the playtest closes.
        private static Transform ExteriorStratum(Transform parent,
            BattlefieldArtPlan.Scene scene,Vector3 arenaMin,Vector3 arenaMax,
            Material material,int band,out Mesh mesh)
        {
            var holder=new GameObject("World Five / drifting exterior mineral shelf "+band);
            holder.transform.SetParent(parent,false);
            // Each geological silhouette is a small, faceted solid rather
            // than a two-dimensional triangle. All silhouettes on a shelf
            // still share ONE render mesh and one existing terrain material.
            var vertices=new System.Collections.Generic.List<Vector3>(160);
            var indices=new System.Collections.Generic.List<int>(320);
            // Parameterize the rectangular perimeter instead of placing
            // an ellipse: an ellipse can slip INSIDE the arena at corners.
            int pieces=band==0?11:15;
            float moodHeight=scene.Mood==BattlefieldArtPlan.Mood.DeepFracture?1.8f:
                scene.Mood==BattlefieldArtPlan.Mood.BrokenTerrace?1.45f:
                scene.Mood==BattlefieldArtPlan.Mood.VioletShelves?1.25f:.80f;
            for(int i=0;i<pieces;i++)
            {
                int side=i%4;
                float along=((i/4)+.5f)/Mathf.Ceil(pieces/4f);
                float margin=(band==0 ? .85f : 1.9f)+.10f*(i%3);
                float x=side==0?arenaMin.x-margin:
                    side==1?arenaMax.x+margin:Mathf.Lerp(arenaMin.x,arenaMax.x,along);
                float z=side==2?arenaMin.z-margin:
                    side==3?arenaMax.z+margin:Mathf.Lerp(arenaMin.z,arenaMax.z,along);
                float variation=(.5f+.5f*Mathf.Sin(
                    i*2.399963f+(scene.Seed&255u)*.013f));
                float height=moodHeight*(.45f+.55f*variation);
                height*=band==0?1f:1.36f;
                float width=.34f+.13f*(i%4);
                Vector3 tangent=(side<2?Vector3.forward:Vector3.right);
                Vector3 outward=side==0?Vector3.left:side==1?
                    Vector3.right:side==2?Vector3.back:Vector3.forward;
                var origin=new Vector3(x,-.16f,z);
                // Sculpt an unmistakably different distant silhouette for
                // each existing Core mood without naming new canon landmarks.
                // Fractures are sharp needles, terraces broad stepped plates,
                // basins low sloping prisms, violet shelves asymmetric fans.
                bool needle=scene.Mood==BattlefieldArtPlan.Mood.DeepFracture;
                bool terrace=scene.Mood==BattlefieldArtPlan.Mood.BrokenTerrace;
                bool basin=scene.Mood==BattlefieldArtPlan.Mood.MineralBasin;
                bool violet=scene.Mood==BattlefieldArtPlan.Mood.VioletShelves;
                float peak=needle?1.18f:terrace?.71f:basin?.49f:violet?.91f:.66f;
                float shoulder=terrace?.72f:basin?.44f:needle?.23f:.56f;
                float lean=(violet?.48f:needle?.21f:.11f)*
                    Mathf.Sin(i*1.9f+scene.Seed*.0001f);
                int start=vertices.Count;
                // A six-vertex exterior-only faceted spur. The inner edge
                // never crosses the known gameplay rectangle.
                vertices.Add(origin-tangent*width);
                vertices.Add(origin+tangent*width);
                vertices.Add(origin+outward*(width*.62f)-tangent*(width*.75f));
                vertices.Add(origin+outward*(width*.62f)+tangent*(width*.75f));
                vertices.Add(origin+Vector3.up*(height*shoulder)+
                    tangent*(width*.35f)+outward*(width*.35f));
                vertices.Add(origin+Vector3.up*(height*peak)+
                    tangent*lean+outward*(width*.45f));
                // Visible top facet, sloping wall and underside; retain a
                // closed silhouette across opposing camera orientations.
                int[] tris={0,1,4, 0,4,5, 0,5,2,
                    1,3,4, 2,5,4, 2,4,3, 0,2,3, 0,3,1};
                foreach(int t in tris)indices.Add(start+t);
            }
            mesh=new Mesh{name="Exterior strata / batch "+band};
            mesh.SetVertices(vertices);mesh.SetTriangles(indices,0);
            mesh.RecalculateNormals();mesh.RecalculateBounds();
            mesh.UploadMeshData(true);
            holder.AddComponent<MeshFilter>().sharedMesh=mesh;
            var renderer=holder.AddComponent<MeshRenderer>();
            renderer.sharedMaterial=material;
            renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows=false;
            return holder.transform;
        }

        internal static AmbientField CreateAmbientField(Transform parent,
            BattlefieldArtPlan.Scene scene,Vector3 arenaMin,Vector3 arenaMax,
            Material motesMaterial,Material shelfMaterial,Material hazeMaterial)
        {
            // Neutral exercises cannot inherit unapproved World Five detail.
            if(scene.Mood==BattlefieldArtPlan.Mood.Neutral)
                return null;
            // Enough staggered depth and asynchronous motion to suggest
            // continuous activity without spawning a particle system.
            const int count=22;
            var motes=new Transform[count];
            var origins=new Vector3[count];
            var phases=new float[count];
            // Deterministic on replay. Decorative motes are beyond the main
            // tactical center and cannot obstruct a unit's hit-test or cover.
            for(int i=0;i<count;i++)
            {
                int side=i%4;
                float along=((i/4)+.5f)/Mathf.Ceil(count/4f);
                float margin=.30f+.07f*(i%3);
                float x=side==0?arenaMin.x-margin:
                    side==1?arenaMax.x+margin:Mathf.Lerp(arenaMin.x,arenaMax.x,along);
                float z=side==2?arenaMin.z-margin:
                    side==3?arenaMax.z+margin:Mathf.Lerp(arenaMin.z,arenaMax.z,along);
                var objectName="World Five mineral refraction / noninteractive "+i;
                var mote=GameObject.CreatePrimitive(PrimitiveType.Cube);
                mote.name=objectName;
                mote.transform.SetParent(parent,false);
                float size=.75f+.12f*(i%5);
                mote.transform.localScale=new Vector3(.023f*size,.09f*size,.033f*size);
                var collider=mote.GetComponent<Collider>();
                if(collider!=null)
                {
                    if(Application.isPlaying)UnityEngine.Object.Destroy(collider);
                    else UnityEngine.Object.DestroyImmediate(collider);
                }
                var renderer=mote.GetComponent<Renderer>();
                renderer.sharedMaterial=i%3==0?shelfMaterial:
                    i%3==1?hazeMaterial:motesMaterial;
                renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                renderer.receiveShadows=false;
                motes[i]=mote.transform;
                // Height offsets are purely scenic; exact gameplay terrain
                // and all physical objectives remain unmodified.
                origins[i]=new Vector3(x,.30f+.13f*(i%5),z);
                phases[i]=(i*2.399963f)+((scene.Seed&31u)*.11f);
            }
            var shelves=new Transform[2];
            var shelfMeshes=new Mesh[2];
            shelves[0]=ExteriorStratum(parent,scene,arenaMin,arenaMax,
                shelfMaterial,0,out shelfMeshes[0]);
            shelves[1]=ExteriorStratum(parent,scene,arenaMin,arenaMax,
                hazeMaterial,1,out shelfMeshes[1]);
            var field=new AmbientField(motes,origins,phases,shelves,shelfMeshes,
                scene.Mood);
            field.Update(0f);
            return field;
        }

        private static float Noise(int x,int y)
        {
            unchecked
            {
                uint n=(uint)(x*374761393+y*668265263);
                n=(n^(n>>13))*1274126177;
                return (n&65535)/65535f;
            }
        }
    }
}
