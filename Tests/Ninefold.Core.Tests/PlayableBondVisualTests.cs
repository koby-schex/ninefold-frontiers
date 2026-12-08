using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Security.Cryptography;
using Ninefold.Core.Content;
using R=Ninefold.Core.Content.PlayableBondRig;
using S=Ninefold.Core.Content.PlayableBondSource;

internal static partial class Program
{
    private static IEnumerable<(string Name,Action Run)> PlayableBondVisualTests()
    {
        yield return ("The three starter unit IDs and fourth standard select only the World Five squad visuals",
            PlayableStarterMapping);
        yield return ("All packed source assets match original bytes and preserve all four complete models",
            PlayablePackedModels);
        yield return ("Actual source geometry has four/eight contact rigs, separate partners, and truly legless Vaskel",
            PlayableRigCoverage);
        yield return ("Olyra's exact protective pose correspondence preserves five membrane lobes and the independent partner",
            PlayableShelterMorph);
        yield return ("All four source-weighted rigs have bounded rest, movement, impact and defeat poses and tactical bounds",
            PlayableRigPoses);
        yield return ("Ilyth and Olyra have independent bounded living motion without rigging new contacts or lobes",
            PlayableLivingMotion);
        yield return ("Legless Riftwalker glide and Burdenbeast's independent eight-foot support are source-weighted",
            PlayableCreatureMotionProfiles);
        yield return ("Each bonded species has distinct bounded source-body lag without invented locomotor limbs",
            PlayableMotionLag214);
        yield return ("Four bond performance profiles preserve the original impact timing and zero neutral rest",
            BondCombatPerformance229);
        yield return ("Live Vaskel and Tervan sculpt finishing adds bounded real vertex relief without changing canon parts",
            PlayableSculptedGeometry);
        yield return ("Source sculpt relief tapers into anatomical attachment regions without changing partner parts",
            PlayableSculptAttachmentTapers);
        yield return ("Vaskel and Tervan show distinct bounded primary volumes at actual source coordinates",
            PlayableCreaturePrimaryVolume);
        yield return ("Ilyth and Olyra source anatomical relief stays isolated from membranes, contacts and partner",
            PlayableExpandedWorldFiveRelief);
        yield return ("World Five quality-pass anatomy keeps discernible primary planes and immutable protected pieces",
            PlayableQuality211);
        yield return ("World Five structural pass retains legless Vaskel, eight-support Tervan and protected existing source attachments",
            PlayableStructural212);
        yield return ("World Five source sculpt load planes are finite, local and never modify protected anatomy",
            PlayableSourceLoadPlanes237);
        yield return ("All four companion source anatomies receive bounded secondary volumes without affecting protected rigs",
            PlayableRosterSilhouette238);
    }
    private static string BondRoot(string model)
        =>Path.Combine(Directory.GetParent(Directory.GetParent(StriderRoot()).FullName).FullName,
            "Assets","Ninefold","Resources","WorldFiveBondModels",model);
    private static S.Model BondModel(R.Bond kind,bool shelter=false)
    {
        string root=BondRoot(kind.ToString());
        var surfaces=S.ReadMaterials(File.ReadLines(Path.Combine(root,kind+".mtl.bytes")),
            p=>File.Exists(Path.Combine(root,p+".bytes")));
        return S.ReadMesh(File.ReadLines(Path.Combine(root,
            (shelter?"LivingVeilProtective":kind.ToString())+".obj.bytes")),surfaces);
    }
    private static readonly Lazy<S.Model>[] BondModels=Enumerable.Range(0,4)
        .Select(i=>new Lazy<S.Model>(()=>BondModel((R.Bond)i))).ToArray();

    private static void PlayableStarterMapping()
    {
        var catalog=WorldFiveTutorialWildlifeV1.Create();
        Equal(3,catalog.StarterUnits.Count);
        string[] names={"fixture-a-1","fixture-a-2","fixture-a-3","fixture-a-4"};
        foreach(string id in catalog.StarterUnits)Equal(true,names.Take(3).Contains(id));
        for(int i=0;i<names.Length;i++)
        {
            Equal(true,R.TrySelect(WorldFiveOpeningTenPrototype.MissionIds[0],names[i],true,out var b));
            Equal((R.Bond)i,b);
            Equal(true,R.TrySelect(WorldFiveStorySequence.FirstCampaignMissionId,names[i],true,out _));
            Equal(false,R.TrySelect("fixture-opening",names[i],true,out _));
            Equal(false,R.TrySelect(WorldFiveOpeningTenPrototype.MissionIds[0],names[i],false,out _));
        }
        Equal(false,R.TrySelect(WorldFiveOpeningTenPrototype.MissionIds[0],"fixture-a-5",true,out _));
        Equal(false,R.TrySelect(WorldFiveOpeningTenPrototype.MissionIds[0],"fixture-npc",false,out _));
        Equal(false,R.TrySelect("w5-story-999",names[0],true,out _));
    }

    private static void PlayablePackedModels()
    {
        string root=Directory.GetParent(StriderRoot()).FullName;
        int[] vertices={40646,47136,30030,35854};
        int[] faces={80556,93768,59720,70968};
        int[] parts={184,126,85,185};
        for(int i=0;i<4;i++)
        {
            string key=((R.Bond)i).ToString(),packed=BondRoot(key);
            foreach(string file in Directory.EnumerateFiles(Path.Combine(root,key),"*",SearchOption.AllDirectories))
            {
                string ext=Path.GetExtension(file);
                if(ext!=".obj"&&ext!=".mtl"&&ext!=".png")continue;
                string relative=Path.GetRelativePath(Path.Combine(root,key),file);
                if(ext==".png"&&!relative.StartsWith("Textures"+Path.DirectorySeparatorChar,StringComparison.Ordinal))continue;
                string copy=Path.Combine(packed,relative+".bytes");
                if(!File.Exists(copy)||!SHA256.HashData(File.ReadAllBytes(copy)).SequenceEqual(SHA256.HashData(File.ReadAllBytes(file))))
                    throw new Exception("Stale runtime source asset: "+key+"/"+relative);
            }
            var m=BondModels[i].Value;
            Equal(vertices[i],m.SourceVertices);Equal(faces[i],m.Triangles);Equal(parts[i],m.Parts);
            Equal(m.Triangles*3,m.Sections.Sum(s=>s.Indices.Count));
            if(m.Sections.Count<8||m.Sections.Count>38)throw new Exception("Draw packet batching invalid.");
            Console.WriteLine("INFO "+key+" "+m.Parts+" source parts, "+m.Triangles+
                " triangles, "+m.Sections.Count+" batched sections.");
        }
    }
    private static void PlayableRigCoverage()
    {
        foreach(R.Bond kind in Enum.GetValues(typeof(R.Bond)))
        {
            var model=BondModels[(int)kind].Value;
            var plan=R.Build(kind,model);
            var names=model.Sections.SelectMany(s=>s.SourceParts).Distinct().ToArray();
            var coverage=new HashSet<int>();
            int limbs=R.Limbs(kind);
            Equal(kind==R.Bond.GreatStrider?4:kind==R.Bond.Burdenbeast?8:0,limbs);
            if(!names.Contains("Avarin_Head")||!names.Any(n=>n.StartsWith("Avarin_Crescent",StringComparison.Ordinal)))
                throw new Exception(kind+" lost original Avarin partner.");
            if(kind==R.Bond.Riftwalker)
            {
                if(names.Any(n=>n.StartsWith("Vaskel_",StringComparison.Ordinal)&&
                    new[]{"Limb","Leg","Foot","Contact","Ankle","WaistWeb"}.Any(n.Contains)))
                    throw new Exception("Legless Vaskel regressed.");
                float minimum=model.Sections.SelectMany(s=>s.Vertices.Select((p,i)=>
                    new{p,name=s.SourceParts[i]})).Where(x=>x.name.StartsWith("Vaskel_",StringComparison.Ordinal))
                    .Min(x=>x.p[1]);
                if(minimum<=.4f)throw new Exception("Vaskel ground clearance lost.");
            }
            foreach(var s in model.Sections)
            for(int i=0;i<s.Vertices.Count;i++)
            {
                var p=R.V(s.Vertices[i]);var w=R.Skin(plan,s.SourceParts[i],p);
                if(w.A<0||w.B<0||w.A>=plan.Pivots.Length||w.B>=plan.Pivots.Length||
                    w.W<0||w.W>1||float.IsNaN(w.W))
                    throw new Exception("Invalid actual source influence");
                if(w.W>.001f)coverage.Add(w.A);
                if(w.W<.999f)coverage.Add(w.B);
                int l=R.LimbIndex(kind,s.SourceParts[i]);
                if(l>=0&&R.IsContact(s.SourceParts[i]))
                {Equal(R.FirstLimb+3*l+2,w.A);Equal(1f,w.W);}
                if(kind==R.Bond.GreatStrider&&R.IsPartnerPart(s.SourceParts[i]))
                    Equal(R.Partner,w.A);
            }
            Equal(true,coverage.Contains(R.Body));
            Equal(true,coverage.Contains(R.Partner));
            for(int l=0;l<limbs;l++)
                for(int j=0;j<3;j++)Equal(true,coverage.Contains(R.FirstLimb+l*3+j));
            if(kind!=R.Bond.GreatStrider)
            {
                Equal(true,coverage.Contains(R.PartnerHead));
                Equal(true,coverage.Contains(R.LeftLeg));Equal(true,coverage.Contains(R.RightLeg));
                Equal(true,coverage.Contains(R.LeftArm));Equal(true,coverage.Contains(R.RightArm));
            }
            if(kind==R.Bond.Riftwalker)Equal(true,coverage.Contains(R.Tail));
        }
    }

    private static void PlayableShelterMorph()
    {
        var rest=BondModels[(int)R.Bond.LivingVeil].Value;
        var shelter=BondModel(R.Bond.LivingVeil,true);
        S.ValidateCorrespondence(rest,shelter);
        Equal(5,rest.Sections.SelectMany(s=>s.SourceParts).Distinct()
            .Count(s=>s.StartsWith("Olyra_Lobe_",StringComparison.Ordinal)));
        int moved=0;
        foreach(var s in rest.Sections)
        for(int i=0;i<s.Vertices.Count;i++)
        {
            var p=R.V(s.Vertices[i]);
            var q=R.ProtectiveVertex(s.SourceParts[i],p,R.V(shelter.RawVertices[s.SourceIndices[i]]));
            if(!R.IsOlyra(s.SourceParts[i]))Equal(p,q);
            else if(Vector3.Distance(p,q)>.10f)moved++;
        }
        if(moved<1000)throw new Exception("Protective shape is not real source deformation.");
        Equal(0f,R.Shelter(0,true));Equal(1f,R.Shelter(.5f,true));
        Equal(0f,R.Shelter(1,true));Equal(0f,R.Shelter(.5f,false));
        bool failed=false;
        try{S.ValidateCorrespondence(rest,BondModels[0].Value);}
        catch(InvalidDataException){failed=true;}
        Equal(true,failed);
    }

    private static void PlayableMotionLag214()
    {
        var motion=new HashSet<string>(StringComparer.Ordinal);
        foreach(R.Bond kind in Enum.GetValues(typeof(R.Bond)))
        {
            var plan=R.Build(kind,BondModels[(int)kind].Value);
            var idle=R.Pose(plan,R.Body,0f,0f,0f,0f,0f,0f);
            Equal(Vector3.Zero,idle.Translation);Equal(Vector3.Zero,idle.Euler);
            var body=R.Pose(plan,R.Body,.34f,1f,.45f,.2f,0f,.1f);
            if(!float.IsFinite(body.Euler.LengthSquared()) ||
               body.Euler.Length()>40f)
                throw new Exception(kind+" unbounded delayed body movement");
            motion.Add(body.Euler.X.ToString("R")+":"+
                body.Euler.Z.ToString("R"));
        }
        if(motion.Count!=4)
            throw new Exception("Species motion lag collapsed into cloned body profiles.");
        var rift=R.Build(R.Bond.Riftwalker,BondModels[(int)R.Bond.Riftwalker].Value);
        Equal(0,R.Limbs(R.Bond.Riftwalker));
        var tail=R.Pose(rift,R.Tail,.34f,1f,.4f,.1f,0f,0f);
        var torso=R.Pose(rift,R.Body,.34f,1f,.4f,.1f,0f,0f);
        if(Math.Abs(tail.Euler.Y-torso.Euler.Y)<.5f)
            throw new Exception("Vaskel counterweight must trail torso independently.");
    }

    private static void PlayableCreatureMotionProfiles()
    {
        var rift=R.Build(R.Bond.Riftwalker,BondModels[(int)R.Bond.Riftwalker].Value);
        var burden=R.Build(R.Bond.Burdenbeast,BondModels[(int)R.Bond.Burdenbeast].Value);
        Equal(0,R.Limbs(R.Bond.Riftwalker));
        Equal(R.FirstLimb,rift.Pivots.Length);
        Equal(8,R.Limbs(R.Bond.Burdenbeast));
        Equal(R.FirstLimb+24,burden.Pivots.Length);

        // The creature's body actually moves in flight; no ground-contact
        // joint is manufactured by procedural animation.
        var hovering=R.Pose(rift,R.Body,.21f,1f,.4f,.1f,0f,.3f);
        var counterweight=R.Pose(rift,R.Tail,.21f,1f,.4f,.1f,0f,.3f);
        if(hovering.Translation.Y==0 || counterweight.Euler.Y==0)
            throw new Exception("Legless Vaskel must have independent hover/counterweight motion.");
        Equal(Vector3.Zero,R.Pose(rift,R.Body,0f,0,0,0,0,0).Translation);

        // Eight contacts cannot lift in unison; at least one must be planted
        // during gait, and all pad offsets vanish at rest.
        float[] elevations=new float[8];
        for(int leg=0;leg<8;leg++)
        {
            int pad=R.FirstLimb+leg*3+2;
            elevations[leg]=R.Pose(burden,pad,.72f,1f,0f,0f,0f,0f).Translation.Y;
            Equal(Vector3.Zero,R.Pose(burden,pad,0f,0f,0f,0f,0f,1f).Translation);
        }
        if(!elevations.Any(h=>h>.001f)||!elevations.Any(h=>h==0))
            throw new Exception("Tervan must have staggered swing and planted support contacts.");
        var torso=R.Pose(burden,R.Body,.21f,1f,.5f,.2f,0f,.2f);
        if(torso.Translation.Y==0||torso.Euler.Z==0)
            throw new Exception("Burdenbeast heavy torso must respond without moving Core.");
    }

    private static void PlayableSculptedGeometry()
    {
        foreach(R.Bond kind in Enum.GetValues(typeof(R.Bond)))
        {
            var model=BondModels[(int)kind].Value;
            int changed=0, normalChanged=0;
            foreach(var section in model.Sections)
            for(int i=0;i<section.Vertices.Count;i++)
            {
                var part=section.SourceParts[i];
                var original=R.V(section.Vertices[i]);
                var normal=R.V(section.Normals[i]);
                var vertex=PlayableBondSculptFinish.RefinePosition(kind,part,original,normal);
                var finishNormal=PlayableBondSculptFinish.RefineNormal(kind,part,original,normal);
                float distance=Vector3.Distance(original,vertex);
                if(!float.IsFinite(vertex.LengthSquared()) ||
                   !float.IsFinite(finishNormal.LengthSquared()) ||
                   distance>.060f || finishNormal.LengthSquared()<.8f ||
                   finishNormal.LengthSquared()>1.21f)
                    throw new Exception(kind+" invalid sculpt displacement or normal");
                bool creature=kind==R.Bond.GreatStrider &&
                    (part.StartsWith("Ilyth_Torso",StringComparison.Ordinal) ||
                     part.StartsWith("Ilyth_ShortNeck",StringComparison.Ordinal) ||
                     part.StartsWith("Ilyth_Limb_",StringComparison.Ordinal)) ||
                    kind==R.Bond.LivingVeil &&
                    part.StartsWith("Olyra_Core",StringComparison.Ordinal) ||
                    kind==R.Bond.Riftwalker &&
                    (part.StartsWith("Vaskel_CrescentTorso",StringComparison.Ordinal) ||
                     part.StartsWith("Vaskel_Counterweight",StringComparison.Ordinal)) ||
                    kind==R.Bond.Burdenbeast &&
                    (part.StartsWith("Tervan_Torso",StringComparison.Ordinal) ||
                     part.StartsWith("Tervan_Limb_",StringComparison.Ordinal) ||
                     part.StartsWith("Tervan_SupportRidge_",StringComparison.Ordinal));
                if(!creature && distance!=0)
                    throw new Exception("Sculpt spilled into independent partner/gear: "+part);
                if(distance>.00025f)changed++;
                if(Vector3.Distance(normal,finishNormal)>.005f)normalChanged++;
            }
            // All four real source-backed creatures now receive measurable,
            // bounded vertex and normal finishing. Partner and gear are protected.
            int minimum=kind==R.Bond.LivingVeil?35:150;
            if(changed<minimum || normalChanged<minimum)
                throw new Exception(kind+" no measurable source geometry sculpt work applied");
        }
    }

    private static void PlayableStructural212()
    {
        var n=Vector3.UnitX;
        var crescent=new Vector3(.16f,1.12f,-.24f);
        var counterweight=new Vector3(-.10f,.80f,0f);
        var body=new Vector3(0f,1.25f,0f);
        float vortex=Vector3.Distance(crescent,
            PlayableBondSculptFinish.RefinePosition(R.Bond.Riftwalker,
                "Vaskel_CrescentTorso",crescent,n));
        float rear=Vector3.Distance(counterweight,
            PlayableBondSculptFinish.RefinePosition(R.Bond.Riftwalker,
                "Vaskel_Counterweight",counterweight,n));
        float mass=Vector3.Distance(body,
            PlayableBondSculptFinish.RefinePosition(R.Bond.Burdenbeast,
                "Tervan_Torso",body,n));
        if(vortex<.019f || rear<.005f || mass<.009f)
            throw new Exception("Vaskel / Tervan source structure lost discernible supporting volumes.");
        foreach(var value in new[]{vortex,rear,mass})
            if(value>.060f || !float.IsFinite(value))
                throw new Exception("Unbounded Vaskel / Tervan structural source refinement.");
        foreach(var kind in new[]{R.Bond.Riftwalker,R.Bond.Burdenbeast})
        foreach(var part in new[]{"Avarin_Torso","VeilHarness_Regulator",
            "Ilyth_Limb_L_Fore","Olyra_Core","Olyra_Lobe_0","Vaskel_Foot",
            "Tervan_ContactHeel_L0"})
            Equal(body,PlayableBondSculptFinish.RefinePosition(kind,part,body,n));
        Equal(0,R.Limbs(R.Bond.Riftwalker));
        Equal(8,R.Limbs(R.Bond.Burdenbeast));
    }

    private static void PlayableQuality211()
    {
        // Explicit non-silhouette comparisons complement mesh-wide
        // measurements, whose sample density can hide loss of a major plane.
        var n=Vector3.UnitX;
        var chest=new Vector3(0f,5.15f,0f);
        var core=new Vector3(0f,2.72f,0f);
        var strider=R.Bond.GreatStrider;
        var veil=R.Bond.LivingVeil;
        float chestRelief=Vector3.Distance(chest,
            PlayableBondSculptFinish.RefinePosition(strider,
                "Ilyth_Torso",chest,n));
        float coreRelief=Vector3.Distance(core,
            PlayableBondSculptFinish.RefinePosition(veil,
                "Olyra_Core",core,n));
        if(chestRelief<.018f||coreRelief<.020f)
            throw new Exception("World Five primary tissue planes were lost.");
        if(chestRelief>.060f||coreRelief>.060f)
            throw new Exception("World Five anatomical review exceeded safe bounds.");
        // The partner, field equipment, five Olyra lobes, and Ilyth's foot
        // contacts must be byte-identical at the same sample locations.
        foreach(var kind in new[]{strider,veil})
        foreach(var part in new[]{"Avarin_Torso","VeilHarness_Regulator",
            "Olyra_Lobe_0","Olyra_Lobe_4","Ilyth_Contact_Fore"})
        {
            Equal(chest,PlayableBondSculptFinish.RefinePosition(kind,part,chest,n));
            Equal(core,PlayableBondSculptFinish.RefinePosition(kind,part,core,n));
        }
    }

    private static void PlayableExpandedWorldFiveRelief()
    {
        // Measure actual source vertices, not arbitrary coordinates that
        // may lie in the taper's zero-displacement edge. Every check works
        // against exactly the packed mesh used by the Unity runtime.
        foreach(var kind in new[]{R.Bond.GreatStrider,R.Bond.LivingVeil})
        {
            var model=BondModels[(int)kind].Value;
            int modified=0;
            float maximum=0f;
            foreach(var section in model.Sections)
            for(int i=0;i<section.Vertices.Count;i++)
            {
                var name=section.SourceParts[i];
                var p=R.V(section.Vertices[i]);
                var n=R.V(section.Normals[i]);
                var after=PlayableBondSculptFinish.RefinePosition(kind,name,p,n);
                float d=Vector3.Distance(p,after);
                bool allowed=kind==R.Bond.GreatStrider &&
                    (name.StartsWith("Ilyth_Torso",StringComparison.Ordinal) ||
                     name.StartsWith("Ilyth_ShortNeck",StringComparison.Ordinal) ||
                     name.StartsWith("Ilyth_Limb_",StringComparison.Ordinal)) ||
                     kind==R.Bond.LivingVeil && name=="Olyra_Core";
                if(!allowed && d>0f)
                    throw new Exception("Sculpt crossed protected source part: "+name);
                if(d>.00025f)modified++;
                maximum=Math.Max(maximum,d);
            }
            if(modified<(kind==R.Bond.LivingVeil?35:150) || maximum<.002f)
                throw new Exception(kind+" lacked source-backed anatomical relief");
            if(maximum>.060f)
                throw new Exception(kind+" exceeded sculpt safety envelope");
        }
    }

    private static void PlayableCreaturePrimaryVolume()
    {
        var normal=Vector3.UnitX;
        var crescent=new Vector3(.16f,1.12f,-.24f);
        var support=new Vector3(1.15f,.73f,.47f);
        float vaskel=Vector3.Distance(crescent,
            PlayableBondSculptFinish.RefinePosition(R.Bond.Riftwalker,
                "Vaskel_CrescentTorso",crescent,normal));
        float tervan=Vector3.Distance(support,
            PlayableBondSculptFinish.RefinePosition(R.Bond.Burdenbeast,
                "Tervan_Limb_L2",support,normal));
        // Large-form geometry must remain visible after normal texturing,
        // unlike earlier small-only surface displacement studies.
        if(vaskel<.018f||tervan<.023f)
            throw new Exception("Primary silhouette sculpt was lost.");
        if(vaskel>.060f||tervan>.060f)
            throw new Exception("Sculpt exceeded the protected model envelope.");
        Equal(crescent,PlayableBondSculptFinish.RefinePosition(
            R.Bond.GreatStrider,"Vaskel_CrescentTorso",crescent,normal));
        Equal(support,PlayableBondSculptFinish.RefinePosition(
            R.Bond.LivingVeil,"Tervan_Limb_L2",support,normal));
    }

    private static void PlayableSculptAttachmentTapers()
    {
        var n=Vector3.UnitX;
        var rift=R.Bond.Riftwalker;
        var burden=R.Bond.Burdenbeast;
        // The starting and ending regions fade to the original mesh rather
        // than exposing sharp seams at existing tissue attachment boundaries.
        var crescentLow=new Vector3(.19f,.52f,-.3f);
        var crescentHigh=new Vector3(.19f,1.66f,-.3f);
        Equal(crescentLow,PlayableBondSculptFinish.RefinePosition(
            rift,"Vaskel_CrescentTorso",crescentLow,n));
        Equal(crescentHigh,PlayableBondSculptFinish.RefinePosition(
            rift,"Vaskel_CrescentTorso",crescentHigh,n));
        var limbFoot=new Vector3(1.1f,.19f,.5f);
        var limbRoot=new Vector3(1.1f,1.36f,.5f);
        Equal(limbFoot,PlayableBondSculptFinish.RefinePosition(
            burden,"Tervan_Limb_L2",limbFoot,n));
        Equal(limbRoot,PlayableBondSculptFinish.RefinePosition(
            burden,"Tervan_Limb_L2",limbRoot,n));
        var torsoEnd=new Vector3(.5f,1.2f,-2.72f);
        Equal(torsoEnd,PlayableBondSculptFinish.RefinePosition(
            burden,"Tervan_Torso",torsoEnd,n));
        var innerCrescent=new Vector3(.16f,1.12f,-.24f);
        var innerLimb=new Vector3(1.15f,.73f,.47f);
        if(Vector3.Distance(innerCrescent,PlayableBondSculptFinish.RefinePosition(
            rift,"Vaskel_CrescentTorso",innerCrescent,n))<.0001f ||
           Vector3.Distance(innerLimb,PlayableBondSculptFinish.RefinePosition(
            burden,"Tervan_Limb_L2",innerLimb,n))<.0001f)
            throw new Exception("Interior source tissue relief was lost.");
        // Avarin operator and fixed equipment are excluded, regardless of
        // their position inside the creature's sculpt volume.
        foreach(var kind in new[]{rift,burden})
            Equal(innerLimb,PlayableBondSculptFinish.RefinePosition(
                kind,"Avarin_Torso",innerLimb,n));
    }


    private static void BondCombatPerformance229()
    {
        var amplitudes=new HashSet<string>(StringComparer.Ordinal);
        var recoveries=new HashSet<string>(StringComparer.Ordinal);
        foreach(R.Bond kind in Enum.GetValues(typeof(R.Bond)))
        {
            var rest=WorldFiveCombatPerformance229.Bond(kind,.6f,false,false);
            if(rest.Action!=0f||rest.Hit!=0f||rest.Brace!=0f)
                throw new Exception(kind+" has spontaneous combat animation.");
            var start=WorldFiveCombatPerformance229.Bond(kind,0f,true,true);
            var brace=WorldFiveCombatPerformance229.Bond(kind,.35f,true,false);
            var impact=WorldFiveCombatPerformance229.Bond(kind,.55f,true,true);
            var follow=WorldFiveCombatPerformance229.Bond(kind,.70f,true,true);
            var end=WorldFiveCombatPerformance229.Bond(kind,1f,true,true);
            if(start.Action!=0f||start.Hit!=0f||end.Action!=0f||
               end.Hit!=0f||brace.Brace<=0f||impact.Brace<=0f||
               impact.Strike!=0f||impact.Hit!=0f||
               follow.Strike<=0f||follow.Hit<=0f)
                throw new Exception(kind+" has incorrect anticipation, 55% impact, or recovery.");
            foreach(var frame in new[]{start,brace,impact,follow,end})
                if(frame.Action<0f||frame.Action>1f||frame.Hit<0f||
                   frame.Hit>1f||frame.Strike<0f||frame.Strike>1f)
                    throw new Exception(kind+" visual movement exceeds bounded envelope.");
            amplitudes.Add(follow.Strike.ToString("R"));
            recoveries.Add(WorldFiveCombatPerformance229.Bond(
                kind,.82f,true,true).Recovery.ToString("R"));
            for(int sample=0;sample<=40;sample++)
            {
                var motion=WorldFiveCombatPerformance229.Bond(
                    kind,sample/40f,true,true);
                if(motion.Action<0f||motion.Action>1f||
                   motion.Brace<0f||motion.Brace>1f||
                   motion.Strike<0f||motion.Strike>1f||
                   motion.Recovery<0f||motion.Recovery>1f||
                   motion.Hit<0f||motion.Hit>1f)
                    throw new Exception(kind+" exceeds cosmetic motion limits.");
            }
        }
        if(amplitudes.Count!=4||recoveries.Count!=4)
            throw new Exception("Distinct creatures share cloned attack or recovery motion.");
        if(R.Limbs(R.Bond.Riftwalker)!=0||
           R.Limbs(R.Bond.Burdenbeast)!=8||
           R.Limbs(R.Bond.GreatStrider)!=4||
           R.Limbs(R.Bond.LivingVeil)!=0)
            throw new Exception("Bond performance cannot alter species anatomy.");
        try
        {
            WorldFiveCombatPerformance229.Bond(R.Bond.Riftwalker,float.NaN,true,true);
            throw new Exception("Non-finite animation timeline accepted.");
        }
        catch(ArgumentOutOfRangeException) { }
    }

    private static void PlayableRosterSilhouette238()
    {
        // New sculpt work is attached only to the already-modeled source
        // sections and the same function used for exported review meshes.
        var samples=new[]
        {
            (R.Bond.GreatStrider,"Ilyth_ShortNeck",new Vector3(0f,5.07f,.87f)),
            (R.Bond.LivingVeil,"Olyra_Core",new Vector3(0f,2.71f,0f)),
            (R.Bond.Riftwalker,"Vaskel_Counterweight",new Vector3(-.10f,.80f,.18f)),
            (R.Bond.Burdenbeast,"Tervan_SupportRidge_L0",new Vector3(0f,1.34f,0f))
        };
        foreach(var (kind,part,position) in samples)
        {
            var normal=Vector3.UnitX;
            var refined=PlayableBondSculptFinish.RefinePosition(kind,part,position,normal);
            float delta=Vector3.Distance(position,refined);
            if(!float.IsFinite(delta)||delta<.001f||delta>.060f)
                throw new Exception(kind+" lost safe sculpt depth on "+part);
            var finishedNormal=PlayableBondSculptFinish.RefineNormal(
                kind,part,position,normal);
            if(!float.IsFinite(finishedNormal.LengthSquared())||
                Math.Abs(finishedNormal.Length()-1f)>.01f)
                throw new Exception(kind+" lost valid sculpt normals on "+part);
            Equal(position,PlayableBondSculptFinish.RefinePosition(
                kind,"Avarin_Torso",position,normal));
            Equal(position,PlayableBondSculptFinish.RefinePosition(
                kind,"VeilHarness_Regulator",position,normal));
        }
        Equal(0,R.Limbs(R.Bond.Riftwalker));
        Equal(8,R.Limbs(R.Bond.Burdenbeast));
        Equal(0,R.Limbs(R.Bond.LivingVeil));
    }

    private static void PlayableSourceLoadPlanes237()
    {
        // Use in-bounds positions on the *existing* tissue sections.
        // Every displacement is applied along the supplied surface normal,
        // within the protected six-centimeter source sculpt envelope.
        var samples=new[]
        {
            (R.Bond.GreatStrider,"Ilyth_Torso",new Vector3(.31f,5.15f,.36f)),
            (R.Bond.Riftwalker,"Vaskel_CrescentTorso",new Vector3(.12f,1.10f,-.08f)),
            (R.Bond.Burdenbeast,"Tervan_Torso",new Vector3(.48f,.78f,1.10f)),
            (R.Bond.Burdenbeast,"Tervan_Limb_L2",new Vector3(1.15f,.76f,.47f))
        };
        foreach(var sample in samples)
        {
            var n=Vector3.UnitX;
            var p=PlayableBondSculptFinish.RefinePosition(
                sample.Item1,sample.Item2,sample.Item3,n);
            float delta=Vector3.Distance(sample.Item3,p);
            if(!float.IsFinite(delta)||delta<.001f||delta>.060f)
                throw new Exception("Source load plane exceeded bounds or vanished: "+sample.Item2);
            var normal=PlayableBondSculptFinish.RefineNormal(
                sample.Item1,sample.Item2,sample.Item3,n);
            if(!float.IsFinite(normal.LengthSquared())||
                normal.LengthSquared()<.99f||normal.LengthSquared()>1.01f)
                throw new Exception("Source load plane has invalid sculpt normal: "+sample.Item2);
            Equal(sample.Item3,PlayableBondSculptFinish.RefinePosition(
                sample.Item1,"Avarin_Torso",sample.Item3,n));
        }
        Equal(0,R.Limbs(R.Bond.Riftwalker));
        Equal(8,R.Limbs(R.Bond.Burdenbeast));
    }

    private static void PlayableLivingMotion()
    {
        var strider=R.Build(R.Bond.GreatStrider,BondModels[(int)R.Bond.GreatStrider].Value);
        var veil=R.Build(R.Bond.LivingVeil,BondModels[(int)R.Bond.LivingVeil].Value);
        var weight=R.Pose(strider,R.Body,.17f,1f,.75f,.15f,0f,.3f);
        var sail=R.Pose(strider,R.Mantle,.17f,1f,.35f,0f,0f,.3f);
        var floating=R.Pose(veil,R.Body,.17f,1f,.35f,.25f,0f,.6f);
        if(weight.Euler.LengthSquared()<.0001f||
            sail.Euler.LengthSquared()<.0001f ||
            floating.Translation.LengthSquared()<.0001f)
            throw new Exception("Creature-specific body/hover/sail motion was lost.");
        // Every visual offset must disappear in the neutral rest pose;
        // model position, footprint and combat outcomes remain Core-owned.
        foreach(var plan in new[]{strider,veil})
        foreach(var joint in new[]{R.Body,R.Mantle,R.Head})
        {
            var rest=R.Pose(plan,joint,0,0,0,0,0,0);
            Equal(Vector3.Zero,rest.Translation);
            Equal(Vector3.Zero,rest.Euler);
        }
        Equal(4,R.Limbs(R.Bond.GreatStrider));
        Equal(0,R.Limbs(R.Bond.LivingVeil));
        Equal(0,R.Limbs(R.Bond.Riftwalker));
        Equal(8,R.Limbs(R.Bond.Burdenbeast));
    }

    private static void PlayableRigPoses()
    {
        foreach(R.Bond kind in Enum.GetValues(typeof(R.Bond)))
        {
            var plan=R.Build(kind,BondModels[(int)kind].Value);
            var s=plan.Max-plan.Min;
            float scale=R.Fit(plan.Min,plan.Max,1.45f,1.42f);
            if(scale<=0||s.Y*scale>1.451f||Math.Max(s.X,s.Z)*scale>1.421f)
                throw new Exception("Model exceeding tactical visual budget.");
            for(int b=0;b<plan.Pivots.Length;b++)
            {
                var rest=R.Pose(plan,b,0,0,0,0,0,0);
                Equal(Vector3.Zero,rest.Translation);Equal(Vector3.Zero,rest.Euler);
                for(int i=0;i<=20;i++)
                {
                    var pose=R.Pose(plan,b,i/20f,1,.5f,.4f,.3f,.2f);
                    if(!float.IsFinite(pose.Translation.LengthSquared())||
                        !float.IsFinite(pose.Euler.LengthSquared())||
                        pose.Translation.Length()*scale>.15f||pose.Euler.Length()>45)
                        throw new Exception(kind+" unstable source-weighted pose.");
                }
                if(b>=R.FirstLimb&&(b-R.FirstLimb)%3==2)
                {
                    var idle=R.Pose(plan,b,.15f,0,0,0,0,1f);
                    Equal(Vector3.Zero,idle.Translation);Equal(Vector3.Zero,idle.Euler);
                }
            }
        }
    }
}
