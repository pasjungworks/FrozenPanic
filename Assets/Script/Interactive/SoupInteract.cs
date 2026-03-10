using UnityEngine;

public class SoupInteract : MonoBehaviour
{
    public float WarmthAmount = 30f;

    public AudioClip audioClip;
    public AudioSource audioSource;

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.tag == "Player")
        {
            PlayerInteracter p = collision.GetComponent<PlayerInteracter>();
            if (p != null)
            {
                p.WarmUp(WarmthAmount);
                audioSource.PlayOneShot(audioClip);
                Destroy(gameObject, audioClip.length);
            }
        }
    }
}
