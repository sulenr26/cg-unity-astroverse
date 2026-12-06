using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlanetInteraction : MonoBehaviour
{
    public float interactionDistance = 5f;
    public TMP_Text interactionText;

    void Start()
    {
        interactionText.gameObject.SetActive(false);
    }

    void Update()
    {
        RaycastHit hit;

        if (Physics.Raycast(transform.position,
            transform.forward, out hit, interactionDistance))
        {
            if (hit.collider.CompareTag("Planet"))
            {
                interactionText.gameObject.SetActive(true);

                if (Keyboard.current != null &&
                    Keyboard.current.eKey.wasPressedThisFrame)
                {
                    Debug.Log("Interacting with: " +
                        hit.collider.gameObject.name);
                }

                return;
            }
        }

        interactionText.gameObject.SetActive(false);
    }
}