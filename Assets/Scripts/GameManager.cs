using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public PlayerController player;
    public int maxHealth = 3;
    private int currentHealth;

    public GameObject[] heartIcons;

    public GameObject gameOverPanel;
    public Button restartButton;
    public Button mainMenuButton;

    public string nextLevelName = "Level2";

    // FADE PANEL (TAMBAHKAN INI)
    public GameObject fadePanel;
    public float fadeDuration = 0.5f;

    private bool isGameOver = false;
    private bool isTransitioning = false;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthUI();

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (restartButton != null)
            restartButton.onClick.AddListener(RestartGame);

        if (mainMenuButton != null)
            mainMenuButton.onClick.AddListener(BackToMainMenu);

        // FADE IN SAAT START
        if (fadePanel != null)
            StartCoroutine(FadeIn());
    }

    public void TakeDamage(int damage)
    {
        if (isGameOver || isTransitioning) return;

        currentHealth -= damage;
        UpdateHealthUI();

        if (player != null)
            player.StartBlinking();

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            GameOver();
        }
    }

    void UpdateHealthUI()
    {
        for (int i = 0; i < heartIcons.Length; i++)
        {
            if (heartIcons[i] != null)
                heartIcons[i].SetActive(i < currentHealth);
        }
    }

    void GameOver()
    {
        isGameOver = true;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        if (player != null)
            player.enabled = false;
    }

    public void RestartGame()
    {
        StartCoroutine(LoadSceneWithFade(SceneManager.GetActiveScene().name));
    }

    public void BackToMainMenu()
    {
        StartCoroutine(LoadSceneWithFade("MainMenu"));
    }

    public void ReachFinish()
    {
        if (isGameOver || isTransitioning) return;
        StartCoroutine(LoadSceneWithFade(nextLevelName));
    }

    // EFFECT FADE (LAYAR HITAM)
    IEnumerator FadeIn()
    {
        if (fadePanel == null) yield break;

        fadePanel.SetActive(true);
        Image fadeImage = fadePanel.GetComponent<Image>();

        float elapsed = 0;
        Color color = fadeImage.color;
        color.a = 1;
        fadeImage.color = color;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            color.a = Mathf.Lerp(1, 0, elapsed / fadeDuration);
            fadeImage.color = color;
            yield return null;
        }

        color.a = 0;
        fadeImage.color = color;
        fadePanel.SetActive(false);
    }

    IEnumerator FadeOut()
    {
        if (fadePanel == null) yield break;

        fadePanel.SetActive(true);
        Image fadeImage = fadePanel.GetComponent<Image>();

        float elapsed = 0;
        Color color = fadeImage.color;
        color.a = 0;
        fadeImage.color = color;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            color.a = Mathf.Lerp(0, 1, elapsed / fadeDuration);
            fadeImage.color = color;
            yield return null;
        }

        color.a = 1;
        fadeImage.color = color;
    }

    IEnumerator LoadSceneWithFade(string sceneName)
    {
        isTransitioning = true;

        yield return StartCoroutine(FadeOut());

        SceneManager.LoadScene(sceneName);
    }
}