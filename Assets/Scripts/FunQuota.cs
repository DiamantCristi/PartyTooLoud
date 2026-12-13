using UnityEngine;
using UnityEngine.UI;

public class FunQuotaManager : MonoBehaviour
{
    [SerializeField] private Image funQuotaFillImage;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private ButtonPlayed buttonPlayedScript;
    [SerializeField] private CarApearingandMoving carScript;

    private float maxFunQuota = 100f;
    public float currentFunQuota = 0f;
    private float passiveDecayRate = 0.5f;
    private float bonusGainRate = 1.5f;

    private float winDurationAtMax = 2f;
    private float maxFunTimer = 0f;
    private bool hasWon = false;

    void Start()
    {
        currentFunQuota = 0f;
        maxFunTimer = 0f;
        hasWon = false;
    }

    void Update()
    {
        if (hasWon || (carScript != null && carScript.IsGameEnded)) return;

        HandleFunQuotaLogic();
        UpdateUI();
        CheckWinCondition();
    }

    private void HandleFunQuotaLogic()
    {
        if (volumeSlider == null || buttonPlayedScript == null || !buttonPlayedScript.isGameStarted) return;

        float volume = volumeSlider.value;

        currentFunQuota -= passiveDecayRate * Time.deltaTime;
        if (volume >= 0.3f)
        {
            currentFunQuota += bonusGainRate * 1.5f * Time.deltaTime;
        }
        else if (volume >= 0.2f && volume < 0.3f)
        {
            currentFunQuota += bonusGainRate * Time.deltaTime;
        }
        else if (volume >= 0.1f && volume < 0.2f)
        {
            currentFunQuota += 2f * Time.deltaTime;
        }
        else
        {
            currentFunQuota -= bonusGainRate * Time.deltaTime;
        }

        currentFunQuota = Mathf.Clamp(currentFunQuota, 0f, maxFunQuota);
    }

    private void CheckWinCondition()
    {
        if (buttonPlayedScript == null || !buttonPlayedScript.isGameStarted) return;

        if (currentFunQuota >= maxFunQuota - 0.001f)
        {
            maxFunTimer += Time.deltaTime;
            if (maxFunTimer >= winDurationAtMax)
            {
                hasWon = true;
                if (carScript != null)
                {
                    carScript.TriggerInstantYouWin();
                }
            }
        }
        else
        {
            maxFunTimer = 0f;
        }
    }

    private void UpdateUI()
    {
        if (funQuotaFillImage != null)
        {
            funQuotaFillImage.fillAmount = currentFunQuota / maxFunQuota;
            funQuotaFillImage.color = new Color(0.6f, 0.2f, 0.9f);
        }
    }

    public void AddFun(float amount)
    {
        currentFunQuota = Mathf.Clamp(currentFunQuota + amount, 0f, maxFunQuota);
    }
}
