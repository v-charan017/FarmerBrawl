using UnityEngine;
using UnityEngine.UI;

public class healthbar_script : MonoBehaviour
{

    public Slider slider;
    public void SetMaxHealth(int health)
    {
        slider.maxValue = health;
        slider.value = health;
    }

    public void Sethealth(int health)
    {
        slider.value = health;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
}
