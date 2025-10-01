using GoogleMobileAds.Api;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpinKnob : MonoBehaviour
{
    public bool checkNow = false;
    public Transform oldPosition, dummyTransform,wheel;

    public Transform selected;
    public Transform spinWheel;
    // Start is called before the first frame update
    private void OnEnable()
    {
        checkNow = false;
        dummyTransform.parent = spinWheel;
    }
    string rewardName;
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (!checkNow)
            return;
        selected = collision.transform;
        oldPosition = selected;
        selected.parent = dummyTransform;
        selected.localEulerAngles = Vector3.zero;
        selected.localPosition = Vector3.zero;
        selected.localScale = Vector3.one;
        rewardName = collision.gameObject.name;
        StartCoroutine(GiveRewardAfterDelay());
    }
    private IEnumerator GiveRewardAfterDelay()
    {
        yield return new WaitForSecondsRealtime(2f);
        GiveReward();
    }
    public void GiveReward()
    {
        switch (rewardName)
        {
            case "Reward_1":
                if (PriceManager.instance)
                    PriceManager.instance.SetCurrency(1000);
                spinWheel.gameObject.SetActive(false);
                if(UIManager.instance)
                {
                    UIManager.instance.coinAttraction.SetActive(false);
                    UIManager.instance.coinAttraction.SetActive(true);
                }
                Time.timeScale = 1;
                break;
            case "Reward_2":
                    FindObjectOfType<PlayerInventory>(true).UnlockItem("Axe");
                    spinWheel.gameObject.SetActive(false);
                Time.timeScale = 1;
                break;
            case "Reward_3":
                PlayerRides rides = PlayerRides.instance;
                if (rides == null)
                    return;
                foreach (var v in rides.rides)
                {
                    v.rideParent.SetActive(false);
                    if (v.rideName == "Dragon_1")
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
                rides.riding = true;
                spinWheel.gameObject.SetActive(false);
                Time.timeScale = 1;
                break;
            case "Reward_4":
                if (GameManager.instance)
                    GameManager.instance.ChangeCostume(1);
                spinWheel.gameObject.SetActive(false);
                Time.timeScale = 1;
                break;
            case "Reward_5":
                FindObjectOfType<PlayerInventory>(true).UnlockItem("Machete");
                spinWheel.gameObject.SetActive(false);
                Time.timeScale = 1;
                break;
            case "Reward_6":
                if (PriceManager.instance)
                    PriceManager.instance.SetCurrency(2000);
                spinWheel.gameObject.SetActive(false);
                if (UIManager.instance)
                {
                    UIManager.instance.coinAttraction.SetActive(false);
                    UIManager.instance.coinAttraction.SetActive(true);
                }

                Time.timeScale = 1;
                break;
            case "Reward_7":
                if (GameManager.instance)
                    GameManager.instance.ChangeCostume(2);
                spinWheel.gameObject.SetActive(false);
                break;
            case "Reward_8":
                PlayerRides rides2 = PlayerRides.instance;
                if (rides2 == null)
                    return;
                foreach (var v in rides2.rides)
                {
                    v.rideParent.SetActive(false);
                    if (v.rideName == "Dragon_2")
                    {
                        v.rideParent.SetActive(true);
                        rides2.boy.parent = v.seat;
                        rides2.boy.localPosition = Vector3.zero;
                        rides2.boy.localEulerAngles = Vector3.zero;
                        rides2.girl.parent = v.seat;
                        rides2.girl.localPosition = Vector3.zero;
                        rides2.girl.localEulerAngles = Vector3.zero;
                    }
                }
                rides2.riding = true;
                spinWheel.gameObject.SetActive(false);
                Time.timeScale = 1;
                break;
        }
    }
    private void OnDisable()
    {
        if (!checkNow)
            return;
        Time.timeScale = 1;
        selected.parent = wheel;
        selected.localScale = Vector3.one;

    }
}
