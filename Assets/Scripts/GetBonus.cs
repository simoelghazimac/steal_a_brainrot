using UnityEngine;
using UnityEngine.UI;

public class GetBonus : MonoBehaviour
{
    public int[] rewards;
    int index = 0;
    public Image[] images;
    public Image[] images3x;
    public Color claimedColor;
    public Text bonusText;
    private void OnEnable()
    {
        if (bonusText)
        {
            bonusText.text ="+"+ FormatNumber(rewards[index]);
        }
    }
    string FormatNumber(long value)
    {
        if (value >= 1_000) // Thousands
            return (value / 1_000f).ToString("0.0") + "k";
        else
            return value.ToString();
    }
    public void GiveReward()
    {
        if (PriceManager.instance)
        {
            PriceManager.instance.SetCurrency(rewards[index]);
            images[index].color = claimedColor;
            if (images3x[index])
                images3x[index].color = claimedColor;

            if (UIManager.instance)
            {
                UIManager.instance.coinAttraction.SetActive(false);
                UIManager.instance.coinAttraction.SetActive(true);

                UIManager.instance.bonusText.SetActive(false);
                UIManager.instance.bonusText.SetActive(true);

                UIManager.instance.bonusText.GetComponent<Text>().text= "+" + FormatNumber(rewards[index]);
            }
        }
        index++;
    }

    public void GiveReward3X()
    {
        if (PriceManager.instance)
        {
            PriceManager.instance.SetCurrency(rewards[index] * 3);
            images3x[index].color = claimedColor;
            images[index].color = claimedColor;
            if (UIManager.instance)
            {
                UIManager.instance.coinAttraction.SetActive(false);
                UIManager.instance.coinAttraction.SetActive(true);

                UIManager.instance.bonusText.SetActive(false);
                UIManager.instance.bonusText.SetActive(true);

                UIManager.instance.bonusText.GetComponent<Text>().text = "+" + FormatNumber(rewards[index] * 3);
            }
        }
        index++;
    }

    public void ShowInterstitial()
    {
        if (Ads_Manager.instance)
        {
            Ads_Manager.instance.ShowInterstitial();
        }
    }

}
