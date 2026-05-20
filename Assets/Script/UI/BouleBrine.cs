using UnityEngine;
using UnityEngine.UI;

/// <summary> 屏蔽界面 阻止玩家操作 退出游戏 </summary>
public class BouleBrine : TintUIAware
{
[UnityEngine.Serialization.FormerlySerializedAs("InfoText")]    public Text HuskJazz;
[UnityEngine.Serialization.FormerlySerializedAs("QuitBtn")]    public Button SeatSod;

    private void Start()
    {
        SeatSod.onClick.AddListener(Application.Quit);
    }

    public void FundHusk(string info)
    {
        HuskJazz.text = info;
    }
}
