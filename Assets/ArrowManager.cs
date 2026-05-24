using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class ArrowManager : MonoBehaviour
{
    public GameObject[] Targets;
    public GameObject[] Targets1;
    public GameObject[] Targets2;
    public Text TimerText;
    public Text PointsEarnedText;
    public float targetDuration = 5f; // Time before targets auto-change

    private float gameTime = 60f;
    private float currentTime;
    private int totalScore = 0;
    private bool gameActive = false;
    private List<GameObject> currentActiveTargets = new List<GameObject>();
    private float targetTimer = 0f;

    void Start()
    {
        currentTime = gameTime;
        totalScore = 0;

        // Deactivate all targets initially
        DeactivateAllTargets();

        UpdateTimerDisplay();
        UpdateScoreDisplay();

        // Start the game
        StartGame();
    }

    void Update()
    {
        if (gameActive)
        {
            // Update game timer
            currentTime -= Time.deltaTime;
            if (currentTime <= 0)
            {
                currentTime = 0;
                EndGame();
            }
            UpdateTimerDisplay();

            // Update target timer
            targetTimer += Time.deltaTime;
            if (targetTimer >= targetDuration)
            {
                // Auto-change targets after duration
                ActivateMultipleRandomTargets();
                targetTimer = 0f;
            }
        }
    }

    public void StartGame()
    {
        gameActive = true;
        currentTime = gameTime;
        totalScore = 0;
        targetTimer = 0f;
        UpdateScoreDisplay();

        // Activate first set of random targets
        ActivateMultipleRandomTargets();
    }

    void EndGame()
    {
        gameActive = false;
        DeactivateAllTargets();
        Debug.Log("Game Over! Final Score: " + totalScore);
    }

    void DeactivateAllTargets()
    {
        foreach (GameObject target in Targets)
        {
            if (target != null) target.SetActive(false);
        }
        foreach (GameObject target in Targets1)
        {
            if (target != null) target.SetActive(false);
        }
        foreach (GameObject target in Targets2)
        {
            if (target != null) target.SetActive(false);
        }
        currentActiveTargets.Clear();
    }

    void UpdateTimerDisplay()
    {
        int minutes = Mathf.FloorToInt(currentTime / 60);
        int seconds = Mathf.FloorToInt(currentTime % 60);
        TimerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    void UpdateScoreDisplay()
    {
        PointsEarnedText.text = "Score: " + totalScore.ToString();
    }

    void ActivateMultipleRandomTargets()
    {
        if (!gameActive) return;

        // Deactivate all current targets
        DeactivateAllTargets();

        // Determine how many targets to activate (3-5)
        int numTargetsToActivate = Random.Range(3, 6); // 3 to 5 inclusive

        List<GameObject> allTargets = new List<GameObject>();

        // Add all targets from all arrays
        allTargets.AddRange(Targets);
        allTargets.AddRange(Targets1);
        allTargets.AddRange(Targets2);

        // Remove null entries
        allTargets.RemoveAll(t => t == null);

        if (allTargets.Count == 0) return;

        // Ensure we don't try to activate more targets than available
        numTargetsToActivate = Mathf.Min(numTargetsToActivate, allTargets.Count);

        // Shuffle and select targets
        List<GameObject> selectedTargets = new List<GameObject>();
        List<GameObject> tempTargetList = new List<GameObject>(allTargets);

        for (int i = 0; i < numTargetsToActivate; i++)
        {
            int randomIndex = Random.Range(0, tempTargetList.Count);
            selectedTargets.Add(tempTargetList[randomIndex]);
            tempTargetList.RemoveAt(randomIndex); // Prevent selecting same target twice
        }

        // Activate selected targets
        foreach (GameObject target in selectedTargets)
        {
            target.SetActive(true);
            currentActiveTargets.Add(target);
        }

        // Reset target timer
        targetTimer = 0f;
    }

    // Call this function when a target is hit
    public void AddScore(int score)
    {
        if (!gameActive) return;

        totalScore += score;
        UpdateScoreDisplay();

        // Note: Targets will change after targetDuration, not immediately after hit
        // If you want immediate change when all targets are hit, add that logic here
    }

    // Optional: Call this when a specific target is hit to deactivate it
    public void OnTargetHit(GameObject hitTarget)
    {
        if (!gameActive) return;

        // Deactivate the hit target
        hitTarget.SetActive(false);
        currentActiveTargets.Remove(hitTarget);

        // If all targets are hit, spawn new set immediately
        if (currentActiveTargets.Count == 0)
        {
            ActivateMultipleRandomTargets();
            targetTimer = 0f;
        }
    }

    // Public method to check if game is active
    public bool IsGameActive()
    {
        return gameActive;
    }

    // Optional: Restart game function
    public void RestartGame()
    {
        StartGame();
    }
}