using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    public static UIController instance;


    void Awake()
    {
        instance = this; 
    }

    public Slider _healthSlider;

    void Update()
    {
        
    }

    public void UpdateHealth(int CurrentHealth, int MaxHealth)
    {
        _healthSlider.maxValue = MaxHealth; 
        _healthSlider.value = CurrentHealth;
    }
}
