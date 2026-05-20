using System.Collections;
using System.Collections.Generic;
using DG.Tweening;

using UnityEngine;
using UnityEngine.UI;

/// <summary>  </summary>
public class SashBrine : TintUIAware
{
[UnityEngine.Serialization.FormerlySerializedAs("SlotMachine")]    public GameObject SashModicum;
[UnityEngine.Serialization.FormerlySerializedAs("SlotSprites")]    public Sprite[] SashAcclaim;
[UnityEngine.Serialization.FormerlySerializedAs("RealItemParent")]    public Transform LureLiftMagnet;
    private List<List<Transform>> LureFlock;
    int[] LureTownAuger= new int[3];
[UnityEngine.Serialization.FormerlySerializedAs("FakeItemsParent")]    public Transform GoatFlockMagnet;
    List<List<Transform>> GoatFlock;
    int[] GoatTownAuger= new int[3];
    int GoatTownSea= 15;
    float VanY; //假slotitem之间的间距
    float Win; //假slot最上面一行高度
    float Suburb; //假slot最底下一行高度
    bool HeAwesome;
    bool HeSashLog;
    int LogQuina;
    RewardData Nephew;
[UnityEngine.Serialization.FormerlySerializedAs("AllGetBtn")]    public Button WaxWebSod;
[UnityEngine.Serialization.FormerlySerializedAs("GetBtn")]    public Button WebSod;

    void Start()
    {
        Park();
        WebSod.onClick.AddListener(() =>
        {
            Nephew.num *= .1f;
            if (Nephew.type == RewardType.Gold)
            {
                GateBrine.Instance.AgeYorkDrape(Nephew.num);
            }
            else if (Nephew.type == RewardType.Cash)
            {
                GameObject Harm= GateBrine.Instance.ForkOweSod.Find("钱Icon").gameObject;
                AssistantVegetation.JumpKnotHomo(Harm, Mathf.Min((int)Nephew.num, 10), Vector2.zero, Harm.transform.position, () =>
                {
                    ZJT_Manager.WebOpposite().AddMoney(Nephew.num);
                });
            }
            UntilUIBust(nameof(SashBrine));
            CopeRespect.WebOpposite().Stove(1, () => { GateBrine.Instance.ConvergeAttic(); });
            PalmMusicTedium.WebOpposite().GillMusic("1011", "0");
        });
        WaxWebSod.onClick.AddListener(() =>
        {
            ADRespect.Opposite.JustNephewAdorn((ok) =>
            {
                if (ok)
                {
                    if (Nephew.type == RewardType.Gold)
                    {
                        GateBrine.Instance.AgeYorkDrape(Nephew.num);
                    }
                    else if (Nephew.type == RewardType.Cash)
                    {
                        GameObject Harm= GateBrine.Instance.ForkOweSod.Find("钱Icon").gameObject;
                        AssistantVegetation.JumpKnotHomo(Harm, Mathf.Min((int)Nephew.num, 10), Vector2.zero, Harm.transform.position, () =>
                        {
                            ZJT_Manager.WebOpposite().AddMoney(Nephew.num);
                        });
                    }
                    UntilUIBust(nameof(SashBrine));
                    CopeRespect.WebOpposite().Stove(1, () => { GateBrine.Instance.ConvergeAttic(); });
                    PalmMusicTedium.WebOpposite().GillMusic("1011", "1");
                }
            }, "5");
        });
    }

    public override void Display(object uiFormParams)
    {
        base.Display(uiFormParams);

        WebSod.gameObject.SetActive(false);
        WaxWebSod.gameObject.SetActive(false);
        CopeRespect.WebOpposite().Stove(1, () => { Sash(); });
    }

    void Park()
    {
        LureFlock = new List<List<Transform>>();
        for (int i = 0; i < 3; i++)
        {
            LureFlock.Add(new List<Transform>());
            for (int j = 0; j < 1; j++)
            {
                Transform Item = LureLiftMagnet.GetChild(i * 1 + j);
                Item.gameObject.SetActive(false);
                Item.name = $"第{i + 1}列  第{j + 1}行";
                LureFlock[i].Add(Item);
            }
        }
        GoatFlock = new List<List<Transform>>();
        for (int i = 0; i < 3; i++)
        {
            GoatFlock.Add(new List<Transform>());
            for (int j = 0; j < 5; j++)
            {
                Transform Item = GoatFlockMagnet.GetChild(i * 5 + j);
                int Index = UnityEngine.Random.Range(0, SashAcclaim.Length);
                LetSashHarm(Item, Index);
                Item.name = $"第{i + 1}列  第{j + 1}行";
                GoatFlock[i].Add(Item);
            }
        }

        VanY = GoatFlock[0][0].GetChild(0).GetComponent<RectTransform>().sizeDelta.y + GoatFlockMagnet.GetComponent<GridLayoutGroup>().spacing.y;
        Win = GoatFlock[0][0].transform.localPosition.y;
        Suburb = GoatFlock[0][^1].transform.localPosition.y;
        // print($"间距：{GapY}  顶部：{Top}  底部：{Bottom}");
    }

    public void Sash()
    {
        if (LureFlock == null || LureFlock.Count == 0)
            Park();

        HeAwesome = true;
        HeSashLog = true;//Random.value < .7f;
        int[] RealItemIndex = new int[3];
        if (HeSashLog)
        {
            //WinIndex = GetWinIndexByWeight();
            Nephew = PoetHeel.WebNephewShipAtDoctorKeaMerge(RatHuskDot.instance._GateShip.slots_data_list);
            if (Nephew.num > 999f)
                Nephew.num = 999;
            print("老虎机中奖：" + Nephew.type + "  数值： " + Nephew.num);
            // 将小数转换为整数（乘以100）
            int totalValue = (int)Nephew.num; //Mathf.RoundToInt(Reward.num * 100);
            if (Nephew.num < 10)
                totalValue = Mathf.RoundToInt(Nephew.num * 100);
            else
                totalValue = (int)Nephew.num;
            Nephew.num = (int)Nephew.num;
            // 拆分三个数字
            int[] Indexs = new int[3];
            Indexs[0] = totalValue / 100;         // 十位
            Indexs[1] = (totalValue / 10) % 10;   // 个位
            Indexs[2] = totalValue % 10;          // 十分位
            for (int i = 0; i < 3; i++)
                RealItemIndex[i] = Indexs[i];
        }
        else
        {
            int[] temp = new int[SashAcclaim.Length];
            for (int i = 0; i < SashAcclaim.Length; i++)
                temp[i] = i;
            for (int i = 0; i < 3; i++)
            {
                int tempIndex = UnityEngine.Random.Range(0, SashAcclaim.Length - i);
                int tempValue = temp[tempIndex];
                temp[tempIndex] = temp[SashAcclaim.Length - i];
                temp[SashAcclaim.Length - i] = tempValue;
            }
            for (int i = 0; i < 3; i++)
                RealItemIndex[i] = temp[i];
        }
        for (int i = 0; i < 3; i++)
        {
            Transform Item = LureFlock[i][0];
            LetSashHarm(Item, RealItemIndex[i]);
            Item.gameObject.SetActive(false);
            Item.transform.localPosition = new Vector2(Item.transform.localPosition.x, Item.transform.localPosition.y + VanY);
        }

        for (int i = 0; i < 3; i++)
        {
            LureTownAuger[i] = 0;
            GoatTownAuger[i] = 0;
            for (int j = 0; j < 5; j++)
                GoatFlock[i][j].Find("Icon").gameObject.SetActive(true);
            int Index = i;
            CopeRespect.WebOpposite().Stove(Index * .4f, () =>
            {
                GoatPetMouldyDull(Index, "开始");
                //MusicMgr.GetInstance().PlayEffect(MusicType.UIMusic.SFX_LuckyWheelRolling);
            });
        }

        BongoDot.WebOpposite().DripSolder(BongoSkin.UIMusic.SFX_SlotsRotate);
    }
    int WebLogQuinaAtDoctor()
    {
        // // 0:钱 1钻石
        // int[] WinIndex = new int[] { 0, 1 };
        // int[] Weights = new int[] { 10, 10 };
        // int Sum = 0;
        // for (int i = 0; i < WinIndex.Length; i++)
        //     Sum += Weights[i];
        // int RandomNum = UnityEngine.Random.Range(0, Sum);
        // for (int i = 0; i < WinIndex.Length; i++)
        // {
        //     RandomNum -= Weights[i];
        //     if (RandomNum < 0)
        //         return WinIndex[i];
        // }
        return 0;
    }

    void LetSashHarm(Transform Item, int Index)
    {
        Item.Find("Icon").GetComponent<Image>().sprite = SashAcclaim[Index];
        Item.Find("Icon").gameObject.SetActive(true);
    }

    void LureColMouldyDull(int Index)
    {
        float DullCope= 0.2f;
        Ease AnimEase = Ease.OutBack;
        for (int i = 0; i < 1; i++)
        {
            Transform Item = LureFlock[Index][i];
            Item.gameObject.SetActive(true);
            Item.transform.DOLocalMoveY(Item.transform.localPosition.y - VanY, DullCope).SetEase(AnimEase).OnUpdate(() =>
            {
                for (int j = 0; j < 5; j++)
                {
                    Transform FakeItem = GoatFlock[Index][j];
                    if (Mathf.Abs(Item.transform.position.y - FakeItem.transform.position.y) < .5f)
                        FakeItem.Find("Icon").gameObject.SetActive(false);
                }
            });
        }
        CopeRespect.WebOpposite().Stove(DullCope, () =>
        {
            // if (Index == 0)
            //     BongoDot.GetInstance().PlayEffect(MusicType.UIMusic.Sound_High_Rate_3Slot);
            // else if (Index == 1)
            //     BongoDot.GetInstance().PlayEffect(MusicType.UIMusic.Sound_High_Rate_4Slot);
            // else if (Index == 2)
            BongoDot.WebOpposite().DripSolder(BongoSkin.UIMusic.SFX_ScratchGetReward);
            if (Index == 2)
                SashStride();
        });
    }
    void GoatPetMouldyDull(int Index, string AnimType)
    {
        float DullCope= 0;
        Ease AnimEase = Ease.Linear;
        if (AnimType == "开始")
        {
            DullCope = 0.2f;
            AnimEase = Ease.InSine;
        }
        else if (AnimType == "持续")
        {
            DullCope = 0.05f;
            AnimEase = Ease.Linear;
        }
        else if (AnimType == "结束")
        {
            DullCope = 0.2f;
            AnimEase = Ease.OutBack;
        }
        for (int i = 0; i < 5; i++)
        {
            Transform Item = GoatFlock[Index][i];
            Item.transform.DOLocalMoveY(Item.transform.localPosition.y - VanY, DullCope).SetEase(AnimEase);
        }
        CopeRespect.WebOpposite().Stove(DullCope, () =>
        {
            for (int i = 0; i < 5; i++)
            {
                Transform Item = GoatFlock[Index][i];
                if (Item.transform.localPosition.y < Suburb)
                {
                    Item.transform.localPosition = new Vector2(Item.transform.localPosition.x, Win);
                    LetSashHarm(Item, UnityEngine.Random.Range(0, SashAcclaim.Length));
                    break;
                }
            }

            if (AnimType == "开始")
                GoatPetMouldyDull(Index, "持续");
            else if (AnimType == "持续")
            {
                GoatTownAuger[Index]++;
                if (GoatTownAuger[Index] < GoatTownSea)
                    GoatPetMouldyDull(Index, "持续");
                else
                    GoatPetMouldyDull(Index, "结束");

                if (GoatTownAuger[Index] == GoatTownSea)
                    LureColMouldyDull(Index);
            }
        });
    }

    void SashStride()
    {
        HeAwesome = false;
        //AllGetBtn.gameObject.SetActive(true);
        //AllGetBtn.transform.localPosition = new Vector2(0, -422);
        CopeRespect.WebOpposite().Stove(1.5f, () =>
        {
            //GetBtn.gameObject.SetActive(true);
            // GetBtn.transform.localPosition = new Vector2(185, -422);
            // AllGetBtn.transform.localPosition = new Vector2(-185, -422);

            UntilUIBust(nameof(SashBrine));
            HurtUIBust(nameof(NephewBrine)).GetComponent<NephewBrine>().Park(null, Nephew, null, "1011");
        });
    }

}
