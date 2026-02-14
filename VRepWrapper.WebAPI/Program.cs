using Microsoft.AspNetCore.SignalR;
using VRepWrapper.Core.Interfaces;
using VRepWrapper.Core.Models;
using VRepWrapper.Core.Services;
using VRepWrapper.WebAPI.Hubs;

var builder = WebApplication.CreateBuilder(args);

// --- 1. REGISTAR SERVIÇOS ---
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSignalR(); // Adiciona o SignalR

// Permitir que qualquer site aceda (CORS) - Útil para desenvolvimento
builder.Services.AddCors(options => options.AddPolicy("AllowAll", policy =>
    policy.AllowAnyMethod().AllowAnyHeader().SetIsOriginAllowed(_ => true).AllowCredentials()));

// Injeção de Dependência do Core
builder.Services.AddSingleton<IVRepClient, VRepLegacyClient>();
builder.Services.AddSingleton<ISimulationManager, SimulationManager>();

var app = builder.Build();

// --- 2. CONFIGURAR PIPELINE ---
app.UseCors("AllowAll");
app.UseAuthorization();

app.MapControllers();
app.MapHub<RobotHub>("/robothub"); // O endereço do nosso Hub será "http://.../robothub"

// --- 3. ARRANCAR O MOTOR (Lógica de Background) ---
// Obtemos os serviços
var simulationManager = app.Services.GetRequiredService<ISimulationManager>();
var hubContext = app.Services.GetRequiredService<IHubContext<RobotHub>>();

// Configuração do Robô (Igual à Consola)
var robot = new Robot("LBR4p", "127.0.0.1", 10052); // <--- CONFIRMA A PORTA AQUI!
robot.AddJoint(new Joint("LBR4p_joint1"));
robot.AddJoint(new Joint("LBR4p_joint2")); 
robot.AddJoint(new Joint("LBR4p_joint3"));
robot.AddJoint(new Joint("LBR4p_joint4"));
robot.AddJoint(new Joint("LBR4p_joint5"));
robot.AddJoint(new Joint("LBR4p_joint6"));
robot.AddJoint(new Joint("LBR4p_joint7"));

simulationManager.Initialize(robot);

// O SEGREDO: Quando o robô mexer, enviamos para a Web via SignalR
simulationManager.RobotStateChanged += async (sender, activeRobot) =>
{
    // Envia o objeto 'robot' inteiro para quem estiver a ouvir no tópico "UpdateRobotState"
    await hubContext.Clients.All.SendAsync("UpdateRobotState", activeRobot);
};

// Iniciar a monitorização em background
Task.Run(() => simulationManager.StartAsync());

app.Run();