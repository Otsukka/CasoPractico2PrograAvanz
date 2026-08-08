using CasoPractico1.Abstracciones.Excepciones;
using CasoPractico1.Abstracciones.LogicaDeNegocios.Habitaciones.ListadoHabitacion;
using CasoPractico1.Abstracciones.LogicaDeNegocios.Reserva.AgregarReserva;
using CasoPractico1.Abstracciones.LogicaDeNegocios.Reserva.EliminarReserva;
using CasoPractico1.Abstracciones.LogicaDeNegocios.Reserva.ListarReserva;
using CasoPractico1.Abstracciones.LogicaDeNegocios.Reserva.ListarReservaPorId;
using CasoPractico1.Abstracciones.ModelosParaUI.Habitaciones;
using CasoPractico1.Abstracciones.Seguridad;
using CasoPractico1.LogicaDeNegocio.Reserva.AgregarReserva;
using CasoPractico1.LogicaDeNegocio.Reserva.EliminarReserva;
using CasoPractico1.LogicaDeNegocio.Reserva.ListarReserva;
using CasoPractico1.LogicaDeNegocio.Reserva.ListarReservaPorId;
using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace CasoPractico1.Controllers
{
    [Authorize(Roles = RolesDeUsuario.Administrador + "," + RolesDeUsuario.Cliente)]
    public class ReservaController : Controller
    {
        private readonly IListarReservaLN _obtenerLaListaDeReservasLN;

        private readonly IListarReservaPorIdLN _obtenerLalistaReservaPorIdLN;
        private readonly IAgregarReservaLN _AgregarReservaLN;
        private readonly IEliminarReservaLN _eliminarReservaLN;


        public ReservaController()
        {
            _obtenerLaListaDeReservasLN = new ListarReservaLN();
            _obtenerLalistaReservaPorIdLN = new ListarReservaPorIdLN();
            _AgregarReservaLN = new AgregarReservaLN();
            _eliminarReservaLN = new EliminarReservaLN();
        }
        // GET: Reserva
        public ActionResult Index()
        {
            try
            {
                List<HabitacionesDto> laListaDeHabitaciones = _obtenerLaListaDeReservasLN.Obtener();
                return View(laListaDeHabitaciones);
            }
            catch (ExcepcionDeAplicacion ex)
            {
                TempData["Mensaje"] = ex.Message;
                return View(new List<HabitacionesDto>());
            }
            catch (Exception ex)
            {
                TempData["Mensaje"] = "Ocurrió un error inesperado al cargar las habitaciones disponibles.";
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return View(new List<HabitacionesDto>());
            }
        }

        // GET: Reserva/Details/5
        public ActionResult Details(int idDeLaReservaABuscar)
        {
            try
            {
                var laReservaEnBaseDeDatos = _obtenerLalistaReservaPorIdLN.Obtener(idDeLaReservaABuscar);

                if (laReservaEnBaseDeDatos == null)
                {
                    TempData["Mensaje"] = "Estimado usuario, no se ha encontrado la reserva, favor realice una.";
                    return RedirectToAction("Index");
                }

                return View(laReservaEnBaseDeDatos);
            }
            catch (ExcepcionDeAplicacion ex)
            {
                TempData["Mensaje"] = ex.Message;
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Mensaje"] = "Ocurrió un error inesperado al consultar la reserva.";
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return RedirectToAction("Index");
            }
        }

        // GET: Reserva/BuscarParcial?idDeLaReservaABuscar=5
        [HttpGet]
        public ActionResult BuscarParcial(int idDeLaReservaABuscar)
        {
            try
            {
                var laReservaEnBaseDeDatos = _obtenerLalistaReservaPorIdLN.Obtener(idDeLaReservaABuscar);

                if (laReservaEnBaseDeDatos == null)
                {
                    return new HttpStatusCodeResult(HttpStatusCode.NotFound);
                }

                return PartialView("_DetalleReserva", laReservaEnBaseDeDatos);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return new HttpStatusCodeResult(HttpStatusCode.InternalServerError);
            }
        }


        // GET: Reserva/Create
        public ActionResult Create(int id_habitacion , decimal p_costoreserva , decimal p_costolimpieza)
        {
            var modelo = new ReservaAdministrativaDto
            {
                IdHabitacion = id_habitacion,
                CostoDeReserva = p_costoreserva,
                CostoDeLimpieza = p_costolimpieza

            };

            return View(modelo);
        }

        // POST: Reserva/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(ReservaAdministrativaDto laReservaParaGuardar)
        {
            if (!ModelState.IsValid)
            {
                return View(laReservaParaGuardar);
            }

            try
            {
                int nuevoIdDeReserva = await _AgregarReservaLN.Agregar(laReservaParaGuardar, laReservaParaGuardar.IdHabitacion);

                if (nuevoIdDeReserva > 0)
                {
                    TempData["Mensaje"] = "La reserva se guardó correctamente.";
                    return RedirectToAction("Details", new { idDeLaReservaABuscar = nuevoIdDeReserva });
                }

                ViewBag.Mensaje = "No se pudo guardar la reserva.";
                return View(laReservaParaGuardar);
            }
            catch (ExcepcionDeAplicacion ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View(laReservaParaGuardar);
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = "Ocurrió un error inesperado al guardar la reserva. Intente nuevamente.";
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return View(laReservaParaGuardar);
            }
        }

        // GET: Reserva/Delete/5
        [Authorize(Roles = RolesDeUsuario.Administrador)]
        public ActionResult Delete(int idDeLaReservaABuscar)
        {
            try
            {
                var laReservaEnBaseDeDatos = _obtenerLalistaReservaPorIdLN.Obtener(idDeLaReservaABuscar);
                if (laReservaEnBaseDeDatos == null)
                {
                    TempData["Mensaje"] = "No se encontró la reserva solicitada.";
                    return RedirectToAction("Index");
                }
                ViewBag.IdDeLaReserva = idDeLaReservaABuscar;
                return View(laReservaEnBaseDeDatos);
            }
            catch (ExcepcionDeAplicacion ex)
            {
                TempData["Mensaje"] = ex.Message;
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Mensaje"] = "Ocurrió un error inesperado al consultar la reserva.";
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return RedirectToAction("Index");
            }
        }

        // POST: Reserva/Delete/5
        [HttpPost]
        [ActionName("Delete")]
        [Authorize(Roles = RolesDeUsuario.Administrador)]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmado(int idDeLaReservaABuscar)
        {
            try
            {
                int idDeLaHabitacion = _obtenerLalistaReservaPorIdLN.Obtener(idDeLaReservaABuscar)?.id ?? 0;
                int cantidadDeFilasAfectadas = _eliminarReservaLN.Eliminar(idDeLaReservaABuscar);

                TempData["Mensaje"] = cantidadDeFilasAfectadas > 0
                    ? "La reserva se eliminó correctamente."
                    : "No se encontró la reserva a eliminar.";

                if (idDeLaHabitacion > 0)
                {
                    return RedirectToAction("Details", "Habitaciones", new { Id_Habitacion = idDeLaHabitacion });
                }
                return RedirectToAction("Index");
            }
            catch (ExcepcionDeAplicacion ex)
            {
                TempData["Mensaje"] = ex.Message;
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Mensaje"] = "Ocurrió un error inesperado al eliminar la reserva. Intente nuevamente.";
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return RedirectToAction("Index");
            }
        }
    }
}
