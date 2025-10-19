using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class ManagerVictoryButtons : MonoBehaviour
{
    private void Awake()
    {
        DontDestroyOnLoad(gameObject); // Keeps this object alive when loading a new scene
    }

    public void PlayAgain()
    {
        SoundManager.Instance.PlayUserInterface(SoundManager.Instance.button_clip); // Play button click sound
        SceneManager.LoadScene("Game"); // Reloads the game scene
        Time.timeScale = 1; // Ensure the game is not paused
    }

    public void MainMenu()
    {
        SoundManager.Instance.PlayUserInterface(SoundManager.Instance.button_clip); // Play button click sound
        SceneManager.LoadScene("Menu"); // Loads the main menu scene
    }

    public void Continue()
    {
        SoundManager.Instance.ambient_sound.clip = SoundManager.Instance.music_initial; // Set ambient music to initial track
        SoundManager.Instance.PlayMusic(0f); // Play music immediately
        StartCoroutine(SoundManager.Instance.music_fade_in()); // Fade in the music
        SoundManager.Instance.PlayUserInterface(SoundManager.Instance.button_clip); // Play button click sound
        ManagerLevel.Instance.ParentEverything.SetActive(true); // Reactivate the main game UI
        Time.timeScale = 1; // Resume normal time
        SceneManager.UnloadSceneAsync("Victory"); // Unload the victory screen scene
        Invoke("Destroy", 5f); // Schedule destruction of this manager after 5 seconds
    }

    private void Destroy()
    {
        ManagerSpawnEnemy.Instance.can_spawn_enemy = true; // Allow enemies to spawn again
        Destroy(gameObject); // Destroy this manager object
    }
}
