using UnityEngine;
using TMPro;

public class PlayerInteracter : MonoBehaviour
{
    [Header("Interact Setting")]
    public Transform mCamera;
    public float interactRange = 2f;

    [Header("UI Elements")]
    public TMP_Text interactText;
    public GameObject interactItem;
    public GameObject interactK;

    [Header("Cold System")]
    public float maxCold = 100f;
    public float coldGainRate = 4.0f;
    private float currentCold;

    [Header("Door SFX")]
    public AudioClip keycardSuccessSound;
    public AudioClip keycardFailSound;
    public AudioSource audioSource;

    void Update()
    {
        HandleInteraction();
        UpdateColdSystem();
    }

    void HandleInteraction()
    {
        if (Physics.Raycast(mCamera.position, mCamera.forward, out RaycastHit hitInfo, interactRange))
        {
            InteractableBase interactable = hitInfo.collider.GetComponent<InteractableBase>();
            if (interactable != null)
            {
                interactText.text = interactable.message;
                interactText.gameObject.SetActive(true);
                interactItem.gameObject.SetActive(true);
                interactK.gameObject.SetActive(KeycardInteract.hasKeycard);

                if (Input.GetKeyDown(KeyCode.E))
                {
                    if (KeycardInteract.hasKeycard)
                    {
                        audioSource.PlayOneShot(keycardSuccessSound);
                    }
                    else
                    {
                        audioSource.PlayOneShot(keycardFailSound);
                    }
                    interactable.Interact();
                }
            }
            else
            {
                ClearUI();
            }
        }
        else
        {
            ClearUI();
        }
    }

    void ClearUI()
    {
        interactText.gameObject.SetActive(false);
        interactItem.gameObject.SetActive(false);
        interactK.gameObject.SetActive(false);
    }

    void UpdateColdSystem()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;

        currentCold += coldGainRate * Time.deltaTime;
        currentCold = Mathf.Clamp(currentCold, 0, maxCold);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.UpdateColdMeter(currentCold, maxCold);
        }

        if (currentCold >= maxCold)
        {
            GameManager.Instance?.GameOver();
        }
    }

    public void WarmUp(float amount)
    {
        currentCold = Mathf.Max(currentCold - amount, 0);
        GameManager.Instance?.UpdateColdMeter(currentCold, maxCold);
    }

    public void WarmDown(float amount)
    {
        currentCold = Mathf.Min(currentCold + amount, maxCold);
        GameManager.Instance?.UpdateColdMeter(currentCold, maxCold);
    }
}