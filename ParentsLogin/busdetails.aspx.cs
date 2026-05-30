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

public partial class ParentsLogin_busdetails : System.Web.UI.Page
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
        //HttpContext.Current.Session["StudentCode"] = Session["StudentCode"];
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
    public static List<BusinessEntities> getdetails()
    {
        string details = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {

//            details = string.Format(@"  select a.Source,a.Destination,BusFee,bus_no,Driver_name,contact_no,route_no,Time picktime,droptime
//  ,DATENAME(MM, a.created_on) AS [Registor_Month] 
//  from dbo.tblStudentRegisterforBus a,tblbusmaster b
//  where a.Source=b.Source and a.Destination=b.Destination and a.Acadmic_year=b.Acadmic_year
//   and a.Acadmic_year={0} and a.applicant_type='{1}'", HttpContext.Current.Session["Year"], HttpContext.Current.Session["StudentCode"]);
            details = string.Format(@"select distinct convert(varchar,a.registrationdate,103)registrationdate ,upper(e.RTORegistrationNo)RTORegistrationNo,upper(Destination)Destination,
upper(Driver_Name)Driver_Name,Driver_No,upper(Attendant_Name)Attendant_Name,Attendant_Mobile_No,
Convert(varchar,a.ServiceStart,103) ServiceStart,upper(a.Smonth)Smonth,upper(a.emonth)emonth,a.Totalmonth,a.BusFee  as 'MontlyFare',
upper(pick)pick,
upper(droptime)droptime,isnull(IsCanceled,0)IsCanceled
from tblStudentRegisterforBus a,tblclassmaster b ,tblstudentmaster c,tbladmissionfeemaster d,tblbusdetailsinfo e
where a.class_name=b.class_name and a.applicant_type=student_code and a.division=b.division and a.batch_code=b.BatchCode and a.acadmic_year=e.acadmic_year
 and d.Applicant_type=a.applicant_type and a.class_name=d.Class_Name 
 and a.Destination=e.stopname  and a.applicant_type='{1}' and a.acadmic_year={0}
 order by  registrationdate asc", HttpContext.Current.Session["Year"], HttpContext.Current.Session["StudentCode"]);
           DataTable dt = operation.GetTable4Command(details);          

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {

                        //BusinessEntities buss = new BusinessEntities();
                        //buss.Remark4 = Convert.ToString(rows["Source"]);
                        //buss.Date = Convert.ToString(rows["Destination"]);
                        //buss.Time = Convert.ToString(rows["BusFee"]);
                        //buss.Subject = Convert.ToString(rows["bus_no"]);
                        //buss.DriverName = Convert.ToString(rows["Driver_name"]);
                        //buss.BusNo = Convert.ToString(rows["contact_no"]);
                        //buss.Name1 = Convert.ToString(rows["route_no"]);
                        //buss.Paper1 = Convert.ToString(rows["picktime"]);
                        //buss.FatherName = Convert.ToString(rows["droptime"]);
                        //ilist.Add(buss);

                    BusinessEntities buss = new BusinessEntities();
                    buss.Restrict = Convert.ToString(rows["registrationdate"]);
                    buss.RMNo = Convert.ToString(rows["RTORegistrationNo"]);
                    buss.Remark4 = Convert.ToString(rows["Destination"]);
                    buss.Subject = Convert.ToString(rows["Driver_Name"]);
                    buss.DriverName = Convert.ToString(rows["Driver_No"] == DBNull.Value ? "0" : rows["Driver_No"]);
                    buss.BusNo = Convert.ToString(rows["Attendant_Name"]);
                    buss.Name1 = Convert.ToString(rows["Attendant_Mobile_No"] == DBNull.Value ? "0" : rows["Attendant_Mobile_No"]);
                    buss.result = Convert.ToString(rows["ServiceStart"]);
                    buss.Remark2 = Convert.ToString(rows["Smonth"]);
                    buss.Retion_C_C = Convert.ToString(rows["emonth"]);
                    buss.Remark1 = Convert.ToString(rows["Totalmonth"]);
                    buss.Remark3 = Convert.ToString(rows["MontlyFare"] == DBNull.Value ? "0" : rows["MontlyFare"]);
                    buss.FatherName = Convert.ToString(rows["pick"]);
                    buss.Mother_Email_Address = Convert.ToString(rows["droptime"]);                   
                   // buss.AC = Convert.ToString(rows["IsCanceled"]);
                    if (Convert.ToString(rows["IsCanceled"]) =="0")
                    {
                        buss.AC = "Active";
                    }
                    else
                    {
                        buss.AC = "InActive";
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
}