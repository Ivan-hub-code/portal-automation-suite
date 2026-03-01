using Business.Suite;
using Entity.Catalogos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SuitePortales.Controllers
{
    public class HomeController : Controller
    {
        busObtenerSuites busObtener = new busObtenerSuites();
        public ActionResult Index()
        {
            Usuario oUsuario = new Usuario();
            oUsuario = (Usuario)Session["variableSesion"];
            if (oUsuario == null)
            {
                return RedirectToAction("Error401", "Errores");
            }
            int resul = busObtener.validaSesion(oUsuario.JWT);
            if (resul == 0)
            {
                return RedirectToAction("Error401", "Errores");
            }
            else
            {
                return View();
            }
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}