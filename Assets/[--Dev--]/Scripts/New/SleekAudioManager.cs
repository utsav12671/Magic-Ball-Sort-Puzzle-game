// This was created with the help of Assistant, a Unity Artificial Intelligence product.
// 22-09-2025 AI-Tag

using System;
using UnityEngine;

public class SleekAudioManager : MonoBehaviour
{
    public static SleekAudioManager instance;

    [SerializeField] private AudioSource musicSourceInstance;
    public static AudioSource MusicSource { get; private set; }

    void Awake()
    {
        MusicSource = musicSourceInstance;
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(this);
        }

        MusicOnOff(IsSleekSoundEnabled);
    }

    public static event Action<bool> SleekSoundStateChanged;


    public static bool IsSleekSoundEnabled
    {
        get { return PlayerPrefs.GetInt(nameof(IsSleekSoundEnabled), 1) == 1; }
        set
        {
            if (value == IsSleekSoundEnabled)
            {
                return;
            }

            PlayerPrefs.SetInt(nameof(IsSleekSoundEnabled), value ? 1 : 0);
            SleekSoundStateChanged?.Invoke(value);
            Debug.Log("static bool End");

            MusicOnOff(value);
        }
    }

    static void MusicOnOff(bool value)
    {
        MusicSource.mute = !value;

        if (value)
        {
            Debug.Log("true Music");

            MusicSource.Play();
        }
        else
        {
            Debug.Log("false Music");

            MusicSource.Pause();
        }

        Debug.Log("Func End");
    }


}