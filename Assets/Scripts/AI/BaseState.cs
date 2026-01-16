using UnityEngine;

public abstract class BaseState
{
    protected EnemyStateMachine stateMachine;
    protected Enemy enemy;
    protected Transform player;

    public BaseState(EnemyStateMachine stateMachine, Enemy enemy, Transform player)
    {
        this.stateMachine = stateMachine;
        this.enemy = enemy;
        this.player = player;
    }

    public abstract void Execute();
}
