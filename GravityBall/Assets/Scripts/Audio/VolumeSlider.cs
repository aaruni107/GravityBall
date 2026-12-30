using UnityEngine;
using UnityEngine.UI;

// Connects a slider in Settings to the music or sound volume
public class VolumeSlider : MonoBehaviour
{
    [SerializeField] private bool m_isMusic;

    private Slider m_slider;

    private void Awake()
    {
        m_slider = GetComponent<Slider>();
        m_slider.onValueChanged.AddListener(SetVolume);
    }

    private void OnEnable()
    {
        SaveData save = SaveSystem.CurrentSave;
        m_slider.SetValueWithoutNotify(m_isMusic ? save.MusicVolume : save.SoundVolume);
    }

    private void SetVolume(float volume)
    {
        if (m_isMusic)
            SaveSystem.CurrentSave.MusicVolume = volume;
        else
            SaveSystem.CurrentSave.SoundVolume = volume;
    }
}
