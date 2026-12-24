using UnityEngine;
public class AstroVerseMineralPrompt : MonoBehaviour {
 public Transform player;
 void OnGUI(){if(!player || Time.timeScale<=0 || Vector3.Distance(player.position,transform.position)>3.5f)return;
 var style=new GUIStyle(GUI.skin.box){fontSize=16,alignment=TextAnchor.MiddleCenter}; style.normal.textColor=new Color(1f,.88f,.65f);
 GUI.Box(new Rect((Screen.width-300)/2f,Screen.height*.72f,300,34),"F - Analyze mineral",style);}
}
