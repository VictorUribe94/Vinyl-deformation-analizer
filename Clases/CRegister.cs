using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Collections;
using System.Data.Common;

namespace Vinyl_deformation_analizer.Clases
{
    internal class CRegister
    {


        public bool DataRegister(List<String> data)
        {
            int index = 0;
            String query = "";
            Clases.CPressSelection objPress = new Clases.CPressSelection();
            index = objPress.maquinas(data[0], data[1], data[2]);
            //if (objPress.maquinas(data[0], data[1], data[2])) //PRENSA,TURNO,FECHA
            //{

            Clases.CConexionPRODAPP01 objConexion = new CConexionPRODAPP01();
            query =
                "INSERT INTO\r\n\t" +
                    "[TCMXParos].[dbo].[VINYL_records_deformation_reg]\r\n\t" +
                    "(chrPress,chrTurn,dtProductionDate,blCoinTest,chrColor,intWeight,chrProductionOrder,PROYECTO,flMaxA,flMinA,flMaxB,flMinB,flAvarageA,flAvarageB,dtRegisterDate, intIndex, tmTime)\r\n\t" +
                    "VALUES('" + data[0] + "','" + data[1] + "','" + data[2] + "','" + data[3] + "','" + data[4] + "','" + data[5] + "','" + data[6] + "','" + data[7] + "','" + data[8] + "','" + data[9] + "','" + data[10] + "','" + data[11] + "','" + data[12] + "','" + data[13] + "','" + DateTime.Now.ToString("yyyy-MM-dd") + "','" + index + "', '" + DateTime.Now.ToString("HH:mm:ss") + "');";
            try
            {
                SqlCommand myCommand = new SqlCommand(query, objConexion.establecerConexion());
                SqlDataReader reader = myCommand.ExecuteReader();
                while (reader.Read())
                {

                }
                objConexion.cerrarConexion();
                return true;

            }
            catch
            {
                MessageBox.Show("Error en base de datos");
                objConexion.cerrarConexion();
                return false;
            }
            //}
            /*else
            {
                const string caption = "Duplicated Data";
                DialogResult dr = MessageBox.Show("Prensa, turno y Facha ya registrados, desea sobreescribir?", caption, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    Clases.CConexionPRODAPP01 objConexion = new CConexionPRODAPP01();
                    query =
                        "UPDATE \r\n\t" +
                            "[TCMXParos].[dbo].[VINYL_records_deformation_reg]\r\n" +
                        "SET\r\n\t" +
                            "blCoinTest = '" + data[3] + "',\r\n\t" +
                            "chrColor = '" + data[4] + "',\r\n\t" +
                            "intWeight = '" + data[5] + "',\r\n\t" +
                            "chrProductionOrder = '" + data[6] + "',\r\n\t" +
                            "PROYECTO = '" + data[7] + "',\r\n\t" +
                            "flMaxA = '" + data[8] + "',\r\n\t" +
                            "flMinA = '" + data[9] + "',\r\n\t" +
                            "flMaxB = '" + data[10] + "',\r\n\t" +
                            "flMinB = '" + data[11] + "',\r\n\t" +
                            "flAvarageA = '" + data[12] + "',\r\n\t" +
                            "flAvarageB = '" + data[13] + "'\r\n" +
                        "WHERE\r\n\t" +
                            "chrPress = '" + data[0] + "' AND\r\n\t" +
                            "chrTurn = '" + data[1] + "' AND\r\n\t" +
                            "dtProductionDate = '" + data[2] + "';";
                    try
                    {
                        SqlCommand myCommand = new SqlCommand(query, objConexion.establecerConexion());
                        SqlDataReader reader = myCommand.ExecuteReader();
                        while (reader.Read())
                        {
 
                        }
                        objConexion.cerrarConexion();
                        return true;
                    }
                    catch
                    {
                        MessageBox.Show("Error en base de datos");
                        objConexion.cerrarConexion();
                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }*/
        }
    }
}
