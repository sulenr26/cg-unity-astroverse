using UnityEngine;
public class AstroVerseWorldLabel : MonoBehaviour {
 public Transform target; public float height=3f;
 void LateUpdate(){if(!target)return;transform.position=target.position+Vector3.up*height;var c=Camera.main;if(c)transform.rotation=c.transform.rotation;}
}
