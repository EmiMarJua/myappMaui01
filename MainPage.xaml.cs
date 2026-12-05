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

    private void OnSaludar(object sender, EventArgs e)
    {
        
        string nombre = txtNombre.Text;

        if(string.IsNullOrWhiteSpace(nombre))
        {
            Display = "ERROR, Por favor ingrese su nombre";
        }
        else
        {
            lblSaludo.Text = $"Hola, {nombre}!";
            Display = "";
        }


    }
    
    
    
}
