using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Vinyl_deformation_analizer.Clases
{
    internal class CConexionPRODAPP01
    {
        SqlConnection conex = new SqlConnection();

        static string servidor = "GUADSPRODAPP01";
        static string bd = "TCMXParos";
        static string usuario = "TCMXParosUsr";
        static string password = "S1st3m!Usr@6";
        static string puerto = "1433";

        string cadena_conexion = "server=" + servidor + ";" + "user id=" + usuario + ";" + "password=" + password + ";" +
            "database=" + bd + ";";

        public SqlConnection establecerConexion()
        {
            bool conexion = false;
            do
            {
                try
                {
                    conex.ConnectionString = cadena_conexion;
                    conex.Open();
                    conexion = true;
                }
                catch (SqlException e)
                {
                    //MessageBox.Show("No se pudo conectar a la base de datos\nerror:" + e.ToString());
                    conexion = false;
                    Thread.Sleep(60000);

                }
            } while (!conexion);

            return conex;
        }

        public SqlConnection cerrarConexion()
        {
            conex.Close();
            return conex;
        }

    }
}
