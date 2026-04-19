using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Main : MonoBehaviour, IBootstraped
{

    public int totalMoney = 10000;
    [SerializeField] TextMeshProUGUI moneyText;
    [SerializeField] List<Upgrade> scanQuality;
    [SerializeField] List<Upgrade> scanEfficiency;
    [SerializeField] List<Upgrade> scanSpeed;

    [SerializeField] float dayDurationSeconds = 60f;
    [SerializeField] TextMeshProUGUI timerText;
    [SerializeField] GameObject shopPanel;
    [SerializeField] GameObject finishPanel;

    float timer;
    bool isDayActive = false;

    void Update()
    {
        if (!isDayActive) return;

        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            timer = 0;
            EndDay();
        }
        UpdateTimerText();
    }

    public void StartDay()
    {

        //G.GetRequired<ScanController>().ResetScanState();
        DayConfig day = G.GetRequired<ShopController>().GetDayCofig();

        G.GetRequired<ScanController>().scanSpeed = day.scanSpeed;
        G.GetRequired<SignalSpawner>().SpawnScannable(day.scanQual);
        G.GetRequired<ScanController>().eff = day.scanEff;

        timer = day.dayTime;
        isDayActive = true;
        shopPanel.SetActive(false);
        G.GetRequired<CursorMove>().active = true;
        G.GetRequired<Tutorial>().StartTutor();
    }

    void EndDay()
    {
        //if (!isDayActive) return;
        isDayActive = false;
        shopPanel.SetActive(true);
        G.GetRequired<ScanController>().ResetScanState();
        G.GetRequired<CursorMove>().active = false;
        G.GetRequired<ShopController>().UpgradeUI();
    }

    void UpdateTimerText()
    {
        int minutes = Mathf.FloorToInt(timer / 60);
        int seconds = Mathf.FloorToInt(timer % 60);
        timerText.text = $"{minutes:00}:{seconds:00}";
    }

    public void Init()
    {
        UpdateMoneyText();

        G.GetRequired<CursorMove>().active = false;
    }

    public void End(int add)
    {
        //ChangeMoney(add);
        finishPanel.SetActive(true);

        G.GetRequired<Tutorial>().tut1.SetActive(false);
        G.GetRequired<Tutorial>().tut2.SetActive(false);
    }

    Coroutine moneyBlinkCoroutine;
    bool isBlinking = false;

    public void ChangeMoney(int add)
    {
        totalMoney += add;
        UpdateMoneyText();

        if (!isBlinking)
            StartCoroutine(BlinkMoney());
    }

    IEnumerator BlinkMoney()
    {
        isBlinking = true;
        Color originalColor = moneyText.color;
        Color blinkColor = Color.black;

        for (int i = 0; i < 3; i++)
        {
            moneyText.color = blinkColor;
            yield return new WaitForSecondsRealtime(0.1f);
            moneyText.color = originalColor;
            yield return new WaitForSecondsRealtime(0.1f);
        }

        moneyText.color = originalColor;
        isBlinking = false;
    }


    void UpdateMoneyText()
    {
        if (totalMoney < 1000)
        {
            moneyText.text = totalMoney.ToString();
        }
        else
        {
            float thousands = totalMoney / 1000f;
            moneyText.text = $"{thousands:F1}k";
        }
    }

}

