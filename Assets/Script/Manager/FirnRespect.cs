using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FirnRespect : MonoBehaviour
{
    public static FirnRespect instance;

    private bool Syrup= false;

    [Header("测试数据")]
[UnityEngine.Serialization.FormerlySerializedAs("IsTest")]    public bool HeWith;
[UnityEngine.Serialization.FormerlySerializedAs("TestTreeLevel")]    public int WithYorkOrder;
[UnityEngine.Serialization.FormerlySerializedAs("ClickAddNum")]    public int SkillAgeRun;
[UnityEngine.Serialization.FormerlySerializedAs("FeverAddNum")]    public int AtticAgeRun;


    private void Awake()
    {
        instance = this;
        Application.targetFrameRate = 60;
    }

    public void GazePark()
    {
        bool isNewPlayer = !PlayerPrefs.HasKey(CTycoon.No_HeBedSystem + "Bool") || KindShipRespect.WebRape(CTycoon.No_HeBedSystem);

        DigestParkRespect.Instance.ParkDigestShip(isNewPlayer);

        if (isNewPlayer)
        {
            // 新用户
            KindShipRespect.LetRape(CTycoon.No_HeBedSystem, false);
        }

        BongoDot.WebOpposite().DripID(BongoSkin.SceneMusic.Sound_BGM);

        UIRespect.WebOpposite().FundUIAware(nameof(GateBrine));

        Syrup = true;

        PalmMusicTedium.WebOpposite().GillMusic("1001");

        if (PlayerPrefs.GetInt("jv4ey7", 0) > 0)
        {
            AIGamePlusManager.WebOpposite().SendEvent("jv4ey7");
        }
        if (PlayerPrefs.GetInt("5e3pp5", 0) > 0)
        {
            AIGamePlusManager.WebOpposite().SendEvent("5e3pp5");
        }
    }

    //切前后台也需要检测屏蔽 防止游戏中途更改手机状态
    private void OnApplicationFocus(bool focusStatus)
    {
        if (focusStatus)
            BurialUtil.RenewalBouleAlarm();
    }

}
