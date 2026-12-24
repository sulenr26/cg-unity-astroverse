using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using TMPro;
using System.Linq;
public static class AstroVerseStability {
 [MenuItem("AstroVerse/Repair Final Scene")]
 public static void Apply(){
 var scene=SceneManager.GetActiveScene(); if(EditorApplication.isPlaying||scene.name!="Museum") {EditorUtility.DisplayDialog("Repair","Open Museum outside Play Mode.","OK");return;}
 var all=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).ToArray();
 Transform Find(string n)=>all.FirstOrDefault(t=>t.name.Trim()==n);
 var player=Find("Player");var earth=Find("Earth_Planet");var ground=Find("Continuous exploration terrain");
 if(!player||!earth||!ground){EditorUtility.DisplayDialog("Repair","Missing Player, Earth or terrain. No changes made.","OK");return;}
 if(!EditorSceneManager.SaveScene(scene,AssetDatabase.GenerateUniqueAssetPath("Assets/Scenes/Museum_BeforeRepair.unity"),true))return;
 foreach(var v in all.Select(t=>t.GetComponent<Volume>()).Where(v=>v&&v.sharedProfile))if(v.sharedProfile.TryGet<Bloom>(out var b)){b.active=false;b.intensity.Override(0);EditorUtility.SetDirty(v.sharedProfile);}
 foreach(var t in all){if(t.name=="SciFi_AutomaticDoor"||t.name=="SciFi_EnergyPanel"||t.name=="CustomLighting_TestSphere"||t.name=="Research station architecture"||t.name=="Sector sign"||t.name.Trim().EndsWith("_Label"))t.gameObject.SetActive(false);}
 // Keep procedural orbit geometry but use a restrained non-emissive material.
 var ring=Find("Earth_OrbitRing");if(ring){var r=ring.GetComponent<Renderer>();if(r){var m=AssetDatabase.LoadAssetAtPath<Material>("Assets/AstroVerseFinalGenerated/RepairOrbit.mat");if(!m){m=new Material(Shader.Find("Universal Render Pipeline/Unlit"));m.SetColor("_BaseColor",new Color(.36f,.43f,.52f));AssetDatabase.CreateAsset(m,"Assets/AstroVerseFinalGenerated/RepairOrbit.mat");}r.sharedMaterial=m;}var pr=ring.GetComponent<ProceduralOrbitRing>();if(pr){pr.radius=2.5f;pr.ringWidth=.025f;}}
 foreach(var n in new[]{"Earth","Mercury","Venus","Mars","Jupiter","Saturn","Uranus","Neptune"}){var p=Find(n+"_Planet");if(!p)continue;var r=p.GetComponent<Renderer>();var m=AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/"+n+"_Material.mat");if(r&&m)r.sharedMaterial=m;}
 // Hide only decorative geometry near the spawn; never disable mission objects.
 var collider=ground.GetComponent<Collider>();Vector3 spawn=earth.position+new Vector3(0,0,10);if(collider&&collider.Raycast(new Ray(new Vector3(spawn.x,40,spawn.z),Vector3.down),out var hit,100))spawn.y=hit.point.y+1.1f;else spawn.y=1.1f;
 foreach(var t in all){if(!t.gameObject.activeInHierarchy)continue;var n=t.name;if(n!="Eroded formation"&&n!="Alien tree trunk"&&n!="Luminous mushroom canopy"&&n!="Tree trunk"&&n!="Tree crown"&&n!="Faceted crystal")continue;var delta=t.position-spawn;delta.y=0;if(delta.magnitude<4)t.gameObject.SetActive(false);}
 player.position=spawn;player.rotation=Quaternion.LookRotation(Vector3.ProjectOnPlane(earth.position-spawn,Vector3.up));
 var gold=new Color(.94f,.78f,.52f);var ink=new Color(.045f,.06f,.10f,.92f);
 foreach(var t in all){var txt=t.GetComponent<TMP_Text>();if(txt&&t.GetComponentInParent<Canvas>())txt.color=gold;var im=t.GetComponent<Image>();if(im&&t.GetComponentInParent<Canvas>()&&im.color.g>.35f&&im.color.b>.35f&&im.color.r<.35f)im.color=ink;}
 foreach(var t in all){if(!t.name.EndsWith(" discovery label"))continue;var txt=t.GetComponent<TextMeshPro>();if(txt){txt.color=gold;txt.fontSize=3;}}
 var info=Find("PlanetInfoPanel");if(info)info.gameObject.SetActive(false);
 AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);EditorUtility.DisplayDialog("Repair","Saved. Play-test the spawn, labels and missions.","OK");
 }
}
