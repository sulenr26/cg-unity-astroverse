using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.UI;
using TMPro;
using System.Linq;
public static class AstroVerseFinalVisualPolish {
 [MenuItem("AstroVerse/Apply Final Visual Polish")]
 static void Apply(){var s=SceneManager.GetActiveScene();if(s.name!="Museum"||EditorApplication.isPlaying){EditorUtility.DisplayDialog("AstroVerse","Open Museum outside Play mode.","OK");return;}if(!EditorSceneManager.SaveScene(s,AssetDatabase.GenerateUniqueAssetPath("Assets/Scenes/Museum_BeforeFinalPolish.unity"),true))return;
 var all=s.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).ToArray();foreach(var t in all){var l=t.GetComponent<Light>();if(l&&l.type==LightType.Directional){l.color=new Color(1,.78f,.57f);l.intensity=1.35f;l.transform.rotation=Quaternion.Euler(28,-40,0);}if(t.name=="HUDCanvas"){foreach(var im in t.GetComponentsInChildren<Image>(true)){if(im.color.a>.15f&&im.color.b>im.color.r)im.color=new Color(.035f,.075f,.14f,.88f);}foreach(var txt in t.GetComponentsInChildren<TMP_Text>(true))txt.color=new Color(1,.91f,.72f);}}
 RenderSettings.ambientMode=AmbientMode.Flat;RenderSettings.ambientLight=new Color(.46f,.42f,.52f);RenderSettings.fog=true;RenderSettings.fogMode=FogMode.ExponentialSquared;RenderSettings.fogColor=new Color(.30f,.23f,.35f);RenderSettings.fogDensity=.006f;
 EditorSceneManager.MarkSceneDirty(s);EditorSceneManager.SaveScene(s);EditorUtility.DisplayDialog("AstroVerse","Visual polish saved. Discovery log is automatic in Play mode.","OK");}
}
