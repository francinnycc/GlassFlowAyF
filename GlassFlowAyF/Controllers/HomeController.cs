using System.Diagnostics;
using GlassFlowAyF.Data;
using GlassFlowAyF.Models;
using GlassFlowAyF.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GlassFlowAyF.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IDashboardAdminService _dashboard;

        public HomeController(
            ApplicationDbContext context,
            IDashboardAdminService dashboard)
        {
            _context = context;
            _dashboard = dashboard;
        }

        public IActionResult Index()
        {
            return View();
        }

        [Authorize]
        public IActionResult Dashboard()
        {
            if (User.IsInRole("Administrador"))
            {
                return RedirectToAction(
                    nameof(Admin));
            }

            if (User.IsInRole("Instalador"))
            {
                return RedirectToAction(
                    "MiPanel",
                    "Instalador");
            }

            if (User.IsInRole("Cliente"))
            {
                return RedirectToAction(
                    nameof(Cliente));
            }

            return RedirectToAction(
                nameof(Index));
        }


        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Admin()
        {
            ViewBag.Dashboard =
                await _dashboard
                    .ObtenerAsync();

            return View();
        }


        [Authorize(Roles = "Cliente")]
        public async Task<IActionResult> Cliente()
        {
            ViewBag.Productos =
                await _context.Productos
                    .Where(p => p.Activo)
                    .OrderBy(p => p.Nombre)
                    .Take(4)
                    .ToListAsync();

            return View();
        }


        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View(
                new ErrorViewModel
                {
                    RequestId =
                        Activity.Current?.Id ??
                        HttpContext.TraceIdentifier
                });
        }
    }
}