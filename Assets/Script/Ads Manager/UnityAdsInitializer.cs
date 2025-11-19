using UnityEngine;
using UnityEngine.Advertisements;

public class UnityAdsInitializer : MonoBehaviour, IUnityAdsInitializationListener
{
    [SerializeField] bool testMode = true;

#if UNITY_ANDROID
    string gameId = "5979787";
#elif UNITY_IOS
    string gameId = "5979786";
#endif

    void Start()
    {
        Advertisement.Initialize(gameId, testMode, this);
    }

    public void OnInitializationComplete()
    {
        Debug.Log("Unity Ads Initialized");
    }

    public void OnInitializationFailed(UnityAdsInitializationError error, string message)
    {
        Debug.Log($"Initialization Failed: {error.ToString()} - {message}");
    }
}
