using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Networking;
using System;
public class PalmMusicTedium : WingAdversity<PalmMusicTedium>
{
    public string version = "1.2";
    public string GateSled= RatHuskDot.instance.GateSled;
    //channel
#if UNITY_IOS
    private string Serrate= "AppStore";
#elif UNITY_ANDROID
    private string Channel = "GooglePlay";
#else
    private string Channel = "GooglePlay";
#endif


    private void OnApplicationPause(bool pause)
    {
        PalmMusicTedium.WebOpposite().LienGateAmniotic();
    }

    public Text Wash;

    protected override void Awake()
    {
        base.Awake();

        version = Application.version;
        StartCoroutine(nameof(WaleIndulge));
    }
    IEnumerator WaleIndulge()
    {
        while (true)
        {
            yield return new WaitForSeconds(120f);
            PalmMusicTedium.WebOpposite().LienGateAmniotic();
        }
    }
    private void Start()
    {
        if (KindShipRespect.WebMan("event_day") != DateTime.Now.Day && KindShipRespect.WebNumber("user_servers_id").Length != 0)
        {
            KindShipRespect.LetMan("event_day", DateTime.Now.Day);
        }
    }
    public void GillAxRushMusic(string event_id)
    {
        GillMusic(event_id);
    }
    public void LienGateAmniotic(List<string> valueList = null)
    {
        if (KindShipRespect.WebRarity(CTycoon.No_MotivationJumpRoad) == 0)
        {
            KindShipRespect.LetRarity(CTycoon.No_MotivationJumpRoad, KindShipRespect.WebRarity(CTycoon.No_JumpRoad));
        }
        if (KindShipRespect.WebRarity(CTycoon.No_MotivationPride) == 0)
        {
            KindShipRespect.LetRarity(CTycoon.No_MotivationPride, KindShipRespect.WebRarity(CTycoon.No_Pride));
        }
        if (valueList == null)
        {
            valueList = new List<string>() {
                PlayerPrefs.GetInt("TreeLevel", 0).ToString(),
                PlayerPrefs.GetFloat("HistoryTreeMoney", 0).ToString("F2"),
                PlayerPrefs.GetInt("HistoryFever", 0).ToString(),
                PlayerPrefs.GetInt("ClickLevel", 0).ToString(),
                PlayerPrefs.GetInt("IdleLevel", 0).ToString(),
                PlayerPrefs.GetInt("IdleMaxLevel", 0).ToString()
            };
        }

        if (KindShipRespect.WebNumber(CTycoon.No_GuildRecallUp) == null)
        {
            return;
        }
        WWWForm wwwForm = new WWWForm();
        wwwForm.AddField("gameCode", GateSled);
        wwwForm.AddField("userId", KindShipRespect.WebNumber(CTycoon.No_GuildRecallUp));

        wwwForm.AddField("gameVersion", version);

        wwwForm.AddField("channel", Serrate);

        for (int i = 0; i < valueList.Count; i++)
        {
            wwwForm.AddField("resource" + (i + 1), valueList[i]);
        }



        StartCoroutine(GillPalm(RatHuskDot.instance.TintSow + "/api/client/game_progress", wwwForm,
        (error) =>
        {
            Debug.Log(error);
        },
        (message) =>
        {
            Debug.Log(message);
        }));
    }
    public void GillMusic(string event_id, string p1 = null, string p2 = null, string p3 = null)
    {
        if (Wash != null)
        {
            if (int.Parse(event_id) < 9100 && int.Parse(event_id) >= 9000)
            {
                if (p1 == null)
                {
                    p1 = "";
                }
                Wash.text += "\n" + DateTime.Now.ToString() + "id:" + event_id + "  p1:" + p1;
            }
        }
        if (KindShipRespect.WebNumber(CTycoon.No_GuildRecallUp) == null)
        {
            RatHuskDot.instance.Humid();
            return;
        }
        WWWForm wwwForm = new WWWForm();
        wwwForm.AddField("gameCode", GateSled);
        wwwForm.AddField("userId", KindShipRespect.WebNumber(CTycoon.No_GuildRecallUp));
        //Debug.Log("userId:" + KindShipRespect.GetString(CTycoon.sv_LocalServerId));
        wwwForm.AddField("version", version);
        //Debug.Log("version:" + version);
        wwwForm.AddField("channel", Serrate);
        //Debug.Log("channel:" + channal);
        wwwForm.AddField("operateId", event_id);
        //Debug.Log("operateId:" + event_id);


        if (p1 != null)
        {
            wwwForm.AddField("params1", p1);
        }
        if (p2 != null)
        {
            wwwForm.AddField("params2", p2);
        }
        if (p3 != null)
        {
            wwwForm.AddField("params3", p3);
        }
        StartCoroutine(GillPalm(RatHuskDot.instance.TintSow + "/api/client/log", wwwForm,
        (error) =>
        {
            Debug.Log(error);
        },
        (message) =>
        {
            //Debug.Log(message);
        }));
    }
    IEnumerator GillPalm(string _url, WWWForm wwwForm, Action<string> fail, Action<string> success)
    {
        //Debug.Log(SerializeDictionaryToJsonString(dic));
        using UnityWebRequest request = UnityWebRequest.Post(_url, wwwForm);
        yield return request.SendWebRequest();
        if (request.isNetworkError || request.isNetworkError)
        {
            fail(request.error);
            FunBurgher();
            request.Dispose();
        }
        else
        {
            success(request.downloadHandler.text);
            FunBurgher();
            request.Dispose();
        }
    }
    private void FunBurgher()
    {
        StopCoroutine(nameof(GillPalm));
    }


}