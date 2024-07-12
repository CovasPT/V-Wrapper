namespace TemplateProjectWPF.ViewModels
{
    using Codon.UIModel.Input;
    using Common.ViewModels;
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    public class TestProjectViewModel : TestProjectCore.ViewModels.TestProjectViewModel
    {
        private ActionCommand _buttonPressCommand;

        public ActionCommand ButtonPressCommand => _buttonPressCommand ??= new ActionCommand((p) => ButtonPressMethod());

        public int NumberOfPresses { get; private set; }

        private void ButtonPressMethod()
        {
            NumberOfPresses++;
            OnPropertyChanged(nameof(NumberOfPresses));
        }

        public ObservableCollection<string> StringItems { get; } = new ObservableCollection<string>()
        {
            "Test 01",
            "Test 02",
            "Test 03",
            "Test 04"
        };

        private string _selectedStringItem;

        public string SelectedStringItem
        {
            get => _selectedStringItem;
            set
            {
                _selectedStringItem = value;
                OnPropertyChanged(nameof(SelectedStringItem));
            }
        }
        public ObservableCollection<ClassItem> ClassItems { get; } = new ObservableCollection<ClassItem>()
        {
            new ClassItem(){ ClassProperty = "Test 01", AnotherClassProperty="Not Seen 01" },
            new ClassItem(){ ClassProperty = "Test 02", AnotherClassProperty="Not Seen 02" },
            new ClassItem(){ ClassProperty = "Test 03", AnotherClassProperty="Not Seen 03" },
            new ClassItem(){ ClassProperty = "Test 04", AnotherClassProperty="Not Seen 04" },
        };

        private ClassItem _selectedClassItem;

        public ClassItem SelectedClassItem
        {
            get => _selectedClassItem;
            set
            {
                _selectedClassItem = value;
                OnPropertyChanged(nameof(SelectedClassItem));
            }
        }




    }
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

