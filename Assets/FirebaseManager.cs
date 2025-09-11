using Firebase;
using Firebase.Analytics;
using Firebase.Crashlytics;
using UnityEngine;
using System.Collections;

public class FirebaseManager : MonoBehaviour
{
    public static FirebaseManager Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(this);
        }
        else
        {
            Destroy(this);
        }
    }

    IEnumerator Start()
    {
        yield return new WaitForEndOfFrame();

        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWith(async task =>
        {
            var dependencyStatus = task.Result;
            if (dependencyStatus == DependencyStatus.Available)
            {
                Debug.Log("Firebase initialized successfully!");

                FirebaseAnalytics.SetAnalyticsCollectionEnabled(true);
                Crashlytics.IsCrashlyticsCollectionEnabled = true;
                Crashlytics.ReportUncaughtExceptionsAsFatal = true;
                Crashlytics.IsCrashlyticsCollectionEnabled = true;
                // Log test event
                FirebaseAnalytics.LogEvent(FirebaseAnalytics.EventAppOpen);

                // Log non-fatal crash for testing
                Crashlytics.Log("App started with Firebase!");

            }
            else
            {
                Debug.LogError($"Could not resolve Firebase dependencies: {dependencyStatus}");
            }
        });
    }
}
