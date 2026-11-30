using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{
    private float minutes;
    public float seconds;

    public TMP_Text mins;
    public TMP_Text secs;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        seconds = seconds + Time.deltaTime;
        secs.text = seconds.ToString("00");

        minutes = Mathf.Floor(seconds / 60);
        mins.text = minutes.ToString("00");
    }
}
