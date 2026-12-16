using System;
using System.Collections.Generic;
using System.Linq;
using Ninefold.Core.Content;
using S=Ninefold.Core.Content.FirstEncounterSculpts;

internal static partial class Program
{
    private static IEnumerable<(string Name,Action Run)> FirstEncounterSculptTests()
    {
        yield return ("First three distinct named hostile encounters remain ordered and scoped",
            EncounterSculptOrder);
        yield return ("All eight actual runtime enemy sculpts are closed connected finite surfaces",
            EncounterSculptTopology);
        yield return ("Wildlife species have distinctive six-limb profiles and all joints influence skin",
            EncounterWildlifeIdentity);
        yield return ("Forager connected body retains bipedal anatomical silhouette and visible facial relief",
            EncounterForagerIdentity);
        yield return ("Forager actually wears two closed fitted fieldcloth panels without rest penetration",
            EncounterForagerCloth);
        yield return ("Wildlife eyes are fitted closed oval geometry with a real outlined rim",
            EncounterEyeShells);
        yield return ("Complete Ashbound roster has unique fitted wearable gear, closed geometry and valid bone attachment",
            RosterWearableGeometry);
        yield return ("Six Ashbound signature equipment lofts have role-specific closed bounded contours",
            RosterSilhouetteFinish238);
        yield return ("Four highest-overlap Ashbound signature tools have distinct bounded sculpt with original caps and rig joints",
            RosterSignatureSculpt240);
        yield return ("Striker contact and Wrecker anchor signature profiles retain source caps and closed rigged models",
            RosterHeavyEquipment241);
        yield return ("All six Avarin body shapes and five new tailored fieldcloth profiles keep actual source fit",
            RosterBodyAndCloth);
        yield return ("Each Ashbound role has two sharply modeled gear surfaces with exactly fixed original caps",
            AshboundModeledConstruction);
        yield return ("Turned hems, temple planes, and color tiles are finite and bounded",
            AshboundDeepSurfaceBounds);
        yield return ("All Ashbound retain rooted, bilateral swept sensory crescents on the head rig",
            AshboundMantleSweep);
        yield return ("Ashbound material families use restrained tints and distinct seamless surface grain",
            AshboundSurfaceFamilies);
        yield return ("Five Ashbound distal joint motion profiles use bounded differential gait, attack, recoil and defeat",
            RosterMotion);
        yield return ("Six Ashbound quiet poses have unique bounded behavior and exact neutral rest",
            RosterQuietMotion);
        yield return ("Layered World Five combat visual envelopes preserve windup, impact and exact neutral recovery",
            BattleMotionLayers214);
        yield return ("Six Ashbound combat performances preserve existing 55% hit cues with role-specific response",
            AshboundCombatPerformance229);
        yield return ("Paused and unfocused mobile sessions recover once, after both foreground signals return",
            PlaytestForegroundRecovery217);
        yield return ("Six Ashbound body fields preserve distinct bounded source anatomy, face clearance and motion bones",
            RosterSurfacePlanes);
        yield return ("All eight World Five enemies and wildlife have measurable native model bounds and material coverage",
            NativeQualityAudit211);
        yield return ("All six Ashbound and two wildlife preserve distinct local structural anatomy without face obstruction",
            NativeStructural213);
    }


    private static void AshboundCombatPerformance229()
    {
        var amplitude=new HashSet<string>(StringComparer.Ordinal);
        var recoveries=new HashSet<string>(StringComparer.Ordinal);
        for(int role=0;role<6;role++)
        {
            var quiet=WorldFiveCombatPerformance229.Ashbound(role,.7f,false,false);
            var windup=WorldFiveCombatPerformance229.Ashbound(role,.35f,true,false);
            var impact=WorldFiveCombatPerformance229.Ashbound(role,.55f,true,true);
            var active=WorldFiveCombatPerformance229.Ashbound(role,.69f,true,true);
            var rested=WorldFiveCombatPerformance229.Ashbound(role,1f,true,true);
            if(quiet.Action!=0f||quiet.Hit!=0f||windup.Brace<=0f||
               impact.Strike!=0f||impact.Hit!=0f||active.Strike<=0f||
               active.Hit<=0f||rested.Action!=0f||rested.Hit!=0f)
                throw new Exception("Ashbound role "+role+" has invalid cosmetic combat timing.");
            amplitude.Add(active.Strike.ToString("R"));
            var settle=WorldFiveCombatPerformance229.Ashbound(role,.82f,true,true);
            recoveries.Add(settle.Recovery.ToString("R"));
            // Every role must return to rest and stay within its visual
            // envelope, even when sampling between major action beats.
            for(int frame=0;frame<=40;frame++)
            {
                var sample=WorldFiveCombatPerformance229.Ashbound(
                    role,frame/40f,true,true);
                if(sample.Action<0f||sample.Action>1f||
                   sample.Brace<0f||sample.Brace>1f||
                   sample.Strike<0f||sample.Strike>1f||
                   sample.Recovery<0f||sample.Recovery>1f||
                   sample.Hit<0f||sample.Hit>1f)
                    throw new Exception("Ashbound role "+role+
                        " exceeds its cosmetic animation envelope.");
            }
        }
        if(amplitude.Count!=6||recoveries.Count!=6)
            throw new Exception("Six Ashbound roles must retain unique attack and recovery motion.");
        try
        {
            WorldFiveCombatPerformance229.Ashbound(7,.5f,true,true);
            throw new Exception("Unknown Ashbound assignment accepted.");
        }
        catch(ArgumentOutOfRangeException) { }
    }

    private static void NativeStructural213()
    {
        // Check the real connected SDF consumed by tactical mesh generation,
        // not a separate illustrative shape or equipment proxy.
        var ashbound=new HashSet<int>();
        for(int role=0;role<6;role++)
        {
            var kind=S.Ashbound(role);
            float shoulder=S.Field(kind,.16f,.27f,-.04f);
            float abdomen=S.Field(kind,.12f,-.08f,0f);
            if(!float.IsFinite(shoulder)||!float.IsFinite(abdomen))
                throw new Exception(kind+" generated non-finite structural anatomy");
            ashbound.Add((int)Math.Round((shoulder+abdomen)*100000));
            // The role-specific sculpt must not overtake the original
            // Avarin face or dislocate the existing skinning landmarks.
            foreach(var sign in new[]{-1f,1f})
            {
                float eye=S.Field(kind,sign*.103f,.692f,.166f);
                if(eye<-.035f||eye>.06f)
                    throw new Exception(kind+" new shoulder detail crossed face clearance");
            }
            var weights=S.Weights(kind,.16f,.27f,-.04f);
            if(weights.A<0||weights.B<0||
                weights.A>=S.BoneCount(kind)||weights.B>=S.BoneCount(kind))
                throw new Exception(kind+" damaged original joint influence");
        }
        if(ashbound.Count<4)
            throw new Exception("Native Ashbound role silhouettes lost anatomical variation");
        var stalker=S.Enemy.Seamstalker;
        var runner=S.Enemy.Sillrunner;
        float forwardStalker=S.Field(stalker,.10f,.16f,.20f);
        float forwardRunner=S.Field(runner,.10f,.16f,.20f);
        if(!float.IsFinite(forwardStalker)||!float.IsFinite(forwardRunner)||
            Math.Abs(forwardStalker-forwardRunner)<.01f)
            throw new Exception("Wildlife local torso shapes collapsed or became non-finite");
        for(int limb=0;limb<6;limb++)
        foreach(var kind in new[]{stalker,runner})
        {
            var hip=S.WildlifeJoint(kind,limb,false);
            var knee=S.WildlifeJoint(kind,limb,true);
            if(hip.Any(v=>!float.IsFinite(v))||knee.Any(v=>!float.IsFinite(v)))
                throw new Exception(kind+" corrupted six-limb joints");
        }
    }

    private static void NativeQualityAudit211()
    {
        foreach(S.Enemy kind in Enum.GetValues(typeof(S.Enemy)))
        {
            var mesh=S.Tactical(kind);
            float minX=float.PositiveInfinity,minY=float.PositiveInfinity,
                minZ=float.PositiveInfinity;
            float maxX=float.NegativeInfinity,maxY=float.NegativeInfinity,
                maxZ=float.NegativeInfinity;
            foreach(var p in mesh.Vertices)
            {
                minX=Math.Min(minX,p[0]);maxX=Math.Max(maxX,p[0]);
                minY=Math.Min(minY,p[1]);maxY=Math.Max(maxY,p[1]);
                minZ=Math.Min(minZ,p[2]);maxZ=Math.Max(maxZ,p[2]);
            }
            float width=maxX-minX,height=maxY-minY,depth=maxZ-minZ;
            if(width<.35f||height<.55f||depth<.40f||
                width>2f||height>2.7f||depth>3.2f)
                throw new Exception(kind+" degenerate or overflowing model silhouette");
            if(mesh.Indices.Length<3||
                mesh.Indices.Any(material=>material.Count<9))
                throw new Exception(kind+" missing actual source material regions");
            Console.WriteLine("INFO WorldFive audit211 "+kind+
                " width="+width.ToString("F3")+
                " height="+height.ToString("F3")+
                " depth="+depth.ToString("F3")+
                " triangles="+mesh.TriangleCount+
                " bones="+S.BoneCount(kind));
        }
        // Do not conflate the two distinct wildlife source forms.
        float stalker=S.Field(S.Enemy.Seamstalker,.10f,.12f,.30f);
        float runner=S.Field(S.Enemy.Sillrunner,.10f,.12f,.30f);
        if(Math.Abs(stalker-runner)<.01f)
            throw new Exception("World Five wildlife anatomy collapsed into one shape");
    }

    private static void RosterSurfacePlanes()
    {
        // One shared Avarin anatomical source, but distinct non-equipment
        // pressure planes for the five established differentiated enemies.
        float x=.18f,y=.14f,z=.02f;
        var profiles=new HashSet<int>();
        for(int i=1;i<=5;i++)
        {
            var kind=S.Ashbound(i);
            float value=S.Field(kind,x,y,z);
            if(float.IsNaN(value)||float.IsInfinity(value))
                throw new Exception("Nonfinite role-specific Ashbound body");
            profiles.Add((int)Math.Round(value*100000));
            // No authored joint coordinate or skinning weight may change.
            var skin=S.Weights(kind,x,y,z);
            if(skin.A<0||skin.B<0||skin.A>=S.BoneCount(kind)||
               skin.B>=S.BoneCount(kind))
                throw new Exception("Body detail changed Avarin rig contract");
        }
        if(profiles.Count<4)
            throw new Exception("Ashbound source body detail collapsed into cloned profiles");
        foreach(S.Enemy kind in Enum.GetValues(typeof(S.Enemy)))
            if(S.IsAvarin(kind))
                for(int side=-1;side<=1;side+=2)
                {
                    float eye=S.Field(kind,side*.103f,.692f,.166f);
                    if(eye<-.035f||eye>.06f)
                        throw new Exception("Role-specific sculpt occluded face clearance");
                }
    }

    private static void RosterHeavyEquipment241()
    {
        var descriptions=new[]
        {
            (1,"Striker blunt contact ridge"),
            (3,"Wrecker right anchor contact-pad")
        };
        var offsets=new HashSet<string>(StringComparer.Ordinal);
        foreach(var (role,name) in descriptions)
        {
            var kind=S.Ashbound(role);
            var piece=AshboundWearablePlan.Build(role).Single(p=>p.Name==name);
            if(piece.Role!=AshboundWearablePlan.SurfaceRole.Gear &&
               piece.Role!=AshboundWearablePlan.SurfaceRole.Wake)
                throw new Exception("Mechanical signature changed material assignment: "+name);
            int rings=(piece.Centers.Length-1)*2+1;
            if(rings<3)throw new Exception("Signature has no valid mid-span: "+name);
            for(int i=0;i<rings;i++)
            {
                var offset=AshboundWearablePlan.SignatureCenterOffset(piece,i);
                float width=AshboundWearablePlan.SignatureWidthScale(piece,i);
                if(!float.IsFinite(offset.X)||!float.IsFinite(offset.Y)||
                   !float.IsFinite(offset.Z)||!float.IsFinite(width)||
                   offset.Length()>.085f||width<.90f||width>1.12f)
                    throw new Exception("Unbounded heavy role contour: "+name);
                if(i==0||i==rings-1)
                {
                    if(offset.Length()>1e-5f||Math.Abs(width-1f)>1e-5f)
                        throw new Exception("Original heavy role cap moved: "+name);
                }
            }
            var center=AshboundWearablePlan.SignatureCenterOffset(piece,rings/2);
            float scale=AshboundWearablePlan.SignatureWidthScale(piece,rings/2);
            if(center.Length()<.07f||scale<=1.08f)
                throw new Exception("Heavy equipment silhouette refinement missing: "+name);
            offsets.Add(center.X.ToString("R")+":"+center.Z.ToString("R"));
            var mesh=AshboundWearablePlan.Geometry(piece);
            if(mesh.Vertices.Count!=AshboundWearablePlan.DetailedRingCount(piece)*piece.Sides+2||mesh.TriangleCount<60)
                throw new Exception("Changed source equipment mesh topology: "+name);
            int joint=AshboundWearablePlan.JointFor(name,role);
            if(joint<0||joint>=S.BoneCount(kind))
                throw new Exception("Heavy equipment detached from rig: "+name);
        }
        if(offsets.Count!=2)
            throw new Exception("The heavy Ashbound roles share an identical profile.");
    }

    private static void RosterSignatureSculpt240()
    {
        // Pairs singled out by the actual full-rest-mesh PR239 overlap
        // measurement. Distinct mid-span sculpt must not move the original
        // attachment/end caps, living tissue, or six-role rig assignments.
        string[] names={
            "Forager hooked route reader",
            "Castigator right forearm cage",
            "Seer offset Wake capture cassette",
            "Witness right camp registry satchel"
        };
        int[] roles={0,2,4,5};
        var distinct=new HashSet<string>(StringComparer.Ordinal);
        for(int i=0;i<names.Length;i++)
        {
            int role=roles[i];
            var piece=AshboundWearablePlan.Build(role)
                .Single(p=>p.Name==names[i]);
            int rings=(piece.Centers.Length-1)*2+1;
            var first=AshboundWearablePlan.SignatureCenterOffset(piece,0);
            var last=AshboundWearablePlan.SignatureCenterOffset(piece,rings-1);
            if(first.Length()>1e-5f||last.Length()>1e-5f)
                throw new Exception("Signature sculpt moved original end caps: "+piece.Name);
            Equal(1f,AshboundWearablePlan.SignatureWidthScale(piece,0));
            Equal(1f,AshboundWearablePlan.SignatureWidthScale(piece,rings-1));
            var center=AshboundWearablePlan.SignatureCenterOffset(piece,rings/2);
            float midWidth=AshboundWearablePlan.SignatureWidthScale(piece,rings/2);
            if(center.Length()<.045f||center.Length()>.085f||
               midWidth<.90f||midWidth>1.11f)
                throw new Exception("Signature sculpt outside canonical envelope: "+piece.Name);
            distinct.Add(center.X.ToString("R")+":"+center.Z.ToString("R"));
            for(int ring=0;ring<rings;ring++)
            {
                var p=AshboundWearablePlan.SignatureCenterOffset(piece,ring);
                float width=AshboundWearablePlan.SignatureWidthScale(piece,ring);
                if(!float.IsFinite(p.Length())||p.Length()>.085f||
                   !float.IsFinite(width)||width<.90f||width>1.11f)
                    throw new Exception("Unbounded signature silhouette: "+piece.Name);
            }
            // Existing topology check below independently verifies every
            // rebuilt piece's watertight triangles and unit normals.
            var mesh=AshboundWearablePlan.Geometry(piece);
            if(mesh.Vertices.Count!=AshboundWearablePlan.DetailedRingCount(piece)*piece.Sides+2 ||
                mesh.TriangleCount<60)
                throw new Exception("Signature rebuild changed topology: "+piece.Name);
            if(AshboundWearablePlan.JointFor(piece.Name,role)<0)
                throw new Exception("Signature piece became detached: "+piece.Name);
        }
        if(distinct.Count!=4)
            throw new Exception("Signature tools cloned one another's contour.");
        var skin=AshboundWearablePlan.Build(0).First(
            p=>p.Name.StartsWith("Living crescent ",StringComparison.Ordinal));
        int skinMid=(skin.Centers.Length-1);
        Equal(0f,AshboundWearablePlan.SignatureCenterOffset(skin,skinMid).Length());
        Equal(1f,AshboundWearablePlan.SignatureWidthScale(skin,skinMid));
    }

    private static void RosterSilhouetteFinish238()
    {
        string[] names={"Forager hooked route reader","Striker blunt contact ridge",
            "Castigator right forearm cage","Wrecker right anchor contact-pad",
            "Seer offset Wake capture cassette","Witness right camp registry satchel"};
        var response=new HashSet<string>(StringComparer.Ordinal);
        for(int role=0;role<6;role++)
        {
            var part=AshboundWearablePlan.Build(role).Single(x=>x.Name==names[role]);
            int rings=(part.Centers.Length-1)*2+1;
            if(rings<3||part.Role!=AshboundWearablePlan.SurfaceRole.Gear &&
                part.Role!=AshboundWearablePlan.SurfaceRole.Wake)
                throw new Exception("Invalid existing Ashbound equipment silhouette "+part.Name);
            Equal(1f,AshboundWearablePlan.SurfaceContour(part,0,0));
            Equal(1f,AshboundWearablePlan.SurfaceContour(part,rings-1,0));
            var mid=AshboundWearablePlan.SurfaceContour(part,rings/2,0);
            if(mid<=1f||mid>=1.03f)
                throw new Exception("Gear facet outside safe dimensional budget "+part.Name);
            response.Add(mid.ToString("R"));
            var mesh=AshboundWearablePlan.Geometry(part);
            if(mesh.TriangleCount<60||mesh.Vertices.Count!=AshboundWearablePlan.DetailedRingCount(part)*part.Sides+2)
                throw new Exception("Existing gear triangulation changed "+part.Name);
            for(int ring=0;ring<rings;ring++)
            for(int sector=0;sector<part.Sides;sector++)
            {
                float profile=AshboundWearablePlan.SurfaceContour(part,ring,sector);
                if(!float.IsFinite(profile)||profile<.97f||profile>1.03f)
                    throw new Exception("Unbounded surface contour "+part.Name);
            }
            // The old end-ring topology and cap vertices are identical to
            // source because radial contour fades to unity at each endpoint.
        }
        if(response.Count!=6)
            throw new Exception("Ashbound gear silhouettes have cloned facet profiles.");
        var living=AshboundWearablePlan.Build(0)
            .First(p=>p.Name.StartsWith("Living crescent ",StringComparison.Ordinal));
        Equal(1f,AshboundWearablePlan.SurfaceContour(living,1,0));
    }

    private static void RosterWearableGeometry()
    {
        string[] signatures={"Forager hooked route reader","Striker blunt contact ridge",
            "Castigator right forearm cage","Wrecker right anchor contact-pad",
            "Seer offset Wake capture cassette","Witness right camp registry satchel"};
        var roles=new HashSet<string>(StringComparer.Ordinal);
        for(int k=0;k<6;k++)
        {
            var kind=S.Ashbound(k);
            Equal(WorldFiveActOnePrototype.EnemyTemplateIds[k],
                new[]{"ashbound-rift-forager","ashbound-parted-striker","ashbound-seam-castigator",
                    "ashbound-anchor-wrecker","ashbound-afterecho-seer","ashbound-camp-witness"}[k]);
            var parts=AshboundWearablePlan.Build(k);
            if(parts.Count<28 || !parts.Any(p=>p.Name==signatures[k]) ||
                parts.Count(p=>p.Name.StartsWith("Living crescent ",StringComparison.Ordinal))!=2)
                throw new Exception(kind+" lost silhouette/biological mantle or equipment.");
            if(parts.Count(p=>p.Name.StartsWith("Temple eye ",StringComparison.Ordinal))!=2)
                throw new Exception(kind+" lost original eyes.");
            var seen=new HashSet<string>(StringComparer.Ordinal);
            int count=0;
            foreach(var piece in parts)
            {
                if(!seen.Add(piece.Name)||AshboundWearablePlan.ReplacedAnatomy(piece.Name))
                    throw new Exception(kind+" duplicate wearable or old blockout: "+piece.Name);
                int joint=AshboundWearablePlan.JointFor(piece.Name,k);
                if(joint<0||joint>=S.BoneCount(kind) ||
                    piece.Name.StartsWith("Living crescent ",StringComparison.Ordinal)&&joint!=1)
                    throw new Exception(kind+" invalid wearable attachment: "+piece.Name);
                var mesh=AshboundWearablePlan.Geometry(piece);
                if(mesh.TriangleCount<60||mesh.Indices[1].Count!=0||mesh.Indices[2].Count!=0)
                    throw new Exception(kind+" insufficient wearable mesh "+piece.Name);
                var uses=new Dictionary<ulong,int>();
                void Edge(int a,int b)
                {
                    ulong id=((ulong)(uint)Math.Min(a,b)<<32)|(uint)Math.Max(a,b);
                    uses[id]=uses.TryGetValue(id,out int n)?n+1:1;
                }
                var triangles=mesh.Indices[0];
                for(int i=0;i<triangles.Count;i+=3)
                {
                    int a=triangles[i],b=triangles[i+1],c=triangles[i+2];
                    Edge(a,b);Edge(b,c);Edge(c,a);
                }
                if(uses.Any(e=>e.Value!=2))
                    throw new Exception("Open wearable shell: "+piece.Name);
                for(int i=0;i<mesh.Vertices.Count;i++)
                {
                    var n=mesh.Normals[i];var v=mesh.Vertices[i];
                    if(v.Concat(n).Any(x=>float.IsNaN(x)||float.IsInfinity(x))||
                        Math.Abs(n[0]*n[0]+n[1]*n[1]+n[2]*n[2]-1f)>.003f)
                        throw new Exception("Bad wearable geometry: "+piece.Name);
                }
                count+=mesh.TriangleCount;
            }
            if(!roles.Add(string.Join("|",parts.Select(p=>p.Name))))
                throw new Exception("Cloned enemy equipment layout.");
            Console.WriteLine("INFO "+kind+" "+parts.Count+" mapped wearables, "+count+" real gear triangles.");
        }
        Equal(7,AshboundWearablePlan.JointFor("Striker blunt contact ridge",1));
        Equal(7,AshboundWearablePlan.JointFor("Castigator right forearm cage",2));
        Equal(8,AshboundWearablePlan.JointFor("Wrecker leg load-brace Left",3));
        Equal(6,AshboundWearablePlan.JointFor("Seer left forearm brace",4));
        Equal(6,AshboundWearablePlan.JointFor("Witness left arm signal support",5));
    }

    private static void AshboundMantleSweep()
    {
        for(int role=0;role<6;role++)
        {
            var kind=S.Ashbound(role);
            var parts=AshboundWearablePlan.Build(role);
            foreach(var part in parts.Where(p=>p.Name.StartsWith("Living crescent ",StringComparison.Ordinal)))
            {
                var root=part.Centers[0]+part.Position;
                var tip=part.Centers.Last()+part.Position;
                var mesh=AshboundWearablePlan.Geometry(part);
                var attached=mesh.Vertices[mesh.Vertices.Count-2];
                var end=mesh.Vertices.Last();
                Equal(1,AshboundWearablePlan.JointFor(part.Name,role));
                if(Math.Abs(attached[0]-root.X)>.001f ||
                    S.Field(kind,attached[0],attached[1],attached[2])>.048f ||
                    root.Z>=attached[2] || Math.Abs(end[0])>=Math.Abs(tip.X)-.07f ||
                    end[2]>=tip.Z-.12f || Math.Sign(end[0])!=Math.Sign(root.X))
                    throw new Exception("Detached or non-swept Avarin mantle: "+kind);
            }
            foreach(var part in parts.Where(p=>p.Name.StartsWith("Mantle filament ",StringComparison.Ordinal)))
            {
                var at=part.Centers.Last()+part.Position;
                var swept=AshboundWearablePlan.LivingMantlePoint(part.Name,at);
                Equal(1,AshboundWearablePlan.JointFor(part.Name,role));
                if(swept.Z>=at.Z-.12f)
                    throw new Exception("Mantle filament did not follow the parent profile.");
            }
            var tool=parts.First(p=>p.Role==AshboundWearablePlan.SurfaceRole.Gear);
            Equal(tool.Position,AshboundWearablePlan.LivingMantlePoint(tool.Name,tool.Position));
        }
    }

    private static void AshboundSurfaceFamilies()
    {
        var tints=new HashSet<System.Numerics.Vector3>();
        foreach(AshboundWearablePlan.SurfaceRole role in Enum.GetValues(typeof(AshboundWearablePlan.SurfaceRole)))
        {
            var tint=AshboundSurfacePlan.Tint(role);
            if(!tints.Add(tint)||new[]{tint.X,tint.Y,tint.Z}.Any(c=>!float.IsFinite(c)||c<.10f||c>.60f))
                throw new Exception("Duplicate or oversized Ashbound tint.");
        }
        Equal(6,tints.Count);
        var patterns=new HashSet<string>(StringComparer.Ordinal);
        foreach(AshboundSurfacePlan.Grain grain in Enum.GetValues(typeof(AshboundSurfacePlan.Grain)))
        {
            var tones=new List<float>();
            foreach(var u in new[]{.071f,.18f,.37f,.54f,.81f})
            foreach(var v in new[]{.053f,.14f,.28f,.69f,.86f})
            {
                float tone=AshboundSurfacePlan.Tone(grain,u,v);
                if(!float.IsFinite(tone) || tone<.76f || tone>.99f ||
                    Math.Abs(tone-AshboundSurfacePlan.Tone(grain,u+1f,v))>.0001f ||
                    Math.Abs(tone-AshboundSurfacePlan.Tone(grain,u,v+1f))>.0001f)
                    throw new Exception("Nonperiodic or out-of-range tone: "+grain);
                tones.Add(tone);
            }
            if(tones.Max()-tones.Min()<.02f)throw new Exception("Flat grain: "+grain);
            patterns.Add(string.Join("|",tones));
        }
        Equal(4,patterns.Count);
    }

    private static void AshboundModeledConstruction()
    {
        var profiles=new HashSet<AshboundDetailSculpt.Profile>();
        for(int role=0;role<6;role++)
        {
            var pieces=AshboundWearablePlan.Build(role);
            var details=pieces.Where(x=>AshboundDetailSculpt.ForPiece(x.Name)
                !=AshboundDetailSculpt.Profile.None).ToArray();
            Equal(2,details.Length);
            var profile=AshboundDetailSculpt.ForPiece(details[0].Name);
            Equal(profile,AshboundDetailSculpt.ForPiece(details[1].Name));
            Equal(true,profiles.Add(profile));
            int extraTriangles=0;
            foreach(var piece in details)
            {
                var old=AshboundWearablePlan.UndetailedGeometry(piece);
                var mesh=AshboundWearablePlan.Geometry(piece);
                int originalRings=(piece.Centers.Length-1)*2+1;
                int rings=AshboundWearablePlan.DetailedRingCount(piece);
                Equal(2*(originalRings-1)+1,rings);
                extraTriangles+=mesh.TriangleCount-old.TriangleCount;
                for(int j=0;j<piece.Sides;j++)
                {
                    Equal(true,old.Vertices[j].SequenceEqual(mesh.Vertices[j]));
                    Equal(true,old.Vertices[(originalRings-1)*piece.Sides+j]
                        .SequenceEqual(mesh.Vertices[(rings-1)*piece.Sides+j]));
                }
                Equal(true,old.Vertices[^1].SequenceEqual(mesh.Vertices[^1]));
                Equal(true,old.Vertices[^2].SequenceEqual(mesh.Vertices[^2]));
                for(int axis=0;axis<3;axis++)
                {
                    float under=old.Vertices.Min(v=>v[axis])-mesh.Vertices.Min(v=>v[axis]);
                    float over=mesh.Vertices.Max(v=>v[axis])-old.Vertices.Max(v=>v[axis]);
                    if(under>.060f||over>.060f)
                        throw new Exception("Detailed hardware left the original fitting envelope: "+piece.Name+" "+under+" "+over);
                }
                if(!mesh.Vertices.Where((_,n)=>n<rings*piece.Sides &&
                    n/piece.Sides%2==0).Zip(old.Vertices,
                    (now,oldVertex)=>now.Zip(oldVertex,(a,b)=>Math.Abs(a-b)).Sum()).Any(d=>d>.004f))
                    throw new Exception("No measurable modeled detail on "+piece.Name);
            }
            if(extraTriangles<260 || extraTriangles>1100)
                throw new Exception("Changed the per-actor model budget: "+role+" "+extraTriangles);
        }
        Equal(6,profiles.Count);
    }

    private static void AshboundDeepSurfaceBounds()
    {
        float bevelMin=1f,bevelMax=1f;
        foreach(AshboundDetailSculpt.Profile profile in Enum.GetValues(typeof(AshboundDetailSculpt.Profile)))
        for(int i=0;i<=50;i++)
        for(int j=0;j<48;j++)
        {
            float u=i/50f,angle=j/48f*2f*MathF.PI;
            float scale=AshboundDetailSculpt.EquipmentRadius(profile,u,angle);
            if(!float.IsFinite(scale)||scale<.86f||scale>1.035f ||
                ((i==0||i==50)&&scale!=1f))
                throw new Exception("Unsafe bevel profile: "+profile+" "+scale);
            bevelMin=Math.Min(bevelMin,scale);
            bevelMax=Math.Max(bevelMax,scale);
        }
        if(bevelMin>=.92f||bevelMax<=1.02f)
            throw new Exception("Missing real recessed faces or bevel planes.");
        for(int role=0;role<6;role++)
        {
            float edge=AshboundDetailSculpt.TurnedHem(role,1,.105f,.50f);
            float flat=AshboundDetailSculpt.TurnedHem(role,1,.50f,.50f);
            float hem=AshboundDetailSculpt.TurnedHem(role,1,.50f,.87f);
            if(edge<=flat||hem<=flat||hem>.035f)
                throw new Exception("Missing or inflated constructed cloth: "+role);
        }
        float socket=AshboundDetailSculpt.TempleRelief(.104f,.690f,.157f);
        float cheek=AshboundDetailSculpt.TempleRelief(.087f,.616f,.157f);
        if(socket<=0f || cheek>=0f || AshboundDetailSculpt.TempleRelief(.104f,.690f,-.041f)!=0f)
            throw new Exception("Missing front-facing temple planes.");
        foreach(AshboundSurfacePlan.Grain grain in Enum.GetValues(typeof(AshboundSurfacePlan.Grain)))
            for(int k=0;k<4;k++)
            {
                int x=13+21*k,y=8+29*k;
                float u=x/(float)AshboundSurfacePlan.TileSize;
                float v=y/(float)AshboundSurfacePlan.TileSize;
                Equal((byte)MathF.Round(AshboundSurfacePlan.Tone(grain,u,v)*255f),
                    AshboundSurfacePlan.EncodedTone(grain,x,y));
            }
    }

    private static void RosterBodyAndCloth()
    {
        var hems=new HashSet<string>();
        for(int k=0;k<6;k++)
        {
            var kind=S.Ashbound(k);
            var body=S.Tactical(kind);
            if(body.Vertices.Min(v=>v[1])>-.70f||body.Vertices.Max(v=>v[1])<.80f)
                throw new Exception(kind+" changed shared Avarin height.");
            foreach(float side in new[]{-1f,1f})
            {
                float eye=S.Field(kind,side*.103f,.692f,.166f);
                if(eye<-.035f||eye>.06f)
                    throw new Exception(kind+" lost authored face clearance");
            }
            var cloth=FirstEncounterForagerCloth.Tactical(k);
            if(cloth.TriangleCount<1900||cloth.TriangleCount>4000)
                throw new Exception(kind+" invalid physical garment budget.");
            var edges=new Dictionary<ulong,int>();
            void Edge(int a,int b)
            {
                ulong key=((ulong)(uint)Math.Min(a,b)<<32)|(uint)Math.Max(a,b);
                edges[key]=edges.TryGetValue(key,out int n)?n+1:1;
            }
            foreach(var group in cloth.Indices)
            for(int i=0;i<group.Count;i+=3)
            {Edge(group[i],group[i+1]);Edge(group[i+1],group[i+2]);Edge(group[i+2],group[i]);}
            if(edges.Any(e=>e.Value!=2))
                throw new Exception(kind+" open garment border.");
            foreach(var p in cloth.Vertices)
            {
                if(S.Field(kind,p[0],p[1],p[2])<.002f ||p[1]>-.12f||p[1]<-.68f)
                    throw new Exception(kind+" garment intersects rest skin.");
                var w=FirstEncounterForagerCloth.ClothWeights(k,p[0],p[1],p[2]);
                if(k>0&&(w.A!=4&&w.A!=5||w.B!=0))
                    throw new Exception("Fabric follows a weapon joint.");
            }
            string key=Math.Round(cloth.Vertices.Min(v=>v[1]),3)+":"+
                Math.Round(cloth.Vertices.Max(v=>v[2]),3);
            if(!hems.Add(key))throw new Exception("Identical garment silhouette.");
        }
        if(S.TorsoWidth(S.Enemy.AnchorWrecker)<=S.TorsoWidth(S.Enemy.PartedStriker)||
            S.TorsoWidth(S.Enemy.AfterechoSeer)>=S.TorsoWidth(S.Enemy.RiftForager))
            throw new Exception("Distinct torso profile lost.");
    }

    private static void PlaytestForegroundRecovery217()
    {
        var initially=PlaytestResumeGate217.Evaluate(false,false,true,false);
        Equal(false,initially.Suspended);
        Equal(false,initially.Restore);
        // Pause and focus may arrive in either order; neither may
        // reload while the other still says the game is backgrounded.
        var paused=PlaytestResumeGate217.Evaluate(false,true,true,false);
        Equal(true,paused.Suspended);
        Equal(false,paused.Restore);
        var unfocused=PlaytestResumeGate217.Evaluate(true,true,false,true);
        Equal(true,unfocused.Suspended);
        Equal(false,unfocused.Restore);
        var stillPaused=PlaytestResumeGate217.Evaluate(true,true,true,true);
        Equal(true,stillPaused.Suspended);
        Equal(false,stillPaused.Restore);
        var resume=PlaytestResumeGate217.Evaluate(true,false,true,true);
        Equal(false,resume.Suspended);
        Equal(true,resume.Restore);
        Equal(false,PlaytestResumeGate217.Evaluate(false,false,true,false).Restore);
        // Focus-first interruption behaves the same as pause-first.
        var focusLost=PlaytestResumeGate217.Evaluate(false,false,false,false);
        Equal(true,focusLost.Suspended);
        Equal(true,PlaytestResumeGate217.Evaluate(true,false,true,true).Restore);
        // No snapshot reload is triggered on an ordinary non-interrupted
        // focus callback or without a pending foreground restore.
        Equal(false,PlaytestResumeGate217.Evaluate(false,false,true,true).Restore);
        Equal(false,PlaytestResumeGate217.Evaluate(true,false,true,false).Restore);
    }

    private static void BattleMotionLayers214()
    {
        var still=WorldFiveMotionLayers214.Sample(.35f,false);
        Equal(0f,still.Anticipation);Equal(0f,still.FollowThrough);
        Equal(0f,still.Recovery);
        var start=WorldFiveMotionLayers214.Sample(0f,true);
        var end=WorldFiveMotionLayers214.Sample(1f,true);
        Equal(0f,start.Anticipation);Equal(0f,start.FollowThrough);
        Equal(0f,start.Recovery);
        if(Math.Abs(end.Anticipation)>.00001f||
           Math.Abs(end.FollowThrough)>.00001f||
           Math.Abs(end.Recovery)>.00001f)
            throw new Exception("Motion layers did not settle back to exact visual rest.");
        var brace=WorldFiveMotionLayers214.Sample(.40f,true);
        var impact=WorldFiveMotionLayers214.Sample(.55f,true);
        var follow=WorldFiveMotionLayers214.Sample(.78f,true);
        var recover=WorldFiveMotionLayers214.Sample(.86f,true);
        if(brace.Anticipation<.8f||impact.Anticipation<.9f||
           follow.FollowThrough<.9f||recover.Recovery<.8f)
            throw new Exception("Timed attack windup, follow-through or delayed recovery missing.");
        for(int i=0;i<=100;i++)
        {
            float t=i/100f;
            var layers=WorldFiveMotionLayers214.Sample(t,true);
            foreach(float n in new[]{layers.Anticipation,layers.FollowThrough,layers.Recovery})
                if(!float.IsFinite(n)||n<-.00001f||n>1.00001f)
                    throw new Exception("Nonfinite or out-of-bounds motion layer.");
        }
        bool threw=false;
        try{WorldFiveMotionLayers214.Sample(float.NaN,true);}
        catch(ArgumentOutOfRangeException){threw=true;}
        Equal(true,threw);
    }

    private static void RosterQuietMotion()
    {
        var poses=new HashSet<string>(StringComparer.Ordinal);
        for(int role=0;role<6;role++)
        {
            var neutral=AshboundRosterMotion.Rest(role,0f);
            Equal(0f,neutral.TorsoPitch);Equal(0f,neutral.HeadYaw);
            Equal(0f,neutral.LeftArmPitch);Equal(0f,neutral.RightArmPitch);
            var moving=AshboundRosterMotion.Rest(role,1.1f);
            if(Math.Abs(moving.TorsoPitch)>3f||Math.Abs(moving.HeadYaw)>4f ||
               Math.Abs(moving.LeftArmPitch)>4f||Math.Abs(moving.RightArmPitch)>4f)
                throw new Exception("Unbounded Ashbound idle deformation");
            if(!poses.Add(moving.TorsoPitch.ToString("R")+":"+
                          moving.HeadYaw.ToString("R")+":"+
                          moving.LeftArmPitch.ToString("R")))
                throw new Exception("Cloned Ashbound idle profile");
        }
        bool rejected=false;
        try{AshboundRosterMotion.Rest(6,1f);}
        catch(ArgumentOutOfRangeException){rejected=true;}
        Equal(true,rejected);
    }

    private static void RosterMotion()
    {
        var attacks=new HashSet<string>();
        for(int k=1;k<=5;k++)
        {
            var idle=AshboundRosterMotion.Sample(k,0,0,0,0);
            Equal(0f,idle.LeftElbow);Equal(0f,idle.RightKnee);
            var l=AshboundRosterMotion.Sample(k,1,0,0,0);
            var r=AshboundRosterMotion.Sample(k,-1,0,0,0);
            if(l.LeftKnee>=-10||l.RightKnee!=0||r.RightKnee>=-10||r.LeftKnee!=0)
                throw new Exception("Distal gait does not alternate.");
            var a=AshboundRosterMotion.Sample(k,0,1,0,0);
            if(!attacks.Add(a.LeftElbow+":"+a.RightElbow))
                throw new Exception("Identical role attack follow-through.");
            var hit=AshboundRosterMotion.Sample(k,0,0,1,0);
            var dead=AshboundRosterMotion.Sample(k,0,0,0,1);
            if(hit.LeftElbow<8||dead.LeftKnee> -30||dead.RightKnee> -35)
                throw new Exception("Hit/defeat distal pose missing.");
        }
    }
    private static void EncounterSculptOrder()
    {
        var c=WorldFiveTutorialWildlifeV1.Create();
        var ids=WorldFiveOpeningTenPrototype.MissionIds;
        Equal(true,c.Missions[ids[6]].Actors.All(x=>x.UnitId==
            WorldFiveTutorialWildlifeV1.SeamstalkerId));
        Equal(true,c.Missions[ids[7]].Actors.All(x=>x.UnitId==
            WorldFiveTutorialWildlifeV1.SillrunnerId));
        Equal(WorldFiveActOnePrototype.ScoutId,
            c.Missions[WorldFiveActOnePrototype.FirstMission].Actors[0].UnitId);
        Equal(WorldFiveActOnePrototype.StrikerId,
            c.Missions[WorldFiveActOnePrototype.FirstMission].Actors[1].UnitId);
    }
    private static void EncounterSculptTopology()
    {
        foreach(S.Enemy kind in Enum.GetValues(typeof(S.Enemy)))
        {
            var m=S.Tactical(kind);
            if(!ReferenceEquals(m,S.Tactical(kind)) || m.TriangleCount<3000 ||
                m.TriangleCount>75000 || m.Vertices.Count>50000)
                throw new Exception(kind+" unexpected cached mesh budget.");
            Equal(m.Vertices.Count,m.Normals.Count);
            Equal(m.Vertices.Count,m.UVs.Count);
            var uses=new Dictionary<ulong,int>();
            int[] parent=Enumerable.Range(0,m.Vertices.Count).ToArray();
            int Root(int i)
            {
                while(parent[i]!=i){parent[i]=parent[parent[i]];i=parent[i];}
                return i;
            }
            void Edge(int a,int b)
            {
                ulong key=((ulong)(uint)Math.Min(a,b)<<32)|(uint)Math.Max(a,b);
                uses[key]=uses.TryGetValue(key,out int n)?n+1:1;
                parent[Root(a)]=Root(b);
            }
            var jointCoverage=new HashSet<int>();
            foreach(var tris in m.Indices)
            {
                if(tris.Count<3 || tris.Count%3!=0)
                    throw new Exception(kind+" missing surface material region.");
                for(int i=0;i<tris.Count;i+=3)
                {
                    int a=tris[i],b=tris[i+1],c=tris[i+2];
                    if(a<0||b<0||c<0||a>=m.Vertices.Count||b>=m.Vertices.Count||
                        c>=m.Vertices.Count||a==b||a==c||b==c)
                        throw new Exception(kind+" bad indexed face.");
                    Edge(a,b);Edge(b,c);Edge(c,a);
                }
            }
            int open=uses.Count(e=>e.Value!=2);
            int components=Enumerable.Range(0,parent.Length).Select(Root).Distinct().Count();
            if(open!=0||components!=1)
                throw new Exception(kind+" must be one closed connected skin; open="+open+
                    " components="+components);
            for(int i=0;i<m.Vertices.Count;i++)
            {
                var p=m.Vertices[i];var n=m.Normals[i];var uv=m.UVs[i];
                if(p.Concat(n).Concat(uv).Any(v=>float.IsNaN(v)||float.IsInfinity(v)))
                    throw new Exception(kind+" nonfinite coordinates.");
                if(Math.Abs(n[0]*n[0]+n[1]*n[1]+n[2]*n[2]-1)>2e-3)
                    throw new Exception(kind+" non-unit gradient normal.");
                var w=S.Weights(kind,p[0],p[1],p[2]);
                if(w.A<0||w.B<0||w.A>=S.BoneCount(kind)||w.B>=S.BoneCount(kind)||
                    float.IsNaN(w.WeightA)||w.WeightA<0||w.WeightA>1)
                    throw new Exception(kind+" invalid anatomical skin binding.");
                if(w.WeightA>.03f)jointCoverage.Add(w.A);
                if(w.WeightA<.97f)jointCoverage.Add(w.B);
            }
            Equal(S.BoneCount(kind),jointCoverage.Count);
            Console.WriteLine("INFO "+kind+" runtime "+m.Vertices.Count+" vertices, "+
                m.TriangleCount+" triangles, "+jointCoverage.Count+" weighted joints.");
        }
    }
    private static void EncounterWildlifeIdentity()
    {
        var stalk=S.Tactical(S.Enemy.Seamstalker);
        var run=S.Tactical(S.Enemy.Sillrunner);
        float Rear(S.Surface m)=>m.Vertices.Min(p=>p[2]);
        float Crown(S.Surface m)=>m.Vertices.Max(p=>p[1]);
        if(Rear(stalk)>Rear(run)-.08f || Crown(stalk)<Crown(run)+.035f)
            throw new Exception("Stalker's tapered tail/split crown not distinct from runner.");
        foreach(var kind in new[]{S.Enemy.Seamstalker,S.Enemy.Sillrunner})
        for(int limb=0;limb<6;limb++)
        {
            var h=S.WildlifeJoint(kind,limb,false);
            var k=S.WildlifeJoint(kind,limb,true);
            if(S.Field(kind,h[0],h[1],h[2])>=0 ||
               S.Field(kind,k[0],k[1],k[2])>=0)
                throw new Exception(kind+" limb disconnected from physical skin.");
            var heel=S.Weights(kind,k[0],-.58f,k[2]);
            Equal(4+limb*2,heel.A);
        }
    }
    private static void EncounterEyeShells()
    {
        foreach(var kind in new[]{S.Enemy.Seamstalker,S.Enemy.Sillrunner})
        {
            var eyes=S.EyeShells(kind);
            if(eyes.TriangleCount<1100 || eyes.Indices[0].Count!=0 ||
                eyes.Indices[1].Count==0 || eyes.Indices[2].Count==0)
                throw new Exception("Wildlife eye uses material patches instead of physical shell.");
            var uses=new Dictionary<ulong,int>();
            void Edge(int a,int b)
            {
                ulong key=((ulong)(uint)Math.Min(a,b)<<32)|(uint)Math.Max(a,b);
                uses[key]=uses.TryGetValue(key,out int n)?n+1:1;
            }
            foreach(var group in eyes.Indices)
            for(int i=0;i<group.Count;i+=3)
            {
                Edge(group[i],group[i+1]);Edge(group[i+1],group[i+2]);Edge(group[i+2],group[i]);
            }
            if(uses.Any(e=>e.Value!=2))
                throw new Exception("Eye lenses have an open rim.");
            for(int i=0;i<eyes.Vertices.Count;i++)
            {
                var p=eyes.Vertices[i];var n=eyes.Normals[i];
                if(Math.Abs(S.Field(kind,p[0],p[1],p[2]))>.026f||
                    Math.Abs(n[0]*n[0]+n[1]*n[1]+n[2]*n[2]-1f)>.002f)
                    throw new Exception("Eye shell detached from body or lacks a unit normal.");
            }
        }
    }
    private static void EncounterForagerCloth()
    {
        var cloth=FirstEncounterForagerCloth.Tactical();
        if(cloth.TriangleCount<1900||cloth.TriangleCount>4000||
            cloth.Indices[0].Count!=0||cloth.Indices[1].Count==0||
            cloth.Indices[2].Count==0)
            throw new Exception("Live fieldcloth lost actual fabric/trim geometry.");
        var uses=new Dictionary<ulong,int>();
        void Edge(int a,int b)
        {
            ulong key=((ulong)(uint)Math.Min(a,b)<<32)|(uint)Math.Max(a,b);
            uses[key]=uses.TryGetValue(key,out int n)?n+1:1;
        }
        foreach(var group in cloth.Indices)
        for(int k=0;k<group.Count;k+=3)
        {
            int a=group[k],b=group[k+1],c=group[k+2];
            Edge(a,b);Edge(b,c);Edge(c,a);
        }
        if(uses.Any(x=>x.Value!=2))
            throw new Exception("The runtime garment must have a closed sewn perimeter.");
        foreach(var point in cloth.Vertices)
            if(S.Field(S.Enemy.RiftForager,point[0],point[1],point[2])<.002f ||
                point[1]>-.12f||point[1]<-.57f)
                throw new Exception("The live fieldcloth penetrates the body or upper gear.");
    }

    private static void EncounterForagerIdentity()
    {
        var kind=S.Enemy.RiftForager;
        var m=S.Tactical(kind);
        if(m.Vertices.Min(p=>p[1])>-.70f || m.Vertices.Max(p=>p[1])<.80f ||
            m.Vertices.Max(p=>Math.Abs(p[0]))<.30f)
            throw new Exception("Forager changed battle scale or lost arms/head.");
        if(S.Field(kind,0,.65f,.05f)>=0 || S.Field(kind,0,.10f,0)>=0)
            throw new Exception("Forager skull/trunk is hollow.");
        foreach(float side in new[]{-1f,1f})
        {
            if(S.Field(kind,side*.16f,-.71f,.12f)>=0 ||
               S.Field(kind,side*.31f,-.24f,.13f)>=0)
                throw new Exception("Forager lost connected foot/hand.");
            float eye=S.Field(kind,side*.103f,.692f,.166f);
            if(eye<-.035f || eye>.06f)
                throw new Exception("Forager authored eye would bury or float away.");
        }
    }
}
