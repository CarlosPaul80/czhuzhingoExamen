namespace czhuzhingoExamen
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        // Este método define qué ventana se crea al abrir la app
        protected override Window CreateWindow(IActivationState? activationState)
        {
            // Creamos una NavigationPage para que funcionen los botones de "atrás" 
            // y las transiciones entre ventanas (PushAsync).
            return new Window(new NavigationPage(new Login()));
        }
    }
}