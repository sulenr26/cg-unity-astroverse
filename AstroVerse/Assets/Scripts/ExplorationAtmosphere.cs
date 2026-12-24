using UnityEngine;
using TMPro;
public class ExplorationAtmosphere : MonoBehaviour {
 public Transform player; public Vector3[] centers; public Color[] colors; public string[] regionNames; public TMP_Text regionText; public Light sun;
 void Update(){ if(!player || centers==null || centers.Length==0)return; int best=0; float d=float.MaxValue; for(int i=0;i<centers.Length;i++){float x=(player.position-centers[i]).sqrMagnitude;if(x<d){d=x;best=i;}} RenderSettings.fogColor=Color.Lerp(RenderSettings.fogColor,colors[best]*.55f,Time.deltaTime*1.5f); if(sun) sun.color=Color.Lerp(sun.color,Color.Lerp(Color.white,colors[best],.28f),Time.deltaTime); if(regionText)regionText.text="SECTOR / "+regionNames[best]; }
}
