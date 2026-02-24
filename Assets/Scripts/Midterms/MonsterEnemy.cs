using UnityEngine;

public class MonsterEnemy : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private Animator animator;
    private bool isDead = false;

    public void Die()
    {
        if (isDead) return;
        isDead = true;
        animator.SetTrigger("Die");
        EnemySpawner.Instance.DecreaseCurrentEnemies();
    }
}