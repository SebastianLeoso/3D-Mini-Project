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
    public float maxRange = 10f;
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

    // In this update the health is checked. A coroutineCheck is put in place to make sure coroutine calls don't start while one is currently in progress. It constantly checks the distance between enemy and player. If player is within range it moves the enemy towards the player.
    void Update()
    {
        if (health <= 0)
        {
            Destroy(gameObject);
        }
        

        if (coRoutineCheck == null) 
        {
            coRoutineCheck = StartCoroutine(ChangeDirection());
        }

        if (playerAimTarget == null || firePoint == null) return;

        Vector3 toTarget = playerAimTarget.position - firePoint.position;
        float distance = toTarget.magnitude;

        if (distance > maxRange) return;

        Vector3 direction = toTarget.normalized;
        if (distance < maxRange) {
            transform.position = Vector3.MoveTowards(transform.position, randomMov, speed * Time.deltaTime);
        RotateToward(direction);
        }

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

    //A shooting method using raycasts.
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
