using UnityEngine;
using UnityEngine.SceneManagement;

public class SelectLevelManager : MonoBehaviour
{
    // Method untuk CancelButton - Kembali ke MainMenu
    public void BackToMainMenu()
    {
        Debug.Log("Kembali ke Main Menu");
        SceneManager.LoadScene("MainMenu");
    }

    // Method untuk Level 1
    public void LoadLevel1()
    {
        Debug.Log("Loading Level 1...");
        SceneManager.LoadScene("Level1");
    }

    // Method untuk Level 2
    public void LoadLevel2()
    {
        Debug.Log("Loading Level 2...");
        SceneManager.LoadScene("Level2");
    }

    // Method untuk Level 3
    public void LoadLevel3()
    {
        Debug.Log("Loading Level 3...");
        SceneManager.LoadScene("Level3");
    }

    // Method alternatif (1 fungsi untuk semua level)
    public void LoadLevel(int levelNumber)
    {
        Debug.Log("Loading Level " + levelNumber + "...");
        string sceneName = "Level" + levelNumber;

        if (Application.CanStreamedLevelBeLoaded(sceneName))
        {
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            Debug.LogError("Scene '" + sceneName + "' tidak ditemukan! Masukkan ke Build Settings.");
        }
    }
}