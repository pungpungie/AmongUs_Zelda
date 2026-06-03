using UnityEngine;

public class ObstacleAvoidance : MonoBehaviour
{
    // Ini untuk rintangan di background (pohon, batu, dll)
    // Player akan terhalang dan gak bisa lewat

    void Start()
    {
        // Pastikan collidernya bukan trigger
        BoxCollider2D col = GetComponent<BoxCollider2D>();
        if (col != null)
            col.isTrigger = false;
    }
}