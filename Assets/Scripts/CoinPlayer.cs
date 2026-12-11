using UnityEngine;
public class CoinPlayer : MonoBehaviour {
    public float speed=10f, limit=7.5f;
    public CoinDirector director;
    float velocity;
    void Update(){
        if(!director || !director.Playing){velocity=0;return;}
        float x=0;
#if ENABLE_INPUT_SYSTEM
        var k=UnityEngine.InputSystem.Keyboard.current;
        if(k!=null){if(k.aKey.isPressed||k.leftArrowKey.isPressed)x--;if(k.dKey.isPressed||k.rightArrowKey.isPressed)x++;}
#elif ENABLE_LEGACY_INPUT_MANAGER
        x=Input.GetAxisRaw("Horizontal");
#endif
        velocity=Mathf.MoveTowards(velocity,x*speed,55f*Time.deltaTime);
        var p=transform.position;p.x=Mathf.Clamp(p.x+velocity*Time.deltaTime,-limit,limit);transform.position=p;
    }
    public void ResetPlayer(){velocity=0;var p=transform.position;p.x=0;transform.position=p;}
}
