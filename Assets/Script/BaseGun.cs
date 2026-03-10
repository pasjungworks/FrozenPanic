using UnityEngine;
using System.Collections;

public class BaseGun : MonoBehaviour
{
    [Header("Gun Setting")]
    public Transform mCameraT;

    public float damage = 10f;
    public float fireRate = 0.1f;

    private float nextFireTime = 0f;
    private bool isFiring = false;

    [Header("FX")]
    public GameObject gunFxPrefab;
    public float gunFxLifeTime = 5f;

    public GameObject fxAtGun;
    public float fxAtGunDuration = 0.3f;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            isFiring = true;
        }

        if (Input.GetKeyUp(KeyCode.Mouse0))
        {
            isFiring = false;
            fxAtGun.SetActive(false);
        }

        if (isFiring && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireRate;

            fxAtGun.SetActive(true);
            StartCoroutine(DisableGunFxAfterDelay(fxAtGunDuration));

            PerformShot();
        }
    }

    private IEnumerator DisableGunFxAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (!isFiring)
        {
            fxAtGun.SetActive(false);
        }
    }

    private void PerformShot()
    {
        RaycastHit hitInfo;
        if (Physics.Raycast(mCameraT.position, mCameraT.forward, out hitInfo))
        {
            Debug.Log($"Hit {hitInfo.collider.name}");

            DamageAbleObj dObj = hitInfo.collider.GetComponent<DamageAbleObj>();
            if (dObj != null)
            {
                dObj.TakeDamage(damage);

                //particle only on enemies
                if (gunFxPrefab != null)
                {
                    GameObject gunFx = Instantiate(gunFxPrefab, hitInfo.point, Quaternion.LookRotation(hitInfo.normal));
                    Destroy(gunFx, gunFxLifeTime);
                }
            }
        }
        else
        {
            Debug.Log("Missed!");
        }
    }
}