using UnityEngine;
using UnityEngine.UI;

public class VolumeUI : MonoBehaviour
{
    public Slider slider_master;
    public Slider slider_music;
    public Slider slider_sfx;
    public Slider slider_user_interface;

    void Start()
    {
        // Carrega valores salvos (opcional)
        slider_master.value = SoundManager.vol_slider_master;
        slider_music.value = SoundManager.vol_slider_music;
        slider_sfx.value = SoundManager.vol_slider_sfx;
        slider_user_interface.value = SoundManager.vol_slider_user_interface;

        slider_master.onValueChanged.AddListener((v) => {
            SoundManager.Instance.SetMasterVol(v);
            SoundManager.vol_slider_master = v;
        });

        slider_music.onValueChanged.AddListener((v) => {
            SoundManager.Instance.SetMusicVol(v);
            SoundManager.vol_slider_music = v;
        });

        slider_sfx.onValueChanged.AddListener((v) => {
            SoundManager.Instance.SetSoundsEffectsVol(v);
            SoundManager.vol_slider_sfx = v;
        });

        slider_user_interface.onValueChanged.AddListener((v) => {
            SoundManager.Instance.SetUserInterfaceVol(v);
            SoundManager.vol_slider_user_interface = v;
        });
    }
}
