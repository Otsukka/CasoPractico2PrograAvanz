using CasoPractico1.Abstracciones.AccesoADatos.Reserva.EliminarReserva;
using CasoPractico1.Abstracciones.Excepciones;
using CasoPractico1.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CasoPractico1.AccesoADatos.Reserva.EliminarReserva
{
    public class EliminarReservaAD : IEliminarReservaAD
    {
        private Contexto _elContexto;

        public EliminarReservaAD()
        {
            _elContexto = new Contexto();
        }

        public int Eliminar(int idDeLaReservaAEliminar)
        {
            try
            {
                ReservaAdministrativaAD laReservaEnBaseDeDatos = _elContexto.Reservacione
                    .Where(reservaABuscar => reservaABuscar.Id == idDeLaReservaAEliminar)
                    .FirstOrDefault();

                if (laReservaEnBaseDeDatos == null)
                {
                    return 0;
                }

                _elContexto.Reservacione.Remove(laReservaEnBaseDeDatos);
                return _elContexto.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new ExcepcionDeAplicacion("No se pudo eliminar la reserva. Intente nuevamente.", ex);
            }
        }
    }
}
