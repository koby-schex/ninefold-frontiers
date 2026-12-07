using System;

namespace Ninefold.Core.Content
{
    /// <summary>
    /// Pure, bounded, species-specific PRESENTATION envelopes for an ability
    /// that has already been committed by the combat engine. Never advances
    /// initiative, alters damage, selects a target or inserts a hit event.
    ///
    /// Impact remains fixed at t=.55 for every species; the animation changes
    /// only the way existing bones brace, release and recover around that cue.
    /// </summary>
    public static class WorldFiveCombatPerformance229
    {
        public readonly struct Frame
        {
            public readonly float Brace, Strike, Recovery, Hit;
            internal Frame(float brace,float strike,float recovery,float hit)
            { Brace=brace;Strike=strike;Recovery=recovery;Hit=hit; }
            public float Action => Math.Max(0f,Math.Min(1f,Brace*.55f+Strike*.90f+Recovery*.26f));
        }

        private static float Unit(float x)=>Math.Max(0f,Math.Min(1f,x));
        private static float Smooth(float x)
        {
            x=Unit(x);return x*x*(3f-2f*x);
        }
        private static float Bell(float t,float start,float end)
        {
            if(t<=start||t>=end)return 0f;
            float p=(t-start)/(end-start);
            return (float)Math.Sin(p*Math.PI);
        }

        public static Frame Bond(PlayableBondRig.Bond kind,float timeline,bool acting,bool struck)
        {
            if(!float.IsFinite(timeline))
                throw new ArgumentOutOfRangeException(nameof(timeline));
            float t=Unit(timeline);
            if(!acting&&!struck)return new Frame(0,0,0,0);
            // Distinct species weight / posture, not different hit timing:
            // Ilyth prepares with a deliberate front brace, Tervan compresses
            // more slowly, Vaskel glides into a counterweighted release, and
            // Olyra unfurls an existing living membrane with a long settling arc.
            float anticipation=kind switch
            {
                PlayableBondRig.Bond.GreatStrider=>.18f,
                PlayableBondRig.Bond.Burdenbeast=>.12f,
                PlayableBondRig.Bond.Riftwalker=>.25f,
                PlayableBondRig.Bond.LivingVeil=>.23f,
                _=>.18f
            };
            float amplitude=kind switch
            {
                PlayableBondRig.Bond.GreatStrider=>.89f,
                PlayableBondRig.Bond.Burdenbeast=>.72f,
                PlayableBondRig.Bond.Riftwalker=>.82f,
                PlayableBondRig.Bond.LivingVeil=>.64f,
                _=>.75f
            };
            // All bracing ends at the SAME fixed t=.55 impact transition.
            float brace=acting?Smooth(t/anticipation)*
                (1f-Smooth((t-.48f)/.14f)):0f;
            float strike=acting?Bell(t,.55f,.90f)*amplitude:0f;
            float recovery=acting?Bell(t,.70f,1f)*(.55f+.35f*amplitude):0f;
            float hit=struck?Bell(t,.55f,.94f):0f;
            return new Frame(Unit(brace),Unit(strike),Unit(recovery),Unit(hit));
        }

        public static Frame Ashbound(int role,float timeline,bool acting,bool struck)
        {
            if(role<0||role>5)throw new ArgumentOutOfRangeException(nameof(role));
            if(!float.IsFinite(timeline))
                throw new ArgumentOutOfRangeException(nameof(timeline));
            float t=Unit(timeline);
            if(!acting&&!struck)return new Frame(0,0,0,0);
            float amplitude=role switch
            {
                3=>.78f, // Wrecker anchors itself before unloading.
                4=>.67f, // Seer gestures rather than lunging.
                5=>.74f, // Witness favors its relay arm.
                2=>.83f, // Castigator operates its cage.
                _=>.95f
            };
            float prepare=role==3?.14f:role==4?.24f:.19f;
            float brace=acting?Smooth(t/prepare)*(1f-Smooth((t-.48f)/.14f)):0f;
            float strike=acting?Bell(t,.55f,.88f)*amplitude:0f;
            float recovery=acting?Bell(t,.72f,1f)*.68f:0f;
            return new Frame(Unit(brace),Unit(strike),Unit(recovery),
                struck?Bell(t,.55f,.94f):0f);
        }
    }
}
