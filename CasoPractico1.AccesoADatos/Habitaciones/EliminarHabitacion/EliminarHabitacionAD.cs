using CasoPractico1.Abstracciones.AccesoADatos.Habitaciones.EliminarHabitacion;
using CasoPractico1.Abstracciones.Excepciones;
using CasoPractico1.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CasoPractico1.AccesoADatos.Habitaciones.EliminarHabitacion
{
    public class EliminarHabitacionAD : IEliminarHabitacion
    {
        private Contexto _elContexto;

        public EliminarHabitacionAD()
        {
            _elContexto = new Contexto();
        }

        public int Eliminar(int idDeLaHabitacionAEliminar)
        {
            try
            {
                HabitacionesAD laHabitacionEnBaseDeDatos = _elContexto.Habitacione
                    .Where(habitacionABuscar => habitacionABuscar.id == idDeLaHabitacionAEliminar)
                    .FirstOrDefault();

                if (laHabitacionEnBaseDeDatos == null)
                {
                    return 0;
                }

                laHabitacionEnBaseDeDatos.estado = false;
                laHabitacionEnBaseDeDatos.fechaDeModificacion = DateTime.UtcNow;

                return _elContexto.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new ExcepcionDeAplicacion("No se pudo eliminar la habitación. Intente nuevamente.", ex);
            }
        }
    }
}
