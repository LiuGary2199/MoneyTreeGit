using System;

public class ADDismal
{
    public static void TeamHyksosMaple(Action<bool> callback)
    {
#if Old_UIFramework
        AdCtrl.Instance.playRewardVideo(666, (b =>
        {
            callback?.Invoke(b);
        }));
#else
        ADRespect.Opposite.JustNephewAdorn((b =>
        {
            callback?.Invoke(b);
        }), "666");
#endif
    }
    
}