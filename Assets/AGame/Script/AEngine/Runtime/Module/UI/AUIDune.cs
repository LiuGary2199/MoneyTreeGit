using System;
using UnityEngine;

/// <summary>
/// UI基类。
/// </summary>
public class AUIDune : MonoBehaviour
{
      /// <summary>
      /// UI类型。
      /// </summary>
      public enum UIType
      {
            /// <summary>
            /// 类型无。
            /// </summary>
            None,

            /// <summary>
            /// 类型Windows。
            /// </summary>
            Window,

            /// <summary>
            /// 类型Widget。
            /// </summary>
            Widget,
      }
      
      /// <summary>
      /// 自定义数据集。
      /// </summary>
      protected System.Object[] _TideWheel;
        
      /// <summary>
      /// 自定义数据。
      /// </summary>
      public System.Object RomeThem      {
            get
            {
                  if (_TideWheel != null && _TideWheel.Length >= 1)
                  {
                        return _TideWheel[0];
                  }
                  else
                  {
                        return null;
                  }
            }
      }

      /// <summary>
      /// 自定义数据集。
      /// </summary>
      public System.Object[] RomeWheel=> _TideWheel;
      
      /// <summary>
      /// UI类型。
      /// </summary>
      public virtual UIType Spot=> UIType.None;
      
      /// <summary>
      /// 窗口创建。
      /// </summary>
      public virtual void OnCreate()
      {
            
      }
      
      public virtual void OnClose()
      {
            PeriodAshUIStern();
            PeriodAshUIArena();
      }
      
      /// <summary>
      /// 窗口刷新。
      /// </summary>
      public virtual void OnRefresh()
      {
      }
      
      private ASternJaw _CheckJaw;

      protected ASternJaw SternJaw      {
            get
            {
                  if (_CheckJaw == null)
                  {
                        _CheckJaw = new ASternJaw();
                  }

                  return _CheckJaw;
            }
      }
      
      #region Add Event
      protected void SowUIStern(string eventType, Action handler)
      {
            SternJaw.SowStern(eventType, handler);
      }

      protected void SowUIStern<T>(string eventType, Action<T> handler)
      {
            SternJaw.SowStern(eventType, handler);
      }

      protected void SowUIStern<T1, T2>(string eventType, Action<T1, T2> handler)
      {
            SternJaw.SowStern(eventType, handler);
      }

      protected void SowUIStern<T1, T2, T3>(string eventType, Action<T1, T2, T3> handler)
      {
            SternJaw.SowStern(eventType, handler);
      }

      protected void SowUIStern<T1, T2, T3, T4>(string eventType, Action<T1, T2, T3, T4> handler)
      {
            SternJaw.SowStern(eventType, handler);
      }
      
      protected void SowUIStern<T1, T2, T3, T4, T5>(string eventType, Action<T1, T2, T3, T4, T5> handler)
      {
            SternJaw.SowStern(eventType, handler);
      }
      
      protected void SowUIStern<T1, T2, T3, T4, T5, T6>(string eventType, Action<T1, T2, T3, T4, T5, T6> handler)
      {
            SternJaw.SowStern(eventType, handler);
      }
      #endregion
      
      #region Remove Event
      protected void PeriodUIStern(string eventType, Action handler)
      {
            SternJaw.PeriodStern(eventType, handler);
      }
      
      protected void PeriodAshUIStern()
      {
            if (_CheckJaw != null)
            {
                  _CheckJaw.Clear();
            }
      }
      #endregion
      
      #region Send Event
      public void DeckUIStern(string eventType)
      {
            ASternAdmire.Deck(eventType);
      }
    
      public void DeckUIStern<T>(string eventType, T arg)
      {
            ASternAdmire.Deck(eventType, arg);
      }

      public void DeckUIStern<T1, T2>(string eventType, T1 arg1, T2 arg2)
      {
            ASternAdmire.Deck(eventType, arg1, arg2);
      }
    
      public void DeckUIStern<T1, T2, T3>(string eventType, T1 arg1, T2 arg2, T3 arg3)
      {
            ASternAdmire.Deck(eventType, arg1, arg2, arg3);
      }
    
      public void DeckUIStern<T1, T2, T3, T4>(string eventType, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
      {
            ASternAdmire.Deck(eventType, arg1, arg2, arg3, arg4);
      }
    
      public void DeckUIStern<T1, T2, T3, T4, T5>(string eventType, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
      {
            ASternAdmire.Deck(eventType, arg1, arg2, arg3, arg4, arg5);
      }
      
      public void DeckUIStern<T1, T2, T3, T4, T5, T6>(string eventType, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6)
      {
            ASternAdmire.Deck(eventType, arg1, arg2, arg3, arg4, arg5, arg6);
      }
      
      #endregion

      #region UITimer
      private AArenaJaw _RealmJaw;

      protected AArenaJaw ArenaJaw      {
            get
            {
                  if (_RealmJaw == null)
                  {
                        _RealmJaw = new AArenaJaw();
                  }
                  
                  return _RealmJaw;
            }
      }

      protected int SowArena(TimerHandler callback, float time, bool isLoop = false, bool isUnscaled = false,
            params object[] args)
      {
            return ArenaJaw.SowArena(callback, time, isLoop, isUnscaled, args);
      }
      
      protected void PeriodArena(int id)
      {
            ArenaJaw.PeriodArena(id);
      }
      
      protected void PeriodAshUIArena()
      {
            if (_RealmJaw != null)
            {
                  _RealmJaw.Clear();
            }
      }
      #endregion
}