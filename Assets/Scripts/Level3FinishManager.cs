using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Level3FinishManager : MonoBehaviour
{
    public GameObject finishPanel;
    public Button mainMenuButton;

    void Start()
    {
        if (finishPanel != null) finishPanel.SetActive(false);
        if (mainMenuButton != null) mainMenuButton.onClick.AddListener(BackToMainMenu);
    }

    public void ShowFinishPanel()
    {
        if (finishPanel != null) finishPanel.SetActive(true);
        // Hentikan player
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) player.GetComponent<PlayerController>().enabled = false;
    }

    public void BackToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}