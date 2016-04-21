using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class DraughtsSwitcher : MonoBehaviour
{
    public Slider boardSquares;
    public Slider draughtRows;

    public int boardSquareNumber;
    public int draughtRowNumber;

    void Awake ()
    {
        DontDestroyOnLoad(this);
    }

    public void SwitchToDraughts ()
    {
        boardSquareNumber = (int) boardSquares.value;
        draughtRowNumber = (int) draughtRows.value;
        SceneManager.LoadScene(1);
    }
}
