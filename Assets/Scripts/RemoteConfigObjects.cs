using System.Collections.Generic;
using UnityEngine;

public class RemoteConfigObjects : MonoBehaviour
{
    public List<GameObject> rides;
    public List<GameObject> spin_wheels;
    public List<GameObject> free_brainrots;
    public List<GameObject> new_ads_btns;
    public List<GameObject> plants_data;


    public bool drainrot_need_rides;
    public bool drainrot_need_spin_wheel;
    public bool drainrot_need_free_brainrots;
    public bool drainrot_need_new_ads_btns;
    public bool drainrot_need_plants_data;

    public void Start()
    {
        if(Ads_Manager.instance)
        {
            drainrot_need_rides = Ads_Manager.instance.drainrot_need_rides;
            drainrot_need_spin_wheel = Ads_Manager.instance.drainrot_need_spin_wheel;
            drainrot_need_free_brainrots = Ads_Manager.instance.drainrot_need_free_brainrots;
            drainrot_need_new_ads_btns = Ads_Manager.instance.drainrot_need_new_ads_btns;
            drainrot_need_plants_data = Ads_Manager.instance.drainrot_need_plants_data;
        }

        foreach (var obj in rides)
        {
            obj.gameObject.SetActive(drainrot_need_rides);
        }
        foreach (var obj in spin_wheels)
        {
            obj.gameObject.SetActive(drainrot_need_spin_wheel);
        }
        foreach (var obj in free_brainrots)
        {
            obj.gameObject.SetActive(drainrot_need_free_brainrots);
        }
        foreach (var obj in new_ads_btns)
        {
            obj.gameObject.SetActive(drainrot_need_new_ads_btns);
        }
        Invoke("StartWithDelay", 0.3f);
        
    }

    void StartWithDelay()
    {
        foreach (var obj in plants_data)
        {
            obj.gameObject.SetActive(drainrot_need_plants_data);
        }
    }
}
