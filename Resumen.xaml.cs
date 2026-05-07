using Microsoft.Maui.Controls;

namespace czhuzhingoExamen
{
    public partial class Resumen : ContentPage
    {
        public Resumen(string user, string nom, string ape, string edad, string fec, string ciu, string pais, double monto, double cuota, double total)
        {
            InitializeComponent();
            lblUsuario.Text = "Usuario conectado: " + user;
            lblNombre.Text = nom;
            lblApellido.Text = ape;
            lblEdad.Text = edad;
            lblFecha.Text = fec;
            lblCiudad.Text = ciu;
            lblPais.Text = pais;
            lblMonto.Text = monto.ToString();
            lblCuota.Text = cuota.ToString();
            lblTotal.Text = total.ToString();
        }
    }
}