using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum SoundType
{
    None,
    Bounce,
    BounceRedirect,
    Jump,
    JumpPrepare,
    Slide,
    Death,
}

public class SlimeSoundManager : MonoBehaviour
{
    public static SlimeSoundManager Instance;

    AudioSource soundSource;
    [SerializeField] AudioClip bounce;
    [SerializeField] AudioClip bounceRedirect;
    [SerializeField] AudioClip jump;
    [SerializeField] AudioClip jumpShort;
    [SerializeField] AudioClip jumpPrepare;
    [SerializeField] AudioClip slide;
    [SerializeField] AudioClip death;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        soundSource = GetComponent<AudioSource>();
    }

    public void PlaySound(SoundType sound)
    {
        soundSource.volume = 1f;
        soundSource.pitch = 1f;
        switch (sound)
        {
            case SoundType.None:
                soundSource.Stop();
                break;
            case SoundType.Bounce:
                //soundSource.Stop();
                soundSource.PlayOneShot(bounce);
                break;
            case SoundType.BounceRedirect:
                //soundSource.Stop();
                soundSource.PlayOneShot(bounceRedirect);
                break;
            case SoundType.JumpPrepare:
                //soundSource.Stop();
                soundSource.PlayOneShot(jumpPrepare);
                break;
            case SoundType.Jump:
                //soundSource.Stop();
                soundSource.pitch = 1f;
                soundSource.PlayOneShot(jump);
                break;
            case SoundType.Slide:
                soundSource.clip = slide;
                soundSource.Play();
                soundSource.loop = true;
                break;
            case SoundType.Death:
                soundSource.clip = death;
                soundSource.volume = 0.8f;
                soundSource.Play();
                break;
        }
    }

    public void ChangePitch(float new_pitch)
    {
        soundSource.pitch = new_pitch;
    }

    public void ScalePitch(float extra_pitch)
    {
        soundSource.pitch += extra_pitch * Time.deltaTime;
    }
}
