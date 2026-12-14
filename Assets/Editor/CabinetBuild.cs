using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using PlushPanic;

public static class CabinetBuild
{
    const string Scene="Assets/Scenes/Arcade.unity";
    public const string Product="Claw & Effect";
    const string Bundle="com.nearbycoder.clawandeffect";

    [MenuItem("Plush Panic/Configure project")]
    public static void Setup()
    {
        var icon=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/CabinetIcon.png");
        if(icon)PlayerSettings.SetIcons(NamedBuildTarget.Unknown,new[]{icon},IconKind.Any);
        PlayerSettings.companyName="Nearby Coder";
        PlayerSettings.productName=Product;
        PlayerSettings.bundleVersion="1.1.0";
        foreach(var group in new[]{NamedBuildTarget.Standalone,NamedBuildTarget.Android,NamedBuildTarget.iOS,NamedBuildTarget.WebGL})
            PlayerSettings.SetApplicationIdentifier(group,Bundle);
        PlayerSettings.SplashScreen.show=false;
        PlayerSettings.runInBackground=false;
        PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
        PlayerSettings.resizableWindow=true;
        PlayerSettings.defaultScreenWidth=1440;
        PlayerSettings.defaultScreenHeight=810;
        PlayerSettings.defaultWebScreenWidth=1440;
        PlayerSettings.defaultWebScreenHeight=810;
        PlayerSettings.defaultInterfaceOrientation=UIOrientation.AutoRotation;
        PlayerSettings.allowedAutorotateToLandscapeLeft=true;
        PlayerSettings.allowedAutorotateToLandscapeRight=true;
        PlayerSettings.allowedAutorotateToPortrait=false;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown=false;
        PlayerSettings.stripEngineCode=true;
        PlayerSettings.usePlayerLog=true;
        PlayerSettings.WebGL.compressionFormat=WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback=true;
        PlayerSettings.WebGL.dataCaching=true;
        PlayerSettings.Android.bundleVersionCode=2;
        PlayerSettings.Android.minSdkVersion=AndroidSdkVersions.AndroidApiLevel26;
        PlayerSettings.Android.targetSdkVersion=AndroidSdkVersions.AndroidApiLevelAuto;
        PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64|AndroidArchitecture.ARMv7;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android,ScriptingImplementation.IL2CPP);
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone,ScriptingImplementation.Mono2x);
        PlayerSettings.iOS.targetOSVersionString="15.0";
        PlayerSettings.iOS.buildNumber="2";
        if(!File.Exists(Scene)){
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            new GameObject("Claw & Effect",typeof(Arcade));
            EditorSceneManager.SaveScene(scene,Scene);
        }
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(Scene,true)};
        AssetDatabase.SaveAssets();
    }
    public static void Mac()=>Build(BuildTarget.StandaloneOSX,"Mac/Claw & Effect.app");
    public static void Windows()=>Build(BuildTarget.StandaloneWindows64,"Windows/Claw & Effect.exe");
    public static void Linux()=>Build(BuildTarget.StandaloneLinux64,"Linux/ClawAndEffect.x86_64");
    public static void Android(){
        EditorUserBuildSettings.buildAppBundle=false;
        PlayerSettings.Android.useCustomKeystore=false;
        Build(BuildTarget.Android,"Android/ClawAndEffect.apk");
    }
    public static void Simulator(){
        PlayerSettings.iOS.sdkVersion=iOSSdkVersion.SimulatorSDK;
        try { Build(BuildTarget.iOS,"Simulator"); }
        finally { PlayerSettings.iOS.sdkVersion=iOSSdkVersion.DeviceSDK; }
    }
    public static void Ios(){
        PlayerSettings.iOS.sdkVersion=iOSSdkVersion.DeviceSDK;
        Build(BuildTarget.iOS,"iOS");
    }
    public static void Web()=>Build(BuildTarget.WebGL,"Web");
    static void Build(BuildTarget target,string path)
    {
        bool testPlayer=Environment.GetEnvironmentVariable("CLAW_QA")=="1";
        string dir=Path.GetFullPath((testPlayer?"Builds/Tests/":"Builds/")+path);
        Directory.CreateDirectory(Path.GetDirectoryName(dir));
        var result=BuildPipeline.BuildPlayer(new BuildPlayerOptions{
            scenes=new[]{Scene},locationPathName=dir,target=target,options=BuildOptions.StrictMode,
            extraScriptingDefines=testPlayer?new[]{"CLAW_QA"}:Array.Empty<string>()
        });
        Debug.Log($"Output {result.summary.result} {result.summary.totalSize:N0} bytes, {result.summary.totalErrors} errors");
        if(result.summary.result!=BuildResult.Succeeded)throw new Exception("Build failed for "+target);
    }
}
