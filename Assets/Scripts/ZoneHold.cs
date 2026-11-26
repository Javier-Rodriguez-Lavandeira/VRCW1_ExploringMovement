using UnityEngine;
using UnityEngine.Events;
using static UnityEngine.UIElements.UxmlAttributeDescription;

public class ZoneHold : MonoBehaviour
{
    [Header("Ink")]
    public TexturePainting painter;
    public float inkRestoreAmount = 5000f;

    [Header("Behaviour")]
    public bool singleUse = true;

    [Header("Events")]
    public UnityEvent onRecharge;
    public UnityEvent onFirstTouch;

    private bool triggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (singleUse && triggered)
            return;
        if (painter != null)
        {
            if (!triggered)
                onFirstTouch?.Invoke();

            painter.increaseInk(inkRestoreAmount);

            onRecharge?.Invoke();

        }

        triggered = true;     

    }
}
