/*
 * 
 * 多语言
 * 
 */
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkeletonDot 
{
    public static SkeletonDot _Minnesota;
    //语言翻译的缓存集合
    private Dictionary<string, string> _SetSkeletonItaly;

    private SkeletonDot()
    {
        _SetSkeletonItaly = new Dictionary<string, string>();
        //初始化语言缓存集合
        ParkSkeletonItaly();
    }

    /// <summary>
    /// 获取实例
    /// </summary>
    /// <returns></returns>
    public static SkeletonDot WebOpposite()
    {
        if (_Minnesota == null)
        {
            _Minnesota = new SkeletonDot();
        }
        return _Minnesota;
    }

    /// <summary>
    /// 得到显示文本信息
    /// </summary>
    /// <param name="lauguageId">语言id</param>
    /// <returns></returns>
    public string FundJazz(string lauguageId)
    {
        string strQueryResult = string.Empty;
        if (string.IsNullOrEmpty(lauguageId)) return null;
        //查询处理
        if(_SetSkeletonItaly!=null && _SetSkeletonItaly.Count >= 1)
        {
            _SetSkeletonItaly.TryGetValue(lauguageId, out strQueryResult);
            if (!string.IsNullOrEmpty(strQueryResult))
            {
                return strQueryResult;
            }
        }
        Debug.Log(GetType() + "/ShowText()/ Query is Null!  Parameter lauguageID: " + lauguageId);
        return null;
    }

    /// <summary>
    /// 初始化语言缓存集合
    /// </summary>
    private void ParkSkeletonItaly()
    {
        //LauguageJSONConfig_En
        //LauguageJSONConfig
        ITycoonRespect config = new TycoonRespectAtFish("LauguageJSONConfig");
        if (config != null)
        {
            _SetSkeletonItaly = config.DonLumiere;
        }
    }
}
