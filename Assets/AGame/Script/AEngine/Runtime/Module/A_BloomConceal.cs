using UnityEngine;
using System.Collections.Generic;
using Lofelt.NiceVibrations;

public class A_BloomConceal : MonoBehaviour
{
    public static A_BloomConceal Visually{ get; private set; }
[UnityEngine.Serialization.FormerlySerializedAs("DefaultButtonSound")]    
    public AudioClip ChimneyWalnutAlert;
[UnityEngine.Serialization.FormerlySerializedAs("DefaultBGM")]    public AudioClip ChimneyBGM;
[UnityEngine.Serialization.FormerlySerializedAs("Audios")]    public List<AudioClip> Advise= new List<AudioClip>();
    // 音乐音频源
    private AudioSource WeedyBloomOutput;
    // 音效音频源池
    private List<AudioSource> AlertBloomLineage= new List<AudioSource>();
[UnityEngine.Serialization.FormerlySerializedAs("SoundPoolSize")]    // 音效音频源数量
    public int AlertNoteGoal= 5;
[UnityEngine.Serialization.FormerlySerializedAs("isMusicOn")]
    // 音乐开关
    public bool IfWhichOn= true;
[UnityEngine.Serialization.FormerlySerializedAs("isSoundOn")]    // 音效开关
    public bool IfAlertBe= true;

    private void Awake()
    {
        Visually = this;

        IfWhichOn = PlayerPrefs.GetInt(ADerisive.ArchiveKey.BGMOutcome, 1) == 1;
        IfAlertBe = PlayerPrefs.GetInt(ADerisive.ArchiveKey.AlertOutcome, 1) == 1;

        // 初始化音乐音频源
        WeedyBloomOutput = gameObject.AddComponent<AudioSource>();
        WeedyBloomOutput.playOnAwake = false;
        WeedyBloomOutput.loop = true;

        // 初始化音效音频源池
        for (int i = 0; i < AlertNoteGoal; i++)
        {
            AudioSource SoundSource = gameObject.AddComponent<AudioSource>();
            SoundSource.playOnAwake = false;
            AlertBloomLineage.Add(SoundSource);
        }

        TeamBGM();
        
        var isShake = PlayerPrefs.GetInt(ADerisive.ArchiveKey.ReinforceOutcome, 1) == 1;
        // 切换震动状态
        HapticController.hapticsEnabled = isShake;
    }

    // 切换音乐开关状态
    public void RacialWhich()
    {
        IfWhichOn = !IfWhichOn;
        if (IfWhichOn)
        {
            if (WeedyBloomOutput.clip == null && ChimneyBGM != null)
                WeedyBloomOutput.clip = ChimneyBGM;
            if (WeedyBloomOutput.clip != null && !WeedyBloomOutput.isPlaying)
            {
                WeedyBloomOutput.Play();
            }
        }
        else
        {
            WeedyBloomOutput.Pause();
        }
    }

    // 切换音效开关状态
    public void RacialAlert()
    {
        IfAlertBe = !IfAlertBe;
    }

    // 播放音乐
    public void TeamWhich(string name, float volume = 1f)
    {
        if (!IfWhichOn) return;

        AudioClip musicClip = PutBloomTell(name);
        if (musicClip != null)
        {
            WeedyBloomOutput.clip = musicClip;
            WeedyBloomOutput.volume = volume;
            WeedyBloomOutput.Play();
        }
    }
    
    public void TeamBGM()
    {
        if (!IfWhichOn) return;

        if (ChimneyBGM != null)
        {
            WeedyBloomOutput.clip = ChimneyBGM;
            WeedyBloomOutput.volume = 1f;
            WeedyBloomOutput.Play();
        }
    }

    public void TeamChimneyWalnutAlert()
    {
        if (!IfAlertBe) return;

        AudioClip SoundClip = ChimneyWalnutAlert;
        if (SoundClip != null)
        {
            foreach (AudioSource SoundSource in AlertBloomLineage)
            {
                if (!SoundSource.isPlaying)
                {
                    SoundSource.clip = SoundClip;
                    SoundSource.volume = 1f;
                    SoundSource.Play();
                    return;
                }
            }
            // 如果所有音效源都在使用，可以动态创建新的音频源（这只是简单示例，实际可能需要更好的管理策略）
            AudioSource newSoundSource = gameObject.AddComponent<AudioSource>();
            newSoundSource.playOnAwake = false;
            AlertBloomLineage.Add(newSoundSource);
            newSoundSource.clip = SoundClip;
            newSoundSource.Play();
        }
    }

    // 播放音效
    public void TeamAlert(string name, float volume = 1f)
    {
        if (!IfAlertBe) return;

        AudioClip SoundClip = PutBloomTell(name);
        if (SoundClip != null)
        {
            foreach (AudioSource SoundSource in AlertBloomLineage)
            {
                if (!SoundSource.isPlaying)
                {
                    SoundSource.clip = SoundClip;
                    SoundSource.volume = volume;
                    SoundSource.Play();
                    return;
                }
            }
            // 如果所有音效源都在使用，可以动态创建新的音频源（这只是简单示例，实际可能需要更好的管理策略）
            AudioSource newSoundSource = gameObject.AddComponent<AudioSource>();
            newSoundSource.playOnAwake = false;
            AlertBloomLineage.Add(newSoundSource);
            newSoundSource.clip = SoundClip;
            newSoundSource.Play();
        }
    }

    private AudioClip PutBloomTell(string name)
    {
        foreach (var clip in Advise)
        {
            if (clip.name == name)
            {
                return clip;
            }
        }
        return null;
    }

    private void OnDestroy()
    {
        PlayerPrefs.SetInt(ADerisive.ArchiveKey.BGMOutcome, IfWhichOn ? 1 : 0);
        PlayerPrefs.SetInt(ADerisive.ArchiveKey.AlertOutcome, IfAlertBe ? 1 : 0);
    }
}