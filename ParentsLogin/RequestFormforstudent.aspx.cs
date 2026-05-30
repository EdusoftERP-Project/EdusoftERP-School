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
public partial class ParentsLogin_RequestFormforstudent : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["StudentCode"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}
        //if (Session["Acadmicyear"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}
        HttpCookie motiCookie = Request.Cookies["myCookie"];
        if (motiCookie == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
        }
        else
        {
            string motiName = motiCookie["Studentname"].ToString();
            string AC = motiCookie["AC"].ToString();

            string moticode = motiCookie["StudentCode"].ToString();
            string moticlass = motiCookie["class"].ToString();
            string motibatch = motiCookie["batch"].ToString();
            string Year = motiCookie["Year"].ToString();
            string Sname = motiCookie["Sname"].ToString();
            string trust = motiCookie["trust"].ToString();

            //Yes userId is found. Mission accomplished.
            HttpContext.Current.Session["Studentname"] = motiName;
            HttpContext.Current.Session["acadmicyear"] = AC;

            HttpContext.Current.Session["StudentCode"] = moticode;
            HttpContext.Current.Session["class"] = moticlass;
            HttpContext.Current.Session["batch"] = motibatch;
            HttpContext.Current.Session["Year"] = Year;
            HttpContext.Current.Session["Sname"] = Sname;
            HttpContext.Current.Session["trust"] = trust;
        }
    }
    [WebMethod]
    public static string insertnews(List<string> ilist)
    {
        string insertstr = "", strresult = "", conn11="";
        OperationClass operation = new OperationClass();
        DateTime date = new DateTime();
        if (ilist[0] != "null" && ilist[0] != "" && ilist[0] != "dd/MM/yyyy" && ilist[0] != null)
        {
            date = DateTime.ParseExact(ilist[0], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            conn11 = date.ToString("MM/dd/yyyy");

        }
        else
        {
            ilist[0] = null;
        }
        DateTime saveNow = DateTime.Now;       
        string studentCode = Convert.ToString(HttpContext.Current.Session["StudentCode"]);
        string AcadmicCode = Convert.ToString(HttpContext.Current.Session["Year"]);
        string moti = @"select * from tbladmissionfeemaster where applicant_type='" + Convert.ToString(HttpContext.Current.Session["StudentCode"]) + "' and acadmic_year=" + Convert.ToString(HttpContext.Current.Session["Year"]) +" and isnull(IsCancelled,0)!=1";
        DataTable dtmoti = operation.GetTable4Command(moti);     
        ilist[3] = ilist[3].Replace("'", "''");
        ilist[4] = ilist[4].Replace("'","''");
        var watch = ilist[1] + " " + ilist[2];
        string reqfor = ilist[3];
        string reqdesc = ilist[4];
        try
        {
            string moti1 = string.Format(@" select * from tblrequestforminformation where convert(date ,created_On)=  CONVERT(date, GETDATE()) and student_code='{0}'", Convert.ToString(HttpContext.Current.Session["StudentCode"]));
            DataTable dtmoti1 = new DataTable();
            dtmoti1 = operation.GetTable4Command(moti1);
            if (dtmoti1.Rows.Count < 1)
                {                   
                    insertstr = string.Format(@"insert into tblrequestforminformation(date,Timing,student_code,Batch_Code,Class_Name,Division,GR_Number,Roll_Number,Contact_no,Requestfor,RequestDescription,Created_On,acadmic_year) 
values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}',getdate(),'{12}')select 100", conn11, watch,Convert.ToString(HttpContext.Current.Session["StudentCode"]),dtmoti.Rows[0]["Batch_Code"],dtmoti.Rows[0]["Class_Name"],
       dtmoti.Rows[0]["Division"], dtmoti.Rows[0]["GR_Number"], dtmoti.Rows[0]["Roll_Number"], dtmoti.Rows[0]["Contact_no"], ilist[3], ilist[4],Convert.ToString(HttpContext.Current.Session["StudentCode"]), Convert.ToString(HttpContext.Current.Session["Year"]));
                }
                else
                {
                    insertstr = string.Format(@"if exists(select * from tblrequestforminformation where Date='{0}' and student_code='{1}') select 101", conn11, Convert.ToString(HttpContext.Current.Session["StudentCode"]));
                }
                strresult = operation.ExecuteScalar4Command(insertstr);
          
        }
        catch (Exception ex)
        {
        }
        return strresult;
    }

    [WebMethod]
    public static List<BusinessEntities> getdetails()
    {
        string details = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            details = string.Format(@"select Convert(varchar(15),Date,103)Date, Timing, Requestfor, RequestDescription,Feedbackbyinstitute,institutestatus   from tblrequestforminformation where Acadmic_Year={0} order by Date", Convert.ToInt32(HttpContext.Current.Session["Year"]));
                DataTable dt = operation.GetTable4Command(details);
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow rows in dt.Rows)
                    {
                        BusinessEntities buss = new BusinessEntities();
                      //  buss.ID = Convert.ToInt32(rows["id"]);
                        buss.Date = Convert.ToString(rows["Date"]);
                        buss.Time = Convert.ToString(rows["Timing"]);
                        buss.Subject = Convert.ToString(rows["Requestfor"]);
                        buss.School = Convert.ToString(rows["RequestDescription"]);
                        buss.AgencyName = Convert.ToString(rows["Feedbackbyinstitute"] == DBNull.Value ? "-" : rows["Feedbackbyinstitute"]);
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
    public static string DeleteMssg(string ID)
    {
        OperationClass operation = new OperationClass();
        string strResult = "";
        string query = string.Format(@"if exists(Select * from tbl_MasterNews where Id='{0}')
begin delete from tbl_MasterNews where Id='{0}'
 Select 100
end else begin select -100 end
 ", ID);
        strResult = operation.ExecuteScalar4Command(query);
        return strResult;
    }


    [WebMethod]
    public static List<BusinessEntities> fetchdetails(int Id)
    {
        string details = "", result = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            details = string.Format(@"select Id,convert(varchar,TodayDate,103) as 'Date',Timing,Subject,Description,Active from tbl_MasterNews where Id={0}", Id);
            DataTable dt = operation.GetTable4Command(details);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities buss = new BusinessEntities();
                    buss.ID = Convert.ToInt32(rows["Id"]);
                    buss.Date = Convert.ToString(rows["Date"]);
                    buss.Time = Convert.ToString(rows["Timing"]);
                    buss.Subject = Convert.ToString(rows["Subject"]);
                    buss.School = Convert.ToString(rows["Description"]);
                    buss.AccountId = Convert.ToInt16(rows["Active"]);
                    ilist.Add(buss);
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }
}