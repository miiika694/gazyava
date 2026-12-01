using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class VocalCheck : MonoBehaviour
{
    [Header("Microphone")]
    [Tooltip("Оставьте пустым, чтобы использовать микрофон по умолчанию. Иначе укажите точное имя устройства.")]
    [SerializeField] private string microphoneName;
    [SerializeField, Min(0.1f)] private float recordingLength = 10f;
    [SerializeField, Min(8000)] private int samplingFrequency = 44100;

    [Header("Volume")]
    [Tooltip("Порог громкости в диапазоне от 0 до 1. RMS обычно находится примерно в диапазоне 0-0.5.")]
    [SerializeField, Range(0f, 1f)] private float volumeThreshold = 0.1f;
    [SerializeField, Range(32, 2048)] private int sampleWindow = 256;
    [SerializeField, Min(0f)] private float messageCooldown = 0.25f;
    [SerializeField] private string loudSoundMessage = "Громкий звук с микрофона";
    [SerializeField] private Slider slider;
    private AudioClip microphoneClip;
    private float[] samples;
    private float nextMessageTime;
    private bool microphoneStarted;

    public string[] AvailableMicrophones => Microphone.devices;
    public float CurrentVolume { get; private set; }

    private IEnumerator Start()
    {
        if (!Application.HasUserAuthorization(UserAuthorization.Microphone))
            yield return Application.RequestUserAuthorization(UserAuthorization.Microphone);

        if (!Application.HasUserAuthorization(UserAuthorization.Microphone))
        {
            Debug.LogWarning("VocalCheck: нет разрешения на использование микрофона.", this);
            yield break;
        }

        StartMicrophone();
    }

    private void Update()
    {
        if (!microphoneStarted || microphoneClip == null)
            return;

        int microphonePosition = Microphone.GetPosition(microphoneName);
        if (microphonePosition < 0)
            return;

        int startSample = Mathf.Max(0, microphonePosition - sampleWindow);
        int samplesToRead = Mathf.Min(sampleWindow, microphonePosition - startSample);

        if (samplesToRead <= 0)
            return;

        if (samples == null || samples.Length != samplesToRead * microphoneClip.channels)
            samples = new float[samplesToRead * microphoneClip.channels];

        if (!microphoneClip.GetData(samples, startSample))
            return;

        float sum = 0f;
        for (int i = 0; i < samples.Length; i++)
            sum += samples[i] * samples[i];

        CurrentVolume = Mathf.Sqrt(sum / samples.Length)*1.5f;
        slider.value = CurrentVolume;
        EnemyBehaviour.speedCoef = CurrentVolume * 7f;
        if (CurrentVolume >= volumeThreshold && Time.unscaledTime >= nextMessageTime)
        {

            Debug.Log($"{loudSoundMessage}. Громкость: {CurrentVolume:F3}", this);
            nextMessageTime = Time.unscaledTime + messageCooldown;
        }
    }

    private void StartMicrophone()
    {
        string[] microphones = Microphone.devices;
        if (microphones.Length == 0)
        {
            Debug.LogWarning("VocalCheck: микрофоны не найдены.", this);
            return;
        }

        if (string.IsNullOrWhiteSpace(microphoneName) || !ContainsMicrophone(microphoneName))
        {
            if (!string.IsNullOrWhiteSpace(microphoneName))
                Debug.LogWarning($"VocalCheck: микрофон '{microphoneName}' не найден. Используется '{microphones[0]}'.", this);

            microphoneName = microphones[0];
        }

        microphoneClip = Microphone.Start(microphoneName, true, Mathf.CeilToInt(recordingLength), samplingFrequency);
        if (microphoneClip == null)
        {
            Debug.LogWarning("VocalCheck: не удалось начать запись с микрофона.", this);
            return;
        }

        microphoneStarted = true;
        samples = new float[sampleWindow * microphoneClip.channels];
    }

    private bool ContainsMicrophone(string deviceName)
    {
        foreach (string microphone in Microphone.devices)
        {
            if (microphone == deviceName)
                return true;
        }

        return false;
    }

    private void OnDisable()
    {
        if (microphoneStarted && !string.IsNullOrEmpty(microphoneName))
            Microphone.End(microphoneName);

        microphoneStarted = false;
        microphoneClip = null;
        CurrentVolume = 0f;
    }
}
