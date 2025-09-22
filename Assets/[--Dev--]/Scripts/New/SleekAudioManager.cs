// 22-09-2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using System;
using UnityEngine;

public class SleekAudioManager : MonoBehaviour
{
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
        }
    }
}