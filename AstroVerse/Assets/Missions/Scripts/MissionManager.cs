using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class MissionManager : MonoBehaviour
{
    [Header("HUD Connection")]
    public HUDController hudController;

    [Header("Mission Progress")]
    public string currentMission = "";
    public int energyCrystals = 0;
    public int missionsCompleted = 0;

    private HashSet<string> completedMissions =
        new HashSet<string>();

    public bool IsPlanetCompleted(string planetName)
    {
        foreach (string name in completedMissions)
            if (string.Equals(name.Trim(), planetName.Trim(), System.StringComparison.OrdinalIgnoreCase)) return true;
        return false;
    }

    public bool StartMission(string planetName)
    {
        if (string.IsNullOrWhiteSpace(planetName))
        {
            return false;
        }

        if (IsPlanetCompleted(planetName))
        {
            Debug.Log("Mission already completed!");
            return false;
        }

        if (!string.IsNullOrEmpty(currentMission))
        {
            Debug.Log("Another mission is active!");
            return false;
        }

        currentMission = planetName;

        if (hudController != null)
        {
            hudController.UpdateCurrentMission(
                planetName + " Mission"
            );
        }

        Debug.Log("Mission started: " + planetName);

        return true;
    }

    public void CompleteMission()
    {
        if (string.IsNullOrEmpty(currentMission))
        {
            return;
        }

        if (completedMissions.Add(currentMission))
        {
            missionsCompleted++;
            energyCrystals++;

            Debug.Log("Mission completed: " + currentMission);
            Debug.Log("Energy Crystals: " + energyCrystals);
            Debug.Log("Missions Completed: " + missionsCompleted);
        }

        currentMission = "";

        if (hudController != null)
        {
            hudController.UpdateCrystals(energyCrystals);
            hudController.UpdateMissions(missionsCompleted);

            if (missionsCompleted == 8)
            {
                hudController.UpdateCurrentMission(
                    "All missions completed!"
                );
            }
            else
            {
                hudController.UpdateCurrentMission(
                    "Explore the Solar System"
                );
            }
        }

        if (missionsCompleted == 8 && energyCrystals == 8)
        {
            Debug.Log("All missions completed!");

            Invoke(nameof(OpenVictoryScreen), 2f);
        }
    }

    private void OpenVictoryScreen()
    {
        SceneManager.LoadScene("VictoryScreen");
    }
}