using System;
using System.Collections.Generic;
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

namespace ProyectoComponentes.Componentes
{
    /// <summary>
    /// Lógica de interacción para TarjetaInfo.xaml
    /// </summary>
    public partial class TarjetaInfo : UserControl
    {
        public event EventHandler? AccionPulsada;
        public string Titulo
        {
            get { return txtTitulo.Text; }
            set { txtTitulo.Text = value; }
        }

        public string Descripcion
        {
            get { return txtDescripcion.Text; }
            set { txtDescripcion.Text = value; }
        }

        public string TextoBoton
        {
            get { return btnAccion.Content?.ToString() ?? ""; }
            set { btnAccion.Content = value; }
        }

        //Botón de acción habilitado o deshabilitado
        public void HabilitarAccion(bool habilitado) { 
        
            btnAccion.IsEnabled = habilitado;
        }
        public TarjetaInfo()
        {
            InitializeComponent();
            
        }

        private void btnAccion_Click(object sender, RoutedEventArgs e)
        {
            AccionPulsada?.Invoke(this, EventArgs.Empty);
        }

    }
}
