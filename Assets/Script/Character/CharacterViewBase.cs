using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterViewBase : MonoBehaviour
{
    [SerializeField] protected Animator animator;

    protected Vector3 TURN_LEFT = new Vector3(-1, 1, 1);
    protected Vector3 TURN_RIGHT = new Vector3(1, 1, 1);
    protected string currentAnimationName;

    public void Init(Action onFootStep)
    {
        this.onFootStep = onFootStep;
    }

    /**
     * 播放动画
     * animationName：动画名称
     * refresh：当动画与正在播放的动画同命时，是否从头播放动画，默认为false
     */
    public void PlayAnimation(string animationName, bool refresh = false)
    {
        if (animationName == currentAnimationName && !refresh) return;
        currentAnimationName = animationName;
        animator.Play(animationName, 0);
    }

    /**
     * 玩家转向
     * isRight：是否转向右边
     */
    public void Turn(bool isRight)
    {
        transform.localScale = isRight ? TURN_RIGHT : TURN_LEFT;
    }

    #region 动画事件
    private Action onFootStep;
    private void FootStep()
    {
        onFootStep.Invoke();
    }
    #endregion
}
