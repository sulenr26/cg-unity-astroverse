using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class BezierEnergyPath : MonoBehaviour
{
    public Vector3 point0 = new Vector3(0, 0, -10);
    public Vector3 point1 = new Vector3(-3, 0, -5);
    public Vector3 point2 = new Vector3(3, 0, 0);
    public Vector3 point3 = new Vector3(0, 0, 5);

    public int segments = 100;
    public float lineWidth = 0.08f;

    private LineRenderer line;

    void Start()
    {
        line = GetComponent<LineRenderer>();

        line.useWorldSpace = false;
        line.positionCount = segments + 1;
        line.startWidth = lineWidth;
        line.endWidth = lineWidth;

        for (int i = 0; i <= segments; i++)
        {
            float t = (float)i / segments;
            line.SetPosition(i, CalculateBezier(t));
        }
    }

    Vector3 CalculateBezier(float t)
    {
        float u = 1f - t;

        return u * u * u * point0
             + 3f * u * u * t * point1
             + 3f * u * t * t * point2
             + t * t * t * point3;
    }
}