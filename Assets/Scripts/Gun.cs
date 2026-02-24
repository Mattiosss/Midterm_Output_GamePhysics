using UnityEngine;

public class Gun : MonoBehaviour
{
    [SerializeField] private Camera gameCamera;
    [SerializeField] private float damage;
    [SerializeField] private LayerMask enemyMask;

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (GameManager.Instance.IsGameOver) return;

            Ray ray = gameCamera.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit, enemyMask))
            {
                if (hit.transform.TryGetComponent<MonsterEnemy>(out MonsterEnemy monsterEnemy))
                {
                    monsterEnemy.Die();
                }
            }
        }
    }
}