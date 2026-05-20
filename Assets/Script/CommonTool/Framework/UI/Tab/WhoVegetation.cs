using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 导航插件
/// </summary>

[Serializable]
public class TabItem
{
    public string WhoRisk;
    [SerializeField]
    private GameObject Wring= null;
    public GameObject Brine{ get { return Wring; } }

    [SerializeField]
    private Button RagCosmic= null;
    public Button WhoCosmic{ get { return RagCosmic; } }

    public Sprite EncaseHarm;
    public Sprite DisagreeHarm;
}

public class WhoVegetation : MonoBehaviour
{
    [SerializeField]
[UnityEngine.Serialization.FormerlySerializedAs("items")]    public List<TabItem> Mayor= null;
[UnityEngine.Serialization.FormerlySerializedAs("Content")]
    public GameObject Woodlot;
[UnityEngine.Serialization.FormerlySerializedAs("ActiveAnimationObj")]    public GameObject EncaseAssistantAdd;
[UnityEngine.Serialization.FormerlySerializedAs("ActiveBG")]    public Sprite EncaseBG;
[UnityEngine.Serialization.FormerlySerializedAs("InactiveBG")]    public Sprite DisagreeBG;
[UnityEngine.Serialization.FormerlySerializedAs("ActiveColor")]    public Color EncaseWhale;
[UnityEngine.Serialization.FormerlySerializedAs("InactiveColor")]    public Color DisagreeWhale;
    [Header("初始选中Tab名称")]
[UnityEngine.Serialization.FormerlySerializedAs("ActiveTab")]    public GameObject EncaseWho;

    private string AssureWhoRisk;

    private Dictionary<string, GameObject> RagPretty;

    private Action<string, GameObject> HeroWireless;    // 打开tab回调

    // Start is called before the first frame update
    void Start()
    {
        RagPretty = new Dictionary<string, GameObject>();

        // Tab按钮绑定点击事件
        foreach (TabItem tabItem in Mayor)
        {
            tabItem.WhoCosmic.onClick.AddListener(() =>
            {
                HurtWho(tabItem.WhoRisk);
            });
        }

        if (EncaseWho != null)
        {
            foreach(TabItem tab in Mayor)
            {
                if (tab.WhoCosmic.gameObject == EncaseWho)
                {
                    AssureWhoRisk = tab.WhoRisk;
                    break;
                }
            }
            if (!string.IsNullOrEmpty(AssureWhoRisk))
            {
                HurtWho(AssureWhoRisk);
            }
        }
    }

    /// <summary>
    /// 打开tab页面
    /// </summary>
    /// <param name="_tabName"></param>
    public GameObject HurtWho(string _tabName)
    {
        if (!string.IsNullOrEmpty(AssureWhoRisk) && RagPretty.ContainsKey(AssureWhoRisk))
        {
            if (RagPretty[AssureWhoRisk].GetComponent<TintUIAware>() != null)
            {
                RagPretty[AssureWhoRisk].GetComponent<TintUIAware>().Hidding();
            }
            else
            {
                RagPretty[AssureWhoRisk].SetActive(false);
            }
        }

        GameObject activeTabItem = null;
        foreach (TabItem tabItem in Mayor)
        {
            tabItem.WhoCosmic.GetComponent<WhoLiftVegetation>().LetEncaseUI(tabItem.WhoRisk.Equals(_tabName), this, tabItem);
            if (tabItem.WhoRisk.Equals(_tabName))
            {
                activeTabItem = tabItem.WhoCosmic.gameObject;
                if (!RagPretty.ContainsKey(_tabName) && tabItem.Brine != null)
                {
                    GameObject tabItemPanel = Woodlot.transform.Find(tabItem.Brine.name) == null ? Instantiate(tabItem.Brine, Woodlot.transform) : tabItem.Brine;
                    RagPretty.Add(_tabName, tabItemPanel);
                }
            }
        }
        if (RagPretty.ContainsKey(_tabName))
        {
            if (RagPretty[_tabName].GetComponent<TintUIAware>() != null)
            {
                RagPretty[_tabName].GetComponent<TintUIAware>().Display(null);
            }
            else
            {
                RagPretty[_tabName]?.SetActive(true);
            }
        }

        AssureWhoRisk = _tabName;

        StartCoroutine(EncaseIDAssistant(activeTabItem));

        HeroWireless?.Invoke(_tabName, RagPretty.ContainsKey(_tabName) ? RagPretty[_tabName] : null);

        return RagPretty.ContainsKey(_tabName) ? RagPretty[_tabName] : null;
    }

    // tab背景动画
    private IEnumerator EncaseIDAssistant(GameObject activeTabItem)
    {
        yield return new WaitForEndOfFrame();
        if (activeTabItem != null && EncaseAssistantAdd != null)
        {
            EncaseAssistantAdd.transform.SetParent(activeTabItem.transform);
            EncaseAssistantAdd.transform.SetSiblingIndex(0);
            EncaseAssistantAdd.GetComponent<RectTransform>().DOMoveX(activeTabItem.GetComponent<RectTransform>().position.x, 0.3f).SetEase(Ease.OutBack);
        }
    }

    /// <summary>
    /// 注册打开tab回调事件
    /// </summary>
    /// <param name="_callback"></param>
    public void DaughterWireless(Action<string, GameObject> _callback)
    {
        HeroWireless = _callback;
    }
}
