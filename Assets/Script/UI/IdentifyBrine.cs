using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class IdentifyBrine : TintUIAware
{
    float Drape= 0;
    float Blanket= 0;
[UnityEngine.Serialization.FormerlySerializedAs("MoneyText")]    public Text DrapeJazz;
[UnityEngine.Serialization.FormerlySerializedAs("DiamondText")]    public Text BlanketJazz;
[UnityEngine.Serialization.FormerlySerializedAs("ExchangeBtn")]    public Button IdentifySod;
[UnityEngine.Serialization.FormerlySerializedAs("CloseBtn")]    public Button UntilSod;
[UnityEngine.Serialization.FormerlySerializedAs("CDText")]    public Text CDJazz;
    float Horn;


    private void Start()
    {
        IdentifySod.onClick.AddListener(OnClickExchangeBtn);
        UntilSod.onClick.AddListener(OnClickCloseBtn);
    }

    void Update()
    {
        if (GateBrine.Instance.Identify_CD > 0)
        {
            CDJazz.transform.parent.gameObject.SetActive(true);
            CDJazz.text = "EXCHANGE CD\n" + CopeRespect.WebOpposite().WebCopeNumber(GateBrine.Instance.Identify_CD);
        }
        else
            CDJazz.transform.parent.gameObject.SetActive(false);
    }

    public override void Display(object uiFormParams)
    {
        base.Display(uiFormParams);
        Drape = 1000;
        DrapeJazz.text = Drape.ToString("F2");
        Horn = (GateBrine.Instance.YorkOrder + 1) * 0.1f;
        if (GateBrine.Instance.YorkOrder >= 5)
            Horn = 1;
        print("等级： " + GateBrine.Instance.YorkOrder + "  倍率： " + Horn);
        Blanket = (float)System.Math.Round(Drape * Horn, 2);
        BlanketJazz.text = Blanket.ToString("F2");
    }

    private void OnClickExchangeBtn()
    {
        if (GateBrine.Instance.Identify_CD > 0)
        {
            LedgeRespect.WebOpposite().FundLedge("The exchange is cooling down.");
            return;
        }
        if (GateBrine.Instance.YorkDrape < Drape)
        {
            LedgeRespect.WebOpposite().FundLedge("Not enough money.");
            return;
        }

        ADRespect.Opposite.JustNephewAdorn((ok) =>
        {
            if (ok)
            {
                GateBrine.Instance.AgeYorkDrape(-Drape);
                GameObject Harm= GateBrine.Instance.ForkOweSod.Find("钱Icon").gameObject;
                AssistantVegetation.JumpKnotHomo(Harm, Mathf.Min((int)Blanket, 10), Vector2.zero, Harm.transform.position, () =>
                {
                    ZJT_Manager.WebOpposite().AddMoney(Blanket);
                });
                UntilUIBust(nameof(IdentifyBrine));
                GateBrine.Instance.LetIdentifyCD();
                PalmMusicTedium.WebOpposite().GillMusic("1019", Horn.ToString());
            }
        }, "13");
    }

    private void OnClickCloseBtn()
    {
        // 关闭兑换面板
        UntilUIBust(nameof(IdentifyBrine));
    }
}
