using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CarApearingandMoving : MonoBehaviour
{
    public GameObject policeCar;
    public float speed = 5f;
    [SerializeField] float randomInterval;
    bool iswaiting = false;
    private float HorizontalMoving;
    private float MinInterval = 15f;
    private float MaxInterval = 25f;
    private float MaxSpeedMultiplier = 3f;
    private float MinSpeedMultiplier = 1f;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private ButtonPlayed buttonPlayedScript;
    private float houseX = 1f;
    private float detectionRange = 4f;
    private float reverseDetectionRange = 13f;

    private float redAlertDurationToGameOver = 1f;
    private float redTimer = 0f;

    private float yellowAlertDurationToGameOver = 2.5f;
    private float yellowTimer = 0f;

    float rawVolume;
    [SerializeField] private Animator carAnimator;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject gameOverTitleObject;
    [SerializeField] private GameObject youWinTitleObject;
    [SerializeField] private QuestionMarkIndicator questionMarkIndicator;
    [SerializeField] private Button goBackToMenuButton;
    [SerializeField] private int mainMenuBuildIndex = 0;

    private bool isGameOver = false;
    private bool isYouWin = false;
    private bool hasReachedHouse = false;

    public bool IsGameEnded => isGameOver || isYouWin;

    void Start()
    {
        iswaiting = true;
        transform.position = new Vector3(30f, -12.5f, -8f);
        HorizontalMoving = 30f;
        redTimer = 0f;
        yellowTimer = 0f;
        CreateInterval();
        Time.timeScale = 1f;
        AudioListener.pause = false;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        if (gameOverTitleObject != null)
        {
            gameOverTitleObject.SetActive(false);
        }

        if (youWinTitleObject != null)
        {
            youWinTitleObject.SetActive(false);
        }

        if (goBackToMenuButton != null)
        {
            goBackToMenuButton.onClick.RemoveListener(GoBackToMenu);
            goBackToMenuButton.onClick.AddListener(GoBackToMenu);
            goBackToMenuButton.gameObject.SetActive(false);
        }

        if (questionMarkIndicator != null)
        {
            questionMarkIndicator.SetStage(0);
        }
    }

    void Update()
    {
        if (buttonPlayedScript == null || !buttonPlayedScript.isGameStarted || IsGameEnded)
        {
            redTimer = 0f;
            yellowTimer = 0f;
            if (questionMarkIndicator != null)
            {
                questionMarkIndicator.SetStage(0);
            }
            return;
        }

        if (volumeSlider != null)
        {
            rawVolume = volumeSlider.value;
        }
        else
        {
            rawVolume = 0f;
        }

        float normalizedVolume = Mathf.Clamp01(rawVolume / 0.4f);
        float speedMultiplier = Mathf.Lerp(MinSpeedMultiplier, MaxSpeedMultiplier, normalizedVolume);
        float distanceToHouse = Mathf.Abs(HorizontalMoving - houseX);

        bool isInFrontRange = (HorizontalMoving >= houseX) && ((HorizontalMoving - houseX) <= detectionRange);
        bool isBehindRange = (HorizontalMoving < houseX) && ((houseX - HorizontalMoving) <= reverseDetectionRange);

        if (!iswaiting && !hasReachedHouse && (isInFrontRange || isBehindRange) && normalizedVolume > 0.75f)
        {
            hasReachedHouse = true;
        }

        float moveMultiplier = 1f;
        if (normalizedVolume > 0.75f)
        {
            moveMultiplier = 1.5f;
        }
        else if (normalizedVolume > 0.5f)
        {
            moveMultiplier = 1.25f;
        }

        if (!iswaiting)
        {
            if (hasReachedHouse)
            {
                float step = speed * Time.deltaTime;
                HorizontalMoving = Mathf.MoveTowards(HorizontalMoving, houseX, step);
                transform.position = new Vector3(HorizontalMoving, -12.5f, -8f);

                if (Mathf.Abs(HorizontalMoving - houseX) <= 0.01f)
                {
                    TriggerInstantGameOver();
                    return;
                }
            }
            else
            {
                HorizontalMoving -= speed * moveMultiplier * Time.deltaTime;
                transform.position = new Vector3(HorizontalMoving, -12.5f, -8f);
            }
        }

        int targetStage = GetQuestionStageByZoneAndVolume(HorizontalMoving, normalizedVolume);

        if (targetStage == 2)
        {
            redTimer += Time.deltaTime;
            yellowTimer = 0f;
            if (redTimer > redAlertDurationToGameOver)
            {
                TriggerInstantGameOver();
                return;
            }
        }
        else if (targetStage == 1)
        {
            yellowTimer += Time.deltaTime;
            redTimer = 0f;
            if (yellowTimer > yellowAlertDurationToGameOver)
            {
                TriggerInstantGameOver();
                return;
            }
        }
        else
        {
            redTimer = 0f;
            yellowTimer = 0f;
        }

        if (questionMarkIndicator != null)
        {
            questionMarkIndicator.SetStage(targetStage);
        }

        if (!hasReachedHouse && HorizontalMoving <= -30f)
        {
            HorizontalMoving = 30f;
            transform.position = new Vector3(HorizontalMoving, -12.5f, -8f);
            CreateInterval();
            iswaiting = true;
        }

        if (!hasReachedHouse && iswaiting)
        {
            randomInterval -= Time.deltaTime * speedMultiplier;
        }

        if (!hasReachedHouse && randomInterval <= 0f)
        {
            iswaiting = false;
        }
    }

    private int GetQuestionStageByZoneAndVolume(float xPos, float normVol)
    {
        bool isYellowInMidZone = normVol >= 0.25f && normVol < 0.50f;
        bool isRedInMidZone = normVol >= 0.50f && normVol <= 1.0f;
        bool isHighVolume = normVol > 0.75f;

        if (xPos > 20f && xPos <= 25f)
        {
            if (isHighVolume)
            {
                return 1;
            }
            return 0;
        }

        if (xPos >= -12f && xPos <= 20f)
        {
            if (isRedInMidZone)
            {
                return 2;
            }
            if (isYellowInMidZone)
            {
                return 1;
            }
        }

        return 0;
    }

    public void TriggerInstantYouWin()
    {
        if (IsGameEnded) return;

        isYouWin = true;
        isGameOver = false;
        redTimer = 0f;
        yellowTimer = 0f;

        ApplyEndTitleStates(showWin: true);
        PresentEndScreen();
    }

    private void TriggerInstantGameOver()
    {
        if (IsGameEnded) return;

        isGameOver = true;
        isYouWin = false;
        redTimer = 0f;
        yellowTimer = 0f;
        hasReachedHouse = true;
        HorizontalMoving = houseX;
        transform.position = new Vector3(HorizontalMoving, -12.5f, -8f);

        ApplyEndTitleStates(showWin: false);
        PresentEndScreen();
    }

    private void ApplyEndTitleStates(bool showWin)
    {
        if (gameOverTitleObject != null)
        {
            gameOverTitleObject.SetActive(!showWin);
        }

        if (youWinTitleObject != null)
        {
            youWinTitleObject.SetActive(showWin);
        }
    }

    private void PresentEndScreen()
    {
        if (carAnimator != null)
        {
            carAnimator.speed = 0f;
        }

        if (questionMarkIndicator != null)
        {
            questionMarkIndicator.SetStage(0);
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        if (goBackToMenuButton != null)
        {
            goBackToMenuButton.gameObject.SetActive(true);
        }

        ApplyEndTitleStates(isYouWin);

        AudioListener.pause = true;
        Time.timeScale = 0f;
    }

    public void GoBackToMenu()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene(mainMenuBuildIndex);
    }

    void CreateInterval()
    {
        randomInterval = Random.Range(MinInterval, MaxInterval);
    }
}
