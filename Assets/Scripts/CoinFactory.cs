using UnityEngine;
public class CoinFactory:MonoBehaviour{
    public FallingCoin gold,silver,copper;
    public CoinDirector director;
    [Min(.05f)] public float interval=.55f;
    [Min(.1f)] public float speed=4.3f;
    [Range(0,1)] public float goldRate=.15f,silverRate=.30f;
    public float horizontalRange=7.5f,spawnY=10.8f;
    float elapsed;
    public void ResetFactory(){elapsed=interval;}
    void Update(){if(!director||!director.Playing)return;elapsed+=Time.deltaTime;if(elapsed<Mathf.Max(.05f,interval))return;elapsed=0;
        float r=Random.value;var prefab=r<goldRate?gold:r<goldRate+silverRate?silver:copper;if(!prefab)return;
        var c=Instantiate(prefab,new Vector3(Random.Range(-horizontalRange,horizontalRange),spawnY,0),Quaternion.identity);
        c.director=director;c.speed=speed*Random.Range(.85f,1.15f);
    }
}
