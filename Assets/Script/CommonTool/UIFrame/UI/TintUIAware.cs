using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
/// <summary>
/// 基础UI窗体脚本（父类，其他窗体都继承此脚本）
/// </summary>
public class TintUIAware : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("_CurrentUIType")]    //当前（基类）窗口的类型
    public UISkin _FlutterUISkin= new UISkin();
    [HideInInspector]
[UnityEngine.Serialization.FormerlySerializedAs("close_button")]    public Button Frame_Wither;
    //属性，当前ui窗体类型
    internal UISkin FlutterUISkin    {
        set
        {
            _FlutterUISkin = value;
        }
        get
        {
            return _FlutterUISkin;
        }
    }
    protected virtual void Awake()
    {
        HartDepthAgeAuthorize(gameObject);
        if (transform.Find("Window/Content/CloseBtn"))
        {
            Frame_Wither = transform.Find("Window/Content/CloseBtn").GetComponent<Button>();
            Frame_Wither.onClick.AddListener(() =>
            {
                UIRespect.WebOpposite().UntilByCoerceUIAware(this.GetType().Name);
            });
        }
        if (_FlutterUISkin.UIForms_Type == UIFormType.PopUp)
        {
            gameObject.AddComponent<CanvasGroup>();
        }
        gameObject.name = GetType().Name;
    }


    public static void HartDepthAgeAuthorize(GameObject goParent)
    {
        Transform parent = goParent.transform;
        int childCount = parent.childCount;
        for (int i = 0; i < childCount; i++)
        {
            Transform chile = parent.GetChild(i);
            if (chile.GetComponent<Button>())
            {
                chile.GetComponent<Button>().onClick.AddListener(() =>
                {

                    BongoDot.WebOpposite().DripSolder(BongoSkin.UIMusic.Sound_UIButton);
                });
            }

            if (chile.childCount > 0)
            {
                HartDepthAgeAuthorize(chile.gameObject);
            }
        }
    }

    //页面显示
    public virtual void Display(object uiFormParams)
    {
        //Debug.Log(this.GetType().Name);
        this.gameObject.SetActive(true);
        // 设置模态窗体调用(必须是弹出窗体)
        if (_FlutterUISkin.UIForms_Type == UIFormType.PopUp && _FlutterUISkin.UIForm_LucencyType != UIFormLucenyType.NoMask)
        {
            UIDungDot.WebOpposite().LetDungLayman(this.gameObject, _FlutterUISkin.UIForm_LucencyType);
        }
        if (_FlutterUISkin.UIForms_Type == UIFormType.PopUp)
        {

            //动画添加
            switch (_FlutterUISkin.UIForm_animationType)
            {
                case UIFormShowAnimationType.scale:
                    AssistantVegetation.TinFund(gameObject, () =>
                    {

                    });
                    break;

            }

        }
        //NewUserManager.GetInstance().TriggerEvent(TriggerType.panel_display);
    }
    //页面隐藏（不在栈集合中）
    public virtual void Hidding(System.Action finish = null)
    {
        if (_FlutterUISkin.UIForms_Type == UIFormType.PopUp && _FlutterUISkin.UIForm_LucencyType != UIFormLucenyType.NoMask)
        {
            UIDungDot.WebOpposite().ChopDungLayman();
        }

        //取消模态窗体调用

        if (_FlutterUISkin.UIForms_Type == UIFormType.PopUp)
        {
            switch (_FlutterUISkin.UIForm_animationType)
            {
                case UIFormShowAnimationType.scale:
                    AssistantVegetation.TinChop(gameObject, () =>
                    {
                        this.gameObject.SetActive(false);
                        if (_FlutterUISkin.UIForms_Type == UIFormType.PopUp && _FlutterUISkin.UIForm_LucencyType != UIFormLucenyType.NoMask)
                        {
                            UIDungDot.WebOpposite().RelateDungLayman();
                        }
                        UIRespect.WebOpposite().FundDebtTinMy();
                        finish?.Invoke();
                    });
                    break;
                case UIFormShowAnimationType.none:
                    this.gameObject.SetActive(false);
                    if (_FlutterUISkin.UIForms_Type == UIFormType.PopUp && _FlutterUISkin.UIForm_LucencyType != UIFormLucenyType.NoMask)
                    {
                        UIDungDot.WebOpposite().RelateDungLayman();
                    }
                    UIRespect.WebOpposite().FundDebtTinMy();
                    finish?.Invoke();
                    break;

            }

        }
        else
        {
            this.gameObject.SetActive(false);
            if (_FlutterUISkin.UIForms_Type == UIFormType.PopUp && _FlutterUISkin.UIForm_LucencyType != UIFormLucenyType.NoMask)
            {
                UIDungDot.WebOpposite().RelateDungLayman();
            }
            finish?.Invoke();
        }
    }

    public virtual void Hidding()
    {
        Hidding(null);
    }

    //页面重新显示
    public virtual void Redisplay()
    {
        this.gameObject.SetActive(true);
        if (_FlutterUISkin.UIForms_Type == UIFormType.PopUp)
        {
            UIDungDot.WebOpposite().LetDungLayman(this.gameObject, _FlutterUISkin.UIForm_LucencyType);
        }
    }
    //页面冻结（还在栈集合中）
    public virtual void Gender()
    {
        this.gameObject.SetActive(true);
    }

    /// <summary>
    /// 注册按钮事件
    /// </summary>
    /// <param name="buttonName">按钮节点名称</param>
    /// <param name="delHandle">委托，需要注册的方法</param>
    protected void ChampionCosmicEightyMusic(string buttonName, MusicDraperyJapanese.VoidDelegate delHandle)
    {
        GameObject goButton = ShelfPoison.HartTheDepthLava(this.gameObject, buttonName).gameObject;
        //给按钮注册事件方法
        if (goButton != null)
        {
            MusicDraperyJapanese.Web(goButton).BeSkill = delHandle;
        }
    }

    /// <summary>
    /// 打开ui窗体
    /// </summary>
    /// <param name="uiFormName"></param>
    protected GameObject HurtUIBust(string uiFormName)
    {
        return UIRespect.WebOpposite().FundUIAware(uiFormName);
    }

    /// <summary>
    /// 关闭当前ui窗体
    /// </summary>
    protected void UntilUIBust(string uiFormName)
    {
        //处理后的uiform名称
        UIRespect.WebOpposite().UntilByCoerceUIAware(uiFormName);
    }

    /// <summary>
    /// 发送消息
    /// </summary>
    /// <param name="msgType">消息的类型</param>
    /// <param name="msgName">消息名称</param>
    /// <param name="msgContent">消息内容</param>
    protected void GillIndulge(string msgType, string msgName, object msgContent)
    {
        KeyValuesUpdate kvs = new KeyValuesUpdate(msgName, msgContent);
        IndulgeRecipe.GillIndulge(msgType, kvs);
    }

    /// <summary>
    /// 接受消息
    /// </summary>
    /// <param name="messageType">消息分类</param>
    /// <param name="handler">消息委托</param>
    public void SceneryIndulge(string messageType, IndulgeRecipe.DelMessageDelivery handler)
    {
        IndulgeRecipe.AgeMsgJapanese(messageType, handler);
    }

    /// <summary>
    /// 显示语言
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public string Fund(string id)
    {
        string strResult = string.Empty;
        strResult = SkeletonDot.WebOpposite().FundJazz(id);
        return strResult;
    }
}
