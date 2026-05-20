using System;
using System.Collections.Generic;

/// <summary>
/// 游戏事件管理器。
/// </summary>
public class ASternJaw
{
    private readonly List<string> _WestSternUrban;
    private readonly List<Delegate> _WestAnalyze;
    private readonly bool _IfWhom= false;

    /// <summary>
    /// 游戏事件管理器构造函数。
    /// </summary>
    public ASternJaw()
    {
        if (_IfWhom)
        {
            return;
        }

        _IfWhom = true;
        _WestSternUrban = new List<string>();
        _WestAnalyze = new List<Delegate>();
    }

    /// <summary>
    /// 清理内存对象回收入池。
    /// </summary>
    public void Clear()
    {
        if (!_IfWhom)
        {
            return;
        }

        for (int i = 0; i < _WestSternUrban.Count; ++i)
        {
            var eventType = _WestSternUrban[i];
            var handle = _WestAnalyze[i];
            ASternAdmire.PeriodStern(eventType, handle);
        }

        _WestSternUrban.Clear();
        _WestAnalyze.Clear();
    }

    private void SowSternDew(string eventType, Delegate handler)
    {
        _WestSternUrban.Add(eventType);
        _WestAnalyze.Add(handler);
    }

    #region Add

    public void SowStern(string eventType, Action handler)
    {
        if (ASternAdmire.SowStern(eventType, handler))
        {
            SowSternDew(eventType, handler);
        }
    }

    public void SowStern<T>(string eventType, Action<T> handler)
    {
        if (ASternAdmire.SowStern(eventType, handler))
        {
            SowSternDew(eventType, handler);
        }
    }

    public void SowStern<T1, T2>(string eventType, Action<T1, T2> handler)
    {
        if (ASternAdmire.SowStern(eventType, handler))
        {
            SowSternDew(eventType, handler);
        }
    }

    public void SowStern<T1, T2, T3>(string eventType, Action<T1, T2, T3> handler)
    {
        if (ASternAdmire.SowStern(eventType, handler))
        {
            SowSternDew(eventType, handler);
        }
    }

    public void SowStern<T1, T2, T3, T4>(string eventType, Action<T1, T2, T3, T4> handler)
    {
        if (ASternAdmire.SowStern(eventType, handler))
        {
            SowSternDew(eventType, handler);
        }
    }

    public void SowStern<T1, T2, T3, T4, T5>(string eventType, Action<T1, T2, T3, T4, T5> handler)
    {
        if (ASternAdmire.SowStern(eventType, handler))
        {
            SowSternDew(eventType, handler);
        }
    }
    
    public void SowStern<T1, T2, T3, T4, T5, T6>(string eventType, Action<T1, T2, T3, T4, T5, T6> handler)
    {
        if (ASternAdmire.SowStern(eventType, handler))
        {
            SowSternDew(eventType, handler);
        }
    }
    
    #endregion
    
    #region Remove
    
    public void PeriodStern(string eventType, Action handler)
    {
        ASternAdmire.PeriodStern(eventType, handler);
        _WestSternUrban.Remove(eventType);
        _WestAnalyze.Remove(handler);
    }
    
    #endregion
}