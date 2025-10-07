using UnityEngine;
using System.Collections;
using TMPro;
using UnityEngine.UI;

public class PlantShooter : MonoBehaviour
{
    [Header("References")]
    public PlantShooterConfig config;

    [Header("UI Elements")]
    public TMP_Text nameText;
    public TMP_Text priceText;
    public TMP_Text damageText;
    public TMP_Text rangeText;
    public Button unlockButton;
    public GameObject lockedOverlay;

    [Header("Combat Settings")]
    public Transform firePoint;
    public GameObject laserPrefab;
    public float checkInterval = 0.2f;
    public float aimConeAngle = 30f;
    public float rotationSpeed = 5f;

    [Header("Behaviour")]
    public bool rotateShoot = true; //  toggle for forward only or rotating shooting

    private float lastCheckTime;
    public Transform currentTarget;
    private float lastFireTime;

    private Vector3 baseForward;

    void Start()
    {
        RefreshUI();
        unlockButton.gameObject.SetActive(false);
        if (unlockButton != null)
            unlockButton.onClick.AddListener(OnUnlockButtonClicked);

        baseForward = transform.forward;
    }

    private bool isShooting = false;

    void Update()
    {
        if (!config || !firePoint) return;
        if (!config.IsUnlocked()) return;

        if (Time.time - lastCheckTime >= checkInterval)
        {
            currentTarget = FindTargetInFront();
            lastCheckTime = Time.time;
        }

        if (currentTarget != null && !isShooting) //  don't rotate while firing
        {
            if (rotateShoot)
            {
                Vector3 direction = (currentTarget.position - transform.position).normalized;
                direction.y = 0;

                if (direction.sqrMagnitude > 0.001f)
                {
                    Quaternion lookRotation = Quaternion.LookRotation(direction);
                    float angle = Vector3.Angle(baseForward, direction);

                    if (angle <= aimConeAngle)
                    {
                        transform.rotation = Quaternion.Slerp(
                            transform.rotation,
                            lookRotation,
                            Time.deltaTime * rotationSpeed
                        );
                    }
                }
            }
        }

        // Fire
        if (currentTarget != null && Time.time - lastFireTime >= 1f / config.fireRate)
        {
            Shoot(currentTarget);
            lastFireTime = Time.time;
        }
    }


    Transform FindTargetInFront()
    {
        Transform nearest = null;
        float nearestDist = Mathf.Infinity;

        foreach (var brainrot in BrainrotManager.instance.brainrots)
        {
            if (!brainrot) continue;

            Vector3 dir = brainrot.position - transform.position;
            float dist = dir.magnitude;

            if (dist > config.range) continue;

            //  If rotateShoot is off, use baseForward for angle check
            Vector3 refForward = rotateShoot ? transform.forward : baseForward;

            if (Vector3.Angle(refForward, dir) > aimConeAngle) continue;

            if (dist < nearestDist)
            {
                nearest = brainrot;
                nearestDist = dist;
            }
        }
        return nearest;
    }

    void Shoot(Transform target)
    {
        if (laserPrefab)
        {
            GameObject laserInstance = Instantiate(
                laserPrefab,
                firePoint.position,
                firePoint.rotation
            );

            StartCoroutine(MoveLaser(laserInstance, target));
        }

        Brainrot brainrot = target.GetComponent<Brainrot>();
        if (brainrot)
            brainrot.TakeDamage(config.damage);
    }


    IEnumerator MoveLaser(GameObject laserInstance, Transform target)
    {
        isShooting = true; // freeze rotation
        LineRenderer lr = laserInstance.GetComponent<LineRenderer>();

        if (lr)
        {
            lr.SetPosition(0, firePoint.position);
            Vector3 endPos = target ? target.position : firePoint.position + firePoint.forward * config.range;
            lr.SetPosition(1, endPos);
        }

        yield return new WaitForSeconds(config.laserDuration);

        Destroy(laserInstance);
        isShooting = false; // allow rotation again
    }

    void OnDrawGizmosSelected()
    {
        if (!config) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, config.range);

        Vector3 forward = (Application.isPlaying ? baseForward : transform.forward);

        Vector3 left = Quaternion.Euler(0, -aimConeAngle, 0) * forward;
        Vector3 right = Quaternion.Euler(0, aimConeAngle, 0) * forward;

        Gizmos.color = Color.yellow;
        Gizmos.DrawRay(transform.position, left * config.range);
        Gizmos.DrawRay(transform.position, right * config.range);
    }

    void RefreshUI()
    {
        if (!config) return;

        nameText.text = config.plantName;
        damageText.text = $"Damage: {config.damage}";
        rangeText.text = $"Range: {config.range}";

        if (config.IsUnlocked())
        {
            if (lockedOverlay) lockedOverlay.SetActive(false);
            if (priceText) priceText.gameObject.SetActive(false);
            if (unlockButton) unlockButton.gameObject.SetActive(false);
        }
        else
        {
            if (lockedOverlay) lockedOverlay.SetActive(true);

            if (priceText)
            {
                switch (config.unlockType)
                {
                    case PlantUnlockType.PurchaseWithCoins:
                        priceText.text = $"{config.price} Coins";
                        break;
                    case PlantUnlockType.RewardedAd:
                        priceText.text = "Watch Ad to Unlock";
                        break;
                    case PlantUnlockType.InAppPurchase:
                        priceText.text = $"Buy: {config.iapProductId}";
                        break;
                }
            }

            if (unlockButton) unlockButton.gameObject.SetActive(true);
        }
    }

    void OnUnlockButtonClicked()
    {
        bool unlocked = config.TryUnlock(RefreshUI);
        if (unlocked)
            RefreshUI();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !config.IsUnlocked())
        {
            if (unlockButton != null)
            {
                unlockButton.gameObject.SetActive(true);
                unlockButton.onClick.RemoveAllListeners();
                unlockButton.onClick.AddListener(OnUnlockButtonClicked);
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (unlockButton != null)
                unlockButton.gameObject.SetActive(false);
        }
    }
}
