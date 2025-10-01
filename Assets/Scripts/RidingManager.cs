using System.Collections.Generic;
using UnityEngine;

public class RidingManager : MonoBehaviour
{
    [System.Serializable]
    public class AssetData
    {
        public string assetName;        // e.g. "broom", "cart", "dragon"
        public int videosRequired = 5;  // how many videos needed to unlock
    }

    public List<AssetData> assets = new List<AssetData>();

    private void Start()
    {
        // Check progress on start
        foreach (var asset in assets)
        {
            int watched = PlayerPrefs.GetInt(GetKey(asset.assetName), 0);
            Debug.Log($"{asset.assetName}: {watched}/{asset.videosRequired} videos watched. " +
                      $"Unlocked: {IsUnlocked(asset.assetName)}");
        }
    }

    /// <summary>
    /// Call this when a rewarded video finishes for a given asset
    /// </summary>
    public void WatchVideo(string assetName)
    {
        var asset = assets.Find(a => a.assetName == assetName);
        if (asset == null)
        {
            Debug.LogWarning("No asset found with name: " + assetName);
            return;
        }

        if (IsUnlocked(assetName))
        {
            Debug.Log(assetName + " is already unlocked!");
            return;
        }

        int watched = PlayerPrefs.GetInt(GetKey(assetName), 0);
        watched++;
        PlayerPrefs.SetInt(GetKey(assetName), watched);

        if (watched >= asset.videosRequired)
        {
            Debug.Log(assetName + " UNLOCKED!");
        }
        else
        {
            Debug.Log(assetName + " progress: " + watched + "/" + asset.videosRequired);
        }
    }

    /// <summary>
    /// Returns true if the asset is unlocked
    /// </summary>
    public bool IsUnlocked(string assetName)
    {
        var asset = assets.Find(a => a.assetName == assetName);
        if (asset == null) return false;

        int watched = PlayerPrefs.GetInt(GetKey(assetName), 0);
        return watched >= asset.videosRequired;
    }

    private string GetKey(string assetName)
    {
        return "RidingAsset_" + assetName;
    }
}
