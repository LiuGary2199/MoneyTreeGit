using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Ledge : TintUIAware
{
[UnityEngine.Serialization.FormerlySerializedAs("ToastText")]    public Text ToastJazz;

    

    public override void Display(object uiFormParams)
    {
        base.Display(uiFormParams);

        ToastJazz.text = uiFormParams.ToString();
        StartCoroutine(nameof(WaleUntilLedge));
    }

    private IEnumerator WaleUntilLedge()
    {
        yield return new WaitForSeconds(2);
        UntilUIBust(GetType().Name);
    }

}
