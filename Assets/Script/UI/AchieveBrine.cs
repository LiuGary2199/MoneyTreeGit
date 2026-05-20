using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine;
using UnityEngine.UI;

/// <summary> 刮刮卡 </summary>
public class AchieveBrine : TintUIAware, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [Header("笔刷大小")] [UnityEngine.Serialization.FormerlySerializedAs("BrushRadius")]public int GoodsBeyond= 50;
    [Header("完成所需进度")] [UnityEngine.Serialization.FormerlySerializedAs("FinishPercent")]public float StrideOptimum= 0.9f;
[UnityEngine.Serialization.FormerlySerializedAs("ScratchShowList")]    public List<GameObject> AchieveFundWhom;
    bool HeStride;
[UnityEngine.Serialization.FormerlySerializedAs("MaskTexture")]    public Texture2D DungSnippet;
[UnityEngine.Serialization.FormerlySerializedAs("MaskImage")]    public RawImage DungSteal;
[UnityEngine.Serialization.FormerlySerializedAs("Effect")]    public Transform Solder;
    Texture2D _Snippet;
    int SnippetRivet;
    int SnippetBotany;
    float SnippetCourse;
    float BongoCourse;
    Camera _Punish;
    Vector2 _HoofDelicate; // 记录上一次鼠标位置
    private Color32[] _GripeServer; // 像素缓存数组
    private int _DiverSqr; // 笔刷半径平方

    int[] FourthPump= new int[2];
[UnityEngine.Serialization.FormerlySerializedAs("TargetNumTexts")]    public Text[] FourthRunPhoto;
    ScratchCardItemData[] LiftRiver= new ScratchCardItemData[9];
[UnityEngine.Serialization.FormerlySerializedAs("Items")]    public Transform[] Flock;
    private List<int> LiftChateau= new List<int>();


    public override void Display(object uiFormParams)
    {
        base.Display(uiFormParams);
        Park();
    }

    void Park()
    {
        //刮刮卡Ui部分初始化
        if (_Punish == null)
            _Punish = Camera.main;
        DungSteal.enabled = true;
        HeStride = false;
        BongoCourse = 0;
        Texture2D originalTexture = DungSnippet;
        _Snippet = new Texture2D(originalTexture.width, originalTexture.height, TextureFormat.ARGB32, false);
        SnippetRivet = _Snippet.width;
        SnippetBotany = _Snippet.height;
        _Snippet.SetPixels(originalTexture.GetPixels());
        _Snippet.Apply();
        DungSteal.texture = _Snippet;
        SnippetCourse = _Snippet.GetPixels().Length;

        //初始化像素缓存和笔刷平方
        _GripeServer = _Snippet.GetPixels32();
        _DiverSqr = GoodsBeyond * GoodsBeyond;

        //数据初始化
        for (int i = 0; i < 2; i++)
        {
            FourthPump[i] = Random.Range(1, 100);
            FourthRunPhoto[i].text = FourthPump[i].ToString();
        }

        // 生成中奖数据
        CrowdLiftChateau();
        for (int i = 0; i < 9; i++)
        {
            RewardData data = PoetHeel.WebNephewShipAtDoctorKeaMerge(RatHuskDot.instance._GateShip.scratch_data_list);
            ScratchCardItemData Ship= new ScratchCardItemData()
            {
                Run = LiftChateau[i],
                NephewSpell = data.num,
                _NephewSkin = data.type
            };
            LiftRiver[i] = Ship;
        }
        LetLiftUI();
        BongoDot.WebOpposite().DripSolder(BongoSkin.UIMusic.SFX_Scratch);
    }

    void LetLiftUI()
    {
        for (int i = 0; i < 9; i++)
        {
            Flock[i].Find("中奖数字Text").GetComponent<Text>().text = LiftRiver[i].Run.ToString();
            Flock[i].Find("金币").gameObject.SetActive(LiftRiver[i]._NephewSkin == RewardType.Gold);
            Flock[i].Find("钻石").gameObject.SetActive(LiftRiver[i]._NephewSkin == RewardType.Cash);
            Flock[i].Find("中奖金额Text").GetComponent<Text>().text = LiftRiver[i].NephewSpell.ToString();
            Flock[i].Find("中奖框").gameObject.SetActive(false);
        }
    }

    void CrowdLiftChateau()
    {
        LiftChateau.Clear();
        // 9个随机数字（非中奖数字）
        for (int i = 0; i < 9; i++)
        {
            int randomNum;
            do
            {
                randomNum = Random.Range(1, 100);
            } while (randomNum == FourthPump[0] || randomNum == FourthPump[1]);
            LiftChateau.Add(randomNum);
        }
        // 确定中奖数量
        int winCount = Random.Range(RatHuskDot.instance._GateShip.scratch_win_min_count, RatHuskDot.instance._GateShip.scratch_win_max_count);
        // 随机选择winCount个位置，将数字替换为中奖数字
        List<int> positions = new List<int>();
        for (int i = 0; i < 9; i++)
            positions.Add(i);
        // 打乱位置顺序
        for (int i = positions.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            int temp = positions[i];
            positions[i] = positions[j];
            positions[j] = temp;
        }
        // 将前winCount个位置替换为中奖数字
        for (int i = 0; i < winCount; i++)
        {
            int targetIndex = Random.Range(0, 2); // 随机选择TargetNums[0]或TargetNums[1]
            LiftChateau[positions[i]] = FourthPump[targetIndex];
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (HeStride) return;
        Vector2 currentPos = eventData.position;
        _HoofDelicate = currentPos;
        BunchAloof(eventData.position);
        FlashySnippet();
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (HeStride) return;
        // 在两点之间插值刮擦
        Vector2 currentPos = eventData.position;
        float distance = Vector2.Distance(_HoofDelicate, currentPos);
        int steps = Mathf.CeilToInt(distance / (GoodsBeyond * 0.5f));
        for (int i = 0; i <= steps; i++)
        {
            float t = steps > 0 ? (float)i / steps : 0;
            Vector2 lerpPos = Vector2.Lerp(_HoofDelicate, currentPos, t);
            BunchAloof(lerpPos);
        }
        _HoofDelicate = currentPos;
        FlashySnippet();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (HeStride) return;
        BunchAloof(eventData.position);
        FlashySnippet();
    }

    void BunchAloof(Vector2 screenPos)
    {
        Vector3 tempWorldPoint = _Punish.ScreenToWorldPoint(screenPos);
        Vector3 tempLocalPoint = DungSteal.transform.InverseTransformPoint(tempWorldPoint);
        tempLocalPoint.z = 0;
        //Effect.localPosition = tempLocalPoint;
        Vector2Int pixelPos = new Vector2Int((int)tempLocalPoint.x + SnippetRivet / 2, (int)tempLocalPoint.y + SnippetBotany / 2);
        if (pixelPos.x < 0 || pixelPos.x >= SnippetRivet || pixelPos.y < 0 || pixelPos.y >= SnippetBotany) return;
        for (int i = -GoodsBeyond; i <= GoodsBeyond; i++)
        {
            int x = pixelPos.x + i;
            if (x < 0 || x >= SnippetRivet) continue;
            for (int j = -GoodsBeyond; j <= GoodsBeyond; j++)
            {
                int y = pixelPos.y + j;
                if (y < 0 || y >= SnippetBotany) continue;
                if (i * i + j * j > _DiverSqr) continue;
                int pixelIndex = y * SnippetRivet + x;
                Color32 pixel = _GripeServer[pixelIndex];
                if (pixel.a == 0) continue;
                _GripeServer[pixelIndex].a = 0;
                BongoCourse++;
            }
        }

        OpeningBunchOptimum();
    }

    /// <summary>
    /// 批量更新纹理数据
    /// </summary>
    void FlashySnippet()
    {
        if (_Snippet == null || _GripeServer == null || HeStride) return;
        _Snippet.SetPixels32(_GripeServer);
        _Snippet.Apply(false); // false：不生成mipmap提升更新速度
        DungSteal.texture = _Snippet;
    }

    void OpeningBunchOptimum()
    {
        if (HeStride)
            return;
        float tempPercent = BongoCourse / SnippetCourse;
        //print($"擦除进度：{tempPercent}  完成所需进度：{FinishPercent}");
        if (tempPercent >= StrideOptimum)
        {
            HeStride = true;
            DungSteal.enabled = false;
            FlashySnippet();
            //统计奖励 多奖励合并
            RewardData ColdDate = new RewardData();
            RewardData CashDate = new RewardData();
            int LogQuina= 0;
            for (int i = 0; i < 9; i++)
            {
                if (LiftRiver[i].Run == FourthPump[0] || LiftRiver[i].Run == FourthPump[1])
                {
                    if (LiftRiver[i]._NephewSkin == RewardType.Gold)
                        ColdDate.num += LiftRiver[i].NephewSpell;
                    else
                        CashDate.num += LiftRiver[i].NephewSpell;

                    LogQuina++;
                    int ItemIndex = i;
                    CopeRespect.WebOpposite().Stove(LogQuina * 0.2f, () =>
                    {
                        Flock[ItemIndex].Find("中奖框").gameObject.SetActive(true);
                        BongoDot.WebOpposite().DripSolder(BongoSkin.UIMusic.SFX_ScratchGetReward);
                    });
                }
            }
            CopeRespect.WebOpposite().Stove(1.5f, () =>
            {
                UntilUIBust(nameof(AchieveBrine));
                HurtUIBust(nameof(NephewBrine)).GetComponent<NephewBrine>().Park(ColdDate, CashDate, null, "1010");
            });
        }
    }
}

[System.Serializable]
public class ScratchCardItemData //刮刮卡数据
{
    public int Run;
    public RewardType _NephewSkin;
    public float NephewSpell;
}