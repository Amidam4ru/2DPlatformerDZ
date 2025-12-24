using UnityEngine;

public class PlayerAnimatorParams
{
    public static readonly int IsRunning = Animator.StringToHash("IsRunning");
    public static readonly int IsGround = Animator.StringToHash("IsGrounded");
    public static readonly int VerticalVelocity = Animator.StringToHash("VerticalVelocity");
}
