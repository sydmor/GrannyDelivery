using UnityEngine;

public class SkateboardPlayerMovementState : IState, IFixedUpdate, IOnAnimatorMove
{
    public void Enter(StateContext context)
    {
        Rigidbody rb = context.GameObject.GetComponent<Rigidbody>();
        Animator anim = context.Anim;

        Transform skateboardMount = context.GetData<Transform>("skateboardMountTransform");
        GameObject skateboardPrefab = context.GetData<GameObject>("skateboardPrefab");

        Vector3 skateboardPos = skateboardMount.position + Vector3.up * 0.1f;
        GameObject skateboard = Object.Instantiate(skateboardPrefab, skateboardPos, skateboardMount.rotation);
        context.SetData("skateboardInstance", skateboard);

        Rigidbody skateboardRb = skateboard.GetComponent<Rigidbody>();
        if (skateboardRb != null)
        {
            skateboardRb.isKinematic = true;
        }

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        // Snap player on top of skateboard mount
        context.GameObject.transform.position = skateboardMount.position + Vector3.up * 0.05f;
        context.GameObject.transform.transform.rotation = skateboardMount.rotation;

        skateboard.transform.SetParent(skateboardMount);

        anim.SetBool("skateboard", true);
        anim.SetTrigger("skateboardTrigger");
    }



    public void Tick(StateContext context)
    {

    }

    public void FixedUpdate(StateContext context)
    {
        Animator anim = context.Anim;
        PlayerInputMovementHandler playerInputMovementHandler = context.GameObject.GetComponent<PlayerInputMovementHandler>();

        Vector3 targetDirection = PlayerCameraController.Instance.GetCameraRelativeDirection(playerInputMovementHandler.Movement);

        PlayerAnimatorUtil.SetMoveForward(anim, playerInputMovementHandler.Movement.magnitude);
        PlayerAnimatorUtil.SetTurn(anim, context.GameObject.transform.forward, targetDirection);
    }

    public void OnAnimatorMove(StateContext context)
    {
        Animator anim = context.Anim;
        Rigidbody rb = context.GameObject.GetComponent<Rigidbody>();
        PlayerMovementRootMotion playerMovementRootMotion = context.GameObject.GetComponent<PlayerMovementRootMotion>();
        PlayerInputMovementHandler playerInputMovementHandler = context.GameObject.GetComponent<PlayerInputMovementHandler>();

        Vector3 targetDirection = PlayerCameraController.Instance.GetCameraRelativeDirection(playerInputMovementHandler.Movement);

        float movementSpeedMultiplier = playerMovementRootMotion.SkateSpeed;
        float rotationSpeed = playerMovementRootMotion.RotationSpeed;

        PlayerAnimatorUtil.ApplyRootMotionRotation(rb, targetDirection, rotationSpeed);
        PlayerAnimatorUtil.ApplyRootMotionMovement(anim, rb, movementSpeedMultiplier);
    }

    public void Exit(StateContext context)
    {
        Animator anim = context.Anim;
        anim.SetBool("skateboard", true);
        GameObject currentSkateboard = context.GetData<GameObject>("skateboardInstance");

        if (currentSkateboard != null)
        {
            Object.Destroy(currentSkateboard);
        }
    }

}