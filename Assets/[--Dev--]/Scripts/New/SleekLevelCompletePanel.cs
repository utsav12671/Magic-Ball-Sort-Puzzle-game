using System.Collections.Generic;
using Unity.Android.Gradle.Manifest;
using UnityEngine;
using UnityEditor;
namespace Gameplay
{
    public class SleekLevelCompletePanel : MonoBehaviour
    {

        public GameObject Winpartical;
        [SerializeField] private TMPro.TextMeshProUGUI Sleek_toastTxt;
        [SerializeField] private List<string> Sleek_toasts = new List<string>();

        GameObject _Winpartical;
        private Vector3 baseScale;
               public float referenceOrthoSize = 5f; // base orthographic size

        private void OnEnable()
        {
            Sleek_toastTxt.text = Sleek_toasts.Sleek_GetRandom();
            Sleek_toastTxt.gameObject.SetActive(true);
            baseScale = Winpartical.transform.localScale;

          
        
            float ratio = Camera.main.orthographicSize / referenceOrthoSize;
        
            Winpartical.transform.localScale = baseScale * ratio;
            _Winpartical = Instantiate(Winpartical);

Vector3 topRight = Camera.main.ScreenToWorldPoint(new Vector3(UnityEngine.Screen.width, UnityEngine.Screen.height, 0));

            _Winpartical.transform.position = new Vector3(0,topRight.y + 1,0);
        }


        public void SleekOnClickContinue()
        {
            UIManager.Instance.Sleek_Load_NextLevel();
        }

        void OnDisable()
        {
            if (_Winpartical != null)
                Destroy(_Winpartical);
        }
    }
}