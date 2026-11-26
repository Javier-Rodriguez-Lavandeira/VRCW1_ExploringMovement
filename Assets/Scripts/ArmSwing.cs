using UnityEngine;
using UnityEngine.XR;
using System.Collections.Generic;

public class ArmSwing : MonoBehaviour
{
    [Header("Tunning")]
    public float dampingFactor = 0.9f;
    public float activityThreshold = 0.2f;
    public float groundAcceleration = 8f;
  
    //[Header("XR Input Devices")]
    private InputDevice leftHandDevice;
    private InputDevice rightHandDevice;

    [Header("Controllers")]
    public Transform leftController;
    public Transform rightController;


    [Header("References")]
    public XRInputProvider inputProvider;
    public PlayerLocomotionController locomotion;

    private float currentIntensity;

    private void Start()
    {
        
        TryGetXRDevice();
    }

    private void Update()
    {
        if (!leftHandDevice.isValid || !rightHandDevice.isValid)
        {
            TryGetXRDevice();
        }

        
        //MOVEMENT
        //Check initial velocity of controller -- up vector
        Vector3 leftV = GetControllerVelocity(leftHandDevice);
        float leftSwing =  Vector3.Dot(leftV, leftController.up); //Vector3.Dot(leftV, leftController.forward) +

        Vector3 rightV = GetControllerVelocity(rightHandDevice);
        float rightSwing =  Vector3.Dot(rightV, rightController.up); //Vector3.Dot(rightV, rightController.forward) +

        bool armsOpposite = (leftSwing > 0f && rightSwing < 0f) || (leftSwing < 0f && rightSwing > 0f); //check if move swing
        

        float activity = Mathf.Abs(leftSwing) + Mathf.Abs(rightSwing); // combine velocity

        
        float targetIntensity = 0f;

        if (armsOpposite && activity > activityThreshold)
            targetIntensity = activity;

        currentIntensity = Mathf.MoveTowards(
            currentIntensity,
            targetIntensity,
            groundAcceleration * Time.deltaTime
        );

        locomotion.SetHorizontalMovement(currentIntensity);

        //if (jumpGesture && !wasJumpingGesture && isGrounded)
        //{
        //    verticalVelocity = jumpForce;
        //}

        //if (armsOpposite && activity > activityThreshold)
        //{
        //    targetMove = activity;
        //}

        //currentMoveAmount = Mathf.Lerp(currentMoveAmount, targetMove, Time.deltaTime * 5f );
        //float acceleration = isGrounded ? groundAcceleration : airAcceleration;

        //horizontalVelocity = Mathf.MoveTowards( horizontalVelocity, targetMove * movementSpeed, acceleration * Time.deltaTime); //start slow and increases speed gradually -- Momentum

        ////Head velocity
        //Vector3 headForward = cameraTransform.forward;
        //headForward.y = 0f;
        //headForward.Normalize();

        //Vector3 move = headForward * horizontalVelocity;
        //move.y = verticalVelocity;

        //characterController.Move(move * Time.deltaTime);

        //wasJumpingGesture = jumpGesture;
        //verticalVelocity += gravity * Time.deltaTime;
    }

    private void TryGetXRDevice()
    {
        leftHandDevice = inputProvider.LeftHand;
        rightHandDevice = inputProvider.RightHand;
        
        /*Debug.Log("Trying to get devices");

        //LEFT
        var leftDevices = new List<InputDevice>();

        InputDevices.GetDevicesAtXRNode(XRNode.LeftHand, leftDevices);

        if (leftDevices.Count > 0)
        {
            leftHandDevice = leftDevices[0];

        }
        else
            Debug.Log("No controllers");

        //RIGHT
        var rightDevices = new List<InputDevice>();

        InputDevices.GetDevicesAtXRNode(XRNode.RightHand, rightDevices);

        if (rightDevices.Count > 0)
        {
            rightHandDevice = rightDevices[0];

        }
        else
            Debug.Log("No controllers");

        //HEAD
        var headDevices = new List<InputDevice>();

        InputDevices.GetDevicesAtXRNode(XRNode.Head, headDevices);

        if (headDevices.Count > 0)
        {
            headDevice = headDevices[0];

        }
        else
            Debug.Log("No controllers");*/
    }

    Vector3 GetControllerVelocity(InputDevice device)
    {
        if (device.isValid && device.TryGetFeatureValue(CommonUsages.deviceVelocity, out Vector3 velocity))
            return velocity * dampingFactor;
        return Vector3.zero;
    }
}
