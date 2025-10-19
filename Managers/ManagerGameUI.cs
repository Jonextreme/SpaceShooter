using UnityEngine;
using UnityEngine.SceneManagement;

public class ManagerGameUI : MonoBehaviour
{
    public GameObject screen_options;
    public GameObject screen_pause;
    public GameObject screen_canvas_pause;
    public RectTransform rectTransform_resume;
    public RectTransform rectTransform_options;
    public RectTransform rectTransform_main_menu;
    public void Resume()
    {
        rectTransform_resume.localScale = new Vector3(0.61106f, 0.61106f, 0.61106f);
        SoundManager.Instance.PlayUserInterface(SoundManager.Instance.button_clip);
        screen_canvas_pause.SetActive(false);
        Time.timeScale = 1f;
    }

    public void Options()
    {
        rectTransform_options.localScale = new Vector3(0.61106f, 0.61106f, 0.61106f);
        SoundManager.Instance.PlayUserInterface(SoundManager.Instance.button_clip);
        screen_pause.SetActive(false);
        screen_options.SetActive(true);
    }

    public void ReturnFromOptions()
    {
        SoundManager.Instance.PlayUserInterface(SoundManager.Instance.button_clip);
        screen_options.SetActive(false);
        screen_pause.SetActive(true);
    }

    public void MainMenu()
    {
        rectTransform_main_menu.localScale = new Vector3(0.61106f, 0.61106f, 0.61106f);
        SoundManager.Instance.PlayUserInterface(SoundManager.Instance.button_clip);
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu");
    }
}
