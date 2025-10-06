using System.Collections;
using TMPro;
using UnityEngine;

public class RidingAsset : MonoBehaviour
{
    [Header("Riding Asset Settings")]
    public string assetName = "broom";  // name of this asset
    public int videosRequired = 5;      // how many videos required to unlock
    public float timer;
    public int videosWatched;

    public TextMeshPro videoCountText;
    public SpriteRenderer spriteRenderer;
    public GameObject info;

    private int frameCounter = 0;

    void Start()
    {
        if(Ads_Manager.instance)
        {
            timer = Ads_Manager.instance.drainrot_video_loading_time;
        }    
        videosWatched = PlayerPrefs.GetInt(GetKey(), 0);

        if (IsUnlocked())
            Debug.Log(assetName + " is already unlocked!");
        else
            Debug.Log(assetName + " progress: " + videosWatched + "/" + videosRequired);

        SetVideoCount();
    }
    private void Update()
    {
        if (frameCounter % 3 == 0)
        {
            SetVideoCount();
        }
        frameCounter++;
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player entered trigger for: " + assetName);
            Invoke(nameof(WatchVideo), timer); // wait 2 seconds
            StartCoroutine(FillOverTime(timer));
            spriteRenderer.gameObject.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player left trigger before unlock: " + assetName);
            CancelInvoke(nameof(WatchVideo)); // cancel if player leaves early
            StopCoroutine("FillOverTime");
            spriteRenderer.gameObject.SetActive(false);
        }
    }

    public void WatchVideo()
    {
        if (IsUnlocked())
        {
            RideIt(assetName);
            return;
        }
        if (Ads_Manager.instance)
        {
            Ads_Manager.instance.ShowRewardedVideo(GiveReward);
        }
    }

    void GiveReward()
    {
        videosWatched++;
        SetVideoCount();
        PlayerPrefs.SetInt(GetKey(), videosWatched);

        if (IsUnlocked())
        {
            RideIt(assetName);
        }
    }

    public bool IsUnlocked()
    {
        info.SetActive(!(videosWatched >= videosRequired));
        return videosWatched >= videosRequired;
    }
    void RideIt(string rideName)
    {
        PlayerRides rides = PlayerRides.instance;
        if (rides == null)
            return;
        foreach (var v in rides.rides)
        {
            v.rideParent.SetActive(false);
            if (v.rideName == rideName)
            {
                v.rideParent.SetActive(true);
                rides.boy.parent = v.seat;
                rides.boy.localPosition = Vector3.zero;
                rides.boy.localEulerAngles = Vector3.zero;
                rides.girl.parent = v.seat;
                rides.girl.localPosition = Vector3.zero;
                rides.girl.localEulerAngles = Vector3.zero;
            }
        }
        gameObject.SetActive(false);
        rides.riding = true;
    }
    private string GetKey()
    {
        return "RidingAsset_" + assetName;
    }

    void SetVideoCount()
    {
        videoCountText.text = PlayerPrefs.GetInt(GetKey(), videosWatched).ToString() + "/" + videosRequired;
    }

    IEnumerator FillOverTime(float duration)
    {
        spriteRenderer.gameObject.SetActive(true);
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float fill = Mathf.Clamp01(elapsed / duration);
            spriteRenderer.material.SetFloat("_Fill", fill);
            yield return null;
        }
        if (IsUnlocked())
        {
            RideIt(assetName);
        }
        spriteRenderer.gameObject.SetActive(false);
    }
}
