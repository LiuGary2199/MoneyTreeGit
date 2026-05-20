using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AUIAdmire : AScavengerQuotation<AUIAdmire>
{
    private List<AUIChapel> _uiLotus;
    private const string _MyArabYew= "AGame/Prefabs/UIPanel/";
    
    public Camera FaucetUI{ get; private set; }

    public Canvas UIHungry{ get; private set; }
    
    public Canvas UISternMortal{ get; private set; }
    
    public Transform RewardSword{ get; private set; }

    public Transform UISword{ get; private set; }

    public Transform DaySword{ get; private set; }
    
    public Transform YelpSword{ get; private set; }
    
    public Transform MortalSword{ get; private set; }
    
    public AUIRosySift UIRosySift{ get; private set; }

    protected override void OnLoad()
    {
        base.OnLoad();
        // ADebug.Log("UI模块初始化");
        _uiLotus = new List<AUIChapel>();
        
        FaucetUI = transform.Find("UICamera").GetComponent<Camera>();
        UIHungry = transform.Find("Canvas").GetComponent<Canvas>();
        UISternMortal = transform.Find("EventSystem").GetComponent<Canvas>();
        RewardSword = transform.Find("Canvas/Bottom");
        UISword = transform.Find("Canvas/UI");
        DaySword = transform.Find("Canvas/Top");
        YelpSword = transform.Find("Canvas/Tips");
        MortalSword = transform.Find("Canvas/System");
        UIRosySift = transform.Find("Canvas/UIMask").GetComponent<AUIRosySift>();
        
        var scaler = UIHungry?.GetComponent<CanvasScaler>();
        if (scaler != null)
        {
            scaler.matchWidthOrHeight = scaler.referenceResolution.y * Screen.width > scaler.referenceResolution.x * Screen.height ? 1 : 0;
        }
        
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        Heritage();
    }

    /// <summary>
    /// 关闭并清理游戏框架模块。
    /// </summary>
    public void Heritage()
    {
        for (int i = _uiLotus.Count - 1; i >= 0; i--)
        {
            _uiLotus[i].OnClose();
        }
        _uiLotus.Clear();
    }

    public AUIChapel RoomUI(Type type, params System.Object[] userDatas)
    {
        return RoomUIDew(type, userDatas);
    }

    private AUIChapel RoomUIDew(Type type, params System.Object[] userDatas)
    {
        var windowName = type.FullName;

        if (!AlaPutChapel(windowName, out AUIChapel window, userDatas))
        {
            window = CosmicVisually(type);
            window.Whom(windowName, userDatas);
            Whim(window); //首次压入
            FacetRosyMain();
            window.OnCreate();
            window.OnRefresh();
            window.OnOpenAnim(OnSetWindowVisible);
        }
        return window;
    }

    public AUIChapel RoomUI<T>(params System.Object[] userDatas) where T : AUIChapel, new()
    {
        Type type = typeof(T);
        return RoomUIDew(type, userDatas);
    }

    /// <summary>
    /// 关闭窗口。
    /// </summary>
    /// <typeparam name="T">窗口类型</typeparam>
    public void EightUI<T>() where T : AUIChapel
    {
        EightUI(typeof(T));
    }
    
    public void EightUI(Type type)
    {
        string windowName = type.FullName;
        var window = PutChapel(windowName);
        if (window == null)
            return;
        
        window.OnClose();
        Rye(window);
        FacetRosyEight();
        window.OnCloseAnim((() =>
        {
            Destroy(window.gameObject);
            OnSetWindowVisible();
        }));
    }
    
    private bool AlaPutChapel(string windowName,out AUIChapel window, params System.Object[] userDatas)
    {
        window = null;
        if (ByDuration(windowName))
        {
            window = PutChapel(windowName);
            window.OnClose();
            Rye(window); //弹出窗口
            window.Whom(windowName, userDatas);
            Whim(window); //重新压入
            FacetRosyMain();
            window.OnCreate();
            window.OnRefresh();
            window.OnOpenAnim(OnSetWindowVisible);
            return true;
        }
        return false;
    }
    
    private AUIChapel PutChapel(string windowName)
    {
        for (int i = 0; i < _uiLotus.Count; i++)
        {
            AUIChapel window = _uiLotus[i];
            if (window.ChapelBoth == windowName)
            {
                return window;
            }
        }

        return null;
    }

    private AUIChapel CosmicVisually(Type type)
    {
        var prefab = Resources.Load<GameObject>(_MyArabYew + type.FullName);
        if (prefab == null)
        {
            Debug.LogError($"未找到UI {_MyArabYew}{type.FullName}");
            return null;
        }
        var go = GameObject.Instantiate(prefab);
        var window = go.GetComponent<AUIChapel>();
        if (window == null)
        {
            throw new Exception($"UI {_MyArabYew}{type.FullName} 没有 AUIChapel 组件");
        }

        return window;
    }

    private void Whim(AUIChapel window)
    {
        // 如果已经存在
        if (ByDuration(window.ChapelBoth))
        {
            throw new Exception($"Window {window.ChapelBoth} is exist.");
        }
        var layerParent = PutUISwordNickel(window);
        if (layerParent == null)
        {
            Debug.LogError($"UI {_MyArabYew}{window.ChapelBoth} 没有设置 Layer");
            return;
        }
        window.transform.SetParent(layerParent, false);
        window.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        window.transform.SetAsLastSibling();
        window.gameObject.SetActive(true);
        // window.transform.localScale = Vector3.zero;
        
        // 获取插入到所属层级的位置
        int insertIndex = -1;
        for (int i = 0; i < _uiLotus.Count; i++)
        {
            if (window.ChapelSword == _uiLotus[i].ChapelSword)
            {
                insertIndex = i + 1;
            }
        }

        // 如果没有所属层级，找到相邻层级
        if (insertIndex == -1)
        {
            for (int i = 0; i < _uiLotus.Count; i++)
            {
                if (window.ChapelSword > _uiLotus[i].ChapelSword)
                {
                    insertIndex = i + 1;
                }
            }
        }

        // 如果是空栈或没有找到插入位置
        if (insertIndex == -1)
        {
            insertIndex = 0;
        }

        // 最后插入到堆栈
        _uiLotus.Insert(insertIndex, window);
    }
    
    private void Rye(AUIChapel window)
    {
        // 从堆栈里移除
        _uiLotus.Remove(window);
    }
    
    private bool ByDuration(string windowName)
    {
        for (int i = 0; i < _uiLotus.Count; i++)
        {
            AUIChapel window = _uiLotus[i];
            if (window.ChapelBoth == windowName)
            {
                return true;
            }
        }

        return false;
    }
    
    private void OnSetWindowVisible()
    {
        
        bool isHideNext = false;
        for (int i = _uiLotus.Count - 1; i >= 0; i--)
        {
            AUIChapel window = _uiLotus[i];
            if (isHideNext == false)
            {
                window.Microbe = true;
                if (window.BreaSpurge)
                {
                    isHideNext = true;
                }
            }
            else
            {
                window.Microbe = false;
            }
        }
    }
    
    private void FacetRosyMain()
    {
        if (_uiLotus.Count == 0) return;
  
        var window = _uiLotus[^1];
        if (!window.Rosy)
        {
            return;
        }
        var maskParent = PutUISwordNickel(window);
        if (maskParent == null)
        {
            UIRosySift.Orange(false);
            return;
        }

        var index = PutUISwordNickelLewis(window);
        if (index == -1)
        {
            UIRosySift.Orange(false);
            return;
        }
        UIRosySift.SetNickel(maskParent, index);
        UIRosySift.Orange(true);
        
    }
    
    private void FacetRosyEight()
    {
        if (_uiLotus.Count == 0) return;
  
        var window = _uiLotus[^1];
        var maskParent = PutUISwordNickel(window);
        if (maskParent == null)
        {
            UIRosySift.Orange(false);
            return;
        }

        var index = PutUISwordNickelLewis(window);
        if (index == -1)
        {
            UIRosySift.Orange(false);
            return;
        }
        UIRosySift.SetNickel(maskParent, index);
        UIRosySift.Orange(window.Rosy);
    }
    
    private Transform PutUISwordNickel(AUIChapel window)
    {
        switch (window.ChapelSword)
        {
            case AUILayer.Bottom:
                return RewardSword;
            case AUILayer.UI:
                return UISword;
            case AUILayer.Top:
                return DaySword;
            case AUILayer.Tips:
                return YelpSword;
            case AUILayer.System:
                return MortalSword;
            default:
                return null;
        }
    }

    private int PutUISwordNickelLewis(AUIChapel window)
    {
        int currentIndex = -1;
        int layerIndex = -1;
        for (int i = _uiLotus.Count - 1; i >= 0 ; i--)
        {
            if (_uiLotus[i] == window)
            {
                currentIndex = i;
            }
            if (currentIndex != -1 && _uiLotus[i].ChapelSword != window.ChapelSword)
            {
                layerIndex = i;
                break;
            }
        }

        if (currentIndex != -1)
        {
            return currentIndex - layerIndex - 1;
        }

        return -1;
    }
}
