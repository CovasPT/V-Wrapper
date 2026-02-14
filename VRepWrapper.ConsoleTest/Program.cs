using VRepWrapper.Core.Models;
using VRepWrapper.Core.Services;
using VRepWrapper.Core.Interfaces;

// --- CONFIGURAÇÃO ---
// Confirma se a porta no teu script Lua é 10052 ou 19997!
const string IP = "127.0.0.1";
const int PORT = 10052;

Console.WriteLine("--- TESTE DE FOGO V-WRAPPER ---");

try
{
    // 1. Preparar o Motor
    Console.WriteLine("1. A iniciar o motor...");
    IVRepClient client = new VRepLegacyClient();
    ISimulationManager manager = new SimulationManager(client);

    // 2. Definir o Robô
    Console.WriteLine($"2. A configurar robô em {IP}:{PORT}...");
    var robot = new Robot("LBR4p", IP, PORT);

    // Adiciona as juntas (Nomes têm de ser iguais aos da cena no CoppeliaSim)
    robot.AddJoint(new Joint("LBR4p_joint1"));
    robot.AddJoint(new Joint("LBR4p_joint2"));
    robot.AddJoint(new Joint("LBR4p_joint3"));
    robot.AddJoint(new Joint("LBR4p_joint4"));
    robot.AddJoint(new Joint("LBR4p_joint5"));
    robot.AddJoint(new Joint("LBR4p_joint6"));
    robot.AddJoint(new Joint("LBR4p_joint7"));

    manager.Initialize(robot);

    // 3. Subscrever aos dados (O que fazer quando recebermos posições novas)
    manager.RobotStateChanged += (sender, r) =>
    {
        Console.Write($"\r[LIGADO] J1: {r.Joints[0].Position:F3} | J2: {r.Joints[1].Position:F3} | J3: {r.Joints[2].Position:F3} | J4: {r.Joints[3].Position:F3} " +
            $"| J5: {r.Joints[4].Position:F3} | J6: {r.Joints[5].Position:F3}  | J7: {r.Joints[6].Position:F3}");
    };

    // 4. Ligar!
    Console.WriteLine("3. A tentar conectar... (Se falhar aqui, verifica a DLL e o CoppeliaSim)");
    await manager.StartAsync();

    Console.WriteLine("\n\n>>> Pressiona ENTER para sair <<<");
    Console.ReadLine();

    manager.Stop();
}
catch (DllNotFoundException)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("\n[ERRO CRÍTICO] Não encontrei a 'remoteApi.dll'!");
    Console.WriteLine("Solução: Copia a 'remoteApi.dll' da pasta do Core para a pasta onde este .exe está.");
    Console.ResetColor();
}
catch (Exception ex)
{
    Console.WriteLine($"\n[ERRO] {ex.Message}");
}