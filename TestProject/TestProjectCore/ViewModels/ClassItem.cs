namespace TestProjectCore.ViewModels
{
    using Common.Components;
    using Common.ViewModels;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    public class ClassItem : ViewModelBase
    {
        private string _classProperty;

        public string ClassProperty
        {
            get => _classProperty;
            set
            { 
                _classProperty = value;
                OnPropertyChanged(nameof(ClassProperty));
            }
        }

        private string _anotherClassProperty;

        public string AnotherClassProperty
        {
            get => _anotherClassProperty;
            set
            {
                _anotherClassProperty = value;
                OnPropertyChanged(nameof(AnotherClassProperty));
            }
        }
    }
}
