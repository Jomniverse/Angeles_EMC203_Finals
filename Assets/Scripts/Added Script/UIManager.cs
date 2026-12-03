using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("Timer")]
    [SerializeField] private TMP_Text timerText;

    [Header("Health Bar")]
    [SerializeField] private Image healthBar;
    [SerializeField] private float lerpSpeed = 5f;

    [Header("Win UI")]
    [SerializeField] private TMP_Text congratulationsText;

    private float elapsedTime;
    private bool isRunning = true;

    private float targetHealth = 1f;

    void Start()
    {
        if (congratulationsText != null)
        {
            congratulationsText.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        UpdateTimer();
        AnimateHealth();
    }

    private void UpdateTimer()
    {
        if (!isRunning) return;

        elapsedTime += Time.deltaTime;

        int minutes = (int)(elapsedTime / 60);
        int seconds = (int)(elapsedTime % 60);

        timerText.text = $"{minutes:00}:{seconds:00}";
    }

    public void UpdateHealth(int currentHP, int maxHP)
    {
        targetHealth = maxHP > 0
            ? Mathf.Clamp01((float)currentHP / maxHP)
            : 0f;
    }

    private void AnimateHealth()
    {
        healthBar.fillAmount = Mathf.Lerp(
            healthBar.fillAmount,
            targetHealth,
            lerpSpeed * Time.deltaTime
        );

        if (Mathf.Abs(healthBar.fillAmount - targetHealth) < 0.001f)
        {
            healthBar.fillAmount = targetHealth;
        }
    }

    public void ResetHealth()
    {
        targetHealth = 1f;
        healthBar.fillAmount = 1f;
    }

    public void ShowCongratulations()
    {
        if (congratulationsText != null)
        {
            congratulationsText.gameObject.SetActive(true);
            congratulationsText.text = "Congratulations!";
        }
    }

    public void StopTimer()
    {
        isRunning = false;
    }

    public void ResetTimer()
    {
        elapsedTime = 0;
        isRunning = true;
    }
}