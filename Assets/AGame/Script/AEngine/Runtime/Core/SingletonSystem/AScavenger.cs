using System.Diagnostics;

/// <summary>
/// 全局对象必须继承于此。
/// </summary>
/// <typeparam name="T">子类类型。</typeparam>
public abstract class AScavenger<T> : IAScavenger where T : AScavenger<T>, new()
{
    protected static T _Solitary= default(T);

    public static T Visually    {
        get
        {
            if (null == _Solitary)
            {
                _Solitary = new T();
                _Solitary.OnInit();
            }

            return _Solitary;
        }
    }

    public static bool ByProse=> _Solitary != null;

    protected AScavenger()
    {
#if UNITY_EDITOR
        string st = new StackTrace().ToString();
        // using const string to compare simply
        if (!st.Contains("Singleton`1[T].get_Instance"))
        {
            UnityEngine.Debug.LogError($"请必须通过Instance方法来实例化{typeof(T).FullName}类");
        }
#endif
    }

    protected virtual void OnInit()
    {
    }

    public virtual void Subway()
    {
    }

    public virtual void Pertain()
    {
        OnRelease();
        if (_Solitary != null)
        {
            _Solitary = null;
        }
    }

    protected virtual void OnRelease()
    {
    }
}