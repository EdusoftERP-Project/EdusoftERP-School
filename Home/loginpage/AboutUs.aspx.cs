using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Configuration;
using System.Data.SqlClient;
using System.Text;
using System.Web.Services;

public partial class Home_loginpage_AboutUs : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        try 
        {
            
            //   OperationClass op = new OperationClass();
            //string connStr = ConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString;
            //SqlConnection con = new SqlConnection(connStr);

          

            //using (con)
            //{
            //    string sql = "select * from tblPrincipleMsg";
            //    SqlCommand cmd = new SqlCommand(sql, con);
 
            //    con.Open();
            //    SqlDataReader rd = cmd.ExecuteReader();
             
            //    cmd.CommandType = CommandType.StoredProcedure;
              
            //    rd = cmd.ExecuteReader();  
            //    while (rd.Read())
            //    {
            //        GridView1.DataSource = rd;
            //        GridView1.DataBind();
                   
            //    }
            //    rd.Close();
            //}
            //con.Close();

        } catch(exception ex)
        {
        
        }
    }

    //private void SendData( )
    //{
    //    string connStr = System.Configuration.ConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString;
    //    DataTable table = new DataTable();
    //    using (SqlConnection conn = new SqlConnection(connStr))
    //    {
    //        string sql = "select * from tblPrincipleMsg ";
    //        using (SqlCommand cmd = new SqlCommand(sql, conn))
    //        {
                
    //            using (SqlDataAdapter ad = new SqlDataAdapter(cmd))
    //            {
    //                ad.Fill(table);
    //            }
    //        }
    //    }
    //    StringBuilder strB = new StringBuilder();
    //    foreach (DataRow row in table.Rows)
    //    {
    //        string a = Convert.ToString(row["AboutUs"]);
    //        strB.AppendFormat("<div>" + row["AboutUs"] + "</div>");
     
    //    }

    //    Response.Write(strB.ToString());
    //}
    [WebMethod]
    public static List<BusinessEntities> GetExistingBoardDetails()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format("select AboutUs from tblPrincipleMsg");
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    //bussiness.ID = Convert.ToInt32(row["ID"]);
                    bussiness.Code = Convert.ToString(row["AboutUs"]);
                    //bussiness.Imagepath = Convert.ToString(row["PhotoPath"]);
                    //bussiness.Address = Convert.ToString(row["Address"]);
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }

}