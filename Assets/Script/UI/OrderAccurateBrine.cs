using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class OrderAccurateBrine : TintUIAware
{
    [Header("按钮")]
[UnityEngine.Serialization.FormerlySerializedAs("ADButton")]    public Button ADCosmic;
[UnityEngine.Serialization.FormerlySerializedAs("NextLevelButton")]    public Button DebtOrderCosmic;
[UnityEngine.Serialization.FormerlySerializedAs("ADText")]    public GameObject ADJazz;
    [Header("转盘组")]
[UnityEngine.Serialization.FormerlySerializedAs("SlotBG")]    public SashDrake SashBG;
[UnityEngine.Serialization.FormerlySerializedAs("RewardCashImage")]
    public GameObject NephewForkSteal;
[UnityEngine.Serialization.FormerlySerializedAs("RewardGoldImage")]    public GameObject NephewJumpSteal;
[UnityEngine.Serialization.FormerlySerializedAs("RewardText")]    public Text NephewJazz;

    private double rewardSpell;
    private bool YamChineseAnSod;

    // Start is called before the first frame update
    void Start()
    {
        ADCosmic.onClick.AddListener(() =>
        {
            if (NoBedFour())
            {
                JustSash();
            }
            else
            {
                ADRespect.Opposite.JustNephewAdorn((success) =>
                {
                    if (success)
                    {
                        JustSash();
                    }
                }, "101");
            }
        });

        DebtOrderCosmic.onClick.AddListener(() =>
        {
            DebtOrderCosmic.enabled = false;
            print("TODO 发奖励");
            UntilUIBust(GetType().Name);
            if (!YamChineseAnSod)
            {
                ADRespect.Opposite.NoIndoorAgeAuger();
            }
        });

    }

    public override void Display(object uiFormParams)
    {
        base.Display(uiFormParams);

        if (NoBedFour())
        {
            ADJazz.SetActive(false);
            DebtOrderCosmic.gameObject.SetActive(false);
        }
        else
        {
            ADJazz.SetActive(true);
            DebtOrderCosmic.gameObject.SetActive(true);
        }
        DebtOrderCosmic.enabled = true;

        ADCosmic.gameObject.SetActive(true);
        YamChineseAnSod = false;

        // 根据实际项目计算奖励
        //rewardValue = BurialUtil.IsApple() ? RatHuskDot.instance.InitData.box_gold_price * GameUtil.GetGoldMulti() : RatHuskDot.instance.InitData.passlevel_cash_price * GameUtil.GetCashMulti();
        rewardSpell = 1 * GameUtil.GetCashMulti();
        NephewForkSteal.SetActive(!BurialUtil.HeField());
        NephewJumpSteal.SetActive(BurialUtil.HeField());
        NephewJazz.text = "+" + SecretHeel.RarityIfPet(rewardSpell);

        SashBG.SendVogue();
    }

    private bool NoBedFour()
    {
        return !PlayerPrefs.HasKey(CTycoon.No_ThemeSash + "Bool") || KindShipRespect.WebRape(CTycoon.No_ThemeSash);
    }
    // 计算本次slot应该获得的奖励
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


    private void JustSash()
    {
        DebtOrderCosmic.gameObject.SetActive(false);
        ADCosmic.gameObject.SetActive(false);
        int index = AgeSashVogueQuina();
        SashBG.Fair(index, (multi) =>
        {
            // slot结束后的回调

            AssistantVegetation.HarlemSecret(rewardSpell, rewardSpell * multi, 0, NephewJazz, "+", () =>
            {
                rewardSpell = rewardSpell * multi;
                NephewJazz.text = "+" + SecretHeel.RarityIfPet(rewardSpell);
                YamChineseAnSod = true;
                DebtOrderCosmic.gameObject.SetActive(true);
            });
        });

        KindShipRespect.LetRape(CTycoon.No_ThemeSash, false);
    }
}
