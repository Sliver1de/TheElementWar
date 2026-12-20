using UnityEngine;

public class PlayerControl : MonoBehaviour
{
    [SerializeField] private Weapon weapon;

    [SerializeField] private CCMovement _ccMovement;

    // public CCMovement movementComponent => _ccMovement;
    
    private PlayerIdleState _idleState;
    
    private PlayerMoveState _moveState;
    
    private StateMachine _stateMachine;
    
    // public Vector3 MoveInput { get; private set; }
    //
    // public bool JumpInput { get; private set; }
    //
    // public Vector2 LookInput { get; private set; }
    //
    // public bool AttackInput { get; private set; }

    private void Start()
    {
        _stateMachine.Initialize(_idleState);      //游戏开始修改为待机状态
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Awake()
    {
        _stateMachine = new StateMachine();
        _idleState = new PlayerIdleState(this, _stateMachine);
        _moveState = new PlayerMoveState(this, _stateMachine);
    }

    private void Update()
    {
        // if (Input.GetMouseButtonDown(0))
        // {
        //     weapon.Fire();
        // }
        
        // ReadInput();
        //
        // _ccMovement.Movement(MoveInput, JumpInput);
        _ccMovement.Rotation(GetLookInput());
        _stateMachine.Update();
    }

    // private void ReadInput()
    // {
    //     float horizontal = Input.GetAxis("Horizontal");
    //     float vertical = Input.GetAxis("Vertical");
    //     
    //     MoveInput = new Vector3(horizontal, 0f, vertical);
    //     MoveInput = Vector3.ClampMagnitude(MoveInput, 1f);
    //     
    //     JumpInput = Input.GetKeyDown(KeyCode.Space);
    //     
    //     float mouseX = Input.GetAxis("Mouse X");
    //     float mouseY = Input.GetAxis("Mouse Y");
    //     LookInput = new Vector2(mouseX, mouseY);
    //
    //     AttackInput = Input.GetMouseButtonDown(0);
    // }

    public Vector2 GetMoveInput()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        return new Vector2(horizontal, vertical).normalized;        //返回归一化后的移动方向
    }

    public Vector2 GetLookInput()
    {
        Vector2 input = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));
        return input.normalized;
    }

    public bool GetJumpInput()
    {
        return Input.GetKeyDown(KeyCode.Space);
    }
    
    public void Move(Vector2 direction, bool jumpInput)
    {
        // Vector3 offset = new Vector3(direction.x, 0, direction.y) * _ccMovement.moveSpeed * Time.deltaTime;     //计算本帧位移
        // transform.position += offset;
        Vector3 moveDir = new Vector3(direction.x, 0, direction.y);
        _ccMovement.Movement(moveDir, jumpInput);
    }

    public IState IdleState
    {
        get { return _idleState; }
    }

    public IState MoveState
    {
        get { return _moveState; }
    }
}
