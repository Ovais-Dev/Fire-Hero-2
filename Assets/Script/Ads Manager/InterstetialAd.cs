using UnityEngine;
using UnityEngine.Advertisements;

public class InterstetialAd : MonoBehaviour, IUnityAdsLoadListener, IUnityAdsShowListener
{
    string adUnitId = "Interstitial_Android";

    void Start()
    {
        Advertisement.Load(adUnitId, this);
    }

    public void ShowAd()
    {
        Advertisement.Show(adUnitId, this);
    }

    public void OnUnityAdsAdLoaded(string unitId) { }
    public void OnUnityAdsFailedToLoad(string unitId, UnityAdsLoadError error, string message) { }
    public void OnUnityAdsShowFailure(string unitId, UnityAdsShowError error, string message) { }
    public void OnUnityAdsShowStart(string unitId) { }
    public void OnUnityAdsShowClick(string unitId) { }
    public void OnUnityAdsShowComplete(string unitId, UnityAdsShowCompletionState state) { }
}
