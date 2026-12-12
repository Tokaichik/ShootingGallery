using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeSettings : MonoBehaviour
{
    private const string MusicVolumeParameter = "MusicVolume";
    private const string EffectsVolumeParameter = "EffectsVolume";
    private const float MuteVolumeDecibels = -80f;
    private const float MinAudibleValue = 0.0001f;

    [SerializeField] private AudioMixer _audioMixer;
    [SerializeField] private Slider _musicSlider;
    [SerializeField] private Slider _effectsSlider;
    [SerializeField] private Toggle _muteToggle;

    private void OnEnable()
    {
        _musicSlider.onValueChanged.AddListener(ApplyMusicVolume);
        _effectsSlider.onValueChanged.AddListener(ApplyEffectsVolume);
        _muteToggle.onValueChanged.AddListener(ToggleMute);

        ApplyMusicVolume(_musicSlider.value);
        ApplyEffectsVolume(_effectsSlider.value);
    }

    private void OnDisable()
    {
        _musicSlider.onValueChanged.RemoveListener(ApplyMusicVolume);
        _effectsSlider.onValueChanged.RemoveListener(ApplyEffectsVolume);
        _muteToggle.onValueChanged.RemoveListener(ToggleMute);
    }

    private void ApplyMusicVolume(float value)
    {
        float decibels = _muteToggle.isOn ? MuteVolumeDecibels : ConvertToDecibels(value);
        _audioMixer.SetFloat(MusicVolumeParameter, decibels);
    }

    private void ApplyEffectsVolume(float value)
    {
        float decibels = _muteToggle.isOn ? MuteVolumeDecibels : ConvertToDecibels(value);
        _audioMixer.SetFloat(EffectsVolumeParameter, decibels);
    }

    private void ToggleMute(bool isMuted)
    {
        ApplyMusicVolume(_musicSlider.value);
        ApplyEffectsVolume(_effectsSlider.value);
    }

    private float ConvertToDecibels(float linearValue)
    {
        if (linearValue <= MinAudibleValue)
        {
            return MuteVolumeDecibels;
        }
        return Mathf.Log10(linearValue) * 20f;
    }
}