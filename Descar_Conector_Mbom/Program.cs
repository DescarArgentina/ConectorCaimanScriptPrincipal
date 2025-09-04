using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
<<<<<<< HEAD
using OfficeOpenXml;
using System.IO;
using System.Text.RegularExpressions;
=======
>>>>>>> cc9ec1ebd18a50033092e7d0ccbbb4bf7bba465a

namespace Descar_Conector_Mbom
{

    public static class Utilidades
    {
        public static void EscribirEnLog(string mensaje)
        {
            // Lógica para escribir en el log
<<<<<<< HEAD
            //string rutaLog = "\\\\192.168.0.5\\Conector\\logs\\log.txt";
            string rutaLog = "C:\\Conector para caiman\\Pruebas\\logs\\log.txt";
=======
            //string rutaLog = "C:\\DescarConector\\logs\\log.txt";
            string rutaLog = @"C:\Siemens\Conector\Logs\logs_ScriptPrincipal\log.txt";
>>>>>>> cc9ec1ebd18a50033092e7d0ccbbb4bf7bba465a
            File.AppendAllText(rutaLog, $"{DateTime.Now} - {mensaje}{Environment.NewLine}");
        }
    }
    class DataRow
    {
        public string NombreNodo { get; set; }
        public List<string> Atributos { get; set; }
        public XmlNode XmlNode { get; set; }
    }

    class program
    {
        public static async Task Main(string[] args)
        {

<<<<<<< HEAD
            string connectionStringMobom = "Server=DEPLM-07-PC\\SQLEXPRESS;Database=mbomCaiman;Trusted_Connection=True;";  // se debera usar la siguiente conexion: Server=localhost;Database={nombreDB};Trusted_Connection=True
            //string connectionStringMobom = "Server=TC\\TEAMCENTER;Database=mbomCaiman;User ID=descar;Password=Descar2;";
            //string connectionStringMobom = "Server=TC\\TEAMCENTER;Database=mbomCaiman;Trusted_Connection=True";
            //string connectionStringMobom = "Server=TC\\TEAMCENTER;Database=mbomCaiman;User ID=infodba;Password=infodba;";
            //string carpetaOrigen = "\\\\192.168.0.5\\Conector\\XML";
            string carpetaOrigen = "C:\\Conector para caiman\\Pruebas\\ExportMbom";
            //string carpetaDestino = "\\\\192.168.0.5\\Conector\\Exportados";
            string carpetaDestino = "C:\\Conector para caiman\\Pruebas\\MbomProcesada";
            //string carpetaCSV = "\\\\192.168.0.4\\Siemens";
            string carpetaCSV = "C:\\Conector para caiman\\Pruebas";
            string nameCarpeta = "C:\\Conector para caiman\\Pruebas\\ExportMbom"; // Aqui debera usar la ruta de la carpeta donde se exportara la mbom por parte de crucianelli
            //string nameCarpeta = "\\\\192.168.0.5\\Conector\\XML"; // Aqui debera usar la ruta de la carpeta donde se exportara la mbom por parte de crucianelli
=======
            string connectionStringMbom = "Server=SRV-PLM;Database=CostantiniIntermedia;User Id=infodba;Password=InfoCost1;";
            string nameCarpeta = @"C:\Siemens\Conector\Para_Procesar";
            string query = @"WITH CTE_Hierarchy AS (
    SELECT DISTINCT
        Occurrence.id_table,
        ProductRevision.name,
        Product.productId AS codigo,
        CAST(Occurrence.parentRef AS INT) AS parentRef,
        app.version AS uid,
        uud.value AS 'Fecha_Creacion',
        ProductRevision.revision
    FROM
        Occurrence
        LEFT JOIN ProductRevision ON Occurrence.instancedRef = ProductRevision.id_Table
        LEFT JOIN Product ON ProductRevision.masterRef = Product.id_Table
        LEFT JOIN ProductInstance ON Occurrence.instanceRefs = ProductInstance.id_Table
        INNER JOIN ApplicationRef_ProductRevision app ON app.id_Father = ProductRevision.id_Table
        LEFT JOIN UserValue_UserData uud 
            ON uud.id_Father = ProductRevision.id_Table + 1 AND uud.title = 'creation_date'
    GROUP BY
        ProductRevision.name, Product.productId, Occurrence.parentRef, Occurrence.id_table, 
        ProductRevision.id_Table, app.version, uud.value, ProductRevision.revision
)
SELECT DISTINCT
    COALESCE(Parent.name, '') AS ParentName,
    COALESCE(Parent.codigo, '') AS ParentCodigo,
    Child.name AS ChildName,
    Child.codigo AS ChildCodigo,
	sq3.Cantidad,
    Child.revision AS Revision,
    MAX(CASE WHEN uud.title = 'con4_Material' THEN uud.value ELSE '' END) AS 'Material',
    Child.Fecha_Creacion,
    MAX(CASE WHEN uud.title = 'con4_config1' THEN uud.value ELSE '' END) AS 'Config1',
    MAX(CASE WHEN uud.title = 'con4_Configuracion' THEN uud.value ELSE '' END) AS 'Configuracion',
    MAX(CASE WHEN uud.title = 'con4_Trat_superficial' THEN uud.value WHEN uud.title = 'con4_TS' THEN uud.value ELSE '' END) AS 'Tratamiento Superficial', 
    MAX(CASE WHEN uud.title = 'con4_Trat_Termico' THEN uud.value WHEN uud.title = 'con4_TT' THEN uud.value WHEN uud.title = 'con4_TratTermico' THEN uud.value ELSE '' END) AS 'Tratamiento Térmico',
    MAX(CASE WHEN uud.title = 'con4_Cod_proveedor' THEN uud.value WHEN uud.title = 'con4_CodProveedor' THEN uud.value WHEN uud.title = 'con4_Cod_Prov' THEN uud.value ELSE '' END) AS 'Codigo Proveedor',
    MAX(CASE WHEN uud.title = 'con4_Marca' THEN uud.value ELSE '' END) AS 'Marca',
    MAX(CASE WHEN uud.title = 'con4_Norma' THEN uud.value ELSE '' END) AS 'Norma',
    MAX(CASE WHEN uud.title = 'con4_Proveedor' THEN uud.value ELSE '' END) AS 'Proveedor',
    MAX(CASE WHEN uud.title = 'con4_Repuesto' THEN uud.value ELSE '' END) AS 'Repuesto',
    MAX(CASE WHEN uud.title = 'con4_Tipo_Componente' THEN uud.value WHEN uud.title = 'con4_TipoComponente' THEN uud.value ELSE '' END) AS 'Tipo Componente',
    MAX(CASE WHEN uud.title = 'con4_Criticidad' THEN uud.value ELSE '' END) AS 'Criticidad',
    MAX(CASE WHEN uud.title = 'con4_Ancho' THEN uud.value ELSE '' END) AS 'Ancho',
    MAX(CASE WHEN uud.title = 'con4_Diametro' THEN uud.value ELSE '' END) AS 'Diametro',
    MAX(CASE WHEN uud.title = 'con4_Espesor' THEN uud.value ELSE '' END) AS 'Espesor',
    MAX(CASE WHEN uud.title = 'con4_Forma' THEN uud.value ELSE '' END) AS 'Forma',
    MAX(CASE WHEN uud.title = 'con4_Largo' THEN uud.value ELSE '' END) AS 'Largo',
    MAX(CASE WHEN uud.title = 'con4_Estandar' THEN uud.value ELSE '' END) AS 'Estandar',
    MAX(CASE WHEN uud.title = 'con4_DiametroINT' THEN uud.value ELSE '' END) AS 'DiametroINT',
    MAX(CASE WHEN uud.title = 'con4_Terminacion' THEN uud.value ELSE '' END) AS 'Terminacion',
	MAX(CASE WHEN uud.title = 'con4_UnidadCompra' THEN uud.value ELSE '' END) AS 'UnidadCompra',
	COALESCE(sq4.UnidadMedida, '') AS 'UnidadMedida',
    MAX(CASE WHEN uud.title = 'con4_Peso3' THEN uud.value WHEN uud.title = 'con4_Peso2' THEN uud.value WHEN uud.title = 'con4_Peso' THEN uud.value ELSE '' END) AS 'Peso',
    CONCAT('http://srv-plm:3000/#/com.siemens.splm.clientfx.tcui.xrt.showObject?uid=',Child.uid) AS 'Link',
    CASE WHEN sq2.locationRef IS NOT NULL THEN CONCAT(CarpetaBase.Carpeta, REPLACE(sq2.locationRef, '%20', ' ')) ELSE '' END AS PDF_PATH,
    CASE WHEN sq1.file_qaf IS NULL THEN '' ELSE CONCAT(CarpetaBase.Carpeta, sq1.file_qaf) END AS QAF_PATH,
    NULL AS STATUS_ODOO,
    NULL AS RESPONSE_ODOO,
    NULL AS ID_ODOO,
	NULL AS ID_BOM_ODOO
FROM
    CTE_Hierarchy Child
LEFT JOIN CTE_Hierarchy Parent ON Child.parentRef = Parent.id_table
LEFT JOIN Form ON LEFT(form.name, CHARINDEX('/', form.name) - 1) = Child.codigo
LEFT JOIN UserValue_UserData uud ON Form.id_Table + 1 = uud.id_Father
LEFT JOIN DataSet ds ON ds.name = REPLACE(Form.name, '/','-') AND ds.type = 'PDF'
LEFT JOIN (
    SELECT productId, RIGHT(locationRef,(LEN(locationRef) - CHARINDEX('\', locationRef))) AS FILE_QAF 
    FROM Product p
    INNER JOIN ProductRevision pr on pr.masterRef = p.id_Table
    INNER JOIN DataSet ds on ds.name = CONCAT(p.productId,'-',pr.revision)
    INNER JOIN ExternalFile ef on ds.memberRefs LIKE CONCAT('#id',ef.id_Table,'%')
    WHERE locationRef LIKE '%preview%'
) sq1 ON Child.codigo = sq1.productId
LEFT JOIN (
    SELECT pr1.name, pr1.id_Table AS id, pr2.id_Table, RIGHT(ef.locationRef,LEN(ef.locationRef) - CHARINDEX('\', locationRef)) as locationRef, p.productId 
    FROM ProductRevision pr1
    INNER JOIN ProductRevision pr2 ON pr1.id + 1 = pr2.id
    INNER JOIN AssociatedDataSet ad ON ad.id_Table BETWEEN pr1.id_Table AND pr2.id_Table AND ad.role = 'IMAN_specification'
    INNER JOIN Dataset ds ON ds.id_Table = RIGHT(ad.dataSetRef, LEN(ad.dataSetRef) - CHARINDEX ('d', ad.dataSetRef))
    INNER JOIN ExternalFile ef ON ds.memberRefs LIKE '#id' + CAST(ef.id_Table AS VARCHAR(10))
    INNER JOIN Product p ON p.id_Table = pr1.masterRef
    WHERE ef.format = 'pdf'
) sq2 ON sq2.productId = Child.codigo
LEFT JOIN (
    SELECT
        sub.productId,
        MAX(sub.CantidadCalc) AS Cantidad
    FROM (
        SELECT
            p.productId,
            CASE
                WHEN pr.subType = 'Con4_MatPrimaRevision'
                    THEN uvud.value
                ELSE CAST(COUNT(*) AS varchar)
            END AS CantidadCalc
        FROM Product p
        INNER JOIN ProductRevision pr ON p.id_Table = pr.masterRef
        INNER JOIN Occurrence o ON o.instancedRef = pr.id_Table
        INNER JOIN UserValue_UserData uvud ON uvud.id_Father = o.id_Table + 2
        WHERE uvud.title = 'Quantity'
        GROUP BY p.productId, pr.subType, uvud.value
    ) AS sub
    GROUP BY sub.productId
) sq3 ON sq3.productId = Child.codigo
LEFT JOIN (
SELECT productId, value as UnidadMedida FROM Product p 
INNER JOIN ProductRevision pr ON p.id_Table = pr.masterRef
INNER JOIN Unit u ON '#id'+CAST(u.id_Table AS nvarchar) = p.unitRef 
INNER JOIN UserValue_UserData uv_udU ON uv_udU.id_Father = u.id_Table + 1
) sq4 ON sq4.productId = Child.codigo
CROSS APPLY (
    SELECT TOP 1 CONCAT('C:\Siemens\Conector\Para_Procesar\', (REPLACE(uud2.value, '/','_'), '\') AS Carpeta
    FROM Product p2
    INNER JOIN ProductRevision pr2 ON pr2.masterRef = p2.id_Table
    INNER JOIN Occurrence o2 ON o2.instancedRef = pr2.id_Table
    INNER JOIN UserValue_UserData uud2 ON pr2.id_Table + 1 = uud2.id_Father
    WHERE o2.parentRef IS NULL AND title = 'object_string'

) CarpetaBase
GROUP BY
    Parent.name,
    Parent.codigo,
    Child.name,
    Child.codigo,
	sq3.Cantidad,
    Child.uid,
    Child.Fecha_Creacion,
    Child.revision,
    ds.name,
    ds.type,
    sq1.FILE_QAF,
    sq2.locationRef,
    CarpetaBase.Carpeta,
	sq4.UnidadMedida
";
>>>>>>> cc9ec1ebd18a50033092e7d0ccbbb4bf7bba465a

            try
            {
                if (Directory.Exists(nameCarpeta)) // Si existe la carpeta donde se buscará el XM
                {
<<<<<<< HEAD
                    string NCI = obtenerNCI(connectionStringMobom);
                    int contador = obtenerContador(connectionStringMobom);
                    Console.WriteLine( NCI );
=======
                    
>>>>>>> cc9ec1ebd18a50033092e7d0ccbbb4bf7bba465a
                    string[] archivos = Directory.GetFiles(nameCarpeta); // se toman los archivos internos de la carpeta

                    if (archivos.Length > 0)
                    {
                        string rutaUnicoXml = archivos[0];
<<<<<<< HEAD
                        string nombreXml = Path.GetFileName(rutaUnicoXml);
=======
                        string nombreXml = Path.GetFileName(rutaUnicoXml);                        
>>>>>>> cc9ec1ebd18a50033092e7d0ccbbb4bf7bba465a

                        if (!string.IsNullOrEmpty(rutaUnicoXml)) // Se comprueba que efectivamente encontro un unico archivo xml dentro de la carpeta
                        {
                            bool ban = true;
                            XmlDocument xmlDoc = new XmlDocument();
<<<<<<< HEAD

                            try
=======
                            int maxIntentos = 10; // Número máximo de intentos
                            int intento = 0;
                            bool cargadoExitosamente = false;

                            while (intento < maxIntentos && !cargadoExitosamente)
>>>>>>> cc9ec1ebd18a50033092e7d0ccbbb4bf7bba465a
                            {
                                try
                                {
                                    xmlDoc.Load(rutaUnicoXml); // Intentar cargar el XML
                                    cargadoExitosamente = true; // Si llega aquí, la carga fue exitosa
                                }
                                catch (Exception ex)
                                {
                                    intento++;
                                    Utilidades.EscribirEnLog($"Intento {intento} de {maxIntentos} fallido al cargar el archivo XML. Error: {ex.Message}");

                                    if (intento >= maxIntentos)
                                    {
                                        Utilidades.EscribirEnLog("No se pudo cargar el archivo XML después de múltiples intentos.");
                                        return; // Finalizar si se agotaron los intentos
                                    }

                                    // Opcional: Esperar un momento antes de reintentar
                                    System.Threading.Thread.Sleep(3000); // 1000 ms = 1 segundo
                                }
                            }

                            // Aquí puedes continuar con el procesamiento si la carga fue exitosa
                            if (cargadoExitosamente)
                            {
                                // Procesar el archivo XML
                                Utilidades.EscribirEnLog("Archivo XML cargado exitosamente.");
                            }

                        try
                            {
                                using (SqlConnection connection = new SqlConnection(connectionStringMbom))
                                {
                                    connection.Open();
                                    XmlNode root = xmlDoc.DocumentElement;
                                    Dictionary<string, List<DataRow>> groupedDataRows = new Dictionary<string, List<DataRow>>();

                                    if (ParseNode(root, groupedDataRows))
                                    {

                                        if (ban)
                                        {
                                            BorrarTabla(connection, groupedDataRows);
                                            ban = false;
                                        }
                                        CreateTable(connection, groupedDataRows);
                                        InsertData(connection, groupedDataRows);
                                        // Crear o poblar tabla Costantini_INTERCAMBIO
                                        try
                                        {
                                              string checkTableQuery = @"
IF OBJECT_ID('Costantini_INTERCAMBIO', 'U') IS NULL
    CREATE TABLE Costantini_INTERCAMBIO (
        ParentName NVARCHAR(255),
        ParentCodigo NVARCHAR(100),
        ChildName NVARCHAR(255),
        ChildCodigo NVARCHAR(100),
        Cantidad FLOAT,
        Revision NVARCHAR(10),
        Material NVARCHAR(100),
        Fecha_Creacion DATETIME,
        Config1 NVARCHAR(100),
        Configuracion NVARCHAR(100),
        Tratamiento_Superficial NVARCHAR(100),
        Tratamiento_Termico NVARCHAR(100),
        Codigo_Proveedor NVARCHAR(100),
        Marca NVARCHAR(100),
        Norma NVARCHAR(100),
        Proveedor NVARCHAR(100),
        Repuesto NVARCHAR(50),
        Tipo_Componente NVARCHAR(100),
        Criticidad NVARCHAR(100),
        Ancho NVARCHAR(50),
        Diametro NVARCHAR(50),
        Espesor NVARCHAR(50),
        Forma NVARCHAR(50),
        Largo NVARCHAR(50),
        Estandar NVARCHAR (100),
        DiametroINT NVARCHAR(50),
        Terminacion NVARCHAR (50),
        UnidadCompra NVARCHAR(50),
        UnidadMedida NVARCHAR(50),
        Peso NVARCHAR (50),
        Link NVARCHAR(500),
        STATUS_ODOO NVARCHAR(50) DEFAULT 'PENDIENTE',
        RESPONSE_ODOO NVARCHAR(MAX),
        ID_ODOO INT,
        ID_BOM_ODOO INT,
        PDF_PATH NVARCHAR(MAX),
        QAF_PATH NVARCHAR(MAX)
    );
";

 

                                            using (SqlCommand cmd = new SqlCommand(checkTableQuery, connection))
                                            {
                                                cmd.ExecuteNonQuery();
                                                cmd.CommandTimeout = 60000;
                                            }

                                            string insertQuery = @"
WITH CTE_Hierarchy AS (
    SELECT DISTINCT
        Occurrence.id_table,
        ProductRevision.name,
        Product.productId AS codigo,
        CAST(Occurrence.parentRef AS INT) AS parentRef,
        app.version AS uid,
        uud.value AS 'Fecha_Creacion',
        ProductRevision.revision
    FROM
        Occurrence
        LEFT JOIN ProductRevision ON Occurrence.instancedRef = ProductRevision.id_Table
        LEFT JOIN Product ON ProductRevision.masterRef = Product.id_Table
        LEFT JOIN ProductInstance ON Occurrence.instanceRefs = ProductInstance.id_Table
        INNER JOIN ApplicationRef_ProductRevision app ON app.id_Father = ProductRevision.id_Table
        LEFT JOIN UserValue_UserData uud 
            ON uud.id_Father = ProductRevision.id_Table + 1 AND uud.title = 'creation_date'
    GROUP BY
        ProductRevision.name, Product.productId, Occurrence.parentRef, Occurrence.id_table, 
        ProductRevision.id_Table, app.version, uud.value, ProductRevision.revision
)
INSERT INTO Costantini_INTERCAMBIO (
    ParentName, ParentCodigo, ChildName, ChildCodigo, Cantidad, Revision,
    Material, Fecha_Creacion,
    Config1, Configuracion, Tratamiento_Superficial, Tratamiento_Termico,
    Codigo_Proveedor, Marca, Norma, Proveedor, Repuesto, Tipo_Componente,
    Criticidad, Ancho, Diametro, Espesor, Forma, Largo, Estandar, DiametroINT, Terminacion, 
    UnidadCompra, UnidadMedida, Peso,
    Link, PDF_PATH, QAF_PATH,
    STATUS_ODOO, RESPONSE_ODOO, ID_ODOO, ID_BOM_ODOO
)
SELECT DISTINCT
    COALESCE(Parent.name, '') AS ParentName,
    COALESCE(Parent.codigo, '') AS ParentCodigo,
    Child.name AS ChildName,
    Child.codigo AS ChildCodigo,
	sq3.Cantidad,
    Child.revision AS Revision,
    MAX(CASE WHEN uud.title = 'con4_Material' THEN uud.value ELSE '' END) AS 'Material',
    Child.Fecha_Creacion,
    MAX(CASE WHEN uud.title = 'con4_config1' THEN uud.value ELSE '' END) AS 'Config1',
    MAX(CASE WHEN uud.title = 'con4_Configuracion' THEN uud.value ELSE '' END) AS 'Configuracion',
    MAX(CASE WHEN uud.title = 'con4_Trat_superficial' THEN uud.value WHEN uud.title = 'con4_TS' THEN uud.value ELSE '' END) AS 'Tratamiento Superficial', 
    MAX(CASE WHEN uud.title = 'con4_Trat_Termico' THEN uud.value WHEN uud.title = 'con4_TT' THEN uud.value WHEN uud.title = 'con4_TratTermico' THEN uud.value ELSE '' END) AS 'Tratamiento Térmico',
    MAX(CASE WHEN uud.title = 'con4_Cod_proveedor' THEN uud.value WHEN uud.title = 'con4_CodProveedor' THEN uud.value WHEN uud.title = 'con4_Cod_Prov' THEN uud.value ELSE '' END) AS 'Codigo Proveedor',
    MAX(CASE WHEN uud.title = 'con4_Marca' THEN uud.value ELSE '' END) AS 'Marca',
    MAX(CASE WHEN uud.title = 'con4_Norma' THEN uud.value ELSE '' END) AS 'Norma',
    MAX(CASE WHEN uud.title = 'con4_Proveedor' THEN uud.value ELSE '' END) AS 'Proveedor',
    MAX(CASE WHEN uud.title = 'con4_Repuesto' THEN uud.value ELSE '' END) AS 'Repuesto',
    MAX(CASE WHEN uud.title = 'con4_Tipo_Componente' THEN uud.value WHEN uud.title = 'con4_TipoComponente' THEN uud.value ELSE '' END) AS 'Tipo Componente',
    MAX(CASE WHEN uud.title = 'con4_Criticidad' THEN uud.value ELSE '' END) AS 'Criticidad',
    MAX(CASE WHEN uud.title = 'con4_Ancho' THEN uud.value ELSE '' END) AS 'Ancho',
    MAX(CASE WHEN uud.title = 'con4_Diametro' THEN uud.value ELSE '' END) AS 'Diametro',
    MAX(CASE WHEN uud.title = 'con4_Espesor' THEN uud.value ELSE '' END) AS 'Espesor',
    MAX(CASE WHEN uud.title = 'con4_Forma' THEN uud.value ELSE '' END) AS 'Forma',
    MAX(CASE WHEN uud.title = 'con4_Largo' THEN uud.value ELSE '' END) AS 'Largo',
    MAX(CASE WHEN uud.title = 'con4_Estandar' THEN uud.value ELSE '' END) AS 'Estandar',
    MAX(CASE WHEN uud.title = 'con4_DiametroINT' THEN uud.value ELSE '' END) AS 'DiametroINT',
    MAX(CASE WHEN uud.title = 'con4_Terminacion' THEN uud.value ELSE '' END) AS 'Terminacion',
	MAX(CASE WHEN uud.title = 'con4_UnidadCompra' THEN uud.value ELSE '' END) AS 'UnidadCompra',
	COALESCE(sq4.UnidadMedida, '') AS 'UnidadMedida',
    MAX(CASE WHEN uud.title = 'con4_Peso3' THEN uud.value WHEN uud.title = 'con4_Peso2' THEN uud.value WHEN uud.title = 'con4_Peso' THEN uud.value ELSE '' END) AS 'Peso',
    CONCAT('http://srv-plm:3000/#/com.siemens.splm.clientfx.tcui.xrt.showObject?uid=',Child.uid) AS 'Link',
    CASE WHEN sq2.locationRef IS NOT NULL THEN CONCAT(CarpetaBase.Carpeta, REPLACE(sq2.locationRef, '%20', ' ')) ELSE '' END AS PDF_PATH,
    CASE WHEN sq1.file_qaf IS NULL THEN '' ELSE CONCAT(CarpetaBase.Carpeta, sq1.file_qaf) END AS QAF_PATH,
    NULL AS STATUS_ODOO,
    NULL AS RESPONSE_ODOO,
    NULL AS ID_ODOO,
    NULL AS ID_BOM_ODOO
FROM
    CTE_Hierarchy Child
LEFT JOIN CTE_Hierarchy Parent ON Child.parentRef = Parent.id_table
LEFT JOIN Form ON LEFT(form.name, CHARINDEX('/', form.name) - 1) = Child.codigo
LEFT JOIN UserValue_UserData uud ON Form.id_Table + 1 = uud.id_Father
LEFT JOIN DataSet ds ON ds.name = REPLACE(Form.name, '/','-') AND ds.type = 'PDF'
LEFT JOIN (
    SELECT productId, RIGHT(locationRef,(LEN(locationRef) - CHARINDEX('\', locationRef))) AS FILE_QAF 
    FROM Product p
    INNER JOIN ProductRevision pr on pr.masterRef = p.id_Table
    INNER JOIN DataSet ds on ds.name = CONCAT(p.productId,'-',pr.revision)
    INNER JOIN ExternalFile ef on ds.memberRefs LIKE CONCAT('#id',ef.id_Table,'%')
    WHERE locationRef LIKE '%preview%'
) sq1 ON Child.codigo = sq1.productId
LEFT JOIN (
    SELECT pr1.name, pr1.id_Table AS id, pr2.id_Table, RIGHT(ef.locationRef,LEN(ef.locationRef) - CHARINDEX('\', locationRef)) as locationRef, p.productId 
    FROM ProductRevision pr1
    INNER JOIN ProductRevision pr2 ON pr1.id + 1 = pr2.id
    INNER JOIN AssociatedDataSet ad ON ad.id_Table BETWEEN pr1.id_Table AND pr2.id_Table AND ad.role = 'IMAN_specification'
    INNER JOIN Dataset ds ON ds.id_Table = RIGHT(ad.dataSetRef, LEN(ad.dataSetRef) - CHARINDEX ('d', ad.dataSetRef))
    INNER JOIN ExternalFile ef ON ds.memberRefs LIKE '#id' + CAST(ef.id_Table AS VARCHAR(10))
    INNER JOIN Product p ON p.id_Table = pr1.masterRef
    WHERE ef.format = 'pdf'
) sq2 ON sq2.productId = Child.codigo
LEFT JOIN (
    SELECT
        sub.productId,
        MAX(sub.CantidadCalc) AS Cantidad
    FROM (
        SELECT
            p.productId,
            CASE
                WHEN pr.subType = 'Con4_MatPrimaRevision'
                    THEN uvud.value
                ELSE CAST(COUNT(*) AS varchar)
            END AS CantidadCalc
        FROM Product p
        INNER JOIN ProductRevision pr ON p.id_Table = pr.masterRef
        INNER JOIN Occurrence o ON o.instancedRef = pr.id_Table
        INNER JOIN UserValue_UserData uvud ON uvud.id_Father = o.id_Table + 2
        WHERE uvud.title = 'Quantity'
        GROUP BY p.productId, pr.subType, uvud.value
    ) AS sub
    GROUP BY sub.productId
) sq3 ON sq3.productId = Child.codigo
LEFT JOIN (
SELECT productId, value as UnidadMedida FROM Product p 
INNER JOIN ProductRevision pr ON p.id_Table = pr.masterRef
INNER JOIN Unit u ON '#id'+CAST(u.id_Table AS nvarchar) = p.unitRef 
INNER JOIN UserValue_UserData uv_udU ON uv_udU.id_Father = u.id_Table + 1
) sq4 ON sq4.productId = Child.codigo
CROSS APPLY (
    SELECT TOP 1 CONCAT('C:\Siemens\Conector\Para_Procesar\', REPLACE(uud2.value, '/','_'), '\') AS Carpeta
    FROM Product p2
    INNER JOIN ProductRevision pr2 ON pr2.masterRef = p2.id_Table
    INNER JOIN Occurrence o2 ON o2.instancedRef = pr2.id_Table
    INNER JOIN UserValue_UserData uud2 ON pr2.id_Table + 1 = uud2.id_Father
    WHERE o2.parentRef IS NULL AND title = 'object_string'

) CarpetaBase
GROUP BY
    Parent.name,
    Parent.codigo,
    Child.name,
    Child.codigo,
	sq3.Cantidad,
    Child.uid,
    Child.Fecha_Creacion,
    Child.revision,
    ds.name,
    ds.type,
    sq1.FILE_QAF,
    sq2.locationRef,
    CarpetaBase.Carpeta,
	sq4.UnidadMedida
";


                                            using (SqlCommand cmd = new SqlCommand(insertQuery, connection))
                                            {
                                                int rows = cmd.ExecuteNonQuery();
                                                Utilidades.EscribirEnLog($"✅ Tabla Costantini_INTERCAMBIO actualizada con {rows} filas nuevas.");
                                            }
                                        }
                                        catch (Exception ex)
                                        {
                                            Utilidades.EscribirEnLog($"❌ Error al poblar Costantini_INTERCAMBIO: {ex.Message}");
                                        }

                                    }
                                }


<<<<<<< HEAD

                                //Mover el archivo XML a la carpeta ya procesada

                                //Rutas y nombres de archivos

=======
                                // Rutas y nombres de archivos
                                string carpetaOrigen = @"C:\Siemens\Conector\Para_Procesar";
                                string carpetaDestino = @"C:\Siemens\Conector\Procesados";
>>>>>>> cc9ec1ebd18a50033092e7d0ccbbb4bf7bba465a

                                Utilidades.EscribirEnLog(nombreXml);
                                string nombreArchivo = nombreXml;

                                //Obtener la fecha actual en un formato que se puede usar en un nombre de archivo
                                string fechaActual = DateTime.Now.ToString("yyyy-MM-dd-HH.mm.ss");

                                //Combinar la ruta de destino con el nuevo nombre del archivo
                                string nuevoNombre = $"{fechaActual}-{nombreArchivo}";

                                //Combinar las rutas completas de origen y destino
                                string rutaCompletaOrigen = Path.Combine(carpetaOrigen, nombreArchivo);
                                string rutaCompletaDestino = Path.Combine(carpetaDestino, nuevoNombre);
                                Utilidades.EscribirEnLog("--- LLAMANDO A LA API ---");
                                await EjecutarAPI();
                                Utilidades.EscribirEnLog("--- API FINALIZÓ ---");
                                
                                //try
                                //{
                                //    Utilidades.EscribirEnLog("--- LLAMANDO A LA API ---");
                                //    await EjecutarAPI();
                                //}
                                //catch (Exception ea)
                                //{
                                //    Utilidades.EscribirEnLog($"Error al llamar a la API. - {ea.Message}");
                                //}
                                try
                                {
<<<<<<< HEAD
                                    //Mover el archivo a la carpeta de destino con el nuevo nombre
                                    File.Move(rutaCompletaOrigen, rutaCompletaDestino);
                                    Utilidades.EscribirEnLog($"Archivo movido correctamente a: {rutaCompletaDestino}");
=======
                                    Utilidades.EscribirEnLog("--- MOVIENDO ARCHIVOS ---");
                                    MoverArchivos(nombreXml);
                                    Utilidades.EscribirEnLog("--- MOVER ARCHIVOS FINALIZÓ ---");
>>>>>>> cc9ec1ebd18a50033092e7d0ccbbb4bf7bba465a
                                }
                                catch (Exception ea)
                                {
                                    Utilidades.EscribirEnLog($"Error al mover archivos: " + ea.Message);
                                }

                            }
                            catch (Exception ea)
                            {
                                Utilidades.EscribirEnLog($"Error controlado en la carga de XML - mbom a la base de datos. - {ea.Message}");
                            }

<<<<<<< HEAD
                            try
                            {
                                armadoCSVItems(connectionStringMobom, carpetaCSV, NCI);
                                armadoCSVEstructuras(connectionStringMobom, NCI, carpetaCSV);
                                actualizarNCI(connectionStringMobom, contador);
                            }
                            catch (Exception ex)
                            {
                                Utilidades.EscribirEnLog(ex.Message);
                            }



                            // ------------------------------------------- MBOM ----------------------------------------------------------
                            // Maestro de materiales
                            //string excelOutMaestroDeMateriales = "C:\\DescarConector\\Export_Excel-SAP\\Planilla_MaestroDeMateriales.xlsx";
                            //limpiarPlanilla(excelOutMaestroDeMateriales,9);
                            //MaestroDeMateriales maesMat = new MaestroDeMateriales();
                            //maesMat.LlenarMaestroDeMateriales(excelOutMaestroDeMateriales, connectionStringMobom);

                            ////Lista de materiales
                            //string excelOutListaDeMat = "C:\\DescarConector\\Export_Excel-SAP\\Planilla_ListaDeMateriales.xlsx";
                            //limpiarPlanilla(excelOutListaDeMat,4);
                            //ListaDeMateriales listMat = new ListaDeMateriales();
                            //listMat.llenarListaDeMateriales(excelOutListaDeMat, connectionStringMobom);


                            //HojaVariantes hojaVariantes = new HojaVariantes();
                            //// Planilla Source Caracteristica
                            //string excelOutCaracteristica = "C:\\DescarConector\\Export_Excel-SAP\\Planilla_DataForCaracteristica.xlsx";
                            //limpiarPlanilla(excelOutCaracteristica, 10);
                            //hojaVariantes.variante_crucianellli_data_for_caracteristica_Hoja_valor_caracteristica(excelOutCaracteristica, connectionStringMobom);
                            //hojaVariantes.variante_crucianellli_data_for_caracteristica_Hoja_Denominaciones(excelOutCaracteristica, connectionStringMobom);

                            //// Planilla Source Clase
                            //string excelOutClase = "C:\\DescarConector\\Export_Excel-SAP\\Planilla_DataForClase.xlsx";
                            //limpiarPlanilla(excelOutClase, 10);
                            //hojaVariantes.crucianelli_variante_data_for_clase(excelOutClase, connectionStringMobom);


=======
>>>>>>> cc9ec1ebd18a50033092e7d0ccbbb4bf7bba465a
                        }
                    }
                }
            }
            catch (Exception ea)
            {
                Utilidades.EscribirEnLog($"Fallo total en la carga y llenado de planillas MBOM. Error: {ea.Message}");
            }
        }

<<<<<<< HEAD

        // Limpia la planilla antes de llenar con otra
        public static void limpiarPlanilla(string rutaExcel, int filaDeComienzo)
        {
            // Establecer el contexto de la licencia de EPPlus
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial; // O Commercial si tienes una licencia comercial                
            using (var excelPackage = new ExcelPackage(new System.IO.FileInfo(rutaExcel)))
            {
                // Iterar sobre todas las hojas del libro
                foreach (var worksheet in excelPackage.Workbook.Worksheets)
                {
                    // Encontrar la última fila con datos en la hoja de cálculo
                    int lastRow = worksheet.Dimension.End.Row;
                    // Encontrar la última columna con datos en la hoja de cálculo
                    int lastColumn = worksheet.Dimension.End.Column;

                    // Borrar el contenido desde la fila especificada hasta la última fila y columna con datos
                    for (int row = filaDeComienzo; row <= lastRow; row++)
                    {
                        for (int col = 1; col <= lastColumn; col++)
                        {
                            worksheet.Cells[row, col].Value = null;
                        }
                    }
                }

                // Guardar los cambios en el archivo Excel
                excelPackage.Save();
            }

            Console.WriteLine("Planilla limpiada exitosamente en todas las hojas.");
        }

        public static string obtenerNCI(string connectionString)
        {
            try
            {
                string nci = string.Empty;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Consulta SQL
                    string query = @"SELECT CONCAT(NCI,'-',Cantidad) AS con FROM Contador;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Ajustar el CommandTimeout a 180 segundos (3 minutos) o más según lo necesites
                        //command.CommandTimeout = 180; // Puedes ajustar el tiempo aquí
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                nci = Convert.ToString(reader["con"]);
                            }

                        }
                    }
                }
                return nci;
            }
            catch
            {
                return "";
            }
        }

        public static int obtenerContador(string connectionString)
        {
            try
            {
                int contador = 0;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Consulta SQL
                    string query = @"SELECT Cantidad FROM Contador;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Ajustar el CommandTimeout a 180 segundos (3 minutos) o más según lo necesites
                        //command.CommandTimeout = 180; // Puedes ajustar el tiempo aquí
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                contador = Convert.ToInt32(reader["Cantidad"]);
                            }

                        }
                    }
                }
                return contador;
            }
            catch
            {
                return 0;
            }
        }

        public static void actualizarNCI (string connectionString, int contador)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Consulta SQL con parámetro
                    string query = "UPDATE Contador SET Cantidad = @contador;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Usamos parámetros para mayor seguridad
                        command.Parameters.AddWithValue("@contador", contador + 1);

                        // Ejecutar el comando
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                // Aquí puedes manejar el error o registrar el mensaje de la excepción
                Console.WriteLine($"Error: {ex.Message}");
            }

        }

        public static void armadoCSVEstructuras(string connectionString, string NCI, string ruta)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Consulta SQL
                    string query = @"
                SELECT DISTINCT
    CASE WHEN Occurrence.parentRef IS NULL THEN NULL ELSE ProductParent.productId END as padre,
    Product.productId AS hijo,
	uud.value AS 'Numero de Busqueda',
	SUM(CAST(uud1.value AS float)) AS Cantidad 

FROM
    Occurrence
JOIN 
    ProductRevision ON Occurrence.instancedRef = ProductRevision.id_Table
JOIN 
    Product ON ProductRevision.masterRef = Product.id_Table
LEFT JOIN 
    ProductInstance ON Occurrence.instanceRefs = ProductInstance.id_Table
--LEFT JOIN 
    --Unit ON CAST(SUBSTRING(ProductInstance.unitRef, 3, LEN(ProductInstance.unitRef) - 2) AS INT) = Unit.id_Table
LEFT JOIN 
    Occurrence ParentOccurrence ON Occurrence.parentRef = ParentOccurrence.id_Table -- Auto-relación con la tabla Occurrence para obtener el padre
LEFT JOIN 
    ProductRevision ParentProductRevision ON ParentOccurrence.instancedRef = ParentProductRevision.id_Table -- Relaciona el producto del padre
LEFT JOIN 
    Product ProductParent ON ParentProductRevision.masterRef = ProductParent.id_Table -- Relaciona el productId del padre
LEFT JOIN 
    UserValue_UserData uud ON Occurrence.id_Table = uud.id_father - 2 AND uud.title = 'SequenceNumber'
LEFT JOIN 
	UserValue_UserData uud1 ON Occurrence.id_Table = uud1.id_father - 2 AND uud1.title = 'Quantity'
--WHERE Product.productId = 101179
GROUP BY 
    ProductRevision.name, ProductRevision.revision, Product.productId, 
    CASE WHEN Occurrence.parentRef IS NULL THEN NULL ELSE ProductParent.productId END,
    CASE WHEN Occurrence.parentRef IS NULL THEN NULL ELSE ParentProductRevision.revision END,
    Occurrence.parentRef, Product.id_Table
	, uud.value, uud1.value;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Ajustar el CommandTimeout a 180 segundos (3 minutos) o más según lo necesites
                        command.CommandTimeout = 80; // Puedes ajustar el tiempo aquí

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            // Ruta del archivo CSV
                            string filePath = $"{ruta}\\Estructuras{NCI}.csv";

                            using (StreamWriter writer = new StreamWriter(filePath))
                            {
                                // Escribir encabezados
                                //writer.WriteLine("ProductId,Revision,Name,Cantidad,ParentProductId,ParentRevision,ParentRef,Nivel");

                                // Contador para depuración
                                int rowCount = 0;

                                // Escribir cada fila de la consulta en el archivo CSV
                                while (reader.Read())
                                {
                                    string padre = reader["padre"] != DBNull.Value ? reader["padre"].ToString() : "";
                                    if (padre != "")
                                    {
                                        string row = $"{padre};{reader["hijo"]};{reader["Cantidad"]};;{reader["Numero de busqueda"]};{NCI}";
                                        writer.WriteLine(row);
                                    }
                                    rowCount++; // Contador de filas procesadas
                                }

                                // Mensaje de confirmación
                                Console.WriteLine($"CSV creado exitosamente con {rowCount} filas.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Controlar cualquier excepción
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        public static void armadoCSVItems(string connectionString, string ruta, string NCI)
        {
            Dictionary<string, int> tipoToCodigo = new Dictionary<string, int>
        {
            { "M.Prima", 1 },
            { "M.Comerc", 2 },
            { "M.Obra", 3 },
            { "Partes y P.", 4 },
            { "Prod.Terminados", 5 }
        };
            Dictionary<string, int> jerarquiaToCodigo = new Dictionary<string, int>
        {
            { "ACEROS - MATERIA PRIMA", 1 },
            { "ADMINISTRACION", 51 },
            { "AUTOPARTES", 2 },
            { "AUTOPROPULSADOS", 35 },
            { "CABLEADOS", 50 },
            { "CARPETA PINTURA", 99 },
            { "CHALLENGER", 34 },
            { "ELECTRONICA", 49 },
            { "ELEMENTOS DE FIBRA DE CARBONO", 48 },
            { "ELEMENTOS DE FIBRA DE VIDRIO", 5 },
            { "ELEMENTOS DE GOMA", 6 },
            { "ELEMENTOS DE GRILON / APM", 39 },
            { "ELEMENTOS DE PULVERIZACION", 7 },
            { "ELEMENTOS DE SUJECION", 8 },
            { "ESTRUCTURA MBOM", 52 },
            { "EXCLUSIVO REPUESTOS", 53 },
            { "FERRETERÖA", 9 },
            { "HIDRAULICA", 10 },
            { "IDENTIFICACION DE PRODUCTOS", 43 },
            { "INSUMOS INDUSTRIALES", 11 },
            { "KITS", 20 },
            { "MECANIZADO", 44 },
            { "NEUMATICA", 13 },
            { "OTROS", 21 },
            { "PIEZAS DE CHAPA", 14 },
            { "PIEZAS DE FUNDICION", 15 },
            { "PIEZAS FORJADAS", 47 },
            { "PLASTICOS Y BAQUELITAS", 45 },
            { "PRODUCTO TERMINADO", 16 },
            { "RESORTES", 17 },
            { "SEMIELABORADOS", 12 },
            { "SERIE A - 2000 LTS.", 30 },
            { "SERIE A - 3000 LTS.", 31 },
            { "SERIE B - 2000 LTS.", 32 },
            { "SERIE B - 3000 LTS.", 33 },
            { "SERIE D - TRES PUNTO", 38 },
            { "SERIE F  2000 LTS.", 40 },
            { "SERIE F - 2200", 42 },
            { "SERIE F - 3000 LTS.", 41 },
            { "SERIE G", 46 },
            { "SERIGRAFIA", 19 },
            { "TRES PUNTOS", 36 },
            { "VARIOS FACTURACION", 37 }
        };
            Dictionary<string, int> familiasToCodigo = new Dictionary<string, int>
        {
            { "3 PUNTOS", 1 },
            { "ABRAZADERAS", 2 },
            { "ACCESORIOS AIRE ACONDICIONADO", 120 },
            { "ACCESORIOS ELECTRICOS", 3 },
            { "ACCESORIOS PARA TRANQUES DE PU", 4 },
            { "ACEITE HIDRAULICO", 5 },
            { "ACERO (TORNERIA)", 6 },
            { "ACUMULADORES HIDRAULICOS", 7 },
            { "ALEMITES", 8 },
            { "ANILLOS SEEGER", 10 },
            { "ANTENAS GPS", 128 },
            { "ARANDELAS", 11 },
            { "ARMADO", 12 },
            { "ARNESES  MONTADOS", 126 },
            { "AROS", 13 },
            { "AUTOPROPULSADA", 14 },
            { "BARRAS DE MANDO", 16 },
            { "BOCHAS DE DIRECCION HIDRAULICA", 17 },
            { "BOMBAS DE PULVERIZACION", 18 },
            { "BOMBAS HIDRAULICAS", 19 },
            { "BOTAZOS DE GOMA", 20 },
            { "BUJES DE GOMA", 22 },
            { "BUJES O PIEZAS DE REVOLUCION", 111 },
            { "BULONES", 23 },
            { "BURLETES", 24 },
            { "CABINAS", 107 },
            { "CABLES DE ACERO", 25 },
            { "CAJAS PLASTICAS", 127 },
            { "CALCOS", 26 },
            { "CARROCERIA", 30 },
            { "CAÑOS DE ACERO INOXIDABLE", 27 },
            { "CAÑOS ESTRUCTURALES DE ACERO", 28 },
            { "CAÑOS HIDRAULICOS", 29 },
            { "CAÑO DOBLADO", 105 },
            { "CAÑOS DE ESCAPE Y ACCESORIOS", 108 },
            { "CENTRO DE MECANIZADO", 117 },
            { "CHAVETAS", 31 },
            { "CILINDROS HIDRAULICOS", 32 },
            { "CINCADO", 119 },
            { "COMANDOS DE PULVERIZACION", 33 },
            { "COMANDOS HIDRAULICOS", 34 },
            { "COMPONENTES ESPECIALES HIDRAUL", 35 },
            { "COMPRESORES NEUMATICOS", 36 },
            { "CONECTORES", 102 },
            { "CONEXIONES (FERRETERIA)", 37 },
            { "CONTROLADORES", 124 },
            { "CORTE PLEGADO Y MECANIZADO", 132 },
            { "CORTE SIERRA Y/O PERFORADO", 38 },
            { "CORTE Y MECANIZADO", 131 },
            { "CORTES", 39 },
            { "CORTES & PLEGADOS", 40 },
            { "CORTES & ROLADOS", 41 },
            { "CRIQUE", 110 },
            { "CUBIERTAS Y CAMARAS", 42 },
            { "DE ARRASTRE", 43 },
            { "DISPLAYS", 122 },
            { "EJES CARDANICOS", 44 },
            { "ELECTRONICA DE PULVERIZACION", 45 },
            { "ELEMENTOS DE BAQUELITA", 114 },
            { "EMBRAGUES", 46 },
            { "ESLINGAS DE NYLON", 47 },
            { "ESPARRAGOS", 48 },
            { "ESTAMPADO", 121 },
            { "FILTROS DE MOTOR", 106 },
            { "FILTROS DE PULVERIZACION", 49 },
            { "FILTROS HIDRAULICOS", 50 },
            { "FILTROS NEUMATICOS", 51 },
            { "FRENOS", 52 },
            { "FRESADO", 112 },
            { "FUNDICION DE ACERO", 53 },
            { "FUNDICION DE ALUMINIO", 54 },
            { "FUNDICION GRIS", 55 },
            { "FUNDICION NODULAR", 56 },
            { "GRAMPAS", 99 },
            { "GRILON (TORNERIA)", 57 },
            { "HERRAMIENTAS", 133 },
            { "INYECTADOS", 115 },
            { "JOYSTICKS", 125 },
            { "JUNTAS", 118 },
            { "KITS DE ENSAMBLE", 58 },
            { "KITS DE MONTAJE", 59 },
            { "KITS DE PRODUCCION", 60 },
            { "LLANTAS", 61 },
            { "LLAVES DE PASO DE PULVERIZACION", 62 },
            { "MACIZOS DE ACERO", 63 },
            { "MANGUERAS (AUTOPARTES)", 64 },
            { "MANGUERAS DE PULVERIZACION", 65 },
            { "MANGUERAS HIDRAULICAS", 66 },
            { "MANGUERAS NEUMATICAS", 67 },
            { "MECANICOS", 68 },
            { "MERCHANDISING", 134 },
            { "MOTOR", 69 },
            { "NEUMATICOS", 70 },
            { "O'RINGS", 71 },
            { "PCB CIRCUITOS", 123 },
            { "PERFILERIA DE ACERO", 72 },
            { "PERNOS", 101 },
            { "PICOS DE PULVERIZACION", 73 },
            { "PIEZAS DE DIRECCION", 74 },
            { "PIEZAS DE SUSPENSION", 9 },
            { "PIEZAS ESPECIALES", 116 },
            { "PIEZAS ESPECIALES DE GOMA", 75 },
            { "PINTURA", 76 },
            { "PINTURAS Y DILUYENTES", 77 },
            { "PLACAS SEPARADORAS", 103 },
            { "PLANCHAS DE GOMA", 78 },
            { "PLANCHUELAS DE ACERO", 79 },
            { "PLEGADO", 80 },
            { "PRECINTOS", 81 },
            { "PULMONES NEUMATICOS", 82 },
            { "RACORDS DE PULVERIZACION", 83 },
            { "REPUESTOS PULVERIZACION", 104 },
            { "RETENES", 84 },
            { "RODAMIENTOS", 85 },
            { "ROTOMOLDEO", 113 },
            { "ROTULADOS", 86 },
            { "ROTULAS", 87 },
            { "RUEDAS", 109 },
            { "SEGURIDAD INDUSTRIAL", 100 },
            { "SENSORES", 129 },
            { "SOFTWARE", 130 },
            { "SOLDADURA", 88 },
            { "TACOS DE GOMA", 89 },
            { "TANQUES", 90 },
            { "TORNILLOS", 92 },
            { "TRANSMISION", 93 },
            { "TUBO SIN COSTURA DE ACERO", 94 },
            { "TUERCAS", 95 },
            { "VALVULAS HIDRAULICAS", 96 },
            { "VALVULAS NEUMATICAS", 97 },
            { "VARILLAS ROSCADAS", 98 }
        };
            Dictionary<string, int> grupoToCodigo = new Dictionary<string, int>
        {
            { "ACERO (TORNERIA)", 15 },
            { "BALANCÖN", 1 },
            { "BANCADAS", 22 },
            { "BUJES BAQUELITA", 20 },
            { "CAMPANA", 19 },
            { "CORTE AGUA, PLEGADO Y MECANIZA", 34 },
            { "CORTE GUILLOTINA", 2 },
            { "CORTE GUILLOTINA & PLEGADO", 3 },
            { "CORTE LASER", 23 },
            { "CORTE LASER & PLEGADO", 24 },
            { "CORTE LASER Y MECANIZADO", 27 },
            { "CORTE LASER, PLEGADO Y MECAN", 28 },
            { "CORTE PLASMA", 4 },
            { "CORTE PLASMA & PLEGADO", 5 },
            { "CORTE PLASMA A. DEF. Y PLEGADO", 26 },
            { "CORTE PLASMA AD Y MECANIZADO", 31 },
            { "CORTE PLASMA AD, PLEG Y MECANI", 32 },
            { "CORTE PLASMA ALTA DEFINICION", 25 },
            { "CORTE PLASMA Y MECANIZADO", 29 },
            { "CORTE PLASMA, PLEGADO Y MECANI", 30 },
            { "CORTE POR AGUA", 6 },
            { "CORTE POR AGUA & PLEGADO", 7 },
            { "CORTE POR AGUA Y MECANIZADO", 33 },
            { "CORTE PUNZONADO", 8 },
            { "CORTE PUNZONADO & PLEGADO", 9 },
            { "GRILON (TORNERIA)", 16 },
            { "MBOM FANTASMA", 36 },
            { "MBOM PRODUCCION", 35 },
            { "OXICORTE", 10 },
            { "OXICORTE & PLEGADO", 11 },
            { "PERILLAS", 21 },
            { "RESORTES DE COMPRESION", 12 },
            { "RESORTES DE EXTENSION", 13 },
            { "RESORTES DE TORSION", 17 },
            { "RUEDA FIJA", 14 },
            { "TANQUES DE ROTOMOLDEO", 18 }
        };

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Consulta SQL
                    string query = @"
SELECT DISTINCT
    --Occurrence.id_table,
    Product.productId,
    MAX(CASE WHEN uud.title = 'c2Tipo' THEN uud.value ELSE '' END) AS Tipo, -- Si no se encuentra, queda vacío
    REPLACE(MAX(CASE WHEN uud.title = 'c2Codigo_Anterior' THEN uud.value ELSE '' END),'''''','''') AS CodigoAnterior,
    
    -- Modificación en la columna ProductRevision.name para reemplazar dos comillas simples por una
    REPLACE(ProductRevision.name, '''''', '''') AS name,
    
    MAX(CASE WHEN uud.title = 'c2Jerarquia' THEN uud.value ELSE '' END) AS Jerarquia,
    MAX(CASE WHEN uud.title = 'c2Familia' THEN uud.value ELSE '' END) AS Familia,
    MAX(CASE WHEN uud.title = 'c2Grupo_1' THEN uud.value ELSE '' END) AS Grupo_1,
    MAX(CASE 
        WHEN uud.title = 'c2Fabrica_Terceros' AND uud.value = 'SI' THEN 'S' 
        WHEN uud.title = 'c2Fabrica_Terceros' AND uud.value = 'NO' THEN 'N' 
        WHEN uud.title = 'c2Fabrica_Terceros' THEN uud.value 
        ELSE '' 
    END) AS Fabrica_Terceros,

    MAX(CASE 
        WHEN uud.title = 'c2Lista_pieza_fabrica' AND uud.value = 'SI' THEN 'S' 
        WHEN uud.title = 'c2Lista_pieza_fabrica' AND uud.value = 'NO' THEN 'N' 
        WHEN uud.title = 'c2Lista_pieza_fabrica' THEN uud.value 
        ELSE '' 
    END) AS Lista_pieza_fabrica,

    ProductRevision.revision
FROM
    Occurrence
JOIN 
    ProductRevision ON Occurrence.instancedRef = ProductRevision.id_Table
JOIN 
    Product ON ProductRevision.masterRef = Product.id_Table
LEFT JOIN 
    ProductInstance ON Occurrence.instanceRefs = ProductInstance.id_Table
LEFT JOIN 
    Form f ON Product.ProductId = (CASE 
        WHEN CHARINDEX('/', F.name) > 0 THEN LEFT(F.name, CHARINDEX('/', F.name) - 1)
        ELSE F.name END)
LEFT JOIN UserValue_UserData uud ON f.id_table + 1 = uud.id_Father
--WHERE 
    --uud.value LIKE '%ABRAZ%'
GROUP BY 
    Product.productId, 
    REPLACE(ProductRevision.name, '''''', ''''), -- Agregar el REPLACE también aquí para agrupar el valor modificado
    ProductRevision.revision;
                ";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Ajustar el CommandTimeout a 180 segundos (3 minutos) o más según lo necesites
                        command.CommandTimeout = 80; // Puedes ajustar el tiempo aquí

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            // Ruta del archivo CSV
                            string filePath = $"{ruta}\\Items{NCI}.csv";

                            using (StreamWriter writer = new StreamWriter(filePath))
                            {
                                // Escribir encabezados
                                //writer.WriteLine("ProductId,Revision,Name,Cantidad,ParentProductId,ParentRevision,ParentRef,Nivel");

                                // Contador para depuración
                                int rowCount = 0;

                                // Escribir cada fila de la consulta en el archivo CSV
                                while (reader.Read())
                                {
                                    string tipo = reader["tipo"].ToString();
                                    string jerarquia = reader["Jerarquia"].ToString();
                                    string familia = reader["Familia"].ToString();
                                    string grupo = reader["Grupo_1"].ToString();
                                    string codigoAnterior = reader["CodigoAnterior"].ToString();

                                    //codigoAnterior = codigoAnterior.Replace("''", "'");
                                    //string numeroConComilla = @"\d+""";
                                    //string letraConComilla = @"[a-zA-Z]""";
                                    //string letraConDobleComilla = @"[a-zA-Z]""{2}";
                                    //string numeroConDobleComilla = @"\d+""{2}";

                                    //string[] patterns = { numeroConComilla, letraConComilla, letraConDobleComilla, numeroConDobleComilla };

                                    //foreach (string pattern in patterns)
                                    //{
                                    //    if(Regex.Matches(codigoAnterior,pattern).)
                                    //}

                                    if (tipoToCodigo.TryGetValue(tipo, out int codigo))
                                    {
                                        tipo = codigo.ToString();
                                    }
                                    if (jerarquiaToCodigo.TryGetValue(jerarquia, out int codigo2))
                                    {
                                        jerarquia = codigo2.ToString();
                                    }
                                    if (familiasToCodigo.TryGetValue(familia, out int codigo3))
                                    {
                                        familia = codigo3.ToString();
                                    }
                                    if(grupoToCodigo.TryGetValue(grupo, out int codigo4)){
                                        grupo = codigo4.ToString();
                                    }

                                    string row = $"{reader["productId"]};{tipo};{codigoAnterior};{reader["name"]};{jerarquia};{familia};{grupo};{reader["Fabrica_Terceros"]};{reader["Lista_pieza_fabrica"]};{reader["revision"]}";
                                    writer.WriteLine(row);

                                    rowCount++; // Contador de filas procesadas
                                }

                                // Mensaje de confirmación
                                Console.WriteLine($"CSV creado exitosamente con {rowCount} filas.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Controlar cualquier excepción
                Console.WriteLine($"Error: {ex.Message}");
            }
        }


=======
>>>>>>> cc9ec1ebd18a50033092e7d0ccbbb4bf7bba465a
        // ---------------------------------------------------- METODOS USADOS POR EL MAIN PARA LA CARGA DE DATOS ----------------------------------------------------

        static bool ParseNode(XmlNode node, Dictionary<string, List<DataRow>> groupedDataRows, string parentNodeName = "")
        {
<<<<<<< HEAD
            var listaIgnorados = new List<string> { "ApplicationRef", "AssociatedDataSet", "AttributeContext", "DataSet",
                                            "ExternalFile", "Folder",
                                            "ProductRevisionView", "RevisionRule", "Transform", "View" };
=======
            var listaIgnorados = new List<string> {"AttributeContext", "ApplicationRef_Product", "ApplicationRef_InstancePathRoot", "ApplicationRef_DataSet",
                                            "Folder",
                                            "ProductRevisionView", "RevisionRule", "Site", "Transform", "View" };
>>>>>>> cc9ec1ebd18a50033092e7d0ccbbb4bf7bba465a

            try
            {
                if (node.NodeType == XmlNodeType.Element && !listaIgnorados.Contains(node.Name))
                {
                    string nodeName = node.Name; //Nombre actual del nodo
                    DataRow dataRow = new DataRow(); //Nuevo objeto datarow
                    dataRow.NombreNodo = nodeName;
                    dataRow.Atributos = new List<string>();

                    foreach (XmlAttribute attribute in node.Attributes)
                    {
                        dataRow.Atributos.Add(attribute.Name); //Guarda los nombres de los atributos
                    }
                    dataRow.XmlNode = node;
                    string tableName = GetTableName(nodeName, dataRow.Atributos, parentNodeName); //Creacion de nombre de la tabla

                    if (!groupedDataRows.ContainsKey(tableName))
                    {
                        groupedDataRows[tableName] = new List<DataRow>();
                    }
                    groupedDataRows[tableName].Add(dataRow);

                    foreach (XmlNode childNode in node.ChildNodes)
                    {
                        ParseNode(childNode, groupedDataRows, nodeName); //recursividad
                    }
                }
                return true;
            }
            catch (Exception ea)
            {
                Utilidades.EscribirEnLog("Excepcion controlada en el metodo ParseNode: " + ea.Message);
                return false;
            }

        }

        static void CreateTable(SqlConnection connection, Dictionary<string, List<DataRow>> groupedDataRows)
        {
            try
            {
                foreach (var group in groupedDataRows)
                {
                    string tableName = group.Key;
                    if (tableName == "PLMXML") // Saltar el nodo "PLMXML"
                    {
                        continue;
                    }
                    string createTableQuery = $"IF OBJECT_ID('[{tableName}]', 'U') IS NOT NULL DROP TABLE [{tableName}]; CREATE TABLE [{tableName}] (id INT IDENTITY(1,1) PRIMARY KEY, contenido NVARCHAR(MAX)";
                    List<string> additionalAttributes = new List<string>();
                    bool hasIdAttribute = false;

                    foreach (DataRow dataRow in group.Value)
                    {
                        foreach (string attribute in dataRow.Atributos)
                        {
                            if (!additionalAttributes.Contains(attribute) && attribute != "id") //Adicional atributo
                            {
                                additionalAttributes.Add(attribute);
                            }
                            if (attribute == "id") //Existe el atributo id
                            {
                                hasIdAttribute = true;
                            }
                        }
                    }
                    if (hasIdAttribute) // Existe el atributo "id", agregar id_Table
                    {
                        createTableQuery += ", id_Table INT";
                    }
                    else // No existe el atributo "id", agregar id_Father
                    {
                        createTableQuery += ", id_Father INT";
                    }
                    foreach (string columnName in additionalAttributes) //Creacion de columnas
                    {
                        if (columnName != "id")
                        {
                            createTableQuery += $", [{columnName}] NVARCHAR(MAX)";
                        }
                    }
                    createTableQuery += ");";
                    using (SqlCommand command = new SqlCommand(createTableQuery, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ea)
            {
                Utilidades.EscribirEnLog($"Error en el metodo Create Table. Error:  {ea.Message}");
            }
        }

        static void InsertData(SqlConnection connection, Dictionary<string, List<DataRow>> groupedDataRows)
        {
            try
            {
                foreach (var group in groupedDataRows)
                {
                    string tableName = group.Key;

                    foreach (DataRow dataRow in group.Value)
                    {
                        if (dataRow.NombreNodo == "PLMXML") // Saltar el nodo "PLMXML"
                            continue;
                        string insertQuery = $"INSERT INTO [{tableName}] (";
                        List<string> columnNames = new List<string>();
                        List<string> parameterNames = new List<string>();
                        List<SqlParameter> parameters = new List<SqlParameter>();
                        bool hasIdAttribute = false;

                        foreach (string columnName in dataRow.Atributos)
                        {

                            if (columnName == "id" || columnName == "instancedRef" || columnName == "masterRef" || columnName == "parentRef" || columnName == "instanceRefs") //Columna id_Table, instancedRef y masterRef
                            {
                                string attributeValue1 = dataRow.XmlNode.Attributes[columnName]?.Value;

                                if (columnName == "id" && !string.IsNullOrEmpty(attributeValue1) && attributeValue1.Length > 2)
                                {
                                    hasIdAttribute = true;
                                    columnNames.Add("[id_Table]");
                                    parameterNames.Add("@id");
                                    attributeValue1 = attributeValue1.Substring(2); //Suprimir los dos primeros caracteres
                                    parameters.Add(new SqlParameter("@id", attributeValue1));
                                }
                                if (columnName == "instancedRef" && !string.IsNullOrEmpty(attributeValue1) && attributeValue1.Length > 2)
                                {
                                    columnNames.Add("[instancedRef]");
                                    parameterNames.Add("@instancedRef");
                                    attributeValue1 = attributeValue1.Substring(3); //Suprimir los dos primeros caracteres
                                    parameters.Add(new SqlParameter("@instancedRef", attributeValue1));
                                }
                                if (columnName == "masterRef" && !string.IsNullOrEmpty(attributeValue1) && attributeValue1.Length > 2)
                                {
                                    columnNames.Add("[masterRef]");
                                    parameterNames.Add("@masterRef");
                                    attributeValue1 = attributeValue1.Substring(3); //Suprimir los dos primeros caracteres
                                    parameters.Add(new SqlParameter("@masterRef", attributeValue1));
                                }
                                if (columnName == "parentRef" && !string.IsNullOrEmpty(attributeValue1) && attributeValue1.Length > 2)
                                {
                                    columnNames.Add("[parentRef]");
                                    parameterNames.Add("@parentRef");
                                    attributeValue1 = attributeValue1.Substring(3); //Suprimir los tres primeros caracteres
                                    parameters.Add(new SqlParameter("@parentRef", attributeValue1));
                                }
                                if (columnName == "instanceRefs" && !string.IsNullOrEmpty(attributeValue1) && attributeValue1.Length > 2)
                                {
                                    columnNames.Add("[instanceRefs]");
                                    parameterNames.Add("@instanceRefs");
                                    attributeValue1 = attributeValue1.Substring(3); //Suprimir los tres primeros caracteres
                                    parameters.Add(new SqlParameter("@instanceRefs", attributeValue1));
                                }
                                continue;
                            }
                            columnNames.Add($"[{columnName}]"); //Columnas de otros atributos que no son id,contenido y id_father
                            parameterNames.Add($"@{columnName}");
                            string attributeValue = dataRow.XmlNode.Attributes[columnName]?.Value;
                            attributeValue = attributeValue.Replace("'", "''");
                            parameters.Add(new SqlParameter($"@{columnName}", attributeValue));
                        }
                        columnNames.Add("[contenido]");//Columna contenido
                        parameterNames.Add("@contenido");
                        parameters.Add(new SqlParameter("@contenido", dataRow.XmlNode.InnerText));

                        if (!hasIdAttribute) //Columna de tablas sin id
                        {
                            columnNames.Add("[id_Father]");
                            parameterNames.Add("@idFather");
                            XmlNode parentNode = dataRow.XmlNode.ParentNode;
                            string parentAttributeValue = parentNode?.Attributes["id"]?.Value;
                            //string parentAttributeId = parentAttributeValue ?? "0";
                            string parentAttributeId = parentAttributeValue?.Substring(2) ?? "0";
                            parameters.Add(new SqlParameter("@idFather", parentAttributeId));
                        }

                        insertQuery += string.Join(", ", columnNames) + ") VALUES (";
                        insertQuery += string.Join(", ", parameterNames) + ");";

                        using (SqlCommand command = new SqlCommand(insertQuery, connection))
                        {
                            command.Parameters.AddRange(parameters.ToArray());
                            command.ExecuteNonQuery();
                        }
                    }
                }
            }
            catch (Exception ea)
            {
                Utilidades.EscribirEnLog($"Error en el metodo InsertData. - {ea.Message}");
            }
        }
        static void MoverArchivos(string nombre_xml)
        {
            string carpeta_origen = @"C:\Siemens\Conector\Para_Procesar";
            string carpeta_destino = @"C:\Siemens\Conector\Procesados";

            try
            {
                // Aseguramos nombres “limpios” (por si viene con ruta)
                string archivo = Path.GetFileName(nombre_xml);                 // ej. "test1.plmxml"
                string nombre_carpeta = Path.GetFileNameWithoutExtension(archivo);    // ej. "test1"

                string ruta_origen_xml = Path.Combine(carpeta_origen, archivo);
                string ruta_origen_carpeta = Path.Combine(carpeta_origen, nombre_carpeta);
                string ruta_destino_xml = Path.Combine(carpeta_destino, archivo);
                string ruta_destino_carpeta = Path.Combine(carpeta_destino, nombre_carpeta);

                // Asegurar carpetas base
                if (!Directory.Exists(carpeta_origen))
                {
                    Utilidades.EscribirEnLog("ERROR AL MOVER ARCHIVOS: No existe carpeta origen: " + carpeta_origen);
                    return;
                }
                if (!Directory.Exists(carpeta_destino))
                    Directory.CreateDirectory(carpeta_destino);

                // --- XML ---
                if (File.Exists(ruta_destino_xml))
                {
                    Utilidades.EscribirEnLog("Destino ya existe (archivo). Eliminando: " + ruta_destino_xml);
                    File.SetAttributes(ruta_destino_xml, FileAttributes.Normal); // por si está solo lectura
                    File.Delete(ruta_destino_xml);
                }

                if (File.Exists(ruta_origen_xml))
                {
                    Utilidades.EscribirEnLog("Moviendo archivo: " + ruta_origen_xml + " -> " + ruta_destino_xml);
                    File.Move(ruta_origen_xml, ruta_destino_xml);
                }
                else
                {
                    Utilidades.EscribirEnLog("AVISO: No se encontró el archivo origen: " + ruta_origen_xml);
                }

                // --- Carpeta asociada ---
                if (Directory.Exists(ruta_destino_carpeta))
                {
                    Utilidades.EscribirEnLog("Destino ya existe (carpeta). Eliminando: " + ruta_destino_carpeta);
                    // Si te topás con errores por archivos de solo lectura, podés limpiar atributos antes.
                    Directory.Delete(ruta_destino_carpeta, recursive: true);
                }

                if (Directory.Exists(ruta_origen_carpeta))
                {
                    Utilidades.EscribirEnLog("Moviendo carpeta: " + ruta_origen_carpeta + " -> " + ruta_destino_carpeta);
                    Directory.Move(ruta_origen_carpeta, ruta_destino_carpeta);
                }
                else
                {
                    Utilidades.EscribirEnLog("AVISO: No se encontró la carpeta origen: " + ruta_origen_carpeta);
                }
            }
            catch (Exception ea)
            {
                Utilidades.EscribirEnLog("Error al mover archivos: " + ea.Message);
            }
        }
        
        static async Task EjecutarAPI()
        {
            using var client = new HttpClient();

            try
            {
                var response = await client.PostAsync("http://localhost:8000/sincronizar", null);

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsStringAsync();
                    Utilidades.EscribirEnLog($"✅ Respuesta de API: {result}");
                    return;
                }
                else
                {
                    Utilidades.EscribirEnLog($"❌ Error en la llamada a la API: Código {(int)response.StatusCode} - {response.ReasonPhrase}");
                    return;
                }
            }
            catch (Exception ex)
            {
                Utilidades.EscribirEnLog($"❌ Excepción al llamar a la API: {ex.Message}");
                return;
            }
        }
        static string GetTableName(string nodeName, List<string> attributes, string parentNodeName)
        {
            string tableName = nodeName;
            if (!attributes.Contains("id") && tableName != "PLMXML") //Si no tiene el atributo id y no es el nodo PLMXML
            {

                tableName = $"{nodeName}_{parentNodeName}";
            }
            return tableName;
        }

        static void BorrarTabla(SqlConnection connection, Dictionary<string, List<DataRow>> groupedDataRows)
        {
            foreach (var group in groupedDataRows)
            {
                try
                {
                    string tableName = group.Key;
                    string deleteTableQuery = $"IF OBJECT_ID('[{tableName}]', 'U') IS NOT NULL DROP TABLE [{tableName}]";
                    using (SqlCommand command = new SqlCommand(deleteTableQuery, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                }
                catch (Exception ea)
                {
                    Utilidades.EscribirEnLog($"Error al intentar borrar la tabla para su sobreescritura - Error: {ea.Message}");
                }
            }
        }
    }
}