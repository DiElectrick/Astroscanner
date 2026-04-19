using UnityEngine;

public class ScanAudio : MonoBehaviour
{
    [SerializeField] AudioSource audioSource;
    [SerializeField] float minPitch = 0.5f;
    [SerializeField] float maxPitch = 2f;

    float lastFill = 0;

    public void PlaySoundForFill(float fill)
    {
        if (fill > lastFill)
        {
            audioSource.pitch = Mathf.Lerp(minPitch, maxPitch, fill);
            audioSource.PlayOneShot(audioSource.clip);
        }
        lastFill = fill;
    }
}