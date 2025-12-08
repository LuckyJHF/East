using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;

public class CharacterControllerBase<V> : MonoBehaviour where V : CharacterViewBase
{
    [SerializeField] protected V view;
    [SerializeField] protected new Rigidbody2D rigidbody;
    [SerializeField] protected float moveSpeed = 5.0f;
    [SerializeField] protected float jumpPowser = 10.0f;

    [Header("音效资源")]
    [SerializeField] protected AudioClip[] footStepClips;

    protected string HORIZONTAL = "Horizontal";
    protected string RUN_ANIMATION_NAME = "Run";
    protected string IDLE_ANIMATION_NAME = "Idle";
    protected string RISE_ANIMATION_NAME = "Rise";
    protected string Fall_ANIMATION_NAME = "Fall";

    protected bool isJump = true;
    protected bool isRun = false;

    public virtual void Init()
    {
        view.Init(OnFootStep);
    }

    /**
     * 角色能否跳跃
     * 角色在y轴方向有速度时不允许跳跃
     */
    protected virtual bool CanJump()
    {
        
        return Mathf.Approximately(rigidbody.velocity.y, 0.0f);
    }

    protected virtual void Jump()
    {
        rigidbody.velocity = Vector2.up * jumpPowser;
    }

    protected virtual void Move(float h)
    {
        rigidbody.velocity = new Vector2(moveSpeed * h, rigidbody.velocity.y);
    }

    protected virtual void Flip(bool isRight)
    {
        view.Turn(isRight);
    }

    
    protected virtual void PlayAnimation(bool refresh = false)
    {

        bool isJump = Math.Abs(rigidbody.velocity.y) > 1.0f; // 在平地上走也有时rigidbody.velocity.y!=0,这是会造成奔跑动作卡顿，因此取一个误差范围1
        bool isRun = Math.Abs(rigidbody.velocity.x) > 1.0f; ;
        string animationName = IDLE_ANIMATION_NAME;
        if (isJump)
        {
            animationName = rigidbody.velocity.y > 0 ? RISE_ANIMATION_NAME : Fall_ANIMATION_NAME;
        }
        else if (isRun)
        {
            animationName = RUN_ANIMATION_NAME;
        }
        else
        {
            // do nothing
        }
        view.PlayAnimation(animationName, refresh);
    }

    protected void OnFootStep()
    {
        if (footStepClips == null || footStepClips.Length == 0) return;
        if (AudioManager.Instance == null) return;
        AudioManager.Instance.PlayAudio(footStepClips[UnityEngine.Random.Range(0, footStepClips.Length)], 0.3f);
    }
}
