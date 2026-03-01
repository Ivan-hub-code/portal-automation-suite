using Business.Suite;
using Entity.Catalogos;
using System.Threading.Tasks;
using System.Web.Mvc;
using System.Web;


namespace SuitePortales.Controllers
{
   
    public class SuiteController : Controller
    {

        // GET: Suite
        busObtenerSuites busObtener = new busObtenerSuites();
        //[UsuarioValido]
        public ActionResult Index()
        {
            Usuario oUsuario = new Usuario();
            oUsuario = (Usuario)Session["variableSesion"];
            if (oUsuario==null)
            {
                return RedirectToAction("Error401", "Errores");
            }
            int resul = busObtener.validaSesion(oUsuario.JWT);
            if(resul == 0)
            {
               return RedirectToAction("Error401","Errores");
            }
            else
            {
                return View();
            }
          
        }
        public async Task<JsonResult> obterSites()
        {
            var sites = await busObtener.obterSites();
            return Json(new { status = true, Items = sites }, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> RedireccionarPoral()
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
    }
}