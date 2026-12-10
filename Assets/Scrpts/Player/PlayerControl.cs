using UnityEngine;

public class PlayerControl : MonoBehaviour
{
    [SerializeField] private Weapon weapon;

    [SerializeField] private StateMachine _stateMachine;
    
    [SerializeField] private CCMovement _ccMovement;
    
    private PlayerIdleState _idleState;
    
    private PlayerMoveState _moveState;
    
    public Vector3 MoveInput { get; private set; }
    
    public bool JumpInput { get; private set; }
    
    public Vector2 LookInput { get; private set; }

    public bool AttackInput { get; private set; }

    private void Start()
    {
        _stateMachine.ChangeState(_idleState);      //游戏开始修改为待机状态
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
        // _ccMovement.Rotation(LookInput);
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

    public void Move(Vector2 direction)
    {
        Vector3 offset = new Vector3(direction.x, 0, direction.y) * _ccMovement.moveSpeed * Time.deltaTime;     //计算本帧位移
        transform.position += offset;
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
