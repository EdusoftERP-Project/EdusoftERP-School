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
        //if (Session["UserName"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}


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
    public static List<BusinessEntities> Getsearchdetails(string gprnumber, string studentname, string jointdate, string surname, string studentid, string admissionformno)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = "", condition = "", condition1 = "";
            if (gprnumber != "")
            {
                condition = condition + " and  gr_number='" + gprnumber + "'";
                condition1 = condition1 + " gr_number='" + gprnumber + "'";
                
            }
            if (studentname != "")
            {
                condition = condition + " and  name='" + studentname + "'";
                condition1 = condition1 + " name='" + studentname + "'";
            }
            if (surname != "")
            {
                condition = condition + " and  SurName='" + surname + "'";
                condition1 = condition1 + " SurName='" + surname + "'";
            }
            if (jointdate != "")
            {
                DateTime datajoint = new DateTime();

                datajoint = DateTime.ParseExact(jointdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                jointdate = datajoint.ToString("MM/dd/yyyy");

                condition = condition + " and  DATEDIFF(D,CONVERT(VARCHAR(10),a.created_on,101),'" + jointdate + "') = 0";
                condition1 = condition1 + " DATEDIFF(D,CONVERT(VARCHAR(10),a.created_on,101),'" + jointdate + "') = 0";
            }

            if (studentid != "")
            {
                condition = condition + " and  Applicant_Type='" + studentid + "'";
                condition1 = condition1 + " Applicant_Type='" + studentid + "'";
            }
            if (admissionformno != "" && Convert.ToString(admissionformno).Trim() != Convert.ToString("").Trim())
            {
                condition = condition + " and  Form_Number='" + admissionformno + "'";
                condition1 = condition1 + " Form_Number='" + admissionformno + "'";
            }
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code => !string.IsNullOrWhiteSpace(code)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
            DataTable dt = new DataTable();
            selectstatment = string.Format(@"SELECT distinct Applicant_Type 'Code',isnull(form_number,'') form_number,
Roll_Number 'RN', UPPER(Name)+' '+upper(FATHER_NAME)+' '+upper(SURNAME) as 'Name',a.Gr_Number GR,convert(varchar,b.Roman_Keyword)+' - '+a.Division as 'Standard',convert(varchar(12),Admission_Date,103) as 'Admission Date',
            isnull(IsCancelled,0) 'InActive',isnull(IsLc,0) IsLc,isnull(long_AB,0)long_AB,Receipt_No 'Receipt No'
            FROM  tbladmissionfeemaster a,tblclassmaster b where  a.batch_code=b.batchcode and a.acadmic_year=b.acadmic_year and a.division=b.division 
and a.Class_name=b.CLASS_name 
and a.Acadmic_Year={1} and a.batch_code in ({2}) {0}", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]),BatchCodeList);
             dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count <= 0)
            {
                selectstatment = string.Format(@"SELECT distinct Applicant_Type 'Code',isnull(form_number,'') form_number,
Roll_Number 'RN', UPPER(Name)+' '+upper(FATHER_NAME)+' '+upper(SURNAME) as 'Name',a.Gr_Number GR,convert(varchar,b.Roman_Keyword)+' - '+a.Division as 'Standard',convert(varchar(12),Admission_Date,103) as 'Admission Date',
            isnull(IsCancelled,0) 'InActive',isnull(IsLc,0) IsLc,isnull(long_AB,0)long_AB,Receipt_No 'Receipt No'
            FROM  tbladmissionfeemaster a,tblclassmaster b where  a.batch_code=b.batchcode and a.acadmic_year=b.acadmic_year and a.division=b.division and a.Class_name=b.CLASS_name 
and a.Acadmic_Year=(select max(Acadmic_Year) from tbladmissionfeemaster where {1}) and a.batch_code in ({2}) {0}", condition, condition1, BatchCodeList);
              dt = opration.GetTable4Command(selectstatment);
            }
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
                    business.FormNumber = Convert.ToString(rows["form_number"]);
                    business.Division = Convert.ToString(rows["Standard"]);
                    if (Convert.ToInt32(rows["InActive"]) == 0 && Convert.ToInt32(rows["IsLc"]) == 0 && Convert.ToInt32(rows["long_AB"]) == 0)
                    {
                        //business.Status = "Active";
                        business.Status = "Active";
                    }
                    else if (Convert.ToInt32(rows["InActive"]) == 1 && Convert.ToInt32(rows["IsLc"]) == 1)
                    {
                        business.Status = "Left-LC";
                    }
                    else if (Convert.ToInt32(rows["InActive"]) == 1 &&  Convert.ToInt32(rows["long_AB"]) == 1)
                    {
                        business.Status = "Left-LA";
                    }
                    else 
                    {
                        business.Status = "Left-AC";
                    }

                    ilist.Add(business);
                }
            }
        }
        catch (Exception m)
        {
        }
        return ilist;
    }

    //    [WebMethod]
    //    public static List<BusinessEntities> ViewStudentAcadmicyeardetails(string gprnumber, string studentname, string jointdate, string surname, string studentid)
    //    {
    //        List<BusinessEntities> ilist = new List<BusinessEntities>();
    //        OperationClass opration = new OperationClass();
    //        try
    //        {
    //            string selectstatment = "", condition = "";
    //            if (gprnumber != "")
    //            {
    //                condition = condition + " and  gr_number='" + gprnumber + "'";
    //            }
    //            if (studentname != "")
    //            {
    //                condition = condition + " and  name='" + studentname + "'";
    //            }
    //            if (surname != "")
    //            {
    //                condition = condition + " and  SurName='" + surname + "'";
    //            }
    //            if (jointdate != "")
    //            {
    //                DateTime datajoint = new DateTime();

    //                datajoint = DateTime.ParseExact(jointdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
    //                jointdate = datajoint.ToString("MM/dd/yyyy");

    //                condition = condition + " and  DATEDIFF(D,CONVERT(VARCHAR(10),a.created_on,101),'" + jointdate + "') = 0";
    //            }

    //            if (studentid != "")
    //            {
    //                condition = condition + " and  Applicant_Type='" + studentid + "'";
    //            }

    //            selectstatment = string.Format(@"SELECT Applicant_Type 'Code',
    //UPPER(Name)+' '+upper(FATHER_NAME)+' '+upper(SURNAME) as 'Name',acadmicyear 'Year'
    //            FROM  tbladmissionfeemaster a, tblcompanymaster c where a.Acadmic_Year=c.CompanyCode and a.applicant_type=", studentid);

    //            DataTable dt = opration.GetTable4Command(selectstatment);
    //            if (dt.Rows.Count > 0)
    //            {
    //                HttpContext.Current.Session["dt"] = dt;
    //                foreach (DataRow rows in dt.Rows)
    //                {
    //                    BusinessEntities business = new BusinessEntities();
    //                    business.ReceiptNo = Convert.ToInt32(rows["Receipt No"]);
    //                    business.RollNumber = Convert.ToInt32(rows["RN"]);
    //                    business.StudentCode = Convert.ToString(rows["Code"]);
    //                    business.Name = Convert.ToString(rows["Name"]);
    //                    business.Date = Convert.ToString(rows["Admission Date"]);
    //                    business.GRNumber = Convert.ToString(rows["GR"]);
    //                    business.Division = Convert.ToString(rows["Standard"]);
    //                    if (Convert.ToInt32(rows["InActive"]) == 0)
    //                    {
    //                        business.Status = "Active";
    //                    }
    //                    else
    //                        business.Status = "Inactive";

    //                    ilist.Add(business);
    //                }
    //            }
    //        }
    //        catch (Exception m)
    //        {
    //        }
    //        return ilist;
    //    }

    [WebMethod]
    public static List<string> getgrnumber(string grnumber)
    {
        OperationClass oc = new OperationClass();
        List<string> ilist = new List<string>();
        try
        {
            string select = string.Format(@"Select distinct gr_number from tbladmissionfeemaster WHERE GR_Number is not null and 
GR_Number<>'' and Acadmic_Year={0} and gr_number like '{1}%'", Convert.ToInt32(HttpContext.Current.Session["Year"]), grnumber);
            DataTable dt = oc.GetTable4Command(select);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["GR_Number"]));
            }
        }
        catch (Exception m)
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
Acadmic_Year={0} and lower(name) like '{1}%'", Convert.ToInt32(HttpContext.Current.Session["Year"]), name));
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["Name"]));
            }
        }
        catch (Exception l)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> getformno(string formno)
    {

        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();
        try
        {
            DataTable dt = operation.GetTable4Command(string.Format(@"select Distinct Form_Number From tbladmissionfeemaster where  
Acadmic_Year={0} and lower(Form_Number) like '{1}%'", Convert.ToInt32(HttpContext.Current.Session["Year"]), formno));
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["Form_Number"]));
            }
        }
        catch (Exception l)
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
            DataTable dt = operation.GetTable4Command(string.Format(@"select Distinct SurName From tbladmissionfeemaster where Acadmic_Year={0} and  lower(surname) like '{1}%'", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname));
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["SurName"]));
            }
        }
        catch (Exception u)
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
            DataTable dt = operation.GetTable4Command(string.Format(@"select Distinct Applicant_Type From tbladmissionfeemaster where Acadmic_Year={0} and lower(applicant_type) like '{1}%'", Convert.ToInt32(HttpContext.Current.Session["Year"]), studentcode));
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["Applicant_Type"]));
            }
        }
        catch (Exception b)
        {
        }
        return ilist;
    }

}
