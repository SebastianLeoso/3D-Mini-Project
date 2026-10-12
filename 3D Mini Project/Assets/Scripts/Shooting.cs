using UnityEngine;
using System.Collections;
using TMPro;
public class Shooting : MonoBehaviour
{

    [Header("Gun Stats")]

    [SerializeField] private float gunDamage;
    [SerializeField] private float bulletInterval;
    [SerializeField] private int magSize;
    private float reloadTime = 1.5f;
    private int currentAmmo;

    [Header("Assigners")]

    public TextMeshProUGUI ammoCount;
    public GameObject reloadTxt;
    public LayerMask shootables;

    [SerializeField] private GunAnimationController gunAnimationController;
    private Coroutine coRoutineCheck;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentAmmo = magSize;
    }

    public void ShootGun()
    {
        if (currentAmmo > 0 && coRoutineCheck == null)
        {
            coRoutineCheck = StartCoroutine(ShootInterval());
        }
        
    }

    public IEnumerator ShootInterval() 
    {
        RaycastHit hit;
            if (Physics.Raycast(transform.position, transform.TransformDirection(Vector3.forward), out hit, Mathf.Infinity, shootables))

            {
                Debug.DrawRay(transform.position, transform.TransformDirection(Vector3.forward) * hit.distance, Color.yellow);
                hit.collider.GetComponent<EnemyBehavior>().health -= gunDamage;
                Debug.Log(hit.collider.GetComponent<EnemyBehavior>().health);
            }
        gunAnimationController.GunShootAnim();
        currentAmmo -= 1;
        yield return new WaitForSeconds(bulletInterval);
        coRoutineCheck = null;         
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R) && currentAmmo < magSize) 
        {
            StartCoroutine(reloading(reloadTime));
        }
        if (Input.GetMouseButtonDown(0) && magSize > 0) 
        {
            ShootGun();
        }

        ammoCount.text = currentAmmo.ToString() + "/" + magSize.ToString();
    }

    public IEnumerator reloading(float reloadTime) 
    {
        gunAnimationController.GunReloadAnim();
        yield return new WaitForSeconds(reloadTime);
        currentAmmo = magSize;
    }
}
