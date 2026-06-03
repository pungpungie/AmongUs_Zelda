using UnityEngine;

public class Level3FinishTrigger : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Level3FinishManager fm = FindFirstObjectByType<Level3FinishManager>();
            if (fm != null) fm.ShowFinishPanel();
            else Debug.LogError("Level3FinishManager tidak ditemukan!");
        }
    }
}