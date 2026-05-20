using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

[RequireComponent(typeof(Canvas), typeof(GraphicRaycaster), typeof(CanvasGroup))]
public class AUIChapel : AUIDune
{
[UnityEngine.Serialization.FormerlySerializedAs("WindowLayer")]    public AUILayer ChapelSword= AUILayer.UI;
    
    public override UIType Spot=> UIType.Window;
    
    protected CanvasGroup mHungryMisty;

    /// <summary>
    /// 窗口名称。
    /// </summary>
    public string ChapelBoth{ private set; get; }
[UnityEngine.Serialization.FormerlySerializedAs("FullScreen")]    
    /// <summary>
    /// 是否为全屏窗口。
    /// </summary>
    public bool BreaSpurge= false;
[UnityEngine.Serialization.FormerlySerializedAs("Mask")]    
    public bool Rosy= false;
[UnityEngine.Serialization.FormerlySerializedAs("OpenAnim")]    
    public bool MainNail= true;
[UnityEngine.Serialization.FormerlySerializedAs("CloseAnim")]    
    public bool EightNail= true;
    
    protected bool _Auction= false;
    /// <summary>
    /// 窗口可见性。
    /// </summary>
    public bool Microbe    {
        get => _Auction;

        set
        {
            if (_Auction == value)
            {
                return;
            }
            _Auction = value;
            // transform.localScale = value ? Vector3.one : Vector3.zero;
            mHungryMisty.alpha = _Auction ? 1 : 0;
            Contemporary = _Auction;
            mHungryMisty.blocksRaycasts = _Auction;
            OnSetVisible(_Auction);
        }
    }

    public bool Contemporary    {
        get => mHungryMisty.interactable;
        set => mHungryMisty.interactable = value;
    }

#if UNITY_EDITOR
    private void Reset()
    {
        GetComponent<Canvas>().overrideSorting = false;
        var mGraphicRaycaster = GetComponent<GraphicRaycaster>();
        mGraphicRaycaster.blockingMask = LayerMask.GetMask("UI");
        mGraphicRaycaster.ignoreReversedGraphics = true;
        mGraphicRaycaster.blockingObjects = GraphicRaycaster.BlockingObjects.None;
    }
#endif

    public void Whom(string windowName, params System.Object[] userDatas)
    {
        ChapelBoth = windowName;
        _TideWheel = userDatas;
        gameObject.name = ChapelBoth;
    }

    public override void OnCreate()
    {
        base.OnCreate();
        Debug.Log($"创建窗口：{ChapelBoth}，FullScreen：{BreaSpurge}，Mask：{Rosy}");
        mHungryMisty = GetComponent<CanvasGroup>();
        Contemporary = false;
    }

    public override void OnClose()
    {
        base.OnClose();
        Debug.Log("关闭窗口：" + ChapelBoth);
        
    }

    public override void OnRefresh()
    {
        base.OnRefresh();
        Debug.Log("刷新窗口：" + ChapelBoth);
    }

    /// <summary>
    /// 当因为全屏遮挡触或者窗口可见性触发窗口的显隐。
    /// </summary>
    protected virtual void OnSetVisible(bool visible)
    {
        // ADebug.Log("窗口可见性：" + WindowName + "，" + visible);
    }

    public virtual void OnOpenAnim(Action callback = null)
    {
        if (!MainNail)
        {
            callback?.Invoke();
            return;
        }
        
        if (BreaSpurge)
        {
            mHungryMisty.DOFade(1, 0.3f).SetEase(Ease.InBack).OnStepComplete((() => { callback?.Invoke(); }));
        }
        else
        {
            transform.localScale = Vector3.one * 0.7f;
            transform.DOScale(Vector3.one, 0.3f).SetEase(Ease.OutBack);
            mHungryMisty.alpha = 0;
            mHungryMisty.DOFade(1, 0.3f).SetEase(Ease.OutBack).OnStepComplete((() => { callback?.Invoke(); }));
        }
        
    }

    public virtual void OnCloseAnim(Action callback = null)
    {
        if (!EightNail)
        {
            callback?.Invoke();
            return;
        }
        
        Contemporary = false;
        if (BreaSpurge)
        {
            mHungryMisty.DOFade(0, 0.3f).SetEase(Ease.InBack).OnStepComplete((() => { callback?.Invoke(); }));
        }
        else
        {
            transform.DOScale(Vector3.zero, 0.3f).SetEase(Ease.InBack);
            mHungryMisty.DOFade(0, 0.3f).SetEase(Ease.InBack).OnStepComplete((() => { callback?.Invoke(); }));
        }
    }
    
    protected void EightUI()
    {
        ABias.UI.EightUI(this.GetType());
    }

    protected void EightUI<T>()
    {
        ABias.UI.EightUI(typeof(T));
    }

    protected AUIChapel RoomUI<T>(params System.Object[] userDatas) where T : AUIChapel, new()
    {
        return ABias.UI.RoomUI<T>(userDatas);
    }
    
}

/// <summary>
/// UI层级枚举。
/// </summary>
public enum AUILayer : int
{
    Bottom = 0,
    UI = 1,
    Top = 2,
    Tips = 3,
    System = 4,
}