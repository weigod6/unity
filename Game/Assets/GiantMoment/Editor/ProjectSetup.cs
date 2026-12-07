using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Management;
using UnityEngine.XR.OpenXR;

namespace GiantMoment.Editor
{
    [InitializeOnLoad]
    public static class ProjectSetup
    {
        public const string ScenePath="Assets/GiantMoment/Scenes/M0.unity";
        const string SettingsDir="Assets/GiantMoment/Generated/Settings";
        static ProjectSetup(){EditorApplication.delayCall+=FirstImport;}
        static void FirstImport()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)return;
            if(EditorApplication.isCompiling||EditorApplication.isUpdating){EditorApplication.delayCall+=FirstImport;return;}
            if(AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(SettingsDir+"/M0Pipeline.asset")==null)Prepare();
            Scene current=SceneManager.GetActiveScene();
            if(!Application.isBatchMode&&string.IsNullOrEmpty(current.path)&&!current.isDirty)EditorSceneManager.OpenScene(ScenePath);
        }
        [MenuItem("Giant Moment/Prepare M0 Project")]
        public static void Prepare()
        {
            Directory.CreateDirectory(SettingsDir);AssetDatabase.Refresh();
            var pipeline=AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(SettingsDir+"/M0Pipeline.asset");
            if(pipeline==null)
            {
                var renderer=ScriptableObject.CreateInstance<UniversalRendererData>();
                renderer.name="M0 Forward Renderer";
                ResourceReloader.ReloadAllNullIn(renderer,"Packages/com.unity.render-pipelines.universal");
                AssetDatabase.CreateAsset(renderer,SettingsDir+"/M0Renderer.asset");
                pipeline=UniversalRenderPipelineAsset.Create(renderer);
                pipeline.name="M0 URP";pipeline.msaaSampleCount=4;pipeline.renderScale=1;pipeline.supportsHDR=false;pipeline.shadowDistance=14;
                AssetDatabase.CreateAsset(pipeline,SettingsDir+"/M0Pipeline.asset");
            }
            GraphicsSettings.defaultRenderPipeline=pipeline;QualitySettings.renderPipeline=pipeline;
            QualitySettings.vSyncCount=0;
            IncludeRuntimeShaders();
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(ScenePath,true)};
            AssetDatabase.SaveAssets();
            Debug.Log("Giant Moment M0 prepared. Open M0.unity and press Play. Desktop training is the default; XR is not enabled or hardware-verified.");
        }
        static void IncludeRuntimeShaders()
        {
            UnityEngine.Object[] settings=AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/GraphicsSettings.asset");
            if(settings.Length==0)return;
            var serialized=new SerializedObject(settings[0]);var list=serialized.FindProperty("m_AlwaysIncludedShaders");
            if(list==null)return;
            // GUI/Text Shader is an internal DontSave asset in Unity 6000.6.
            // Built-in fonts load their own material; never force that internal shader into a player.
            for(int i=list.arraySize-1;i>=0;i--)
            {
                var existing=list.GetArrayElementAtIndex(i).objectReferenceValue as Shader;
                if(existing!=null&&existing.name=="GUI/Text Shader")
                {
                    list.GetArrayElementAtIndex(i).objectReferenceValue=null;
                    list.DeleteArrayElementAtIndex(i);
                }
            }
            foreach(string name in new[]{"Universal Render Pipeline/Lit","Universal Render Pipeline/Unlit"})
            {
                Shader shader=Shader.Find(name);if(shader==null)continue;bool found=false;
                for(int i=0;i<list.arraySize;i++)if(list.GetArrayElementAtIndex(i).objectReferenceValue==shader)found=true;
                if(!found){int i=list.arraySize;list.InsertArrayElementAtIndex(i);list.GetArrayElementAtIndex(i).objectReferenceValue=shader;}
            }
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
        [MenuItem("Giant Moment/Play M0")]
        public static void Play()
        {
            if(EditorApplication.isPlaying)return;
            if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            Prepare();EditorSceneManager.OpenScene(ScenePath);EditorApplication.isPlaying=true;
        }
        [MenuItem("Giant Moment/Build Windows Desktop")]
        public static void BuildWindows()
        {
            Prepare();string project=Path.GetFullPath(Path.Combine(Application.dataPath,".."));
            string path=Path.Combine(project,"Builds/Windows/GiantMoment.exe");Directory.CreateDirectory(Path.GetDirectoryName(path));
            var general=XRGeneralSettingsPerBuildTarget.XRGeneralSettingsForBuildTarget(BuildTargetGroup.Standalone);
            bool prior=general!=null&&general.InitManagerOnStart;
            try
            {
                if(general!=null)general.InitManagerOnStart=false;
                PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone,ScriptingImplementation.Mono2x);
                var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{ScenePath},locationPathName=path,target=BuildTarget.StandaloneWindows64,options=BuildOptions.Development});
                if(report.summary.result!=BuildResult.Succeeded)throw new Exception("Desktop build failed: "+report.summary.result);
                Debug.Log("Desktop training build: "+path+" (not a verified VR build)");
            }
            finally{if(general!=null)general.InitManagerOnStart=prior;}
        }
        [MenuItem("Giant Moment/Experimental/Enable OpenXR Windows")]
        public static void EnableOpenXR()
        {
            const string path="Assets/GiantMoment/Generated/Settings/XRGeneralSettings.asset";
            XRGeneralSettingsPerBuildTarget all;
            if(!EditorBuildSettings.TryGetConfigObject(XRGeneralSettings.settingsKey,out all)||all==null)
            {
                Directory.CreateDirectory(SettingsDir);AssetDatabase.Refresh();
                all=ScriptableObject.CreateInstance<XRGeneralSettingsPerBuildTarget>();AssetDatabase.CreateAsset(all,path);
                EditorBuildSettings.AddConfigObject(XRGeneralSettings.settingsKey,all,true);
            }
            var group=BuildTargetGroup.Standalone;
            if(!all.HasSettingsForBuildTarget(group))all.CreateDefaultSettingsForBuildTarget(group);
            if(!all.HasManagerSettingsForBuildTarget(group))all.CreateDefaultManagerSettingsForBuildTarget(group);
            var general=all.SettingsForBuildTarget(group);
            if(!XRPackageMetadataStore.AssignLoader(general.Manager,"UnityEngine.XR.OpenXR.OpenXRLoader",group))throw new Exception("OpenXR loader assignment failed. Check package import and XR Plug-in Management.");
            general.InitManagerOnStart=true;
            var settings=OpenXRSettings.GetSettingsForBuildTargetGroup(group);
            if(settings!=null)
            {
                foreach(var feature in settings.GetFeatures<UnityEngine.XR.OpenXR.Features.OpenXRFeature>())
                {
                    if(feature==null)continue;string name=feature.GetType().Name;
                    if(name.Contains("TouchControllerProfile")||name.Contains("ValveIndexControllerProfile")||name.Contains("MicrosoftMotionControllerProfile"))feature.enabled=true;
                }
                EditorUtility.SetDirty(settings);
            }
            EditorUtility.SetDirty(all);EditorUtility.SetDirty(general);AssetDatabase.SaveAssets();
            Debug.LogWarning("OpenXR Windows configured, NOT validated. Install/configure your headset's OpenXR runtime, run XR Project Validation and test actual tracking, input and comfort before treating this as VR-ready.");
        }
    }
}

