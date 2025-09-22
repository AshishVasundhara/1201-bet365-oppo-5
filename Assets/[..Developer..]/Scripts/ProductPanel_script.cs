using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ProductPanel_script : MonoBehaviour
{
    public Sprite[] Favourite_Sprite;

    public Image Favourite_image;

    void Start()
    {

    }

    public void FavouriteSetforStart()
    {
        Favourite_image.sprite = Favourite_Sprite[1];
    }

    public void Favourite_Click()
    {
        Staticdata_script.PanelNoforfavourite = gameObject.name;

        if (Favourite_image.sprite == Favourite_Sprite[0])
        {
            Favourite_image.sprite = Favourite_Sprite[1];
            Staticdata_script.Isfavourite = 1;
        }
        else
        {
            Favourite_image.sprite = Favourite_Sprite[0];
            Staticdata_script.Isfavourite = 0;
        }
    }

    public void Back_Click()
    {
        UiManager_Script.instance.Switch_panel(0);
        gameObject.SetActive(false);
    }
}
