using Microsoft.AspNetCore.Mvc;
using MvcCoreApiCrudDepartamentos.Models;
using MvcCoreApiCrudDepartamentos.Services;
using System.Threading.Tasks;

namespace MvcCoreApiCrudDepartamentos.Controllers
{
    public class DepartamentosController : Controller
    {
        private ServiceDepartamentos service;
        public DepartamentosController(ServiceDepartamentos service)
        {
            this.service = service;
        }
        public IActionResult Cliente()
        {
            return View();
        }
        public async Task<IActionResult> Servicio()
        {
            List<Departamento> departamentos = await this.service.GetDepartamentosAsync();
            return View(departamentos);
        }
        public async Task<IActionResult> Details(int id)
        {
            Departamento dept = await this.service.FindDepartamentoAsync(id);
            return View(dept);
        }
        public async Task<IActionResult> Edit(int id)
        {
            Departamento dept = await this.service.FindDepartamentoAsync(id);
            return View(dept);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, string nombre, string localidad)
        {
            await this.service.UpdateDepartamentoAsync(id, nombre, localidad);
            return RedirectToAction("Servicio");
        }
        public async Task<IActionResult> Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(int id, string nombre, string localidad)
        {
            await this.service.CreateDepartamentoAsync(id, nombre, localidad);
            return RedirectToAction("Servicio");
        }

        public async Task<IActionResult> Delete(int id)
        {
            await this.service.DeleteDepartamentoAsync(id);
            return RedirectToAction("Servicio");
        }
    }
}
