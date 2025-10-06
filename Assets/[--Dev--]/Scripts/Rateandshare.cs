using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//using UnityEngine.iOS;



public class Rateandshare : MonoBehaviour
{


    public void RateUsCalled()
    {
#if PLATFORM_ANDROID
        Application.OpenURL("https://play.google.com/store/apps/details?id=" + Application.identifier);
#else 
        Device.RequestStoreReview();
#endif
    }


    public void Sharecalled()
    {
        new NativeShare().SetTitle("Magic Ball Sort - Puzzle game");
        new NativeShare().SetSubject("Share It").SetText("Play Magic Ball Sort – The Most Addictive Puzzle Game! ").Share();

    }   
}
