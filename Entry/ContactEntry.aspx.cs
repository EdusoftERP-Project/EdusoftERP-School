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

public partial class Entry_ContactEntry : System.Web.UI.Page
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
            string Access = myCookie["Access"].ToString();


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
            HttpContext.Current.Session["Access"] = Access;
        }
    }

    [WebMethod]
    public static List<string> GetStudentCodeAutocomplete(string name)
   {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code => !string.IsNullOrWhiteSpace(code)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
            string selectstatment = "";
                selectstatment = string.Format(@"select Student_Code,a.SurName,a.Name,a.Father_Name,a.Gr_Number,b.roll_number,b.batch_code,
Self_Moblie_Number,Father_Mobile_number,Mother_Mobile_Number from tblstudentmaster a ,tbladmissionfeemaster b
where (CONVERT(varchar,Student_Code)='{0}') and isnull(iscancelled,0)!=1  and Applicant_type=CONVERT(varchar,Student_Code) and b.acadmic_year={1} and b.Batch_Code in ({2}) order by b.roll_number", name.ToLower(), Convert.ToInt32(HttpContext.Current.Session["Year"]),BatchCodeList);

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    ilist.Add(Convert.ToString(rows["SurName"]).ToUpper() + "|" + 
                        Convert.ToString(rows["Name"]).ToUpper() + "|" + 
                        Convert.ToString(rows["Father_Name"]).ToUpper() + "|" + 
                        Convert.ToString(rows["Roll_number"]).ToUpper() + "|" + 
                        Convert.ToString(rows["Student_Code"]) + "|" + 
                        Convert.ToString(rows["Batch_Code"]));
                }
            }
        }
        catch (Exception ex)
        {

        }
        return ilist;
    }

    [WebMethod]
    public static List<string> GetStudents(string batchcode, string studentcode, string batchid, string ClassID,string division)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = "", condition = "";
            if (ClassID != "0" && ClassID.ToUpper() != "Select" && ClassID != "null")
            {
                condition = "and b.class_name='" + ClassID +"'";
            }
            if(division !="0" && division.ToUpper() != "SELECT" && division !="null")
            {
                condition += "and b.division='"+ division +"'";
            }
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code => !string.IsNullOrWhiteSpace(code)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
            if ((batchcode.ToLower().Trim() == "0" || batchcode.ToLower().Trim() == "" || batchcode.ToLower().Trim() == null) && studentcode != "" && studentcode.ToLower() != "yyy")
            {
                selectstatment = string.Format(@"select Student_Code,b.Roll_Number,ISNULL(a.SurName,'')+' '+ISNULL(a.name,'')+' '+ISNULL(a.Father_Name,'') as name,
                c.BatchCode,c.Batch_for,upper(b.Division)'Division',a.Self_Moblie_Number,a.Father_Mobile_number,a.Mother_Mobile_Number,
                a.Father_Email_Address 
                from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c
                where CONVERT(varchar,Student_Code)=b.Applicant_type and b.Batch_Code=c.BatchCode and b.Acadmic_Year=c.Acadmic_Year and 
                b.Class_Name=c.Batch_for and student_code={0} and b.acadmic_year={1} and isnull(iscancelled,0)!=1 and b.Batch_Code in ({3}) {2} order by b.roll_number",
                           studentcode, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition,BatchCodeList);
                DataTable dt = opration.GetTable4Command(selectstatment);
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow rows in dt.Rows)
                    {
                        ilist.Add(Convert.ToString(rows["BatchCode"]).ToUpper() + "|" + Convert.ToString(rows["Name"]).ToUpper()
                           + "|" + Convert.ToString(rows["Student_Code"]).ToUpper() + "|" + Convert.ToString(rows["Batch_for"]).ToUpper()
                           + "|" + Convert.ToString(rows["Division"]) + " / " + Convert.ToString(rows["Roll_Number"])
                           + "|" + Convert.ToString(rows["Self_Moblie_Number"]) + "|" + Convert.ToString(rows["Father_Mobile_number"])
                           + "|" + Convert.ToString(rows["Mother_Mobile_Number"]) + "|" + (Convert.ToString(rows["Father_Email_Address"]) == "NULL" ? "" : Convert.ToString(rows["Father_Email_Address"]) == null ? "" : Convert.ToString(rows["Father_Email_Address"]) == "0" ? "" : Convert.ToString(rows["Father_Email_Address"]).Trim()));
                    }
                }
            }
            else if (studentcode.ToLower().Trim() == "yyy" || studentcode.ToLower().Trim() == "")
            {
                selectstatment = string.Format(@"select distinct Student_Code,b.Roll_Number,ISNULL(a.SurName,'')+' '+ISNULL(a.name,'')+' '+ISNULL(a.Father_Name,'') as name,
                c.BatchCode,c.Class_Name,upper(c.Division)'Division',a.Self_Moblie_Number,a.Father_Mobile_number,a.Mother_Mobile_Number,
                a.Father_Email_Address,b.Batch_Code,c.Roman_Keyword 'standard' 
                from tblstudentmaster a,tbladmissionfeemaster b,tblclassmaster c
                where CONVERT(varchar,Student_Code)=b.Applicant_type and b.Batch_Code=c.BatchCode and b.acadmic_year=c.Acadmic_year and b.Division=c.division
                and b.Class_Name=c.Class_Name --and b.Batch_Code='{0}' 
and b.acadmic_year={1} and isnull(iscancelled,0)!=1 and b.Batch_Code in ({3}) {2} order by b.roll_number ",
                                 batchcode, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition,BatchCodeList);

                DataTable dt = opration.GetTable4Command(selectstatment);
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow rows in dt.Rows)
                    {
                        ilist.Add(Convert.ToString(rows["BatchCode"]).ToUpper() + "|" + Convert.ToString(rows["Name"]).ToUpper()
                          + "|" + Convert.ToString(rows["Student_Code"]).ToUpper() + "|" + Convert.ToString(rows["standard"]).ToUpper()
                          + "|" + Convert.ToString(rows["Division"]) + " / " + Convert.ToString(rows["Roll_Number"])
                          + "|" + Convert.ToString(rows["Self_Moblie_Number"]) + "|" + Convert.ToString(rows["Father_Mobile_number"])
                          + "|" + Convert.ToString(rows["Mother_Mobile_Number"]) + "|" + (Convert.ToString(rows["Father_Email_Address"]) == "NULL" ? "" : Convert.ToString(rows["Father_Email_Address"]) == null ? "" : Convert.ToString(rows["Father_Email_Address"]) == "0" ? "" : Convert.ToString(rows["Father_Email_Address"]).Trim()));
                    }
                }
            }
        }
        catch (Exception ex)
        {

        }
        return ilist;
    }

    [WebMethod]
    public static string UpdateStudentMobile(string mobileno, string studentcode, string category)
    {
        string returnStr = "";
        OperationClass operation = new OperationClass();
        try
        {
            string UpdateQuery = "";
            if (category.Trim() == "txtstudentno")
                UpdateQuery = string.Format(@"update tblstudentmaster set Self_Moblie_Number={0} where student_code={1} select 100", mobileno, studentcode);
            else if (category.Trim() == "txtfatherno")
                UpdateQuery = string.Format(@"update tblstudentmaster set Father_Mobile_number={0} where student_code={1} select 100", mobileno, studentcode);
            else if (category.Trim() == "txtmotherno")
                UpdateQuery = string.Format(@"update tblstudentmaster set Mother_Mobile_Number={0} where student_code={1} select 100", mobileno, studentcode);
            else if (category.Trim() == "txtemailid")
                UpdateQuery = string.Format(@"update tblstudentmaster set Father_Email_Address='{0}' where student_code={1} select 100", mobileno, studentcode);
            if (UpdateQuery != "")
                returnStr = operation.ExecuteScalar4Command(UpdateQuery);
        }
        catch (Exception ex)
        {
            returnStr = "50";
        }
        return returnStr;
    }
    

}
