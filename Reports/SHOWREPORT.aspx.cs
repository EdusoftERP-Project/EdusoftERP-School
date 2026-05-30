using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;

public partial class Reports_SHOWREPORT : System.Web.UI.Page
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
    public static List<BusinessEntities> InsertUpdate(string Section, string Standard)
    {
        string insert = "";

        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        DataTable dt = new DataTable();
        DataTable dtadmission = new DataTable();
        OperationClass op = new OperationClass();


        try
        {

            dtadmission = operation.GetTable4Command(insert = string.Format(@"select distinct batchcode,convert(varchar,isshowdate,101)isshowdate,class_name,case when semester=1 then 'SEMESTER-I' when semester=2 then 'SEMESTER-II' when  semester=3 then 'UNIT-TEST-I'
 when semester=4 then 'UNIT-TEST-II' end semester,case when isshow=1 then 'SHOW' when isshow=0 then 'HIDE' end 'isshow'  from tblcoursemaster
where BatchCode='{0}'and class_name='{1}'  and acadmic_year='{2}'  ", Section, Standard, HttpContext.Current.Session["Year"]));



                if (dtadmission.Rows.Count > 0)
                {
                    HttpContext.Current.Session["dt"] = dtadmission;
                    foreach (DataRow row in dtadmission.Rows)
                    {
                        BusinessEntities bussiness = new BusinessEntities();
                        bussiness.BatchCode = Convert.ToString(row["batchcode"]);
                         bussiness.ClassFor = Convert.ToString(row["class_name"]);
                         bussiness.Date = Convert.ToString(row["isshowdate"]);
                        bussiness.Semester = Convert.ToString(row["semester"]);
                        bussiness.Division = Convert.ToString(row["isshow"]) == "NULL" ? "" : Convert.ToString(row["isshow"]);
                       
                       
                        ilist.Add(bussiness);
                    }
                }
        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }
    [WebMethod]
    public static List<BusinessEntities> InsertUpdate()
    {
        string insert = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        DataTable Moti = new DataTable();       
        try
        {
            SqlConnection spflt = new SqlConnection(WebConfigurationManager.ConnectionStrings["SqlCon"].ToString());
            spflt.Open();
            SqlCommand love = new SqlCommand("Arvind_GetHideShowResultReportData", spflt);
            love.CommandType = CommandType.StoredProcedure;
            love.Parameters.AddWithValue("@acadmic_year", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            SqlDataAdapter Arvind = new SqlDataAdapter(love);
            Arvind.Fill(Moti);
            if (Moti.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = Moti;
                foreach (DataRow row in Moti.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.BatchCode = Convert.ToString(row["batchcode"]);
                    bussiness.ClassFor = Convert.ToString(row["class_name"]);
                    bussiness.Date = Convert.ToString(row["isshowdate"]);
                    bussiness.Semester = Convert.ToString(row["semester"]);
                    bussiness.Division = Convert.ToString(row["isshow"]) == "NULL" ? "" : Convert.ToString(row["isshow"]);
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }
}