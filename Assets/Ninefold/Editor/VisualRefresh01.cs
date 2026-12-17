using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Ninefold.Editor
{
    // Produces isolated review prefabs and a separate scene. Never writes a runtime catalog or scene.
    internal static class VisualRefresh01
    {
        private const string Root = "Assets/Ninefold/ArtProduction/VisualRefresh01";
        private static readonly string[] Actors = { "RiftForager", "PartedStriker", "SeamCastigator",
            "AnchorWrecker", "AfterechoSeer", "CampWitness" };
        private const string ReviewStageName = "MeridianReview";
        private static readonly string[] Motions = { "Idle", "Moving", "Attack", "Hit", "Heal", "Defeat" };

        [MenuItem("Ninefold/Art/Visual Refresh/Build Rift Forager Review Prefab")]
        internal static void Build() => BuildActor("RiftForager");

        [MenuItem("Ninefold/Art/Visual Refresh/Build Grounded Rift Forager Motion Prefab")]
        internal static void BuildGroundedRiftForager() => BuildActor("RiftForager", true, true);

        private static GameObject BuildActor(string name, bool gameLook = false, bool groundedMotion = false)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Stop Play mode before building a review prefab.");
            string outputName = name + (groundedMotion ? "GroundedMotionReview" :
                gameLook ? "GameLookReview" : "Review");
            string output = Root + "/" + outputName;
            if (AssetDatabase.IsValidFolder(output))
                throw new InvalidOperationException("Review output already exists. Keep or rename it before generating another.");
            var modelPath = Root + "/" + name + (groundedMotion ? "_GroundedWalk.fbx" : ".fbx");
            var importer = AssetImporter.GetAtPath(modelPath) as ModelImporter;
            var color = ImportMap(name + (gameLook ? "_GameLookBaseColor.png" : "_BaseColor.png"), true, false);
            var finish = ImportMap(name + (gameLook ? "_GameLookMetallicSmoothness.png" : "_URPFinish.png"),
                false, true);
            var normal = gameLook ? ImportMap(name + "_GameLookNormal.png", false, false, true) : null;
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (importer == null || color == null || finish == null || shader == null || (gameLook && normal == null))
                throw new InvalidOperationException("Missing source assets or URP Lit shader for " + name + ".");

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
            if (model == null) throw new InvalidOperationException("Unity did not import the FBX for " + name + ".");
            var clips = AssetDatabase.LoadAllAssetsAtPath(modelPath).OfType<AnimationClip>()
                .Where(c => !c.name.StartsWith("__preview__", StringComparison.Ordinal)).ToArray();
            var byName = Motions.ToDictionary(k => k, k => clips.SingleOrDefault(c =>
                c.name == k || c.name.EndsWith("|" + k, StringComparison.Ordinal) ||
                c.name.EndsWith("::" + k, StringComparison.Ordinal)));
            if (byName.Values.Any(c => c == null))
                throw new InvalidOperationException("Expected exactly six named FBX clips. Found: " +
                    string.Join(", ", clips.Select(c => c.name)));

            string created = AssetDatabase.CreateFolder(Root, outputName);
            if (string.IsNullOrEmpty(created)) throw new InvalidOperationException("Cannot create review output.");
            var scene = EditorSceneManager.NewPreviewScene();
            try
            {
                var root = PrefabUtility.InstantiatePrefab(model, scene) as GameObject;
                if (root == null) throw new InvalidOperationException("Failed to instantiate review mesh.");
                var skin = root.GetComponentsInChildren<SkinnedMeshRenderer>(true).Single();
                if (skin.sharedMesh == null || skin.sharedMesh.subMeshCount != 1 ||
                    skin.sharedMesh.GetIndexCount(0) / 3 > 43000 || skin.bones.Length != 17)
                    throw new InvalidOperationException("Review mesh did not meet the verified skin or geometry budget.");
                var material = new Material(shader);
                material.SetTexture("_BaseMap", color);
                material.SetTexture("_MetallicGlossMap", finish);
                material.SetFloat("_Smoothness", 1f);
                material.SetFloat("_Metallic", 1f);
                material.SetFloat("_SmoothnessTextureChannel", 0f);
                material.EnableKeyword("_METALLICSPECGLOSSMAP");
                if (gameLook)
                {
                    material.SetTexture("_BumpMap", normal);
                    material.SetFloat("_BumpScale", .63f);
                    material.EnableKeyword("_NORMALMAP");
                }
                AssetDatabase.CreateAsset(material, output + "/" + name + ".mat");
                skin.sharedMaterial = material;

                var controller = AnimatorController.CreateAnimatorControllerAtPath(output + "/" + name + ".controller");
                var machine = controller.layers[0].stateMachine;
                var states = Motions.ToDictionary(k => k, k =>
                {
                    var playable = UnityEngine.Object.Instantiate(byName[k]);
                    playable.name = k;
                    var settings = AnimationUtility.GetAnimationClipSettings(playable);
                    settings.loopTime = k == "Idle" || k == "Moving";
                    AnimationUtility.SetAnimationClipSettings(playable, settings);
                    AssetDatabase.CreateAsset(playable, output + "/" + k + ".anim");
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
                foreach (string cue in Motions.Skip(2))
                {
                    controller.AddParameter(cue, AnimatorControllerParameterType.Trigger);
                    var play = machine.AddAnyStateTransition(states[cue]);
                    play.hasExitTime = false; play.duration = .08f; play.canTransitionToSelf = false;
                    play.AddCondition(AnimatorConditionMode.If, 0, cue);
                    if (cue == "Defeat") continue;
                    var rest = states[cue].AddTransition(states["Idle"]);
                    rest.hasExitTime = true; rest.exitTime = 1f; rest.duration = .10f;
                }
                var actor = root.GetComponentsInChildren<Animator>(true).SingleOrDefault();
                if (actor == null || actor.avatar == null || !actor.avatar.isValid)
                    throw new InvalidOperationException("Unity did not import a valid generic avatar for " + name + ".");
                actor.runtimeAnimatorController = controller;
                actor.applyRootMotion = false;

                var saved = PrefabUtility.SaveAsPrefabAsset(root, output + "/" + outputName + ".prefab");
                if (saved == null) throw new InvalidOperationException("Unity could not save the review prefab.");
                AssetDatabase.SaveAssets();
                Selection.activeObject = saved;
                Debug.Log(name + " review prefab staged. No battle catalog or scene was changed.");
                return saved;
            }
            catch
            {
                AssetDatabase.DeleteAsset(output);
                throw;
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }

        [MenuItem("Ninefold/Art/Visual Refresh/Build Meridian Art Review Scene")]
        internal static void BuildMeridianStage() => BuildMeridianStage(false);

        [MenuItem("Ninefold/Art/Visual Refresh/Build Sharper Finish Meridian Review Scene")]
        internal static void BuildSharperFinishStage() => BuildMeridianStage(true);

        private static void BuildMeridianStage(bool gameLook)
        {
            string stageName = ReviewStageName + (gameLook ? "GameLook" : "");
            string stage = Root + "/" + stageName;
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Stop Play mode before building the review scene.");
            if (AssetDatabase.IsValidFolder(stage))
                throw new InvalidOperationException("Meridian review scene already exists; keep or rename that folder.");
            var roles = Actors.Select(name =>
            {
                bool enhanced = gameLook && (name == "RiftForager" || name == "AnchorWrecker");
                string key = name + (enhanced ? "GameLookReview" : "Review");
                var existing = AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/" + key + "/" + key + ".prefab");
                return existing == null ? BuildActor(name, enhanced) : existing;
            }).ToArray();
            if (string.IsNullOrEmpty(AssetDatabase.CreateFolder(Root, stageName)))
                throw new InvalidOperationException("Could not create Meridian review folder.");
            var previous = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            try
            {
                if (!UnityEngine.SceneManagement.SceneManager.SetActiveScene(scene))
                    throw new InvalidOperationException("Could not enter Meridian review scene.");
                var ground = TerrainMaterial(stage, "MF_Ground", true);
                var cover = TerrainMaterial(stage, "MF_CoverAtlas", false);
                Vector3[] positions = {
                    new Vector3(-.45f,0,-1.35f), new Vector3(1.28f,0,-.40f),
                    new Vector3(-1.70f,0,.25f), new Vector3(.40f,0,1.05f),
                    new Vector3(-1.45f,0,2.65f), new Vector3(1.76f,0,2.75f)
                };
                for (int i = 0; i < roles.Length; i++)
                {
                    var actor = (GameObject)PrefabUtility.InstantiatePrefab(roles[i], scene);
                    var b = actor.GetComponentInChildren<SkinnedMeshRenderer>().bounds;
                    if (b.size.y < .001f) throw new InvalidOperationException("Unmeasurable actor height.");
                    float scale = 1.45f / b.size.y;
                    actor.transform.localScale = Vector3.one * scale;
                    actor.transform.position = positions[i] + Vector3.up * (-b.min.y * scale + .01f);
                }
                PlaceTerrain("MF_GroundOutwash", new Vector3(0,0,-2.2f), ground, scene);
                PlaceTerrain("MF_GroundOutwash", new Vector3(0,0,3.8f), ground, scene);
                PlaceTerrain("MF_LowSlabCover", new Vector3(-1.43f,.06f,-2f), cover, scene);
                PlaceTerrain("MF_TallSlabCover", new Vector3(1.12f,.04f,4.10f), cover, scene);
                PlaceTerrain("MF_SalvageScreen", new Vector3(-1.38f,.03f,3.75f), cover, scene);
                PlaceTerrain("MF_FractureScatter", new Vector3(.99f,0,-2.8f), cover, scene);

                PlaceContactStudy(stage, "Meridian_StoneContact", new Vector3(-.9f,.07f,-.43f),
                    new Color(.81f,.72f,.60f,.87f), 6);
                PlaceContactStudy(stage, "Meridian_SettlingAsh", new Vector3(1.37f,.07f,1.94f),
                    new Color(.66f,.59f,.53f,.72f), 8);
                PlaceContactStudy(stage, "Meridian_SeamStress", new Vector3(-.40f,.07f,3.25f),
                    new Color(.64f,.72f,.77f,.67f), 8);

                var camera = new GameObject("58 degree review camera").AddComponent<Camera>();
                camera.orthographic = true;
                camera.orthographicSize = 5.25f;
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color(.105f,.12f,.15f);
                camera.transform.rotation = Quaternion.Euler(58f,0,0);
                camera.transform.position = new Vector3(0,.1f,.62f) - camera.transform.forward * 18f;
                var key = new GameObject("Slate daylight").AddComponent<Light>();
                key.type = LightType.Directional;
                key.intensity = 1.1f;
                key.transform.rotation = Quaternion.Euler(48f,-32f,0);
                key.shadows = LightShadows.Soft;
                RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
                RenderSettings.ambientLight = new Color(.48f,.48f,.53f);

                string path = stage + "/FracturedMeridianArtReview.unity";
                if (!EditorSceneManager.SaveScene(scene,path))
                    throw new InvalidOperationException("Failed saving isolated art review scene.");
                AssetDatabase.SaveAssets();
                Selection.activeObject = AssetDatabase.LoadAssetAtPath<SceneAsset>(path);
                Debug.Log("Meridian visual review saved; select a portrait Game view. Existing scenes unchanged.");
            }
            catch
            {
                EditorSceneManager.CloseScene(scene, true);
                AssetDatabase.DeleteAsset(stage);
                throw;
            }
            finally
            {
                if (previous.IsValid())
                    UnityEngine.SceneManagement.SceneManager.SetActiveScene(previous);
                if (scene.IsValid()) EditorSceneManager.CloseScene(scene, true);
            }
        }

        [MenuItem("Ninefold/Art/Visual Refresh/Build Chipped Slate Review Prefabs")]
        internal static void BuildChippedSlatePrefabs()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Stop Play mode before creating review prefabs.");
            const string folder = "ChippedSlateNearReview";
            string output = Root + "/" + folder;
            if (AssetDatabase.IsValidFolder(output))
                throw new InvalidOperationException("Rename the existing review folder to avoid overwriting it.");
            if (string.IsNullOrEmpty(AssetDatabase.CreateFolder(Root, folder)))
                throw new InvalidOperationException("Could not create slate review output.");

            var scene = EditorSceneManager.NewPreviewScene();
            try
            {
                var material = TerrainMaterial(output, "MF_ChippedSlate", false);
                var names = new[] { "MF_LowSlabCover_Chipped", "MF_TallSlabCover_Chipped" };
                GameObject last = null;
                foreach (string name in names)
                {
                    var prop = PlaceTerrain(name, Vector3.zero, material, scene);
                    last = PrefabUtility.SaveAsPrefabAsset(prop, output + "/" + name + "Review.prefab");
                    if (last == null)
                        throw new InvalidOperationException("Could not save review prefab for " + name);
                }
                AssetDatabase.SaveAssets();
                Selection.activeObject = last;
                Debug.Log("Chipped slate near-view review prefabs created. Live cover assets were not edited.");
            }
            catch
            {
                AssetDatabase.DeleteAsset(output);
                throw;
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }

        private static GameObject PlaceTerrain(string name, Vector3 position, Material material,
            UnityEngine.SceneManagement.Scene scene)
        {
            string path = Root + "/" + name + ".fbx";
            var importer = AssetImporter.GetAtPath(path) as ModelImporter;
            if (importer == null) throw new InvalidOperationException("Missing terrain FBX: " + name);
            importer.addCollider = false;
            importer.importCameras = false;
            importer.importLights = false;
            importer.materialImportMode = ModelImporterMaterialImportMode.None;
            importer.SaveAndReimport();
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            var prop = (GameObject)PrefabUtility.InstantiatePrefab(asset, scene);
            prop.GetComponentInChildren<MeshRenderer>().sharedMaterial = material;
            prop.transform.position = position;
            return prop;
        }

        private static void PlaceContactStudy(string stage, string name, Vector3 position, Color tint, float frame)
        {
            string path = Root + "/" + name + ".png";
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            var shader = Shader.Find("Ninefold/Art Review/World Five Contact Flipbook");
            if (importer == null || shader == null)
                throw new InvalidOperationException("Missing review flipbook: " + name);
            importer.alphaSource = TextureImporterAlphaSource.FromInput;
            importer.alphaIsTransparency = false;
            importer.sRGBTexture = false;
            importer.mipmapEnabled = false;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.SaveAndReimport();
            var material = new Material(shader);
            material.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(path));
            material.SetColor("_Tint", tint);
            material.SetFloat("_Frame", frame);
            AssetDatabase.CreateAsset(material, stage + "/" + name + ".mat");
            var sample = GameObject.CreatePrimitive(PrimitiveType.Quad);
            sample.name = name + " | frame study";
            UnityEngine.Object.DestroyImmediate(sample.GetComponent<Collider>());
            sample.GetComponent<MeshRenderer>().sharedMaterial = material;
            sample.transform.SetPositionAndRotation(position, Quaternion.Euler(90f,0,0));
            sample.transform.localScale = Vector3.one * .96f;
        }

        private static Material TerrainMaterial(string stage, string prefix, bool tiling)
        {
            var color = ImportMap(prefix + "_BaseColor.png", true, false, false, tiling, 2048);
            var normal = ImportMap(prefix + "_Normal.png", false, false, true, tiling, 2048);
            var finish = ImportMap(prefix + "_MetallicSmoothness.png", false, true, false, tiling, 2048);
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (color == null || normal == null || finish == null || shader == null)
                throw new InvalidOperationException("Missing world surface maps: " + prefix);
            var mat = new Material(shader);
            mat.SetTexture("_BaseMap", color);
            mat.SetTexture("_BumpMap", normal);
            mat.SetTexture("_MetallicGlossMap", finish);
            mat.SetFloat("_Smoothness", 1f);
            mat.SetFloat("_Metallic", 1f);
            mat.SetFloat("_SmoothnessTextureChannel", 0f);
            mat.EnableKeyword("_METALLICSPECGLOSSMAP");
            mat.EnableKeyword("_NORMALMAP");
            AssetDatabase.CreateAsset(mat, stage + "/" + prefix + ".mat");
            return mat;
        }

        private static Texture2D ImportMap(string name, bool isColor, bool hasAlpha, bool normal = false, bool repeat = false, int maxSize = 1024)
        {
            string path = Root + "/" + name;
            if (!(AssetImporter.GetAtPath(path) is TextureImporter importer)) return null;
            importer.textureType = normal ? TextureImporterType.NormalMap : TextureImporterType.Default;
            importer.sRGBTexture = isColor;
            importer.alphaSource = hasAlpha ? TextureImporterAlphaSource.FromInput :
                TextureImporterAlphaSource.None;
            importer.alphaIsTransparency = false;
            importer.mipmapEnabled = true;
            importer.wrapMode = repeat ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
            var iphone = importer.GetPlatformTextureSettings("iPhone");
            iphone.name = "iPhone";
            iphone.overridden = true;
            iphone.maxTextureSize = maxSize;
            iphone.format = TextureImporterFormat.ASTC_6x6;
            importer.SetPlatformTextureSettings(iphone);
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }
    }
}
