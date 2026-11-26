using UnityEngine;
using UnityEngine.XR;
using System.Collections.Generic;

public class JumpGestureDetector : MonoBehaviour
{
    [Header("Tuning")]
    public float dampingFactor = 0.9f;
    public float jumpThreshold = 0.8f;

    [Header("Directional Jump")]
    public float forwardJumpThreshold = 0.8f;
    public float forwardJumpMultiplier = 2f;
    public float velocitySmoothing = 20f;

    [Header("References")]
    public Transform leftController;
    public Transform rightController;
    public PlayerLocomotionController locomotion;

    private InputDevice leftHand;
    private InputDevice rightHand;

    private Vector3 smoothLeftV;
    private Vector3 smoothRightV;

    //private float lastJumpTime;
    private bool wasJumping;

    void Start()
    {
        TryGetDevices();
    }

    void Update()
    {
        if (!leftHand.isValid || !rightHand.isValid)
            TryGetDevices();

        Vector3 leftV = GetVelocity(leftHand);
        Vector3 rightV = GetVelocity(rightHand);

        float leftUp = Vector3.Dot(leftV, leftController.transform.up); // GetDeviceRotation(leftHand) * Vector3.up
        float rightUp = Vector3.Dot(rightV, rightController.transform.up);

        bool jumpGesture = leftUp > jumpThreshold && rightUp > jumpThreshold;

        float leftForward = Vector3.Dot(leftV, leftController.transform.forward);
        float rightForward = Vector3.Dot(rightV, rightController.transform.forward);

        bool jumpGestureForward = leftForward > forwardJumpThreshold && rightForward > forwardJumpThreshold;

        float forwardActivity = (Mathf.Abs(leftForward) + Mathf.Abs(rightForward)) * 0.5f;

        float activity = (Mathf.Abs(leftUp) + Mathf.Abs(rightUp)) / 2;

        if (jumpGesture && !wasJumping)
        {
            

            if (jumpGestureForward)
            {
                float boost = forwardActivity * forwardJumpMultiplier;

                locomotion.Jump(activity, boost);
            }
            else
            {
                locomotion.Jump(activity);
            }
        }

        wasJumping = jumpGesture;
    }

    void TryGetDevices()
    {
        leftHand = GetDevice(XRNode.LeftHand);
        rightHand = GetDevice(XRNode.RightHand);
    }

    InputDevice GetDevice(XRNode node)
    {
        var devices = new List<InputDevice>();
        InputDevices.GetDevicesAtXRNode(node, devices);
        return devices.Count > 0 ? devices[0] : default;
    }

    Quaternion GetDeviceRotation(InputDevice device)
    {
        if (device.isValid &&
            device.TryGetFeatureValue(CommonUsages.deviceRotation, out Quaternion rot))
            return rot;

        return Quaternion.identity;
    }

    Vector3 GetVelocity(InputDevice device)
    {
        if (device.isValid &&
            device.TryGetFeatureValue(CommonUsages.deviceVelocity, out Vector3 v))
            return v * dampingFactor;
        
        return Vector3.zero;
    }
}


