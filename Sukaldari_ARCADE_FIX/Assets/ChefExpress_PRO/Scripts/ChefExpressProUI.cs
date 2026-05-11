
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class ChefExpressProUI : MonoBehaviour
{
    public Canvas canvas;
    
    [Header("Sprites - Backgrounds")]
    public Sprite kitchenBackground;
    public Sprite logo;
    public Sprite menuBoard;

    [Header("Sprites - Icons")]
    public Sprite burger;
    public Sprite coffee;
    public Sprite brokenPlate;
    public Sprite blackOil;
    public Sprite chefHappy;
    public Sprite chefSad;
    public Sprite starBig;
    public Sprite heartBroken;

    [Header("Sprites - UI")]
    public Sprite orangeButton;
    public Sprite darkButton;
    public Sprite popupPanel;
    public Sprite productBanner;
    public Sprite productCard;
    public Sprite progressBarFill;
    public Sprite progressBarEmpty;

    public Color orange = new Color(1f, 0.48f, 0.08f);
    public Color dark = new Color(0.03f, 0.025f, 0.02f, 0.94f);

    [Header("HUD Elements")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI levelText;
    public Image progressFill;

    void Awake()
    {
        // Ziurtatu Canvasa existitzen dela
        if (canvas == null)
        {
            canvas = Object.FindAnyObjectByType<Canvas>();
        }
    }

    void Start()
    {
        // Eszenaren arabera menu ezberdinak erakutsi
        string sceneName = SceneManager.GetActiveScene().name;
        if (sceneName == "HasieraEszena")
        {
            BuildMenu();
        }
        else if (sceneName == "JokoaEszena")
        {
            BuildHUD();
        }
    }

    public void BuildHUD()
    {
        // Ez dugu Clear() egiten HUDerako, jokoaren beste gauzak ez ezabatzeko
        // Baina HUD elementu zaharrak badaude, ezabatu edo berrerabili
        Transform existingHUD = canvas.transform.Find("HUD_Panel");
        if (existingHUD != null) DestroyImmediate(existingHUD.gameObject);

        GameObject hud = new GameObject("HUD_Panel");
        hud.transform.SetParent(canvas.transform, false);
        RectTransform rt = hud.AddComponent<RectTransform>();
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;

        // Goiko barra
        Img("HUD_Puntuak_Icon", burger, new Vector2(-280, -60), new Vector2(80, 80), hud.transform).GetComponent<RectTransform>().anchorMin = new Vector2(0.5f, 1f);
        scoreText = Txt("PuntuakTestua", "0", new Vector2(100, -60), 34, hud.transform, TextAlignmentOptions.Left);
        scoreText.GetComponent<RectTransform>().anchorMin = new Vector2(0, 1);
        
        timeText = Txt("DenboraTestua", "0", new Vector2(-100, -60), 34, hud.transform, TextAlignmentOptions.Right);
        timeText.GetComponent<RectTransform>().anchorMin = new Vector2(1, 1);

        levelText = Txt("MailaTestua", "MAILA: 1", new Vector2(40, -60), 34, hud.transform, TextAlignmentOptions.Center);
        levelText.GetComponent<RectTransform>().anchorMin = new Vector2(0.5f, 1);

        // Progress Bar
        GameObject pb = Img("ProgressBar_BG", progressBarEmpty, new Vector2(40, -100), new Vector2(400, 30), hud.transform);
        pb.GetComponent<RectTransform>().anchorMin = new Vector2(0.5f, 1);
        GameObject fill = Img("ProgressBar_Fill", progressBarFill, Vector2.zero, new Vector2(400, 30), pb.transform);
        progressFill = fill.GetComponent<Image>();
        progressFill.type = Image.Type.Filled;
        progressFill.fillMethod = Image.FillMethod.Horizontal;
        progressFill.fillAmount = 0;
        fill.GetComponent<RectTransform>().anchorMin = Vector2.zero;
        fill.GetComponent<RectTransform>().anchorMax = Vector2.one;
        fill.GetComponent<RectTransform>().offsetMin = Vector2.zero;
        fill.GetComponent<RectTransform>().offsetMax = Vector2.zero;
    }

    public void UpdateHUD(int score, float time, int level, float progress)
    {
        if (scoreText != null) scoreText.text = $"Puntuak: {score}";
        if (timeText != null) timeText.text = $"Denbora: {time:0}";
        if (levelText != null) levelText.text = $"MAILA: {level}";
        if (progressFill != null) progressFill.fillAmount = progress;
    }

    public void BuildMenu()
    {
        Clear();
        Img("Atzeko_planoa", kitchenBackground, Vector2.zero, new Vector2(1920, 1080));
        Img("Logoa_CHEF_EXPRESS", logo, new Vector2(0, 275), new Vector2(620, 380));
        Img("Eguneko_Menua", menuBoard, new Vector2(-650, -10), new Vector2(400, 400));
        Txt("MenuTestua", "EGUNEKO MENUA\n\n• Hanburgesa\n• Kafea\n• Akatsik gabe!", new Vector2(-650, -15), 28);
        Img("Sukaldaria", chefHappy, new Vector2(-530, -365), new Vector2(250, 250));
        Img("Dekorazioa_Kafea", coffee, new Vector2(420, -330), new Vector2(180, 180));
        Img("Dekorazioa_Hanburgesa", burger, new Vector2(660, -330), new Vector2(240, 200));
        
        Btn("JOKATU", new Vector2(0, -80), true).onClick.AddListener(Jolastu);
        Btn("PRODUKTUAK", new Vector2(0, -190), false).onClick.AddListener(BuildProducts);
        Btn("IRTEN", new Vector2(0, -300), false).onClick.AddListener(Irten);
    }

    public void BuildProducts()
    {
        Clear();
        Img("Atzeko_planoa", kitchenBackground, Vector2.zero, new Vector2(1920, 1080));
        Img("Goiburua_PRODUKTUAK", productBanner, new Vector2(0, 365), new Vector2(600, 160));
        Txt("ProduktuaIzenburua", "PRODUKTUAK", new Vector2(0, 375), 46);
        
        GameObject c1 = Img("Txartela_Hanburgesa", productCard, new Vector2(-300, 20), new Vector2(400, 450));
        Img("Hanburgesa", burger, new Vector2(0, 95), new Vector2(240, 180), c1.transform);
        Txt("HanburgesaTextua", "HANBURGERA\n\nPuntuak: +2\nMaila igoera azkarragoa", new Vector2(0, -110), 26, c1.transform);
        
        GameObject c2 = Img("Txartela_Kafea", productCard, new Vector2(300, 20), new Vector2(400, 450));
        Img("Kafea", coffee, new Vector2(0, 90), new Vector2(220, 180), c2.transform);
        Txt("KafeaTextua", "KAFEA\n\nPuntuak: +1\nEnergia ematen du", new Vector2(0, -110), 26, c2.transform);
        
        Btn("ITZULI", new Vector2(0, -365), false).onClick.AddListener(BuildMenu);
    }

    public void BuildGameOver(int puntuazioa, int errekorra)
    {
        Clear();
        Img("Overlay", null, Vector2.zero, new Vector2(1920, 1080)).GetComponent<Image>().color = new Color(0, 0, 0, 0.8f);
        Img("Panel", popupPanel, Vector2.zero, new Vector2(800, 600));
        Img("Icon", heartBroken, new Vector2(0, 150), new Vector2(150, 150));
        
        Txt("Title", "JOKOA AMAITU DA!", new Vector2(0, 20), 54);
        Txt("Score", $"PUNTUAK: {puntuazioa}", new Vector2(0, -60), 36);
        Txt("Record", $"ERREKORRA: {errekorra}", new Vector2(0, -120), 28).color = orange;
        
        Btn("BERRIRO", new Vector2(0, -220), true).onClick.AddListener(BerriroJolastu);
        Btn("MENU", new Vector2(0, -320), false).onClick.AddListener(HasieraraJoan);
    }

    public void BuildVictory(int puntuazioa, int errekorra)
    {
        Clear();
        Img("Overlay", null, Vector2.zero, new Vector2(1920, 1080)).GetComponent<Image>().color = new Color(0, 0, 0, 0.8f);
        Img("Panel", popupPanel, Vector2.zero, new Vector2(800, 600));
        Img("Icon", starBig, new Vector2(0, 150), new Vector2(180, 180));
        
        Txt("Title", "AMAIERA!", new Vector2(0, 20), 60);
        Txt("Score", $"PUNTUAK: {puntuazioa}", new Vector2(0, -60), 36);
        Txt("Record", $"ERREKORRA: {errekorra}", new Vector2(0, -120), 28).color = orange;
        
        Btn("BERRIRO", new Vector2(0, -220), true).onClick.AddListener(BerriroJolastu);
        Btn("MENU", new Vector2(0, -320), false).onClick.AddListener(HasieraraJoan);
    }

    // Ekintzak
    public void Jolastu() { SceneManager.LoadScene("JokoaEszena"); }
    public void BerriroJolastu() { SceneManager.LoadScene(SceneManager.GetActiveScene().name); }
    public void HasieraraJoan() { SceneManager.LoadScene("HasieraEszena"); }
    public void Irten() { Application.Quit(); }

    // Laguntzaileak
    GameObject Img(string name, Sprite sp, Vector2 pos, Vector2 size, Transform parent = null)
    {
        GameObject g = new GameObject(name);
        g.transform.SetParent(parent ? parent : canvas.transform, false);
        Image im = g.AddComponent<Image>();
        im.sprite = sp;
        if (sp == null) im.color = Color.clear;
        im.preserveAspect = true;
        RectTransform rt = g.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        return g;
    }

    TextMeshProUGUI Txt(string name, string text, Vector2 pos, int fontSize, Transform parent = null, TextAlignmentOptions align = TextAlignmentOptions.Center)
    {
        GameObject g = new GameObject(name);
        g.transform.SetParent(parent ? parent : canvas.transform, false);
        TextMeshProUGUI t = g.AddComponent<TextMeshProUGUI>();
        t.text = text;
        t.fontSize = fontSize;
        t.alignment = align;
        t.color = Color.white;
        RectTransform rt = g.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(1000, 150);
        return t;
    }

    Button Btn(string label, Vector2 pos, bool orangeStyle = true)
    {
        GameObject g = Img("Botoia_" + label, orangeStyle ? orangeButton : darkButton, pos, new Vector2(340, 90));
        Button b = g.AddComponent<Button>();
        
        // Animazio efektua (botoia sakatzean)
        ColorBlock cb = b.colors;
        cb.pressedColor = new Color(0.7f, 0.7f, 0.7f);
        cb.highlightedColor = new Color(1.1f, 1.1f, 1.1f);
        b.colors = cb;

        // Eskala animazioa (opcional, script bidez hobeto)
        b.gameObject.AddComponent<ButtonAnimation>();

        TextMeshProUGUI t = Txt("Testua_" + label, label, Vector2.zero, 36, g.transform);
        t.color = orangeStyle ? Color.black : Color.white;
        t.raycastTarget = false;
        return b;
    }
    public void Clear()
    {
        if (canvas == null) return;
        for (int i = canvas.transform.childCount - 1; i >= 0; i--)
            Destroy(canvas.transform.GetChild(i).gameObject);
    }
}

// Botoientzako animazio script laguntzailea
public class ButtonAnimation : MonoBehaviour, UnityEngine.EventSystems.IPointerEnterHandler, UnityEngine.EventSystems.IPointerExitHandler, UnityEngine.EventSystems.IPointerDownHandler, UnityEngine.EventSystems.IPointerUpHandler
{
    public void OnPointerEnter(UnityEngine.EventSystems.PointerEventData eventData) { transform.localScale = Vector3.one * 1.05f; }
    public void OnPointerExit(UnityEngine.EventSystems.PointerEventData eventData) { transform.localScale = Vector3.one; }
    public void OnPointerDown(UnityEngine.EventSystems.PointerEventData eventData) { transform.localScale = Vector3.one * 0.95f; }
    public void OnPointerUp(UnityEngine.EventSystems.PointerEventData eventData) { transform.localScale = Vector3.one * 1.05f; }
}
