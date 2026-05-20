/***
 * 
 * 
 * 网络信息控制
 * 
 * **/
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using LitJson;
using System.IO;
using System.Runtime.InteropServices;
//using MoreMountains.NiceVibrations;

public class RatHuskDot : MonoBehaviour
{

    public static RatHuskDot instance;
    //请求超时时间
    private static float TIMEOUT= 3f;
[UnityEngine.Serialization.FormerlySerializedAs("BaseUrl")]    //base
    public string TintSow;
[UnityEngine.Serialization.FormerlySerializedAs("BaseLoginUrl")]    //登录url
    public string TintHumidSow;
[UnityEngine.Serialization.FormerlySerializedAs("BaseConfigUrl")]    //配置url
    public string TintTycoonSow;
[UnityEngine.Serialization.FormerlySerializedAs("BaseTimeUrl")]    //时间戳url
    public string TintCopeSow;
[UnityEngine.Serialization.FormerlySerializedAs("BaseAdjustUrl")]    //更新AdjustId url
    public string TintDigestSow;
[UnityEngine.Serialization.FormerlySerializedAs("GameCode")]    //后台gamecode
    public string GateSled= "20000";
[UnityEngine.Serialization.FormerlySerializedAs("Channel")]
    //channel渠道平台
#if UNITY_IOS
    public string Serrate= "AppStore";
#elif UNITY_ANDROID
    public string Channel = "GooglePlay";
#else
    public string Channel = "Other";
#endif
    //工程包名
    private string AbolishRisk{ get { return Application.identifier; } }
    //登录url
    private string HumidSow= "";
    //配置url
    private string TycoonSow= "";
    //更新AdjustId url
    private string DigestSow= "";
[UnityEngine.Serialization.FormerlySerializedAs("country")]    //国家
    public string Astound= "";
[UnityEngine.Serialization.FormerlySerializedAs("ConfigData")]    //服务器Config数据
    public ServerData TycoonShip;
[UnityEngine.Serialization.FormerlySerializedAs("InitData")]    //游戏内数据
    public Init ParkShip;
[UnityEngine.Serialization.FormerlySerializedAs("_GameData")]
    public GameData _GateShip;
[UnityEngine.Serialization.FormerlySerializedAs("adManager")]    //提现相关后台数据
#if ZT
    public CashOutData CashOut_Data;
#endif
#if JT
    public JT_CashOutData JT_CashOut_Data;
#endif
    //ADManager
    public GameObject MeRespect;
    [HideInInspector]
[UnityEngine.Serialization.FormerlySerializedAs("gaid")]    public string Sign;
    [HideInInspector]
[UnityEngine.Serialization.FormerlySerializedAs("aid")]    public string Bow;
    [HideInInspector]
[UnityEngine.Serialization.FormerlySerializedAs("idfa")]    public string Ring;
    int Syrup_Voice= 0;
[UnityEngine.Serialization.FormerlySerializedAs("ready")]    public bool Syrup= false;
[UnityEngine.Serialization.FormerlySerializedAs("BlockRule")]    //ios 获取idfa函数声明
public BlockRuleData BouleRule;
#if UNITY_IOS
    [DllImport("__Internal")]
    internal extern static void getIDFA();
#endif
    
    [HideInInspector] [UnityEngine.Serialization.FormerlySerializedAs("DataFrom")]public string ShipFrom; //数据来源 打点用

    public static void Att()
    {
#if UNITY_IOS && !UNITY_EDITOR
        getIDFA();
#endif
    }
    
    void Awake()
    {
        instance = this;
        HumidSow = TintHumidSow + GateSled + "&channel=" + Serrate + "&version=" + Application.version;
        TycoonSow = TintTycoonSow + GateSled + "&channel=" + Serrate + "&version=" + Application.version;
        DigestSow = TintDigestSow + GateSled;
    }
    private void Start()
    {
        if (Application.platform == RuntimePlatform.Android)
        {
            AndroidJavaClass aj = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            AndroidJavaObject p = aj.GetStatic<AndroidJavaObject>("currentActivity");
            p.Call("getGaid");
            p.Call("getAid");
        }
        else if (Application.platform == RuntimePlatform.IPhonePlayer)
        {
#if UNITY_IOS
            getIDFA();
            string idfv = UnityEngine.iOS.Device.vendorIdentifier;
            KindShipRespect.LetNumber("idfv", idfv);
#endif
        }
        else
        {
            Humid();           //编辑器登录
        }
        //获取config数据
        WebTycoonShip();

        //提现登录
        ZJT_Manager.WebOpposite().Login();
    }

    /// <summary>
    /// 获取gaid回调
    /// </summary>
    /// <param name="gaid_str"></param>
    public void gaidAction(string gaid_str)
    {
        Debug.Log("unity收到gaid：" + gaid_str);
        Sign = gaid_str;
        if (Sign == null || Sign == "")
        {
            Sign = KindShipRespect.WebNumber("gaid");
        }
        else
        {
            KindShipRespect.LetNumber("gaid", Sign);
        }
        Syrup_Voice++;
        if (Syrup_Voice == 2)
        {
            Humid();
        }
    }
    /// <summary>
    /// 获取aid回调
    /// </summary>
    /// <param name="aid_str"></param>
    public void aidAction(string aid_str)
    {
        Debug.Log("unity收到aid：" + aid_str);
        Bow = aid_str;
        if (Bow == null || Bow == "")
        {
            Bow = KindShipRespect.WebNumber("aid");
        }
        else
        {
            KindShipRespect.LetNumber("aid", Bow);
        }
        Syrup_Voice++;
        if (Syrup_Voice == 2)
        {
            Humid();
        }
    }
    /// <summary>
    /// 获取idfa成功
    /// </summary>
    /// <param name="message"></param>
    public void idfaSuccess(string message)
    {
        Debug.Log("idfa success:" + message);
        Ring = message;
        KindShipRespect.LetNumber("idfa", Ring);
        Humid();
    }
    /// <summary>
    /// 获取idfa失败
    /// </summary>
    /// <param name="message"></param>
    public void idfaFail(string message)
    {
        Debug.Log("idfa fail");
        Ring = KindShipRespect.WebNumber("idfa");
        Humid();
    }
    /// <summary>
    /// 登录
    /// </summary>
    public void Humid()
    {
        //获取本地缓存的Local用户ID
        string localId = KindShipRespect.WebNumber(CTycoon.No_GuildFourId);

        //没有用户ID，视为新用户，生成用户ID
        if (localId == "" || localId.Length == 0)
        {
            //生成用户随机id
            TimeSpan st = DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0);
            string timeStr = Convert.ToInt64(st.TotalSeconds).ToString() + UnityEngine.Random.Range(0, 10).ToString() + UnityEngine.Random.Range(1, 10).ToString() + UnityEngine.Random.Range(1, 10).ToString() + UnityEngine.Random.Range(1, 10).ToString();
            localId = timeStr;
            KindShipRespect.LetNumber(CTycoon.No_GuildFourId, localId);
        }

        //拼接登录接口参数
        string url = "";
        if (Application.platform == RuntimePlatform.IPhonePlayer)       //一个参数 - iOS
        {
            url = HumidSow + "&" + "randomKey" + "=" + localId + "&idfa=" + Ring + "&packageName=" + AbolishRisk;
        }
        else if (Application.platform == RuntimePlatform.Android)  //两个参数 - Android
        {
            url = HumidSow + "&" + "randomKey" + "=" + localId + "&gaid=" + Sign + "&androidId=" + Bow + "&packageName=" + AbolishRisk;
        }
        else //编辑器
        {
            url = HumidSow + "&" + "randomKey" + "=" + localId + "&packageName=" + AbolishRisk;
        }

        //获取国家信息
        AgeAdverse(() =>
        {
            url += "&country=" + Astound;
            //登录请求
            RatSameRespect.WebOpposite().WaveWeb(url,
                (data) =>
                {
                    Debug.Log("Login 成功" + data.downloadHandler.text);
                    KindShipRespect.LetNumber("init_time", DateTime.Now.ToString());
                    ServerUserData serverUserData = JsonMapper.ToObject<ServerUserData>(data.downloadHandler.text);
                    KindShipRespect.LetNumber(CTycoon.No_GuildRecallUp, serverUserData.data.ToString());

                    GillDigestAcid();

                    if (PlayerPrefs.GetInt("SendedEvent") != 1 && !String.IsNullOrEmpty(BurialUtil.FareBut))
                        BurialUtil.GillMusic();
                },
                () =>
                {
                    Debug.Log("Login 失败");
                });
        });
    }
    /// <summary>
    /// 获取国家
    /// </summary>
    /// <param name="cb"></param>
    private void AgeAdverse(Action cb)
    {
        bool callBackReady = false;
        if (String.IsNullOrEmpty(Astound))
        {
            RatSameRespect.WebOpposite().WaveWeb("https://a.mafiagameglobal.com/event/country/", (data) =>
            {
                Astound = JsonMapper.ToObject<Dictionary<string, string>>(data.downloadHandler.text)["country"];
                Debug.Log("获取国家 成功:" + Astound);
                if (!callBackReady)
                {
                    callBackReady = true;
                    cb?.Invoke();
                }
            },
            () =>
            {
                Debug.Log("获取国家 失败");
                if (!callBackReady)
                {
                    Astound = "";
                    callBackReady = true;
                    cb?.Invoke();
                }
            });
        }
        else
        {
            if (!callBackReady)
            {
                callBackReady = true;
                cb?.Invoke();
            }
        }
    }

    /// <summary>
    /// 获取服务器Config数据
    /// </summary>
    private void WebTycoonShip()
    {
        Debug.Log("GetConfigData:" + TycoonSow);
        //获取并存入Config
        RatSameRespect.WebOpposite().WaveWeb(TycoonSow,
        (data) =>
        {
            ShipFrom = "OnlineData";
            Debug.Log("ConfigData 成功" + data.downloadHandler.text);
            KindShipRespect.LetNumber("OnlineData", data.downloadHandler.text);
            LetTycoonShip(data.downloadHandler.text);
        },
        () =>
        {
            Debug.Log("ConfigData 失败");
            WebDaylightShip();
        });
    }

    /// <summary>
    /// 获取本地Config数据
    /// </summary>
    private void WebDaylightShip()
    {
        //是否有缓存
        if (KindShipRespect.WebNumber("OnlineData") == "" || KindShipRespect.WebNumber("OnlineData").Length == 0)
        {
            ShipFrom = "LocalData_Updated"; //已联网更新过的数据
            Debug.Log("本地数据");
            TextAsset json = Resources.Load<TextAsset>("LocationJson/LocationData");
            LetTycoonShip(json.text);
        }
        else
        {
            ShipFrom = "LocalData_Original"; //原始数据
            Debug.Log("服务器缓存数据");
            LetTycoonShip(KindShipRespect.WebNumber("OnlineData"));
        }
    }

    /// <summary>
    /// 解析config数据
    /// </summary>
    /// <param name="configJson"></param>
    void LetTycoonShip(string configJson)
    {
        //如果已经获得了数据则不再处理
        if (TycoonShip == null)
        {
            RootData rootData = JsonMapper.ToObject<RootData>(configJson);
            TycoonShip = rootData.data;
            ParkShip = JsonMapper.ToObject<Init>(TycoonShip.init);
            string GameDataStr = CommitFishShip(TycoonShip.GameData); //处理json数据中，枚举和字符串转换问题
            _GateShip = JsonMapper.ToObject<GameData>(GameDataStr);

            if (!string.IsNullOrEmpty(TycoonShip.BlockRule))
                BouleRule = JsonMapper.ToObject<BlockRuleData>(TycoonShip.BlockRule);
#if ZT
            if (!string.IsNullOrEmpty(TycoonShip.CashOut_Data))
                CashOut_Data = JsonMapper.ToObject<CashOutData>(TycoonShip.CashOut_Data);
#endif

#if JT
            if (!string.IsNullOrEmpty(ConfigData.JT_CashOut_Data))
            {
                JT_CashOut_Data = JsonMapper.ToObject<JT_CashOutData>(ConfigData.JT_CashOut_Data);
                ZJT_Manager.GetInstance().Init();
            }
#endif
            //GameReady();
            WebFourHusk();
        }
    }
        //处理json数据中，枚举和字符串转换问题
    public string CommitFishShip(string jsonData)
    {
        jsonData = jsonData.Replace("\"type\": \"gold\"", "\"type\":0"); //gold转换为0
        jsonData = jsonData.Replace("\"type\": \"cash\"", "\"type\":1"); //cash转换为1
        return jsonData;
    }
    /// <summary>
    /// 进入游戏
    /// </summary>
    void GateAural()
    {
        //打开admanager
        MeRespect.SetActive(true);
        //进度条可以继续
        Syrup = true;
    }

    /// <summary>
    /// 向后台发送adjustId
    /// </summary>
    public void GillDigestAcid()
    {
        string serverId = KindShipRespect.WebNumber(CTycoon.No_GuildRecallUp);
        string adjustId = DigestParkRespect.Instance.WebDigestAcid();
        if (string.IsNullOrEmpty(serverId) || string.IsNullOrEmpty(adjustId))
        {
            return;
        }

        string url = DigestSow + "&serverId=" + serverId + "&adid=" + adjustId;
        RatSameRespect.WebOpposite().WaveWeb(url,
            (data) =>
            {
                Debug.Log("服务器更新adjust adid 成功" + data.downloadHandler.text + " adjustId:" + adjustId);
            },
            () =>
            {
                Debug.Log("服务器更新adjust adid 失败");
            });

        //向提现后台上报adjust id
        ZJT_Manager.WebOpposite().ReportAdjustID();
    }


    //获取用户信息
    string FourShipPet= "";
[UnityEngine.Serialization.FormerlySerializedAs("UserData")]    public UserInfoData FourShip;
    int WebFourHuskAuger= 0;
    void WebFourHusk()
    {
        //还有进入正常模式的可能
        if (PlayerPrefs.HasKey("OtherChance") && PlayerPrefs.GetString("OtherChance") == "YES")
            PlayerPrefs.DeleteKey("Save_AP");
        //已经记录过用户信息 跳过检查
        if (PlayerPrefs.HasKey("OtherChance") && PlayerPrefs.GetString("OtherChance") == "NO")
        {
            GateAural();
            return;
        }

        //检查归因渠道信息
        //CheckAdjustNetwork();
        //获取用户信息
        string CheckUrl = TintSow + "/api/client/user/checkUser";
        RatSameRespect.WebOpposite().WaveWeb(CheckUrl,
        (data) =>
        {
            FourShipPet = data.downloadHandler.text;
            print("+++++ 获取用户数据 成功" + FourShipPet);
            UserRootData rootData = JsonMapper.ToObject<UserRootData>(FourShipPet);
            FourShip = JsonMapper.ToObject<UserInfoData>(rootData.data);
            if (FourShipPet.Contains("apple")
            || FourShipPet.Contains("Apple")
            || FourShipPet.Contains("APPLE"))
                FourShip.IsHaveApple = true;
            GateAural();
        }, () => { });
        Invoke(nameof(ToWebFourHusk), 1);
    }
    void ToWebFourHusk()
    {
        if (!Syrup)
        {
            WebFourHuskAuger++;
            if (WebFourHuskAuger < 10)
            {
                print("+++++ 获取用户数据失败 重试： " + WebFourHuskAuger);
                WebFourHusk();
            }
            else
            {
                print("+++++ 获取用户数据 失败次数过多，放弃");
                GateAural();
            }
        }
    }
}
