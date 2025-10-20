using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class staminaBar : MonoBehaviour
{
    public float maxStam = 100f;
    public float currentStam = 100f;
    public float drainRate = 10f;
    public float recoveryRate = 5f;
    public Slider slider;
    public Gradient gradient;
    public Image fill;
    public CharacterController player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        setMaxStam(maxStam);
        setCurrentStam(currentStam);
    }

    public void setMaxStam(float maxStam)
    {
        this.maxStam = maxStam;
        slider.maxValue = maxStam;
    }

    public void setCurrentStam(float currentStam)
    {
        slider.value = currentStam;
        fill.color = gradient.Evaluate(0f);
    }

    // Update is called once per frame
    void Update()
    {
        if (player.IsPlayerRunning())
        {
            currentStam -= drainRate * Time.deltaTime;
        }
        else
        {
            currentStam += recoveryRate * Time.deltaTime;
        }

        currentStam = Mathf.Clamp(currentStam, 0, maxStam);

        player.canRun = currentStam > 0;

        slider.value = currentStam;
        fill.color = gradient.Evaluate(slider.normalizedValue);
    }
}
