using UnityEngine;
public class FallingCoin:MonoBehaviour{
    public int value=10;public float speed=4.3f;public CoinDirector director;public Transform visual;
    bool collected;float angle;
    void Awake(){angle=Random.Range(0f,360f);}
    void Update(){if(collected||!director||!director.Playing)return;
        transform.position+=Vector3.down*speed*Time.deltaTime;
        angle+=135f*Time.deltaTime;if(visual)visual.localRotation=Quaternion.Euler(12,angle,8);
        if(transform.position.y< -3.5f)Destroy(gameObject);
    }
    void OnTriggerEnter(Collider other){if(collected||!director||!director.Playing||!other.GetComponentInParent<CoinPlayer>())return;
        collected=true;director.AddMoney(value,transform.position);Destroy(gameObject);
    }
}
