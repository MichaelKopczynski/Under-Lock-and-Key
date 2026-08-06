using UnityEngine;

public class BGMusic : MonoBehaviour
{
    public static BGMusic instance {get; private set;}

    [SerializeField] private AudioSource sfxChannel;

    public AudioClip grate;
    public AudioClip boiling;
    public AudioClip drinking;
    public AudioClip pop;
    public AudioClip rat;
    public AudioClip ratdeath;
    public AudioClip win;
    public AudioClip fire;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip != null)
        {
            sfxChannel.PlayOneShot(clip);
        }
    }
}
