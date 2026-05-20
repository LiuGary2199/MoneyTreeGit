using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.UI;

public class MoodBrine : TintUIAware
{
[UnityEngine.Serialization.FormerlySerializedAs("BuffBtn_Click")]    public Button MoodSod_Skill;
[UnityEngine.Serialization.FormerlySerializedAs("BuffBtn_Idle")]    public Button MoodSod_Loam;
[UnityEngine.Serialization.FormerlySerializedAs("BuffBtn_Fever")]    //public Button BuffBtn_Offline;
    public Button MoodSod_Attic;
[UnityEngine.Serialization.FormerlySerializedAs("BuffBtn_DropItem")]    public Button MoodSod_ClawLift;
[UnityEngine.Serialization.FormerlySerializedAs("CloseBtn")]    public Button UntilSod;

    void Start()
    {
        MoodSod_Skill.onClick.AddListener(() => OnClickBuffBtn("Click"));
        MoodSod_Loam.onClick.AddListener(() => OnClickBuffBtn("Idle"));
        //BuffBtn_Offline.onClick.AddListener(() => OnClickBuffBtn("Offline"));
        MoodSod_Attic.onClick.AddListener(() => OnClickBuffBtn("Fever"));
        MoodSod_ClawLift.onClick.AddListener(() => OnClickBuffBtn("DropItem"));
        UntilSod.onClick.AddListener(() => UntilUIBust(nameof(MoodBrine)));
    }

    void OnClickBuffBtn(string BuffName)
    {
        ADRespect.Opposite.JustNephewAdorn((ok) =>
        {
            if (ok)
            {
                GateBrine.Instance.LetMood(BuffName);
                GateBrine.Instance.HarlemBrineLag();
                UntilUIBust(nameof(MoodBrine));

                if (BuffName == "Click")
                    PalmMusicTedium.WebOpposite().GillMusic("1014");
                else if (BuffName == "Idle")
                    PalmMusicTedium.WebOpposite().GillMusic("1013");
                else if (BuffName == "Fever")
                    PalmMusicTedium.WebOpposite().GillMusic("1015");
                else if (BuffName == "DropItem")
                    PalmMusicTedium.WebOpposite().GillMusic("1016");
            }
        }, WebMusicQuina(BuffName));
    }

     string WebMusicQuina(string BuffName)
    {
        if (BuffName == "Click")
            return "8";
        else if (BuffName == "Idle")
            return "7";
        else if (BuffName == "Fever")
            return "9";
        else if (BuffName == "DropItem")
            return "10";
        else
            return "0";
    }
}
