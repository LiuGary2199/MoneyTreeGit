using UnityEngine.UI;

public class ADeemFlout : AUIChapel
{
[UnityEngine.Serialization.FormerlySerializedAs("BtnClose")]    public Button EreEight;
[UnityEngine.Serialization.FormerlySerializedAs("BtnAD")]    public Button EreAD;

    private int PaceSpot;
    public override void OnCreate()
    {
        base.OnCreate();
        
        EreEight.onClick.AddListener(EightUI);
        EreAD.onClick.AddListener(() =>
        {
            ADDismal.TeamHyksosMaple((b =>
            {
                if (!b) return;
                ABiasConceal.Visually.Mixture(PaceSpot, true);
                EightUI();
            }));
        });

        PaceSpot = RomeThem as int? ?? 0;
    }
}