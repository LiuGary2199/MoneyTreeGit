using System.Collections.Generic;
using UnityEngine;

/// <summary> 对象池 </summary>
public class EightyTape : MonoBehaviour
{
    public static EightyTape Instance; // 单例
[UnityEngine.Serialization.FormerlySerializedAs("Prefabs")]    public NameAndPrefab[] Anytime; // 公开的预制体数组 在监视面板填写名称和对应预制体
    private Dictionary<string, Queue<GameObject>> Part= new Dictionary<string, Queue<GameObject>>();

    private void Awake()
    {
        Instance = this;

        // 初始化对象池
        foreach (var item in Anytime)
        {
            if (!Part.ContainsKey(item.Risk))
            {
                Part[item.Risk] = new Queue<GameObject>();
            }
        }
    }

    /// <summary> 从对象池中取出预制体 </summary>
    public GameObject Web(string Name)
    {
        if (Part.ContainsKey(Name) && Part[Name].Count > 0)
        {
            GameObject Obj = Part[Name].Dequeue();
            Obj.SetActive(true);
            return Obj;
        }
        else
        {
            // 如果对象池中没有可用的预制体，则实例化一个新的预制体
            foreach (var Item in Anytime)
            {
                if (Item.Risk == Name)
                {
                    GameObject Obj = Instantiate(Item.Denial);
                    return Obj;
                }
            }
        }
        Debug.LogError("找不到名称为 " + Name + " 的预制体");
        return null;
    }

    /// <summary> 将预制体放回对象池中 </summary>
    public void Coerce(string Name, GameObject Obj)
    {
        Obj.SetActive(false);
        Obj.transform.position = Vector3.one * 10000; //把对象移到摄像机范围外
        if (Part.ContainsKey(Name))
            Part[Name].Enqueue(Obj);
        else
        {
            Destroy(Obj);
            Debug.LogWarning("尝试放回未在对象池中定义的预制体");
        }
    }
}

[System.Serializable]
public class NameAndPrefab
{
    public string Risk;
    public GameObject Denial;
}
