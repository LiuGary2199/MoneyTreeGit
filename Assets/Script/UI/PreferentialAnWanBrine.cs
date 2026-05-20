using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

/// <summary> 插屏广告前奖励提示 </summary>
public class PreferentialAnWanBrine : TintUIAware
{
[UnityEngine.Serialization.FormerlySerializedAs("Gold")]    public GameObject Jump;
[UnityEngine.Serialization.FormerlySerializedAs("Cash")]    public GameObject Fork;
[UnityEngine.Serialization.FormerlySerializedAs("NumText")]    public Text RunJazz;
[UnityEngine.Serialization.FormerlySerializedAs("ScaleList")]    public List<Transform> ThirdWhom= new List<Transform>();
    RewardData Ship;


    public override void Display(object uiFormParams)
    {
        base.Display(uiFormParams);
        Ship = PoetHeel.WebNephewShipAtDoctorKeaMerge(RatHuskDot.instance._GateShip.interAdReward);
        if (Ship.type == RewardType.Gold)
        {
            Jump.SetActive(true);
            Fork.SetActive(false);
        }
        else if (Ship.type == RewardType.Cash)
        {
            Jump.SetActive(false);
            Fork.SetActive(true);
        }
        RunJazz.text = Ship.num.ToString("F2");

        transform.localPosition = new Vector2(0, -3000);
        transform.DOLocalMoveY(0, 0.5f).SetEase(Ease.OutBack).SetUpdate(true);

        for (int i = 0; i < ThirdWhom.Count; i++)
        {
            int Index = i;
            ThirdWhom[Index].localPosition = new Vector2(-2000, ThirdWhom[Index].localPosition.y);
            ThirdWhom[Index].DOMoveX(0, 0.5f).SetDelay(.5f + 0.1f * Index).SetEase(Ease.OutBack).SetUpdate(true);
        }
    }

    public override void Hidding()
    {
        base.Hidding();
        if (Ship.type == RewardType.Gold)
        {
            GateBrine.Instance.AgeYorkDrape(Ship.num);
        }
        else if (Ship.type == RewardType.Cash)
        {
            ZJT_Manager.WebOpposite().AddMoney(Ship.num);
        }
    }
}
