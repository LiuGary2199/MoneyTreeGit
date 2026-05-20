/***
 * 
 * 音乐管理器
 * 
 * **/
using LitJson;
using Lofelt.NiceVibrations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Lofelt.NiceVibrations.HapticPatterns;

public class BongoDot : WingAdversity<BongoDot>
{
    //音频组件管理队列的对象
    private HurryGoldenGrape HurryGrape;
    // 用于播放背景音乐的音乐源
    private AudioSource m_UpBongo= null;
    //播放音效的音频组件管理列表
    private List<AudioSource> DripHurryGoldenWhom;
    //检查已经播放的音频组件列表中没有播放的组件的更新频率
    private float AlarmTinplate= 2f;
    //背景音乐开关
    private bool _IDBongoStarch;
    //音效开关
    private bool _SolderBongoStarch;
    //音乐音量
    private float _IDThrust= 1f;
    //音效音量
    private float _SolderThrust= 1f;
    //震动开关
    private bool _DepressStarch;
    string BGM_Risk= "";

    public Dictionary<string, AudioModel> HurryLumiereTour;

    // 控制背景音乐音量大小
    public float IDThrust    {
        get
        {
            return IDBongoStarch ? AgeThrust(BGM_Risk) : 0f;
        }
        set
        {
            _IDThrust = value;
            //背景音乐开的状态下，声音随控制调节
        }
    }

    //控制音效音量的大小
    public float SolderWonder    {
        get { return _SolderThrust; }
        set
        {
            _SolderThrust = value;
            LetWaxSolderThrust();
        }
    }
    //控制背景音乐开关
    public bool IDBongoStarch    {
        get
        {

            _IDBongoStarch = KindShipRespect.WebRape("_BgMusicSwitch");
            return _IDBongoStarch;
        }
        set
        {
            if (m_UpBongo)
            {
                _IDBongoStarch = value;
                KindShipRespect.LetRape("_BgMusicSwitch", _IDBongoStarch);
                m_UpBongo.volume = IDThrust;
            }
        }
    }
    //控制震动开关
    public bool DepressStarch    {
        get
        {
            _DepressStarch = KindShipRespect.WebRape("_VibrateSwitch");
            return _DepressStarch;
        }
        set
        {
            _DepressStarch = value;
            KindShipRespect.LetRape("_VibrateSwitch", _DepressStarch);
        }
    }
    public void setKitUntilCowCope()
    {
        m_UpBongo.volume = 0;
    }
    public void AndKitThinkerCowCope()
    {
        m_UpBongo.volume = IDThrust;
    }
    //控制音效开关
    public bool SolderBongoStarch    {
        get
        {
            _SolderBongoStarch = KindShipRespect.WebRape("_EffectMusicSwitch");
            return _SolderBongoStarch;
        }
        set
        {
            _SolderBongoStarch = value;
            KindShipRespect.LetRape("_EffectMusicSwitch", _SolderBongoStarch);

        }
    }
    public BongoDot()
    {
        DripHurryGoldenWhom = new List<AudioSource>();
    }
    protected override void Awake()
    {
        if (!PlayerPrefs.HasKey("first_music_setBool") || !KindShipRespect.WebRape("first_music_set"))
        {
            KindShipRespect.LetRape("first_music_set", true);
            KindShipRespect.LetRape("_BgMusicSwitch", true);
            KindShipRespect.LetRape("_EffectMusicSwitch", true);
            KindShipRespect.LetRape("_VibrateSwitch", true);
        }
        HurryGrape = new HurryGoldenGrape(this);

        TextAsset json = Resources.Load<TextAsset>("Audio/AudioInfo");
        HurryLumiereTour = JsonMapper.ToObject<Dictionary<string, AudioModel>>(json.text);
    }
    private void Start()
    {
        StartCoroutine(nameof(AlarmDyTugHurryAuthorize));
    }
    /// <summary>
    /// 定时检查没有使用的音频组件并回收
    /// </summary>
    /// <returns></returns>
    IEnumerator AlarmDyTugHurryAuthorize()
    {
        while (true)
        {
            //定时更新
            yield return new WaitForSeconds(AlarmTinplate);
            for (int i = 0; i < DripHurryGoldenWhom.Count; i++)
            {
                //防止数据越界
                if (i < DripHurryGoldenWhom.Count)
                {
                    //确保物体存在
                    if (DripHurryGoldenWhom[i])
                    {
                        //音频为空或者没有播放为返回队列条件
                        if ((DripHurryGoldenWhom[i].clip == null || !DripHurryGoldenWhom[i].isPlaying))
                        {
                            //返回队列
                            HurryGrape.DyTugHurryAuthorize(DripHurryGoldenWhom[i]);
                            //从播放列表中删除
                            DripHurryGoldenWhom.Remove(DripHurryGoldenWhom[i]);
                        }
                    }
                    else
                    {
                        //移除在队列中被销毁但是是在list中存在的垃圾数据
                        DripHurryGoldenWhom.Remove(DripHurryGoldenWhom[i]);
                    }
                }

            }
        }
    }
    /// <summary>
    /// 设置当前播放的所有音效的音量
    /// </summary>
    private void LetWaxSolderThrust()
    {
        for (int i = 0; i < DripHurryGoldenWhom.Count; i++)
        {
            if (DripHurryGoldenWhom[i] && DripHurryGoldenWhom[i].isPlaying)
            {
                DripHurryGoldenWhom[i].volume = _SolderBongoStarch ? _SolderThrust : 0f;
            }
        }
    }
    /// <summary>
    /// 播放背景音乐，传进一个音频剪辑的name
    /// </summary>
    /// <param name="bgName"></param>
    /// <param name="restart"></param>
    private void DripIDTint(object bgName, bool restart = false)
    {

        BGM_Risk = bgName.ToString();
        if (m_UpBongo == null)
        {
            //拿到一个音频组件  背景音乐组件在某一时间段唯一存在
            m_UpBongo = HurryGrape.WebHurryAuthorize();
            //开启循环
            m_UpBongo.loop = true;
            //开始播放
            m_UpBongo.playOnAwake = false;
            //加入播放列表
            //PlayAudioSourceList.Add(m_bgMusic);
        }

        if (!IDBongoStarch)
        {
            m_UpBongo.volume = 0;
        }

        //定义一个空的字符串
        string curBgName = string.Empty;
        //如果这个音乐源的音频剪辑不为空的话
        if (m_UpBongo.clip != null)
        {
            //得到这个音频剪辑的name
            curBgName = m_UpBongo.clip.name;
        }

        // 根据用户的音频片段名称, 找到AuioClip, 然后播放,
        //ResourcesMgr是提前定义好的查找音频剪辑对应路径的单例脚本，并动态加载出来
        AudioClip clip = Resources.Load<AudioClip>(HurryLumiereTour[BGM_Risk].filePath);
        //如果找到了，不为空
        if (clip != null)
        {
            //如果这个音频剪辑已经复制给类音频源，切正在播放，那么直接跳出
            if (clip.name == curBgName && !restart)
            {
                return;
            }
            //否则，把改音频剪辑赋值给音频源，然后播放
            m_UpBongo.clip = clip;
            m_UpBongo.volume = IDThrust;
            m_UpBongo.Play();
        }
        else
        {
            //没找到直接报错
            // 异常, 调用写日志的工具类.
            //UnityEngine.Debug.Log("没有找到音频片段");
            if (m_UpBongo.isPlaying)
            {
                m_UpBongo.Stop();
            }
            m_UpBongo.clip = null;
        }
    }
    /// <summary>
    /// 播放音效
    /// </summary>
    /// <param name="effectName"></param>
    /// <param name="defAudio"></param>
    /// <param name="volume"></param>
    private void DripSolderTint(object effectName, bool defAudio = true, float volume = 1f)
    {
        if (!SolderBongoStarch)
        {
            return;
        }
        //获取音频组件
        AudioSource m_effectMusic = HurryGrape.WebHurryAuthorize();
        if (m_effectMusic.isPlaying)
        {
            //Debug.Log("-------------------------------当前音效正在播放,直接返回");
            return;
        }
        ;
        m_effectMusic.loop = false;
        m_effectMusic.playOnAwake = false;
        m_effectMusic.volume = AgeThrust(effectName.ToString());
        //Debug.Log(m_effectMusic.volume);
        //根据查找路径加载对应的音频剪辑
        AudioClip clip = Resources.Load<AudioClip>(HurryLumiereTour[effectName.ToString()].filePath);
        //如果为空的话，直接报错，然后跳出
        if (clip == null)
        {
            //UnityEngine.Debug.Log("没有找到音效片段");
            //没加入播放列表直接返回给队列
            HurryGrape.DyTugHurryAuthorize(m_effectMusic);
            return;
        }
        m_effectMusic.clip = clip;
        //加入播放列表
        DripHurryGoldenWhom.Add(m_effectMusic);
        //否则，就是clip不为空的话，如果defAudio=true，直接播放
        if (defAudio)
        {
            m_effectMusic.PlayOneShot(clip, volume);
        }
        else
        {
            //指定点播放
            AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position, volume);
        }
    }

    //播放各种音频剪辑的调用方法，MusicType是提前写好的存放各种音乐名称的枚举类，便于外面直接调用
    public void DripID(BongoSkin.UIMusic bgName, bool restart = false)
    {
        DripIDTint(bgName, restart);
    }

    public void DripID(BongoSkin.SceneMusic bgName, bool restart = false)
    {
        DripIDTint(bgName, restart);
    }

    public void LetKitCuban(float speed)
    {
        if (m_UpBongo == null)
        {
            return;
        }
        m_UpBongo.pitch = speed;
    }

    //播放各种音频剪辑的调用方法，MusicType是提前写好的存放各种音乐名称的枚举类，便于外面直接调用
    public void DripSolder(BongoSkin.UIMusic effectName, bool defAudio = true, float volume = 1f)
    {
        DripSolderTint(effectName, defAudio, volume);
    }

    public void DripSolder(BongoSkin.SceneMusic effectName, bool defAudio = true, float volume = 1f)
    {
        DripSolderTint(effectName, defAudio, volume);
    }
    float AgeThrust(string name)
    {
        if (HurryLumiereTour == null)
        {
            TextAsset json = Resources.Load<TextAsset>("Audio/AudioInfo");
            HurryLumiereTour = JsonMapper.ToObject<Dictionary<string, AudioModel>>(json.text);
        }

        if (HurryLumiereTour.ContainsKey(name))
        {
            return (float)HurryLumiereTour[name].volume;

        }
        else
        {
            return 1;
        }
    }

    public void DripDepress(PresetType presetType)
    {
        if (!DepressStarch)
            return;

        HapticPatterns.PlayPreset(presetType);
    }

}