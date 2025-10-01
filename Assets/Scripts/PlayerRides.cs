using System.Collections.Generic;
using UnityEngine;

public class PlayerRides : MonoBehaviour
{
    public static PlayerRides instance;
    public GameObject unrideBtn;
    [System.Serializable]
    public class RideData
    {
        public GameObject rideParent;
        public string rideName;
        public Transform seat;
    }
    public List<RideData> rides = new List<RideData>();
    public Transform boy, girl;
    public bool riding = false;
    private void Awake()
    {
        if (instance == null)
            instance = this;
    }
    private void Update()
    {
        unrideBtn.SetActive(riding);
    }
    public void CancelRide()
    {
        foreach (var v in rides)
        {
            v.rideParent.SetActive(false);
        }
        riding = false;
        boy.parent = transform;
        boy.transform.localPosition = Vector3.zero;
        boy.transform.localEulerAngles = Vector3.zero;

        girl.parent = transform;
        girl.transform.localPosition = Vector3.zero;
        girl.transform.localEulerAngles = Vector3.zero;
    }
}
