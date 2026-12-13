using System;
using System.Collections;
using UnityEngine;

public static class Animate
{
    /// <summary>Smooth rotation lasting duration seconds at any frame rate.</summary>
    public static IEnumerator RotateLocal(Transform t, Quaternion to, float duration, Action onDone = null)
    {
        Quaternion from = t.localRotation;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            t.localRotation = Quaternion.Slerp(from, to, Mathf.Clamp01(elapsed / duration));
            yield return null;
        }
        t.localRotation = to;
        onDone?.Invoke();
    }
}
