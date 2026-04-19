//using System;
using System.Collections.Generic;
using UnityEngine;

public class SignalSpawner : MonoBehaviour, IBootstraped
{
    [SerializeField] GameObject signalPfb;

    List<Scannable> activeSignals = new List<Scannable>();

    [SerializeField] List<ScannableData> signals = new();
    [SerializeField] List<GameObject> signalVisuals = new();
    [SerializeField] int randomVisIndex = 1;

    [SerializeField] List<ScannableData> specialSignals = new();
    List<ScannableData> availableSpecialSignals = new();

    List<ScannableData> availableSignals = new();

    public float scannQuality = 1;
    [SerializeField] public float randomed = 0.7f;
    [SerializeField] int baseNum = 10;

    [Header("Spawn Zone")]
    [SerializeField] Vector2 spawnAreaMin;
    [SerializeField] Vector2 spawnAreaMax;

    private void Start()
    {
        availableSignals = new List<ScannableData>(signals);
        availableSpecialSignals = new List<ScannableData>(specialSignals);
    }


    public void SpawnScannable(float detectionPower)
    {
        DeleteScannedSignals();

        scannQuality = detectionPower;
        FilterAvailableSignalsByQuality(detectionPower);
        FilterAvailableSpecialSignalsByQuality(detectionPower);

        List<ScannableData> usedInThisSpawn = new List<ScannableData>();

        int specialCount = Mathf.FloorToInt(detectionPower); // или другая формула
        int n = Mathf.Max(1, (int)(detectionPower * baseNum) + specialCount);

        // Спавн первого особого сигнала в клетке камеры
        if (availableSpecialSignals.Count > 0)
        {
            SpawnSpecialAtCamera();
            specialCount--;
        }
        
        // Спавн остальных особых
        for (int i = 0; i < specialCount && availableSpecialSignals.Count > 0; i++)
        {
            Scannable special = CreateSpecialSignal();
            special.transform.position = GetRandomSpawnPos();
            activeSignals.Add(special);
        }

        // Спавн обычных
        for (int i = 0; i < n - specialCount - (availableSpecialSignals.Count > 0 ? 1 : 0); i++)
        {
            Scannable newScannable;

            if (i > (int)(n * randomed) && availableSignals.Count > 0)
            {
                newScannable = CreateSignal(usedInThisSpawn, detectionPower);
            }
            else
            {
                newScannable = CreateRandomSignal(detectionPower);
            }

            newScannable.transform.position = GetRandomSpawnPos();
            activeSignals.Add(newScannable);
        }
    }

    void FilterAvailableSpecialSignalsByQuality(float detectionPower)
    {
        availableSpecialSignals.Clear();
        foreach (var signal in specialSignals)
        {
            if (signal.quality <= detectionPower && !signal.isScanned)
            {
                availableSpecialSignals.Add(signal);
            }
        }
    }

    void SpawnSpecialAtCamera()
    {
        Scannable special = Instantiate(signalPfb).GetComponent<Scannable>();
        ScannableData data = availableSpecialSignals[Random.Range(0, availableSpecialSignals.Count)];
        availableSpecialSignals.Remove(data);

        if (data.visual == null && signalVisuals.Count > 0)
        {
            data.visual = signalVisuals[Random.Range(0, signalVisuals.Count)];
        }

        special.Init(data);

        Vector3 cameraPos = Camera.main.transform.position;
        float offsetX = Random.Range(-2f, 2f);
        float offsetY = Random.Range(-2f, 2f);
        special.transform.position = new Vector3(cameraPos.x + offsetX, cameraPos.y + offsetY, 0f);

        activeSignals.Add(special);
    }

    Scannable CreateSpecialSignal()
    {
        Scannable special = Instantiate(signalPfb).GetComponent<Scannable>();
        ScannableData data = availableSpecialSignals[Random.Range(0, availableSpecialSignals.Count)];
        availableSpecialSignals.Remove(data);

        if (data.visual == null && signalVisuals.Count > 0)
        {
            data.visual = signalVisuals[Random.Range(0, signalVisuals.Count)];
        }

        special.Init(data);
        return special;
    }

    void DeleteScannedSignals()
    {
        for (int i = activeSignals.Count - 1; i >= 0; i--)
        {
            Scannable scannable = activeSignals[i];

            if (scannable.signalData.isScanned)
            {
                if (availableSignals.Contains(scannable.signalData))
                    availableSignals.Remove(scannable.signalData);
                if (availableSpecialSignals.Contains(scannable.signalData))
                    availableSpecialSignals.Remove(scannable.signalData);
            }

            Destroy(scannable.gameObject);
            //activeSignals.RemoveAt(i);
        }

        activeSignals.Clear();

    }

    void FilterAvailableSignalsByQuality(float detectionPower)
    {
        availableSignals.Clear();
        foreach (var signal in signals)
        {
            if (signal.quality <= detectionPower)
            {
                availableSignals.Add(signal);
            }
        }
    }

    Scannable CreateSignal(List<ScannableData> usedInThisSpawn, float detectionPower)
    {
        List<ScannableData> availableForThisSpawn = availableSignals.FindAll(d => !usedInThisSpawn.Contains(d));

        if (availableForThisSpawn.Count == 0)
        {
            return CreateRandomSignal(detectionPower);
        }

        Scannable newScanable = Instantiate(signalPfb).GetComponent<Scannable>();
        ScannableData data = availableForThisSpawn[Random.Range(0, availableForThisSpawn.Count)];

        usedInThisSpawn.Add(data);

        if (data.visual == null && signalVisuals.Count > 0)
        {
            data.visual = signalVisuals[Random.Range(randomVisIndex, data.quality <= 2? signalVisuals.Count-1: signalVisuals.Count)];
        }


        newScanable.Init(data);
        return newScanable;
    }

    Scannable CreateRandomSignal(float detectionPower)
    {
        Scannable newScanable = Instantiate(signalPfb).GetComponent<Scannable>();

        ScannableData data = new();
        data.maxFill = Random.Range(1f, 1.5f);
        data.message = GenerateRandomString();
        data.objectName = GenerateAstroName();
        data.quality = Random.Range(1, detectionPower);
        data.visual = signalVisuals[Random.Range(0, randomVisIndex)];

        newScanable.Init(data);

        return newScanable;
    }

    string GenerateAstroName()
    {
        char letter = (char)Random.Range('A', 'Z' + 1);
        int number = Random.Range(100, 9999);
        return $"{letter}{letter}-{number}";
    }

    public string GenerateRandomString()
    {
        const string allowedChars = "0123456789!\"#*()-./,";

        int length = Random.Range(5, 15); // Случайная длина от 5 до 14
        char[] result = new char[length];

        for (int i = 0; i < length; i++)
        {
            result[i] = allowedChars[Random.Range(0, allowedChars.Length)];
        }

        return new string(result);
    }


    Vector2 GetRandomSpawnPos()
    {
        return new Vector2(

            Random.Range(spawnAreaMin.x, spawnAreaMax.x),
            Random.Range(spawnAreaMin.y, spawnAreaMax.y)
        );
    }

    public void Init()
    {
        //throw new System.NotImplementedException();
    }
}


[System.Serializable]
public class ScannableData
{
    public float maxFill = 1f;
    public string message;
    public Sprite image;
    public string objectName = "";
    public bool isScanned = false;
    public GameObject visual;
    public float quality;
}