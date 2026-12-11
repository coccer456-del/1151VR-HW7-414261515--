# 1151VR-HW7-414261515--

<img width="949" height="488" alt="image" src="https://github.com/user-attachments/assets/750d2f42-2fc0-4709-8fdc-fd779cff7dcf" />

https://youtu.be/dPb9fIK11Vg

https://github.com/coccer456-del/1151VR-HW7-414261515--

# 製作流程和相關操作

## 3D角色及場景建立

這次主要利用AI協助撰寫程式及建立3D模型。與上次作業不同的是，這次將玩家角色設計成一個陶瓷碗，並加入金色邊框及眼睛，使角色外觀看起來更精緻。

碗的部分並不是直接使用Unity內建的Cylinder，而是透過Mesh建立模型。

```csharp
vertices.Add(new Vector3(
    profile[j].x * Mathf.Cos(t),
    profile[j].y,
    profile[j].x * Mathf.Sin(t)
));
```

利用Sin及Cos計算圓周上的頂點座標，再將不同高度的頂點連接成三角形，形成具有內外壁的碗。

場景則使用深藍色背景、地板及冷暖兩種燈光，讓硬幣及角色的立體感更加明顯。

## 角色移動及位置限制

玩家可以使用A、D或左右方向鍵控制碗的移動。

這次一樣使用新版Input System中的Keyboard.current接收鍵盤輸入。

```csharp
if(k.aKey.isPressed || k.leftArrowKey.isPressed)
    x--;

if(k.dKey.isPressed || k.rightArrowKey.isPressed)
    x++;
```

與上次九宮格的移動方式不同，這次玩家可以在一定範圍內自由左右移動。

```csharp
velocity = Mathf.MoveTowards(
    velocity, x * speed, 55f * Time.deltaTime
);
```

利用MoveTowards讓角色逐漸加速及減速，而不是按下按鍵後立即以最大速度移動。

```csharp
p.x = Mathf.Clamp(
    p.x + velocity * Time.deltaTime,
    -limit, limit
);

transform.position = p;
```

再利用Clamp限制角色的X座標，避免角色移出遊戲畫面。

## 硬幣模型及Prefab建立

這次共有三種掉落物，分別為金幣、銀幣及銅幣。

| 種類 | 金額 | 生成機率 |
|---|---:|---:|
| Gold | 1000 | 15% |
| Silver | 100 | 30% |
| Copper | 10 | 55% |

先利用Cylinder建立硬幣的基本形狀，再加入凸起的邊框、中央圖案及不同的金屬材質。

最後將三種硬幣分別製作成Prefab，並掛上Rigidbody、Collider及FallingCoin腳本，方便Factory重複生成物件。

## 掉落物的隨機生成

Factory主要負責控制硬幣的生成時間、位置、種類及掉落速度。

```csharp
float r = Random.value;

var prefab = r < goldRate ? gold :
             r < goldRate + silverRate ? silver :
             copper;
```

Random.value會產生0至1之間的隨機數值，透過不同的範圍來決定生成哪一種硬幣。

當GoldRate為0.15、SilverRate為0.30時：

- 0至0.15之間生成金幣。
- 0.15至0.45之間生成銀幣。
- 其餘生成銅幣。

```csharp
var c = Instantiate(
    prefab,
    new Vector3(
        Random.Range(-horizontalRange, horizontalRange),
        spawnY, 0
    ),
    Quaternion.identity
);
```

利用Random.Range決定硬幣生成時的X座標，使硬幣可以從畫面上方不同的位置掉落。

另外，每個硬幣的掉落速度也會有些微差異。

```csharp
c.speed = speed * Random.Range(.85f, 1.15f);
```

## 硬幣掉落及旋轉

FallingCoin腳本主要負責硬幣生成後的移動及旋轉。

```csharp
transform.position +=
    Vector3.down * speed * Time.deltaTime;
```

Vector3.down代表向下的方向，乘上speed及Time.deltaTime後，便可以讓硬幣以一定速度向下移動。

```csharp
angle += 135f * Time.deltaTime;

visual.localRotation =
    Quaternion.Euler(12, angle, 8);
```

透過持續改變旋轉角度，使硬幣在掉落的過程中具有旋轉效果。

```csharp
if(transform.position.y < -3.5f)
    Destroy(gameObject);
```

當硬幣掉到指定高度以下時，就會自動Destroy，避免場景中累積過多不需要的物件。

## 碰撞判斷及金錢計算

在碗的開口處建立BoxCollider，並開啟Is Trigger，用來判斷是否接到硬幣。

```csharp
void OnTriggerEnter(Collider other)
{
    if(collected || !director ||
       !director.Playing ||
       !other.GetComponentInParent<CoinPlayer>())
        return;

    collected = true;

    director.AddMoney(value, transform.position);

    Destroy(gameObject);
}
```

當硬幣與玩家的Trigger發生碰撞時，會呼叫Director中的AddMoney，將該硬幣的金額加入玩家目前持有的金錢。

這邊一樣使用collected這個bool變數，避免同一個硬幣被重複計算。

## Director及UI介面

Director主要負責更新金錢、倒數時間、遊戲狀態及UI。

```csharp
public float duration = 60;

public bool Playing => Remaining > 0;
```

遊戲總時間設定為60秒，當Remaining大於0時，代表遊戲仍在進行。

```csharp
Remaining = Mathf.Max(
    0, Remaining - Time.deltaTime
);
```

利用Time.deltaTime持續扣除剩餘時間，再使用Mathf.Max避免時間出現負數。

UI的部分這次使用OnGUI製作，主要包含：

- Money：目前持有的金錢。
- Timer：剩餘遊戲時間。
- Progress Bar：剩餘時間進度條。
- Final Score：遊戲結束後的最終金額。
- Best Score：最高紀錄。
- Play Again：重新開始遊戲。

當剩餘時間小於或等於10秒時，倒數時間會變成紅色，提醒玩家遊戲即將結束。

## 音效及視覺效果

為了讓接取硬幣時更有回饋感，這次加入不同音高的音效及浮動加分文字。

```csharp
audioSource.PlayOneShot(
    value == 1000 ? high :
    value == 100 ? mid : low
);
```

根據接到的硬幣種類播放不同的音效，金幣使用較高的音高，銅幣則使用較低的音高。

接到硬幣後也會在畫面中顯示對應的加分文字，例如+1000、+100及+10。

## 遊戲參數調整

Factory中的參數可以直接透過Unity Inspector進行調整。

| 參數 | 預設數值 | 功能 |
|---|---:|---|
| Interval | 0.55秒 | 硬幣生成間隔 |
| Speed | 4.3 | 硬幣基礎掉落速度 |
| GoldRate | 0.15 | 金幣生成機率 |
| SilverRate | 0.30 | 銀幣生成機率 |
| HorizontalRange | 7.5 | 水平生成範圍 |
| SpawnY | 10.8 | 硬幣生成高度 |
| Duration | 60秒 | 遊戲總時間 |

如果想提高遊戲難度，可以縮短Interval及提高Speed，或者降低金幣的生成機率，讓玩家需要更精準地控制角色才能取得高分。

## 遊戲結束及重新開始

當倒數時間歸零後，Factory會停止生成硬幣，角色及硬幣也會停止移動，並顯示遊戲結算畫面。

最高金額則透過PlayerPrefs儲存，使玩家重新開啟遊戲後仍能保留最高紀錄。

玩家可以按下R或點擊Play Again重新開始遊戲，不需要重新載入整個場景。

## 製作心得

這次與上次作業的主要差別是角色的移動方式及整體美術設計。上次使用九宮格限制籐籃的位置，這次則改成自由左右移動，並加入加速及減速，使操作更加自然。

另外，這次除了完成物件生成、碰撞判斷及分數計算等基本功能，也透過Mesh建立具有內外壁的碗，加入金屬材質、燈光、旋轉動畫及音效，使整個遊戲不只是能夠運作，畫面及操作體驗也更加完整。
