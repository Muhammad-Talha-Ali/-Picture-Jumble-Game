using UnityEngine;

public class UIAudioManager : MonoBehaviour
{
    public static UIAudioManager Instance;

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip buttonClick;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void PlayButtonClick()
    {
        audioSource.PlayOneShot(buttonClick);
    }
}
