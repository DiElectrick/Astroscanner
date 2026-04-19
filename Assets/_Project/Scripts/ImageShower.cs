using UnityEngine;
using UnityEngine.UI;

public class ImageShower : MonoBehaviour, IBootstraped
{
    Image image;
    RectTransform rectTransform;
    Texture2D noiseTexture;

    public void Init()
    {

    }

    private void Awake()
    {
        image = GetComponent<Image>();
        rectTransform = GetComponent<RectTransform>();
    }

    public void ClearImage()
    {
        //image.sprite = null;
        image.fillAmount = 0;
    }

    public void ShowImage(Sprite sprite = null, float fill = 0)
    {
        if (sprite == null)
        {
            if (noiseTexture == null)
                GenerateNoiseTexture();

            image.sprite = Sprite.Create(noiseTexture, new Rect(0, 0, noiseTexture.width, noiseTexture.height), new Vector2(0.5f, 0.5f), 1);
        }
        else
        {
            image.sprite = sprite;
        }

        image.fillAmount = fill;
    }

    void GenerateNoiseTexture()
    {
        int width = Mathf.Max(1, Mathf.RoundToInt(rectTransform.rect.width));
        int height = Mathf.Max(1, Mathf.RoundToInt(rectTransform.rect.height));

        noiseTexture = new Texture2D(width, height);
        noiseTexture.filterMode = FilterMode.Point;

        Color[] pixels = new Color[width * height];
        for (int i = 0; i < pixels.Length; i++)
        {
            byte value = (byte)Random.Range(0, 256);
            pixels[i] = new Color32(value, value, value, 255);
        }

        noiseTexture.SetPixels(pixels);
        noiseTexture.Apply();
    }
}