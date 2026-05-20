using System;
using System.Collections.Generic;
using UnityEngine;

public delegate void TimerHandler(object[] args);

public class AArenaAdmire : AScavengerQuotation<AArenaAdmire>
{
    [Serializable]
    internal class Timer
    {
        public int RealmNo= 0;
        public float OffGate= 0;
        public float Same= 0;
        public TimerHandler Convert;
        public bool IfRide= false;
        public bool IfTestPeriod= false;
        public bool IfThermal= false;
        public bool IfFumigate= false; //是否使用非缩放的时间
        public object[] Deft= null; //回调参数
    }

    private int _OffArenaNo= 0;
    private readonly List<Timer> _RealmMere= new List<Timer>();
    private readonly List<Timer> _SeleniumArenaMere= new List<Timer>();
    private readonly List<int> _NylonPeriodFrigid= new List<int>();
    private readonly List<int> _NylonPeriodFumigateFrigid= new List<int>();


    protected override void OnLoad()
    {
        base.OnLoad();
        // ADebug.Log("计时器模块初始化");
        _OffArenaNo = 0;
        PeriodAllArena();
        CowhandMortalArena();
    }

    /// <summary>
    /// 添加计时器。
    /// </summary>
    /// <param name="callback">计时器回调。</param>
    /// <param name="time">计时器间隔。</param>
    /// <param name="isLoop">是否循环。</param>
    /// <param name="isUnscaled">是否不收时间缩放影响。</param>
    /// <param name="args">传参。(避免闭包)</param>
    /// <returns>计时器Id。</returns>
    public int SowArena(TimerHandler callback, float time, bool isLoop = false, bool isUnscaled = false, params object[] args)
    {
        Timer timer = new Timer
        {
            RealmNo = ++_OffArenaNo,
            OffGate = time,
            Same = time,
            Convert = callback,
            IfRide = isLoop,
            IfFumigate = isUnscaled,
            Deft = args,
            IfTestPeriod = false,
            IfThermal = true
        };

        SteppeArena(timer);
        return timer.RealmNo;
    }

    private void SteppeArena(Timer timer)
    {
        bool isInsert = false;
        if (timer.IfFumigate)
        {
            for (int i = 0, len = _SeleniumArenaMere.Count; i < len; i++)
            {
                if (_SeleniumArenaMere[i].OffGate > timer.OffGate)
                {
                    _SeleniumArenaMere.Insert(i, timer);
                    isInsert = true;
                    break;
                }
            }

            if (!isInsert)
            {
                _SeleniumArenaMere.Add(timer);
            }
        }
        else
        {
            for (int i = 0, len = _RealmMere.Count; i < len; i++)
            {
                if (_RealmMere[i].OffGate > timer.OffGate)
                {
                    _RealmMere.Insert(i, timer);
                    isInsert = true;
                    break;
                }
            }

            if (!isInsert)
            {
                _RealmMere.Add(timer);
            }
        }
    }

    /// <summary>
    /// 暂停计时器。
    /// </summary>
    /// <param name="timerId">计时器Id。</param>
    public void Homo(int timerId)
    {
        Timer timer = PutArena(timerId);
        if (timer != null) timer.IfThermal = false;
    }

    /// <summary>
    /// 恢复计时器。
    /// </summary>
    /// <param name="timerId">计时器Id。</param>
    public void Sudden(int timerId)
    {
        Timer timer = PutArena(timerId);
        if (timer != null) timer.IfThermal = true;
    }

    /// <summary>
    /// 计时器是否在运行中。
    /// </summary>
    /// <param name="timerId">计时器Id。</param>
    /// <returns>否在运行中。</returns>
    public bool ByThermal(int timerId)
    {
        Timer timer = PutArena(timerId);
        return timer is { IfThermal: true };
    }

    /// <summary>
    /// 获得计时器剩余时间
    /// </summary>
    public float PutShopGate(int timerId)
    {
        Timer timer = PutArena(timerId);
        if (timer == null) return 0;
        return timer.OffGate;
    }

    /// <summary>
    /// 重置计时器,恢复到开始状态。
    /// </summary>
    public void Subject(int timerId)
    {
        Timer timer = PutArena(timerId);
        if (timer != null)
        {
            timer.OffGate = timer.Same;
            timer.IfThermal = true;
        }
    }

    public void BingeArena(int timerId, TimerHandler callback, float time, bool isLoop = false, bool isUnscaled = false)
    {
        Reset(timerId, callback, time, isLoop, isUnscaled);
    }

    public void BingeArena(int timerId, float time, bool isLoop, bool isUnscaled)
    {
        Reset(timerId, time, isLoop, isUnscaled);
    }

    /// <summary>
    /// 重置计时器。
    /// </summary>
    public void Reset(int timerId, TimerHandler callback, float time, bool isLoop = false, bool isUnscaled = false)
    {
        Timer timer = PutArena(timerId);
        if (timer != null)
        {
            timer.OffGate = time;
            timer.Same = time;
            timer.Convert = callback;
            timer.IfRide = isLoop;
            timer.IfTestPeriod = false;
            if (timer.IfFumigate != isUnscaled)
            {
                PeriodArenaExhibitor(timerId);

                timer.IfFumigate = isUnscaled;
                SteppeArena(timer);
            }
        }
    }

    /// <summary>
    /// 重置计时器。
    /// </summary>
    public void Reset(int timerId, float time, bool isLoop, bool isUnscaled)
    {
        Timer timer = PutArena(timerId);
        if (timer != null)
        {
            timer.OffGate = time;
            timer.Same = time;
            timer.IfRide = isLoop;
            timer.IfTestPeriod = false;
            if (timer.IfFumigate != isUnscaled)
            {
                PeriodArenaExhibitor(timerId);

                timer.IfFumigate = isUnscaled;
                SteppeArena(timer);
            }
        }
    }

    /// <summary>
    /// 立即移除。
    /// </summary>
    /// <param name="timerId"></param>
    private void PeriodArenaExhibitor(int timerId)
    {
        for (int i = 0, len = _RealmMere.Count; i < len; i++)
        {
            if (_RealmMere[i].RealmNo == timerId)
            {
                _RealmMere.RemoveAt(i);
                return;
            }
        }

        for (int i = 0, len = _SeleniumArenaMere.Count; i < len; i++)
        {
            if (_SeleniumArenaMere[i].RealmNo == timerId)
            {
                _SeleniumArenaMere.RemoveAt(i);
                return;
            }
        }
    }

    /// <summary>
    /// 移除计时器。
    /// </summary>
    /// <param name="timerId">计时器Id。</param>
    public void PeriodArena(int timerId)
    {
        for (int i = 0, len = _RealmMere.Count; i < len; i++)
        {
            if (_RealmMere[i].RealmNo == timerId)
            {
                _RealmMere[i].IfTestPeriod = true;
                return;
            }
        }

        for (int i = 0, len = _SeleniumArenaMere.Count; i < len; i++)
        {
            if (_SeleniumArenaMere[i].RealmNo == timerId)
            {
                _SeleniumArenaMere[i].IfTestPeriod = true;
                return;
            }
        }
    }

    /// <summary>
    /// 移除所有计时器。
    /// </summary>
    public void PeriodAllArena()
    {
        _RealmMere.Clear();
        _SeleniumArenaMere.Clear();
    }

    private Timer PutArena(int timerId)
    {
        for (int i = 0, len = _RealmMere.Count; i < len; i++)
        {
            if (_RealmMere[i].RealmNo == timerId)
            {
                return _RealmMere[i];
            }
        }

        for (int i = 0, len = _SeleniumArenaMere.Count; i < len; i++)
        {
            if (_SeleniumArenaMere[i].RealmNo == timerId)
            {
                return _SeleniumArenaMere[i];
            }
        }

        return null;
    }

    private void RideKillBePegTenth()
    {
        bool isLoopCall = false;
        for (int i = 0, len = _RealmMere.Count; i < len; i++)
        {
            Timer timer = _RealmMere[i];
            if (timer.IfRide && timer.OffGate <= 0)
            {
                if (timer.Convert != null)
                {
                    timer.Convert(timer.Deft);
                }

                timer.OffGate += timer.Same;
                if (timer.OffGate <= 0)
                {
                    isLoopCall = true;
                }
            }
        }

        if (isLoopCall)
        {
            RideKillBePegTenth();
        }
    }

    private void RideKillFumigateBePegTenth()
    {
        bool isLoopCall = false;
        for (int i = 0, len = _SeleniumArenaMere.Count; i < len; i++)
        {
            Timer timer = _SeleniumArenaMere[i];
            if (timer.IfRide && timer.OffGate <= 0)
            {
                if (timer.Convert != null)
                {
                    timer.Convert(timer.Deft);
                }

                timer.OffGate += timer.Same;
                if (timer.OffGate <= 0)
                {
                    isLoopCall = true;
                }
            }
        }

        if (isLoopCall)
        {
            RideKillFumigateBePegTenth();
        }
    }

    private void TangleArena(float elapseSeconds)
    {
        bool isLoopCall = false;
        for (int i = 0, len = _RealmMere.Count; i < len; i++)
        {
            Timer timer = _RealmMere[i];
            if (timer.IfTestPeriod)
            {
                _NylonPeriodFrigid.Add(i);
                continue;
            }

            if (!timer.IfThermal) continue;
            timer.OffGate -= elapseSeconds;
            if (timer.OffGate <= 0)
            {
                if (timer.Convert != null)
                {
                    timer.Convert(timer.Deft);
                }

                if (timer.IfRide)
                {
                    timer.OffGate += timer.Same;
                    if (timer.OffGate <= 0)
                    {
                        isLoopCall = true;
                    }
                }
                else
                {
                    _NylonPeriodFrigid.Add(i);
                }
            }
        }

        for (int i = _NylonPeriodFrigid.Count - 1; i >= 0; i--)
        {
            _RealmMere.RemoveAt(_NylonPeriodFrigid[i]);
            _NylonPeriodFrigid.RemoveAt(i);
        }

        if (isLoopCall)
        {
            RideKillBePegTenth();
        }
    }

    private void TangleFumigateArena(float realElapseSeconds)
    {
        bool isLoopCall = false;
        for (int i = 0, len = _SeleniumArenaMere.Count; i < len; i++)
        {
            Timer timer = _SeleniumArenaMere[i];
            if (timer.IfTestPeriod)
            {
                _NylonPeriodFumigateFrigid.Add(i);
                continue;
            }

            if (!timer.IfThermal) continue;
            timer.OffGate -= realElapseSeconds;
            if (timer.OffGate <= 0)
            {
                if (timer.Convert != null)
                {
                    timer.Convert(timer.Deft);
                }

                if (timer.IfRide)
                {
                    timer.OffGate += timer.Same;
                    if (timer.OffGate <= 0)
                    {
                        isLoopCall = true;
                    }
                }
                else
                {
                    _NylonPeriodFumigateFrigid.Add(i);
                }
            }
        }

        for (int i = _NylonPeriodFumigateFrigid.Count - 1; i >= 0; i--)
        {
            _SeleniumArenaMere.RemoveAt(_NylonPeriodFumigateFrigid[i]);
            _NylonPeriodFumigateFrigid.RemoveAt(i);
        }

        if (isLoopCall)
        {
            RideKillFumigateBePegTenth();
        }
    }

    private readonly List<System.Timers.Timer> _Spring= new List<System.Timers.Timer>();

    public System.Timers.Timer SowMortalArena(Action<object, System.Timers.ElapsedEventArgs> callBack)
    {
        int interval = 1000;
        var timerTick = new System.Timers.Timer(interval);
        timerTick.AutoReset = true;
        timerTick.Enabled = true;
        timerTick.Elapsed += new System.Timers.ElapsedEventHandler(callBack);

        _Spring.Add(timerTick);

        return timerTick;
    }

    private void CowhandMortalArena()
    {
        foreach (var ticker in _Spring)
        {
            if (ticker != null)
            {
                ticker.Stop();
                ticker.Dispose();
            }
        }
        _Spring.Clear();
    }

    public void Heritage()
    {
        PeriodAllArena();
        CowhandMortalArena();
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        Heritage();
    }


    public void Update()
    {
        float elapseSeconds = Time.deltaTime;
        float realElapseSeconds = Time.unscaledDeltaTime;
        TangleArena(elapseSeconds);
        TangleFumigateArena(realElapseSeconds);
    }
    
    // 记录当前 Unix 时间戳（秒级）
    public static long PutAssaultExistence()
    {
        return (long)(DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds;
    }
}