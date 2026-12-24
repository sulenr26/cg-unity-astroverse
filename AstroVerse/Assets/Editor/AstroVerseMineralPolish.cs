using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Linq;
using System.IO;
public static class AstroVerseMineralPolish {
 const string Dir="Assets/AstroVerseMineralVisuals";
 [MenuItem("AstroVerse/Polish Mineral Station")]
 static void Apply(){
 var scene=EditorSceneManager.GetActiveScene(); if(EditorApplication.isPlayingOrWillChangePlaymode || scene.path!="Assets/Scenes/Museum.unity"){EditorUtility.DisplayDialog("AstroVerse","Open Museum outside Play mode.","OK");return;}
 var root=GameObject.Find("Technical mineral research sample"); var player=GameObject.Find("Player"); if(!root||!player){EditorUtility.DisplayDialog("AstroVerse","Mineral station or Player not found. No changes.","OK");return;}
 if(root.GetComponent<AstroVerseMineralPrompt>()){EditorUtility.DisplayDialog("AstroVerse","Already polished.","OK");return;}
 var tray=root.transform.Find("Mineral analysis tray"); var sample=root.transform.Find("Gravity mineral sample - F"); var scanner=root.transform.Find("Sample scanner anchor/Keyframed mineral scanner"); var label=root.transform.Find("Sample instructions");
 if(!tray||!sample||!scanner||!label||!sample.GetComponent<Rigidbody>()||!sample.GetComponent<AstroVerseSamplePhysics>()){EditorUtility.DisplayDialog("AstroVerse","Original physics objects missing. No changes.","OK");return;}
 EditorSceneManager.SaveScene(scene); Directory.CreateDirectory("../AstroVerseBackups"); File.Copy(scene.path,"../AstroVerseBackups/Museum_mineral_"+System.DateTime.Now.ToString("yyyyMMdd_HHmmss_fff")+".unity");
 if(!AssetDatabase.IsValidFolder(Dir))AssetDatabase.CreateFolder("Assets","AstroVerseMineralVisuals");
 var crystal=Crystal(); var stone=Stone(tray.GetComponent<MeshFilter>().sharedMesh); var purple=Mat("Amethyst",new Color(.42f,.12f,.78f),true); var dark=Mat("Basalt",new Color(.19f,.17f,.23f),false);
 // Keep the original rigidbody, physics script, scanner animator and FPS component.
 tray.GetComponent<MeshFilter>().sharedMesh=stone; tray.GetComponent<Renderer>().sharedMaterial=dark;
 sample.GetComponent<MeshFilter>().sharedMesh=crystal; sample.GetComponent<Renderer>().sharedMaterial=purple; sample.transform.localScale=new Vector3(.45f,.65f,.45f);
 scanner.GetComponent<MeshFilter>().sharedMesh=crystal; scanner.GetComponent<Renderer>().sharedMaterial=purple;
 label.gameObject.SetActive(false); root.AddComponent<AstroVerseMineralPrompt>().player=player.transform;
 Physics.SyncTransforms(); var terrain=GameObject.Find("Continuous exploration terrain"); var ground=terrain?terrain.GetComponent<Collider>():null; bool moved=false;
 if(ground && ground.enabled && ground.gameObject.activeInHierarchy){for(int i=0;i<16;i++){float a=i*Mathf.PI/8; Vector3 p=player.transform.position+(player.transform.forward*Mathf.Cos(a)+player.transform.right*Mathf.Sin(a))*9f; RaycastHit hit; if(!ground.Raycast(new Ray(p+Vector3.up*25,Vector3.down),out hit,60)||hit.normal.y<.88f)continue; var blockers=Physics.OverlapBox(hit.point+Vector3.up*.8f,new Vector3(1.1f,.65f,1.1f),Quaternion.identity,~0,QueryTriggerInteraction.Ignore); if(blockers.Any(c=>c!=ground&&!c.transform.IsChildOf(root.transform)))continue; root.transform.position=hit.point; moved=true;break;}}
 EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets(); EditorUtility.DisplayDialog("AstroVerse",moved?"Mineral polished and relocated. Test F near the purple crystal.":"Mineral polished. No safe relocation found; original location kept.","OK");
 }
 static Material Mat(string n,Color c,bool glow){var m=new Material(Shader.Find("Universal Render Pipeline/Lit"));m.SetColor("_BaseColor",c);m.SetFloat("_Smoothness",glow ? .65f : .12f);if(glow){m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",c*.65f);}AssetDatabase.CreateAsset(m,AssetDatabase.GenerateUniqueAssetPath(Dir+"/"+n+".mat"));return m;}
 static Mesh Stone(Mesh source){var m=Object.Instantiate(source);var v=m.vertices;for(int i=0;i<v.Length;i++){var p=v[i];float k=1+.18f*Mathf.Sin(p.x*19+p.z*13);v[i]=new Vector3(p.x*k,p.y,p.z*k);}m.vertices=v;m.RecalculateNormals();m.RecalculateBounds();AssetDatabase.CreateAsset(m,AssetDatabase.GenerateUniqueAssetPath(Dir+"/Basalt.asset"));return m;}
 static Mesh Crystal(){var v=new System.Collections.Generic.List<Vector3>();var t=new System.Collections.Generic.List<int>();for(int i=0;i<6;i++){float a=i*Mathf.PI/3,b=(i+1)*Mathf.PI/3;Vector3 p=new Vector3(.36f*Mathf.Cos(a),-.25f,.36f*Mathf.Sin(a)),q=new Vector3(.36f*Mathf.Cos(b),-.25f,.36f*Mathf.Sin(b)),r=p+Vector3.up*.5f,s=q+Vector3.up*.5f;Face(v,t,p,r,q);Face(v,t,q,r,s);Face(v,t,r,new Vector3(0,.5f,0),s);Face(v,t,q,new Vector3(0,-.5f,0),p);}var m=new Mesh();m.SetVertices(v);m.SetTriangles(t,0);m.RecalculateNormals();m.RecalculateBounds();AssetDatabase.CreateAsset(m,AssetDatabase.GenerateUniqueAssetPath(Dir+"/Crystal.asset"));return m;}
 static void Face(System.Collections.Generic.List<Vector3> v,System.Collections.Generic.List<int> t,Vector3 a,Vector3 b,Vector3 c){int i=v.Count;v.Add(a);v.Add(b);v.Add(c);t.Add(i);t.Add(i+1);t.Add(i+2);}
}
