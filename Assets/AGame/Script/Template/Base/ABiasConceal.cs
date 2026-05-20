using System;
using System.Collections.Generic;
using UnityEngine;

public class ABiasConceal : AScavengerQuotation<ABiasConceal>
{
[UnityEngine.Serialization.FormerlySerializedAs("MAX_LEVEL")]    public const int MAX_LEVEL= 10;
[UnityEngine.Serialization.FormerlySerializedAs("PigIcons")]    
    public Sprite[] ArtBefit;

    [HideInInspector]
[UnityEngine.Serialization.FormerlySerializedAs("GameState")]    public AGameState BiasSpeck= AGameState.None;
    
    #region 金币
    public int FirmLoud    {
        get => PlayerPrefs.GetInt(ADerisive.ArchiveKey.FirmLoud, 0);
        set
        {
            if (FirmLoud == value) return;
            PlayerPrefs.SetInt(ADerisive.ArchiveKey.FirmLoud, value);
            ASternAdmire.Deck<int>(ASternSpot.EngageLoud, value);
        }
    }
    #endregion

    #region 等级
    public int FirmNorth    {
        get => PlayerPrefs.GetInt(ADerisive.ArchiveKey.FirmNorth, 1);
        set
        {
            if (FirmNorth == value) return;
            PlayerPrefs.SetInt(ADerisive.ArchiveKey.FirmNorth, value);
            ASternAdmire.Deck<int>(ASternSpot.EngageNorth, value);
        }
    }
    #endregion
    
    #region 分数
    public int NileGrind    {
        get => PlayerPrefs.GetInt(ADerisive.ArchiveKey.NileGrind, 0);
        set
        {
            if (NileGrind == value) return;
            PlayerPrefs.SetInt(ADerisive.ArchiveKey.NileGrind, value);
            ASternAdmire.Deck<int>(ASternSpot.EngageNileGrind, value);
        }
    }
    #endregion
    
    #region 体力
    public int FirmHP    {
        get => PlayerPrefs.GetInt(ADerisive.ArchiveKey.FirmHP, MAX_HP);
        set
        {
            if (FirmHP == value) return;
            
            value = Mathf.Clamp(value, 0, MAX_HP);
            PlayerPrefs.SetInt(ADerisive.ArchiveKey.FirmHP, value);
            PlayerPrefs.SetString(ADerisive.ArchiveKey.RTOHPGate, DateTime.UtcNow.ToString());
            ASternAdmire.Deck<int>(ASternSpot.EngageHP, value);
        }
    }
[UnityEngine.Serialization.FormerlySerializedAs("MAX_HP")]    
    public const int MAX_HP= 5;
[UnityEngine.Serialization.FormerlySerializedAs("RTO_HP")]
    public const int RTO_HP= 15 * 60;
    
    #endregion

    #region 游戏
    public int DuneNorth    {
        get => PlayerPrefs.GetInt(ADerisive.ArchiveKey.DuneNorth, 1);
        set
        {
            if (value > MAX_BASE_LEVEL)
            {
                value = MAX_BASE_LEVEL;
            }
            if (DuneNorth == value) return;
            PlayerPrefs.SetInt(ADerisive.ArchiveKey.DuneNorth, value);
        }
    }
[UnityEngine.Serialization.FormerlySerializedAs("BASE_GOLD")]    public const int BASE_GOLD= 1000000;
[UnityEngine.Serialization.FormerlySerializedAs("MAX_BASE_LEVEL")]    public const int MAX_BASE_LEVEL= 5;
[UnityEngine.Serialization.FormerlySerializedAs("BaseLevelPrices")]    public readonly int[] DuneNorthSprout= new int[] {10 * BASE_GOLD, 20 * BASE_GOLD, 30 * BASE_GOLD, 40 * BASE_GOLD, 50 * BASE_GOLD};
[UnityEngine.Serialization.FormerlySerializedAs("MAX_GENERATE_PIG_LEVEL")]    
    public const int MAX_GENERATE_PIG_LEVEL= 5;
    public int PregnantArtNorth    {
        get => PlayerPrefs.GetInt(ADerisive.ArchiveKey.PregnantArtNorth, 1);
        set
        {
            if (PregnantArtNorth == value) return;
            PlayerPrefs.SetInt(ADerisive.ArchiveKey.PregnantArtNorth, value);
        }
    }
    
    private readonly float[] _AmbienceCell= new float[] {5, 4.5f, 4f, 3.5f, 3f};
[UnityEngine.Serialization.FormerlySerializedAs("GeneratePigPrices")]    
public readonly int[] PregnantArtSprout= new int[] {10 * BASE_GOLD, 20 * BASE_GOLD, 30 * BASE_GOLD, 45 * BASE_GOLD, 60 * BASE_GOLD};
    public float PregnantArtPear(int level)
    {
        if (level > MAX_GENERATE_PIG_LEVEL)
        {
            level = MAX_GENERATE_PIG_LEVEL;
        }
        return _AmbienceCell[level - 1];
    }
[UnityEngine.Serialization.FormerlySerializedAs("MAX_GENERATE_GOLD_LEVEL")]    
    public const int MAX_GENERATE_GOLD_LEVEL= 4;
    public int PregnantLoudNorth    {
        get => PlayerPrefs.GetInt(ADerisive.ArchiveKey.PregnantLoudNorth, 1);
        set
        {
            if (PregnantLoudNorth == value) return;
            PlayerPrefs.SetInt(ADerisive.ArchiveKey.PregnantLoudNorth, value);
        }
    }
    
    private readonly float[] _AmbienceRigor= new float[] {3f, 2.5f, 2f, 1.5f};
[UnityEngine.Serialization.FormerlySerializedAs("GenerateGoldPrices")]   
public readonly int[] PregnantLoudSprout= new int[] {10 * BASE_GOLD, 20 * BASE_GOLD, 30 * BASE_GOLD, 40 * BASE_GOLD};
    public float PregnantLoudPear(int level)
    {
        if (level > MAX_GENERATE_GOLD_LEVEL)
        {
            level = MAX_GENERATE_GOLD_LEVEL;
        }
        return _AmbienceRigor[level - 1];
    }
[UnityEngine.Serialization.FormerlySerializedAs("MAX_OFFLINE_LEVEL")]    
    public const int MAX_OFFLINE_LEVEL= 4;
    public int WelcomeNorth    {
        get => PlayerPrefs.GetInt(ADerisive.ArchiveKey.WelcomeNorth, 1);
        set
        {
            if (value > MAX_OFFLINE_LEVEL)
            {
                value = MAX_OFFLINE_LEVEL;
            }
            if (WelcomeNorth == value) return;
            PlayerPrefs.SetInt(ADerisive.ArchiveKey.WelcomeNorth, value);
        }
    }
[UnityEngine.Serialization.FormerlySerializedAs("OfflinePrices")]    
    public readonly int[] WelcomeSprout= new int[] {30 * BASE_GOLD, 40 * BASE_GOLD, 50 * BASE_GOLD, 60 * BASE_GOLD};
    private readonly float[] _CompeteNerve= new float[] {0.25f, 0.5f, 0.75f, 1f};
    public float WelcomePear(int level)
    {
        if (level > MAX_OFFLINE_LEVEL)
        {
            level = MAX_OFFLINE_LEVEL;
        }
        return _CompeteNerve[level - 1];
    }

    public void Mixture(int itemType, bool free = false)
    {
        switch (itemType)
        {
            case 0:
                if (PregnantArtNorth >= MAX_GENERATE_PIG_LEVEL) return;
                if (!free)
                {
                    FirmLoud -= Guess(itemType, PregnantArtNorth);
                }
                PregnantArtNorth++;
                ASternAdmire.Deck(ASternSpot.MixtureArtPear);
                break;
            case 1:
                if (DuneNorth >= MAX_BASE_LEVEL) return;
                if (!free)
                {
                    FirmLoud -= Guess(itemType, DuneNorth);
                }
                DuneNorth++;
                ASternAdmire.Deck(ASternSpot.MixtureNorth);
                break;
            case 2:
                if (PregnantLoudNorth >= MAX_GENERATE_GOLD_LEVEL) return;
                if (!free)
                {
                    FirmLoud -= Guess(itemType, PregnantLoudNorth);
                }
                PregnantLoudNorth++;
                ASternAdmire.Deck(ASternSpot.MixtureLoudPear);
                break;
            case 3:
                if (WelcomeNorth >= MAX_OFFLINE_LEVEL) return;
                if (!free)
                {
                    FirmLoud -= Guess(itemType, WelcomeNorth);
                }
                WelcomeNorth++;
                break;
        }
        ASternAdmire.Deck(ASternSpot.MixtureNorth);
    }

    public int Guess(int itemType, int level)
    {
        //200*2^(n-1) 
        switch (itemType)
        {
            case 0:
                // return PregnantArtNorth >= MAX_GENERATE_PIG_LEVEL ? 0 : PregnantArtSprout[level-1];
                return PregnantArtNorth >= MAX_GENERATE_PIG_LEVEL ? 0 : (int)(2000 * Math.Pow(2, level - 1));
            case 1:
                return DuneNorth >= MAX_BASE_LEVEL ? 0 : (int)(2000 * Math.Pow(2, level - 1));
            case 2:
                return PregnantLoudNorth >= MAX_GENERATE_GOLD_LEVEL ? 0 : (int)(10000 * Math.Pow(2, level - 1));
            case 3:
                return WelcomeNorth >= MAX_OFFLINE_LEVEL ? 0 : (int)(20000 * Math.Pow(2, level - 1));
        }
        return 0;
    }

    public string GetGoldString(int gold)
    {
        if (gold < 1000)
        {
            return $"{gold}";
        }
        if (gold < 1000000)
        {
            return $"{gold/1000f:0.00}K";
        }
        return $"{gold/1000000f:0.00}M";
    }
    
    #endregion

    public void Whom()
    {
        CordVoyagerCall();
        FlaxAcademy();
        BingeWristExistence();
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        CordAcademy();
    }
    
    #region 存档
    public void FlaxAcademy()
    {
    }
    
    public void CordAcademy()
    {
        BingeWelcomeExistence();
    }
    #endregion
    
    #region 签到

    private void CordVoyagerCall()
    {
        if (!PlayerPrefs.HasKey(ADerisive.ArchiveKey.VoyagerCall))
        {
            PlayerPrefs.SetString(ADerisive.ArchiveKey.VoyagerCall, DateTime.Now.ToString("yyyy-MM-dd"));
        }
    }

    #endregion

    public void BingeWristExistence()
    {
        var currTimestamp = AArenaAdmire.PutAssaultExistence();
        PlayerPrefs.SetString(ADerisive.ArchiveKey.WristExistence, currTimestamp.ToString());
    }
    
    public long PutWristExistence()
    {
        var loginTimestamp = PlayerPrefs.GetString(ADerisive.ArchiveKey.WristExistence, "");
        if (string.IsNullOrEmpty(loginTimestamp))
        {
            return AArenaAdmire.PutAssaultExistence();
        }
        return long.Parse(loginTimestamp);
    }
    
    public void BingeWelcomeExistence()
    {
        var currTimestamp = AArenaAdmire.PutAssaultExistence();
        PlayerPrefs.SetString(ADerisive.ArchiveKey.WelcomeExistence, currTimestamp.ToString());
    }
    
    public long PutWelcomeExistence()
    {
        var offlineTimestamp = PlayerPrefs.GetString(ADerisive.ArchiveKey.WelcomeExistence, "");
        if (string.IsNullOrEmpty(offlineTimestamp))
        {
            return AArenaAdmire.PutAssaultExistence();
        }
        return long.Parse(offlineTimestamp);
    }
}

public enum AGameState
{
    None,
    Playing,
    Win,
    Fail,
}