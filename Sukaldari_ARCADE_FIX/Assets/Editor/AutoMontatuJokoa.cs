using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Events;
using UnityEngine.SceneManagement;
using TMPro;

public class AutoMontatuJokoa
{
    [InitializeOnLoadMethod]
    private static void AutoMuntatuBeharrezkoaBada()
    {
        EditorApplication.playModeStateChanged -= PlayModeAldatuDa;
        EditorApplication.playModeStateChanged += PlayModeAldatuDa;

        EditorApplication.delayCall += () =>
        {
            if (Application.isBatchMode || EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode)
            {
                return;
            }

            if (!OndoMuntatutaDago())
            {
                Muntatu(false);
            }

            if (string.IsNullOrEmpty(EditorSceneManager.GetActiveScene().path))
            {
                if (AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/Scenes/HasieraEszena.unity") != null)
                {
                    // Hau edit mode-an bakarrik erabil daiteke.
                    EditorSceneManager.OpenScene("Assets/Scenes/HasieraEszena.unity");
                }
            }
        };
    }

    private static void PlayModeAldatuDa(PlayModeStateChange egoera)
    {
        if (egoera == PlayModeStateChange.ExitingEditMode)
        {
            if (!OndoMuntatutaDago())
            {
                Muntatu(false);
            }
        }
    }

    [MenuItem("Sukaldari Ihesa/Montatu joko osoa")]
    public static void MontatuJokoOsoa()
    {
        Muntatu(true);
    }

    private static void Muntatu(bool erakutsiMezua)
    {
        if (EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode)
        {
            return;
        }

        SortuKarpetak();

        // Sprite zaharrak
        ZiurtatuSpriteInportazioa("Assets/Sprites/kafea.png");
        ZiurtatuSpriteInportazioa("Assets/Sprites/hanburgesa.png");
        ZiurtatuSpriteInportazioa("Assets/Sprites/olioa.png");
        ZiurtatuSpriteInportazioa("Assets/Sprites/plater_haustua.png");
        ZiurtatuSpriteInportazioa("Assets/Sprites/sukaldaria.png");
        ZiurtatuSpriteInportazioa("Assets/Sprites/atzeko_planoa.png");
        ZiurtatuSpriteInportazioa("Assets/Sprites/chef_express_ui_atlas.png");

        // Sprite BERRIAK (ChefExpress_PRO)
        ZiurtatuKarpetaSpriteak("Assets/ChefExpress_PRO/Sprites/Backgrounds");
        ZiurtatuKarpetaSpriteak("Assets/ChefExpress_PRO/Sprites/Icons");
        ZiurtatuKarpetaSpriteak("Assets/ChefExpress_PRO/Sprites/UI");

        GameObject kafea = SortuObjektuPrefaba("Kafea", "Assets/Sprites/kafea.png", true, 1, 0.55f);
        GameObject hanburgesa = SortuObjektuPrefaba("Hanburgesa", "Assets/Sprites/hanburgesa.png", true, 2, 0.65f);
        GameObject olioa = SortuObjektuPrefaba("Olioa", "Assets/Sprites/olioa.png", false, -5, 0.65f);
        GameObject platera = SortuObjektuPrefaba("Plater_Haustua", "Assets/Sprites/plater_haustua.png", false, -3, 0.65f);

        // Eszenak berriz sortu beti garbi egoteko
        SortuHasieraEszena();
        SortuJokoaEszena(kafea, hanburgesa, olioa, platera);

        EzarriBuildSettings();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        if (erakutsiMezua)
        {
            EditorUtility.DisplayDialog("Sukaldari Ihesa", "Jokoa muntatuta dago. Ireki Assets/Scenes/HasieraEszena.unity eta sakatu Play.", "Ados");
        }
    }

    private static void ZiurtatuKarpetaSpriteak(string folderPath)
    {
        if (!AssetDatabase.IsValidFolder(folderPath)) return;
        string[] guids = AssetDatabase.FindAssets("t:Texture", new[] { folderPath });
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            ZiurtatuSpriteInportazioa(path);
        }
    }

    private static bool BeharrezkoEszenakDaude()
    {
        return AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/Scenes/HasieraEszena.unity") != null
            && AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/Scenes/JokoaEszena.unity") != null;
    }

    private static bool PrefabakOndoDaude()
    {
        return PrefabaOndoDago("Assets/Prefabs/Kafea.prefab")
            && PrefabaOndoDago("Assets/Prefabs/Hanburgesa.prefab")
            && PrefabaOndoDago("Assets/Prefabs/Olioa.prefab")
            && PrefabaOndoDago("Assets/Prefabs/Plater_Haustua.prefab");
    }

    private static bool PrefabaOndoDago(string prefabPath)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        if (prefab == null)
        {
            return false;
        }

        SpriteRenderer sr = prefab.GetComponent<SpriteRenderer>();
        return sr != null && sr.sprite != null;
    }

    private static bool OndoMuntatutaDago()
    {
        return BeharrezkoEszenakDaude() && PrefabakOndoDaude();
    }

    static void SortuKarpetak()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Scenes")) AssetDatabase.CreateFolder("Assets", "Scenes");
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs")) AssetDatabase.CreateFolder("Assets", "Prefabs");
    }

    static Sprite LoadSprite(string path)
    {
        ZiurtatuSpriteInportazioa(path);
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    static void ZiurtatuSpriteInportazioa(string path)
    {
        AssetImporter assetImporter = AssetImporter.GetAtPath(path);
        TextureImporter textureImporter = assetImporter as TextureImporter;
        if (textureImporter == null)
        {
            return;
        }

        bool aldatu = false;
        string p = path == null ? string.Empty : path.ToLowerInvariant();
        bool uiAtlas = p.Contains("ui_atlas") || p.Contains("chef_express_ui") || p.Contains("chefexpress_ui");

        if (textureImporter.textureType != TextureImporterType.Sprite)
        {
            textureImporter.textureType = TextureImporterType.Sprite;
            aldatu = true;
        }

        if (textureImporter.spriteImportMode != SpriteImportMode.Single)
        {
            textureImporter.spriteImportMode = SpriteImportMode.Single;
            aldatu = true;
        }

        if (!textureImporter.alphaIsTransparency)
        {
            textureImporter.alphaIsTransparency = true;
            aldatu = true;
        }

        if (textureImporter.mipmapEnabled)
        {
            textureImporter.mipmapEnabled = false;
            aldatu = true;
        }

        if (uiAtlas && !textureImporter.isReadable)
        {
            textureImporter.isReadable = true;
            aldatu = true;
        }

        if (aldatu)
        {
            textureImporter.SaveAndReimport();
        }
    }

    static GameObject SortuObjektuPrefaba(string izena, string spritePath, bool puntuagarria, int puntuak, float eskala)
    {
        string prefabPath = $"Assets/Prefabs/{izena}.prefab";
        GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        if (existing != null)
        {
            SpriteRenderer existingSr = existing.GetComponent<SpriteRenderer>();
            if (existingSr != null && existingSr.sprite != null)
            {
                return existing;
            }

            AssetDatabase.DeleteAsset(prefabPath);
        }

        GameObject obj = new GameObject(izena);
        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = LoadSprite(spritePath);
        obj.transform.localScale = Vector3.one * eskala;

        CircleCollider2D col = obj.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        Rigidbody2D rb = obj.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;

        ObjektuDatuak datuak = obj.AddComponent<ObjektuDatuak>();
        datuak.puntuagarria = puntuagarria;
        datuak.puntuKopurua = puntuak;
        obj.AddComponent<ObjektuaErori>();
        obj.AddComponent<BiratuEfektua>();

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(obj, prefabPath);
        Object.DestroyImmediate(obj);
        return prefab;
    }

    static TextMeshProUGUI SortuTMP(Transform parent, string izena, string testua, int tamaina, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size)
    {
        return SortuTMP(parent, izena, testua, tamaina, anchorMin, anchorMax, pos, size, Color.white, 0f, Color.black);
    }

    static TextMeshProUGUI SortuTMP(Transform parent, string izena, string testua, int tamaina, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size, Color kolorea, float outlineZabalera, Color outlineKolorea)
    {
        GameObject go = new GameObject(izena);
        go.transform.SetParent(parent, false);
        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = testua;
        tmp.fontSize = tamaina;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = kolorea;
        tmp.outlineWidth = outlineZabalera;
        tmp.outlineColor = outlineKolorea;
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        return tmp;
    }

    static Button SortuBotoia(Transform parent, string izena, string testua, Vector2 pos)
    {
        GameObject go = new GameObject(izena);
        go.transform.SetParent(parent, false);
        Image img = go.AddComponent<Image>();
        img.color = new Color(0.95f, 0.55f, 0.18f);
        Button btn = go.AddComponent<Button>();
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(260, 70);
        TextMeshProUGUI label = SortuTMP(go.transform, "Testua", testua, 30, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, Color.black, 0f, Color.black);
        label.color = Color.black;
        return btn;
    }

    static Canvas SortuCanvas()
    {
        Canvas canvas = Object.FindAnyObjectByType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasGO = new GameObject("Canvas");
            canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            canvasGO.AddComponent<GraphicRaycaster>();
        }
        return canvas;
    }


    static void GehituAtzekoa()
    {
        Sprite bg = LoadSprite("Assets/Sprites/atzeko_planoa.png");
        if (bg == null) return;
        GameObject go = new GameObject("Restauranteko atzeko planoa");
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = bg;
        sr.sortingOrder = -50;
        go.transform.position = new Vector3(0, 0, 5);
        
        // Eskalatzea Ziurtatu
        float targetHeight = 10f; // 2 * camera.orthoSize
        float targetWidth = targetHeight * (1920f/1080f);
        float spriteWidth = bg.bounds.size.x;
        float spriteHeight = bg.bounds.size.y;
        float scale = Mathf.Max(targetWidth / spriteWidth, targetHeight / spriteHeight);
        go.transform.localScale = new Vector3(scale, scale, 1);
    }

    static void SortuHasieraEszena()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        SortuKamera();
        GehituAtzekoa();
        SortuEventSystem();
        Canvas canvas = SortuCanvas();
        
        GameObject menuGO = new GameObject("MenuaKudeatu");
        MenuaKudeatu menu = menuGO.AddComponent<MenuaKudeatu>();
        
        Sprite atlas = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/chef_express_ui_atlas.png");
        if (atlas != null) menu.uiAtlas = atlas;

        // UI-a eszenan bertan sortu, ez bakarrik runtime-an
        menu.ZiurtatuMenuUI();

        // ChefExpressProUI kudeatzailea gehitu
        GameObject uiManager = new GameObject("UI_MANAGER");
        ChefExpressProUI proUI = uiManager.AddComponent<ChefExpressProUI>();
        proUI.canvas = canvas;
        EzarriProUIAssetak(proUI);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/HasieraEszena.unity");
    }

    static void SortuEventSystem()
    {
        GameObject go = new GameObject("EventSystem");
        go.AddComponent<EventSystem>();
        go.AddComponent<StandaloneInputModule>();
    }

    static void SortuKamera()
    {
        GameObject camGO = new GameObject("Main Camera");
        Camera cam = camGO.AddComponent<Camera>();
        cam.tag = "MainCamera";
        cam.orthographic = true;
        cam.orthographicSize = 5;
        cam.nearClipPlane = 0.3f;
        cam.farClipPlane = 1000;
        cam.backgroundColor = new Color(0.15f, 0.15f, 0.15f, 1f);
        cam.clearFlags = CameraClearFlags.SolidColor;
        camGO.transform.position = new Vector3(0, 0, -10);
    }

    static void SortuJokoaEszena(GameObject kafea, GameObject hanburgesa, GameObject olioa, GameObject platera)
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        SortuKamera();
        GehituAtzekoa();
        SortuEventSystem();

        GameObject player = new GameObject("Sukaldaria");
        SpriteRenderer sr = player.AddComponent<SpriteRenderer>();
        sr.sprite = LoadSprite("Assets/Sprites/sukaldaria.png");
        player.transform.position = new Vector3(0, -3.6f, 0);
        player.transform.localScale = Vector3.one * 0.9f;
        BoxCollider2D pc = player.AddComponent<BoxCollider2D>();
        pc.isTrigger = true;
        pc.size = new Vector2(0.5f, 0.7f);
        pc.offset = new Vector2(0f, -0.1f);
        Rigidbody2D prb = player.AddComponent<Rigidbody2D>();
        prb.bodyType = RigidbodyType2D.Kinematic;
        prb.gravityScale = 0f;
        player.AddComponent<JokalariaMugitu>();
        player.AddComponent<TalkaKudeatzailea>();

        Canvas canvas = SortuCanvas();
        
        GameObject managerGO = new GameObject("JokoKudeatzailea");
        JokoKudeatzailea manager = managerGO.AddComponent<JokoKudeatzailea>();
        
        Sprite atlas = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/chef_express_ui_atlas.png");
        if (atlas != null) manager.uiAtlas = atlas;

        // HUDa eszenan bertan sortu
        manager.ZiurtatuUIOsagaiak();

        // ChefExpressProUI kudeatzailea gehitu
        GameObject uiManager = new GameObject("UI_MANAGER");
        ChefExpressProUI proUI = uiManager.AddComponent<ChefExpressProUI>();
        proUI.canvas = canvas;
        EzarriProUIAssetak(proUI);

        AudioSource audio = managerGO.AddComponent<AudioSource>();
        manager.audioIturria = audio;

        GameObject sortzaileaGO = new GameObject("ObjektuSortzailea");
        ObjektuSortzailea sortzailea = sortzaileaGO.AddComponent<ObjektuSortzailea>();
        sortzailea.objektuak = new ObjektuSortzailea.SortzekoObjektua[4];
        sortzailea.objektuak[0] = new ObjektuSortzailea.SortzekoObjektua { prefaba = kafea, aukera = 0.35f };
        sortzailea.objektuak[1] = new ObjektuSortzailea.SortzekoObjektua { prefaba = hanburgesa, aukera = 0.35f };
        sortzailea.objektuak[2] = new ObjektuSortzailea.SortzekoObjektua { prefaba = olioa, aukera = 0.15f };
        sortzailea.objektuak[3] = new ObjektuSortzailea.SortzekoObjektua { prefaba = platera, aukera = 0.15f };

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/JokoaEszena.unity");
    }

    static void EzarriProUIAssetak(ChefExpressProUI proUI)
    {
        proUI.kitchenBackground = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/ChefExpress_PRO/Sprites/Backgrounds/kitchen_background.png");
        proUI.logo = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/ChefExpress_PRO/Sprites/UI/chef_express_logo.png");
        proUI.menuBoard = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/ChefExpress_PRO/Sprites/UI/menu_del_dia_board.png");
        
        proUI.burger = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/ChefExpress_PRO/Sprites/Icons/hamburguesa.png");
        proUI.coffee = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/ChefExpress_PRO/Sprites/Icons/kafea.png");
        proUI.brokenPlate = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/ChefExpress_PRO/Sprites/Icons/plato_roto.png");
        proUI.blackOil = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/ChefExpress_PRO/Sprites/Icons/aceite_negro.png");
        proUI.chefHappy = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/ChefExpress_PRO/Sprites/Icons/sukaldaria_pozik.png");
        proUI.chefSad = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/ChefExpress_PRO/Sprites/Icons/sukaldaria_triste.png");
        proUI.starBig = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/ChefExpress_PRO/Sprites/Icons/izar_handia.png");
        proUI.heartBroken = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/ChefExpress_PRO/Sprites/Icons/bihotz_apurtua.png");

        proUI.orangeButton = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/ChefExpress_PRO/Sprites/UI/button_orange_menu.png");
        proUI.darkButton = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/ChefExpress_PRO/Sprites/UI/button_dark_empty.png");
        proUI.popupPanel = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/ChefExpress_PRO/Sprites/UI/popup_panel_large.png");
        proUI.productBanner = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/ChefExpress_PRO/Sprites/UI/products_banner.png");
        proUI.productCard = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/ChefExpress_PRO/Sprites/UI/products_card.png");
        proUI.progressBarFill = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/ChefExpress_PRO/Sprites/UI/progress_bar_fill.png");
        proUI.progressBarEmpty = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/ChefExpress_PRO/Sprites/UI/progress_bar_empty.png");
    }

    static void EzarriBuildSettings()
    {
        EditorBuildSettings.scenes = new EditorBuildSettingsScene[]
        {
            new EditorBuildSettingsScene("Assets/Scenes/HasieraEszena.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/JokoaEszena.unity", true)
        };
    }
}
