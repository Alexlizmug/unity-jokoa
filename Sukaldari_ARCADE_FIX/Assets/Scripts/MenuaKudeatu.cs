
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

public class MenuaKudeatu : MonoBehaviour
{
    // Bateragarritasuna AutoMontatuJokoa zaharrarekin
    public Sprite uiAtlas;
    public Sprite hanburgesaSprite;
    public Sprite kafeaSprite;
    public Sprite sukaldariSprite;
    public Sprite logoSprite;
    public Sprite menuBgSprite;
    public Sprite boardSprite;
    public Sprite btnOrangeSprite;
    public Sprite btnDarkSprite;

    private Canvas canvas;
    private GameObject root;
    private GameObject mainPanel;
    private GameObject productPanel;

    private Sprite menuBg, logo, board, btnOrange, btnDark, burger, coffee, chef, productBanner, productCard;


    private void Update()
    {
        // ARCADE TEKLATU MODUA
        // Zuk bidalitako TXTaren arabera arcade plakak botoiak LETRAK bezala bidaltzen ditu:
        // Berdea = T, Horia = G, Urdina = Y, Gorria = H, Txuria Gora = U, Txuria Behera = J.
        // Zenbakizko alternatibak ere utzi ditut: 1,4,2,5,3,6.

        bool berdea = Input.GetKeyDown(KeyCode.T) || Input.GetKeyDown(KeyCode.Alpha1);
        bool horia = Input.GetKeyDown(KeyCode.G) || Input.GetKeyDown(KeyCode.Alpha4);
        bool urdina = Input.GetKeyDown(KeyCode.Y) || Input.GetKeyDown(KeyCode.Alpha2);
        bool gorria = Input.GetKeyDown(KeyCode.H) || Input.GetKeyDown(KeyCode.Alpha5);
        bool txuriaGora = Input.GetKeyDown(KeyCode.U) || Input.GetKeyDown(KeyCode.Alpha3);
        bool txuriaBehera = Input.GetKeyDown(KeyCode.J) || Input.GetKeyDown(KeyCode.Alpha6);

        bool produktuakIkusgai = productPanel != null && productPanel.activeSelf;

        if (produktuakIkusgai)
        {
            if (berdea) AukeratuHanburgesa();     // Berdea: lehen aukera
            else if (horia || urdina) AukeratuKafea(); // Horia/Urdina: bigarren aukera
            else if (gorria || txuriaGora || txuriaBehera) ProduktuetatikItzuli(); // Atzera
        }
        else
        {
            if (berdea || urdina) Jolastu();      // Berdea/Urdina: jokoa hasi
            else if (horia) Aukerak();            // Horia: produktuak/aukerak
            else if (gorria) Irten();             // Gorria: irten
        }
    }


    private void Start()
    {
        Time.timeScale = 1f;
        ZiurtatuKameraEtaAudioa();
        ZiurtatuEventSystema();
        KargatuSpriteak();
        EraikiMenua();
    }

    public void ZiurtatuMenuUI()
    {
        Time.timeScale = 1f;
        ZiurtatuKameraEtaAudioa();
        ZiurtatuEventSystema();
        KargatuSpriteak();
        EraikiMenua();
    }

    private void KargatuSpriteak()
    {
        menuBg = LortuSpritea("menu_bg");
        logo = LortuSpritea("logo_chef_express");
        board = LortuSpritea("menu_board");
        btnOrange = LortuSpritea("btn_orange_clean");
        btnDark = LortuSpritea("btn_dark_clean");
        burger = LortuSpritea("hanburgesa");
        coffee = LortuSpritea("kafea");
        chef = LortuSpritea("sukaldaria");
        productBanner = LortuSpritea("product_banner_clean");
        productCard = LortuSpritea("product_card_clean");
    }

    private Sprite LortuSpritea(string izena)
    {
        Sprite sp = Resources.Load<Sprite>(izena);
        if (sp != null) return sp;
        Texture2D tex = Resources.Load<Texture2D>(izena);
        if (tex == null) return null;
        return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
    }

    private void ZiurtatuKameraEtaAudioa()
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            GameObject go = new GameObject("Main Camera");
            go.tag = "MainCamera";
            cam = go.AddComponent<Camera>();
        }
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.08f, 0.06f, 0.04f, 1f);
        if (cam.GetComponent<AudioListener>() == null) cam.gameObject.AddComponent<AudioListener>();
    }

    private void ZiurtatuEventSystema()
    {
        if (Object.FindAnyObjectByType<EventSystem>() != null) return;
        GameObject go = new GameObject("EventSystem");
        go.AddComponent<EventSystem>();
        go.AddComponent<StandaloneInputModule>();
    }

    private void ZiurtatuCanvas()
    {
        Canvas[] guztiak = Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None);
        foreach (Canvas c in guztiak)
        {
            if (c != null && c.name != "Sukaldari_Menu_FINAL_Canvas")
                Destroy(c.gameObject);
        }

        canvas = GameObject.Find("Sukaldari_Menu_FINAL_Canvas")?.GetComponent<Canvas>();
        if (canvas == null)
        {
            GameObject c = new GameObject("Sukaldari_Menu_FINAL_Canvas");
            canvas = c.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.overrideSorting = true;
            canvas.sortingOrder = 5000;
            CanvasScaler scaler = c.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            c.AddComponent<GraphicRaycaster>();
        }
    }

    public void EraikiMenua()
    {
        ZiurtatuCanvas();

        GameObject zaharra = GameObject.Find("Sukaldari_Menu_FINAL_Root");
        if (zaharra != null) Destroy(zaharra);

        root = new GameObject("Sukaldari_Menu_FINAL_Root");
        root.transform.SetParent(canvas.transform, false);
        RectTransform rr = root.AddComponent<RectTransform>();
        rr.anchorMin = Vector2.zero; rr.anchorMax = Vector2.one; rr.offsetMin = Vector2.zero; rr.offsetMax = Vector2.zero;

        Image bg = SortuIrudia(root.transform, "MenuAtzekoPlanoa", menuBg, Vector2.zero, new Vector2(1920,1080), false);
        bg.rectTransform.anchorMin = Vector2.zero; bg.rectTransform.anchorMax = Vector2.one; bg.rectTransform.offsetMin = Vector2.zero; bg.rectTransform.offsetMax = Vector2.zero;

        mainPanel = new GameObject("MenuNagusia");
        mainPanel.transform.SetParent(root.transform, false);
        RectTransform mp = mainPanel.AddComponent<RectTransform>();
        mp.anchorMin = Vector2.zero; mp.anchorMax = Vector2.one; mp.offsetMin = Vector2.zero; mp.offsetMax = Vector2.zero;

        SortuIrudia(mainPanel.transform, "Logoa", logo, new Vector2(0, 275), new Vector2(700, 360), true);
        Image logoFondo = SortuIrudia(mainPanel.transform, "LogoFondoBeltza", btnDark, new Vector2(0, 255), new Vector2(430, 150), false);
        logoFondo.color = new Color(0.02f, 0.02f, 0.02f, 0.98f);
        SortuTestua(mainPanel.transform, "LogoTestua", "CHEF\nEXPRESS", new Vector2(0, 258), new Vector2(420, 160), 58, Color.white, true);

        SortuIrudia(mainPanel.transform, "EgunekoMenuaArbela", board, new Vector2(-650, -45), new Vector2(440, 330), true);
        SortuTestua(mainPanel.transform, "EgunekoMenuaTestua",
            "EGUNEKO MENUA\n\n• Hanburgesa\n• Kafea\n• Akatsik gabe!",
            new Vector2(-650, -40), new Vector2(360, 250), 31, Color.white, false);

        SortuIrudia(mainPanel.transform, "Sukaldaria", chef, new Vector2(-520, -365), new Vector2(220, 220), true);
        SortuIrudia(mainPanel.transform, "KafeDekorazioa", coffee, new Vector2(475, -350), new Vector2(150,150), true);
        SortuIrudia(mainPanel.transform, "HanburgesaDekorazioa", burger, new Vector2(675, -345), new Vector2(210,180), true);

        SortuBotoia(mainPanel.transform, "JokatuBotoia", "JOKATU", new Vector2(0, -80), true, Jolastu);
        SortuBotoia(mainPanel.transform, "ProduktuakBotoia", "PRODUKTUAK", new Vector2(0, -190), false, Aukerak);
        SortuBotoia(mainPanel.transform, "IrtenBotoia", "IRTEN", new Vector2(0, -300), false, Irten);

        EraikiProduktuak();
        ProduktuetatikItzuli();
    }

    private void EraikiProduktuak()
    {
        productPanel = new GameObject("ProduktuakPanela");
        productPanel.transform.SetParent(root.transform, false);
        RectTransform pp = productPanel.AddComponent<RectTransform>();
        pp.anchorMin = Vector2.zero; pp.anchorMax = Vector2.one; pp.offsetMin = Vector2.zero; pp.offsetMax = Vector2.zero;

        Image bg = SortuIrudia(productPanel.transform, "ProduktuakBG", menuBg, Vector2.zero, new Vector2(1920,1080), false);
        bg.rectTransform.anchorMin = Vector2.zero; bg.rectTransform.anchorMax = Vector2.one; bg.rectTransform.offsetMin = Vector2.zero; bg.rectTransform.offsetMax = Vector2.zero;

        SortuIrudia(productPanel.transform, "ProduktuenGoiburua", productBanner, new Vector2(0, 360), new Vector2(620,150), true);
        SortuTestua(productPanel.transform, "ProduktuakIzenburua", "PRODUKTUAK", new Vector2(0,360), new Vector2(600,100), 48, Color.black, true);
        SortuTestua(productPanel.transform, "Azalpena",
            "Aukeratu zer produktu harrapatu nahi duzun.\nKontuz: olioak eta plater hautsiak bizitza kentzen dute. 3 bizitza dituzu.",
            new Vector2(0, 255), new Vector2(1100,90), 30, Color.white, false);

        GameObject tx1 = SortuTxartela("HanburgesaTxartela", new Vector2(-310, -25));
        SortuIrudia(tx1.transform, "Hanburgesa", burger, new Vector2(0, 120), new Vector2(145,115), true);
        SortuTestua(tx1.transform, "HanburgesaTestua", "HANBURGESA\n\nPuntuak: +2\nDenbora: +0s", new Vector2(0,-75), new Vector2(350,180), 31, Color.white, true);
        SortuBotoia(tx1.transform, "HanburgesaAukeratu", "AUKERATU", new Vector2(0,-205), true, AukeratuHanburgesa, 250, 68, 28);

        GameObject tx2 = SortuTxartela("KafeaTxartela", new Vector2(310, -25));
        SortuIrudia(tx2.transform, "Kafea", coffee, new Vector2(0, 120), new Vector2(140,115), true);
        SortuTestua(tx2.transform, "KafeaTestua", "KAFEA\n\nPuntuak: +1\nDenbora: +0s", new Vector2(0,-75), new Vector2(350,180), 31, Color.white, true);
        SortuBotoia(tx2.transform, "KafeaAukeratu", "AUKERATU", new Vector2(0,-205), true, AukeratuKafea, 250, 68, 28);

        SortuBotoia(productPanel.transform, "ItzuliBotoia", "ITZULI", new Vector2(0,-430), false, ProduktuetatikItzuli);
    }

    private GameObject SortuTxartela(string izena, Vector2 pos)
    {
        Image img = SortuIrudia(productPanel.transform, izena, productCard, pos, new Vector2(430,520), true);
        return img.gameObject;
    }

    private Image SortuIrudia(Transform parent, string izena, Sprite sprite, Vector2 pos, Vector2 tam, bool preserve)
    {
        GameObject go = new GameObject(izena);
        go.transform.SetParent(parent, false);
        Image img = go.AddComponent<Image>();
        img.sprite = sprite;
        img.preserveAspect = preserve;
        img.raycastTarget = false;
        RectTransform rt = img.rectTransform;
        rt.anchorMin = new Vector2(0.5f,0.5f); rt.anchorMax = new Vector2(0.5f,0.5f);
        rt.anchoredPosition = pos; rt.sizeDelta = tam;
        return img;
    }

    private TextMeshProUGUI SortuTestua(Transform parent, string izena, string testua, Vector2 pos, Vector2 tam, int tamaina, Color kolorea, bool lodia)
    {
        GameObject go = new GameObject(izena);
        go.transform.SetParent(parent, false);
        TextMeshProUGUI t = go.AddComponent<TextMeshProUGUI>();
        t.text = testua;
        t.fontSize = tamaina;
        t.color = kolorea;
        t.alignment = TextAlignmentOptions.Center;
        t.raycastTarget = false;
        if (lodia) t.fontStyle = FontStyles.Bold;
        RectTransform rt = t.rectTransform;
        rt.anchorMin = new Vector2(0.5f,0.5f); rt.anchorMax = new Vector2(0.5f,0.5f);
        rt.anchoredPosition = pos; rt.sizeDelta = tam;
        return t;
    }

    private Button SortuBotoia(Transform parent, string izena, string testua, Vector2 pos, bool laranja, UnityEngine.Events.UnityAction ekintza, float w = 360f, float h = 82f, int fontSize = 34)
    {
        GameObject go = new GameObject(izena);
        go.transform.SetParent(parent, false);
        Image img = go.AddComponent<Image>();
        img.sprite = laranja ? btnOrange : btnDark;
        Button b = go.AddComponent<Button>();
        b.onClick.RemoveAllListeners();
        b.onClick.AddListener(ekintza);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f,0.5f); rt.anchorMax = new Vector2(0.5f,0.5f);
        rt.anchoredPosition = pos; rt.sizeDelta = new Vector2(w,h);
        SortuTestua(go.transform, "Testua", testua, Vector2.zero, new Vector2(w,h), fontSize, laranja ? Color.black : Color.white, true);
        return b;
    }

    public void Jolastu()
    {
        Time.timeScale = 1f;
        SukaldariBoot.jokoaMenuTik = true;
        StartCoroutine(KargatuJokoa());
    }

    private IEnumerator KargatuJokoa()
    {
        yield return null;
#if UNITY_EDITOR
        EditorSceneManager.LoadSceneInPlayMode("Assets/Scenes/JokoaEszena.unity", new LoadSceneParameters(LoadSceneMode.Single));
#else
        SceneManager.LoadScene("JokoaEszena");
#endif
    }

    public void Aukerak()
    {
        if (mainPanel != null) mainPanel.SetActive(false);
        if (productPanel != null) productPanel.SetActive(true);
    }

    public void ProduktuetatikItzuli()
    {
        if (productPanel != null) productPanel.SetActive(false);
        if (mainPanel != null) mainPanel.SetActive(true);
    }

    public void Itzuli() { ProduktuetatikItzuli(); }
    public void ItzuliMenuNagusia() { ProduktuetatikItzuli(); }

    public void AukeratuHanburgesa()
    {
        PlayerPrefs.SetInt("produktu_aukera", 1);
        PlayerPrefs.Save();
        Jolastu();
    }

    public void AukeratuKafea()
    {
        PlayerPrefs.SetInt("produktu_aukera", 2);
        PlayerPrefs.Save();
        Jolastu();
    }

    public void Irten()
    {
        Application.Quit();
    }
}
