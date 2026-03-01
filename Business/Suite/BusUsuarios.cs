using Business.BLLogin;
using Business.Patterns.Secutiry;
using Data.Common;
using Data.Interfaces;
using Entity.Catalogos;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net;
using System.Threading.Tasks;
using Utilities;

namespace Business.Usuarios
{
    public class BusUsuarios
    {
        private readonly RSASingleton _rsaSingleton;

        private readonly IDBActions _dbActions;
        private readonly IDatabaseConnection _dbConnection;

        private readonly string _connectionSting;
        public BusUsuarios()
        {
            _connectionSting = ConfigurationManager.ConnectionStrings["defaultConnection"].ConnectionString;
            _dbConnection = new SqlServerConnection(_connectionSting);
            _dbActions = new DapperActions(_dbConnection.GetDbConnection());
            _rsaSingleton = RSASingleton.Instance;
        }

        public async Task<EntResultado> Rergistro(Usuario usuario)
        {
            EntResultado<string> result = new EntResultado<string>();


            int registro = 0;
            try
            {
                usuario.Correo = _rsaSingleton.Decrypt(usuario.Correo);
                usuario.Nombre = _rsaSingleton.Decrypt(usuario.Nombre);
                //usuario.Pass = _rsaSingleton.Decrypt(usuario.Pass);
                usuario.AMaterno = _rsaSingleton.Decrypt(usuario.AMaterno);
                usuario.APaterno = _rsaSingleton.Decrypt(usuario.APaterno);
                usuario.NombreUsuario = _rsaSingleton.Decrypt(usuario.NombreUsuario);

                string sp = "exec SP_CREAR_USER '" + usuario.Correo + "','" + usuario.Nombre + "','" + usuario.Pass + "','" + usuario.APaterno + "','" + usuario.AMaterno + "','" + usuario.NombreUsuario + "'," + usuario.IdRol+"," + 0;

                registro = await _dbActions.SaveChangesAsync(sp, usuario);

                if (registro == 1)
                {
                    result.data = "Registro Exitoso";
                    result.exito = true;
                }
                else
                {
                    result.data = "Problemas al registrar usuariop, contacte al administrador";
                    result.exito = false;
                }
            }
            catch (Exception ex)
            {
                result.exito = false;
                result.error = ex.Message;
            }

            return result;
        }


        public async Task<EntResultado<Usuario>> Obtener_Usuario(Usuario usuario, string asp_SessionID)
        {
            EntResultado<Usuario> result = new EntResultado<Usuario>();


            try
            {
                var correo = _rsaSingleton.Decrypt(usuario.Correo);
                string sp = "exec SP_OBTENER_USUARIO_LOGIN '" + correo +"'";
                result.data = await _dbActions.FindAsync<Usuario>(sp);

                if(result.data != null)
                {
                    var contra = _rsaSingleton.Decrypt(result.data.Pass);
                    var contraLogin = _rsaSingleton.Decrypt(usuario.Pass);


                    if (contra == contraLogin)
                    {
                        result.exito = true;

                        string ip_Cliente = Utilities.Utilities.GetPrivateIpClient();
                        string Navegador = Utilities.Utilities.Getnavegador();



                        //---------------Obtener las veces de logeo---------------//
                        string spLogin = "exec SP_SUITE_VALIDA_SESION '" + correo + "',"+ "'"+ asp_SessionID + "',"+ "'"+ ip_Cliente +"'";
                        
                        string MesageResponde = await _dbActions.FindAsync<string>(spLogin);

                       
                        if(MesageResponde == "0")
                        {
                            var values = new Dictionary<string, object>()
                            {
                                {"IP_CLIENT", ip_Cliente },
                                {"ID_USUARIO", result.data.ID_USUARIO },
                                {"NAVEGADOR", Navegador },
                                {"Id_Sesion", asp_SessionID },
                                {"CORREO", result.data.Correo },
                                {"NOMBRE", result.data.Nombre },
                                {"ID_ROL", result.data.IdRol },
                                {"NombreUsuario", result.data.NombreUsuario },
                                {"id_usuario_dash", result.data.id_usuario_dash }
                            };
                            result.data.asp_SessionID = asp_SessionID;
                            result.data.JWT = Utilities.Utilities.GenerarTokenJWT(values); 

                        }
                        else if (MesageResponde == "1")
                        {
                            result.error = "4";
                            result.exito = false;
                        }

                    }
                    else
                    {
                        result.error = "Contraseña Invalida";
                        result.exito = false;
                    }
                }
                else
                {
                    result.error = "Usuario No existe en base";
                    result.exito = false;
                }

               

              
            }
            catch(Exception ex)
            {
                result.error=ex.Message;
                result.exito = false;
            }


            return result;
        }

        public async Task<EntResultado> TerminarSesion(Usuario usuario)
        {
            EntResultado<string> result = new EntResultado<string>();
            int update = 0;
            try
            {
                var idrol = Utilities.Utilities.DesincriptarToken(usuario.JWT, "CORREO");
                var Id_Sesion = Utilities.Utilities.DesincriptarToken(usuario.JWT, "Id_Sesion");
                
                string sp = "exec SP_UPDATE_SESION '" + usuario.Correo + "',"+ "'"+ Id_Sesion + "',"+ 1;
                update = await _dbActions.SaveChangesAsync(sp);

                if (update > 0)
                {
                    result.data = "Sesion terminada";
                    result.exito = true;
                }
                else
                {
                    result.data = "Problemas con la base de datos";
                    result.exito = false;
                }

                

            }
            catch (Exception ex)
            {
                result.error = ex.Message;
                result.exito = false;
            }

            return result;
        }


        public EntResultado<string> obtener_Menu(string jwt)
        {
            EntResultado<string> result = new EntResultado<string>();
            try
            {
                string menu = "";
                var idrol = Utilities.Utilities.DesincriptarToken(jwt, "ID_ROL");

                if (idrol == 0)
                {
                    menu = "<ul class=\"main-menu\">\r\n" +
                    " <!-- Start::slide__category -->\r\n" +
                    "<li class=\"slide__category\"><span class=\"category-name\">Principal</span></li>\r\n" +
                    " <!-- End::slide__category -->\r\n" +
                    " <!-- Start::slide -->\r\n" +
                    " <li class=\"slide has-sub\">\r\n" +
                    " <a href=\"javascript:void(0);\" class=\"side-menu__item\">\r\n" +
                    " <i class=\"bx bx-home side-menu__icon\"></i>\r\n" +
                    "<span class=\"side-menu__label\">Suite</span>\r\n" +
                    "</a>\r\n" +
                    "<a href=\"javascript:void(0);\" class=\"side-menu__item\">\r\n" +
                    "<i class=\"bx bx-file  side-menu__icon\"></i>\r\n" +
                    "<span class=\"side-menu__label\">Registrar User</span>\r\n" +
                    "</a>\r\n<ul class=\"slide-menu child1\">\r\n" +
                    "</ul>\r\n" +
                    "</li>\r\n\r\n\r\n" +
                    "</ul>";
                }
                else
                {
                    menu = "<ul class=\"main-menu\">\r\n" +
                   " <!-- Start::slide__category -->\r\n" +
                   "<li class=\"slide__category\"><span class=\"category-name\">Principal</span></li>\r\n" +
                   " <!-- End::slide__category -->\r\n" +
                   " <!-- Start::slide -->\r\n" +
                   " <li class=\"slide has-sub\">\r\n" +
                   " <a href=\"javascript:void(0);\" class=\"side-menu__item\">\r\n" +
                   " <i class=\"bx bx-home side-menu__icon\"></i>\r\n" +
                   "<span class=\"side-menu__label\">Suite</span>\r\n" +
                   "</a>\r\n" +
                   "<ul class=\"slide-menu child1\">\r\n" +
                   "</ul>\r\n" +
                   "</li>\r\n\r\n\r\n" +
                   "</ul>";
                }

                result.data = menu;
                result.exito = false;

            }
            catch(Exception ex)
            {
                result.error = ex.Message;
                result.exito = false;
            }

            return result;
        }


        public async Task<EntResultado<Usuario>> UodateTodaSesion(string usuario, string IdSesion)
        {
            EntResultado<Usuario> result = new EntResultado<Usuario>();
            int update = 0;
            try
            {

                string sp = "exec SP_SUITE_TODA_SESION '" + usuario + "'";
                result.data = await _dbActions.FindAsync<Usuario>(sp);

                string ip_Cliente = Utilities.Utilities.GetPrivateIpClient();
                string Navegador = Utilities.Utilities.Getnavegador();

                //---------------Obtener las veces de logeo---------------//
                string spLogin = "exec SP_SUITE_VALIDA_SESION '" + usuario + "'," + "'" + IdSesion + "'," + "'" + ip_Cliente + "'";
                string MesageResponde = await _dbActions.FindAsync<string>(spLogin);
                if (MesageResponde == "0")
                {
                    var values = new Dictionary<string, object>()
                            {
                                {"IP_CLIENT", ip_Cliente },
                                {"ID_USUARIO", result.data.ID_USUARIO },
                                {"NAVEGADOR", Navegador },
                                {"Id_Sesion", IdSesion },
                                {"CORREO", result.data.Correo },
                                {"NOMBRE", result.data.Nombre },
                                {"ID_ROL", result.data.IdRol },
                                {"NombreUsuario", result.data.NombreUsuario },

                            };
                    result.data.asp_SessionID = IdSesion;
                    result.data.JWT = Utilities.Utilities.GenerarTokenJWT(values);
                    result.exito = true;
                }
                else if (MesageResponde == "1")
                {
                    result.error = "Problemas con la base de datos";
                    result.exito = false;
                }
            }
            catch (Exception ex)
            {
                result.error = ex.Message;
                result.exito = false;
            }

            return result;
        }

        public async Task<EntResultado> validaSesionJWT(string correo, string Id_Sesion)
        {
            EntResultado<string> result = new EntResultado<string>();
            int update = 0;
            try
            {

                string sp = "exec SP_SUITE_VALIDA_DB_SESION '" + correo + "'," + "'" + Id_Sesion +"'";
                update = await _dbActions.SaveChangesAsync(sp);

                if (update >= 1)
                {
                    result.data = "Sesion Actualizada";
                    result.row = update;
                    result.exito = true;
                }
                else
                {
                    result.data = "Problemas con la base de datos";
                    result.exito = false;
                }

            }
            catch (Exception ex)
            {
                result.error = ex.Message;
                result.exito = false;
            }

            return result;
        }

        public async Task<EntResultado> TerminaSesion(string correo)
        {
            EntResultado<string> result = new EntResultado<string>();
            int update = 0;
            try
            {
                var correodes = _rsaSingleton.Decrypt(correo);
                string sp = "exec SP_SUITE_TERMINA_SESION '" + correodes + "'";
                update = await _dbActions.SaveChangesAsync(sp);
                result.exito = true;
                result.data = "Termina Sesion";

            }
            catch (Exception ex)
            {
                result.error = ex.Message;
                result.exito = false;
            }

            return result;
        }
    }
}
