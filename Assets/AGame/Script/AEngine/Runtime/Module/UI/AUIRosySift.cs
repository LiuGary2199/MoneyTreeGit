using DG.Tweening;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class AUIRosySift : MonoBehaviour
{
    private CanvasGroup MarginMisty;
    private Tween mDelight= null;
    private void Awake()
    {
        MarginMisty  = GetComponent<CanvasGroup>();
        MarginMisty.interactable = false;
        MarginMisty.blocksRaycasts = false;
        MarginMisty.alpha = 0;
    }

    public void Orange(bool enable)
    {
        MarginMisty.interactable = enable;
        MarginMisty.blocksRaycasts = enable;
        if (enable)
        {
            DumbBe();
        }
        else
        {
            DumbBog();
        }
    }
    
    //淡入动画
    public void DumbBe()
    {
        mDelight?.Kill();
        mDelight = MarginMisty.DOFade(1, 0.3f).SetEase(Ease.OutBack);
    }

    public void DumbBog()
    {
        mDelight?.Kill();
        mDelight = MarginMisty.DOFade(0, 0.3f).SetEase(Ease.OutBack);
    }

    public void SetNickel(Transform parent, int index)
    {
        transform.SetParent(parent, false);
        transform.SetSiblingIndex(index);
        transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        transform.localScale = Vector3.one;
    }
}