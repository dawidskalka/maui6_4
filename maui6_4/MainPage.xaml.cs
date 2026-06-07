using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace maui6_4;


public partial class MainPage : ContentPage, INotifyPropertyChanged
{
    private double _waga;
    private double _wzrost;

    public double Waga
    {
        get => _waga;
        set
        {
            if (_waga != value)
            {
                _waga = value;
                OnPropertyChanged();

                OnPropertyChanged(nameof(Bmi));
                OnPropertyChanged(nameof(InterpretacjaBMI));
            }
        }
    }

    public double Wzrost
    {
        get => _wzrost;
        set
        {
            if (_wzrost != value)
            {
                _wzrost = value;
                OnPropertyChanged();

                OnPropertyChanged(nameof(Bmi));
                OnPropertyChanged(nameof(InterpretacjaBMI));
            }
        }
    }

    public double Bmi
    {
        get
        {
            if (Wzrost <= 0 || Waga <= 0)
                return 0;

            double wzrostWMetrach = Wzrost / 100.0;
            return Waga / (wzrostWMetrach * wzrostWMetrach);
        }
    }

    public string InterpretacjaBMI
    {
        get
        {
            double wynikBmi = Bmi;

            if (wynikBmi == 0)
                return "Wpisz poprawne dane";
            if (wynikBmi < 18.5)
                return "Niedowaga";
            if (wynikBmi <= 24.9)
                return "Waga prawidłowa";
            if (wynikBmi <= 29.9)
                return "Nadwaga";

            return "Otyłość";
        }
    }

    public MainPage()
    {
        InitializeComponent();

        this.BindingContext = this;
    }

    public event PropertyChangedEventHandler PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}