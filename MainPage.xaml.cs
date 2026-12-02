using System.Globalization;
using System.Windows.Input;
namespace MauiApp01;

public partial class MainPage : ContentPage
{
    private string _display= "";

	public MainPage()
	{
		InitializeComponent();

        BindingContext = this;
	}

    public string Display
    {
        get => _display;
        private set { if (_display != value) { _display = value; OnPropertyChanged(); } }
    }

    

    
}
