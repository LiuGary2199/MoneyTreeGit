using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//登录服务器返回数据
public class RootData
{
    public int code { get; set; }
    public string msg { get; set; }
    public ServerData data { get; set; }
}
//用户登录信息
public class ServerUserData
{
    public int code { get; set; }
    public string msg { get; set; }
    public int data { get; set; }
}
//服务器的数据
public class ServerData
{
    public string init { get; set; }
    public string version { get; set; }

    public string apple_pie { get; set; }
    public string inter_b2f_count { get; set; }
    public string inter_freq { get; set; }
    public string relax_interval { get; set; }
    public string trial_MaxNum { get; set; }
    public string nextlevel_interval { get; set; }
    public string adjust_init_rate_act { get; set; }
    public string adjust_init_act_position { get; set; }
    public string adjust_init_adrevenue { get; set; }
    public string GameData { get; set; }
    public string CashOut_Data { get; set; } //真提现数据
    public string JT_CashOut_Data { get; set; } //假提数据
    public string BlockRule { get; set; } //屏蔽规则
}
public class Init
{
    public List<SlotItem> slot_group { get; set; }

    public double[] cash_random { get; set; }
    public MultiGroup[] cash_group { get; set; }
    public MultiGroup[] gold_group { get; set; }
    public MultiGroup[] amazon_group { get; set; }
}

public class GameData
{
    public bool ShowGuide { get; set; } //是否显示引导
    public double IdleDiamond_Base { get; set; } //挂机收益钻石
    public double IdleDiamond_LevelUp_Multi { get; set; } //挂机收益钻石随储量升级累加的奖励系数
    public double IdleDiamond_Min_Reward_Rate { get; set; } //挂机收益钻石单次领取 最低奖励比例
    public int IdleDiamond_AddOnce_NeedTime { get; set; } //挂机收益钻石 增加需要时间
    public double IdleDiamond_AddOnce_Rate { get; set; } //挂机收益钻石 增加比例
    public int DropMoneyClickNum { get; set; } //掉钱所需点击次数
    public double ClickDropCashRate { get; set; } //点击掉落现金比例
    public double ClickDropCashNum { get; set; } //点击掉落现金数量
    public int DropItemClickNum { get; set; } //掉物品所需点击次数
    public int ItemTriggerLittleGameNum { get; set; } //物品触发小游戏所需数量
    public int ItemDropTimeGap { get; set; } //物品掉落时间间隔
    public List<LittleGameWeightData> LittleGameWeight { get; set; } //小游戏权重
    public int FeverModeClickNum { get; set; } //疯狂模式所需点击次数
    public int FeverModeTime { get; set; } //疯狂模式时间
    public int FeverItemDropTimeGap { get; set; } //疯狂模式 掉落物品间隔
    public int FeverItemNum { get; set; } //疯狂模式 掉落物品数量
    public List<RewardData> FeverReward { get; set; } //疯狂模式奖励
    public List<int> TreeClickNumTotalList { get; set; } //树爆掉所需点击次数
    public List<double> TreeClickNumRateList { get; set; } //树长大所需点击次数比例
    public List<double> TreeRewardList { get; set; } //树爆掉奖励
    public int scratch_win_min_count; //刮刮卡最小获奖数量
    public int scratch_win_max_count; //刮刮卡最大获奖数量
    public List<RewardData> interAdReward; //插屏奖励
    public List<RewardData> scratch_data_list; //刮刮卡奖励
    public List<RewardData> wheel_reward_weight_group; //转盘奖励
    public WheelMultis wheel_reward_multi; //转盘奖励倍率
    public List<RewardData> slots_data_list; //小slot奖励
    public List<RewardData> flybubble_data_list; //飞行气泡奖励
    public List<LevelUpData> LevelUpDataList_Click; //点击等级升级数据
    public List<LevelUpData> LevelUpDataList_Idle; //离线收益升级数据
    public List<LevelUpData> LevelUpDataList_OfflineMax; //离线时间升级数据
}

public class SlotItem
{
    public double multi { get; set; }
    public int weight { get; set; }
}

public class MultiGroup
{
    public int max { get; set; }
    public int multi { get; set; }
}

public class RewardData
{
    public int weight { get; set; }
    public RewardType type { get; set; }
    public float num { get; set; }
    public int numMax { get; set; }
    public int numMin { get; set; }
}

public class LittleGameWeightData
{
    public int weight { get; set; }
    public string type { get; set; }
}

public class WheelMultis
{
    public List<SlotItem> cash;
    public List<SlotItem> gold { get; set; }
    public List<SlotItem> tip;
    public List<SlotItem> undo;
}

public class LevelUpData
{
    public double Price { get; set; }
    public double Value { get; set; }
}


public class UserRootData
{
    public int code { get; set; }
    public string msg { get; set; }
    public string data { get; set; }
}

public class LocationData
{
    public double X;
    public double Y;
    public double Radius;
}

public class UserInfoData
{
    public double lat;
    public double lon;
    public string query; //ip地址
    public string regionName; //地区名称
    public string city; //城市名称
    public bool IsHaveApple; //是否有苹果
}

public class BlockRuleData //屏蔽规则
{
    public LocationData[] LocationList; //屏蔽位置列表
    public string[] CityList; //屏蔽城市列表
    public string[] IPList; //屏蔽IP列表
    public string fall_down; //自然量
    public bool BlockVPN; //屏蔽VPN
    public bool BlockSimulator; //屏蔽模拟器
    public bool BlockRoot; //屏蔽root
    public bool BlockDeveloper; //屏蔽开发者模式
    public bool BlockUsb; //屏蔽USB调试
    public bool BlockSimCard; //屏蔽SIM卡
}

#if ZT
public class CashOutData //真提
{
    public string MoneyName; //货币名称
    public string Description; //玩法描述
    public string convert_goal; //兑换目标
    public List<CashOut_TaskData> TaskList; //任务列表
}
public class CashOut_TaskData
{
    public string Name; //任务名称
    public float NowValue; //当前值
    public double Target; //目标值
    public string Description; //任务描述
    public bool IsDefault; //是否默认（循环）任务
}
#endif

#if JT
public class JT_CashOutData //假提
{
    public int FunctionState; // 0抢钱 1档位 2抢钱+档位
    public int CardBornGap; //抢钱卡生成间隔
    public List<JT_CardItemData> Exchange_ItemDataList; //档位列表
    public List<JT_CashOut_TaskData> TaskList; //任务列表
    public List<List<int>> TaskGroupIndexsList; //任务组索引列表
    public List<LanguagesData> LanguagesList; //语言列表
}
public class JT_CashOut_TaskData
{
    public int Index; //任务索引
    public string Name; //任务名称 (Ad看广告 Wait等时间)
    public double Target; //目标值
    public bool IsJump; //是否需要跳转
    public int FastWaitTime; //快速等待时间
    public string Description; //任务描述
}
public class LanguagesData
{
    public string Languages; //语言
    public double Rate; //汇率
}
#endif