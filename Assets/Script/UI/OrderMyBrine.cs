using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class OrderMyBrine : TintUIAware
{
[UnityEngine.Serialization.FormerlySerializedAs("CloseBtn")]    public Button UntilSod;
[UnityEngine.Serialization.FormerlySerializedAs("TreeMoneyText")]    public Text YorkDrapeJazz;
    string Skin;
[UnityEngine.Serialization.FormerlySerializedAs("TitleText")]    public Text QueenJazz;
[UnityEngine.Serialization.FormerlySerializedAs("InfoText")]    public Text HuskJazz;
    int Order;
[UnityEngine.Serialization.FormerlySerializedAs("LevelText")]    public Text OrderJazz;
    float Value;
[UnityEngine.Serialization.FormerlySerializedAs("ValueText")]    public Text SpellJazz;
[UnityEngine.Serialization.FormerlySerializedAs("NextLevelText")]    public Text DebtOrderJazz;
[UnityEngine.Serialization.FormerlySerializedAs("NextValueText")]    public Text DebtSpellJazz;
[UnityEngine.Serialization.FormerlySerializedAs("LevelUpBtn")]    public Button OrderMySod;
    float Tooth;
[UnityEngine.Serialization.FormerlySerializedAs("PriceText")]    public Text ToothJazz;
    List<LevelUpData> OrderMyShipWhom;


    void Start()
    {
        UntilSod.onClick.AddListener(() =>
        {
            UntilUIBust(nameof(OrderMyBrine));
        });
        OrderMySod.onClick.AddListener(OrderMySod_Skill);
    }

    public override void Display(object uiFormParams)
    {
        base.Display(uiFormParams);
        YorkDrapeJazz.transform.parent.gameObject.SetActive(false);
        CopeRespect.WebOpposite().Stove(.5f, () => { YorkDrapeJazz.transform.parent.gameObject.SetActive(true); });
    }

    public override void Hidding()
    {
        base.Hidding();
        YorkDrapeJazz.transform.parent.gameObject.SetActive(false);
    }

    public void FlashyDrape(string TreeMoney)
    {
        YorkDrapeJazz.text = TreeMoney;
    }

    public void FlashyUI(string Type)
    {
        FlashyDrape(GateBrine.Instance.YorkDrapeJazz.text);
        this.Skin = Type;
        if (Type == "点击收益")
        {
            QueenJazz.text = "点击收益";
            HuskJazz.text = "点击产生的金币数量";
            OrderMyShipWhom = RatHuskDot.instance._GateShip.LevelUpDataList_Click;
            Order = PlayerPrefs.GetInt("ClickLevel", 0);
        }
        else if (Type == "闲时收益")
        {
            QueenJazz.text = "闲时收益";
            HuskJazz.text = "每秒产生的金币数量";
            OrderMyShipWhom = RatHuskDot.instance._GateShip.LevelUpDataList_Idle;
            Order = PlayerPrefs.GetInt("IdleLevel", 0);
        }
        else if (Type == "离线储量")
        {
            QueenJazz.text = "离线储量";
            HuskJazz.text = "离线产生的最大金币量";
            OrderMyShipWhom = RatHuskDot.instance._GateShip.LevelUpDataList_OfflineMax;
            Order = PlayerPrefs.GetInt("OfflineMaxLevel", 0);
        }

        OrderJazz.text = "LV." + Order;
        Value = (float)OrderMyShipWhom[Order].Value;
        SpellJazz.text = Value.ToString();
        int NextLevel = Order + 1;
        if (NextLevel >= OrderMyShipWhom.Count)
        {
            DebtOrderJazz.text = "MAX";
            DebtSpellJazz.text = "MAX";
            ToothJazz.text = "MAX";
            OrderMySod.interactable = false;
        }
        else
        {
            DebtOrderJazz.text = "LV." + NextLevel;
            DebtSpellJazz.text = OrderMyShipWhom[NextLevel].Value.ToString();
            Tooth = (float)OrderMyShipWhom[NextLevel].Price;
            ToothJazz.text = Tooth.ToString();
            OrderMySod.interactable = true;
            if (GateBrine.Instance.YorkDrape < Tooth)
                ToothJazz.color = Color.red;
            else
                ToothJazz.color = Color.white;
        }
    }

    void OrderMySod_Skill()
    {
        if (GateBrine.Instance.YorkDrape < Tooth)
            return;
        GateBrine.Instance.AgeYorkDrape(-Tooth);
        if (Skin == "点击收益")
            PlayerPrefs.SetInt("ClickLevel", (Order + 1));
        else if (Skin == "闲时收益")
            PlayerPrefs.SetInt("IdleLevel", (Order + 1));
        else if (Skin == "离线储量")
            PlayerPrefs.SetInt("OfflineMaxLevel", (Order + 1));
        GateBrine.Instance.OrderMyLetShip();
        FlashyUI(Skin);
    }
}
