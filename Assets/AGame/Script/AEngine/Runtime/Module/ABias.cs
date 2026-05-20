using UnityEngine;

public class ABias
{
    #region 框架模块

    /// <summary>
    /// 获取游戏基础模块。
    /// </summary>
    public static AThaiAdmire Dune=> AThaiAdmire.Visually;

    /// <summary>
    /// 获取音频模块。
    /// </summary>
    public static A_BloomConceal Bloom=> A_BloomConceal.Visually;
    
    /// <summary>
    /// 获取UI模块。
    /// </summary>
    public static AUIAdmire UI=> AUIAdmire.Visually;

    /// <summary>
    /// 获取计时器模块。
    /// </summary>
    public static AArenaAdmire Arena=> AArenaAdmire.Visually;
    
    #endregion
    
    public static void Heritage()
    {
        Debug.Log("GameModule Shutdown");
        
    }
}