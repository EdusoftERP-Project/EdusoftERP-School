using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Web.Services;
using System.Collections.Generic;
using System.Globalization;

public partial class Reports_CharitableRegister : System.Web.UI.Page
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
    public static List<BusinessEntities> GetAdmissionReceipt(string startdate, string enddate, string student, string batchcode,  string ClassID, string Division)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "", orderClause = "";
            DataTable dta = new DataTable();
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();
            if (startdate != "" && enddate == "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                condition = condition + " and  DATEDIFF(d,convert(varchar,a.Admission_Date,101),'" + startdate + "')=0";
                orderClause = " order by aconvert(varchar,a.Admission_Date,103) asc";
            }
            if (startdate != "" && enddate != "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");

                condition = condition + " and  DATEDIFF(d,convert(varchar,a.Admission_Date,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.Admission_Date,101),'" + enddate + "')>=0";
                orderClause = " order by convert(varchar,a.Admission_Date,103) asc";
            }
            if (student != "")
            {
                if (student.ToLower() != "yyy")
                {
                    condition = condition + " and  rtrim(ltrim(lower(applicant_type))) ='" + student.ToLower().Trim() + "'";
                }
            }
            if (batchcode != "")
            {
                if (batchcode.ToLower() != "yyy")
                {
                    condition = condition + " and convert(varchar,a.batch_code) in (select BatchCode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                }
            }

            if (ClassID != "" && ClassID != "0")
            {
                condition += " and a.class_name='" + ClassID + "'";
            }

            if (Division != "" && Division != "0" && Division != "null" && Division != "Select")
            {
                condition += " and lower(a.division)='" + Division + "'";
            }

            DataTable dtadmission = operation.GetTable4Command(
                    string.Format(@"select distinct Receipt_No 'RN',isnull(Roll_Number,0) 'Roll No',upper(Applicant_type) as ID,isnull(b.Schoolfunds,0) Schoolfund,
UPPER(Surname +' '+Name+' '+ Father_Name) as 'Name',upper(a.Batch_Code) BatchCode,Total 'Paid',convert(varchar,a.Admission_Date,103) Date,
Total 'TotalFee',isnull(b.Sports,0) Sports,isnull(b.Material,0) Material,isnull(b.Activity,0) 'School Activity',isnull(b.Lab,0) Lab,
isnull(b.Karate,0) Karate,isnull(b.Other,0) Other,isnull(b.Book,0) Book,isnull(b.charges,0) 'Other Charges',roman_keyword+'/'+a.division 'STD'
from tbladmissionfeemaster a,tblCharitableEntry b,tblclassmaster c
where a.acadmic_year=b.Acadmicyear and a.class_name=c.class_name and a.division=c.division and 
a.Class_name=b.Classname and a.Division=b.division and a.Form_Number=b.form_no and
isnull(iscancelled,0)=0  and a.acadmic_year=c.acadmic_year {1}  order by Receipt_No asc", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, orderClause));
            if (dtadmission.Rows.Count > 0)
            {
                dta = dtadmission.DefaultView.ToTable(true, "RN", "Name", "STD", "Roll No", "Date",  "Schoolfund", "Sports", "Material", "School Activity", "Lab", "Karate", "Other", "Book", "Other Charges", "TotalFee", "Paid");
                HttpContext.Current.Session["dt"] = dta;

                int cnt = 0;
                decimal GrandPaidFee = 0,  GrandTermI = 0, GrandTermII = 0,
                    GrandComputer = 0, GrandOther = 0, GrandMonth = 0, GrandCalender = 0, GrandIDCard = 0, Grandsport = 0,
                    GrandNet = 0, GrandSchoolfund = 0, Grandschoolactivity = 0, GrandBook = 0, GrandSports=0;
                foreach (DataRow row in dtadmission.Rows)
                {
                    cnt += 1;
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.SrNo = cnt;
                    bussiness.ReceiptNo = Convert.ToInt32(row["RN"]);
                    bussiness.RollNumber = Convert.ToInt32(row["Roll No"]);
                    bussiness.StudentCode = Convert.ToString(row["ID"]).ToLower() == "new" ? "NEW" : Convert.ToString(row["ID"]).ToUpper();
                    bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                    bussiness.Date = Convert.ToString(row["date"]);
                    bussiness.strClass = Convert.ToString(row["STD"]);

                    bussiness.PaidFee = Convert.ToDecimal(row["Paid"]);
                    GrandPaidFee += Convert.ToDecimal(row["Paid"]);
                    bussiness.GrandTotalPaidFee = GrandPaidFee;

                    bussiness.NetFee = Convert.ToDecimal(row["TotalFee"]);
                    GrandNet += Convert.ToDecimal(row["TotalFee"]);
                    bussiness.PaidFeeNEW = GrandNet;

                    bussiness.Schoolfund = Convert.ToDecimal(row["Schoolfund"]);
                    GrandSchoolfund += Convert.ToDecimal(row["Schoolfund"]);
                    bussiness.GrandSchoolfund = GrandSchoolfund;

                    bussiness.TermFee = Convert.ToDecimal(row["Karate"]);
                    GrandTermI += Convert.ToDecimal(row["Karate"]);
                    bussiness.GrandTermI = GrandTermI;

                    bussiness.ComputerFee = Convert.ToDecimal(row["Lab"]);
                    GrandComputer += Convert.ToDecimal(row["Lab"]);
                    bussiness.GrandComputer = GrandComputer;

                    bussiness.OtherFee = Convert.ToDecimal(row["Other"]);
                    GrandOther += Convert.ToDecimal(row["Other"]);
                    bussiness.GrandOther = GrandOther;

                    bussiness.monthfee = Convert.ToDecimal(row["Other Charges"]);
                    GrandMonth += Convert.ToDecimal(row["Other Charges"]);
                    bussiness.GrandMonth = GrandMonth;

                    bussiness.calenderfee = Convert.ToDecimal(row["Material"]);
                    GrandCalender += Convert.ToDecimal(row["Material"]);
                    bussiness.GrandCalender = GrandCalender;

                    bussiness.schoolactivity = Convert.ToDecimal(row["School Activity"]);
                    Grandschoolactivity += Convert.ToDecimal(row["School Activity"]);
                    bussiness.Grandschoolactivity = Grandschoolactivity;

                    bussiness.bookfees = Convert.ToDecimal(row["Book"]);
                    GrandBook += Convert.ToDecimal(row["Book"]);
                    bussiness.GrandBook = GrandBook;

                    bussiness.sports = Convert.ToDecimal(row["Sports"]);
                    GrandSports += Convert.ToDecimal(row["Sports"]);
                    bussiness.Grandsport = GrandSports;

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
    public static void ViewFile()
    {
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt"];

            operation.createhtml(dtadmission, "CharitableFeeRegister", "Charitable Fee Register", 0);
        }
        catch (Exception ex)
        {

            throw;
        }

    }

}
