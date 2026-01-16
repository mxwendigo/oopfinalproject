using UnityEngine;

public class AttackState : BaseState
{
    private float attackCooldown = 1f;
    private float attackRange = 1.5f;
    private float lastAttackTime;

    public AttackState(EnemyStateMachine stateMachine, Enemy enemy, Transform player)
        : base(stateMachine, enemy, player)
    {
    }

    public override void Execute()
    {
        float distance = Vector3.Distance(enemy.transform.position, player.position);

        if (distance > attackRange)
        {
            stateMachine.ChangeState(
                new ChaseState(stateMachine, enemy, player)
            );
            return;
        }

        if (Time.time >= lastAttackTime + attackCooldown)
        {
            Attack();
            lastAttackTime = Time.time;
        }
    }

    private void Attack()
    {
        Debug.Log("Enemy attacking player");

        IDamageable damageable = player.GetComponent<IDamageable>();
        if (damageable != null)
        {
            damageable.TakeDamage(10);
        }
    }

}
