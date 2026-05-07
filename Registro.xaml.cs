using Microsoft.Maui.Controls;
using System;

namespace czhuzhingoExamen
{
    public partial class Registro : ContentPage
    {
        string usuarioLogueado;
        double pagoMensualCalculado = 0;

        public Registro(string usuario)
        {
            InitializeComponent();
            usuarioLogueado = usuario;
            lblUsuario.Text = "Usuario conectado: " + usuario;
        }

        private void BtnCalcular_Clicked(object? sender, EventArgs e)
        {
            double costoTotal = 1500;
            double montoInicial = Convert.ToDouble(txtMonto.Text);

            // Lógica: Resto dividido para 4 cuotas + 4% del costo total (1500 * 0.04 = 60)
            double resto = costoTotal - montoInicial;
            pagoMensualCalculado = (resto / 4) + 60;

            txtPagoMensual.Text = pagoMensualCalculado.ToString();
        }

        private async void BtnResumen_Clicked(object? sender, EventArgs e)
        {
            // Pasa todos los datos brutos a la siguiente ventana
            string fecha = string.Format("{0:dd/MM/yyyy}", dpFecha.Date);
            string pais = pkPais.SelectedItem?.ToString() ?? "No seleccionado";
            string ciudad = pkCiudad.SelectedItem?.ToString() ?? "No seleccionada";
            double montoInicial = Convert.ToDouble(txtMonto.Text);
            double pagoTotal = montoInicial + (pagoMensualCalculado * 4);

            await Navigation.PushAsync(new Resumen(
                usuarioLogueado, txtNombre.Text, txtApellido.Text, txtEdad.Text,
                fecha, ciudad, pais, montoInicial, pagoMensualCalculado, pagoTotal
            ));
        }
    }
}