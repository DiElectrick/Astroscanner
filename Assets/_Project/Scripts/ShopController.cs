using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopController : MonoBehaviour, IBootstraped
{

    [SerializeField] AudioSource upgSound;
    [SerializeField] List<UpgradersSlot> upgradeSlots;
    

    Main main;

    public void Init()
    {
        main = G.GetRequired<Main>();  

        foreach (var upgradeSlot in upgradeSlots)
        {
            upgradeSlot.upgButton.onClick.RemoveAllListeners();
            upgradeSlot.upgButton.onClick.AddListener(upgradeSlot.Upgrade);
            upgradeSlot.upgButton.onClick.AddListener(UpgradeUI);
            upgradeSlot.OnUpgrade += main.ChangeMoney;
            upgradeSlot.OnUpgrade += PlayUpgradeSFX;
        }

        upgradeSlots[0].OnUpgrade += main.End;

        UpgradeUI();
    }

    public void PlayUpgradeSFX(int add) {
        upgSound.Play();
    }

    public DayConfig GetDayCofig()
    {
        DayConfig day = new();

        var upg = upgradeSlots[1];
        day.scanSpeed = upg.upgrades[upg.level].value;

        upg = upgradeSlots[2];
        day.scanQual = upg.upgrades[upg.level].value;

        upg = upgradeSlots[3];
        day.scanEff = upg.upgrades[upg.level].value;

        upg = upgradeSlots[4];
        day.dayTime = upg.upgrades[upg.level].value;

        return day;
    }

    public void UpgradeUI()
    {
        foreach (var upgradeSlot in upgradeSlots)
        {
            if (upgradeSlot.level >= upgradeSlot.maxLevel)
            {
                upgradeSlot.upgButton.interactable = false;
                upgradeSlot.priceText.text = "";
            }
            else
            {
                upgradeSlot.upgButton.interactable = main.totalMoney >= upgradeSlot.upgrades[upgradeSlot.level+1].price;
                int price = upgradeSlot.upgrades[upgradeSlot.level+1].price;
                if (price < 1000)
                {
                    upgradeSlot.priceText.text = price.ToString();
                }
                else {
                    float th = price / 1000;
                    upgradeSlot.priceText.text = $"{th:F1}k";
                }

            }
        }
    }
}

[Serializable]
public class UpgradersSlot
{
    public TextMeshProUGUI priceText;
    public Button upgButton;
    public List<Upgrade> upgrades;
    public int level;
    public int maxLevel;
    public event Action<int> OnUpgrade;
    public void Upgrade()
    {
        if (level < maxLevel)
        {
            level++;
            OnUpgrade?.Invoke(-upgrades[level].price);
        }

    }
}

[Serializable]
public class Upgrade
{
    public int price;
    public float value;
}

public class DayConfig
{
    public float scanQual;
    public float scanSpeed;
    public float scanEff;
    public float dayTime;
}