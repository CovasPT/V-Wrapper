using VRepWrapper.Core.Interfaces;
using VRepWrapper.Core.Models;

namespace VRepWrapper.Core.Services;

public class SimulationManager : ISimulationManager
{
    private readonly IVRepClient _client;
    private Robot? _activeRobot;
    private bool _isRunning;
    private CancellationTokenSource? _cts;

    public event EventHandler<Robot>? RobotStateChanged;
    public bool IsRunning => _isRunning;

    // Injeção de Dependência: Pedimos o Cliente aqui!
    public SimulationManager(IVRepClient client)
    {
        _client = client;
    }

    public void Initialize(Robot robot)
    {
        _activeRobot = robot;
    }

    public async Task StartAsync()
    {
        if (_isRunning || _activeRobot == null) return;

        // 1. Conectar (se necessário)
        if (!_client.IsConnected)
        {
            int id = _client.Connect(_activeRobot.IpAddress, _activeRobot.Port);
            if (id == -1)
            {
                // Podes lançar erro ou avisar a UI aqui
                Console.WriteLine("Falha ao conectar ao V-REP");
                return;
            }
        }

        // 2. Inicializar Handles (Ids das juntas)
        // Agora buscamos os IDs reais no simulador usando os nomes (ex: "LBR4p_joint1")
        foreach (var joint in _activeRobot.Joints)
        {
            int handle = _client.GetObjectHandle(joint.Name);
            joint.SetHandle(handle);
        }

        _isRunning = true;
        _cts = new CancellationTokenSource();

        try
        {
            // O LOOP DE MONITORIZAÇÃO (Substituto do while(true))
            while (_isRunning && !_cts.Token.IsCancellationRequested)
            {
                // Ler valores de todas as juntas
                foreach (var joint in _activeRobot.Joints)
                {
                    if (joint.Handle != -1)
                    {
                        float val = _client.GetJointPosition(joint.Handle);
                        joint.UpdatePosition(val);
                    }
                }

                // AVISAR TODA A GENTE QUE MUDOU (UI, Web, OPC UA)
                RobotStateChanged?.Invoke(this, _activeRobot);

                // Esperar 50ms (aprox 20 Updates por segundo) - Liberta o CPU
                await Task.Delay(50, _cts.Token);
            }
        }
        catch (TaskCanceledException)
        {
            // Loop cancelado normalmente
        }
        finally
        {
            _isRunning = false;
        }
    }

    public void Stop()
    {
        _cts?.Cancel();
        _client.Disconnect();
        _isRunning = false;
    }

    public void MoveJoint(int jointIndex, float value)
    {
        if (_activeRobot != null && jointIndex >= 0 && jointIndex < _activeRobot.Joints.Count)
        {
            var joint = _activeRobot.Joints[jointIndex];
            if (joint.Handle != -1)
            {
                _client.SetJointTargetPosition(joint.Handle, value);
            }
        }
    }
}