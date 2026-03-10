using UnityEngine;
using UnityEngine.Audio;
using System.Collections;

public class DamageAbleObj : MonoBehaviour
{
    [Header("Death Effects")]
    public GameObject deathParticlePrefab;
    public AudioClip deathSFX;
    [Range(0, 1)] public float deathVolume = 1f;

    public AudioClip roarSFX;
    public AudioSource audioSource;

    [Header("Health Setting")]
    public float hp = 100f;
    protected float hpDamage = 0f;

    public bool isDead = false;

    IEnumerator Roar()
    {
        while (true)
        {
            if (audioSource != null && roarSFX != null)
                audioSource.PlayOneShot(roarSFX);

            yield return new WaitForSeconds(Random.Range(2f, 10f));
        }
    }

    void Start()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (roarSFX != null && audioSource != null)
            StartCoroutine(Roar());
    }

    public void TakeDamage(float damage)
    {
        hpDamage += damage;
        if (hpDamage >= hp)
        {
            OnDie();
        }
        else
        {
            OnHit();
        }
    }

    public virtual void OnHit()
    {
        Debug.Log($"Hit! Remaining HP: {hp - hpDamage}");
    }

    public virtual void OnDie()
    {
        Debug.Log("Die!");

        if (deathSFX != null)
        {
            AudioSource.PlayClipAtPoint(deathSFX, transform.position, deathVolume);
        }

        if (deathParticlePrefab != null)
        {
            GameObject effect = Instantiate(deathParticlePrefab, transform.position, Quaternion.identity);
            Destroy(effect, 5f);
        }

        isDead = true;
        Destroy(gameObject, 0.1f);
    }
}