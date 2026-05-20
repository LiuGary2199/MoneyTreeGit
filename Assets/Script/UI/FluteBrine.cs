using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using System;


/// <summary> 引导面板 </summary>
public class FluteBrine : TintUIAware
{
    Image Boule;
[UnityEngine.Serialization.FormerlySerializedAs("Center")]    public RectTransform Recipe;
[UnityEngine.Serialization.FormerlySerializedAs("Hand")]    public Transform Cash;
[UnityEngine.Serialization.FormerlySerializedAs("InfoBg")]    public Transform HuskID;
[UnityEngine.Serialization.FormerlySerializedAs("Info")]    public Text Husk;
    [HideInInspector] [UnityEngine.Serialization.FormerlySerializedAs("GuideIndex")]public int FluteQuina;
[UnityEngine.Serialization.FormerlySerializedAs("NextBtn")]    public Button DebtSod;
    Coroutine HuskKnotIE;


    public override void Display(object uiFormParams)
    {
        base.Display(uiFormParams);
        Boule = GetComponent<Image>();
        Chop(true);
    }

    public void FundDung(Transform Target, float Scale = 1)
    {
        RectTransform TargetRect = Target.GetComponent<RectTransform>();
        FundDung(TargetRect.position, TargetRect.sizeDelta * Target.localScale * Scale);
    }
    void FundDung(Vector2 Pos, Vector2 Size)
    {
        Boule.raycastTarget = true;
        Recipe.DOKill();
        Recipe.DOMove(Pos, .5f);
        Recipe.DOSizeDelta(Size, .7f).OnComplete(() =>
        {
            Boule.raycastTarget = false;
        });
    }

    public void FundDung_Guild(Vector2 Pos, Vector2 Size)
    {
        Boule.raycastTarget = true;
        Recipe.DOKill();
        Recipe.DOLocalMove(Pos, .5f);
        Recipe.DOSizeDelta(Size, .7f).OnComplete(() =>
        {
            Boule.raycastTarget = false;
        });
    }

    public void FundCash(Vector2[] Poss)
    {
        Cash.DOKill();
        Cash.gameObject.SetActive(true);
        Cash.position = Poss[0];
        if (Poss.Length > 1)
            CashDull(Poss, 0);
    }
    void CashDull(Vector2[] Poss, int Index)
    {
        Cash.DOMove(Poss[Index], .4f).SetEase(Ease.Linear).OnComplete(() =>
        {
            if (Cash.gameObject.activeSelf)
            {
                if (Index < Poss.Length - 1)
                    CashDull(Poss, Index + 1);
                else
                    CashDull(Poss, 0);
            }
        });
    }

    public void FundHusk(string Text, int PosY = 0)
    {
        Husk.DOKill();
        HuskID.DOKill();
        Husk.text = "";
        HuskID.gameObject.SetActive(true);
        HuskID.localScale = new Vector2(0, 1);
        HuskID.DOScale(Vector2.one, .3f);
        Husk.DOText(Text, .3f).SetDelay(.3f);

        if (HuskKnotIE != null)
            StopCoroutine(HuskKnotIE);
        if (HuskID.localPosition.y != PosY)
            HuskKnotIE = StartCoroutine(nameof(HuskKnot), PosY);
    }
    IEnumerator HuskKnot(int PosY)
    {
        Vector2 UpdatePos = HuskID.localPosition;
        Vector2 TargetPos = new Vector2(0, PosY);
        while (true)
        {
            yield return null;
            TargetPos.y = PosY;
            UpdatePos.y = Mathf.Lerp(UpdatePos.y, TargetPos.y, Time.deltaTime * 10);
            HuskID.localPosition = UpdatePos;
            if (Mathf.Abs(UpdatePos.y - TargetPos.y) < 1)
                break;
        }
    }

    public void FundDebtSod(Action OnBtnClick)
    {
        DebtSod.onClick.RemoveAllListeners();
        DebtSod.onClick.AddListener(() =>
        {
            DebtSod.onClick.RemoveAllListeners();
            OnBtnClick();
        });
        DebtSod.gameObject.SetActive(false);
        Invoke(nameof(FundDebtSod), 1f);
    }
    void FundDebtSod()
    {
        DebtSod.gameObject.SetActive(true);
    }

    public void Chop(bool IsBlcok)
    {
        Cash.DOKill();
        Husk.DOKill();
        HuskID.DOKill();
        Recipe.DOKill();
        Cash.gameObject.SetActive(false);
        Husk.text = "";
        HuskID.gameObject.SetActive(false);
        DebtSod.gameObject.SetActive(false);
        Recipe.localPosition = Vector2.zero;
        Recipe.sizeDelta = Vector2.one * 3000;
        Boule.raycastTarget = IsBlcok;
    }

}
