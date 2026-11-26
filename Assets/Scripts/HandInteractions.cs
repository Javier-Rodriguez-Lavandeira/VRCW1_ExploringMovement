using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public class HandInteractions : MonoBehaviour
{
    [Header("Climbing")]
    public bool isGrabbing;
    public bool isTouchingClimbable;
    public float releaseClamp = 2f;

    [Header("Climb Jump")]
    public float jumpStrengthMultiplier = 3f;
    public float maxJumpStrength = 5f;
    public float minPullDistance = 0.10f;

    [Header("Ledge Climb")]
    public float ledgeClimbHeight = 0.25f;
    public float forwardMovement = 0.7f;

    [Header("Stamina")]
    public float maxStamina = 100f;
    public float staminaDrainRate = 10f;
    public float staminaRecoveryRate = 20f;

    [Header("Failure")]
    public float failStartThreshold = 20f;
    public float maxFailProbability = 0.9f;
    public float regrabStaminaThreshold = 30f;


    private bool supportsHaptics;
    private HapticCapabilities hapticCaps;

    private float stamina;
    private bool handLocked;

    [Header("References")]
    public PlayerLocomotionController locomotion;
    public XRNode handNode;
    public XRInputProvider inputProvider;

    private InputDevice handDevice;
    private Vector3 lastHandPosition;
    private Vector3 grabStartPosition;
    private Vector3 handVelocity;

    private bool wasGrabbing;

    private static HandInteractions activeHand;

    void Start()
    {
        TryGetXRDevice();
        lastHandPosition = transform.position;

        stamina = maxStamina;

        if (handDevice.TryGetHapticCapabilities(out hapticCaps))
            supportsHaptics = hapticCaps.supportsImpulse;

    }

    private void Update()
    {
        if (!handDevice.isValid)
            TryGetXRDevice();

        if (locomotion.currentState == PlayerLocomotionController.LocomotionState.LedgeClimbing)
            return;

        RecoverHandIfNeeded();


        UpdateGrip();

        if (isGrabbing && !wasGrabbing)
        {
            activeHand = this;
            grabStartPosition = transform.position;
            locomotion.StartClimbing();
        }

        if (isGrabbing && activeHand == this)
        {
            //Stamina
            stamina -= staminaDrainRate * Time.deltaTime;
            stamina = Mathf.Max(stamina, 0f);

            ApplyHandShake();
            CheckGripFailure();

            grabStartPosition = transform.position;

            Vector3 handDelta = transform.position - lastHandPosition;
            Vector3 move = -handDelta;

            locomotion.ApplyClimbingMovement(move);

            TryLedgeClimb();

        }
        else
        {
            stamina += staminaRecoveryRate * Time.deltaTime;
            stamina = Mathf.Min(stamina, maxStamina);
        }

        if (!isGrabbing && wasGrabbing && activeHand == this)
        {
            ReleaseHand();

            locomotion.StopClimbing(Vector3.zero);
            activeHand = null;
            //locomotion.StopClimbing(Vector3.zero);
        }

        wasGrabbing = isGrabbing;
        //handVelocity = (transform.position - lastHandPosition) / Time.deltaTime;
        lastHandPosition = transform.position;

        

    }

    void UpdateGrip()
    {
        if (handLocked)
            return;
        if (handDevice.TryGetFeatureValue(CommonUsages.gripButton, out bool gripPressed))
        {
            isGrabbing = gripPressed && isTouchingClimbable;
            
        }
    }

    private void CheckGripFailure()
    {
        if (stamina > failStartThreshold)
            return;

        float normalizedFatigue = 1f - (stamina / failStartThreshold);

        float failChance = normalizedFatigue * maxFailProbability;

        if (Random.value < failChance * Time.deltaTime)
        {
            ForceRelease();
        }
    }

    void ForceRelease()
    {
        isGrabbing = false;
        handLocked = true;

        if (supportsHaptics)
            handDevice.SendHapticImpulse(0, 0.9f, 0.15f);

        if (activeHand == this)
        {
            locomotion.StopClimbing(Vector3.zero);
            activeHand = null;
        }
    }

    void RecoverHandIfNeeded()
    {
        if (!handLocked)
            return;

        if (stamina >= regrabStaminaThreshold)
        {
            handLocked = false;
        }
    }

    void ApplyHandShake()
    {
        if(stamina <= 70)
        {
            float staminaFactor = 1f - (stamina / maxStamina); // 0 = full stamina, 1 = empty
            //Vector3 randomOffset = Random.insideUnitSphere * shakeIntensity * staminaFactor;

            //transform.localPosition += randomOffset;

            ApplyHaptics(staminaFactor);
        }
        
    }

    void ApplyHaptics(float fatigue)
    {
        if (!supportsHaptics)
            return;

        float amplitude = Mathf.Lerp(0.05f, 0.3f, fatigue);

        handDevice.SendHapticImpulse(0, amplitude, 0.05f);
    }

    private void ReleaseHand()
    {
        Vector3 pullVector = transform.position - grabStartPosition;

        if (pullVector.magnitude > minPullDistance)
        {
            Vector3 jumpDir = -pullVector.normalized;

            float strength = pullVector.magnitude * jumpStrengthMultiplier;
            strength = Mathf.Min(strength, maxJumpStrength);

            Vector3 impulse = jumpDir * strength;

            //locomotion.StopClimbing(impulse);
            locomotion.ClimbJump(impulse);
        }
    }

    void TryLedgeClimb()
    {
        float heightDelta = locomotion.headTransform.position.y - transform.position.y;

        if (heightDelta < ledgeClimbHeight)
            return;

        // Check free space above head
        if (Physics.Raycast(locomotion.headTransform.position, Vector3.up, 0.2f))
            return;

        // Check ground forward from head
        Vector3 forward = locomotion.headTransform.forward;
        forward.y = 0f;

        if (Physics.Raycast(locomotion.headTransform.position, forward, 1.0f))
        {
            return;
        }

        // Check ground slightly downwards ahead
        Vector3 checkPos = locomotion.headTransform.position + forward * forwardMovement;

        if (Physics.Raycast(checkPos, Vector3.down, out RaycastHit groundHit, 1f))
        {
            PerformLedgeClimb(groundHit.point);
        }
    }

    void PerformLedgeClimb(Vector3 groundPoint)
    {
        activeHand = null;
        isGrabbing = false;

        Vector3 target = groundPoint + locomotion.headTransform.forward * 0.4f;

        // Offset so player stands nicely on ledge
        target.y += locomotion.characterController.height / 2f;

        locomotion.LedgeClimbTo(target);
    }


    private void TryGetXRDevice()
    {

        if(handNode == XRNode.LeftHand)
            handDevice = inputProvider.LeftHand;
        else if(handNode == XRNode.RightHand)
            handDevice = inputProvider.RightHand;

        if (handDevice.isValid &&
        handDevice.TryGetHapticCapabilities(out hapticCaps))
        {
            supportsHaptics = hapticCaps.supportsImpulse;
        }

    }

    public void OnHandTriggerEnter(Collider other)
    {
        if (other.CompareTag("ClimbHold"))
        {
            isTouchingClimbable = true;
        }
    }

    public void OnHandTriggerExit(Collider other)
    {
        if (other.CompareTag("ClimbHold"))
        {
            isTouchingClimbable = false;
            isGrabbing = false;
        }
    }
    /*private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("ClimbHold"))
        {
            isTouchingClimbable = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("ClimbHold"))
        {
            isTouchingClimbable = false;
            isGrabbing = false;
        }
    }*/

}
