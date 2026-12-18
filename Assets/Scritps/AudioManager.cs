using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip racketHitSound;
    [SerializeField] AudioClip goalSound;
    [SerializeField] AudioClip victorySound;

    public  void PlayRacketHit()
    {
        audioSource.PlayOneShot(racketHitSound);
    }

    public void  PlayGoalSound()
    {
        audioSource.PlayOneShot(goalSound);
    }

    public void PlayVictorySound()
    {
        audioSource.PlayOneShot(victorySound);
    }
}
