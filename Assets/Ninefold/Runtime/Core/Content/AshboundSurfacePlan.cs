using System;
using System.Numerics;
using Role=Ninefold.Core.Content.AshboundWearablePlan.SurfaceRole;

namespace Ninefold.Core.Content
{
    /// <summary>Provisional dark salvage and organic surface values for the
    /// six Ashbound only. No team colors, insignia, glow or new canon.</summary>
    public static class AshboundSurfacePlan
    {
        public enum Grain { Hide, Mantle, Cloth, Salvage }
        public const int TileSize = 128;

        public static byte EncodedTone(Grain grain,int x,int y)=>
            (byte)MathF.Round(Tone(grain,x/(float)TileSize,y/(float)TileSize)*255f);

        // Shared by the live Unity renderer and OBJ review material export.
        public static Vector3 Tint(Role role)=>role switch
        {
            Role.Skin=>new Vector3(.46f,.49f,.52f),
            Role.Mantle=>new Vector3(.35f,.37f,.46f),
            Role.Fabric=>new Vector3(.22f,.225f,.265f),
            Role.Gear=>new Vector3(.42f,.405f,.395f),
            Role.Wake=>new Vector3(.57f,.46f,.385f),
            Role.Dark=>new Vector3(.13f,.19f,.23f),
            _=>throw new ArgumentOutOfRangeException(nameof(role))
        };

        // Integer-frequency periodic UV waves. Only bounded luminance
        // variation: no painted glyphs, glow, or high-contrast camo noise.
        public static float Tone(Grain grain,float u,float v)
        {
            float x=u*2f*MathF.PI,y=v*2f*MathF.PI;
            float tone=grain switch
            {
                Grain.Hide=>.92f+.028f*MathF.Sin(3f*x-y)*MathF.Cos(4f*y+x)
                    +.016f*MathF.Sin(17f*x+11f*y)*MathF.Cos(13f*y),
                Grain.Mantle=>.90f+.042f*MathF.Sin(3f*x+5f*y+.5f*MathF.Sin(2f*y))
                    +.023f*MathF.Cos(x-2f*y),
                Grain.Cloth=>.86f+.054f*MathF.Sin(2f*x-3f*y)
                    +.024f*MathF.Cos(23f*x)*MathF.Cos(21f*y),
                Grain.Salvage=>.88f+.065f*MathF.Sin(2f*x+3f*y)*MathF.Cos(y)
                    +.022f*MathF.Sin(19f*y+x)+.017f*MathF.Cos(7f*x-5f*y),
                _=>throw new ArgumentOutOfRangeException(nameof(grain))
            };
            return MathF.Max(.76f,MathF.Min(.99f,tone));
        }
    }
}
