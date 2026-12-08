using UnityEngine;

public class PlanetData : MonoBehaviour
{
    [Header("Planet Identity")]
    public string planetName;
    public string planetType;

    [Header("Planet Statistics")]
    public string distanceFromSun;
    public string diameter;
    public string temperature;
    public string gravity;
    public string orbitalPeriod;
    public string rotationPeriod;

    [Header("Planet Description")]
    [TextArea(3, 6)]
    public string description;

    [Header("Planet Appearance")]
    public Material planetMaterial;
}