using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class LevelTileUI : MonoBehaviour,IPointerClickHandler
{
    public event Action<LevelTileUI> Clicked; 

    [SerializeField] private TMPro.TextMeshProUGUI _txt;
    [SerializeField] private GameObject _completeMark;
    [SerializeField] private GameObject _lockMark;
    [SerializeField] private Image _fillImg;
    [SerializeField] Sprite _UnlockSprite;
    [SerializeField] Sprite _lockSprite;

    private ViewModel _mViewModel;


    public ViewModel MViewModel
    {
        get => _mViewModel;
        set
        {
            _txt.text = value.Level.Number.ToString();
            _txt.gameObject.SetActive(!value.Locked);
            _fillImg.sprite = value.Locked ? _lockSprite : _UnlockSprite;
            _completeMark.SetActive(value.Completed);
            _lockMark.SetActive(value.Locked);
            _mViewModel = value;
        }
    }



    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log("On Pointer Click == > ");
        Clicked?.Invoke(this);
    }


    public struct ViewModel
    {
        public LevelType Level { get; set; }
        public bool Locked { get; set; }
        public bool Completed { get; set; }
    }
}