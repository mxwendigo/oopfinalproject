using UnityEngine;

public class ChaseState : BaseState
{
    private float moveSpeed = 2f;
    private float attackRange = 1.5f;

    public ChaseState(EnemyStateMachine stateMachine, Enemy enemy, Transform player)
        : base(stateMachine, enemy, player)
    {
    }

    public override void Execute()
    {
        float distance = Vector3.Distance(enemy.transform.position, player.position);

        if (distance <= attackRange)
        {
            stateMachine.ChangeState(
                new AttackState(stateMachine, enemy, player)
            );
            return;
        }

        Vector3 direction = (player.position - enemy.transform.position).normalized;
        enemy.transform.position += direction * moveSpeed * Time.deltaTime;
    }
}
