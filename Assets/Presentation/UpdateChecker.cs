using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
namespace DealNight.Presentation {
 // Checks GitHub once per launch for a newer release and offers to download it.
 public class UpdateChecker : MonoBehaviour {
  const string Api="https://api.github.com/repos/DrNoisewater/DealNight-v1.0.0/releases/latest";
  const string SkipKey="update.skip";
  [Serializable] class Asset { public string name; public string browser_download_url; }
  [Serializable] class Release { public string tag_name; public string html_url; public Asset[] assets; }
  string latest, url; bool show;

  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
  static void Boot(){
   if(Application.isEditor)return;
   var go=new GameObject("UpdateChecker");DontDestroyOnLoad(go);go.AddComponent<UpdateChecker>();
  }

  IEnumerator Start(){
   using var req=UnityWebRequest.Get(Api);
   req.SetRequestHeader("Accept","application/vnd.github+json");
   req.timeout=10;
   yield return req.SendWebRequest();
   if(req.result!=UnityWebRequest.Result.Success)yield break;
   Release r;
   try{r=JsonUtility.FromJson<Release>(req.downloadHandler.text);}catch{yield break;}
   if(r==null||string.IsNullOrEmpty(r.tag_name))yield break;
   string tag=r.tag_name.TrimStart('v','V');
   if(!Version.TryParse(tag,out var remote)||!Version.TryParse(Application.version,out var local)||remote<=local)yield break;
   if(PlayerPrefs.GetString(SkipKey,"")==tag)yield break;
   url=r.html_url;
   if(r.assets!=null)foreach(var a in r.assets){
    bool apk=a.name.EndsWith(".apk",StringComparison.OrdinalIgnoreCase);
    if(Application.platform==RuntimePlatform.Android?apk:a.name.IndexOf("windows",StringComparison.OrdinalIgnoreCase)>=0){url=a.browser_download_url;break;}
   }
   latest=tag;show=true;
  }

  void OnGUI(){
   if(!show)return;
   GUI.depth=-1000;
   float s=Mathf.Max(1f,Screen.height/720f);
   float w=520*s,h=210*s;var box=new Rect((Screen.width-w)/2,(Screen.height-h)/2,w,h);
   var label=new GUIStyle(GUI.skin.label){fontSize=(int)(22*s),wordWrap=true,alignment=TextAnchor.MiddleCenter};
   var btn=new GUIStyle(GUI.skin.button){fontSize=(int)(20*s)};
   GUI.Box(box,GUIContent.none);GUI.Box(box,GUIContent.none);
   GUI.Label(new Rect(box.x+20*s,box.y+15*s,w-40*s,100*s),"Deal Night "+latest+" is available.\nYou have "+Application.version+".",label);
   float bw=(w-80*s)/3,by=box.y+h-70*s;
   if(GUI.Button(new Rect(box.x+20*s,by,bw,50*s),"Update",btn)){Application.OpenURL(url);show=false;}
   if(GUI.Button(new Rect(box.x+40*s+bw,by,bw,50*s),"Later",btn))show=false;
   if(GUI.Button(new Rect(box.x+60*s+2*bw,by,bw,50*s),"Skip",btn)){PlayerPrefs.SetString(SkipKey,latest);PlayerPrefs.Save();show=false;}
  }
 }
}
