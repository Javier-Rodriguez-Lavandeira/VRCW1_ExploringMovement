using System.Collections;
using UnityEngine;

public class PlayerLocomotionController : MonoBehaviour
{
    public enum LocomotionState
    {
        Grounded,
        Airborne,
        Climbing,
        LedgeClimbing
    }

    [Header("References")]
    public CharacterController characterController;
    public Transform headTransform;

    [Header("Movement")]
    public float moveSpeed = 2f;
    public float gravity = -6f;
    public float jumpForce = 3.5f;
    public float smooth = 0.2f;

    [Header("Inertia")]
    public float acceleration = 8f;
    public float deceleration = 10f;
    public float airControl = 2f;

    [Header("Jump")]
    public float maxForwardJump = 3.5f;

    [Header("Debug")]
    public LocomotionState currentState;

    public LayerMask collisionLayers;

    private Vector3 horizontalVelocity;
    private Vector3 targetHorizontalVelocity;
    private float verticalVelocity;
    private Vector3 externalVelocity;

    private Vector3 climbingVelocity;
    private bool isRunning;

    void Update()
    {
        UpdateCharacterController();

        UpdateState();
        HandleHorizontalVelocity();
        ApplyMovement();
    }

    void UpdateState()
    {
        if (currentState == LocomotionState.Climbing)
            return;

        if (characterController.isGrounded)
        {
            if (verticalVelocity < 0f)
                verticalVelocity = -2f;

            currentState = LocomotionState.Grounded;
        }
        else
        {
            currentState = LocomotionState.Airborne;
        }
    }

    void UpdateCharacterController()
    {
        float headHeight = headTransform.localPosition.y;

        headHeight = Mathf.Clamp(headHeight, 0.5f, 2.0f);

        characterController.height = headHeight;

        Vector3 center = Vector3.zero;
        center.y = headHeight / 2f;

        characterController.center = center;

        //characterController.Move(Vector3.zero);
    }

    void ApplyMovement()
    {
        if (currentState == LocomotionState.LedgeClimbing || !characterController.enabled)
            return;

        Vector3 move = Vector3.zero;

        switch (currentState)
        {
            case LocomotionState.Grounded:
            case LocomotionState.Airborne:
                verticalVelocity += gravity * Time.deltaTime;
                move = horizontalVelocity;
                move += externalVelocity;
                move.y += verticalVelocity;
                break;

            case LocomotionState.Climbing:
                move = climbingVelocity;
                externalVelocity = Vector3.zero;
                verticalVelocity = 0f;
                break;
        }

        characterController.Move(move * Time.deltaTime);

        //externalVelocity = Vector3.MoveTowards(externalVelocity, Vector3.zero, 100f);
        externalVelocity = Vector3.Lerp(externalVelocity, Vector3.zero, Time.deltaTime * 3f);
    }

    void HandleHorizontalVelocity()
    {
        if (currentState == LocomotionState.Climbing)
            return;

        float accel;
        if (currentState == LocomotionState.Airborne)
        {
            accel = airControl;
        }
        else
        {
            accel = targetHorizontalVelocity.magnitude > 0.01f ? acceleration : deceleration;
        }

        horizontalVelocity = Vector3.MoveTowards(
            horizontalVelocity,
            targetHorizontalVelocity,
            accel * Time.deltaTime
        );
    }



    public void SetHorizontalMovement(float intensity)
    {
        Vector3 forward = headTransform.forward;
        forward.y = 0f;
        forward.Normalize();

        targetHorizontalVelocity = intensity * moveSpeed * forward;
        
    }


    public void Jump(float impulse, float? forwardImpulse = null)
    {
        if (currentState != LocomotionState.Grounded)
            return;

        impulse = impulse * smooth;
        if (impulse < 0.5f)
            impulse = 1;

        if(forwardImpulse != null) {

            Vector3 forward = headTransform.forward;
            forward.y = 0f;
            forward.Normalize();

            Vector3 jumpVel = (float)forwardImpulse * forward;//Vector3.ClampMagnitude(jumpForce * (float)forwardImpulse * forward, maxForwardJump);
            jumpVel.y = 0f;

            externalVelocity += jumpVel + horizontalVelocity;
        }
        else
            externalVelocity += horizontalVelocity;
        
        
        verticalVelocity = jumpForce * impulse;
        currentState = LocomotionState.Airborne;

        
    }

    public void ApplyClimbingMovement(Vector3 movement)
    {
        if (currentState != LocomotionState.Climbing)
            return;

        climbingVelocity = movement / Time.deltaTime;

        if (characterController.enabled)
            characterController.Move(movement);
    }

    public void AddExternalVelocityForward(float velocity)
    {
        externalVelocity += Vector3.ClampMagnitude(velocity * headTransform.forward, maxForwardJump);
    }

    public void StartClimbing()
    {
        currentState = LocomotionState.Climbing;
        verticalVelocity = 0f;
        horizontalVelocity = Vector3.zero;
    }

    public void StopClimbing(Vector3 impulse)
    {
        if (currentState != LocomotionState.Climbing)
            return;
        currentState = LocomotionState.Airborne;

       
        verticalVelocity = climbingVelocity.y;
        //horizontalVelocity = new Vector3(climbingVelocity.x, 0f, climbingVelocity.z);
        impulse.y = 0f;
        horizontalVelocity += impulse;
    }

    public void ClimbJump(Vector3 impulse)
    {
        externalVelocity += impulse;
        currentState = LocomotionState.Airborne;
    }

    public void LedgeClimbTo(Vector3 targetPosition)
    {
        StartCoroutine(LedgeClimbRoutine(targetPosition));
    }

    IEnumerator LedgeClimbRoutine(Vector3 target)
    {
        currentState = LocomotionState.LedgeClimbing;

        characterController.enabled = false;

        Vector3 start = transform.position;
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime * 4f;

            transform.position = Vector3.Lerp(start, target, t);
            

            yield return null;
        }

        characterController.enabled = true;

        currentState = LocomotionState.Grounded;
    }


    public void SetClimbingVelocity(Vector3 velocity)
    {
        climbingVelocity = velocity;
    }
}
