using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class SliderToInputField : MonoBehaviour
{
    public InputField inputField;

    public void UpdateField ()
    {
        inputField.text = GetComponent<Slider>().value.ToString();
    }
}
