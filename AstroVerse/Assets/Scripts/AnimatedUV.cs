using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class AnimatedUV : MonoBehaviour
{
    public float speedX = 0.08f;
    public float speedY = 0.15f;

    public Vector2 tiling = new Vector2(1f, 1f);

    private Material targetMaterial;
    private Vector2 offset;

    void Start()
    {
        targetMaterial = GetComponent<Renderer>().material;

        targetMaterial.SetTextureScale("_BaseMap", tiling);
        targetMaterial.SetTextureScale("_EmissionMap", tiling);
    }

    void Update()
    {
        offset.x = Mathf.Repeat(
            offset.x + speedX * Time.deltaTime, 1f);

        offset.y = Mathf.Repeat(
            offset.y + speedY * Time.deltaTime, 1f);

        targetMaterial.SetTextureOffset("_BaseMap", offset);
        targetMaterial.SetTextureOffset("_EmissionMap", offset);
    }
}