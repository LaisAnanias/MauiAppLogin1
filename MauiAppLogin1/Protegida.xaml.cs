
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.Marshalling;

namespace MauiAppLogin1;

public partial class Protegida : ContentPage
{
	public Protegida()
	{
        InitializeComponent();

        string? usuario_logado = null;

        Task.Run(async () =>
        {
            usuario_logado = await SecureStorage.Default.GetAsync("usuario_logado");
            lbl_boasvindas.Text = $"Bem-vindo (a) {usuario_logado}";
        });
	}

    private async void Button_Clicked(object sender, EventArgs e)



    {
        bool confirmação = await DisplayAlert("Tem certeza?", "Sair do app", "Sim", "Não");

        if (confirmação)
        {
            SecureStorage.Default.Remove("usuario_logado");
            App.Current.MainPage = new NewPage1();
        }


    }
}