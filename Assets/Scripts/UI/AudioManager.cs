using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] AudioSource SFXSource;


    //all the things that will need a sound clip
    public AudioClip projectile;
    public AudioClip UltimateAttack;
    public AudioClip death;
    public AudioClip Teleport;
    public AudioClip slashAttack;
    public AudioClip chargeAttack;

    public void PlaySFX(AudioClip clip)
    {
        SFXSource.PlayOneShot(clip);
    }



}
