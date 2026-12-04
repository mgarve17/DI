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
    /// Lógica de interacción para CabeceraAplicacion.xaml
    /// </summary>
    public partial class CabeceraAplicacion : UserControl
    {
        public string Titulo {

            get { return txtTitulo.Text; }
            set { txtTitulo.Text = value; }
        }

        public string Subtitulo {

            get { return txtSubtitulo.Text; }
            set { txtSubtitulo.Text = value; }
        }
        public CabeceraAplicacion()
        {
            InitializeComponent();
        }
    }
}
