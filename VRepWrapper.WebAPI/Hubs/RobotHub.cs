using Microsoft.AspNetCore.SignalR;
using VRepWrapper.Core.Interfaces;

namespace VRepWrapper.WebAPI.Hubs;

public class RobotHub : Hub
{
    private readonly ISimulationManager _simulationManager;

    // Injetamos o Manager para podermos mandar ordens ao robô
    public RobotHub(ISimulationManager simulationManager)
    {
        _simulationManager = simulationManager;
    }

    // O Frontend vai chamar esta função: "Mexe a junta X para a posição Y"
    public async Task MoveJoint(int jointIndex, float value)
    {
        // Envia o comando para o Core
        _simulationManager.MoveJoint(jointIndex, value);

        // (Opcional) Avisa toda a gente que alguém mexeu (Log)
        await Clients.Others.SendAsync("ReceiveLog", $"Alguém moveu a Junta {jointIndex} para {value:F2}");
    }
}