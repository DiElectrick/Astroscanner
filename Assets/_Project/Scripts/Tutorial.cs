using UnityEngine;

public class Tutorial : MonoBehaviour
{
    public GameObject tut0;
    public GameObject tut1;
    public GameObject tut2;

    public bool firstStep = false;
    public bool secondStep = false;

    private void Start()
    {
        tut0.SetActive(true);
        tut1.SetActive(false);
        tut2.SetActive(false);
    }

    public void StartTutor()
    {
        tut0.SetActive(false);
        if (firstStep) return;

        Scannable[] scannables = FindObjectsByType<Scannable>(FindObjectsSortMode.InstanceID);


        if (scannables.Length > 0)
        {
            tut1.SetActive(true);
            tut2.SetActive(false);

            Scannable nearest = scannables[0];
            float minDistance = Vector3.Distance(transform.position, nearest.transform.position);

            for (int i = 1; i < scannables.Length; i++)
            {
                float distance = Vector3.Distance(transform.position, scannables[i].transform.position);
                if (distance < minDistance)
                {
                    minDistance = distance;
                    nearest = scannables[i];
                }
            }

            transform.position = nearest.transform.position;
        }
        else
        {
            tut1.SetActive(false);
            tut2.SetActive(false);
        }
    }

    public void FirstScan()
    {
        if (!firstStep)
        {
            tut1.SetActive(false);
            tut2.SetActive(true);
            firstStep = true;
        }


    }

    public void OnFirstMove()
    {
        if (!secondStep)
        {
            tut1.SetActive(false);
            tut2.SetActive(false);
            firstStep = true;
            secondStep = true;
        }
    }

}
