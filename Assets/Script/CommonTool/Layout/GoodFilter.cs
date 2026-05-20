using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public enum TargetType
{
    Scene,
    UGUI
}
public enum LayoutType
{
    Sprite_First_Weight,
    Sprite_First_Height,
    Screen_First_Weight,
    Screen_First_Height,
    Bottom,
    Top,
    Left,
    Right
}
public enum RunTime
{
    Awake,
    Start,
    None
}
public class GoodFilter : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("Target_Type")]    public TargetType Fourth_Skin;
[UnityEngine.Serialization.FormerlySerializedAs("Layout_Type")]    public LayoutType Filter_Skin;
[UnityEngine.Serialization.FormerlySerializedAs("Run_Time")]    public RunTime Leo_Cope;
[UnityEngine.Serialization.FormerlySerializedAs("Layout_Number")]    public float Filter_Secret;
    private void Awake()
    {
        if (Leo_Cope == RunTime.Awake)
        {
            ResortStormy();
        }
    }
    private void Start()
    {
        if (Leo_Cope == RunTime.Start)
        {
            ResortStormy();
        }
    }

    public void ResortStormy()
    {
        if (Filter_Skin == LayoutType.Sprite_First_Weight)
        {
            if (Fourth_Skin == TargetType.UGUI)
            {

                float scale = Screen.width / Filter_Secret;
                //GetComponent<RectTransform>().sizeDelta = new Vector2(Screen.width, Screen.width / w * h);
                transform.localScale = new Vector3(scale, scale, scale);
            }
        }
        if (Filter_Skin == LayoutType.Screen_First_Weight)
        {
            if (Fourth_Skin == TargetType.Scene)
            {
                float scale = WebSystemShip.WebOpposite().getPunishRivet() / Filter_Secret;
                transform.localScale = transform.localScale * scale;
            }
        }
        
        if (Filter_Skin == LayoutType.Bottom)
        {
            if (Fourth_Skin == TargetType.Scene)
            {
                float screen_bottom_y = WebSystemShip.WebOpposite().AgePunishBotany() / -2;
                screen_bottom_y += (Filter_Secret + (WebSystemShip.WebOpposite().AgeThriftPass(gameObject).y / 2f));
                transform.position = new Vector3(transform.position.x, screen_bottom_y, transform.position.y);
            }
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
