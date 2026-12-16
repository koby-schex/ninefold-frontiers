using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Plan=Ninefold.Core.Content.BattlefieldArtPlan;
using Object=UnityEngine.Object;
using N=System.Numerics.Vector3;

namespace Ninefold.Presentation
{
    /// <summary>Presentation-only actual shared terrain mesh adapter.
    /// One material and at most one mesh per terrain surface. No colliders,
    /// navigation generation, per-prop GameObjects or global scene changes.</summary>
    internal sealed class BattlefieldScenery : IDisposable
    {
        public int MeshCount=>meshes.Count;
        // The environment layer borrows these existing materials, avoiding
        // new per-map shader instances or any changed collider geometry.
        public Material ExteriorShelfMaterial=>palette[(int)Plan.Surface.FarShelf];
        public Material ExteriorHazeMaterial=>palette[(int)Plan.Surface.FarHaze];
        private readonly List<Mesh> meshes=new List<Mesh>();
        private readonly Material[] palette=new Material[Enum.GetValues(typeof(Plan.Surface)).Length];
        // Three scene-independent, cached geological textures are selected
        // per authored mood, rather than recoloring the same flat pattern.
        // Each is allocated once per battle renderer, never per mission.
        private readonly Texture2D mineral,normal;
        private readonly Texture2D fractureMineral,fractureNormal;
        private readonly Texture2D basinMineral,basinNormal;
        private readonly Material floorSurface,coverSurface;
        private Color restingThreads,restingSlowEdge,restingOuterRidge;
        private bool hasScene;
        private static Color ColorOf(N p)=>new Color(p.X,p.Y,p.Z,1);
        private static Vector3 Vec(N p)=>new Vector3(p.X,p.Y,p.Z);
        public BattlefieldScenery(Material template,Material floor,Material cover)
        {
            floorSurface=floor;coverSurface=cover;
            var shader=Shader.Find("Universal Render Pipeline/Lit");
            for(int i=0;i<palette.Length;i++)
            {
                var slot=(Plan.Surface)i;
                var m=shader!=null?new Material(shader):new Material(template);
                m.name="Fractured Meridian terrain / "+slot;
                if(m.HasProperty("_Smoothness"))m.SetFloat("_Smoothness",
                    slot==Plan.Surface.CoverCrown?.36f:slot==Plan.Surface.Threads?.21f:.13f);
                if(m.HasProperty("_Metallic"))m.SetFloat("_Metallic",0);
                palette[i]=m;
            }
            mineral=CreateMineralMap(false,0);normal=CreateMineralMap(true,0);
            fractureMineral=CreateMineralMap(false,1);
            fractureNormal=CreateMineralMap(true,1);
            basinMineral=CreateMineralMap(false,2);
            basinNormal=CreateMineralMap(true,2);
            foreach(var m in palette)
            {
                var name=m.name;
                if(name.EndsWith("Rim",StringComparison.Ordinal)||name.EndsWith("SlowEdge",StringComparison.Ordinal)||
                    name.EndsWith("Threads",StringComparison.Ordinal)||name.EndsWith("FarHaze",StringComparison.Ordinal))continue;
                m.mainTexture=mineral;
                if(m.HasProperty("_BumpMap"))
                {
                    m.SetTexture("_BumpMap",normal);
                    if(m.HasProperty("_BumpScale"))m.SetFloat("_BumpScale",.40f);
                    m.EnableKeyword("_NORMALMAP");
                }
            }
        }
        private static float TileNoise(int x,int y,int size,int cells,uint seed)
        {
            float u=(float)x*cells/size,v=(float)y*cells/size;
            int a=Mathf.FloorToInt(u),b=Mathf.FloorToInt(v);
            float s=u-a,t=v-b;s=s*s*(3f-2f*s);t=t*t*(3f-2f*t);
            float Sample(int ix,int iy)
            {
                ix=(ix%cells+cells)%cells;iy=(iy%cells+cells)%cells;
                return (Ninefold.Core.Content.BattlefieldVariation.Mix(seed,(uint)(iy*cells+ix))&65535u)/65535f;
            }
            return Mathf.Lerp(Mathf.Lerp(Sample(a,b),Sample(a+1,b),s),
                Mathf.Lerp(Sample(a,b+1),Sample(a+1,b+1),s),t);
        }
        private static float Height(int x,int y,int size,int variety)
        {
            // Periodic integer tile sampling. Paired scalar and tangent-space
            // maps share the same physical grain/vein pattern across UV seams.
            float u=2f*Mathf.PI*x/size,v=2f*Mathf.PI*y/size;
            // Integer frequencies make all variants tile without hard UV
            // seams at the edge of a repeated normal/albedo texture.
            float tilt=variety==1 ? 2f : 1f;
            float warp=Mathf.Sin(v*(3f+variety)+Mathf.Sin(u*2f)*1.2f);
            float bands=Mathf.Pow(.5f+.5f*Mathf.Sin(
                u*(6f+variety*2f)+warp*(variety==2?1.45f:.9f)+v*2f),9f);
            float fine=.5f*Mathf.Sin(u*37f*tilt+v*29f)+
                .28f*Mathf.Sin(v*67f-u*(variety==1 ? 20f : 41f))+
                .22f*Mathf.Sin(u*83f+v*71f*tilt);
            uint offset=(uint)variety*101u;
            float weathering=.09f*(TileNoise(x,y,size,7,19u+offset)-.5f)+
                .048f*(TileNoise(x,y,size,23,71u+offset)-.5f)+
                .024f*(TileNoise(x,y,size,61,131u+offset)-.5f);
            // Fractures are sharp and elongated; basins are broad, mellow
            // strata. Tile-periodic frequencies preserve seam-free sampling.
            float fracture=variety==1?
                .063f*Mathf.Pow(Mathf.Abs(Mathf.Sin(u*11f+v*3f+warp)),13f):0f;
            float basin=variety==2?
                .065f*Mathf.Sin(u*2f+v*4f)+.032f*Mathf.Sin(v*8f-u*2f):0f;
            return .5f+.07f*Mathf.Sin(u*3f+v*2f)+
                .045f*Mathf.Sin(v*7f-u*5f)+
                .085f*bands+.026f*fine+weathering+fracture+basin;
        }
        private static Texture2D CreateMineralMap(bool bump,int variety)
        {
            const int size=256;
            var pixels=new Color32[size*size];
            var height=new float[size*size];
            for(int y=0;y<size;y++)for(int x=0;x<size;x++)height[y*size+x]=Height(x,y,size,variety);
            float At(int x,int y)=>height[(y%size+size)%size*size+(x%size+size)%size];
            for(int y=0;y<size;y++)for(int x=0;x<size;x++)
            {
                float h=At(x,y);
                if(bump)
                {
                    float dx=(At(x+1,y)-At(x-1,y))*3.0f;
                    float dy=(At(x,y+1)-At(x,y-1))*3.0f;
                    var n=new Vector3(-dx,-dy,1).normalized;
                    byte Channel(float a)=>(byte)Mathf.RoundToInt((a*.5f+.5f)*255f);
                    // URP tangent normal convention: encoded X in A, Y in G.
                    pixels[y*size+x]=new Color32(255,Channel(n.y),255,Channel(n.x));
                }
                else
                {
                    float shade=Mathf.Clamp01(.58f+h*.38f);
                    byte Channel(float a)=>(byte)Mathf.RoundToInt(Mathf.Clamp01(a)*255f);
                    float chroma=variety==1 ? .974f : variety==2 ? 1.013f : .985f;
                    pixels[y*size+x]=new Color32(Channel(shade),
                        Channel(shade*chroma),Channel(shade),255);
                }
            }
            var texture=new Texture2D(size,size,TextureFormat.RGBA32,true,bump)
            {
                name=(bump?"Mineral strata tangent / ":"Mineral strata albedo / ")+variety,
                wrapMode=TextureWrapMode.Repeat,filterMode=FilterMode.Trilinear,anisoLevel=2
            };
            texture.SetPixels32(pixels);texture.Apply(true,true);return texture;
        }
        public void Build(Transform parent,Plan.Scene scene)
        {
            ClearMeshes();
            for(int i=0;i<palette.Length;i++)palette[i].color=ColorOf(scene.Palette[i]);
            // Keep the authored mood authoritative. World Five's deep
            // fractures and mineral basins now have genuinely different
            // surface grain; neutral fixtures keep the existing treatment.
            int variant=scene.Mood==Plan.Mood.DeepFracture ||
                scene.Mood==Plan.Mood.BrokenTerrace?1:
                scene.Mood==Plan.Mood.MineralBasin ||
                scene.Mood==Plan.Mood.VioletShelves?2:0;
            Texture2D chosenAlbedo=variant==1?fractureMineral:
                variant==2?basinMineral:mineral;
            Texture2D chosenNormal=variant==1?fractureNormal:
                variant==2?basinNormal:normal;
            // These are existing shared terrain materials, not additional
            // geometry. Hard fractured faces receive stronger micro relief;
            // settled mineral basins retain broader, less glossy strata.
            float normalStrength=variant==1?.54f:variant==2?.30f:.40f;
            float grainScale=variant==1?1.28f:variant==2?.82f:1f;
            // Region-specific material response at battle-camera scale. The
            // same cached normal maps gain distinct readability on ground,
            // fractured cover and distant strata, with no extra materials.
            // Neutral fixtures must not inherit a previous World Five mood.
            bool fractured=scene.Mood==Plan.Mood.DeepFracture ||
                scene.Mood==Plan.Mood.BrokenTerrace;
            bool settled=scene.Mood==Plan.Mood.MineralBasin;
            foreach(var surface in palette)
            {
                var name=surface.name;
                bool crown=name.EndsWith("CoverCrown",StringComparison.Ordinal);
                bool distant=name.EndsWith("FarShelf",StringComparison.Ordinal) ||
                    name.EndsWith("OuterRidge",StringComparison.Ordinal);
                bool coverStone=name.EndsWith("Cover",StringComparison.Ordinal) ||
                    name.EndsWith("CoverBand",StringComparison.Ordinal);
                if(surface.HasProperty("_Smoothness"))
                {
                    float sheen=crown?(fractured?.29f:settled?.21f:.25f):
                        distant?(fractured?.17f:.11f):
                        coverStone?(fractured?.14f:settled?.10f:.12f):
                        fractured?.115f:settled?.09f:.13f;
                    surface.SetFloat("_Smoothness",sheen);
                }
                if(name.EndsWith("Rim",StringComparison.Ordinal) ||
                    name.EndsWith("SlowEdge",StringComparison.Ordinal) ||
                    name.EndsWith("Threads",StringComparison.Ordinal) ||
                    name.EndsWith("FarHaze",StringComparison.Ordinal))continue;
                surface.mainTexture=chosenAlbedo;
                float detailScale=grainScale*(distant?.88f:coverStone?1.20f:crown?1.10f:1f);
                surface.mainTextureScale=new Vector2(detailScale,detailScale);
                if(surface.HasProperty("_BumpMap"))
                {
                    surface.SetTexture("_BumpMap",chosenNormal);
                    if(surface.HasProperty("_BumpScale"))
                        surface.SetFloat("_BumpScale",normalStrength);
                    surface.EnableKeyword("_NORMALMAP");
                }
            }
            // Mood-aware contrast from the existing authored palette: seam
            // and crown highlights stand apart from rock and cover without
            // recoloring a unit, gameplay marker or named canon location.
            if(scene.Mood!=Plan.Mood.Neutral)
            {
                var fill=ColorOf(scene.Fill);
                var crown=palette[(int)Plan.Surface.CoverCrown];
                crown.color=Color.Lerp(crown.color,fill,.15f);
                var outer=palette[(int)Plan.Surface.OuterRidge];
                outer.color=Color.Lerp(outer.color,fill,.10f);
                var slowEdge=palette[(int)Plan.Surface.SlowEdge];
                slowEdge.color=Color.Lerp(slowEdge.color,fill,.18f);
                var shelf=palette[(int)Plan.Surface.FarShelf];
                shelf.color=Color.Lerp(shelf.color,fill,.13f);
            }
            floorSurface.color=ColorOf(scene.Palette[(int)Plan.Surface.Floor]);
            coverSurface.color=ColorOf(scene.Palette[(int)Plan.Surface.Cover]);
            // Keep the playfield readable behind units: the existing floor,
            // cover and raised-cover surfaces must remain distinct from the
            // exterior geological shelf even in a similar authored palette.
            // A gentle per-build value adjustment is presentation-only. It
            // allocates no new material, mesh, light, or gameplay geometry.
            if(scene.Mood!=Plan.Mood.Neutral)
            {
                var floorColor=floorSurface.color;
                var coverColor=coverSurface.color;
                float floorLuma=floorColor.r*.2126f+floorColor.g*.7152f+floorColor.b*.0722f;
                float coverLuma=coverColor.r*.2126f+coverColor.g*.7152f+coverColor.b*.0722f;
                // Bound adjustments to ~7% so authored World Five hues stay
                // recognizable; neutral and other-world fixtures are untouched.
                float separation=Mathf.Clamp01(.11f-Mathf.Abs(floorLuma-coverLuma))*.55f;
                floorSurface.color=Color.Lerp(floorColor,Color.black,separation*.45f);
                coverSurface.color=Color.Lerp(coverColor,Color.white,separation*.52f);
                var coverBand=palette[(int)Plan.Surface.CoverBand];
                var coverCrown=palette[(int)Plan.Surface.CoverCrown];
                coverBand.color=Color.Lerp(coverBand.color,coverSurface.color,.10f);
                coverCrown.color=Color.Lerp(coverCrown.color,ColorOf(scene.Fill),.075f);
                // Raise existing edge legibility without adding a glowing
                // border that competes with Core movement/target highlights.
                var rim=palette[(int)Plan.Surface.Rim];
                rim.color=Color.Lerp(rim.color,ColorOf(scene.Fill),.085f);
            }
            floorSurface.mainTexture=chosenAlbedo;
            coverSurface.mainTexture=chosenAlbedo;
            if(floorSurface.HasProperty("_BumpMap"))
                floorSurface.SetTexture("_BumpMap",chosenNormal);
            if(coverSurface.HasProperty("_BumpMap"))
                coverSurface.SetTexture("_BumpMap",chosenNormal);
            floorSurface.mainTextureScale=new Vector2(grainScale,grainScale);
            coverSurface.mainTextureScale=new Vector2(grainScale,grainScale);
            if(floorSurface.HasProperty("_BumpScale"))
                floorSurface.SetFloat("_BumpScale",normalStrength);
            if(coverSurface.HasProperty("_BumpScale"))
                coverSurface.SetFloat("_BumpScale",normalStrength);
            // De-emphasize only distant relief and floor seams, not cover,
            // tactical markers or the shape of existing terrain.
            var stage=Ninefold.Core.Content.WorldFiveBattleReadability.ForMood(scene.Mood);
            if(scene.Mood!=Plan.Mood.Neutral)
            {
                var threads=palette[(int)Plan.Surface.Threads];
                var farShelf=palette[(int)Plan.Surface.FarShelf];
                threads.color=Color.Lerp(floorSurface.color,threads.color,stage.ThreadWeight);
                farShelf.color=Color.Lerp(ColorOf(scene.Sky),farShelf.color,stage.ShelfWeight);
            }
            restingThreads=palette[(int)Plan.Surface.Threads].color;
            restingSlowEdge=palette[(int)Plan.Surface.SlowEdge].color;
            restingOuterRidge=palette[(int)Plan.Surface.OuterRidge].color;
            hasScene=true;
            foreach(var source in scene.Meshes)
            {
                if(source.Vertices.Count==0)continue;
                var vertices=new List<Vector3>(source.Vertices.Count);
                var uv=new List<Vector2>(source.Vertices.Count);
                var indices=new int[source.Vertices.Count];
                for(int i=0;i<source.Vertices.Count;i+=3)
                {
                    var a=Vec(source.Vertices[i]);var b=Vec(source.Vertices[i+1]);var c=Vec(source.Vertices[i+2]);
                    var n=Vector3.Cross(b-a,c-a);var abs=new Vector3(Mathf.Abs(n.x),Mathf.Abs(n.y),Mathf.Abs(n.z));
                    for(int j=0;j<3;j++)
                    {
                        var p=Vec(source.Vertices[i+j]);vertices.Add(p);indices[i+j]=i+j;
                        bool horizontal=abs.y>=abs.x&&abs.y>=abs.z;
                        uv.Add(horizontal?new Vector2(p.x/2.7f,p.z/2.7f):
                            abs.x>abs.z?new Vector2(p.z/2.7f,p.y/2.7f):new Vector2(p.x/2.7f,p.y/2.7f));
                    }
                }
                var mesh=new Mesh{name="Terrain · "+source.Material,
                    indexFormat=vertices.Count>65535?IndexFormat.UInt32:IndexFormat.UInt16};
                mesh.SetVertices(vertices);mesh.SetUVs(0,uv);mesh.SetTriangles(indices,0);
                mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();
                mesh.UploadMeshData(true);meshes.Add(mesh);
                var go=new GameObject(mesh.name);go.transform.SetParent(parent,false);
                go.AddComponent<MeshFilter>().sharedMesh=mesh;
                var renderer=go.AddComponent<MeshRenderer>();renderer.sharedMaterial=palette[(int)source.Material];
                // Terrain is not a shadow-casting object wall; only the exact
                // tactical obstacle shapes use vertical cover. No extra lights.
                renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.receiveShadows=true;
            }
        }
        public void Animate(float time)
        {
            if(!hasScene)return;
            // Multiple slow, unsynchronized environment rhythms make
            // the terrain feel active even while the player's turn is idle.
            // Color changes share pooled materials and allocate no objects.
            palette[(int)Plan.Surface.Threads].color=Color.Lerp(
                restingThreads,Color.white,.065f+.045f*Mathf.Sin(time*.64f));
            palette[(int)Plan.Surface.SlowEdge].color=Color.Lerp(
                restingSlowEdge,Color.white,.018f+.018f*Mathf.Sin(time*.41f+1.7f));
            palette[(int)Plan.Surface.OuterRidge].color=Color.Lerp(
                restingOuterRidge,Color.white,.009f+.009f*Mathf.Sin(time*.27f+2.1f));
        }
        private void ClearMeshes(){foreach(var mesh in meshes)Object.Destroy(mesh);meshes.Clear();hasScene=false;}
        public void Dispose()
        {
            ClearMeshes();
            foreach(var m in palette)Object.Destroy(m);
            Object.Destroy(mineral);Object.Destroy(normal);
            Object.Destroy(fractureMineral);Object.Destroy(fractureNormal);
            Object.Destroy(basinMineral);Object.Destroy(basinNormal);
        }
    }
}
