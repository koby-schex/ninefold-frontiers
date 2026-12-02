using System;
using System.Collections.Generic;
using Ninefold.Core.Content;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace Ninefold.Presentation
{
    /// <summary>
    /// Renders the exact source-backed World Five bonded models used in battle
    /// into Collection's full-model viewport. A separate camera/layer prevents
    /// the showroom from influencing battle, simulation, or menu ambience.
    /// This is provisional art, not a claim of approved canonical imagery.
    /// </summary>
    internal sealed class WorldFiveRosterPreviewSource : IFrontiersInteractivePreviewSource, IDisposable
    {
        private const int PreviewLayer = 29;
        private sealed class View
        {
            internal GameObject Root;
            internal PlayableBondBattleArt.Instance Rig;
            internal PlayableBondRig.Bond Kind;
            internal RenderTexture Target;
            internal float LastRenderedAt = float.NegativeInfinity;
            internal float Yaw = 24f;
            internal float Size = 1.95f;
        }

        private readonly PlayableBondBattleArt art;
        private readonly GameObject stage;
        private readonly Camera camera;
        private readonly Light keyLight;
        private readonly Dictionary<string, View> views =
            new Dictionary<string, View>(StringComparer.Ordinal);

        internal WorldFiveRosterPreviewSource(Material template)
        {
            art = new PlayableBondBattleArt(template);
            stage = new GameObject("World Five / isolated roster model studio");
            stage.layer = PreviewLayer;
            stage.transform.position = new Vector3(0f, -5000f, 0f);
            var cameraObject = new GameObject("Roster studio camera");
            cameraObject.transform.SetParent(stage.transform, false);
            cameraObject.layer = PreviewLayer;
            camera = cameraObject.AddComponent<Camera>();
            camera.enabled = false;
            camera.orthographic = true;
            camera.orthographicSize = 1.95f;
            camera.cullingMask = 1 << PreviewLayer;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(.035f, .055f, .082f, 1f);
            camera.nearClipPlane = .1f;
            camera.farClipPlane = 30f;
            camera.allowHDR = false;
            camera.allowMSAA = true;

            var lightObject = new GameObject("Roster studio soft key");
            lightObject.transform.SetParent(stage.transform, false);
            lightObject.layer = PreviewLayer;
            keyLight = lightObject.AddComponent<Light>();
            keyLight.type = LightType.Directional;
            keyLight.color = new Color(.94f, .94f, 1f);
            keyLight.intensity = 1.18f;
            keyLight.cullingMask = 1 << PreviewLayer;
            keyLight.shadows = LightShadows.None;
            lightObject.transform.localRotation = Quaternion.Euler(36f, -38f, 0f);
            // Isolated, shadow-free studio fill and rim: the same authored
            // source materials gain readable tissue depth without raising
            // the battlefield light budget. All three lights stay on the
            // dedicated Collection preview layer, inside the pooled studio.
            StudioLight("Roster studio warm fill",
                new Color(1f, .86f, .75f), .42f,
                new Vector3(22f, 133f, 0f));
            StudioLight("Roster studio cool silhouette rim",
                new Color(.64f, .78f, 1f), .72f,
                new Vector3(58f, -159f, 0f));
            camera.transform.localPosition = new Vector3(3.3f, 1.8f, 5.4f);
            camera.transform.LookAt(stage.transform.TransformPoint(Vector3.zero));
        }

        private Light StudioLight(string label,Color color,float intensity,
            Vector3 rotation)
        {
            var node=new GameObject(label);
            node.transform.SetParent(stage.transform,false);
            node.layer=PreviewLayer;
            var light=node.AddComponent<Light>();
            light.type=LightType.Directional;
            light.color=color;
            light.intensity=intensity;
            light.cullingMask=1<<PreviewLayer;
            light.shadows=LightShadows.None;
            node.transform.localRotation=Quaternion.Euler(rotation);
            return light;
        }

        private static void SetLayer(Transform node)
        {
            node.gameObject.layer = PreviewLayer;
            foreach (Transform child in node) SetLayer(child);
        }

        private View Get(string unitId)
        {
            if (string.IsNullOrEmpty(unitId)) return null;
            if (views.TryGetValue(unitId, out var existing)) return existing;
            int index = Array.IndexOf(WorldFivePlayableAbilityStudy.StandardIds, unitId);
            if (index < 0 || index > 3) return null;
            if (!art.TryBuild((PlayableBondRig.Bond)index, stage.transform, 2f,
                out var root, out var instance)) return null;
            SetLayer(root.transform);
            var target = new RenderTexture(640, 768, 24, RenderTextureFormat.ARGB32)
            {
                name = "Ninefold roster / " + unitId,
                antiAliasing = 2,
                filterMode = FilterMode.Bilinear,
                useMipMap = false,
                autoGenerateMips = false
            };
            target.Create();
            var result = new View { Root = root, Rig = instance,
                Kind = (PlayableBondRig.Bond)index, Target = target };
            views.Add(unitId, result);
            root.transform.localRotation = Quaternion.Euler(0f, result.Yaw, 0f);
            Render(result);
            return result;
        }

        private void Render(View view)
        {
            // Only the requested model is visible to this dedicated camera.
            foreach (var other in views.Values)
                other.Root.SetActive(ReferenceEquals(other, view));
            camera.orthographicSize = view.Size;
            camera.targetTexture = view.Target;
            camera.Render();
            camera.targetTexture = null;
            // Restore visibility for the next explicit preview request.
        }

        /// <summary>
        /// Only the currently inspected Collection model is animated.
        /// A capped update rate keeps manual RenderTexture rendering from
        /// turning into a persistent extra battle camera or mobile GPU cost.
        /// Animation is driven by the exact weighted source rig used in combat.
        /// </summary>
        internal void Tick(string inspectedUnitId, float unscaledTime)
        {
            if (string.IsNullOrEmpty(inspectedUnitId) ||
                !views.TryGetValue(inspectedUnitId, out var view)) return;
            if (unscaledTime - view.LastRenderedAt < 1f / 12f) return;
            // Each creature has its own motion cycle. Olyra's resting
            // membranes are kept in the existing resting shape; her shelter
            // geometry is never triggered by a passive roster preview.
            float tempo = view.Kind == PlayableBondRig.Bond.Riftwalker ? .16f :
                view.Kind == PlayableBondRig.Bond.Burdenbeast ? .115f :
                view.Kind == PlayableBondRig.Bond.LivingVeil ? .19f : .25f;
            float phase = Mathf.Repeat(unscaledTime * tempo, 1f);
            view.Rig.Pose(phase, 0f, 0f, 0f, 0f,
                Mathf.Sin(phase * Mathf.PI * 2f), 0f);
            Render(view);
            view.LastRenderedAt = unscaledTime;
        }

        public Texture GetUnitPreview(string unitId)
        {
            var view = Get(unitId);
            if (view == null) return null;
            Render(view);
            return view.Target;
        }

        public Texture GetCampaignPreview(string campaignId) => null;

        public void RotateUnitPreview(string unitId, float degrees)
        {
            var view = Get(unitId);
            if (view == null) return;
            view.Yaw = Mathf.Repeat(view.Yaw + Mathf.Clamp(degrees, -45f, 45f), 360f);
            view.Root.transform.localRotation = Quaternion.Euler(0f, view.Yaw, 0f);
            Render(view);
        }

        public void ZoomUnitPreview(string unitId, float delta)
        {
            var view = Get(unitId);
            if (view == null) return;
            view.Size = Mathf.Clamp(view.Size + delta, 1.35f, 2.75f);
            Render(view);
        }

        public void Dispose()
        {
            foreach (var view in views.Values)
            {
                view.Target.Release();
                Object.Destroy(view.Target);
            }
            views.Clear();
            camera.targetTexture = null;
            Object.Destroy(stage);
            art.Dispose();
        }
    }
}
