using Business.Suite;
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
    public class LoginController : Controller
    {
        // GET: Login
        BusUsuarios bus = new BusUsuarios();
        busObtenerSuites busObtener = new busObtenerSuites();
        public ActionResult Login()
        {
            return View();
        }
        //[UsuarioValido]
        public ActionResult Registro()
        {
            Usuario oUsuario = new Usuario();
            oUsuario = (Usuario)Session["variableSesion"];
            if (oUsuario == null)
            {
                return RedirectToAction("Error401", "Errores");
            }
            int resul = busObtener.validaRol(oUsuario.JWT);
            if (resul == 1)
            {
                return View();
            }
            else
            {
                return RedirectToAction("NoAutorize", "Errores");
            }
        }

        public async Task<JsonResult> RegistroUser(Usuario usuario)
        {
            var result = await bus.Rergistro(usuario);
            return Json(new { status = true, Items = result }, JsonRequestBehavior.AllowGet);
        }


        public async Task<JsonResult> Obtener_Usuario(Usuario usuario)
        {
            string sessionId = Guid.NewGuid().ToString();
            var result = await bus.Obtener_Usuario(usuario, sessionId);
            if (result.data != null)
            {
                Session["variableSesion"] = result.data;
               
            }
            return Json(new { status = true, Items = result }, JsonRequestBehavior.AllowGet);
        }

        public async Task<JsonResult> CerrarSesion(string correo)
        {
            var result = await bus.TerminaSesion(correo);
            Session["variableSesion"] = null;
            FormsAuthentication.SignOut();
            return Json(new { status = true, Items = result }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult Obtener_Menu(string jwt)
        {
            var result = bus.obtener_Menu(jwt);
            return Json(new { status = true, Items = result }, JsonRequestBehavior.AllowGet);
        }
 
        public async Task<JsonResult> ActualizaSesion(string user)
        {
            string sessionId = Guid.NewGuid().ToString();
            Session["variableSesion"] = null;
            var result = await bus.UodateTodaSesion(user, sessionId);
          
            if(result.data != null)
            {
                Session["variableSesion"] = result.data;
                FormsAuthentication.SetAuthCookie(result.data.Correo, false);
            }
            return Json(new { status = true, Items = result }, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> ValidaSesion(string correo, string IdSesion)
        {
            string sessionId = Guid.NewGuid().ToString();

            var user = (Usuario)Session["variableSesion"];
            var result = await bus.validaSesionJWT(correo, IdSesion);
            if (result.exito == false)
            {
                Session["variableSesion"] = null;
            }
            return Json(new { status = true, Items = result }, JsonRequestBehavior.AllowGet);
        }
    }
}