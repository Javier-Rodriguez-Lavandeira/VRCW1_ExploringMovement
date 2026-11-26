using UnityEngine;

public class PhysicRig : MonoBehaviour
{
    public Transform headTransform;
    public Transform leftController;
    public Transform rightController;

    public ConfigurableJoint headJoint;
    public ConfigurableJoint leftHandJoint;
    public ConfigurableJoint rightHandJoint;

    public CapsuleCollider bodyCollider;

    public float bodyHeightMin = 0.5f;
    public float bodyHeightMax = 2;

    private void FixedUpdate()
    {
        bodyCollider.height = Mathf.Clamp(headTransform.localPosition.y, bodyHeightMin, bodyHeightMax);
        bodyCollider.center = new Vector3(headTransform.localPosition.x, bodyCollider.height / 2, headTransform.localPosition.z);

        leftHandJoint.targetPosition = leftController.localPosition;
        leftHandJoint.targetRotation = leftController.localRotation;

        rightHandJoint.targetPosition = rightController.localPosition;
        rightHandJoint.targetRotation = rightController.localRotation;

        headJoint.targetPosition = headTransform.localPosition;
        
    }

}
