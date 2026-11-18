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
using System.Windows.Shapes;

namespace examen2_maya
{
    /// <summary>
    /// Lógica de interacción para VentanaRevision.xaml
    /// </summary>
    public partial class VentanaRevision : Window
    {
        public VentanaRevision(Solicitud solicitud)//rcoger solicitud enviada desde main window
           
        {
            InitializeComponent();
            txtSolicitante.Text = solicitud.Solicitante;
            txtMaterial.Text = solicitud.Material;
            txtCantidad.Text = solicitud.Cantidad.ToString();
            chkUrgente.IsChecked = solicitud.Urgente;
            txtEstado.Text = solicitud.Estado;

        }

        private void btnAceptar_Click(object sender, RoutedEventArgs e)
        {
            if(cbResultado.SelectedIndex == -1)
            {
               MessageBox.Show("Por favor, seleccione un resultado de revisión.", "Campo requerido", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

           string resultado = (cbResultado.SelectedItem as ComboBoxItem).Content.ToString()?? "" ;

            if (chkUrgente.IsChecked==true) {//sumar dos si la prioridad está marcada como urgente
            
                sldPrioridad.Value += 2;
            }

            //truncar a 10 si supera ese numero
            if (sldPrioridad.Value > 10)
            {
                sldPrioridad.Value = 10;
            }

            if(string.IsNullOrEmpty(txtObservaciones.Text))
            {
                MessageBox.Show("Por favor, ingrese observaciones.", "Campo requerido", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

        }



        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("¿Está seguro de que desea cancelar la revisión?", "Confirmar cancelación", MessageBoxButton.YesNo, MessageBoxImage.Question);

            //cerrar ventana si se cancela
            if (result == MessageBoxResult.Yes)
            {

                this.Close();
            }
            else { //devolver solicitud a main window editada
               


                this.Close();

            }
                
        }

        private void txtObservaciones_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
}
