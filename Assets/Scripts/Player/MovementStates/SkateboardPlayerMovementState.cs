// Contributor: Michael Klein

using Unity.VisualScripting;
using UnityEngine;

public class SkateboardPlayerMovementState : IState, IFixedUpdate
{
    public void Enter(StateContext context)
    {
        Rigidbody rb = context.GameObject.GetComponent<Rigidbody>();
        Animator anim = context.Anim;
        AudioSource audioSource = context.GameObject.GetComponent<AudioSource>();

        Transform skateboardMount = context.GetData<Transform>("skateboardMountTransform");
        GameObject skateboardPrefab = context.GetData<GameObject>("skateboardPrefab");
        AudioClip skatingSound = context.GetData<AudioClip>("skatingSound");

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

        anim.applyRootMotion = false;
        GameContext.Instance.ParticleService.SpawnMagicPoof(context.GameObject.transform.position);
        anim.SetBool("skateboard", true);
        anim.SetTrigger("skateboardTrigger");

        audioSource.clip = skatingSound;
        audioSource.loop = true;
        audioSource.Play();
    }

    public void Tick(StateContext context)
    {

    }

    public void FixedUpdate(StateContext context)
    {
        PlayerInputMovementHandler playerInputMovementHandler = context.GameObject.GetComponent<PlayerInputMovementHandler>();
        Animator anim = context.Anim;
        Rigidbody rb = context.GameObject.GetComponent<Rigidbody>();
        PlayerMovementRootMotion playerMovementRootMotion = context.GameObject.GetComponent<PlayerMovementRootMotion>();

        Vector2 moveInput = playerInputMovementHandler.Movement;
        Vector3 targetDirection = PlayerCameraController.Instance.GetCameraRelativeDirection(moveInput);

        if (targetDirection.sqrMagnitude > 0.001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(targetDirection);
            Quaternion newRot = Quaternion.Slerp(
                rb.rotation,
                targetRot,
                playerMovementRootMotion.RotationSpeed * Time.fixedDeltaTime
            );

            rb.MoveRotation(newRot);
        }

        Vector3 forward = context.GameObject.transform.forward;
        Vector3 velocity = forward * playerMovementRootMotion.SkateSpeed;

        rb.linearVelocity = velocity;

        PlayerAnimatorUtil.SetMoveForward(anim, moveInput.magnitude);
        PlayerAnimatorUtil.SetTurn(anim, forward, targetDirection);

        Debug.DrawRay(context.GameObject.transform.position, forward * 3f, Color.blue);
        Debug.DrawRay(context.GameObject.transform.position, targetDirection * 3f, Color.green);
    }

    public void Exit(StateContext context)
    {
        Animator anim = context.Anim;
        AudioSource audioSource = context.GameObject.GetComponent<AudioSource>();

        GameContext.Instance.ParticleService.SpawnMagicPoof(context.GameObject.transform.position);
        anim.SetBool("skateboard", false);
        GameObject currentSkateboard = context.GetData<GameObject>("skateboardInstance");

        if (currentSkateboard != null)
        {
            Object.Destroy(currentSkateboard);
        }

        anim.applyRootMotion = true;
        audioSource.Stop();

    }

}