using UnityEngine;

public class IK_Stretch : MonoBehaviour
{
    public Transform shoulder;
    public Transform handTarget;      // VR controller
    public Transform ikTarget;        // IK target

    public float maxReachDistance = 0.6f;
    public float stretchMultiplier = 1f;

    void LateUpdate()
    {
        float distance = Vector3.Distance(shoulder.position, handTarget.position);

        if (distance > maxReachDistance)
        {
            float extra = distance - maxReachDistance;

            Vector3 dir = (handTarget.position - shoulder.position).normalized;

            ikTarget.position = handTarget.position + dir * extra * stretchMultiplier;
        }
        else
        {
            ikTarget.position = handTarget.position;
        }

        ikTarget.rotation = handTarget.rotation;
    }
}
