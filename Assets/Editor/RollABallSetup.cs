using System.IO;
using TMPro;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

[InitializeOnLoad]
public static class RollABallSetup
{
    private const string ScenePath = "Assets/Scenes/MiniGame.unity";
    private const string PrefabPath = "Assets/Prefabs/PickUp.prefab";
    private const string InputActionsPath = "Assets/Input/RollABallActions.inputactions";

    static RollABallSetup()
    {
        EditorApplication.delayCall += RunIfNeeded;
    }

    private static void RunIfNeeded()
    {
        if (Application.isPlaying || File.Exists(ScenePath))
        {
            return;
        }

        SetupScene();
    }

    [MenuItem("Tools/Setup Roll-a-Ball")]
    public static void SetupScene()
    {
        if (EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorApplication.isPlaying = false;
            EditorApplication.delayCall += SetupScene;
            return;
        }

        EnsureFolder("Assets/Scenes");
        EnsureFolder("Assets/Prefabs");
        EnsureFolder("Assets/Materials");

        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        Material groundMat = CreateMaterial("Assets/Materials/GroundMat.mat", new Color(0.18f, 0.22f, 0.28f));
        Material wallMat = CreateMaterial("Assets/Materials/WallMat.mat", new Color(0.35f, 0.38f, 0.44f));
        Material playerMat = CreateMaterial("Assets/Materials/PlayerMat.mat", new Color(0.15f, 0.65f, 1.0f));
        Material pickUpMat = CreateMaterial("Assets/Materials/PickUpMat.mat", new Color(1.0f, 0.85f, 0.1f));
        Material enemyMat = CreateMaterial("Assets/Materials/EnemyMat.mat", new Color(0.95f, 0.2f, 0.2f));

        // Ground
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.position = Vector3.zero;
        ground.transform.localScale = new Vector3(2f, 1f, 2f);
        ground.GetComponent<Renderer>().sharedMaterial = groundMat;

        // Walls
        GameObject wallsParent = new GameObject("Walls");
        CreateWall("West Wall", new Vector3(-10f, 0.5f, 0f), new Vector3(0.5f, 2f, 20.5f), wallMat, wallsParent.transform);
        CreateWall("East Wall", new Vector3(10f, 0.5f, 0f), new Vector3(0.5f, 2f, 20.5f), wallMat, wallsParent.transform);
        CreateWall("North Wall", new Vector3(0f, 0.5f, 10f), new Vector3(20.5f, 2f, 0.5f), wallMat, wallsParent.transform);
        CreateWall("South Wall", new Vector3(0f, 0.5f, -10f), new Vector3(20.5f, 2f, 0.5f), wallMat, wallsParent.transform);

        // Static Obstacles for NavMesh
        GameObject obstaclesParent = new GameObject("Obstacles");
        CreateWall("Obstacle_1", new Vector3(-3.5f, 0.5f, 2.5f), new Vector3(2f, 1f, 1f), wallMat, obstaclesParent.transform);
        CreateWall("Obstacle_2", new Vector3(3.5f, 0.5f, -2.5f), new Vector3(2f, 1f, 1f), wallMat, obstaclesParent.transform);

        // Bake NavMesh on Ground
        NavMeshSurface navSurface = ground.AddComponent<NavMeshSurface>();
        navSurface.BuildNavMesh();

        // Player
        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        player.name = "Player";
        player.transform.position = new Vector3(0f, 0.5f, 0f);
        player.GetComponent<Renderer>().sharedMaterial = playerMat;
        player.AddComponent<Rigidbody>();

        PlayerInput playerInput = player.AddComponent<PlayerInput>();
        InputActionAsset actions = AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputActionsPath);
        if (actions != null)
        {
            playerInput.actions = actions;
            playerInput.defaultActionMap = "Player";
        }
        playerInput.notificationBehavior = PlayerNotifications.SendMessages;

        PlayerController playerController = player.AddComponent<PlayerController>();

        // Main Camera
        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            mainCam.transform.position = new Vector3(0f, 10f, -10f);
            mainCam.transform.rotation = Quaternion.Euler(45f, 0f, 0f);
            CameraController camController = mainCam.gameObject.AddComponent<CameraController>();
            camController.player = player;
        }

        // PickUp Prefab & 12 Instances
        GameObject pickUpTemplate = GameObject.CreatePrimitive(PrimitiveType.Cube);
        pickUpTemplate.name = "PickUp";
        pickUpTemplate.tag = "PickUp";
        pickUpTemplate.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
        pickUpTemplate.transform.rotation = Quaternion.Euler(45f, 45f, 45f);
        pickUpTemplate.GetComponent<Renderer>().sharedMaterial = pickUpMat;
        pickUpTemplate.GetComponent<BoxCollider>().isTrigger = true;
        Rigidbody pickUpRb = pickUpTemplate.AddComponent<Rigidbody>();
        pickUpRb.isKinematic = true;
        pickUpTemplate.AddComponent<Rotator>();

        GameObject pickUpPrefab = PrefabUtility.SaveAsPrefabAsset(pickUpTemplate, PrefabPath);
        Object.DestroyImmediate(pickUpTemplate);

        GameObject pickUpsParent = new GameObject("PickUps");
        int pickUpCount = 12;
        float radius = 6.5f;
        for (int i = 0; i < pickUpCount; i++)
        {
            float angle = i * Mathf.PI * 2f / pickUpCount;
            Vector3 pos = new Vector3(Mathf.Cos(angle) * radius, 0.5f, Mathf.Sin(angle) * radius);
            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(pickUpPrefab, pickUpsParent.transform);
            instance.transform.position = pos;
        }

        // Enemy
        GameObject enemy = GameObject.CreatePrimitive(PrimitiveType.Cube);
        enemy.name = "Enemy";
        enemy.tag = "Enemy";
        enemy.transform.position = new Vector3(-6f, 0.5f, -6f);
        enemy.GetComponent<Renderer>().sharedMaterial = enemyMat;
        NavMeshAgent agent = enemy.AddComponent<NavMeshAgent>();
        agent.speed = 3.5f;
        EnemyMovement enemyMovement = enemy.AddComponent<EnemyMovement>();
        enemyMovement.player = player.transform;

        // UI Canvas & EventSystem
        GameObject canvasObj = new GameObject("Canvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObj.AddComponent<CanvasScaler>();
        canvasObj.AddComponent<GraphicRaycaster>();

        if (!Directory.Exists("Assets/TextMesh Pro"))
        {
            string tmpPackagePath = Path.GetFullPath("Packages/com.unity.ugui/Package Resources/TMP Essential Resources.unitypackage");
            if (File.Exists(tmpPackagePath))
            {
                AssetDatabase.ImportPackage(tmpPackagePath, false);
                AssetDatabase.Refresh();
            }
        }

        TMP_FontAsset fallbackFont = TMP_Settings.instance != null ? TMP_Settings.defaultFontAsset : null;
        if (fallbackFont == null)
        {
            fallbackFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        }
        if (fallbackFont == null)
        {
            fallbackFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Materials/FallbackTMPFont.asset");
        }
        if (fallbackFont == null)
        {
            Font builtinFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (builtinFont != null)
            {
                fallbackFont = TMP_FontAsset.CreateFontAsset(builtinFont);
                if (fallbackFont != null)
                {
                    AssetDatabase.CreateAsset(fallbackFont, "Assets/Materials/FallbackTMPFont.asset");
                }
            }
        }

        TextMeshProUGUI countText = CreateTMPText("CountText", canvasObj.transform, "Count: 0", 32, Color.white,
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(20f, -20f), new Vector2(300f, 60f));
        countText.alignment = TextAlignmentOptions.TopLeft;

        TextMeshProUGUI winText = CreateTMPText("WinText", canvasObj.transform, "You Win!", 48, Color.yellow,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(600f, 150f));
        winText.alignment = TextAlignmentOptions.Center;
        winText.gameObject.SetActive(false);

        if (fallbackFont != null)
        {
            countText.font = fallbackFont;
            winText.font = fallbackFont;
        }

        playerController.countText = countText;
        playerController.winTextObject = winText.gameObject;

        GameObject eventSystemObj = new GameObject("EventSystem");
        eventSystemObj.AddComponent<EventSystem>();
        eventSystemObj.AddComponent<InputSystemUIInputModule>();

        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        AssetDatabase.SaveAssets();
        Debug.Log("[RollABallSetup] Scene MiniGame.unity created and configured successfully!");
    }

    private static void EnsureFolder(string path)
    {
        if (!AssetDatabase.IsValidFolder(path))
        {
            string parent = Path.GetDirectoryName(path).Replace("\\", "/");
            string name = Path.GetFileName(path);
            AssetDatabase.CreateFolder(parent, name);
        }
    }

    private static Material CreateMaterial(string path, Color color)
    {
        Material existing = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (existing != null)
        {
            existing.color = color;
            EditorUtility.SetDirty(existing);
            return existing;
        }

        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null)
        {
            shader = Shader.Find("Standard");
        }

        Material mat = new Material(shader);
        mat.color = color;
        AssetDatabase.CreateAsset(mat, path);
        return mat;
    }

    private static void CreateWall(string name, Vector3 pos, Vector3 scale, Material mat, Transform parent)
    {
        GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name = name;
        wall.transform.SetParent(parent);
        wall.transform.position = pos;
        wall.transform.localScale = scale;
        wall.GetComponent<Renderer>().sharedMaterial = mat;
    }

    private static TextMeshProUGUI CreateTMPText(string name, Transform parent, string text, float fontSize, Color color,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPos, Vector2 sizeDelta)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        RectTransform rect = go.AddComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = pivot;
        rect.anchoredPosition = anchoredPos;
        rect.sizeDelta = sizeDelta;

        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.color = color;
        return tmp;
    }
}
