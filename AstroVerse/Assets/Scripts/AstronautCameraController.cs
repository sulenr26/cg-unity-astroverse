using UnityEngine;
using UnityEngine.InputSystem;

public class AstronautCameraController : MonoBehaviour
{
    public Camera playerCamera;
    public Animator astronautAnimator;

    public float cameraDistance = 4.5f;
    public float runSpeedThreshold = 4.5f;

    private bool thirdPerson = true;

    public bool IsThirdPerson => thirdPerson;

    private Vector3 firstPersonPosition;
    private Vector3 previousPosition;
    private Renderer[] astronautRenderers;

    void Start()
    {
        firstPersonPosition = playerCamera.transform.localPosition;
        previousPosition = transform.position;

        astronautRenderers =
            astronautAnimator.GetComponentsInChildren<Renderer>();

        SetAstronautVisible(thirdPerson);
    }

    void Update()
    {
        if (Time.deltaTime <= 0)
            return;

        if (Keyboard.current != null &&
            Keyboard.current.vKey.wasPressedThisFrame &&
            Cursor.lockState == CursorLockMode.Locked)
        {
            thirdPerson = !thirdPerson;
        }

        Vector3 movement = transform.position - previousPosition;
        movement.y = 0;

        float speed = movement.magnitude / Time.deltaTime;

        float blend = speed < 0.05f ? 0f :
                      speed < runSpeedThreshold ? 0.5f : 1f;

        astronautAnimator.SetFloat(
            "Blend", blend, 0.15f, Time.deltaTime);

        previousPosition = transform.position;
    }

    void LateUpdate()
    {
        Transform cam = playerCamera.transform;
        cam.localPosition = firstPersonPosition;

        if (!thirdPerson)
        {
            SetAstronautVisible(false);
            return;
        }

        Vector3 origin = cam.position;

        Vector3 offset =
            -cam.forward * cameraDistance
            + cam.right * 0.9f
            + Vector3.up * 0.6f;

        Vector3 direction = offset.normalized;
        float distance = offset.magnitude;

        foreach (RaycastHit hit in Physics.SphereCastAll(
            origin,
            0.15f,
            direction,
            offset.magnitude,
            ~0,
            QueryTriggerInteraction.Ignore))
        {
            if (!hit.transform.IsChildOf(transform))
            {
                distance = Mathf.Min(
                    distance,
                    Mathf.Max(0f, hit.distance - 0.1f));
            }
        }

        cam.position = origin + direction * distance;

        SetAstronautVisible(distance > 0.8f);
    }

    void SetAstronautVisible(bool visible)
    {
        foreach (Renderer renderer in astronautRenderers)
        {
            renderer.enabled = visible;
        }
    }
}