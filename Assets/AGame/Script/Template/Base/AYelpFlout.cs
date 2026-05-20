using System.Collections;
using UnityEngine;
using UnityEngine.UI;
/// <summary>
/// 提示面板。
/// </summary>
/// <param name="tips">提示内容。</param>
public class AYelpFlout : AUIChapel
{
[UnityEngine.Serialization.FormerlySerializedAs("m_TipsText")]    public Text m_YelpDirt;
    
    public override void OnRefresh()
    {
        base.OnRefresh();
        m_YelpDirt.text = (string)RomeThem;
        
        StartCoroutine(EightFlout(1.5f));
    }
    
    private IEnumerator EightFlout(float time)
    {
        yield return new WaitForSeconds(time);
        EightUI<AYelpFlout>();
    }
}