using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public static class RunnerBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Initialize()
    {
        SetupScene();
    }

    public static void SetupScene()
    {
        EnsureGround();
        EnsureSideTrees();
        EnsureManager();
        EnsurePlayer();
        EnsureSpawner();

        RunnerPlayer player = Object.FindObjectOfType<RunnerPlayer>();
        if (player != null)
        {
            SetupCamera(player.transform);
        }

        EnsureUI();
        EnsureLight();
    }

    private static void EnsureGround()
    {
        if (Application.isPlaying)
        {
            RebuildRoad();
            return;
        }

        if (HasValidRoad())
        {
            RefreshRoadMaterials();
            if (IsRoadMaterialBroken())
            {
                RebuildRoad();
            }

            return;
        }

        GameObject existingGround = GameObject.Find("Ground");
        if (existingGround != null)
        {
            DestroyGroundObject(existingGround);
        }

        RunnerRoadBuilder.Build();
        RefreshRoadMaterials();
    }

    private static bool IsRoadMaterialBroken()
    {
        GameObject ground = GameObject.Find("Ground");
        if (ground == null)
        {
            return true;
        }

        Transform asphalt = ground.transform.Find("Asphalt");
        if (asphalt == null)
        {
            return true;
        }

        Renderer renderer = asphalt.GetComponent<Renderer>();
        if (renderer == null || renderer.sharedMaterial == null)
        {
            return true;
        }

        return !RunnerMaterialUtility.IsValidMaterial(renderer.sharedMaterial);
    }

    private static void EnsureSideTrees()
    {
        RunnerRoadSideTrees existingTrees = Object.FindObjectOfType<RunnerRoadSideTrees>();
        if (existingTrees != null)
        {
            DestroyGroundObject(existingTrees.gameObject);
        }

        RunnerTreeLineBuilder.Build();
    }

    public static void RebuildSideTrees()
    {
        RunnerRoadSideTrees existingTrees = Object.FindObjectOfType<RunnerRoadSideTrees>();
        if (existingTrees != null)
        {
            DestroyGroundObject(existingTrees.gameObject);
        }

        RunnerTreeLineBuilder.Build();
    }

    public static void RebuildRoad()
    {
        GameObject existingGround = GameObject.Find("Ground");
        if (existingGround != null)
        {
            DestroyGroundObject(existingGround);
        }

        RunnerRoadBuilder.Build();
        RefreshRoadMaterials();
    }

    public static void RefreshRoadMaterials()
    {
        GameObject ground = GameObject.Find("Ground");
        if (ground == null)
        {
            return;
        }

        ApplyRoadMaterial(ground.transform.Find("Asphalt"), "Asphalt", new Color(0.17f, 0.17f, 0.19f));
        ApplyRoadMaterial(ground.transform.Find("ShoulderLeft"), "Shoulder", new Color(0.58f, 0.58f, 0.60f));
        ApplyRoadMaterial(ground.transform.Find("ShoulderRight"), "Shoulder", new Color(0.58f, 0.58f, 0.60f));
        ApplyRoadMaterial(ground.transform.Find("EdgeLineLeft"), "Line", new Color(0.96f, 0.96f, 0.96f));
        ApplyRoadMaterial(ground.transform.Find("EdgeLineRight"), "Line", new Color(0.96f, 0.96f, 0.96f));
        RefreshDashedLineMaterials(ground.transform.Find("LaneLineLeft"), new Color(0.96f, 0.96f, 0.96f));
        RefreshDashedLineMaterials(ground.transform.Find("LaneLineRight"), new Color(0.96f, 0.96f, 0.96f));
    }

    private static void ApplyRoadMaterial(Transform target, string materialName, Color fallbackColor)
    {
        if (target == null)
        {
            return;
        }

        Renderer renderer = target.GetComponent<Renderer>();
        if (renderer != null)
        {
            Material material = RunnerMaterialUtility.LoadRoadMaterial(materialName, fallbackColor);
            if (material != null)
            {
                renderer.sharedMaterial = material;
            }
        }
    }

    private static void RefreshDashedLineMaterials(Transform dashedRoot, Color fallbackColor)
    {
        if (dashedRoot == null)
        {
            return;
        }

        Material lineMaterial = RunnerMaterialUtility.LoadRoadMaterial("Line", fallbackColor);
        if (lineMaterial == null)
        {
            return;
        }
        for (int i = 0; i < dashedRoot.childCount; i++)
        {
            Renderer renderer = dashedRoot.GetChild(i).GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.sharedMaterial = lineMaterial;
            }
        }
    }

    private static bool HasValidRoad()
    {
        GameObject ground = GameObject.Find("Ground");
        return ground != null
            && ground.GetComponent<RunnerRoad>() != null
            && ground.transform.Find("Asphalt") != null
            && ground.transform.Find("LaneLineLeft") != null;
    }

    private static void DestroyGroundObject(GameObject ground)
    {
        if (Application.isPlaying) Object.Destroy(ground);
        else Object.DestroyImmediate(ground);
    }

    private static void EnsureManager()
    {
        if (Object.FindObjectOfType<RunnerGameManager>() != null) return;
        new GameObject("RunnerGameManager").AddComponent<RunnerGameManager>();
    }

    private static void EnsurePlayer()
    {
        RunnerPlayer player = Object.FindObjectOfType<RunnerPlayer>();
        if (player == null)
        {
            CreatePlayer();
            return;
        }

        RunnerCarBuilder.Build(player.transform);
    }

    private static void EnsureSpawner()
    {
        if (Object.FindObjectOfType<RunnerObstacleSpawner>() != null) return;
        new GameObject("ObstacleSpawner").AddComponent<RunnerObstacleSpawner>();
    }

    private static void CreatePlayer()
    {
        GameObject player = new GameObject("Player");
        player.tag = "Player";
        player.transform.position = new Vector3(0f, 1f, 0f);
        Rigidbody playerBody = player.AddComponent<Rigidbody>();
        playerBody.isKinematic = true;
        playerBody.useGravity = false;
        player.AddComponent<BoxCollider>().isTrigger = false;
        player.AddComponent<RunnerPlayer>();
        RunnerCarBuilder.Build(player.transform);
    }

    private static void SetupCamera(Transform player)
    {
        Camera mainCamera = Camera.main;
        if (mainCamera == null)
        {
            GameObject cameraObject = new GameObject("Main Camera");
            mainCamera = cameraObject.AddComponent<Camera>();
            cameraObject.tag = "MainCamera";
            cameraObject.AddComponent<AudioListener>();
        }

        mainCamera.clearFlags = CameraClearFlags.SolidColor;
        mainCamera.backgroundColor = new Color(0.55f, 0.78f, 0.95f);
        mainCamera.fieldOfView = 62f;
        RunnerCameraFollow cameraFollow = mainCamera.GetComponent<RunnerCameraFollow>() ?? mainCamera.gameObject.AddComponent<RunnerCameraFollow>();
        cameraFollow.target = player;
        cameraFollow.offset = new Vector3(0f, 2.4f, -4.8f);
        cameraFollow.lookAhead = 3.5f;
        cameraFollow.lookHeight = 0.9f;

        if (Application.isPlaying) cameraFollow.SnapToTarget();
        else
        {
            mainCamera.transform.position = player.position + cameraFollow.offset;
            mainCamera.transform.LookAt(new Vector3(player.position.x, cameraFollow.lookHeight, player.position.z + cameraFollow.lookAhead));
        }
    }

    private static void EnsureUI()
    {
        Canvas canvas = Object.FindObjectOfType<Canvas>();
        RunnerUI runnerUI = Object.FindObjectOfType<RunnerUI>();

        if (canvas == null)
        {
            CreateUI(out Text scoreText, out Text bestScoreText, out Text comboText, out GameObject gameOverPanel, out Text finalScoreText, out GameObject[] heartObjects, out RunnerUI createdRunnerUI);
            createdRunnerUI.Bind(scoreText, bestScoreText, comboText, gameOverPanel, finalScoreText, heartObjects);
            return;
        }

        if (runnerUI == null) runnerUI = new GameObject("RunnerUI").AddComponent<RunnerUI>();

        Transform bestScore = canvas.transform.Find("BestScoreText");
        if (bestScore == null)
        {
            GameObject bestScoreObject = CreateText(canvas.transform, "BestScoreText", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(20f, -58f), 24, TextAnchor.UpperLeft);
            bestScoreObject.GetComponent<Text>().text = "Best: 0";
        }

        Transform combo = canvas.transform.Find("ComboText");
        if (combo == null)
        {
            CreateComboText(canvas.transform);
        }

        Transform heartsPanel = canvas.transform.Find("HeartsPanel");
        if (heartsPanel == null) runnerUI.BindHearts(CreateHearts(canvas.transform));
        else runnerUI.BindHearts(CollectHeartObjects(heartsPanel));
    }

    private static GameObject[] CollectHeartObjects(Transform heartsPanel)
    {
        GameObject[] hearts = new GameObject[heartsPanel.childCount];
        for (int i = 0; i < heartsPanel.childCount; i++) hearts[i] = heartsPanel.GetChild(i).gameObject;
        return hearts;
    }

    private static void CreateUI(out Text scoreText, out Text bestScoreText, out Text comboText, out GameObject gameOverPanel, out Text finalScoreText, out GameObject[] heartObjects, out RunnerUI runnerUI)
    {
        GameObject canvasObject = new GameObject("RunnerCanvas");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasObject.AddComponent<GraphicRaycaster>();

        if (Object.FindObjectOfType<EventSystem>() == null)
        {
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();
        }

        GameObject scoreObject = CreateText(canvasObject.transform, "ScoreText", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(20f, -20f), 28, TextAnchor.UpperLeft);
        scoreText = scoreObject.GetComponent<Text>();
        scoreText.text = "Score: 0";

        GameObject bestScoreObject = CreateText(canvasObject.transform, "BestScoreText", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(20f, -58f), 24, TextAnchor.UpperLeft);
        bestScoreText = bestScoreObject.GetComponent<Text>();
        bestScoreText.text = "Best: 0";

        comboText = CreateComboText(canvasObject.transform);

        heartObjects = CreateHearts(canvasObject.transform);

        gameOverPanel = new GameObject("GameOverPanel");
        gameOverPanel.transform.SetParent(canvasObject.transform, false);
        RectTransform panelRect = gameOverPanel.AddComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;
        gameOverPanel.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.55f);
        CreateText(gameOverPanel.transform, "GameOverTitle", new Vector2(0.5f, 0.62f), new Vector2(0.5f, 0.62f), Vector2.zero, 42, TextAnchor.MiddleCenter).GetComponent<Text>().text = "GAME OVER";
        finalScoreText = CreateText(gameOverPanel.transform, "FinalScore", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, 30, TextAnchor.MiddleCenter).GetComponent<Text>();

        GameObject buttonObject = new GameObject("RestartButton");
        buttonObject.transform.SetParent(gameOverPanel.transform, false);
        RectTransform buttonRect = buttonObject.AddComponent<RectTransform>();
        buttonRect.anchorMin = new Vector2(0.5f, 0.35f);
        buttonRect.anchorMax = new Vector2(0.5f, 0.35f);
        buttonRect.sizeDelta = new Vector2(220f, 56f);
        buttonObject.AddComponent<Image>().color = new Color(0.15f, 0.55f, 0.95f, 1f);
        Button button = buttonObject.AddComponent<Button>();
        CreateText(buttonObject.transform, "Label", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, 24, TextAnchor.MiddleCenter).GetComponent<Text>().text = "RESTART";

        runnerUI = new GameObject("RunnerUI").AddComponent<RunnerUI>();
        button.onClick.AddListener(runnerUI.OnRestartClicked);
        gameOverPanel.SetActive(false);
    }

    private static GameObject[] CreateHearts(Transform canvasTransform)
    {
        const int heartCount = 3;
        GameObject[] hearts = new GameObject[heartCount];
        Sprite heartSprite = Resources.Load<Sprite>("RunnerWhiteSprite") ?? CreateSolidUISprite();

        GameObject heartsPanel = new GameObject("HeartsPanel");
        heartsPanel.transform.SetParent(canvasTransform, false);
        RectTransform panelRect = heartsPanel.AddComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(1f, 1f);
        panelRect.anchorMax = new Vector2(1f, 1f);
        panelRect.pivot = new Vector2(1f, 1f);
        panelRect.anchoredPosition = new Vector2(-24f, -24f);
        panelRect.sizeDelta = new Vector2(160f, 48f);
        HorizontalLayoutGroup layout = heartsPanel.AddComponent<HorizontalLayoutGroup>();
        layout.childAlignment = TextAnchor.MiddleRight;
        layout.spacing = 8f;
        layout.childControlWidth = false;
        layout.childControlHeight = false;

        for (int i = 0; i < heartCount; i++)
        {
            GameObject heartObject = new GameObject("Heart_" + (i + 1));
            heartObject.transform.SetParent(heartsPanel.transform, false);
            heartObject.AddComponent<RectTransform>().sizeDelta = new Vector2(40f, 40f);
            Image heartImage = heartObject.AddComponent<Image>();
            heartImage.sprite = heartSprite;
            heartImage.color = new Color(1f, 0.12f, 0.18f, 1f);
            GameObject labelObject = new GameObject("Label");
            labelObject.transform.SetParent(heartObject.transform, false);
            RectTransform labelRect = labelObject.AddComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;
            Text heartText = labelObject.AddComponent<Text>();
            heartText.font = Font.CreateDynamicFontFromOSFont(new[] { "Segoe UI Emoji", "Arial", "LegacyRuntime.ttf" }, 28);
            heartText.fontSize = 28;
            heartText.alignment = TextAnchor.MiddleCenter;
            heartText.color = Color.white;
            heartText.text = "\u2665";
            heartText.raycastTarget = false;
            hearts[i] = heartObject;
        }

        return hearts;
    }

    private static Text CreateComboText(Transform canvasTransform)
    {
        GameObject comboObject = new GameObject("ComboText");
        comboObject.transform.SetParent(canvasTransform, false);

        RectTransform rect = comboObject.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = new Vector2(700f, 160f);

        Text comboText = comboObject.AddComponent<Text>();
        comboText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        comboText.fontSize = 84;
        comboText.fontStyle = FontStyle.Bold;
        comboText.alignment = TextAnchor.MiddleCenter;
        comboText.color = new Color(1f, 0.92f, 0.15f);
        comboText.text = "COMBO!";
        comboText.raycastTarget = false;

        Outline outline = comboObject.AddComponent<Outline>();
        outline.effectColor = new Color(1f, 0.45f, 0.05f);
        outline.effectDistance = new Vector2(4f, -4f);

        comboObject.SetActive(false);
        return comboText;
    }

    private static Sprite CreateSolidUISprite()
    {
        Texture2D texture = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        texture.SetPixel(0, 0, Color.white);
        texture.Apply();
        return Sprite.Create(texture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 100f);
    }

    private static GameObject CreateText(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPosition, int fontSize, TextAnchor alignment)
    {
        GameObject textObject = new GameObject(name);
        textObject.transform.SetParent(parent, false);
        RectTransform rect = textObject.AddComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = anchorMin;
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = new Vector2(500f, 80f);
        Text text = textObject.AddComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = fontSize;
        text.alignment = alignment;
        text.color = Color.white;
        return textObject;
    }

    private static void EnsureLight()
    {
        if (Object.FindObjectOfType<Light>() != null) return;
        GameObject lightObject = new GameObject("Directional Light");
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.1f;
        lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
    }
}
