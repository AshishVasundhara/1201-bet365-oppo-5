using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UiManager_Script : MonoBehaviour
{
    public static UiManager_Script instance;

    public GameObject[] Product_Panels;
    public GameObject[] Main_panels;

    public List<TMP_InputField> inputFields;
    public GameObject Warning_text;
    public GameObject warning_panel;

    public int quick_count;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(instance);
        }
        else
        {
            instance = this;
        }
        quick_count = 0;
    }

    void Start()
    {
        Switch_panel(0);

        SetFavouriteOnstart_fun();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            quick_count++;

            if (quick_count == 1)
            {
                StartCoroutine(reset());
            }

            if (quick_count >= 2)
            {
                Application.Quit();
            }
        }
    }

    public IEnumerator reset()
    {
        yield return new WaitForSeconds(0.6f);
        quick_count = 0;
        CloseAllproductpanel();
        Switch_panel(0);
    }


    public void SetFavouriteOnstart_fun()
    {
        for (int i = 0; i < Product_Panels.Length; i++)
        {
            Staticdata_script.PanelNoforfavourite = i.ToString();

            if (Staticdata_script.Isfavourite == 1)
            {
                Product_Panels[i].GetComponent<ProductPanel_script>().FavouriteSetforStart();
            }
        }
    }

    public void product_Click(int No)
    {
        Switch_panel(0);
        Product_Panels[No].SetActive(true);
    }

    public void Submit_click()
    {
        if (inputFields[0].text == "" || inputFields[1].text == "" || inputFields[2].text == "")
        {
            StartCoroutine(WarningShow_Fun());
            return;
        }
        else
        {
            for (int i = 0; i < inputFields.Count; i++)
            {
                inputFields[i].text = "";
            }
            warning_panel.SetActive(true);
        }
    }

    public IEnumerator WarningShow_Fun()
    {
        Warning_text.SetActive(true);

        yield return new WaitForSeconds(0.4f);

        Warning_text.SetActive(false);
    }

    public void CloseAllproductpanel()
    {
        for (int i = 0; i < Product_Panels.Length; i++)
        {
            Product_Panels[i].SetActive(false);
        }
    }

    public void Switch_panel(int Panel_no)
    {
        for (int i = 0; i < 5; i++)
        {
            Main_panels[i].SetActive(false);
        }
        Main_panels[Panel_no].SetActive(true);
    }
}
