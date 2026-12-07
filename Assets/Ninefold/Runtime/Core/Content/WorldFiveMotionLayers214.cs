using System;

namespace Ninefold.Core.Content
{
    /// <summary>
    /// Visual-only action envelopes, sampled from the existing normalized
    /// battle playback timeline. The authoritative Core action is already
    /// committed; these values never drive damage, hit chance, targeting,
    /// control or gameplay timing.
    /// </summary>
    public static class WorldFiveMotionLayers214
    {
        public readonly struct Layers
        {
            public readonly float Anticipation, FollowThrough, Recovery;
            internal Layers(float anticipation,float follow,float recovery)
            {Anticipation=anticipation;FollowThrough=follow;Recovery=recovery;}
        }

        private static float Unit(float value)
            =>Math.Max(0f,Math.Min(1f,value));

        private static float Ease(float value)
        {
            value=Unit(value);
            return value*value*(3f-2f*value);
        }

        public static Layers Sample(float timeline,bool attacking)
        {
            if(!float.IsFinite(timeline))
                throw new ArgumentOutOfRangeException(nameof(timeline));
            if(!attacking)return new Layers(0f,0f,0f);
            float t=Unit(timeline);
            // Hold the readable brace through the existing .55 impact cue.
            // Fade only after the impact, without moving the event itself.
            float anticipation=Ease(t/.28f)*
                (1f-Ease((t-.55f)/.17f));
            float strike=Unit((t-.55f)/.45f);
            float follow=(float)Math.Sin(strike*Math.PI);
            // A small delayed return-to-rest instead of a sudden snap.
            // All values are zero at t=0 and t=1.
            float recovery=t<=.72f?0f:
                (float)Math.Sin(Unit((t-.72f)/.28f)*Math.PI);
            return new Layers(anticipation,follow,recovery);
        }
    }
}
