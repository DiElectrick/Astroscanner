using UnityEngine;

public class Scannable : MonoBehaviour
{

    public ScannableData signalData;
    public float fill = 0;
    public int soundCounter = 0;
    

    GameObject currentVisual;

    public void Init(ScannableData data)
    {
        signalData = data;
        signalData.isScanned = false;
        SetVisual(data.visual);
    }

    public void SetVisual(GameObject visualPrefab)
    {
        if (currentVisual != null)
            Destroy(currentVisual);

        if (visualPrefab != null)
            currentVisual = Instantiate(visualPrefab, transform);
    }
}
