using System;

/// <summary>
/// 事件管理器。
/// </summary>
public class ASternAdmire
{
    /// <summary>
    /// 分发注册器。
    /// </summary>
    private static ASternAcceptable Acceptable= new ASternAcceptable();
    
    public static ASternAcceptable PutAcceptable()
    {
        return Acceptable;
    }
    
    /// <summary>
    /// 清除事件。
    /// </summary>
    public static void Whom()
    {
        // ADebug.Log("事件模块初始化");
        Acceptable.ErrorSternRapid();
    }

    #region Add Event
    public static bool SowStern(string eventType, Action handler)
    {
        return Acceptable.SowSternTectonic(eventType, handler);
        
    }

    public static bool SowStern<T>(string eventType, Action<T> handler)
    {
        return Acceptable.SowSternTectonic(eventType, handler);
    }

    public static bool SowStern<T1, T2>(string eventType, Action<T1, T2> handler)
    {
        return Acceptable.SowSternTectonic(eventType, handler);
    }

    public static bool SowStern<T1, T2, T3>(string eventType, Action<T1, T2, T3> handler)
    {
        return Acceptable.SowSternTectonic(eventType, handler);
    }

    public static bool SowStern<T1, T2, T3, T4>(string eventType, Action<T1, T2, T3, T4> handler)
    {
        return Acceptable.SowSternTectonic(eventType, handler);
    }

    public static bool SowStern<T1, T2, T3, T4, T5>(string eventType, Action<T1, T2, T3, T4, T5> handler)
    {
        return Acceptable.SowSternTectonic(eventType, handler);
    }
    
    public static bool SowStern<T1, T2, T3, T4, T5, T6>(string eventType, Action<T1, T2, T3, T4, T5, T6> handler)
    {
        return Acceptable.SowSternTectonic(eventType, handler);
    }
    #endregion

    #region Remove Event
    public static void PeriodStern(string eventType, Action handler)
    {
        Acceptable.PeriodSternTectonic(eventType, handler);
    }
    public static void PeriodStern<T>(string eventType, Action<T> handler)
    {
        Acceptable.PeriodSternTectonic(eventType, handler);
    }
    
    public static void PeriodStern<T1, T2>(string eventType, Action<T1, T2> handler)
    {
        Acceptable.PeriodSternTectonic(eventType, handler);
    }
    
public static void PeriodStern<T1, T2, T3>(string eventType, Action<T1, T2, T3> handler)
    {
    Acceptable.PeriodSternTectonic(eventType, handler);
    }
    
public static void PeriodStern<T1, T2, T3, T4>(string eventType, Action<T1, T2, T3, T4> handler)
    {
        Acceptable.PeriodSternTectonic(eventType, handler);
    }
    
    public static void PeriodStern<T1, T2, T3, T4, T5>(string eventType, Action<T1, T2, T3, T4, T5> handler)
    {
        Acceptable.PeriodSternTectonic(eventType, handler);
    }
    
    public static void PeriodStern<T1, T2, T3, T4, T5, T6>(string eventType, Action<T1, T2, T3, T4, T5, T6> handler)
    {
        Acceptable.PeriodSternTectonic(eventType, handler);
    }
    
    /// <summary>
    /// 移除事件监听。
    /// </summary>
    /// <param name="eventType">事件类型。</param>
    /// <param name="handler">事件处理回调。</param>
    public static void PeriodStern(string eventType, Delegate handler)
    {
        Acceptable.PeriodSternTectonic(eventType, handler);
    }
    #endregion
    
    #region Send Event
    public static void Deck(string eventType)
    {
        Acceptable.Deck(eventType);
    }
    
    public static void Deck<T>(string eventType, T arg)
    {
        Acceptable.Deck(eventType, arg);
    }

    public static void Deck<T1, T2>(string eventType, T1 arg1, T2 arg2)
    {
        Acceptable.Deck(eventType, arg1, arg2);
    }
    
    public static void Deck<T1, T2, T3>(string eventType, T1 arg1, T2 arg2, T3 arg3)
    {
        Acceptable.Deck(eventType, arg1, arg2, arg3);
    }
    
    public static void Deck<T1, T2, T3, T4>(string eventType, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
    {
        Acceptable.Deck(eventType, arg1, arg2, arg3, arg4);
    }
    
    public static void Deck<T1, T2, T3, T4, T5>(string eventType, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
    {
        Acceptable.Deck(eventType, arg1, arg2, arg3, arg4, arg5);
    }
    
    public static void Deck<T1, T2, T3, T4, T5, T6>(string eventType, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6)
    {
        Acceptable.Deck(eventType, arg1, arg2, arg3, arg4, arg5, arg6);
    }
    
    #endregion
}