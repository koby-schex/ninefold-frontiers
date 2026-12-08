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
            // Different existing species settle with different weight.
            // This influences only the already-bound source joints.
            float recoveryStart=kind switch
            {
                PlayableBondRig.Bond.GreatStrider=>.70f,
                PlayableBondRig.Bond.Burdenbeast=>.75f,
                PlayableBondRig.Bond.Riftwalker=>.68f,
                PlayableBondRig.Bond.LivingVeil=>.73f,
                _=>.70f
            };
            float recoveryWeight=kind switch
            {
                PlayableBondRig.Bond.GreatStrider=>.82f,
                PlayableBondRig.Bond.Burdenbeast=>.92f,
                PlayableBondRig.Bond.Riftwalker=>.74f,
                PlayableBondRig.Bond.LivingVeil=>.64f,
                _=>.72f
            };
            float strike=acting?Bell(t,.55f,.90f)*amplitude:0f;
            float recovery=acting?Bell(t,recoveryStart,1f)*recoveryWeight:0f;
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
            // All six existing Ashbound combat silhouettes retain their
            // native joint rigs. Separate windup weight and release/settle
            // envelopes make roles readable without moving the Core unit,
            // inventing anatomy, or changing the authoritative .55 hit cue.
            float amplitude=role switch
            {
                0=>.96f, // Forager: quick relay-arm contact.
                1=>.88f, // Striker: heavy, deliberate right-side release.
                2=>.83f, // Castigator: caged weapon movement.
                3=>.78f, // Wrecker: low, braced unloading.
                4=>.67f, // Seer: restrained instrumental gesture.
                5=>.74f, // Witness: delayed relay-arm follow-through.
                _=>.95f
            };
            float prepare=role switch
            {
                0=>.16f,1=>.21f,2=>.18f,
                3=>.14f,4=>.24f,5=>.22f,
                _=>.19f
            };
            float releaseEnd=role switch
            {
                0=>.83f,1=>.91f,2=>.87f,
                3=>.90f,4=>.84f,5=>.94f,
                _=>.88f
            };
            float settleStart=role switch
            {
                0=>.68f,1=>.74f,2=>.71f,
                3=>.76f,4=>.69f,5=>.75f,
                _=>.72f
            };
            float settleWeight=role switch
            {
                0=>.51f,1=>.73f,2=>.64f,
                3=>.80f,4=>.48f,5=>.69f,
                _=>.68f
            };
            float brace=acting?Smooth(t/prepare)*(1f-Smooth((t-.48f)/.14f)):0f;
            float strike=acting?Bell(t,.55f,releaseEnd)*amplitude:0f;
            float recovery=acting?Bell(t,settleStart,1f)*settleWeight:0f;
            return new Frame(Unit(brace),Unit(strike),Unit(recovery),
                struck?Bell(t,.55f,.94f):0f);
        }
    }
}
