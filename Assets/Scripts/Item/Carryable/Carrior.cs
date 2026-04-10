// Contributor: Michael Klein

using System;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class Carrior : MonoBehaviour
{
    public Carryable CurrentCarryable;
    public Transform CarryAnchor;

    public Transform LeftHand;
    public Transform RightHand;

    public float LiftSpeed = 0.5f;
    public float GrabSpeed = 5f;
    public float LowerHandSpeed = 5f;
    public float MaxReachDist = 0.5f;

    private Carryable _pendingCarryable;

    private Animator _anim;

    public Func<DropResult> CanDropCondition = () => new DropResult();

    void Awake()
    {
        _anim = GetComponent<Animator>();
        if (CarryAnchor == null)
            Debug.Log("A CarryAnchor has not been set for " + name);

        if (LeftHand == null || RightHand == null)
            Debug.Log("A LeftHand and RightHand have not been set for " + name);
    }

    void OnAnimatorIK(int layerIndex)
    {
        // The following block of code leverages Inverse Kinematics (IK) to ensure that the left
        // and/or hand placements are correctly placed on the carryable while carrying.
        if (CurrentCarryable != null && _anim != null)
        {
            // Right Hand
            _anim.SetIKPositionWeight(AvatarIKGoal.RightHand, 1.0f);
            _anim.SetIKRotationWeight(AvatarIKGoal.RightHand, 1.0f);
            _anim.SetIKPosition(AvatarIKGoal.RightHand, CurrentCarryable.PreferredCarryPose.RightHandPlacement.position);
            _anim.SetIKRotation(AvatarIKGoal.RightHand, CurrentCarryable.PreferredCarryPose.RightHandPlacement.rotation);

            // Left Hand
            _anim.SetIKPositionWeight(AvatarIKGoal.LeftHand, 1.0f);
            _anim.SetIKRotationWeight(AvatarIKGoal.LeftHand, 1.0f);
            _anim.SetIKPosition(AvatarIKGoal.LeftHand, CurrentCarryable.PreferredCarryPose.LeftHandPlacement.position);
            _anim.SetIKRotation(AvatarIKGoal.LeftHand, CurrentCarryable.PreferredCarryPose.LeftHandPlacement.rotation);
        }
    }
    public void Pickup(Carryable carryable)
    {
        _pendingCarryable = carryable;
        Behavior actor = GetComponent<Behavior>();
        actor.PickupCarryable(carryable, OnPickupSuccess, OnPickupFailure);
    }

    private void OnPickupSuccess()
    {
        Debug.Log(gameObject.name + " successfully picked up " + _pendingCarryable.name);
        _pendingCarryable = null;
        CurrentCarryable.OnPickUp(this);
        CurrentCarryable.GetComponent<MinimapFollow>()?.HideIcon();

        if (gameObject.CompareTag("Player"))
        {
            GameContext.Instance.DeliveryService.ApplyDeliveryItemsEffects();
        }
        GameContext.Instance.GameEventBus.Emit(new CarryablePickedUpEvent(gameObject));
    }

    private void OnPickupFailure()
    {
        Debug.Log(gameObject.name + " failed to picked up " + _pendingCarryable.name);
        _pendingCarryable = null;
    }

    public void Drop()
    {
        DropResult dropResult = CanDropCondition();
        if (dropResult.Allowed)
        {
            Behavior actor = GetComponent<Behavior>();
            actor.DropCarryable();
            CurrentCarryable.GetComponent<MinimapFollow>()?.ShowIcon();

            if (actor.CompareTag("Player"))
            {
                GameContext.Instance.DeliveryService.RemoveDeliveryItemEffects();
            }
        }
        else if (gameObject.CompareTag("Player") && !string.IsNullOrEmpty(dropResult.FailMessage))
        {
            GameContext.Instance.ToastService.Display(dropResult.FailMessage, ToastType.ERROR, 2.0f);
        }
    }
}
