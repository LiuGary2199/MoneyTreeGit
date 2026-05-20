using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CounterBrine : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("sliderImage")]    public Image RuggedSteal;
[UnityEngine.Serialization.FormerlySerializedAs("progressText")]    public Text InstinctJazz;


    void Start()
    {
        RuggedSteal.fillAmount = 0;
        InstinctJazz.text = "0%";

        // 记录加载时间
        ZJT_Manager.WebOpposite().RecordStartTime();

        // Destroy(transform.parent.gameObject);
        // UIRespect.GetInstance().ShowUIForms(nameof(GateBrine));
    }


    void Update()
    {
        if (RuggedSteal.fillAmount <= 0.8f || (RatHuskDot.instance.Syrup && ZJT_Manager.WebOpposite().CashOutReady()))
        {
            RuggedSteal.fillAmount += Time.deltaTime * 0.2f;
            InstinctJazz.text = (int)(RuggedSteal.fillAmount * 100) + "%";
            if (RuggedSteal.fillAmount >= 1 && !NoCounterAGate)
            {
                // 安卓平台特殊屏蔽规则 被屏蔽玩家显示提示 阻止进入
                if (BurialUtil.RenewalBouleAlarm())
                    return;
                //主动调用一次IsApple 判断是否符合屏蔽规则
                //在B包初始化之前判断审核模式加载AGame场景
                if (BurialUtil.HeField())
                {
                    HillAGateSplit();
                    return;
                }

                Destroy(transform.parent.gameObject);
                FirnRespect.instance.GazePark();
                AIGamePlusManager.WebOpposite().SendEvent("pfch7a");
                // 上报加载时间
                ZJT_Manager.WebOpposite().ReportEvent_LoadingTime();
            }
        }
    }
    
    private bool NoCounterAGate= false;
//异步加载AGame场景
    private void HillAGateSplit()
    { 
        if (NoCounterAGate)
        {
            return;
        }
        NoCounterAGate = true;
        var sceneAsync = SceneManager.LoadSceneAsync("AGame");
        sceneAsync.completed += (operation) =>
        {
            // 加载完成后，激活AGame场景
            SceneManager.SetActiveScene(SceneManager.GetSceneByName("AGame"));
#if UNITY_IOS && !UNITY_EDITOR
            RatHuskDot.getIDFA();
#endif         
        };
    
    }
}
