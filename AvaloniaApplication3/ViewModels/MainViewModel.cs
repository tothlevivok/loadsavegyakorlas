using System;
using System.Collections.ObjectModel;
using AvaloniaApplication3.Model;
using CommunityToolkit.Mvvm.Input;

namespace AvaloniaApplication3.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private MainModel _model;

    private string _nameInput;
    private string _emailInput;
    private string _ageInput;
    private string _genderInput;
    private string _colorInput;

    public string NameInput
    {
        get { return _nameInput; }
        set { 
            if(_nameInput != value)
            {
                _nameInput = value;
                OnPropertyChanged();
            }
        }
    }

    public string EmailInput
    {
        get { return _emailInput; }
        set
        {
            if (_emailInput != value)
            {
                _emailInput = value;
                OnPropertyChanged();
            }
        }
    }


    public string AgeInput
    {
        get { return _ageInput; }
        set
        {
            if (_ageInput != value)
            {
                _ageInput = value;
                OnPropertyChanged();
            }
        }
    }

    public string GenderInput
    {
        get { return _genderInput; }
        set
        {
            if (_genderInput != value)
            {
                _genderInput = value;
                OnPropertyChanged();
            }
        }
    }

    public string FavouriteColorInput
    {
        get { return _colorInput; }
        set
        {
            if (_colorInput != value)
            {
                _colorInput = value;
                OnPropertyChanged();
            }
        }
    }

    public ObservableCollection<Person> People { get; set; }

    public RelayCommand SaveCommand { get; set; }
    public RelayCommand LoadCommand { get; set; }

    public event EventHandler SaveEvent;
    public event EventHandler LoadEvent;

    public MainViewModel(MainModel model)
    {
        _model = model;

        _model.PersonAdded += (s, e) =>
        {
            NameInput = e.person.Name;
            EmailInput = e.person.Email;
            AgeInput = e.person.Age.ToString();
            GenderInput = e.person.Gender;
            FavouriteColorInput = e.person.FavouriteColor;
        };

        SaveCommand = new RelayCommand(() => { loadPerson(); SaveEvent.Invoke(this, EventArgs.Empty); });
        LoadCommand = new RelayCommand(() => { LoadEvent.Invoke(this, EventArgs.Empty); });
    }

    public void loadPerson()
    {
        _model.person = new Person(NameInput, EmailInput, int.Parse(AgeInput), GenderInput, FavouriteColorInput);
    }
}
