using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PushCrate : MonoBehaviour
{
   public static Action<bool> OnMove;
   
   public GameObject room;
   private GameObject _thisButton;
   private Button _thisButtonComponent;
   
   public RoomManager roomManager;
   
   public Vector2 currentPosition;
   private int _xPosition;
   private int _yPosition;

   public Vector3 _UIPosition;
   private float _UIPositionY;
   
   public RectTransform _rectTransform;
   
   public CrateGrid _CrateGrid;
   
   private Animator _animator;

   private void Awake()
   {
      _rectTransform = gameObject.GetComponent<RectTransform>();
      _UIPosition = _rectTransform.anchoredPosition;
      
      _animator = GetComponentInChildren<Animator>();

      _thisButton = this.gameObject;
      _thisButtonComponent = GetComponent<Button>();
   }

   private void OnEnable()
   {
      OnMove += SetInteractable;
   }

   private void OnDisable()
   {
      OnMove -= SetInteractable;
   }

   public void Push(Vector2 direction)
   {
      _xPosition = (int)currentPosition.x;
      _yPosition  = (int)currentPosition.y;

      _UIPosition = _rectTransform.anchoredPosition;

      if (direction == Vector2.up)
      {
         if (_CrateGrid.GetGrid(_xPosition, _yPosition - 1) == 0)
         {
            _UIPosition.y += 110f;
            _rectTransform.anchoredPosition = _UIPosition;
            currentPosition.y -= 1;
            _CrateGrid.ChangeGrid(_xPosition, _yPosition, 0); // now empty field
            _CrateGrid.ChangeGrid(_xPosition, _yPosition - 1, 1); // now occupied field
         }
         else
         {
            SetAnimation(10);
         }
      }
      else if (direction == Vector2.down)
      {
         if (_CrateGrid.GetGrid(_xPosition, _yPosition + 1) == 0)
         {
            _UIPosition.y -= 110f;
            _rectTransform.anchoredPosition = _UIPosition;
            currentPosition.y += 1;
            _CrateGrid.ChangeGrid(_xPosition, _yPosition, 0); // now empty field
            _CrateGrid.ChangeGrid(_xPosition, _yPosition + 1, 1); // now occupied field
         }
         else
         {
            SetAnimation(20);
         }
      }
      else if (direction == Vector2.left)
      {
         if (_CrateGrid.GetGrid(_xPosition - 1, _yPosition) == 0)
         {
            _UIPosition.x -= 130f;
            _rectTransform.anchoredPosition = _UIPosition;
            currentPosition.x -= 1;
            _CrateGrid.ChangeGrid(_xPosition, _yPosition, 0); // now empty field
            _CrateGrid.ChangeGrid(_xPosition - 1, _yPosition, 1); // now occupied field
         }
         else
         {
            SetAnimation(30);
         }
      }
      else if (direction == Vector2.right)
      {
         if (_CrateGrid.GetGrid(_xPosition + 1, _yPosition) == 0)
         {
            _UIPosition.x += 130f;
            _rectTransform.anchoredPosition = _UIPosition;
            currentPosition.x += 1;
            _CrateGrid.ChangeGrid(_xPosition, _yPosition, 0); // now empty field
            _CrateGrid.ChangeGrid(_xPosition + 1, _yPosition, 1); // now occupied field
         }
         else
         {
            SetAnimation(40);
         }
      }

      roomManager.Move(_thisButton);
      StartCoroutine(WaitAFrame());
   }
   
   private IEnumerator WaitAFrame()
   {
      yield return new WaitForEndOfFrame();
      EventSystem.current.SetSelectedGameObject(this.gameObject);
   }

   private void SetAnimation(int id)
   {
      _animator.SetTrigger("ActionTrigger");
      _animator.SetInteger("ActionID", id);
   }

   private void PlayPush()
   {
     // RuntimeManager.PlayOneShot("event:/SFX/CratePush", transform.position);
   }
   
   private void PlayStuck()
   {
      //RuntimeManager.PlayOneShot("event:/SFX/CrateStuck", transform.position);
   }

   public GameObject GetRoom()
   {
      return room;
   }

   public int GetXPosition()
   {
      return (int)currentPosition.x;
   }

   public int GetYPosition()
   {
      return (int)currentPosition.y;
   }

   private void SetInteractable(bool value)
   {
      _thisButtonComponent.interactable = value;
   }
}
