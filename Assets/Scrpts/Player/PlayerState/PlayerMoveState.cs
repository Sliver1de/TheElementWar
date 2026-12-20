using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMoveState : IState
{
    // public override void Update()
    // {
    //     if (owner.MoveInput == Vector2.zero)
    //     {
    //         //change Idle
    //         return;
    //     }
    //     
    // }
    
    
    private readonly PlayerControl owner;   //保存玩家控制器引用
    private readonly StateMachine stateMachine; //保存状态机引用
    
    public PlayerMoveState(PlayerControl owner, StateMachine stateMachine)
    {
        this.owner = owner;
        this.stateMachine = stateMachine;
    }

    public void Enter()
    {
        Debug.Log("Enter Move");
    }

    public void Execute()
    {
        Vector2 input = owner.GetMoveInput();
        bool jumpInput = owner.GetJumpInput();
        
        if (input.sqrMagnitude <= 0.01f)     //如果玩家已经没有移动输入
        {
            stateMachine.ChangeState(owner.IdleState);
            return;
        }
        owner.Move(input,jumpInput);  //根据输入方向移动玩家
    }

    public void Exit()
    {
        Debug.Log("Exit Move");
    }
}
