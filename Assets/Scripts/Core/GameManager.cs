using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private int baseHp = 20;
    [SerializeField] private int gold = 0;

    public int BaseHp => baseHp;
    public int CurrentStage { get; private set; }
    public int Gold => gold;
    public bool IsGameOver { get; private set; }

    void Awake()
    {
        Instance = this;
    }

    [SerializeField] private WaveController waveController;

    public void StartGame(int stage)
    {
        CurrentStage = stage;
        IsGameOver = false;
        GameUI.Instance?.RefreshHUD();
        waveController.StartStage(stage);
        Debug.Log($"스테이지 {stage} 시작");
    }

    public void AddGold(int amount)
    {
        gold += amount;
        GameUI.Instance?.RefreshHUD();
    }

    public void OnEnemyReachedBase()
    {
        if (IsGameOver) return;
        baseHp--;
        GameUI.Instance?.RefreshHUD();
        if (baseHp <= 0)
        {
            IsGameOver = true;
            Debug.Log("게임오버!");
        }
    }
}
