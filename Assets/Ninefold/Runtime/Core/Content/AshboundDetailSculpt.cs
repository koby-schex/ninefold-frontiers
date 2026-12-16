using System;

namespace Ninefold.Core.Content
{
    /// <summary>
    /// Local modeled surface detail on existing Ashbound rest assets. Names
    /// select a physical construction profile, never a new piece, weapon,
    /// body part, marking, rig joint, or gameplay property.
    /// </summary>
    public static class AshboundDetailSculpt
    {
        public enum Profile { None, Reader, Laminate, Cage, LoadBearing, Cassette, Registry }

        public static Profile ForPiece(string name) => name switch
        {
            "Forager hooked route reader" or "Forager shoulder capture relay" => Profile.Reader,
            "Striker right arm impact housing" or "Striker blunt contact ridge" => Profile.Laminate,
            "Castigator right forearm cage" or "Castigator rear capture spool" => Profile.Cage,
            "Wrecker right anchor contact-pad" or "Wrecker left load shoulder" => Profile.LoadBearing,
            "Seer offset Wake capture cassette" or "Seer right external capture hinge" => Profile.Cassette,
            "Witness right camp registry satchel" or "Witness left arm signal support" => Profile.Registry,
            _ => Profile.None
        };

        // Double existing spans only on two defining pieces per role.
        // All original attachment circles, caps, and unrelated mesh budgets stay.
        public static int Divisions(Profile profile)=>profile==Profile.None?1:2;

        private static float Unit(float x)=>MathF.Max(0f,MathF.Min(1f,x));
        private static float Smooth(float x)
        {
            x=Unit(x);
            return x*x*(3f-2f*x);
        }
        private static float Band(float u,float center,float width)
        {
            float x=(u-center)/width;
            return MathF.Exp(-x*x);
        }

        public static float EquipmentRadius(Profile profile,float along,float angle)
        {
            if(profile==Profile.None || along<=0f || along>=1f)return 1f;
            float fade=Smooth(along/.16f)*Smooth((1f-along)/.16f);
            // Flatten the front and side planes, with rounded chamfers
            // rather than a perfectly circular bulb or a hard-edged box.
            float section=profile switch
            {
                Profile.Reader=>2.75f, Profile.Laminate=>4.25f,
                Profile.Cage=>3.35f, Profile.LoadBearing=>4.75f,
                Profile.Cassette=>4.4f, _=>3.7f
            };
            float x=MathF.Abs(MathF.Cos(angle)),y=MathF.Abs(MathF.Sin(angle));
            float bevel=MathF.Pow(MathF.Pow(x,section)+MathF.Pow(y,section),-1f/section);
            float face=MathF.Pow(y,6f);
            float rib=profile switch
            {
                Profile.Reader=>.055f*Band(along,.34f,.075f)-.065f*Band(along,.63f,.11f)*face,
                Profile.Laminate=>.056f*(Band(along,.31f,.057f)+Band(along,.67f,.06f))
                    -.075f*Band(along,.49f,.105f)*face,
                Profile.Cage=>.062f*(Band(along,.25f,.061f)+Band(along,.72f,.063f))
                    -.086f*Band(along,.48f,.14f)*face,
                Profile.LoadBearing=>.066f*(Band(along,.20f,.066f)+Band(along,.78f,.07f))
                    -.060f*Band(along,.51f,.20f)*face,
                Profile.Cassette=>.054f*Band(along,.185f,.075f)+.050f*Band(along,.76f,.068f)
                    -.090f*Band(along,.51f,.16f)*face,
                _=>.048f*Band(along,.30f,.065f)+.044f*Band(along,.69f,.08f)
                    -.073f*Band(along,.47f,.125f)*face
            };
            // Cut flats into the previous envelope rather than swelling
            // through attached bands, wires, and existing brace pieces.
            float corner=MathF.Pow(2f,.5f-1f/section);
            float radius=1f+fade*(.70f*(bevel-corner)+.52f*rib);
            return MathF.Max(.86f,MathF.Min(1.035f,radius));
        }

        // Existing fitted fabric gets a raised turned hem and a loaded edge,
        // in the same continuous front/back shell. The physical seam follows
        // the panels, not an unsupported extra ribbon or a painted outline.
        public static float TurnedHem(int role,int panel,float u,float v)
        {
            float bias=panel==0?.88f:1f;
            float edge=MathF.Max(Band(u,.105f,.057f),Band(u,.895f,.057f));
            float hem=Band(v,.87f,.063f);
            float tuck=Band(u,(role%3)*.10f+.35f,.115f)*
                MathF.Sin(v*MathF.PI)*(.006f+role*.00065f);
            return bias*(.014f*edge*Smooth(v/.19f)+.021f*hem)+tuck;
        }

        // Subtractive socket planes and cheek ridges on the EXISTING
        // temple-face. The mesh is still connected and eyes keep their rig
        // and proportions; no new orbit, mouth or sensory organ is created.
        public static float TempleRelief(float x,float y,float z)
        {
            if(y<.48f||y>.83f||z<.07f)return 0f;
            float a=MathF.Abs(x);
            float face=Smooth((z-.07f)/.075f);
            float socket=Band(a,.104f,.035f)*Band(y,.690f,.032f);
            float cheek=Band(a,.087f,.043f)*Band(y,.615f+(a-.08f)*.22f,.027f);
            float brow=Band(a,.078f,.058f)*Band(y,.727f,.023f);
            float temple=Band(a,.124f,.033f)*Band(y,.756f,.033f);
            return face*(.008f*socket-.008f*cheek-.005f*brow+.003f*temple);
        }
    }
}
