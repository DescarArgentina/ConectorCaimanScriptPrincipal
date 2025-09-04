using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Descar_Conector_Mbom
{
    internal class MaestroDeMateriales
    {
        public void LlenarMaestroDeMateriales(string excelOut, string connectionString)
        {
            int filExcel = 10;
            Dictionary<string, string> paresIdName = new Dictionary<string, string>();

            string queryMaestroMat = @"SELECT guest.Product.productId, guest.ProductRevision.name
                                       FROM guest.Occurrence
                                       JOIN guest.ProductRevision ON Occurrence.instancedRef = ProductRevision.id_Table
                                       JOIN guest.Product ON ProductRevision.masterRef = Product.id_Table									
	                                   order by Occurrence.id_Table asc";

            ejecucionSql(connectionString, queryMaestroMat, paresIdName);
            llenadoDeExcel(excelOut, filExcel, paresIdName);

            paresIdName.Clear();
        }

        private void ejecucionSql(string connectionString, string queryMaestroMat, Dictionary<string, string> paresIdName)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(queryMaestroMat, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string productId = reader.IsDBNull(0) ? string.Empty : reader.GetString(0);
                                string name = reader.IsDBNull(1) ? string.Empty : reader.GetString(1);

                                if (!paresIdName.ContainsKey(productId))
                                {
                                    paresIdName.Add(productId, name);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ea)
            {
                Utilidades.EscribirEnLog("Error en llenado de Planilla: 'Maestro de materiales': \n" + ea.Message);
            }
        }

        private void llenadoDeExcel(string excelOut, int filExcel, Dictionary<string, string> paresIdName)
        {
            try
            {
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                using (ExcelPackage excelPackage = new ExcelPackage(new System.IO.FileInfo(excelOut)))
                {
                    ExcelWorksheet worksheet = excelPackage.Workbook.Worksheets["Datos basicos"];

                    foreach (var par in paresIdName)
                    {
                        worksheet.Cells[filExcel, 1].Value = par.Key;

                        worksheet.Cells[filExcel, 6].Value = "Z";
                        worksheet.Cells[filExcel, 7].Value = par.Value;

                        worksheet.Cells[filExcel, 8].Value = "ES";
                        worksheet.Cells[filExcel, 9].Value = "UN";

                        filExcel++;
                    }

                    excelPackage.SaveAs(new System.IO.FileInfo(excelOut));
                    Utilidades.EscribirEnLog("Archivo de Excel Maestro de materiales cargado correctamente.");
                }
            }
            catch (Exception ea)
            {
                Utilidades.EscribirEnLog("ERRORR" +ea.Message);
                throw;
            }
            
        }
    }
}
