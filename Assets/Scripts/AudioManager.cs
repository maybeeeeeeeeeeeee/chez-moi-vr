using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    public AudioSource sourceEffets;
    public AudioClip sonCapture;
    public AudioClip sonDepot;
    public AudioClip sonTouche;
    public AudioClip sonVictoire;
    public AudioClip sonDefaite;

    void Awake()
    {
        Instance = this;
    }

    public void Jouer(AudioClip son)
    {
        sourceEffets.PlayOneShot(son);
    }
}
