using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

/// <summary> 转盘 </summary>
public class NervePlainBrine : TintUIAware
{
[UnityEngine.Serialization.FormerlySerializedAs("SpinBtn")]    public Button SearSod;
[UnityEngine.Serialization.FormerlySerializedAs("BigWheel")]    public Transform ThePlain;
[UnityEngine.Serialization.FormerlySerializedAs("BigWheelItem")]    public Transform[] ThePlainLift;
[UnityEngine.Serialization.FormerlySerializedAs("SmallWheel")]    public Transform NichePlain;
[UnityEngine.Serialization.FormerlySerializedAs("SmallWheelText")]    public Text[] NichePlainJazz;
[UnityEngine.Serialization.FormerlySerializedAs("Pointer")]    public Transform Perfume;
[UnityEngine.Serialization.FormerlySerializedAs("WheelItem")]    public GameObject PlainLift;
[UnityEngine.Serialization.FormerlySerializedAs("ShowList")]    public List<GameObject> FundWhom;
[UnityEngine.Serialization.FormerlySerializedAs("WheelEffect")]    public GameObject PlainSolder;
[UnityEngine.Serialization.FormerlySerializedAs("WheelCurve")]    public AnimationCurve PlainSandy;
    List<RewardData> NephewShipWhom= new List<RewardData>();
    List<float> VogueWhom= new List<float>();
    RewardData LogShip;
    int TheQuina;
    int NicheQuina;
    float Vogue;


    private void Start()
    {
        SearSod.onClick.AddListener(Hone);
    }

    public override void Display(object uiFormParams)
    {
        base.Display(uiFormParams);
        SearSod.gameObject.SetActive(true);
        NephewShipWhom.Clear();
        VogueWhom.Clear();
        //大转盘
        List<SlotItem> BigWheelMultiList = new List<SlotItem>();
        for (int i = 0; i < ThePlainLift.Length; i++)
        {
            SlotItem item = new SlotItem();
            item.weight = RatHuskDot.instance._GateShip.wheel_reward_weight_group[i].weight;
            item.multi = RatHuskDot.instance._GateShip.wheel_reward_weight_group[i].num;
            BigWheelMultiList.Add(item);
        }
        TheQuina = PoetHeel.WebQuinaAtDoctor(BigWheelMultiList);
        for (int i = 0; i < ThePlainLift.Length; i++)
        {
            //原始数据
            RewardData Ship= RatHuskDot.instance._GateShip.wheel_reward_weight_group[i];
            //对奖励数值进行数量随机
            List<RewardData> DataList = new List<RewardData>() { Ship };
            Ship = PoetHeel.WebNephewShipAtDoctorKeaMerge(DataList, false);
            NephewShipWhom.Add(Ship);
        }
        LogShip = NephewShipWhom[TheQuina];
        for (int i = 0; i < ThePlainLift.Length; i++)
        {
            ThePlainLift[i].Find("Text").GetComponent<Text>().text = NephewShipWhom[i].num.ToString();
            ThePlainLift[i].Find("金币").gameObject.SetActive(NephewShipWhom[i].type == RewardType.Gold);
            ThePlainLift[i].Find("钻石").gameObject.SetActive(NephewShipWhom[i].type == RewardType.Cash);
        }
        //小转盘
        NicheQuina = 0;
        if (LogShip.type == RewardType.Gold)
        {
            NicheQuina = PoetHeel.WebQuinaAtDoctor(RatHuskDot.instance._GateShip.wheel_reward_multi.gold);
            Vogue = (float)RatHuskDot.instance._GateShip.wheel_reward_multi.gold[NicheQuina].multi;
            for (int i = 0; i < 4; i++)
                NichePlainJazz[i].text = "x" + RatHuskDot.instance._GateShip.wheel_reward_multi.gold[i].multi.ToString();
        }
        else if (LogShip.type == RewardType.Cash)
        {
            NicheQuina = PoetHeel.WebQuinaAtDoctor(RatHuskDot.instance._GateShip.wheel_reward_multi.cash);
            Vogue = (float)RatHuskDot.instance._GateShip.wheel_reward_multi.cash[NicheQuina].multi;
            for (int i = 0; i < 4; i++)
                NichePlainJazz[i].text = "x" + RatHuskDot.instance._GateShip.wheel_reward_multi.cash[i].multi.ToString();
        }
        //最终奖励
        LogShip.num *= Vogue;
        BongoDot.WebOpposite().DripSolder(BongoSkin.UIMusic.SFX_LuckyWheelOpen);
        print("奖励类型:" + LogShip.type + "  , 奖励倍率:" + Vogue + "  , 奖励数量:" + LogShip.num);

        PlainSolder.SetActive(false);
        NervePlainFundWed();
        Perfume.transform.eulerAngles = Vector3.zero;

        SearSod.gameObject.SetActive(false);
        CopeRespect.WebOpposite().Stove(1, () => { Hone(); });
    }

    public void Hone()
    {
        StartCoroutine(RougherAssistant());
        ThePlain.DORotate(new Vector3(0, 0, 360 * 3 - (360f / ThePlainLift.Length) * TheQuina), 2f, RotateMode.FastBeyond360).SetDelay(0.2f).SetEase(PlainSandy).OnComplete(() =>
        {
            BongoDot.WebOpposite().DripSolder(BongoSkin.UIMusic.SFX_LuckyWheelStop);
        });
        NichePlain.DORotate(new Vector3(0, 0, -360 * 3 - (360f / 4f) * NicheQuina), 3f, RotateMode.FastBeyond360).SetDelay(0.2f).SetEase(PlainSandy).OnComplete(() =>
        {
            BongoDot.WebOpposite().DripSolder(BongoSkin.UIMusic.SFX_LuckyWheelStop);
            PlainSolder.SetActive(true);
        });
        SearSod.gameObject.SetActive(false);
        CopeRespect.WebOpposite().Stove(4.5f, () =>
        {
            if (LogShip.type == RewardType.Gold)
                HurtUIBust(nameof(NephewBrine)).GetComponent<NephewBrine>().Park(LogShip, null, null, "1009");
            else if (LogShip.type == RewardType.Cash)
                HurtUIBust(nameof(NephewBrine)).GetComponent<NephewBrine>().Park(null, LogShip, null, "1009");
            UntilUIBust(nameof(NervePlainBrine));
        });
        BongoDot.WebOpposite().DripSolder(BongoSkin.UIMusic.SFX_LuckyWheelRolling);
    }
    IEnumerator RougherAssistant()
    {
        yield return new WaitForSeconds(0.2f);
        int LoopCount = 24;
        Sequence seq = DOTween.Sequence();
        seq.Append(Perfume.transform.DOLocalRotate(new Vector3(0, 0, -20 + Random.Range(-2f, 2f)), 6f / LoopCount * 0.3f)
            .SetEase(Ease.Linear));
        //seq.Append(Pointer.transform.DOLocalRotate(new Vector3(0, 0, 0), 2f / 15 * 0.7f).SetEase(Ease.Linear));
        seq.AppendCallback(() =>
        {
            //MusicMgr.GetInstance().PlayEffect(MusicType.UIMusic.wheel_rotate);
            BongoDot.WebOpposite().DripDepress(Lofelt.NiceVibrations.HapticPatterns.PresetType.SoftImpact);
        });
        seq.SetLoops(LoopCount, LoopType.Yoyo);
        seq.SetEase(Ease.InOutSine);
        seq.Play();
    }

    public void NervePlainFundWed()
    {
        for (int i = 0; i < FundWhom.Count; i++)
        {
            GameObject item = FundWhom[i].gameObject;
            item.transform.localScale = new Vector3(0, 0, 0);
        }

        float DelayTime = 0.2f;
        Vector3 EndPos = new Vector3(0, 0, 0);
        PlainLift.GetComponent<CanvasGroup>().alpha = 0;
        PlainLift.transform.position = new Vector3(0, EndPos.y + 5, 0);

        PlainLift.GetComponent<CanvasGroup>().DOFade(1, 0.3f);
        PlainLift.transform.DOMoveY(EndPos.y, 0.3f).SetEase(Ease.OutBack);
        for (int i = 0; i < FundWhom.Count; i++)
        {
            GameObject item = FundWhom[i].gameObject;
            item.transform.localScale = new Vector3(0, 0, 0);
            item.transform.DOScale(1, 0.3f).SetEase(Ease.OutBack).SetDelay(DelayTime).OnComplete(() =>
            {

            });
            DelayTime += 0.1f;
        }
    }
}
