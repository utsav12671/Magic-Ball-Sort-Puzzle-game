using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class SleekSoundButton:MonoBehaviour,IPointerClickHandler
{
    [SerializeField] private Sprite[] Sleek_Sound_EnableAndDisableSprites;
  [SerializeField]  private Image Sleek_Button;

    private void Awake()
    {
        Sleek_AudioManagerOnSoundStateChanged(SleekAudioManager.IsSleekSoundEnabled);
    }

    private void OnEnable()
    {
        SleekAudioManager.SleekSoundStateChanged += Sleek_AudioManagerOnSoundStateChanged;
    }

    private void OnDisable()
    {
        SleekAudioManager.SleekSoundStateChanged -= Sleek_AudioManagerOnSoundStateChanged;
    }

    private void Sleek_AudioManagerOnSoundStateChanged(bool b)
    {
        Sleek_Button.sprite = Sleek_Sound_EnableAndDisableSprites[b ? 0 : 1];
    }


    public void OnPointerClick(PointerEventData eventData)
    {
        SleekAudioManager.IsSleekSoundEnabled = !SleekAudioManager.IsSleekSoundEnabled;
    }
}