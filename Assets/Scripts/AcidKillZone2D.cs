// Put this on the Acid root with a Trigger 2D collider
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class AcidKillZone2D : MonoBehaviour
{
    public string targetTag = "Player";

    void Reset() { GetComponent<Collider2D>().isTrigger = true; }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(targetTag)) return;

        var health = other.GetComponentInParent<Health_L2>();
        if (health != null && !health.IsDead)
            health.Kill();                // <-- instant death
        else
            other.SendMessage("Die", SendMessageOptions.DontRequireReceiver);
    }
}
