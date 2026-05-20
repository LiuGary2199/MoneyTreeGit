/**
 * 
 * 左右滑动的页面视图
 * 
 * ***/
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;

public class HereYale : MonoBehaviour,IBeginDragHandler,IEndDragHandler
{
[UnityEngine.Serialization.FormerlySerializedAs("rect")]    //scrollview
    public ScrollRect Heel;
    //求出每页的临界角，页索引从0开始
    List<float> HotWhom= new List<float>();
[UnityEngine.Serialization.FormerlySerializedAs("isDrag")]    //是否拖拽结束
    public bool NoBand= false;
    bool SpotKnot= true;
    //滑动的起始坐标  
    float CorpusBelievable= 0;
    float StandBandBelievable;
    float startTime = 0f;
[UnityEngine.Serialization.FormerlySerializedAs("smooting")]    //滑动速度  
    public float Enforcer= 1f;
[UnityEngine.Serialization.FormerlySerializedAs("sensitivity")]    public float Perceivable= 0.3f;
[UnityEngine.Serialization.FormerlySerializedAs("OnPageChange")]    //页面改变
    public Action<int> GoHereHarlem;
    //当前页面下标
    int GravityHereQuina= -1;
    void Start()
    {
        Heel = this.GetComponent<ScrollRect>();
        float horizontalLength = Heel.content.rect.width - this.GetComponent<RectTransform>().rect.width;
        HotWhom.Add(0);
        for(int i = 1; i < Heel.content.childCount - 1; i++)
        {
            HotWhom.Add(GetComponent<RectTransform>().rect.width * i / horizontalLength);
        }
        HotWhom.Add(1);
    }

    
    void Update()
    {
        if(!NoBand && !SpotKnot)
        {
            startTime += Time.deltaTime;
            float t = startTime * Enforcer;
            Heel.horizontalNormalizedPosition = Mathf.Lerp(Heel.horizontalNormalizedPosition, CorpusBelievable, t);
            if (t >= 1)
            {
                SpotKnot = true;
            }
        }
        
    }
    /// <summary>
    /// 设置页面的index下标
    /// </summary>
    /// <param name="index"></param>
    void LetHereQuina(int index)
    {
        if (GravityHereQuina != index)
        {
            GravityHereQuina = index;
            if (GoHereHarlem != null)
            {
                GoHereHarlem(index);
            }
        }
    }
    /// <summary>
    /// 开始拖拽
    /// </summary>
    /// <param name="eventData"></param>
    public void OnBeginDrag(PointerEventData eventData)
    {
        NoBand = true;
        StandBandBelievable = Heel.horizontalNormalizedPosition;
    }
    /// <summary>
    /// 拖拽结束
    /// </summary>
    /// <param name="eventData"></param>
    public void OnEndDrag(PointerEventData eventData)
    {
        float posX = Heel.horizontalNormalizedPosition;
        posX += ((posX - StandBandBelievable) * Perceivable);
        posX = posX < 1 ? posX : 1;
        posX = posX > 0 ? posX : 0;
        int index = 0;
        float offset = Mathf.Abs(HotWhom[index] - posX);
        for(int i = 0; i < HotWhom.Count; i++)
        {
            float temp = Mathf.Abs(HotWhom[i] - posX);
            if (temp < offset)
            {
                index = i;
                offset = temp;
            }
        }
        LetHereQuina(index);
        CorpusBelievable = HotWhom[index];
        NoBand = false;
        startTime = 0f;
        SpotKnot = false;
    }
}
