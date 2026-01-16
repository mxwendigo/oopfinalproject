using UnityEngine;

public class PlayerShooter : MonoBehaviour
{
    public float fireRate = 0.3f;

    private float nextFireTime;

    void Update()
    {
        if (Input.GetKey(KeyCode.Space) && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    void Shoot()
    {
        GameObject bullet = ObjectPoolManager.Instance.GetBullet();

        if (bullet != null)
        {
            bullet.transform.position = transform.position + transform.forward;
            bullet.transform.rotation = transform.rotation;
            bullet.SetActive(true);
        }
    }
}

