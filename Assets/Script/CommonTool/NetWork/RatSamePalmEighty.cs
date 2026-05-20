/**
 * 
 * 网络请求的post对象
 * 
 * ***/
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
public class RatSamePalmEighty 
{
    //post请求地址
    public string URL;
    //post的数据表单
    public WWWForm Bust;
    //post成功回调
    public Action<UnityWebRequest> PalmBritain;
    //post失败回调
    public Action PalmGulf;
    public RatSamePalmEighty(string url,WWWForm  form,Action<UnityWebRequest> success,Action fail)
    {
        URL = url;
        Bust = form;
        PalmBritain = success;
        PalmGulf = fail;
    }
}
