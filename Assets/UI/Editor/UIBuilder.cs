using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem.UI;
#endif

// Builds the whole Canvas UI (HUD, menus, results, shop) in the open scene and wires everything up.
public static class UIBuilder
{
    static Color Hex(string h, float a = 1f) { Color c; ColorUtility.TryParseHtmlString("#" + h, out c); c.a = a; return c; }
    static Color Ink, Card, BarBg, Cream, Muted, Coffee, Green, Red, Blue, Gold, Dark;
    static TMP_FontAsset heading, body;
    static Sprite sprite;
    static UIManager mgr;

    // ================= menu items =================
    [MenuItem("Cafe UI/2 - Build UI In Open Scene", false, 2)]
    static void Build()
    {
        if (GameObject.Find("UICanvas") != null)
        {
            if (!EditorUtility.DisplayDialog("Cafe UI", "A UICanvas already exists in this scene. Delete it and build a new one?", "Rebuild", "Cancel")) return;
            RemoveExisting();
        }

        Ink = Hex("1F1B18", 0.92f); Card = Hex("2B2521"); BarBg = Hex("3D342D"); Cream = Hex("F3E9DC"); Muted = Hex("B9AB9B");
        Coffee = Hex("D98E32"); Green = Hex("7FB069"); Red = Hex("C8553D"); Blue = Hex("4A90B8"); Gold = Hex("FFE066"); Dark = Hex("1F1B18");
        heading = FindFont("Heading_SDF", "Bungee"); body = FindFont("Body_SDF", "Nunito");
        sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        EnsureFolder("Assets/UI"); EnsureFolder("Assets/UI/Prefabs");

        TMP_Text labelPrefab = MakeLabelPrefab();

        // ---- canvas ----
        GameObject cv = new GameObject("UICanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        cv.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler sc = cv.GetComponent<CanvasScaler>();
        sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        sc.referenceResolution = new Vector2(1920, 1080);
        sc.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        sc.matchWidthOrHeight = 0.5f;
        mgr = cv.AddComponent<UIManager>();
        EnsureEventSystem();

        // ---- screens ----
        mgr.hud = BuildHud(cv.transform, labelPrefab);
        mgr.mainMenu = BuildMainMenu(cv.transform);
        mgr.pause = BuildPause(cv.transform);
        mgr.win = BuildResult(cv.transform, "Win", "THE CAFE SURVIVED!", Green, "THE CAFE SURVIVED!", true);
        mgr.lose = BuildResult(cv.transform, "Lose", "REPUTATION RUINED", Red, "REPUTATION RUINED", false);
        mgr.levelComplete = BuildLevelComplete(cv.transform);
        mgr.shop = BuildShop(cv.transform);
        mgr.startView = UIManager.View.Hud;
        mgr.watchGame = true;
        mgr.gameplayScene = SceneManager.GetActiveScene().name;
        mgr.menuScene = "MainMenu";

        mgr.mainMenu.SetActive(false); mgr.pause.SetActive(false); mgr.win.SetActive(false);
        mgr.lose.SetActive(false); mgr.levelComplete.SetActive(false); mgr.shop.SetActive(false);
        foreach (Transform t in cv.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = LayerMask.NameToLayer("UI");

        // ---- tester (sandbox only, lives OUTSIDE the prefab) ----
        PrefabUtility.SaveAsPrefabAssetAndConnect(cv, "Assets/UI/Prefabs/UICanvas.prefab", InteractionMode.AutomatedAction);
        GameObject tester = new GameObject("UITester");
        tester.AddComponent<UITester>().ui = cv.GetComponent<UIManager>();

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Selection.activeGameObject = cv;
        EditorUtility.DisplayDialog("Cafe UI", "UI built!\n\n1. Press Ctrl+S to save the scene.\n2. Press Play.\n\nTest keys while playing: 1 Main menu, 2 Pause, 3 Win, 4 Lose, 5 Level complete, 6 Shop, 7 HUD. Esc pauses.", "OK");
    }

    [MenuItem("Cafe UI/3 - Add Open Scene To Build Settings (local only)", false, 3)]
    static void AddToBuild()
    {
        string path = SceneManager.GetActiveScene().path;
        if (string.IsNullOrEmpty(path)) { EditorUtility.DisplayDialog("Cafe UI", "Save the scene first (Ctrl+S).", "OK"); return; }
        List<EditorBuildSettingsScene> list = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        foreach (EditorBuildSettingsScene s in list) if (s.path == path) { EditorUtility.DisplayDialog("Cafe UI", "Already in Build Settings.", "OK"); return; }
        list.Add(new EditorBuildSettingsScene(path, true));
        EditorBuildSettings.scenes = list.ToArray();
        EditorUtility.DisplayDialog("Cafe UI", "Added. Do NOT commit ProjectSettings/EditorBuildSettings.asset to Git.", "OK");
    }

    [MenuItem("Cafe UI/Remove UI From Open Scene", false, 20)]
    static void RemoveMenu() { RemoveExisting(); EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene()); }

    static void RemoveExisting()
    {
        GameObject a = GameObject.Find("UICanvas"); if (a != null) Object.DestroyImmediate(a);
        GameObject b = GameObject.Find("UITester"); if (b != null) Object.DestroyImmediate(b);
    }

    // ================= helpers =================
    static TMP_FontAsset FindFont(string exact, string contains)
    {
        TMP_FontAsset fallback = null;
        foreach (string g in AssetDatabase.FindAssets("t:TMP_FontAsset"))
        {
            TMP_FontAsset f = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetDatabase.GUIDToAssetPath(g));
            if (f == null) continue;
            if (f.name == exact) return f;
            if (f.name.ToLower().Contains(contains.ToLower())) fallback = f;
        }
        if (fallback != null) return fallback;
        Debug.LogWarning("Cafe UI: font '" + exact + "' not found, using the TMP default font. Create it as in Part 2.1 of the guide and rebuild.");
        return TMP_Settings.defaultFontAsset;
    }

    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        int i = path.LastIndexOf('/');
        EnsureFolder(path.Substring(0, i));
        AssetDatabase.CreateFolder(path.Substring(0, i), path.Substring(i + 1));
    }

    static void EnsureEventSystem()
    {
        if (Object.FindObjectsByType<EventSystem>(FindObjectsSortMode.None).Length > 0) return;
        GameObject es = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
        es.AddComponent<InputSystemUIInputModule>();
#else
        es.AddComponent<StandaloneInputModule>();
#endif
    }

    static GameObject Obj(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go;
    }

    static RectTransform R(GameObject go) { return (RectTransform)go.transform; }

    static void Full(GameObject go, float pad = 0f)
    {
        RectTransform r = R(go);
        r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one;
        r.offsetMin = new Vector2(pad, pad); r.offsetMax = new Vector2(-pad, -pad);
    }

    static void Place(GameObject go, float ax, float ay, float px, float py, float x, float y, float w, float h)
    {
        RectTransform r = R(go);
        r.anchorMin = r.anchorMax = new Vector2(ax, ay);
        r.pivot = new Vector2(px, py);
        r.anchoredPosition = new Vector2(x, y);
        r.sizeDelta = new Vector2(w, h);
    }

    static Image Img(GameObject go, Color c, bool rounded = true)
    {
        Image i = go.AddComponent<Image>();
        i.color = c;
        if (rounded) { i.sprite = sprite; i.type = Image.Type.Sliced; }
        return i;
    }

    static GameObject Panel(string name, Transform parent, Color c, bool border = true)
    {
        GameObject go = Obj(name, parent);
        Img(go, c);
        if (border)
        {
            UnityEngine.UI.Outline o = go.AddComponent<UnityEngine.UI.Outline>();
            o.effectColor = Coffee; o.effectDistance = new Vector2(3, -3);
        }
        return go;
    }

    static LayoutElement LE(GameObject go, float minH = -1, float prefH = -1, float prefW = -1, float flexW = -1)
    {
        LayoutElement le = go.GetComponent<LayoutElement>();
        if (le == null) le = go.AddComponent<LayoutElement>();
        if (minH >= 0) le.minHeight = minH;
        if (prefH >= 0) le.preferredHeight = prefH;
        if (prefW >= 0) le.preferredWidth = prefW;
        if (flexW >= 0) le.flexibleWidth = flexW;
        return le;
    }

    static TextMeshProUGUI Txt(string name, Transform parent, string text, TMP_FontAsset font, float size, Color color, TextAlignmentOptions align, float prefH = -1, bool bold = false, bool auto = false)
    {
        GameObject go = Obj(name, parent);
        TextMeshProUGUI t = go.AddComponent<TextMeshProUGUI>();
        t.font = font; t.text = text; t.fontSize = size; t.color = color; t.alignment = align; t.raycastTarget = false;
        if (bold) t.fontStyle = FontStyles.Bold;
        if (auto) { t.enableAutoSizing = true; t.fontSizeMax = size; t.fontSizeMin = size * 0.5f; }
        if (prefH >= 0) LE(go, -1, prefH);
        return t;
    }

    static VerticalLayoutGroup VLayout(GameObject go, int pad, float spacing, TextAnchor align, bool fit)
    {
        VerticalLayoutGroup v = go.AddComponent<VerticalLayoutGroup>();
        v.padding = new RectOffset(pad, pad, pad, pad); v.spacing = spacing; v.childAlignment = align;
        v.childControlWidth = true; v.childControlHeight = true; v.childForceExpandWidth = true; v.childForceExpandHeight = false;
        if (fit) go.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        return v;
    }

    static Button MakeButton(string name, Transform parent, string label, Color col, Color textCol, UnityAction action)
    {
        GameObject go = Obj(name, parent);
        R(go).sizeDelta = new Vector2(460, 80);
        Image img = Img(go, col);
        Button b = go.AddComponent<Button>();
        b.targetGraphic = img;
        go.AddComponent<UIButtonFX>();
        LE(go, 80, 80);
        TextMeshProUGUI t = Txt("Text", go.transform, label, body, 36, textCol, TextAlignmentOptions.Center, -1, true);
        Full(t.gameObject);
        if (action != null) UnityEventTools.AddPersistentListener(b.onClick, action);
        return b;
    }

    static TMP_Text MakeLabelPrefab()
    {
        GameObject go = new GameObject("FloatingLabel", typeof(RectTransform));
        TextMeshProUGUI t = go.AddComponent<TextMeshProUGUI>();
        t.font = body; t.fontSize = 30; t.alignment = TextAlignmentOptions.Center; t.color = Color.white; t.raycastTarget = false; t.text = "Label";
        R(go).sizeDelta = new Vector2(500, 50);
        string path = "Assets/UI/Prefabs/FloatingLabel.prefab";
        PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
        return AssetDatabase.LoadAssetAtPath<GameObject>(path).GetComponent<TMP_Text>();
    }

    // full-screen dim background + centred card; returns the card
    static GameObject NewScreen(string name, Transform parent, Color dim, float cardWidth, out GameObject root)
    {
        root = Obj(name, parent);
        Full(root);
        Img(root, dim, false);
        GameObject card = Panel("Card", root.transform, Card);
        Place(card, 0.5f, 0.5f, 0.5f, 0.5f, 0, 0, cardWidth, 100);
        VLayout(card, 50, 24, TextAnchor.UpperCenter, true);
        return card;
    }

    // ================= HUD =================
    static GameObject BuildHud(Transform parent, TMP_Text labelPrefab)
    {
        GameObject hud = Obj("HUD", parent); Full(hud);
        UIHud h = hud.AddComponent<UIHud>();

        GameObject labelRoot = Obj("LabelRoot", hud.transform); Full(labelRoot);
        h.labelRoot = R(labelRoot); h.labelPrefab = labelPrefab;

        // status card (top-left)
        GameObject sc = Panel("StatusCard", hud.transform, Ink);
        Place(sc, 0, 1, 0, 1, 30, -30, 640, 100);
        VLayout(sc, 24, 8, TextAnchor.UpperLeft, true);
        h.repText = Txt("RepText", sc.transform, "REPUTATION", body, 32, Cream, TextAlignmentOptions.MidlineLeft, 40);
        GameObject bar = Obj("RepBar", sc.transform); Img(bar, BarBg); LE(bar, 28, 28);
        GameObject fill = Obj("Fill", bar.transform); Full(fill);
        Image fi = fill.AddComponent<Image>();
        fi.sprite = sprite; fi.type = Image.Type.Filled; fi.fillMethod = Image.FillMethod.Horizontal; fi.fillOrigin = (int)Image.OriginHorizontal.Left; fi.color = Green;
        h.repFill = fi;
        h.coinsText = Txt("CoinsText", sc.transform, "$ 0", body, 44, Gold, TextAlignmentOptions.MidlineLeft, 56, true);
        h.servedText = Txt("ServedText", sc.transform, "Served", body, 32, Cream, TextAlignmentOptions.MidlineLeft, 40);
        h.bagText = Txt("BagText", sc.transform, "Bag", body, 32, Cream, TextAlignmentOptions.MidlineLeft, 40);
        h.levelText = Txt("LevelText", sc.transform, "Level", body, 28, Muted, TextAlignmentOptions.MidlineLeft, 36);

        // order menu (top-right)
        GameObject om = Panel("OrderMenu", hud.transform, Ink);
        Place(om, 1, 1, 1, 1, -30, -30, 620, 100);
        VLayout(om, 24, 8, TextAnchor.UpperLeft, true);
        Txt("MenuTitle", om.transform, "ORDER MENU", heading, 36, Coffee, TextAlignmentOptions.MidlineLeft, 50);
        h.orderMenuText = Txt("OrderText", om.transform, "", body, 28, Cream, TextAlignmentOptions.TopLeft, 130);

        // toast (top-centre)
        GameObject toast = Panel("ToastBox", hud.transform, Ink);
        Place(toast, 0.5f, 1, 0.5f, 1, 0, -30, 560, 80);
        TextMeshProUGUI tt = Txt("ToastText", toast.transform, "", body, 34, Gold, TextAlignmentOptions.Center, -1, true, true);
        Full(tt.gameObject, 12);
        h.toastBox = toast; h.toastText = tt;

        // tip (bottom, tutorial lines)
        GameObject tip = Panel("TipBox", hud.transform, Ink);
        Place(tip, 0.5f, 0, 0.5f, 0, 0, 200, 1100, 80);
        TextMeshProUGUI tp = Txt("TipText", tip.transform, "", body, 34, Gold, TextAlignmentOptions.Center, -1, true, true);
        Full(tp.gameObject, 12);
        h.tipBox = tip; h.tipText = tp;

        // hint (bottom, "[E] ...")
        GameObject hint = Panel("HintBox", hud.transform, Ink);
        Place(hint, 0.5f, 0, 0.5f, 0, 0, 105, 800, 70);
        TextMeshProUGUI hp = Txt("HintText", hint.transform, "", body, 34, Cream, TextAlignmentOptions.Center, -1, false, true);
        Full(hp.gameObject, 12);
        h.hintBox = hint; h.hintText = hp;

        // controls (bottom-left)
        TextMeshProUGUI ct = Txt("ControlsText", hud.transform, "WASD move     E interact     SPACE shoot     ESC pause     R restart", body, 26, Muted, TextAlignmentOptions.MidlineLeft);
        Place(ct.gameObject, 0, 0, 0, 0, 30, 20, 1400, 50);
        return hud;
    }

    // ================= screens =================
    static GameObject BuildMainMenu(Transform parent)
    {
        GameObject root; GameObject card = NewScreen("MainMenu", parent, Hex("14110F", 0.92f), 760, out root);
        Txt("Title", card.transform, "APOCALYPTIC CAFE", heading, 72, Coffee, TextAlignmentOptions.Center, 110, false, true);
        Txt("Subtitle", card.transform, "Serve. Farm. Survive.", body, 32, Muted, TextAlignmentOptions.Center, 50);
        MakeButton("PlayButton", card.transform, "PLAY", Green, Dark, mgr.OnPlay);
        MakeButton("QuitButton", card.transform, "QUIT", Red, Color.white, mgr.OnQuit);
        Txt("Credits", card.transform, "Mohamed Zouhir Kazan | Nadeen Ahmed | Malak Ahmed | Umar Amin Tolba | Mahmoud Hesham Abdelraheim", body, 24, Muted, TextAlignmentOptions.Center, 80);
        return root;
    }

    static GameObject BuildPause(Transform parent)
    {
        GameObject root; GameObject card = NewScreen("Pause", parent, new Color(0, 0, 0, 0.6f), 700, out root);
        Txt("Title", card.transform, "PAUSED", heading, 64, Cream, TextAlignmentOptions.Center, 100, false, true);
        MakeButton("ResumeButton", card.transform, "RESUME", Green, Dark, mgr.Resume);
        MakeButton("RestartButton", card.transform, "RESTART", Coffee, Dark, mgr.OnRestart);
        MakeButton("MainMenuButton", card.transform, "MAIN MENU", Blue, Color.white, mgr.OnMainMenu);
        MakeButton("QuitButton", card.transform, "QUIT", Red, Color.white, mgr.OnQuit);
        return root;
    }

    static GameObject BuildResultBase(Transform parent, string name, string title, Color titleColor, string format, out GameObject card)
    {
        GameObject root; card = NewScreen(name, parent, Hex("14110F", 0.92f), 760, out root);
        TextMeshProUGUI t = Txt("Title", card.transform, title, heading, 64, titleColor, TextAlignmentOptions.Center, 100, false, true);
        TextMeshProUGUI s = Txt("StatsText", card.transform, "Stats", body, 34, Cream, TextAlignmentOptions.Center, 200);
        UIResult r = root.AddComponent<UIResult>();
        r.titleText = t; r.statsText = s; r.titleFormat = format;
        return root;
    }

    static GameObject BuildResult(Transform parent, string name, string title, Color titleColor, string format, bool won)
    {
        GameObject card; GameObject root = BuildResultBase(parent, name, title, titleColor, format, out card);
        MakeButton("PlayAgainButton", card.transform, won ? "PLAY AGAIN" : "TRY AGAIN", Green, Dark, mgr.OnRestart);
        MakeButton("MainMenuButton", card.transform, "MAIN MENU", Blue, Color.white, mgr.OnMainMenu);
        return root;
    }

    static GameObject BuildLevelComplete(Transform parent)
    {
        GameObject card; GameObject root = BuildResultBase(parent, "LevelComplete", "LEVEL 1 COMPLETE!", Green, "LEVEL {0} COMPLETE!", out card);
        MakeButton("NextLevelButton", card.transform, "NEXT LEVEL", Green, Dark, mgr.OnNextLevel);
        MakeButton("ShopButton", card.transform, "UPGRADE SHOP", Coffee, Dark, mgr.OnOpenShop);
        MakeButton("MainMenuButton", card.transform, "MAIN MENU", Blue, Color.white, mgr.OnMainMenu);
        return root;
    }

    static GameObject BuildShop(Transform parent)
    {
        GameObject root; GameObject card = NewScreen("Shop", parent, Hex("14110F", 0.92f), 1300, out root);
        UIShop shop = root.AddComponent<UIShop>();
        Txt("Title", card.transform, "UPGRADE SHOP", heading, 64, Coffee, TextAlignmentOptions.Center, 100, false, true);
        shop.coinsText = Txt("CoinsText", card.transform, "Your coins: $0", body, 40, Gold, TextAlignmentOptions.Center, 56, true);

        shop.rows = new UIShopRow[3];
        for (int i = 0; i < 3; i++) shop.rows[i] = BuildRow(card.transform, i);

        MakeButton("BackButton", card.transform, "BACK", Blue, Color.white, mgr.OnCloseShop);
        return root;
    }

    static UIShopRow BuildRow(Transform parent, int index)
    {
        GameObject row = Panel("Row" + (index + 1), parent, Card, false);
        row.GetComponent<Image>().color = Hex("3A322C");
        LE(row, 150, 150);
        HorizontalLayoutGroup hl = row.AddComponent<HorizontalLayoutGroup>();
        hl.padding = new RectOffset(20, 20, 10, 10); hl.spacing = 20; hl.childAlignment = TextAnchor.MiddleLeft;
        hl.childControlWidth = true; hl.childControlHeight = true; hl.childForceExpandWidth = false; hl.childForceExpandHeight = false;

        GameObject info = Obj("Info", row.transform);
        VerticalLayoutGroup vl = info.AddComponent<VerticalLayoutGroup>();
        vl.spacing = 4; vl.childAlignment = TextAnchor.MiddleLeft;
        vl.childControlWidth = true; vl.childControlHeight = true; vl.childForceExpandWidth = true; vl.childForceExpandHeight = false;
        LE(info, -1, -1, -1, 1);
        TextMeshProUGUI nameT = Txt("NameText", info.transform, "Upgrade", body, 40, Coffee, TextAlignmentOptions.MidlineLeft, 50, true);
        TextMeshProUGUI descT = Txt("DescText", info.transform, "Description", body, 28, Muted, TextAlignmentOptions.MidlineLeft, 36);

        TextMeshProUGUI levelT = Txt("LevelText", row.transform, "Lv 0 / 3", body, 32, Cream, TextAlignmentOptions.Center);
        LE(levelT.gameObject, -1, -1, 200);
        TextMeshProUGUI costT = Txt("CostText", row.transform, "$15", body, 36, Gold, TextAlignmentOptions.Center, -1, true);
        LE(costT.gameObject, -1, -1, 150);

        UIShopRow rc = row.AddComponent<UIShopRow>();
        Button buy = MakeButton("BuyButton", row.transform, "BUY", Green, Dark, null);
        buy.GetComponent<LayoutElement>().preferredWidth = 220;
        UnityEventTools.AddPersistentListener(buy.onClick, new UnityAction(rc.OnBuy));

        rc.index = index; rc.nameText = nameT; rc.descText = descT; rc.levelText = levelT; rc.costText = costT; rc.buyButton = buy;
        return rc;
    }
}
