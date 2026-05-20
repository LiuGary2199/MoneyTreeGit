using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LedgeRespect : WingAdversity<LedgeRespect>
{
    public void FundLedge(string info)
    {
        UIRespect.WebOpposite().FundUIAware(nameof(Ledge), info);
    }
}
