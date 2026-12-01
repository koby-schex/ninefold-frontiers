using System;
using System.Collections.Generic;
using UnityEngine;

namespace Ninefold.Presentation
{
    /// <summary>
    /// Explicit, opt-in link between authoritative gameplay UnitIds and approved
    /// runtime visual prefabs. Never guesses mappings from art names or lore IDs.
    /// The model-development branch continues to own meshes, rigs and materials.
    /// </summary>
    [CreateAssetMenu(fileName="BattleUnitVisuals",menuName="Ninefold/Frontiers Battle Visual Catalog")]
    public sealed class FrontiersBattleVisualCatalog : ScriptableObject
    {
        [Serializable]
        public sealed class Entry
        {
            [Tooltip("Exact gameplay UnitId. Do not enter the model source-art ID.")]
            public string UnitId;

            [Tooltip("Runtime prefab, not a review scene or editor-only art source.")]
            public GameObject Prefab;

            [Tooltip("Enable only after canon, prefab and mobile-performance review.")]
            public bool ApprovedForBattle;

            [Tooltip("Maximum visible width/depth in tactical world units.")]
            [Range(.5f,3.5f)] public float MaximumWidth = 1.35f;

            [Tooltip("Maximum visible height in tactical world units.")]
            [Range(.6f,2.5f)] public float MaximumHeight = 1.45f;
        }

        [SerializeField] private List<Entry> entries = new List<Entry>();

        // Conservative per-actor ceilings for phones, not a claim that a
        // visually approved asset is canon-final. Artists may optimize a
        // model before changing its ApprovedForBattle flag.
        internal const int MaxVisibleRenderers = 48;
        internal const int MaxModelTriangles = 160000;
        internal const int MaxSkinnedBones = 192;
        internal const int MaxModelAnimators = 4;

        /// <summary>
        /// Reject accidentally expensive or interactive source-art prefabs
        /// before Instantiate invokes any component lifecycle callbacks.
        /// Geometry checks use index counts, avoiding mesh.triangles allocations.
        /// This review is additive to, not a substitute for, iPhone profiling.
        /// </summary>
        internal static bool TryAuditPrefab(GameObject prefab, out string issue)
        {
            issue = null;
            if (prefab == null) { issue = "Missing prefab"; return false; }
            if (prefab.GetComponentsInChildren<MonoBehaviour>(true).Length != 0)
            {
                issue = "Visual-only prefabs must not contain MonoBehaviour scripts";
                return false;
            }
            var renderers = prefab.GetComponentsInChildren<Renderer>(true);
            if (renderers.Length == 0 || renderers.Length > MaxVisibleRenderers)
            {
                issue = "Renderer count outside mobile budget: " + renderers.Length;
                return false;
            }
            var animators = prefab.GetComponentsInChildren<Animator>(true);
            if (animators.Length > MaxModelAnimators)
            {
                issue = "Too many Animator components: " + animators.Length;
                return false;
            }
            long triangleCount = 0;
            foreach (var renderer in renderers)
            {
                Mesh mesh = null;
                if (renderer is SkinnedMeshRenderer skinned)
                {
                    mesh = skinned.sharedMesh;
                    if (skinned.bones.Length > MaxSkinnedBones)
                    {
                        issue = "Skinned bone count exceeds mobile budget";
                        return false;
                    }
                }
                else if (renderer is MeshRenderer)
                {
                    var filter = renderer.GetComponent<MeshFilter>();
                    if (filter != null) mesh = filter.sharedMesh;
                }
                if (mesh == null) continue;
                for (int sub = 0; sub < mesh.subMeshCount; ++sub)
                {
                    var topology = mesh.GetTopology(sub);
                    if (topology != MeshTopology.Triangles) continue;
                    triangleCount += (long)mesh.GetIndexCount(sub) / 3;
                    if (triangleCount > MaxModelTriangles)
                    {
                        issue = "Triangle count exceeds mobile budget";
                        return false;
                    }
                }
            }
            return true;
        }

        public bool TryGetApproved(string unitId,out Entry entry)
        {
            entry=null;
            if(string.IsNullOrEmpty(unitId)) return false;
            // Duplicate IDs disable auto-selection instead of arbitrarily
            // picking whichever potentially outdated asset appears first.
            Entry found=null;
            foreach(var candidate in entries)
            {
                if(candidate==null || !string.Equals(candidate.UnitId,unitId,StringComparison.Ordinal))
                    continue;
                if(found!=null) return false;
                found=candidate;
            }
            if(found==null || !found.ApprovedForBattle || found.Prefab==null)
                return false;
            entry=found;
            return true;
        }
    }
}
