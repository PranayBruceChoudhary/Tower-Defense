using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class TimeUI : MonoBehaviour
{
    public Text timeText;
    // Update is called once per frame
    void Update()
    {
        timeText.text = "Time : " + timeText.text;
    }
}
