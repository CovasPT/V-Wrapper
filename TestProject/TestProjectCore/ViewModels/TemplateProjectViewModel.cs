using Codon.UIModel.Input;
using Common.ViewModels;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestProjectCore.Interfaces;

namespace TestProjectCore.ViewModels
{
    public class TestProjectViewModel : AsyncViewModelBase, ITestProjectViewModel
    {
        // This creates a string field that stores the value “This is a property”
        private string _property = "This is a Property";

        // This creates a string property that allows access to the _property field
        public string Property
        {
            // Gets the value in field _property
            get => _property;
            // Sets new Value to field _property
            set
            {
                // Applies new provided value to _property field
                _property = value;
                // Send signal for UI Interface to update Property
                OnPropertyChanged(nameof(Property));
            }
        }

        public async override Task<bool> Start() => await Task.Run(() => true);

        public async override Task<bool> Stop() => await Task.Run(() => true);
    }
}
