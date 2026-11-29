using TMPro;
using UnityEngine;

public class MissionUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI missionText;

    private void Start()
    {
        MissionManager.Instance.OnChanged += Refresh;
        Refresh();
    }

    private void Refresh()
    {
        MissionManager mm = MissionManager.Instance;
        Mission m = mm.Current;
        if (m == null)
        {
            missionText.text = "";
            return;
        }

        string text = "<b>미션 " + (mm.Index + 1) + " / " + mm.Count + "  " + m.title + "</b>\n";

        for (int i = 0; i < m.objectives.Length; i++)
        {
            Objective obj = m.objectives[i];

            if (obj.done)
            {
                text += "<s><color=#8b9bb4>" + obj.text + "</color></s>\n";
            }
            else if (mm.IsActive(m, i))
            {
                text += "- " + obj.text;
                if (obj.required > 1) text += "  <color=#fdbe53>" + obj.current + "/" + obj.required + "</color>";
                text += "\n";
            }
        }

        missionText.text = text;
    }
}
