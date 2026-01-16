using UnityEngine;

public class EnemyStateMachine : MonoBehaviour
{
    public BaseState currentState;

    private Enemy enemy;
    private Transform player;

    void Start()
    {
        enemy = GetComponent<Enemy>();
        player = GameObject.FindWithTag("Player").transform;

        currentState = new ChaseState(this, enemy, player);
    }

    void Update()
    {
        currentState.Execute();
    }

    public void ChangeState(BaseState newState)
    {
        currentState = newState;
    }
}
