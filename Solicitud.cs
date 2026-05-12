using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trabajo_Parial_FUSI.Entities
{
    public class Solicitud
    {
        public DateTime Fecha_Inicio { get; set; }
        public DateTime Fecha_Final { get; set; }
        public string EstadoSolicitud { get; set; }
        public Vehiculo Vehiculo { get; set; } 
        public Ubicacion Ubicacion { get; set; }

        public double Precio { get; set; }

        public Solicitud()
        {
            
        }

        public Solicitud(DateTime fecha_inicio, DateTime fecha_final, string estadosolicitud, Vehiculo vehiculo, Ubicacion ubicacion, double precio)
        {
            Fecha_Inicio= fecha_inicio;
            Fecha_Final= fecha_final;   
            EstadoSolicitud= estadosolicitud;
            Vehiculo = vehiculo;
            Ubicacion = ubicacion;

            Precio=precio;
        }
    }
}
