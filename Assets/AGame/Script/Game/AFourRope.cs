using UnityEngine;
using UnityEngine.UI;

public class AFourRope : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("icon")]    public Image Silk;
[UnityEngine.Serialization.FormerlySerializedAs("bg")]    public Image To;

    public void Whom(int bookID, bool isUnlocked)
    {
        Silk.gameObject.SetActive(isUnlocked);
        To.gameObject.SetActive(!isUnlocked);
        if (isUnlocked)
        {
            Silk.sprite = ABiasConceal.Visually.ArtBefit[bookID];
        }
    }
}