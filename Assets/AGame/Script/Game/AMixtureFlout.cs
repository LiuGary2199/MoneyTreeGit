using System.Collections.Generic;
using UnityEngine.UI;

public class AMixtureFlout : AUIChapel
{
[UnityEngine.Serialization.FormerlySerializedAs("BtnClose")]    public Button EreEight;
[UnityEngine.Serialization.FormerlySerializedAs("UpgradeItems")]    public List<AMixtureRope> MixtureKenya;
    
    public override void OnCreate()
    {
        base.OnCreate();
        
        SowUIStern(ASternSpot.MixtureNorth, OnUpgradeLevel);
        
        EreEight.onClick.AddListener(EightUI);
        OnUpgradeLevel();
    }
    
    void OnUpgradeLevel()
    {
        TangleRope1();
        TangleRope2();
        TangleRope3();
        TangleRope4();
    }

    void TangleRope1()
    {
        var item = MixtureKenya[0];
        var rate1 = ABiasConceal.Visually.PregnantArtPear(ABiasConceal.Visually.PregnantArtNorth);
        var rate2 = ABiasConceal.Visually.PregnantArtPear(ABiasConceal.Visually.PregnantArtNorth + 1);
        var gold = ABiasConceal.Visually.Guess(0, ABiasConceal.Visually.PregnantArtNorth);
        item.TangleAbut(0, rate1, rate2, gold, "Upgrade the spawn interval of piglets");
    }
    
    void TangleRope2()
    {
        var item = MixtureKenya[1];
        var rate1 = ABiasConceal.Visually.DuneNorth;
        var rate2 = ABiasConceal.Visually.DuneNorth < ABiasConceal.MAX_BASE_LEVEL ? ABiasConceal.Visually.DuneNorth + 1 : ABiasConceal.MAX_BASE_LEVEL;
        var gold = ABiasConceal.Visually.Guess(1, ABiasConceal.Visually.DuneNorth);
        item.TangleAbut(1, rate1, rate2, gold, "Upgrade the initial level of piglets");
    }
    
    void TangleRope3()
    {
        var item = MixtureKenya[2];
        var rate1 = ABiasConceal.Visually.PregnantLoudPear(ABiasConceal.Visually.PregnantLoudNorth);
        var rate2 = ABiasConceal.Visually.PregnantLoudPear(ABiasConceal.Visually.PregnantLoudNorth + 1);
        var gold = ABiasConceal.Visually.Guess(2, ABiasConceal.Visually.PregnantLoudNorth);
        item.TangleAbut(2, rate1, rate2, gold, "Upgrade the coin generation interval of piglets");
    }
    
    void TangleRope4()
    {
        var item = MixtureKenya[3];
        var rate1 = ABiasConceal.Visually.WelcomePear(ABiasConceal.Visually.WelcomeNorth);
        var rate2 = ABiasConceal.Visually.WelcomePear(ABiasConceal.Visually.WelcomeNorth + 1);
        var gold = ABiasConceal.Visually.Guess(3, ABiasConceal.Visually.WelcomeNorth);
        item.TangleAbut(3, rate1, rate2, gold, "Upgrade offline earnings");
    }
}