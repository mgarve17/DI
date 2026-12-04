using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System;
using ProyectoComponentes.Componentes;

namespace ProyectoComponentes
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            tarjeta2.Titulo = "Clientes";
            tarjeta2.Descripcion = "Consultar los clientes registrados";
            tarjeta2.TextoBoton = "Ver clientes";

            tarjeta2.HabilitarAccion(false);
            
            tarjeta1.AccionPulsada += Tarjeta_AccionPulsada;
        }

        private void Tarjeta_AccionPulsada(object? sender, EventArgs e)
        {
            if(sender is TarjetaInfo info)

            {
              MessageBox.Show($"Has pulsado: {tarjeta1.Titulo}");
            }
        }
    }
}