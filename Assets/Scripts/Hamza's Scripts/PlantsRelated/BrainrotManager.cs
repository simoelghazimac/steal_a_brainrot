using UnityEngine;
using System.Collections.Generic;

public class BrainrotManager : MonoBehaviour
{
    public static BrainrotManager instance;
    public List<Transform> brainrots = new List<Transform>();

    private void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    public void RegisterBrainrot(Transform brainrot)
    {
        if (!brainrots.Contains(brainrot))
        {
            brainrots.Add(brainrot);

            // Sort by price descending
            brainrots.Sort((a, b) =>
            {
                Brainrot ba = a.GetComponent<Brainrot>();
                Brainrot bb = b.GetComponent<Brainrot>();
                if (ba == null || bb == null) return 0;
                return bb.priceValue.CompareTo(ba.priceValue); // higher first
            });
        }
    }


    public void UnregisterBrainrot(Transform brainrot)
    {
        if (brainrots.Contains(brainrot)) brainrots.Remove(brainrot);
    }
}
