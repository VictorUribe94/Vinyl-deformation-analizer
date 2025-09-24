using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vinyl_deformation_analizer.Clases
{
    internal class COrders
    {
        public DataTable runingOrder(String machine, DateTime productionDate)
        {
            Clases.CConexionSQL01 objConexion = new CConexionSQL01();
            DataTable dt = new DataTable();
            String query = 
                "SELECT \r\n\t" +
                    "[intMLDMachineLink],\r\n" +
                        "[bintSalesOrder],\r\n\t" +
                        "[dtmUpdatedOn]\r\n" +
                    "FROM \r\n\t" +
                        "[TCMXMfgCtrl].[dbo].[MLDCurrentOrder]\r\n" +
                    "where\r\n\t" +
                        "intMLDMachineLink = '" + machine + "'and\r\n\t" +
                        "dtmUpdatedOn >= ' "+ productionDate.ToString("yyyy-MM-dd") + "'and\r\n\t" +
                        "dtmUpdatedOn < '" + productionDate.AddDays(+1).ToString("yyyy-MM-dd") + "'\r\n" +
                    "order by \r\n\tdtmUpdatedOn desc;";
            try
            {
                SqlDataAdapter adapter = new SqlDataAdapter(query,objConexion.establecerConexion());
                adapter.Fill(dt);
                objConexion.cerrarConexion();
            }
            catch
            {
                MessageBox.Show("Error en la base de datos");
                objConexion.cerrarConexion();
            }
            return dt;
        }

        public DataTable order(String machine, DateTime productionDate, string turno)
        {
            Clases.CConexionSQL01 objConexion = new CConexionSQL01();
            DataTable dt = new DataTable();
            String query =
                "SELECT DISTINCT \r\n\t" +
                    "[intMLDMachineLink],\r\n\t" +
                    "[bintSalesOrder] ,\r\n\t" +
                    "[dtmProductionDate]\r\n" +
                "FROM \r\n\t" +
                    "[TCMXMfgCtrl].[dbo].[MLDConfirmation]\r\n" +
                "where\r\n\t" +
                    "intMLDMachineLink = '" + machine + "' and\r\n\t" +
                    "dtmProductionDate = ' " + productionDate.ToString("yyyy-MM-dd") + "' and\r\n\t" +
                    "chrShift = '" + turno + "'\r\n" +
                "order by \r\n\t" +
                    "dtmProductionDate desc;";
                
            try
            {
                SqlDataAdapter adapter = new SqlDataAdapter(query, objConexion.establecerConexion());
                adapter.Fill(dt);
                objConexion.cerrarConexion();
            }
            catch
            {
                MessageBox.Show("Error en la base de datos");
                objConexion.cerrarConexion();
            }
            return dt;
        }

        public List<String> ColorOrder(String machine, DateTime productionDate, string turno, string numOrder)
        {
            String color = "";
            String weight = "";
            Clases.CConexionSQL01 ObjConexionSql01 = new Clases.CConexionSQL01();
            DataTable dt = new DataTable();
            String query =
                "Select \r\n\t" +
                    "distinct  o.vchVinylColor,\r\n\t" +
                    "o.decWeight,\r\n\t"+
                    "c.dtmConfirmationDate\r\n"+
                "from \r\n\t" +
                    "PLNOrder o inner join MLDConfirmation c on \r\n\t\t" +
                    "c.bintSalesOrder = o.bintSalesOrder \r\n\t" +
                    "inner join MLDMachine m on \r\n\t\t" +
                    "c.intMLDMachineLink = m.intMLDMachineKey\r\n" +
               "where \r\n\t" +
                    "c.bintSalesOrder = '"+numOrder+"'";
            try 
            { 
                SqlDataAdapter adapter = new SqlDataAdapter(query, ObjConexionSql01.establecerConexion());
                adapter.Fill(dt);
                ObjConexionSql01.cerrarConexion();
            }
            catch
            {
                MessageBox.Show("Error en la base de datos");
                ObjConexionSql01.cerrarConexion();
            }
            if (dt.Rows.Count > 0)
                foreach (DataRow row in dt.Rows)
                {
                    color = row["vchVinylColor"].ToString();
                    weight = row["DecWeight"].ToString();
                    break;
                }
            List<String> data = new List<string>();
            data.Add(color);
            data.Add(weight);
            return data;
        }

        
    }
}
