using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// 离线奖励 和 挂机奖励 通用
public class VoltageBrine : TintUIAware
{
[UnityEngine.Serialization.FormerlySerializedAs("Title_Offline")]    public GameObject Queen_Voltage;
[UnityEngine.Serialization.FormerlySerializedAs("Title_Idle")]    public GameObject Queen_Loam;
[UnityEngine.Serialization.FormerlySerializedAs("TitleText")]    public Text QueenJazz;
[UnityEngine.Serialization.FormerlySerializedAs("MoneyText")]    public Text DrapeJazz;
[UnityEngine.Serialization.FormerlySerializedAs("CashText")]    public Text ForkJazz;
[UnityEngine.Serialization.FormerlySerializedAs("Offline_AdGetBtn")]    public Button Voltage_AnWebSod;
[UnityEngine.Serialization.FormerlySerializedAs("Offline_GetBtn")]    public Button Voltage_WebSod;
[UnityEngine.Serialization.FormerlySerializedAs("Idle_AdGetBtn")]    public Button Loam_AnWebSod;
[UnityEngine.Serialization.FormerlySerializedAs("Idle_GetBtn")]    public Button Loam_WebSod;


    public void Park_Voltage(int Seconds, float OfflineMoney)
    {
        Queen_Voltage.SetActive(true);
        Queen_Loam.SetActive(false);
        string OfflineTime = CopeRespect.WebOpposite().WebCopeNumber(Seconds);
        QueenJazz.text = string.Format("OFFLINE {0} ACQUIRED", OfflineTime);
        DrapeJazz.text = OfflineMoney.ToString("F2");
        DrapeJazz.transform.parent.gameObject.SetActive(true);
        ForkJazz.transform.parent.gameObject.SetActive(false);
        Voltage_AnWebSod.onClick.RemoveAllListeners();
        Voltage_AnWebSod.onClick.AddListener(() =>
        {
            ADRespect.Opposite.JustNephewAdorn((ok) =>
            {
                if (ok)
                {
                    float OldReward = OfflineMoney;
                    OfflineMoney *= 2;
                    AssistantVegetation.HarlemSecret(OldReward, OfflineMoney, 0.1f, DrapeJazz, null);
                    GateBrine.Instance.AgeYorkDrape(OfflineMoney);
                    Voltage_AnWebSod.onClick.RemoveAllListeners();
                    Voltage_WebSod.onClick.RemoveAllListeners();
                    CopeRespect.WebOpposite().Stove(2, () =>
                    {
                        UntilUIBust(nameof(VoltageBrine));
                    });
                    PalmMusicTedium.WebOpposite().GillMusic("1012", "1");
                }
            }, "6");
        });
        Voltage_WebSod.onClick.RemoveAllListeners();
        Voltage_WebSod.onClick.AddListener(() =>
        {
            GateBrine.Instance.AgeYorkDrape(OfflineMoney);
            UntilUIBust(nameof(VoltageBrine));
            PalmMusicTedium.WebOpposite().GillMusic("1012", "0");
            
        });
        Voltage_AnWebSod.gameObject.SetActive(true);
        Voltage_WebSod.gameObject.SetActive(false);
        Loam_AnWebSod.gameObject.SetActive(false);
        Loam_WebSod.gameObject.SetActive(false);
        CopeRespect.WebOpposite().Stove(2, () =>
        {
            Voltage_WebSod.gameObject.SetActive(true);
        });
    }

    public void Park_Loam(float IdleMoney, float IdleCash, UnityAction<bool> FinishEvent)
    {
        Queen_Voltage.SetActive(false);
        Queen_Loam.SetActive(true);
        QueenJazz.text = "IDLE ACQUIRED";
        DrapeJazz.text = IdleMoney.ToString("F2");
        ForkJazz.text = IdleCash.ToString("F2");
        DrapeJazz.transform.parent.gameObject.SetActive(false);
        ForkJazz.transform.parent.gameObject.SetActive(false);
        if (IdleMoney > 0)
            DrapeJazz.transform.parent.gameObject.SetActive(true);
        if (IdleCash > 0)
            ForkJazz.transform.parent.gameObject.SetActive(true);
        Loam_AnWebSod.onClick.RemoveAllListeners();
        Loam_AnWebSod.onClick.AddListener(() =>
        {
            ADRespect.Opposite.JustNephewAdorn((ok) =>
            {
                if (ok)
                {
                    GateBrine.Instance.AgeYorkDrape(IdleMoney);
                    ZJT_Manager.WebOpposite().AddMoney(IdleCash);
                    Loam_AnWebSod.onClick.RemoveAllListeners();
                    Loam_WebSod.onClick.RemoveAllListeners();
                    UntilUIBust(nameof(VoltageBrine));
                    FinishEvent?.Invoke(true);
                    PalmMusicTedium.WebOpposite().GillMusic("1018", "1");
                }
            }, "12");
        });
        Loam_WebSod.onClick.RemoveAllListeners();
        Loam_WebSod.onClick.AddListener(() =>
        {
            GateBrine.Instance.AgeYorkDrape(IdleMoney);
            UntilUIBust(nameof(VoltageBrine));
            PalmMusicTedium.WebOpposite().GillMusic("1018", "0");
            FinishEvent?.Invoke(false);
            ADRespect.Opposite.NoIndoorAgeAuger();
        });
        Voltage_AnWebSod.gameObject.SetActive(false);
        Voltage_WebSod.gameObject.SetActive(false);
        Loam_AnWebSod.gameObject.SetActive(true);
        Loam_WebSod.gameObject.SetActive(false);
        CopeRespect.WebOpposite().Stove(2, () =>
        {
            Loam_WebSod.gameObject.SetActive(true);
        });

        GateBrine.Instance.ChopSkillWan();
    }
}
