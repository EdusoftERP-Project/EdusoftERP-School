using System;
using System.Data;
using System.Data.SqlClient;
public class CommonHelper
{
    public static string BulkUpdateStudentData(DataTable dt,string MainTableName,string MainTablePK,string TempTablePK,string UpdateColumn)
    {
        try
        {
            SqlConnection con =new OperationClass().GetConnection();
            string TempTableName ="#Temp_" + Guid.NewGuid().ToString("N").Substring(0, 10);
            string columns = "";
            foreach (DataColumn col in dt.Columns)
            {
                columns +=col.ColumnName + " VARCHAR(500),";
            }
            columns = columns.TrimEnd(',');
            string TempTableQuery ="CREATE TABLE " + TempTableName + " (" + columns + ")";
            new SqlCommand(TempTableQuery,con).ExecuteNonQuery();
            using (SqlBulkCopy bulk =new SqlBulkCopy(con))
            {
                bulk.DestinationTableName =TempTableName;
                bulk.WriteToServer(dt);
            }
            string UpdateQuery = "UPDATE M SET M." +  UpdateColumn +  " = T." + UpdateColumn + " FROM " + MainTableName + " M INNER JOIN " + TempTableName +  " T ON M." + MainTablePK + " = T." +  TempTablePK;
            new SqlCommand(UpdateQuery, con).ExecuteNonQuery();
            con.Close();
            return "1";
        }
        catch (Exception ex)
        {
            return ex.Message;
        }
    }
    public class StudentCommonData
    {
        public string StudentCode { get; set; }
        public string Value { get; set; }
        public string ColumnName { get; set; }
        public string AcademicYear { get; set; }
        public string Division { get; set; }
        public string ClassName { get; set; }
        public string Batch { get; set; }
    }
}
