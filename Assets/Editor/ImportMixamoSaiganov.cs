using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

public static class ImportMixamoSaiganov
{
    internal const string Root = "Assets/AnimationSaiganov";
    private const string Local = Root + "/MixamoLocal";
    private const string Model = "Ch46_nonPBR";
    internal static readonly string[] States = { "Idle", "Run", "Jump", "Crouch", "Wave" };
    private static readonly string[] Downloads = { "Breathing Idle", "Running", "Jumping", "Crouching Idle", "Waving" };

    [MenuItem("Tools/Saiganov/Install Mixamo Avatar")]
    private static void SelectFolder()
    {
        string folder = EditorUtility.OpenFolderPanel("Folder containing the Amy Mixamo FBX files", "", "");
        if (string.IsNullOrEmpty(folder))
            return;

        try
        {
            Install(folder);
            EditorUtility.DisplayDialog("Mixamo avatar", "Amy is ready in SampleScene. Press V in Play Mode to see her.", "OK");
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            EditorUtility.DisplayDialog("Mixamo avatar", exception.Message, "OK");
        }
    }

    public static void Install(string folder)
    {
        var sourceNames = new[] { Model }.Concat(Downloads.Select(clip => $"{Model}@{clip}"));
        string[] sources = sourceNames.Select(name => Path.Combine(folder, name + ".fbx")).ToArray();
        foreach (string source in sources)
        {
            if (!File.Exists(source))
                throw new FileNotFoundException("Missing Mixamo export: " + Path.GetFileName(source));
        }

        var controller = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(Root + "/AmyControllerSaiganov.controller");
        if (controller == null)
            throw new InvalidOperationException("AmyControllerSaiganov.controller is missing.");

        Directory.CreateDirectory(Local + "/Textures");
        Directory.CreateDirectory(Local + "/Resources");
        string modelPath = Local + "/AmySaiganov.fbx";
        File.Copy(sources[0], modelPath, true);
        for (int i = 0; i < States.Length; i++)
            File.Copy(sources[i + 1], $"{Local}/{States[i]}Saiganov.fbx", true);
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

        var modelImporter = (ModelImporter)AssetImporter.GetAtPath(modelPath);
        modelImporter.animationType = ModelImporterAnimationType.Human;
        modelImporter.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
        modelImporter.importAnimation = false;
        modelImporter.materialImportMode = ModelImporterMaterialImportMode.ImportViaMaterialDescription;
        modelImporter.SaveAndReimport();
        modelImporter.ExtractTextures(Local + "/Textures");
        AssetDatabase.Refresh();

        var model = AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);
        var avatar = model == null ? null : model.GetComponent<Animator>()?.avatar;
        if (avatar == null || !avatar.isValid || !avatar.isHuman)
            throw new InvalidOperationException("Amy's humanoid avatar could not be imported.");

        var clips = new List<KeyValuePair<AnimationClip, AnimationClip>>();
        for (int i = 0; i < States.Length; i++)
        {
            string state = States[i];
            var clip = ImportClip($"{Local}/{state}Saiganov.fbx", state, avatar);
            var slot = controller.animationClips.Single(original => original.name == state);
            clips.Add(new KeyValuePair<AnimationClip, AnimationClip>(slot, clip));
        }

        string overridePath = Local + "/AmyMixamoSaiganov.overrideController";
        var overrides = AssetDatabase.LoadAssetAtPath<AnimatorOverrideController>(overridePath);
        if (overrides == null)
        {
            overrides = new AnimatorOverrideController(controller);
            AssetDatabase.CreateAsset(overrides, overridePath);
        }

        overrides.ApplyOverrides(clips);
        EditorUtility.SetDirty(overrides);

        var instance = (GameObject)PrefabUtility.InstantiatePrefab(model);
        try
        {
            instance.name = "Amy Saiganov";
            var animator = instance.GetComponent<Animator>();
            animator.runtimeAnimatorController = overrides;
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            foreach (var mesh in instance.GetComponentsInChildren<SkinnedMeshRenderer>())
                mesh.updateWhenOffscreen = true;

            if (PrefabUtility.SaveAsPrefabAsset(instance, Local + "/Resources/AmyAvatarSaiganov.prefab") == null)
                throw new InvalidOperationException("Unity could not save the Mixamo avatar prefab.");
        }
        finally
        {
            Object.DestroyImmediate(instance);
        }
        AssetDatabase.SaveAssets();
    }

    private static AnimationClip ImportClip(string path, string state, Avatar avatar)
    {
        var importer = (ModelImporter)AssetImporter.GetAtPath(path);
        importer.animationType = ModelImporterAnimationType.Human;
        importer.avatarSetup = ModelImporterAvatarSetup.CopyFromOther;
        importer.sourceAvatar = avatar;
        var clips = importer.defaultClipAnimations;
        if (clips.Length != 1)
            throw new InvalidOperationException($"Expected one animation in {Path.GetFileName(path)}.");
        var clip = clips[0];
        clip.name = state + " Mixamo";
        clip.loopTime = state == "Idle" || state == "Run" || state == "Crouch";
        clip.loopPose = clip.loopTime;
        clip.lockRootRotation = true;
        clip.lockRootPositionXZ = true;
        clip.lockRootHeightY = state != "Jump";
        clip.keepOriginalPositionY = true;
        clip.keepOriginalPositionXZ = true;
        importer.clipAnimations = clips;
        importer.SaveAndReimport();

        return AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>()
            .Single(animation => animation.name == clip.name && animation.humanMotion);
    }
}
