using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Spine.Unity;
using DG.Tweening;
using Coffee.UIExtensions;
using System.Linq;
using UnityEngine.Events;


public class GateBrine : TintUIAware
{
    public static GateBrine Instance;
    [Space(20)]
    [Header("其他")]
[UnityEngine.Serialization.FormerlySerializedAs("FakeBg")]    public GameObject GoatID;
[UnityEngine.Serialization.FormerlySerializedAs("CashOutBtn")]    public Transform ForkOweSod;
[UnityEngine.Serialization.FormerlySerializedAs("_FlyBubble")]    public ShyZagros _ShyZagros;
[UnityEngine.Serialization.FormerlySerializedAs("SettingBtn")]    public Button LumiereSod;
[UnityEngine.Serialization.FormerlySerializedAs("ExchangeBtn")]    public Button IdentifySod;
    [HideInInspector] [UnityEngine.Serialization.FormerlySerializedAs("_GuidePanel")]public FluteBrine _FluteBrine;
    [HideInInspector] [UnityEngine.Serialization.FormerlySerializedAs("GuideIndex")]public int FluteQuina;
[UnityEngine.Serialization.FormerlySerializedAs("Test_Wheel")]    public Button With_Plain;
[UnityEngine.Serialization.FormerlySerializedAs("Test_Card")]    public Button With_Leak;
[UnityEngine.Serialization.FormerlySerializedAs("Test_Slot")]    public Button With_Sash;

    [Space(20)]
    [Header("点击掉钱 树升级")]
    private int SeaFareRun; //树升级需要点击的次数
    int ClawDrapeSkillRun;
    Vector2 LiftClawLag; //各种掉落物出现位置 随树升级而改变
    Vector2[] LiftClawLagFrenzyWhom= new Vector2[] //掉落物出现位置相对于树spine的偏移量，修正树变形导致掉落物位置错误的问题
    {
        new Vector2(0, 440),
        new Vector2(0, 470),
        new Vector2(0, 490),
        new Vector2(0, 520),
        new Vector2(0, 550),
        new Vector2(0, 580),
        new Vector2(0, 600),
    };
    int ClawLiftSkillRun;
    int LiftDraperySodiumGateRun;
    [HideInInspector] [UnityEngine.Serialization.FormerlySerializedAs("IsCanClick")]public bool HeAndSkill= true; //是否可以点击 防止多个事件同时触发
[UnityEngine.Serialization.FormerlySerializedAs("ClickBtn")]    public Button SkillSod;
[UnityEngine.Serialization.FormerlySerializedAs("TreeSpine")]    public SkeletonGraphic YorkLedge;
    Tween YorkLedgeTapir;
[UnityEngine.Serialization.FormerlySerializedAs("TreeSpine_Under")]    public SkeletonGraphic YorkLedge_Adult; //spine动画拆成两份 这是底部垫子 和TreeSpine同步播同名动画
[UnityEngine.Serialization.FormerlySerializedAs("TreeSpines")]    public SkeletonDataAsset[] YorkAlmost;
[UnityEngine.Serialization.FormerlySerializedAs("BgImage")]    public Image IDSteal;
[UnityEngine.Serialization.FormerlySerializedAs("BgSprites")]    public Sprite[] IDAcclaim;
    int[] FareRunWhom; //树长大所需点击次数
    string DullRisk_Cord; //树当前成长阶段播放动画名称
    string[] DullBowel= { "mode1", "mode2", "mode3", "mode4", "mode5", "mode6", "mode7" };
[UnityEngine.Serialization.FormerlySerializedAs("DropItemParent")]    public Transform ClawLiftMagnet;
    int ClawDrapeBayProsaic;
    int YorkFareBayProsaic;
    List<int> YorkFareBulk_SpineVanWhom= new List<int>(); //每隔N个掉落经验
    int YorkFareBulk_VanWhom_Quina;
    List<int> YorkFareBulk_VanWhom= new List<int>(); //掉落经验对应点击次数
[UnityEngine.Serialization.FormerlySerializedAs("TreeStepFill_Gap_Tip_Prefab")]    public Transform YorkFareBulk_Van_Wan_Denial;
    List<Transform> YorkFareBulk_Van_WanWhom= new List<Transform>(); //掉落经验对应点击次数 提示图
[UnityEngine.Serialization.FormerlySerializedAs("TreeStepFill")]    public Image YorkFareBulk;
[UnityEngine.Serialization.FormerlySerializedAs("TreeLevelImage")]    public Image YorkOrderSteal;
[UnityEngine.Serialization.FormerlySerializedAs("TreeLevelSprites")]    public Sprite[] YorkOrderAcclaim;
[UnityEngine.Serialization.FormerlySerializedAs("TreeStepFillEffect")]    public Transform YorkFareBulkSolder;
[UnityEngine.Serialization.FormerlySerializedAs("TreeExplosionEffect")]    public UIParticle YorkEcologistSolder;
[UnityEngine.Serialization.FormerlySerializedAs("TreeTreeExplosionSpine")]    public SkeletonGraphic YorkYorkEcologistLedge;
    [HideInInspector] [UnityEngine.Serialization.FormerlySerializedAs("TreeLevel")]public int YorkOrder;
[UnityEngine.Serialization.FormerlySerializedAs("TreeLevelText")]    public Text YorkOrderJazz;
    [HideInInspector] [UnityEngine.Serialization.FormerlySerializedAs("TreeMoney")]public float YorkDrape; //游戏内货币
[UnityEngine.Serialization.FormerlySerializedAs("TreeMoneyText")]    public Text YorkDrapeJazz;
    float SkillDrape;
    int YorkLedgeSiltByPlate; //树左右摆动动画切换
[UnityEngine.Serialization.FormerlySerializedAs("ClickTip")]    public GameObject SkillWan;
[UnityEngine.Serialization.FormerlySerializedAs("ChangeTreeEffect")]    public GameObject HarlemYorkSolder; //更换新树转场
    Transform _Punish;

    [Space(20)]
    [Header("挂机")]
[UnityEngine.Serialization.FormerlySerializedAs("SecondGetMoneyText")]    public Text LitterWebDrapeJazz;
    float LitterWebDrape; // 每秒获得的金额
    Transform ForgetDrapeMagnet; //地面堆积的钱
[UnityEngine.Serialization.FormerlySerializedAs("GroundMoney_OnlyMoney")]    public Transform ForgetDrape_PassDrape; //地面堆积的钱 只有绿票应付审
[UnityEngine.Serialization.FormerlySerializedAs("GroundMoney_MoneyAndDiamond")]    public Transform ForgetDrape_DrapeKeaBlanket; //地面堆积的钱 有绿票和钻石
    List<Transform> ForgetDrapeWhom= new List<Transform>();
    float LoamSeaDrape;
    float LoamSeaDrape_LamentThose; //领取挂机收益前的最大金额 防止升级后 最大收益变多导致地面钱堆减少
[UnityEngine.Serialization.FormerlySerializedAs("GetIdelMoneyBtn")]    public Button WebBeakDrapeSod;
[UnityEngine.Serialization.FormerlySerializedAs("GetIdelMoneyBtnTip")]    public Transform WebBeakDrapeSodWan;
[UnityEngine.Serialization.FormerlySerializedAs("GetIdelMoneyBtnEffect")]    public Transform WebBeakDrapeSodSolder;
    float BeakDrape_Litter;
    float SpineBeakDrape;
    int LoamCope; //挂机时间
[UnityEngine.Serialization.FormerlySerializedAs("MoneyRainEffect_Front")]    public UIParticle DrapeBikeSolder_Maser;
[UnityEngine.Serialization.FormerlySerializedAs("MoneyRainEffect_Back")]    public UIParticle DrapeBikeSolder_Crew;
[UnityEngine.Serialization.FormerlySerializedAs("GetIdelMoneySpine")]    public SkeletonGraphic WebBeakDrapeLedge;
[UnityEngine.Serialization.FormerlySerializedAs("GetIdelMoneyOkEffect")]    public UIParticle WebBeakDrapeAtSolder;
    int HoofForgetDrapeFundRun; //上一次显示的地面钱数
    int ForgetDrapeFundRun; //当前显示的地面钱数
[UnityEngine.Serialization.FormerlySerializedAs("MoneyRainEffect_Diamond")]    public UIParticle DrapeBikeSolder_Blanket;

    [Space(20)]
    [Header("疯狂模式")]
[UnityEngine.Serialization.FormerlySerializedAs("FeverModeFill")]    public Image AtticCordBulk;
    int AtticCordBulk_VanWhom_Quina;
    List<int> AtticCordBulk_VanWhom= new List<int>(); //掉落疯狂模式进度对应点击次数
    [HideInInspector] [UnityEngine.Serialization.FormerlySerializedAs("IsFeverMode")]public bool HeAtticCord;
    int AtticCordCope;
    int AtticCordSkillRun;
    int AtticCordBayProsaic;
    float AtticCordSense;
    [HideInInspector] [UnityEngine.Serialization.FormerlySerializedAs("IsCanCountFeverTimer")]public bool HeAndAugerAtticSense;
    float AtticLiftClawVanSense; //疯狂模式 掉落物品间隔
[UnityEngine.Serialization.FormerlySerializedAs("FeverModeFillSpine")]    public SkeletonGraphic AtticCordBulkLedge; //进度条spine
[UnityEngine.Serialization.FormerlySerializedAs("FeverModeEffect")]    public UIParticle AtticCordSolder; //疯狂模式 特效
[UnityEngine.Serialization.FormerlySerializedAs("FeverModeEffect2")]    public UIParticle AtticCordSolder2; //疯狂模式 特效
[UnityEngine.Serialization.FormerlySerializedAs("FeverModeEffect3")]    public UIParticle AtticCordSolder3; //疯狂模式 特效
[UnityEngine.Serialization.FormerlySerializedAs("FeverModeEffectSpine")]    public SkeletonGraphic AtticCordSolderLedge; //疯狂模式 转场spine
[UnityEngine.Serialization.FormerlySerializedAs("FeverModeBG")]    public Image AtticCordBG;
[UnityEngine.Serialization.FormerlySerializedAs("FeverMode_GroundMoney")]    public Transform AtticCord_ForgetDrape; //疯狂模式 地面堆积的钱
    List<Transform> AtticCord_ForgetDrapeWhom= new List<Transform>(); //疯狂模式 地面堆积的钱

    [Space(20)]
    [Header("小玩法")]
[UnityEngine.Serialization.FormerlySerializedAs("LittleGameTriggerIcon")]    public Transform SodiumGateDraperyHarm; //小玩法触发图标 做动画提示
    int ClawLiftBayProsaic;
[UnityEngine.Serialization.FormerlySerializedAs("BoxOpenEffect")]    public UIParticle BoxHurtSolder;
[UnityEngine.Serialization.FormerlySerializedAs("Box")]    public Transform Kea;
    int PretendLiftRun;
[UnityEngine.Serialization.FormerlySerializedAs("CollectItemNumFill")]    public Image PretendLiftRunBulk;
    float LiftClawCopeVanSense;

    [Space(20)]
    [Header("升级")]
[UnityEngine.Serialization.FormerlySerializedAs("GrayMaterial")]    public Material LineFriendly; //按钮变灰
[UnityEngine.Serialization.FormerlySerializedAs("LevelUpBtn_Click")]    public Button OrderMySod_Skill; //升级 单次点击收益
[UnityEngine.Serialization.FormerlySerializedAs("LevelUpBtn_Click_Image")]    public Image OrderMySod_Skill_Steal;
[UnityEngine.Serialization.FormerlySerializedAs("LevelUpBtn_Tip")]    public GameObject OrderMySod_Wan;
    int SkillOrder;
    float Skill_OrderMyTooth;
[UnityEngine.Serialization.FormerlySerializedAs("LevelUpBtn_ClickLevelText")]    public Text OrderMySod_SkillOrderJazz;
[UnityEngine.Serialization.FormerlySerializedAs("LevelUpBtn_ClickMoneyText")]    public Text OrderMySod_SkillDrapeJazz;
[UnityEngine.Serialization.FormerlySerializedAs("LevelUpBtn_ClickPriceText")]    public Text OrderMySod_SkillToothJazz;
[UnityEngine.Serialization.FormerlySerializedAs("LevelUpBtn_Idle")]    public Button OrderMySod_Loam; //升级 挂机收益
    int LoamOrder;
    float Loam_OrderMyTooth;
[UnityEngine.Serialization.FormerlySerializedAs("LevelUpBtn_Idle_Image")]    public Image OrderMySod_Loam_Steal;
[UnityEngine.Serialization.FormerlySerializedAs("LevelUpBtn_Idle_Tip")]    public GameObject OrderMySod_Loam_Wan;
[UnityEngine.Serialization.FormerlySerializedAs("LevelUpBtn_IdleLevelText")]    public Text OrderMySod_LoamOrderJazz;
[UnityEngine.Serialization.FormerlySerializedAs("LevelUpBtn_IdleMoneyText")]    public Text OrderMySod_LoamDrapeJazz;
[UnityEngine.Serialization.FormerlySerializedAs("LevelUpBtn_IdlePriceText")]    public Text OrderMySod_LoamToothJazz;
[UnityEngine.Serialization.FormerlySerializedAs("LevelUpBtn_IdleMax")]    public Button OrderMySod_LoamSea; //升级 最大挂机收益
    int LoamSeaOrder;
    float LoamSea_OrderMyTooth;
[UnityEngine.Serialization.FormerlySerializedAs("LevelUpBtn_IdleMax_Image")]    public Image OrderMySod_LoamSea_Steal;
[UnityEngine.Serialization.FormerlySerializedAs("LevelUpBtn_IdleMax_Tip")]    public GameObject OrderMySod_LoamSea_Wan;
[UnityEngine.Serialization.FormerlySerializedAs("LevelUpBtn_IdleMaxLevelText")]    public Text OrderMySod_LoamSeaOrderJazz;
[UnityEngine.Serialization.FormerlySerializedAs("LevelUpBtn_IdleMaxText")]    public Text OrderMySod_LoamSeaJazz;
[UnityEngine.Serialization.FormerlySerializedAs("LevelUpBtn_IdleMaxPriceText")]    public Text OrderMySod_LoamSeaToothJazz;
[UnityEngine.Serialization.FormerlySerializedAs("BtnLevelUpEffect")]    public UIParticle SodOrderMySolder;
[UnityEngine.Serialization.FormerlySerializedAs("LevelUpEffect")]    public UIParticle OrderMySolder;

    [Space(20)]
    [Header("Buff")]
[UnityEngine.Serialization.FormerlySerializedAs("BuffBtn")]    public Button MoodSod;
[UnityEngine.Serialization.FormerlySerializedAs("BuffPanelPosBtn")]    public Button MoodBrineLagSod;
[UnityEngine.Serialization.FormerlySerializedAs("BuffPanel")]    public Transform MoodBrine;
    int MoodCope_Skill;
[UnityEngine.Serialization.FormerlySerializedAs("BuffText_Time_Click")]    public Text MoodJazz_Cope_Skill;
    int MoodCope_Loam;
[UnityEngine.Serialization.FormerlySerializedAs("BuffText_Time_Idle")]    public Text MoodJazz_Cope_Loam;
    int MoodCope_Attic;
[UnityEngine.Serialization.FormerlySerializedAs("BuffText_Time_Fever")]    public Text MoodJazz_Cope_Attic;
    int MoodCope_ClawLift;
[UnityEngine.Serialization.FormerlySerializedAs("BuffText_Time_DropItem")]    public Text MoodJazz_Cope_ClawLift;

    [HideInInspector] [UnityEngine.Serialization.FormerlySerializedAs("Exchange_CD")]public int Identify_CD; //钱换钻CD

    [Space(20)]
    [Header("数值曲线 测试用 观察掉落物分布是否符合预期")]
[UnityEngine.Serialization.FormerlySerializedAs("arrayLength")]    public int BrandCourse= 10; //所需数组长度
[UnityEngine.Serialization.FormerlySerializedAs("maxValue")]    public int PinSpell= 100; //最大取值范围
    [Header("值越大，前期增长越慢，1平均")] [UnityEngine.Serialization.FormerlySerializedAs("curveSteepness")]public float DeathNortheast= 1;
[UnityEngine.Serialization.FormerlySerializedAs("DrawGizmos")]    public bool LiveMidway= true; //是否绘制Gizmos
[UnityEngine.Serialization.FormerlySerializedAs("axisCenterPos")]    public Vector3 LastRecipeLag= new Vector3(0, 0, 0); //数轴起始位置（中心点）
[UnityEngine.Serialization.FormerlySerializedAs("axisTotalLength")]    public float LastSpineCourse= 10f; //数轴总长度 
[UnityEngine.Serialization.FormerlySerializedAs("pointHeight")]    public float MilkyBotany= 0.2f; //点位高度（垂直于数轴的高度）
[UnityEngine.Serialization.FormerlySerializedAs("pointSize")]    public float MilkySize= 0.08f;
[UnityEngine.Serialization.FormerlySerializedAs("pointColor")]    public Color MilkyWhale= Color.green;
    List<int> NevusFosterWhom;


    private void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        //审
        if (BurialUtil.HeField())
        {
            //隐藏提现
            ForkOweSod.gameObject.SetActive(false);
            YorkDrapeJazz.transform.parent.GetComponent<RectTransform>().anchoredPosition = new Vector2(-206, -158);
            IdentifySod.gameObject.SetActive(false);
            //改底部按钮背景
            OrderMySod_Skill.GetComponent<Image>().color = new Color(1, 1, 1, 0);
            OrderMySod_Skill.transform.GetChild(0).gameObject.SetActive(true);
            OrderMySod_Loam.GetComponent<Image>().color = new Color(1, 1, 1, 0);
            OrderMySod_Loam.transform.GetChild(0).gameObject.SetActive(true);
            OrderMySod_LoamSea.GetComponent<Image>().color = new Color(1, 1, 1, 0);
            OrderMySod_LoamSea.transform.GetChild(0).gameObject.SetActive(true);
            //隐藏获取挂机收益按钮
            WebBeakDrapeSod.gameObject.SetActive(false);
            //显示地面货币 只有钱
            ForgetDrapeMagnet = ForgetDrape_PassDrape;
            //spine和背景倒序
            YorkAlmost = YorkAlmost.Reverse().ToArray();
            IDAcclaim = IDAcclaim.Reverse().ToArray();
            //显示假背景
            GoatID.SetActive(true);
            //隐藏疯狂模式
            AtticCordBulk.transform.parent.gameObject.SetActive(false);
        }
        else //正常
        {
            //显示地面货币 有钱有钻 
            ForgetDrapeMagnet = ForgetDrape_DrapeKeaBlanket;
        }
        _Punish = UIRespect.WebOpposite().UIPunish.transform;
        ClawDrapeSkillRun = RatHuskDot.instance._GateShip.DropMoneyClickNum;
        ClawLiftSkillRun = RatHuskDot.instance._GateShip.DropItemClickNum;
        AtticCordSkillRun = RatHuskDot.instance._GateShip.FeverModeClickNum;
        LiftDraperySodiumGateRun = RatHuskDot.instance._GateShip.ItemTriggerLittleGameNum;
        AtticCordBayProsaic = PlayerPrefs.GetInt("FeverModeHitCounter", 0);
        LetAtticCordBulk_VanWhom();
        AtticCordBulk.fillAmount = AtticCordBulk_VanWhom_Quina / (float)AtticCordBulk_VanWhom.Count;
        AtticCordBulkLedge.PlayAnim("idle", true);
        for (int i = 0; i < AtticCord_ForgetDrape.childCount; i++)
            AtticCord_ForgetDrapeWhom.Add(AtticCord_ForgetDrape.GetChild(i));
        AtticCord_ForgetDrapeWhom = AtticCord_ForgetDrapeWhom.OrderByDescending(x => Vector2.Distance(x.transform.position, YorkLedge.transform.position)).ToList();
        // for (int i = 0; i < FeverMode_GroundMoneyList.Count; i++)
        //     FeverMode_GroundMoneyList[i].transform.SetAsLastSibling();
        AtticCord_ForgetDrape.gameObject.SetActive(false);
        YorkOrder = PlayerPrefs.GetInt("TreeLevel", 0);
        if (FirnRespect.instance.HeWith)
            YorkOrder = FirnRespect.instance.WithYorkOrder;
        YorkOrderJazz.text = "LV." + (YorkOrder + 1).ToString();
        for (int i = 0; i < 100; i++) // 每级+1
            YorkFareBulk_SpineVanWhom.Add(3 + i * 1);
        YorkDrape = PlayerPrefs.GetFloat("TreeMoney", 0);
        YorkDrapeJazz.text = YorkDrape.ToString("F1");
        YorkFareBayProsaic = PlayerPrefs.GetInt("TreeStepHitCounter", 0);
        LetYorkSkillRun();
        LetYorkFareBulk_VanWhom();
        LetYorkCord();
        if (YorkFareBayProsaic >= YorkFareBulk_VanWhom[0])
            YorkFareBulk.fillAmount = (float)YorkFareBulk_VanWhom_Quina / YorkFareBulk_VanWhom.Count; //TreeStepFill_GapList[TreeStepFill_GapList_Index] / (float)MaxStepNum;
        else
            YorkFareBulk.fillAmount = 0;
        LetYorkFareBulkSolderLag();
        SkillSod.onClick.AddListener(SkillYork);
        PretendLiftRun = PlayerPrefs.GetInt("CollectItemNum", 0);
        PretendLiftRunBulk.fillAmount = PretendLiftRun / (float)LiftDraperySodiumGateRun;
        WebBeakDrapeSod.onClick.AddListener(WebBeakDrape);
        IdentifySod.onClick.AddListener(() => { HurtUIBust(nameof(IdentifyBrine)); });
        // 升级
        LetOrderMyPoet();
        OrderMySod_Skill.onClick.AddListener(() => { OrderMy("Click"); });
        OrderMySod_Loam.onClick.AddListener(() => { OrderMy("Idle"); });
        OrderMySod_LoamSea.onClick.AddListener(() => { OrderMy("IdleMax"); });
        // 闲时收益
        ForgetDrape_PassDrape.gameObject.SetActive(false);
        ForgetDrape_DrapeKeaBlanket.gameObject.SetActive(false);
        ForgetDrapeMagnet.gameObject.SetActive(true);
        for (int i = 0; i < ForgetDrapeMagnet.childCount; i++)
            ForgetDrapeWhom.Add(ForgetDrapeMagnet.GetChild(i));
        ForgetDrapeWhom = ForgetDrapeWhom.OrderByDescending(x => Vector2.Distance(x.transform.position, YorkLedge.transform.position)).ToList();
        for (int i = 0; i < ForgetDrapeWhom.Count; i++)
            ForgetDrapeWhom[i].transform.SetAsLastSibling();
        SpineBeakDrape = PlayerPrefs.GetFloat("TotalIdelMoney", 0);
        LoamCope = PlayerPrefs.GetInt("IdleTime", 0); //挂机时间
        // 离线收益
        LoamSeaDrape_LamentThose = LoamSeaDrape;
        int OfflineTime = CopeRespect.WebOpposite().WebVoltageCope();
        if (OfflineTime > 60)
        {
            int LoamSeaOrder= PlayerPrefs.GetInt("IdleMaxLevel", 0);
            float OfflineMoney = BeakDrape_Litter * OfflineTime;
            //print("实际收益： " + OfflineMoney + "   最大能领取收益：" + IdleMaxMoney);
            OfflineMoney = Mathf.Min(OfflineMoney, LoamSeaDrape);
            if (OfflineMoney > 0)
                UIRespect.WebOpposite().FundUIAware(nameof(VoltageBrine)).GetComponent<VoltageBrine>().Park_Voltage(OfflineTime, OfflineMoney);
        }
        //显示挂机收益
        FundForgetDrape();
        InvokeRepeating(nameof(Loam_AgeDrape), 1, 1);
        // 刷新Buff时间
        MoodSod.onClick.AddListener(() => { UIRespect.WebOpposite().FundUIAware(nameof(MoodBrine)); });
        MoodBrineLagSod.onClick.AddListener(() => { HarlemBrineLag(); });
        MoodCope_Skill = PlayerPrefs.GetInt("BuffTime_Click", 0);
        MoodCope_Skill -= OfflineTime;
        PlayerPrefs.SetInt("BuffTime_Click", MoodCope_Skill);
        MoodCope_Loam = PlayerPrefs.GetInt("BuffTime_Idle", 0);
        MoodCope_Loam -= OfflineTime;
        PlayerPrefs.SetInt("BuffTime_Idle", MoodCope_Loam);
        MoodCope_Attic = PlayerPrefs.GetInt("BuffTime_Fever", 0);
        MoodCope_Attic -= OfflineTime;
        PlayerPrefs.SetInt("BuffTime_Fever", MoodCope_Attic);
        MoodCope_ClawLift = PlayerPrefs.GetInt("BuffTime_DropItem", 0);
        MoodCope_ClawLift -= OfflineTime;
        PlayerPrefs.SetInt("BuffTime_DropItem", MoodCope_ClawLift);
        InvokeRepeating(nameof(FlashyMoodCope), 0, 1);
        if (MoodCope_Skill > 0 || MoodCope_Loam > 0 || MoodCope_Attic > 0 || MoodCope_ClawLift > 0)
            MoodBrine.gameObject.SetActive(true);
        else
            MoodBrine.gameObject.SetActive(false);
        //设置按钮
        LumiereSod.onClick.AddListener(() => { UIRespect.WebOpposite().FundUIAware(nameof(LumiereBrine)); });
        // 兑换
        Identify_CD = PlayerPrefs.GetInt("Exchange_CD", 0);
        Identify_CD -= OfflineTime;
        if (Identify_CD < 0)
            Identify_CD = 0;
        PlayerPrefs.SetInt("Exchange_CD", Identify_CD);
        InvokeRepeating(nameof(FlashyIdentifyCD), 1, 1);
        // 引导
        bool IsGuideCashOut = KindShipRespect.WebRape("IsGuideCashOut");
        if (!BurialUtil.HeField() && !IsGuideCashOut)
            Flute_1();
        else
        {
            SkillWan.gameObject.SetActive(true);
            //飞行气泡
            InvokeRepeating(nameof(FundShyZagros), 0, 60);
        }

        //测试按钮
        With_Plain.onClick.AddListener(() => { UIRespect.WebOpposite().FundUIAware(nameof(NervePlainBrine)); });
        With_Leak.onClick.AddListener(() => { UIRespect.WebOpposite().FundUIAware(nameof(AchieveBrine)); });
        With_Sash.onClick.AddListener(() => { UIRespect.WebOpposite().FundUIAware(nameof(SashBrine)); });
    }
    void FundShyZagros()
    {
        _ShyZagros.Shy();
    }

    void ToFundSkillWan()
    {
        if (UIRespect.WebOpposite().HeGateBrineWin())
            SkillWan.gameObject.SetActive(true);
    }
    public void ChopSkillWan()
    {
        SkillWan.gameObject.SetActive(false);
    }

    void Update()
    {
        //  fever模式倒计时
        if (HeAtticCord && HeAndAugerAtticSense)
        {
            AtticCordSense -= Time.deltaTime;
            AtticCordBulk.fillAmount = AtticCordSense / AtticCordCope;
            if (AtticCordSense <= 0)
            {
                HeAndSkill = false;
                HeAtticCord = false;
                AtticCordSolder.StopEmission();
                AtticCordSolder2.StopEmission();
                AtticCordSolder3.StopEmission();
                AtticCordBayProsaic = 0;
                PlayerPrefs.SetInt("FeverModeHitCounter", AtticCordBayProsaic);
                AtticCordBulk_VanWhom.Clear();
                KindShipRespect.LetManTrout("FeverModeFill_GapList", AtticCordBulk_VanWhom.ToArray());
                LetAtticCordBulk_VanWhom();
                AtticCordBulk.fillAmount = AtticCordBulk_VanWhom_Quina / (float)AtticCordBulk_VanWhom.Count;
                AtticCordBulkLedge.PlayAnim("idle", true);

                RewardData FeverReward = PoetHeel.WebNephewShipAtDoctorKeaMerge(RatHuskDot.instance._GateShip.FeverReward);
                HurtUIBust(nameof(TheLogBrine)).GetComponent<TheLogBrine>().Park(null, FeverReward, () =>
                {
                    int Index = Mathf.Min(YorkOrder, YorkAlmost.Length - 1);
                    YorkLedge.skeletonDataAsset = YorkAlmost[Index];
                    YorkLedge.Initialize(true);
                    LetYorkCord();
                    AtticCordBG.DOFade(0, .5f).SetEase(Ease.Linear);
                    AtticCord_ForgetDrape.gameObject.SetActive(false);
                    ForgetDrapeMagnet.gameObject.SetActive(true);
                    WebBeakDrapeSod.transform.parent.gameObject.SetActive(true);
                    MoodSod.transform.gameObject.SetActive(true);
                    IdentifySod.transform.gameObject.SetActive(true);
                    YorkOrderJazz.transform.parent.gameObject.SetActive(true);
                    YorkLedge.transform.DOKill();
                    YorkLedge.transform.localPosition = new Vector2(0, -212);
                    YorkLedge_Adult.transform.DOKill();
                    YorkLedge_Adult.transform.localPosition = new Vector2(0, -212);
                    DrapeBikeSolder_Maser.gameObject.SetActive(true);
                    DrapeBikeSolder_Crew.gameObject.SetActive(true);
                    DrapeBikeSolder_Blanket.gameObject.SetActive(false);
                    BongoDot.WebOpposite().DripID(BongoSkin.SceneMusic.Sound_BGM, true);
                    BongoDot.WebOpposite().LetKitCuban(1);
                    HeAndSkill = true;
                }, "1007");
            }
        }

        //掉落物间隔(防止过快点击 掉落物大量出现)
        LiftClawCopeVanSense += Time.deltaTime;

        // 疯狂模式掉落物间隔
        AtticLiftClawVanSense += Time.deltaTime;
    }
    public void ConvergeAttic() //继续被打断的疯狂模式
    {
        HeAndSkill = true;

        if (HeAtticCord)
        {
            AtticCordSense += 1;
            HeAndAugerAtticSense = true;
        }
    }
    void LetAtticCordBulk_VanWhom() //设置疯狂模式掉落物位置
    {
        AtticCordBulk_VanWhom.Clear();
        if (KindShipRespect.WebManTrout("FeverModeFill_GapList") != null && KindShipRespect.WebManTrout("FeverModeFill_GapList").Length > 0)
            AtticCordBulk_VanWhom = KindShipRespect.WebManTrout("FeverModeFill_GapList").ToList();
        else
        {
            //测试 
            AtticCordBulk_VanWhom = CrowdManWhom(RatHuskDot.instance._GateShip.FeverItemNum, AtticCordSkillRun);
            KindShipRespect.LetManTrout("FeverModeFill_GapList", AtticCordBulk_VanWhom.ToArray());
        }
        AtticCordBulk_VanWhom_Quina = 0;
        string str = "";
        for (int i = 0; i < AtticCordBulk_VanWhom.Count; i++)
        {
            if (AtticCordBayProsaic >= AtticCordBulk_VanWhom[i])
                AtticCordBulk_VanWhom_Quina++;
            str += AtticCordBulk_VanWhom[i] + " | ";
        }
        if (AtticCordBulk_VanWhom_Quina >= AtticCordBulk_VanWhom.Count)
            AtticCordBulk_VanWhom_Quina = AtticCordBulk_VanWhom.Count - 1;
        //print("疯狂模式掉落物位置： " + str);
    }
    List<int> CrowdManWhom(int Count, int Max) //生成固定间隔的一组数
    {
        int Gap = Max / Count;
        List<int> intList = new List<int>();
        for (int i = 1; i < Count + 1; i++)
            intList.Add(i * Gap);
        intList[^1] = Max;
        return intList;
    }

    void SkillYork() //核心方法 点击树 触发各种事件
    {
        if (!HeAndSkill)
            return;

        if (FluteQuina == 2)
            Flute_3();

        //点击提示
        SkillWan.gameObject.SetActive(false);
        CancelInvoke(nameof(ToFundSkillWan));
        InvokeRepeating(nameof(ToFundSkillWan), 5, 5);

        BongoDot.WebOpposite().DripSolder(BongoSkin.UIMusic.Pig);
        BongoDot.WebOpposite().DripDepress(Lofelt.NiceVibrations.HapticPatterns.PresetType.SoftImpact);
        // 点击达到最大次数 爆掉发钱 树升级
        if (!HeAtticCord)
            YorkFareBayProsaic++;
        if (FirnRespect.instance.HeWith)
            YorkFareBayProsaic += FirnRespect.instance.SkillAgeRun;
        PlayerPrefs.SetInt("TreeStepHitCounter", YorkFareBayProsaic);
        if (YorkFareBulk_VanWhom_Quina >= YorkFareBulk_VanWhom.Count)
            YorkFareBulk_VanWhom_Quina = YorkFareBulk_VanWhom.Count - 1;
        //print("升级掉落物 点击： " + TreeStepHitCounter + "   掉落： " + TreeStepFill_GapList[TreeStepFill_GapList_Index]);
        if (YorkFareBayProsaic == YorkFareBulk_VanWhom[YorkFareBulk_VanWhom_Quina] || YorkFareBayProsaic >= SeaFareRun)
        {
            ClawLiftDull("树等级掉落预制体", YorkFareBulkSolder.transform, () =>
            {
                DOTween.To(() => YorkFareBulk.fillAmount, x => YorkFareBulk.fillAmount = x, (float)YorkFareBulk_VanWhom_Quina / YorkFareBulk_VanWhom.Count, .3f).OnUpdate(() =>
                {
                    LetYorkFareBulkSolderLag();
                });
            });
            LetYorkFareBulk_VanWhom();
        }

        if (YorkFareBayProsaic >= SeaFareRun)
        {
            HeAndSkill = false;
            YorkOrder++;
            PlayerPrefs.SetInt("TreeLevel", YorkOrder);
            PalmMusicTedium.WebOpposite().GillMusic("1004");

            if (HeAtticCord)
                HeAndAugerAtticSense = false;

            CopeRespect.WebOpposite().Stove(2, () => //等特效飞行动画 
            {
                YorkLedge.Skeleton.SetToSetupPose();
                YorkLedge.AnimationState.Apply(YorkLedge.Skeleton);
                YorkLedge.PlayAnim("end", false);
                YorkLedge_Adult.PlayAnim("end", false);
                YorkYorkEcologistLedge.PlayAnim("animation", false);
                CancelInvoke(nameof(DripLoamDull));
                BongoDot.WebOpposite().DripDepress(Lofelt.NiceVibrations.HapticPatterns.PresetType.Success);
                BongoDot.WebOpposite().DripSolder(BongoSkin.UIMusic.PigBreak);
                CopeRespect.WebOpposite().Stove(1, () =>
                {
                    YorkEcologistSolder.Play();
                });
                CopeRespect.WebOpposite().Stove(2, () =>  //等树爆炸spine
                {
                    RewardData TreeLevelReward = new RewardData();
                    TreeLevelReward.type = RewardType.Cash;
                    int TreeRewardListIndex = Mathf.Min(YorkOrder, RatHuskDot.instance._GateShip.TreeRewardList.Count - 1);
                    TreeLevelReward.num = (float)RatHuskDot.instance._GateShip.TreeRewardList[TreeRewardListIndex];
                    HurtUIBust(nameof(TheLogBrine)).GetComponent<TheLogBrine>().Park(null, TreeLevelReward, () =>
                    {
                        LetYorkSkillRun(); // 重新初始化阶段数
                        ClawDrapeBayProsaic = 0;
                        YorkFareBayProsaic = 0;
                        PlayerPrefs.SetInt("TreeStepHitCounter", 0);
                        LetYorkFareBulk_VanWhom();
                        YorkFareBulk.fillAmount = 0; //TreeStepHitCounter / (float)MaxStepNum;
                        LetYorkFareBulkSolderLag();
                        YorkOrderJazz.text = "LV." + (YorkOrder + 1).ToString();
                        YorkLedge.Skeleton.SetToSetupPose();
                        YorkLedge.AnimationState.Apply(YorkLedge.Skeleton);
                        YorkLedge.PlayAnim("hit_1-3", false);
                        YorkLedge_Adult.PlayAnim("hit_1-3", false);
                        StoveDripLoamDull();
                        HeAndSkill = true;

                        HarlemYorkSolder.SetActive(true);
                        CopeRespect.WebOpposite().Stove(2, () =>
                        {
                            HarlemYorkSolder.SetActive(false);

                            bool IsRateUs = PlayerPrefs.GetInt("RateUs") == 1;
                            if (!BurialUtil.HeField() && !IsRateUs)
                            {
                                HurtUIBust(nameof(HornUsBrine));
                                PlayerPrefs.SetInt("RateUs", 1);
                                PalmMusicTedium.WebOpposite().GillMusic("1002");
                            }
                        });

                    }, "1005");
                });
                return;
            });
        }
        LetYorkCord();
        YorkLedgeSiltByPlate++;
        if (DullRisk_Cord == "mode1" || DullRisk_Cord == "mode2" || DullRisk_Cord == "mode3")
            YorkLedge.PlayAnimAndSetStartTime("hit_1-3", false, YorkLedgeSiltByPlate % 2 == 0 ? 0 : .25f, 1);
        else
            YorkLedge.PlayAnimAndSetStartTime("hit_4-7", false, YorkLedgeSiltByPlate % 2 == 0 ? 0 : .25f, 1);
        YorkLedgeTapir?.Kill();
        YorkLedgeTapir = YorkLedge.transform.DOScaleY(0.8f, 0.1f).OnComplete(() =>
        {
            YorkLedgeTapir = YorkLedge.transform.DOScaleY(1.1f, 0.1f).OnComplete(() =>
            {
                YorkLedgeTapir = YorkLedge.transform.DOScale(1f, 0.1f);
            });
        });

        // 点击达到一定次数 掉落钱
        ClawDrapeBayProsaic++;
        if (ClawDrapeBayProsaic >= ClawDrapeSkillRun)
        {
            if (MoodCope_Skill > 0)
                AgeYorkDrape(SkillDrape * 2);
            else
                AgeYorkDrape(SkillDrape);
            ClawDrapeBayProsaic = 0;
            if (HeAtticCord)
            {
                GameObject DropDiamond = EightyTape.Instance.Web("掉钻粒子");
                DropDiamond.transform.SetParent(ClawLiftMagnet);
                DropDiamond.transform.localScale = Vector3.one;
                DropDiamond.transform.localPosition = LiftClawLag;
                LetClawDrapeSolderRun(DropDiamond, 10);
                DropDiamond.SetActive(true);
                //DropDiamond.GetComponent<Rigidbody2D>().AddForce(new Vector2(Random.Range(-1f, 1f) * DropMoneySideForce, DropMoneyUpForce), ForceMode2D.Impulse);
                CopeRespect.WebOpposite().Stove(3, () =>
                {
                    EightyTape.Instance.Coerce("掉钻粒子", DropDiamond);
                });

            }
            else
            {
                GameObject DropMoney = EightyTape.Instance.Web("掉钱粒子");
                DropMoney.transform.SetParent(ClawLiftMagnet);
                DropMoney.transform.localScale = Vector3.one;
                DropMoney.transform.localPosition = LiftClawLag; //new Vector2(Random.Range(-50f, 50f), Random.Range(-50f, 50f));
                LetClawDrapeSolderRun(DropMoney, SkillOrder + 4);
                DropMoney.SetActive(true);
                //DropMoney.GetComponent<Rigidbody2D>().AddForce(new Vector2(Random.Range(-1f, 1f) * DropMoneySideForce, DropMoneyUpForce), ForceMode2D.Impulse);
                CopeRespect.WebOpposite().Stove(3, () =>
                {
                    EightyTape.Instance.Coerce("掉钱粒子", DropMoney);
                });
            }
        }

        // 点击有一定概率掉钻石
        bool IsDropCash = Random.value < RatHuskDot.instance._GateShip.ClickDropCashRate;
        if (!BurialUtil.HeField() && IsDropCash && !HeAtticCord)
        {
            GameObject DropDiamond = EightyTape.Instance.Web("掉钻粒子");
            DropDiamond.transform.SetParent(ClawLiftMagnet);
            DropDiamond.transform.SetAsLastSibling();
            DropDiamond.transform.localScale = Vector3.one;
            DropDiamond.transform.localPosition = LiftClawLag;
            LetClawDrapeSolderRun(DropDiamond, 1);
            DropDiamond.SetActive(true);
            CopeRespect.WebOpposite().Stove(3, () =>
            {
                EightyTape.Instance.Coerce("掉钻粒子", DropDiamond);
            });
            ZJT_Manager.WebOpposite().AddMoney((float)RatHuskDot.instance._GateShip.ClickDropCashNum);
        }

        // 点击达到一定次数 掉落物品 物品大于ItemTriggerLittleGameNum触发小游戏
        if (HeAndSkill && !HeAtticCord)
        {
            ClawLiftBayProsaic++;
            if (MoodCope_ClawLift > 0)
                ClawLiftBayProsaic++;

            //疯狂模式最后两秒不计数 防止奖励弹窗重复触发
            if (HeAtticCord && AtticCordSense < 2)
                ClawLiftBayProsaic = 0;
        }
        if (HeAndSkill && ClawLiftBayProsaic >= ClawLiftSkillRun && LiftClawCopeVanSense >= RatHuskDot.instance._GateShip.ItemDropTimeGap)
        {
            LiftClawCopeVanSense = 0;
            PretendLiftRun++;
            PlayerPrefs.SetInt("CollectItemNum", PretendLiftRun);
            if (PretendLiftRun >= LiftDraperySodiumGateRun)
                HeAndSkill = false;
            ClawLiftBayProsaic = 0;
            AtticLiftClawVanSense = 0; //重置疯狂模式掉落时间间隔 防止小游戏掉落物和疯狂模式掉落物同时出现

            int LittleGameIndex = PoetHeel.WebSodiumGateQuinaAtDoctor(RatHuskDot.instance._GateShip.LittleGameWeight);
            ClawLiftDull("小游戏掉落预制体", null, () =>
            {
                if (PretendLiftRun >= LiftDraperySodiumGateRun) //触发小游戏
                {
                    PretendLiftRun = 0;
                    PlayerPrefs.SetInt("CollectItemNum", PretendLiftRun);
                    PretendLiftRunBulk.fillAmount = 0;

                    if (LittleGameIndex == 0)
                        UIRespect.WebOpposite().FundUIAware(nameof(NervePlainBrine));
                    else if (LittleGameIndex == 1)
                        UIRespect.WebOpposite().FundUIAware(nameof(AchieveBrine));
                    else
                        UIRespect.WebOpposite().FundUIAware(nameof(SashBrine));

                    if (HeAtticCord)
                        HeAndAugerAtticSense = false;

                    PalmMusicTedium.WebOpposite().GillMusic("1008");
                }
            }, LittleGameIndex);
        }
        //print("小游戏点击计数： " + DropItemHitCounter + "   掉落物计数： " + CollectItemNum + "   计时： " + ItemDropTimeGapTimer);

        //点击一定次数 进入疯狂模式
        if (!HeAtticCord && HeAndSkill && !BurialUtil.HeField())
        {
            if (AtticCordBayProsaic + 1 == AtticCordBulk_VanWhom[AtticCordBulk_VanWhom_Quina])
            {
                if (AtticLiftClawVanSense >= RatHuskDot.instance._GateShip.FeverItemDropTimeGap)
                {
                    if (LiftClawCopeVanSense >= RatHuskDot.instance._GateShip.ItemDropTimeGap - 2)
                        LiftClawCopeVanSense -= 2;
                    AtticLiftClawVanSense = 0;
                    AtticCordBayProsaic++;
                    PlayerPrefs.SetInt("FeverModeHitCounter", AtticCordBayProsaic);
                }
            }
            else
            {
                AtticCordBayProsaic++;
                PlayerPrefs.SetInt("FeverModeHitCounter", AtticCordBayProsaic);
            }
            if (FirnRespect.instance.HeWith)
                AtticCordBayProsaic += FirnRespect.instance.AtticAgeRun;
            //print("疯狂模式 点击： " + FeverModeHitCounter + "  掉落： " + FeverModeFill_GapList[FeverModeFill_GapList_Index]);
            if (AtticCordBayProsaic == AtticCordBulk_VanWhom[AtticCordBulk_VanWhom_Quina] || AtticCordBayProsaic >= AtticCordSkillRun)
            {
                AtticCordBulk_VanWhom_Quina++;
                AtticCordBulk_VanWhom_Quina = Mathf.Clamp(AtticCordBulk_VanWhom_Quina, 0, AtticCordBulk_VanWhom.Count - 1);
                ClawLiftDull("疯狂模式掉落预制体", AtticCordBulk.transform, () =>
                {
                    DOTween.To(() => AtticCordBulk.fillAmount, x => AtticCordBulk.fillAmount = x, (float)AtticCordBulk_VanWhom_Quina / AtticCordBulk_VanWhom.Count, .3f);
                });
            }
            if (AtticCordBayProsaic >= AtticCordSkillRun)
            {
                HeAndSkill = false;
                CopeRespect.WebOpposite().Stove(2, () =>
                {
                    AtticCordSolderLedge.Initialize(true);
                    AtticCordSolderLedge.gameObject.SetActive(true);
                    AtticCordSolderLedge.PlayAnim("animation3", false);
                });
                CopeRespect.WebOpposite().Stove(3, () =>
                {
                    AtticCordBG.DOFade(1, 1).SetEase(Ease.Linear);
                    int Index = YorkAlmost.Length - 1;
                    YorkLedge.skeletonDataAsset = YorkAlmost[Index];
                    YorkLedge.Initialize(true);
                    LetYorkCord();
                    ForgetDrapeMagnet.gameObject.SetActive(false);
                    WebBeakDrapeSod.transform.parent.gameObject.SetActive(false);
                    MoodSod.transform.gameObject.SetActive(false);
                    IdentifySod.transform.gameObject.SetActive(false);
                    YorkOrderJazz.transform.parent.gameObject.SetActive(false);
                    YorkLedge.transform.DOLocalMoveY(-300, 1).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine);
                    YorkLedge_Adult.transform.DOLocalMoveY(-300, 1).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine);
                    DrapeBikeSolder_Maser.gameObject.SetActive(false);
                    DrapeBikeSolder_Crew.gameObject.SetActive(false);
                    DrapeBikeSolder_Blanket.gameObject.SetActive(true);
                });
                CopeRespect.WebOpposite().Stove(5, () =>
                {
                    BongoDot.WebOpposite().DripID(BongoSkin.SceneMusic.Sound_BGM, true);
                    BongoDot.WebOpposite().LetKitCuban(1.1f);
                    AtticCord_FundForgetDrape();
                    AtticCordSolderLedge.gameObject.SetActive(false);
                    HeAndSkill = true;
                    HeAtticCord = true;
                    AtticCordCope = RatHuskDot.instance._GateShip.FeverModeTime;
                    if (MoodCope_Attic > 0)
                        AtticCordCope += 10;
                    AtticCordSense = AtticCordCope;
                    HeAndAugerAtticSense = true;
                    AtticCordSolder.Play();
                    AtticCordSolder.StartEmission();
                    AtticCordSolder2.Play();
                    AtticCordSolder2.StartEmission();
                    AtticCordSolder3.Play();
                    AtticCordSolder3.StartEmission();
                    AtticCordBulkLedge.PlayAnim("full", true);
                    PalmMusicTedium.WebOpposite().GillMusic("1006");

                    int HistoryFever = PlayerPrefs.GetInt("HistoryFever", 0);
                    HistoryFever++;
                    PlayerPrefs.SetInt("HistoryFever", HistoryFever);
                });
            }
        }
        //疯狂模式镜头抖动
        if (HeAtticCord)
        {
            _Punish.DOKill();
            _Punish.DORotate(new Vector3(0, 0, Random.value < .5f ? 1 : -1), .05f).SetLoops(2, LoopType.Yoyo).OnComplete(() =>
            {
                _Punish.localEulerAngles = Vector3.zero;
            });
        }
    }

    void LetClawDrapeSolderRun(GameObject DropMoney, int EffectNum) //修改掉钱粒子播放数量
    {
        ParticleSystem.EmissionModule EmissionModule = DropMoney.transform.GetComponentInChildren<ParticleSystem>().emission;
        ParticleSystem.Burst[] bursts = new ParticleSystem.Burst[EmissionModule.burstCount];
        EmissionModule.GetBursts(bursts);
        bursts[0].count = new ParticleSystem.MinMaxCurve(EffectNum);
        EmissionModule.SetBursts(bursts);
    }

    void ClawLiftDull(string ItemName, Transform FlyTarget, UnityAction OnComplete, int LittleGameIndex = -1) //各类掉落物统一动画
    {
        GameObject Item = EightyTape.Instance.Web(ItemName);
        Item.transform.SetParent(ClawLiftMagnet);
        Item.transform.localPosition = LiftClawLag;
        Item.transform.localScale = Vector3.one * 0.1f;
        Item.transform.DOScale(new Vector3(1.5f, 1.5f, 1.5f), .7f).SetEase(Ease.Linear);
        Vector2 JumpPos = new Vector2(0, -200);
        Item.transform.DOLocalJump(JumpPos, 600, 1, .8f).SetEase(Ease.Linear).OnComplete(() =>
        {
            if (FlyTarget != null) //如果有目标 就飞向目标
            {
                Item.transform.DOScale(Vector2.one * .5f, .5f).SetDelay(.7f);
                Item.transform.DOMove(FlyTarget.position, .5f).SetDelay(.7f).SetEase(Ease.InBack).OnComplete(() =>
                {
                    CopeRespect.WebOpposite().Stove(.1f, () => //等特效飞行动画在原地停留
                    {
                        OnComplete?.Invoke();
                        EightyTape.Instance.Coerce(ItemName, Item);
                    });
                });
            }
            else //如果没有目标 就原地消失
            {
                Item.transform.DOScale(Vector3.zero, .3f).SetEase(Ease.InBack).SetDelay(.7f).OnComplete(() =>
                {
                    OnComplete?.Invoke();
                    EightyTape.Instance.Coerce(ItemName, Item);
                });
            }
        });
        if (LittleGameIndex != -1)
        {
            Item.transform.Find("转盘").gameObject.SetActive(LittleGameIndex == 0);
            Item.transform.Find("刮刮卡").gameObject.SetActive(LittleGameIndex == 1);
            Item.transform.Find("老虎机").gameObject.SetActive(LittleGameIndex == 2);
        }

        BongoDot.WebOpposite().DripDepress(Lofelt.NiceVibrations.HapticPatterns.PresetType.HeavyImpact);
        BongoDot.WebOpposite().DripSolder(BongoSkin.UIMusic.SFX_LuckyWheelCollection);
    }

    #region 树
    // 树各阶段点击数  
    void LetYorkSkillRun()
    {
        int TreeClickNumTotalListIndex = Mathf.Min(YorkOrder, RatHuskDot.instance._GateShip.TreeClickNumTotalList.Count - 1);
        int TotalNum = RatHuskDot.instance._GateShip.TreeClickNumTotalList[TreeClickNumTotalListIndex];
        //计算长大所需点击次数
        FareRunWhom = new int[RatHuskDot.instance._GateShip.TreeClickNumRateList.Count];
        for (int i = 0; i < FareRunWhom.Length; i++)
            FareRunWhom[i] = (int)(TotalNum * RatHuskDot.instance._GateShip.TreeClickNumRateList[i]);
        //根据等级切换对应spine
        int Index = Mathf.Min(YorkOrder, YorkAlmost.Length - 1);
        YorkLedge.skeletonDataAsset = YorkAlmost[Index];
        YorkLedge.Initialize(true);
        IDSteal.sprite = IDAcclaim[Index];
        SeaFareRun = TotalNum;
        StoveDripLoamDull();
        //print("树等级：" + TreeLevel + "   需要总点击次数：" + MaxStepNum + "   每阶段需要点击次数：| " + StepNumList[0] + " | " + StepNumList[1] + " | " + StepNumList[2] + " | " + StepNumList[3] + " | " + StepNumList[4] + " | " + StepNumList[5] + " | " + StepNumList[6]);
    }

    void LetYorkCord() //根据点击次数设置树使用哪个阶段的成长动画
    {
        DullRisk_Cord = "mode1";
        LiftClawLag = YorkLedge.transform.localPosition + (Vector3)LiftClawLagFrenzyWhom[0];
        if (FareRunWhom == null || FareRunWhom.Length == 0)
            DullRisk_Cord = DullBowel[0];
        int[] cumulativeSteps = new int[FareRunWhom.Length];
        int sum = 0;
        for (int i = 0; i < FareRunWhom.Length; i++)
        {
            sum += FareRunWhom[i];
            cumulativeSteps[i] = sum;
        }
        for (int i = cumulativeSteps.Length - 1; i >= 0; i--)
        {
            if (YorkFareBayProsaic > cumulativeSteps[i])
            {
                int modeIndex = Mathf.Min(i + 1, DullBowel.Length - 1);
                DullRisk_Cord = DullBowel[modeIndex];
                LiftClawLag = YorkLedge.transform.localPosition + (Vector3)LiftClawLagFrenzyWhom[modeIndex];
                break;
            }
        }
        //print("当前成长阶段动画：" + AnimName_Mode + "   掉落物位置：" + ItemDropPos);
        // 应用皮肤和动画
        YorkLedge.Skeleton.SetToSetupPose();
        YorkLedge.AnimationState.Apply(YorkLedge.Skeleton);
        YorkLedge.PlayAnim(DullRisk_Cord, true);
        YorkLedge_Adult.PlayAnim(DullRisk_Cord, true);
        StoveDripLoamDull();
    }

    void StoveDripLoamDull()
    {
        CancelInvoke(nameof(DripLoamDull));
        Invoke(nameof(DripLoamDull), .7f);
    }
    void DripLoamDull()
    {
        YorkLedge.PlayAnim("idle", true, 1);
        YorkLedge_Adult.PlayAnim("idle", true, 1);
    }

    void LetYorkFareBulkSolderLag() //特效跟随在进度条末端
    {
        float Horn= YorkFareBulk.fillAmount;
        float FillWeight = YorkFareBulk.GetComponent<RectTransform>().sizeDelta.x;
        float FillStartPosX = -FillWeight * .5f;
        YorkFareBulkSolder.localPosition = new Vector2(FillStartPosX + FillWeight * Horn, 6);
    }

    void LetYorkFareBulk_VanWhom() //设置树升级掉落物位置
    {
        YorkFareBulk_VanWhom.Clear();
        int TreeStepFill_TotalGapList_Index = Mathf.Min(YorkOrder, YorkFareBulk_SpineVanWhom.Count - 1);
        YorkFareBulk_VanWhom = PancreasSandyTrout(YorkFareBulk_SpineVanWhom[TreeStepFill_TotalGapList_Index], SeaFareRun, DeathNortheast);
        YorkFareBulk_VanWhom_Quina = 0;
        string str = "";
        for (int i = 0; i < YorkFareBulk_VanWhom.Count; i++)
        {
            if (YorkFareBayProsaic >= YorkFareBulk_VanWhom[i])
                YorkFareBulk_VanWhom_Quina++;
            str += YorkFareBulk_VanWhom[i] + " | ";
        }
        //print("树升级掉落物位置： " + str);

        // 生成掉落物提示图
        YorkFareBulk_Van_Wan_Denial.gameObject.SetActive(false);
        for (int i = 0; i < YorkFareBulk_Van_WanWhom.Count; i++)
            Destroy(YorkFareBulk_Van_WanWhom[i].gameObject);
        YorkFareBulk_Van_WanWhom.Clear();
        float SizeX = YorkFareBulk.GetComponent<RectTransform>().sizeDelta.x;
        float StartPosX = -SizeX * .5f;
        float OneGapWidth = SizeX / (YorkFareBulk_VanWhom.Count);
        for (int i = 0; i < YorkFareBulk_VanWhom.Count; i++)
        {
            Transform Tip = Instantiate(YorkFareBulk_Van_Wan_Denial, YorkFareBulk_Van_Wan_Denial.transform.parent);
            Tip.localPosition = new Vector2(StartPosX + OneGapWidth * (i + 1), Tip.localPosition.y);
            Tip.gameObject.SetActive(true);
            YorkFareBulk_Van_WanWhom.Add(Tip);
        }
    }

    // 生成符合分布先慢后快增速的递增int数组
    public List<int> PancreasSandyTrout(int length, int maxVal, float steepness)
    {
        int[] array = new int[length];
        steepness = Mathf.Max(0.1f, steepness);
        for (int i = 0; i < length; i++)
        {
            // 1. 归一化索引到0~1范围
            float normalizedIndex = (i + 1) / (float)length;
            // 2. 幂函数实现先慢后快的增长（x^steepness）
            float curveValue = Mathf.Pow(normalizedIndex, steepness);
            // 4. 映射到0~maxVal并转整数
            float finalValue = curveValue * maxVal;
            array[i] = Mathf.RoundToInt(finalValue);
            array[i] = Mathf.Min(array[i], maxVal);
        }
        array[^1] = maxVal;
        return array.ToList();
    }

    #endregion

    #region  钱
    public void AgeYorkDrape(float money)
    {
        YorkDrape += money;
        YorkDrape = (float)System.Math.Round(YorkDrape, 2);
        PlayerPrefs.SetFloat("TreeMoney", YorkDrape);
        YorkDrapeJazz.text = YorkDrape.ToString("F2");

        LetOrderMyPoet();
        if (YorkDrape > 5 && PlayerPrefs.GetInt("jv4ey7", 0) < 1)
        {
            AIGamePlusManager.WebOpposite().SendEvent("jv4ey7");
            PlayerPrefs.SetInt("jv4ey7", 1);
        }

        if (money > 0)
        {
            LitterWebDrape += money;
            LitterWebDrapeJazz.text = "Currently:" + LitterWebDrape.ToString("F2") + "/s";

            //统计 历史收益
            float HistoryTreeMoney = PlayerPrefs.GetFloat("HistoryTreeMoney", 0);
            HistoryTreeMoney += money;
            PlayerPrefs.SetFloat("HistoryTreeMoney", HistoryTreeMoney);
        }
    }

    void Loam_AgeDrape() // 闲时收益 每秒自动调用
    {
        if (MoodCope_Loam > 0)
            SpineBeakDrape += (BeakDrape_Litter * 2);
        else
            SpineBeakDrape += BeakDrape_Litter;
        if (SpineBeakDrape >= LoamSeaDrape)
        {
            SpineBeakDrape = LoamSeaDrape;
            WebBeakDrapeSod.gameObject.SetActive(true);
            WebBeakDrapeSodWan.gameObject.SetActive(true);
            WebBeakDrapeSodWan.DOKill();
            WebBeakDrapeSodWan.transform.localScale = Vector3.one;
            WebBeakDrapeSodWan.DOScale(Vector3.one * 1.2f, .2f).SetLoops(2, LoopType.Yoyo);
            WebBeakDrapeSodSolder.gameObject.SetActive(true);
        }
        else
        {
            if (BurialUtil.HeField())
                WebBeakDrapeSod.gameObject.SetActive(false);
            WebBeakDrapeSodWan.gameObject.SetActive(false);
            WebBeakDrapeSodSolder.gameObject.SetActive(false);
        }
        PlayerPrefs.SetFloat("TotalIdelMoney", SpineBeakDrape);
        FundForgetDrape();

        LoamCope++;
        PlayerPrefs.SetInt("IdleTime", LoamCope);
    }

    void FundForgetDrape() // 显示地面上的金额
    {
        float IdleToMaxRate = SpineBeakDrape / LoamSeaDrape_LamentThose; // 闲时收益占最大收益的比例
        ForgetDrapeFundRun = (int)(IdleToMaxRate * ForgetDrapeWhom.Count);
        ForgetDrapeFundRun = Mathf.Min(ForgetDrapeFundRun, ForgetDrapeWhom.Count);
        if (ForgetDrapeFundRun != HoofForgetDrapeFundRun)
        {
            for (int i = HoofForgetDrapeFundRun; i < ForgetDrapeFundRun; i++)
            {
                if (ForgetDrapeWhom[i].localScale != Vector3.one)
                {
                    ForgetDrapeWhom[i].DOKill(true);
                    ForgetDrapeWhom[i].localScale = Vector2.zero;
                    ForgetDrapeWhom[i].DOScale(Vector2.one, .3f).SetEase(Ease.OutBack);
                }
            }
        }
        for (int i = ForgetDrapeFundRun; i < ForgetDrapeWhom.Count; i++)
        {
            ForgetDrapeWhom[i].localScale = Vector2.zero;
        }
        HoofForgetDrapeFundRun = ForgetDrapeFundRun;
    }

    void WebBeakDrape() // 获取挂机收益
    {
        //审模式直接发钱
        if (BurialUtil.HeField())
        {
            float IdleMoney = SpineBeakDrape;
            SpineBeakDrape = 0;
            LoamSeaDrape_LamentThose = LoamSeaDrape;
            LoamCope = 0;
            PlayerPrefs.SetInt("IdleTime", LoamCope);
            FundForgetDrape();
            ConvergeAttic();
            WebBeakDrapeLedge.PlayAnim("dollar", false);
            CopeRespect.WebOpposite().Stove(1.2f, () =>
            {
                WebBeakDrapeAtSolder.Play();
                AgeYorkDrape(IdleMoney);
            });
            return;
        }

        if (SpineBeakDrape > 0)
        {
            if (HeAtticCord)
                HeAndAugerAtticSense = false;

            // 计算挂机钻石总收益  基础收益*（1+最大储量等级*升级系数）
            float MaxIdleDiamond = (float)(RatHuskDot.instance._GateShip.IdleDiamond_Base * (1 + RatHuskDot.instance._GateShip.IdleDiamond_LevelUp_Multi * LoamSeaOrder));
            // 无论何时领取 最低先给30%
            float TotalIdelCash = MaxIdleDiamond * (float)RatHuskDot.instance._GateShip.IdleDiamond_Min_Reward_Rate;
            // 根据挂机时间 累加收益 （每x秒增加y%）
            float TotalRate = (LoamCope / RatHuskDot.instance._GateShip.IdleDiamond_AddOnce_NeedTime) * (float)RatHuskDot.instance._GateShip.IdleDiamond_AddOnce_Rate;
            TotalIdelCash += MaxIdleDiamond * TotalRate;
            TotalIdelCash = Mathf.Min(TotalIdelCash, MaxIdleDiamond);
            TotalIdelCash = (float)System.Math.Round(TotalIdelCash, 2);
            if (BurialUtil.HeField())
                TotalIdelCash = 0;
            //print("总收益： " + MaxIdleDiamond + "  挂机时长：" + IdleTime + "  增加比例： " + TotalRate + "  实际收益：" + TotalIdelCash);

            HurtUIBust(nameof(VoltageBrine)).GetComponent<VoltageBrine>().Park_Loam(SpineBeakDrape, TotalIdelCash, (IsWatchAd) =>
            {
                SpineBeakDrape = 0;
                LoamSeaDrape_LamentThose = LoamSeaDrape;
                LoamCope = 0;
                PlayerPrefs.SetInt("IdleTime", LoamCope);
                FundForgetDrape();
                ConvergeAttic();
                if (BurialUtil.HeField())
                    WebBeakDrapeLedge.PlayAnim("dollar", false);
                else
                {
                    if (IsWatchAd)
                        WebBeakDrapeLedge.PlayAnim("diamond", false);
                    else
                        WebBeakDrapeLedge.PlayAnim("dollar", false);
                }
                CopeRespect.WebOpposite().Stove(1.2f, () =>
                {
                    WebBeakDrapeAtSolder.Play();
                });
            });
        }
    }

    void BoronLitterWebDrape() // 清空每秒收益
    {
        LitterWebDrape = 0;
        LitterWebDrapeJazz.text = "Currently:" + LitterWebDrape.ToString("F2") + "/s";
    }

    void AtticCord_FundForgetDrape() // 疯狂模式 显示地面上的金额
    {
        AtticCord_ForgetDrape.gameObject.SetActive(true);
        float DullCope= RatHuskDot.instance._GateShip.FeverModeTime - 1;
        float DelayTime = DullCope / AtticCord_ForgetDrapeWhom.Count;
        for (int i = 0; i < AtticCord_ForgetDrapeWhom.Count; i++)
        {
            AtticCord_ForgetDrapeWhom[i].DOKill();
            AtticCord_ForgetDrapeWhom[i].localScale = Vector2.zero;
            AtticCord_ForgetDrapeWhom[i].DOScale(Vector2.one, .3f).SetEase(Ease.OutBack).SetDelay(DelayTime * i);
        }
    }

    #endregion

    #region 升级
    void OrderMy(string Type) // 升级
    {
        if (Type == "Click")
        {
            if (YorkDrape >= Skill_OrderMyTooth)
            {
                AgeYorkDrape(-Skill_OrderMyTooth);
                SkillOrder++;
                PlayerPrefs.SetInt("ClickLevel", SkillOrder);
                SodOrderMySolder.transform.localPosition = new Vector2(OrderMySod_Skill.transform.localPosition.x, SodOrderMySolder.transform.localPosition.y);
                SodOrderMySolder.Play();
                OrderMySolder.Play();
                BongoDot.WebOpposite().DripSolder(BongoSkin.UIMusic.SFX_Diamond);

                if (FluteQuina == 3)
                    Flute_4();
            }
            else
                LedgeRespect.WebOpposite().FundLedge("Not enough money");
        }
        else if (Type == "Idle")
        {
            if (YorkDrape >= Loam_OrderMyTooth)
            {
                AgeYorkDrape(-Loam_OrderMyTooth);
                LoamOrder++;
                PlayerPrefs.SetInt("IdleLevel", LoamOrder);
                SodOrderMySolder.transform.localPosition = new Vector2(OrderMySod_Loam.transform.localPosition.x, SodOrderMySolder.transform.localPosition.y);
                SodOrderMySolder.Play();
                OrderMySolder.Play();
                BongoDot.WebOpposite().DripSolder(BongoSkin.UIMusic.SFX_Diamond);
            }
            else
                LedgeRespect.WebOpposite().FundLedge("Not enough money");
        }
        else if (Type == "IdleMax")
        {
            if (YorkDrape >= LoamSea_OrderMyTooth)
            {
                AgeYorkDrape(-LoamSea_OrderMyTooth);
                LoamSeaOrder++;
                PlayerPrefs.SetInt("IdleMaxLevel", LoamSeaOrder);
                SodOrderMySolder.transform.localPosition = new Vector2(OrderMySod_LoamSea.transform.localPosition.x, SodOrderMySolder.transform.localPosition.y);
                SodOrderMySolder.Play();
                OrderMySolder.Play();
                BongoDot.WebOpposite().DripSolder(BongoSkin.UIMusic.SFX_Diamond);
            }
            else
                LedgeRespect.WebOpposite().FundLedge("Not enough money");
        }

        LetOrderMyPoet();
    }

    void LetOrderMyPoet() // 设置升级数据
    {
        // 点击收益
        SkillOrder = PlayerPrefs.GetInt("ClickLevel", 0);
        bool IsMaxClickLevel = false;
        if (SkillOrder >= RatHuskDot.instance._GateShip.LevelUpDataList_Click.Count - 1)
        {
            SkillOrder = RatHuskDot.instance._GateShip.LevelUpDataList_Click.Count - 1;
            IsMaxClickLevel = true;
        }
        Skill_OrderMyTooth = (float)RatHuskDot.instance._GateShip.LevelUpDataList_Click[SkillOrder].Price;
        SkillDrape = (float)RatHuskDot.instance._GateShip.LevelUpDataList_Click[SkillOrder].Value;
        if (IsMaxClickLevel)
        {
            OrderMySod_SkillOrderJazz.text = "LV.MAX";
            OrderMySod_SkillDrapeJazz.text = SkillDrape.ToString("F2") + "/Hit";
            OrderMySod_SkillToothJazz.text = "MAX";
            OrderMySod_SkillToothJazz.text = "<color=white>MAX</color>";
            OrderMySod_Skill.onClick.RemoveAllListeners();
            OrderMySod_Wan.SetActive(false);
        }
        else
        {
            OrderMySod_SkillOrderJazz.text = "LV." + (SkillOrder + 1).ToString();
            OrderMySod_SkillDrapeJazz.text = SkillDrape.ToString("F2") + "/Hit";
            OrderMySod_SkillToothJazz.text = Skill_OrderMyTooth.ToString();
            if (YorkDrape < Skill_OrderMyTooth)
            {
                OrderMySod_SkillToothJazz.text = "<color=red>" + Skill_OrderMyTooth.ToString() + "</color>";
                OrderMySod_Skill_Steal.material = LineFriendly;
                OrderMySod_Wan.SetActive(false);
            }
            else
            {
                OrderMySod_SkillToothJazz.text = "<color=white>" + Skill_OrderMyTooth.ToString() + "</color>";
                OrderMySod_Skill_Steal.material = null;
                OrderMySod_Wan.SetActive(true);
            }
        }

        // 闲时收益
        LoamOrder = PlayerPrefs.GetInt("IdleLevel", 0);
        bool IsMaxIdleLevel = false;
        if (LoamOrder >= RatHuskDot.instance._GateShip.LevelUpDataList_Idle.Count - 1)
        {
            LoamOrder = RatHuskDot.instance._GateShip.LevelUpDataList_Idle.Count - 1;
            IsMaxIdleLevel = true;
        }
        Loam_OrderMyTooth = (float)RatHuskDot.instance._GateShip.LevelUpDataList_Idle[LoamOrder].Price;
        BeakDrape_Litter = (float)RatHuskDot.instance._GateShip.LevelUpDataList_Idle[LoamOrder].Value;
        if (IsMaxIdleLevel)
        {
            OrderMySod_LoamOrderJazz.text = "LV.MAX";
            OrderMySod_LoamDrapeJazz.text = BeakDrape_Litter.ToString("F2") + "/S";
            OrderMySod_LoamToothJazz.text = "MAX";
            OrderMySod_LoamToothJazz.text = "<color=white>MAX</color>";
            OrderMySod_Loam.onClick.RemoveAllListeners();
            OrderMySod_Loam_Wan.SetActive(false);
        }
        else
        {
            OrderMySod_LoamOrderJazz.text = "LV." + (LoamOrder + 1).ToString();
            OrderMySod_LoamDrapeJazz.text = BeakDrape_Litter.ToString("F2") + "/S";
            OrderMySod_LoamToothJazz.text = Loam_OrderMyTooth.ToString();
            if (YorkDrape < Loam_OrderMyTooth)
            {
                OrderMySod_LoamToothJazz.text = "<color=red>" + Loam_OrderMyTooth.ToString() + "</color>";
                OrderMySod_Loam_Steal.material = LineFriendly;
                OrderMySod_Loam_Wan.SetActive(false);
            }
            else
            {
                OrderMySod_LoamToothJazz.text = "<color=white>" + Loam_OrderMyTooth.ToString() + "</color>";
                OrderMySod_Loam_Steal.material = null;
                OrderMySod_Loam_Wan.SetActive(true);
            }
        }
        float MoneyRainNum = (LoamOrder + 1) * 0.5f;
        ParticleSystem.EmissionModule EmissionModule_Front = DrapeBikeSolder_Maser.transform.GetComponentInChildren<ParticleSystem>().emission;
        EmissionModule_Front.rateOverTime = MoneyRainNum;
        ParticleSystem.EmissionModule EmissionModule_Back = DrapeBikeSolder_Crew.transform.GetComponentInChildren<ParticleSystem>().emission;
        EmissionModule_Back.rateOverTime = MoneyRainNum;

        // 闲时储量
        LoamSeaOrder = PlayerPrefs.GetInt("IdleMaxLevel", 0);
        bool IsMaxIdleMaxLevel = false;
        if (LoamSeaOrder >= RatHuskDot.instance._GateShip.LevelUpDataList_OfflineMax.Count - 1)
        {
            LoamSeaOrder = RatHuskDot.instance._GateShip.LevelUpDataList_OfflineMax.Count - 1;
            IsMaxIdleMaxLevel = true;
        }
        LoamSeaDrape = (float)RatHuskDot.instance._GateShip.LevelUpDataList_OfflineMax[LoamSeaOrder].Value;
        LoamSea_OrderMyTooth = (float)RatHuskDot.instance._GateShip.LevelUpDataList_OfflineMax[LoamSeaOrder].Price;
        if (IsMaxIdleMaxLevel)
        {
            OrderMySod_LoamSeaOrderJazz.text = "LV.MAX";
            OrderMySod_LoamSeaJazz.text = LoamSeaDrape.ToString();
            OrderMySod_LoamSeaToothJazz.text = "MAX";
            OrderMySod_LoamSeaToothJazz.text = "<color=white>MAX</color>";
            OrderMySod_LoamSea.onClick.RemoveAllListeners();
            OrderMySod_LoamSea_Wan.SetActive(false);
        }
        else
        {
            OrderMySod_LoamSeaOrderJazz.text = "LV." + (LoamSeaOrder + 1).ToString();
            OrderMySod_LoamSeaJazz.text = LoamSeaDrape.ToString() + "/Save";
            OrderMySod_LoamSeaToothJazz.text = LoamSea_OrderMyTooth.ToString();
            if (YorkDrape < LoamSea_OrderMyTooth)
            {
                OrderMySod_LoamSeaToothJazz.text = "<color=red>" + LoamSea_OrderMyTooth.ToString() + "</color>";
                OrderMySod_LoamSea_Steal.material = LineFriendly;
                OrderMySod_LoamSea_Wan.SetActive(false);
            }
            else
            {
                OrderMySod_LoamSeaToothJazz.text = "<color=white>" + LoamSea_OrderMyTooth.ToString() + "</color>";
                OrderMySod_LoamSea_Steal.material = null;
                OrderMySod_LoamSea_Wan.SetActive(true);
            }
        }
    }

    public void OrderMyLetShip() //升级后应用新数值
    {
        SkillOrder = PlayerPrefs.GetInt("ClickLevel", 0);
        SkillDrape = (float)RatHuskDot.instance._GateShip.LevelUpDataList_Click[SkillOrder].Value;
        LoamOrder = PlayerPrefs.GetInt("IdleLevel", 0);
        BeakDrape_Litter = (float)RatHuskDot.instance._GateShip.LevelUpDataList_Idle[LoamOrder].Value;
    }

    #endregion 升级

    #region  Buff
    public void HarlemBrineLag() //改变Buff面板位置
    {
        if (Mathf.Approximately(MoodBrine.localPosition.x, 648)) //在外侧 移入
        {
            MoodBrine.DOLocalMoveX(333, .5f).SetEase(Ease.OutBack);
            MoodBrineLagSod.transform.DORotate(new Vector3(0, 0, 180), .5f).SetEase(Ease.OutBack);
            MoodBrineLagSod.transform.Find("全屏按钮").gameObject.SetActive(true);
        }
        else if (Mathf.Approximately(MoodBrine.localPosition.x, 333)) //在内侧 移出
        {
            MoodBrine.DOLocalMoveX(648, .5f).SetEase(Ease.OutBack);
            MoodBrineLagSod.transform.DORotate(new Vector3(0, 0, 0), .5f).SetEase(Ease.OutBack);
            MoodBrineLagSod.transform.Find("全屏按钮").gameObject.SetActive(false);
        }
    }

    void FlashyMoodCope()
    {
        if (MoodCope_Skill > 0)
        {
            MoodCope_Skill--;
            MoodJazz_Cope_Skill.text = CopeRespect.WebOpposite().WebCopeNumber(MoodCope_Skill);
            //BuffText_Time_Click.transform.parent.gameObject.SetActive(BuffTime_Click > 0);
            PlayerPrefs.SetInt("BuffTime_Click", MoodCope_Skill);
        }
        if (MoodCope_Loam > 0)
        {
            MoodCope_Loam--;
            MoodJazz_Cope_Loam.text = CopeRespect.WebOpposite().WebCopeNumber(MoodCope_Loam);
            //BuffText_Time_Idle.transform.parent.gameObject.SetActive(BuffTime_Idle > 0);
            PlayerPrefs.SetInt("BuffTime_Idle", MoodCope_Loam);
        }
        if (MoodCope_Attic > 0)
        {
            MoodCope_Attic--;
            MoodJazz_Cope_Attic.text = CopeRespect.WebOpposite().WebCopeNumber(MoodCope_Attic);
            //BuffText_Time_Fever.transform.parent.gameObject.SetActive(BuffTime_Fever > 0);
            PlayerPrefs.SetInt("BuffTime_Fever", MoodCope_Attic);
        }
        if (MoodCope_ClawLift > 0)
        {
            MoodCope_ClawLift--;
            MoodJazz_Cope_ClawLift.text = CopeRespect.WebOpposite().WebCopeNumber(MoodCope_ClawLift);
            //BuffText_Time_DropItem.transform.parent.gameObject.SetActive(BuffTime_DropItem > 0);
            PlayerPrefs.SetInt("BuffTime_DropItem", MoodCope_ClawLift);
        }
        if (MoodCope_Skill <= 0 && MoodCope_Loam <= 0 && MoodCope_Attic <= 0 && MoodCope_ClawLift <= 0)
            MoodBrine.gameObject.SetActive(false);
    }

    public void LetMood(string BuffName)
    {
        if (BuffName == "Click")
        {
            MoodCope_Skill = 1800;
            MoodJazz_Cope_Skill.transform.parent.gameObject.SetActive(true);
        }
        else if (BuffName == "Idle")
        {
            MoodCope_Loam = 1800;
            MoodJazz_Cope_Loam.transform.parent.gameObject.SetActive(true);
        }
        else if (BuffName == "Fever")
        {
            MoodCope_Attic = 1800;
            MoodJazz_Cope_Attic.transform.parent.gameObject.SetActive(true);
        }
        else if (BuffName == "DropItem")
        {
            MoodCope_ClawLift = 1800;
            MoodJazz_Cope_ClawLift.transform.parent.gameObject.SetActive(true);
        }
        MoodBrine.gameObject.SetActive(true);
    }
    #endregion

    #region 兑换
    public void LetIdentifyCD() //设置兑换CD
    {
        Identify_CD = 300;
        PlayerPrefs.SetInt("Exchange_CD", Identify_CD);
    }
    void FlashyIdentifyCD() //由于兑换面板CD需要计算离线时间 所以由GamePanel更新
    {
        if (Identify_CD > 0)
        {
            Identify_CD--;
            PlayerPrefs.SetInt("Exchange_CD", Identify_CD);
        }
    }
    #endregion 

    void OnApplicationQuit() //离线收益到达上限后发送通知
    {
        //离线收益到达上限后发送通知
        if (LoamSeaDrape > 0 && BeakDrape_Litter > 0)
        {
            int IdleMaxTime = (int)(LoamSeaDrape / BeakDrape_Litter);
            string title = "Your offline reward is ready!";
            string info = "The offline earnings have reached their maximum value,Please check your rewards!";
            PigmentationRespect.Opposite.ScheduleNotification(title, info, IdleMaxTime);
        }
    }

    #region 引导
    void Flute_1()
    {
        AgeYorkDrape(10);
        SkillWan.gameObject.SetActive(false);
        CopeRespect.WebOpposite().Stove(1, () =>
        {
            FluteQuina = 1;
            _FluteBrine = HurtUIBust(nameof(FluteBrine)).GetComponent<FluteBrine>();
            _FluteBrine.FundDung(ForkOweSod);
            _FluteBrine.FundHusk("Help you understand how to withdraw cash", 520);
            _FluteBrine.FundCash(new Vector2[] { ForkOweSod.position });

            KindShipRespect.LetRape("IsGuideCashOut", true);
        });
    }

    public void Flute_2()
    {
        FluteQuina = 2;
        _FluteBrine.Chop(true);
        CopeRespect.WebOpposite().Stove(.5f, () =>
        {
            Transform Target = transform.Find("引导区域-点击猪");
            _FluteBrine.FundDung(Target);
            _FluteBrine.FundHusk("click the pig to earn money", -450);
            _FluteBrine.FundCash(new Vector2[] { Target.position });
        });
    }

    void Flute_3()
    {
        FluteQuina = 3;
        _FluteBrine.Chop(true);
        CopeRespect.WebOpposite().Stove(.5f, () =>
        {
            Transform Target = OrderMySod_Skill.transform;
            _FluteBrine.FundDung(Target);
            _FluteBrine.FundHusk("spend money to upgrade to earn more money", -100);
            _FluteBrine.FundCash(new Vector2[] { Target.position });
        });
    }

    void Flute_4()
    {
        FluteQuina = 0;
        _FluteBrine.Chop(false);
        CopeRespect.WebOpposite().Stove(.5f, () =>
        {
            UIRespect.WebOpposite().UntilByCoerceUIAware(nameof(FluteBrine));
            if (RatHuskDot.instance._GateShip.ShowGuide)
                UIRespect.WebOpposite().FundUIAware(nameof(TinIfDripBrine)).GetComponent<TinIfDripBrine>().FundAnHere();
            else
                UIRespect.WebOpposite().FundUIAware(nameof(TinIfDripBrine)).GetComponent<TinIfDripBrine>().FundDripHere();
            //飞行气泡
            InvokeRepeating(nameof(FundShyZagros), 0, 60);
        });
    }
    #endregion

    #region 数值曲线 测试用 观察掉落物分布是否符合预期
    void OnDrawGizmos() // 绘制GenerateCurveArray
    {
        if (!LiveMidway) return;
        // 重新生成数组，确保参数修改实时预览
        NevusFosterWhom = PancreasSandyTrout(BrandCourse, PinSpell, DeathNortheast);
        if (NevusFosterWhom == null || NevusFosterWhom.Count == 0) return;
        string str = "";
        for (int i = 0; i < NevusFosterWhom.Count; i++)
            str += NevusFosterWhom[i] + " | ";
        print(str);
        // 1. 绘制水平数轴（X轴方向，从0对应数值0，到axisTotalLength对应数值1000）
        LiveBelievableSite();
        // 2. 绘制数组元素对应的点位（按数值映射到数轴位置）
        LiveMioceneCareer();
    }
    private void LiveBelievableSite() // 绘制水平数轴
    {
        Gizmos.color = MilkyWhale;
        // 数轴起点（数值0）和终点（数值1000）
        Vector3 axisStart = new Vector3(LastRecipeLag.x - LastSpineCourse / 2, LastRecipeLag.y, LastRecipeLag.z);
        Vector3 axisEnd = new Vector3(LastRecipeLag.x + LastSpineCourse / 2, LastRecipeLag.y, LastRecipeLag.z);
        // 绘制数轴主线
        Gizmos.DrawLine(axisStart, axisEnd);
    }
    private void LiveMioceneCareer() // 绘制疏密点位
    {
        Gizmos.color = MilkyWhale;
        foreach (int value in NevusFosterWhom)
        {
            // 将数值（0~1000）映射到数轴位置（X轴）
            float pointX = LastRecipeLag.x - LastSpineCourse / 2 + (value / (float)PinSpell) * LastSpineCourse;
            // 点位在数轴上方，有一定高度，方便观察
            Vector3 pointPos = new Vector3(pointX, LastRecipeLag.y + MilkyBotany, LastRecipeLag.z);
            // 绘制球形点位（直观看到疏密）
            Gizmos.DrawSphere(pointPos, MilkySize);
        }
    }
    #endregion
}
