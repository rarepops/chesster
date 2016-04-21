using UnityEngine;
using System.Collections;

public class SwitchCanvas : MonoBehaviour
{
    public GameObject canvasToDisable;
    public GameObject canvasToEnable;

    public void Execute ()
    {
        canvasToDisable.SetActive(false);
        canvasToEnable.SetActive(true);
    }
}
