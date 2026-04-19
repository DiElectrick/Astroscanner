using UnityEngine;
using UnityEngine.UI;

public class GridCameraMover : MonoBehaviour
{
    [Header("Grid Settings")]
    [SerializeField] Vector2Int gridSize = new Vector2Int(3, 3);
    [SerializeField] Vector2 cellSize = new Vector2(10, 10);
    [SerializeField] Camera targetCamera;

    [Header("UI Buttons")]
    [SerializeField] Button upButton;
    [SerializeField] Button downButton;
    [SerializeField] Button leftButton;
    [SerializeField] Button rightButton;

    Vector2Int currentCell;
    Vector3 startPosition;

    [SerializeField] AudioSource moveSound;
    void Start()
    {
        startPosition = targetCamera.transform.position;
        currentCell = new Vector2Int(0, 0);
        UpdatePosition();
        UpdateButtons();

        if (upButton) upButton.onClick.AddListener(() => Move(Vector2Int.up));
        if (downButton) downButton.onClick.AddListener(() => Move(Vector2Int.down));
        if (leftButton) leftButton.onClick.AddListener(() => Move(Vector2Int.left));
        if (rightButton) rightButton.onClick.AddListener(() => Move(Vector2Int.right));
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.W)) Move(Vector2Int.up);
        if (Input.GetKeyDown(KeyCode.S)) Move(Vector2Int.down);
        if (Input.GetKeyDown(KeyCode.A)) Move(Vector2Int.left);
        if (Input.GetKeyDown(KeyCode.D)) Move(Vector2Int.right);
    }

    void Move(Vector2Int direction)
    {
        Vector2Int newCell = currentCell + direction;

        if (newCell.x < 0 || newCell.x >= gridSize.x) return;
        if (newCell.y < 0 || newCell.y >= gridSize.y) return;


        moveSound.Play();
        currentCell = newCell;
        UpdatePosition();
        UpdateButtons();
        G.GetRequired<Tutorial>().OnFirstMove();
    }

    void UpdatePosition()
    {
        Vector3 offset = new Vector3(currentCell.x * cellSize.x, currentCell.y * cellSize.y, 0);
        targetCamera.transform.position = startPosition + offset;
    }

    void UpdateButtons()
    {
        if (upButton) upButton.interactable = currentCell.y < gridSize.y - 1;
        if (downButton) downButton.interactable = currentCell.y > 0;
        if (leftButton) leftButton.interactable = currentCell.x > 0;
        if (rightButton) rightButton.interactable = currentCell.x < gridSize.x - 1;
    }
}