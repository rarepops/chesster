using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class WinHandler : MonoBehaviour
{

    public void ToggleWin (int team)
    {
        GameMaster.GM.UI[1].SetActive(false);
        GameMaster.GM.UI[2].SetActive(true);
        GameMaster.GM.UI[2].GetComponent<Text>().text = "TEAM "+team+" VICTORIOUS";
        Camera.main.transform.GetChild(0).gameObject.SetActive(true);
        
    }
}
