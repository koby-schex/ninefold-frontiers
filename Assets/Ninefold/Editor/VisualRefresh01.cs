using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Ninefold.Editor
{
    // Produces an isolated review prefab. Never writes a runtime catalog or scene.
    internal static class VisualRefresh01
    {
        private const string Root = "Assets/Ninefold/ArtProduction/VisualRefresh01";
        private const string Output = Root + "/RiftForagerReview";
        private static readonly string[] Motions = { "Idle", "Moving", "Attack", "Hit", "Heal", "Defeat" };

        [MenuItem("Ninefold/Art/Build Rift Forager Visual Refresh Review Prefab")]
        internal static void Build()
        {
            var modelPath = Root + "/RiftForager.fbx";
            var importer = AssetImporter.GetAtPath(modelPath) as ModelImporter;
            var color = ImportMap("RiftForager_BaseColor.png", true, false);
            var finish = ImportMap("RiftForager_URPFinish.png", false, true);
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (importer == null || color == null || finish == null || shader == null)
                throw new InvalidOperationException("Missing Rift Forager source assets or URP Lit shader.");

            if (AssetDatabase.IsValidFolder(Output))
                throw new InvalidOperationException("Review output already exists. Keep or rename it before generating another.");
            importer.animationType = ModelImporterAnimationType.Generic;
            importer.importAnimation = true;
            importer.importCameras = false;
            importer.importLights = false;
            importer.addCollider = false;
            importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            importer.materialImportMode = ModelImporterMaterialImportMode.None;
            importer.optimizeGameObjects = false;
            importer.SaveAndReimport();

            var model = AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);
            if (model == null) throw new InvalidOperationException("Unity did not import the Rift Forager FBX.");
            var clips = AssetDatabase.LoadAllAssetsAtPath(modelPath).OfType<AnimationClip>()
                .Where(c => !c.name.StartsWith("__preview__", StringComparison.Ordinal)).ToArray();
            var byName = Motions.ToDictionary(k => k, k => clips.SingleOrDefault(c =>
                c.name == k || c.name.EndsWith("|" + k, StringComparison.Ordinal)));
            if (byName.Values.Any(c => c == null))
                throw new InvalidOperationException("Expected exactly six named FBX clips. Found: " +
                    string.Join(", ", clips.Select(c => c.name)));

            string created = AssetDatabase.CreateFolder(Root, "RiftForagerReview");
            if (string.IsNullOrEmpty(created)) throw new InvalidOperationException("Cannot create review output.");
            var scene = EditorSceneManager.NewPreviewScene();
            try
            {
                var root = PrefabUtility.InstantiatePrefab(model, scene) as GameObject;
                if (root == null) throw new InvalidOperationException("Failed to instantiate review mesh.");
                var skin = root.GetComponentsInChildren<SkinnedMeshRenderer>(true).Single();
                if (skin.sharedMesh == null || skin.sharedMesh.subMeshCount != 1 ||
                    skin.sharedMesh.GetIndexCount(0) / 3 > 38000 || skin.bones.Length != 17)
                    throw new InvalidOperationException("Review mesh did not meet the verified skin or geometry budget.");
                var material = new Material(shader);
                material.SetTexture("_BaseMap", color);
                material.SetTexture("_MetallicGlossMap", finish);
                material.SetFloat("_Smoothness", 1f);
                material.SetFloat("_Metallic", 1f);
                material.SetFloat("_SmoothnessTextureChannel", 0f);
                material.EnableKeyword("_METALLICSPECGLOSSMAP");
                AssetDatabase.CreateAsset(material, Output + "/RiftForager.mat");
                skin.sharedMaterial = material;

                var controller = AnimatorController.CreateAnimatorControllerAtPath(Output + "/RiftForager.controller");
                var machine = controller.layers[0].stateMachine;
                var states = Motions.ToDictionary(k => k, k =>
                {
                    var playable = UnityEngine.Object.Instantiate(byName[k]);
                    playable.name = k;
                    var settings = AnimationUtility.GetAnimationClipSettings(playable);
                    settings.loopTime = k == "Idle" || k == "Moving";
                    AnimationUtility.SetAnimationClipSettings(playable, settings);
                    AssetDatabase.CreateAsset(playable, Output + "/" + k + ".anim");
                    var state = machine.AddState(k);
                    state.motion = playable;
                    return state;
                });
                machine.defaultState = states["Idle"];
                controller.AddParameter("Moving", AnimatorControllerParameterType.Bool);
                var walk = states["Idle"].AddTransition(states["Moving"]);
                walk.hasExitTime = false; walk.duration = .12f;
                walk.AddCondition(AnimatorConditionMode.If, 0, "Moving");
                var halt = states["Moving"].AddTransition(states["Idle"]);
                halt.hasExitTime = false; halt.duration = .12f;
                halt.AddCondition(AnimatorConditionMode.IfNot, 0, "Moving");
                foreach (string name in Motions.Skip(2))
                {
                    controller.AddParameter(name, AnimatorControllerParameterType.Trigger);
                    var play = machine.AddAnyStateTransition(states[name]);
                    play.hasExitTime = false; play.duration = .08f; play.canTransitionToSelf = false;
                    play.AddCondition(AnimatorConditionMode.If, 0, name);
                    if (name == "Defeat") continue;
                    var rest = states[name].AddTransition(states["Idle"]);
                    rest.hasExitTime = true; rest.exitTime = 1f; rest.duration = .10f;
                }
                var actor = root.GetComponent<Animator>() ?? root.AddComponent<Animator>();
                actor.runtimeAnimatorController = controller;
                actor.applyRootMotion = false;

                var saved = PrefabUtility.SaveAsPrefabAsset(root, Output + "/RiftForagerReview.prefab");
                if (saved == null) throw new InvalidOperationException("Unity could not save the review prefab.");
                AssetDatabase.SaveAssets();
                Selection.activeObject = saved;
                Debug.Log("Rift Forager review prefab staged. No battle catalog or scene was changed.");
            }
            catch
            {
                AssetDatabase.DeleteAsset(Output);
                throw;
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }

        private static Texture2D ImportMap(string name, bool isColor, bool hasAlpha)
        {
            string path = Root + "/" + name;
            if (!(AssetImporter.GetAtPath(path) is TextureImporter importer)) return null;
            importer.sRGBTexture = isColor;
            importer.alphaSource = hasAlpha ? TextureImporterAlphaSource.FromInput :
                TextureImporterAlphaSource.None;
            importer.alphaIsTransparency = false;
            importer.mipmapEnabled = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            var iphone = importer.GetPlatformTextureSettings("iPhone");
            iphone.name = "iPhone";
            iphone.overridden = true;
            iphone.maxTextureSize = 1024;
            iphone.format = TextureImporterFormat.ASTC_6x6;
            importer.SetPlatformTextureSettings(iphone);
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }
    }
}
