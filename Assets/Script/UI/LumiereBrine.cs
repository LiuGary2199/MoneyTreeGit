using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LumiereBrine : TintUIAware
{
[UnityEngine.Serialization.FormerlySerializedAs("Sound_Button")]    public Button Merit_Cosmic;
[UnityEngine.Serialization.FormerlySerializedAs("Music_Button")]    public Button Music_Cosmic;
[UnityEngine.Serialization.FormerlySerializedAs("Vibrate_Button")]    public Button Depress_Cosmic;
[UnityEngine.Serialization.FormerlySerializedAs("HowToPlayBtn")]    public Button TinIfDripSod;
[UnityEngine.Serialization.FormerlySerializedAs("CloseBtn")]    public Button UntilSod;


    public override void Display(object uiFormParams)
    {
        base.Display(uiFormParams);
        Merit_Cosmic.transform.Find("ON").gameObject.SetActive(BongoDot.WebOpposite().SolderBongoStarch);
        Merit_Cosmic.transform.Find("OFF").gameObject.SetActive(!BongoDot.WebOpposite().SolderBongoStarch);
        Music_Cosmic.transform.Find("ON").gameObject.SetActive(BongoDot.WebOpposite().IDBongoStarch);
        Music_Cosmic.transform.Find("OFF").gameObject.SetActive(!BongoDot.WebOpposite().IDBongoStarch);
        Depress_Cosmic.transform.Find("ON").gameObject.SetActive(BongoDot.WebOpposite().DepressStarch);
        Depress_Cosmic.transform.Find("OFF").gameObject.SetActive(!BongoDot.WebOpposite().DepressStarch);
        UntilSod.onClick.AddListener(() => { UntilUIBust(nameof(LumiereBrine)); });
        TinIfDripSod.onClick.AddListener(() =>
        {
            UntilUIBust(nameof(LumiereBrine));
            HurtUIBust(nameof(TinIfDripBrine)).GetComponent<TinIfDripBrine>().FundDripHere();
        });
    }
    
    
    void Start()
    {
        Music_Cosmic.onClick.AddListener(() =>
        {
            BongoDot.WebOpposite().IDBongoStarch = !BongoDot.WebOpposite().IDBongoStarch;
            Music_Cosmic.transform.Find("ON").gameObject.SetActive(BongoDot.WebOpposite().IDBongoStarch);
            Music_Cosmic.transform.Find("OFF").gameObject.SetActive(!BongoDot.WebOpposite().IDBongoStarch);
        });
        Merit_Cosmic.onClick.AddListener(() =>
        {
            BongoDot.WebOpposite().SolderBongoStarch = !BongoDot.WebOpposite().SolderBongoStarch;
            Merit_Cosmic.transform.Find("ON").gameObject.SetActive(BongoDot.WebOpposite().SolderBongoStarch);
            Merit_Cosmic.transform.Find("OFF").gameObject.SetActive(!BongoDot.WebOpposite().SolderBongoStarch);
        });
        Depress_Cosmic.onClick.AddListener(() =>
        {
            BongoDot.WebOpposite().DepressStarch = !BongoDot.WebOpposite().DepressStarch;
            Depress_Cosmic.transform.Find("ON").gameObject.SetActive(BongoDot.WebOpposite().DepressStarch);
            Depress_Cosmic.transform.Find("OFF").gameObject.SetActive(!BongoDot.WebOpposite().DepressStarch);
        });
    }

}
