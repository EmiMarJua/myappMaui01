using System.Globalization;
using System.Windows.Input;
namespace MauiApp01;

public partial class MainPage : ContentPage
{

	public MainPage()
	{
		InitializeComponent();
        
	}

    void OnOrdenar(object sender, EventArgs e)
    {
        string tam = "Mediana";
        int total = 120;
        if (rdbChica.IsChecked)
        {
            tam = "Chica";
            total = 80;
        }
        else if(rdbMediana.IsChecked)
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

        total+=extras.Count*10;

        lblResumen.Text=$"Orden: {tam} con  {string.Join(" , " , extras)}  " ;

    }

}
