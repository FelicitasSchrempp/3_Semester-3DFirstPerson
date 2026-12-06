using System;
using UnityEngine;

public class Elevator : MonoBehaviour
{
    private Animator _animator;
    public bool _isUp = false;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    public void CallElevator()
    {
        if (_isUp)
        {
            SetAnimation(20);
        }
        else
        {
            SetAnimation(10);
        }
        
        _isUp = !_isUp;
    }

    private void SetAnimation(int id)
    {
        _animator.SetTrigger("ActionTrigger");
        _animator.SetInteger("ActionID", id);
    }
}
