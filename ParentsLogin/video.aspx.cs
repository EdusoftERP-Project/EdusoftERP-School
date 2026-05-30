using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;

public partial class Master_video : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            // Initialize basic session logic if needed
        }
    }

    [System.Web.Services.WebMethod(EnableSession = true)]
    public static object GetNewsletterDetails(string month)
    {
        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        try
        {
            string constring = ConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString;
            int acId = 0;
            if (HttpContext.Current.Session["acadmicyear"] != null)
            {
                int.TryParse(HttpContext.Current.Session["acadmicyear"].ToString(), out acId);
            }

            using (SqlConnection con = new SqlConnection(constring))
            {
                using (SqlCommand cmd = new SqlCommand("isp_GetNewsLettrereportTeacher", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@acId", acId);
                    cmd.Parameters.AddWithValue("@Month", month);

                    con.Open();
                    using (SqlDataReader sdr = cmd.ExecuteReader())
                    {
                        while (sdr.Read())
                        {
                            Dictionary<string, object> row = new Dictionary<string, object>();
                            row.Add("FileName", sdr["FileName"]);
                            row.Add("FilePath", sdr["FilePath"]);
                            row.Add("Date", sdr["Date"]);
                            rows.Add(row);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
             Dictionary<string, object> err = new Dictionary<string, object>();
             err.Add("error", ex.Message);
             rows.Add(err);
        }
        return rows;
    }
}