using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using DG.Tweening;

/// <summary>
/// 金猪物品
/// </summary>
public class AArtRope : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
[UnityEngine.Serialization.FormerlySerializedAs("shador")]    public GameObject Earner;
[UnityEngine.Serialization.FormerlySerializedAs("upObj")]    public GameObject MyNow;
[UnityEngine.Serialization.FormerlySerializedAs("icon")]    public Image Silk;
[UnityEngine.Serialization.FormerlySerializedAs("goldText")]    public Text SnowDirt;
[UnityEngine.Serialization.FormerlySerializedAs("upText")]    public Text MyDirt;
[UnityEngine.Serialization.FormerlySerializedAs("pos")]
    public Vector2Int Wit;//位置，所在行列
    
    private int _Crime;//当前等级
[UnityEngine.Serialization.FormerlySerializedAs("baseGold")]    public int SoftLoud;//生成金币基数
    private ANorthFlout CrimeFlout;
    private Vector3 EstimateConflict;
    private bool IfTreasury= false;
    private Canvas Margin;
    
    public int North    {
        get => _Crime;
        set
        {
            _Crime = value;
            SoftLoud = (int)Mathf.Pow(3, _Crime-1);
            TangleUI();
        }
    }

    private void Awake()
    {
        Margin = GetComponent<Canvas>();
    }

    public void Pennycress(int level, ANorthFlout panel, Vector2Int position)
    {
        North = level;
        CrimeFlout = panel;
        Wit = position;
        MyNow.SetActive(false);
        LoyalNail();
        
        var maxBook = PlayerPrefs.GetInt(ADerisive.ArchiveKey.CodShip, 1);
        if (level > maxBook)
        {
            PlayerPrefs.SetInt(ADerisive.ArchiveKey.CodShip, level);
        }
    }
    
    private void TangleUI()
    {
        // 这里可以根据等级更新图标和文本
        SnowDirt.text = _Crime.ToString();
        Silk.sprite = ABiasConceal.Visually.ArtBefit[_Crime-1];
    }
    
    public void PregnantLoud()
    {
        // 生成金币逻辑，这里简化处理
        Debug.Log($"金猪({Wit.x},{Wit.y}) 生成 {SoftLoud} 金币");
        MyDirt.text = $"+{SoftLoud}";
        MyNow.SetActive(true);
        MyNow.transform.localPosition = new Vector3(0, 97, 0);
        MyNow.transform.DOLocalMoveY(MyNow.transform.localPosition.y + 30, 0.3f).OnComplete(() =>
        {
            MyNow.SetActive(false);
        });
    }
    
    public void OnBeginDrag(PointerEventData eventData)
    {
        IfTreasury = true;
        Margin.overrideSorting = true;
        Margin.sortingOrder = 2001;
        EstimateConflict = transform.position;
        Earner.SetActive(false);
    }
    
    public void OnDrag(PointerEventData eventData)
    {
        // 将屏幕坐标转换为 CameraUI 相机下的世界坐标
        if (ABias.UI != null && ABias.UI.FaucetUI != null)
        {
            Vector3 worldPosition;
            if (RectTransformUtility.ScreenPointToWorldPointInRectangle(
                transform.parent as RectTransform,
                eventData.position,
                ABias.UI.FaucetUI,
                out worldPosition))
            {
                transform.position = worldPosition;
            }
        }
        else
        {
            // 如果 CameraUI 不可用，使用默认行为
            transform.position = eventData.position;
        }
    }
    
    public void OnEndDrag(PointerEventData eventData)
    {
        IfTreasury = false;
        Margin.overrideSorting = false;
        
        GetComponent<CanvasGroup>().blocksRaycasts = true;
        
        // 检测当前拖动到的卡槽是否有金猪
        Vector2Int targetSlot = CrimeFlout.PutLeadItConflict(eventData.position);
        // 检查是否拖动到原位置
        if (targetSlot == Wit)
        {
            // 回到原位置
            WhenIcyNail(EstimateConflict);
            return;
        }

        if (targetSlot.x >= 0 && targetSlot.y >= 0)
        {
            // 检查目标槽位是否有金猪
            AArtRope targetPig = CrimeFlout.PutArtItLead(targetSlot);
            if (_Crime < ABiasConceal.MAX_LEVEL && targetPig != null && targetPig.North == North)
            {
                // 合并金猪
                CrimeFlout.SlushCell(this, targetPig);
                return;
            }
            else if (targetPig == null)
            {
                // 移动到空槽位
                CrimeFlout.WhenArt(this, targetSlot);
                return;
            }
        }
        
        // 回到原位置
        WhenIcyNail(EstimateConflict);
    }

    public void WhenIcyNail(Vector3 position)
    {
        transform.DOMove(position, 0.2f).SetEase(Ease.OutQuart).OnComplete(() =>
        {
            Earner.SetActive(true);
        });
    }

    public void LoyalNail()
    {
        transform.localScale = Vector3.one * 0.5f;
        transform.DOScale(Vector3.one, 0.3f).SetEase(Ease.OutQuart).OnComplete(() =>
        {
            Earner.SetActive(true);
        });
    }
}