using UnityEngine;

public class FinishTrigger : MonoBehaviour
{
    public string nextLevelName = "Level2";

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Finish lanjut ke " + nextLevelName);
            GameManager.Instance.ReachFinish();
        }
    }
}