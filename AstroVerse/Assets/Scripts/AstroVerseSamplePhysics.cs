using UnityEngine;
using UnityEngine.InputSystem;
[RequireComponent(typeof(Rigidbody))]
public class AstroVerseSamplePhysics : MonoBehaviour {
    public Transform player;
    Rigidbody body;
    bool launch;
    Vector3 origin;
    void Awake(){ body=GetComponent<Rigidbody>(); origin=transform.position; }
    void Update(){ if(player && Vector3.Distance(player.position,transform.position)<4f && Keyboard.current!=null && Keyboard.current.fKey.wasPressedThisFrame && Time.timeScale>0) launch=true; }
    void FixedUpdate(){ if(launch){ body.AddForce(Vector3.up*3.5f,ForceMode.Impulse); launch=false; } if(transform.position.y<origin.y-8){ body.position=origin; body.linearVelocity=Vector3.zero; body.angularVelocity=Vector3.zero; } }
    void OnCollisionEnter(Collision c){ if(c.relativeVelocity.magnitude>1f) Debug.Log("Mineral sample collision: "+c.gameObject.name); }
}
