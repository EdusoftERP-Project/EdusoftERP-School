using System;
using System.Collections;
using System.Collections.Generic;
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
using System.Text;
using System.IO;
using System.Globalization;

public partial class RecordRetrieval_StudentRetrival : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserName"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
    }

    [WebMethod]
    public static List<BusinessEntities> Getsearchdetails(string gprnumber, string studentname, string jointdate, string surname, string studentid)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = "", condition = "";
            if (gprnumber != "")
            {
                condition = condition + " and  gr_number='" + gprnumber + "'";
            }
            if (studentname != "")
            {
                condition = condition + " and  name='" + studentname + "'";
            }
            if (surname != "")
            {
                condition = condition + " and  SurName='" + surname + "'";
            }
            if (jointdate != "")
            {
                DateTime datajoint = new DateTime();

                datajoint = DateTime.ParseExact(jointdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                jointdate = datajoint.ToString("MM/dd/yyyy");

                condition = condition + " and  DATEDIFF(D,CONVERT(VARCHAR(10),a.created_on,101),'" + jointdate + "') = 0";
            }

            if (studentid != "")
            {
                condition = condition + " and  Applicant_Type='" + studentid + "'";
            }

            selectstatment = string.Format(@"SELECT distinct ROW_NUMBER() OVER (ORDER BY Receipt_No) AS Sr,Applicant_Type 'Code',
Roll_Number 'RN', Upper(SurName)+' '+upper(Name)+' '+Upper(Father_Name) as 'Name',Gr_Number GR,convert(varchar,b.Roman_Keyword)+' / '+Division as 'Standard',convert(varchar(12),Admission_Date,103) as 'Admission Date',
            IsCancelled 'InActive',Receipt_No 'Receipt No'
            FROM  tbladmissionfeemaster a,tblclassmaster b where a.IsCancelled=0 and a.Class_ID=b.CLASS_ID and a.Acadmic_Year={1} {0}", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dt;
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.ReceiptNo = Convert.ToInt32(rows["Receipt No"]);
                    business.RollNumber = Convert.ToInt32(rows["RN"]);
                    business.StudentCode = Convert.ToString(rows["Code"]);
                    business.Name = Convert.ToString(rows["Name"]);
                    business.Date = Convert.ToString(rows["Admission Date"]);
                    business.GRNumber = Convert.ToString(rows["GR"]);
                    business.Division = Convert.ToString(rows["Standard"]);
                    if (Convert.ToInt32(rows["InActive"]) == 0)
                    {
                        business.Status = "Active";
                    }
                    else
                        business.Status = "Inactive";

                    ilist.Add(business);
                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> getgrnumber(string grnumber)
    {
        OperationClass oc = new OperationClass();
        List<string> ilist = new List<string>();
        try
        {
            string select = string.Format(@"Select distinct gr_number from tbladmissionfeemaster WHERE GR_Number is not null and 
GR_Number<>'' and Acadmic_Year={0} and gr_number like '{1}%'", Convert.ToInt32(HttpContext.Current.Session["Year"]),grnumber);
            DataTable dt = oc.GetTable4Command(select);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["GR_Number"]));
            }
        }
        catch (Exception)
        { }
        return ilist;
    }

    [WebMethod]
    public static List<string> getName(string name)
    {

        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();
        try
        {
            DataTable dt = operation.GetTable4Command(string.Format(@"select Distinct Name From tbladmissionfeemaster where  
Acadmic_Year={0} and isnull(iscancelled,0)=0 and lower(name) like '{1}%'", Convert.ToInt32(HttpContext.Current.Session["Year"]),name));
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["Name"]));
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> getSurName(string surname)
    {

        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();
        try
        {
            DataTable dt = operation.GetTable4Command(string.Format(@"select Distinct SurName From tbladmissionfeemaster where Acadmic_Year={0} and isnull(iscancelled,0)=0 and lower(surname) like '{1}%'", Convert.ToInt32(HttpContext.Current.Session["Year"]),surname));
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["SurName"]));
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> getStudentCode(string studentcode)
    {

        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();
        try
        {
            DataTable dt = operation.GetTable4Command(string.Format(@"select Distinct Applicant_Type From tbladmissionfeemaster where Acadmic_Year={0} and isnull(iscancelled,0)=0 and lower(applicant_type) like '{1}%'", Convert.ToInt32(HttpContext.Current.Session["Year"]),studentcode));
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["Applicant_Type"]));
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }

}
