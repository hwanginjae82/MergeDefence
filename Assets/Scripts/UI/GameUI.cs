using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class GameUI : MonoBehaviour
{
    public static GameUI Instance { get; private set; }

    [SerializeField] private GameObject hpBarPrefab;

    private Camera mainCam;
    private Canvas canvas;
    private TextMeshProUGUI goldText;
    private TextMeshProUGUI stageText;

    private Dictionary<Enemy, RectTransform> hpBarRoots = new Dictionary<Enemy, RectTransform>();
    private Dictionary<Enemy, Image> hpFills = new Dictionary<Enemy, Image>();

    void Awake()
    {
        Instance = this;
        mainCam = Camera.main;
        SetupCanvas();
        SetupHUD();
    }

    void SetupCanvas()
    {
        canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;
        gameObject.AddComponent<CanvasScaler>();
        gameObject.AddComponent<GraphicRaycaster>();
    }

    void SetupHUD()
    {
        // 스테이지 텍스트 (상단 중앙)
        stageText = CreateText("StageText", new Vector2(0, -60), 28);
        stageText.alignment = TextAlignmentOptions.Center;

        // 골드 텍스트 (상단 우측)
        goldText = CreateText("GoldText", new Vector2(-20, -60), 24);
        goldText.alignment = TextAlignmentOptions.Right;

        RefreshHUD();
    }

    TextMeshProUGUI CreateText(string name, Vector2 anchoredPos, int fontSize)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(canvas.transform, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = new Vector2(300, 50);
        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.fontSize = fontSize;
        tmp.color = Color.white;
        return tmp;
    }

    public void RefreshHUD()
    {
        if (GameManager.Instance == null) return;
        stageText.text = $"Stage {GameManager.Instance.CurrentStage}";
        goldText.text = $"Gold {GameManager.Instance.Gold}";
    }

    public void RegisterEnemy(Enemy enemy)
    {
        GameObject bar = Instantiate(hpBarPrefab, canvas.transform);
        hpBarRoots[enemy] = bar.GetComponent<RectTransform>();
        hpFills[enemy] = bar.transform.Find("Fill").GetComponent<Image>();
    }

    public void UnregisterEnemy(Enemy enemy)
    {
        if (hpBarRoots.TryGetValue(enemy, out RectTransform rt))
        {
            if (rt != null) Destroy(rt.gameObject);
            hpBarRoots.Remove(enemy);
        }
        hpFills.Remove(enemy);
    }

    public void UpdateHpBar(Enemy enemy, float current, float max)
    {
        if (hpFills.TryGetValue(enemy, out Image fill) && fill != null)
            fill.fillAmount = Mathf.Clamp01(current / max);
    }

    void LateUpdate()
    {
        foreach (var kv in hpBarRoots)
        {
            if (kv.Key == null || kv.Value == null) continue;
            Vector3 screenPos = mainCam.WorldToScreenPoint(kv.Key.transform.position + Vector3.up * 0.5f);
            kv.Value.position = screenPos;
        }
    }
}
