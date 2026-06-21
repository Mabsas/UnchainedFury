using UnityEngine;

public class PlayerAttack_L2 : MonoBehaviour
{
    [Header("Attack")]
    [SerializeField] private Transform attackPoint;   // empty child at sword tip
    [SerializeField] private float attackRadius = 0.8f;
    [SerializeField] private LayerMask enemyLayers;
    [SerializeField] private int attackDamage = 25;

    // Animation Event hook — name must match the event on your Attack clips
    public void DealDamage()
    {
        if (!attackPoint) return;

        var hits = Physics2D.OverlapCircleAll(attackPoint.position, attackRadius, enemyLayers);
        foreach (var h in hits)
        {
            // Get Health on the enemy (on same object OR parent)
            var health = h.GetComponentInParent<Health_L2>();
            if (health != null)
                health.TakeDamage(attackDamage);
        }
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        if (!attackPoint) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
    }
#endif
}
