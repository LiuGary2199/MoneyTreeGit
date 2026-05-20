/***
 * 
 * AudioSource组件管理(音效，背景音乐除外)
 * 
 * **/
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class HurryGoldenGrape 
{
    //音乐的管理者
    private GameObject HurryDot;
    //音乐组件管理队列
    private List<AudioSource> HurryAuthorizeGrape;
    //音乐组件默认容器最大值  
    private int SeaAuger= 25;
    public HurryGoldenGrape(BongoDot audioMgr)
    {
        HurryDot = audioMgr.gameObject;
        ParkHurryGoldenGrape();
    }
  
    /// <summary>
    /// 初始化队列
    /// </summary>
    private void ParkHurryGoldenGrape()
    {
        HurryAuthorizeGrape = new List<AudioSource>();
        for(int i = 0; i < SeaAuger; i++)
        {
            AgeHurryGoldenSpyLikeDot();
        }
    }
    /// <summary>
    /// 给音乐的管理者添加音频组件，同时组件加入队列
    /// </summary>
    private AudioSource AgeHurryGoldenSpyLikeDot()
    {
        AudioSource audio = HurryDot.AddComponent<AudioSource>();
        HurryAuthorizeGrape.Add(audio);
        return audio;
    }
    /// <summary>
    /// 获取一个音频组件
    /// </summary>
    /// <param name="audioMgr"></param>
    /// <returns></returns>
    public AudioSource WebHurryAuthorize()
    {
        if (HurryAuthorizeGrape.Count > 0)
        {
            AudioSource audio = HurryAuthorizeGrape.Find(t => !t.isPlaying);
            if (audio)
            {
                HurryAuthorizeGrape.Remove(audio);
                return audio;
            }
            //队列中没有了，需额外添加
            return AgeHurryGoldenSpyLikeDot();
            //直接返回队列中存在的组件
            //return AudioComponentQueue.Dequeue();
        }
        else
        {
            //队列中没有了，需额外添加
            return  AgeHurryGoldenSpyLikeDot();
        }
    }
    /// <summary>
    /// 没有被使用的音频组件返回给队列
    /// </summary>
    /// <param name="audio"></param>
    public void DyTugHurryAuthorize(AudioSource audio)
    {
        if (HurryAuthorizeGrape.Contains(audio)) return;
        if (HurryAuthorizeGrape.Count >= SeaAuger)
        {
            GameObject.Destroy(audio);
            //Debug.Log("删除组件");
        }
        else
        {
            audio.clip = null;
            HurryAuthorizeGrape.Add(audio);
        }

        //Debug.Log("队列长度是" + AudioComponentQueue.Count);
    }
    
}
