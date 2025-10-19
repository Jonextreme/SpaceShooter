using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ManagerGameOverButtons : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void PlayAgain()
    {
        SoundManager.Instance.PlayUserInterface(SoundManager.Instance.button_clip);
        SceneManager.LoadScene("Game");
    }
    public void MainMenu()
    {
        SoundManager.Instance.PlayUserInterface(SoundManager.Instance.button_clip);
        SceneManager.LoadScene("Menu");
    }
}
