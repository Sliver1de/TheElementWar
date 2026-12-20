using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerIdleState : IState
{
    private readonly PlayerControl owner;   //保存玩家控制器引用
    private readonly StateMachine stateMachine; //保存状态机引用

    public PlayerIdleState(PlayerControl owner, StateMachine stateMachine)
    {
        this.owner = owner;
        this.stateMachine = stateMachine;
    }

    public void Enter()
    {
        Debug.Log("Enter");     //播放待机动画等
    }

    public void Execute()
    {
        Vector3 input = owner.GetMoveInput();    //获取玩家输入
        bool jumpInput = owner.GetJumpInput();
        
        if (input.sqrMagnitude > 0.01f)
        {
            stateMachine.ChangeState(owner.MoveState);
        }

        owner.Move(Vector2.zero, jumpInput);
        Debug.Log("Execute");       
    }

    public void Exit()
    {
        Debug.Log("Exit");
    }
}
