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
    /// Lógica de interacción para TarjetaLibro.xaml
    /// </summary>
    public partial class TarjetaLibro : UserControl
    {
        private bool _disponible = true;
        public string Titulo
        {
            get { return txtTituloLibro.Text; }
            set { txtTituloLibro.Text = value; }
        }

        public string Autor {

            get { return txtAutor.Text; }
            set { txtAutor.Text = value; }
        }

     
        public bool Disponible {

            get {

                return _disponible;
            }
            set {

                _disponible = value;

                if (_disponible)
                {

                    txtEstado.Text = "Disponible";
                    txtEstado.Foreground = Brushes.Green;
                }
                else {

                    txtEstado.Text = "No disponible";
                    txtEstado.Foreground = Brushes.Red;
                }
            }
        }
        public TarjetaLibro()
        {
            InitializeComponent();
        }
    }
}
