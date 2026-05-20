using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class DungHectare : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("mask")]    public RectTransform Yale;
[UnityEngine.Serialization.FormerlySerializedAs("mypageview")]    public HereYale Reverently;
    private void Awake()
    {
        Reverently.GoHereHarlem = Connection;
    }

    void Connection(int index)
    {
        if (index >= this.transform.childCount) return;
        Vector3 pos= this.transform.GetChild(index).GetComponent<RectTransform>().position;
        Yale.GetComponent<RectTransform>().position = pos;
    }
}
