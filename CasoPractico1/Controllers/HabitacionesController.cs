using CasoPractico1.Abstracciones.Excepciones;
using CasoPractico1.Abstracciones.LogicaDeNegocios.Habitaciones.AgregarHabitacon;
using CasoPractico1.Abstracciones.LogicaDeNegocios.Habitaciones.EditarHabitacion;
using CasoPractico1.Abstracciones.LogicaDeNegocios.Habitaciones.EliminarHabitacion;
using CasoPractico1.Abstracciones.LogicaDeNegocios.Habitaciones.HabitacionPorId;
using CasoPractico1.Abstracciones.LogicaDeNegocios.Habitaciones.ListadoHabitacion;
using CasoPractico1.Abstracciones.LogicaDeNegocios.Habitaciones.ListarReservaPorHabitacion;
using CasoPractico1.Abstracciones.ModelosParaUI.Habitaciones;
using CasoPractico1.Abstracciones.Seguridad;
using CasoPractico1.LogicaDeNegocio.Habitaciones.AgregarHabitacion;
using CasoPractico1.LogicaDeNegocio.Habitaciones.EditarHabitacion;
using CasoPractico1.LogicaDeNegocio.Habitaciones.EliminarHabitacion;
using CasoPractico1.LogicaDeNegocio.Habitaciones.HabitacionPorId;
using CasoPractico1.LogicaDeNegocio.Habitaciones.ListadoHabitacion;
using CasoPractico1.LogicaDeNegocio.Habitaciones.ListarReservaPorHabitacion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace CasoPractico1.Controllers
{
    [Authorize(Roles = RolesDeUsuario.Administrador)]
    public class HabitacionesController : Controller
    {
        private readonly IListadoHabitacionLN _obtenerLaListaDeHabitacionesLN;
        private readonly IHabitacionPorIdLN _obtenerHabitacionPorIdLN;
        private readonly IAgregarHabitacionLN _agregarHabitacionLN;
        private readonly IEditarHabitacionLN _editarHabitacionLN;
        private readonly IEliminarHabitacionLN _eliminarHabitacionLN;
        private readonly IListarReservaPorHabitacionLN _listarReservaPorHabitacionLN;

        public HabitacionesController()
        {
            _obtenerLaListaDeHabitacionesLN = new ListadoHabitacionLN();
            _obtenerHabitacionPorIdLN = new HabitacionPorIdLN();
            _agregarHabitacionLN = new AgregarHabitacionLN();
            _editarHabitacionLN = new EditarHabitacionLN();
            _eliminarHabitacionLN = new EliminarHabitacionLN();
            _listarReservaPorHabitacionLN = new ListarReservaPorHabitacionLN();
        }
        // GET: Habitaciones
        public ActionResult Index()
        {
            try
            {
                List<HabitacionesDto> laListaDeHabitaciones = _obtenerLaListaDeHabitacionesLN.Obtener();
                return View(laListaDeHabitaciones);
            }
            catch (ExcepcionDeAplicacion ex)
            {
                TempData["Mensaje"] = ex.Message;
                return View(new List<HabitacionesDto>());
            }
            catch (Exception ex)
            {
                TempData["Mensaje"] = "Ocurrió un error inesperado al cargar el listado de habitaciones.";
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return View(new List<HabitacionesDto>());
            }
        }

        // GET: Habitaciones/Details/5
        public ActionResult Details(int Id_Habitacion)
        {
            try
            {
                List<ReservaAdministrativaDto> laListaDeReservas = _listarReservaPorHabitacionLN.Obtener(Id_Habitacion);
                return View(laListaDeReservas);
            }
            catch (ExcepcionDeAplicacion ex)
            {
                TempData["Mensaje"] = ex.Message;
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Mensaje"] = "Ocurrió un error inesperado al consultar las reservas de la habitación.";
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return RedirectToAction("Index");
            }
        }

        // GET: Habitaciones/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Habitaciones/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(HabitacionesDto laHabitacionParaGuardar)
        {
            if (!ModelState.IsValid)
            {
                return View(laHabitacionParaGuardar);
            }

            try
            {
                int cantidadDeFilasAfectadas = await _agregarHabitacionLN.Agregar(laHabitacionParaGuardar);

                if (cantidadDeFilasAfectadas > 0)
                {
                    TempData["Mensaje"] = "La habitación se creó correctamente.";
                    return RedirectToAction("Index");
                }

                ViewBag.Mensaje = "No se pudo crear la habitación.";
                return View(laHabitacionParaGuardar);
            }
            catch (ExcepcionDeAplicacion ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View(laHabitacionParaGuardar);
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = "Ocurrió un error inesperado al crear la habitación. Intente nuevamente.";
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return View(laHabitacionParaGuardar);
            }
        }

        // GET: Habitaciones/Edit/5
        public ActionResult Edit(int idDelaHabitacionABuscar)
        {
            try
            {
                HabitacionesDto laHabitacionEnBaseDeDatos = _obtenerHabitacionPorIdLN.Obtener(idDelaHabitacionABuscar);
                if (laHabitacionEnBaseDeDatos == null)
                {
                    TempData["Mensaje"] = "No se encontró la habitación solicitada.";
                    return RedirectToAction("Index");
                }
                return View(laHabitacionEnBaseDeDatos);
            }
            catch (ExcepcionDeAplicacion ex)
            {
                TempData["Mensaje"] = ex.Message;
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Mensaje"] = "Ocurrió un error inesperado al consultar la habitación.";
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return RedirectToAction("Index");
            }
        }

        // POST: Habitaciones/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int idDelaHabitacionABuscar, HabitacionesDto laHabitacionParaGuardar)
        {
            if (!ModelState.IsValid)
            {
                return View(laHabitacionParaGuardar);
            }

            try
            {
                int cantidadDeFilasAfectadas = _editarHabitacionLN.Editar(laHabitacionParaGuardar);

                if (cantidadDeFilasAfectadas > 0)
                {
                    TempData["Mensaje"] = "La habitación se actualizó correctamente.";
                    return RedirectToAction("Index");
                }

                ViewBag.Mensaje = "No se pudo actualizar la habitación.";
                return View(laHabitacionParaGuardar);
            }
            catch (ExcepcionDeAplicacion ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View(laHabitacionParaGuardar);
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = "Ocurrió un error inesperado al actualizar la habitación. Intente nuevamente.";
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return View(laHabitacionParaGuardar);
            }
        }

        // GET: Habitaciones/Delete/5
        public ActionResult Delete(int idDelaHabitacionABuscar)
        {
            try
            {
                HabitacionesDto laHabitacionEnBaseDeDatos = _obtenerHabitacionPorIdLN.Obtener(idDelaHabitacionABuscar);
                if (laHabitacionEnBaseDeDatos == null)
                {
                    TempData["Mensaje"] = "No se encontró la habitación solicitada.";
                    return RedirectToAction("Index");
                }
                return View(laHabitacionEnBaseDeDatos);
            }
            catch (ExcepcionDeAplicacion ex)
            {
                TempData["Mensaje"] = ex.Message;
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Mensaje"] = "Ocurrió un error inesperado al consultar la habitación.";
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return RedirectToAction("Index");
            }
        }

        // POST: Habitaciones/Delete/5
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmado(int idDelaHabitacionABuscar)
        {
            try
            {
                int cantidadDeFilasAfectadas = _eliminarHabitacionLN.Eliminar(idDelaHabitacionABuscar);

                TempData["Mensaje"] = cantidadDeFilasAfectadas > 0
                    ? "La habitación se eliminó correctamente."
                    : "No se encontró la habitación a eliminar.";

                return RedirectToAction("Index");
            }
            catch (ExcepcionDeAplicacion ex)
            {
                TempData["Mensaje"] = ex.Message;
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Mensaje"] = "Ocurrió un error inesperado al eliminar la habitación. Intente nuevamente.";
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return RedirectToAction("Index");
            }
        }
    }
}
