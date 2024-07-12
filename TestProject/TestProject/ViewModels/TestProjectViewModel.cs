using Codon.UIModel.Input;
using Common.ViewModels;
using System.Collections.ObjectModel;

namespace TestProject.ViewModels
{
    public class TestProjectViewModel : TemplateProjectWPF.ViewModels.TestProjectViewModel
    {
        //Isto cria uma string que armazena o valor "Isto é uma propriedade"
        private string _property = "Isto é uma propriedade";

        // Isto cria uma propriedade de string que tem acesso ao campo _property
        public string Property
        {
            //Vai buscar o valor no campo _property
            get => _property;
            //Insere o novo valor no campo _property
            set

            {
                //Aplica o novo valor ao campo _property
                _property = value;
                //Envia um sinal para a interface do Utilizador a dizer que foi atualizada a propriedade
                OnPropertyChanged(nameof(Property));
            }
        }

        private bool _checkbox;
        public bool Checkbox
        {
            get => _checkbox;
            set
            {
                _checkbox = value;
                OnPropertyChanged(nameof(Checkbox));
            }

        }
        private int _numberofpresses;

        public int Numberofpresses
        {
            get => _numberofpresses;
            set
            {
                _numberofpresses = value;
                OnPropertyChanged(nameof(Numberofpresses));
            }
        }

        private ActionCommand _buttonPressComand;
        public ActionCommand ButtonPressComand => _buttonPressComand ??= new ActionCommand((p) => ButtonPressMethod());


        private void ButtonPressMethod()
        {
            Numberofpresses++;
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

        public class ClassItem: ViewModelBase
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
        public ObservableCollection<ClassItem> ClassItems { get; } = new ObservableCollection<ClassItem>()
        {
            new ClassItem() { ClassProperty = "Test 01", AnotherClassProperty = "Not Seen 01" },
            new ClassItem() { ClassProperty = "Test 02", AnotherClassProperty = "Not Seen 02" },
            new ClassItem() { ClassProperty = "Test 03", AnotherClassProperty = "Not Seen 03" },
            new ClassItem() { ClassProperty = "Test 04", AnotherClassProperty = "Not Seen 04" },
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
        //1
        int vidas;
        int moedas;
        string nome;
        float energia;
        //2
        int valor1 = 10;
        int valor2 = 20;
        int result;
        public void Tentativa()
        {
            result = valor1 + valor2;
        }

    }
}


