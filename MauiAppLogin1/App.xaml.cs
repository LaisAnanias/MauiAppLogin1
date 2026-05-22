using Microsoft.Extensions.DependencyInjection;

namespace MauiAppLogin1
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            string? usuario_logado = null;

            Task.Run(async () =>
            {
                usuario_logado = await SecureStorage.Default.GetAsync("usuario_logado");

                if(usuario_logado == null)
                {
                    MainPage = new NewPage1();

                } else
                {
                    MainPage = new Protegida();

                }
                
            });


            MainPage = new NewPage1();
        }

        protected override Window CreateWindow(IActivationState activationState)
        {
            var window = base.CreateWindow(activationState);

            window.Width = 400;
            window.Height = 600;

            return window;
        }


        
}
}