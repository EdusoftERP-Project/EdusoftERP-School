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
using System.Globalization;
using System.IO;
using System.Text;
public partial class Reports_RenewAdmissionRegister : System.Web.UI.Page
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
    public static List<BusinessEntities> GetAdmissionReceipt(string startdate, string enddate, string student, string batchcode, string onlynew, string ClassID, string Division)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "", orderClause = "";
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
                orderClause = " order by aconvert(varchar,a.Admission_Date,103) asc";
            }
            if (student != "")
            {
                if (student.ToLower() != "yyy")
                {
                    condition = condition + " and  rtrim(ltrim(lower(applicant_type))) ='" + student.ToLower().Trim() + "'";
                }
                orderClause = "  order by a.batch_id asc";
            }
            if (batchcode != "")
            {
                if (batchcode.ToLower() != "yyy")
                {
                    condition = condition + " and a.batch_ID in (select Batch_ID from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                }
                orderClause = " order by convert(varchar,a.Admission_Date,103) asc";
            }

            if (ClassID != "" && ClassID != "0")
            {
                condition += " and a.class_ID=" + ClassID;
            }

            if (Division != "" && Division != "0" && Division != "null")
            {
                condition += " and lower(a.division)='" + Division + "'";
            }

            DataTable dtadmission = operation.GetTable4Command(string.Format(@"select distinct Receipt_No 'Receipt No',
acadmicyear 'Year',isnull(Roll_Number,0) RN,upper(Applicant_type) as ID,Surname +' '+Name+' '+ Father_Name as 'Name',
upper(BatchCode) BatchCode,upper(GR_Number) GR,Fee_Paid 'Paid',convert(varchar,a.Admission_Date,103) Date,a.Total_Fee 'Total',
a.Addmission_Fee 'Admission',(a.Tuition_Fees * a.No_Month_Fees) 'Tuition',a.Term_Fee_I 'Term I',a.Term_Fee_II 'Term II',
a.Computer_Fee 'Computer',a.Other_Fee 'Other',Roman_Keyword 'STD',a.Division from tbladmissionfeemaster a,tblbatchmaster b,
tblclassmaster c,tblcompanymaster d where a.acadmic_year=d.CompanyCode and a.class_id=c.class_id and a.batch_id = b.batch_id and 
a.acadmic_year={0} and lower(admission_type)='renew' {1} order by Receipt_No asc",
Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, orderClause));
            if (dtadmission.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dtadmission;
                int cnt = 0;
                decimal GrandPaidFee = 0, GrandAdmission = 0, GrandTuition = 0,GrandTermI=0,GrandTermII=0,GrandComputer=0,GrandOther=0;
                foreach (DataRow row in dtadmission.Rows)
                {
                    cnt += 1;
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.SrNo = cnt;
                    bussiness.ReceiptNo = Convert.ToInt32(row["Receipt No"]);
                    bussiness.RollNumber = Convert.ToInt32(row["RN"]);
                    bussiness.StudentCode = Convert.ToString(row["ID"]).ToLower() != "new" ? Convert.ToString(row["RN"]) : Convert.ToString(row["ID"]).ToUpper();
                    bussiness.Name = Convert.ToString(row["Name"]);
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                    bussiness.GRNumber = Convert.ToString(row["GR"]);

                    bussiness.PaidFee = Convert.ToDecimal(row["Paid"]);
                    GrandPaidFee += Convert.ToDecimal(row["Paid"]);
                    bussiness.GrandTotalPaidFee = GrandPaidFee;

                    bussiness.Date = Convert.ToString(row["date"]);

                    bussiness.strClass = Convert.ToString(row["STD"]);
                    bussiness.Division = Convert.ToString(row["Division"]);

                    bussiness.AdmissionFee = Convert.ToDecimal(row["Admission"]);
                    GrandAdmission += Convert.ToDecimal(row["Admission"]);
                    bussiness.GrandAdmission = GrandAdmission;

                    bussiness.TutionFee = Convert.ToDecimal(row["Tuition"]);
                    GrandTuition += Convert.ToDecimal(row["Tuition"]);
                    bussiness.GrandTuition = GrandTuition;

                    bussiness.TermFee = Convert.ToDecimal(row["Term I"]);
                    GrandTermI += Convert.ToDecimal(row["Term I"]);
                    bussiness.GrandTermI = GrandTermI;

                    bussiness.ExaminationFee = Convert.ToDecimal(row["Term II"]);
                    GrandTermII += Convert.ToDecimal(row["Term II"]);
                    bussiness.GrandTermII = GrandTermII;

                    bussiness.ComputerFee = Convert.ToDecimal(row["Computer"]);
                    GrandComputer += Convert.ToDecimal(row["Computer"]);
                    bussiness.GrandComputer = GrandComputer;

                    bussiness.GymkhanaFee = Convert.ToDecimal(row["Other"]);
                    GrandOther += Convert.ToDecimal(row["Other"]);
                    bussiness.GrandOther = GrandOther;
                    ilist.Add(bussiness);
                }
            }

        }
        catch (Exception)
        {
            return null;
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetAdmissionReceiptOnBatchEnter(string startdate, string enddate, string student, string batchcode, string onlynew)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "", orderClause = "";
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();
            if (startdate != "" && enddate == "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                //condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')=0";
                //orderClause = " order by a.created_on asc";
                condition = condition + " and  DATEDIFF(d,convert(varchar,a.Admission_Date,101),'" + startdate + "')=0";
                orderClause = " order by convert(varchar,a.Admission_Date,103) asc";
            }
            if (startdate != "" && enddate != "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");


                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");

                //condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101),'" + enddate + "')>=0";
                //orderClause = " order by a.created_on asc";

                condition = condition + " and  DATEDIFF(d,convert(varchar,a.Admission_Date,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.Admission_Date,101),'" + enddate + "')>=0";
                orderClause = " order by convert(varchar,a.Admission_Date,103) asc";
            }
            if (batchcode != "")
            {
                if (batchcode.ToLower() != "yyy")
                {
                    //condition = condition + " and  rtrim(ltrim(lower(batchcode)))='" + batchcode.ToLower().Trim() + "'";
                    condition = condition + " and a.batch_ID in (select Batch_ID from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))like '" + batchcode.ToLower().Trim() + "%' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                }
                orderClause = " order by convert(varchar,a.Admission_Date,103),BatchCode asc";
            }
            if (onlynew != "" && onlynew.ToLower().Trim() == "y")
            {
                condition = condition + " and  rtrim(ltrim(lower(applicant_type)))='new'";
                orderClause = "  order by convert(varchar,a.Admission_Date,103),a.batch_id asc";

            }

            // selectstatment = string.Format(@"select Emp_Id ,Name,convert(varchar,joint_date,103) joint_date ,b.Designation,Mobile_No from employee_master a,designation_master b where a.designation=b.id  {0}", condition);


            DataTable dtadmission = operation.GetTable4Command(
                   string.Format(@"select Receipt_No 'Receipt No',
acadmicyear 'Year',
isnull(Roll_Number,0) RN,
upper(Applicant_type) as ID,
Surname +' '+
Name+' '+ Father_Name as 'Name',

upper(BatchCode) BatchCode,
upper(GR_Number) GR,
Fee_Paid 'Paid',
convert(varchar,a.Admission_Date,103) Date,a.Total_Fee 'Total',a.Addmission_Fee 'Admission',(a.Tuition_Fees * a.No_Month_Fees) 'Tuition',a.Term_Fee_I 'Term I',a.Term_Fee_II 'Term II',a.Computer_Fee 'Computer',a.Other_Fee 'Other',Roman_Keyword 'STD',a.Division
 from tbladmissionfeemaster a,tblbatchmaster b,tblclassmaster c,tblcompanymaster d where a.acadmic_year=d.CompanyCode and a.class_id=c.class_id and a.batch_id = b.batch_id and a.acadmic_year={0} and lower(admission_type)='renew' {1} {2}", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, orderClause));
            if (dtadmission.Rows.Count > 0)
            {
                //save datatable for download
                HttpContext.Current.Session["dt"] = dtadmission;
                // operation.createhtml(dtadmission, "AdmissionReceiptRegister", "Admission Receipt Register");
                int cnt = 0;
                decimal GrandPaidFee = 0, GrandAdmission = 0, GrandTuition = 0, GrandTermI = 0, GrandTermII = 0, GrandComputer = 0, GrandOther = 0;
                foreach (DataRow row in dtadmission.Rows)
                {
                    cnt += 1;
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.SrNo = cnt;
                    bussiness.ReceiptNo = Convert.ToInt32(row["Receipt No"]);
                    bussiness.RollNumber = Convert.ToInt32(row["RN"]);
                    bussiness.StudentCode = Convert.ToString(row["ID"]).ToLower() != "new" ? Convert.ToString(row["RN"]) : Convert.ToString(row["ID"]).ToUpper();
                    bussiness.Name = Convert.ToString(row["Name"]);
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                    bussiness.GRNumber = Convert.ToString(row["GR"]);

                    bussiness.PaidFee = Convert.ToDecimal(row["Paid"]);
                    GrandPaidFee += Convert.ToDecimal(row["Paid"]);
                    bussiness.GrandTotalPaidFee = GrandPaidFee;

                    bussiness.Date = Convert.ToString(row["date"]);

                    bussiness.strClass = Convert.ToString(row["STD"]);
                    bussiness.Division = Convert.ToString(row["Division"]);

                    bussiness.AdmissionFee = Convert.ToDecimal(row["Admission"]);
                    GrandAdmission += Convert.ToDecimal(row["Admission"]);
                    bussiness.GrandAdmission = GrandAdmission;

                    bussiness.TutionFee = Convert.ToDecimal(row["Tuition"]);
                    GrandTuition += Convert.ToDecimal(row["Tuition"]);
                    bussiness.GrandTuition = GrandTuition;

                    bussiness.TermFee = Convert.ToDecimal(row["Term I"]);
                    GrandTermI += Convert.ToDecimal(row["Term I"]);
                    bussiness.GrandTermI = GrandTermI;

                    bussiness.ExaminationFee = Convert.ToDecimal(row["Term II"]);
                    GrandTermII += Convert.ToDecimal(row["Term II"]);
                    bussiness.GrandTermII = GrandTermII;

                    bussiness.ComputerFee = Convert.ToDecimal(row["Computer"]);
                    GrandComputer += Convert.ToDecimal(row["Computer"]);
                    bussiness.GrandComputer = GrandComputer;

                    bussiness.GymkhanaFee = Convert.ToDecimal(row["Other"]);
                    GrandOther += Convert.ToDecimal(row["Other"]);
                    bussiness.GrandOther = GrandOther;

                    ilist.Add(bussiness);
                }
            }

        }
        catch (Exception)
        {
            return null;
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetAdmissionReceiptOnStudentEnter(string startdate, string enddate, string student, string batchcode, string onlynew)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "", orderClause = "";

            if (student != "")
            {
                if (student.ToLower() != "yyy")
                {
                    condition = condition + " and  rtrim(ltrim(lower(applicant_type))) ='" + student.ToLower().Trim() + "'";
                }
                orderClause = "  order by convert(varchar,a.Admission_Date,103),a.batch_id asc";

            }
            
            if (onlynew != "" && onlynew.ToLower().Trim() == "y")
            {
                condition = condition + " and  rtrim(ltrim(lower(applicant_type)))='new'";
                orderClause = "  order by convert(varchar,a.Admission_Date,103),a.batch_id asc";

            }

            DataTable dtadmission = operation.GetTable4Command(
                    string.Format(@"select Receipt_No 'Receipt No',
acadmicyear 'Year',
isnull(Roll_Number,0) RN,
upper(Applicant_type) as ID,
Surname +' '+
Name+' '+ Father_Name as 'Name',

upper(BatchCode) BatchCode,
upper(GR_Number) GR,
Fee_Paid 'Paid',
convert(varchar,a.Admission_Date,103) Date,a.Total_Fee 'Total',a.Addmission_Fee 'Admission',(a.Tuition_Fees * a.No_Month_Fees) 'Tuition',a.Term_Fee_I 'Term I',a.Term_Fee_II 'Term II',a.Computer_Fee 'Computer',a.Other_Fee 'Other',Roman_Keyword 'STD',a.Division
 from tbladmissionfeemaster a,tblbatchmaster b,tblclassmaster c,tblcompanymaster d where a.acadmic_year=d.CompanyCode and a.class_id=c.class_id and a.batch_id = b.batch_id and a.acadmic_year={0} and lower(admission_type)='renew' {1} {2}", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, orderClause));
            if (dtadmission.Rows.Count > 0)
            {
                //save datatable for download
                HttpContext.Current.Session["dt"] = dtadmission;
                // operation.createhtml(dtadmission, "AdmissionReceiptRegister", "Admission Receipt Register");
                int cnt = 0;
                decimal GrandPaidFee = 0, GrandAdmission = 0, GrandTuition = 0, GrandTermI = 0, GrandTermII = 0, GrandComputer = 0, GrandOther = 0;
                foreach (DataRow row in dtadmission.Rows)
                {
                    cnt += 1;
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.SrNo = cnt;
                    bussiness.ReceiptNo = Convert.ToInt32(row["Receipt No"]);
                    bussiness.RollNumber = Convert.ToInt32(row["RN"]);
                    bussiness.StudentCode = Convert.ToString(row["ID"]).ToLower() != "new" ? Convert.ToString(row["RN"]) : Convert.ToString(row["ID"]).ToUpper();
                    bussiness.Name = Convert.ToString(row["Name"]);
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                    bussiness.GRNumber = Convert.ToString(row["GR"]);

                    bussiness.PaidFee = Convert.ToDecimal(row["Paid"]);
                    GrandPaidFee += Convert.ToDecimal(row["Paid"]);
                    bussiness.GrandTotalPaidFee = GrandPaidFee;


                    bussiness.Date = Convert.ToString(row["date"]);

                    // bussiness.IsCencelled = Convert.ToBoolean(row["IsCancelled"]);

                    bussiness.strClass = Convert.ToString(row["STD"]);
                    bussiness.Division = Convert.ToString(row["Division"]);

                    bussiness.AdmissionFee = Convert.ToDecimal(row["Admission"]);
                    GrandAdmission += Convert.ToDecimal(row["Admission"]);
                    bussiness.GrandAdmission = GrandAdmission;

                    bussiness.TutionFee = Convert.ToDecimal(row["Tuition"]);
                    GrandTuition += Convert.ToDecimal(row["Tuition"]);
                    bussiness.GrandTuition = GrandTuition;

                    bussiness.TermFee = Convert.ToDecimal(row["Term I"]);
                    GrandTermI += Convert.ToDecimal(row["Term I"]);
                    bussiness.GrandTermI = GrandTermI;

                    bussiness.ExaminationFee = Convert.ToDecimal(row["Term II"]);
                    GrandTermII += Convert.ToDecimal(row["Term II"]);
                    bussiness.GrandTermII = GrandTermII;

                    bussiness.ComputerFee = Convert.ToDecimal(row["Computer"]);
                    GrandComputer += Convert.ToDecimal(row["Computer"]);
                    bussiness.GrandComputer = GrandComputer;

                    bussiness.GymkhanaFee = Convert.ToDecimal(row["Other"]);
                    GrandOther += Convert.ToDecimal(row["Other"]);
                    bussiness.GrandOther = GrandOther;

                    ilist.Add(bussiness);
                }
            }

        }
        catch (Exception)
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
            operation.createhtml(dtadmission, "RenewAdmissionReceiptRegister", "Renew Admission Register",0);

        }
        catch (Exception ex)
        {
            
            throw;
        }
       
    }

}