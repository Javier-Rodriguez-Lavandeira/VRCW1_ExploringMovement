using UnityEngine;


public class HandCollisionDetector : MonoBehaviour
{
    public HandInteractions interaction;

    void OnTriggerEnter(Collider other)
    {
        interaction.OnHandTriggerEnter(other);
    }

    void OnTriggerExit(Collider other)
    {
        interaction.OnHandTriggerExit(other);
    }
}
