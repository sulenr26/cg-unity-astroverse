using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlanetInteraction : MonoBehaviour
{
    public float interactionDistance = 5f;
    public TMP_Text interactionText;

    public GameObject planetInfoPanel;
    public GameObject crosshair;

    public PlayerMovement playerMovement;
    public MouseLook mouseLook;

    [Header("Planet Information UI")]
    public TMP_Text planetNameText;
    public TMP_Text planetTypeText;
    public TMP_Text planetStatsText;
    public TMP_Text planetDescriptionText;

    [Header("3D Planet Preview")]
    public MeshRenderer previewPlanetRenderer;
    public GameObject previewSaturnRing;

    private bool isPanelOpen = false;
    private PlanetData selectedPlanet;

    [Header("Mission System")]
    public MissionManager missionManager;

    private AstronautCameraController cameraController;

    void Start()
    {
        interactionText.gameObject.SetActive(false);
        planetInfoPanel.SetActive(false);

        if (previewSaturnRing != null)
        {
            previewSaturnRing.SetActive(false);
        }

        if (playerMovement != null)
        {
            cameraController =
                playerMovement.GetComponent<AstronautCameraController>();
        }
    }

    void Update()
    {
        if (isPanelOpen || Time.timeScale == 0)
            return;

        selectedPlanet = null;

        bool isThirdPerson =
            cameraController != null &&
            cameraController.IsThirdPerson;

        if (!isThirdPerson)
        {
            RaycastHit hit;

            if (Physics.Raycast(
                transform.position,
                transform.forward,
                out hit,
                interactionDistance))
            {
                if (hit.collider.CompareTag("Planet"))
                {
                    selectedPlanet =
                        hit.collider.GetComponentInParent<PlanetData>();
                }
            }
        }
        else
        {
            float rayDistance = interactionDistance +
                Vector3.Distance(
                    transform.position,
                    playerMovement.transform.position);

            RaycastHit[] hits = Physics.RaycastAll(
                transform.position,
                transform.forward,
                rayDistance);

            System.Array.Sort(hits,
                (a, b) => a.distance.CompareTo(b.distance));

            foreach (RaycastHit hit in hits)
            {
                if (hit.transform.IsChildOf(
                    playerMovement.transform))
                {
                    continue;
                }

                if (!hit.collider.CompareTag("Planet"))
                    break;

                if (Vector3.Distance(
                    playerMovement.transform.position,
                    hit.point) > interactionDistance)
                {
                    break;
                }

                selectedPlanet =
                    hit.collider.GetComponentInParent<PlanetData>();

                break;
            }
        }

        if (selectedPlanet != null)
        {
            interactionText.gameObject.SetActive(true);

            if (Keyboard.current != null &&
                Keyboard.current.eKey.wasPressedThisFrame)
            {
                OpenPanel();
            }
        }
        else
        {
            interactionText.gameObject.SetActive(false);
        }
    }

    public void OpenPanel()
    {
        if (selectedPlanet == null)
            return;

        planetNameText.text = selectedPlanet.planetName;
        planetTypeText.text = selectedPlanet.planetType;

        planetStatsText.text =
            "Distance from Sun: " +
            selectedPlanet.distanceFromSun + "\n" +
            "Diameter: " +
            selectedPlanet.diameter + "\n" +
            "Temperature: " +
            selectedPlanet.temperature + "\n" +
            "Gravity: " +
            selectedPlanet.gravity + "\n" +
            "Orbital Period: " +
            selectedPlanet.orbitalPeriod + "\n" +
            "Rotation Period: " +
            selectedPlanet.rotationPeriod;

        planetDescriptionText.text =
            selectedPlanet.description;

        if (selectedPlanet.planetMaterial != null)
        {
            previewPlanetRenderer.sharedMaterial =
                selectedPlanet.planetMaterial;
        }

        if (previewSaturnRing != null)
        {
            previewSaturnRing.SetActive(
                selectedPlanet.planetName == "SATURN");
        }

        isPanelOpen = true;

        planetInfoPanel.SetActive(true);
        interactionText.gameObject.SetActive(false);
        crosshair.SetActive(false);

        playerMovement.enabled = false;
        mouseLook.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void StartSelectedMission()
    {
        if (selectedPlanet == null || missionManager == null)
            return;

        if (missionManager.StartMission(
            selectedPlanet.planetName))
        {
            ClosePanel();
        }
    }

    public void ClosePanel()
    {
        isPanelOpen = false;

        planetInfoPanel
            .GetComponent<PlanetPanelAnimation>()
            .HidePanel();

        crosshair.SetActive(true);

        playerMovement.enabled = true;
        mouseLook.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}