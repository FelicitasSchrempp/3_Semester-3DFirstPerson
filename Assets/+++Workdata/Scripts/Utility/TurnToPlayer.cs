using System;
using UnityEngine;

public class TurnToPlayer : MonoBehaviour
{
    public GameObject turnThis;
    private GameObject _player;

    private Transform _defaultTransform;

    private void Awake()
    {
        _player =  GameObject.FindGameObjectWithTag("Player");
        _defaultTransform = turnThis.transform;
    }

    public void TurnObject()
    {
        turnThis.transform.LookAt(_player.transform);
    }

    public void TurnBackToDefault()
    {
        turnThis.transform.rotation = _defaultTransform.rotation;
    }
}
