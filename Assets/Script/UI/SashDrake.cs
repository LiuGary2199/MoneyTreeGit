using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SashDrake : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("InitGroup")]    public GameObject ParkDrake;
[UnityEngine.Serialization.FormerlySerializedAs("CardSprites")]    public Sprite[] LeakAcclaim;
    private GameObject SecretinVogueEighty;
    private float LimbRivet= 145; // 两个item的position.x之差

    // Start is called before the first frame update
    void Start()
    {
        for (int i = 0; i < 5; i++)
        {
            double multi = RatHuskDot.instance.ParkShip.slot_group[i].multi;
            ParkDrake.transform.Find("SlotCard_" + (i + 1)).Find("Text").GetComponent<Text>().text = "×" + multi;
            ParkDrake.transform.Find("SlotCard_" + (i + 1)).GetComponent<Image>().sprite = WebLeakThrift(multi);
            //print("权重:" + RatHuskDot.instance.InitData.slot_group[i].weight);
        }

        SecretinVogueEighty = ParkDrake.transform.Find("SlotCard_1").gameObject;
        float x = LimbRivet * 3;
        int multiCount = RatHuskDot.instance.ParkShip.slot_group.Count;
        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < multiCount; j++)
            {
                GameObject fangkuai = Instantiate(SecretinVogueEighty, ParkDrake.transform);
                fangkuai.transform.localPosition = new Vector3(x + LimbRivet * multiCount * i + LimbRivet * j, SecretinVogueEighty.transform.localPosition.y, 0);
                fangkuai.transform.Find("Text").GetComponent<Text>().text = "×" + RatHuskDot.instance.ParkShip.slot_group[j].multi;
                fangkuai.GetComponent<Image>().sprite = WebLeakThrift(RatHuskDot.instance.ParkShip.slot_group[j].multi);
            }
        }
    }

    Sprite WebLeakThrift(double multi)
    {
        for (int i = 0; i < LeakAcclaim.Length; i++)
        {
            if (multi == RatHuskDot.instance.ParkShip.slot_group[i].multi)
            {
                return LeakAcclaim[i];
            }
        }
        return LeakAcclaim[0];
    }

    public void SendVogue()
    {
        ParkDrake.GetComponent<RectTransform>().localPosition = new Vector3(0, -10, 0);
    }

    public void Fair(int index, Action<float> finish)
    {
        BongoDot.WebOpposite().DripSolder(BongoSkin.UIMusic.Sound_OneArmBandit);
        AssistantVegetation.BelievableMouldy(ParkDrake, -(LimbRivet * 2 + LimbRivet * RatHuskDot.instance.ParkShip.slot_group.Count * 3 + LimbRivet * (index + 1)), () =>
        {
            finish?.Invoke((float)RatHuskDot.instance.ParkShip.slot_group[index].multi);
        });
    }
}
