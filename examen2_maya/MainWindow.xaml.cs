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

namespace examen2_maya
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public List<Solicitud> solicitudes = new List<Solicitud>();
        public string prioridad { get; set; } = "0";//luego truncarlo a 10 si supera ese numero
        public MainWindow()
        {
            InitializeComponent();
            lvSolicitudes.ItemsSource = solicitudes;//asociar listview a la coleccion
        }

        //registrar solicitud si estan los campos llenos
        private void btnRegistrar_Click(object sender, RoutedEventArgs e)
        {
            if(string.IsNullOrWhiteSpace(txtSolicitante.Text))
            {
                MessageBox.Show("Por favor, ingrese el nombre del solicitante.", "Campo requerido",MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if(string.IsNullOrWhiteSpace(cbMaterial.Text))
            {
                MessageBox.Show("Por favor, seleccione un material.", "Campo requerido", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if(!int.TryParse(txtCantidad.Text, out int cantidad) || cantidad <= 0)
            {
                MessageBox.Show("Por favor, ingrese una cantidad válida.","Campo requerido", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Solicitud solicitud = new Solicitud
            {
                Solicitante = txtSolicitante.Text,
                Material = cbMaterial.Text,
                Cantidad = cantidad,
                Urgente = chkUrgente.IsChecked == true,
                Estado = "Pendiente"
            };

            solicitudes.Add(solicitud);
            lvSolicitudes.Items.Refresh();
        }

        private void btnRevisar_Click(object sender, RoutedEventArgs e)
        {
            if(lvSolicitudes.SelectedItem is Solicitud solicitud)
            {
                VentanaRevision ventana = new VentanaRevision(solicitud);
                ventana.Show();
            } else
            {
                MessageBox.Show("Seleccione una solicitud","Aviso",MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}