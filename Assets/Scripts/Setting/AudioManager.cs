using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    public AudioMixer mixer;

    public float masterValue = 1f;
    public float musicValue = 1f;
    public float sfxValue = 1f;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetVolume(string parameter, float value)
    {
        float dB = Mathf.Log10(Mathf.Clamp(value, 0.0001f, 1f)) * 20f;
        mixer.SetFloat(parameter, dB);

        if (parameter == "Âm thanh") masterValue = value;
        if (parameter == "Nhạc") musicValue = value;
        if (parameter == "Hiệu ứng") sfxValue = value;
    }
}
