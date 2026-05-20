using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BurialUtil
{
    [HideInInspector] public static string Digest_HorizonRisk; //归因渠道名称 由NetInfoMgr的CheckAdjustNetwork方法赋值
    static string Kind_AP; //ApplePie的本地存档 存储第一次进入状态 未来不再受ApplePie开关影响
    static string AuroraCordRisk= "pie"; //正常模式名称
    static string Happiness; //距离黑名单位置的距离 打点用
    static string Vanish; //进审理由 打点用
    [HideInInspector] public static string FareBut= ""; //判断流程 打点用

    public static bool HeField()
    {
        //测试
        // return true;

        if (Application.platform == RuntimePlatform.Android) //安卓平台无需判断ApplePie
            return false;

        if (PlayerPrefs.HasKey("Save_AP"))  //优先使用本地存档
            Kind_AP = PlayerPrefs.GetString("Save_AP");
        if (string.IsNullOrEmpty(Kind_AP)) //无本地存档 读取网络数据
            AlarmGentlyShip();

        if (Kind_AP != "P")
            return true;
        else
            return false;
    }
    public static void AlarmGentlyShip() //读取网络数据 判断进入哪种游戏模式
    {
        string OtherChance = "NO"; //进审之后 是否还有可能变正常
        Kind_AP = "P";
        if (RatHuskDot.instance.TycoonShip.apple_pie != AuroraCordRisk) //审模式 
        {
            OtherChance = "YES";
            Kind_AP = "A";
            if (string.IsNullOrEmpty(Vanish))
                Vanish = "ApplePie";
        }
        FareBut = "0:" + Kind_AP;
        //判断运营商信息
        if (RatHuskDot.instance.FourShip != null && RatHuskDot.instance.FourShip.IsHaveApple)
        {
            Kind_AP = "A";
            if (string.IsNullOrEmpty(Vanish))
                Vanish = "HaveApple";
            FareBut += "1:" + Kind_AP;
        }
        if (RatHuskDot.instance.BouleRule != null)
        {
            //判断经纬度
            LocationData[] LocationDatas = RatHuskDot.instance.BouleRule.LocationList;
            if (LocationDatas != null && LocationDatas.Length > 0 && RatHuskDot.instance.FourShip != null && RatHuskDot.instance.FourShip.lat != 0 && RatHuskDot.instance.FourShip.lon != 0)
            {
                for (int i = 0; i < LocationDatas.Length; i++)
                {
                    float Distance = WebStatuary((float)LocationDatas[i].X, (float)LocationDatas[i].Y,
                    (float)RatHuskDot.instance.FourShip.lat, (float)RatHuskDot.instance.FourShip.lon);
                    Happiness += Distance.ToString() + ",";
                    if (Distance <= LocationDatas[i].Radius)
                    {
                        Kind_AP = "A";
                        if (string.IsNullOrEmpty(Vanish))
                            Vanish = "Location";
                        break;
                    }
                }
            }
            FareBut += "2:" + Kind_AP;
            //判断城市
            string[] HeiCityList = RatHuskDot.instance.BouleRule.CityList;
            if (!string.IsNullOrEmpty(RatHuskDot.instance.FourShip.regionName) && HeiCityList != null && HeiCityList.Length > 0)
            {
                for (int i = 0; i < HeiCityList.Length; i++)
                {
                    if (HeiCityList[i] == RatHuskDot.instance.FourShip.regionName
                    || HeiCityList[i] == RatHuskDot.instance.FourShip.city)
                    {
                        Kind_AP = "A";
                        if (string.IsNullOrEmpty(Vanish))
                            Vanish = "City";
                        break;
                    }
                }
            }
            FareBut += "3:" + Kind_AP;
            //判断黑名单
            string[] HeiIPs = RatHuskDot.instance.BouleRule.IPList;
            if (HeiIPs != null && HeiIPs.Length > 0 && !string.IsNullOrEmpty(RatHuskDot.instance.FourShip.query))
            {
                string[] IpNums = RatHuskDot.instance.FourShip.query.Split('.');
                for (int i = 0; i < HeiIPs.Length; i++)
                {
                    string[] HeiIpNums = HeiIPs[i].Split('.');
                    bool isMatch = true;
                    for (int j = 0; j < HeiIpNums.Length; j++) //黑名单IP格式可能是任意位数 根据位数逐个比对
                    {
                        if (HeiIpNums[j] != IpNums[j])
                            isMatch = false;
                    }
                    if (isMatch)
                    {
                        Kind_AP = "A";
                        if (string.IsNullOrEmpty(Vanish))
                            Vanish = "IP";
                        break;
                    }
                }
            }
            FareBut += "4:" + Kind_AP;
        }
        //判断自然量
        if (!string.IsNullOrEmpty(RatHuskDot.instance.BouleRule.fall_down))
        {
            // if (RatHuskDot.instance.BlockRule.fall_down == "bottom") //仅判断Organic
            // {
            //     if (Adjust_TrackerName == "Organic") //打开自然量 且 归因渠道是Organic 审模式
            //     {
            //         Save_AP = "A";
            //         if (string.IsNullOrEmpty(Reason))
            //             Reason = "FallDown";
            //     }
            // }
            // else if (RatHuskDot.instance.BlockRule.fall_down == "down") //判断Organic + NoUserConsent
            // {
            //     if (Adjust_TrackerName == "Organic" || Adjust_TrackerName == "No User Consent") //打开自然量 且 归因渠道是Organic或NoUserConsent 审模式
            //     {
            //         Save_AP = "A";
            //         if (string.IsNullOrEmpty(Reason))
            //             Reason = "FallDown";
            //     }
            // }
        }
        FareBut += "5:" + Kind_AP;

        PlayerPrefs.SetString("Save_AP", Kind_AP);
        PlayerPrefs.SetString("OtherChance", OtherChance);

        //打点
        if (!string.IsNullOrEmpty(KindShipRespect.WebNumber(CTycoon.No_GuildRecallUp)))
            GillMusic();
    }
    static float WebStatuary(float lat1, float lon1, float lat2, float lon2) //判断玩家是否在区域内
    {
        const float R = 6371f; // 地球半径，单位：公里
        float latDistance = Mathf.Deg2Rad * (lat2 - lat1);
        float lonDistance = Mathf.Deg2Rad * (lon2 - lon1);
        float a = Mathf.Sin(latDistance / 2) * Mathf.Sin(latDistance / 2)
               + Mathf.Cos(Mathf.Deg2Rad * lat1) * Mathf.Cos(Mathf.Deg2Rad * lat2)
               * Mathf.Sin(lonDistance / 2) * Mathf.Sin(lonDistance / 2);
        float c = 2 * Mathf.Atan2(Mathf.Sqrt(a), Mathf.Sqrt(1 - a));
        return R * c * 1000; // 距离，单位：米
    }

    public static void GillMusic() //打点 3000是否进审及经纬度和ip等信息  3001是否进审及理由
    {
        //打点
        if (RatHuskDot.instance.FourShip != null)
        {
            string Info1 = "[" + (Kind_AP == "A" ? "审" : "正常") + "] [" + Vanish + "]";
            string Info2 = "[" + RatHuskDot.instance.FourShip.lat + "," + RatHuskDot.instance.FourShip.lon + "] [" + RatHuskDot.instance.FourShip.regionName + "] [" + Happiness + "]";
            string Info3 = "[" + RatHuskDot.instance.FourShip.query + "] [Null]";  // [" + Adjust_TrackerName + "]";
            PalmMusicTedium.WebOpposite().GillMusic("3000", Info1, Info2, Info3);
        }
        else
            PalmMusicTedium.WebOpposite().GillMusic("3000", "No UserData");
        PalmMusicTedium.WebOpposite().GillMusic("3001", (Kind_AP == "A" ? "审" : "正常"), FareBut, RatHuskDot.instance.ShipFrom);
        PlayerPrefs.SetInt("SendedEvent", 1);
    }

    // 安卓平台特殊屏蔽规则 被屏蔽玩家显示提示 阻止进入 3002打点记录屏蔽原因
    public static bool RenewalBouleAlarm()
    {
        //测试
        // UIRespect.GetInstance().ShowUIForms(nameof(BouleBrine)).GetComponent<BouleBrine>().ShowInfo("测试");
        // return true;


        if (Application.platform == RuntimePlatform.Android && RatHuskDot.instance.BouleRule != null)
        {
            AndroidJavaClass aj = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            AndroidJavaObject p = aj.GetStatic<AndroidJavaObject>("currentActivity");
            string Vanish= "";
            string Husk= "";

            if (RatHuskDot.instance.BouleRule.BlockVPN)
            {
                bool isVpnConnected = p.CallStatic<bool>("isVpn");
                if (isVpnConnected)
                {
                    Vanish += "VPN ";
                    Husk = "Please turn off your VPN, restart the game and try again.";
                }
            }
            if (RatHuskDot.instance.BouleRule.BlockSimulator)
            {
                bool isSimulator = p.CallStatic<bool>("isSimulator");
                if (isSimulator)
                {
                    Vanish += "模拟器 ";
                    Husk = "This game cannot be run on emulators.";
                }
            }
            if (RatHuskDot.instance.BouleRule.BlockRoot)
            {
                bool isRoot = p.CallStatic<bool>("isRoot");
                if (isRoot)
                {
                    Vanish += "Root ";
                    Husk = "This game cannot be played on rooted devices.";
                }
            }
            if (RatHuskDot.instance.BouleRule.BlockDeveloper)
            {
                bool isDeveloper = p.CallStatic<bool>("isDeveloper");
                if (isDeveloper)
                {
                    Vanish += "开发者 ";
                    Husk = "Please switch off Developer Option, restart the game and try again.";
                }
            }
            if (RatHuskDot.instance.BouleRule.BlockUsb)
            {
                bool isUsb = p.CallStatic<bool>("isUsb");
                if (isUsb)
                {
                    Vanish += "USB ";
                    Husk = "Please switch off USB debugging, restart the game and try again.";
                }
            }
            if (RatHuskDot.instance.BouleRule.BlockSimCard)
            {
                bool isSimCard = p.CallStatic<bool>("isSimcard");
                if (!isSimCard)
                {
                    Vanish += "Sim卡 ";
                    Husk = "Please check if the SIM card is inserted, then restart the game and try again.";
                }
            }
            if (!string.IsNullOrEmpty(Husk))
            {
                UIRespect.WebOpposite().FundUIAware(nameof(BouleBrine)).GetComponent<BouleBrine>().FundHusk(Husk);
                PalmMusicTedium.WebOpposite().GillMusic("3002", Vanish);
                return true;
            }
        }
        return false;
    }

    public static bool HeNegate()
    {
#if UNITY_EDITOR
        return true;
#else
        return false;
#endif
    }

    /// <summary>
    /// 是否为竖屏
    /// </summary>
    /// <returns></returns>
    public static bool HeAlienate()
    {
        return Screen.height > Screen.width;
    }

    /// <summary>
    /// UI的本地坐标转为屏幕坐标
    /// </summary>
    /// <param name="tf"></param>
    /// <returns></returns>
    public static Vector2 GuildAloof2CousinAloof(RectTransform tf)
    {
        if (tf == null)
        {
            return Vector2.zero;
        }

        Vector2 fromPivotDerivedOffset = new Vector2(tf.rect.width * 0.5f + tf.rect.xMin, tf.rect.height * 0.5f + tf.rect.yMin);
        Vector2 screenP = RectTransformUtility.WorldToScreenPoint(null, tf.position);
        screenP += fromPivotDerivedOffset;
        return screenP;
    }


    /// <summary>
    /// UI的屏幕坐标，转为本地坐标
    /// </summary>
    /// <param name="tf"></param>
    /// <param name="startPos"></param>
    /// <returns></returns>
    public static Vector2 CousinAloof2GuildAloof(RectTransform tf, Vector2 startPos)
    {
        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(tf, startPos, null, out localPoint);
        Vector2 pivotDerivedOffset = new Vector2(tf.rect.width * 0.5f + tf.rect.xMin, tf.rect.height * 0.5f + tf.rect.yMin);
        return tf.anchoredPosition + localPoint - pivotDerivedOffset;
    }

    public static Vector2 WebNurseDelicateOfMillFrustrate(RectTransform rectTransform)
    {
        // 从RectTransform开始，逐级向上遍历父级
        Vector2 worldPosition = rectTransform.anchoredPosition;
        for (RectTransform rt = rectTransform; rt != null; rt = rt.parent as RectTransform)
        {
            worldPosition += new Vector2(rt.localPosition.x, rt.localPosition.y);
            worldPosition += rt.pivot * rt.sizeDelta;

            // 考虑到UI元素的缩放
            worldPosition *= rt.localScale;

            // 如果父级不是Canvas，则停止遍历
            if (rt.parent != null && rt.parent.GetComponent<Canvas>() == null)
                break;
        }

        // 将结果从本地坐标系转换为世界坐标系
        return rectTransform.root.TransformPoint(worldPosition);
    }
}
