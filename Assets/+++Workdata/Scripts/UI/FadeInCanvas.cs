using System;
using UnityEngine;

public class FadeInCanvas : MonoBehaviour
{
   private CanvasGroup _canvasGroup;
   private void Awake()
   {
      _canvasGroup = GetComponentInChildren<CanvasGroup>();
   }

   public void FadeCanvas(float target)
   {
      _canvasGroup.alpha = LerpUtils.Lerp(target, _canvasGroup.alpha,Time.deltaTime);
   }
}
