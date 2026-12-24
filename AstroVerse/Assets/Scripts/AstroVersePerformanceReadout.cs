using UnityEngine;
using UnityEngine.InputSystem;
public class AstroVersePerformanceReadout : MonoBehaviour {
    bool visible; float elapsed; int frames; float fps;
    void Update(){ if(Keyboard.current!=null && Keyboard.current.f3Key.wasPressedThisFrame) visible=!visible; elapsed+=Time.unscaledDeltaTime; frames++; if(elapsed>=1f){fps=frames/elapsed;elapsed=0;frames=0;} }
    void OnGUI(){if(visible) GUI.Box(new Rect(12,Screen.height/2,180,32),"FPS: "+fps.ToString("F1"));}
}
