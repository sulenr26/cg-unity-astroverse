using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class ProceduralSciFiTexture : MonoBehaviour
{
    public int textureSize = 256;
    public int gridSpacing = 32;
    public int lineWidth = 2;

    public Color backgroundColor =
        new Color(0.025f, 0.04f, 0.08f);

    public Color gridColor =
        new Color(0f, 0.8f, 1f);

    private Texture2D generatedTexture;
    private Texture2D emissionTexture;
    private Material runtimeMaterial;

    void Start()
    {
        GenerateTexture();
    }

    void GenerateTexture()
    {
        generatedTexture = new Texture2D(
            textureSize, textureSize,
            TextureFormat.RGBA32, true);

        emissionTexture = new Texture2D(
            textureSize, textureSize,
            TextureFormat.RGBA32, true);

        generatedTexture.name = "SciFi Procedural Grid";
        emissionTexture.name = "SciFi Emission Grid";

        for (int y = 0; y < textureSize; y++)
        {
            for (int x = 0; x < textureSize; x++)
            {
                bool isGridLine =
                    x % gridSpacing < lineWidth ||
                    y % gridSpacing < lineWidth;

                generatedTexture.SetPixel(
                    x, y,
                    isGridLine ? gridColor : backgroundColor);

                emissionTexture.SetPixel(
                    x, y,
                    isGridLine ? gridColor : Color.black);
            }
        }

        generatedTexture.wrapMode = TextureWrapMode.Repeat;
        generatedTexture.filterMode = FilterMode.Trilinear;

        emissionTexture.wrapMode = TextureWrapMode.Repeat;
        emissionTexture.filterMode = FilterMode.Trilinear;

        generatedTexture.Apply(true);
        emissionTexture.Apply(true);

        runtimeMaterial = GetComponent<Renderer>().material;

        runtimeMaterial.SetTexture("_BaseMap", generatedTexture);
        runtimeMaterial.SetTexture("_EmissionMap", emissionTexture);

        runtimeMaterial.EnableKeyword("_EMISSION");
        runtimeMaterial.SetColor("_EmissionColor", Color.white * 2f);
    }

    void OnDestroy()
    {
        Destroy(generatedTexture);
        Destroy(emissionTexture);
        Destroy(runtimeMaterial);
    }
}