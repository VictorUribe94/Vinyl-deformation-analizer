using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vinyl_deformation_analizer.Clases
{
    internal class CConexionSQL01
    {
        SqlConnection conex = new SqlConnection();

        static string servidor = "GUADSSQL01";
        static string bd = "TCMXMfgCtrl";
        static string usuario = "AlanFlores";
        static string password = "AlanF.01092023";

        string cadena_conexion = "server=" + servidor + ";" + "user id=" + usuario + ";" + "password=" + password + ";" +
            "database=" + bd + ";";

        public SqlConnection establecerConexion()
        {
            try
            {
                conex.ConnectionString = cadena_conexion;
                conex.Open();
            }
            catch (SqlException e)
            {
                MessageBox.Show("No se pudo conectar a la base de datos\nerror:" + e.ToString());
            }

            return conex;
        }

        public SqlConnection cerrarConexion()
        {
            conex.Close();
            return conex;
        }
    }
}
