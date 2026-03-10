using UnityEngine;

public class KeycardInteract : MonoBehaviour
{
    public static bool hasKeycard = false;

    public AudioClip audioClip;
    public AudioSource audioSource;

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.tag == "Player")
        {
            hasKeycard = true;
            audioSource.PlayOneShot(audioClip);
            Destroy(gameObject, audioClip.length);
        }
    }
}
