using System.Runtime.InteropServices;
using VRepWrapper.Core.Interfaces;

namespace VRepWrapper.Core.Services;

public class VRepLegacyClient : IVRepClient
{
    private int _clientId = -1;

    // Implementação da Interface: IsConnected
    public bool IsConnected => _clientId != -1 && NativeMethods.simxGetConnectionId(_clientId) != -1;

    // Implementação da Interface: Connect
    public int Connect(string ip, int port)
    {
        // Se já estiver conectado, desconecta antes
        if (_clientId != -1) Disconnect();

        // Tenta conectar (WaitUntilConnected = true, DoNotReconnect = true, Timeout = 5000ms, Cycle = 5ms)
        _clientId = NativeMethods.simxStart(ip, port, true, true, 5000, 5);
        
        return _clientId;
    }

    // Implementação da Interface: Disconnect
    public void Disconnect()
    {
        if (_clientId != -1)
        {
            NativeMethods.simxFinish(_clientId);
            _clientId = -1;
        }
    }

    // Implementação da Interface: GetObjectHandle
    public int GetObjectHandle(string objectName)
    {
        CheckConnection();
        
        int handle;
        var result = NativeMethods.simxGetObjectHandle(_clientId, objectName, out handle, OperationMode.Blocking);
        
        if (result != ReturnCode.Ok)
        {
            // Opcional: Podes logar o erro aqui
            return -1; // Retorna inválido se não encontrar
        }

        return handle;
    }

    // Implementação da Interface: SetJointTargetPosition
    public void SetJointTargetPosition(int jointHandle, float positionInRadians)
    {
        if (_clientId == -1) return; // Silencioso se desconectado, ou podes lançar exceção
        
        // Mode Oneshot: Envia e não espera resposta (rápido)
        NativeMethods.simxSetJointTargetPosition(_clientId, jointHandle, positionInRadians, OperationMode.OneShot);
    }

    // Implementação da Interface: GetJointPosition
    public float GetJointPosition(int jointHandle)
    {
        if (_clientId == -1) return 0f;

        float position = 0f;
        
        // Dica Pro: A primeira leitura em 'Streaming' falha sempre, mas inicia o fluxo de dados.
        // As leituras seguintes em 'Buffer' são instantâneas.
        var result = NativeMethods.simxGetJointPosition(_clientId, jointHandle, ref position, OperationMode.Buffer);
        
        if (result != ReturnCode.Ok)
        {
            // Se falhar (ex: primeira vez), tentamos iniciar o Streaming
            NativeMethods.simxGetJointPosition(_clientId, jointHandle, ref position, OperationMode.Streaming);
        }

        return position;
    }

    public void AddStatusbarMessage(string message)
    {
        if (_clientId != -1)
        {
            NativeMethods.simxAddStatusbarMessage(_clientId, message, OperationMode.OneShot);
        }
    }

    private void CheckConnection()
    {
        if (_clientId == -1) throw new InvalidOperationException("Não conectado ao simulador.");
    }

    // --- CLASSE INTERNA COM AS DLL IMPORTS (Cópia Limpa do teu antigo ficheiro) ---
    private static class NativeMethods
    {
        private const string DllName = "remoteApi.dll"; 
        // Nota: Garante que a remoteApi.dll está na pasta do executável (bin/Debug/...)

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern int simxStart(string ip, int port, bool waitForConnection, bool reconnectOnDisconnect, int timeoutMs, int cycleTimeMs);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern void simxFinish(int clientId);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern int simxGetConnectionId(int clientId);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern ReturnCode simxGetObjectHandle(int clientId, string objectName, out int handle, OperationMode opMode);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern ReturnCode simxSetJointTargetPosition(int clientId, int jointHandle, float targetPosition, OperationMode opMode);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern ReturnCode simxGetJointPosition(int clientId, int jointHandle, ref float position, OperationMode opMode);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern ReturnCode simxAddStatusbarMessage(int clientId, string message, OperationMode opMode);
    }

    // Enums simplificados para uso interno
    private enum OperationMode
    {
        OneShot = 0x000000,
        Blocking = 0x010000,
        Streaming = 0x020000,
        OneShotSplit = 0x030000,
        StreamingSplit = 0x040000,
        Discontinue = 0x050000,
        Buffer = 0x060000,
        Remove = 0x070000
    }

    private enum ReturnCode
    {
        Ok = 0,
        Timeout = 2,
        NoValue = 1 // Comum quando o buffer ainda está vazio
    }
}