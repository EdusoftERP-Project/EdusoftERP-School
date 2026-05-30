using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;
using System.Data.SqlClient;
using System.Web.Configuration;

public partial class HR_ClientTransfer : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        HttpCookie myCookie = Request.Cookies["myCookie"];

        if (myCookie == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
        }
        else
        {
            string UName = myCookie["UName"].ToString();
            string AC = myCookie["AC"].ToString();

            string UI = myCookie["UI"].ToString();
            string Name = myCookie["Name"].ToString();
            string GroupID = myCookie["GroupID"].ToString();
            string GroupName = myCookie["GroupName"].ToString();
            string Year = myCookie["Year"].ToString();
            string Sname = myCookie["Sname"].ToString();
            string trust = myCookie["trust"].ToString();


            //Yes userId is found. Mission accomplished.
            HttpContext.Current.Session["UserName"] = UName;
            HttpContext.Current.Session["acadmicyear"] = AC;

            HttpContext.Current.Session["UserID"] = UI;
            HttpContext.Current.Session["Name"] = Name;
            HttpContext.Current.Session["GroupID"] = GroupID;
            HttpContext.Current.Session["GroupName"] = GroupName;
            HttpContext.Current.Session["Year"] = Year;
            HttpContext.Current.Session["Sname"] = Sname;
            HttpContext.Current.Session["trust"] = trust;
        }
    }
    [WebMethod]
    public static string GetPostList()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        System.Data.DataTable dt = new System.Data.DataTable();

        string qry = string.Format(@"SELECT distinct CompanyIncome_Code Id,CompanyIncome_Name FROM tblCompanyIncomeMaster where Acadamic_Year={0} 
and CompanyIncome_Code not in(SELECT CompanyIncome_Code Id FROM tblCompanyIncomeMaster where Acadamic_Year={0}+1)
ORDER BY CompanyIncome_Name;", Convert.ToInt32(HttpContext.Current.Session["Year"]));
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }
    [WebMethod]
    public static List<BusinessEntities> GetmotiDetails(string moti)
    {

        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass R = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            R.AcadmicYear();
        try
        {

            string[] paramName = { "@Acadamic_Year", "@Job_Of_Company" };
            object[] paramValue = { Convert.ToInt32(HttpContext.Current.Session["Year"]), moti.ToString() };
            DataTable dt = R.GetTable("Client_GetStaffdata", paramName, paramValue);
            SqlConnection SPFLT_connected = new SqlConnection(WebConfigurationManager.ConnectionStrings["SqlCon"].ToString());
            //SPFLT_connected.Open();
            //SqlCommand ammuruning = new SqlCommand("vendor_GetStaffdata", SPFLT_connected);
            //ammuruning.CommandType = CommandType.StoredProcedure;
            //ammuruning.Parameters.AddWithValue("@acadmic_year", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            //ammuruning.Parameters.AddWithValue("@Job_Of_Company", moti.ToString());
            //SqlDataAdapter da = new SqlDataAdapter(ammuruning);                  
            //da.Fill(dt);                         
            SPFLT_connected.Close();
            HttpContext.Current.Session["Jaishreeram"] = dt;
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities moti1 = new BusinessEntities();
                    moti1.ID = Convert.ToInt32(row["CompanyIncome_Code"]);
                    moti1.StudentCode = Convert.ToString(row["CompanyIncome_Name"]);
                    moti1.Name = Convert.ToString(row["Job_Of_Company"]);
                    moti1.Destination = Convert.ToString(row["CompanyIncome_Address"]);
                    //moti1.strClass = Convert.ToString(row["AppointmentMode"]);
                    moti1.GRNumber = Convert.ToString(row["CompanyIncome_PhoneNo"]);
                    moti1.FormNumber = Convert.ToString(row["CompanyIncome_EmailID"]);
                    ilist.Add(moti1);
                }
            }
        }
        catch (Exception)
        {
            Console.WriteLine("🚩 Error 🚩!");
        }
        return ilist;
    }


    [WebMethod]
    public static string InsertMotiTransferDetails(string Staff_code)
    {
        string HRTransfer = "";
        OperationClass Client = new OperationClass();
        DataTable sanketkanagal = (DataTable)HttpContext.Current.Session["Jaishreeram"];
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            Client.AcadmicYear();
        string data1 = Staff_code.Replace(" ", ",");
        string[] moti_code = Staff_code.Split(',');
        try
        {
            /* Next Acadmic year in which staff will be transfer */
            string moti_current = Client.ExecuteScalar4Command(string.Format(@"select top 1 companycode from tblcompanymaster order by companycode desc"));
            string previous = Client.ExecuteScalar4Command(string.Format(@"select  max(companycode) from tblcompanymaster 
		                                    where companycode <(select   max(companycode) from tblcompanymaster)"));
            if (Int32.Parse(moti_current) > Int32.Parse(previous))
            {
                foreach (string Client1 in moti_code)
                {
                    foreach (DataRow moti in sanketkanagal.Rows)
                    {
                        if (Client1.Trim() == Convert.ToString(moti["CompanyIncome_Code"].ToString().Trim()))
                        {
                            string heartconnected = WebConfigurationManager.ConnectionStrings["SqlCon"].ToString();
                            using (SqlConnection SPFLT_connected = new SqlConnection(heartconnected))
                            {
                                SqlCommand ammuruning = new SqlCommand("Client_InsertStaffTransferToNextYear", SPFLT_connected);
                                ammuruning.CommandType = CommandType.StoredProcedure;
                                ammuruning.Parameters.AddWithValue("@CompanyIncome_Code", Client1.Trim());
                                ammuruning.Parameters.AddWithValue("@created_by", Convert.ToInt32(HttpContext.Current.Session["UserID"]));
                                ammuruning.Parameters.AddWithValue("@year", Convert.ToInt32(HttpContext.Current.Session["Year"]));
                                {
                                    SPFLT_connected.Open();
                                    int S_P_F_L_T = ammuruning.ExecuteNonQuery();

                                    if (S_P_F_L_T != 0)
                                    {
                                        HRTransfer = "100";
                                    }
                                    Console.WriteLine("🚩 Jai Shree Ram 🚩!");
                                    SPFLT_connected.Close();
                                }
                            }
                        }
                    }
                }
            }
            else
            {
                HRTransfer = "-2";
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("🚩 Error 🚩!");
        }
        return HRTransfer;
    }
}