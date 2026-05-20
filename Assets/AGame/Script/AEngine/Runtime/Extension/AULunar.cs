using UnityEngine;
using UnityEngine.UI;

public class AULunar : Image
{
    private Material FormSuppress= null;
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
    
    private void TangleBulk()
    {
        if (material == null) return;
        if (FormSuppress == null)
        {
            FormSuppress = new Material(Shader.Find("UI/DefaultExtra"));
            if (FormSuppress != null)
            {
                material = FormSuppress;
            }
        }
        FormSuppress?.SetFloat("_GrayScale", mIsBulk ? 1f : 0f);
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        FormSuppress = null;
    }
}