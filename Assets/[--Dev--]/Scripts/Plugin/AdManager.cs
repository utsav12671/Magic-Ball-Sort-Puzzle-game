// 09-09-2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using GoogleMobileAds.Api;
using System;

using UnityEngine;

public class AdManager : MonoBehaviour
{
    public static AdManager instance;
    private AppOpenAd appOpenAd;

    //private string ApOpenID = "ca-app-pub-3940256099942544/9257395921";
    string BannerID = "ca-app-pub-3940256099942544/6300978111";
    public BannerView bannerView;

   [SerializeField] bool IsAppOpen;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void Start()
    {
    
        MobileAds.Initialize((InitializationStatus initStatus) =>
        {
            Debug.Log("Admob ===> Init");
            //LoadAppOpenAd();
            BannerLoad();
        });
    }

    //#region AppOpen
    //public void LoadAppOpenAd()
    //{
    //    // Clean up the old ad before loading a new one.
    //    if (appOpenAd != null)
    //    {
    //        appOpenAd.Destroy();
    //        appOpenAd = null;
    //    }

    //    Debug.Log("Loading the app open ad.");

    //    // Create our request used to load the ad.
    //    var adRequest = new AdRequest();

    //    // send the request to load the ad.
    //    AppOpenAd.Load(ApOpenID, adRequest,
    //        (AppOpenAd ad, LoadAdError error) =>
    //        {
    //            // if error is not null, the load request failed.
    //            if (error != null || ad == null)
    //            {
    //                Debug.LogError("app open ad failed to load an ad " +
    //                               "with error : " + error);
    //                Splash.IsLoad = true;
    //                IsAppOpen = false;
    //                return;
    //            }

    //            Debug.Log("App open ad loaded with response : "
    //                      + ad.GetResponseInfo());
    //            Splash.IsLoad = true;
    //            IsAppOpen = true;
    //            appOpenAd = ad;
    //            //appOpenAd.Show();
    //            RegisterEventHandlers(ad);
    //        });
    //}

    //public void ShopAppOpen()
    //{
    //    if (IsAppOpen)
    //    {
    //        Debug.Log("Is App Open available == > ");
    //        appOpenAd.Show();
    //    }
    //    else
    //    {


    //    Debug.Log("Is App Open  Not === available == > ");
    //    }

    //}

    //private void RegisterEventHandlers(AppOpenAd ad)
    //{
    //    // Raised when the ad is estimated to have earned money.
    //    ad.OnAdPaid += (AdValue adValue) =>
    //    {
    //        Debug.Log(String.Format("App open ad paid {0} {1}.",
    //            adValue.Value,
    //            adValue.CurrencyCode));
    //    };
    //    // Raised when an impression is recorded for an ad.
    //    ad.OnAdImpressionRecorded += () =>
    //    {
    //        Debug.Log("App open ad recorded an impression.");
    //    };
    //    // Raised when a click is recorded for an ad.
    //    ad.OnAdClicked += () =>
    //    {
    //        Debug.Log("App open ad was clicked.");
    //    };
    //    // Raised when an ad opened full screen content.
    //    ad.OnAdFullScreenContentOpened += () =>
    //    {
    //        Debug.Log("App open ad full screen content opened.");
    //    };
    //    // Raised when the ad closed full screen content.
    //    ad.OnAdFullScreenContentClosed += () =>
    //    {
    //        Debug.Log("App open ad full screen content closed.");
    //    };
    //    // Raised when the ad failed to open full screen content.
    //    ad.OnAdFullScreenContentFailed += (AdError error) =>
    //    {
    //        Debug.LogError("App open ad failed to open full screen content " +
    //                       "with error : " + error);
    //    };
    //}
    //#endregion

    #region banner

    void BannerLoad()
    {
        // Create a 320x50 banner at top of the screen.
        bannerView = new BannerView(BannerID, AdSize.GetCurrentOrientationAnchoredAdaptiveBannerAdSizeWithWidth(AdSize.FullWidth), AdPosition.Bottom);
        // Send a request to load an ad into the banner view.
        AdRequest request = new AdRequest();
        bannerView.LoadAd(request);
        Banner_RegisterEventHandlers();
    }

    public void ShowBanner()
    {
        if (bannerView != null)
        {
            bannerView.Destroy();
            bannerView = null;
        }
            BannerLoad();
    }

    public void Banner_RegisterEventHandlers()
    {
        Debug.Log("Load register evert == > ");
        bannerView.OnBannerAdLoaded += () =>
        {
            // Raised when an ad is loaded into the banner view.
        };
        bannerView.OnBannerAdLoadFailed += (LoadAdError error) =>
        {
            // Raised when an ad fails to load into the banner view.
        };
        bannerView.OnAdPaid += (AdValue adValue) =>
        {
            // Raised when the ad is estimated to have earned money.
        };
        bannerView.OnAdImpressionRecorded += () =>
        {
            // Raised when an impression is recorded for an ad.
        };
        bannerView.OnAdClicked += () =>
        {
            // Raised when a click is recorded for an ad.
        };
        bannerView.OnAdFullScreenContentOpened += () =>
        {
            // Raised when an ad opened full screen content.
        };
        bannerView.OnAdFullScreenContentClosed += () =>
        {
            ShowBanner();
            // Raised when the ad closed full screen content.
        };
    }
    #endregion
}