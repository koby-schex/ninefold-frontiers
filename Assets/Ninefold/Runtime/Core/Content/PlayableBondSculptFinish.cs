using System;
using System.Numerics;

namespace Ninefold.Core.Content
{
    /// <summary>
    /// Non-destructive sculpt-finishing pass on the exact authored mesh vertices.
    /// Only existing named World Five companion tissue surfaces receive
    /// secondary volume definition. No added anatomy, source mesh part, gameplay mesh or
    /// collision dimensions are invented. A paired operator remains untouched.
    /// Used identically by Unity runtime and offline battle-camera export.
    /// </summary>
    public static class PlayableBondSculptFinish
    {
        private static bool Starts(string source, string prefix) =>
            source != null && source.StartsWith(prefix,StringComparison.Ordinal);

        private static float Smooth01(float t)
        {
            t=MathF.Max(0f,MathF.Min(1f,t));
            return t*t*(3f-2f*t);
        }

        /// <summary>
        /// Soft anatomical edge mask. Blend to original vertices at the end
        /// of each existing tissue section so surface folds do not terminate
        /// in a visible hard ridge near connections and contact pads.
        /// This mask only sculpts the originally modeled part, not a new one.
        /// </summary>
        private static float Taper(float coordinate,float begin,float end,float margin)
        {
            return Smooth01((coordinate-begin)/margin)*
                Smooth01((end-coordinate)/margin);
        }

        private static float Height(PlayableBondRig.Bond kind,string part,Vector3 p)
        {
            if(kind==PlayableBondRig.Bond.GreatStrider)
            {
                // Ilyth's existing four-legged torso, neck and limb tissues.
                // This is anatomical relief, NOT a new horn, crest, organ,
                // branded insignia or alteration of the paired Avarin.
                if(Starts(part,"Ilyth_Torso"))
                {
                    float along=Taper(p.Z,-1.03f,1.08f,.35f);
                    float section=Taper(p.Y,4.88f,5.42f,.12f);
                    float taper=along*section;
                    // Broad organic compression planes resolve at battle
                    // camera scale; cross-body modulation stays low enough
                    // to preserve the original sculpted spine and silhouette.
                    float thorax=MathF.Cos(p.Z*3.4f)*MathF.Cos(p.X*5.1f);
                    float flank=MathF.Cos(p.X*3.35f)*
                        (.65f+.35f*MathF.Cos(p.Z*2.4f));
                    float fine=MathF.Sin(p.Z*12.2f+p.X*7.4f);
                    // Local thoracic loading within the EXISTING torso.
                    // Paired mirror lobes read as muscular depth at phone
                    // scale, not an extra ridge, appendage or new landmark.
                    float chestLoad=MathF.Exp(-(
                        (p.Z-.36f)*(p.Z-.36f)*8.0f+
                        (MathF.Abs(p.X)-.31f)*(MathF.Abs(p.X)-.31f)*12f));
                    return taper*(.019f*thorax+.009f*flank+.003f*fine+
                        .004f*chestLoad);
                }
                if(Starts(part,"Ilyth_ShortNeck"))
                {
                    float mask=Taper(p.Z,.48f,1.31f,.16f);
                    float load=MathF.Cos(p.Y*4.1f-p.Z*2.3f);
                    // Existing short-neck connective tissue receives a
                    // broad central fold, not a new neck segment or crest.
                    float neckFold=MathF.Exp(-(
                        (p.Z-.87f)*(p.Z-.87f)*18f+
                        (p.Y-5.07f)*(p.Y-5.07f)*5f));
                    return mask*(.012f*MathF.Cos(p.Y*9.4f+p.X*5.2f)+
                        .006f*load+.002f*MathF.Sin(p.Z*21f)+.004f*neckFold);
                }
                if(Starts(part,"Ilyth_Limb_"))
                {
                    float mask=Taper(p.Y,.34f,5.03f,.58f);
                    float support=MathF.Cos(p.Y*3.6f+p.Z*1.1f);
                    float tether=MathF.Cos(p.Y*5.1f-p.Z*2.0f);
                    return mask*(.014f*support+.007f*tether+
                        .0028f*MathF.Sin(p.Y*12f+p.Z*6f));
                }
                return 0f;
            }
            if(kind==PlayableBondRig.Bond.LivingVeil)
            {
                // Olyra's existing central body receives soft tissue relief.
                // Five homologous translucent lobes remain source-identical,
                // including the protective blend-shape correspondence.
                if(Starts(part,"Olyra_Core"))
                {
                    float mask=Taper(p.Y,2.44f,3.00f,.095f);
                    float crown=MathF.Cos(5f*MathF.Atan2(p.X,p.Z));
                    float breath=MathF.Cos(p.Z*5.7f+p.X*3.3f);
                    // The central core gains a readable secondary pressure
                    // plane without moving any of five original membrane
                    // lobes or changing their protective correspondence.
                    float inner=MathF.Cos(p.Y*6.5f+p.X*2.2f);
                    // Strengthen the existing Olyra central tissue
                    // transition; never touch five lobe meshes or the
                    // protective correspondence blend shape.
                    float coreLoad=MathF.Exp(-(
                        (p.Y-2.71f)*(p.Y-2.71f)*27f+
                        (p.X*p.X+p.Z*p.Z)*8f));
                    return mask*(.016f*crown+.006f*breath+.007f*inner+
                        .004f*coreLoad);
                }
                return 0f;
            }
            if(kind==PlayableBondRig.Bond.Riftwalker)
            {
                if(Starts(part,"Vaskel_CrescentTorso"))
                {
                    // Two coherent directions: longitudinal tissue load and
                    // secondary curved compression. The organic banding fades
                    // into the source mesh at the contactless crescent ends.
                    float mask=Taper(p.Y,.52f,1.66f,.21f);
                    float length=p.Y*9.1f+p.Z*2.4f;
                    float saddle=MathF.Sin(length+.38f*MathF.Sin(p.X*9f));
                    float fiber=MathF.Sin(p.Z*15.1f+p.X*13f+p.Y*4.2f);
                    // A continuous anatomical ridge creates a discernible
                    // primary body plane even at the portrait tactical camera
                    // angle. It fades naturally at the crescent's ends.
                    float crest=MathF.Cos(p.X*6.2f+p.Z*2.7f);
                    float mass=.027f*crest*Smooth01(mask);
                    // Two broad crescent support fields form a continuous
                    // anatomical transition through existing torso tissue.
                    // This is not a limb, floor contact, or a new crest.
                    float medial=MathF.Exp(-(
                        (p.X-.12f)*(p.X-.12f)*7.5f+
                        (p.Z+.18f)*(p.Z+.18f)*4.0f));
                    float lateral=MathF.Exp(-(
                        (p.X+.20f)*(p.X+.20f)*5.5f+
                        (p.Z-.12f)*(p.Z-.12f)*3.7f));
                    float structure=.0075f*(medial-.65f*lateral);
                    // Broad pre-existing crescent flank depth, not a
                    // supporting limb or any new floor-contact feature.
                    float crescentLoad=MathF.Exp(-(
                        (p.Y-1.10f)*(p.Y-1.10f)*13f+
                        (p.Z+.08f)*(p.Z+.08f)*6f));
                    return mask*(.010f*saddle+.0038f*fiber+structure+
                        .004f*crescentLoad)+mass;
                }
                if(Starts(part,"Vaskel_Counterweight"))
                {
                    float mask=Taper(p.Y,.53f,1.09f,.12f);
                    float flow=p.Y*10.5f-p.X*8.2f;
                    // The existing counterweight now has one fuller
                    // directional load-bearing flank without adding any
                    // grounding appendage to legless Vaskel.
                    float flank=MathF.Cos(p.Z*10.2f-p.X*2.8f);
                    // Low-frequency biological volume variation follows the
                    // source counterweight's existing load path, and fades
                    // into the original attachment region.
                    float counterMass=MathF.Exp(-(
                        (p.X+.10f)*(p.X+.10f)*10f+
                        (p.Z-.18f)*(p.Z-.18f)*5f));
                    float balanceLoad=MathF.Exp(-(
                        (p.Y-.80f)*(p.Y-.80f)*17f+
                        (p.Z-.18f)*(p.Z-.18f)*11f));
                    return mask*(.025f*flank+.0095f*MathF.Sin(flow)+
                        .0055f*counterMass+
                        .003f*MathF.Sin(p.Z*16f+p.Y*5.9f)+
                        .0035f*balanceLoad);
                }
                return 0f;
            }
            if(kind==PlayableBondRig.Bond.Burdenbeast)
            {
                if(Starts(part,"Tervan_Torso"))
                {
                    // Clear broad muscle planes along the existing elongated
                    // torso, with fine modulation under the source materials.
                    float mask=Taper(p.Z,-2.72f,2.37f,.65f);
                    float bodyFlow=p.Z*6.1f+p.X*1.4f;
                    float strata=MathF.Sin(bodyFlow+.35f*MathF.Sin(p.Y*4.3f));
                    float fibers=MathF.Sin(p.Y*15f-p.Z*2.9f);
                    // Large, asymmetric back-to-flank volumes are more
                    // legible at battle camera scale than microtexture alone.
                    float support=MathF.Cos(p.X*3.5f)*(.6f+
                        .4f*MathF.Cos(p.Z*1.65f));
                    // Four distributed shoulder-to-body load regions on the
                    // existing elongated torso, not new plates or limbs.
                    float load=MathF.Cos(p.Z*2.3f)*
                        MathF.Exp(-p.X*p.X*1.6f);
                    // Additional paired load planes on the existing
                    // long torso, fading into the original shoulder
                    // attachments rather than changing the eight limbs.
                    float shoulderLoad=MathF.Exp(-(
                        (MathF.Abs(p.X)-.48f)*(MathF.Abs(p.X)-.48f)*6f+
                        (MathF.Abs(p.Z)-1.10f)*(MathF.Abs(p.Z)-1.10f)*2f));
                    return mask*(.029f*support+.011f*strata+
                        .007f*load+.003f*fibers+.0035f*shoulderLoad);
                }
                if(Starts(part,"Tervan_Limb_"))
                {
                    // Weight-bearing tissue is most defined at mid-limb;
                    // soften at the existing shoulder and ground-contact end.
                    float mask=Taper(p.Y,.19f,1.36f,.22f);
                    float longitudinal=p.Y*13.2f+p.Z*3.5f;
                    // Original eight muscular legs keep their exact
                    // feet/hip attachment: thicker central support bundles,
                    // rather than eight disconnected cylinders.
                    float muscle=MathF.Cos(p.Y*4.2f+p.Z*.7f);
                    // Limb-load bulge follows mid-shaft, vanishing completely
                    // at the protected shoulder joint and the contact foot.
                    float mid=MathF.Exp(-(
                        (p.Y-.78f)*(p.Y-.78f)*7f));
                    // Mid-shaft support is strongest on the existing
                    // limb tissue. Exact hip and foot margins stay zero.
                    float shaftLoad=MathF.Exp(-(
                        (p.Y-.76f)*(p.Y-.76f)*11f));
                    return mask*(.026f*muscle+.008f*MathF.Sin(longitudinal)+
                        .007f*mid+.0025f*MathF.Sin(p.X*12f+p.Z*7.8f)+
                        .003f*shaftLoad);
                }
                if(Starts(part,"Tervan_SupportRidge_"))
                {
                    float mask=Taper(p.Y,1.01f,1.67f,.16f);
                    // Old support ridge remains the same anatomical
                    // feature. A smooth local pressure plane improves its
                    // three-quarter reading without any new rib/plate.
                    float ridgeLoad=MathF.Exp(-(
                        (p.Y-1.34f)*(p.Y-1.34f)*21f+
                        p.Z*p.Z*2.5f));
                    return mask*(.015f*MathF.Cos(p.Z*4.4f)+
                        .006f*MathF.Sin(p.Z*9.3f+p.Y*5.6f)+
                        .004f*ridgeLoad);
                }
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
