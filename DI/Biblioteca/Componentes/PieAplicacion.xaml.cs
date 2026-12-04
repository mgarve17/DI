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
    /// Lógica de interacción para PieAplicacion.xaml
    /// </summary>
    public partial class PieAplicacion : UserControl
    {
        public string TextoPie {
            get { return txtPie.Text; }
            set { txtPie.Text = value; }
        }

        public String Version
        {
            get { return txtVersion.Text; }
            set { txtVersion.Text = value; }
        }
        public PieAplicacion()
        {
            InitializeComponent();
        }
    }
}
