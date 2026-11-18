using System;
using System.Collections.Generic;
using System.Text;

namespace examen2_maya
{
    public class Solicitud
    {
        public string Solicitante { get; set; }= "";
        public string Material { get; set; }= "";

        public int Cantidad { get; set; }= 0;

        public Boolean Urgente { get; set; }= false;

        public string Estado { get; set; }= "";

        public string mostrarUrgente => Urgente ? "Sí" : "No";
    }
}
