using Business.Usuarios;
using Entity.Catalogos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace SuitePortales.Controllers
{
    public class ErroresController : Controller
    {
        // GET: Errores
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Error401()
        {
            return View();
        }
        public ActionResult Error404()
        {
            return View();
        }
        public ActionResult SesionAbierta()
        {
            return View();
        }
        public async Task<ActionResult> SesionExpirada()
        {
            BusUsuarios bus = new BusUsuarios();
            Usuario oUsuario = new Usuario();
            oUsuario = (Usuario)Session["variableSesion"];
            Session["variableSesion"] = null;
            FormsAuthentication.SignOut();
            return View();
        }
        public ActionResult NoAutorize()
        {
            return View();
        }
    }
}