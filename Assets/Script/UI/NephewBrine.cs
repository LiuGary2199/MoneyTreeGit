using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Spine.Unity;
using DG.Tweening;

/// <summary> 通用奖励面板 </summary>
public class NephewBrine : TintUIAware
{
[UnityEngine.Serialization.FormerlySerializedAs("Gold")]    public GameObject Jump;
[UnityEngine.Serialization.FormerlySerializedAs("GoldText")]    public Text JumpJazz;
    float JumpNephew;
[UnityEngine.Serialization.FormerlySerializedAs("Cash")]    public GameObject Fork;
[UnityEngine.Serialization.FormerlySerializedAs("CashText")]    public Text ForkJazz;
    float ForkNephew;
[UnityEngine.Serialization.FormerlySerializedAs("SlotGroup")]    public SashDrake SashDrake;
[UnityEngine.Serialization.FormerlySerializedAs("SlotBtn")]    public Button SashSod;
[UnityEngine.Serialization.FormerlySerializedAs("GetBtn")]    public Button WebSod;
[UnityEngine.Serialization.FormerlySerializedAs("FinishEvent")]    public UnityAction StrideMusic;
[UnityEngine.Serialization.FormerlySerializedAs("RewardShowList")]    public List<GameObject> NephewFundWhom;
    Coroutine StoveFundWebSod;
    string HeReceiveAD;
    string MusicID;


    void Start()
    {
        SashSod.onClick.AddListener(() =>
        {
            ADRespect.Opposite.JustNephewAdorn((ok) =>
            {
                if (ok)
                {
                    CopeRespect.WebOpposite().KinkStove(StoveFundWebSod);
                    SashSod.gameObject.SetActive(false);
                    WebSod.gameObject.SetActive(false);
                    int index = AgeSashVogueQuina();
                    SashDrake.Fair(index, (multi) =>
                    {
                        if (JumpNephew > 0)
                        {
                            float OldGoldReward = JumpNephew;
                            JumpNephew = JumpNephew * multi;
                            AssistantVegetation.HarlemSecret(OldGoldReward, JumpNephew, 0.1f, JumpJazz, null);
                        }
                        if (ForkNephew > 0)
                        {
                            float OldCashReward = ForkNephew;
                            ForkNephew = ForkNephew * multi;
                            AssistantVegetation.HarlemSecret(OldCashReward, ForkNephew, 0.1f, ForkJazz, null);
                        }
                        CopeRespect.WebOpposite().Stove(1.5f, () =>
                        {
                            HeReceiveAD = "1";
                            WebNephewKeaGillMusicKeaUntil();
                        });
                    });
                }
            }, WebMusicQuina());
        });
        WebSod.onClick.AddListener(() =>
        {
            HeReceiveAD = "0";
            WebNephewKeaGillMusicKeaUntil();
            ADRespect.Opposite.NoIndoorAgeAuger();
        });
    }

    public void Park(RewardData ColdDate, RewardData CashDate, UnityAction FinishEvent, string EventID = "")
    {
        this.StrideMusic = FinishEvent;
        this.MusicID = EventID;
        if (BurialUtil.HeField() && CashDate != null) // 现金换成金币
        {
            ForkNephew = 0;
            if (ColdDate == null)
                ColdDate = new RewardData() { num = CashDate.num, type = RewardType.Gold };
            else
                ColdDate.num += CashDate.num;
            CashDate = null;
        }
        JumpNephew = ColdDate != null ? ColdDate.num : 0;
        ForkNephew = CashDate != null ? CashDate.num : 0;
        Jump.SetActive(false);
        Fork.SetActive(false);
        if (ColdDate != null && ColdDate.num > 0)
        {
            Jump.SetActive(true);
            AssistantVegetation.HarlemSecret(0, ColdDate.num, 0.1f, JumpJazz, null);
        }
        if (CashDate != null && CashDate.num > 0)
        {
            Fork.SetActive(true);
            AssistantVegetation.HarlemSecret(0, CashDate.num, 0.1f, ForkJazz, null);
        }
        SashDrake.SendVogue();
        SashSod.gameObject.SetActive(true);
        WebSod.gameObject.SetActive(false);
        StoveFundWebSod = CopeRespect.WebOpposite().Stove(2, () =>
        {
            WebSod.gameObject.SetActive(true);
            WebSod.transform.localScale = new Vector3(0, 0, 0);
            WebSod.transform.DOScale(1, 0.2f).SetEase(Ease.OutBack);
        });
        BongoDot.WebOpposite().DripSolder(BongoSkin.UIMusic.SFX_BigWin);

        if (GateBrine.Instance.HeAtticCord)
            GateBrine.Instance.HeAndAugerAtticSense = false;
        GateBrine.Instance.ChopSkillWan();
    }

    void WebNephewKeaGillMusicKeaUntil()
    {
        if (JumpNephew > 0)
        {
            GateBrine.Instance.AgeYorkDrape(JumpNephew);
        }
        if (ForkNephew > 0)
        {
            GameObject Harm= GateBrine.Instance.ForkOweSod.Find("钱Icon").gameObject;
            AssistantVegetation.JumpKnotHomo(Harm, Mathf.Min((int)ForkNephew, 10), Vector2.zero, Harm.transform.position, () =>
            {
                ZJT_Manager.WebOpposite().AddMoney(ForkNephew);
            });
        }

        StrideMusic?.Invoke();
        StrideMusic = null;
        UntilUIBust(nameof(NephewBrine));
        GateBrine.Instance.ConvergeAttic();

        //打点
        if (MusicID == "1005") //树升级
            PalmMusicTedium.WebOpposite().GillMusic(MusicID, HeReceiveAD);
        else if (MusicID == "1007") //fever
            PalmMusicTedium.WebOpposite().GillMusic(MusicID, HeReceiveAD);
        else if (MusicID == "1009") //转盘
            PalmMusicTedium.WebOpposite().GillMusic(MusicID, HeReceiveAD);
        else if (MusicID == "1010") //刮刮卡
            PalmMusicTedium.WebOpposite().GillMusic(MusicID, HeReceiveAD);
        else if (MusicID == "1011") //老虎机
            PalmMusicTedium.WebOpposite().GillMusic(MusicID, HeReceiveAD);
        else if (MusicID == "1017") //飞行气泡
            PalmMusicTedium.WebOpposite().GillMusic(MusicID, HeReceiveAD);
    }

    string WebMusicQuina()
    {
        if (MusicID == "1005") //树升级
            return "1";
        else if (MusicID == "1007") //fever
            return "2";
        else if (MusicID == "1009") //转盘
            return "3";
        else if (MusicID == "1010") //刮刮卡
            return "4";
        else if (MusicID == "1011") //老虎机
            return "5";
        else if (MusicID == "1017") //飞行气泡
            return "11";
        else
            return "0";
    }

    private void OnEnable()
    {
        float Delaytime = 0;
        for (int i = 0; i < NephewFundWhom.Count; i++)
        {
            GameObject item = NephewFundWhom[i];
            item.transform.localScale = Vector3.zero;
            item.transform.DOScale(1, 0.3f).SetEase(Ease.OutBack).SetDelay(Delaytime);
            Delaytime += 0.1f;
        }
    }

    private bool NoBedFour()
    {
        return !PlayerPrefs.HasKey(CTycoon.No_HeBedSystem + "Bool") || KindShipRespect.WebRape(CTycoon.No_HeBedSystem);
    }
    private int AgeSashVogueQuina()
    {
        // 新用户，第一次固定翻5倍
        if (NoBedFour())
        {
            int index = 0;
            foreach (SlotItem wg in RatHuskDot.instance.ParkShip.slot_group)
            {
                if (wg.multi == 5)
                {
                    return index;
                }
                index++;
            }
        }
        else
        {
            int sumWeight = 0;
            foreach (SlotItem wg in RatHuskDot.instance.ParkShip.slot_group)
            {
                sumWeight += wg.weight;
            }
            int r = Random.Range(0, sumWeight);
            int nowWeight = 0;
            int index = 0;
            foreach (SlotItem wg in RatHuskDot.instance.ParkShip.slot_group)
            {
                nowWeight += wg.weight;
                if (nowWeight > r)
                {
                    return index;
                }
                index++;
            }

        }
        return 0;
    }
}
