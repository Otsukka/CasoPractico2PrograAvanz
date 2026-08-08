using CasoPractico1.Abstracciones.AccesoADatos.Reserva.EliminarReserva;
using CasoPractico1.Abstracciones.LogicaDeNegocios.Reserva.EliminarReserva;
using CasoPractico1.AccesoADatos.Reserva.EliminarReserva;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CasoPractico1.LogicaDeNegocio.Reserva.EliminarReserva
{
    public class EliminarReservaLN : IEliminarReservaLN
    {
        private readonly IEliminarReservaAD _eliminarReservaAD;

        public EliminarReservaLN()
        {
            _eliminarReservaAD = new EliminarReservaAD();
        }

        public int Eliminar(int idDeLaReservaAEliminar)
        {
            return _eliminarReservaAD.Eliminar(idDeLaReservaAEliminar);
        }
    }
}
