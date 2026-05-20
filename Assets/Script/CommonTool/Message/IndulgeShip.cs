using System.Collections;
using System.Collections.Generic;
using UnityEngine;


/// <summary>
/// 消息传递的参数
/// </summary>
public class IndulgeShip
{
    /*
     *  1.创建独立的消息传递数据结构，而不使用object，是为了避免数据传递时的类型强转
     *  2.制作过程中遇到实际需要传递的数据类型，在这里定义即可
     *  3.实际项目中需要传递参数的类型其实并没有很多种，这种方式基本可以满足需求
     */
    public bool BuildRape;
    public bool BuildRape2;
    public int BuildMan;
    public int BuildMan2;
    public int BuildMan3;
    public float BuildScore;
    public float BuildScore2;
    public double BuildRarity;
    public double BuildRarity2;
    public string BuildNumber;
    public string BuildNumber2;
    public GameObject BuildGateEighty;
    public GameObject BuildGateEighty2;
    public GameObject BuildGateEighty3;
    public GameObject BuildGateEighty4;
    public Transform BuildFrustrate;
    public List<string> BuildNumberWhom;
    public List<Vector2> BuildEra2Whom;
    public List<int> BuildManWhom;
    public System.Action DisplayTunaCrew;
    public Vector2 Gin2_1;
    public Vector2 Gin2_2;
    public IndulgeShip()
    {
    }
    public IndulgeShip(Vector2 v2_1)
    {
        Gin2_1 = v2_1;
    }
    public IndulgeShip(Vector2 v2_1, Vector2 v2_2)
    {
        Gin2_1 = v2_1;
        Gin2_2 = v2_2;
    }
    /// <summary>
    /// 创建一个带bool类型的数据
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public IndulgeShip(bool value)
    {
        BuildRape = value;
    }
    public IndulgeShip(bool value, bool value2)
    {
        BuildRape = value;
        BuildRape2 = value2;
    }
    /// <summary>
    /// 创建一个带int类型的数据
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public IndulgeShip(int value)
    {
        BuildMan = value;
    }
    public IndulgeShip(int value, int value2)
    {
        BuildMan = value;
        BuildMan2 = value2;
    }
    public IndulgeShip(int value, int value2, int value3)
    {
        BuildMan = value;
        BuildMan2 = value2;
        BuildMan3 = value3;
    }
    public IndulgeShip(List<int> value,List<Vector2> value2)
    {
        BuildManWhom = value;
        BuildEra2Whom = value2;
    }
    /// <summary>
    /// 创建一个带float类型的数据
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public IndulgeShip(float value)
    {
        BuildScore = value;
    }
    public IndulgeShip(float value,float value2)
    {
        BuildScore = value;
        BuildScore = value2;
    }
    /// <summary>
    /// 创建一个带double类型的数据
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public IndulgeShip(double value)
    {
        BuildRarity = value;
    }
    public IndulgeShip(double value, double value2)
    {
        BuildRarity = value;
        BuildRarity = value2;
    }
    /// <summary>
    /// 创建一个带string类型的数据
    /// </summary>
    /// <param name="value"></param>
    public IndulgeShip(string value)
    {
        BuildNumber = value;
    }
    /// <summary>
    /// 创建两个带string类型的数据
    /// </summary>
    /// <param name="value1"></param>
    /// <param name="value2"></param>
    public IndulgeShip(string value1,string value2)
    {
        BuildNumber = value1;
        BuildNumber2 = value2;
    }
    public IndulgeShip(GameObject value1)
    {
        BuildGateEighty = value1;
    }

    public IndulgeShip(Transform transform)
    {
        BuildFrustrate = transform;
    }
}

