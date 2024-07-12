using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using TestProject.ViewModels;

namespace TestProject
{

    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Common.Application
    {
        protected override void Application_Startup(JObject settings)
        {
            var viewModel = new TestProjectViewModel();
            _ = viewModel.Start();
            var window = new MainWindow(viewModel);
            window.Show();
        }
    }
}
