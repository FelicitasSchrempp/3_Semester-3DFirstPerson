using UnityEngine;

public class SetAnimator : MonoBehaviour
{
   public Animator animator;

   public void SetTrigger(string trigger)
   {
      animator.SetTrigger(trigger);
   }

   public void SetInteger(int value)
   {
      animator.SetInteger("ActionID", value);
   }
}
