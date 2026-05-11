
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using System.Collections;
#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

public class JokoKudeatzailea : MonoBehaviour
{
    public static JokoKudeatzailea Unekoa { get; private set; }
    public static float ObjektuAbiaduraBiderkatzailea { get; private set; } = 1f;
    public static int GehienezkoMaila { get; private set; } = 5;

    [Header("Jokoa")]
    public int puntuak = 0;
    public float denbora = 300f;
    public int maila = 1;
    public int mailaPuntuak = 0;
    public int[] mailaHelburuak = new int[5] { 8, 12, 18, 25, 35 };
    public bool jolasean = true;
    public int biziak = 3;
    public int gehienezkoBiziak = 3;

    [Header("UI zaharrekin bateragarritasuna")]
    public Sprite uiAtlas;
    public AudioSource audioIturria;
    public TMP_Text puntuakTestua;
    public TMP_Text denboraTestua;
    public TMP_Text mailaTestua;
    public TMP_Text amaieraTestua;
    public TMP_Text errekorTestua;
    public GameObject amaieraPanela;

    private Canvas canvas;
    private Image progressFill;
    private TextMeshProUGUI hudPuntuak, hudDenbora, hudMaila, hudBiziak, popupText;
    private GameObject finalPanel;
    private Sprite bg, burger, coffee, oil, plate, chef, chefSad, star, heart, btnOrange, btnDark, popupSprite;
    private const string ErrekorGakoa = "errekorra";

    private void Awake()
    {
        if (Unekoa != null && Unekoa != this)
        {
            Destroy(gameObject);
            return;
        }
        Unekoa = this;
    }

    private void Start()
    {
        HasieratuBerriz();
    }


    private bool ArcadeBerdea()
    {
        return Input.GetKeyDown(KeyCode.T) || Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1);
    }

    private bool ArcadeGorria()
    {
        return Input.GetKeyDown(KeyCode.H) || Input.GetKeyDown(KeyCode.Alpha5) || Input.GetKeyDown(KeyCode.Keypad5);
    }

    private void ArcadeTeklatuBotoiak()
    {
        // Arcade teklatu modua.
        // Berdea = T / 1 / NumPad1 -> partida amaituta dagoenean berriro hasi.
        // Gorria = H / 5 / NumPad5 -> menu nagusira.
        if (!jolasean && ArcadeBerdea())
        {
            BerriroJolastu();
        }

        if (ArcadeGorria())
        {
            HasieraraJoan();
        }
    }


    private void Update()
    {
        ArcadeTeklatuBotoiak();
        if (!jolasean) return;

        denbora -= Time.deltaTime;
        if (denbora <= 0f)
        {
            denbora = 0f;
            JokoaAmaitu(false);
            return;
        }

        EguneratuUI();
    }

    public void HasieratuBerriz()
    {
        Time.timeScale = 1f;
        puntuak = 0;
        biziak = gehienezkoBiziak;
        maila = 1;
        mailaPuntuak = 0;
        denbora = 300f;
        jolasean = true;
        ObjektuAbiaduraBiderkatzailea = 1f;

        KargatuSpriteak();
        KonponduKamera();
        ZiurtatuEventSystema();
        GarbituMenuCanvasak();
        GarbituObjektuak();
        ZiurtatuCanvas();
        ZiurtatuAtzekoPlanoa();
        ZiurtatuHUD();
        ZiurtatuSukaldaria();
        ZiurtatuSortzailea();
        EguneratuUI();
    }

    private void KargatuSpriteak()
    {
        bg = LortuSpritea("joko_bg");
        if (bg == null) bg = LortuSpritea("atzeko_planoa");
        burger = LortuSpritea("hanburgesa");
        coffee = LortuSpritea("kafea");
        oil = LortuSpritea("olioa");
        plate = LortuSpritea("plater_haustua");
        chef = LortuSpritea("sukaldaria");
        chefSad = LortuSpritea("sukaldaria_triste");
        star = LortuSpritea("izarra");
        heart = LortuSpritea("bihotz_apurtua");
        btnOrange = LortuSpritea("btn_orange_clean");
        btnDark = LortuSpritea("btn_dark_clean");
        popupSprite = LortuSpritea("popup_panel_clean");
    }

    private Sprite LortuSpritea(string izena)
    {
        Sprite sp = Resources.Load<Sprite>(izena);
        if (sp != null) return sp;
        Texture2D tex = Resources.Load<Texture2D>(izena);
        if (tex == null) return null;
        return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f,0.5f), 100f);
    }

    private void KonponduKamera()
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            GameObject go = new GameObject("Main Camera");
            go.tag = "MainCamera";
            cam = go.AddComponent<Camera>();
        }
        cam.orthographic = true;
        cam.orthographicSize = 5f;
        cam.transform.position = new Vector3(0,0,-10);
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Color.black;
        if (cam.GetComponent<AudioListener>() == null) cam.gameObject.AddComponent<AudioListener>();
    }

    private void ZiurtatuEventSystema()
    {
        if (FindAnyObjectByType<EventSystem>() != null) return;
        GameObject go = new GameObject("EventSystem");
        go.AddComponent<EventSystem>();
        go.AddComponent<StandaloneInputModule>();
    }

    private void GarbituMenuCanvasak()
    {
        // Garbitu aurreko UI guztia: honela desagertzen da erdian agertzen zen "0" zaharra.
        Canvas[] all = FindObjectsByType<Canvas>(FindObjectsSortMode.None);
        foreach (Canvas c in all)
        {
            if (c != null && c.name != "Sukaldari_Joko_FINAL_Canvas")
                Destroy(c.gameObject);
        }

        string[] izenak = new string[]
        {
            "UI_MANAGER", "Canvas_PRO_Euskara", "Sukaldari_Menu_FINAL_Canvas",
            "Sukaldari_Menu_FINAL_Root", "MenuaKudeatu_AUTO"
        };

        foreach (string iz in izenak)
        {
            GameObject g = GameObject.Find(iz);
            if (g != null) Destroy(g);
        }
    }

    private void GarbituObjektuak()
    {
        ObjektuDatuak[] datuak = FindObjectsByType<ObjektuDatuak>(FindObjectsSortMode.None);
        foreach (ObjektuDatuak d in datuak)
            if (d != null) Destroy(d.gameObject);
    }

    private void ZiurtatuCanvas()
    {
        canvas = GameObject.Find("Sukaldari_Joko_FINAL_Canvas")?.GetComponent<Canvas>();
        if (canvas == null)
        {
            GameObject go = new GameObject("Sukaldari_Joko_FINAL_Canvas");
            canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.overrideSorting = true;
            canvas.sortingOrder = 4000;
            CanvasScaler scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920,1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            go.AddComponent<GraphicRaycaster>();
        }
    }

    private void ZiurtatuAtzekoPlanoa()
    {
        GameObject go = GameObject.Find("JokoAtzekoPlanoa_FINAL");
        if (go == null) go = new GameObject("JokoAtzekoPlanoa_FINAL");
        SpriteRenderer sr = go.GetComponent<SpriteRenderer>();
        if (sr == null) sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = bg;
        sr.sortingOrder = -100;
        go.transform.position = new Vector3(0,0,10);

        if (bg != null)
        {
            Camera cam = Camera.main;
            float camH = cam.orthographicSize * 2f;
            float camW = camH * cam.aspect;
            float scale = Mathf.Max(camW / bg.bounds.size.x, camH / bg.bounds.size.y) * 1.03f;
            go.transform.localScale = new Vector3(scale, scale, 1);
        }
    }

    private void ZiurtatuHUD()
    {
        // Ez sortu bikoiztuta
        if (GameObject.Find("HUD_Puntuak") != null) return;

        // Atzeko banda iluna testuak argi ikusteko
        GameObject leftBand = new GameObject("HUD_LeftBand");
        leftBand.transform.SetParent(canvas.transform, false);
        Image leftImg = leftBand.AddComponent<Image>();
        leftImg.color = new Color(0f, 0f, 0f, 0.28f);
        RectTransform lrt = leftImg.rectTransform;
        lrt.anchorMin = new Vector2(0f, 1f); lrt.anchorMax = new Vector2(0f, 1f); lrt.pivot = new Vector2(0f, 1f);
        lrt.anchoredPosition = new Vector2(18f, -14f); lrt.sizeDelta = new Vector2(320f, 118f);

        GameObject rightBand = new GameObject("HUD_RightBand");
        rightBand.transform.SetParent(canvas.transform, false);
        Image rightImg = rightBand.AddComponent<Image>();
        rightImg.color = new Color(0f, 0f, 0f, 0.28f);
        RectTransform rrt = rightImg.rectTransform;
        rrt.anchorMin = new Vector2(1f, 1f); rrt.anchorMax = new Vector2(1f, 1f); rrt.pivot = new Vector2(1f, 1f);
        rrt.anchoredPosition = new Vector2(-18f, -14f); rrt.sizeDelta = new Vector2(320f, 70f);

        hudPuntuak = SortuTestua(canvas.transform, "HUD_Puntuak", "Puntuak: 0", new Vector2(34, -30), new Vector2(290, 44), 28, TextAlignmentOptions.Left);
        Ainguratu(hudPuntuak.rectTransform, new Vector2(0,1), new Vector2(0,1));

        hudBiziak = SortuTestua(canvas.transform, "HUD_Biziak", "Biziak: 3/3", new Vector2(34, -72), new Vector2(290, 40), 26, TextAlignmentOptions.Left);
        Ainguratu(hudBiziak.rectTransform, new Vector2(0,1), new Vector2(0,1));

        hudDenbora = SortuTestua(canvas.transform, "HUD_Denbora", "Denbora: 05:00", new Vector2(-34, -30), new Vector2(290, 44), 28, TextAlignmentOptions.Right);
        Ainguratu(hudDenbora.rectTransform, new Vector2(1,1), new Vector2(1,1));

        hudMaila = SortuTestua(canvas.transform, "HUD_Maila", "MAILA: 1   0/8", new Vector2(0, -24), new Vector2(620, 44), 30, TextAlignmentOptions.Center);
        Ainguratu(hudMaila.rectTransform, new Vector2(0.5f,1), new Vector2(0.5f,1));

        GameObject bgBar = new GameObject("MailaBarraBG");
        bgBar.transform.SetParent(canvas.transform, false);
        Image barBg = bgBar.AddComponent<Image>();
        barBg.color = new Color(0f,0f,0f,0.75f);
        RectTransform brt = barBg.rectTransform;
        brt.anchorMin = new Vector2(0.5f,1); brt.anchorMax = new Vector2(0.5f,1); brt.pivot = new Vector2(0.5f,1f);
        brt.anchoredPosition = new Vector2(0,-68); brt.sizeDelta = new Vector2(500,26);

        GameObject fill = new GameObject("MailaBarraFill");
        fill.transform.SetParent(bgBar.transform, false);
        progressFill = fill.AddComponent<Image>();
        progressFill.color = new Color(1f,0.48f,0.08f,1f);
        progressFill.type = Image.Type.Filled;
        progressFill.fillMethod = Image.FillMethod.Horizontal;
        progressFill.fillAmount = 0f;
        RectTransform frt = progressFill.rectTransform;
        frt.anchorMin = Vector2.zero; frt.anchorMax = Vector2.one;
        frt.offsetMin = new Vector2(3,3); frt.offsetMax = new Vector2(-3,-3);

        popupText = SortuTestua(canvas.transform, "PuntuPopup", "", new Vector2(0,-122), new Vector2(600,70), 42, TextAlignmentOptions.Center);
        popupText.color = new Color(1f,0.75f,0.18f,0f);
        Ainguratu(popupText.rectTransform, new Vector2(0.5f,1), new Vector2(0.5f,1));
    }

    private void ZiurtatuSukaldaria()
    {
        GameObject player = GameObject.Find("Sukaldaria");
        if (player == null) player = GameObject.Find("Jokalaria");
        if (player == null) player = new GameObject("Sukaldaria");

        SpriteRenderer sr = player.GetComponent<SpriteRenderer>();
        if (sr == null) sr = player.AddComponent<SpriteRenderer>();
        sr.sprite = chef;
        sr.sortingOrder = 10;
        player.transform.position = new Vector3(0, -3.2f, 0);
        player.transform.localScale = Vector3.one * 0.9f;

        if (player.GetComponent<BoxCollider2D>() == null)
        {
            BoxCollider2D bc = player.AddComponent<BoxCollider2D>();
            bc.size = new Vector2(0.9f, 1.0f);
            bc.isTrigger = true;
        }
        if (player.GetComponent<Rigidbody2D>() == null)
        {
            Rigidbody2D rb = player.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0;
            rb.freezeRotation = true;
        }
        if (player.GetComponent<JokalariaMugitu>() == null)
            player.AddComponent<JokalariaMugitu>();
        if (player.GetComponent<TalkaKudeatzailea>() == null)
            player.AddComponent<TalkaKudeatzailea>();
    }

    private void ZiurtatuSortzailea()
    {
        ObjektuSortzailea s = FindAnyObjectByType<ObjektuSortzailea>();
        if (s == null)
        {
            GameObject go = new GameObject("ObjektuSortzailea");
            s = go.AddComponent<ObjektuSortzailea>();
        }

        s.objektuak = new ObjektuSortzailea.SortzekoObjektua[4];
        s.objektuak[0] = new ObjektuSortzailea.SortzekoObjektua { prefaba = SortuPrefabRuntime("Hanburgesa", burger, true, 2, 0, 0.58f), aukera = 0.40f };
        s.objektuak[1] = new ObjektuSortzailea.SortzekoObjektua { prefaba = SortuPrefabRuntime("Kafea", coffee, true, 1, 0, 0.54f), aukera = 0.30f };
        s.objektuak[2] = new ObjektuSortzailea.SortzekoObjektua { prefaba = SortuPrefabRuntime("Olioa", oil, false, 0, 0, 0.58f), aukera = 0.18f };
        s.objektuak[3] = new ObjektuSortzailea.SortzekoObjektua { prefaba = SortuPrefabRuntime("Plater_Haustua", plate, false, 0, 0, 0.58f), aukera = 0.12f };
        s.yAltuera = 5.7f;
        s.xMarjina = 0.8f;
        s.hasierakoTartea = 1.1f;
        s.gutxienekoTartea = 0.45f;
        s.txarProbabilitatea = 0.30f;
        s.EzarriMaila(maila);
    }

    private GameObject SortuPrefabRuntime(string izena, Sprite sp, bool ona, int puntu, int denboraGehitu, float scale)
    {
        GameObject go = new GameObject(izena);
        go.SetActive(false);
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sp;
        sr.sortingOrder = 20;
        go.transform.localScale = Vector3.one * scale;

        CircleCollider2D col = go.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.45f;

        Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        rb.freezeRotation = true;

        ObjektuDatuak datu = go.AddComponent<ObjektuDatuak>();
        datu.puntuagarria = ona;
        datu.puntuak = puntu;
        datu.denboraGehitu = denboraGehitu;

        ObjektuaErori erori = go.AddComponent<ObjektuaErori>();
        erori.abiadura = 3.3f;
        erori.bizitzaMugaY = -5.8f;

        DontDestroyOnLoad(go);
        return go;
    }

    public void PuntuakGehitu(int kop)
    {
        if (!jolasean) return;
        puntuak += kop;
        if (puntuak < 0) puntuak = 0;

        if (kop > 0)
        {
            mailaPuntuak += kop;
            int helburua = LortuMailaHelburua(maila);
            if (mailaPuntuak >= helburua)
            {
                if (maila >= GehienezkoMaila) JokoaAmaitu(true);
                else
                {
                    maila++;
                    mailaPuntuak = 0;
                    ObjektuAbiaduraBiderkatzailea = 1f + (maila - 1) * 0.32f;
                    ObjektuSortzailea s = FindAnyObjectByType<ObjektuSortzailea>();
                    if (s != null) s.EzarriMaila(maila);
                    ErakutsiPopup("+ MAILA " + maila, new Color(1f,0.75f,0.18f,1f));
                }
            }
            else ErakutsiPopup("+" + kop + " puntu", new Color(1f,0.75f,0.18f,1f));
        }
        else if (kop < 0)
        {
            ErakutsiPopup(kop + " puntu", new Color(1f,0.18f,0.12f,1f));
        }

        EguneratuUI();
    }

    public void DenboraGehitu(float seg)
    {
        if (!jolasean) return;
        denbora += seg;
        ErakutsiPopup("+" + Mathf.RoundToInt(seg) + "s", new Color(0.25f,0.75f,1f,1f));
        EguneratuUI();
    }

    public void ObjektuTxarraJo()
    {
        BiziakKendu(1);
    }

    public void BiziakKendu(int kop)
    {
        if (!jolasean) return;
        biziak -= Mathf.Max(1, kop);
        biziak = Mathf.Clamp(biziak, 0, gehienezkoBiziak);
        ErakutsiPopup("-1 bizitza", new Color(1f, 0.18f, 0.12f, 1f));
        EguneratuUI();

        if (biziak <= 0)
            JokoaAmaitu(false);
    }

    public void JokoaAmaitu()
    {
        JokoaAmaitu(false);
    }

    private void JokoaAmaitu(bool irabazi)
    {
        if (!jolasean) return;
        jolasean = false;

        int errekorra = PlayerPrefs.GetInt(ErrekorGakoa, 0);
        if (puntuak > errekorra)
        {
            errekorra = puntuak;
            PlayerPrefs.SetInt(ErrekorGakoa, errekorra);
            PlayerPrefs.Save();
        }

        EraikiAmaiera(irabazi, errekorra);
    }

    public void JokoaIrabazi()
    {
        JokoaAmaitu(true);
    }

    private int LortuMailaHelburua(int m)
    {
        if (mailaHelburuak == null || mailaHelburuak.Length == 0) return 8;
        int idx = Mathf.Clamp(m - 1, 0, mailaHelburuak.Length - 1);
        return mailaHelburuak[idx];
    }

    private void EguneratuUI()
    {
        int helburua = LortuMailaHelburua(maila);
        if (hudPuntuak != null) hudPuntuak.text = "Puntuak: " + puntuak;
        if (hudDenbora != null) hudDenbora.text = "Denbora: " + FormatDenbora(denbora);
        if (hudMaila != null) hudMaila.text = "MAILA: " + maila + "   " + mailaPuntuak + "/" + helburua;
        if (hudBiziak != null) hudBiziak.text = "Biziak: " + biziak + "/" + gehienezkoBiziak;
        if (progressFill != null) progressFill.fillAmount = Mathf.Clamp01((float)mailaPuntuak / Mathf.Max(1, helburua));
    }

    private void EraikiAmaiera(bool irabazi, int errekorra)
    {
        if (finalPanel != null) Destroy(finalPanel);

        finalPanel = new GameObject("AmaieraPanela_FINAL");
        finalPanel.transform.SetParent(canvas.transform, false);
        RectTransform rt = finalPanel.AddComponent<RectTransform>();
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;

        Image dark = finalPanel.AddComponent<Image>();
        dark.color = new Color(0,0,0,0.58f);

        Image panel = SortuIrudia(finalPanel.transform, "Popup", popupSprite, Vector2.zero, new Vector2(780,460), false, new Vector2(0.5f,0.5f), new Vector2(0.5f,0.5f));

        if (irabazi)
        {
            SortuIrudia(panel.transform, "Izarra1", star, new Vector2(-135,145), new Vector2(90,90), true, new Vector2(0.5f,0.5f), new Vector2(0.5f,0.5f));
            SortuIrudia(panel.transform, "Izarra2", star, new Vector2(0,165), new Vector2(120,120), true, new Vector2(0.5f,0.5f), new Vector2(0.5f,0.5f));
            SortuIrudia(panel.transform, "Izarra3", star, new Vector2(135,145), new Vector2(90,90), true, new Vector2(0.5f,0.5f), new Vector2(0.5f,0.5f));
            SortuTestua(panel.transform, "Amaiera", "AMAIERA!", new Vector2(0,65), new Vector2(700,70), 56, TextAlignmentOptions.Center);
            SortuBotoia(panel.transform, "MenuBotoia", "MENU", new Vector2(170,-160), false, HasieraraJoan);
        }
        else
        {
            SortuIrudia(panel.transform, "Bihotza", heart, new Vector2(0,145), new Vector2(115,115), true, new Vector2(0.5f,0.5f), new Vector2(0.5f,0.5f));
            SortuTestua(panel.transform, "Amaiera", "JOKOA AMAITU DA!", new Vector2(0,55), new Vector2(720,75), 44, TextAlignmentOptions.Center);
            SortuTestua(panel.transform, "Arrazoia", "Bizitza guztiak galdu dituzu", new Vector2(0,5), new Vector2(720,55), 28, TextAlignmentOptions.Center);
            SortuBotoia(panel.transform, "MenuBotoia", "MENU", new Vector2(170,-160), false, HasieraraJoan);
        }

        SortuTestua(panel.transform, "PuntuakFinal", "Puntuak: " + puntuak + "\nErrekorra: " + errekorra, new Vector2(0,-40), new Vector2(700,110), 34, TextAlignmentOptions.Center);
        SortuBotoia(panel.transform, "BerriroBotoia", "BERRIRO", irabazi ? new Vector2(-170,-160) : new Vector2(-170,-160), true, BerriroJolastu);
    }

    private void ErakutsiPopup(string txt, Color c)
    {
        if (popupText == null) return;
        StopAllCoroutines();
        StartCoroutine(PopupCo(txt, c));
    }

    private IEnumerator PopupCo(string txt, Color c)
    {
        popupText.text = txt;
        c.a = 1f;
        popupText.color = c;
        yield return new WaitForSeconds(0.8f);
        for (float t=0; t<0.35f; t+=Time.deltaTime)
        {
            Color cc = popupText.color;
            cc.a = Mathf.Lerp(1f, 0f, t/0.35f);
            popupText.color = cc;
            yield return null;
        }
        Color end = popupText.color; end.a = 0f; popupText.color = end;
    }

    public void BerriroJolastu()
    {
        // Berriro hasi eszena kargatu gabe, erroreak saihesteko.
        Time.timeScale = 1f;

        if (finalPanel != null)
        {
            Destroy(finalPanel);
            finalPanel = null;
        }

        if (amaieraPanela != null)
        {
            amaieraPanela.SetActive(false);
        }

        if (amaieraTestua != null)
        {
            amaieraTestua.gameObject.SetActive(false);
        }

        HasieratuBerriz();
    }

    public void HasieraraJoan()
    {
        Time.timeScale = 1f;
#if UNITY_EDITOR
        EditorSceneManager.LoadSceneInPlayMode("Assets/Scenes/HasieraEszena.unity", new LoadSceneParameters(LoadSceneMode.Single));
#else
        SceneManager.LoadScene("HasieraEszena");
#endif
    }

    private string FormatDenbora(float seg)
    {
        int osoa = Mathf.Max(0, Mathf.CeilToInt(seg));
        int min = osoa / 60;
        int sec = osoa % 60;
        return min.ToString("00") + ":" + sec.ToString("00");
    }

    private TextMeshProUGUI SortuTestua(Transform parent, string izena, string testua, Vector2 pos, Vector2 tam, int tamaina, TextAlignmentOptions align)
    {
        GameObject go = new GameObject(izena);
        go.transform.SetParent(parent, false);
        TextMeshProUGUI t = go.AddComponent<TextMeshProUGUI>();
        t.text = testua;
        t.fontSize = tamaina;
        t.color = Color.white;
        t.fontStyle = FontStyles.Bold;
        t.alignment = align;
        t.raycastTarget = false;
        RectTransform rt = t.rectTransform;
        rt.anchorMin = new Vector2(0.5f,0.5f); rt.anchorMax = new Vector2(0.5f,0.5f);
        rt.anchoredPosition = pos; rt.sizeDelta = tam;
        return t;
    }

    private Image SortuIrudia(Transform parent, string izena, Sprite sp, Vector2 pos, Vector2 tam, bool preserve, Vector2 aMin, Vector2 aMax)
    {
        GameObject go = new GameObject(izena);
        go.transform.SetParent(parent, false);
        Image img = go.AddComponent<Image>();
        img.sprite = sp;
        img.preserveAspect = preserve;
        img.raycastTarget = false;
        RectTransform rt = img.rectTransform;
        rt.anchorMin = aMin; rt.anchorMax = aMax; rt.anchoredPosition = pos; rt.sizeDelta = tam;
        return img;
    }

    private Button SortuBotoia(Transform parent, string izena, string testua, Vector2 pos, bool laranja, UnityEngine.Events.UnityAction ekintza)
    {
        GameObject go = new GameObject(izena);
        go.transform.SetParent(parent, false);
        Image img = go.AddComponent<Image>();
        img.sprite = laranja ? btnOrange : btnDark;
        Button b = go.AddComponent<Button>();
        b.onClick.AddListener(ekintza);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f,0.5f); rt.anchorMax = new Vector2(0.5f,0.5f);
        rt.anchoredPosition = pos; rt.sizeDelta = new Vector2(300,78);
        SortuTestua(go.transform, "Testua", testua, Vector2.zero, new Vector2(300,78), 32, TextAlignmentOptions.Center);
        return b;
    }

    private void Ainguratu(RectTransform rt, Vector2 min, Vector2 max)
    {
        rt.anchorMin = min;
        rt.anchorMax = max;
        rt.pivot = new Vector2((min.x + max.x) * 0.5f, (min.y + max.y) * 0.5f);
    }

    public bool BabesaAktibo() { return false; }
    public void FxPuntuak(Vector3 pos, int p) {}
    public void FxKolpea(Vector3 pos) {}
    public void FxBabesarekin(Vector3 pos) {}
    public void FxSaihestu(Vector3 pos) {}
    public void ZiurtatuUIOsagaiak() { if (canvas == null) ZiurtatuCanvas(); if (hudPuntuak == null) ZiurtatuHUD(); }
}
