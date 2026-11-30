using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class EnemyBehavior : MonoBehaviour
{

    public float health = 100;
    [SerializeField] private float speed;
    private GameObject player;
    public Transform firePoint;
    public Transform playerAimTarget;
    public LayerMask shootables;
    public float maxRange = 40f;
    public float enemyDamage = 4f;
    public float fireInterval = 1.2f;
    public float turnSpeed = 8f;
    private float bulletCooldown;
    public Vector3 randomMov;
    public Coroutine coRoutineCheck;
    private PlayerStats playerStats;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        playerStats = player.GetComponent<PlayerStats>();
    }

    // Update is called once per frame
    void Update()
    {
        if (health <= 0)
        {
            Destroy(gameObject);
        }
        transform.position = Vector3.MoveTowards(transform.position, randomMov, speed * Time.deltaTime);

        if (coRoutineCheck == null) 
        {
            coRoutineCheck = StartCoroutine(ChangeDirection());
        }

        if (playerAimTarget == null || firePoint == null) return;

        Vector3 toTarget = playerAimTarget.position - firePoint.position;
        float distance = toTarget.magnitude;

        if (distance > maxRange) return;

        Vector3 direction = toTarget.normalized;
        RotateToward(direction);

        if (Time.time >= bulletCooldown)
        {
            Shoot(direction);
            bulletCooldown = Time.time + fireInterval;
        }
    }

     void RotateToward(Vector3 direction)
    {
        Vector3 flatDir = new Vector3(direction.x, 0f, direction.z);
        if (flatDir.sqrMagnitude > 0.001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(flatDir);
            transform.rotation = targetRot;
        }
    }

    void Shoot(Vector3 direction)
{

    if (Physics.Raycast(firePoint.position, direction, out RaycastHit hit, maxRange, shootables, QueryTriggerInteraction.Ignore))
    {
        Debug.DrawLine(firePoint.position, hit.point, Color.red, 1f);

        if (playerStats != null && hit.transform.IsChildOf(player.transform))
        {
            playerStats.TakeDamage(enemyDamage);
        }
    }
}

    public IEnumerator ChangeDirection()
    {
        randomMov = new Vector3(player.transform.position.x * (Random.Range(-10.0f, 10.0f)), player.transform.position.y, player.transform.position.z * (Random.Range(-10.0f, 10.0f)));
        yield return new WaitForSeconds(2);
        coRoutineCheck = null; 
    }

}
