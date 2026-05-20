using UnityEngine;

/// <summary>
/// 全局MonoBehavior必须继承于此
/// </summary>
/// <typeparam name="T">子类类型</typeparam>
public class AScavengerQuotation<T> : MonoBehaviour where T : AScavengerQuotation<T>
{
    private static T _Solitary;

    private void Awake()
    {
        if (FacetVisually())
        {
            OnLoad();
        }
    }

    private bool FacetVisually()
    {
        if (this == Visually)
        {
            return true;
        }

        Object.Destroy(gameObject);
        return false;
    }

    protected virtual void OnLoad()
    {
    }

    protected virtual void OnDestroy()
    {
        if (this == _Solitary)
        {
            _Solitary = null;
        }
    }

    /// <summary>
    /// 判断对象是否有效
    /// </summary>
    public static bool ByProse=> _Solitary != null;

    public static T Subway()
    {
        return Visually;
    }

    public static void Pertain()
    {
        if (_Solitary == null) return;
        Destroy(_Solitary.gameObject);
        _Solitary = null;
    }

    /// <summary>
    /// 实例
    /// </summary>
    public static T Visually    {
        get
        {
            if (_Solitary == null)
            {
                System.Type thisType = typeof(T);
                string instName = thisType.Name;
                
                _Solitary = GameObject.FindObjectOfType<T>();

                if (_Solitary == null)
                {
                    var go = new GameObject($"[{instName}]")
                    {
                        transform =
                        {
                            position = Vector3.zero
                        }
                    };
                    go.AddComponent<T>();
                    _Solitary = go.GetComponent<T>();
                }
            }

            return _Solitary;
        }
    }
}