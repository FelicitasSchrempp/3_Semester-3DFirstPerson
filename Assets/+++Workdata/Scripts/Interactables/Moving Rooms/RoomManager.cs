using System;
using System.Collections;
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
    
    public List<Vector3> positions = new List<Vector3>();
    public List<Vector2> gridIndexes = new List<Vector2>();

    public GameObject lightBlueRoom;
    public GameObject yellowRoom;
    public GameObject orangeRoom;
    public GameObject greenRoom;
    public GameObject blackRoom;
    public GameObject violetRoom;
    public GameObject redRoom;
    public GameObject blueRoom;
    public GameObject fakeRoom;

    private Vector3 lightBlue;
    private Vector3 yellow;
    private Vector3 orange;
    private Vector3 green;
    private Vector3 black;
    private Vector3 violet;
    private Vector3 red;
    private Vector3 blue;
    private Vector3 fake;

    private bool _movingRoom = false;
    private float speed  = 3;

    private void Awake()
    {
        lightBlue = lightBlueRoom.transform.position;
        black = blackRoom.transform.position;
        violet = violetRoom.transform.position;
        orange = orangeRoom.transform.position;
        fake = fakeRoom.transform.position;
        yellow = yellowRoom.transform.position;
        green = greenRoom.transform.position;
        red = redRoom.transform.position;
        blue = blueRoom.transform.position;
        
        positions[0] = lightBlue;
        positions[1] = black;
        positions[2] = violet;
        positions[3] = orange;
        positions[4] = fake;
        positions[5] = yellow;
        positions[6] = green;
        positions[7] = red;
        positions[8] = blue;
        
        Destroy(fakeRoom);
    }

    private void Update()
    {
        if (_movingRoom)
        {
            _currentRoom.transform.position = Vector3.MoveTowards(_currentRoom.transform.position, _newPosition, Time.deltaTime * speed);
        }
    }

    public void Move(GameObject button)
    {
        _currentPushCrate = button.GetComponent<PushCrate>();

        _currentRoom = _currentPushCrate.GetRoom();
        _currentXPosition = _currentPushCrate.GetXPosition();
        _currentYPosition = _currentPushCrate.GetYPosition();

        for (int i = 0; i <= gridIndexes.Count - 1; i++)
        {
            _listX = gridIndexes[i].x;
            _listY = gridIndexes[i].y;
            
            if (_listX == _currentXPosition && _listY == _currentYPosition)
            {
                _newPosition = positions[i];

                StartCoroutine(WaitToMove());
                //_currentRoom.transform.position = _newPosition;
                break;
            }
        }
    }

    private IEnumerator WaitToMove()
    {
        PushCrate.OnMove?.Invoke(false);
        yield return new WaitForSeconds(1f);
        _movingRoom = true;
        PushCrate.OnMove?.Invoke(true);
    }
}
