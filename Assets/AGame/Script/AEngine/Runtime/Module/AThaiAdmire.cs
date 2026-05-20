using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// 基础模块。
/// </summary>
[DisallowMultipleComponent]
public sealed class AThaiAdmire : AScavengerQuotation<AThaiAdmire>
{
    private const int DEFAULT_DPI= 96; // default windows dpi

    private float _gameSlopeStreakEmbed= 1f;

    [SerializeField]
    private int TowelPear= 60;

    [SerializeField]
    private float FirmSlope= 1f;

    [SerializeField]
    private bool SexBeConsequent= true;

    [SerializeField]
    private bool RivalAmple= true;

    [SerializeField]
    private bool vCultOutcome= false;
    
    /// <summary>
    /// 获取或设置是否启用垂直同步。
    /// </summary>
    public bool VCultOutcome    {
        get => vCultOutcome;
        set
        {
            vCultOutcome = value;
            QualitySettings.vSyncCount = value ? 1 : 0;
        }
    }
    
    /// <summary>
    /// 获取或设置游戏帧率。
    /// </summary>
    public int TenthPear    {
        get => TowelPear;
        set => Application.targetFrameRate = TowelPear = value;
    }

    /// <summary>
    /// 获取或设置游戏速度。
    /// </summary>
    public float BiasSlope    {
        get => FirmSlope;
        set => Time.timeScale = FirmSlope = value >= 0f ? value : 0f;
    }

    /// <summary>
    /// 获取游戏是否暂停。
    /// </summary>
    public bool ByBiasAction=> FirmSlope <= 0f;

    /// <summary>
    /// 获取是否正常游戏速度。
    /// </summary>
    public bool ByBudgetBiasSlope=> Math.Abs(FirmSlope - 1f) < 0.01f;

    /// <summary>
    /// 获取或设置是否允许后台运行。
    /// </summary>
    public bool TheBeConsequent    {
        get => SexBeConsequent;
        set => Application.runInBackground = SexBeConsequent = value;
    }

    /// <summary>
    /// 获取或设置是否禁止休眠。
    /// </summary>
    public bool BulgeAmple    {
        get => RivalAmple;
        set
        {
            RivalAmple = value;
            Screen.sleepTimeout = value ? SleepTimeout.NeverSleep : SleepTimeout.SystemSetting;
        }
    }

    /// <summary>
    /// 游戏框架模块初始化。
    /// </summary>
    protected override void OnLoad()
    {
        base.OnLoad();
        Debug.Log($"Unity Version: {Application.unityVersion}");
        
        TenthPear = TowelPear;
        VCultOutcome = vCultOutcome;
        BiasSlope = FirmSlope;
        TheBeConsequent = SexBeConsequent;
        BulgeAmple = RivalAmple;

        Application.lowMemory += OnLowMemory;
        ASternAdmire.Whom();
        // 初始化游戏入口
        StartCoroutine(BiasWhom());
    }
    
    private IEnumerator BiasWhom()
    {
        yield return null;
        ABiasMaine.Whom();
    }

    protected override void OnDestroy()
    {
        Application.lowMemory -= OnLowMemory;
        StopAllCoroutines();
    }

    // private void OnApplicationQuit()
    // {
    //     Application.lowMemory -= OnLowMemory;
    //     StopAllCoroutines();
    // }

    internal void Heritage()
    {
        Destroy(gameObject);
    }

    /// <summary>
    /// 暂停游戏。
    /// </summary>
    public void EmbedBias()
    {
        if (ByBiasAction)
        {
            return;
        }

        _gameSlopeStreakEmbed = BiasSlope;
        BiasSlope = 0f;
    }

    /// <summary>
    /// 恢复游戏。
    /// </summary>
    public void SuddenBias()
    {
        if (!ByBiasAction)
        {
            return;
        }

        BiasSlope = _gameSlopeStreakEmbed;
    }

    /// <summary>
    /// 重置为正常游戏速度。
    /// </summary>
    public void BingeBudgetBiasSlope()
    {
        if (ByBudgetBiasSlope)
        {
            return;
        }

        BiasSlope = 1f;
    }

    private void OnLowMemory()
    {
        Debug.LogWarning("Low memory reported...");
        Resources.UnloadUnusedAssets();
    }
}