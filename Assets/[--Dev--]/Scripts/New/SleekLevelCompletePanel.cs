using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Gameplay
{
    public class SleekLevelCompletePanel : MonoBehaviour
    {
        [SerializeField] private TMPro.TextMeshProUGUI Sleek_toastTxt;
        [SerializeField] private List<string> Sleek_toasts = new List<string>();

        private void OnEnable()
        {
            Sleek_toastTxt.text = Sleek_toasts.Sleek_GetRandom();
            Sleek_toastTxt.gameObject.SetActive(true);
            
        }


        public void SleekOnClickContinue()
        {
            UIManager.Instance.Sleek_Load_NextLevel();
        }
    }
}