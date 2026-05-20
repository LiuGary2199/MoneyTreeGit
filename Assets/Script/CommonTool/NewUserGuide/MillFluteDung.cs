using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

/// <summary>
/// 矩形遮罩镂空
/// </summary>
public class MillFluteDung : MonoBehaviour
{
    public static MillFluteDung instance;
[UnityEngine.Serialization.FormerlySerializedAs("Hand")]    public GameObject Cash;

    /// <summary>
    /// 高亮显示目标
    /// </summary>
    private GameObject Corpus;
[UnityEngine.Serialization.FormerlySerializedAs("Text")]
    public Text Jazz;
    /// <summary>
    /// 区域范围缓存
    /// </summary>
    private Vector3[] Depress= new Vector3[4];
    /// <summary>
    /// 镂空区域中心
    /// </summary>
    private Vector4 Engulf;
    /// <summary>
    /// 最终的偏移x
    /// </summary>
    private float CorpusFrenzyX= 0;
    /// <summary>
    /// 最终的偏移y
    /// </summary>
    private float CorpusFrenzyY= 0;
    /// <summary>
    /// 遮罩材质
    /// </summary>
    private Material Randomly;
    /// <summary>
    /// 当前的偏移x
    /// </summary>
    private float GravityFrenzyX= 0f;
    /// <summary>
    /// 当前的偏移y
    /// </summary>
    private float GravityFrenzyY= 0f;
    /// <summary>
    /// 高亮区域缩放的动画时间
    /// </summary>
    private float MassifCope= 0.1f;
    /// <summary>
    /// 事件渗透组件
    /// </summary>
    private GuidanceMusicStimulate ScrapStimulate;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        
    }

    /// <summary>
    /// 显示引导遮罩
    /// </summary>
    /// <param name="_target">要引导到的目标对象</param>
    /// <param name="text">引导说明文案</param>

    public void FundFlute(GameObject _target, string text)
    {
        gameObject.SetActive(true);

        if (_target == null)
        {
            Cash.SetActive(false);
            if (Randomly == null)
            {
                Randomly = GetComponent<Image>().material;
            }
            Randomly.SetVector("_Center", new Vector4(0, 0, 0, 0));
            Randomly.SetFloat("_SliderX", 0);
            Randomly.SetFloat("_SliderY", 0);
            // 如果没有target，点击任意区域关闭引导
            GetComponent<Button>().onClick.AddListener(() =>
            {
                gameObject.SetActive(false);
            });
        }
        else
        {
            DOTween.Kill("NewUserHandAnimation");
            Park(_target);
            GetComponent<Button>().onClick.RemoveAllListeners();
        }

        if (!string.IsNullOrEmpty(text))
        {
            Jazz.text = text;
            Jazz.transform.parent.gameObject.SetActive(true);
        }
        else
        {
            Jazz.transform.parent.gameObject.SetActive(false);
        }
    }


    public void Park(GameObject _target)
    {
        this.Corpus = _target;
        
        ScrapStimulate = GetComponent<GuidanceMusicStimulate>();
        if (ScrapStimulate != null)
        {
            ScrapStimulate.LetFourthSteal(_target.GetComponent<Image>());
        }

        Canvas canvas = UIRespect.WebOpposite().FirnReckon.GetComponent<Canvas>();

        //获取高亮区域的四个顶点的世界坐标
        if (Corpus.GetComponent<RectTransform>() != null)
        {
            Corpus.GetComponent<RectTransform>().GetWorldCorners(Depress);
        }
        else
        {
            Vector3 pos = Camera.main.WorldToScreenPoint(_target.transform.position);
            pos = UIRespect.WebOpposite()._FewUIPunish.GetComponent<Camera>().ScreenToWorldPoint(pos);
            float width = 1;
            float height = 1;
            Depress[0] = new Vector3(pos.x - width, pos.y - height);
            Depress[1] = new Vector3(pos.x - width, pos.y + height);
            Depress[2] = new Vector3(pos.x + width, pos.y + height);
            Depress[3] = new Vector3(pos.x + width, pos.y - height);
        }
        //计算高亮显示区域在画布中的范围
        CorpusFrenzyX = Vector2.Distance(NurseIfReckonLag(canvas, Depress[0]), NurseIfReckonLag(canvas, Depress[3])) / 2f;
        CorpusFrenzyY = Vector2.Distance(NurseIfReckonLag(canvas, Depress[0]), NurseIfReckonLag(canvas, Depress[1])) / 2f;
        //计算高亮显示区域的中心
        float x = Depress[0].x + ((Depress[3].x - Depress[0].x) / 2);
        float y = Depress[0].y + ((Depress[1].y - Depress[0].y) / 2);
        Vector3 centerWorld = new Vector3(x, y, 0);
        Vector2 Engulf= NurseIfReckonLag(canvas, centerWorld);
        //设置遮罩材质中的中心变量
        Vector4 centerMat = new Vector4(Engulf.x, Engulf.y, 0, 0);
        Randomly = GetComponent<Image>().material;
        Randomly.SetVector("_Center", centerMat);
        //计算当前高亮显示区域的半径
        RectTransform canRectTransform = canvas.transform as RectTransform;
        if (canRectTransform != null)
        {
            //获取画布区域的四个顶点
            canRectTransform.GetWorldCorners(Depress);
            //计算偏移初始值
            for (int i = 0; i < Depress.Length; i++)
            {
                if (i % 2 == 0)
                {
                    GravityFrenzyX = Mathf.Max(Vector3.Distance(NurseIfReckonLag(canvas, Depress[i]), Engulf), GravityFrenzyX);
                }
                else
                {
                    GravityFrenzyY = Mathf.Max(Vector3.Distance(NurseIfReckonLag(canvas, Depress[i]), Engulf), GravityFrenzyY);
                }
            }
        }
        //设置遮罩材质中当前偏移的变量
        Randomly.SetFloat("_SliderX", GravityFrenzyX);
        Randomly.SetFloat("_SliderY", GravityFrenzyY);
        Cash.transform.localScale = new Vector3(1, 1, 1);
        StartCoroutine(FundCash(Engulf));
    }

    private IEnumerator FundCash(Vector2 center)
    {
        Cash.SetActive(false);
        yield return new WaitForSeconds(MassifCope);
        
        Cash.transform.localPosition = center;
        CashAssistant();
        
        Cash.SetActive(true);
    }
    /// <summary>
    /// 收缩速度
    /// </summary>
    private float MassifIllinoisX= 0f;
    private float MassifIllinoisY= 0f;
    private void Update()
    {
        if (Randomly == null) return;

        GravityFrenzyX = CorpusFrenzyX;
        Randomly.SetFloat("_SliderX", GravityFrenzyX);
        GravityFrenzyY = CorpusFrenzyY;
        Randomly.SetFloat("_SliderY", GravityFrenzyY);
        //从当前偏移量到目标偏移量差值显示收缩动画
        //float valueX = Mathf.SmoothDamp(currentOffsetX, targetOffsetX, ref shrinkVelocityX, shrinkTime);
        //float valueY = Mathf.SmoothDamp(currentOffsetY, targetOffsetY, ref shrinkVelocityY, shrinkTime);
        //if (!Mathf.Approximately(valueX, currentOffsetX))
        //{
        //    currentOffsetX = valueX;
        //    material.SetFloat("_SliderX", currentOffsetX);
        //}
        //if (!Mathf.Approximately(valueY, currentOffsetY))
        //{
        //    currentOffsetY = valueY;
        //    material.SetFloat("_SliderY", currentOffsetY);
        //}


    }

    /// <summary>
    /// 世界坐标转换为画布坐标
    /// </summary>
    /// <param name="canvas">画布</param>
    /// <param name="world">世界坐标</param>
    /// <returns></returns>
    private Vector2 NurseIfReckonLag(Canvas canvas, Vector3 world)
    {
        Vector2 position;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(canvas.transform as RectTransform, world, canvas.GetComponent<Camera>(), out position);
        return position;
    }

    public void CashAssistant() 
    {
        
        var s = DOTween.Sequence();
        s.Append(Cash.transform.DOLocalMoveY(Cash.transform.localPosition.y + 10f, 0.5f));
        s.Append(Cash.transform.DOLocalMoveY(Cash.transform.localPosition.y, 0.5f));
        s.Join(Cash.transform.DOScaleY(1.1f, 0.125f));
        s.Join(Cash.transform.DOScaleX(0.9f, 0.125f).OnComplete(()=> 
        {
            Cash.transform.DOScaleY(0.9f, 0.125f);
            Cash.transform.DOScaleX(1.1f, 0.125f).OnComplete(()=> 
            {
                Cash.transform.DOScale(1f, 0.125f);
            });
        }));
        s.SetLoops(-1);
        s.SetId("NewUserHandAnimation");
    }

    public void OnDisable()
    {
        DOTween.Kill("NewUserHandAnimation");
    }
}
