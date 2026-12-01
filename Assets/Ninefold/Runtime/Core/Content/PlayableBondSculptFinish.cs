using System;
using System.Numerics;

namespace Ninefold.Core.Content
{
    /// <summary>
    /// Non-destructive sculpt-finishing pass on the exact authored mesh vertices.
    /// Only existing Vaskel/Tervan source tissue surfaces receive secondary
    /// volume definition. No anatomy, source mesh part, gameplay mesh or
    /// collision dimensions are invented. A paired operator remains untouched.
    /// Used identically by Unity runtime and offline battle-camera export.
    /// </summary>
    public static class PlayableBondSculptFinish
    {
        private static bool Starts(string source, string prefix) =>
            source != null && source.StartsWith(prefix,StringComparison.Ordinal);

        private static float Height(PlayableBondRig.Bond kind,string part,Vector3 p)
        {
            // Sculpt-scale relief, not a detail texture. Reconstructible from
            // local coordinates, independent of texture seam placement.
            // Large soft structure is already present in the locked OBJ.
            if(kind==PlayableBondRig.Bond.Riftwalker)
            {
                if(Starts(part,"Vaskel_CrescentTorso"))
                {
                    float longitudinal=p.Y*11.2f+p.Z*3.1f;
                    float fiber=MathF.Sin(p.X*22f+p.Z*8.5f+
                        .45f*MathF.Sin(longitudinal*.46f));
                    float folds=MathF.Sin(longitudinal*1.8f+p.X*5.2f);
                    return .0065f*fiber+.0045f*folds;
                }
                if(Starts(part,"Vaskel_Counterweight"))
                {
                    float flow=p.Y*14.7f-p.X*8.2f;
                    return .006f*MathF.Sin(flow)+
                        .003f*MathF.Sin(p.Z*19f+p.Y*8.7f);
                }
                return 0f;
            }
            if(kind==PlayableBondRig.Bond.Burdenbeast)
            {
                if(Starts(part,"Tervan_Torso"))
                {
                    // Broad structural bands follow the original long body,
                    // with a shallow cross-grain: not uniform random noise.
                    float length=p.Z*9.4f+p.X*1.8f;
                    return .009f*MathF.Sin(length)+
                        .0035f*MathF.Sin(p.Y*18f-p.Z*3.1f);
                }
                if(Starts(part,"Tervan_Limb_"))
                {
                    float longitudinal=p.Y*19f+p.Z*4.8f;
                    return .0055f*MathF.Sin(longitudinal)+
                        .0028f*MathF.Sin(p.X*15.3f+p.Z*9f);
                }
                if(Starts(part,"Tervan_SupportRidge_"))
                    return .0035f*MathF.Sin(p.Z*13f+p.Y*7.6f);
                return 0f;
            }
            return 0f;
        }

        public static Vector3 RefinePosition(PlayableBondRig.Bond kind,
            string sourcePart,Vector3 sourcePosition,Vector3 sourceNormal)
        {
            float magnitude=Height(kind,sourcePart,sourcePosition);
            if(magnitude==0f)return sourcePosition;
            if(sourceNormal.LengthSquared()<1e-8f)return sourcePosition;
            return sourcePosition+Vector3.Normalize(sourceNormal)*magnitude;
        }

        public static Vector3 RefineNormal(PlayableBondRig.Bond kind,
            string sourcePart,Vector3 sourcePosition,Vector3 sourceNormal)
        {
            if(Height(kind,sourcePart,sourcePosition)==0f ||
                sourceNormal.LengthSquared()<1e-8f)return sourceNormal;
            // Normal follows the displaced surface rather than keeping the
            // old smooth normal (which would flatten real silhouette relief).
            const float epsilon=.003f;
            Vector3 x=new Vector3(epsilon,0,0),
                y=new Vector3(0,epsilon,0),z=new Vector3(0,0,epsilon);
            var gradient=new Vector3(
                (Height(kind,sourcePart,sourcePosition+x)-Height(kind,sourcePart,sourcePosition-x))/(2f*epsilon),
                (Height(kind,sourcePart,sourcePosition+y)-Height(kind,sourcePart,sourcePosition-y))/(2f*epsilon),
                (Height(kind,sourcePart,sourcePosition+z)-Height(kind,sourcePart,sourcePosition-z))/(2f*epsilon));
            var normal=Vector3.Normalize(sourceNormal);
            var tangentGradient=gradient-normal*Vector3.Dot(normal,gradient);
            return Vector3.Normalize(normal-tangentGradient);
        }
    }
}
