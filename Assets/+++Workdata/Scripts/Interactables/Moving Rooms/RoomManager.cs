using System;
using System.Collections.Generic;
using UnityEngine;

public class RoomManager : MonoBehaviour
{
    private PushCrate _currentPushCrate;
    private GameObject _currentRoom;
    private int _currentXPosition;
    private int _currentYPosition;
    private float _listX;
    private float _listY;
    private Vector3 _newPosition;
    
    public List<Transform> positions = new List<Transform>();
    public List<Vector2> gridIndexes = new List<Vector2>();

    public GameObject lightBlue;
    public GameObject yellow;
    public GameObject orange;
    public GameObject green;
    public GameObject black;
    public GameObject violet;
    public GameObject red;
    public GameObject blue;
    public GameObject fakeRoom;

    private void Awake()
    {
        positions[0] = lightBlue.transform;
        positions[1] = black.transform;
        positions[2] = violet.transform;
        positions[3] = orange.transform;
        positions[4] = fakeRoom.transform;
        positions[5] = yellow.transform;
        positions[6] = green.transform;
        positions[7] = red.transform;
        positions[8] = blue.transform;
        
        fakeRoom.SetActive(false);
    }

    public void Move(GameObject button)
    {
        _currentPushCrate = button.GetComponent<PushCrate>();

        _currentRoom = _currentPushCrate.GetRoom();
        _currentXPosition = _currentPushCrate.GetXPosition();
        _currentYPosition = _currentPushCrate.GetYPosition();

        for (int i = 0; i >= 8; i++)
        {
            _listX = gridIndexes[i].x;
            _listY = gridIndexes[i].y;

            if (_listX == _currentXPosition && _listY == _currentYPosition)
            {
                _newPosition = positions[i].position;
                
                _currentRoom.transform.position = _newPosition;
            }
        }
    }
}
