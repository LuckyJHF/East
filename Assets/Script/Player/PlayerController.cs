using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : CharacterControllerBase<PlayerView>
{
    private static KeyCode JUMP_KEY = KeyCode.W;

    private void Start()
    {
        Init();
    }

    private void Update()
    {
        CheckTrueJump();
        Run();
        PlayAnimation();
    }

    private void CheckTrueJump()
    {
        if(CanJump() && Input.GetKey(JUMP_KEY))
        {
            Jump();
        }
    }

    private void Run()
    {
        float inputX = Input.GetAxisRaw(HORIZONTAL);
        Move(inputX);

        if(! Mathf.Approximately(inputX, 0.0f)) {
            Flip(inputX > 0);
        }
    }
    

    // 重构前的update，大部分代码注释在这里面
    //void Update()
    //{
    //    // 逐渐变化
    //    // float inputX = Input.GetAxis(HORIZONTAL);

    //    // 快速变化
    //    float inputX = Input.GetAxisRaw(HORIZONTAL);



    //    // 直接通过transform来实现移动，但在碰到墙壁时画面会抖动，因为Update的执行频率比fixupdate高，刚体碰撞检测是在fixupdate里面的
    //    // transform.position += new Vector3(moveSpeed * Time.deltaTime * inputX, 0, 0);
    //    if (Mathf.Approximately(rigidbody.velocity.y, 0.0f) && Input.GetKey(JUMP_KEY)) {
    //        rigidbody.velocity = Vector2.up * jumpPowser;
    //    }
    //    bool isJump = rigidbody.velocity.y != 0;
    //    if(rigidbody.velocity.y > 1f)
    //    {
    //        view.PlayAnimation(RISE_ANIMATION_NAME);
    //    }
    //    else if(rigidbody.velocity.y < -1f)
    //    {
    //        view.PlayAnimation(Fall_ANIMATION_NAME);
    //    }

    //    rigidbody.velocity = new Vector2(moveSpeed * inputX, rigidbody.velocity.y);
    //    bool isRun = inputX != 0;
    //    if (isRun) {
    //        // 通过改变刚体的velocity来实现移动，但有时画面会抖动，一跳一跳的，因为velocity缓慢变为0，可以设置 插值 来减缓这种现象，而且，一般物理相关的代码在fixupdate里实现
    //        //rigidbody.velocity = new Vector2(moveSpeed * inputX, rigidbody.velocity.y);

    //        // 在 编辑-项目设置-2D物理-Simulation Mode  改为Update即可用transform（尽管会牺牲一些性能，但不多）,但是，当速度很快的时候还是会穿模
    //        //transform.position += new Vector3(moveSpeed * Time.deltaTime * inputX, 0, 0);
    //        view.Turn(inputX > 0);
    //    }
    //    if(!isJump) view.PlayAnimation(isRun ? RUN_ANIMATION_NAME : IDLE_ANIMATION_NAME);
    //}
}
