using CommunityToolkit.Mvvm.ComponentModel;
using LibUA.Core;
using OPCUA.Logging.Loggers;
using OPCUA.Server;
using System.Collections.Concurrent;
using System.Collections.ObjectModel;
using System.Reflection;
using System.Runtime.Remoting;
using System.Xml.Linq;
using Telerik.Windows.Controls;


namespace VRepWrapper.Core;
public abstract  class VRepViewModel : ObservableObject
{
    private readonly VRepRemoteAPI _remoteAPI = new();
    private  RobotItem _robotItem;


    private string _ip;
    private bool _ipProperty = false;
    public string IP
    {
        get => _ip;
        set
        {
            if (!_ipProperty || !IsConnected)
            {
                _ipProperty = true;
                _ip = value;
                OnPropertyChanged();
            }
            else
            {
                ShowInfo("O IP não pode ser alterado durante o Connect");
            }
        }
    }

    public abstract void ShowInfo(string v);

    private int _port;
    private bool _portProperty = false;
    public int Port
    {
        get => _port;
        set
        {
            if (!_portProperty || !IsConnected)
            {
                _portProperty = true;
                _port = value;
                OnPropertyChanged();
            }
            else
            {
                ShowInfo("A Porta não pode ser alterada durante o Connect");
            }
        }
    }

    public bool _isConnected = false;
    public virtual bool IsConnected
    {
        get => _isConnected;
        protected set
        {
            if (Equals(_isConnected, value)) return;
            _isConnected = value;
            OnPropertyChanged();
        }
    }

    private string _consoleMessage = "Message to console VREP";
    public string ConsoleMessage
    {
        get => _consoleMessage;
        set
        {
            _consoleMessage = value;
            OnPropertyChanged(nameof(ConsoleMessage));


        }
    }

    public ObservableCollection<RobotItem> Robots { get; } = new ObservableCollection<RobotItem>()
        {
            new RobotItem() { Name = "LBR4p", IP = "127.0.0.1", Port = 10052 },
            new RobotItem() { Name = "LBRiiwa14R820", IP = "127.0.0.1", Port = 10052 },
            new RobotItem() { Name = "Test", IP = "127.0.0.1", Port = 10052 },
        };

    private RobotItem _selectedRobot;
    public RobotItem SelectedRobot
    {
        get => _selectedRobot;
        set
        {
            if (Equals(_selectedRobot, value)) return;

            // TODO Proteger contra alterações caso esteja conected

            _selectedRobot = value;
            Port = value.Port;
            IP = value.IP;
            OnPropertyChanged();
        }
    }

    public VRepViewModel()
    {
        var viewModel = new ExampleServerViewModel(this)
        {
            Server = new OPCUAServer()
            {
                Log = new NullLog(),
                Settings = new Settings
                {
                    Port = 10001,
                    UaAppDesc = new ApplicationDescription("urn:DemoServer", "IntrosysRDI",
                            new LocalizedText("en-US", "IntrosysRDI"), ApplicationType.Server,
                            null, null, null)
                }
            }
        };

        _ = viewModel.Start();
        foreach (var robot in Robots)
            robot.VRep = this;
    }


    public virtual async Task<int> Connect()
    {
        var result = SimStart(IP, Port);
        if (result == -1) return result;
        StartMonitoring();
        if (SelectedRobot != null || IsConnected)
        {
            SelectedRobot.Connect();

        }
        await Task.CompletedTask;
        return result;
    }


    public async Task Disconnect()
    {
        if (SelectedRobot != null)
        {
        SelectedRobot.StopMonitoring();
        SelectedRobot.Disconnect();
        }
        SimFinish();
        StopMonitoring();
        IsConnected = _remoteAPI.SimxGetConnectionId();
        await Task.CompletedTask;
    }

    PeriodicTimer _timer = default!;
    private void StartMonitoring()
    {
        _ = Task.Run(async () =>
        {
            _timer = new(TimeSpan.FromSeconds(1));
            do
            {
                var value = _remoteAPI.SimxGetConnectionId();
                if (Equals(IsConnected, value)) continue;
                IsConnected = value;

            }
            while (await _timer.WaitForNextTickAsync());
        }).ContinueWith(t => _timer = null!);
    }

    public void UpdateJointValue(int id, float value)
    {
        
        float radianValue = ConvertToRadians(value);
        SimSetJointPosition(id, radianValue);

        float ConvertToRadians(float degrees)
        {
            return (float)(degrees * Math.PI / 180);
        }
    }


    private void StopMonitoring()
    {
        _timer.Dispose();
    }



    public int SimStart(string target, int port) => _remoteAPI.SimStart(target, port);
    public void SimFinish() => _remoteAPI.SimFinish();

    public void SimMessage(string consoleMessage) => _remoteAPI.SimAddStatusbarMessage(consoleMessage);

    public int SimGetObjectHandle(string ObjectHandle) => _remoteAPI.SimGetObjectHandle(ObjectHandle);


    public void SimSetJointPosition(int _jointHandle, float value) => _remoteAPI.SimSetJointTargetPosition(_jointHandle, value);

    public float SimStartJointPosition(int _jointHandle) => _remoteAPI.SimGetJointPosition(_jointHandle);

    public float SimInicialConnect(int _jointHandle) => _remoteAPI.SimInicialConnectPosition(_jointHandle);


    public List<RobotItem.JointItem> GetRobotJoints(string name)
    {
        var jointPath = "/" + name;
        var joints = new List<RobotItem.JointItem>();
        int jointindex = 1;
        while (true)
        {
            jointPath = jointPath + "/joint";
            var id = _remoteAPI.SimGetObjectHandle(jointPath);

            if (id == 0) break;
            var value = SimInicialConnect(id);
            joints.Add(new RobotItem.JointItem() // Passar a instância de vRep
            {

                Id = id,
                Value = value, // Lê o valor inicial da junta
                name = $"Joint {jointindex} ({id})"
            });
            jointindex++;
        }
        return joints;
    }

    public void StartMonitoringJointValues()
    {
        var _timer = new PeriodicTimer(TimeSpan.FromSeconds(0.01));
        _ = Task.Run(async () => 
        {
            do
            {
                if (SelectedRobot?.Joints == null) break;
                var joints = SelectedRobot.Joints;
                //Pode rebentar. 
                foreach (var joint in joints)
                {
                    var newValue = _remoteAPI.SimGetJointPosition(joint.Id);
                    joint.Value = newValue;
                }
                
            }
            while (await _timer.WaitForNextTickAsync());
        });
    }

    public void SimInicialValues()
    {
        if (SelectedRobot == null);
        var joints = GetRobotJoints(SelectedRobot.Name);

        foreach (var joint in joints)
        {
            var newValue = _remoteAPI.SimInicialConnectPosition(joint.Id);
            joint.Value = newValue;
        }
    }

}