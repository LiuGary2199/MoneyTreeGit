using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ANorthFlout : AUIChapel
{
[UnityEngine.Serialization.FormerlySerializedAs("pigLevelIcon")]    public Image YouNorthFour;
[UnityEngine.Serialization.FormerlySerializedAs("pigItemPrefab")]    public GameObject YouRopeWeight;
[UnityEngine.Serialization.FormerlySerializedAs("pigItemParent")]    public Transform YouRopeNickel;
[UnityEngine.Serialization.FormerlySerializedAs("offlineText")]    public Text CompeteDirt;
[UnityEngine.Serialization.FormerlySerializedAs("slotParent")]    public Transform HireNickel;
[UnityEngine.Serialization.FormerlySerializedAs("upgradeBtn")]    public Button AlreadyEre;
[UnityEngine.Serialization.FormerlySerializedAs("bookBtn")]    public Button GillEre;
[UnityEngine.Serialization.FormerlySerializedAs("settingBtn")]    public Button ReelectEre;
[UnityEngine.Serialization.FormerlySerializedAs("offlineBtn")]    public Button CompeteEre;
[UnityEngine.Serialization.FormerlySerializedAs("createPigProgress")]    public Image InductArtIntently;
    
    private List<Transform> OliveIcy= new List<Transform>();
    private AArtRope[,] YouWith;
    private int Eye= 5;//行数
    private int Famous= 4;//列数
    
    private int InductArtArenaNo= 0;
    private int AmbienceLoudArenaNo= 0;
    private bool IfAction= false;

    public override void OnCreate()
    {
        base.OnCreate();
        
        SowUIStern(ASternSpot.MixtureArtPear, CosmicArtDenseHear);
        SowUIStern(ASternSpot.MixtureLoudPear, PregnantLoudDenseHear);
        SowUIStern(ASternSpot.MixtureNorth, DistantNorth);
        
        AlreadyEre.onClick.AddListener(OnUpgradeBtnClick);
        
        ReelectEre.onClick.AddListener(() =>
        {
            RoomUI<AHelpfulFlout_A>(null, new Action(() =>
            {
            }), null);
        });
        
        GillEre.onClick.AddListener((() =>
        {
            RoomUI<AShipFlout>();
        }));
        
        CompeteEre.onClick.AddListener((() =>
        {
            CompeteEre.gameObject.SetActive(false); 
        }));
        
        OliveIcy.Clear();
        for (int i = 0; i < HireNickel.childCount; i++)
        {
            OliveIcy.Add(HireNickel.GetChild(i));
        }
        
        // 初始化网格
        YouWith = new AArtRope[Eye, Famous];
        
    }

    public override void OnRefresh()
    {
        base.OnRefresh();

        FlaxCell();
        
        var SoftLoud= 0;
        foreach (var pigData in CellFluke)
        {
            var pigItem = CosmicArt(new Vector2Int(pigData.x, pigData.y), pigData.Crime);
            SoftLoud += pigItem.SoftLoud;
        }
        CompeteEre.gameObject.SetActive(false);

        if (CellFluke.Count == 0)
        {
            CosmicUnfairArt();
        }
        else
        {
            long Same= (int)(AArenaAdmire.PutAssaultExistence() - ABiasConceal.Visually.PutWelcomeExistence()); 
            var gold = (long)(SoftLoud * ABiasConceal.Visually.WelcomePear(ABiasConceal.Visually.WelcomeNorth) * Same);
            gold = gold > 100000 ? 100000 : gold;
            ABiasConceal.Visually.FirmLoud += (int)gold;
            Debug.Log($"OfflineTime: {Same}, Gold: {gold}");
            CompeteEre.gameObject.SetActive(true);
            if (gold < 1000)
            {
                CompeteDirt.text =$"Offline earnings:\n{gold}";
            }
            else if (gold < 1000000)
            {
                CompeteDirt.text =$"Offline earnings:\n{gold/1000f:0.00}K";
            }
            else
            {
                CompeteDirt.text =$"Offline earnings:\n{gold/1000000f:0.00}M";
            }
        }
        CosmicArtDenseHear();
        PregnantLoudDenseHear();
        
        RatHuskDot.Att();
    }

    private void DistantNorth()
    {
        foreach (var pigItem in YouWith)
        {
            if (pigItem != null && pigItem.North < ABiasConceal.Visually.DuneNorth)
            {
                pigItem.North = ABiasConceal.Visually.DuneNorth;
            }
        }
    }

    public override void OnClose()
    {
        base.OnClose();

        CordCell();
        
    }
[UnityEngine.Serialization.FormerlySerializedAs("PigsCache")]    
    public List<AArtThem> CellFluke= new List<AArtThem>();
    
    public void CordCell()
    {
        CellFluke.Clear();
        for (int i = 0; i < Eye; i++)
        {
            for (int j = 0; j < Famous; j++)
            {
                var pigItem = YouWith[i, j];
                if (pigItem != null)
                {
                    CellFluke.Add(new AArtThem
                    {
                        Crime = pigItem.North,
                        x = i,
                        y = j,
                    });
                }
            }
        }
        var pigJson = LitJson.JsonMapper.ToJson(CellFluke);
        PlayerPrefs.SetString(ADerisive.ArchiveKey.CellFluke, pigJson);
        Debug.Log($"SavePigs: {pigJson}");
    }
    
    public void FlaxCell()
    {
        CellFluke.Clear();
        var pigJson = PlayerPrefs.GetString(ADerisive.ArchiveKey.CellFluke, "");
        if (string.IsNullOrEmpty(pigJson))
        {
            return;
        }
        CellFluke = LitJson.JsonMapper.ToObject<List<AArtThem>>(pigJson);
        Debug.Log($"ReadPigs: {pigJson}");
    }

    public Vector3 PutLeadIcy(Vector2Int pos)
    {
        return OliveIcy[pos.x * Famous + pos.y].position;
    }

    private void OnUpgradeBtnClick()
    {
        RoomUI<AMixtureFlout>();
    }

    private void CosmicArtDenseHear()
    {
        IfAction = false;
        PeriodArena(InductArtArenaNo);
        YouNorthFour.sprite = ABiasConceal.Visually.ArtBefit[ABiasConceal.Visually.DuneNorth-1];
        var timePig = ABiasConceal.Visually.PregnantArtPear(ABiasConceal.Visually.PregnantArtNorth);
        InductArtIntently.fillAmount = 0f;
        InductArtArenaNo = SowArena((args =>
        {
            timePig -= 0.5f;
            InductArtIntently.fillAmount = 1f - timePig / ABiasConceal.Visually.PregnantArtPear(ABiasConceal.Visually.PregnantArtNorth);
            if (timePig < 0)
            {
                CosmicUnfairArt();
                if (Outside())
                {
                    CosmicArtDenseHear();
                }
                else
                {
                    IfAction = true;
                    PeriodArena(InductArtArenaNo);
                }
            }
        }), 0.5f, true);
    }

    private bool Outside()
    {
        foreach (var pigItem in YouWith)
        {
            if (pigItem == null)
            {
                return true;
            }
        }
        return false;
    }
    
    private void CosmicUnfairArt()
    {
        // 从（0，0）位置开始顺位寻找空槽位
        for (int i = 0; i < Eye; i++)
        {
            for (int j = 0; j < Famous; j++)
            {
                if (YouWith[i, j] == null)
                {
                    CosmicArt(new Vector2Int(i, j), ABiasConceal.Visually.DuneNorth);
                    return;
                }
            }
        }
    }

    private void PregnantLoudDenseHear()
    {
        PeriodArena(AmbienceLoudArenaNo);
        AmbienceLoudArenaNo = SowArena((args =>
        {
            PregnantLoud();
        }), ABiasConceal.Visually.PregnantLoudPear(ABiasConceal.Visually.PregnantLoudNorth), true);
    }
 
    private void PregnantLoud()
    {
        var gold = 0;
        foreach (var pigItem in YouWith)
        {
            if (pigItem != null)
            {
                pigItem.PregnantLoud();
                gold += pigItem.SoftLoud;
            }
        }
        ABiasConceal.Visually.FirmLoud += gold;
    }
    
    private AArtRope CosmicArt(Vector2Int pos, int level)
    {
        var pigGo = Instantiate(YouRopeWeight, YouRopeNickel);
        pigGo.gameObject.SetActive(true);
        pigGo.transform.position = PutLeadIcy(pos);
        var pig = pigGo.GetComponent<AArtRope>();
        pig.Pennycress(level, this, pos);
        YouWith[pos.x, pos.y] = pig;
        return pig;
    }
    
    public void SlushCell(AArtRope pig1, AArtRope pig2)
    {
        // 计算新金猪的位置（这里选择第一个金猪的位置）
        Vector2Int newPos = pig2.Wit;
        int newLevel = pig1.North + 1;
        
        // 销毁两个旧金猪
        Destroy(pig1.gameObject);
        Destroy(pig2.gameObject);
        
        // 清空网格
        YouWith[pig1.Wit.x, pig1.Wit.y] = null;
        YouWith[pig2.Wit.x, pig2.Wit.y] = null;
        
        // 创建新金猪
        CosmicArt(newPos, newLevel);
        ABias.Bloom.TeamAlert("Merge");
        
        if (IfAction && Outside())
        {
            CosmicArtDenseHear();
        }
    }
    
    // 根据屏幕位置获取对应的槽位坐标
    public Vector2Int PutLeadItConflict(Vector2 screenPosition)
    {
        // 遍历所有槽位，检查是否点击到槽位
        for (int i = 0; i < Eye; i++)
        {
            for (int j = 0; j < Famous; j++)
            {
                Transform slotTransform = OliveIcy[i * Famous + j];
                RectTransform slotRectTransform = slotTransform.GetComponent<RectTransform>();
                if (slotRectTransform != null)
                {
                    // 将屏幕坐标转换为槽位的本地坐标
                    Vector2 localPoint;
                    if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                        slotRectTransform,
                        screenPosition,
                        ABias.UI != null ? ABias.UI.FaucetUI : null,
                        out localPoint))
                    {
                        // 检查本地坐标是否在槽位的矩形范围内
                        if (Mathf.Abs(localPoint.x) < slotRectTransform.rect.width / 2 &&
                            Mathf.Abs(localPoint.y) < slotRectTransform.rect.height / 2)
                        {
                            return new Vector2Int(i, j);
                        }
                    }
                }
            }
        }
        return new Vector2Int(-1, -1); // 未找到槽位
    }
    
    // 移动金猪到指定槽位
    public void WhenArt(AArtRope pig, Vector2Int targetPos)
    {
        // 清空原位置
        YouWith[pig.Wit.x, pig.Wit.y] = null;
        // 设置新位置
        pig.Wit = targetPos;
        YouWith[targetPos.x, targetPos.y] = pig;
        pig.WhenIcyNail(PutLeadIcy(targetPos));
    }
    
    // 获取指定槽位的金猪
    public AArtRope PutArtItLead(Vector2Int slotPos)
    {
        if (slotPos.x >= 0 && slotPos.x < Eye && slotPos.y >= 0 && slotPos.y < Famous)
        {
            return YouWith[slotPos.x, slotPos.y];
        }
        return null;
    }
    
}