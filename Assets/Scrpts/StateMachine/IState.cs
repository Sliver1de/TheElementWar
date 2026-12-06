//状态接口
public interface IState
{
    void Enter();           //进入状态时调用   播放动画、初始化参数
    void Execute();         //窗台持续期间调用  移动、输入检测等
    void Exit();            //离开状态时调用   清理临时数据
}