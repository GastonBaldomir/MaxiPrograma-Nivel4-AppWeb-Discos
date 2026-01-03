using dominio;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using negocio;
namespace Discos_MP4.Controllers
{
    public class DiscosController : Controller
    {
        // GET: DiscosController
        public ActionResult Index(string filtro)
        {
            DiscoNegocio negocio = new DiscoNegocio(); 
            var discos=negocio.listar();

            if (!string.IsNullOrEmpty(filtro))
            {
                discos = discos.FindAll(p => p.Titulo.ToUpper().Contains(filtro.ToUpper()));
            }
            return View(discos);
        }

        // GET: DiscosController/Details/5
        public ActionResult Details(int id)
        {
            DiscoNegocio negocio = new DiscoNegocio();
            var disco = negocio.listar().Find(p => p.Id == id); 

            return View(disco);
        }

        // GET: DiscosController/Create
        public ActionResult Create()
        {
            EstiloNegocio estilo = new EstiloNegocio();
            ViewBag.Estilo = new SelectList(estilo.listar(), "Id", "Descripcion");
            TipoEdicionNegocio edicion = new TipoEdicionNegocio();
            ViewBag.TipoEdicion = new SelectList(edicion.listar(), "Id", "Descripcion");
            return View();
        }

        // POST: DiscosController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Disco disco)
        {
            try
            {
                DiscoNegocio negocio = new DiscoNegocio();

                negocio.agregar(disco);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: DiscosController/Edit/5
        public ActionResult Edit(int id)
        {
            EstiloNegocio estilo = new EstiloNegocio();
            ViewBag.Estilo = new SelectList(estilo.listar(), "Id", "Descripcion");
            TipoEdicionNegocio edicion = new TipoEdicionNegocio();
            ViewBag.TipoEdicion = new SelectList(edicion.listar(), "Id", "Descripcion");
         

            DiscoNegocio negocio = new DiscoNegocio();
            var disco = negocio.listar().Find(p => p.Id == id); ;
            return View(disco);
        }

        // POST: DiscosController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, Disco disco)
        {
            try
            {
                DiscoNegocio negocio = new DiscoNegocio();
                negocio.modificar(disco);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: DiscosController/Delete/5
        public ActionResult Delete(int id)
        {
            DiscoNegocio negocio = new DiscoNegocio();
            var disco= negocio.listar().Find(p => p.Id == id);
            negocio.eliminar(id);   
            return View(disco);
        }

        // POST: DiscosController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
