using UnityEngine;

public class ArmStretchController : MonoBehaviour
{
    public Transform shoulder;
    public Transform handTarget;

    public Transform upperArm;
    public Transform forearm;

    public float maxStretch = 1.3f;

    private float upperArmInitialLength;
    private float forearmInitialLength;

    void Start()
    {
        upperArmInitialLength = Vector3.Distance(upperArm.position, forearm.position);
        forearmInitialLength = Vector3.Distance(forearm.position, handTarget.position);
    }

    void LateUpdate()
    {
        float currentDistance = Vector3.Distance(shoulder.position, handTarget.position);
        float totalInitialLength = upperArmInitialLength + forearmInitialLength;

        float stretchRatio = currentDistance / totalInitialLength;

        stretchRatio = Mathf.Clamp(stretchRatio, 1f, maxStretch);

        upperArm.localScale = new Vector3(1f, stretchRatio, 1f);
        forearm.localScale = new Vector3(1f, stretchRatio, 1f);
    }
}
