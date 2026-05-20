using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI ;

public class AmnioticUI : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("ProgressImage")]    public Image AmnioticSteal;
[UnityEngine.Serialization.FormerlySerializedAs("ProgressText")]    public Text AmnioticJazz;

    

    public void OpeningAmniotic(int progress, int total, bool animation = true, System.Action cb = null)
    {
        AmnioticJazz.text = progress + "/" + total;

        float newProgress = (float)progress / total;
        if (animation)
        {
            AmnioticSteal.DOFillAmount(newProgress, 0.8f).OnComplete(() => {
                cb?.Invoke();
            });
        } else
        {
            AmnioticSteal.fillAmount = newProgress;
            cb?.Invoke();
        }
    }
}
