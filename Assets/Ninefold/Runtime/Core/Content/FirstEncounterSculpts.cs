using System;
using System.Collections.Generic;

namespace Ninefold.Core.Content
{
    /// <summary>
    /// Actual connected rest surfaces for the three earliest named enemy models.
    /// Core/Unity-free so the exact meshes used in battle can be exported and
    /// tested without approximating their anatomy in another tool. Visual-only;
    /// never used by combat movement, collision, AI or saved progression.
    /// Wildlife forms follow the existing *proposed* native ecology design.
    /// </summary>
    public static class FirstEncounterSculpts
    {
        public enum Enemy { Seamstalker, Sillrunner, RiftForager,
            PartedStriker, SeamCastigator, AnchorWrecker, AfterechoSeer, CampWitness }
        public static bool IsAvarin(Enemy kind)=>kind>=Enemy.RiftForager && kind<=Enemy.CampWitness;
        public static Enemy Ashbound(int kind)
        {
            if(kind<0||kind>5)throw new ArgumentOutOfRangeException(nameof(kind));
            return (Enemy)(kind+2);
        }
        public const string Revision="full-world-five-connected-roster-03";
        public sealed class Surface
        {
            public readonly List<float[]> Vertices=new List<float[]>();
            public readonly List<float[]> Normals=new List<float[]>();
            public readonly List<float[]> UVs=new List<float[]>();
            // Body/skin, dorsal/fabric, dark eye/foot.
            public readonly List<int>[] Indices={
                new List<int>(),new List<int>(),new List<int>()};
            public int TriangleCount=>(Indices[0].Count+Indices[1].Count+Indices[2].Count)/3;
        }
        private static float Limit(float t,float lo,float hi)=>Math.Max(lo,Math.Min(hi,t));
        private static float Mix(float a,float b,float t)=>a+(b-a)*t;
        private static float Length(float x,float y,float z)=>(float)Math.Sqrt(x*x+y*y+z*z);
        private static float Ellipsoid(float x,float y,float z,
            float cx,float cy,float cz,float rx,float ry,float rz)
        {
            float dx=(x-cx)/rx,dy=(y-cy)/ry,dz=(z-cz)/rz;
            return (Length(dx,dy,dz)-1f)*Math.Min(rx,Math.Min(ry,rz));
        }
        private static float Capsule(float x,float y,float z,
            float ax,float ay,float az,float bx,float by,float bz,float r0,float r1)
        {
            float vx=bx-ax,vy=by-ay,vz=bz-az;
            float t=Limit(((x-ax)*vx+(y-ay)*vy+(z-az)*vz)/
                Math.Max(.00001f,vx*vx+vy*vy+vz*vz),0,1);
            return Length(x-ax-t*vx,y-ay-t*vy,z-az-t*vz)-Mix(r0,r1,t);
        }
        private static float Union(float a,float b,float k)
        {
            float t=Limit(.5f+.5f*(b-a)/k,0,1);
            return Mix(b,a,t)-k*t*(1-t);
        }

        // Body landmarks and rig joint coordinates come from the same source.
        // Each native has three articulated limbs on each side, consistent
        // with the existing native ecology proposal (not locked public lore).
        public static float[] WildlifeJoint(Enemy kind,int limb,bool knee)
        {
            if(IsAvarin(kind) || limb<0||limb>=6)
                throw new ArgumentOutOfRangeException(nameof(limb));
            bool stalker=kind==Enemy.Seamstalker;
            float s=limb<3?-1:1;
            int pair=limb%3;
            float z=pair==0?.36f:pair==1?-.04f:-.47f;
            if(knee)return new[]{s*(stalker?.55f:.48f),stalker?-.33f:-.425f,
                z+(pair==0?.10f:pair==2?-.10f:.02f)};
            return new[]{s*(stalker?.30f:.32f),stalker?-.035f:-.145f,z};
        }

        private static float Wildlife(Enemy kind,float x,float y,float z)
        {
            bool s=kind==Enemy.Seamstalker;
            // Distinct silhouettes, not a palette swap: lower slender stalker
            // with raised forequarters/crown, compact broad runner with fan.
            float d=Ellipsoid(x,y,z,0,s?.135f:.012f,-.12f,
                s?.292f:.42f,s?.25f:.26f,s?.68f:.52f);
            d=Union(d,Ellipsoid(x,y,z,0,s?.215f:.025f,.34f,
                s?.32f:.37f,s?.29f:.235f,.33f),.10f);
            // Stalker: narrow elongated predatory muzzle; runner: broad,
            // flattened, less forward-projecting snout and low-set skull.
            d=Union(d,Ellipsoid(x,y,z,0,s?.225f:.075f,.64f,
                s?.184f:.255f,s?.173f:.145f,s?.34f:.245f),.077f);
            d=Union(d,Ellipsoid(x,y,z,0,s?.125f:.016f,s?.947f:.835f,
                s?.102f:.235f,s?.088f:.083f,s?.19f:.143f),.047f);
            // True connected lower jaw, not another spherical prop.
            d=Union(d,Ellipsoid(x,y,z,0,s?.037f:-.046f,.75f,
                s?.139f:.217f,s?.068f:.070f,s?.245f:.165f),.047f);
            for(int limb=0;limb<6;limb++)
            {
                // Scalar joint coordinates avoid millions of transient arrays
                // during signed-distance sampling. Matched to WildlifeJoint.
                float side=limb<3?-1f:1f;
                int pair=limb%3;
                float hipX=side*(s?.30f:.32f);
                float hipZ=pair==0?.36f:pair==1?-.04f:-.47f;
                float kneeX=side*(s?.55f:.48f);
                float hipY=s?-.035f:-.145f;
                float kneeY=s?-.33f:-.425f;
                float kneeZ=hipZ+(pair==0?.10f:pair==2?-.10f:.02f);
                float footZ=kneeZ+(pair==0?.18f:pair==2?-.05f:.07f);
                // Splayed upper limb, clearly articulated lower limb,
                // rounded weight-bearing foot and short anchor-claw (stalker).
                d=Union(d,Capsule(x,y,z,hipX,hipY,hipZ,
                    kneeX,kneeY,kneeZ,s?.115f:.142f,s?.068f:.10f),.041f);
                d=Union(d,Capsule(x,y,z,kneeX,kneeY,kneeZ,
                    side*(s?.58f:.50f),-.64f,footZ,s?.064f:.095f,s?.041f:.072f),.028f);
                d=Union(d,Ellipsoid(x,y,z,side*(s?.58f:.50f),-.684f,
                    footZ+.055f,s?.074f:.118f,s?.067f:.070f,s?.145f:.105f),.025f);
                if(s && pair==0)
                {
                    d=Union(d,Capsule(x,y,z,side*.58f,-.675f,footZ+.120f,
                        side*.59f,-.704f,footZ+.237f,.050f,.039f),.029f);
                    // Keep the taper wider than one tactical half-cell at
                    // the join. A thinner two-capsule tip could leave a
                    // detached micro-island at .045f sampling resolution.
                    d=Union(d,Capsule(x,y,z,side*.59f,-.704f,footZ+.237f,
                        side*.59f,-.724f,footZ+.281f,.039f,.025f),.025f);
                }
            }
            for(int sign=-1;sign<=1;sign+=2)
            {
                float a=sign;
                // Integrated lateral sensory ridge and recessed eye region
                // are not human-like head additions.
                d=Union(d,Ellipsoid(x,y,z,a*(s?.162f:.214f),s?.232f:.150f,.74f,
                    .052f,.049f,.088f),.027f);
                if(s)
                {
                    // Split crown merging into forequarters, not wings.
                    d=Union(d,Capsule(x,y,z,a*.135f,.31f,.51f,
                        a*.25f,.455f,.31f,.075f,.043f),.032f);
                    d=Union(d,Capsule(x,y,z,a*.25f,.455f,.31f,
                        a*.32f,.515f,.11f,.047f,.030f),.034f);
                    d=Union(d,Ellipsoid(x,y,z,a*.22f,.375f,.20f,
                        .080f,.095f,.19f),.042f);
                }
                else
                {
                    // Long lateral sensory folds terminate gradually.
                    for(int ridge=0;ridge<3;ridge++)
                    {
                        float rz=.27f-ridge*.245f;
                        d=Union(d,Ellipsoid(x,y,z,a*(.365f-ridge*.014f),.18f,rz,
                            .075f,.049f,.14f),.028f);
                    }
                }
            }
            if(s)
            {
                d=Union(d,Capsule(x,y,z,0,.10f,-.64f,0,.075f,-1.04f,
                    .18f,.10f),.065f);
                d=Union(d,Capsule(x,y,z,0,.075f,-1.04f,0,.13f,-1.37f,
                    .10f,.027f),.035f);
                for(int ridge=0;ridge<3;ridge++)
                    d=Union(d,Ellipsoid(x,y,z,0,.35f,.17f-ridge*.25f,
                        .095f,.105f,.17f),.043f);
            }
            else
            {
                d=Union(d,Ellipsoid(x,y,z,0,.06f,-.71f,.24f,.115f,.30f),.065f);
                d=Union(d,Ellipsoid(x,y,z,0,.075f,-.99f,.37f,.079f,.25f),.050f);
                // Dorsal folds model real geometry; color alone cannot
                // make these profiles look like different animals.
                for(int ridge=0;ridge<4;ridge++)
                    d=Union(d,Ellipsoid(x,y,z,0,.252f,.21f-ridge*.205f,
                        .285f-ridge*.028f,.072f,.094f),.027f);
            }
            // Two ecology-specific source-body tissue responses. These
            // are shallow continuous pressure planes on the existing trunk,
            // not an extra crest/leg/foot, and vanish at the extremities.
            // The same SDF emits Unity's connected skinned mesh and the
            // independent full-source review.
            float trunk=(float)Math.Exp(-(
                x*x/(s?.12f:.20f)+
                (y-(s?.15f:.025f))*(y-(s?.15f:.025f))/.080f+
                (z+.10f)*(z+.10f)/.29f));
            float ribs=s?(float)Math.Cos(z*17f+x*5f):
                (float)Math.Cos(z*12.5f-x*3f);
            float lateral=(float)Math.Sin(Math.Abs(x)*(s?7f:5f));
            // Native body-volume treatment only, away from the six
            // joint/pivot surfaces. Stalker carries a narrow forward
            // muscle plane; runner has broader, low trunk compression.
            // No new organs, eyes, horns, feet, or disconnected primitives.
            float along=(float)Math.Exp(-(
                (z-(s?.20f:-.13f))*(z-(s?.20f:-.13f))/
                    (s?.17f:.26f)+
                (y-(s?.16f:.04f))*(y-(s?.16f:.04f))/.068f));
            float shoulder=(float)Math.Cos(x*(s?7.2f:4.9f));
            float bodyPlane=trunk*along*(s?.005f:.007f)*shoulder;
            return d+trunk*(s?.009f:.012f)*(.70f*ribs+.30f*lateral)+bodyPlane;
        }

        // Forager: rest shape matched to the authored IN-BATTLE gear
        // and pivots, not mechanically transplanted from incompatible
        // ArtReview proportions. All face/gear/mantle source meshes stay
        // attached separately; old disconnected limb/torso lofts are removed.
        private static float Forager(float x,float y,float z)
        {
            float d=Ellipsoid(x,y,z,0,-.15f,-.02f,.165f,.175f,.132f);
            d=Union(d,Ellipsoid(x,y,z,0,.038f,-.042f,.184f,.278f,.135f),.081f);
            d=Union(d,Ellipsoid(x,y,z,0,.285f,-.035f,.223f,.17f,.135f),.065f);
            d=Union(d,Ellipsoid(x,y,z,0,.465f,.008f,.086f,.14f,.084f),.056f);
            // Elongated, tapered temple-face; avoid a generic spherical head.
            d=Union(d,Ellipsoid(x,y,z,0,.669f,.036f,.109f,.167f,.118f),.041f);
            d=Union(d,Ellipsoid(x,y,z,0,.527f,.065f,.073f,.074f,.076f),.035f);
            d=Union(d,Ellipsoid(x,y,z,0,.761f,-.032f,.097f,.087f,.112f),.035f);
            for(int sign=-1;sign<=1;sign+=2)
            {
                float a=sign;
                d=Union(d,Ellipsoid(x,y,z,a*.095f,.647f,.111f,.044f,.056f,.048f),.024f);
                d=Union(d,Ellipsoid(x,y,z,a*.193f,.302f,-.033f,.098f,.09f,.093f),.055f);
                d=Union(d,Capsule(x,y,z,a*.22f,.29f,-.035f,
                    a*.282f,.045f,.017f,.096f,.078f),.051f);
                d=Union(d,Capsule(x,y,z,a*.282f,.045f,.017f,
                    a*.311f,-.215f,.105f,.077f,.058f),.043f);
                d=Union(d,Ellipsoid(x,y,z,a*.309f,-.274f,.148f,.048f,.079f,.058f),.032f);
                d=Union(d,Ellipsoid(x,y,z,a*.115f,-.265f,-.025f,.096f,.125f,.092f),.053f);
                d=Union(d,Capsule(x,y,z,a*.125f,-.29f,-.022f,
                    a*.154f,-.51f,.015f,.088f,.073f),.046f);
                d=Union(d,Capsule(x,y,z,a*.154f,-.51f,.015f,
                    a*.16f,-.69f,.065f,.078f,.055f),.042f);
                // Ankle and planted soles retain their height and center
                // spacing, but do not balloon into long round boot toes.
                d=Union(d,Ellipsoid(x,y,z,a*.163f,-.72f,.126f,
                    .082f,.058f,.115f),.030f);
            }
            // Subtle bilateral anatomical carving instead of primitive bulges.
            float ax=Math.Abs(x);
            float temple=.004f*(float)Math.Exp(
                -(ax-.116f)*(ax-.116f)/.0012f-(y-.74f)*(y-.74f)/.009f);
            float waist=.005f*(float)Math.Exp(-(y+.10f)*(y+.10f)/.025f);
            // Source-bound anatomical plane around the existing shoulder
            // girdle, safely remote from temple face and fieldcloth fittings.
            float sternum=.004f*(float)Math.Exp(-(
                x*x/.041f+(y-.24f)*(y-.24f)/.019f+
                (z+.035f)*(z+.035f)/.047f));
            return d+temple+waist+sternum+AshboundDetailSculpt.TempleRelief(x,y,z);
        }
        public static float TorsoWidth(Enemy kind)
        {
            switch(kind)
            {
                case Enemy.PartedStriker:return 1.10f;
                case Enemy.SeamCastigator:return .96f;
                case Enemy.AnchorWrecker:return 1.19f;
                case Enemy.AfterechoSeer:return .92f;
                case Enemy.CampWitness:return 1.04f;
                default:return 1f;
            }
        }

        public static float Field(Enemy kind,float x,float y,float z)
        {
            if(!IsAvarin(kind))return Wildlife(kind,x,y,z);
            if(kind==Enemy.RiftForager)return Forager(x,y,z);
            // Localized body shape variation, not an overall size change:
            // the temple-face, eyes, living crescent, shoulder pivots and
            // limbs stay in the established shared Avarin coordinates.
            float upper=(float)Math.Exp(-((y-.10f)*(y-.10f)/.095f));
            float lateral=(float)Math.Exp(-((Math.Abs(x)-.13f)*(Math.Abs(x)-.13f)/.015f));
            float scale=1f+(TorsoWidth(kind)-1f)*upper*lateral;
            float field=Forager(x/scale,y,z);
            // Independent, continuous pressure-plane sculpt studies:
            // differentiate the six established Ashbound archetypes through
            // *existing body mass*, without adding limbs, props, emblems or
            // speculative species anatomy. This SDF is the source for both
            // the battle skinned geometry and the offline review exporter.
            float torso=(float)Math.Exp(
                -(y-.14f)*(y-.14f)/.085f-z*z/.075f);
            float crown=(float)Math.Exp(
                -(y-.68f)*(y-.68f)/.023f-z*z/.025f);
            float flank=(float)Math.Exp(
                -(Math.Abs(x)-.18f)*(Math.Abs(x)-.18f)/.010f);
            // A common anchored torso ridge is subtly varied by role.
            // The SDF preserves all original eyes, limbs, crescent, joints,
            // wearables and the author-established external silhouettes.
            float shoulder=(float)Math.Exp(-(
                (y-.29f)*(y-.29f)/.034f+
                (Math.Abs(x)-.12f)*(Math.Abs(x)-.12f)/.020f+
                (z+.04f)*(z+.04f)/.055f));
            float waist=(float)Math.Exp(-(
                (y+.09f)*(y+.09f)/.042f+z*z/.085f));
            float detail=0f;
            switch(kind)
            {
                case Enemy.PartedStriker:
                    detail=.012f*torso*flank*
                        (float)Math.Cos(11f*z+3.3f*y)+
                        .005f*shoulder*(float)Math.Cos(x*8.2f);
                    break;
                case Enemy.SeamCastigator:
                    detail=.014f*crown*(float)Math.Cos(14f*x)+
                        .0035f*shoulder*(float)Math.Cos(z*9f);
                    break;
                case Enemy.AnchorWrecker:
                    detail=-.020f*torso*(1f-.4f*flank)-
                        .006f*shoulder-.003f*waist;
                    break;
                case Enemy.AfterechoSeer:
                    detail=.012f*crown*(float)Math.Cos(12f*z+8f*x)+
                        .004f*shoulder*(float)Math.Sin(z*7.5f);
                    break;
                case Enemy.CampWitness:
                    detail=.011f*torso*(float)Math.Cos(12f*y-6f*z)+
                        .004f*waist*(float)Math.Cos(x*6f);
                    break;
            }
            return field+detail;
        }

        public static int MaterialSlot(Enemy kind,float x,float y,float z)
        {
            float ax=Math.Abs(x);
            if(IsAvarin(kind))
            {
                if(y<-.67f)return 2;
                return y>.455f || (ax>.255f&&y<-.20f&&y>-.37f)?0:1;
            }
            bool s=kind==Enemy.Seamstalker;
            // Separate smoothly contoured corneal shells now supply the actual
            // eyes; hard per-triangle material patches looked jagged.
            if(y<-.713f)return 2;
            if(y<-.65f || y>(s?.33f:.267f) && z<.52f ||
               !s && z<-.80f || s&&z>.75f&&y<-.62f)return 1;
            return 0;
        }

        // Two strongest weights, normalized. Each limb blends across its
        // actual hip and knee region; head and tail remain attached to skin.
        public readonly struct Skin
        {
            public readonly int A,B;
            public readonly float WeightA;
            public Skin(int a,int b,float w){A=a;B=b;WeightA=Limit(w,0,1);}
        }
        public static Skin Weights(Enemy kind,float x,float y,float z)
        {
            float ax=Math.Abs(x);
            if(IsAvarin(kind))
            {
                if(y>.37f)return new Skin(1,0,Limit((y-.37f)/.20f,0,1));
                if(ax>.18f && y>-.36f)
                {
                    int arm=x<0?2:3,elbow=x<0?6:7;
                    float influence=Limit((ax-.18f)/.135f,0,1);
                    // A soft upper/forearm transition with the original
                    // shoulder joint retained for the preserved equipment.
                    if(kind!=Enemy.RiftForager && y<.045f && influence>.48f)
                        return new Skin(elbow,arm,Limit((.045f-y)/.20f,0,1)*influence);
                    return new Skin(arm,0,influence);
                }
                if(y<-.23f)
                {
                    int leg=x<0?4:5,knee=x<0?8:9;
                    if(kind!=Enemy.RiftForager && y<-.43f)
                        return new Skin(knee,leg,Limit((-.43f-y)/.20f,0,1));
                    return new Skin(leg,0,Limit((-y-.23f)/.24f,0,1));
                }
                return new Skin(0,0,1);
            }
            float rootY=kind==Enemy.Seamstalker?-.075f:-.145f;
            float kneeY=kind==Enemy.Seamstalker?-.22f:-.30f;
            if(y<rootY && ax>.23f)
            {
                int pair=z>.16f?0:z<-.26f?2:1;
                int limb=(x<0?0:3)+pair;
                int hip=3+limb*2,knee=hip+1;
                if(y<kneeY)return new Skin(knee,hip,Limit((kneeY-y)/.22f,0,1));
                return new Skin(hip,0,Limit((rootY-y)/(rootY-kneeY),0,1));
            }
            if(z>.42f)return new Skin(1,0,Limit((z-.42f)/.28f,0,1));
            if(z<-.70f)return new Skin(2,0,Limit((-z-.70f)/.25f,0,1));
            return new Skin(0,0,1);
        }
        public static int BoneCount(Enemy kind)=>IsAvarin(kind)?(kind==Enemy.RiftForager?6:10):15;
        // Runtime instances reuse immutable generated source data, not Unity
        // meshes (scene ownership still destroys each actual uploaded mesh).
        private static readonly Lazy<Surface>[] TacticalCache={
            new Lazy<Surface>(()=>Generate(Enemy.Seamstalker,.045f)),
            new Lazy<Surface>(()=>Generate(Enemy.Sillrunner,.045f)),
            new Lazy<Surface>(()=>Generate(Enemy.RiftForager,.038f)),
            new Lazy<Surface>(()=>Generate(Enemy.PartedStriker,.038f)),
            new Lazy<Surface>(()=>Generate(Enemy.SeamCastigator,.038f)),
            new Lazy<Surface>(()=>Generate(Enemy.AnchorWrecker,.038f)),
            new Lazy<Surface>(()=>Generate(Enemy.AfterechoSeer,.038f)),
            new Lazy<Surface>(()=>Generate(Enemy.CampWitness,.038f))};
        public static Surface Tactical(Enemy kind)=>TacticalCache[(int)kind].Value;

        // Smooth fitted corneal surfaces: two actual closed shells per
        // wildlife species. Unlike centroid-colored eyes these have a
        // continuous outlined oval with thickness and geometric normals.
        private static readonly Lazy<Surface>[] EyesCache={
            new Lazy<Surface>(()=>GenerateEyes(Enemy.Seamstalker)),
            new Lazy<Surface>(()=>GenerateEyes(Enemy.Sillrunner))};
        public static Surface EyeShells(Enemy kind)
        {
            if(IsAvarin(kind))throw new ArgumentOutOfRangeException(nameof(kind));
            return EyesCache[(int)kind].Value;
        }
        private static Surface GenerateEyes(Enemy kind)
        {
            bool stalker=kind==Enemy.Seamstalker;
            var m=new Surface();
            const int rings=5,segments=32,layerSize=1+rings*segments;
            foreach(int side in new[]{-1,1})
            {
                int start=m.Vertices.Count;
                float cy=stalker?.236f:.152f,cz=stalker?.782f:.744f;
                float ry=stalker?.032f:.035f,rz=stalker?.085f:.053f;
                float rake=stalker?.32f:-.12f;
                void Add(float r,float a,bool rear)
                {
                    float dy=ry*r*(float)Math.Sin(a),dz=rz*r*(float)Math.Cos(a);
                    float y=cy+dy+dz*rake,z=cz+dz;
                    float lo=0f,hi=.75f;
                    if(Field(kind,lo,y,z)>=0f || Field(kind,hi,y,z)<=0f)
                        throw new InvalidOperationException("Wildlife eye fit outside head domain");
                    for(int i=0;i<20;i++)
                    {
                        float mid=(lo+hi)*.5f;
                        if(Field(kind,mid,y,z)<0f)lo=mid;else hi=mid;
                    }
                    float shell=rear?-.009f:.003f+.013f*(1f-r*r);
                    m.Vertices.Add(new[]{side*(hi+shell),y,z});
                    m.UVs.Add(new[]{.5f+.5f*r*(float)Math.Cos(a),.5f+.5f*r*(float)Math.Sin(a)});
                    m.Normals.Add(new float[3]);
                }
                int Index(int layer,int ring,int i)
                    =>start+layer*layerSize+(ring==0?0:1+(ring-1)*segments+(i%segments));
                void Face(int a,int b,int c,bool reverse,int slot)
                {
                    m.Indices[slot].Add(a);
                    m.Indices[slot].Add(reverse?c:b);
                    m.Indices[slot].Add(reverse?b:c);
                }
                for(int layer=0;layer<2;layer++)
                {
                    Add(0,0,layer==1);
                    for(int r=1;r<=rings;r++)
                    for(int j=0;j<segments;j++)
                        Add((float)r/rings,(float)(2*Math.PI*j/segments),layer==1);
                    bool reverse=(side>0)^(layer==1);
                    for(int j=0;j<segments;j++)
                    {
                        Face(Index(layer,0,0),Index(layer,1,j),Index(layer,1,j+1),reverse,2);
                        for(int r=1;r<rings;r++)
                        {
                            int a=Index(layer,r,j),b=Index(layer,r+1,j),
                                c=Index(layer,r+1,j+1),d=Index(layer,r,j+1);
                            int slot=r==rings-1?1:2;
                            Face(a,b,c,reverse,slot);Face(a,c,d,reverse,slot);
                        }
                    }
                }
                for(int j=0;j<segments;j++)
                {
                    int a=Index(0,rings,j),b=Index(0,rings,j+1);
                    int c=Index(1,rings,j+1),d=Index(1,rings,j);
                    Face(b,a,d,side>0,1);Face(b,d,c,side>0,1);
                }
            }
            foreach(var tris in m.Indices)
            for(int i=0;i<tris.Count;i+=3)
            {
                var a=m.Vertices[tris[i]];var b=m.Vertices[tris[i+1]];var c=m.Vertices[tris[i+2]];
                float ux=b[0]-a[0],uy=b[1]-a[1],uz=b[2]-a[2];
                float vx=c[0]-a[0],vy=c[1]-a[1],vz=c[2]-a[2];
                float nx=uy*vz-uz*vy,ny=uz*vx-ux*vz,nz=ux*vy-uy*vx;
                for(int k=0;k<3;k++)
                {
                    var n=m.Normals[tris[i+k]];n[0]+=nx;n[1]+=ny;n[2]+=nz;
                }
            }
            foreach(var n in m.Normals)
            {
                float len=Length(n[0],n[1],n[2]);
                if(len<1e-9f)throw new InvalidOperationException("Degenerate eye shell");
                n[0]/=len;n[1]/=len;n[2]/=len;
            }
            return m;
        }

        private static readonly int[,] Tetrahedra = {
            {0,5,1,6},{0,1,2,6},{0,2,3,6},
            {0,3,7,6},{0,7,4,6},{0,4,5,6}
        };
        private static readonly int[,] CornerOffsets = {
            {0,0,0},{1,0,0},{1,1,0},{0,1,0},
            {0,0,1},{1,0,1},{1,1,1},{0,1,1}
        };

        /// <summary>
        /// Shared-edge marching tetrahedra, gradient normals, indexed 3D
        /// triangles, coherent UVs and source body/skin material regions.
        /// Topology has zero disjoint arm/leg primitive seams by construction.
        /// </summary>
        public static Surface Generate(Enemy kind,float step=.045f)
        {
            if(step<.030f || step>.075f || float.IsNaN(step) ||
                float.IsInfinity(step))
                throw new ArgumentOutOfRangeException(nameof(step));
            if(!Enum.IsDefined(typeof(Enemy),kind))throw new ArgumentOutOfRangeException(nameof(kind));
            bool forager=IsAvarin(kind);
            float minX=forager?-.55f:-.87f,minY=-.84f,minZ=forager?-.48f:-1.55f;
            float maxX=forager?.55f:.87f,maxY=forager?.94f:.73f,maxZ=forager?.53f:1.30f;
            int nx=(int)Math.Ceiling((maxX-minX)/step)+1;
            int ny=(int)Math.Ceiling((maxY-minY)/step)+1;
            int nz=(int)Math.Ceiling((maxZ-minZ)/step)+1;
            int strideZ=nx*ny;
            int total=nx*ny*nz;
            var values=new float[total];
            int Id(int x,int y,int z)=>x+nx*(y+ny*z);
            for(int z=0;z<nz;z++)
            for(int y=0;y<ny;y++)
            for(int x=0;x<nx;x++)
                values[Id(x,y,z)]=Field(kind,
                    minX+x*step,minY+y*step,minZ+z*step);

            var mesh=new Surface();
            var edges=new Dictionary<ulong,int>();
            int[] cubeIds=new int[8];
            float[] cubeValues=new float[8];

            int Edge(int idA,int idB,float valueA,float valueB)
            {
                int a=Math.Min(idA,idB),b=Math.Max(idA,idB);
                ulong key=((ulong)(uint)a<<32)|(uint)b;
                if(edges.TryGetValue(key,out int existing))return existing;
                float fraction=Limit(valueA/(valueA-valueB),.0001f,.9999f);
                int ax=idA%nx, ay=(idA/nx)%ny, az=idA/strideZ;
                int bx=idB%nx, by=(idB/nx)%ny, bz=idB/strideZ;
                float px=minX+Mix(ax,bx,fraction)*step;
                float py=minY+Mix(ay,by,fraction)*step;
                float pz=minZ+Mix(az,bz,fraction)*step;
                const float epsilon=.005f;
                float gx=Field(kind,px+epsilon,py,pz)-Field(kind,px-epsilon,py,pz);
                float gy=Field(kind,px,py+epsilon,pz)-Field(kind,px,py-epsilon,pz);
                float gz=Field(kind,px,py,pz+epsilon)-Field(kind,px,py,pz-epsilon);
                float norm=Math.Max(1e-8f,Length(gx,gy,gz));
                int index=mesh.Vertices.Count;
                mesh.Vertices.Add(new[]{px,py,pz});
                mesh.Normals.Add(new[]{gx/norm,gy/norm,gz/norm});
                // Cylindrical anatomical UV parametrization suitable for
                // nonfinal fabric and skin inspection; seams await hand UVs.
                // Locally continuous planar UVs: no pole or cylindrical seam across a leg.
                mesh.UVs.Add(new[]{px*.7f+pz*.38f,py*.9f+pz*.52f});
                edges.Add(key,index);
                return index;
            }

            void Triangle(int a,int b,int c)
            {
                if(a==b||b==c||a==c)return;
                float[] p=mesh.Vertices[a],q=mesh.Vertices[b],t=mesh.Vertices[c];
                float ux=q[0]-p[0],uy=q[1]-p[1],uz=q[2]-p[2];
                float vx=t[0]-p[0],vy=t[1]-p[1],vz=t[2]-p[2];
                float cx=uy*vz-uz*vy,cy=uz*vx-ux*vz,
                    cz=ux*vy-uy*vx;
                // Surface extraction must preserve even very small lawful
                // triangles around a cell/tetra junction. The previous
                // aggressive area cull opened hundreds of boundary edges.
                // Clamped interpolation already prevents collapsed corners.
                if(cx==0f && cy==0f && cz==0f)
                    throw new InvalidOperationException(
                        "Collapsed iso-surface triangle: input field degeneracy.");
                var n=mesh.Normals[a];
                if(cx*n[0]+cy*n[1]+cz*n[2]<0)
                {
                    int swap=b;b=c;c=swap;
                }
                int slot=MaterialSlot(kind,(p[0]+q[0]+t[0])/3f,
                    (p[1]+q[1]+t[1])/3f,(p[2]+q[2]+t[2])/3f);
                var target=mesh.Indices[slot];
                target.Add(a);target.Add(b);target.Add(c);
            }

            int[] inner=new int[4],outer=new int[4];
            for(int z=0;z<nz-1;z++)
            for(int y=0;y<ny-1;y++)
            for(int x=0;x<nx-1;x++)
            {
                bool inside=false,outside=false;
                for(int corner=0;corner<8;corner++)
                {
                    int id=Id(x+CornerOffsets[corner,0],
                        y+CornerOffsets[corner,1],z+CornerOffsets[corner,2]);
                    cubeIds[corner]=id;
                    cubeValues[corner]=values[id];
                    if(values[id]<0)inside=true;else outside=true;
                }
                if(!inside||!outside)continue;
                for(int tetra=0;tetra<6;tetra++)
                {
                    int nInner=0,nOuter=0;
                    for(int v=0;v<4;v++)
                    {
                        int corner=Tetrahedra[tetra,v];
                        if(cubeValues[corner]<0)inner[nInner++]=corner;
                        else outer[nOuter++]=corner;
                    }
                    if(nInner==0||nInner==4)continue;
                    int Cut(int p,int q)=>Edge(cubeIds[p],cubeIds[q],
                        cubeValues[p],cubeValues[q]);
                    if(nInner==1)
                    {
                        Triangle(Cut(inner[0],outer[0]),
                            Cut(inner[0],outer[1]),
                            Cut(inner[0],outer[2]));
                    }
                    else if(nInner==3)
                    {
                        Triangle(Cut(outer[0],inner[0]),
                            Cut(outer[0],inner[1]),
                            Cut(outer[0],inner[2]));
                    }
                    else
                    {
                        int p=Cut(inner[0],outer[0]);
                        int q=Cut(inner[0],outer[1]);
                        int a=Cut(inner[1],outer[0]);
                        int d=Cut(inner[1],outer[1]);
                        Triangle(p,q,a);
                        Triangle(q,d,a);
                    }
                }
            }
            if(mesh.TriangleCount<2500 || mesh.Indices[0].Count==0 ||
                mesh.Indices[1].Count==0 || mesh.Indices[2].Count==0 ||
                mesh.Vertices.Count>80000)
                throw new InvalidOperationException(
                    "Anatomical surface failed minimum coherent resolution.");
            return mesh;
        }
    }
}
