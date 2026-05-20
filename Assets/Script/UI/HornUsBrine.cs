using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HornUsBrine : TintUIAware
{
[UnityEngine.Serialization.FormerlySerializedAs("Stars")]    public Button[] Tough;
[UnityEngine.Serialization.FormerlySerializedAs("star1Sprite")]    public Sprite Test1Thrift;
[UnityEngine.Serialization.FormerlySerializedAs("star2Sprite")]    public Sprite Test2Thrift;

    // Start is called before the first frame update
    void Start()
    {
        foreach (Button star in Tough)
        {
            star.onClick.AddListener(() =>
            {
                string indexStr = System.Text.RegularExpressions.Regex.Replace(star.gameObject.name, @"[^0-9]+", "");
                int index = indexStr == "" ? 0 : int.Parse(indexStr);
                AwardStash(index);
            });
        }
    }

    public override void Display(object uiFormParams)
    {
        base.Display(uiFormParams);
        for (int i = 0; i < 5; i++)
        {
            Tough[i].gameObject.GetComponent<Image>().sprite = Test2Thrift;
        }
    }


    private void AwardStash(int index)
    {
        for (int i = 0; i < 5; i++)
        {
            Tough[i].gameObject.GetComponent<Image>().sprite = i <= index ? Test1Thrift : Test2Thrift;
        }
        PalmMusicTedium.WebOpposite().GillMusic("1003", (index + 1).ToString());
        if (index < 3)
        {
            StartCoroutine(FrameBrine());
        } else
        {
            // 跳转到应用商店
            HornOnRespect.instance.HurtAPOreStocky();
            StartCoroutine(FrameBrine());
        }
        
        // 打点
        //PostEventScript.GetInstance().SendEvent("1210", (index + 1).ToString());
    }

    IEnumerator FrameBrine(float waitTime = 0.5f)
    {
        yield return new WaitForSeconds(waitTime);
        UntilUIBust(GetType().Name);
    }
}
