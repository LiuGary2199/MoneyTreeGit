using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameUtil
{
    /// <summary>
    /// 获取multi系数
    /// </summary>
    /// <returns></returns>
    private static double GetMulti(RewardType type, double cumulative, MultiGroup[] multiGroup, bool UseRandom = true)
    {
        foreach (MultiGroup item in multiGroup)
        {
            if (item.max > cumulative)
            {
                if (type == RewardType.Cash)
                {
                    if (UseRandom)
                    {
                        float random = Random.Range((float)RatHuskDot.instance.ParkShip.cash_random[0], (float)RatHuskDot.instance.ParkShip.cash_random[1]);
                        return item.multi * (1 + random);
                    }
                    else
                        return item.multi;
                }
                else
                {
                    return item.multi;
                }
            }
        }
        return 1;
    }

    public static double GetGoldMulti(bool UseRandom = true)
    {
        return GetMulti(RewardType.Gold, KindShipRespect.WebRarity(CTycoon.No_MotivationJumpRoad), RatHuskDot.instance.ParkShip.gold_group, UseRandom);
    }

    public static double GetCashMulti(bool UseRandom = true)
    {
        return GetMulti(RewardType.Cash, KindShipRespect.WebRarity(CTycoon.No_MotivationPride), RatHuskDot.instance.ParkShip.cash_group, UseRandom);
    }
    public static double GetAmazonMulti()
    {
        return GetMulti(RewardType.Amazon, KindShipRespect.WebRarity(CTycoon.No_MotivationAlbedo), RatHuskDot.instance.ParkShip.amazon_group);
    }
}


/// <summary>
/// 奖励类型
/// </summary>
public enum RewardType { Gold, Cash, Amazon }
