using Microsoft.Maui.Controls;
using System;

namespace czhuzhingoExamen
{
    public partial class Login : ContentPage
    {
        // Matriz 2x2 exigida
        string[,] credenciales = new string[2, 2] {
            { "estudiante", "moviles" },
            { "suda", "2025" }
        };

        public Login()
        {
            InitializeComponent();
        }

        private async void BtnIniciar_Clicked(object? sender, EventArgs e)
        {
            string u = txtUsuario.Text;
            string p = txtClave.Text;

            for (int i = 0; i < 2; i++)
            {
                if (credenciales[i, 0] == u && credenciales[i, 1] == p)
                {
                    // Abre la ventana Registro y le pasa el usuario
                    await Navigation.PushAsync(new Registro(u));
                    return;
                }
            }

            await DisplayAlert("Error", "Dato incorrecto", "OK");
        }
    }
}