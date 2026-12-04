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

namespace Biblioteca.Componentes
{
    /// <summary>
    /// Lógica de interacción para EncabezadoSeccion.xaml
    /// </summary>
    public partial class EncabezadoSeccion : UserControl
    {
        public string TituloSeccion {

            get { return txtTituloSeccion.Text; }
            set { txtTituloSeccion.Text = value; }

        }
        public EncabezadoSeccion()
        {
            InitializeComponent();
        }
    }
}
