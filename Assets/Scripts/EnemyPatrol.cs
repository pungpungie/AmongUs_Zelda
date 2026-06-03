using UnityEngine;
using System.Collections;

public class EnemyPatrol : MonoBehaviour
{
    [Header("Waypoints (Rute jalan enemy)")]
    public Transform[] waypoints;
    public float moveSpeed = 2f;
    public float waitAtWaypoint = 0.5f;

    private int currentWaypoint = 0;
    private bool isWaiting = false;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
            rb = gameObject.AddComponent<Rigidbody2D>();

        rb.gravityScale = 0;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        spriteRenderer = GetComponent<SpriteRenderer>();

        if (waypoints.Length > 0)
        {
            transform.position = waypoints[0].position;
            currentWaypoint = 1;
        }
    }

    void Update()
    {
        if (waypoints.Length == 0 || isWaiting) return;

        Vector2 targetPos = waypoints[currentWaypoint].position;
        transform.position = Vector2.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);

        if (spriteRenderer != null)
            spriteRenderer.flipX = targetPos.x < transform.position.x;

        if (Vector2.Distance(transform.position, targetPos) < 0.1f)
        {
            StartCoroutine(WaitAtWaypoint());
        }
    }

    IEnumerator WaitAtWaypoint()
    {
        isWaiting = true;
        yield return new WaitForSeconds(waitAtWaypoint);
        currentWaypoint = (currentWaypoint + 1) % waypoints.Length;
        isWaiting = false;
    }

    // TAMBAHKAN KODE INI DI PALING BAWAH (SEBELUM KURUNG KUrawal terakhir)
    void OnDrawGizmos()
    {
        if (waypoints == null) return;

        Gizmos.color = Color.red;
        foreach (Transform wp in waypoints)
        {
            if (wp != null)
                Gizmos.DrawWireSphere(wp.position, 0.5f);
        }

        Gizmos.color = Color.yellow;
        for (int i = 0; i < waypoints.Length - 1; i++)
        {
            if (waypoints[i] != null && waypoints[i + 1] != null)
                Gizmos.DrawLine(waypoints[i].position, waypoints[i + 1].position);
        }

        if (waypoints.Length > 1 && waypoints[0] != null && waypoints[waypoints.Length - 1] != null)
            Gizmos.DrawLine(waypoints[waypoints.Length - 1].position, waypoints[0].position);
    }
}
// INI KURUNG KUrawal TERAKHIR