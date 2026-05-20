using UnityEngine;
using UnityEngine.UI;

public class AMixtureRope : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("MaxGo")]    public GameObject CodBy;
[UnityEngine.Serialization.FormerlySerializedAs("TextUpgradeLevel")]    public Text DirtMixtureNorth;
[UnityEngine.Serialization.FormerlySerializedAs("TextUpgradeCost")]    public Text DirtMixtureEtch;
[UnityEngine.Serialization.FormerlySerializedAs("TextUpgradeDesc")]    public Text DirtMixtureJazz;
[UnityEngine.Serialization.FormerlySerializedAs("BtnUpgrade")]    public Button EreMixture;

    private int _PaceSpot;
    private int _Abut;
    private void Start()
    {
        EreMixture.onClick.AddListener(() =>
        {
            if (ABiasConceal.Visually.FirmLoud < _Abut)
            {
                ABias.UI.RoomUI<ADeemFlout>(_PaceSpot);
                return;
            }
            
            ABiasConceal.Visually.Mixture(_PaceSpot);
        });
        
    }

    public void TangleAbut(int type, float rate1, float rate2, int cost, string desc)
    {
        _PaceSpot = type;
        _Abut = cost;
        DirtMixtureJazz.text = desc;
        DirtMixtureNorth.text = $"{rate1:0.0} -> {rate2:0.0}";
        DirtMixtureEtch.text = ABiasConceal.Visually.GetGoldString(cost);
 
        EreMixture.gameObject.SetActive(_Abut != 0);
        CodBy.SetActive(_Abut == 0);
        if (cost > ABiasConceal.Visually.FirmLoud)
        {
            DirtMixtureEtch.color = Color.red;
        }
    }
    
}
