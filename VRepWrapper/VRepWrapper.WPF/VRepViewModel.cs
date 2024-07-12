
using CommunityToolkit.Mvvm.Input;
using System;
using System.IO.Packaging;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Telerik.Windows.Controls;
using VRepWrapper.Core;

namespace VRepWrapper.WPF;

public class VRepViewModel : Core.VRepViewModel
{
    private string _showText = "Connect";
    public string ShowText
    {
        get => _showText;
        set
        {
            _showText = value;
            OnPropertyChanged(nameof(ShowText));
        }
    }

    public override bool IsConnected
    {
        get => base.IsConnected;
        protected set
        {
            base.IsConnected = value;
            ShowText = base.IsConnected ? "Disconnect" : "Connect";
        }
    }


    public ICommand ConnectCommand { get; }
    public ICommand SendCommand { get; }

    public ICommand GetId {  get; }

    public ICommand Move {  get; }
    public ICommand Reset { get; }
    public VRepViewModel()
    {
        
        ConnectCommand = new RelayCommand(() =>
        {
            if (IsConnected is true)
            {
                _ = Disconnect();
                 
            }
            else
            {
                _ = Connect();

            }
        })
        {
            
        };

        SendCommand = new RelayCommand(() =>
        {
            if (IsConnected && ConsoleMessage != null)
            {
                string messagetosend = ConsoleMessage;
                SimMessage(messagetosend);
            }
        });

        Reset = new RelayCommand( ()   =>
        {
            foreach (var robot in Robots)
            {
                foreach (var joint in robot.Joints)
                {
                    SimSetJointPosition(joint.Id, 0);
                }

            }
        });

    }


    public override async Task<int> Connect()
    {
        var result = await base.Connect();
        if (result is -1)
            MessageBox.Show("Failed to Connect", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        return result;
    }
    public override void ShowInfo(string v) => MessageBox.Show(v, "Info", MessageBoxButton.OK, MessageBoxImage.Information);
}
