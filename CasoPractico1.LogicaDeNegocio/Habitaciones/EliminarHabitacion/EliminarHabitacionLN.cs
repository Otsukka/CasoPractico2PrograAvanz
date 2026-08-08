using CasoPractico1.Abstracciones.AccesoADatos.Habitaciones.EliminarHabitacion;
using CasoPractico1.Abstracciones.LogicaDeNegocios.Habitaciones.EliminarHabitacion;
using CasoPractico1.AccesoADatos.Habitaciones.EliminarHabitacion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CasoPractico1.LogicaDeNegocio.Habitaciones.EliminarHabitacion
{
    public class EliminarHabitacionLN : IEliminarHabitacionLN
    {
        private readonly IEliminarHabitacion _eliminarHabitacionAD;

        public EliminarHabitacionLN()
        {
            _eliminarHabitacionAD = new EliminarHabitacionAD();
        }

        public int Eliminar(int idDeLaHabitacionAEliminar)
        {
            return _eliminarHabitacionAD.Eliminar(idDeLaHabitacionAEliminar);
        }
    }
}
