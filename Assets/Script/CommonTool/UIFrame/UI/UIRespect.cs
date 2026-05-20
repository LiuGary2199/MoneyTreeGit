/*
*
*   功能：整个UI框架的核心，用户程序通过调用本类，来调用本框架的大多数功能。  
*           功能1：关于入“栈”与出“栈”的UI窗体4个状态的定义逻辑
*                 入栈状态：
*                     Freeze();   （上一个UI窗体）冻结
*                     Display();  （本UI窗体）显示
*                 出栈状态： 
*                     Hiding();    (本UI窗体) 隐藏
*                     Redisplay(); (上一个UI窗体) 重新显示
*          功能2：增加“非栈”缓存集合。 
* 
* 
* ***/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering;
/// <summary>
/// UI窗体管理器脚本（框架核心脚本）
/// 主要负责UI窗体的加载、缓存、以及对于“UI窗体基类”的各种生命周期的操作（显示、隐藏、重新显示、冻结）。
/// </summary>
public class UIRespect : MonoBehaviour
{
    [HideInInspector]
[UnityEngine.Serialization.FormerlySerializedAs("MainCanvas")]    public Canvas FirnReckon;
    private static UIRespect _Opposite= null;
    //ui窗体预设路径（参数1，窗体预设名称，2，表示窗体预设路径）
    private Dictionary<string, string> _SetAwareReady;
    //缓存所有的ui窗体
    private Dictionary<string, TintUIAware> _SetALLUIAware;
    //栈结构标识当前ui窗体的集合
    private Stack<TintUIAware> _AllFlutterUIAware;
    //当前显示的ui窗体
    private Dictionary<string, TintUIAware> _SetFlutterFundUIAware;
    //临时关闭窗口
    private List<UIFormParams> _GridUIAware;
    //ui根节点
    private Transform _FewReckonUniversal= null;
    //全屏幕显示的节点
    private Transform _FewAurora= null;
    //固定显示的节点
    private Transform _FewVenue= null;
    //弹出节点
    private Transform _FewPopMy= null;
    //ui特效节点
    private Transform _Win= null;
    //ui管理脚本的节点
    private Transform _FewUIAlumnus= null;
    [HideInInspector]
[UnityEngine.Serialization.FormerlySerializedAs("_TraUICamera")]    public Transform _FewUIPunish= null;
    public Camera UIPunish{ get; private set; }
    [HideInInspector]
[UnityEngine.Serialization.FormerlySerializedAs("PanelName")]    public string BrineRisk;
    List<string> BrineRiskWhom;
    public List<UIFormParams> GridUIAware    {
        get
        {
            return _GridUIAware;
        }
    }
    //得到实例
    public static UIRespect WebOpposite()
    {
        if (_Opposite == null)
        {
            _Opposite = new GameObject("_UIManager").AddComponent<UIRespect>();

        }
        return _Opposite;
    }
    //初始化核心数据，加载ui窗体路径到集合中
    public void Awake()
    {
        BrineRiskWhom = new List<string>();
        //字段初始化
        _SetALLUIAware = new Dictionary<string, TintUIAware>();
        _SetFlutterFundUIAware = new Dictionary<string, TintUIAware>();
        _GridUIAware = new List<UIFormParams>();
        _SetAwareReady = new Dictionary<string, string>();
        _AllFlutterUIAware = new Stack<TintUIAware>();
        //初始化加载（根ui窗体）canvas预设
        ParkForeReckonCounter();
        //得到UI根节点，全屏节点，固定节点，弹出节点
        //Debug.Log("this.gameobject" + this.gameObject.name);
        _FewReckonUniversal = GameObject.FindGameObjectWithTag(MayCougar.SYS_TAG_CANVAS).transform;
        _FewAurora = ShelfPoison.HartTheDepthLava(_FewReckonUniversal.gameObject, MayCougar.SYS_NORMAL_NODE);
        _FewVenue = ShelfPoison.HartTheDepthLava(_FewReckonUniversal.gameObject, MayCougar.SYS_FIXED_NODE);
        _FewPopMy = ShelfPoison.HartTheDepthLava(_FewReckonUniversal.gameObject, MayCougar.SYS_POPUP_NODE);
        _Win = ShelfPoison.HartTheDepthLava(_FewReckonUniversal.gameObject, MayCougar.SYS_TOP_NODE);
        _FewUIAlumnus = ShelfPoison.HartTheDepthLava(_FewReckonUniversal.gameObject, MayCougar.SYS_SCRIPTMANAGER_NODE);
        _FewUIPunish = ShelfPoison.HartTheDepthLava(_FewReckonUniversal.gameObject, MayCougar.SYS_UICAMERA_NODE);
        UIPunish = _FewUIPunish.GetComponent<Camera>();
        //把本脚本作为“根ui窗体”的子节点
        ShelfPoison.AgeDepthLavaIfMagnetLava(_FewUIAlumnus, this.gameObject.transform);
        //根UI窗体在场景转换的时候，不允许销毁
        DontDestroyOnLoad(_FewReckonUniversal);
        //初始化ui窗体预设路径数据
        ParkUIAwareReadyShip();
        //初始化UI相机参数，主要是解决URP管线下UI相机的问题
        ParkPunish();
    }
    private void AgeBrine(string name)
    {
        if (!BrineRiskWhom.Contains(name))
        {
            BrineRiskWhom.Add(name);
            BrineRisk = name;
        }
    }
    private void BusBrine(string name)
    {
        if (BrineRiskWhom.Contains(name))
        {
            BrineRiskWhom.Remove(name);
        }
        if (BrineRiskWhom.Count == 0)
        {
            BrineRisk = "";
        }
        else
        {
            BrineRisk = BrineRiskWhom[0];
        }
    }
    //初始化加载（根ui窗体）canvas预设
    private void ParkForeReckonCounter()
    {
        FirnReckon = UncrumpleDot.WebOpposite().HillChild(MayCougar.SYS_PATH_CANVAS, false).GetComponent<Canvas>();
    }
    /// <summary>
    /// 显示ui窗体
    /// 功能：1根据ui窗体的名称，加载到所有ui窗体缓存集合中
    /// 2,根据不同的ui窗体的显示模式，分别做不同的加载处理
    /// </summary>
    /// <param name="uiFormName">ui窗体预设的名称</param>
    public GameObject FundUIAware(string uiFormName, object uiFormParams = null)
    {
        //参数的检查
        if (string.IsNullOrEmpty(uiFormName)) return null;
        //根据ui窗体的名称，把加载到所有ui窗体缓存集合中
        //ui窗体的基类
        TintUIAware baseUIForms = HillAwareIfALLUIAwareSince(uiFormName);
        if (baseUIForms == null) return null;

        AgeBrine(uiFormName);

        //判断是否清空“栈”结构体集合
        if (baseUIForms.FlutterUISkin.HeBoronWartimeHarlem)
        {
            BoronBurinTrout();
        }
        //根据不同的ui窗体的显示模式，分别做不同的加载处理
        switch (baseUIForms.FlutterUISkin.UIForm_ShowMode)
        {
            case UIFormShowMode.Normal:
                JuiceUIAwareItaly(uiFormName, uiFormParams);
                break;
            case UIFormShowMode.ReverseChange:
                WiseUIAware(uiFormName, uiFormParams);
                break;
            case UIFormShowMode.HideOther:
                JuiceUIExpandIfItalyChopElder(uiFormName, uiFormParams);
                break;
            case UIFormShowMode.Wait:
                JuiceUIAwareItalyGridUntil(uiFormName, uiFormParams);
                break;
            default:
                break;
        }
        return baseUIForms.gameObject;
    }

    /// <summary>
    /// 关闭或返回上一个ui窗体（关闭当前ui窗体）
    /// </summary>
    /// <param name="strUIFormsName"></param>
    public void UntilByCoerceUIAware(string strUIFormsName)
    {
        BusBrine(strUIFormsName);
        //Debug.Log("关闭窗体的名字是" + strUIFormsName);
        //ui窗体的基类
        TintUIAware baseUIForms = null;
        if (string.IsNullOrEmpty(strUIFormsName)) return;
        _SetALLUIAware.TryGetValue(strUIFormsName, out baseUIForms);
        //所有窗体缓存中没有记录，则直接返回
        if (baseUIForms == null) return;
        //判断不同的窗体显示模式，分别处理
        switch (baseUIForms.FlutterUISkin.UIForm_ShowMode)
        {
            case UIFormShowMode.Normal:
                PlotUIAwareItaly(strUIFormsName);
                break;

            case UIFormShowMode.ReverseChange:
                TinUIAware();
                break;
            case UIFormShowMode.HideOther:
                PlotUIAwareForkItalyKeaFundElder(strUIFormsName);
                break;
            case UIFormShowMode.Wait:
                PlotUIAwareItaly(strUIFormsName);
                break;
            default:
                break;
        }

    }
    /// <summary>
    /// 显示下一个弹窗如果有的话
    /// </summary>
    public void FundDebtTinMy()
    {
        if (_GridUIAware.Count > 0)
        {
            FundUIAware(_GridUIAware[0].NoBustRisk, _GridUIAware[0].NoBustInsert);
            _GridUIAware.RemoveAt(0);
        }
    }

    /// <summary>
    /// 清空当前等待中的UI
    /// </summary>
    public void BoronGridUIAware()
    {
        if (_GridUIAware.Count > 0)
        {
            _GridUIAware = new List<UIFormParams>();
        }
    }
    /// <summary>
    /// 根据UI窗体的名称，加载到“所有UI窗体”缓存集合中
    /// 功能： 检查“所有UI窗体”集合中，是否已经加载过，否则才加载。
    /// </summary>
    /// <param name="uiFormsName">UI窗体（预设）的名称</param>
    /// <returns></returns>
    private TintUIAware HillAwareIfALLUIAwareSince(string uiFormName)
    {
        //加载的返回ui窗体基类
        TintUIAware baseUIResult = null;
        _SetALLUIAware.TryGetValue(uiFormName, out baseUIResult);
        if (baseUIResult == null)
        {
            //加载指定名称ui窗体
            baseUIResult = HillUIBust(uiFormName);

        }
        return baseUIResult;
    }
    /// <summary>
    /// 加载指定名称的“UI窗体”
    /// 功能：
    ///    1：根据“UI窗体名称”，加载预设克隆体。
    ///    2：根据不同预设克隆体中带的脚本中不同的“位置信息”，加载到“根窗体”下不同的节点。
    ///    3：隐藏刚创建的UI克隆体。
    ///    4：把克隆体，加入到“所有UI窗体”（缓存）集合中。
    /// 
    /// </summary>
    /// <param name="uiFormName">UI窗体名称</param>
    private TintUIAware HillUIBust(string uiFormName)
    {
        string strUIFormPaths = null;
        GameObject goCloneUIPrefabs = null;
        TintUIAware baseUIForm = null;
        //根据ui窗体名称，得到对应的加载路径
        _SetAwareReady.TryGetValue(uiFormName, out strUIFormPaths);
        if (!string.IsNullOrEmpty(strUIFormPaths))
        {
            //加载预制体
            goCloneUIPrefabs = UncrumpleDot.WebOpposite().HillChild(strUIFormPaths, false);
        }
        //设置ui克隆体的父节点（根据克隆体中带的脚本中不同的信息位置信息）
        if (_FewReckonUniversal != null && goCloneUIPrefabs != null)
        {
            baseUIForm = goCloneUIPrefabs.GetComponent<TintUIAware>();
            if (baseUIForm == null)
            {
                Debug.Log("baseUiForm==null! ,请先确认窗体预设对象上是否加载了baseUIForm的子类脚本！ 参数 uiFormName=" + uiFormName);
                return null;
            }
            switch (baseUIForm.FlutterUISkin.UIForms_Type)
            {
                case UIFormType.Normal:
                    goCloneUIPrefabs.transform.SetParent(_FewAurora, false);
                    break;
                case UIFormType.Fixed:
                    goCloneUIPrefabs.transform.SetParent(_FewVenue, false);
                    break;
                case UIFormType.PopUp:
                    goCloneUIPrefabs.transform.SetParent(_FewPopMy, false);
                    break;
                case UIFormType.Top:
                    goCloneUIPrefabs.transform.SetParent(_Win, false);
                    break;
                default:
                    break;
            }
            //设置隐藏
            goCloneUIPrefabs.SetActive(false);
            //把克隆体，加入到所有ui窗体缓存集合中
            _SetALLUIAware.Add(uiFormName, baseUIForm);
            return baseUIForm;
        }
        else
        {
            Debug.Log("_TraCanvasTransfrom==null Or goCloneUIPrefabs==null!! ,Plese Check!, 参数uiFormName=" + uiFormName);
        }
        Debug.Log("出现不可以预估的错误，请检查，参数 uiFormName=" + uiFormName);
        return null;
    }
    /// <summary>
    /// 把当前窗体加载到当前窗体集合中
    /// </summary>
    /// <param name="uiFormName">窗体预设的名字</param>
    private void JuiceUIAwareItaly(string uiFormName, object uiFormParams)
    {
        //ui窗体基类
        TintUIAware baseUIForm;
        //从所有窗体集合中得到的窗体
        TintUIAware baseUIFormFromAllCache;
        //如果正在显示的集合中存在该窗体，直接返回
        _SetFlutterFundUIAware.TryGetValue(uiFormName, out baseUIForm);
        if (baseUIForm != null) return;
        //把当前窗体，加载到正在显示集合中
        _SetALLUIAware.TryGetValue(uiFormName, out baseUIFormFromAllCache);
        if (baseUIFormFromAllCache != null)
        {
            _SetFlutterFundUIAware.Add(uiFormName, baseUIFormFromAllCache);
            //显示当前窗体
            baseUIFormFromAllCache.Display(uiFormParams);

        }
    }

    /// <summary>
    /// 卸载ui窗体从当前显示的集合缓存中
    /// </summary>
    /// <param name="strUIFormsName"></param>
    private void PlotUIAwareItaly(string strUIFormsName)
    {
        //ui窗体基类
        TintUIAware baseUIForms;
        //正在显示ui窗体缓存集合没有记录，则直接返回
        _SetFlutterFundUIAware.TryGetValue(strUIFormsName, out baseUIForms);
        if (baseUIForms == null) return;
        //指定ui窗体，运行隐藏，且从正在显示ui窗体缓存集合中移除
        baseUIForms.Hidding();
        _SetFlutterFundUIAware.Remove(strUIFormsName);
    }

    /// <summary>
    /// 加载ui窗体到当前显示窗体集合，且，隐藏其他正在显示的页面
    /// </summary>
    /// <param name="strUIFormsName"></param>
    private void JuiceUIExpandIfItalyChopElder(string strUIFormsName, object uiFormParams)
    {
        //窗体基类
        TintUIAware baseUIForms;
        //所有窗体集合中的窗体基类
        TintUIAware baseUIFormsFromAllCache;
        _SetFlutterFundUIAware.TryGetValue(strUIFormsName, out baseUIForms);
        //正在显示ui窗体缓存集合里有记录，直接返回
        if (baseUIForms != null) return;
        Debug.Log("关闭其他窗体");
        //正在显示ui窗体缓存 与栈缓存集合里所有的窗体进行隐藏处理
        List<TintUIAware> ShowUIFormsList = new List<TintUIAware>(_SetFlutterFundUIAware.Values);
        foreach (TintUIAware baseUIFormsItem in ShowUIFormsList)
        {
            //Debug.Log("_DicCurrentShowUIForms---------" + baseUIFormsItem.transform.name);
            if (baseUIFormsItem.FlutterUISkin.UIForms_Type == UIFormType.PopUp)
            {
                //baseUIFormsItem.Hidding();
                PlotUIAwareForkItalyKeaFundElder(baseUIFormsItem.GetType().Name);
            }
        }
        List<TintUIAware> CurrentUIFormsList = new List<TintUIAware>(_AllFlutterUIAware);
        foreach (TintUIAware baseUIFormsItem in CurrentUIFormsList)
        {
            //Debug.Log("_StaCurrentUIForms---------"+baseUIFormsItem.transform.name);
            //baseUIFormsItem.Hidding();
            PlotUIAwareForkItalyKeaFundElder(baseUIFormsItem.GetType().Name);
        }
        //把当前窗体，加载到正在显示ui窗体缓存集合中 
        _SetALLUIAware.TryGetValue(strUIFormsName, out baseUIFormsFromAllCache);
        if (baseUIFormsFromAllCache != null)
        {
            _SetFlutterFundUIAware.Add(strUIFormsName, baseUIFormsFromAllCache);
            baseUIFormsFromAllCache.Display(uiFormParams);
        }
    }
    /// <summary>
    /// 把当前窗体加载到当前窗体集合中
    /// </summary>
    /// <param name="uiFormName">窗体预设的名字</param>
    private void JuiceUIAwareItalyGridUntil(string uiFormName, object uiFormParams)
    {
        //ui窗体基类
        TintUIAware baseUIForm;
        //从所有窗体集合中得到的窗体
        TintUIAware baseUIFormFromAllCache;
        //如果正在显示的集合中存在该窗体，直接返回
        _SetFlutterFundUIAware.TryGetValue(uiFormName, out baseUIForm);
        if (baseUIForm != null) return;
        bool havePopUp = false;
        foreach (TintUIAware uiforms in _SetFlutterFundUIAware.Values)
        {
            if (uiforms.FlutterUISkin.UIForms_Type == UIFormType.PopUp)
            {
                havePopUp = true;
                break;
            }
        }
        if (!havePopUp)
        {
            //把当前窗体，加载到正在显示集合中
            _SetALLUIAware.TryGetValue(uiFormName, out baseUIFormFromAllCache);
            if (baseUIFormFromAllCache != null)
            {
                _SetFlutterFundUIAware.Add(uiFormName, baseUIFormFromAllCache);
                //显示当前窗体
                baseUIFormFromAllCache.Display(uiFormParams);

            }
        }
        else
        {
            _GridUIAware.Add(new UIFormParams() { NoBustRisk = uiFormName, NoBustInsert = uiFormParams });
        }

    }
    /// <summary>
    /// 卸载ui窗体从当前显示窗体集合缓存中，且显示其他原本需要显示的页面
    /// </summary>
    /// <param name="strUIFormsName"></param>
    private void PlotUIAwareForkItalyKeaFundElder(string strUIFormsName)
    {
        //ui窗体基类
        TintUIAware baseUIForms;
        _SetFlutterFundUIAware.TryGetValue(strUIFormsName, out baseUIForms);
        if (baseUIForms == null) return;
        //指定ui窗体 ，运行隐藏状态，且从正在显示ui窗体缓存集合中删除
        baseUIForms.Hidding();
        _SetFlutterFundUIAware.Remove(strUIFormsName);
        //正在显示ui窗体缓存与栈缓存集合里素有窗体进行再次显示
        //foreach (TintUIAware baseUIFormsItem in _DicCurrentShowUIForms.Values)
        //{
        //    baseUIFormsItem.Redisplay();
        //}
        //foreach (TintUIAware baseUIFormsItem in _StaCurrentUIForms)
        //{
        //    baseUIFormsItem.Redisplay();
        //}
    }
    /// <summary>
    /// ui窗体入栈
    /// 功能：1判断栈里是否已经有窗体，有则冻结
    ///   2先判断ui预设缓存集合是否有指定的ui窗体，有则处理
    ///   3指定ui窗体入栈
    /// </summary>
    /// <param name="strUIFormsName"></param>
    private void WiseUIAware(string strUIFormsName, object uiFormParams)
    {
        //ui预设窗体
        TintUIAware baseUI;
        //判断栈里是否已经有窗体,有则冻结
        if (_AllFlutterUIAware.Count > 0)
        {
            TintUIAware topUIForms = _AllFlutterUIAware.Peek();
            topUIForms.Gender();
            //Debug.Log("topUIForms是" + topUIForms.name);
        }
        //先判断ui预设缓存集合是否有指定ui窗体，有则处理
        _SetALLUIAware.TryGetValue(strUIFormsName, out baseUI);
        if (baseUI != null)
        {
            baseUI.Display(uiFormParams);
        }
        else
        {
            Debug.Log(string.Format("/PushUIForms()/ baseUI==null! 核心错误，请检查 strUIFormsName={0} ", strUIFormsName));
        }
        //指定ui窗体入栈
        _AllFlutterUIAware.Push(baseUI);

    }

    /// <summary>
    /// ui窗体出栈逻辑
    /// </summary>
    private void TinUIAware()
    {

        if (_AllFlutterUIAware.Count >= 2)
        {
            //出栈逻辑
            TintUIAware topUIForms = _AllFlutterUIAware.Pop();
            //出栈的窗体进行隐藏
            topUIForms.Hidding(() =>
            {
                //出栈窗体的下一个窗体逻辑
                TintUIAware nextUIForms = _AllFlutterUIAware.Peek();
                //下一个窗体重新显示处理
                nextUIForms.Redisplay();
            });
        }
        else if (_AllFlutterUIAware.Count == 1)
        {
            TintUIAware topUIForms = _AllFlutterUIAware.Pop();
            //出栈的窗体进行隐藏处理
            topUIForms.Hidding();
        }
    }


    /// <summary>
    /// 初始化ui窗体预设路径数据
    /// </summary>
    private void ParkUIAwareReadyShip()
    {
        ITycoonRespect configMgr = new TycoonRespectAtFish(MayCougar.SYS_PATH_UIFORMS_CONFIG_INFO);
        if (_SetAwareReady != null)
        {
            _SetAwareReady = configMgr.DonLumiere;
        }
    }

    /// <summary>
    /// 初始化UI相机参数
    /// </summary>
    private void ParkPunish()
    {
        //当渲染管线为URP时，将UI相机的渲染方式改为Overlay，并加入主相机堆栈
        // RenderPipelineAsset currentPipeline = GraphicsSettings.renderPipelineAsset;
        // if (currentPipeline != null && currentPipeline.name == "UniversalRenderPipelineAsset")
        // {
        //     UICamera = _TraUICamera.GetComponent<Camera>();
        //     UICamera.GetUniversalAdditionalCameraData().renderType = CameraRenderType.Overlay;
        //     Camera.main.GetUniversalAdditionalCameraData().cameraStack.Add(_TraUICamera.GetComponent<Camera>());
        // }
    }

    /// <summary>
    /// 清空栈结构体集合
    /// </summary>
    /// <returns></returns>
    private bool BoronBurinTrout()
    {
        if (_AllFlutterUIAware != null && _AllFlutterUIAware.Count >= 1)
        {
            _AllFlutterUIAware.Clear();
            return true;
        }
        return false;
    }
    /// <summary>
    /// 获取当前弹框ui的栈
    /// </summary>
    /// <returns></returns>
    public Stack<TintUIAware> WebFlutterBustBurin()
    {
        return _AllFlutterUIAware;
    }


    /// <summary>
    /// 根据panel名称获取panel gameObject
    /// </summary>
    /// <param name="uiFormName"></param>
    /// <returns></returns>
    public GameObject WebBrineAtRisk(string uiFormName)
    {
        //ui窗体基类
        TintUIAware baseUIForm;
        //如果正在显示的集合中存在该窗体，直接返回
        _SetALLUIAware.TryGetValue(uiFormName, out baseUIForm);
        return baseUIForm?.gameObject;
    }

    /// <summary>
    /// 获取所有打开的panel（不包括Normal）
    /// </summary>
    /// <returns></returns>
    public List<GameObject> WebHostilePretty(bool containNormal = false)
    {
        List<GameObject> openingPanels = new List<GameObject>();
        List<TintUIAware> allUIFormsList = new List<TintUIAware>(_SetALLUIAware.Values);
        foreach (TintUIAware panel in allUIFormsList)
        {
            if (panel.gameObject.activeInHierarchy)
            {
                if (containNormal || panel._FlutterUISkin.UIForms_Type != UIFormType.Normal)
                {
                    openingPanels.Add(panel.gameObject);
                }
            }
        }

        return openingPanels;
    }

    public TintUIAware WebWinBrine() //获得最上层的打开的面板
    {
        TintUIAware TopPanel = null;
        List<TintUIAware> allUIFormsList = new List<TintUIAware>(_SetALLUIAware.Values);
        foreach (TintUIAware panel in allUIFormsList)
        {
            if (panel.gameObject.activeInHierarchy)
            {
                //UnityHelper.Print("打开的面板 ：" + panel.name);
                TopPanel = panel;
            }
        }
        //UnityHelper.Print("最上层面板：  " + TopPanel.name,1);
        return TopPanel;
    }

    public bool HeGateBrineWin() //判断游戏面板是否在最上层
    {
        TintUIAware TopPanel = WebWinBrine();
        if (TopPanel.name != nameof(GateBrine) + "(Clone)")
            return false;
        return true;
    }
}

public class UIFormParams
{
    public string NoBustRisk;   // 窗体名称
    public object NoBustInsert; // 窗体参数
}
