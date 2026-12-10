using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
namespace DealNight.Editor {
 // Entry point for the automatic GitHub builds (game-ci/unity-builder buildMethod).
 public static class CiBuild {
  static string Arg(string name){var a=Environment.GetCommandLineArgs();for(int i=0;i<a.Length-1;i++)if(a[i]=="-"+name)return a[i+1];return null;}
  public static void Build(){
   var target=EditorUserBuildSettings.activeBuildTarget;
   string path=Arg("customBuildPath");
   string version=Arg("buildVersion");
   if(!string.IsNullOrEmpty(version)&&version!="none")PlayerSettings.bundleVersion=version;
   if(target==BuildTarget.Android){
    AndroidBuild.ApplySettings();
    if(int.TryParse(Arg("androidVersionCode"),out int code)&&code>0)PlayerSettings.Android.bundleVersionCode=code;
    string ks=Arg("androidKeystoreName");
    if(!string.IsNullOrEmpty(ks)&&File.Exists(ks)){
     PlayerSettings.Android.useCustomKeystore=true;PlayerSettings.Android.keystoreName=ks;
     PlayerSettings.Android.keystorePass=Arg("androidKeystorePass");
     PlayerSettings.Android.keyaliasName=Arg("androidKeyaliasName");
     PlayerSettings.Android.keyaliasPass=Arg("androidKeyaliasPass");
    }
    if(string.IsNullOrEmpty(path))path="Builds/Android/DealNight.apk";
   } else {
    IconSetup.Apply();
    if(string.IsNullOrEmpty(path))path="Builds/Windows/DealNight.exe";
   }
   Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path)));
   var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{"Assets/Scenes/Main.unity"},locationPathName=path,target=target,options=BuildOptions.None});
   Debug.Log("CI build "+target+" v"+PlayerSettings.bundleVersion+": "+report.summary.result);
   EditorApplication.Exit(report.summary.result==BuildResult.Succeeded?0:1);
  }
 }
}
