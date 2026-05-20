/*
 *     主题： 事件触发监听      
 *    Description: 
 *           功能： 实现对于任何对象的监听处理。
 * 
 */

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class MusicDraperyJapanese : UnityEngine.EventSystems.EventTrigger
{
    public delegate void VoidDelegate(GameObject go);
    public VoidDelegate BeSkill;
    public VoidDelegate BeWard;
    public VoidDelegate BeJuice;
    public VoidDelegate BePlot;
    public VoidDelegate BeMy;
    public VoidDelegate BeRotate;
    public VoidDelegate BeFlashyRotate;

    /// <summary>
    /// 得到监听器组件
    /// </summary>
    /// <param name="go">监听的游戏对象</param>
    /// <returns></returns>
    public static MusicDraperyJapanese Web(GameObject go)
    {
        MusicDraperyJapanese listener = go.GetComponent<MusicDraperyJapanese>();
        if (listener == null)
        {
            listener = go.AddComponent<MusicDraperyJapanese>();
        }
        return listener;
    }

    public override void OnPointerClick(PointerEventData eventData)
    {
        if (BeSkill != null)
        {
            BeSkill(gameObject);
        }
    }
    public override void OnPointerDown(PointerEventData eventData)
    {
        if (BeWard != null)
        {
            BeWard(gameObject);
        }
    }
    public override void OnPointerEnter(PointerEventData eventData)
    {
        if (BeJuice != null)
        {
            BeJuice(gameObject);
        }
    }
    public override void OnPointerExit(PointerEventData eventData)
    {
        if (BePlot != null)
        {
            BePlot(gameObject);
        }
    }
    public override void OnPointerUp(PointerEventData eventData)
    {
        if (BeMy != null)
        {
            BeMy(gameObject);
        }
    }
    public override void OnSelect(BaseEventData eventData)
    {
        if (BeRotate != null)
        {
            BeRotate(gameObject);
        }
    }
    public override void OnUpdateSelected(BaseEventData eventData)
    {
        if (BeFlashyRotate != null)
        {
            BeFlashyRotate(gameObject);
        }
    }
}
