using UnityEngine;
using UnityEngine.Events;

public class TopHold : MonoBehaviour
{
    
    public UnityEvent onFinishReached;

    private bool triggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (triggered)
            return;


        triggered = true;

        Debug.Log("LEVEL COMPLETE");

        onFinishReached?.Invoke();

    }
}
