using UnityEngine;
using UnityEngine.SceneManagement;

public class Coin : MonoBehaviour
{
    public int coinValue = 10;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Tambah score
            ScoreManager.Instance.AddScore(coinValue);

            // Hapus coin
            Destroy(gameObject);
        }
    }
}