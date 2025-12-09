using UnityEngine;

public class PlaySoundOnKeyPressWithPooling : MonoBehaviour
{
    [SerializeField] private AudioClip _audioClip;
    [SerializeField] private KeyCode _keyCode;

    private void Awake()
    {
    }

    void Update()
    {
        this.PlaySoundHandler();        
    }

    private void PlaySoundHandler()
    {
        if (Input.GetKeyDown(this._keyCode))
        {
            GameManager.Instance.AudioManager.PlaySound(this._audioClip);
        }
    }
}
