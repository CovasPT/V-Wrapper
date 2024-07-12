using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.Concurrent;
using System.Collections.ObjectModel;

namespace VRepWrapper.Core;


public class RobotItem : ObservableObject
{
    internal VRepViewModel VRep { get; set; }

    public required string Name { get; init; }
    public required string IP { get; init; }
    public required int Port { get; init; }
    public bool _monitoringActive = true;


    public ObservableCollection<JointItem>? Joints { get; private set; }

    public RobotItem()
    {

    }


    internal void Connect()
    {
        if (Joints is not null) throw new Exception("Joints already initialized");
        Joints = new ObservableCollection<JointItem>(VRep.GetRobotJoints(Name));
       
        foreach (var joint in Joints)
        {
            joint.Robot = this;
            VRep.SimInicialConnect(joint.Id );
            if (Joints == null)
            {
                throw new Exception("Joints already initialized");
            }
            
        }
        OnPropertyChanged(nameof(Joints));

        _ = Task.Run( MonitoringjointValues);
    }

    public class JointItem : ObservableObject
    {
        public RobotItem Robot { get; set; }

        public int Id { get; set; }
        public string name { get; set; }
       

        private float _value;
        public float Value
        {
            get => _value;
            set
            {
                if (Value != value) 
                {
                    _value = value;
                    Robot.VRep.UpdateJointValue(Id, value);
                    OnPropertyChanged(nameof(UiValue));
                }
            }
        }

        public float UiValue
        {
            get => Value;
            set
            { 
                bool monitoringActive = Robot._monitoringActive;
                if (monitoringActive == true)
                {
                    Robot.VRep.SimSetJointPosition(Id, value);
                    OnPropertyChanged(nameof(UiValue));
                }
            }
        }


    }



    internal void Disconnect()
    {
        StopMonitoring();
        Joints?.Clear();
        Joints = null;
        OnPropertyChanged(nameof(Joints));
    }

   

    
    public async Task MonitoringjointValues()
    {
        var timer = new PeriodicTimer(TimeSpan.FromSeconds(0.05));
        while (_monitoringActive == true )
        {
            var jointsCopy = Joints.ToList();
            foreach (var joint in jointsCopy)
            {
                var newValue = VRep.SimStartJointPosition(joint.Id);
                // Atualiza a propriedade Value de JointItem
                joint.Value = newValue;


            }
            await Task.Delay(100);
        }
    }

    public void StopMonitoring()
    {
        var monitoring = _monitoringActive;
       _monitoringActive = false;
    }
}



    


