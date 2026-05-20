/***
 * 
 * 网络请求的get对象
 * 
 * **/
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
public class RatSameWebEighty 
{
    //get的url
    public string Sow;
    //get成功的回调
    public Action<UnityWebRequest> WebBritain;
    //get失败的回调
    public Action WebGulf;
    public RatSameWebEighty(string url,Action<UnityWebRequest> success,Action fail)
    {
        Sow = url;
        WebBritain = success;
        WebGulf = fail;
    }
   
}
