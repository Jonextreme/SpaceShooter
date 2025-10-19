using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; } // Singleton instance

    [Header("Audio Sources")]
    public AudioSource ambient_sound;       // Background music
    public AudioSource sounds_effects;      // In-game sound effects
    public AudioSource user_interface;      // UI click sounds

    [Header("Audio Clips")]
    public AudioClip button_clip;            // UI button click
    public AudioClip damage_clip;            // Generic damage sound
    public AudioClip take_damage_player_clip; // Player damage sound
    public AudioClip explosion_clip;         // Explosion sound
    public AudioClip attack_player_clip_buffado; // Buffed player attack
    public AudioClip attack_player_clip;     // Normal player attack
    public AudioClip attack_enemy_clip;      // Enemy attack
    public AudioClip escudo_clip;            // Shield sound
    public AudioClip power_up_clip;          // Power-up collected
    public AudioClip music_initial;          // Initial background music
    public AudioClip music_boss;             // Boss battle music

    [Header("Audio Mixer")]
    public AudioMixer my_mixer;

    [Header("Volume Sliders")]
    public static float vol_slider_master = 0.5f;
    public static float vol_slider_music = 0.5f;
    public static float vol_slider_sfx = 0.5f;
    public static float vol_slider_user_interface = 0.5f;

    private void Awake()
    {
        // Singleton pattern
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); // Ensure only one SoundManager exists
            return;
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Keep SoundManager between scenes
        }
    }

    private void Start()
    {
        // Apply initial volumes to mixer
        SetMasterVol(vol_slider_master);
        SetMusicVol(vol_slider_music);
        SetSoundsEffectsVol(vol_slider_sfx);
        SetUserInterfaceVol(vol_slider_user_interface);
    }

    // Play background music at a specified volume
    public void PlayMusic(float volume)
    {
        ambient_sound.volume = volume;
        ambient_sound.Play();        
    }

    // Stop background music
    public void StopMusic()
    {
        ambient_sound.Stop();
    }

    // Play a sound effect at a specific volume
    public void PlaySoundEffects(AudioClip clip, float volume)
    {
        var audio_listener = GameObject.FindAnyObjectByType<AudioListener>();
        if (clip && audio_listener)
        {
            sounds_effects.PlayOneShot(clip, volume);
        }
    }

    // Play a UI sound (volume is fixed in AudioSource)
    public void PlayUserInterface(AudioClip clip)
    {
        user_interface.PlayOneShot(clip);
    }

    // Set volume on audio mixer using logarithmic scale
    public void SetMasterVol(float vol)
    {
        my_mixer.SetFloat("Master", Mathf.Log10(Mathf.Clamp(vol, 0.0001f, 1f)) * 20f);
    }

    public void SetMusicVol(float vol)
    {
        my_mixer.SetFloat("Music", Mathf.Log10(Mathf.Clamp(vol, 0.0001f, 1f)) * 20f);
    }

    public void SetSoundsEffectsVol(float vol)
    {
        my_mixer.SetFloat("SoundsEffects", Mathf.Log10(Mathf.Clamp(vol, 0.0001f, 1f)) * 20f);
    }

    public void SetUserInterfaceVol(float vol)
    {
        my_mixer.SetFloat("UserInterface", Mathf.Log10(Mathf.Clamp(vol, 0.0001f, 1f)) * 20f);
    }

    // Fade in music gradually
    public IEnumerator music_fade_in()
    {
        while (ambient_sound.volume < 0.05f)
        {
            ambient_sound.volume += 0.00003f;
            yield return null;
        }
    }

    // Fade out music gradually
    public IEnumerator music_fade_out()
    {
        while (ambient_sound.volume > 0.00004f)
        {
            ambient_sound.volume -= 0.00005f;
            yield return null;
        }
    }
}
