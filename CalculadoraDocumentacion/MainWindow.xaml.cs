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

namespace CalculadoraDocumentacion
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly CalculadoraEntradas calculadora = new(12m);

        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnCalcular_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(txtCantidad.Text, out int cantidad) ||
                !decimal.TryParse(txtDescuento.Text, out decimal descuento))
            {
                tbResultado.Text = "Introduce números válidos.";
                return;
            }

            try
            {
                decimal subtotal = calculadora.CalcularSubtotal(cantidad);

                decimal total = calculadora.CalcularPrecioFinal(
                    cantidad, descuento);

                tbResultado.Text =
                    $"Subtotal: {subtotal:N2} €  |  Total: {total:N2} €";
            }
            catch (ArgumentOutOfRangeException)
            {
                tbResultado.Text =
                    "La cantidad debe ser positiva y el descuento de 0 a 100 %.";
            }
        }
    }
}