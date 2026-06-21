using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class HealthPickup : MonoBehaviour
{
    [SerializeField] private int healAmount = 10;
    [SerializeField] private bool consumeIfFull = false; // if false, leave the pickup when player is full
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private GameObject pickupVFX;       // optional
    [SerializeField] private AudioClip pickupSFX;        // optional

    private void Reset()
    {
        // Auto-mark the collider as trigger on add
        var col = GetComponent<Collider2D>();
        if (col) col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag)) return;

        // Works even if the collider we hit is a child of the player
        Health_L2 hp = other.GetComponentInParent<Health_L2>();
        if (hp == null) return;

        int gained = hp.Heal(healAmount);

        if (gained > 0 || consumeIfFull)
        {
            if (pickupVFX) Instantiate(pickupVFX, transform.position, Quaternion.identity);
            if (pickupSFX) AudioSource.PlayClipAtPoint(pickupSFX, transform.position);

            Destroy(gameObject);
        }
    }
}
