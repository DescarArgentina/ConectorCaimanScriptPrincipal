using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Descar_Conector_Mbom
{
    internal class ListaDeMateriales
    {
        public void llenarListaDeMateriales(string excelOut, string connectionString)
        {
            int filExcel = 5;

            Dictionary<string, string> paresIdNameMat = new Dictionary<string, string>();

            Dictionary<string, int> repeticiones = new Dictionary<string, int>();
            List<int> id_list = new List<int>();
            List<int?> ref_list = new List<int?>();
            List<string> product_list = new List<string>();
            List<string> concat_list = new List<string>();
            List<string> name_list = new List<string>();
            List<string> value_list = new List<string>();
            List<string> variant_list = new List<string>();
            HashSet<string> lineasImpresas = new HashSet<string>();


            string queryListMatCab = @"SELECT guest.ProductRevision.name, guest.Product.productId
                                        FROM guest.Occurrence
                                        JOIN guest.ProductRevision ON Occurrence.instancedRef = ProductRevision.id_Table
                                        JOIN guest.Product ON ProductRevision.masterRef = Product.id_Table
	                                    JOIN guest.UserValue_UserData ON Occurrence.id_Table = UserValue_UserData.id_father + 1 
                                        WHERE Occurrence.occurrenceRefs is not null
	                                    order by Occurrence.id_Table asc";

            string query = @"-- Primera consulta
                            
                            WITH FirstQuery AS (
                            SELECT
                            guest.Occurrence.id_Table as id_Table,
                            guest.Occurrence.instancedRef,
                            guest.ProductRevision.name,
                            guest.Product.productId,
                            COALESCE(UserValue_UserData.value, 'UNI') AS value,
                            CAST(Occurrence.parentRef as int) as parentRef
                            FROM
                            guest.Occurrence
                            JOIN guest.ProductRevision ON Occurrence.instancedRef = ProductRevision.id_Table
                            JOIN guest.Product ON ProductRevision.masterRef = Product.id_Table
                            LEFT JOIN guest.ProductInstance ON Occurrence.instanceRefs = guest.ProductInstance.id_Table
                            LEFT JOIN guest.Unit ON CAST(SUBSTRING(guest.ProductInstance.unitRef, 3, LEN(guest.ProductInstance.unitRef) - 2) AS INT) = guest.Unit.id_Table
                            LEFT JOIN guest.UserValue_UserData ON Unit.id_Table = UserValue_UserData.id_Father-1
                            ),

                            -- Segunda consulta
                            SecondQuery AS (
                            SELECT
                            guest.Occurrence.id_Table as id_Table,
                            guest.UserValue_UserData.value as variant
                            FROM
                            guest.Occurrence
                            JOIN guest.ProductRevision ON Occurrence.instancedRef = ProductRevision.id_Table
                            JOIN guest.Product ON ProductRevision.masterRef = Product.id_Table
                            JOIN guest.UserValue_UserData ON Occurrence.id_Table = UserValue_UserData.id_father + 1
                            WHERE
                            UserValue_UserData.title = 'bl_formula'
                            )

                            -- Unir las dos consultas
                            SELECT * FROM FirstQuery
                            JOIN SecondQuery ON FirstQuery.id_Table = SecondQuery.id_Table
                            ORDER BY
                            FirstQuery.parentRef,
                            FirstQuery.id_Table ASC;";


            using (SqlConnection connection = new SqlConnection(connectionString))
            using (ExcelPackage excelPackage = new ExcelPackage(excelOut))
            {
                ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
                ExcelWorksheet worksheet1 = excelPackage.Workbook.Worksheets["ListaMatPos"];

                try
                {
                    int id_Table = 0;
                    string? name = null;
                    string? productId = null;
                    int? parentRef = null;
                    string variant = "";
                    string? value = null;
                    int contador_Excel = 5;

                    connection.Open();


                    SqlCommand command1 = new SqlCommand(query, connection);
                    SqlDataReader reader1 = command1.ExecuteReader();
                    while (reader1.Read())
                    {
                        id_Table = reader1.GetInt32(0);
                        name = reader1.GetString(2);
                        productId = reader1.GetString(3);
                        parentRef = reader1.IsDBNull(5) ? 0 : reader1.GetInt32(5);
                        value = reader1.GetString(4);
                        variant = reader1.GetString(7);
                        variant_list.Add(variant);
                        id_list.Add(id_Table);
                        ref_list.Add(parentRef);
                        product_list.Add(productId);
                        name_list.Add(name);
                        value_list.Add(value);
                        concat_list.Add($"{name} {productId} {parentRef} {variant}");

                    }
                    foreach (string valor in concat_list)
                    {
                        if (repeticiones.ContainsKey(valor))
                        {
                            repeticiones[valor]++;
                        }
                        else
                        {
                            repeticiones[valor] = 1;
                        }
                    }


                    for (int i = 0; i < id_list.Count; i++)
                    {
                        int totalClavesUnicas;
                        if (i == 0)
                        {

                            totalClavesUnicas = 1;
                            worksheet1.Cells[contador_Excel, 1].Value = product_list[0];
                            worksheet1.Cells[contador_Excel, 2].Value = "A110";
                            worksheet1.Cells[contador_Excel, 3].Value = "3";
                            worksheet1.Cells[contador_Excel, 4].Value = "01";
                            worksheet1.Cells[contador_Excel, 5].Value = totalClavesUnicas * 10;
                            worksheet1.Cells[contador_Excel, 6].Value = "L";
                            worksheet1.Cells[contador_Excel, 11].Value = "xxxxx";
                            worksheet1.Cells[contador_Excel, 12].Value = "1";
                            worksheet1.Cells[contador_Excel, 15].Value = value_list[0];
                            worksheet1.Cells[contador_Excel, 18].Value = name_list[0];
                            contador_Excel++;

                        }
                        else
                        {
                            totalClavesUnicas = 0;
                        }

                        for (int j = 0; j < ref_list.Count; j++)
                        {
                            if (id_list[i] == ref_list[j])
                            {
                                string aux = name_list[j] + " " + product_list[j] + " " + ref_list[j] + " " + variant_list[j];
                                if (repeticiones.ContainsKey(aux))
                                {


                                    string lineaActual = $"Nombre: {name_list[j]}, ProductId: {product_list[j]}, Cantidad: {repeticiones[aux]}, idPadre: {product_list[i]}, variante: {variant_list[j]}";
                                    if (lineasImpresas.Add(lineaActual))
                                    {
                                        totalClavesUnicas++;
                                        worksheet1.Cells[contador_Excel, 1].Value = product_list[i];
                                        worksheet1.Cells[contador_Excel, 2].Value = "A110";
                                        worksheet1.Cells[contador_Excel, 3].Value = "3";
                                        worksheet1.Cells[contador_Excel, 4].Value = "01";
                                        worksheet1.Cells[contador_Excel, 5].Value = totalClavesUnicas * 10;
                                        worksheet1.Cells[contador_Excel, 6].Value = "L";
                                        worksheet1.Cells[contador_Excel, 11].Value = product_list[j];
                                        worksheet1.Cells[contador_Excel, 12].Value = repeticiones[aux];
                                        worksheet1.Cells[contador_Excel, 15].Value = value_list[j];
                                        worksheet1.Cells[contador_Excel, 18].Value = name_list[j];

                                        VarianteToFormula variantAFormula = new VarianteToFormula();
                                        string conversionAux = variantAFormula.varianteAformula(variant_list[j]);
                                        worksheet1.Cells[contador_Excel, 30].Value = conversionAux;

                                        contador_Excel++;
                                    }
                                }
                            }
                        }
                    }

                    excelPackage.SaveAs(new System.IO.FileInfo(excelOut));
                }
                catch (Exception ex)
                {
                    Utilidades.EscribirEnLog($"Error al completar la hoja ListMatPos en el Excel de Lista de Materiales. - {ex.Message}");
                }
            }

            ejecucionSqlMateriales(connectionString, queryListMatCab, paresIdNameMat);
            llenadoDeExcelListMatCab(excelOut, filExcel, paresIdNameMat);

            // Aca se libera la memoria que estaba ocupando el diccionario
            paresIdNameMat.Clear();
        }
        private void ejecucionSqlMateriales(string connectionString, string queryListMatCab, Dictionary<string, string> paresidName)
        {
            try
            {

                using (SqlConnection connection = new SqlConnection(connectionString))
                {

                    connection.Open();

                    using (SqlCommand command = new SqlCommand(queryListMatCab, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string productId = reader.IsDBNull(0) ? string.Empty : reader.GetString(0);
                                string name = reader.IsDBNull(1) ? string.Empty : reader.GetString(1);

                                if (!paresidName.ContainsKey(productId))
                                {
                                    paresidName.Add(productId, name);
                                }
                            }
                        }
                    }
                }

                Utilidades.EscribirEnLog("ejecucion SQL correcta de Planilla: 'Lista de materiales - Hoja: ListaMatCab'");
            }
            catch (Exception ea)
            {

                Utilidades.EscribirEnLog("Error en ejecucion SQL de Planilla: 'Lista de materiales - Hoja: ListaMatCab': \n" + ea.Message);
            }
        }

        private void llenadoDeExcelListMatCab(string excelOut, int filExcel, Dictionary<string, string> paresIdNameMat)
        {
            ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
            using (ExcelPackage excelPackage = new ExcelPackage(excelOut))
            {
                ExcelWorksheet worksheet = excelPackage.Workbook.Worksheets["ListaMatCab"];

                foreach (var par in paresIdNameMat)
                {
                    worksheet.Cells[filExcel, 1].Value = par.Value;
                    worksheet.Cells[filExcel, 2].Value = "A110";
                    worksheet.Cells[filExcel, 3].Value = "3";
                    worksheet.Cells[filExcel, 4].Value = "01";
                    worksheet.Cells[filExcel, 5].Value = "01.07.2023";
                    worksheet.Cells[filExcel, 6].Value = "1";
                    worksheet.Cells[filExcel, 7].Value = "UNI";

                    worksheet.Cells[filExcel, 8].Value = par.Key;
                    worksheet.Cells[filExcel, 9].Value = par.Key;

                    filExcel++;
                }

                try
                {
                    excelPackage.SaveAs(new FileInfo(excelOut));
                    Utilidades.EscribirEnLog("Archivo de Excel 'Lista de materiales - Hoja: ListaMatCab' cargado correctamente.");
                }
                catch (InvalidOperationException ea)
                {
                    Utilidades.EscribirEnLog($"Error al guardar 'Lista de materiales - Hoja: ListaMatCab' \n {ea.Message}");
                    throw;
                }
            }
        }
    }
}
