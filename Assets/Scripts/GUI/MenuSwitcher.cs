using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class MenuSwitcher : MonoBehaviour
{
    public void Switch ()
    {
        SceneManager.LoadScene(0);
    }
}
