using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary> 时间管理器 </summary>
public class CopeRespect : WingAdversity<CopeRespect>
{
    public bool HeDecay{ get; set; } // 是否暂停

    /// <summary> 延迟调用 </summary>    
    public Coroutine Stove(float delay, Action action)
    {
        return StartCoroutine(StoveIE(delay, action));
    }
    IEnumerator StoveIE(float delay, Action action)
    {
        yield return new WaitForSeconds(delay);
        action?.Invoke();
    }

     /// <summary> 延迟调用 真实时间 </summary>    
    public Coroutine Stove_LureCope(float delay, Action action)
    {
        return StartCoroutine(StoveIE_LureCope(delay, action));
    }
    IEnumerator StoveIE_LureCope(float delay, Action action)
    {
        yield return new WaitForSecondsRealtime(delay);
        action?.Invoke();
    }

    /// <summary> 延迟调用，带暂停功能 </summary>
    public Coroutine Stove_CiteDecay(float delay, Action action)
    {
        return StartCoroutine(StoveIE_CiteDecay(delay, action));
    }
    IEnumerator StoveIE_CiteDecay(float delay, Action action)
    {
        float elapsed = 0;
        while (elapsed < delay)
        {
            if (!HeDecay)
                elapsed += Time.deltaTime;
            yield return null;
        }
        action?.Invoke();
    }

    /// <summary> 循环调用，带暂停功能 </summary>
    public void Dapple_CiteDecay(float initialDelay, float interval, Action action)
    {
        StartCoroutine(DappleReradiate(initialDelay, interval, action));
    }
    private IEnumerator DappleReradiate(float initialDelay, float interval, Action action)
    {
        // 初始延迟
        yield return StoveIE_CiteDecay(initialDelay, () => { });
        // 循环调用
        while (true)
        {
            if (!HeDecay)
                action?.Invoke();
            yield return StoveIE_CiteDecay(interval, () => { });
        }
    }

    public void KinkStove(Coroutine coroutine)
    {
        StopCoroutine(coroutine);
    }


    //获取离线时间（以秒为单位）
    public int WebVoltageCope()
    {
        if (PlayerPrefs.HasKey("LastOnline"))
        {
            long lastOnline = long.Parse(PlayerPrefs.GetString("LastOnline"));
            return (int)(WebUnixCopeState() - lastOnline);
        }
        else
            return 0;
    }
    //获取Unix时间戳（以秒为单位）
    public long WebUnixCopeState()
    {
        return DateTimeOffset.Now.ToUnixTimeSeconds();
    }
    //更新最后在线时间
    private void FlashyHoofGentlyCope()
    {
        PlayerPrefs.SetString("LastOnline", WebUnixCopeState().ToString());
    }

    void OnApplicationQuit()
    {
        FlashyHoofGentlyCope();
    }
    private void OnApplicationPause(bool pause)
    {
        if (pause)
            FlashyHoofGentlyCope();
    }

    public string WebCopeNumber(int TotalTime)
    {
        int Hours = TotalTime / 3600;
        int Minutes = (TotalTime % 3600) / 60;
        int Seconds = TotalTime % 60;
        if (Hours > 0)
            return string.Format("{0:00}:{1:00}:{2:00}", Hours, Minutes, Seconds);
        else
            return string.Format("{0:00}:{1:00}", Minutes, Seconds);
    }
}
