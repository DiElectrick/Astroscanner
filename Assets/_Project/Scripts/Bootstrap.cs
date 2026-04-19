using UnityEngine;

[DefaultExecutionOrder(-9999)]
public class Bootstrap : MonoBehaviour
{
    void Awake()
    {
        var inst = FindAnyObjectByType<Main>(FindObjectsInactive.Include);
        if (inst != null)
        {
            G.Register(inst);

        }

        var dialogWindow = FindAnyObjectByType<DialogWindow>(FindObjectsInactive.Include);
        if (dialogWindow != null)
        {
            G.Register(dialogWindow);
            dialogWindow.Init();
        }

        var curs = FindAnyObjectByType<CursorMove>(FindObjectsInactive.Include);
        if (curs != null)
        {
            G.Register(curs);
            //curs.Init();
        }

        var shop = FindAnyObjectByType<ShopController>(FindObjectsInactive.Include);
        if (shop != null)
        {
            G.Register(shop);
            shop.Init();
        }


        var list = FindAnyObjectByType<ScannedListController>(FindObjectsInactive.Include);
        if (list != null)
        {
            G.Register(list);
            list.Init();
        }


        var imager = FindAnyObjectByType<ImageShower>(FindObjectsInactive.Include);
        if (imager != null)
        {
            G.Register(imager);
            imager.Init();
        }

        var scan = FindAnyObjectByType<ScanController>(FindObjectsInactive.Include);
        if (scan != null)
        {
            G.Register(scan);
            scan.Init();
        }

        var spawner = FindAnyObjectByType<SignalSpawner>(FindObjectsInactive.Include);
        if (spawner != null)
        {
            G.Register(spawner);
            spawner.Init();
        }

        G.Register(FindAnyObjectByType<GridCameraMover>());

        G.Register(FindAnyObjectByType<Tutorial>());

        inst?.Init();

    }

    void TryRegister<T>() where T : Object, IBootstraped
    {
        var inst = FindAnyObjectByType<T>(FindObjectsInactive.Include);
        if (inst != null)
        {
            G.Register(inst);
            inst.Init();
        }
        else
        {
            Debug.LogError($"Object of type {typeof(T)} not found!");
        }

    }

}