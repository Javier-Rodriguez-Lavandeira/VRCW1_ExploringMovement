using UnityEngine;

public class PhysicsHandFollow : MonoBehaviour
{
    public Transform controller;
    private Rigidbody rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        
        rb.linearVelocity = (controller.position - transform.position) / Time.fixedDeltaTime;

        Quaternion rotDelta = controller.rotation * Quaternion.Inverse(transform.rotation);
        rotDelta.ToAngleAxis(out float angle, out Vector3 axis);

        Vector3 rotDeltaDegree = angle * axis;

        rb.angularVelocity = (rotDeltaDegree * Mathf.Deg2Rad) / Time.fixedDeltaTime;
    }
}
