using Aplication.services;
using Aplication.ViewModel;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;

namespace HorizoFutureVest.Controllers
{
    public class CountryController : Controller
    {
        private readonly CountryService _countryService;

        public CountryController(CountryService countryService)
        {
            // Inyección del servicio de la capa de aplicación
            _countryService = countryService;
        }

        // GET: /Country/Index (Listado)
        public async Task<IActionResult> Index()
        {
            var countries = await _countryService.GetAllCountriesAsync();
            return View(countries);
        }

        // GET: /Country/Upsert (Muestra el formulario para Crear)
        public IActionResult Create()
        {
            // Inicialización obligatoria de los miembros 'required' para evitar errores de compilación
            return View("Upsert", new EditCountryViewModel // Usamos EditCountryViewModel para el formulario Upsert
            {
                Id = 0, // Id=0 indica que es una operación de Creación
                Name = string.Empty,
                IsoCode = string.Empty
            });
        }

        // POST: /Country/Create (Procesa la creación)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EditCountryViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // La lógica del servicio verifica la unicidad del código ISO
                    await _countryService.CreateCountryAsync(model);
                    return RedirectToAction(nameof(Index));
                }
                catch (InvalidOperationException ex)
                {
                    // Manejo de error de unicidad: (El código ISO ya existe)
                    ModelState.AddModelError("IsoCode", ex.Message);
                }
            }
            // Si la validación falla (ya sea del modelo o de la lógica de negocio)
            return View("Upsert", model);
        }

        // GET: /Country/Upsert/5 (Muestra el formulario para Editar)
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var model = await _countryService.GetCountryForEditAsync(id);
                // ¡IMPORTANTE! Retorna la vista Upsert
                return View("Upsert", model);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        // POST: /Country/Edit/5 (Procesa la edición)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EditCountryViewModel model)
        {
            if (id != model.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    // La lógica del servicio verifica la unicidad del código ISO
                    await _countryService.EditCountryAsync(model);
                    return RedirectToAction(nameof(Index));
                }
                catch (InvalidOperationException ex)
                {
                    ModelState.AddModelError("IsoCode", ex.Message);
                }
                catch (KeyNotFoundException)
                {
                    return NotFound();
                }
            }
            return View("Upsert", model);
        }

        // POST: /Country/Delete/5 (Procesa la eliminación)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _countryService.DeleteCountryAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}