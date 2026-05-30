using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Web.Services;
using System.Globalization;
using System.Web.Configuration;
public partial class Reports_RequestFormforstudent : System.Web.UI.Page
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
    public static List<BusinessEntities> getdetails()
    {
        string details = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
                DataTable dt = new DataTable();
                SqlConnection leader = new SqlConnection(WebConfigurationManager.ConnectionStrings["SqlCon"].ToString());          
                leader.Open();
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeList = string.Join(",", batchCodes);
            SqlCommand di_j = new SqlCommand("Arvind_GetRequestInformationData", leader);
                di_j.CommandType = CommandType.StoredProcedure;
                di_j.Parameters.AddWithValue("@Acadmic_Year", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            di_j.Parameters.AddWithValue("@BatchCodeList", BatchCodeList);
            SqlDataAdapter da = new SqlDataAdapter(di_j);                
                da.Fill(dt);
                leader.Close();          
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow rows in dt.Rows)
                    {
                        BusinessEntities buss = new BusinessEntities();                 
                        buss.Date = Convert.ToString(rows["Date"]);
                        buss.Time = Convert.ToString(rows["student_code"]);
                        buss.Subject = Convert.ToString(rows["Requestfor"]);
                        buss.School = Convert.ToString(rows["RequestDescription"]);
                        buss.AgencyName = Convert.ToString(rows["Feedbackbyinstitute"] == DBNull.Value ? "-" : rows["Feedbackbyinstitute"]);
                        buss.Name = Convert.ToString(rows["Name"]);
                        buss.Classname = Convert.ToString(rows["std/div"]);
                        buss.BatchCode = Convert.ToString(rows["Batch_Code"]);
                        buss._Confirm = Convert.ToString(rows["institutestatus"]);
                        if (Convert.ToString(rows["institutestatus"]) =="")
                        {
                            buss.Status = "PENDING";
                        }
                        else
                        {
                            buss.Status = "DONE";
                        }
                        
                        ilist.Add(buss);
                    }                
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }



    [WebMethod]
    public static string Insertmoti(string Studentcode, string Status, string date)
    {
        string jaishreeram = "", moti = "";                    
        OperationClass operation = new OperationClass();
        DateTime sona = new DateTime();
        if (date != "null" && date != "" && date != "dd/MM/yyyy" && date != null)
        {
            sona = DateTime.ParseExact(date, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            date = sona.ToString("MM/dd/yyyy");
        }
        else
        {
            date = null;
        }
        string babu = "";
        if (Status == "Approved")
        {
            babu = "1";
        }
        else
        {
            babu = "2";
        }
        try
        {
            moti = string.Format(@"if exists(select * from tblrequestforminformation where student_code='{0}' and Acadmic_Year={1}) begin update tblrequestforminformation set Approveddate='{2}',Feedbackbyinstitute='{3}' ,institutestatus='{4}' where student_code={0} and Acadmic_Year={1} select 100 end else begin select -100 end", Studentcode, Convert.ToString(HttpContext.Current.Session["Year"]), date, Status, babu);
            jaishreeram = operation.ExecuteScalar4Command(moti);            
        }

        catch (Exception chal)
        {
            Console.WriteLine(chal.Message);
        }
        return jaishreeram;
    }
}