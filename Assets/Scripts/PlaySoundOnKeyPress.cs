using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class PlaySoundOnKeyPress : MonoBehaviour
{
    private AudioSource _audioSource;

    [SerializeField] private AudioClip _audioClip;
    [SerializeField] private KeyCode _keyCode;

    private void Awake()
    {
        this._audioSource = this.GetComponent<AudioSource>();
        this._audioSource.clip = this._audioClip;
    }

    void Update()
    {
        this.PlaySoundHandler();        
    }

    private void PlaySoundHandler()
    {
        if (Input.GetKeyDown(this._keyCode))
        {
            this._audioSource.Play();
        }
    }
}
