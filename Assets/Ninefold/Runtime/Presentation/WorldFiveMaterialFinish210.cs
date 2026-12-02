using System;
using UnityEngine;

namespace Ninefold.Presentation
{
    /// <summary>
    /// A deliberately small, shared material-response hierarchy for the
    /// provisional World Five connected meshes. It modifies existing shader
    /// response only: no new paint, markings, anatomical features or lore.
    /// A single static classifier avoids divergent Collection/battle tuning.
    /// </summary>
    internal static class WorldFiveMaterialFinish210
    {
        private static void Float(Material material,string property,float value)
        {
            if(material.HasProperty(property))material.SetFloat(property,value);
        }

        internal static void Bond(Material material,string name,bool transparent,
            bool packedNormal,bool packedFinish)
        {
            if(material==null)throw new ArgumentNullException(nameof(material));
            string n=(name??string.Empty).ToLowerInvariant();
            bool membrane=n.Contains("membrane")||n.Contains("sail_");
            bool cloth=n.Contains("cloth")||n.Contains("fabric");
            bool mineral=n.Contains("mineral")||n.Contains("ceramic")||
                n.Contains("frame")||n.Contains("shell");
            bool joint=n.Contains("joint")||n.Contains("flexure")||
                n.Contains("limb");
            bool hide=n.Contains("hide")||n.Contains("tissue")||
                n.Contains("skin")||n.Contains("pearl")||
                n.Contains("core");
            float metallic=mineral?.24f:0f;
            float smoothness=membrane?.31f:cloth?.12f:mineral?.59f:
                joint?.29f:hide?.34f:.26f;
            float normal=membrane?.23f:cloth?.39f:mineral?.60f:
                joint?.69f:hide?.52f:.46f;
            // The authored packed gloss source remains primary; these
            // scalars are intentionally bounded and non-metallic on skin.
            Float(material,"_Metallic",metallic);
            Float(material,"_Smoothness",packedFinish?Mathf.Min(.65f,
                smoothness+.06f):smoothness);
            if(packedNormal)Float(material,"_BumpScale",normal);
            Float(material,"_SpecularHighlights",1f);
            Float(material,"_EnvironmentReflections",1f);
            if(transparent)
            {
                // Alpha follows the authored RGBA membranes. Disabling
                // shadow caster avoids opaque membrane silhouettes.
                material.SetShaderPassEnabled("ShadowCaster",false);
                Float(material,"_AlphaClip",0f);
            }
        }

        internal static void Organic(Material material,bool equipment,bool fabric,
            bool mantle,bool wildlife)
        {
            if(material==null)throw new ArgumentNullException(nameof(material));
            Float(material,"_Metallic",equipment?.32f:0f);
            Float(material,"_Smoothness",equipment?.35f:
                fabric?.14f:mantle?.25f:wildlife?.27f:.30f);
            Float(material,"_SpecularHighlights",1f);
            Float(material,"_EnvironmentReflections",1f);
            // Never enable a shader keyword without a corresponding map.
            if(material.HasProperty("_BumpMap") &&
                material.GetTexture("_BumpMap")!=null)
                Float(material,"_BumpScale",equipment?.30f:
                    fabric?.34f:mantle?.25f:wildlife?.48f:.41f);
        }
    }
}
