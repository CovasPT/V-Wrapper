namespace VRepWrapper.Core.Interfaces
{
    public interface IVRepClient
    {
        bool IsConnected { get; }
        int Connect (string ip, int port);
        void Disconnect();

        int GetObjectHandle(string objectName);
        void SetJointTargetPosition(int jointHandle, float positionInRadians);
        float GetJointPosition(int jointHandle);
        void AddStatusbarMessage(string message);  
    }
}