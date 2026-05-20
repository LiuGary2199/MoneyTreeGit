using System;
using System.Collections;
using com.adjust.sdk;
using LitJson;
using UnityEngine;
using Random = UnityEngine.Random;

public class DigestParkRespect : MonoBehaviour
{
    public static DigestParkRespect Instance;
[UnityEngine.Serialization.FormerlySerializedAs("adjustID")]
    public string ReportID;     // 由遇总的打包工具统一修改，无需手动配置

    //用户adjust 状态KEY
    private string sv_ADLarkParkSkin= "sv_ADJustInitType";

    //adjust 时间戳
    private string No_ADLarkCope= "sv_ADJustTime";

    //adjust行为计数器
    public int _GravityAuger{ get; private set; }

    public double _GravityRealism{ get; private set; }

    double ReportParkAnRealism= 0;


    private void Awake()
    {
        Instance = this;
        KindShipRespect.LetNumber(No_ADLarkCope, PoetHeel.Flutter().ToString());

#if UNITY_IOS
        KindShipRespect.LetNumber(sv_ADLarkParkSkin, AdjustStatus.OpenAsAct.ToString());
        DigestPark();
#endif
    }

    private void Start()
    {
        _GravityAuger = 0;
    }


    void DigestPark()
    {
#if UNITY_EDITOR
        return;
#endif
        AdjustConfig adjustConfig = new AdjustConfig(ReportID, AdjustEnvironment.Production, false);
        adjustConfig.setLogLevel(AdjustLogLevel.Verbose);
        adjustConfig.setSendInBackground(false);
        adjustConfig.setEventBufferingEnabled(false);
        adjustConfig.setLaunchDeferredDeeplink(true);
        Adjust.start(adjustConfig);

        StartCoroutine(KindDigestAcid());
    }

    private IEnumerator KindDigestAcid()
    {
        while (true)
        {
            string adjustAdid = Adjust.getAdid();
            if (string.IsNullOrEmpty(adjustAdid))
            {
                yield return new WaitForSeconds(1);
            }
            else
            {
                KindShipRespect.LetNumber(CTycoon.No_DigestAcid, adjustAdid);
                //向后台上报adjust id
                RatHuskDot.instance.GillDigestAcid();
                //向提现后台上报adjust id
                ZJT_Manager.WebOpposite().ReportAdjustID();
                yield break;
            }
        }
    }

    public string WebDigestAcid()
    {
        return KindShipRespect.WebNumber(CTycoon.No_DigestAcid);
    }

    /// <summary>
    /// 获取adjust初始化状态
    /// </summary>
    /// <returns></returns>
    public string WebDigestTendon()
    {
        return KindShipRespect.WebNumber(sv_ADLarkParkSkin);
    }

    /*
     *  API
     *  Adjust 初始化
     */
    public void ParkDigestShip(bool isOldUser = false)
    {
#if UNITY_IOS
        return;
#endif
        // 如果后台配置的adjust_init_act_position <= 0，直接初始化
        if (string.IsNullOrEmpty(RatHuskDot.instance.TycoonShip.adjust_init_act_position) || int.Parse(RatHuskDot.instance.TycoonShip.adjust_init_act_position) <= 0)
        {
            KindShipRespect.LetNumber(sv_ADLarkParkSkin, AdjustStatus.OpenAsAct.ToString());
        }
        //print(" user init adjust by status :" + KindShipRespect.GetString(sv_ADJustInitType));
        //用户二次登录 根据标签初始化
        if (KindShipRespect.WebNumber(sv_ADLarkParkSkin) == AdjustStatus.OldUser.ToString() || KindShipRespect.WebNumber(sv_ADLarkParkSkin) == AdjustStatus.OpenAsAct.ToString())
        {
            //print("second login  and  init adjust");
            DigestPark();
        }
    }



    /*
     * API
     *  记录行为累计次数
     *  @param2 打点参数
     */
    public void AgeRotAuger(string param2 = "")
    {
#if UNITY_IOS
        return;
#endif
        if (KindShipRespect.WebNumber(sv_ADLarkParkSkin) != "") return;
        _GravityAuger++;
        print(" add up to :" + _GravityAuger);
        if (string.IsNullOrEmpty(RatHuskDot.instance.TycoonShip.adjust_init_act_position) || _GravityAuger == int.Parse(RatHuskDot.instance.TycoonShip.adjust_init_act_position))
        {
            HillDigestGoRot(param2);
        }
    }

    /// <summary>
    /// 记录广告行为累计次数，带广告收入
    /// </summary>
    /// <param name="countryCode"></param>
    /// <param name="revenue"></param>
    public void AgeAnAuger(string countryCode, double revenue)
    {
#if UNITY_IOS
        return;
#endif
        //if (KindShipRespect.GetString(sv_ADJustInitType) != "") return;

        _GravityAuger++;
        _GravityRealism += revenue;
        print(" Ads count: " + _GravityAuger + ", Revenue sum: " + _GravityRealism);

        //如果后台有adjust_init_adrevenue数据 且 能找到匹配的countryCode，初始化adjustInitAdRevenue
        if (!string.IsNullOrEmpty(RatHuskDot.instance.TycoonShip.adjust_init_adrevenue))
        {
            JsonData jd = JsonMapper.ToObject(RatHuskDot.instance.TycoonShip.adjust_init_adrevenue);
            if (jd.ContainsKey(countryCode))
            {
                ReportParkAnRealism = double.Parse(jd[countryCode].ToString(), new System.Globalization.CultureInfo("en-US"));
            }
        }

        if (
            string.IsNullOrEmpty(RatHuskDot.instance.TycoonShip.adjust_init_act_position)                   //后台没有配置限制条件，直接走LoadAdjust
            || (_GravityAuger == int.Parse(RatHuskDot.instance.TycoonShip.adjust_init_act_position)         //累计广告次数满足adjust_init_act_position条件，且累计广告收入满足adjust_init_adrevenue条件，走LoadAdjust
                && _GravityRealism >= ReportParkAnRealism)
        )
        {
            HillDigestGoRot();
        }
    }

    /*
     * API
     * 根据行为 初始化 adjust
     *  @param2 打点参数 
     */
    public void HillDigestGoRot(string param2 = "")
    {
        if (KindShipRespect.WebNumber(sv_ADLarkParkSkin) != "") return;

        // 根据比例分流   adjust_init_rate_act  行为比例
        if (string.IsNullOrEmpty(RatHuskDot.instance.TycoonShip.adjust_init_rate_act) || int.Parse(RatHuskDot.instance.TycoonShip.adjust_init_rate_act) > Random.Range(0, 100))
        {
            print("user finish  act  and  init adjust");
            KindShipRespect.LetNumber(sv_ADLarkParkSkin, AdjustStatus.OpenAsAct.ToString());
            DigestPark();

            // 上报点位 新用户达成 且 初始化
            PalmMusicTedium.WebOpposite().GillMusic("1091", WebDigestCope(), param2);
        }
        else
        {
            print("user finish  act  and  not init adjust");
            KindShipRespect.LetNumber(sv_ADLarkParkSkin, AdjustStatus.CloseAsAct.ToString());
            // 上报点位 新用户达成 且  不初始化
            PalmMusicTedium.WebOpposite().GillMusic("1092", WebDigestCope(), param2);
        }
    }


    /*
     * API
     *  重置当前次数
     */
    public void PowerRotAuger()
    {
        print("clear current ");
        _GravityAuger = 0;
    }


    // 获取启动时间
    private string WebDigestCope()
    {
        return PoetHeel.Flutter() - long.Parse(KindShipRespect.WebNumber(No_ADLarkCope)) + "";
    }
}


/*
 *@param
 *  OldUser     老用户
 *  OpenAsAct   行为触发且初始化
 *  CloseAsAct  行为触发不初始化
 */
public enum AdjustStatus
{
    OldUser,
    OpenAsAct,
    CloseAsAct
}