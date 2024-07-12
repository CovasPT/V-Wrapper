using Common.Core.ViewModels.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using LibUA.Core;
using OPCUA.Server;

namespace VRepWrapper.Core;

public class ExampleServerViewModel : ObservableObject
{
    public required OPCUAServer Server { get; init; }

    private VRepViewModel ViewModel;

    private VRepRemoteAPI remoteAPI;


 

    public ExampleServerViewModel(VRepViewModel viewmodel)
    {
        ViewModel = viewmodel;
    }




    public void CreateOPCUAJointVariables(string robotName)
    {
        var joints = ViewModel.GetRobotJoints(robotName);
        foreach (var joint in joints)
        {
            var variable = new NotifyPropertyNodeVariable<float>()
            {
                Namespace = 2, // Exemplo de namespace, ajuste conforme necessário
                PropertyName = joint.name, // Nome da junta como identificador
                AccessLevel = AccessLevel.CurrentRead | AccessLevel.CurrentWrite,
                Context = this
            };

            // Adicione a variável ao servidor OPC UA em uma pasta apropriada
            Server.AddVariable(variable); 
        }
    }

    public async Task MonitorJointValues(string robotName)
    {
        var _timer = new PeriodicTimer(TimeSpan.FromSeconds(0.01)); // Ajuste a frequência conforme necessário
        while (await _timer.WaitForNextTickAsync())
        {
            var joints = ViewModel.GetRobotJoints(robotName);
            foreach (var joint in joints)
            {
                // Atualize o valor da variável OPC UA correspondente à junta
                ////var variable = Server.($"Robots/Joints/{joint.name}");
                //if (variable != null)
                //{
                //    variable.Value = remoteAPI.SimGetJointPosition(joint.Id);
                //}
            }
        }
    }


public string RobotIP
    {
        get => ViewModel.IP;
        set
        {
            ViewModel.IP = value;
            OnPropertyChanged();
        }
    }

    public int RobotPort
    {
        get => ViewModel.Port;
        set
        {
            ViewModel.Port = value;
            OnPropertyChanged();
        }
    }

    public bool IsConnected
    {
        get => ViewModel.IsConnected;
        set
        {
            var connected = ViewModel.IsConnected;  
            OnPropertyChanged();
        }
    }

    public async Task<int> ConnectRobot()
    {
        var result =  await ViewModel.Connect();
        while (!ViewModel.IsConnected)
        {
        CreateOPCUAJointVariables(ViewModel.SelectedRobot.Name);
          
        }
        return result;
        //foreach (var item in ViewModel.RobotItems)
        //{
        //    RobotItem = item;
        //    Server.AddVariable<float>
        //    break;
        //}
    }

    public async Task DisconnectRobot()
    {
        await ViewModel.Disconnect();
    }





    public async Task<bool> Start()
    {
        var folder = Server.AddFolder(new OPCUA.Core.NodeFolder
        {
            FolderName = "Vrep",
            Namespace = 1
        });
        Server.AddVariable(new NotifyPropertyNodeVariable<string>()
        {
            Namespace = 2,
            PropertyName = nameof(RobotIP),
            Context = this,
            AccessLevel = AccessLevel.CurrentRead | AccessLevel.CurrentWrite,
        }, folder);
        Server.AddVariable(new NotifyPropertyNodeVariable<int>()
        {
            Namespace = 2,
            PropertyName = nameof(RobotPort),
            Context = this,
            AccessLevel = AccessLevel.CurrentRead | AccessLevel.CurrentWrite,
        }, folder);
        Server.AddVariable(new NotifyPropertyNodeVariable<bool>()
        {
            Namespace = 2,
            PropertyName = nameof(IsConnected),
            AccessLevel = AccessLevel.CurrentRead | AccessLevel.CurrentWrite,
            Context = this
        }, folder);
        Server.AddMethod(new MethodInfoNodeMethod()
        {
            Namespace = 2,
            MethodName = nameof(ConnectRobot),
            Context = this
        }, folder);
        Server.AddMethod(new MethodInfoNodeMethod()
        {
            Namespace = 2,
            MethodName = nameof(DisconnectRobot),
            Context = this
        }, folder);


        return await Server.Start();
    }

    public async Task<bool> Stop()
    {
        return await Server.Stop();
    }

    public class TestingClassViewModel
    {
        public int Test { get; set; }

        public int Test2 { get; set; }
    }

    public enum TestEnum
    {
        Working,
        Resting,
    }

}



    


