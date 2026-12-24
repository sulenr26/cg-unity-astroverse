using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Linq;
using System.Collections.Generic;
using System.IO;

public static class AstroVerseHillLanding {
 [MenuItem("AstroVerse/Place Landing Platform on Hill")]
 static void Place(){
 if(EditorApplication.isPlayingOrWillChangePlaymode)return;
 var p=GameObject.Find("CustomEnergyPlatform");var player=GameObject.Find("Player");
 if(!p||!player||p.scene.name!="Museum"){EditorUtility.DisplayDialog("Landing","Open Museum first.","OK");return;}
 var cc=player.GetComponent<CharacterController>();var rs=p.GetComponentsInChildren<MeshRenderer>().Where(r=>r.enabled).ToArray();
 if(!cc||rs.Length==0)return;
 Bounds b=rs[0].bounds;foreach(var r in rs)b.Encapsulate(r.bounds);
 var temp=new List<GameObject>();var surfaces=new List<Collider>();
 try{
 // Measure the actual visible meshes, not just the original terrain collider.
 foreach(var f in Object.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None)){
 var r=f.GetComponent<MeshRenderer>();string n=f.name.ToLowerInvariant();
 if(!r||!r.enabled||!f.sharedMesh||!(n.Contains("terrain")||n.Contains("ground")||n.Contains("mountain horizon")||n.Contains("museum_floor")))continue;
 if(f.transform.IsChildOf(p.transform))continue;
 var g=new GameObject("Temporary landing surface");g.hideFlags=HideFlags.HideAndDontSave;temp.Add(g);
 g.transform.SetParent(f.transform,false);var c=g.AddComponent<MeshCollider>();c.sharedMesh=f.sharedMesh;surfaces.Add(c);
 }
 Physics.SyncTransforms();
 float best=float.NegativeInfinity,bx=0,bz=0,top=0;
 float rx=b.extents.x,rz=b.extents.z;
 for(float z=-54;z<=-39;z+=1)for(float x=-7;x<=15;x+=1){
 float lo=float.PositiveInfinity,hi=float.NegativeInfinity,center=0;bool valid=true;
 for(int i=-3;i<=3;i++)for(int j=-3;j<=3;j++){
 float h=float.NegativeInfinity;var ray=new Ray(new Vector3(x+i*rx/3,100,z+j*rz/3),Vector3.down);
 foreach(var c in surfaces)if(c.Raycast(ray,out RaycastHit hit,200))h=Mathf.Max(h,hit.point.y);
 if(float.IsNegativeInfinity(h)){valid=false;continue;}lo=Mathf.Min(lo,h);hi=Mathf.Max(hi,h);if(i==0&&j==0)center=h;
 }
 if(!valid||hi-lo>1.1f)continue;float score=center-2*(hi-lo)-.025f*Mathf.Abs(x-4);
 if(score>best){best=score;bx=x;bz=z;top=hi;}
 }
 if(float.IsNegativeInfinity(best)){EditorUtility.DisplayDialog("Landing","No safe hill site found. No changes made.","OK");return;}
 foreach(var g in temp)Object.DestroyImmediate(g);temp.Clear();
 var scene=p.scene;if(!EditorSceneManager.SaveScene(scene))return;
 string backup=Path.Combine(Path.GetDirectoryName(Application.dataPath),"LandingBackups");Directory.CreateDirectory(backup);File.Copy(scene.path,Path.Combine(backup,"Museum_"+System.DateTime.Now.ToString("yyyyMMdd_HHmmss_fff")+".unity"));
 Undo.RecordObjects(new Object[]{p.transform,player.transform},"Hill landing repair");
 // Entire visible platform above highest sampled surface, with a small safety margin.
 var shift=new Vector3(bx-b.center.x,top+.15f-b.min.y,bz-b.center.z);p.transform.position+=shift;b.center+=shift;
 var old=p.transform.Find("Landing walking surface");if(old)Undo.DestroyObjectImmediate(old.gameObject);
 var walk=new GameObject("Landing walking surface");Undo.RegisterCreatedObjectUndo(walk,"Landing collider");walk.transform.SetParent(p.transform,true);walk.transform.position=new Vector3(bx,b.max.y-.08f,bz);walk.transform.rotation=Quaternion.identity;
 var box=walk.AddComponent<BoxCollider>();var s=walk.transform.lossyScale;box.size=new Vector3(b.size.x*.72f/Mathf.Abs(s.x),.16f/Mathf.Abs(s.y),b.size.z*.72f/Mathf.Abs(s.z));
 float foot=(cc.center.y-cc.height*.5f)*player.transform.lossyScale.y;
 player.transform.position=new Vector3(bx,b.max.y-foot+.08f,bz);player.transform.rotation=Quaternion.LookRotation(new Vector3(-bx,0,-12-bz));
 PrefabUtility.RecordPrefabInstancePropertyModifications(p.transform);PrefabUtility.RecordPrefabInstancePropertyModifications(player.transform);
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
 EditorUtility.DisplayDialog("Landing",$"Hill site: {bx:F1}, {bz:F1}. Visible ground max: {top:F2}. Platform bottom: {b.min.y:F2}. Test walking off the platform.","OK");
 }finally{foreach(var g in temp)if(g)Object.DestroyImmediate(g);}
 }
}
