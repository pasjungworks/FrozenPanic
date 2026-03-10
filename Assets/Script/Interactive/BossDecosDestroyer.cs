using UnityEngine;

public class BossDecosDestroyer : MonoBehaviour
{
    public DamageAbleObj boss;

    public void Update()
    {
        if (boss != null && boss.isDead)
        {
            Destroy(gameObject);
        }
    }
}
