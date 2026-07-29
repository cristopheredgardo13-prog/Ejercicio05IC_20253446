namespace Ejercicio05IC_20253446;

public partial class NewPage1 : ContentPage
{
	public NewPage1()
	{
		InitializeComponent();
	}

    private void Button_Clicked(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(entryBase.Text) &&
            !string.IsNullOrEmpty(entryAltura.Text))
        {
            double baseRect = Convert.ToDouble(entryBase.Text);
            double altura = Convert.ToDouble(entryAltura.Text);

            double perimetro = 2 * (baseRect + altura);
            double superficie = baseRect * altura;

            entryPerimetro.Text = perimetro.ToString();
            entrySuperficie.Text = superficie.ToString();
        }
        else
        {
            DisplayAlert("Error", "Ingrese la base y la altura.", "OK");
        }
    }
}