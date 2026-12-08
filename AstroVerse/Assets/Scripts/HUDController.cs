using UnityEngine;
using TMPro;

public class HUDController : MonoBehaviour
{
    public TMP_Text crystalCountText;
    public TMP_Text missionCountText;
    public TMP_Text currentMissionText;

    public int totalCrystals = 8;
    public int totalMissions = 8;

    void Start()
    {
        UpdateCrystals(0);
        UpdateMissions(0);
        UpdateCurrentMission("Explore the Solar System");
    }

    public void UpdateCrystals(int count)
    {
        crystalCountText.text = count + " / " + totalCrystals;
    }

    public void UpdateMissions(int count)
    {
        missionCountText.text = count + " / " + totalMissions;
    }

    public void UpdateCurrentMission(string mission)
    {
        currentMissionText.text = mission;
    }
}