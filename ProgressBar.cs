using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class ProgressBar : MonoBehaviour


{
    public Slider slider;
    public float decrementAmount = 0.01f ;
    public GameObject canvas;


    private void Start()
    {
        StartCoroutine(UpdateSlider());
    }

    private void Update()
    {
        if(slider != null && slider.value == 0)
        {
            if(canvas != null)
            {
                canvas.SetActive(true);
            }
        }
    }
    

    

    private IEnumerator UpdateSlider()
    {
        while (true)
        {
            yield return new WaitForSeconds(1f);
            slider.value -= decrementAmount;
           
        }
    
    }
    public void IncrementSlider(float incrementValue)

    {
        slider.value += incrementValue;
    }


 

}



