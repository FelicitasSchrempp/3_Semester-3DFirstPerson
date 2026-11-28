using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonSelector : MonoBehaviour
{
    public bool isSelected = false;

    private void Update()
    {
        if (EventSystem.current.gameObject == gameObject)
        {
            isSelected = true;
        }
        else
        {
            isSelected = false;
        }
    }
    
    
}
