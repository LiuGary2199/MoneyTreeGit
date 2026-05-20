using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using com.adjust.sdk;
using LitJson;

public class ADRespect : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("MAX_SDK_KEY")]    public string MAX_SDK_KEY= "";
[UnityEngine.Serialization.FormerlySerializedAs("MAX_REWARD_ID")]    public string MAX_REWARD_ID= "";
[UnityEngine.Serialization.FormerlySerializedAs("MAX_INTER_ID")]    public string MAX_INTER_ID= "";
[UnityEngine.Serialization.FormerlySerializedAs("isTest")]
    public bool NoWith= false;
    public static ADRespect Opposite{ get; private set; }

    private int AmazeBalance;   // 广告加载失败后，重新加载广告次数
    private bool NoImmenseAn;     // 是否正在播放广告，用于判断切换前后台时是否增加计数

    public int SaleDripCopeProsaic{ get; private set; }   // 距离上次广告的时间间隔
    public int Linkage101{ get; private set; }     // 定时插屏(101)计数器
    public int Linkage102{ get; private set; }     // NoThanks插屏(102)计数器
    public int Linkage103{ get; private set; }     // 后台回前台插屏(103)计数器

    private string SodiumConnectRisk;
    private Action<bool> SodiumTunaCrewStormy;    // 激励视频回调
    private bool SodiumBritain;     // 激励视频是否成功收到奖励
    private string SodiumQuina;     // 激励视频的打点

    private string UnexpectedlyConnectRisk;
    private int UnexpectedlySkin;      // 当前播放的插屏类型，101/102/103
    private string UnexpectedlyQuina;     // 插屏广告的的打点
    public bool LunchCopePreferential{ get; private set; } // 定时插屏暂停播放

    private List<Action<ADType>> MeFortuneHerculean;    // 广告播放完成回调列表，用于其他系统广告计数（例如商店看广告任务）

    private long UncertaintyDecayVictorian;     // 切后台时的时间戳
    private Ad_CustomData NephewAnRitualShip; //激励视频自定义数据
    private Ad_CustomData PreferentialAnRitualShip; //插屏自定义数据

    private void Awake()
    {
        Opposite = this;
        DontDestroyOnLoad(this);
    }

    private void OnEnable()
    {
        LunchCopePreferential = false;
        NoImmenseAn = false;
        SaleDripCopeProsaic = 999;  // 初始时设置一个较大的值，不阻塞插屏广告
        SodiumBritain = false;

        // Android平台将Adjust的adid传给Max；iOS将randomKey传给Max
// #if UNITY_ANDROID
        MaxSdk.SetSdkKey(WebSystemShip.AdmiralDES(MAX_SDK_KEY));
        // 将adjust id 传给Max
        string adjustId = KindShipRespect.WebNumber(CTycoon.No_DigestAcid);
        if (string.IsNullOrEmpty(adjustId))
        {
            adjustId = Adjust.getAdid();
        }
        if (!string.IsNullOrEmpty(adjustId))
        {
            MaxSdk.SetUserId(adjustId);
            MaxSdk.InitializeSdk();
            KindShipRespect.LetNumber(CTycoon.No_DigestAcid, adjustId);
        }
        else
        {
            StartCoroutine(AndDigestAcid());
        }
// #else
//         MaxSdk.SetSdkKey(WebSystemShip.DecryptDES(MAX_SDK_KEY));
//         MaxSdk.SetUserId(KindShipRespect.GetString(CTycoon.sv_LocalUserId));
//         MaxSdk.InitializeSdk();
// #endif

        MaxSdkCallbacks.OnSdkInitializedEvent += (MaxSdkBase.SdkConfiguration sdkConfiguration) =>
        {
            // 打开调试模式
            //MaxSdk.ShowMediationDebugger();

            TourniquetScrapingAds();
            MaxSdk.SetCreativeDebuggerEnabled(true);

            // 每秒执行一次计数
            InvokeRepeating(nameof(DapplePropel), 1, 1);
        };
    }

    IEnumerator AndDigestAcid()
    {
        int i = 0;
        while (i < 5)
        {
            yield return new WaitForSeconds(1);
            if (BurialUtil.HeNegate())
            {
                MaxSdk.SetUserId(KindShipRespect.WebNumber(CTycoon.No_GuildFourId));
                MaxSdk.InitializeSdk();
                yield break;
            }
            else
            {
                string adjustId = Adjust.getAdid();
                if (!string.IsNullOrEmpty(adjustId))
                {
                    MaxSdk.SetUserId(adjustId);
                    MaxSdk.InitializeSdk();
                    KindShipRespect.LetNumber(CTycoon.No_DigestAcid, adjustId);
                    yield break;
                }
            }
            i++;
        }
        if (i == 5)
        {
            MaxSdk.SetUserId(KindShipRespect.WebNumber(CTycoon.No_GuildFourId));
            MaxSdk.InitializeSdk();
        }
    }

    public void TourniquetScrapingAds()
    {
        // Attach callback
        MaxSdkCallbacks.Rewarded.OnAdLoadedEvent += OnRewardedAdLoadedEvent;
        MaxSdkCallbacks.Rewarded.OnAdLoadFailedEvent += OnRewardedAdLoadFailedEvent;
        MaxSdkCallbacks.Rewarded.OnAdDisplayedEvent += OnRewardedAdDisplayedEvent;
        MaxSdkCallbacks.Rewarded.OnAdClickedEvent += OnRewardedAdClickedEvent;
        MaxSdkCallbacks.Rewarded.OnAdRevenuePaidEvent += OnRewardedAdRevenuePaidEvent;
        MaxSdkCallbacks.Rewarded.OnAdHiddenEvent += OnRewardedAdHiddenEvent;
        MaxSdkCallbacks.Rewarded.OnAdDisplayFailedEvent += OnRewardedAdFailedToDisplayEvent;
        MaxSdkCallbacks.Rewarded.OnAdReceivedRewardEvent += OnRewardedAdReceivedRewardEvent;

        MaxSdkCallbacks.Interstitial.OnAdLoadedEvent += OnInterstitialLoadedEvent;
        MaxSdkCallbacks.Interstitial.OnAdLoadFailedEvent += OnInterstitialLoadFailedEvent;
        MaxSdkCallbacks.Interstitial.OnAdDisplayedEvent += OnInterstitialDisplayedEvent;
        MaxSdkCallbacks.Interstitial.OnAdClickedEvent += OnInterstitialClickedEvent;
        MaxSdkCallbacks.Interstitial.OnAdRevenuePaidEvent += OnInterstitialRevenuePaidEvent;
        MaxSdkCallbacks.Interstitial.OnAdHiddenEvent += OnInterstitialHiddenEvent;
        MaxSdkCallbacks.Interstitial.OnAdDisplayFailedEvent += OnInterstitialAdFailedToDisplayEvent;

        // Load the first rewarded ad
        HillScrapingAn();

        // Load the first interstitial
        HillPreferential();
    }

    private void HillScrapingAn()
    {
        MaxSdk.LoadRewardedAd(MAX_REWARD_ID);
    }

    private void HillPreferential()
    {
        MaxSdk.LoadInterstitial(MAX_INTER_ID);
    }

    private void OnRewardedAdLoadedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        // Rewarded ad is ready for you to show. MaxSdk.IsRewardedAdReady(adUnitId) now returns 'true'.

        // Reset retry attempt
        AmazeBalance = 0;
        SodiumConnectRisk = adInfo.NetworkName;

        NephewAnRitualShip = new Ad_CustomData();
        NephewAnRitualShip.user_id = ZJT_Manager.WebOpposite().GetUserID();
        NephewAnRitualShip.version = Application.version;
        NephewAnRitualShip.request_id = ZJT_Manager.WebOpposite().GetEcpmRequestID();
        NephewAnRitualShip.vendor = adInfo.NetworkName;
    }

    private void OnRewardedAdLoadFailedEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo)
    {
        // Rewarded ad failed to load 
        // AppLovin recommends that you retry with exponentially higher delays, up to a maximum delay (in this case 64 seconds).

        AmazeBalance++;
        double retryDelay = Math.Pow(2, Math.Min(6, AmazeBalance));

        Invoke(nameof(HillScrapingAn), (float)retryDelay);
    }

    private void OnRewardedAdDisplayedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
#if UNITY_IOS
        BongoDot.WebOpposite().IDBongoStarch = !BongoDot.WebOpposite().IDBongoStarch;
        Time.timeScale = 0;
#endif
    }

    private void OnRewardedAdFailedToDisplayEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo, MaxSdkBase.AdInfo adInfo)
    {
        // Rewarded ad failed to display. AppLovin recommends that you load the next ad.
        HillScrapingAn();
        NoImmenseAn = false;
    }

    private void OnRewardedAdClickedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {

    }

    private void OnRewardedAdHiddenEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        // Rewarded ad is hidden. Pre-load the next ad
#if UNITY_IOS
        Time.timeScale = 1;
        BongoDot.WebOpposite().IDBongoStarch = !BongoDot.WebOpposite().IDBongoStarch;
#endif

        NoImmenseAn = false;
        HillScrapingAn();
        if (SodiumBritain)
        {
            SodiumBritain = false;
            SodiumTunaCrewStormy?.Invoke(true);

            ErodeAnDripBritain(ADType.Rewarded);
            PalmMusicTedium.WebOpposite().GillMusic("9007", SodiumQuina);
        }
        else
        {
            SodiumTunaCrewStormy?.Invoke(false);
        }
    }

    private void OnRewardedAdReceivedRewardEvent(string adUnitId, MaxSdk.Reward reward, MaxSdkBase.AdInfo adInfo)
    {
        // The rewarded ad displayed and the user should receive the reward.
        SodiumBritain = true;
    }

    private void OnRewardedAdRevenuePaidEvent(string adUnitId, MaxSdkBase.AdInfo info)
    {
        // Ad revenue paid. Use this callback to track user revenue.
        //从MAX获取收入数据
        var adRevenue = new AdjustAdRevenue(AdjustConfig.AdjustAdRevenueSourceAppLovinMAX);
        adRevenue.setRevenue(info.Revenue, "USD");
        adRevenue.setAdRevenueNetwork(info.NetworkName);
        adRevenue.setAdRevenueUnit(info.AdUnitIdentifier);
        adRevenue.setAdRevenuePlacement(info.Placement);

        //发回收入数据给自己后台
        string countryCodeByMAX = MaxSdk.GetSdkConfiguration().CountryCode; // "US" for the United States, etc - Note: Do not confuse this with currency code which is "USD"
        PalmMusicTedium.WebOpposite().GillMusic("9008", info.Revenue.ToString(), countryCodeByMAX);

        //带广告收入的漏传策略
        //AdjustInitManager.Instance.AddAdCount(countryCodeByMAX, info.Revenue);

        string adjustAdid = DigestParkRespect.Instance.WebDigestAcid();
        //发回收入数据给Adjust
        if (!string.IsNullOrEmpty(adjustAdid))
        {
            Adjust.trackAdRevenue(adRevenue);
            UnityEngine.Debug.Log("Max to Adjust (rewarded), adUnitId:" + adUnitId + ", revenue:" + info.Revenue + ", network:" + info.NetworkName + ", unit:" + info.AdUnitIdentifier + ", placement:" + info.Placement);
        }

        // 发回收入数据给Mintegral
        if (!string.IsNullOrEmpty(adjustAdid))
        {
#if UNITY_ANDROID || UNITY_IOS
            MBridgeRevenueParamsEntity mBridgeRevenueParamsEntity = new MBridgeRevenueParamsEntity(MBridgeRevenueParamsEntity.ATTRIBUTION_PLATFORM_ADJUST, adjustAdid);
            ///MaxSdkBase.AdInfo类型的adInfo
            mBridgeRevenueParamsEntity.SetMaxAdInfo(info);
            MBridgeRevenueManager.Track(mBridgeRevenueParamsEntity);
            UnityEngine.Debug.Log(nameof(MBridgeRevenueManager) + "~Rewarded revenue:" + info.Revenue);
#endif
        }
    }

    private void OnInterstitialLoadedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        // Interstitial ad is ready for you to show. MaxSdk.IsInterstitialReady(adUnitId) now returns 'true'

        // Reset retry attempt
        AmazeBalance = 0;
        UnexpectedlyConnectRisk = adInfo.NetworkName;

        PreferentialAnRitualShip = new Ad_CustomData();
        PreferentialAnRitualShip.user_id = ZJT_Manager.WebOpposite().GetUserID();
        PreferentialAnRitualShip.version = Application.version;
        PreferentialAnRitualShip.request_id = ZJT_Manager.WebOpposite().GetEcpmRequestID();
        PreferentialAnRitualShip.vendor = adInfo.NetworkName;
    }

    private void OnInterstitialLoadFailedEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo)
    {
        // Interstitial ad failed to load 
        // AppLovin recommends that you retry with exponentially higher delays, up to a maximum delay (in this case 64 seconds)

        AmazeBalance++;
        double retryDelay = Math.Pow(2, Math.Min(6, AmazeBalance));

        Invoke(nameof(HillPreferential), (float)retryDelay);
    }

    private void OnInterstitialDisplayedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
#if UNITY_IOS
        BongoDot.WebOpposite().IDBongoStarch = !BongoDot.WebOpposite().IDBongoStarch;
        Time.timeScale = 0;
#endif
    }

    private void OnInterstitialAdFailedToDisplayEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo, MaxSdkBase.AdInfo adInfo)
    {
        // Interstitial ad failed to display. AppLovin recommends that you load the next ad.
        HillPreferential();
        NoImmenseAn = false;
    }

    private void OnInterstitialClickedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo) { }

    private void OnInterstitialRevenuePaidEvent(string adUnitId, MaxSdkBase.AdInfo info)
    {
        //从MAX获取收入数据
        var adRevenue = new AdjustAdRevenue(AdjustConfig.AdjustAdRevenueSourceAppLovinMAX);
        adRevenue.setRevenue(info.Revenue, "USD");
        adRevenue.setAdRevenueNetwork(info.NetworkName);
        adRevenue.setAdRevenueUnit(info.AdUnitIdentifier);
        adRevenue.setAdRevenuePlacement(info.Placement);

        //发回收入数据给自己后台
        string countryCodeByMAX = MaxSdk.GetSdkConfiguration().CountryCode; // "US" for the United States, etc - Note: Do not confuse this with currency code which is "USD"
        PalmMusicTedium.WebOpposite().GillMusic("9108", info.Revenue.ToString(), countryCodeByMAX);

        //带广告收入的漏传策略
        //AdjustInitManager.Instance.AddAdCount(countryCodeByMAX, info.Revenue);

        //发回收入数据给Adjust
        if (!string.IsNullOrEmpty(DigestParkRespect.Instance.WebDigestAcid()))
        {
            Adjust.trackAdRevenue(adRevenue);
            UnityEngine.Debug.Log("Max to Adjust (interstitial), adUnitId:" + adUnitId + ", revenue:" + info.Revenue + ", network:" + info.NetworkName + ", unit:" + info.AdUnitIdentifier + ", placement:" + info.Placement);
        }

        // 发回收入数据给Mintegral
        string adjustAdid = DigestParkRespect.Instance.WebDigestAcid();
        if (!string.IsNullOrEmpty(adjustAdid))
        {
#if UNITY_ANDROID || UNITY_IOS
            MBridgeRevenueParamsEntity mBridgeRevenueParamsEntity = new MBridgeRevenueParamsEntity(MBridgeRevenueParamsEntity.ATTRIBUTION_PLATFORM_ADJUST, adjustAdid);
            ///MaxSdkBase.AdInfo类型的adInfo
            mBridgeRevenueParamsEntity.SetMaxAdInfo(info);
            MBridgeRevenueManager.Track(mBridgeRevenueParamsEntity);
            UnityEngine.Debug.Log(nameof(MBridgeRevenueManager) + "~Interstitial revenue:" + info.Revenue);
#endif
        }
    }

    private void OnInterstitialHiddenEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        // Interstitial ad is hidden. Pre-load the next ad.
#if UNITY_IOS
        Time.timeScale = 1;
        BongoDot.WebOpposite().IDBongoStarch = !BongoDot.WebOpposite().IDBongoStarch;
#endif
        HillPreferential();

        ErodeAnDripBritain(ADType.Interstitial);
        PalmMusicTedium.WebOpposite().GillMusic("9107", UnexpectedlyQuina);
    }


    /// <summary>
    /// 播放激励视频广告
    /// </summary>
    /// <param name="callBack"></param>
    /// <param name="index"></param>
    public void JustNephewAdorn(Action<bool> callBack, string index)
    {
        if (NoWith)
        {
            callBack(true);
            ErodeAnDripBritain(ADType.Rewarded);
            return;
        }

        bool rewardVideoReady = MaxSdk.IsRewardedAdReady(MAX_REWARD_ID);
        SodiumTunaCrewStormy = callBack;
        if (rewardVideoReady)
        {
            // 打点
            SodiumQuina = index;
            PalmMusicTedium.WebOpposite().GillMusic("9002", index);
            NoImmenseAn = true;
            SodiumBritain = false;
            string placement = index + "_" + SodiumConnectRisk;
            NephewAnRitualShip.placement_id = placement;
            //如果当前广告的request_id与上一次播放的广告的request_id相同，说明是重复播放，需要重新获取
            string LastRequestID = PlayerPrefs.GetString("Reward_RequestID");
            if (LastRequestID == NephewAnRitualShip.request_id)
            {
                NephewAnRitualShip.request_id = ZJT_Manager.WebOpposite().GetEcpmRequestID();
                PalmMusicTedium.WebOpposite().GillMusic("9200", "Reward", LastRequestID, NephewAnRitualShip.request_id);
            }
            MaxSdk.ShowRewardedAd(MAX_REWARD_ID, placement, JsonMapper.ToJson(NephewAnRitualShip));
            PlayerPrefs.SetString("Reward_RequestID", NephewAnRitualShip.request_id); //成功播放广告后，记录当前广告的request_id
        }
        else
        {
            LedgeRespect.WebOpposite().FundLedge("No ads right now, please try it later.");
            SodiumTunaCrewStormy(false);
        }
    }

    /// <summary>
    /// 播放插屏广告
    /// </summary>
    /// <param name="index"></param>
    public void JustPreferentialAn(int index)
    {
        if (index == 101 || index == 102 || index == 103)
        {
            UnityEngine.Debug.LogError("广告点位不允许为101、102、103");
            return;
        }

        JustPreferential(index);
    }

    /// <summary>
    /// 播放插屏广告
    /// </summary>
    /// <param name="index">101/102/103</param>
    /// <param name="customIndex">用户自定义点位</param>
    private void JustPreferential(int index, int customIndex = 0)
    {
        UnexpectedlySkin = index;

        if (NoImmenseAn)
        {
            return;
        }

        //这个参数很少有游戏会用 需要的时候自己再打开
        // 当用户过关数 < trial_MaxNum时，不弹插屏广告
        // int sv_trialNum = KindShipRespect.GetInt(CTycoon.sv_ad_trial_num);
        // int trial_MaxNum = int.Parse(RatHuskDot.instance.ConfigData.trial_MaxNum);
        // if (sv_trialNum < trial_MaxNum)
        // {
        //     return;
        // }

        // 时间间隔低于阈值，不播放广告
        if (SaleDripCopeProsaic < int.Parse(RatHuskDot.instance.TycoonShip.inter_freq))
        {
            return;
        }

        if (NoWith)
        {
            ErodeAnDripBritain(ADType.Interstitial);
            return;
        }

        bool interstitialVideoReady = MaxSdk.IsInterstitialReady(MAX_INTER_ID);
        if (interstitialVideoReady)
        {
            NoImmenseAn = true;
            // 打点
            string point = index.ToString();
            if (customIndex > 0)
            {
                point += customIndex.ToString().PadLeft(2, '0');
            }
            UnexpectedlyQuina = point;
            PalmMusicTedium.WebOpposite().GillMusic("9102", point);
            string placement = point + "_" + UnexpectedlyConnectRisk;
            PreferentialAnRitualShip.placement_id = placement;
            // 如果当前广告的request_id与上一次播放的广告的request_id相同，说明是重复播放，需要重新获取
            string LastRequestID = PlayerPrefs.GetString("Interstitial_RequestID");
            if (LastRequestID == PreferentialAnRitualShip.request_id)
            {
                PreferentialAnRitualShip.request_id = ZJT_Manager.WebOpposite().GetEcpmRequestID();
                PalmMusicTedium.WebOpposite().GillMusic("9200", "Interstitial", LastRequestID, PreferentialAnRitualShip.request_id);
            }
            MaxSdk.ShowInterstitial(MAX_INTER_ID, placement, JsonMapper.ToJson(PreferentialAnRitualShip));
            PlayerPrefs.SetString("Interstitial_RequestID", PreferentialAnRitualShip.request_id); //成功播放广告后，记录当前广告的request_id
        }
    }

    /// <summary>
    /// 每秒更新一次计数器 - 101计数器 和 时间间隔计数器
    /// </summary>
    private void DapplePropel()
    {
        SaleDripCopeProsaic++;

        int relax_interval = int.Parse(RatHuskDot.instance.TycoonShip.relax_interval);
        // 计时器阈值设置为0或负数时，关闭广告101；
        // 播放广告期间不计数；
        if (relax_interval <= 0 || NoImmenseAn)
        {
            return;
        }
        else
        {
            Linkage101++;
            if (Linkage101 >= relax_interval && !LunchCopePreferential)
            {
                if (NoImmenseAn)
                {
                    return;
                }
                // 时间间隔低于阈值，不播放广告
                if (SaleDripCopeProsaic < int.Parse(RatHuskDot.instance.TycoonShip.inter_freq))
                {
                    return;
                }
                bool isGamePanelTop = UIRespect.WebOpposite().HeGateBrineWin();
                //print("游戏面板是否在最上层： " + isGamePanelTop);
                if (!isGamePanelTop)
                {
                    Linkage101 -= 5;
                    return;
                }
                //计时插屏 弹出提示
                bool interstitialVideoReady = MaxSdk.IsInterstitialReady(MAX_INTER_ID);
                if (!BurialUtil.HeField() && interstitialVideoReady)
                {
                    Time.timeScale = 0;
                    Linkage101 = 0;

                    UIRespect.WebOpposite().FundUIAware(nameof(PreferentialAnWanBrine));
                    CopeRespect.WebOpposite().Stove_LureCope(3, () =>
                    {
                        UIRespect.WebOpposite().UntilByCoerceUIAware(nameof(PreferentialAnWanBrine));
                        JustPreferential(101);
                        Time.timeScale = 1;
                    });
                    return;
                }

                JustPreferential(101);
            }
        }
    }

    /// <summary>
    /// NoThanks插屏 - 102
    /// </summary>
    public void NoIndoorAgeAuger(int customIndex = 0)
    {
        // 用户行为累计次数计数器阈值设置为0或负数时，关闭广告102
        int nextlevel_interval = int.Parse(RatHuskDot.instance.TycoonShip.nextlevel_interval);
        if (nextlevel_interval <= 0)
        {
            return;
        }
        else
        {
            Linkage102 = KindShipRespect.WebMan("NoThanksCount") + 1;
            KindShipRespect.LetMan("NoThanksCount", Linkage102);
            if (Linkage102 >= nextlevel_interval)
            {
                JustPreferential(102, customIndex);
            }
        }
    }

    /// <summary>
    /// 前后台切换计数器 - 103
    /// </summary>
    /// <param name="pause"></param>
    private void OnApplicationPause(bool pause)
    {
        if (!pause)
        {
            // 切回前台
            if (!NoImmenseAn)
            {
                // 前后台切换时，播放间隔计数器需要累加切到后台的时间
                if (UncertaintyDecayVictorian > 0)
                {
                    SaleDripCopeProsaic += (int)(PoetHeel.Flutter() - UncertaintyDecayVictorian);
                    UncertaintyDecayVictorian = 0;
                }
                // 后台切回前台累计次数，后台配置为0或负数，关闭该广告
                int inter_b2f_count = int.Parse(RatHuskDot.instance.TycoonShip.inter_b2f_count);
                if (inter_b2f_count <= 0)
                {
                    return;
                }
                else
                {
                    Linkage103++;
                    if (Linkage103 >= inter_b2f_count)
                    {
                        JustPreferential(103);
                    }
                }
            }
        }
        else
        {
            // 切到后台
            UncertaintyDecayVictorian = PoetHeel.Flutter();
        }
    }

    /// <summary>
    /// 暂停定时插屏播放 - 101
    /// </summary>
    public void DecayCopePreferential()
    {
        LunchCopePreferential = true;
    }

    /// <summary>
    /// 恢复定时插屏播放 - 101
    /// </summary>
    public void CortexCopePreferential()
    {
        LunchCopePreferential = false;
    }

    /// <summary>
    /// 更新游戏的TrialNum
    /// </summary>
    /// <param name="num"></param>
    public void FlashyScubaRun(int num)
    {
        KindShipRespect.LetMan(CTycoon.No_Me_Steam_Nor, num);
    }

    /// <summary>
    /// 注册看广告的回调事件
    /// </summary>
    /// <param name="callback"></param>
    public void DaughterDripWireless(Action<ADType> callback)
    {
        if (MeFortuneHerculean == null)
        {
            MeFortuneHerculean = new List<Action<ADType>>();
        }

        if (!MeFortuneHerculean.Contains(callback))
        {
            MeFortuneHerculean.Add(callback);
        }
    }

    /// <summary>
    /// 广告播放成功后，执行看广告回调事件
    /// </summary>
    private void ErodeAnDripBritain(ADType adType)
    {
        NoImmenseAn = false;
        // 播放间隔计数器清零
        SaleDripCopeProsaic = 0;
        // 插屏计数器清零
        if (adType == ADType.Interstitial)
        {
            // 计数器清零
            if (UnexpectedlySkin == 101)
            {
                Linkage101 = 0;
            }
            else if (UnexpectedlySkin == 102)
            {
                Linkage102 = 0;
                KindShipRespect.LetMan("NoThanksCount", 0);
            }
            else if (UnexpectedlySkin == 103)
            {
                Linkage103 = 0;
            }
        }

        // 看广告总数+1
        KindShipRespect.LetMan(CTycoon.No_Arise_Me_Nor + adType.ToString(), KindShipRespect.WebMan(CTycoon.No_Arise_Me_Nor + adType.ToString()) + 1);
        // 提现任务 
        if (adType == ADType.Rewarded)
            ZJT_Manager.WebOpposite().AddTaskValue("Ad", 1);

        // 回调
        if (MeFortuneHerculean != null && MeFortuneHerculean.Count > 0)
        {
            foreach (Action<ADType> callback in MeFortuneHerculean)
            {
                callback?.Invoke(adType);
            }
        }
    }

    /// <summary>
    /// 获取总的看广告次数
    /// </summary>
    /// <returns></returns>
    public int WebSpineAnRun(ADType adType)
    {
        return KindShipRespect.WebMan(CTycoon.No_Arise_Me_Nor + adType.ToString());
    }
}

public enum ADType { Interstitial, Rewarded }

[System.Serializable]
public class Ad_CustomData //广告自定义数据
{
    public string user_id; //用户id
    public string version; //版本号
    public string request_id; //请求id
    public string vendor; //渠道
    public string placement_id; //广告位id
}