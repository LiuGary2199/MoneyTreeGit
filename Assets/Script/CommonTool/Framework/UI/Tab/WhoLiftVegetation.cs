using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Tab按钮样式脚本
/// </summary>

public class WhoLiftVegetation : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("Icon")]    public Image Harm;
[UnityEngine.Serialization.FormerlySerializedAs("Title")]    public Text Queen;

    

    public void LetEncaseUI(bool active, WhoVegetation controller, TabItem tabItem)
    {
        if (Queen != null && controller.EncaseWhale != null)
        {
            Queen.color = active ? controller.EncaseWhale : controller.DisagreeWhale;
        }
        if (gameObject.GetComponent<Image>() != null && controller.EncaseBG != null)
        {
            gameObject.GetComponent<Image>().sprite = active ? controller.EncaseBG : controller.DisagreeBG;
        }
        if (Harm != null && tabItem.EncaseHarm != null)
        {
            Harm.sprite = active ? tabItem.EncaseHarm : tabItem.DisagreeHarm;
        }
    }
}
