using UnityEngine;

public class PlanetRotation : MonoBehaviour
{
    [Header("Rotation Settings")]
    public float rotationSpeed = 15f;
    public Vector3 rotationAxis = Vector3.up;

    void Update()
    {
        float angle = rotationSpeed * Time.deltaTime;

        Quaternion rotation = Quaternion.AngleAxis(
            angle,
            rotationAxis.normalized
        );

        transform.localRotation =
            transform.localRotation * rotation;
    }
}