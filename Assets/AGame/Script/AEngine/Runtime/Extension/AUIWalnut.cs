using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AUIWalnut : Button
{
    public bool QuiltNail= true;
    public bool Alert= true;

    private float mBiomeHearQuilt= 0.9f;
    private Vector3 mBudgetQuilt= Vector3.zero;
    private Tween mDelight= null;
    private Material mFieldBulkSuppress= null;
    private List<Graphic> mCharcoal= null;
    private bool mIsBulk= false;
    
    public bool ByBulk    {
        get => mIsBulk;
        set
        {
            if (mIsBulk == value) return;
            mIsBulk = value;
            if (Application.isPlaying)
            {
                TangleBulk();
            }
        }
    }
    
#if UNITY_EDITOR
    protected override void Reset()
    {
        base.Reset();
        this.transition = Transition.None;
    }
#endif

    protected override void Start()
    {
        base.Start();
        mBudgetQuilt = transform.localScale;
    }

    public override void OnPointerDown(PointerEventData eventData)
    {
        base.OnPointerDown(eventData);
        
        if (!interactable || !QuiltNail) return;

        mDelight?.Kill();
        mDelight = transform.DOScale(mBudgetQuilt * mBiomeHearQuilt, 0.1f)
            .SetEase(Ease.InQuart);
    }

    public override void OnPointerUp(PointerEventData eventData)
    {
        base.OnPointerUp(eventData);
        if (!interactable || !QuiltNail) return;
        
        mDelight?.Kill();
        mDelight = transform.DOScale(mBudgetQuilt, 0.05f)
            .SetEase(Ease.OutQuart)
            .OnComplete((() =>
            {
                transform.localScale = mBudgetQuilt;
            }))
            .OnKill((() =>
            {
                transform.localScale = mBudgetQuilt;
            }));
        
    }

    public override void OnPointerClick(PointerEventData eventData)
    {
        base.OnPointerClick(eventData);
        if (!interactable || !Alert) return;
        A_BloomConceal.Visually.TeamChimneyWalnutAlert();
    }

    private void TangleBulk()
    {
        
        if (mIsBulk)
        {
            if (mFieldBulkSuppress == null)
            {
                mFieldBulkSuppress = new Material(Shader.Find("UI/DefaultExtra"));
            }
            
            if (mFieldBulkSuppress != null)
            {
                if (mCharcoal == null)
                {
                    mCharcoal = new List<Graphic>();
                    GetComponentsInChildren<Graphic>(true, mCharcoal);
                }
                foreach (var graphic in mCharcoal)
                {
                    graphic.material = mFieldBulkSuppress;
                }
            }
        }
        mFieldBulkSuppress?.SetFloat("_GrayScale", mIsBulk ? 1f : 0f);
    }
    
    protected override void OnDestroy()
    {
        base.OnDestroy();
        mDelight?.Kill();
        mDelight = null;
        mFieldBulkSuppress = null;
    }
}