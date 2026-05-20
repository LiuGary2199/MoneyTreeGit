using UnityEngine;

/// <summary>
/// A包程序入口
/// </summary>
public static class ABiasMaine
{
    public static void Whom()
    {
        Debug.Log("A包程序入口");
        ABiasConceal.Visually.Whom();
        //打开主界面
        // ABias.UI.RoomUI<AMainPanel_A>();
        ABias.UI.RoomUI<ANorthFlout>();
    }
}