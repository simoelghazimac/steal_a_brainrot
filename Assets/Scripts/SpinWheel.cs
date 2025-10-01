using System.Collections;
using UnityEngine;

public class SpinWheel : MonoBehaviour
{
    [Header("Wheel Settings")]
    public Transform wheel;
    public int segments = 8;
    public float spinSpeed = 500f;
    public float deceleration = 300f;

    [Header("Knob Settings")]
    public Transform knob;
    public float wobbleAngle = 15f;
    public float wobbleSpeed = 10f;

    [Header("Rewards")]
    public string[] rewards;

    private float currentSpeed;
    private bool isSpinning = false;
    private int lastSegment = -1;

    public SpinKnob knobScript;
    public GameObject spinBtn;
    public GameObject spinNowBtn;
    private void OnEnable()
    {
        spinBtn.SetActive(true);
        spinNowBtn.SetActive(false);
    }
    void Update()
    {
        if (isSpinning)
        {
            // Spin using unscaled delta time
            wheel.Rotate(0, 0, -currentSpeed * Time.unscaledDeltaTime);

            // Decelerate
            currentSpeed -= deceleration * Time.unscaledDeltaTime;
            if (currentSpeed <= 0)
            {
                currentSpeed = 0;
                isSpinning = false;

                // ----- FIND REWARD UNDER KNOB -----
                float zRotation = wheel.eulerAngles.z % 360f;
                float segmentSize = 360f / segments;

                // Since knob is at TOP, we shift by half a segment to align
                int landedIndex = Mathf.FloorToInt((zRotation + (segmentSize / 2f)) / segmentSize);
                landedIndex = (segments - landedIndex) % segments; // flip orientation

                if (landedIndex < 0 || landedIndex >= rewards.Length)
                    landedIndex = 0;

                string reward = rewards[landedIndex];
                Debug.Log("🎯 Knob landed on: " + reward);

                GiveReward(reward);
            }
            else
            {
                // Detect segment crossing for knob wobble
                float zRotation = wheel.eulerAngles.z % 360f;
                float segmentSize = 360f / segments;
                int currentSegment = Mathf.FloorToInt(zRotation / segmentSize);

                if (currentSegment != lastSegment)
                {
                    lastSegment = currentSegment;
                    StopCoroutine("KnobWobble");
                    StartCoroutine("KnobWobble");
                }
            }
        }
    }

    public void Spin()
    {
        if (isSpinning) return;
        if (Ads_Manager.instance)
        {
            Ads_Manager.instance.ShowRewardedVideo(TempMethod);
        }
    }
    void TempMethod()
    {
        spinBtn.SetActive(false);
        StartCoroutine(GiveRewardAfterDelay());
    }
    public void SpinNow()
    {
        float randomExtra = Random.Range(500f, 1000f);
        currentSpeed = spinSpeed + randomExtra;
        isSpinning = true;
        lastSegment = -1;
    }

    private void GiveReward(string reward)
    {
        knobScript.checkNow = true;
    //    StartCoroutine(GiveRewardAfterDelay());
    }
    private IEnumerator GiveRewardAfterDelay()
    {
        yield return new WaitForSecondsRealtime(1f);
        spinNowBtn.SetActive(true);
    }
    IEnumerator KnobWobble()
    {
        float t = 0f;
        while (t < 1f)
        {
            t += Time.unscaledDeltaTime * wobbleSpeed;
            float angle = Mathf.Sin(t * Mathf.PI * 2f) * wobbleAngle * (1f - t);
            knob.localRotation = Quaternion.Euler(0, 0, angle);
            yield return null;
        }
        knob.localRotation = Quaternion.identity;
    }
}
