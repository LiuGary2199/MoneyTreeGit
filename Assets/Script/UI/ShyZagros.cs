using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary> 飞行气泡 </summary>
public class ShyZagros : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("FlyX")]    public int ShyX= 1100;
[UnityEngine.Serialization.FormerlySerializedAs("TopY")]    public int WinY= 300;
[UnityEngine.Serialization.FormerlySerializedAs("BottomY")]    public int SuburbY= -220;
[UnityEngine.Serialization.FormerlySerializedAs("OffectY")]    public int PotentY= 200;
[UnityEngine.Serialization.FormerlySerializedAs("AnimTime")]    public int DullCope= 10;

    void Start()
    {
        GetComponent<Button>().onClick.AddListener(() =>
        {
            //MusicMgr.GetInstance().PlayEffect(MusicType.UIMusic.Sound_Bubble);
            OnBubbleOnClick();
        });
    }

    public void Shy()
    {
        gameObject.SetActive(true);
        //左上→右上
        transform.localPosition = new Vector3(-ShyX, WinY, 0);
        transform.DOLocalMoveY(WinY - PotentY, 6).SetLoops(DullCope, LoopType.Yoyo).SetEase(Ease.Linear);
        transform.DOLocalMoveX(ShyX, DullCope).SetEase(Ease.Linear).OnComplete(() =>
        {
            transform.DOKill();
            //右下→左下
            transform.localPosition = new Vector3(ShyX, SuburbY, 0);
            transform.DOLocalMoveY(SuburbY + PotentY, 6).SetLoops(DullCope, LoopType.Yoyo).SetEase(Ease.Linear);
            transform.DOLocalMoveX(-ShyX, DullCope).SetEase(Ease.Linear).OnComplete(() =>
            {
                transform.DOKill();
                // //左上→右上
                // transform.localPosition = new Vector3(-FlyX, TopY, 0);
                // transform.DOLocalMoveY(TopY - OffectY, 1).SetLoops(AnimTime, LoopType.Yoyo).SetEase(Ease.Linear);
                // transform.DOLocalMoveX(FlyX, AnimTime).SetEase(Ease.Linear).OnComplete(() =>
                // {
                //     transform.DOKill();
                //     gameObject.SetActive(false);
                // });
            });
        });
    }

    void OnBubbleOnClick()
    {
        if (!GateBrine.Instance.HeAndSkill)
            return;

        RewardData Ship= PoetHeel.WebNephewShipAtDoctorKeaMerge(RatHuskDot.instance._GateShip.flybubble_data_list);
        UIRespect.WebOpposite().FundUIAware(nameof(NephewBrine)).GetComponent<NephewBrine>().Park(null, Ship, null, "1017");
        transform.DOKill();
        gameObject.SetActive(false);
        BongoDot.WebOpposite().DripSolder(BongoSkin.UIMusic.SFX_FlyBubble);
        //PostEventScript.GetInstance().SendEvent("1016");
    }
}
