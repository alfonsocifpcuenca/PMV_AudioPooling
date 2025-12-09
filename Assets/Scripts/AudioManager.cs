using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class AudioManager
{
    private GameObject _parentPooling;
    private List<AudioSource> _audioSources = new List<AudioSource>();

    public AudioManager(GameObject parent)
    {
        this._parentPooling = parent;
    }

    /// <summary>
    /// Reproduce un AudioClip pasado por parámetro
    /// </summary>
    /// <param name="clip"></param>
    public void PlaySound(AudioClip clip)
    {
        // Obtenemos un AudioSource Idle
        var audioSource = this.GetOrCreateAudioSource();
        // Establecemos el clip
        audioSource.clip = clip;
        // Reproducimos el sonido
        audioSource.Play();
    }

    /// <summary>
    /// Devuelve o crea un AudioSource Idle
    /// </summary>
    /// <returns></returns>
    private AudioSource GetOrCreateAudioSource()
    {
        // Buscamos de la lista de AudioSources el primero Idle
        AudioSource audioSource = this._audioSources.Where(x => x.isPlaying == false).FirstOrDefault();

        // Si no hay ninguno, lo creamos
        if (audioSource == null)
        {
            audioSource = this._parentPooling.AddComponent<AudioSource>();
            this._audioSources.Add(audioSource);
        }

        // Devolvemos el AudioSource correspondiente
        return audioSource;
    }
}
