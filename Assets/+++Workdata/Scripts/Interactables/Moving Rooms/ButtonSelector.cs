using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class ButtonSelector : MonoBehaviour
{
    private InputSystem_Actions _inputActions;
    
    private InputAction _navigateAction;
    private InputAction _selectAction;
    
    public bool isSelected = false;
    public bool isHovered = false;

    private PushCrate _pushCrate;
    private void Awake()
    {
        _inputActions = new InputSystem_Actions();
        _navigateAction = _inputActions.UI.Navigate;
        _selectAction = _inputActions.UI.Submit;
        
        _pushCrate = GetComponent<PushCrate>();
    }

    private void Update()
    {
        if (EventSystem.current.currentSelectedGameObject == this.gameObject)
        {
            isHovered = true;
        }
        else
        {
            isHovered = false;
        }
    }

    private void OnEnable()
    {
        _inputActions.Enable();
        _selectAction.performed += OnButtonClick;
        _navigateAction.performed += OnArrowKeys;
    }

    private void OnDisable()
    {
        _inputActions.Disable();
        _selectAction.performed += OnButtonClick;
        _navigateAction.performed += OnArrowKeys;
    }
    
    private void OnDestroy()
    {
        _inputActions.Dispose();
    }

    private void OnButtonClick(InputAction.CallbackContext ctx)
    {
        isSelected = true;
    }

    private void OnArrowKeys(InputAction.CallbackContext ctx)
    {
        if (!isSelected) return;
        if (!isHovered) return;
        isSelected = false;
        _pushCrate.Push(ctx.ReadValue<Vector2>());
    }
}
