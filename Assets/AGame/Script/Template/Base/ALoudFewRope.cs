using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class ALoudFewRope : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("mGoldTxt")]    public Text mLoudOat;
[UnityEngine.Serialization.FormerlySerializedAs("goldCoinPrefab")]    public GameObject SnowBlipWeight; // 金币预制体
    
    private Tween mLoudDeath;
    
    private void Start()
    {
        ASternAdmire.SowStern<int>(ASternSpot.EngageLoud, OnGoldChange);
        
        OnGoldChange(ABiasConceal.Visually.FirmLoud);
    }

    private void OnDestroy()
    {
        ASternAdmire.PeriodStern<int>(ASternSpot.EngageLoud, OnGoldChange);
        mLoudDeath?.Kill();
        mLoudDeath = null;
    }

    private void OnGoldChange(int gold)
    {
        // var oldGold = int.Parse(mGoldTxt.text);
        // var newGold = ABiasConceal.Instance.CurrGold;
        // 数字变化动画
        // mGoldTween?.Kill();
        // mGoldTween = DOTween.To(() => oldGold, x => 
        // {
        //     oldGold = x;
        //     mGoldTxt.text = oldGold.ToString();
        // }, newGold, 0.5f).SetEase(Ease.OutQuart)
        // .OnComplete((() => { mGoldTxt.text = ABiasConceal.Instance.CurrGold.ToString(); }));
        var goldd = ABiasConceal.Visually.FirmLoud;
        if (goldd < 1000)
        {
            mLoudOat.text =$"{goldd}";
        }
        else if (goldd < 1000000)
        {
            mLoudOat.text =$"{goldd/1000f:0.00}K";
        }
        else
        {
            mLoudOat.text =$"{goldd/1000000f:0.00}M";
        }
    }
    
    /// <summary>
    /// 收金币
    /// </summary>
    /// <param name="startPos">开始位置</param>
    /// <param name="finish">结束回调</param>
    public void LoudCompileNail(Vector3 startPos, System.Action finish = null)
    {
        // 金币移动到最终位置
        ALoudHuntSift.LoudHuntNail(SnowBlipWeight, transform, startPos, transform.position, finish);
    }
}