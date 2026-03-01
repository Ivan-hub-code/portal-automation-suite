using Data.Common;
using Data.Interfaces;
using Entity.Catalogos;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Suite
{
    public class busObtenerSuites
    {
        private readonly IDBActions _dbActions;
        private readonly IDatabaseConnection _dbConnection;

        private readonly string _connectionSting;

        public busObtenerSuites()
        {
            _connectionSting = ConfigurationManager.ConnectionStrings["defaultConnection"].ConnectionString;
            _dbConnection = new SqlServerConnection(_connectionSting);
            _dbActions = new DapperActions(_dbConnection.GetDbConnection());
        }

        public async Task<EntResultado> obterSites()
        {
            EntResultado<List<Sites>> entResultado = new EntResultado<List<Sites>>();

            List<Sites> sites = new List<Sites>();

            try
            {
                sites = await _dbActions.GetAllAsync<Sites>("exec SP_SUITE_OBTENER_PORTALES");
                entResultado.data = sites;
                entResultado.exito = true;
            }
            catch (Exception ex)
            {
                entResultado.error = ex.Message;
                entResultado.exito = false;
            }
            return entResultado;
        }

        public int validaSesion(string jwt)
        {
            EntResultado<int> resultado = new EntResultado<int>();
            resultado.data = 0;
            try
            {
                var usuario = Utilities.Utilities.DesincriptarToken(jwt, "ID_USUARIO");
                resultado.data = usuario;
            }
            catch(Exception ex)
            {
                resultado.error = ex.Message;
                resultado.exito = false;
            }

            return resultado.data;
        }

        public int validaRol(string jwt)
        {
            EntResultado<int> resultado = new EntResultado<int>();
            resultado.data = 0;
            try
            {
                var usuario = Utilities.Utilities.DesincriptarToken(jwt, "ID_ROL");
                resultado.data = usuario;
            }
            catch (Exception ex)
            {
                resultado.error = ex.Message;
                resultado.exito = false;
            }
            return resultado.data;
        }
    }
}
