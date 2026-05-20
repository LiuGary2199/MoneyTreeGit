/**
 * 
 * 支持上下滑动的scroll view
 * 
 * **/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class MouldyYale : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("itemCell")]    //预支单体
    public ScrollViewItem LimbRake;
[UnityEngine.Serialization.FormerlySerializedAs("scrollRect")]    //scrollview
    public ScrollRect SpiritMill;
[UnityEngine.Serialization.FormerlySerializedAs("content")]
    //content
    public RectTransform Erectus;
[UnityEngine.Serialization.FormerlySerializedAs("spacing")]    //间隔
    public float Educate= 10;
[UnityEngine.Serialization.FormerlySerializedAs("totalWidth")]    //总的宽
    public float AriseRivet;
[UnityEngine.Serialization.FormerlySerializedAs("totalHeight")]    //总的高
    public float AriseBotany;
[UnityEngine.Serialization.FormerlySerializedAs("visibleCount")]    //可见的数量
    public int BolsterAuger;
[UnityEngine.Serialization.FormerlySerializedAs("isClac")]    //初始数据完成是否检测计算
    public bool NoOoze= false;
[UnityEngine.Serialization.FormerlySerializedAs("startIndex")]    //开始的索引
    public int StandQuina;
[UnityEngine.Serialization.FormerlySerializedAs("lastIndex")]    //结尾的索引
    public int SaleQuina;
[UnityEngine.Serialization.FormerlySerializedAs("itemHeight")]    //item的高
    public float LimbBotany= 50;
[UnityEngine.Serialization.FormerlySerializedAs("itemList")]
    //缓存的itemlist
    public List<ScrollViewItem> LimbWhom;
[UnityEngine.Serialization.FormerlySerializedAs("visibleList")]    //可见的itemList
    public List<ScrollViewItem> BolsterWhom;
[UnityEngine.Serialization.FormerlySerializedAs("allList")]    //总共的dataList
    public List<int> allWhom;

    void Start()
    {
        AriseBotany = this.GetComponent<RectTransform>().sizeDelta.y;
        AriseRivet = this.GetComponent<RectTransform>().sizeDelta.x;
        Erectus = SpiritMill.content;
        ParkShip();

    }
    //初始化
    public void ParkShip()
    {
        BolsterAuger = Mathf.CeilToInt(AriseBotany / WalkBotany) + 1;
        for (int i = 0; i < BolsterAuger; i++)
        {
            this.AgeLift();
        }
        StandQuina = 0;
        SaleQuina = 0;
        List<int> numberList = new List<int>();
        //数据长度
        int dataLength = 20;
        for (int i = 0; i < dataLength; i++)
        {
            numberList.Add(i);
        }
        LetShip(numberList);
    }
    //设置数据
    void LetShip(List<int> list)
    {
        allWhom = list;
        StandQuina = 0;
        if (ShipAuger <= BolsterAuger)
        {
            SaleQuina = ShipAuger;
        }
        else
        {
            SaleQuina = BolsterAuger - 1;
        }
        //Debug.Log("ooooooooo"+lastIndex);
        for (int i = StandQuina; i < SaleQuina; i++)
        {
            ScrollViewItem obj = TinLift();
            if (obj == null)
            {
                Debug.Log("获取item为空");
            }
            else
            {
                obj.gameObject.name = i.ToString();

                obj.gameObject.SetActive(true);
                obj.transform.localPosition = new Vector3(0, -i * WalkBotany, 0);
                BolsterWhom.Add(obj);
                FlashyLift(i, obj);
            }

        }
        Erectus.sizeDelta = new Vector2(AriseRivet, ShipAuger * WalkBotany - Educate);
        NoOoze = true;
    }
    //更新item
    public void FlashyLift(int index, ScrollViewItem obj)
    {
        int d = allWhom[index];
        string str = d.ToString();
        obj.name = str;
        //更新数据 todo
    }
    //从itemlist中取出item
    public ScrollViewItem TinLift()
    {
        ScrollViewItem obj = null;
        if (LimbWhom.Count > 0)
        {
            obj = LimbWhom[0];
            obj.gameObject.SetActive(true);
            LimbWhom.RemoveAt(0);
        }
        else
        {
            Debug.Log("从缓存中取出的是空");
        }
        return obj;
    }
    //item进入itemlist
    public void WiseLift(ScrollViewItem obj)
    {
        LimbWhom.Add(obj);
        obj.gameObject.SetActive(false);
    }
    public int ShipAuger    {
        get
        {
            return allWhom.Count;
        }
    }
    //每一行的高
    public float WalkBotany    {
        get
        {
            return LimbBotany + Educate;
        }
    }
    //添加item到缓存列表中
    public void AgeLift()
    {
        GameObject obj = Instantiate(LimbRake.gameObject);
        obj.transform.SetParent(Erectus);
        RectTransform Heel= obj.GetComponent<RectTransform>();
        Heel.anchorMin = new Vector2(0.5f, 1);
        Heel.anchorMax = new Vector2(0.5f, 1);
        Heel.pivot = new Vector2(0.5f, 1);
        obj.SetActive(false);
        obj.transform.localScale = Vector3.one;
        ScrollViewItem o = obj.GetComponent<ScrollViewItem>();
        LimbWhom.Add(o);
    }



    void Update()
    {
        if (NoOoze)
        {
            Mouldy();
        }
    }
    /// <summary>
    /// 计算滑动支持上下滑动
    /// </summary>
    void Mouldy()
    {
        float vy = Erectus.anchoredPosition.y;
        float rollUpTop = (StandQuina + 1) * WalkBotany;
        float rollUnderTop = StandQuina * WalkBotany;

        if (vy > rollUpTop && SaleQuina < ShipAuger)
        {
            //上边界移除
            if (BolsterWhom.Count > 0)
            {
                ScrollViewItem obj = BolsterWhom[0];
                BolsterWhom.RemoveAt(0);
                WiseLift(obj);
            }
            StandQuina++;
        }
        float rollUpBottom = (SaleQuina - 1) * WalkBotany - Educate;
        if (vy < rollUpBottom - AriseBotany && StandQuina > 0)
        {
            //下边界减少
            SaleQuina--;
            if (BolsterWhom.Count > 0)
            {
                ScrollViewItem obj = BolsterWhom[BolsterWhom.Count - 1];
                BolsterWhom.RemoveAt(BolsterWhom.Count - 1);
                WiseLift(obj);
            }

        }
        float rollUnderBottom = SaleQuina * WalkBotany - Educate;
        if (vy > rollUnderBottom - AriseBotany && SaleQuina < ShipAuger)
        {
            //Debug.Log("下边界增加"+vy);
            //下边界增加
            ScrollViewItem go = TinLift();
            BolsterWhom.Add(go);
            go.transform.localPosition = new Vector3(0, -SaleQuina * WalkBotany);
            FlashyLift(SaleQuina, go);
            SaleQuina++;
        }


        if (vy < rollUnderTop && StandQuina > 0)
        {
            //Debug.Log("上边界增加"+vy);
            //上边界增加
            StandQuina--;
            ScrollViewItem go = TinLift();
            BolsterWhom.Insert(0, go);
            FlashyLift(StandQuina, go);
            go.transform.localPosition = new Vector3(0, -StandQuina * WalkBotany);
        }

    }
}
