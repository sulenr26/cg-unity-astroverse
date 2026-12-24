using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

public static class AstroVersePlanetBuilder
{
    private const string Folder =
        "Assets/Materials/PlanetWorld";

    private static readonly string[] Planets =
    {
        "Mercury", "Venus", "Earth", "Mars",
        "Jupiter", "Saturn", "Uranus", "Neptune"
    };

    private static readonly Color[] Colors =
    {
        new Color(0.35f, 0.32f, 0.30f),
        new Color(0.65f, 0.38f, 0.08f),
        new Color(0.12f, 0.38f, 0.18f),
        new Color(0.55f, 0.18f, 0.08f),
        new Color(0.58f, 0.35f, 0.20f),
        new Color(0.65f, 0.52f, 0.28f),
        new Color(0.20f, 0.65f, 0.75f),
        new Color(0.08f, 0.22f, 0.65f)
    };

    [MenuItem("AstroVerse/Upgrade Planet World")]
    public static void UpgradeWorld()
    {
        if (Application.isPlaying)
        {
            Debug.LogWarning("Exit Play Mode first.");
            return;
        }

        Scene scene = SceneManager.GetActiveScene();

        if (scene.name != "Museum")
        {
            Debug.LogWarning("Open the Museum scene.");
            return;
        }

        if (GameObject.Find("AstroVerse_NaturalWorld"))
        {
            Debug.LogWarning("Natural world already exists.");
            return;
        }

        if (!EditorUtility.DisplayDialog(
            "AstroVerse",
            "Upgrade the existing planet world?",
            "Upgrade", "Cancel"))
            return;

        if (!AssetDatabase.IsValidFolder(Folder))
        {
            AssetDatabase.CreateFolder(
                "Assets/Materials", "PlanetWorld");
        }

        Undo.IncrementCurrentGroup();

        int undoGroup = Undo.GetCurrentGroup();

        Undo.SetCurrentGroupName("Upgrade Planet World");

        CleanOldDecorations(scene);

        GameObject world = new GameObject(
            "AstroVerse_NaturalWorld");

        Undo.RegisterCreatedObjectUndo(
            world, "Create Natural World");

        Random.State oldState = Random.state;

        Random.InitState(42);

        for (int i = 0; i < Planets.Length; i++)
        {
            BuildPlanetZone(
                Planets[i],
                Colors[i],
                i,
                world.transform);
        }

        Random.state = oldState;

        OrganizeTechnology(world.transform);

        AssetDatabase.SaveAssets();

        EditorSceneManager.MarkSceneDirty(scene);

        Undo.CollapseUndoOperations(undoGroup);

        Selection.activeGameObject = world;

        EditorUtility.DisplayDialog(
            "AstroVerse",
            "Planet world upgraded. Test all missions.",
            "OK");
    }

    private static void CleanOldDecorations(Scene scene)
    {
        foreach (GameObject obj in scene.GetRootGameObjects())
        {
            foreach (Transform child in
                obj.GetComponentsInChildren<Transform>(true))
            {
                string n = child.name.ToLowerInvariant();

                bool decoration =
                    n.Contains("ceiling") ||
                    n.Contains("roof_beam") ||
                    n.Contains("ceilingbeam") ||
                    n.Contains("_surface_") ||
                    n.Contains("_formation_") ||
                    n.Contains("_mineral_");

                if (decoration)
                {
                    HideRenderer(child.gameObject);
                }
            }
        }

        foreach (string planet in Planets)
        {
            GameObject platform =
                GameObject.Find(planet + "_Platform");

            if (platform == null)
                continue;

            foreach (Renderer r in
                platform.GetComponentsInChildren<Renderer>(true))
            {
                string n =
                    r.gameObject.name.ToLowerInvariant();

                if (n.Contains("label") ||
                    n.Contains("text") ||
                    n.Contains("crystal") ||
                    n.EndsWith("_planet") ||
                    n.Contains("orbit") ||
                    n.Contains("ring"))
                    continue;

                if (r.gameObject == platform ||
                    n.Contains("platform") ||
                    n.Contains("neon") ||
                    n.Contains("trim") ||
                    n.Contains("base"))
                {
                    Undo.RecordObject(r, "Hide Platform");
                    r.enabled = false;
                }
            }
        }
    }

    private static void HideRenderer(GameObject obj)
    {
        foreach (Renderer r in obj.GetComponents<Renderer>())
        {
            Undo.RecordObject(r, "Hide Decoration");
            r.enabled = false;
        }
    }

    private static void BuildPlanetZone(
        string planetName,
        Color color,
        int index,
        Transform parent)
    {
        GameObject planet =
            GameObject.Find(planetName + "_Planet");

        if (planet == null)
        {
            Debug.LogWarning(
                "Planet not found: " + planetName);

            return;
        }

        Vector3 center = planet.transform.position;
        center.y = 0f;

        GameObject zone = new GameObject(
            planetName + "_NaturalZone");

        Undo.RegisterCreatedObjectUndo(
            zone, "Create Planet Zone");

        zone.transform.SetParent(parent);
        zone.transform.position = center;

        Material ground = CreateMaterial(
            planetName + "_NaturalGround",
            color);

        Material rock = CreateMaterial(
            planetName + "_NaturalRock",
            color * 0.55f);

        CreateSurface(
            planetName,
            center,
            ground,
            zone.transform);

        switch (index)
        {
            case 0:
                CreateRocks(center, rock, zone.transform, 12);
                break;

            case 1:
                CreateRocks(center, rock, zone.transform, 9);
                CreateAtmosphere(
                    center,
                    new Color(1f, 0.65f, 0.15f),
                    zone.transform);
                break;

            case 2:
                CreateEarthNature(center, zone.transform);
                CreateAtmosphere(
                    center,
                    new Color(0.4f, 0.7f, 1f),
                    zone.transform);
                break;

            case 3:
                CreateRocks(center, rock, zone.transform, 12);
                CreateAtmosphere(
                    center,
                    new Color(1f, 0.25f, 0.08f),
                    zone.transform);
                break;

            case 4:
                CreateClouds(center, color, zone.transform);
                CreateAtmosphere(center, color, zone.transform);
                break;

            case 5:
                CreateClouds(center, color, zone.transform);
                CreateAtmosphere(center, color, zone.transform);
                break;

            case 6:
                CreateClouds(center, color, zone.transform);
                CreateAtmosphere(
                    center,
                    new Color(0.15f, 0.8f, 1f),
                    zone.transform);
                break;

            case 7:
                CreateClouds(center, color, zone.transform);
                CreateAtmosphere(
                    center,
                    new Color(0.15f, 0.3f, 1f),
                    zone.transform);
                break;
        }
    }

    private static void CreateSurface(
        string planetName,
        Vector3 center,
        Material material,
        Transform parent)
    {
        int segments = 64;
        int rings = 12;

        Vector3[] vertices =
            new Vector3[(rings + 1) * (segments + 1)];

        Vector2[] uv = new Vector2[vertices.Length];

        int[] triangles =
            new int[rings * segments * 6];

        for (int r = 0; r <= rings; r++)
        {
            float distance = r / (float)rings;

            for (int s = 0; s <= segments; s++)
            {
                float angle =
                    s / (float)segments * Mathf.PI * 2f;

                float edge =
                    2.7f + Mathf.Sin(angle * 5f) * 0.3f;

                float x =
                    Mathf.Cos(angle) * distance * edge;

                float z =
                    Mathf.Sin(angle) * distance * edge;

                float height =
                    Mathf.PerlinNoise(x + 10f, z + 10f)
                    * 0.12f;

                int id = r * (segments + 1) + s;

                vertices[id] =
                    new Vector3(x, height + 0.03f, z);

                uv[id] =
                    new Vector2(x * 0.2f, z * 0.2f);
            }
        }

        int t = 0;

        for (int r = 0; r < rings; r++)
        {
            for (int s = 0; s < segments; s++)
            {
                int a = r * (segments + 1) + s;
                int b = a + segments + 1;

                triangles[t++] = a;
                triangles[t++] = a + 1;
                triangles[t++] = b;

                triangles[t++] = a + 1;
                triangles[t++] = b + 1;
                triangles[t++] = b;
            }
        }

        Mesh mesh = new Mesh();

        mesh.name = planetName + "_ProceduralSurface";
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.uv = uv;

        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        AssetDatabase.CreateAsset(
            mesh,
            AssetDatabase.GenerateUniqueAssetPath(
                Folder + "/" + mesh.name + ".asset"));

        GameObject surface = new GameObject(
            planetName + "_NaturalTerrain");

        Undo.RegisterCreatedObjectUndo(
            surface, "Create Natural Terrain");

        surface.transform.SetParent(parent);
        surface.transform.position = center;

        surface.AddComponent<MeshFilter>().sharedMesh = mesh;

        surface.AddComponent<MeshRenderer>()
            .sharedMaterial = material;
    }

    private static void CreateRocks(
        Vector3 center,
        Material material,
        Transform parent,
        int count)
    {
        for (int i = 0; i < count; i++)
        {
            float angle =
                Random.Range(0f, Mathf.PI * 2f);

            float radius = Random.Range(1.8f, 2.9f);

            Vector3 position = center + new Vector3(
                Mathf.Cos(angle) * radius,
                0.15f,
                Mathf.Sin(angle) * radius);

            GameObject rock = Shape(
                "Natural_Rock_" + i,
                PrimitiveType.Sphere,
                position,
                new Vector3(
                    Random.Range(0.3f, 0.9f),
                    Random.Range(0.3f, 0.8f),
                    Random.Range(0.4f, 1.1f)),
                material,
                parent);

            rock.transform.rotation = Quaternion.Euler(
                Random.Range(-40f, 40f),
                Random.Range(0f, 360f),
                Random.Range(-40f, 40f));
        }
    }

    private static void CreateEarthNature(
        Vector3 center,
        Transform parent)
    {
        Material trunk = CreateMaterial(
            "Earth_TreeTrunk",
            new Color(0.25f, 0.12f, 0.06f));

        Material leaves = CreateMaterial(
            "Earth_Leaves",
            new Color(0.08f, 0.45f, 0.12f));

        Material water = CreateMaterial(
            "Earth_Water",
            new Color(0.02f, 0.25f, 0.55f));

        water.SetFloat("_Smoothness", 0.9f);

        Shape(
            "Earth_Lake",
            PrimitiveType.Sphere,
            center + new Vector3(1.5f, 0.14f, 0.4f),
            new Vector3(1.5f, 0.05f, 1f),
            water,
            parent);

        for (int i = 0; i < 5; i++)
        {
            float angle = i * Mathf.PI * 2f / 5f;

            Vector3 p = center + new Vector3(
                Mathf.Cos(angle) * 2.2f,
                0f,
                Mathf.Sin(angle) * 2.2f);

            Shape(
                "Tree_Trunk_" + i,
                PrimitiveType.Cylinder,
                p + Vector3.up * 0.45f,
                new Vector3(0.15f, 0.45f, 0.15f),
                trunk,
                parent);

            Shape(
                "Tree_Crown_" + i,
                PrimitiveType.Sphere,
                p + Vector3.up * 1.05f,
                new Vector3(0.8f, 0.9f, 0.8f),
                leaves,
                parent);
        }
    }

    private static void CreateClouds(
        Vector3 center,
        Color color,
        Transform parent)
    {
        Material cloud = CreateMaterial(
            parent.name + "_CloudMaterial",
            Color.Lerp(color, Color.white, 0.35f));

        for (int i = 0; i < 7; i++)
        {
            float angle = i * Mathf.PI * 2f / 7f;

            Vector3 p = center + new Vector3(
                Mathf.Cos(angle) * 2.3f,
                0.12f,
                Mathf.Sin(angle) * 2.3f);

            Shape(
                "Cloud_Formation_" + i,
                PrimitiveType.Sphere,
                p,
                new Vector3(1.4f, 0.25f, 0.8f),
                cloud,
                parent);
        }
    }

    private static void CreateAtmosphere(
        Vector3 center,
        Color color,
        Transform parent)
    {
        GameObject lightObject =
            new GameObject("Local_Atmosphere");

        Undo.RegisterCreatedObjectUndo(
            lightObject, "Create Atmosphere");

        lightObject.transform.SetParent(parent);

        lightObject.transform.position =
            center + Vector3.up * 2.5f;

        Light light = lightObject.AddComponent<Light>();

        light.type = LightType.Point;
        light.color = color;
        light.intensity = 1.5f;
        light.range = 4.5f;
        light.shadows = LightShadows.None;
    }

    private static void OrganizeTechnology(Transform parent)
    {
        GameObject station = new GameObject(
            "Research_Station");

        Undo.RegisterCreatedObjectUndo(
            station, "Create Research Station");

        station.transform.SetParent(parent);

        station.transform.position =
            new Vector3(18f, 0f, 6f);

        Material metal = CreateMaterial(
            "Research_Station_Metal",
            new Color(0.08f, 0.12f, 0.18f));

        Shape(
            "Station_Foundation",
            PrimitiveType.Cube,
            new Vector3(18f, 0.1f, 6f),
            new Vector3(6f, 0.2f, 5f),
            metal,
            station.transform);

        Shape(
            "Station_BackWall",
            PrimitiveType.Cube,
            new Vector3(18f, 1.8f, 8.4f),
            new Vector3(6f, 3.6f, 0.3f),
            metal,
            station.transform);

        MoveObject(
            "SciFi_EnergyPanel",
            new Vector3(18f, 2f, 8.1f));

        MoveObject(
            "Hologram_Display",
            new Vector3(16.5f, 2f, 6f));

        MoveObject(
            "Hologram_Base",
            new Vector3(16.5f, 0.15f, 6f));

        MoveObject(
            "Hologram_Neon",
            new Vector3(16.5f, 0.33f, 6f));

        MoveObject(
            "Hologram_Projector",
            new Vector3(16.5f, 0.55f, 6f));

        MoveObject(
            "CustomEnergyPlatform",
            new Vector3(19.5f, 0.2f, 6f));

        MoveObject(
            "CustomLighting_TestSphere",
            new Vector3(21.5f, 0.45f, 7f));

        GameObject sphere =
            GameObject.Find("CustomLighting_TestSphere");

        if (sphere != null)
        {
            Undo.RecordObject(
                sphere.transform, "Shape Lighting Rock");

            sphere.transform.localScale =
                new Vector3(1.3f, 0.8f, 0.9f);
        }

        MoveObject(
            "SciFi_AutomaticDoor",
            new Vector3(18f, 0f, 3.5f));
    }

    private static void MoveObject(
        string objectName,
        Vector3 position)
    {
        GameObject obj = GameObject.Find(objectName);

        if (obj == null)
        {
            Debug.LogWarning(
                "Object not found: " + objectName);

            return;
        }

        Undo.RecordObject(obj.transform, "Move Technology");

        obj.transform.position = position;
    }

    private static Material CreateMaterial(
        string name,
        Color color)
    {
        string path = Folder + "/" + name + ".mat";

        Material material =
            AssetDatabase.LoadAssetAtPath<Material>(path);

        if (material != null)
            return material;

        material = new Material(
            Shader.Find("Universal Render Pipeline/Lit"));

        material.name = name;

        material.SetColor("_BaseColor", color);
        material.SetFloat("_Metallic", 0.05f);
        material.SetFloat("_Smoothness", 0.15f);

        AssetDatabase.CreateAsset(material, path);

        return material;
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

        Undo.RegisterCreatedObjectUndo(
            obj, "Create Environment Object");

        obj.name = name;

        obj.transform.SetParent(parent);
        obj.transform.position = position;
        obj.transform.localScale = scale;

        obj.GetComponent<Renderer>()
            .sharedMaterial = material;

        Collider collider =
            obj.GetComponent<Collider>();

        if (collider != null)
        {
            Object.DestroyImmediate(collider);
        }

        return obj;
    }
}