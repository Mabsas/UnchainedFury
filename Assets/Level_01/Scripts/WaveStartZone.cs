using UnityEngine;

/// <summary>
/// Put this on a GameObject with a 2D trigger collider positioned at the red-arrow area.
/// When the player enters, it tells the WaveManager to begin.
/// </summary>
[RequireComponent(typeof(BoxCollider2D))]
public class WaveStartZone : MonoBehaviour
{
    [Tooltip("Reference to the WaveManager in the scene.")]
    public WaveManager waveManager;

    [Tooltip("Tag used by your player GameObject.")]
    public string playerTag = "Player";

    [Header("One-shot")]
    public bool destroyAfterTrigger = true;
    private bool fired;

    void Reset()
    {
        var col = GetComponent<BoxCollider2D>();
        col.isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (fired) return;
        if (!other || !other.CompareTag(playerTag)) return;

        if (waveManager)
        {
            waveManager.BeginWaves();
            fired = true;

            if (destroyAfterTrigger)
                Destroy(gameObject);
        }
        else
        {
            Debug.LogWarning("WaveStartZone: WaveManager is not assigned.");
        }
    }

    // Nice visual in the Scene view
    void OnDrawGizmos()
    {
        var col = GetComponent<Collider2D>();
        if (!col) return;

        Gizmos.color = new Color(0.2f, 1f, 0.2f, 0.25f);
        Gizmos.matrix = transform.localToWorldMatrix;

        if (col is BoxCollider2D b2d)
            Gizmos.DrawCube(b2d.offset, b2d.size);
    }
}