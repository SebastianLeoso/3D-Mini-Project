using UnityEngine;
using System.Collections;

public class GunAnimationController : MonoBehaviour
{
    private Animator gunAnimationController;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gunAnimationController = GetComponent<Animator>();
    }


    public void GunShootAnim () 
    {
        StartCoroutine(GunShootTimer());
    }

    IEnumerator GunShootTimer ()
    {
        gunAnimationController.SetBool("Shoot", true);
        yield return new WaitForSeconds(0.35f);
        gunAnimationController.SetBool("Shoot", false);
    }
    
    public void GunReloadAnim () 
    {
        StartCoroutine(GunReloadTimer());
    }

    IEnumerator GunReloadTimer ()
    {
        gunAnimationController.SetBool("Reload", true);
        yield return new WaitForSeconds(1.5f);
        gunAnimationController.SetBool("Reload", false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
