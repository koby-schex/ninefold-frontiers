using System;
using A = Ninefold.Core.Content.BattlefieldArtPlan;

namespace Ninefold.Core.Content
{
    // Presentation only. No mission IDs, attempt seeds, device models or gameplay inputs.
    public static class WorldFiveBattleReadability
    {
        public readonly struct Stage
        {
            public readonly float NeutralMix, Key, Pitch, Yaw, ThreadWeight, ShelfWeight;
            internal Stage(float neutralMix, float key, float pitch, float yaw,
                float threadWeight, float shelfWeight)
            {
                NeutralMix=neutralMix; Key=key; Pitch=pitch; Yaw=yaw;
                ThreadWeight=threadWeight; ShelfWeight=shelfWeight;
            }
        }

        public static Stage ForMood(A.Mood mood) => mood switch
        {
            A.Mood.PaleSurvey => new Stage(.30f,1.22f,46f,-43f,.68f,.85f),
            A.Mood.VioletShelves => new Stage(.34f,1.22f,48f,-40f,.68f,.82f),
            A.Mood.MineralBasin => new Stage(.31f,1.16f,55f,-43f,.72f,.86f),
            A.Mood.BrokenTerrace => new Stage(.32f,1.23f,48f,-39f,.67f,.83f),
            A.Mood.DeepFracture => new Stage(.38f,1.28f,45f,-34f,.62f,.79f),
            _ => new Stage(.17f,1.23f,49f,-43f,1f,1f)
        };

        public enum Signature { None, Striker, Wrecker }

        public static Signature ForRole(int role) => role switch
        {
            1 => Signature.Striker,
            3 => Signature.Wrecker,
            _ => Signature.None
        };

        public static Signature ForWearable(int role, string name)
        {
            var signature=ForRole(role);
            if(signature==Signature.Striker && name=="Striker blunt contact ridge")return signature;
            if(signature==Signature.Wrecker && name=="Wrecker right anchor contact-pad")return signature;
            return Signature.None;
        }

        // Secondary presentation curves only. The existing committed .55 cue
        // owns the hit; neither gesture changes gameplay or advances the cue.
        public static float Settle(Signature signature, float timeline)
        {
            if(signature==Signature.None || !float.IsFinite(timeline))return 0f;
            float end=signature==Signature.Striker?.86f:1f;
            if(timeline<=.55f || timeline>=end)return 0f;
            float p=(timeline-.55f)/(end-.55f);
            return MathF.Sin(p*MathF.PI)*(signature==Signature.Striker?.62f:1f);
        }

        public static float Contact(Signature signature, float strike)
        {
            if(!float.IsFinite(strike) || strike<=0f || strike>=1f)return 0f;
            if(signature==Signature.None)return MathF.Sin(strike*MathF.PI);
            float end=signature==Signature.Striker?.56f:.79f;
            if(strike>=end)return 0f;
            return MathF.Sin(strike/end*MathF.PI);
        }
    }
}
