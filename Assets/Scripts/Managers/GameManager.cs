using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private int killCount;
    private float survivalTime;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void Update()
    {
        survivalTime += Time.deltaTime;
    }

    public void AddKill()
    {
        killCount++;
        Debug.Log("Kills: " + killCount);
    }

    public float GetSurvivalTime()
    {
        return survivalTime;
    }
}
