using UnityEngine;

public class CursorMove : MonoBehaviour, IBootstraped
{
    [SerializeField] private GameObject cursor;
    public bool active = false;
    private void Update()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        if (IsPointerOnDisplay(mousePos) && active)
        {
            cursor.SetActive(true);
            cursor.transform.position = mousePos;
        }
        else
        {
            cursor.SetActive(false);
        }
    }

    private bool IsPointerOnDisplay(Vector2 pos)
    {
        int layerMask = 1 << LayerMask.NameToLayer("Field");
        Collider2D hit = Physics2D.OverlapPoint(pos, layerMask);
        return hit != null;
    }

    public void Init()
    {
        //throw new System.NotImplementedException();
    }
}