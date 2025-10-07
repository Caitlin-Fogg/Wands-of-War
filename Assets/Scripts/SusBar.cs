using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class SusBar : MonoBehaviour
{
    public int maxSus = 10;
    public int currentSus = 0;
    public Slider slider;
    public Gradient gradient;
    public Image fill;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        setMaxSus(maxSus);
        setCurrentSus(currentSus);
    }

    public void setMaxSus(int maxSus)
    {
        this.maxSus = maxSus;
        slider.maxValue = maxSus;
    }

    public void setCurrentSus(int currentSus)
    {
        this.currentSus = 0;
        slider.value = currentSus;
        fill.color = gradient.Evaluate(0f);
    }

    public void plusOne()
    {
        currentSus += 1;
        updateSusBar();
        Debug.Log("plus one");
    }

    public void plusTwo()
    {
        currentSus += 2;
        updateSusBar();
        Debug.Log("plus two");
    }

    public void plusThree()
    {
        currentSus += 3;
        updateSusBar();
        Debug.Log("plus three");
    }

    // Update is called once per frame
    

    void updateSusBar()
    {
        Debug.Log("The method for update ran");
        if (currentSus >= maxSus)
        {
            // NASEEHA HANDLE GAME LOGIC TO END GAME HERE
            Debug.Log("Current sus = "+currentSus+" And the maxSus = "+maxSus);
        }
        else
        {
            slider.value = currentSus;
            fill.color = gradient.Evaluate(slider.normalizedValue);
            Debug.Log("updated sus bar");
        }

    }
}
