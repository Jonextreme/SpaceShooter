using UnityEngine;
using UnityEngine.SceneManagement;

public class ManagerButtons : MonoBehaviour
{
    public static ManagerButtons Instance { get; private set; }

    public RectTransform rectTransform_play;
    public RectTransform rectTransform_controls;
    public RectTransform rectTransform_options;
    public RectTransform rectTransform_quit;
    public GameObject screen_initial;
    public GameObject screen_controls;
    public GameObject screen_options;
    public string SceneLoadPlay = "SampleScene";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            Debug.Log("GAMEOBJECT DESTRUIDO");
        }
        else
        {
            Instance = this;
        }
    }

    public void Play()
    {
        SoundManager.Instance.PlayUserInterface(SoundManager.Instance.button_clip);
        rectTransform_play.localScale = new Vector3(0.61106f, 0.61106f, 0.61106f);
        SceneManager.LoadSceneAsync(SceneLoadPlay);
    }

    public void Controls()
    {
        SoundManager.Instance.PlayUserInterface(SoundManager.Instance.button_clip);
        rectTransform_controls.localScale = new Vector3(0.61106f, 0.61106f, 0.61106f);
        screen_initial.SetActive(false);
        screen_controls.SetActive(true);
    }

    public void Options()
    {
        SoundManager.Instance.PlayUserInterface(SoundManager.Instance.button_clip);
        rectTransform_options.localScale = new Vector3(0.61106f, 0.61106f, 0.61106f);
        screen_initial.SetActive(false);
        screen_options.SetActive(true);
    }

    public void Quit()
    {
        SoundManager.Instance.PlayUserInterface(SoundManager.Instance.button_clip);
        rectTransform_quit.localScale = new Vector3(0.61106f, 0.61106f, 0.61106f);
        Application.Quit();
    }

    public void Return()
    {
        SoundManager.Instance.PlayUserInterface(SoundManager.Instance.button_clip);
        screen_initial.SetActive(true);
        screen_controls.SetActive(false);
        screen_options.SetActive(false);
    }

    public void ReturnGame()
    {
        SoundManager.Instance.PlayUserInterface(SoundManager.Instance.button_clip);
    }

    public void ReturnMenu()
    {
        SceneManager.LoadScene("Menu");
    }
    #region ButtonsText
    //public void GoToGame()
    //{
    //    SceneManager.LoadScene("Game");
    //}
    //public void GoToVictory()
    //{
    //    SceneManager.LoadScene("Victory");
    //}
    //public void GoToGameOver()
    //{
    //    SceneManager.LoadScene("GameOver");
    //}
    #endregion
}
