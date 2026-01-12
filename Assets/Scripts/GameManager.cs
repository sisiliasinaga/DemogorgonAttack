using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public bool IsGameOver { get; private set; }
    public float SurvivalTime { get; private set; }
    public int Score { get; private set; }

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Update()
    {
        if (IsGameOver) return;

        SurvivalTime += Time.deltaTime;
        Score = Mathf.Max(Score, Mathf.FloorToInt(SurvivalTime));
    }

    public void AddScore(int amount)
    {
        if (IsGameOver) return;
        Score += amount;
    }

    public void GameOver()
    {
        if (IsGameOver) return;
        IsGameOver = true;

        // Later: replace log with better UI
        Debug.Log($"GAME OVER! {SurvivalTime:F1}s Final Score: {Score}");
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
    }
}
