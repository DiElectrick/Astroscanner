using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Tooltip : MonoBehaviour
{
    [SerializeField] GraphicRaycaster raycaster;
    [SerializeField] EventSystem eventSystem;

    bool flag = false;
    DialogWindow window;

    private void Start()
    {
        window = G.GetRequired<DialogWindow>();
        if (raycaster == null)
            raycaster = GetComponent<GraphicRaycaster>();
        if (eventSystem == null)
            eventSystem = EventSystem.current;
    }

    private void Update()
    {
        FindTooltip();
    }

    void FindTooltip()
    {
        PointerEventData pointerData = new PointerEventData(eventSystem);
        pointerData.position = Input.mousePosition;

        List<RaycastResult> results = new List<RaycastResult>();
        raycaster.Raycast(pointerData, results);

        foreach (RaycastResult result in results)
        {
            if (result.gameObject.CompareTag("Tooltip"))
            {
                TooltipHolder tooltip = result.gameObject.GetComponent<TooltipHolder>();
                if (tooltip != null)
                {
                    window.ShowInstant(tooltip.message);
                    flag = true;
                    return;
                }
            }
        }

        if (flag)
        {
            flag = false;
            window.Clear();
        }
    }
}