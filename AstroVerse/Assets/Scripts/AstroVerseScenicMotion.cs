using UnityEngine;
using TMPro;
public class AstroVerseScenicMotion : MonoBehaviour {
 public Transform[] plants, crystals; public TextMeshPro[] labels; public Transform[] planets; public Transform sky;
 Quaternion[] rotations; Vector3[] scales;
 void Start(){rotations=new Quaternion[plants.Length];for(int i=0;i<plants.Length;i++)if(plants[i])rotations[i]=plants[i].localRotation;scales=new Vector3[crystals.Length];for(int i=0;i<crystals.Length;i++)if(crystals[i])scales[i]=crystals[i].localScale;}
 void LateUpdate(){float t=Time.time;for(int i=0;i<plants.Length;i++)if(plants[i])plants[i].localRotation=rotations[i]*Quaternion.Euler(2*Mathf.Sin(t*.8f+i),0,2*Mathf.Cos(t*.7f+i));for(int i=0;i<crystals.Length;i++)if(crystals[i])crystals[i].localScale=scales[i]*(1+.045f*Mathf.Sin(t*1.7f+i));if(sky)sky.Rotate(Vector3.up,Time.deltaTime*.25f,Space.World);var cam=Camera.main;if(!cam)return;for(int i=0;i<labels.Length;i++){if(!labels[i]||!planets[i])continue;var l=labels[i];l.transform.position=planets[i].position+Vector3.up*(Mathf.Max(2,planets[i].lossyScale.y*.5f)+1.2f);l.transform.rotation=cam.transform.rotation;l.color=new Color(1,.85f,.55f);l.fontSize=3.5f;}}
}
