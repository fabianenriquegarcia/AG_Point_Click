
public interface IScenePhase
{
    void Enter(); // una sola vez, al llegar a la fase
    void Tick(); // cada frame, mientras dure
    void Exit(); // una sola vez, al irse

}
