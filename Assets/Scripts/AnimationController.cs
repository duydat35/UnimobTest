using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationController : MonoBehaviour
{
    [SerializeField] private Animator animator;

    private const string IS_MOVE = "IsMove";
    private const string IS_CARRY_MOVE = "IsCarryMove";
    private const string IS_CARRY_IDLE = "IsCarryIdle";
    private const string IS_EMPTY = "IsEmpty";

    public void SetMove(bool isMove)
    {
        animator.SetBool(IS_MOVE, isMove);
    }

    public void SetCarryMove(bool isCarryMove)
    {
        animator.SetBool(IS_CARRY_MOVE, isCarryMove);
    }

    public void SetCarryIdle(bool isCarryIdle)
    {
        animator.SetBool(IS_CARRY_IDLE, isCarryIdle);
    }

    public void SetEmpty(bool isEmpty)
    {
        animator.SetBool(IS_EMPTY, isEmpty);
    }
}
