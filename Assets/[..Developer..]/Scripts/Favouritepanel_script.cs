using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Favouritepanel_script : MonoBehaviour
{
    public GameObject[] Productbuttons_prefab;

    public List<GameObject> Prefabclone;

    public Transform content;

    void OnEnable()
    {
        for (int i = 0; i < Productbuttons_prefab.Length; i++)
        {
            Staticdata_script.PanelNoforfavourite = i.ToString();

            if (Staticdata_script.Isfavourite == 1)
            {
                Prefabclone.Add(Instantiate(Productbuttons_prefab[i], content));
            }
        }
    }

    public void Back_Click()
    {
        foreach (var i in Prefabclone)
        {
            Destroy(i);
        }

        UiManager_Script.instance.Switch_panel(0);
    }

    private void OnDisable()
    {
        foreach (var i in Prefabclone)
        {
            Destroy(i);
        }
    }
}
