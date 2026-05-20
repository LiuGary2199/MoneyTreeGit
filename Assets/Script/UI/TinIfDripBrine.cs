using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TinIfDripBrine : TintUIAware
{
[UnityEngine.Serialization.FormerlySerializedAs("AdPage")]    public GameObject AnHere;
[UnityEngine.Serialization.FormerlySerializedAs("AdPage_NextBtn")]    public Button AnHere_DebtSod;
[UnityEngine.Serialization.FormerlySerializedAs("PlayPage")]    public GameObject DripHere;
[UnityEngine.Serialization.FormerlySerializedAs("NextBtn")]    public Button DebtSod;
[UnityEngine.Serialization.FormerlySerializedAs("GoldImg")]    public GameObject JumpRow;
[UnityEngine.Serialization.FormerlySerializedAs("CashImg")]    public GameObject ForkRow;
    GameObject CueRow;
    Transform Here1;
    Transform Here2;

    void Start()
    {
        AnHere_DebtSod.onClick.AddListener(() =>
        {
            AnHere.SetActive(false);
            DripHere.SetActive(true);
        });
        DebtSod.onClick.AddListener(() =>
        {
            AIGamePlusManager.WebOpposite().SendEvent("5e3pp5");
            PlayerPrefs.SetInt("5e3pp5", 1);
            UntilUIBust(nameof(TinIfDripBrine));
        });
    }

    public void FundAnHere()
    {
        AnHere.SetActive(true);
        DripHere.SetActive(false);
    }

    public void FundDripHere()
    {
        AnHere.SetActive(false);
        DripHere.SetActive(true);
    }

    public override void Display(object uiFormParams)
    {
        base.Display(uiFormParams);
        JumpRow.SetActive(false);
        ForkRow.SetActive(false);
        if (BurialUtil.HeField())
            CueRow = JumpRow;
        else
            CueRow = ForkRow;
        Here1 = CueRow.transform.Find("1");
        Here2 = CueRow.transform.Find("2");
        CueRow.SetActive(true);
    }

}
