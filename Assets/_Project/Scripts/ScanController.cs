using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class ScanController : MonoBehaviour, IBootstraped
{
    Collider2D col;
    Image img;
    [SerializeField] GameObject fillObj;
    [SerializeField] float blinkPer = 1f;
    [SerializeField] public float scanSpeed = 0.1f;
    [SerializeField] int soundNum = 5;

    public bool active = false;

    public float eff;

    DialogWindow dialog;
    ScannedListController scannedListController;
    ImageShower image;

    Coroutine blinkCoroutine;
    ScanAudio scanAudio;
    bool isFilled = false;
    Scannable currentScannable;

    private void Start()
    {
        img = fillObj.GetComponent<Image>();
        col = GetComponent<Collider2D>();
        scanAudio = GetComponent<ScanAudio>();
    }

    public void Init()
    {
        dialog = G.GetRequired<DialogWindow>();
        scannedListController = G.GetRequired<ScannedListController>();
        image = G.GetRequired<ImageShower>();
    }
    private void Update()
    {
        Scannable scannable = FindUnscannedSignal();

        if (scannable != null)
        {
            currentScannable = scannable;
        }
        else if (currentScannable != null && IsCursorOverScannable(currentScannable))
        {
            scannable = currentScannable;
        }
        else
        {
            currentScannable = null;
        }

        if (scannable != null)
        {
            ScannableData data = scannable.signalData;

            if (!data.isScanned)
            {
                scannable.fill += scanSpeed * Time.deltaTime;
                scannable.fill = Mathf.Min(data.maxFill, scannable.fill);

                float fill = scannable.fill / data.maxFill;

                if (fill * soundNum > scannable.soundCounter)
                {
                    scannable.soundCounter++;
                    scanAudio.PlaySoundForFill(fill);
                }
            }

            float currentFill = scannable.fill / data.maxFill;
            SetFill(currentFill);

            if (scannable.fill >= data.maxFill)
            {
                if (!isFilled)
                {
                    isFilled = true;
                    StartBlink();
                }

                if (!data.isScanned)
                {
                    data.isScanned = true;
                    scannedListController.AddItem(scannable);
                    G.GetRequired<Main>().ChangeMoney((int)(scannable.signalData.quality * 20 * eff));
                    G.GetRequired<Tutorial>().FirstScan();
                }
            }
            else
            {
                if (isFilled)
                {
                    isFilled = false;
                    StopBlink();
                }
            }

            ShowText(data.message, data.isScanned? 1f: currentFill);
            image.ShowImage(data.image, data.isScanned ? 1f : currentFill);
        }
        else
        {
            dialog.Clear();
            image.ClearImage();
            SetFill(0);
            isFilled = false;
            StopBlink();
            fillObj.SetActive(true);
        }
    }

    bool IsCursorOverScannable(Scannable target)
    {
        List<Collider2D> result = new();
        Physics2D.OverlapCollider(col, result);

        foreach (Collider2D coll in result)
        {
            Scannable sc = coll.GetComponent<Scannable>();
            if (sc == target)
            {
                return true;
            }
        }
        return false;
    }

    Scannable FindUnscannedSignal()
    {
        List<Collider2D> result = new();
        Physics2D.OverlapCollider(col, result);

        result = result.Where(c => c.GetComponent<Scannable>() != null).ToList(); 

        for (int i = 0; i < result.Count; i++)
        {
            Collider2D coll = result[i];
            Scannable sc = coll.GetComponent<Scannable>();

            if (coll.CompareTag("Scannable") && sc != null && !(result.Count > 1 && sc.signalData.isScanned))
            {
                //Debug.Log(sc);
                return sc;
            }
        }

        return null;
    }

    void StartBlink()
    {
        if (blinkCoroutine != null) StopCoroutine(blinkCoroutine);
        blinkCoroutine = StartCoroutine(BlinkCoroutine());
    }

    void StopBlink()
    {
        if (blinkCoroutine != null)
        {
            StopCoroutine(blinkCoroutine);
            blinkCoroutine = null;
        }
        fillObj.SetActive(true);
    }

    IEnumerator BlinkCoroutine()
    {
        while (true)
        {
            fillObj.SetActive(!fillObj.activeSelf);
            yield return new WaitForSeconds(blinkPer / 2);
        }
    }

    void ShowText(string text, float fill)
    {
        if (text.Length > 0)
        {
            int length = Mathf.Clamp((int)(fill * text.Length), 0, text.Length);
            string output = text.Substring(0, length);
            dialog.ShowInstant(output);
        }
    }

    public void ResetScanState()
    {
        currentScannable = null;
        dialog.Clear();
        image.ClearImage();
        SetFill(0);
        isFilled = false;
        StopBlink();
        fillObj.SetActive(true);
    }

    void SetFill(float fill)
    {
        fill = Mathf.Clamp01(fill);
        img.fillAmount = fill;
    }
}