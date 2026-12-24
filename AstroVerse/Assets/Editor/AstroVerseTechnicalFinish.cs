using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using System.IO;
using System.Linq;
public static class AstroVerseTechnicalFinish {
 [MenuItem("AstroVerse/Apply Technical Finish")]
 public static void Apply(){
  if(EditorApplication.isPlayingOrWillChangePlaymode) return;
  if(EditorSceneManager.GetActiveScene().path!="Assets/Scenes/Museum.unity"){EditorUtility.DisplayDialog("AstroVerse","Open Museum scene first.","OK");return;}
  if(GameObject.Find("Technical mineral research sample")){EditorUtility.DisplayDialog("AstroVerse","Already applied.","OK");return;}
  var player=GameObject.Find("Player"); if(!player){Debug.LogError("Player not found; no changes made.");return;}
  EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
  Directory.CreateDirectory("../AstroVerseBackups"); File.Copy("Assets/Scenes/Museum.unity","../AstroVerseBackups/Museum_technical_"+System.DateTime.Now.ToString("yyyyMMdd_HHmmss")+".unity");
  var scene=EditorSceneManager.GetActiveScene();
  var root=new GameObject("Technical mineral research sample");
  Vector3 p=player.transform.position+player.transform.right*3f+player.transform.forward*2f;
  var hits=Physics.RaycastAll(p+Vector3.up*8f,Vector3.down,30f,~0,QueryTriggerInteraction.Ignore).OrderBy(h=>h.distance);
  foreach(var h in hits){if(h.normal.y>.7f && !h.transform.IsChildOf(player.transform)){p.y=h.point.y;break;}}
  root.transform.position=p;
  var baseObj=GameObject.CreatePrimitive(PrimitiveType.Cylinder);baseObj.name="Mineral analysis tray";baseObj.transform.SetParent(root.transform,false);baseObj.transform.localPosition=new Vector3(0,.12f,0);baseObj.transform.localScale=new Vector3(1.4f,.12f,1.4f);
  var metal=AssetDatabase.LoadAssetAtPath<Material>("Assets/AstroVerseFinalGenerated/StationAlloy.mat"); if(metal)baseObj.GetComponent<Renderer>().sharedMaterial=metal;
  var sample=GameObject.CreatePrimitive(PrimitiveType.Sphere);sample.name="Gravity mineral sample - F";sample.transform.SetParent(root.transform,false);sample.transform.localPosition=new Vector3(0,.65f,0);sample.transform.localScale=Vector3.one*.45f;
  var rock=AssetDatabase.LoadAssetAtPath<Material>("Assets/AstroVerseFinalGenerated/MeteoriteLighting.mat");if(rock)sample.GetComponent<Renderer>().sharedMaterial=rock;
  var rb=sample.AddComponent<Rigidbody>();rb.mass=.6f;rb.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;rb.constraints=RigidbodyConstraints.FreezePositionX|RigidbodyConstraints.FreezePositionZ;
  sample.AddComponent<AstroVerseSamplePhysics>().player=player.transform;
  var anchor=new GameObject("Sample scanner anchor");anchor.transform.SetParent(root.transform,false);
  var scanner=GameObject.CreatePrimitive(PrimitiveType.Capsule);scanner.name="Keyframed mineral scanner";scanner.transform.SetParent(anchor.transform,false);scanner.transform.localPosition=new Vector3(0,1.5f,0);scanner.transform.localScale=new Vector3(.12f,.12f,.12f);Object.DestroyImmediate(scanner.GetComponent<Collider>());
  var holo=AssetDatabase.LoadAssetAtPath<Material>("Assets/AstroVerseFinalGenerated/AtmosphericHologram.mat");if(holo)scanner.GetComponent<Renderer>().sharedMaterial=holo;
  var controller=AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/CustomModels/Materials/EnergyCapsule.controller");if(controller)scanner.AddComponent<Animator>().runtimeAnimatorController=controller;
  var label=new GameObject("Sample instructions");label.transform.SetParent(root.transform,false);label.transform.localPosition=new Vector3(0,.95f,0);label.transform.rotation=Quaternion.LookRotation((p-player.transform.position).normalized);var text=label.AddComponent<TextMesh>();text.text="MINERAL ANALYSIS\nF - Gravity test";text.anchor=TextAnchor.MiddleCenter;text.characterSize=.075f;text.fontSize=48;text.color=new Color(1,.85f,.5f);
  root.AddComponent<AstroVersePerformanceReadout>();
  foreach(var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None)){if(l.type==LightType.Directional){l.shadows=LightShadows.Soft;l.shadowBias=.05f;l.shadowNormalBias=.4f;}}
  var cam=Camera.main;if(cam){cam.useOcclusionCulling=true;var data=cam.GetUniversalAdditionalCameraData();data.renderPostProcessing=true;data.antialiasing=AntialiasingMode.FastApproximateAntialiasing;}
  PlayerSettings.colorSpace=ColorSpace.Linear;
  EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
  EditorUtility.DisplayDialog("AstroVerse","Saved. Test F near mineral sample and F3 for FPS. Existing gameplay unchanged by this script.","OK");
 }
}
