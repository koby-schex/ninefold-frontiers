using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Text.Json;
using R=Ninefold.Core.Content.PlayableBondRig;
using S=Ninefold.Core.Content.PlayableBondSource;
using SculptFinish=Ninefold.Core.Content.PlayableBondSculptFinish;

internal static class Program
{
    private static string F(float x)=>x.ToString("R",CultureInfo.InvariantCulture);
    private static float[] Coordinates(Vector3 a)=>new[]{a.X,a.Y,a.Z};
    // Unity Quaternion.Euler applies local Z, then X, then Y. This
    // independent inspection transforms the exact shared rig math in the
    // same order; it does not replace native Unity deformation review.
    private static Quaternion Rotation(Vector3 e)
    {
        const float rad=MathF.PI/180f;
        return Quaternion.CreateFromAxisAngle(Vector3.UnitY,e.Y*rad)*
            Quaternion.CreateFromAxisAngle(Vector3.UnitX,e.X*rad)*
            Quaternion.CreateFromAxisAngle(Vector3.UnitZ,e.Z*rad);
    }
    private static Vector3 Move(Vector3 v,Vector3 pivot,R.BonePose pose,Quaternion q)
        =>Vector3.Transform(v-pivot,q)+pivot+pose.Translation;
    private static void Write(string dir,string label,R.Bond kind,S.Model model,S.Model shelter,
        R.Plan plan,float fit,Vector3 center,float bottom,bool active,bool protect,
        float attack=0f,float hit=0f,bool sculpt=true)
    {
        float cycle=active ? .94f : attack>0f ? .21f : hit>0f ? .65f : 0f;
        float motion=active?1f:0f;
        var poses=Enumerable.Range(0,plan.Pivots.Length).Select(i=>
            R.Pose(plan,i,cycle,motion,attack,hit,0,0)).ToArray();
        var rot=poses.Select(p=>Rotation(p.Euler)).ToArray();
        using(var output=new StreamWriter(Path.Combine(dir,label+".obj"),false,new UTF8Encoding(false)))
        {
            output.WriteLine("# Exact packed runtime source, posed by shared core rig. Not a Unity screenshot.");
            int offset=0;
            foreach(var section in model.Sections)
            {
                output.WriteLine("o "+section.Name.Replace("/","_"));
                var normals=new Vector3[section.Vertices.Count];
                for(int i=0;i<section.Vertices.Count;i++)
                {
                    string part=section.SourceParts[i];
                    Vector3 original=R.V(section.Vertices[i]),v=original,n=R.V(section.Normals[i]);
                    if(protect&&shelter!=null&&R.IsOlyra(part))
                    {
                        int source=section.SourceIndices[i];
                        v=R.ProtectiveVertex(part,original,R.V(shelter.RawVertices[source]));
                        n=R.V(shelter.RawNormals[source]);
                    }
                    // Match Unity live source vertex sculpt exactly. Skin
                    // lookup remains authored against the untouched source.
                    if(sculpt)
                    {
                        var finished=SculptFinish.RefinePosition(kind,part,v,n);
                        n=SculptFinish.RefineNormal(kind,part,v,n);
                        v=finished;
                    }
                    var w=R.Skin(plan,part,original);
                    v=Move(v,plan.Pivots[w.A],poses[w.A],rot[w.A])*w.W+
                        Move(v,plan.Pivots[w.B],poses[w.B],rot[w.B])*(1-w.W);
                    n=Vector3.Normalize(Vector3.Transform(n,rot[w.A])*w.W+
                        Vector3.Transform(n,rot[w.B])*(1-w.W));
                    v=(v-new Vector3(center.X,bottom,center.Z))*fit;
                    output.WriteLine("v "+F(v.X)+" "+F(v.Y)+" "+F(v.Z));
                    normals[i]=n;
                }
                foreach(var uv in section.UVs)output.WriteLine("vt "+F(uv[0])+" "+F(uv[1]));
                foreach(var n in normals)output.WriteLine("vn "+F(n.X)+" "+F(n.Y)+" "+F(n.Z));
                output.WriteLine("usemtl "+section.Material);
                for(int i=0;i<section.Indices.Count;i+=3)
                {
                    output.Write("f");
                    for(int c=0;c<3;c++)
                    {
                        int index=section.Indices[i+c]+offset+1;
                        output.Write(" "+index+"/"+index+"/"+index);
                    }
                    output.WriteLine();
                }
                offset+=section.Vertices.Count;
            }
        }
    }

    // Quantify the exact source geometry changes shipped to Unity. Keep the
    // visual review honest: a microtexture-only change cannot be presented as
    // a rebuilt silhouette, and operator/equipment displacement is forbidden.
    private static object SculptMetrics(R.Bond kind,S.Model model)
    {
        int modified=0, untouched=0;
        double sumSquares=0,maxDisplacement=0;
        var changedParts=new HashSet<string>(StringComparer.Ordinal);
        foreach(var section in model.Sections)
            for(int i=0;i<section.Vertices.Count;i++)
            {
                string part=section.SourceParts[i];
                Vector3 original=R.V(section.Vertices[i]);
                Vector3 normal=R.V(section.Normals[i]);
                Vector3 finished=SculptFinish.RefinePosition(kind,part,original,normal);
                double distance=Vector3.Distance(original,finished);
                if(distance>.00025)
                {
                    modified++;
                    sumSquares+=distance*distance;
                    maxDisplacement=Math.Max(maxDisplacement,distance);
                    changedParts.Add(part);
                    // Every original World Five bonded creature now has a
                    // tightly bounded anatomical finish. Only the living
                    // source parts are allowed to move, never partner/gear.
                    bool permitted=kind==R.Bond.GreatStrider &&
                        (part.StartsWith("Ilyth_Torso",StringComparison.Ordinal) ||
                         part.StartsWith("Ilyth_ShortNeck",StringComparison.Ordinal) ||
                         part.StartsWith("Ilyth_Limb_",StringComparison.Ordinal)) ||
                        kind==R.Bond.LivingVeil && part=="Olyra_Core" ||
                        kind==R.Bond.Riftwalker &&
                        (part.StartsWith("Vaskel_CrescentTorso",StringComparison.Ordinal) ||
                         part.StartsWith("Vaskel_Counterweight",StringComparison.Ordinal)) ||
                        kind==R.Bond.Burdenbeast &&
                        (part.StartsWith("Tervan_Torso",StringComparison.Ordinal) ||
                         part.StartsWith("Tervan_Limb_",StringComparison.Ordinal) ||
                         part.StartsWith("Tervan_SupportRidge_",StringComparison.Ordinal));
                    if(!permitted)
                        throw new InvalidDataException("Unauthorised source part sculpt "+kind+"/"+part);
                    if(part.StartsWith("Avarin_",StringComparison.Ordinal))
                        throw new InvalidDataException("Independent Avarin was modified: "+part);
                }
                else untouched++;
            }
        if(modified<(kind==R.Bond.LivingVeil?35:150))
            throw new InvalidDataException("No meaningful existing tissue vertices sculpted: "+kind);
        return new {model=kind.ToString(),modifiedVertices=modified,unchangedVertices=untouched,
            modifiedSourceParts=changedParts.Count,
            maximumDisplacement=maxDisplacement,
            rmsDisplacement=modified==0?0:Math.Sqrt(sumSquares/modified),
            originalAssetFilesModified=false};
    }

    // Source-model inspection is separate from the optimization metrics:
    // every actual per-section vertex is measured after the same non-destructive
    // sculpt applied to Unity's live battle and Collection meshes.
    private static object QualityAudit(R.Bond kind,S.Model model)
    {
        var parts=new SortedDictionary<string,(int count,int changed,double sum,
            double maximum,int normalsChanged)>(StringComparer.Ordinal);
        double globalMaximum=0;
        int total=0,changedTotal=0,normalTotal=0;
        foreach(var section in model.Sections)
        for(int i=0;i<section.Vertices.Count;i++)
        {
            string part=section.SourceParts[i];
            var p=R.V(section.Vertices[i]);
            var normal=R.V(section.Normals[i]);
            var after=SculptFinish.RefinePosition(kind,part,p,normal);
            var newNormal=SculptFinish.RefineNormal(kind,part,p,normal);
            double distance=Vector3.Distance(p,after);
            double angle=Vector3.Distance(normal,newNormal);
            if(!double.IsFinite(distance)||!double.IsFinite(angle)||
                distance>.060001 || newNormal.LengthSquared()<.79f ||
                newNormal.LengthSquared()>1.22f)
                throw new InvalidDataException("Unsafe actual source geometry "+kind+"/"+part);
            bool altered=distance>.00025;
            bool rotated=angle>.005;
            if(altered)changedTotal++;
            if(rotated)normalTotal++;
            total++;globalMaximum=Math.Max(globalMaximum,distance);
            parts.TryGetValue(part,out var a);
            parts[part]=(a.count+1,a.changed+(altered?1:0),
                a.sum+distance*distance,Math.Max(a.maximum,distance),
                a.normalsChanged+(rotated?1:0));
        }
        return new {model=kind.ToString(),realSourceVertices=total,
            sourceTriangles=model.Triangles,sections=model.Sections.Count,
            rigBones=R.BoneCount(kind),limbs=R.Limbs(kind),
            modifiedVertices=changedTotal,modifiedNormals=normalTotal,
            maximumDisplacement=globalMaximum,
            parts=parts.Select(k=>new {name=k.Key,sourceVertices=k.Value.count,
                modified=k.Value.changed,normalChanges=k.Value.normalsChanged,
                maximum=k.Value.maximum,
                rms=Math.Sqrt(k.Value.sum/k.Value.count)}).ToArray(),
            notes="Source-derived offline geometry inspection only; Unity visual signoff pending"};
    }

    public static int Main(string[] args)
    {
        if(args.Length!=2)throw new ArgumentException("Supply packed source directory and output directory.");
        string source=args[0],dir=args[1];Directory.CreateDirectory(dir);
        var reports=new List<object>();
        var sculptReports=new List<object>();
        var qualityReports=new List<object>();
        foreach(R.Bond kind in Enum.GetValues(typeof(R.Bond)))
        {
            string name=kind.ToString(),folder=Path.Combine(source,name);
            var surfaces=S.ReadMaterials(File.ReadLines(Path.Combine(folder,name+".mtl.bytes")),
                p=>File.Exists(Path.Combine(folder,p+".bytes")));
            var model=S.ReadMesh(File.ReadLines(Path.Combine(folder,name+".obj.bytes")),surfaces);
            var plan=R.Build(kind,model);
            sculptReports.Add(SculptMetrics(kind,model));
            qualityReports.Add(QualityAudit(kind,model));
            Vector3 min=plan.Min,max=plan.Max;
            S.Model shelter=null;
            if(kind==R.Bond.LivingVeil)
            {
                shelter=S.ReadMesh(File.ReadLines(Path.Combine(folder,"LivingVeilProtective.obj.bytes")),surfaces);
                S.ValidateCorrespondence(model,shelter);
                foreach(var section in model.Sections)
                for(int i=0;i<section.Vertices.Count;i++)
                {
                    var p=R.ProtectiveVertex(section.SourceParts[i],R.V(section.Vertices[i]),
                        R.V(shelter.RawVertices[section.SourceIndices[i]]));
                    min=Vector3.Min(min,p);max=Vector3.Max(max,p);
                }
            }
            // Same refined source extent as Unity PlayableBondBattleArt:
            // portrait-scale normalization must not crop newly surfaced
            // anatomy, and the offline art comparison must reflect live fit.
            // All four source-backed bonds now contribute sculpt bounds.
            {
                foreach(var section in model.Sections)
                for(int i=0;i<section.Vertices.Count;i++)
                {
                    var p=R.V(section.Vertices[i]);
                    var n=R.V(section.Normals[i]);
                    var finished=SculptFinish.RefinePosition(kind,
                        section.SourceParts[i],p,n);
                    min=Vector3.Min(min,finished);
                    max=Vector3.Max(max,finished);
                }
            }
            float fit=R.Fit(min,max,1.45f,1.42f);
            Vector3 center=(min+max)*.5f;
            Write(dir,name+"-rest",kind,model,shelter,plan,fit,center,min.Y,false,false);
            Write(dir,name+"-motion",kind,model,shelter,plan,fit,center,min.Y,true,false);
            if(shelter!=null)Write(dir,name+"-protective",kind,model,shelter,plan,fit,center,min.Y,false,true);
            // All four now export original/finished and impact comparisons.
            {
                // Original/finished paired mesh snapshots make actual sculpt
                // displacement visibly inspectable, without altering assets.
                Write(dir,name+"-original",kind,model,shelter,plan,fit,center,min.Y,
                    false,false,sculpt:false);
                // Real exported mesh snapshots using the same source rig and
                // materials as combat. No approval/catalog promotion.
                Write(dir,name+"-attack",kind,model,shelter,plan,fit,center,min.Y,false,false,attack:1f);
                Write(dir,name+"-impact",kind,model,shelter,plan,fit,center,min.Y,false,false,hit:1f);
            }
            reports.Add(new {name,model.SourceVertices,model.Triangles,model.Parts,
                sections=model.Sections.Count,bones=R.BoneCount(kind),companionLimbs=R.Limbs(kind),
                normalizedSize=Coordinates((max-min)*fit),fittingScale=fit});
            Console.WriteLine(name+": "+model.Triangles+" triangles / "+model.Sections.Count+" material sections.");
        }
        File.WriteAllText(Path.Combine(dir,"playable-bond-metrics.json"),
            JsonSerializer.Serialize(reports,new JsonSerializerOptions{WriteIndented=true}));
        File.WriteAllText(Path.Combine(dir,"vaskel-tervan-sculpt-metrics.json"),
            JsonSerializer.Serialize(sculptReports,new JsonSerializerOptions{WriteIndented=true}));
        File.WriteAllText(Path.Combine(dir,"worldfive-source-quality-audit211.json"),
            JsonSerializer.Serialize(qualityReports,new JsonSerializerOptions{WriteIndented=true}));
        return 0;
    }
}
