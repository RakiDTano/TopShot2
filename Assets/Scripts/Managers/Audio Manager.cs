using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] AudioSource FiringSource;
    [SerializeField] AudioSource PickUpCollectSource;
    [SerializeField] AudioSource BGMusicSource;
    public void PlayPickUpSound(AudioClip toPlaySound)
    {
        PickUpCollectSource.clip = toPlaySound;
        PickUpCollectSource.Play();
    }
   
    public void PlayFiringSounds(AudioClip FiringSound)
    {
        FiringSource.PlayOneShot(FiringSound);
    }

    public void MuteAllSounds()
    {

    }
}
