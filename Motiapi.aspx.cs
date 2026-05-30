using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.Data;
using System.Windows.Forms;
public partial class Motiapi : System.Web.UI.Page
{
  // string ConnectionString = WebConfigurationManager.ConnectionStrings["SqlCon"].ToString();//withconfig
      protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            getStaffmoti();
           // getStudentmoti();   
        }   
    }
   #region
   //public void GetAttendeceDays()
   // {
   //     SqlConnection sqlCon = null;
   //     String SqlconString = WebConfigurationManager.ConnectionStrings["SqlCon"].ToString();
   //     using (sqlCon = new SqlConnection(SqlconString))
   //     {
   //         sqlCon.Open();
   //         SqlCommand sql_cmnd = new SqlCommand("Schedule_auto_StaffAttendence", sqlCon);
   //         sql_cmnd.CommandType = CommandType.StoredProcedure;
   //         sql_cmnd.ExecuteNonQuery();
   //         sqlCon.Close();
   //     }

   // }
   #endregion
   public void getStaffmoti()
    {
        try
        {
            SqlConnection slient = null;
            String chal_be = WebConfigurationManager.ConnectionStrings["SqlCon"].ToString();                      
            //without config moti start
            //string ConnectionString = "Data Source=103.150.187.212,1444;Initial Catalog=signumweb_signumcrm;Integrated Security=False;MultipleActiveResultSets=True; User Id=signumweb_signumcrm; Password=ff$5B96z;";
           // using (sqlCon = new SqlConnection(ConnectionString))
            using (slient = new SqlConnection(chal_be))
            //without config moti end
            {
                slient.Open();
                SqlCommand di = new SqlCommand("Schedule_auto_StaffAttendence", slient);
                di.CommandType = CommandType.StoredProcedure;
                //without parameter
                di.ExecuteNonQuery();
                slient.Close();
            }          
        }
        catch(Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }
   public void getStudentmoti()
   {
       try
       {
           SqlConnection slient = null;
           String chal_be = WebConfigurationManager.ConnectionStrings["SqlCon"].ToString();
           using (slient = new SqlConnection(chal_be))
           {
               slient.Open();
               SqlCommand di_ = new SqlCommand("Schedule_auto_StudentAttendence", slient);
               di_.CommandType = CommandType.StoredProcedure;
               di_.ExecuteNonQuery();
               slient.Close();
           }
       }
       catch (Exception ex)
       {
           MessageBox.Show(ex.Message);
       }
   }
   
}