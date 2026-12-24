using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System;
using System.Collections.Generic;

public class AstroVerseDiscoveryLog : MonoBehaviour {
    static readonly string[] Names={"Mercury","Venus","Earth","Mars","Jupiter","Saturn","Uranus","Neptune"};
    static readonly Color[] Colors={new Color(.75f,.75f,.75f),new Color(1,.65f,.2f),new Color(.2f,.8f,1),new Color(1,.35f,.2f),new Color(1,.75f,.4f),new Color(1,.9f,.5f),new Color(.3f,1,.8f),new Color(.4f,.5f,1)};
    MissionManager manager; Transform player; EnergyCrystalCollect[] crystals; PlanetData[] planets;
    bool expanded; string notice=""; float until; HashSet<string> seen=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    GUIStyle text,heading; Texture2D panel;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] static void Init(){SceneManager.sceneLoaded-=Loaded;SceneManager.sceneLoaded+=Loaded;Loaded(SceneManager.GetActiveScene(),LoadSceneMode.Single);}
    static void Loaded(Scene s,LoadSceneMode mode){if(s.name=="Museum" && !FindFirstObjectByType<AstroVerseDiscoveryLog>())new GameObject("Planet Discovery Log").AddComponent<AstroVerseDiscoveryLog>();}
    void Start(){manager=FindFirstObjectByType<MissionManager>();var p=GameObject.FindWithTag("Player");if(p)player=p.transform;crystals=FindObjectsByType<EnergyCrystalCollect>(FindObjectsInactive.Include,FindObjectsSortMode.None);planets=FindObjectsByType<PlanetData>(FindObjectsSortMode.None);foreach(var c in crystals){int i=Array.FindIndex(Names,n=>Same(n,c.planetName));var r=c.GetComponent<Renderer>();if(i>=0&&r){var b=new MaterialPropertyBlock();r.GetPropertyBlock(b);b.SetColor("_BaseColor",Colors[i]);b.SetColor("_Color",Colors[i]);b.SetColor("_EmissionColor",Colors[i]*.8f);r.SetPropertyBlock(b);}}}
    static bool Same(string a,string b)=>string.Equals(a?.Trim(),b?.Trim(),StringComparison.OrdinalIgnoreCase);
    void Update(){if(!manager)return;if(Keyboard.current!=null&&Keyboard.current.tabKey.wasPressedThisFrame&&Time.timeScale>0)expanded=!expanded;foreach(var n in Names)if(manager.IsPlanetCompleted(n)&&seen.Add(n)){notice=n.ToUpperInvariant()+" CRYSTAL COLLECTED!";until=Time.unscaledTime+3;}}
    void OnGUI(){if(!manager||Time.timeScale==0)return;if(panel==null){panel=new Texture2D(1,1);panel.SetPixel(0,0,new Color(.025f,.045f,.09f,.93f));panel.Apply();text=new GUIStyle(GUI.skin.label){fontSize=15};heading=new GUIStyle(text){fontStyle=FontStyle.Bold,fontSize=17};}var old=GUI.matrix;var oldColor=GUI.color;float scale=Mathf.Clamp(Screen.width/1280f,.65f,1.5f);GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));float w=Screen.width/scale,h=Screen.height/scale;float x=w-265,y=h*.27f;GUI.DrawTexture(new Rect(x,y,250,expanded?275:52),panel);GUI.color=new Color(1,.82f,.48f);GUI.Label(new Rect(x+12,y+5,235,25),"PLANET DISCOVERY",heading);GUI.color=Color.white;GUI.Label(new Rect(x+12,y+27,235,23),$"{manager.missionsCompleted}/8   |   TAB - Log",text);if(expanded){for(int i=0;i<8;i++){bool done=manager.IsPlanetCompleted(Names[i]);bool active=Same(manager.currentMission,Names[i]);GUI.color=done?new Color(.45f,1,.65f):active?new Color(1,.8f,.4f):Color.white;GUI.Label(new Rect(x+12,y+53+i*25,235,25),Names[i]+"   "+(done?"COLLECTED":active?"ACTIVE":"Pending"),text);}}GUI.color=new Color(1,.82f,.48f);if(player&&crystals!=null)foreach(var c in crystals)if(c&&Same(c.planetName,manager.currentMission)){GUI.Label(new Rect(w*.5f-130,h*.82f,300,25),$"{c.planetName} crystal: {Vector3.Distance(player.position,c.transform.position):0} m",heading);break;}if(Time.unscaledTime<until){GUI.DrawTexture(new Rect(w*.5f-190,h*.15f,380,40),panel);GUI.Label(new Rect(w*.5f-175,h*.15f+8,360,30),notice,heading);}GUI.matrix=old;GUI.color=oldColor;}
    void OnDestroy(){if(panel)Destroy(panel);}
}
