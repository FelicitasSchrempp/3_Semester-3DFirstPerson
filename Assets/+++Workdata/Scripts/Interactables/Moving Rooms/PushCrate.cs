using System;
using System.Collections;
using UnityEngine;

public class PushCrate : MonoBehaviour
{
   public enum Direction
   {
      Left,
      Right,
      Up,
      Down
   }

   [SerializeField] private Vector2 currentPosition;

   public Direction direction;

   public Vector2 moveDirection;
   
   private bool _canPush = true;

   public float pushLength;

   public CrateGrid _CrateGrid;

   public void Push()
   {
    /*  switch (direction)
      {
         case Direction.Left:
            moveDirection = Vector2.right;
            if (_CrateGrid.GetGrid(_CrateGrid.PosX + 1, _CrateGrid.PosY) == 1)
            {
               StartCoroutine(StopPush());

               _CrateGrid.SetPositionX(_CrateGrid.PosX + 1);

               PlayPush();
            }
            else
            {
               PlayStuck();
            }

            break;

         case Direction.Right:
            moveDirection = Vector2.left;
            if (_CrateGrid.GetGrid(_CrateGrid.PosX - 1, _CrateGrid.PosY) == 1)
            {
               StartCoroutine(StopPush());

               _CrateGrid.SetPositionX(_CrateGrid.PosX - 1);
               
               PlayPush();
            }
            else
            {
               PlayStuck();
            }

            break;

         case Direction.Up:
            moveDirection = Vector2.down;
            if (_CrateGrid.GetGrid(_CrateGrid.PosX, _CrateGrid.PosY + 1) == 1)
            {
               StartCoroutine(StopPush());

               _CrateGrid.SetPositionY(_CrateGrid.PosY + 1);
               
               PlayPush();
            }
            else
            {
               PlayStuck();
            }

            break;

         case Direction.Down:
            moveDirection = Vector2.up;
            if (_CrateGrid.GetGrid(_CrateGrid.PosX, _CrateGrid.PosY - 1) == 1)
            {
               StartCoroutine(StopPush());

               _CrateGrid.SetPositionY(_CrateGrid.PosY - 1);
               
               PlayPush();
            }
            else
            {
               PlayStuck();
            }

            break;
      }
      */
   }
   
   

   private IEnumerator StopPush()
   {
      yield return new WaitForSeconds(pushLength);
      _canPush = true;
   }

   private void PlayPush()
   {
     // RuntimeManager.PlayOneShot("event:/SFX/CratePush", transform.position);
   }
   
   private void PlayStuck()
   {
      //RuntimeManager.PlayOneShot("event:/SFX/CrateStuck", transform.position);
   }
}
