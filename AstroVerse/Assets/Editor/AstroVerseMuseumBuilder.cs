using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

public static class AstroVerseMuseumBuilder
{
    private static Transform root;

    private static Material metal;
    private static Material darkMetal;
    private static Material cyan;
    private static Material purple;

    private const string Folder =
        "Assets/Materials/GeneratedInterior";

    [MenuItem("AstroVerse/Build Museum Interior")]
    public static void BuildMuseum()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogWarning("Exit Play Mode first.");
            return;
        }

        if (SceneManager.GetActiveScene().name != "Museum")
        {
            Debug.LogWarning("Open the Museum scene first.");
            return;
        }

        if (!EditorUtility.DisplayDialog(
            "AstroVerse Interior",
            "Generate museum decorations?",
            "Build", "Cancel"))
            return;

        GameObject old =
            GameObject.Find("AstroVerse_Interior");

        if (old != null)
            Undo.DestroyObjectImmediate(old);

        if (!AssetDatabase.IsValidFolder(Folder))
        {
            AssetDatabase.CreateFolder(
                "Assets/Materials",
                "GeneratedInterior");
        }

        metal = CreateMaterial(
            "Interior_Metal",
            new Color(0.18f, 0.23f, 0.30f),
            0.8f, 0.65f, Color.black, 0);

        darkMetal = CreateMaterial(
            "Interior_DarkMetal",
            new Color(0.045f, 0.065f, 0.10f),
            0.7f, 0.55f, Color.black, 0);

        cyan = CreateMaterial(
            "Interior_NeonCyan",
            new Color(0, 0.8f, 1),
            0.2f, 0.6f,
            new Color(0, 0.8f, 1), 3);

        purple = CreateMaterial(
            "Interior_NeonPurple",
            new Color(0.5f, 0.1f, 1),
            0.2f, 0.6f,
            new Color(0.5f, 0.1f, 1), 2);

        GameObject container =
            new GameObject("AstroVerse_Interior");

        Undo.RegisterCreatedObjectUndo(
            container, "Create Museum Interior");

        root = container.transform;

        BuildCeiling();
        BuildFloor();
        BuildEntrance();
        BuildPlanetDetails();
        BuildHologramStand();

        AssetDatabase.SaveAssets();

        EditorSceneManager.MarkSceneDirty(
            SceneManager.GetActiveScene());

        Selection.activeGameObject = container;

        Debug.Log("AstroVerse interior generated successfully.");
    }

    private static Material CreateMaterial(
        string name,
        Color color,
        float metallic,
        float smoothness,
        Color emission,
        float intensity)
    {
        string path = Folder + "/" + name + ".mat";

        Material mat =
            AssetDatabase.LoadAssetAtPath<Material>(path);

        if (mat == null)
        {
            mat = new Material(
                Shader.Find("Universal Render Pipeline/Lit"));

            AssetDatabase.CreateAsset(mat, path);
        }

        mat.SetColor("_BaseColor", color);
        mat.SetFloat("_Metallic", metallic);
        mat.SetFloat("_Smoothness", smoothness);

        if (intensity > 0)
        {
            mat.EnableKeyword("_EMISSION");

            mat.SetColor(
                "_EmissionColor",
                emission * intensity);
        }

        EditorUtility.SetDirty(mat);
        return mat;
    }

    private static GameObject Shape(
        string name,
        PrimitiveType type,
        Vector3 position,
        Vector3 scale,
        Material material,
        Transform parent)
    {
        GameObject obj =
            GameObject.CreatePrimitive(type);

        obj.name = name;
        obj.transform.SetParent(parent, false);
        obj.transform.localPosition = position;
        obj.transform.localScale = scale;

        obj.GetComponent<Renderer>().sharedMaterial =
            material;

        Collider col = obj.GetComponent<Collider>();

        if (col != null)
            Object.DestroyImmediate(col);

        return obj;
    }

    private static void Cube(
        string name,
        Vector3 position,
        Vector3 scale,
        Material material)
    {
        Shape(name, PrimitiveType.Cube,
            position, scale, material, root);
    }

    private static void BuildCeiling()
    {
        for (int x = -12; x <= 12; x += 8)
        {
            Cube("Ceiling_Beam",
                new Vector3(x, 7.65f, -6),
                new Vector3(0.65f, 0.35f, 24),
                metal);

            Cube("Ceiling_Neon",
                new Vector3(x, 7.44f, -6),
                new Vector3(0.12f, 0.06f, 23),
                cyan);
        }
    }

    private static void BuildFloor()
    {
        for (int side = -1; side <= 1; side += 2)
        {
            Cube("Floor_Metal_Trim",
                new Vector3(17.5f * side, 0.035f, -6),
                new Vector3(0.5f, 0.06f, 24),
                darkMetal);

            Cube("Floor_Neon_Trim",
                new Vector3(17.5f * side, 0.075f, -6),
                new Vector3(0.08f, 0.025f, 24),
                cyan);
        }
    }

    private static void BuildEntrance()
    {
        for (int side = -1; side <= 1; side += 2)
        {
            Cube("Entrance_Pillar",
                new Vector3(3.2f * side, 2, -19.3f),
                new Vector3(0.4f, 4, 0.6f),
                metal);

            Cube("Entrance_Neon",
                new Vector3(3.2f * side, 2, -18.97f),
                new Vector3(0.08f, 3.7f, 0.05f),
                cyan);
        }

        Cube("Entrance_Header",
            new Vector3(0, 4.2f, -19.3f),
            new Vector3(6.8f, 0.4f, 0.6f),
            darkMetal);

        Cube("Entrance_Header_Neon",
            new Vector3(0, 4.2f, -18.97f),
            new Vector3(6.2f, 0.08f, 0.05f),
            cyan);
    }

    private static void BuildPlanetDetails()
    {
        string[] planets =
        {
            "Mercury", "Venus", "Earth", "Mars",
            "Jupiter", "Saturn", "Uranus", "Neptune"
        };

        foreach (string planet in planets)
        {
            GameObject platform =
                GameObject.Find(planet + "_Platform");

            if (platform == null)
                continue;

            Renderer renderer =
                platform.GetComponent<Renderer>();

            if (renderer == null)
                continue;

            Bounds b = renderer.bounds;

            float diameter =
                Mathf.Max(b.size.x, b.size.z);

            Vector3 center = b.center;

            Shape(planet + "_MetalBase",
                PrimitiveType.Cylinder,
                new Vector3(center.x,
                    b.min.y + 0.10f, center.z),
                new Vector3(diameter + 0.20f,
                    0.08f, diameter + 0.20f),
                darkMetal, root);

            Shape(planet + "_NeonBase",
                PrimitiveType.Cylinder,
                new Vector3(center.x,
                    b.min.y + 0.23f, center.z),
                new Vector3(diameter + 0.24f,
                    0.025f, diameter + 0.24f),
                cyan, root);
        }
    }

    private static void BuildHologramStand()
    {
        GameObject hologram =
            GameObject.Find("Hologram_Display");

        if (hologram == null)
            return;

        Vector3 p = hologram.transform.position;

        Shape("Hologram_Base",
            PrimitiveType.Cylinder,
            new Vector3(p.x, 0.15f, p.z),
            new Vector3(2.8f, 0.15f, 2.8f),
            darkMetal, root);

        Shape("Hologram_Neon",
            PrimitiveType.Cylinder,
            new Vector3(p.x, 0.33f, p.z),
            new Vector3(2.6f, 0.025f, 2.6f),
            purple, root);

        Shape("Hologram_Projector",
            PrimitiveType.Cylinder,
            new Vector3(p.x, 0.55f, p.z),
            new Vector3(1.6f, 0.20f, 1.6f),
            metal, root);
    }
}