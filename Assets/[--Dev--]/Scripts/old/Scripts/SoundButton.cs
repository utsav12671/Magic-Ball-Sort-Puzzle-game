using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class SoundButton:MonoBehaviour,IPointerClickHandler
{
    [SerializeField] private Sprite[] _soundEnableAndDisableSprites;
  [SerializeField]  private Image _button;

    private void Awake()
    {
        AudioManagerOnSoundStateChanged(SleekAudioManager.IsSleekSoundEnabled);
    }

    private void OnEnable()
    {
        SleekAudioManager.SleekSoundStateChanged += AudioManagerOnSoundStateChanged;
    }

    private void OnDisable()
    {
        SleekAudioManager.SleekSoundStateChanged -= AudioManagerOnSoundStateChanged;
    }

    private void AudioManagerOnSoundStateChanged(bool b)
    {
        _button.sprite = _soundEnableAndDisableSprites[b ? 0 : 1];
    }


    public void OnPointerClick(PointerEventData eventData)
    {
        SleekAudioManager.IsSleekSoundEnabled = !SleekAudioManager.IsSleekSoundEnabled;
    }
}