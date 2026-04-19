using UnityEngine;

public class StarSpawner : MonoBehaviour
{
    [SerializeField] private Vector2 fieldSize = new Vector2(20f, 20f);
    [SerializeField] private GameObject starPrefab1;
    [SerializeField] private GameObject starPrefab2;
    [SerializeField] private float density = 0.3f;
    [SerializeField] private float perlinScale = 5f;
    [SerializeField] private float pixelsPerUnit = 100f;
    [SerializeField] private int seed = 42;

    private void Start()
    {
        SpawnStars();
    }

    private void SpawnStars()
    {
        int widthPixels = Mathf.RoundToInt(fieldSize.x * pixelsPerUnit);
        int heightPixels = Mathf.RoundToInt(fieldSize.y * pixelsPerUnit);
        Vector2 startPos = new Vector2(transform.position.x, transform.position.y);

        for (int x = 0; x < widthPixels; x++)
        {
            for (int y = 0; y < heightPixels; y++)
            {
                float noise = Mathf.PerlinNoise(
                    ((float)x / widthPixels + seed) * perlinScale,
                    ((float)y / heightPixels + seed) * perlinScale
                );

                if (noise > (1f - density))
                {
                    Vector3 worldPos = new Vector3(
                        startPos.x + x / pixelsPerUnit,
                        startPos.y + y / pixelsPerUnit,
                        0f
                    );
                    GameObject prefab = noise > 0.8f ? starPrefab2 : starPrefab1;
                    Instantiate(prefab, worldPos, Quaternion.identity, transform);
                }
            }
        }
    }
}