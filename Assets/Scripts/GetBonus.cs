using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GetBonus : MonoBehaviour
{
    public int[] rewards;
    int index = 0;
    public Image[] images;
    public Image[] images3x;
    public Color claimedColor;
    public void GiveReward()
    {
        if(PriceManager.instance)
        {
            PriceManager.instance.SetCurrency(rewards[index]);
            images[index].color= claimedColor;
            if (images3x[index])
                images3x[index].color = claimedColor;

            if (UIManager.instance)
            {
                UIManager.instance.coinAttraction.SetActive(false);
                UIManager.instance.coinAttraction.SetActive(true);
            }
        }
        index++;
    }

    public void GiveReward3X()
    {
        if (PriceManager.instance)
        {
            PriceManager.instance.SetCurrency(rewards[index]*3);
            images3x[index].color = claimedColor;
            images[index].color = claimedColor;
            if (UIManager.instance)
            {
                UIManager.instance.coinAttraction.SetActive(false);
                UIManager.instance.coinAttraction.SetActive(true);
            }
        }
        index++;
    }

    public void ShowInterstitial()
    {
        if(Ads_Manager.instance)
        {
            Ads_Manager.instance.ShowInterstitial();
        }
    }

}
