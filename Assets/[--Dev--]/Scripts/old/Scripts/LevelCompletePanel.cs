using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Gameplay
{
    public class LevelCompletePanel : MonoBehaviour
    {
        [SerializeField] private TMPro.TextMeshProUGUI Sleek_toastTxt;
        [SerializeField] private List<string> _toasts = new List<string>();

        private void OnEnable()
        {
            Sleek_toastTxt.text = _toasts.GetRandom();
            Sleek_toastTxt.gameObject.SetActive(true);
            
        }


        public void OnClickContinue()
        {
            UIManager.Instance.Sleek_Load_NextLevel();
        }
    }
}