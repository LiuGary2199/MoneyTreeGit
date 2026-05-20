using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 事件渗透
/// </summary>
public class GuidanceMusicStimulate : MonoBehaviour, ICanvasRaycastFilter
{
    private Image CorpusSteal;
    public void LetFourthSteal(Image target)
    {
        CorpusSteal = target;
    }
    public bool IsRaycastLocationValid(Vector2 sp, Camera eventCamera)
    {
        if (CorpusSteal == null)
        {
            return true;
        }
        return !RectTransformUtility.RectangleContainsScreenPoint(CorpusSteal.rectTransform, sp, eventCamera);
    }
}