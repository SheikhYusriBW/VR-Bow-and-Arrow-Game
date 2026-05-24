using UnityEngine;

public class ArrowHit : MonoBehaviour
{
    public int pointsValue = 10; // Points awarded when this target is hit
    public ArrowManager arrowManager;

    void Start()
    {

        if (arrowManager == null)
        {
            Debug.LogError("ArrowManager not found in the scene!");
        }
    }

    void Update()
    {

    }

    // Detect collision with arrow
    void OnCollisionEnter(Collision collision)
    {
        // Check if the colliding object is an arrow
        if (collision.gameObject.CompareTag("Arrow"))
        {
            HitTarget();
        }
    }

    // Alternative: If using triggers instead of collisions
    void OnTriggerEnter(Collider other)
    {
        // Check if the colliding object is an arrow
        if (other.CompareTag("Arrow"))
        {
            HitTarget();
        }
    }

    void HitTarget()
    {
        // Check if game is active and ArrowManager exists
        if (arrowManager != null && arrowManager.IsGameActive())
        {
            // Add score to the manager
            arrowManager.AddScore(pointsValue);

            // Optional: Add visual/audio feedback here
            Debug.Log("Target Hit! +" + pointsValue + " points");

            // Optional: Destroy the arrow after hit
            // Destroy(collision.gameObject);
        }
    }
}