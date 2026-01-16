using System.Collections.Generic;
using UnityEngine;

public class ObjectPoolManager : MonoBehaviour
{
    public static ObjectPoolManager Instance;

    [Header("Bullet Pool")]
    public GameObject bulletPrefab;
    public int poolSize = 20;

    private List<GameObject> bulletPool = new List<GameObject>();

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            CreatePool();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void CreatePool()
    {
        for (int i = 0; i < poolSize; i++)
        {
            GameObject bullet = Instantiate(bulletPrefab);
            bullet.SetActive(false);
            bulletPool.Add(bullet);
        }
    }

    public GameObject GetBullet()
    {
        foreach (GameObject bullet in bulletPool)
        {
            if (!bullet.activeInHierarchy)
            {
                return bullet;
            }
        }

        return null;
    }
}
