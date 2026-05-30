using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;

public partial class MasterPage_Default : System.Web.UI.Page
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
    public static List<string> GetBatchCode()
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"SELECT distinct UPPER(BatchCode) BatchCode,class FROM tblbatchmaster where acadmic_year={0} order by class", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["BatchCode"]));

            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }
    [WebMethod]
    public static List<string> GetBatchCodewithDetails()
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"SELECT distinct UPPER(BatchCode) BatchCode,UPPER(Batch_for) Batch_for,class,upper(Divison) Divison,Total_Fee,isnull(Current_Strength,0) Current_Strength,Max_student_Class FROM tblbatchmaster where acadmic_year={0} order by class", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["BatchCode"]) + "|" + Convert.ToString(rows["Batch_for"]) + "|" + Convert.ToString(rows["class"]) + "|" + Convert.ToString(rows["divison"]) + "|" + Convert.ToString(rows["total_fee"]) + "|" + Convert.ToString(rows["Current_Strength"]) + "|" + Convert.ToString(rows["Max_student_Class"]));

            }

        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> GetBatchCodewithBatchFor()
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"SELECT distinct batch_id,UPPER(BatchCode) BatchCode,class,UPPER(Batch_For) Batch_For,UPPER(divison) divison,acadmic_year FROM tblbatchmaster where  acadmic_year={0} order by class", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["BatchCode"]) + " | " + Convert.ToString(rows["Batch_For"]) + " | " + Convert.ToString(rows["batch_id"]) + " | " + Convert.ToString(rows["class"]) + " | " + Convert.ToString(rows["divison"]).ToUpper() + " | " + Convert.ToString(rows["acadmic_year"]).ToUpper());

            }

        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> GetBatchCodewithBatchForNew(string Class)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"SELECT distinct batch_id,UPPER(BatchCode) BatchCode,class,UPPER(Batch_For) Batch_For,UPPER(divison) divison,acadmic_year FROM tblbatchmaster where  acadmic_year={0} and class in ({1}) order by class", Convert.ToInt32(HttpContext.Current.Session["Year"]), Class);
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["BatchCode"]) + " | " + Convert.ToString(rows["Batch_For"]) + " | " + Convert.ToString(rows["batch_id"]) + " | " + Convert.ToString(rows["class"]) + " | " + Convert.ToString(rows["divison"]).ToUpper() + " | " + Convert.ToString(rows["acadmic_year"]).ToUpper());
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }
    [WebMethod]
    public static List<string> GetStudentCode(Int32 isCondition)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = "";
            if (isCondition == 0)
                selectstatment = string.Format(@"select Student_Code,SurName,Name,Father_Name,Gr_Number,roll_number from tblstudentmaster a order by student_code");
            else if (isCondition == 2)
            {
                // selectstatment = string.Format(@"select Student_Code,a.SurName,a.Name,a.Father_Name,c.Gr_Number,c.roll_number,a.batch_id,b.batch_for,batchCode from tbladmissionfeemaster a ,tblbatchmaster b,tblstudentmaster c where a.batch_id=b.batch_id and a.acadmic_year={0} order by student_code", Convert.ToInt32(HttpContext.Current.Session["Year"]));
                selectstatment = string.Format(@"select distinct Applicant_Type Student_Code, a.SurName,a.Name,a.Father_Name,batchCode,a.Gr_Number,Batch_for,a.roll_number,Balance_fee,convert(varchar,Due_Date,103) Due_Date,c.batch_id from tblbatchmaster c, tbladmissionfeemaster a where a.batch_id=c.batch_id and a.acadmic_year={0} and lower(applicant_type)!='new' order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            }
            else if (isCondition == 3)
            {
                // selectstatment = string.Format(@"select Student_Code,a.SurName,a.Name,a.Father_Name,c.Gr_Number,c.roll_number,a.batch_id,b.batch_for,batchCode from tbladmissionfeemaster a ,tblbatchmaster b,tblstudentmaster c where a.batch_id=b.batch_id and a.acadmic_year={0} order by student_code", Convert.ToInt32(HttpContext.Current.Session["Year"]));
                selectstatment = string.Format(@"select Student_Code,SurName,Name,Father_Name,Gr_Number,roll_number,Self_Moblie_Number,Father_Mobile_number,Mother_Mobile_Number from tblstudentmaster a order by student_code");
            }
            else
                selectstatment = string.Format(@"select distinct Applicant_Type Student_Code, a.SurName,a.Name,a.Father_Name,batchCode,a.Gr_Number,Batch_for,a.roll_number,Balance_fee,convert(varchar,Due_Date,103) Due_Date,c.batch_id from tblbatchmaster c, tbladmissionfeemaster a where a.batch_id=c.batch_id and ispending=1 and a.acadmic_year={0}  and lower(applicant_type)!='new' order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    if (isCondition == 0)
                        ilist.Add(Convert.ToString(rows["Student_Code"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper());
                    else if (isCondition == 2)
                        ilist.Add(Convert.ToString(rows["Student_Code"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Batch_for"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_id"]).ToUpper());
                    else if (isCondition == 3)
                        ilist.Add(Convert.ToString(rows["Student_Code"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + "  |  " + Convert.ToString(rows["Self_Moblie_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Mobile_number"]).ToUpper() + "  |  " + Convert.ToString(rows["Mother_Mobile_number"]).ToUpper());
                    else
                        ilist.Add(Convert.ToString(rows["Student_Code"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Batch_for"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + "  |  " + Convert.ToString(rows["Balance_fee"]).ToUpper() + "  |  " + Convert.ToString(rows["Due_Date"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_id"]).ToUpper());
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> GetStudentCodeonEnterstudentcode(Int32 isCondition, string studentcode)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = "";
            if (isCondition == 0)
                selectstatment = string.Format(@"select Student_Code,SurName,Name,Father_Name,Gr_Number,roll_number from tblstudentmaster a order by student_code");
            else if (isCondition == 2)
            {
                selectstatment = string.Format(@"select distinct Applicant_Type Student_Code, a.SurName,a.Name,a.Father_Name,batchCode,a.Gr_Number,Batch_for,a.roll_number,Balance_fee,convert(varchar,Due_Date,103) Due_Date,c.batch_id from  tbladmissionfeemaster a,tblbatchmaster c where a.batch_id=c.batch_id and a.acadmic_year={0} and lower(applicant_type)!='new' and (lower(surname) like '{1}%') order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), studentcode);
            }
            else if (isCondition == 3)
            {
                selectstatment = string.Format(@"select Student_Code,a.SurName,a.Name,a.Father_Name,a.Gr_Number,a.roll_number,Self_Moblie_Number,Father_Mobile_number,Mother_Mobile_Number from tblstudentmaster a,tbladmissionfeemaster b where convert(varchar,a.student_code) =applicant_type and lower(applicant_type) != 'new' and lower(a.surname) like '{0}%' order by student_code", studentcode);
            }
            else if (isCondition == 4)
            {
                selectstatment = string.Format(@"select distinct Applicant_Type Student_Code, a.SurName,a.Name,a.Father_Name,batchCode,a.Gr_Number,Batch_for,a.roll_number,Balance_fee,convert(varchar,Due_Date,103) Due_Date,c.batch_id from tbladmissionfeemaster a,tblbatchmaster c where a.batch_id=c.batch_id and a.acadmic_year={0}  and lower(applicant_type)!='new' and isnull(ispending,0)=1 and (lower(surname) like '{1}%') order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), studentcode);
            }
            else if (isCondition == 5)
            {
                selectstatment = string.Format(@"select distinct Applicant_Type Student_Code, a.SurName,a.Name,a.Father_Name,batchCode,a.Gr_Number,Batch_for,a.roll_number,Balance_fee,convert(varchar,Due_Date,103) Due_Date,c.batch_id from tbladmissionfeemaster a,tblbatchmaster c where a.batch_id=c.batch_id and a.acadmic_year={0}  and isnull(ispending,0)=1 and (lower(surname) like '{1}%') order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), studentcode);
            }
            else if (isCondition == 6)
            {
                selectstatment = string.Format(@"select distinct Applicant_Type Student_Code, a.SurName,a.Name,a.Father_Name,batchCode,a.Gr_Number,Batch_for,a.roll_number,Balance_fee,convert(varchar,Due_Date,103) Due_Date,c.batch_id from tbladmissionfeemaster a,tblbatchmaster c where a.batch_id=c.batch_id and a.acadmic_year={0}   and (lower(surname) like '{1}%') order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), studentcode);
            }
            else if (isCondition == 7)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, a.SurName,a.Name,a.Father_Name from tbladmissionfeemaster a,tblbatchmaster c where a.batch_id=c.batch_id and a.acadmic_year={0} and (lower(surname) like '{1}%') order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), studentcode);
            }
            else
                selectstatment = string.Format(@"select distinct Applicant_Type Student_Code, a.SurName,a.Name,a.Father_Name,batchCode,a.Gr_Number,Batch_for,a.roll_number,Balance_fee,convert(varchar,Due_Date,103) Due_Date,c.batch_id from tbladmissionfeemaster a,tblbatchmaster c where a.batch_id=c.batch_id and a.acadmic_year={0}  and lower(applicant_type)!='new' and isnull(ispending,0)=1  order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    if (isCondition == 0)
                        ilist.Add(Convert.ToString(rows["Student_Code"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper());
                    else if (isCondition == 2)
                        ilist.Add(Convert.ToString(rows["Student_Code"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Batch_for"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_id"]).ToUpper());
                    else if (isCondition == 3)
                        ilist.Add(Convert.ToString(rows["Student_Code"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + "  |  " + Convert.ToString(rows["Self_Moblie_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Mobile_number"]).ToUpper() + "  |  " + Convert.ToString(rows["Mother_Mobile_number"]).ToUpper());
                    else if (isCondition == 7)
                        ilist.Add(Convert.ToString(rows["Receipt_no"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper());
                    else
                        ilist.Add(Convert.ToString(rows["Student_Code"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Batch_for"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + "  |  " + Convert.ToString(rows["Balance_fee"]).ToUpper() + "  |  " + Convert.ToString(rows["Due_Date"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_id"]).ToUpper());
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> GetStudentCodeonEnterstudentcodewithBatchcode(Int32 isCondition, string studentcode, string batchid)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = "";
            if (isCondition == 0)
                // selectstatment 
                selectstatment = string.Format(@"select Student_Code,SurName,Name,Father_Name,Gr_Number,roll_number from tblstudentmaster a order by student_code");
            else if (isCondition == 2)
                // selectstatment = string.Format(@"select Student_Code,a.SurName,a.Name,a.Father_Name,c.Gr_Number,c.roll_number,a.batch_id,b.batch_for,batchCode from tbladmissionfeemaster a ,tblbatchmaster b,tblstudentmaster c where a.batch_id=b.batch_id and a.acadmic_year={0} order by student_code", Convert.ToInt32(HttpContext.Current.Session["Year"]));
                selectstatment = string.Format(@"select distinct Applicant_Type Student_Code, a.SurName,a.Name,a.Father_Name,batchCode,a.Gr_Number,Batch_for,a.roll_number,Balance_fee,convert(varchar,Due_Date,103) Due_Date,c.batch_id from  tbladmissionfeemaster a,tblbatchmaster c where a.batch_id=c.batch_id and a.acadmic_year={0} and lower(applicant_type)!='new' and (lower(surname) like '{1}%') order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), studentcode);
            else if (isCondition == 3)
                // selectstatment = string.Format(@"select Student_Code,a.SurName,a.Name,a.Father_Name,c.Gr_Number,c.roll_number,a.batch_id,b.batch_for,batchCode from tbladmissionfeemaster a ,tblbatchmaster b,tblstudentmaster c where a.batch_id=b.batch_id and a.acadmic_year={0} order by student_code", Convert.ToInt32(HttpContext.Current.Session["Year"]));
                selectstatment = string.Format(@"select Student_Code,a.SurName,a.Name,a.Father_Name,a.Gr_Number,a.roll_number,Self_Moblie_Number,Father_Mobile_number,Mother_Mobile_Number from tblstudentmaster a,tbladmissionfeemaster b where convert(varchar,a.student_code) =applicant_type and lower(applicant_type) != 'new' and lower(a.surname) like '{0}%' and batch_id={1} and a.acadmic_year={2} order by student_code", studentcode, batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            else if (isCondition == 4)
                // selectstatment 
                selectstatment = string.Format(@"select distinct Applicant_Type Student_Code, a.SurName,a.Name,a.Father_Name,batchCode,a.Gr_Number,Batch_for,a.roll_number,Balance_fee,convert(varchar,Due_Date,103) Due_Date,c.batch_id from tbladmissionfeemaster a,tblbatchmaster c where a.batch_id=c.batch_id and a.acadmic_year={0}  and lower(applicant_type)!='new' and isnull(ispending,0)=1 and (lower(surname) like '{1}%') order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), studentcode);
            else
                // selectstatment 
                selectstatment = string.Format(@"select distinct Applicant_Type Student_Code, a.SurName,a.Name,a.Father_Name,batchCode,a.Gr_Number,Batch_for,a.roll_number,Balance_fee,convert(varchar,Due_Date,103) Due_Date,c.batch_id from tbladmissionfeemaster a,tblbatchmaster c where a.batch_id=c.batch_id and a.acadmic_year={0}  and lower(applicant_type)!='new' and isnull(ispending,0)=1  order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    if (isCondition == 0)
                        ilist.Add(Convert.ToString(rows["Student_Code"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper());
                    else if (isCondition == 2)
                        ilist.Add(Convert.ToString(rows["Student_Code"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Batch_for"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_id"]).ToUpper());
                    else if (isCondition == 3)
                        ilist.Add(Convert.ToString(rows["Student_Code"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + "  |  " + Convert.ToString(rows["Self_Moblie_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Mobile_number"]).ToUpper() + "  |  " + Convert.ToString(rows["Mother_Mobile_number"]).ToUpper());
                    else
                        ilist.Add(Convert.ToString(rows["Student_Code"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Batch_for"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + "  |  " + Convert.ToString(rows["Balance_fee"]).ToUpper() + "  |  " + Convert.ToString(rows["Due_Date"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_id"]).ToUpper());
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> GetStudentCodeWithRailway(string studentcode)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = "";

            selectstatment = string.Format(@"select Student_Code,SurName,Name,Father_Name,Gr_Number,roll_number,Rail_Local,Rail_Native from tblstudentmaster a where lower(surname) like '{0}%'order by student_code", studentcode);

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    ilist.Add(Convert.ToString(rows["Student_Code"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + 
                    Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + 
                    Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + "  |  " + 
                    Convert.ToString(rows["Rail_Local"]).ToUpper() + "  |  " + Convert.ToString(rows["Rail_Native"]).ToUpper());
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }
    [WebMethod]
    public static List<string> GetFormNumber(Int32 isCondition, string FormNo)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"SELECT distinct UPPER(Form_Number) Form_Number FROM tbladmissionfeemaster where lower(rtrim(ltrim(Form_Number))) like '{1}%' {0}", isCondition == 1 ? " and isnull(iscancelled,0)=0 and lower(rtrim(ltrim(Form_Number))) not in (select distinct lower(rtrim(ltrim(Form_Number))) from tblstudentmaster) and acadmic_year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) : " and  isnull(iscancelled,0)=0 and acadmin_year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]), FormNo);
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["Form_Number"]));

            }

        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> GetSchoolCode(string SchoolName)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"SELECT distinct schoolCode,SchoolName,GovIndexNo,address FROM tblschoolmaster where lower(SchoolName) like '{0}%' order by SchoolName", SchoolName);
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["GovIndexNo"]).ToUpper() + "  |  " + Convert.ToString(rows["SchoolName"]).ToUpper() + "  |  " + Convert.ToString(rows["schoolCode"]).ToUpper() + "  |  " + Convert.ToString(rows["Address"]).ToUpper());

            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> GetSubjectCode()
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"SELECT distinct SubjectCode,title FROM tblcoursemaster where acadmic_year={0} order by SubjectCode", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["SubjectCode"]) + " | " + Convert.ToString(rows["title"]));

            }

        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> GetSubjectCodewithbatchid(string batch)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"SELECT distinct SubjectCode,title FROM tblcoursemaster where acadmic_year={0} and batch_id={1} order by SubjectCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), batch);
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["SubjectCode"]) + " | " + Convert.ToString(rows["title"]));

            }

        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> GetSubjectCodewithbatchidsemester(string batch, string semester)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = "";
            if (semester != "")
                selectstatment = string.Format(@"SELECT distinct SubjectCode,title FROM tblcoursemaster where acadmic_year={0} and batch_id={1} and semester={2} order by SubjectCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), batch, semester);
            else
                selectstatment = string.Format(@"SELECT distinct SubjectCode,title FROM tblcoursemaster where acadmic_year={0} and batch_id={1} order by SubjectCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), batch);

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["SubjectCode"]) + " | " + Convert.ToString(rows["title"]));

            }

        }
        catch (Exception ex)
        {
        }
        return ilist;
    }
    [WebMethod]
    public static List<string> GetBoardCode(string BoardName)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"SELECT BoardName,BoardCode,code FROM tblboardmaster where lower(BoardName) like '{0}%' order by BoardName", BoardName);
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["BoardCode"]).ToUpper() + "  |  " + Convert.ToString(rows["BoardName"]).ToUpper() + "  |  " + Convert.ToString(rows["code"]).ToUpper());

            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }
    [WebMethod]
    public static List<BusinessEntities> GetExams()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"SELECT * from tblexammaster");
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.ID = Convert.ToInt32(rows["exam_ID"]);
                    business.Exam = Convert.ToString(rows["Exam"]);
                    ilist.Add(business);
                }

            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetAcadmicYear()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select companycode,acadmicyear,Isselected from tblcompanymaster where companycode={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.ID = Convert.ToInt32(rows["companycode"]);
                    business.Acadmicyear = Convert.ToString(rows["acadmicyear"]);
                    business.Isselected = Convert.ToBoolean(rows["Isselected"]);
                    ilist.Add(business);
                }

            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> GetStudentCode_New(Int32 isCondition)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = "";
            if (isCondition == 0)
                selectstatment = string.Format(@"select Student_Code,SurName,Name,Father_Name,Gr_Number,roll_number from tblstudentmaster a order by student_code");
            else if (isCondition == 2)
            {
                selectstatment = string.Format(@"select distinct Applicant_Type Student_Code, a.SurName,a.Name,a.Father_Name,batchCode,a.Gr_Number,Batch_for,a.roll_number,Balance_fee,convert(varchar,Due_Date,103) Due_Date,c.batch_id from tblbatchmaster c, tbladmissionfeemaster a where a.batch_id=c.batch_id and a.acadmic_year={0} and lower(applicant_type)!='new' order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            }
            else if (isCondition == 3)
            {
                selectstatment = string.Format(@"select Student_Code,SurName,Name,Father_Name,Gr_Number,roll_number,Self_Moblie_Number,Father_Mobile_number,Mother_Mobile_Number from tblstudentmaster a order by student_code");
            }
            else
                selectstatment = string.Format(@"select distinct Applicant_Type Student_Code, a.SurName,a.Name,a.Father_Name,batchCode,a.Gr_Number,Batch_for,a.roll_number,Balance_fee,convert(varchar,Due_Date,103) Due_Date,c.batch_id from tblbatchmaster c, tbladmissionfeemaster a where a.batch_id=c.batch_id and ispending=1 and a.acadmic_year={0}  and lower(applicant_type)!='new' order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    if (isCondition == 0)
                        ilist.Add(Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + " | " + Convert.ToString(rows["Student_Code"]));
                    else if (isCondition == 2)
                        ilist.Add(Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Batch_for"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_id"]).ToUpper() + "  |  " + Convert.ToString(rows["Student_Code"]));
                    else if (isCondition == 3)
                        ilist.Add(Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + "  |  " + Convert.ToString(rows["Self_Moblie_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Mobile_number"]).ToUpper() + "  |  " + Convert.ToString(rows["Mother_Mobile_number"]).ToUpper() + "  |  " + Convert.ToString(rows["Student_Code"]));
                    else
                        ilist.Add(Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Batch_for"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + "  |  " + Convert.ToString(rows["Balance_fee"]).ToUpper() + "  |  " + Convert.ToString(rows["Due_Date"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_id"]).ToUpper() + "  |  " + Convert.ToString(rows["Student_Code"]));
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> Getstudentforreceiptdetails(Int32 isCondition, string surname)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = "";
            if (isCondition == 1)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, SurName,Name,Father_Name,batchCode,a.batch_id from tbladmissionfeemaster a,tblbatchmaster c where a.batch_id=c.batch_id and a.acadmic_year={0} and (lower(surname) like '{1}%') and isnull(iscancelled,0)=0 order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 2)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, SurName,Name,Father_Name,batchCode,a.batch_id from tblfeemaster a,tblstudentmaster b,tblbatchmaster c where a.applicant_no=b.student_code and a.batch_id=c.batch_id and a.acadmic_year={0} and (lower(surname) like '{1}%') and fee_type=2 order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 3)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, SurName,Name,Father_Name,batchCode,a.batch_id from tblfeemaster a,tblstudentmaster b,tblbatchmaster c where a.applicant_no=b.student_code and a.batch_id=c.batch_id and a.acadmic_year={0} and (lower(surname) like '{1}%') and fee_type=3 order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 4)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, SurName,Name,Father_Name,batchCode,a.batch_id from tblfeemaster a,tblstudentmaster b,tblbatchmaster c where a.applicant_no=b.student_code and a.batch_id=c.batch_id and a.acadmic_year={0} and (lower(surname) like '{1}%') and fee_type=4 order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 5)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, SurName,Name,Father_Name,batchCode,a.batch_id from tblfeemaster a,tblstudentmaster b,tblbatchmaster c where a.applicant_no=b.student_code and a.batch_id=c.batch_id and a.acadmic_year={0} and (lower(surname) like '{1}%') and fee_type=5 order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 6)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, SurName,Name,Father_Name,batchCode,a.batch_id from tblfeemaster a,tblstudentmaster b,tblbatchmaster c where a.applicant_no=b.student_code and a.batch_id=c.batch_id and a.acadmic_year={0} and (lower(surname) like '{1}%') and fee_type=6 order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 7)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, SurName,Name,Father_Name,batchCode,a.batch_id from tblfeemaster a,tblstudentmaster b,tblbatchmaster c where a.applicant_no=b.student_code and a.batch_id=c.batch_id and a.acadmic_year={0} and (lower(surname) like '{1}%') and fee_type=7 order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 8)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, SurName,Name,Father_Name,batchCode,a.batch_id from tbladmissionfeemaster a,tblbatchmaster c where a.batch_id=c.batch_id and a.acadmic_year={0} and (lower(surname) like '{1}%') and isnull(iscancelled,0)=1 order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 9)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, SurName,Name,Father_Name,batchCode,a.batch_id from tbladmissionfeemaster a,tblbatchmaster c where a.batch_id=c.batch_id and a.acadmic_year={0} and (lower(surname) like '{1}%') and isnull(IsTransfer,0)=0 order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 10)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, SurName,Name,Father_Name,batchCode,a.batch_id from tbladmissionfeemaster a,tblbatchmaster c where a.batch_id=c.batch_id and a.acadmic_year={0} and (lower(surname) like '{1}%') and isnull(IsTransfer,0)=1 order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 11)
            {
                selectstatment = string.Format(@"select distinct entryno Receipt_no, SurName,Name,Father_Name,batchCode,a.batch_id from tblliabrarydetails a,tblstudentmaster b,tblbatchmaster c where a.student_code=b.student_code and a.batch_id=c.batch_id and a.acadmic_year={0} and (lower(surname) like '{1}%')  order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 12)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, SurName,Name,Father_Name,batchCode,a.batch_id,d.location,d.project_name,d.amount from tblfeemaster a,tblstudentmaster b,tblbatchmaster c,tblindvisitMaster d where a.applicant_no=b.student_code and a.batch_id=c.batch_id and a.particulars=d.project_name and a.acadmic_year={0} and (lower(surname) like '{1}%') and fee_type=12 order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    if (isCondition == 12)
                        ilist.Add(Convert.ToString(rows["Receipt_no"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_id"]).ToUpper() + "  |  " + Convert.ToString(rows["project_name"]).ToUpper() + "  |  " + Convert.ToString(rows["location"]).ToUpper() + "  |  " + Convert.ToString(rows["amount"]));
                    else
                        ilist.Add(Convert.ToString(rows["Receipt_no"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_id"]).ToUpper());
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }
    [WebMethod]
    public static List<string> GetStudentCode_Newwithstudencode(Int32 isCondition, string surname)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = "";
            if (isCondition == 0)
                selectstatment = string.Format(@"select Student_Code,SurName,Name,Father_Name,Gr_Number,roll_number from tblstudentmaster a where lower(surname) like '{0}%' order by student_code", surname);
            else if (isCondition == 2)
            {
                selectstatment = string.Format(@"select distinct Applicant_Type Student_Code, a.SurName,a.Name,a.Father_Name,batchCode,a.Gr_Number,Batch_for,a.roll_number,Balance_fee,convert(varchar,Due_Date,103) Due_Date,c.batch_id from tblbatchmaster c, tbladmissionfeemaster a where a.batch_id=c.batch_id and a.acadmic_year={0} and lower(applicant_type)!='new' and lower(a.surname) like '{1}%' order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 3)
            {
                selectstatment = string.Format(@"select Student_Code,SurName,Name,Father_Name,Gr_Number,roll_number,Self_Moblie_Number,Father_Mobile_number,Mother_Mobile_Number from tblstudentmaster a where lower(surname) like '{0}%' order by student_code", surname);
            }
            else if (isCondition == 4)
            {
                selectstatment = string.Format(@"select distinct Applicant_Type Student_Code, a.SurName,a.Name,a.Father_Name,batchCode,a.Gr_Number,Batch_for,a.roll_number,Balance_fee,convert(varchar,Due_Date,103) Due_Date,c.batch_id from tblbatchmaster c, tbladmissionfeemaster a where a.batch_id=c.batch_id and a.acadmic_year={0}  and lower(applicant_type)!='new' and lower(a.surname) like '{1}%' order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 7)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, a.SurName,a.Name,a.Father_Name,batchCode,a.batch_id from tbladmissionfeemaster a,tblbatchmaster c where a.batch_id=c.batch_id and a.acadmic_year={0} and (lower(surname) like '{1}%') order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 8)
            {
                selectstatment = string.Format(@"select distinct Applicant_type, a.SurName,a.Name,a.Father_Name,batchCode,a.batch_id,Batch_for from tbladmissionfeemaster a,tblbatchmaster c where a.batch_id=c.batch_id and a.acadmic_year={0} and rtrim(ltrim(lower(a.applicant_type)))!='new' and (lower(a.surname) like '{1}%') order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 9)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, a.SurName,a.Name,a.Father_Name,batchCode,a.batch_id from tbladmissionfeemaster a,tblbatchmaster c where a.batch_id=c.batch_id and a.acadmic_year={0} and  Ispending=1 and (lower(surname) like '{1}%') order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 10)
            {
                selectstatment = string.Format(@"select distinct a.Student_Code, SurName,Name,Father_Name,a.Gr_Number,batchCode,a.batch_id,Batch_for,a.roll_number from tblliabrarydetails a,tblstudentmaster b,tblbatchmaster c where a.student_code=b.student_code and a.batch_id=c.batch_id and a.acadmic_year={0} and (lower(surname) like '{1}%')  order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);

            }
            else
                selectstatment = string.Format(@"select distinct Applicant_Type Student_Code, a.SurName,a.Name,a.Father_Name,batchCode,a.Gr_Number,Batch_for,a.roll_number,Balance_fee,convert(varchar,Due_Date,103) Due_Date,c.batch_id,class,divison from tblbatchmaster c, tbladmissionfeemaster a where a.batch_id=c.batch_id and ispending=1 and a.acadmic_year={0}  and lower(applicant_type)!='new' and lower(a.surname) like '{1}%' order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    if (isCondition == 0)
                        ilist.Add(Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + " | " + Convert.ToString(rows["Student_Code"]));
                    else if (isCondition == 2)
                        ilist.Add(Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Batch_for"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_id"]).ToUpper() + "  |  " + Convert.ToString(rows["Student_Code"]));
                    else if (isCondition == 3)
                        ilist.Add(Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + "  |  " + Convert.ToString(rows["Self_Moblie_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Mobile_number"]).ToUpper() + "  |  " + Convert.ToString(rows["Mother_Mobile_number"]).ToUpper() + "  |  " + Convert.ToString(rows["Student_Code"]));
                    else if (isCondition == 4)
                        ilist.Add(Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Student_Code"]));
                    else if (isCondition == 7)
                        ilist.Add(Convert.ToString(rows["Receipt_no"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_id"]).ToUpper());
                    else if (isCondition == 8)
                        ilist.Add(Convert.ToString(rows["Applicant_type"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_id"]).ToUpper() + "  |  " + Convert.ToString(rows["Batch_for"]).ToUpper());
                    else if (isCondition == 9)
                        ilist.Add(Convert.ToString(rows["Receipt_no"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_id"]).ToUpper());
                    else if (isCondition == 10)
                        ilist.Add(Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Batch_for"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_id"]).ToUpper() + "  |  " + Convert.ToString(rows["Student_Code"]));
                    else
                        ilist.Add(Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Batch_for"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + "  |  " + Convert.ToString(rows["Balance_fee"]).ToUpper() + "  |  " + Convert.ToString(rows["Due_Date"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_id"]).ToUpper() + "  |  " + Convert.ToString(rows["Student_Code"]) + "  |  " + Convert.ToString(rows["Class"]) + "  |  " + Convert.ToString(rows["Divison"]));
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> GetBatchCodeOnKeyEnter(string BatchCode)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"SELECT distinct UPPER(BatchCode) BatchCode,UPPER(Batch_for) Batch_for,class,upper(Divison) Divison,Total_Fee,isnull(Current_Strength,0) Current_Strength,Max_student_Class,batch_Id,acadmic_year FROM tblbatchmaster where acadmic_year={0} and batchCode like '{1}%' order by class", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCode.Trim());
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["BatchCode"]) + "|" + Convert.ToString(rows["Batch_for"]) + "|" + Convert.ToString(rows["class"]) + "|" + Convert.ToString(rows["divison"]) + "|" + Convert.ToString(rows["total_fee"]) + "|" + Convert.ToString(rows["Current_Strength"]) + "|" + Convert.ToString(rows["Max_student_Class"]) + "|" + Convert.ToString(rows["batch_id"]) + " | " + Convert.ToString(rows["acadmic_year"]).ToUpper());

            }

        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> GetBatchCodeOnKeyEnterWithClass(string BatchCode, string Class)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"SELECT distinct batch_id,UPPER(BatchCode) BatchCode,class,UPPER(Batch_For) Batch_For,UPPER(divison) divison,acadmic_year  FROM tblbatchmaster where acadmic_year={0} and batchCode like '{1}%' and class in ({2})order by class", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCode.Trim(), Class);
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["BatchCode"]) + " | " + Convert.ToString(rows["Batch_For"]) + " | " + Convert.ToString(rows["batch_id"]) + " | " + Convert.ToString(rows["class"]) + " | " + Convert.ToString(rows["divison"]).ToUpper() + " | " + Convert.ToString(rows["acadmic_year"]).ToUpper());
            }

        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> GetBatchCodeOnKeyEnterWithClassYear(string BatchCode, string Class, string Year)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"SELECT distinct batch_id,UPPER(BatchCode) BatchCode,class,UPPER(Batch_For) Batch_For,UPPER(divison) divison,acadmic_year  FROM tblbatchmaster where acadmic_year={0} and batchCode like '{1}%' and class in ({2})order by class", Convert.ToInt32(Year), BatchCode.Trim(), Class);
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["BatchCode"]) + " | " + Convert.ToString(rows["Batch_For"]) + " | " + Convert.ToString(rows["batch_id"]) + " | " + Convert.ToString(rows["class"]) + " | " + Convert.ToString(rows["divison"]).ToUpper() + " | " + Convert.ToString(rows["acadmic_year"]).ToUpper());
            }

        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetMenuAccess(string ParentMenu)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            DataTable dtmenudetails = null;
            if (Convert.ToInt32(HttpContext.Current.Session["UserID"]) != 1)
                dtmenudetails = operation.GetTable4Command(string.Format("SELECT Menu_ID,Parent_Menu_ID  FROM   Access_Details  WHERE  UserId={0} and Parent_Menu_ID={1} order by Menu_ID", Convert.ToInt32(HttpContext.Current.Session["UserID"]), ParentMenu));
            else
                dtmenudetails = operation.GetTable4Command(string.Format("SELECT Menu_ID,Parent_Menu_ID  FROM   Menu_master  where Parent_Menu_ID={0} order by Menu_ID", ParentMenu));
            if (dtmenudetails.Rows.Count > 0)
            {
                //Add values to list
                foreach (DataRow rows in dtmenudetails.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.MenuID = Convert.ToString(rows["Menu_ID"]);
                    bussiness.ParentID = Convert.ToString(rows["Parent_Menu_ID"]);
                    bussiness.GroupName = Convert.ToString(HttpContext.Current.Session["GroupName"]);
                    //add to list
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> GetstudentCodeByClass(string surname, string Class)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select distinct Applicant_type, a.SurName,a.Name,a.Father_Name,batchCode,a.batch_id,
Batch_for,class,Divison,Roll_Number,GR_Number from tbladmissionfeemaster a,tblbatchmaster c where a.batch_id=c.batch_id and a.acadmic_year={0} 
and rtrim(ltrim(lower(a.applicant_type)))!='new' and (lower(a.surname) like '{1}%') and class  in ({2}) order by batchCode",
Convert.ToInt32(HttpContext.Current.Session["Year"]), surname, Class);

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    ilist.Add(Convert.ToString(rows["Applicant_type"]) + "  |  " +
                        Convert.ToString(rows["SurName"]).ToUpper() + "  |  " +
                        Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " +
                        Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_id"]).ToUpper() + "  |  " +
                        Convert.ToString(rows["Batch_for"]).ToUpper() + "  |  " + Convert.ToString(rows["class"]).ToUpper() + "  |  " +
                        Convert.ToString(rows["divison"]).ToUpper() + "|" +
                         Convert.ToString(rows["Roll_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  ");
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetstudentCodeByClassOnEnter(string surname, string Class)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select distinct Applicant_type, a.SurName,a.Name,a.Father_Name,batchCode,a.batch_id,Batch_for,Divison,class from tbladmissionfeemaster a,tblbatchmaster c where a.batch_id=c.batch_id and a.acadmic_year={0} and rtrim(ltrim(lower(a.applicant_type)))!='new' and (lower(a.Applicant_type) like '{1}') and class  in ({2}) order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname, Class);

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.StudentCode = Convert.ToString(rows["Applicant_type"]);
                    business.SurName = Convert.ToString(rows["SurName"]).ToUpper();
                    business.Name = Convert.ToString(rows["Name"]).ToUpper();
                    business.FatherName = Convert.ToString(rows["Father_Name"]).ToUpper();
                    business.BatchCode = Convert.ToString(rows["batchCode"]).ToUpper();
                    business.BatchID = Convert.ToInt32(rows["batch_id"]);
                    business.BatchFor = Convert.ToString(rows["Batch_for"]).ToUpper();
                    business.Division = Convert.ToString(rows["Divison"]).ToUpper();
                    business.Class = Convert.ToInt32(rows["class"]);

                    ilist.Add(business);
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }


    [WebMethod]
    public static List<string> GetCategory(string Category)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select Category_Name,Description,BookCategoryID from tblbookcategorymaster where ltrim(lower(Category_Name)) like '{0}%' order by Category_Name", Category);

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    ilist.Add(Convert.ToString(rows["Category_Name"]) + "  |  " + Convert.ToString(rows["Description"]).ToUpper() + "  |  " + Convert.ToString(rows["BookCategoryID"]).ToUpper());
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> GetBooks(string BookName)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select BookCode,BookTitle,ISBN,Publish_Year,ID from tblbookmaster where ltrim(lower(BookTitle)) like '{0}%'  order by BookTitle", BookName);

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    ilist.Add(Convert.ToString(rows["BookCode"]) + "  |  " + Convert.ToString(rows["BookTitle"]).ToUpper() + "  |  " + Convert.ToString(rows["ISBN"]).ToUpper() + "  |  " + Convert.ToString(rows["Publish_Year"]).ToUpper() + "  |  " + Convert.ToString(rows["ID"]).ToUpper());
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }
    [WebMethod]
    public static List<string> GetAuthor(string Author)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select Author,BookCode,BookTitle,ISBN,Publish_Year,ID from tblbookmaster where ltrim(lower(Author)) like '{0}%'  order by BookTitle", Author);

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    ilist.Add(Convert.ToString(rows["Author"]) + "  |  " + Convert.ToString(rows["BookCode"]) + "  |  " + Convert.ToString(rows["BookTitle"]).ToUpper() + "  |  " + Convert.ToString(rows["ISBN"]).ToUpper() + "  |  " + Convert.ToString(rows["Publish_Year"]).ToUpper() + "  |  " + Convert.ToString(rows["ID"]).ToUpper());
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> GetBookswithcategory(string BookName, string category)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select BookCode,BookTitle,ISBN,Publish_Year,ID,Author from tblbookmaster where ltrim(lower(BookTitle)) like '{0}%' and category_id={1} order by BookTitle", BookName, category);

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    ilist.Add(Convert.ToString(rows["BookCode"]) + "  |  " + Convert.ToString(rows["BookTitle"]).ToUpper() + "  |  " + Convert.ToString(rows["ISBN"]).ToUpper() + "  |  " + Convert.ToString(rows["Publish_Year"]).ToUpper() + "  |  " + Convert.ToString(rows["author"]).ToUpper() + "  |  " + Convert.ToString(rows["ID"]).ToUpper());
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }
    [WebMethod]
    public static List<BusinessEntities> GetCategoryDetails()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select Category_Name,BookCategoryID from tblbookcategorymaster order by Category_Name");

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Category = Convert.ToString(rows["Category_Name"]);
                    bussiness.ID = Convert.ToInt32(rows["BookCategoryID"]);
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }
    [WebMethod]
    public static List<string> GetMistype(string Mistype)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select upper(Mis_type) Mis_type from tblmistypemaster where ltrim(lower(Mis_type)) like '{0}%' order by Mis_type asc", Mistype);

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    ilist.Add(Convert.ToString(rows["Mis_type"]));
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }
    [WebMethod]
    public static List<string> GetProejctCode(string ProjectName)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"SELECT ProjectCode,Project_Name,Location,Address,CONVERT(VARCHAR(10), Project_Date, 103) AS Project_Date,
isnull(Project_Day,'') Project_Day,isnull(Arrival_Time,'') Arrival_Time,isnull(Departure_Time,'') Departure_Time,Amount 
FROM tblindvisitMaster where lower(Project_Name) like '{0}%' order by  Project_Name", ProjectName);
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["Project_Name"]).ToUpper() + "  |  "
                        + Convert.ToString(rows["ProjectCode"]).ToUpper() + "  |  "
                        + Convert.ToString(rows["Location"]).ToUpper() + "  |  "
                        + Convert.ToString(rows["Address"]).ToUpper() + "  |  "
                        + Convert.ToString(rows["Project_Date"]).ToUpper() + "  |  "
                        + Convert.ToInt32(rows["Amount"]));


            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> GetDataReference(Int32 isCondition, string getData)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = "";
            if (isCondition == 1)
            {
                selectstatment = string.Format(@"select Level_ID,LevelName,Qualification from tblLevelMaster
where lower(Qualification) like '%{0}%' and Acadmic_Year={1} order by LevelName", getData, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            }
            else if (isCondition == 2)
            {
                selectstatment = string.Format(@"select Level_ID,LevelName,Qualification from tblLevelMaster
where lower(LevelName) like '%{0}%' and Acadmic_Year={1} order by LevelName", getData, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            }
            else if (isCondition == 3)
            {
                selectstatment = string.Format(@"select ID,Reference_Name,Branch,Account_Number from tblReferenceMaster
where lower(Reference_Name) like '%{0}%' and Acadmic_Year={1} order by Reference_Name", getData, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            }
            else if (isCondition == 3)
            {
                selectstatment = string.Format(@"select ID,Reference_Name,Branch,Account_Number from tblReferenceMaster
where lower(Account_Number) like '%{0}%' and Acadmic_Year={1} order by Reference_Name", getData, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            }
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    if (isCondition == 1)
                        ilist.Add(Convert.ToInt32(rows["Level_ID"]) + "  |  " + Convert.ToString(rows["LevelName"]).ToUpper() + "  |  " + Convert.ToString(rows["Qualification"]).ToUpper());
                    else if (isCondition == 2)
                        ilist.Add(Convert.ToInt32(rows["Level_ID"]) + "  |  " + Convert.ToString(rows["LevelName"]).ToUpper() + "  |  " + Convert.ToString(rows["Qualification"]).ToUpper());
                    else if (isCondition == 3)
                        ilist.Add(Convert.ToInt32(rows["ID"]) + "  |  " + Convert.ToString(rows["Reference_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Branch"]).ToUpper() + "  |  " + Convert.ToInt64(rows["Account_Number"]));

                }
            }
        }
        catch (Exception ex)
        {

        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> insertdegreedetails(string Batchcode, string StudentCode, int Semester, int Isupdate, string ExamCode, int type)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();
        string insertstatement = "";
        try
        {
            if (Isupdate == 1)//insertionstr
            {
                if (type == 1)//all
                {
                    if (StudentCode.ToUpper() == "YYY" || StudentCode.Trim() == "")
                    {

                        //insertstatement =string.Format("@select distinct student_Code,c.batchcode,a.roll_number,upper(b.surname+' '+b.father_name+' '+b.name) as 'Name' ,b.Self_Moblie_Number contact_No from tbladmissionfeemaster a,tblstudentmaster b,tblbatchmaster c 
                        //                                    where convert(varchar,b.student_Code)=applicant_type and rtrim(ltrim(lower(applicant_type))) !='new' and a.batch_id=c.batch_id

                        //    and a.Acadmic_Year={1} and isnull(iscancelled,0)=0 and  batchcode={0} and  Semester={3} and subjectcode='{4}'order by a.roll_number",Batchcode, StudentCode,Semester,Convert.ToInt32(HttpContext.Current.Session["Year"]), ExamID, Semester, SubjectCode);


                        insertstatement = string.Format("@select distinct student_Code,c.batchcode,a.roll_number,upper(b.surname+' '+b.father_name+' '+b.name) as 'Name' ,b.Self_Moblie_Number contact_No from tbladmissionfeemaster a,tblstudentmaster b,tblbatchmaster c where convert(varchar,b.student_Code)=applicant_type and rtrim(ltrim(lower(applicant_type))) !='new' and a.batch_id=c.batch_id and isnull(iscancelled,0)=0 and batchcode={0} and  Semester={1} and a.Acadmic_Year={2} ", Batchcode, Semester, Convert.ToInt32(HttpContext.Current.Session["Year"]));

                    }
                    else
                    {
                        insertstatement = string.Format("@select distinct student_Code,c.batchcode,a.roll_number,upper(b.surname+' '+b.father_name+' '+b.name) as 'Name' ,b.Self_Moblie_Number contact_No from tbladmissionfeemaster a,tblstudentmaster b,tblbatchmaster c where convert(varchar,b.student_Code)=applicant_type and rtrim(ltrim(lower(applicant_type))) !='new' and a.batch_id=c.batch_id and isnull(iscancelled,0)=0 and batchcode={0} and  Semester={1} and a.Acadmic_Year={2} and student_code={3} ", Batchcode, Semester, Convert.ToInt32(HttpContext.Current.Session["Year"]), StudentCode);

                    }



                }
                else if (type == 2)//atkt
                {
                    if (StudentCode.ToUpper() == "YYY" || StudentCode.Trim() == "")
                    {
                        insertstatement = string.Format("@select distinct student_Code,c.batchcode,a.roll_number,upper(b.surname+' '+b.father_name+' '+b.name) as 'Name' ,b.Self_Moblie_Number contact_No from tbladmissionfeemaster a,tblstudentmaster b,tblbatchmaster c where convert(varchar,b.student_Code)=applicant_type and rtrim(ltrim(lower(applicant_type))) !='new' and a.batch_id=c.batch_id and isnull(iscancelled,0)=0 and batchcode={0} and  Semester={1} and a.Acadmic_Year={2} ", Batchcode, Semester, Convert.ToInt32(HttpContext.Current.Session["Year"]));


                    }

                    else
                    {

                        insertstatement = string.Format("@select distinct student_Code,c.batchcode,a.roll_number,upper(b.surname+' '+b.father_name+' '+b.name) as 'Name' ,b.Self_Moblie_Number contact_No from tbladmissionfeemaster a,tblstudentmaster b,tblbatchmaster c where convert(varchar,b.student_Code)=applicant_type and rtrim(ltrim(lower(applicant_type))) !='new' and a.batch_id=c.batch_id and isnull(iscancelled,0)=0 and batchcode={0} and  Semester={1} and a.Acadmic_Year={2} and student_code={3} ", Batchcode, Semester, Convert.ToInt32(HttpContext.Current.Session["Year"]), StudentCode);
                    }


                }

            }
            DataTable dt = opration.GetTable4Command(insertstatement);
            if (dt.Rows.Count > 0)
            {
                //Int32 z = 0;
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussinesss = new BusinessEntities();
                    bussinesss.StudentCode = Convert.ToString(row["student_Code"]);
                    bussinesss.RollNumber = Convert.ToInt32(row["roll_number"]);
                    bussinesss.Name = Convert.ToString(row["Name"]);
                    if (Isupdate == 2 && type == 2)
                        bussinesss.AtktExamAttempt = Convert.ToString(row["atktexamattempt"]);
                    else
                        bussinesss.AtktExamAttempt = "1";
                    ilist.Add(bussinesss);

                }
            }
            //                insertstatement = string.Format(@"if not exists(select * from tblBoardExamSeatEntry where studentcode={1} or boardseatno='{6}' )
            //    begin insert tblBoardExamSeatEntry(boardseatno,batch_id,studentcode,name,roll_number,class,division,created_by,acadmic_year,stream,created_on)
            //    values ('{6}',{0},{1},'{2}',{5},12,'{4}',{7},{8},'{3}',getdate()) select 100 end else select -1 ",
            //    Convert.ToInt32(ilist[0] == "" ? "0" : ilist[0] == "null" ? "0" : ilist[0]), ilist[1], ilist[2].ToUpper(), ilist[3], ilist[4].ToUpper(), 
            //    ilist[5].ToUpper(), ilist[6].ToUpper(), Convert.ToInt32(HttpContext.Current.Session["UserID"]), Convert.ToInt32(HttpContext.Current.Session["Year"]));
            //                insertstatement = string.Format(@"if not exists(select * from tblBoardExamSeatEntry where roll_number={5} and stream='{3}' and division='{4}')
            //    begin insert into tblBoardExamSeatEntry(boardseatno,batch_id,studentcode,name,roll_number,class,division,created_by,acadmic_year,stream,created_on)
            //    values ('{6}',{0},{1},'{2}',{5},12,'{4}',{7},{8},'{3}',getdate()) select 100 end else select -1 ",
            //Convert.ToInt32(ilist[0] == "" ? "0" : ilist[0] == "null" ? "0" : ilist[0]), ilist[1], ilist[2].ToUpper(), ilist[3], ilist[4].ToUpper(),
            //ilist[5].ToUpper(), ilist[6].ToUpper(), Convert.ToInt32(HttpContext.Current.Session["UserID"]), Convert.ToInt32(HttpContext.Current.Session["Year"]));

            //                insertstatement =string.Format(@"if not exists (select * from uniSeatNo where BatchCode='{0}' and StudentCode={1} and examcode='{2}' and semester={3})
            //begin insert into uniSeatNo(BatchCode,StudentCode,examcode,semester,created_on,created_by,acadmic_year)
            //values ('{0}',{1},'{2}',{3},getdate(),{4},{5}) select 100 end else select -1",ilist[1],ilist[3],ilist[2],ilist[6],(HttpContext.Current.Session["Year"]),Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            //            }
            //            else
            //            {
            //    insertstatement = string.Format(@"if exists(select * from tblBoardExamSeatEntry where studentcode={1})
            //    begin    
            //    update tblBoardExamSeatEntry set modified_by={7},modified_on=getdate(),batch_id={0},studentcode={1},name='{2}',stream='{3}',
            //    roll_number={5},division='{4}',boardseatno='{6}' where studentcode={1} and Acadmic_year={8} select 200 end
            //    else select -2 ", Convert.ToInt32(ilist[0] == "" ? "0" : ilist[0] == "null" ? "0" : ilist[0]), ilist[1], ilist[2].ToUpper(), ilist[3],
            //    ilist[4].ToUpper(), ilist[5].ToUpper(), ilist[6].ToUpper(), Convert.ToInt32(HttpContext.Current.Session["UserID"]),
            //    Convert.ToInt32(HttpContext.Current.Session["Year"]));
            //    class
            //                insertstatement = string.Format(@"begin if not exists(select * from tblBoardExamSeatEntry where roll_number={5} and stream='{3}' and division='{4}')
            //     insert into tblBoardExamSeatEntry(batch_id,studentcode,name,stream,division,roll_number,boardseatno,acadmic_year,created_by,created_on,class)
            //    values ({0},{1},'{2}','{3}','{4}',{5},'{6}',{7},{8},getdate(),12)  
            //else update tblBoardExamSeatEntry set batch_id={0},name='{2}',stream='{3}',class=12,
            //    division='{4}',roll_number={5},boardseatno='{6}',acadmic_year={7},modified_by={8},modified_on=getdate()
            //    where roll_number={5} and stream='{3}' and division='{4}' and Acadmic_year={7} select 200 end",
            //    ilist[0], ilist[1], ilist[2], ilist[3], ilist[4], ilist[5], ilist[6], Convert.ToInt32(HttpContext.Current.Session["Year"]),
            //    Convert.ToInt32(HttpContext.Current.Session["UserID"]));

            //}
            //Convert.ToInt32(ilist[0] == "" ? "0" : ilist[0] == "null" ? "0" : ilist[0])
            //strResult = operationclass.ExecuteScalar4Command(insertstatement);
        }

        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }
}

