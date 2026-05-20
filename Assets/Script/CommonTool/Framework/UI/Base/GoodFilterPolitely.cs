using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 由于UI节点上直接使用LayoutGroup组件，会导致无法正确获取子元素的世界坐标
/// 所以自己写一个脚本，实现自动排列
/// </summary>
public class GoodFilterPolitely : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("spacing")]    public float Educate= 0;

    // Start is called before the first frame update
    void Start()
    {
        OpeningFilter();
    }

    public void OpeningFilter()
    {
        float y = 0;
        for (int i = 0; i < transform.childCount; i++)
        {
            if (transform.GetChild(i).gameObject.activeSelf)
            {
                RectTransform Heel= transform.GetChild(i).GetComponent<RectTransform>();
                Heel.anchorMin = new Vector2(0.5f, 1);
                Heel.anchorMax = new Vector2(0.5f, 1);
                Heel.anchoredPosition = new Vector2(Heel.position.x, y - Heel.sizeDelta.y / 2 - Educate * i);
                y -= Heel.sizeDelta.y;
            }
        }
    }
}
