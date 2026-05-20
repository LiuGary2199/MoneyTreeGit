using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SecretHeel
{
    public static string RarityIfPet(double a)
    {
        return Math.Round(a, BurialTycoon.DwellStifle).ToString();
    }
    public static string RarityIfPet(double a, int digits)
    {
        return Math.Round(a, digits).ToString();
    }

    public static double Dwell(double a)
    {
        return Math.Round(a, BurialTycoon.DwellStifle);
    }

}
