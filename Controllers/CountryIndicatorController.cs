using Aplication.Dto;
using Aplication.ViewModel;
using Aplication.services; // Importamos el servicio concreto
using Microsoft.AspNetCore.Mvc;

namespace ProyectoPrediccion.Controllers
{
    // El controlador gestiona el flujo de trabajo de la vista y la interacción con el servicio.
    public class CountryIndicatorController : Controller
    {
        // Usamos la clase concreta para la inyección (ya que el usuario no usa interfaz)
        private readonly CountryIndicatorService _indicatorService;

        public CountryIndicatorController(CountryIndicatorService indicatorService)
        {
            _indicatorService = indicatorService;
        }

        // 1. READ (Listado - GET /CountryIndicator)
        public async Task<IActionResult> Index()
        {
            try
            {
                // Obtiene la lista de DTOs para mostrar en la tabla
                var indicators = await _indicatorService.GetAllCountryIndicatorsAsync();
                return View(indicators);
            }
            catch (Exception ex)
            {
                // Manejo de errores genérico. En un proyecto real, se usa un logger.
                ViewData["ErrorMessage"] = $"Ocurrió un error al cargar la lista: {ex.Message}";
                return View(new List<CountryInidicatorDto>());
            }
        }

        // -----------------------------------------------------
        // 2. CREATE (Creación de un nuevo registro)
        // -----------------------------------------------------

        // CREATE (GET /CountryIndicator/Create)
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            // Carga datos de apoyo (países e indicadores) para los Dropdowns
            await LoadDropdownDataAsync();

            // Retorna el ViewModel vacío para que el usuario ingrese datos
            return View(new CreateCountryIndicatorViewModel());
        }

        // CREATE (POST /CountryIndicator/Create)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateCountryIndicatorViewModel model)
        {
            if (!ModelState.IsValid)
            {
                // Si la validación falla, recargamos los Dropdowns y regresamos a la vista
                await LoadDropdownDataAsync();
                return View(model);
            }

            try
            {
                await _indicatorService.CreateCountryIndicatorAsync(model);
                TempData["SuccessMessage"] = "Indicador creado exitosamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                // Manejo de error de unicidad de negocio
                ModelState.AddModelError(string.Empty, ex.Message);
                await LoadDropdownDataAsync();
                return View(model);
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "Ocurrió un error inesperado al crear el indicador.");
                await LoadDropdownDataAsync();
                return View(model);
            }
        }

        // -----------------------------------------------------
        // 3. EDIT (Edición de un registro existente)
        // -----------------------------------------------------

        // EDIT (GET /CountryIndicator/Edit/{id})
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var model = await _indicatorService.GetCountryIndicatorForEditAsync(id);
                await LoadDropdownDataAsync();
                return View(model);
            }
            catch (KeyNotFoundException)
            {
                TempData["ErrorMessage"] = "El indicador solicitado no existe.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Error al cargar el indicador para edición.";
                return RedirectToAction(nameof(Index));
            }
        }

        // EDIT (POST /CountryIndicator/Edit)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditCountryIndicatorViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropdownDataAsync();
                return View(model);
            }

            try
            {
                await _indicatorService.EditCountryIndicatorAsync(model);
                TempData["SuccessMessage"] = "Indicador actualizado exitosamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                // Manejo de error de unicidad de negocio
                ModelState.AddModelError(string.Empty, ex.Message);
                await LoadDropdownDataAsync();
                return View(model);
            }
            catch (KeyNotFoundException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                await LoadDropdownDataAsync();
                return View(model);
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "Ocurrió un error inesperado al actualizar el indicador.");
                await LoadDropdownDataAsync();
                return View(model);
            }
        }

        // -----------------------------------------------------
        // 4. DELETE (Confirmación y Acción de Eliminación)
        // -----------------------------------------------------

        // DELETE (GET /CountryIndicator/Delete/{id}) - Muestra la pantalla de confirmación
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                // Usamos el mismo ViewModel de edición para mostrar los detalles del registro a eliminar
                var model = await _indicatorService.GetCountryIndicatorForEditAsync(id);
                return View(model);
            }
            catch (KeyNotFoundException)
            {
                TempData["ErrorMessage"] = "El indicador a eliminar no fue encontrado.";
                return RedirectToAction(nameof(Index));
            }
        }

        // DELETE (POST /CountryIndicator/DeleteConfirmed) - Ejecuta la eliminación
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _indicatorService.DeleteCountryIndicatorAsync(id);
                TempData["SuccessMessage"] = "Indicador eliminado exitosamente.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error al eliminar el indicador: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }

        // -----------------------------------------------------
        // 5. Método de apoyo
        // -----------------------------------------------------

        // Método privado para cargar los datos de los Dropdowns y pasarlos a la Vista (ViewData)
        private async Task LoadDropdownDataAsync()
        {
            var dropdownData = await _indicatorService.GetDropdownDataAsync();
            // Asume que el servicio devuelve un objeto anónimo con propiedades Countries y MacroIndicators
            ViewData["Countries"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(
                (dropdownData.GetType().GetProperty("Countries")?.GetValue(dropdownData) as IEnumerable<dynamic>)!, "Id", "Name");

            ViewData["MacroIndicators"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(
                (dropdownData.GetType().GetProperty("MacroIndicators")?.GetValue(dropdownData) as IEnumerable<dynamic>)!, "Id", "Name");
        }
    }
}