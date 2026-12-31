
using UnityEngine;

public class GorillaSettings : MonoBehaviour
{
    [Header("References")]
    public MobileCamera mobileCamera;

    [Header("Current Settings")]
    [Range(0.05f, 1f)]
    public float sensitivity = 0.15f;

    [Range(0f, 1f)]
    public float volume = 1f;

    public int quality = 2;
    public bool vibrationEnabled = true;

    private const string SensitivityKey = "GR_SENSITIVITY";
    private const string VolumeKey = "GR_VOLUME";
    private const string QualityKey = "GR_QUALITY";
    private const string VibrationKey = "GR_VIBRATION";

    void Start()
    {
        if (mobileCamera == null)
            mobileCamera = FindObjectOfType<MobileCamera>();

        LoadSettings();
    }

    public void SetSensitivity(float value)
    {
        sensitivity = Mathf.Clamp(value, 0.05f, 1f);

        if (mobileCamera != null)
            mobileCamera.sensitivity = sensitivity;

        PlayerPrefs.SetFloat(SensitivityKey, sensitivity);
        PlayerPrefs.Save();
    }

    public void SetVolume(float value)
    {
        volume = Mathf.Clamp01(value);
        AudioListener.volume = volume;

        PlayerPrefs.SetFloat(VolumeKey, volume);
        PlayerPrefs.Save();
    }

    public void SetQuality(int index)
    {
        quality = Mathf.Clamp(
            index, 0, QualitySettings.names.Length - 1
        );

        QualitySettings.SetQualityLevel(quality);

        PlayerPrefs.SetInt(QualityKey, quality);
        PlayerPrefs.Save();
    }

    public void SetVibration(bool enabled)
    {
        vibrationEnabled = enabled;

        PlayerPrefs.SetInt(
            VibrationKey,
            vibrationEnabled ? 1 : 0
        );

        PlayerPrefs.Save();
    }

    public void LoadSettings()
    {
        sensitivity = PlayerPrefs.GetFloat(
            SensitivityKey, 0.15f
        );

        volume = PlayerPrefs.GetFloat(
            VolumeKey, 1f
        );

        quality = PlayerPrefs.GetInt(
            QualityKey, 2
        );

        vibrationEnabled = PlayerPrefs.GetInt(
            VibrationKey, 1
        ) == 1;

        SetSensitivity(sensitivity);
        SetVolume(volume);
        SetQuality(quality);
    }
}
