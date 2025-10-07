using UnityEngine;

public enum PlantUnlockType
{
    UnlockedByDefault, // Free, already available
    PurchaseWithCoins, // Unlock by spending in-game currency
    RewardedAd,        // Unlock after watching ad
    InAppPurchase      // Unlock via real money purchase
}

[CreateAssetMenu(fileName = "NewPlantShooterConfig", menuName = "Plants/PlantShooterConfig")]
public class PlantShooterConfig : ScriptableObject
{
    [Header("General Info")]
    public string plantName = "Laser Plant";

    [Header("Unlock Settings")]
    public PlantUnlockType unlockType = PlantUnlockType.UnlockedByDefault;
    public float price;                      // used for PurchaseWithCoins
    public string rewardId;                  // used for RewardedAd
    public string iapProductId;              // used for IAP

    [Header("Attack Settings")]
    public float range = 5f;
    public float fireRate = 1f;      // shots per second
    public float damage = 10f;

    [Header("Visuals")]
    public GameObject laserImpactEffect; // prefab for hit sparks (optional)
    public Color laserColor = Color.red;
    public float laserDuration = 0.05f;  // how long the beam is visible

    /// <summary>
    /// Returns true if this plant is unlocked based on PlayerPrefs (or your save system)
    /// </summary>
    public bool IsUnlocked()
    {
        return PlayerPrefs.GetInt($"PlantUnlocked_{plantName}", unlockType == PlantUnlockType.UnlockedByDefault ? 1 : 0) == 1;
    }

    /// <summary>
    /// Mark this plant as unlocked in persistent storage
    /// </summary>
    public void Unlock()
    {
        PlayerPrefs.SetInt($"PlantUnlocked_{plantName}", 1);
        PlayerPrefs.Save();
    }

    /// <summary>
    /// Attempt to unlock based on its unlock type
    /// </summary>
    public bool TryUnlock(System.Action onUnlocked = null)
    {
        if (IsUnlocked()) return true;

        switch (unlockType)
        {
            case PlantUnlockType.PurchaseWithCoins:
                // Example coin system
                // if (GameCurrencyManager.Instance.Spend(price)) 
                // {
                //     Unlock();
                //     onUnlocked?.Invoke();
                //     return true;
                // }
                break;

            case PlantUnlockType.RewardedAd:
                if (Ads_Manager.instance)
                {
                    Ads_Manager.instance.ShowRewardedVideo(() =>
                    {
                        Unlock();
                        onUnlocked?.Invoke(); //  tell PlantShooter to refresh
                    });
                }
                break;

            case PlantUnlockType.InAppPurchase:
                // Example IAP system
                // IAPManager.Instance.BuyProduct(iapProductId, () => {
                //     Unlock();
                //     onUnlocked?.Invoke();
                // });
                break;
        }

        return false;
    }

}
