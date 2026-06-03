using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Panel References")]
    public GameObject infoPanel;

    void Start()
    {
        // Pastikan info panel tertutup saat start
        if (infoPanel != null)
            infoPanel.SetActive(false);
    }

    // Panggil method ini dari PlayButton
    public void PlayGame()
    {
        // Ganti "SelectLevel" dengan nama scene select level Anda
        SceneManager.LoadScene("SelectLevel");
    }

    // Panggil method ini dari InfoButton
    public void ShowInfoPanel()
    {
        if (infoPanel != null)
            infoPanel.SetActive(true);
    }

    public void HideInfoPanel()
    {
        Debug.Log("Cancel button diklik!");
        if (infoPanel != null)
            infoPanel.SetActive(false);
    }

    void Update()
    {
        // Test: tekan C di keyboard buat nutup panel
        if (Input.GetKeyDown(KeyCode.C))
        {
            Debug.Log("Keyboard C ditekan!");
            HideInfoPanel();
        }
    }
}