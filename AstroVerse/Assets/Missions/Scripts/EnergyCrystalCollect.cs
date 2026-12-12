using UnityEngine;
using System;

public class EnergyCrystalCollect : MonoBehaviour
{
    public MissionManager missionManager;
    public string planetName = "EARTH";

    private bool collected = false;

    private MeshRenderer crystalRenderer;
    private Collider crystalCollider;
    private ParticleSystem crystalParticles;

    private void Awake()
    {
        crystalRenderer = GetComponent<MeshRenderer>();
        crystalCollider = GetComponent<Collider>();
        crystalParticles = GetComponentInChildren<ParticleSystem>();

        SetCrystalVisible(false);
    }

    private void Update()
    {
        if (missionManager == null)
            return;

        bool isActiveMission = string.Equals(
            missionManager.currentMission.Trim(),
            planetName.Trim(),
            StringComparison.OrdinalIgnoreCase
        );

        SetCrystalVisible(isActiveMission && !collected);
    }

    private void SetCrystalVisible(bool visible)
    {
        if (crystalRenderer != null)
            crystalRenderer.enabled = visible;

        if (crystalCollider != null)
            crystalCollider.enabled = visible;

        if (crystalParticles != null)
        {
            if (visible && !crystalParticles.isPlaying)
            {
                crystalParticles.Play();
            }
            else if (!visible && crystalParticles.isPlaying)
            {
                crystalParticles.Stop(
                    true,
                    ParticleSystemStopBehavior.StopEmittingAndClear
                );
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (collected)
            return;

        if (!other.CompareTag("Player"))
            return;

        if (missionManager == null)
            return;

        if (!string.Equals(
            missionManager.currentMission.Trim(),
            planetName.Trim(),
            StringComparison.OrdinalIgnoreCase))
            return;

        collected = true;

        missionManager.CompleteMission();

        SetCrystalVisible(false);

        Debug.Log(planetName + " crystal collected!");
    }
}