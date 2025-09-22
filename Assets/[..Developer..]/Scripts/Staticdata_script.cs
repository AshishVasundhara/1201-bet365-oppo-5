using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Staticdata_script 
{
    public static string PanelNoforfavourite;

    public static int Isfavourite
    {
        get
        {
            return PlayerPrefs.GetInt(PanelNoforfavourite);
        }
        set
        {
            PlayerPrefs.SetInt(PanelNoforfavourite, value);
        }
    }
}
