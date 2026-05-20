using System;
using UnityEngine;
using UnityEngine.UI;
using Lofelt.NiceVibrations;

/// <param name="onReplay">Action 重玩</param>
public class AHelpfulFlout_A : AUIChapel
{
[UnityEngine.Serialization.FormerlySerializedAs("SoundOn")]    public GameObject AlertBe;
[UnityEngine.Serialization.FormerlySerializedAs("SoundOff")]    public GameObject AlertAll;
[UnityEngine.Serialization.FormerlySerializedAs("SoundBtn")]    public Button AlertEre;
[UnityEngine.Serialization.FormerlySerializedAs("ReplayBtn")]    public Button PatrolEre;
[UnityEngine.Serialization.FormerlySerializedAs("BackGameBtn")]    public Button IsleBiasEre;
[UnityEngine.Serialization.FormerlySerializedAs("BackHomeBtn")]    public Button IsleIdleEre;
[UnityEngine.Serialization.FormerlySerializedAs("ShakeBtn")]    public Button DreadEre;
[UnityEngine.Serialization.FormerlySerializedAs("ShakeOn")]    public GameObject DreadBe; // 添加震动开启显示
[UnityEngine.Serialization.FormerlySerializedAs("ShakeOff")]    public GameObject DreadAll; // 添加震动关闭显示

    private Action onPatrol;
    private Action MyIsleBias;
    private Action MyIsleIdle;

    public override void OnCreate()
    {
        base.OnCreate();
        
        IsleBiasEre.onClick.AddListener((() =>
        {
            MyIsleBias?.Invoke(); 
            EightUI();
        }));
        PatrolEre.onClick.AddListener((() =>
        {
            onPatrol?.Invoke();
            EightUI();
        }));
        AlertEre.onClick.AddListener((() =>
        {
            Alert();
            Which();
        }));
        IsleIdleEre.onClick.AddListener((() =>
        {
            MyIsleIdle?.Invoke();
            EightUI();
        }));
        
        DreadEre.onClick.AddListener((Dread));
    }

    public override void OnRefresh()
    {
        base.OnRefresh();
        onPatrol = RomeWheel.Length > 0 ? RomeWheel[0] as Action : null;
        MyIsleBias = RomeWheel.Length > 1 ? RomeWheel[1] as Action : null;
        MyIsleIdle = RomeWheel.Length > 2 ? RomeWheel[2] as Action : null;
        
        PatrolEre.gameObject.SetActive(onPatrol != null);
        IsleBiasEre.gameObject.SetActive(MyIsleBias != null);
        IsleIdleEre.gameObject.SetActive(MyIsleIdle != null);
        
        AlertBe.SetActive(A_BloomConceal.Visually.IfAlertBe);
        AlertAll.SetActive(!A_BloomConceal.Visually.IfAlertBe);
        
        // 更新震动开关UI状态
        if (DreadBe != null && DreadAll != null)
        {
            DreadBe.SetActive(HapticController.hapticsEnabled);
            DreadAll.SetActive(!HapticController.hapticsEnabled);
        }
    }

    public void Which()
    {
        A_BloomConceal.Visually.RacialWhich();
    }
    
    public void Alert()
    {
        A_BloomConceal.Visually.RacialAlert();
        var sound = A_BloomConceal.Visually.IfAlertBe;
        AlertBe.SetActive(sound);
        AlertAll.SetActive(!sound);
        
    }
    
    public void Dread()
    {
        var isShake = PlayerPrefs.GetInt(ADerisive.ArchiveKey.ReinforceOutcome, 1) == 1;
        // 切换震动状态
        HapticController.hapticsEnabled = !isShake;
        // 保存震动状态到PlayerPrefs
        PlayerPrefs.SetInt(ADerisive.ArchiveKey.ReinforceOutcome, HapticController.hapticsEnabled ? 1 : 0);
        
        // 更新UI显示
        if (DreadBe != null && DreadAll != null)
        {
            DreadBe.SetActive(HapticController.hapticsEnabled);
            DreadAll.SetActive(!HapticController.hapticsEnabled);
        }
    }
}