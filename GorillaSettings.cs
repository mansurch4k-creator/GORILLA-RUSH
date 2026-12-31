
using UnityEngine;

public class GorillaSettings : MonoBehaviour
{
    public MobileCamera mobileCamera;
    public AudioListener audioListener;

    private const string SensitivityKey = "GR_SENSITIVITY";
    private const string VolumeKey = "GR_VOLUME";
    private const string QualityKey = "GR_QUALITY";
    private const string VibrationKey = "GR_VIBRATION";

    void Start()
    {
        LoadSettings();
    }

    public void SetSensitivity(float value)
    {
        if (mobileCamera != null)
            mobileCamera.sensitivity = Mathf.Clamp(value, 0.05f, 1f);

        PlayerPrefs.SetFloat(SensitivityKey, value);
        PlayerPrefs.Save();
    }

    public void SetVolume(float value)
    {
        AudioListener.volume = Mathf.Clamp01(value);

        PlayerPrefs.SetFloat(VolumeKey, value);
        PlayerPrefs.Save();
    }

    public void SetQuality(int index)
    {
        QualitySettings.SetQualityLevel(
            Mathf.Clamp(index, 0, QualitySettings.names.Length - 1)
        );

        PlayerPrefs.SetInt(QualityKey, index);
        PlayerPrefs.Save();
    }

    public void SetVibration(bool enabled)
    {
        PlayerPrefs.SetInt(VibrationKey, enabled ? 1 : 0);
        PlayerPrefs.Save();
    }

    void LoadSettings()
    {
        float sensitivity =
            PlayerPrefs.GetFloat(SensitivityKey, 0.15f);

        float volume =
            PlayerPrefs.GetFloat(VolumeKey, 1f);

        int quality =
            PlayerPrefs.GetInt(QualityKey, 2);

        if (mobileCamera != null)
            mobileCamera.sensitivity = sensitivity;

        AudioListener.volume = volume;

        QualitySettings.SetQualityLevel(
            Mathf.Clamp(quality, 0, QualitySettings.names.Length - 1)
        );
    }
}
