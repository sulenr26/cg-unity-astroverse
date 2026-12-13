using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

[RequireComponent(typeof(Camera))]
public class CameraProjectionSwitcher : MonoBehaviour
{
    private Camera playerCamera;

    [Header("Projection Settings")]
    public float perspectiveFOV = 60f;
    public float orthographicSize = 5f;

    [Header("HUD Connection")]
    public TMP_Text cameraModeText;

    void Start()
    {
        playerCamera = GetComponent<Camera>();

        playerCamera.orthographic = false;
        playerCamera.fieldOfView = perspectiveFOV;
        playerCamera.orthographicSize = orthographicSize;

        UpdateCameraModeText();
    }

    void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Time.timeScale == 0f)
            return;

        if (Cursor.lockState != CursorLockMode.Locked)
            return;

        if (Keyboard.current.pKey.wasPressedThisFrame)
        {
            playerCamera.orthographic =
                !playerCamera.orthographic;

            UpdateCameraModeText();

            if (playerCamera.orthographic)
            {
                Debug.Log("Orthographic Camera Mode");
            }
            else
            {
                Debug.Log("Perspective Camera Mode");
            }
        }
    }

    private void UpdateCameraModeText()
    {
        if (cameraModeText == null)
            return;

        if (playerCamera.orthographic)
        {
            cameraModeText.text = "P - ORTHOGRAPHIC";
        }
        else
        {
            cameraModeText.text = "P - PERSPECTIVE";
        }
    }
}