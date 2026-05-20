using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AShipFlout : AUIChapel
{
[UnityEngine.Serialization.FormerlySerializedAs("iconItemPrefab")]    public GameObject SilkRopeWeight;
[UnityEngine.Serialization.FormerlySerializedAs("closeButton")]    public Button PluckWalnut;
[UnityEngine.Serialization.FormerlySerializedAs("iconItemContainer")]    public Transform SilkRopeVancouver;
[UnityEngine.Serialization.FormerlySerializedAs("titleText")]    public Text PeaceDirt;
    
    private List<AFourRope> SilkKenya;

    public override void OnCreate()
    {
        base.OnCreate();
        
        PluckWalnut.onClick.AddListener(EightUI);
        var maxBook = PlayerPrefs.GetInt(ADerisive.ArchiveKey.CodShip, 1);
        PeaceDirt.text = $"Unlocked {maxBook}/100";
        
        SilkKenya = new List<AFourRope>(maxBook);
        for (int i = 0; i < 100; i++)
        {
            var item = Instantiate(SilkRopeWeight, SilkRopeVancouver);
            item.name = $"IconItem_{i}";
            item.SetActive(true);
            var iconItem = item.GetComponent<AFourRope>();
            SilkKenya.Add(iconItem);
            iconItem.Whom(i, i < maxBook);
        }
    }

    public override void OnClose()
    {
        base.OnClose();
        foreach (var iconItem in SilkKenya)
        {
            Destroy(iconItem.gameObject);
        }

        SilkKenya.Clear();
    }
}