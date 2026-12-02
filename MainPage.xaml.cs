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

    private  void OnOrdenar(object sender, EventArgs e)
    {
        string tam = "";
        int total = 120;

        string nombre = txtNombre.Text;

        if (nombre == null)
        {
            Display = "ERROR: Por favor ingrese su nombre";
            return;
        }

        if (rdbChica.IsChecked == false && rdbMediana.IsChecked == false && rdbGrande.IsChecked == false)
        {
            Display = "ERROR: Por favor seleccione un tamaño de pizza";
            return;
        }
        if (chkJamon.IsChecked == false && chkChampi.IsChecked == false && chkPepperoni.IsChecked == false
            && chkAdobada.IsChecked == false && chkBirria.IsChecked == false && chkCalabaza.IsChecked == false)
        {
            Display = "ERROR: Por favor seleccione al menos un ingrediente";
            return;
        }

        if (rdbChica.IsChecked)
        {
            tam = "Chica";
            total = 80;
        }
        else if (rdbMediana.IsChecked)
        {
            tam = "Mediana";
            total = 150;
        }
        else
        {
            tam = "Grande";
            total = 200;
        }

        var extras = new List<string>();

        if (chkJamon.IsChecked)
            extras.Add("Jamon");
        if (chkChampi.IsChecked)
            extras.Add("Champiñon");
        if (chkPepperoni.IsChecked)
            extras.Add("Pepperoni");
        if(chkAdobada.IsChecked)
            extras.Add("Adobada");
        if(chkBirria.IsChecked)
            extras.Add("Birria");
        if(chkCalabaza.IsChecked)
            extras.Add("Calabaza");

        total+=extras.Count*10;

        int entrega = pckEntrega.SelectedIndex;

        if (pckEntrega.SelectedIndex == -1)
        {
            Display = "Seleccione el tipo de entrega";
            return;
        }

        if (  entrega == 1) total += 30;

        lblResumen.Text=$"Orden de: {nombre}  "; 
        lblResumen2.Text = $"Pizza:  {tam} con  {string.Join(" , " , extras)}  y su Total es: {total.ToString("C", CultureInfo.CreateSpecificCulture("es-MX"))}";

        if (Display == "ERROR: Seleccione el tipo de entrega" 
        || Display == "ERROR: Por favor ingrese su nombre" 
        || Display == "ERROR: Por favor seleccione un tamaño de pizza" 
        || Display == "ERROR: Por favor seleccione al menos un ingrediente")
        {
            Display = "";
        }
    
    }
     private  void OnBorrarSeleccion(object sender, EventArgs e)
    {
        lblResumen2.Text = string.Empty;
        pckEntrega.SelectedIndex = -1;
        Display = "";
        txtNombre.Text = string.Empty;
        rdbChica.IsChecked = false;
        rdbMediana.IsChecked = false;
        rdbGrande.IsChecked = false;
        chkJamon.IsChecked = false;
        chkChampi.IsChecked = false;
        chkPepperoni.IsChecked = false;
        chkCalabaza.IsChecked = false;
        chkBirria.IsChecked = false;
        chkAdobada.IsChecked = false;
        lblResumen.Text = string.Empty;
    }

}
