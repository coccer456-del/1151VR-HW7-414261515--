using UnityEngine;
using System.Collections.Generic;
public class CoinDirector:MonoBehaviour{
    [Min(1)]public float duration=60;public CoinFactory factory;public CoinPlayer player;
    public int Money{get;private set;}public float Remaining{get;private set;}public bool Playing=>Remaining>0;
    int count,best; AudioSource audioSource;AudioClip low,mid,high;
    Texture2D rounded; GUIStyle small,large,center,button; readonly List<Pop> pops=new List<Pop>();
    class Pop{public Vector3 p;public int value;public float life=1;}
    void Awake(){Remaining=duration;best=PlayerPrefs.GetInt("CoinCatchDeluxeBest",0);audioSource=gameObject.AddComponent<AudioSource>();audioSource.playOnAwake=false;audioSource.spatialBlend=0;low=Tone(520);mid=Tone(680);high=Tone(900);}
    AudioClip Tone(float f){int n=7200;var a=new float[n];for(int i=0;i<n;i++){float t=i/44100f;a[i]=.22f*Mathf.Min(1,t*250)*Mathf.Exp(-t*22)*(Mathf.Sin(2*Mathf.PI*f*t)+.35f*Mathf.Sin(2*Mathf.PI*f*1.5f*t));}var c=AudioClip.Create("Coin chime",n,1,44100,false);c.SetData(a,0);return c;}
    void Update(){if(Playing){Remaining=Mathf.Max(0,Remaining-Time.deltaTime);if(!Playing){best=Mathf.Max(best,Money);PlayerPrefs.SetInt("CoinCatchDeluxeBest",best);PlayerPrefs.Save();}}
        for(int i=pops.Count-1;i>=0;i--){pops[i].life-=Time.deltaTime;pops[i].p+=Vector3.up*Time.deltaTime*.85f;if(pops[i].life<=0)pops.RemoveAt(i);}
        if(!Playing){bool restart=false;
#if ENABLE_INPUT_SYSTEM
            var k=UnityEngine.InputSystem.Keyboard.current;restart=k!=null&&k.rKey.wasPressedThisFrame;
#elif ENABLE_LEGACY_INPUT_MANAGER
            restart=Input.GetKeyDown(KeyCode.R);
#endif
            if(restart)Restart();}}
    public void AddMoney(int value,Vector3 p){if(!Playing)return;Money+=value;count++;pops.Add(new Pop{p=p,value=value});audioSource.PlayOneShot(value==1000?high:value==100?mid:low);}
    public void AddMoney(int value){AddMoney(value,player?player.transform.position:Vector3.zero);}
    void Restart(){foreach(var c in FindObjectsByType<FallingCoin>(FindObjectsSortMode.None)){c.gameObject.SetActive(false);Destroy(c.gameObject);}Money=0;count=0;pops.Clear();Remaining=duration;if(player)player.ResetPlayer();if(factory)factory.ResetFactory();}
    static Color C(float r,float g,float b,float a=1)=>new Color(r,g,b,a);
    void Init(){if(rounded)return;rounded=new Texture2D(48,48,TextureFormat.RGBA32,false);rounded.hideFlags=HideFlags.HideAndDontSave;for(int y=0;y<48;y++)for(int x=0;x<48;x++){float dx=Mathf.Max(0,Mathf.Abs(x-23.5f)-12),dy=Mathf.Max(0,Mathf.Abs(y-23.5f)-12);rounded.SetPixel(x,y,new Color(1,1,1,Mathf.Clamp01(11.5f-Mathf.Sqrt(dx*dx+dy*dy))));}rounded.Apply();
        small=new GUIStyle(GUI.skin.label){fontSize=15,fontStyle=FontStyle.Bold};small.normal.textColor=Color.white;
        large=new GUIStyle(small){fontSize=32};center=new GUIStyle(small){alignment=TextAnchor.MiddleCenter};button=new GUIStyle(GUI.skin.button){fontSize=20,fontStyle=FontStyle.Bold};}
    void Panel(Rect r,Color c){var old=GUI.color;GUI.color=c;GUI.DrawTexture(r,rounded,ScaleMode.StretchToFill,true);GUI.color=old;}
    void Bar(Rect r,Color c){var old=GUI.color;GUI.color=c;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=old;}
    void Label(Rect r,string t,GUIStyle s,Color c){var old=s.normal.textColor;s.normal.textColor=c;GUI.Label(r,t,s);s.normal.textColor=old;}
    void OnGUI(){Init();var old=GUI.matrix;float scale=Mathf.Min(Screen.width/960f,Screen.height/540f);float w=Screen.width/scale,h=Screen.height/scale;GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
        var ink=C(.035f,.075f,.11f,.94f);var muted=C(.63f,.78f,.82f);var gold=C(1,.79f,.34f);
        Panel(new Rect(20,18,215,94),ink);Label(new Rect(35,25,180,22),"MONEY  /  SCORE",small,muted);Label(new Rect(35,48,190,50),"$"+Money.ToString("N0"),large,gold);
        Panel(new Rect(w-235,18,215,94),ink);Label(new Rect(w-220,25,180,22),"TIMER  /  SECONDS",small,muted);Label(new Rect(w-220,47,180,43),Mathf.CeilToInt(Remaining).ToString("00"),large,Remaining<=10?C(1,.42f,.36f):Color.white);Bar(new Rect(w-220,94,185,4),C(.2f,.3f,.35f));Bar(new Rect(w-220,94,185*Mathf.Clamp01(Remaining/Mathf.Max(1,duration)),4),gold);
        Label(new Rect(w/2-140,15,280,25),"C O I N   C A T C H",center,Color.white);Label(new Rect(w/2-150,40,300,22),"GOLD 1000   /   SILVER 100   /   COPPER 10",center,muted);
        Panel(new Rect(w/2-180,h-44,360,32),ink);Label(new Rect(w/2-180,h-44,360,32),"A / D   or   LEFT / RIGHT     •     Move the bowl",center,muted);
        if(Camera.main){foreach(var pop in pops){var q=Camera.main.WorldToScreenPoint(pop.p);if(q.z>0){Color col=pop.value==1000?gold:pop.value==100?C(.8f,.9f,1):C(1,.65f,.42f);col.a=Mathf.Clamp01(pop.life*2);Label(new Rect(q.x/scale-75,(Screen.height-q.y)/scale-32,160,44),"+"+pop.value,large,col);}}}
        if(!Playing){Bar(new Rect(0,0,w,h),C(.015f,.035f,.06f,.78f));float x=w/2-205,y=h/2-145;Panel(new Rect(x,y,410,290),ink);Label(new Rect(x,y+18,410,32),"TIME'S UP  /  FINAL SCORE",center,muted);var scoreStyle=new GUIStyle(large){alignment=TextAnchor.MiddleCenter,fontSize=50};Label(new Rect(x,y+56,410,70),"$"+Money.ToString("N0"),scoreStyle,gold);Label(new Rect(x,y+130,410,28),"Coins caught: "+count+"     Best: $"+best.ToString("N0"),center,Color.white);if(GUI.Button(new Rect(x+65,y+190,280,48),"PLAY AGAIN",button))Restart();Label(new Rect(x,y+244,410,28),"or press R",center,muted);}
        GUI.matrix=old;
    }
    void OnDestroy(){if(rounded)Destroy(rounded);if(low)Destroy(low);if(mid)Destroy(mid);if(high)Destroy(high);}
}
