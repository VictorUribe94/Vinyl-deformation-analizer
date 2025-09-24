using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vinyl_deformation_analizer.Clases
{
    internal class CPressSelection
    {
        public DataTable maquinas()
        {
            Clases.CConexionPRODAPP01 objConexion = new Clases.CConexionPRODAPP01();
            DataTable dt = new DataTable();
            String query =
                "SELECT \r\n\t" +
                    "numero_maquina, \r\n\t" +
                    "intMLDMachineKey\r\n" +
                "FROM \r\n\t" +
                    "[TCMXParos].[dbo].[asignacion_maquinas_vinyl] \r\n" +
                "WHERE\r\n\t" +
                    "install = '1' or \r\n\t" +
                    "numero_maquina = 'v30'\r\n" +
                "order by \r\n\t" +
                    "numero_maquina;";
            try
            {
                SqlDataAdapter adapter = new SqlDataAdapter(query, objConexion.establecerConexion());
                adapter.Fill(dt);
                objConexion.cerrarConexion();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en la base de datos!");
            }

            return dt;
        }

        public int maquinas(String machine, String turno, string productionDate)
        {
            int index = 0;
            Clases.CConexionPRODAPP01 objConexion = new Clases.CConexionPRODAPP01();
            DataTable dt = new DataTable();
            String query =
                "SELECT \r\n\t" +
                    "*\r\n" +
                "FROM \r\n\t" +
                    "[TCMXParos].[dbo].[VINYL_records_deformation_reg]\r\n" +
                "WHERE\r\n\t" +
                    "chrPress = '" + machine + "' and\r\n\t" +
                    "chrTurn = '" + turno + "' and\r\n\t" +
                    "dtProductionDate = '" + productionDate + "' order by intIndex desc;";
            try
            {
                SqlDataAdapter adapter = new SqlDataAdapter(query, objConexion.establecerConexion());
                adapter.Fill(dt);
                objConexion.cerrarConexion();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en la base de datos!");
            }
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    index = Convert.ToInt16(dr["intIndex"].ToString());
                    break;
                }
            }
            return index += 1;
        }



    }
}
