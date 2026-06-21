using UnityEngine;

public class GoalTrigger : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (LevelFlowManager.Instance) LevelFlowManager.Instance.OnGoalReached();
        var col = GetComponent<Collider2D>(); if (col) col.enabled = false; // one-shot
    }
}
