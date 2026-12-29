using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class UIManager : MonoBehaviour
{
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private TextMeshProUGUI respawn_count;
    [SerializeField] private TextMeshProUGUI GameOverText;
    public Image xpBar;
    public TextMeshProUGUI xpText;
    [SerializeField] private TextMeshProUGUI fpsText;
    [SerializeField] private TextMeshProUGUI waveText;
    [SerializeField] private float fadeDuration = 1.5f;

    [Header("game over UI elements")]
    public float gameOverTimer = 0f;
    public int gameOverScore = 0;
    public int difficulty = 1; // Default difficulty level
    public int wave = 1; // Default wave number

    public GameObject aliveUI;
    public GameObject deathUI;
    public GameObject pauseUI;
    public GameObject gameOverUI;
    public GameObject victoryUI;

    [SerializeField] private GameEndStats gameStats;
    public bool isPaused = false;

    private float deltaTime = 0.0f;

    private Coroutine fadeRoutine;

    public int ultPoints = 0;
    
    private void Update()
    {
        playerHealth = FindFirstObjectByType<PlayerHealth>();
        gameStats = FindFirstObjectByType<GameEndStats>();
        // Calculate FPS
        deltaTime += (Time.unscaledDeltaTime - deltaTime) * 0.1f;
        float fps = 1.0f / deltaTime;

        // Update FPS Text
        if (fpsText != null)
        {
            fpsText.text = $"FPS : {Mathf.Ceil(fps)}";
        }
    }

    public void ShowAliveUI()
    {
        aliveUI.SetActive(true);
        deathUI.SetActive(false);
        deathUI.transform.position = new Vector3(Screen.width / 2, Screen.height + 1000 / 2, 0); // Position off-screen
    }

    public void ShowDeathUI()
    {
        aliveUI.SetActive(false);
        deathUI.SetActive(true);
        deathUI.transform.position = new Vector3(Screen.width / 2, Screen.height / 2, 0); // Center the death UI
    }

    //when pressed ESC key, it will show the Pause UI
    public void ShowPauseUI()
    {
        if (isPaused)
        {
            Time.timeScale = 1f; // Resume the game
            pauseUI.SetActive(false);
            pauseUI.transform.position = new Vector3(Screen.width / 2, Screen.height + 1800 / 2, 0); // Position off-screen
            isPaused = false;
        }
        else
        {
            Time.timeScale = 0f; // Pause the game
            pauseUI.SetActive(true);
            pauseUI.transform.position = new Vector3(Screen.width / 2, Screen.height / 2, 0); // Center the pause UI
            isPaused = true;
        }
    }

    public void ShowGameOverUI()
    {
        // Logic to show game over UI
        Debug.Log("Game Over UI Displayed");
        gameOverUI.SetActive(true);
        gameStats.UpdateStat();
        gameOverUI.transform.position = new Vector3(Screen.width / 2, Screen.height / 2, 0); // Center the game over UI
    }

    public void ShowVictoryUI()
    {
        // Logic to show game over UI
        Debug.Log("Game Over UI Displayed");
        victoryUI.SetActive(true);
        gameStats.UpdateStat();
        victoryUI.transform.position = new Vector3(Screen.width / 2, Screen.height / 2, 0); // Center the game over UI
    }

    //game UI Updates 
    public void ShowWave(int waveNumber)
    {
        if (fadeRoutine != null)
        {
            StopCoroutine(fadeRoutine);
        }

        waveText.text = $"Wave\n{waveNumber}";
        gameObject.SetActive(true); // Ensure it's visible before starting
        fadeRoutine = StartCoroutine(FadeInOut());
    }

    public void XpUpdate()
    {
        
    }

    private IEnumerator FadeInOut()
    {
        Color color = waveText.color;
        color.a = 0f;
        waveText.color = color;

        // Fade In
        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Clamp01(elapsed / fadeDuration);
            waveText.color = new Color(color.r, color.g, color.b, alpha);
            yield return null;
        }

        // Wait while fully visible
        yield return new WaitForSeconds(1);

        // Fade Out
        elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = 1f - Mathf.Clamp01(elapsed / fadeDuration);
            waveText.color = new Color(color.r, color.g, color.b, alpha);
            yield return null;
        }

        // Disable GameObject after fade-out
        gameObject.SetActive(false);
        fadeRoutine = null;
    }


    //---------------------------------------------
    //player health UI updates
    public void StartRespawnCountdown(PlayerHealth player, int seconds)
    {
        if (respawn_count != null)
            respawn_count.gameObject.SetActive(true);

        StartCoroutine(RespawnCountdown(player, seconds));
    }

    private IEnumerator RespawnCountdown(PlayerHealth player, int seconds)
    {
        for (int i = seconds; i > 0; i--)
        {
            if (respawn_count != null)
                respawn_count.text = $"{i}";
            yield return new WaitForSecondsRealtime(1f);
        }

        if (respawn_count != null)
        {
            respawn_count.text = "";
            respawn_count.gameObject.SetActive(false);
        }

        player.Respawn();
    }

}
