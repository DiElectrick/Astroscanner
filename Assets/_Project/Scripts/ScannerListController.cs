using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScannedListController : MonoBehaviour, IBootstraped
{
    [SerializeField] Transform contentParent; // Ссылка на Content
    [SerializeField] GameObject itemPrefab; // Префаб элемента списка

    List<GameObject> items = new List<GameObject>();

    public void AddItem(Scannable scannable)
    {
        GameObject newItem = Instantiate(itemPrefab, contentParent);
        newItem.GetComponentInChildren<TextMeshProUGUI>().text = scannable.signalData.objectName;
        items.Add(newItem);
    }

    public void RemoveItem(string itemName)
    {
        GameObject item = items.Find(x => x.GetComponentInChildren<Text>().text == itemName);
        if (item != null)
        {
            items.Remove(item);
            Destroy(item);
        }
    }

    public void ClearList()
    {
        foreach (var item in items)
            Destroy(item);
        items.Clear();
    }

    public void Init()
    {
        //throw new System.NotImplementedException();
    }
}