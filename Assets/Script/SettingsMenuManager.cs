using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;
using TMPro;

public class SettingsMenuManager : MonoBehaviour
{
    [Header("Menus")]
    public GameObject pauseMenu;
    public GameObject settingsMenu;

    [Header("Audio")]
    public Slider musicSlider;
    public Slider ambientSlider;
    public AudioMixer audioMixer;

    [Header("Display")]
    public TMP_Dropdown resolutionDropdown;
    public Toggle fullscreenToggle;

    [Header("Controls")]
    public Slider sensitivitySlider;
    public EchoPlayerController playerController;

    Resolution[] resolutions;

    void Awake()
    {
        if (playerController == null)
            playerController = FindFirstObjectByType<EchoPlayerController>();

        if (sensitivitySlider != null)
        {
            sensitivitySlider.onValueChanged.RemoveListener(OnSensitivityChanged);
            sensitivitySlider.onValueChanged.AddListener(OnSensitivityChanged);
        }
    }

    void Start()
    {
        // --- MUSIC ---
        float musicVol = PlayerPrefs.GetFloat("MusicVolume", 1.0f);
        if (musicSlider) musicSlider.value = musicVol;
        SetMusicVolume(musicVol);

        // --- AMBIENT ---
        float ambientVol = PlayerPrefs.GetFloat("AmbientVolume", 1.0f);
        if (ambientSlider) ambientSlider.value = ambientVol;
        SetAmbientVolume(ambientVol);

        // --- RESOLUTIONS ---
        resolutions = Screen.resolutions;
        if (resolutionDropdown)
        {
            resolutionDropdown.ClearOptions();

            var options = new System.Collections.Generic.List<string>();
            int currentResolutionIndex = 0;
            for (int i = 0; i < resolutions.Length; i++)
            {
                string option = $"{resolutions[i].width} x {resolutions[i].height}";
                options.Add(option);
                if (resolutions[i].width == Screen.currentResolution.width &&
                    resolutions[i].height == Screen.currentResolution.height)
                {
                    currentResolutionIndex = i;
                }
            }
            resolutionDropdown.AddOptions(options);
            resolutionDropdown.value = currentResolutionIndex;
            resolutionDropdown.RefreshShownValue();
        }

        if (fullscreenToggle) fullscreenToggle.isOn = Screen.fullScreen;

        // --- SENSITIVITY ---
        float savedSens = PlayerPrefs.GetFloat("MouseSensitivity", 1.0f);
        if (sensitivitySlider) sensitivitySlider.value = savedSens;
        OnSensitivityChanged(savedSens);
    }

    public void SetMusicVolume(float value)
    {
        value = Mathf.Clamp(value, 0.0001f, 1f);
        PlayerPrefs.SetFloat("MusicVolume", value);
        audioMixer.SetFloat("MusicVolume", Mathf.Log10(value) * 20);
    }

    public void SetAmbientVolume(float value)
    {
        value = Mathf.Clamp(value, 0.0001f, 1f);
        PlayerPrefs.SetFloat("AmbientVolume", value);
        audioMixer.SetFloat("AmbientVolume", Mathf.Log10(value) * 20);
    }

    public void SetResolution(int index)
    {
        if (resolutions == null || resolutions.Length == 0) return;
        Resolution res = resolutions[index];
        Screen.SetResolution(res.width, res.height, Screen.fullScreen);
    }

    public void SetFullscreen(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
    }

    public void BackToPauseMenu()
    {
        settingsMenu.SetActive(false);
        pauseMenu.SetActive(true);
    }

    public void OnSensitivityChanged(float value)
    {
        PlayerPrefs.SetFloat("MouseSensitivity", value);
        if (playerController != null)
            playerController.SetSensitivity(value);
    }
}
