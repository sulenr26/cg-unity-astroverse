using UnityEngine;

public class MoonOrbit : MonoBehaviour
{
    public float orbitSpeed = 25f;

    void Update()
    {
        float angle = orbitSpeed * Time.deltaTime;

        Quaternion orbitRotation =
            Quaternion.AngleAxis(angle, Vector3.up);

        transform.localRotation =
            transform.localRotation * orbitRotation;
    }
}