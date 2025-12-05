using UnityEngine;
using DG.Tweening;

public class UIStartSlideTween : MonoBehaviour
{
    public Vector3 targetPosition;    // Final local position
    public float duration = 1f;
    public float delay = 0f;

    void Start()
    {
        // Start offscreen (for buttons, shifted left by 1000 units)
        // For title, shifted up by 500 units (set manually in Inspector)

        transform.localPosition = targetPosition;  // Ensure target is current pos

        Vector3 startPos;

        // Determine starting position based on tag or name (optional)
        // Or you can set startPos manually in Inspector if you add a field

        // Example: if this is a button, start 1000 units left
        if (gameObject.CompareTag("UIButton"))
        {
            startPos = targetPosition + new Vector3(-1000f, 0, 0);
        }
        else if (gameObject.CompareTag("UITitle"))
        {
            startPos = targetPosition + new Vector3(0, 500f, 0);
        }
        else
        {
            startPos = targetPosition;
        }

        transform.localPosition = startPos;

        // Tween to target position
        transform.DOLocalMove(targetPosition, duration).SetDelay(delay).SetEase(Ease.OutExpo);
    }
}
