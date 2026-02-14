using VRepWrapper.Core.Models;

namespace VRepWrapper.Core.Interfaces;

public interface ISimulationManager
{
    // Evento disparado sempre que os dados do robô são atualizados
    event EventHandler<Robot> RobotStateChanged;

    bool IsRunning { get; }

    // Define qual o robô que vamos simular
    void Initialize(Robot robot);

    // Começa o loop de monitorização
    Task StartAsync();

    // Para o loop
    void Stop();

    // Envia comando para mover uma junta
    void MoveJoint(int jointIndex, float value);

    void PlayDemo();
}