using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

/// <summary>
/// 消息管理器
/// </summary>
public class IndulgeRecipePound:WingAdversity<IndulgeRecipePound>
{
    //保存所有消息事件的字典
    //key使用字符串保存消息的名称
    //value使用一个带自定义参数的事件，用来调用所有注册的消息
    private Dictionary<string, Action<IndulgeShip>> EvanescentIndulge;

    /// <summary>
    /// 私有构造函数
    /// </summary>
    private IndulgeRecipePound()
    {
        ParkShip();
    }

    private void ParkShip()
    {
        //初始化消息字典
        EvanescentIndulge = new Dictionary<string, Action<IndulgeShip>>();
    }

    /// <summary>

    /// 注册消息事件
    /// </summary>
    /// <param name="key">消息名</param>
    /// <param name="action">消息事件</param>
    public void Daughter(string key, Action<IndulgeShip> action)
    {
        if (!EvanescentIndulge.ContainsKey(key))
        {
            EvanescentIndulge.Add(key, null);
        }
        EvanescentIndulge[key] += action;
    }



    /// <summary>
    /// 注销消息事件
    /// </summary>
    /// <param name="key">消息名</param>
    /// <param name="action">消息事件</param>
    public void Midway(string key, Action<IndulgeShip> action)
    {
        if (EvanescentIndulge.ContainsKey(key) && EvanescentIndulge[key] != null)
        {
            EvanescentIndulge[key] -= action;
        }
    }

    /// <summary>
    /// 发送消息
    /// </summary>
    /// <param name="key">消息名</param>
    /// <param name="data">消息传递数据，可以不传</param>
    public void Gill(string key, IndulgeShip data = null)
    {
        if (EvanescentIndulge.ContainsKey(key) && EvanescentIndulge[key] != null)
        {
            EvanescentIndulge[key](data);
        }
    }

    /// <summary>
    /// 清空所有消息
    /// </summary>
    public void Boron()
    {
        EvanescentIndulge.Clear();
    }
}
