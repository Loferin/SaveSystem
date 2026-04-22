using UnityEngine;
using TMPro;

public class ClickerGame : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text timeText;

    [Header("Settings")]
    [SerializeField] private float pointsPerSecond = 10f;
    [SerializeField] private bool useJsonSave = false;

    private ISaveService saveService;
    private GameData data;

    private float holdStartTime;
    private bool isHolding;

    private void Awake()
    {
        saveService = useJsonSave
            ? new JsonFileSaveService()
            : new PlayerPrefsSaveService();

        data = saveService.Load();
    }

    private void Start()
    {
        UpdateScoreUI();
        UpdateTimeUI();
    }

    private void Update()
    {
        data.PlayTime += Time.deltaTime;
        UpdateTimeUI();
    }

    public void StartHold()
    {
        isHolding = true;
        holdStartTime = Time.time;
    }

    public void EndHold()
    {
        if (!isHolding)
            return;

        isHolding = false;

        float holdTime = Time.time - holdStartTime;
        float earnedPoints = holdTime * pointsPerSecond;

        data.Score += earnedPoints;
        UpdateScoreUI();
        saveService.Save(data);
    }

    private void UpdateScoreUI()
    {
        scoreText.text = "Очки: " + data.Score.ToString("0.##");
    }

    private void UpdateTimeUI()
    {
        int totalSeconds = Mathf.FloorToInt(data.PlayTime);
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        timeText.text = $"Время игры: {minutes:00}:{seconds:00}";
    }

    private void OnApplicationPause(bool pause)
    {
        if (pause)
            saveService.Save(data);
    }

    private void OnApplicationQuit()
    {
        saveService.Save(data);
    }
}