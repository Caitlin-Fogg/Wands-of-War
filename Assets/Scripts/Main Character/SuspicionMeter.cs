using UnityEngine;
using UnityEngine.UI;

public class SuspicionMeter : MonoBehaviour
{

    public int MaxSuspicion = 100;
    public int currentSuspicion = 0;
    public Gradient gradient;

    public Slider slider;

    public void setSus(int sus) {
        slider.value = sus;
        currentSuspicion = sus;
    }

    public void setMaxSus(int maxSus)
    {
        slider.maxValue = maxSus;
        slider.value = 0;
        MaxSuspicion = maxSus;
        currentSuspicion = 0;
    }

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        currentSuspicion = 0;
        
    }

    // Update is called once per frame
    void Update()
    {

        slider.value = currentSuspicion;

        if (currentSuspicion >= MaxSuspicion)
        {
            Debug.Log("End game");

        }

       

    }

    public void increaseByOne()
    {
        currentSuspicion = currentSuspicion+10;

    }
    public void increaseByTwo()
    {
        currentSuspicion = currentSuspicion+20;

    }

    public void increaseByThree()
    {
        currentSuspicion = currentSuspicion+30;
    }
}
