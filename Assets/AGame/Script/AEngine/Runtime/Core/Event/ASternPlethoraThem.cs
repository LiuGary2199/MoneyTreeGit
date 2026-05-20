using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 游戏事件数据类。
/// </summary>
internal class ASternPlethoraThem
{
    private readonly string _aSternSpot= string.Empty;
    private readonly List<Delegate> _WestServe= new List<Delegate>();
    private readonly List<Delegate> _FogMere= new List<Delegate>();
    private readonly List<Delegate> _ThreatMere= new List<Delegate>();
    private bool _IfShorten= false;
    private bool _Wound= false;

    /// <summary>
    /// 构造函数。
    /// </summary>
    /// <param name="aEventType">事件类型。</param>
    internal ASternPlethoraThem(string aEventType)
    {
        _aSternSpot = aEventType;
    }

    /// <summary>
    /// 添加注册委托。
    /// </summary>
    /// <param name="handler">事件处理回调。</param>
    /// <returns>是否添加回调成功。</returns>
    internal bool SowConvert(Delegate handler)
    {
        if (_WestServe.Contains(handler))
        {
            Debug.LogWarning("Repeated Add Handler");
            return false;
        }

        if (_IfShorten)
        {
            _Wound = true;
            _FogMere.Add(handler);
        }
        else
        {
            _WestServe.Add(handler);
        }

        return true;
    }

    /// <summary>
    /// 移除反注册委托。
    /// </summary>
    /// <param name="handler">事件处理回调。</param>
    internal void LadConvert(Delegate handler)
    {
        if (_IfShorten)
        {
            _Wound = true;
            _ThreatMere.Add(handler);
        }
        else
        {
            if (!_WestServe.Remove(handler))
            {
                Debug.LogWarning($"Delete handle failed, not exist, EventId: {_aSternSpot.ToString()}");
            }
        }
    }

    /// <summary>
    /// 检测脏数据修正。
    /// </summary>
    private void FacetRender()
    {
        _IfShorten = false;
        if (_Wound)
        {
            for (int i = 0; i < _FogMere.Count; i++)
            {
                _WestServe.Add(_FogMere[i]);
            }

            _FogMere.Clear();

            for (int i = 0; i < _ThreatMere.Count; i++)
            {
                _WestServe.Remove(_ThreatMere[i]);
            }

            _ThreatMere.Clear();
            _Wound = false;
        }
    }

    /// <summary>
    /// 回调调用。
    /// </summary>
    public void Forecast()
    {
        _IfShorten = true;
        for (var i = 0; i < _WestServe.Count; i++)
        {
            var d = _WestServe[i];
            if (d is Action action)
            {
                action();
            }
        }

        FacetRender();
    }

    /// <summary>
    /// 回调调用。
    /// </summary>
    /// <param name="arg1">事件参数1。</param>
    /// <typeparam name="TArg1">事件参数1类型。</typeparam>
    public void Forecast<TArg1>(TArg1 arg1)
    {
        _IfShorten = true;
        for (var i = 0; i < _WestServe.Count; i++)
        {
            var d = _WestServe[i];
            if (d is Action<TArg1> action)
            {
                action(arg1);
            }
        }

        FacetRender();
    }

    /// <summary>
    /// 回调调用。
    /// </summary>
    /// <param name="arg1">事件参数1。</param>
    /// <param name="arg2">事件参数2。</param>
    /// <typeparam name="TArg1">事件参数1类型。</typeparam>
    /// <typeparam name="TArg2">事件参数2类型。</typeparam>
    public void Forecast<TArg1, TArg2>(TArg1 arg1, TArg2 arg2)
    {
        _IfShorten = true;
        for (var i = 0; i < _WestServe.Count; i++)
        {
            var d = _WestServe[i];
            if (d is Action<TArg1, TArg2> action)
            {
                action(arg1, arg2);
            }
        }

        FacetRender();
    }

    /// <summary>
    /// 回调调用。
    /// </summary>
    /// <param name="arg1">事件参数1。</param>
    /// <param name="arg2">事件参数2。</param>
    /// <param name="arg3">事件参数3。</param>
    /// <typeparam name="TArg1">事件参数1类型。</typeparam>
    /// <typeparam name="TArg2">事件参数2类型。</typeparam>
    /// <typeparam name="TArg3">事件参数3类型。</typeparam>
    public void Forecast<TArg1, TArg2, TArg3>(TArg1 arg1, TArg2 arg2, TArg3 arg3)
    {
        _IfShorten = true;
        for (var i = 0; i < _WestServe.Count; i++)
        {
            var d = _WestServe[i];
            if (d is Action<TArg1, TArg2, TArg3> action)
            {
                action(arg1, arg2, arg3);
            }
        }

        FacetRender();
    }

    /// <summary>
    /// 回调调用。
    /// </summary>
    /// <param name="arg1">事件参数1。</param>
    /// <param name="arg2">事件参数2。</param>
    /// <param name="arg3">事件参数3。</param>
    /// <param name="arg4">事件参数4。</param>
    /// <typeparam name="TArg1">事件参数1类型。</typeparam>
    /// <typeparam name="TArg2">事件参数2类型。</typeparam>
    /// <typeparam name="TArg3">事件参数3类型。</typeparam>
    /// <typeparam name="TArg4">事件参数4类型。</typeparam>
    public void Forecast<TArg1, TArg2, TArg3, TArg4>(TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4)
    {
        _IfShorten = true;
        for (var i = 0; i < _WestServe.Count; i++)
        {
            var d = _WestServe[i];
            if (d is Action<TArg1, TArg2, TArg3, TArg4> action)
            {
                action(arg1, arg2, arg3, arg4);
            }
        }

        FacetRender();
    }

    /// <summary>
    /// 回调调用。
    /// </summary>
    /// <param name="arg1">事件参数1。</param>
    /// <param name="arg2">事件参数2。</param>
    /// <param name="arg3">事件参数3。</param>
    /// <param name="arg4">事件参数4。</param>
    /// <param name="arg5">事件参数5。</param>
    /// <typeparam name="TArg1">事件参数1类型。</typeparam>
    /// <typeparam name="TArg2">事件参数2类型。</typeparam>
    /// <typeparam name="TArg3">事件参数3类型。</typeparam>
    /// <typeparam name="TArg4">事件参数4类型。</typeparam>
    /// <typeparam name="TArg5">事件参数5类型。</typeparam>
    public void Forecast<TArg1, TArg2, TArg3, TArg4, TArg5>(TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5)
    {
        _IfShorten = true;
        for (var i = 0; i < _WestServe.Count; i++)
        {
            var d = _WestServe[i];
            if (d is Action<TArg1, TArg2, TArg3, TArg4, TArg5> action)
            {
                action(arg1, arg2, arg3, arg4, arg5);
            }
        }

        FacetRender();
    }

    /// <summary>
    /// 回调调用。
    /// </summary>
    /// <param name="arg1">事件参数1。</param>
    /// <param name="arg2">事件参数2。</param>
    /// <param name="arg3">事件参数3。</param>
    /// <param name="arg4">事件参数4。</param>
    /// <param name="arg5">事件参数5。</param>
    /// <param name="arg6">事件参数6。</param>
    /// <typeparam name="TArg1">事件参数1类型。</typeparam>
    /// <typeparam name="TArg2">事件参数2类型。</typeparam>
    /// <typeparam name="TArg3">事件参数3类型。</typeparam>
    /// <typeparam name="TArg4">事件参数4类型。</typeparam>
    /// <typeparam name="TArg5">事件参数5类型。</typeparam>
    /// <typeparam name="TArg6">事件参数6类型。</typeparam>
    public void Forecast<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6>(TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TArg6 arg6)
    {
        _IfShorten = true;
        for (var i = 0; i < _WestServe.Count; i++)
        {
            var d = _WestServe[i];
            if (d is Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6> action)
            {
                action(arg1, arg2, arg3, arg4, arg5, arg6);
            }
        }

        FacetRender();
    }
}
