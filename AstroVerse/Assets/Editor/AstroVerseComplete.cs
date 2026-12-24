using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using TMPro;
using System.Linq;
public static class AstroVerseComplete {
 static GameObject Find(string n)=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).FirstOrDefault(t=>t.name==n)?.gameObject;
 static void Off(string n){var g=Find(n);if(g)g.SetActive(false);}
 static readonly Color Gold=new Color(.91f,.72f,.43f), Ink=new Color(.035f,.045f,.075f,.85f);
 [MenuItem("AstroVerse/Apply Complete Final")]
 public static void Apply(){var scene=SceneManager.GetActiveScene();var world=Find("AstroVerse_FinalWorld");var player=Find("Player");if(EditorApplication.isPlaying||scene.name!="Museum"||!world||!player||Find("Complete Final")){EditorUtility.DisplayDialog("Final","Open Museum outside Play Mode; apply once.","OK");return;}
 if(!EditorSceneManager.SaveScene(scene,AssetDatabase.GenerateUniqueAssetPath("Assets/Scenes/Museum_BeforeComplete.unity"),true))return;
 var root=new GameObject("Complete Final");root.transform.SetParent(world.transform,false);
 string[] names={"Mercury","Venus","Earth","Mars","Jupiter","Saturn","Uranus","Neptune"};
 foreach(var n in names){var planet=Find(n+"_Planet");if(!planet)continue;var g=new GameObject(n+" discovery label");g.transform.SetParent(root.transform,false);var txt=g.AddComponent<TextMeshPro>();txt.text=n.ToUpperInvariant();txt.fontSize=4;txt.color=Gold;txt.alignment=TextAlignmentOptions.Center;txt.rectTransform.sizeDelta=new Vector2(9,1.5f);var b=g.AddComponent<AstroVerseWorldLabel>();b.target=planet.transform;b.height=Mathf.Max(2.5f,planet.transform.lossyScale.y*.6f+1);g.transform.position=planet.transform.position+Vector3.up*b.height;}
 foreach(var t in world.GetComponentsInChildren<Transform>(true))if(t.name=="Sector sign"||t.name=="Research station architecture")t.gameObject.SetActive(false);
 Off("SciFi_EnergyPanel");Off("CustomLighting_TestSphere");
 var earth=Find("Earth_Planet");if(earth){var p=earth.transform.position+new Vector3(0,0,6);var terrain=Find("Continuous exploration terrain");RaycastHit hit;if(terrain&&terrain.GetComponent<Collider>()&&terrain.GetComponent<Collider>().Raycast(new Ray(new Vector3(p.x,30,p.z),Vector3.down),out hit,60))p.y=hit.point.y+1.1f;else p.y=1.1f;player.transform.position=p;player.transform.rotation=Quaternion.LookRotation(new Vector3(earth.transform.position.x-p.x,0,earth.transform.position.z-p.z));}
 var j=Find("Jupiter Exploration Sector");if(j){var door=Find("SciFi_AutomaticDoor");if(door){door.transform.position=j.transform.position+new Vector3(0,0,3.6f);door.transform.rotation=Quaternion.identity;}var platform=Find("CustomEnergyPlatform");if(platform)platform.transform.position=j.transform.position+new Vector3(-3,.2f,3);}
 var rock=Find("Mercury Exploration Sector");var mat=AssetDatabase.LoadAssetAtPath<Material>("Assets/AstroVerseFinalGenerated/MeteoriteLighting.mat");if(rock&&mat){var r=rock.GetComponentsInChildren<MeshRenderer>().FirstOrDefault(x=>x.name=="Eroded formation");if(r)r.sharedMaterial=mat;}
 foreach(var h in Object.FindObjectsByType<HUDController>(FindObjectsInactive.Include,FindObjectsSortMode.None)){foreach(var t in new[]{h.crystalCountText,h.missionCountText,h.currentMissionText})if(t){t.color=Gold;for(var p=t.transform.parent;p;p=p.parent){var im=p.GetComponent<Image>();if(im){im.color=Ink;break;}}}}
 var sector=Find("SectorHUD");if(sector&&sector.GetComponent<TMP_Text>())sector.GetComponent<TMP_Text>().color=Gold;
 foreach(var n in new[]{"Earth","Venus"}){var g=Find(n+" Exploration Sector Bezier flow");if(!g)continue;var uv=g.GetComponent<AnimatedUV>();if(uv){uv.speedX=0;uv.speedY=n=="Earth"?.15f:.08f;}var r=g.GetComponent<Renderer>();if(r)r.shadowCastingMode=ShadowCastingMode.Off;}
 foreach(var v in Object.FindObjectsByType<Volume>(FindObjectsInactive.Exclude,FindObjectsSortMode.None))if(v.sharedProfile&&v.sharedProfile.TryGet<Bloom>(out var bloom)){bloom.intensity.Override(.08f);bloom.threshold.Override(2f);EditorUtility.SetDirty(v.sharedProfile);}
 var sky=Find("Distant ringed world");if(sky){var r=sky.GetComponent<Renderer>();if(r&&r.sharedMaterial){r.sharedMaterial.SetColor("_EmissionColor",Color.black);EditorUtility.SetDirty(r.sharedMaterial);}}
 var sun=Find("Directional Light");if(sun&&sun.GetComponent<Light>()){var l=sun.GetComponent<Light>();l.intensity=1.15f;l.shadows=LightShadows.Soft;l.shadowBias=.05f;l.shadowNormalBias=.3f;}
 if(j){var g=new GameObject("Research station light probes");g.transform.SetParent(root.transform,false);g.transform.position=j.transform.position;var lp=g.AddComponent<LightProbeGroup>();lp.probePositions=new[]{new Vector3(-4,1,-3),new Vector3(4,1,-3),new Vector3(-4,1,5),new Vector3(4,1,5),new Vector3(-4,4,-3),new Vector3(4,4,-3),new Vector3(-4,4,5),new Vector3(4,4,5)};}
 AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(scene);EditorUtility.DisplayDialog("Final","Applied. Save and test. Light probes require baking.","OK");}
}
