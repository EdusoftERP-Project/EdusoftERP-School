using System;
using System.Collections;
using System.Configuration;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
//using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Web.Services;
using System.IO;
using System.Text;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Text;
//using CrystalDecisions;
//using CrystalDecisions.CrystalReports.Engine;
using System.Data.SqlClient;
using System.Globalization;
using System.Globalization;
using System.Threading;

public partial class Document_LeavingCertificate : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        OperationClass babu = new OperationClass();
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
        //motistart    
        string moti = "", sona="";              
        if (!IsPostBack)
        {
            if (Request.QueryString["moticode"] != null && Request.QueryString["moticode"] != string.Empty)
            {                
                    moti = Request.QueryString["moticode"].ToString();
                    Session["moticode"] = moti;                                                 
            }
            else
            {
                Session["moticode"] = null;               
            }
            if (Request.QueryString["jaanu"] != null && Request.QueryString["jaanu"] != string.Empty)
            {
                sona = Request.QueryString["jaanu"].ToString();
                Session["jaanu"] = sona;                          
            }
            else
            {               
                Session["jaanu"] = null;
            }
        }
        //endstart 
         if (Request.QueryString["Name"] == "LeavingCertificate1")
        { 
            normalexcelfilestudentlist("0");
        }
    }
    [WebMethod]
    public static string Getstudentmoti1(string moti)
    {
        List<string> ilist = new List<string>(); string condition = "", selectstatment = "";
        string strResult = "";
        OperationClass opration = new OperationClass();
        try
        {

            selectstatment = string.Format(@"select distinct Applicant_type,batchCode as moti, a.SurName,a.Name,a.Father_Name,class_name,Division 
from tbladmissionfeemaster a,tblbatchmaster c where convert(varchar,a.batch_code)=convert(varchar,c.batchcode)  and a.acadmic_year={0} and (rtrim(ltrim(lower(a.surname))) 
 like '%{1}%'  or rtrim(ltrim(a.name)) like '%{1}%'
 or rtrim(ltrim(a.applicant_type)) = '{1}')  order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), moti);

            DataTable dt = opration.GetTable4Command(selectstatment);
            strResult = opration.ConvertDataTableTojSonString(dt);
        }
        catch (Exception ex)
        {
        }
        return strResult;
    }
     [WebMethod]
    public static List<BusinessEntities> Getstudentmoti(string moticode)
    {            
        List<BusinessEntities> moti = new List<BusinessEntities>();
        OperationClass babu = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select distinct Applicant_type,batchCode,  a.SurName + ' ' + a.Name +' ' + a.Father_Name  as Name,class_name,Division 
from tbladmissionfeemaster a,tblbatchmaster c where convert(varchar,a.batch_code)=convert(varchar,c.batchcode)  and a.acadmic_year={0}  
and  Applicant_type='{1}' order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), moticode);

           DataTable dt = babu.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
                {
                    foreach (DataRow no in dt.Rows)
                    {
                        BusinessEntities sona = new BusinessEntities();
                        sona.Applicant = Convert.ToString(no["Applicant_type"]);
                        sona.BatchCode = Convert.ToString(no["batchCode"]);
                        sona.Name = Convert.ToString(no["Name"]);
                        sona.Caste = Convert.ToString(no["class_name"]);
                        sona.Division = Convert.ToString(no["Division"]);
                        moti.Add(sona);
                    }
                }
            }
  
        catch (Exception es)
        {

        }
        return moti;
    }


    [WebMethod]
    public static string GetstudentCodeByBatch(string surname, string Batch)
    {
        List<string> ilist = new List<string>(); string condition = "", selectstatment = "";
        string strResult = "";
        OperationClass opration = new OperationClass();
        try
        {
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
            selectstatment = string.Format(@"select distinct Applicant_type, a.SurName,a.Name,a.Father_Name,batchCode,class_name,Division from tbladmissionfeemaster a,tblbatchmaster c where convert(varchar,a.batch_code)=convert(varchar,c.batchcode)  and a.acadmic_year={0} 
and batch_code in ({3})
and (rtrim(ltrim(lower(a.surname))) 
 like '%{1}%'  or rtrim(ltrim(a.name)) like '%{1}%'
 or rtrim(ltrim(a.applicant_type)) = '{1}')  order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname, Batch,BatchCodeList);

            DataTable dt = opration.GetTable4Command(selectstatment);
            strResult = opration.ConvertDataTableTojSonString(dt);
        }
        catch (Exception ex)
        {
        }
        return strResult;
    }






    [WebMethod]

    public static List<BusinessEntities> GetstudentDetails(string BatchCode, string ClassID, string Division, string student, string Isupdate)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();

        HttpContext.Current.Session["BatchFor"] = BatchCode;
        OperationClass opration = new OperationClass();
        string sql = "";
        try
        {
            string condition = "";
            if (ClassID != "" && ClassID != "0")
            {
                condition += " and a.class_name='" + ClassID + "'";
            }

            if (Division != "" && Division != "0" && Division != "null")
            {
                condition += " and lower(a.division)='" + Division + "'";
            }

            if (student.ToLower() != "yyy" && student != "0" && student != "null")
            {
                condition += " and c.student_code='" + student + "'";
            }
            if (Isupdate == "1")
            {
                 sql = string.Format(@"select distinct c.student_code,a.batch_code,
upper(a.surname) +' '+upper(a.name)+' '+upper(a.father_name) as'name',a.gr_number,a.roll_number,Roman_Keyword class,
a.Division Division,case when isnull(Father_Mobile_number,0) != 0   then convert(varchar,Self_Moblie_Number)+','+
convert(varchar,Father_Mobile_number)     when ISNULL(Mother_Mobile_Number,0) !=0 then convert(varchar,Self_Moblie_Number)+','+
convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number) else convert(varchar,Self_Moblie_Number)
end 'contact',isnull(a.trustdiscount,0) 'TrustDiscount',isnull(a.discount_fee,0) 'discount',a.isdiscount,b.total_fee 'Total',a.total_fee 
from tbladmissionfeemaster a,tblbatchmaster b,tblstudentmaster c,tblclassmaster d where a.class_name=d.class_name and 
applicant_type = convert(varchar,c.student_code) and a.batch_code=b.batchcode and a.division=d.division and a.batch_code = '{0}'
and isnull(iscancelled,0)=0 {2} 
and a.acadmic_year={1} and
a.acadmic_year=b.acadmic_year and a.Class_name=b.Batch_for and a.acadmic_year=d.acadmic_year order by 
a.roll_number asc ", BatchCode, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, Isupdate == "1" ? 0 : 1);
            }
            else
            {
               sql= string.Format(@"select distinct c.student_code,a.batch_code,
upper(a.surname) +' '+upper(a.name)+' '+upper(a.father_name) as'name',a.gr_number,a.roll_number,Roman_Keyword class,
a.Division Division,case when isnull(Father_Mobile_number,0) != 0   then convert(varchar,Self_Moblie_Number)+','+
convert(varchar,Father_Mobile_number)     when ISNULL(Mother_Mobile_Number,0) !=0 then convert(varchar,Self_Moblie_Number)+','+
convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number) else convert(varchar,Self_Moblie_Number)
end 'contact',isnull(a.trustdiscount,0) 'TrustDiscount',isnull(a.discount_fee,0) 'discount',a.isdiscount,b.total_fee 'Total',a.total_fee 
from tbladmissionfeemaster a,tblbatchmaster b,tblstudentmaster c,tblclassmaster d where a.class_name=d.class_name and 
applicant_type = convert(varchar,c.student_code) and a.batch_code=b.batchcode and a.division=d.division and a.batch_code = '{0}'
and isnull(iscancelled,0)=1 {2} 
and a.acadmic_year={1} and
a.acadmic_year=b.acadmic_year and a.Class_name=b.Batch_for and a.acadmic_year=d.acadmic_year
order by 
a.roll_number asc", BatchCode, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, Isupdate == "1" ? 0 : 1);

            }

            DataTable dt = opration.GetTable4Command(sql);
            DataTable dt1 = new DataTable();
            DataTable dt2 = new DataTable();
            decimal sql1 = 0;
            decimal discountamount = 0, BalanceFee = 0;
            if (dt.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dt;
                foreach (DataRow row in dt.Rows)
                {
                    #region
                    //                    string totalpaid = opration.ExecuteScalar4Command(string.Format(@"select
//(select (Fee_Paid - (isnull(uniform_fee,0)) - (isnull(book_fee,0)*noofbookset)) from tbladmissionfeemaster where applicant_type='{1}' and acadmic_year={0})
//+
//(select isnull(sum(receipt_amount),0)- isnull(sum(penalty_amount),0)+isnull(sum(discount),0) from tblfeemaster   
//where convert(varchar,applicant_no)={1} and acadmic_year={0} and fee_type in (9,3) and isnull(isbounced,0)!=1)",
                    //     Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(row["student_code"])));
                    #endregion
                    //new moti add

                    string totalpaid = opration.ExecuteScalar4Command(string.Format(@"select
isnull((select (Fee_Paid - (isnull(uniform_fee,0)) - (isnull(book_fee,0)*isnull(noofbookset,0))) from tbladmissionfeemaster where applicant_type='{1}' and acadmic_year={0}),0)
+
isnull((select isnull(sum(receipt_amount),0)- isnull(sum(penalty_amount),0) -ISNULL(sum(latefee),0) +isnull(sum(discount),0) from tblfeemaster   
where convert(varchar,applicant_no)={1} and acadmic_year={0} and fee_type in (9,3) and isnull(isbounced,0)!=1),0)",
      Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(row["student_code"])));

                    if (totalpaid == null || totalpaid == "")
                        totalpaid = "0";
                    //end

                    if (Convert.ToInt32(dt.Rows[0]["TrustDiscount"]) == 2)
                        discountamount = (Convert.ToDecimal(row["discount"]) / 100) * Convert.ToDecimal(row["Total"]);

                    else if (Convert.ToInt32(dt.Rows[0]["TrustDiscount"]) == 1)
                        discountamount = Convert.ToDecimal(row["discount"] == "" ? "0.00" : row["discount"]);
                    else
                        discountamount = 0;
                    //string str1 = string.Format(@"select total_fee from tbladmssionfeemaster where acadmic_year={0}and applicant_type='{1}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(row["student_code"]));
                    if (Convert.ToInt32(row["isdiscount"]) == 1)
                        sql1 = Convert.ToDecimal(row["Total"]) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)) - Convert.ToDecimal(row["Total"]);
                    else
                        sql1 = decimal.Round(Convert.ToDecimal(row["total_fee"]) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)), 2, MidpointRounding.AwayFromZero);


                    DateTime dtm = DateTime.Now;
                    int year = dtm.Year;
                    int month = dtm.Month;

                    int day = dtm.Day;


                    if (sql1 == 0 )
                    {

                        BusinessEntities bussiness = new BusinessEntities();
                        bussiness.BatchCode = Convert.ToString(row["Batch_code"]);
                        //bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                        bussiness.Name = Convert.ToString(row["name"]);
                        bussiness.strClass = Convert.ToString(row["Division"]).ToUpper() == "NULL" ? Convert.ToString(row["Class"]) : Convert.ToString(row["Class"]) + "/" + Convert.ToString(row["Division"]).ToUpper();
                        bussiness.StudentCode = Convert.ToString(row["student_code"]);
                        bussiness.RollNumber = Convert.ToInt32(row["roll_number"]);
                        bussiness.GRNumber = Convert.ToString(row["gr_number"]);
                        string lc = opration.ExecuteScalar4Command(string.Format(@"select isnull(isissued,0) from   tblleavingcertificatedetails where studentcode={0}", bussiness.StudentCode));
                        ilist.Add(bussiness);
                    }
                    else
                    {
                        BusinessEntities bs = new BusinessEntities();
                        bs.AC = "-2";
                        bs.Amount = sql1;
                        ilist.Add(bs);
                    }


                }
            }
        }
        catch (Exception g)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetstudentDetailsOnstudentcode(string student, string Year, Int32 Isupdate)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "";
            if (student != "")
            {
                if (student.ToLower() != "yyy")
                {
                    condition = condition + " and  rtrim(ltrim(lower(applicant_type))) ='" + student.ToLower().Trim() + "'";
                }
            }
            string sql = string.Format(@"select distinct c.student_code,a.batch_code,
upper(a.surname) +' '+upper(a.name)+' '+upper(a.father_name) as'name',a.gr_number,a.roll_number,Roman_Keyword class,a.Division from tbladmissionfeemaster a,tblbatchmaster b,tblstudentmaster c ,tblclassmaster d
            where applicant_type = convert(varchar,c.student_code) and a.division=d.division and  a.acadmic_year=d.acadmic_year   and a.batch_code=b.batchcode and a.class_name =d.class_name and a.acadmic_year={0} {1}  
order by c.Student_Code", Year, condition, student, Isupdate == 1 ? 0 : 1);

            DataTable dt = operation.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dt;
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    //bussiness.ID = Convert.ToInt32(row["Batch_ID"]);
                    bussiness.BatchCode = Convert.ToString(row["Batch_Code"]).ToUpper();
                    //bussiness.BatchFor = Convert.ToString(row["Batch_for"]).ToUpper();
                    bussiness.Name = Convert.ToString(row["name"]);
                    bussiness.Division = Convert.ToString(row["Division"]).ToUpper() == "NULL" ? Convert.ToString(row["Class"]) : Convert.ToString(row["Class"]) + "/" + Convert.ToString(row["Division"]).ToUpper();
                    bussiness.StudentCode = Convert.ToString(row["student_code"]);
                    bussiness.RollNumber = Convert.ToInt32(row["roll_number"]);
                    bussiness.GRNumber = Convert.ToString(row["gr_number"]);
                    if (Isupdate == 2)
                    {
                        DataTable dtLeavingDetails = operation.GetTable4Command(string.Format(@"select *,convert(varchar(12),
Last_atted_date,103) date from tblleavingcertificatedetails where Acadmic_Year={0} and StudentCode ={1} and Isissued=1", Year, student));
                        foreach (DataRow rr in dtLeavingDetails.Rows)
                        {
                            bussiness.NO = Convert.ToInt32(rr["No"]);
                            bussiness.Date = Convert.ToString(rr["date"]);
                            bussiness.Remark1 = Convert.ToString(rr["Progess"]).ToLower();
                            bussiness.Remark2 = Convert.ToString(rr["conduct"]).ToLower();
                            bussiness.Remark3 = Convert.ToString(rr["Reason"]);
                            bussiness.Rate = Convert.ToString(rr["remarks"]);
                        }
                    }
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception r)
        {
            return null;
        }
        return ilist;
    }


    private void normalexcelfilestudentlist(string MinusColumn)
    {
        try
        {
            // DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            DataTable dt = (DataTable)HttpContext.Current.Session["Studentlist1"];
            if (dt.Rows.Count > 0)
            {
                string stdword = "";
                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "II")
                {
                    stdword = "SECOND";
                }
                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "III")
                {
                    stdword = "THIRD";
                }
                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "IV")
                {
                    stdword = "FIRTH";
                }
                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "V")
                {
                    stdword = "FIFTH";
                }
                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "VI")
                {
                    stdword = "SIXTH";
                }
                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "VII")
                {
                    stdword = "SEVENTH";
                }
                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "VIII")
                {
                    stdword = "EIGHTH";
                }
                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "IX")
                {
                    stdword = "NINETH";
                }
                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "X")
                {
                    stdword = "TENTH";
                }
                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "XI-COMMERCE")
                {
                    stdword = "ELEVENTH-COMMERCE";
                }
                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "XI-SCIENCE")
                {
                    stdword = "ELEVENTH-SCIENCE";
                }
                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "XII-COMMERCE")
                {
                    stdword = "TWELVETH-COMMERCE";
                }
                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "XII-SCIENCE")
                {
                    stdword = "TWELVETH-SCIENCE";
                }

                HttpContext context = HttpContext.Current;
                context.Response.Clear();
                context.Response.ClearContent();
                context.Response.ClearHeaders();
                context.Response.Buffer = true;
                context.Response.ContentType = "application/vnd.ms-excel";
                context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                context.Response.AddHeader("content-disposition", "attachment;filename=Report_" + DateTime.Now + ".DOC");
                context.Response.ContentEncoding = Encoding.UTF8;
                context.Response.Charset = "";
                context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
                context.Response.Write("<BR><BR><BR>");
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                context.Response.Write("<div align='center'  style='width:100%;font-weight:bold;  font-family:algerian;color:blue;'><font size='14.0pt'>" + SchoolName.ToUpper() + "</font></div>");
                context.Response.Write("<div align='center'  style='width:100%; color:red;font-weight:bold'><font size='12.0pt'>" + Convert.ToString(Request.QueryString["Heading"]) + " for " + Convert.ToString(dt.Rows[0]["Standard"]) + " - " + DateTime.Today.ToString("dd/MM/yyyy") + "</font></div>");
       
                context.Response.Write("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white; margin:0px auto;'>");
                context.Response.Write("<tr><td colspan=3>&nbsp;</td></tr>");
                context.Response.Write("<tr><td colspan=3>&nbsp;</td></tr>");
                context.Response.Write("<tr><td colspan=3>&nbsp;</td></tr>");
                context.Response.Write("<tr><td colspan=3>&nbsp;</td></tr>");
                context.Response.Write("<tr><td colspan=3>&nbsp;</td></tr>");
                context.Response.Write("<tr><td colspan=3>&nbsp;</td></tr>");
                context.Response.Write("<tr><td colspan=3>&nbsp;</td></tr>");
                context.Response.Write("<tr><td colspan=3>  _________________________________________________________________________________________________</td></tr>");
                context.Response.Write("<tr><td  style='width:100%; font-size:17.5pt; font-family:Times New Roman; font-weight:bolder; text-align:center;' colspan='3'> " + " LEAVING CERTIFICATE" + "</td></tr>");


                //context.Response.Write("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px; ' colspan='3'>&emsp;&emsp;&nbsp;&nbsp;Student ID &nbsp;&nbsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["remarks"]) + "</td></tr>");



                context.Response.Write("<Table border='0'  cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:Times New Roman; width:100%;background:white; margin:0px auto;'>");



                context.Response.Write("<tr><td  style='font-size:13pt;line-height: 25px; width:310px; ' colspan='0'>&emsp;&emsp; LC.Sr.No. </td><td style='text-transform: capitalize;font-size:13pt;'>" + " : " + Convert.ToString(dt.Rows[0]["RefNo"]) + "</td></tr>");
                context.Response.Write("<tr><td  style='font-size:13pt;line-height: 25px; width:310px; ' colspan='0'>&emsp;&emsp; GR No. </td><td style='text-transform: capitalize;font-size:13pt;'>" + " : " + Convert.ToString(dt.Rows[0]["GrNo"]) + "</td></tr>");


                context.Response.Write("<tr><td  style='font-size:13pt;line-height: 25px; width:310px; ' colspan='0'>&emsp;&emsp; Student UID No. </td><td style='text-transform: capitalize;font-size:13pt;'>" + " : " + Convert.ToString(dt.Rows[0]["remarks"]) + "</td></tr>");
                context.Response.Write("<tr><td  style='font-size:13pt;line-height: 25px; width:310px; ' colspan='0'>&emsp;&emsp; Student Aadhar No.</td><td style='text-transform: capitalize;font-size:13pt;'>" + " : " + Convert.ToString(dt.Rows[0]["AdharCard"]) + "</td></tr>");
                context.Response.Write("<tr><td  style='font-size:13pt;line-height: 25px; width:310px; ' colspan='0'>&emsp;&emsp; Name of the Pupil in Full </td><td style='text-transform: capitalize;font-size:13pt;'>" + " : " + Convert.ToString(dt.Rows[0]["Name"]) + "</td></tr>");

                context.Response.Write("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp;  Mother's Name</td><td style='font-size:13pt; '>" + " : " + Convert.ToString(dt.Rows[0]["Mother"]) + "</td></tr>");
                context.Response.Write("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp; Nationality</td><td style='font-size:13pt; '>" + " : " + "INDIAN" + "</td></tr>");
                context.Response.Write("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp; Mother Tongue</td><td style='font-size:13pt; '>" + " : " + Convert.ToString(dt.Rows[0]["MotherTounge"]) + "</td></tr>");
                //context.Response.Write("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp; Religion/Caste/Subcaste </td><td style='font-size:13pt; '>" + " : " + Convert.ToString(dt.Rows[0]["Religion"]) + "/" + Convert.ToString(dt.Rows[0]["caste"]) + "</td></tr>");
                context.Response.Write("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp; Religion </td><td style='font-size:13pt; '>" + " : " + Convert.ToString(dt.Rows[0]["Religion"]).ToUpper() + "</td></tr>");
                context.Response.Write("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp; Place of Birth</td><td style='font-size:13pt; '>" + " : " + Convert.ToString(dt.Rows[0]["PlaceofBorth"]) + "</td></tr>");
                context.Response.Write("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp; Date of Birth</td><td style='font-size:13pt; '>" + " : " + Convert.ToString(dt.Rows[0]["DOB"]) + "</td></tr>");
                context.Response.Write("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp; (in words and figures)</td><td style='font-size:13pt; '>" + " : " + Convert.ToString(dt.Rows[0]["Dobirth"]).ToUpper() + "</td> </tr>");
                context.Response.Write("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp; Last School Attended</td><td style='font-size:13pt; '>" + " : " + Convert.ToString(dt.Rows[0]["Dateofleaving"]).ToUpper() + "</td></tr>");
                //context.Response.Write("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp; Date of Admission and Standard</td><td style='font-size:13pt; '>" + " : " + Convert.ToString(dt.Rows[0]["DOA"]) + " & " + Convert.ToString(dt.Rows[0]["AdmissionStd"]) + "</td></tr>");
                context.Response.Write("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp; Date of Admission</td><td style='font-size:13pt; '>" + " : " + Convert.ToString(dt.Rows[0]["DOA"]) + "</td></tr>");

                context.Response.Write("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp; Std in Which Studying</td><td style='font-size:13pt; '>" + " : " + Convert.ToString(dt.Rows[0]["Std"]) + "</td></tr>");
                context.Response.Write("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp; (in Words and Figures)</td><td style='font-size:13pt;'>" + " : " + stdword + "</td></tr>");
                context.Response.Write("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp; Since When ?</td><td style='font-size:13pt; '>" + " : " + Convert.ToString(dt.Rows[0]["When"]).ToUpper() + "</td></tr>");



                context.Response.Write("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp; Progress</td><td style='font-size:13pt; '>" + " : " + Convert.ToString(dt.Rows[0]["Progress"]).ToUpper() + "</td></tr>");
                context.Response.Write("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp; Conduct </td><td style='font-size:13pt; '>" + " : " + Convert.ToString(dt.Rows[0]["Conduct"]).ToUpper() + "</td></tr>");
                context.Response.Write("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp; Date of Leaving School</td><td style='font-size:13pt; '>" + " : " + Convert.ToString(dt.Rows[0]["Dateofleaving"]) + "</td></tr>");


                //context.Response.Write("<tr><td style='font-size:13pt;font-weight: bold;line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp;&nbsp;&nbsp;4. Whether the Student belongs</td><td style='font-size:13pt;font-weight: bold; '>" + " : " + Convert.ToString(dt.Rows[0]["Caste"]) + "</td></tr>");
                //context.Response.Write("<tr><td style='font-size:13pt;font-weight: bold;line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp;&emsp; &nbsp;to Schedule Caste</td></tr>");

                context.Response.Write("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp; Reason of Leaving School</td><td style='font-size:13pt;; '>" + " : " + Convert.ToString(dt.Rows[0]["Reason"]).ToUpper() + "</td></tr>");
                context.Response.Write("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp; Remarks</td><td style='font-size:13pt; '>" + " : " + Convert.ToString(dt.Rows[0]["Remark"]).ToUpper() + "</td></tr>");

                context.Response.Write("<tr><td style='font-family:Arial;' colspan='3'>____________________________________________________________________________________</td></tr>");
                context.Response.Write("</Table>");

                context.Response.Write("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:Times New Roman; width:100%;background:white; margin:0px auto;'>");
                //context.Response.Write("<tr><td style='height:10px;' colspan='3'></td></tr>");
                context.Response.Write("<tr><td style='font-size:12pt;' colspan='0'>&emsp;&emsp;Certified that the above information is in accordance with the School General Register.<br/>&emsp;&emsp;Date&nbsp;&nbsp;:&nbsp;&nbsp;" + HttpContext.Current.Session["sesssionlastDate"] + "<br/><br/></td></tr><br/>");
                //context.Response.Write("<td>&emsp;</td>");
                context.Response.Write("<tr><td colspan=3>&nbsp;</td></tr>");
                context.Response.Write("<tr><td colspan=3>&nbsp;</td></tr>");
                context.Response.Write("<tr><td colspan=3>&nbsp;</td></tr>");




                context.Response.Write("<tr><td style='font-size:14pt; font-family:Arial; line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp;____________&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;__________&emsp;&emsp;&nbsp;  &emsp;&emsp;&emsp;&emsp; ___________<br/></td></tr>");
                context.Response.Write("<tr><td style='font-size:14pt;line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp;&emsp;Prepared By&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;Checked By&emsp; &emsp;&emsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&emsp;&emsp;&nbsp;Principal</td></tr>");
                context.Response.Write("<tr><td style='font-family:Arial;' colspan='3'>_____________________________________________________________________________________</td></tr>");
                context.Response.Write("<div>");
                context.Response.Write("<tr><td>1.No change in entries in this certificate shall be made except by the authority issuing it and any infringement in this is liable to involve the imposition of penalty such as rustication.  </td></tr>");
                context.Response.Write("</div>");
                context.Response.Write("</Table>");
                //context.Response.Write("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white; margin:0px auto;'>");
                //context.Response.Write("<tr><td style='font-size:17pt;font-weight: bold;line-height: 30px; ' colspan='3'>&emsp;&emsp;&emsp; &emsp;&emsp;&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp; &emsp;&emsp; &emsp;&emsp;&emsp;&emsp; Your's Faithfully,</td></tr>");
                //context.Response.Write("<tr><td style='width:189px; font-size:17pt; font-weight: bold;line-height: 30px;' colspan='5'>&emsp; &emsp;&emsp;&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp; &emsp;&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;Guardian / Parent's <br /><br /></td></tr>");
                //context.Response.Write("<tr><td style='font-size:17pt;font-weight: bold; ' colspan='3'>&emsp;&emsp;&emsp;Principal</td></tr>");

                context.Response.Write("</Table>");
              
                context.Response.Write("</font>");
                context.Response.Flush();
                context.Response.End();
            }
        }
        catch (Exception e)
        {

        }
    }


    [WebMethod]
    public static string CreateLeaving(List<string> ilist)
    {
        string strmsg = "Error", words = "", words1="", a = "", b = "";
        int romannnn=0;
        try
        {
            DataTable dt_lc = new DataTable();
            if (ilist[3] != "null" && ilist[3] != "" && ilist[3] != "dd/MM/yyyy")
            {
                DateTime date = DateTime.ParseExact(ilist[3], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[3] = date.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[3] = null;
            }
            Document_LeavingCertificate leav = new Document_LeavingCertificate();
            OperationClass operation = new OperationClass();
            if (Convert.ToInt32(ilist[7]) == 1)
            {
                string SsqlLeavingREqForm = string.Format(@"select distinct d.Applicant_type,(a.surname) +' '+(a.name)+' '+substring((a.father_name),1,1) as'name',Roman_Keyword class,
upper(e.Division) division,acadmicyear,b.BatchCode,convert(varchar(12),Birth_date,103) date,Gender,Caste +' '+Sub_Caste Caste,a.Gr_Number,a.Mother_Name,a.Father_Name,Birth_date,
Birth_Place,Taluka,District,State, (
select top 1 convert(varchar(12),a.admission_date,103) 
from tbladmissionfeemaster a where applicant_type='{1}' 
order by a.acadmic_year  asc)admissiondate,Birth_Place,no
from tblstudentmaster a,tblbatchmaster b,tblcompanymaster c,tbladmissionfeemaster d,tblleavingcertificatedetails e,tblclassmaster f where  d.acadmic_year=f.acadmic_year
 and e.class_name=f.class_name and  a.student_code=e.studentcode and b.batchcode = d.batch_code and 
convert(varchar,a.student_code) = convert(varchar,applicant_type)  and b.acadmic_year=e.acadmic_year  and lower(d.applicant_type)!='new' and b.acadmic_year = c.CompanyCode and b.batchcode='{0}' and a.student_code={1} and b.acadmic_year={2} --and isnull(Isissued,0)=0
            ", ilist[1], ilist[0], ilist[2], ilist[7] == "1" ? 1 : 0);

                DataTable dt = operation.GetTable4Command(SsqlLeavingREqForm);
                if (dt != null && dt.Rows.Count > 0)
                {
                    string strNo = "0";
                    strNo = operation.ExecuteScalar4Command(string.Format(@"update tblleavingcertificatedetails set 
Last_atted_date='{2}',Progess='{3}',conduct='{4}',Reason='{5}',isissued=1,remarks='{7}' where no={6} select {6}", ilist[0], ilist[1], ilist[3],
    ilist[4], ilist[5], ilist[6].Replace("'", "''"), Convert.ToString(dt.Rows[0]["no"]),ilist[8]));

                    operation.ExecuteScalar4Command(
                                            string.Format(@"update tblstudentmaster set LC_No={0},LC_Date='{1}',Leave_Date='{2}',Reason_Leaving='{3}',
                    Remarks='{3}' where student_code={4}", strNo, DateTime.Today.ToShortDateString(), ilist[3], ilist[6], ilist[0]));
                    operation.ExecuteScalar4Command(
                   string.Format(@"update tbladmissionfeemaster set iscancelled=1,IsLc=1 where Applicant_type='{0}' and Acadmic_Year={1}",
                   ilist[0], ilist[2]));
                    strmsg = "Success";
                }
//                SsqlLeavingREqForm = string.Format(@"select distinct UPPER(LEFT(a.name,1))+LOWER(SUBSTRING(a.name,2,LEN(a.name)))+' '+UPPER(LEFT(a.father_name
//,1))+LOWER(SUBSTRING(a.father_name,2,LEN(a.father_name)))+ ' '+UPPER(LEFT(a.surname,1))+LOWER(SUBSTRING(a.surname,2,LEN(a.surname))) as'name',Roman_Keyword class,d.Class_name,
//upper(e.Division) division,c.acadmicyear,b.BatchCode,convert(varchar(12),Birth_date,103) date,Gender,(case when caste IN ('', NULL,'NA','na',null,'null') THEN '' else caste end) + ' /' + (case when Sub_Caste IN ('', NULL,'NA','na',null,'null') THEN '' else Sub_Caste end ) as 'caste',
//a.Gr_Number,UPPER(LEFT(a.Mother_Name,1))+LOWER(SUBSTRING(a.Mother_Name,2,LEN(a.Mother_Name))) Mother_Name,(a.Father_Name) Father_Name,isnull(convert(varchar(12),Birth_date,105),'') Birth_date,e.remarks,d.class_name,a.uid ,a.aAdharcard,d.AdmissionStd,
//Birth_Place,case when d.admissiondate='1900-01-01 00:00:00:000' then '___/___/______' when d.admissiondate!='1900-01-01 00:00:00:000' then convert(varchar(12),d.admissiondate,103) end admissiondate,no,School_Name,isnull(UPPER(LEFT(a.Religion,1))+LOWER(SUBSTRING(a.Religion,2,LEN(a.Religion))),'') Religion,ISNULL(UPPER(LEFT(a.Category,1))+LOWER(SUBSTRING(a.Category,2,LEN(a.Category))),'')Category,a.mother_tounge,a.sub_caste,
//isnull(convert(varchar(12),Last_atted_date,103),'') Last_atted_date,isnull(e.Progess,'') Progess,isnull(e.Reason,'') Reason,isnull(e.conduct,'') conduct,c.companyname,c.address
//from tblstudentmaster a,tblbatchmaster b,tblcompanymaster c,tbladmissionfeemaster d,tblleavingcertificatedetails e,tblclassmaster f 
//where e.class_name=f.class_name and  a.student_code=e.studentcode and b.batchcode = d.batch_code and convert(varchar,a.student_code) = convert(varchar,applicant_type) and 
//lower(d.applicant_type)!='new' and b.acadmic_year = c.CompanyCode and d.Acadmic_Year=f.Acadmic_year and d.Acadmic_Year=b.Acadmic_Year 
//and b.batchcode='{0}' and a.student_code={1} and b.acadmic_year={2} and isnull(Isissued,0)=1
//            ", ilist[1], ilist[0], ilist[2], ilist[7] == "1" ? 1 : 0);

                SsqlLeavingREqForm = string.Format(@"select distinct d.Applicant_type,UPPER(LEFT(a.name,1))+UPPER(SUBSTRING(a.name,2,LEN(a.name)))+' '+UPPER(LEFT(a.father_name
,1))+UPPER(SUBSTRING(a.father_name,2,LEN(a.father_name)))+ ' '+UPPER(LEFT(a.surname,1))+UPPER(SUBSTRING(a.surname,2,LEN(a.surname))) as'name',Roman_Keyword class,d.Class_name,
upper(e.Division) division,Roman_Keyword class,'Std. '+Roman_Keyword stdclass,c.acadmicyear,b.BatchCode,convert(varchar(12),Birth_date,103) date,Gender,(case when caste IN ('', NULL,'NA','na',null,'null') THEN '' else caste end) + ' /' + (case when Sub_Caste IN ('', NULL,'NA','na',null,'null') THEN '' else Sub_Caste end ) as 'caste',
d.Gr_Number,UPPER(LEFT(a.Mother_Name,1))+UPPER(SUBSTRING(a.Mother_Name,2,LEN(a.Mother_Name))) Mother_Name,(a.Father_Name) Father_Name,isnull(convert(varchar(12),Birth_date,105),'') Birth_date,e.remarks,d.class_name,a.uid ,a.aAdharcard,
Birth_Place,Taluka,District,State,case when d.admissiondate='1900-01-01 00:00:00:000' then '05/03/1900' when d.admissiondate!='1900-01-01 00:00:00:000' then convert(varchar(12),d.admissiondate,103) end admissiondate,no,School_Name,isnull(UPPER(LEFT(a.Religion,1))+LOWER(SUBSTRING(a.Religion,2,LEN(a.Religion))),'') Religion,ISNULL(UPPER(LEFT(a.Category,1))+LOWER(SUBSTRING(a.Category,2,LEN(a.Category))),'')Category,a.mother_tounge,a.sub_caste,
isnull(convert(varchar(12),Last_atted_date,103),'') Last_atted_date,isnull(e.Progess,'') Progess,isnull(e.Reason,'') Reason,isnull(e.conduct,'') conduct,c.companyname,c.address,(select top 1 convert(varchar(12),a.admission_date,103) 
from tbladmissionfeemaster a
where applicant_type='{1}'   and a.acadmic_year={2}
order by a.acadmic_year)  'admissiondateneew' 
from tblstudentmaster a,tblbatchmaster b,tblcompanymaster c,tbladmissionfeemaster d,tblleavingcertificatedetails e,tblclassmaster f 
where e.class_name=f.class_name and  a.student_code=e.studentcode and b.batchcode = d.batch_code and convert(varchar,a.student_code) = convert(varchar,applicant_type) and 
lower(d.applicant_type)!='new' and b.acadmic_year = c.CompanyCode and d.Acadmic_Year=f.Acadmic_year and d.Acadmic_Year=b.Acadmic_Year 
and b.batchcode='{0}' and a.student_code={1} and b.acadmic_year={2} and isnull(Isissued,0)=1 and b.acadmic_year=e.acadmic_year
            ", ilist[1], ilist[0], ilist[2], ilist[7] == "1" ? 1 : 0);

                operation = new OperationClass();
                DataSet dfs = operation.GetDataSet4Command(SsqlLeavingREqForm);

                dt_lc = operation.GetTable4Command(SsqlLeavingREqForm);

            }

            else
            {
                string SsqlLeavingREqForm = string.Format(@"select distinct d.Applicant_type,(a.name)+' '+substring((a.father_name),1,1) +' '+(a.surname) as'name',Roman_Keyword class,upper(e.Division) division,acadmicyear,b.BatchCode,convert(varchar(12),Birth_date,103) date,Gender,Caste +' '+Sub_Caste Caste,a.Gr_Number,a.Mother_Name,a.Father_Name,Birth_date,Birth_Place,convert(varchar(12),a.AdmissionDate,103) admissiondate,Birth_Place,Taluka,District,State,no
from tblstudentmaster a,tblbatchmaster b,tblcompanymaster c,tbladmissionfeemaster d,tblleavingcertificatedetails e,tblclassmaster f where e.class_name=f.class_name and  a.student_code=e.studentcode and b.batchcode = d.batch_code and 
convert(varchar,a.student_code) = convert(varchar,applicant_type) and lower(d.applicant_type)!='new' and b.acadmic_year = c.CompanyCode and b.batchcode='{0}' and a.student_code={1} and b.acadmic_year={2} and isnull(Isissued,0)=0
            ", ilist[1], ilist[0], ilist[2], ilist[7] == "1" ? 1 : 0);
                string strNo = "0";
                DataTable dt = operation.GetTable4Command(SsqlLeavingREqForm);
                if (dt != null && dt.Rows.Count > 0)
                {
               
                    strNo = operation.ExecuteScalar4Command(string.Format(@"update tblleavingcertificatedetails set 
Last_atted_date='{2}',Progess='{3}',conduct='{4}',Reason='{5}',isissued=1,remarks='{7}' where no={6} select {6}", ilist[0], ilist[1], ilist[3],
    ilist[4], ilist[5], ilist[6].Replace("'", "''"), Convert.ToString(dt.Rows[0]["no"]), ilist[8]));

                    operation.ExecuteScalar4Command(string.Format(@"update tblstudentmaster set LC_No={0},LC_Date={1},Leave_Date={2},Reason_Leaving='{3}',
Remarks='{3}' where student_code={4}", strNo, DateTime.Today.ToShortDateString(), ilist[3], ilist[6], ilist[0]));
                    operation.ExecuteScalar4Command(string.Format(@"update tbladmissionfeemaster set iscancelled=1,IsLc=1 where Applicant_type='{0}' and Acadmic_Year={1}",
                   ilist[0], ilist[2]));

                    strmsg = "Success";
                }

        
                strNo = operation.ExecuteScalar4Command(string.Format(@"update tblleavingcertificatedetails set 
Last_atted_date='{2}',Progess='{3}',conduct='{4}',Reason='{5}',remarks='{6}' where studentcode='{0}' select {0}", ilist[0], ilist[1], ilist[3],
ilist[4], ilist[5], ilist[6].Replace("'", "''"), ilist[8]));


                SsqlLeavingREqForm = string.Format(@"select distinct d.Applicant_type, UPPER(LEFT(a.name,1))+UPPER(SUBSTRING(a.name,2,LEN(a.name)))+' '+UPPER(LEFT(a.father_name
,1))+UPPER(SUBSTRING(a.father_name,2,LEN(a.father_name)))+ ' '+UPPER(LEFT(a.surname,1))+UPPER(SUBSTRING(a.surname,2,LEN(a.surname))) as'name', Roman_Keyword class,'Std. '+Roman_Keyword stdclass,d.Class_name,
upper(e.Division) division,c.acadmicyear,b.BatchCode,convert(varchar(12),Birth_date,103) date,Gender,(case when caste IN ('', NULL,'NA','na',null,'null') THEN '' else caste end) + '/ ' + (case when Sub_Caste IN ('', NULL,'NA','na',null,'null') THEN '' else Sub_Caste end ) as 'caste',
d.Gr_Number,UPPER(LEFT(a.Mother_Name,1))+UPPER(SUBSTRING(a.Mother_Name,2,LEN(a.Mother_Name))) Mother_Name,upper(a.Father_Name) Father_Name,isnull(convert(varchar(12),Birth_date,103),'') Birth_date,
Birth_Place,a.Taluka,a.District,a.State,case when d.admissiondate='1900-01-01 00:00:00:000' then '05/03/1900' when d.admissiondate!='1900-01-01 00:00:00:000' then convert(varchar(12),d.admissiondate,103) end ,
(select top 1 convert(varchar(12),a.admission_date,103) 
from tbladmissionfeemaster a
where applicant_type='{1}' 
order by a.acadmic_year)    'admissiondate' ,no,School_Name,isnull(UPPER(LEFT(a.Religion,1))+LOWER(SUBSTRING(a.Religion,2,LEN(a.Religion))),'') Religion,ISNULL(UPPER(LEFT(a.Category,1))+LOWER(SUBSTRING(a.Category,2,LEN(a.Category))),'')Category,
isnull(convert(varchar(12),Last_atted_date,103),'') Last_atted_date,isnull(e.Progess,'') Progess,isnull(e.Reason,'') Reason,
isnull(e.conduct,'') conduct,c.companyname,c.address,e.remarks,d.class_name,a.uid,a.mother_tounge,a.aAdharcard,a.sub_caste,(select top 1 convert(varchar(12),a.admission_date,103)
from tbladmissionfeemaster a
where applicant_type='{1}'   and a.acadmic_year={2}
order by a.acadmic_year)  'admissiondateneew' 
from tblstudentmaster a,tblbatchmaster b,tblcompanymaster c,tbladmissionfeemaster d,tblleavingcertificatedetails e,tblclassmaster f 
where e.class_name=f.class_name and  a.student_code=e.studentcode and b.batchcode = d.batch_code and convert(varchar,a.student_code) = convert(varchar,applicant_type) and 
lower(d.applicant_type)!='new' and b.acadmic_year = c.CompanyCode and d.Acadmic_Year=f.Acadmic_year and d.Acadmic_Year=b.Acadmic_Year 
and b.batchcode='{0}' and a.student_code={1} and b.acadmic_year={2} and isnull(Isissued,0)=1
            ", ilist[1], ilist[0], ilist[2], ilist[7] == "1" ? 1 : 0);

            

                operation = new OperationClass();
                DataSet dfs = operation.GetDataSet4Command(SsqlLeavingREqForm);
                dt_lc = operation.GetTable4Command(SsqlLeavingREqForm);
            }


            HttpContext.Current.Session["sesssionlastDate"] = ilist[9];


            Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
            string dates = Convert.ToString(dt_lc.Rows[0]["date"]);
          //  string dates = Convert.ToString(dt_lc.Rows[0]["Birth_date"]);
            string admissiondate = Convert.ToString(dt_lc.Rows[0]["Last_atted_date"]);
            string romann = Convert.ToString(dt_lc.Rows[0]["Class_name"]);

          //  string newadmission = Convert.ToString(dt_lc.Rows[0]["admissiondate"]);

            string newadmission = Convert.ToString(dt_lc.Rows[0]["admissiondateneew"]);
            
            string Wordadmission = "";
            DateTime dt4 = DateTime.ParseExact(dates, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            DateTime dt5 = DateTime.ParseExact(admissiondate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            DateTime dt6 = DateTime.ParseExact(newadmission, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);

            Wordadmission = DateToTextt(dt6,true);

            words = DateToText(dt4, true);
            words1 = DateToTextt(dt5, true);
           
            var word = words.Split(' ');
            for (int ii = 0; ii < word.Length; ii++)
            {
                if (ii < 3)
                    a = a + " " + word[ii];
                else
                    b = b + " " + word[ii];
            }
            if (dt_lc.Rows.Count > 0)
            {
                DataSet ds = new DataSet();
                ds = new LeavingCertificate();
                DataRow dr1 = ds.Tables["LeavingCertificates"].NewRow();
                dr1["Studentcode"] = Convert.ToInt32(dt_lc.Rows[0]["Applicant_type"]);
                dr1["RefNo"] = Convert.ToInt32(dt_lc.Rows[0]["no"]);
                dr1["AdharCard"] = Convert.ToString(dt_lc.Rows[0]["aAdharcard"]);
                dr1["subcaste"] = Convert.ToString(dt_lc.Rows[0]["sub_caste"] == "" ? "-" : dt_lc.Rows[0]["sub_caste"]).ToLowerInvariant();
                dr1["GrNo"] = Convert.ToString(dt_lc.Rows[0]["Gr_Number"] == DBNull.Value ? "" : dt_lc.Rows[0]["Gr_Number"]);
                dr1["MotherTounge"] = Convert.ToString(dt_lc.Rows[0]["mother_tounge"] == "" ? "-" : dt_lc.Rows[0]["mother_tounge"]);
                dr1["Name"] = Convert.ToString(dt_lc.Rows[0]["name"]).Trim();
                dr1["Religion"] = Convert.ToString(dt_lc.Rows[0]["Religion"] == "" ? "-" : dt_lc.Rows[0]["Religion"]).Trim();
                dr1["Caste"] = Convert.ToString(dt_lc.Rows[0]["caste"]);
                dr1["DOB"] = Convert.ToString(dt_lc.Rows[0]["Birth_date"]);
                dr1["Category"] = Convert.ToString(dt_lc.Rows[0]["Category"] == "" ? "-" : dt_lc.Rows[0]["Category"]);
                dr1["PlaceofBorth"] = Convert.ToString(dt_lc.Rows[0]["Birth_Place"]);
                dr1["Taluka"] = Convert.ToString(dt_lc.Rows[0]["Taluka"]);
                dr1["District"] = Convert.ToString(dt_lc.Rows[0]["District"]);
                dr1["State"] = Convert.ToString(dt_lc.Rows[0]["State"]);
                dr1["LastSchool"] = Convert.ToString(dt_lc.Rows[0]["School_Name"]);
              
                //dr1["DOA"] = Convert.ToString(dt_lc.Rows[0]["admissiondate"]) + "-&nbsp;" + Convert.ToString(dt_lc.Rows[0]["class_name"]);
                dr1["DOA"] = Convert.ToString(dt_lc.Rows[0]["admissiondate"] ==  DBNull.Value ? "-" : dt_lc.Rows[0]["admissiondate"]);


              //  dr1["admissionstd"] = Convert.ToString(dt_lc.Rows[0]["AdmissionStd"] == DBNull.Value ? "-" : dt_lc.Rows[0]["AdmissionStd"]);

#region roman
                if (romann == "I")
                {
                    dr1["Standard"] = "First";
                }
                if (romann == "II")
                {
                    dr1["Standard"] = "Second";
                }
                if (romann == "III")
                {
                    dr1["Standard"] = "Third";
                }
                if (romann == "IV")
                {
                    dr1["Standard"] = "Fourth";
                }
                if (romann == "V")
                {
                    dr1["Standard"] = "Fifth";
                }
                if (romann == "VI")
                {
                    dr1["Standard"] = "Sixth";
                }
                if (romann == "VII")
                {
                    dr1["Standard"] = "Senveth";
                }
                if (romann == "VIII")
                {
                    dr1["Standard"] = "Eight";
                }
                if (romann == "IX")
                {
                    dr1["Standard"] = "Ninth";
                }
                if (romann == "X")
                {
                    dr1["Standard"] = "Tenth";
                }


                //if (romann.ToUpper() == "FIRST")
                //{
                //    dr1["Standard"] = "First";
                //}
                //if (romann == "SECOND")
                //{
                //    dr1["Standard"] = "Second";
                //}
                //if (romann == "THIRD")
                //{
                //    dr1["Standard"] = "Third";
                //}
                //if (romann == "FOURTH")
                //{
                //    dr1["Standard"] = "Fourth";
                //}
                //if (romann == "FIFTH")
                //{
                //    dr1["Standard"] = "Fifth";
                //}
                //if (romann == "SIXTH")
                //{
                //    dr1["Standard"] = "Sixth";
                //}
                //if (romann == "SEVENTH")
                //{
                //    dr1["Standard"] = "Senveth";
                //}
                //if (romann == "EIGTH")
                //{
                //    dr1["Standard"] = "Eigth";
                //}
                //if (romann == "NINTH")
                //{
                //    dr1["Standard"] = "Ninth";
                //}
                //if (romann == "Tenth")
                //{
                //    dr1["Standard"] = "Tenth";
                //}
                #endregion roman
                dr1["Progress"] = Convert.ToString(dt_lc.Rows[0]["Progess"]).ToLower();
                 //romannnn=RomanToInteger(romann);
                 //string converroman = NumberToTextt(romannnn, true);

                dr1["Conduct"] = Convert.ToString(dt_lc.Rows[0]["conduct"]).ToLower().Trim();
                //dr1["Dateofleaving"] = Convert.ToString(dt_lc.Rows[0]["Last_atted_date"]);
                dr1["Dateofleaving"] = Convert.ToString(dt_lc.Rows[0]["Last_atted_date"]);
                //dr1["Standard"] = Convert.ToString(dt_lc.Rows[0]["Class_name"]);
                //dr1["Standard"] = converroman;
                dr1["Std11"] = Convert.ToString(dt_lc.Rows[0]["stdclass"]).ToUpper();
                dr1["Std"] = Convert.ToString(dt_lc.Rows[0]["class"]).ToUpper();
                dr1["BatchCode"] = Convert.ToString(dt_lc.Rows[0]["BatchCode"]).ToUpper();
                dr1["remarks"] = Convert.ToString(dt_lc.Rows[0]["uid"] == DBNull.Value ? 0 : dt_lc.Rows[0]["uid"]==""? "0" :(dt_lc.Rows[0]["uid"]));
               

                dr1["Dobirth"] =words;
                dr1["Reason"] = Convert.ToString(dt_lc.Rows[0]["Reason"]);
                dr1["Remark"] = Convert.ToString(dt_lc.Rows[0]["remarks"] == DBNull.Value ? "" : dt_lc.Rows[0]["remarks"]);
                //dr1["When"] = words1;

                //dr1["When"] = "June Two Thousand Sixteen";   // Wordadmission
                dr1["When"] = Wordadmission ; 
                dr1["Mother"] = Convert.ToString(dt_lc.Rows[0]["Mother_Name"]);

                ds.Tables["LeavingCertificates"].Rows.Add(dr1);
                HttpContext.Current.Session["LeavingCertificate"] = ds;

                DataTable dta = ds.Tables[0];
                if (dta.Rows.Count > 0)
                    leav.createLeavingCertificateinHtml1(dta, "LeavingCertificate", "LEAVING CERTIFICATE");

                strmsg = "Success";
            }
        }
        catch (Exception ex)
        {
            strmsg = "Error";
        }
      return  strmsg;
    }

    [WebMethod]
    public static string CreateLeaving1(List<string> ilist)
    {
        string strmsg = "Error", words = "", words1 = "", a = "", b = "";
        int romannnn = 0;
        try
        {
            DataTable dt_lc = new DataTable();
            if (ilist[3] != "null" && ilist[3] != "" && ilist[3] != "dd/MM/yyyy")
            {
                DateTime date = DateTime.ParseExact(ilist[3], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[3] = date.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[3] = null;
            }
            Document_LeavingCertificate leav = new Document_LeavingCertificate();
            OperationClass operation = new OperationClass();
            if (Convert.ToInt32(ilist[7]) == 1)
            {
                string SsqlLeavingREqForm = string.Format(@"select distinct (a.surname) +' '+(a.name)+' '+substring((a.father_name),1,1) as'name',Roman_Keyword class,upper(e.Division) division,acadmicyear,b.BatchCode,convert(varchar(12),Birth_date,103) date,Gender,Caste +' '+Sub_Caste Caste,a.Gr_Number,Mother_Name,a.Father_Name,Birth_date,Birth_Place,convert(varchar(12),a.AdmissionDate,103) admissiondate,Birth_Place,no
from tblstudentmaster a,tblbatchmaster b,tblcompanymaster c,tbladmissionfeemaster d,tblleavingcertificatedetails e,tblclassmaster f where e.class_name=f.class_name and  a.student_code=e.studentcode and b.batchcode = d.batch_code and 
convert(varchar,a.student_code) = convert(varchar,applicant_type) and lower(d.applicant_type)!='new' and b.acadmic_year = c.CompanyCode and b.batchcode='{0}' and a.student_code={1} and b.acadmic_year={2} --and isnull(Isissued,0)=0
            ", ilist[1], ilist[0], ilist[2], ilist[7] == "1" ? 1 : 0);

                DataTable dt = operation.GetTable4Command(SsqlLeavingREqForm);
                if (dt != null && dt.Rows.Count > 0)
                {
                    string strNo = "0";
                    strNo = operation.ExecuteScalar4Command(string.Format(@"update tblleavingcertificatedetails set 
Last_atted_date='{2}',Progess='{3}',conduct='{4}',Reason='{5}',isissued=1,remarks='{7}' where no={6} select {6}", ilist[0], ilist[1], ilist[3],
    ilist[4], ilist[5], ilist[6].Replace("'", "''"), Convert.ToString(dt.Rows[0]["no"]), ilist[8]));

                    operation.ExecuteScalar4Command(
                                            string.Format(@"update tblstudentmaster set LC_No={0},LC_Date='{1}',Leave_Date='{2}',Reason_Leaving='{3}',
                    Remarks='{3}' where student_code={4}", strNo, DateTime.Today.ToShortDateString(), ilist[3], ilist[6], ilist[0]));
                    operation.ExecuteScalar4Command(
                   string.Format(@"update tbladmissionfeemaster set iscancelled=1,IsLc=1 where Applicant_type='{0}' and Acadmic_Year={1}",
                   ilist[0], ilist[2]));
                    strmsg = "Success";
                }
                //                SsqlLeavingREqForm = string.Format(@"select distinct UPPER(LEFT(a.name,1))+LOWER(SUBSTRING(a.name,2,LEN(a.name)))+' '+UPPER(LEFT(a.father_name
                //,1))+LOWER(SUBSTRING(a.father_name,2,LEN(a.father_name)))+ ' '+UPPER(LEFT(a.surname,1))+LOWER(SUBSTRING(a.surname,2,LEN(a.surname))) as'name',Roman_Keyword class,d.Class_name,
                //upper(e.Division) division,c.acadmicyear,b.BatchCode,convert(varchar(12),Birth_date,103) date,Gender,(case when caste IN ('', NULL,'NA','na',null,'null') THEN '' else caste end) + ' /' + (case when Sub_Caste IN ('', NULL,'NA','na',null,'null') THEN '' else Sub_Caste end ) as 'caste',
                //a.Gr_Number,UPPER(LEFT(a.Mother_Name,1))+LOWER(SUBSTRING(a.Mother_Name,2,LEN(a.Mother_Name))) Mother_Name,(a.Father_Name) Father_Name,isnull(convert(varchar(12),Birth_date,105),'') Birth_date,e.remarks,d.class_name,a.uid ,a.aAdharcard,d.AdmissionStd,
                //Birth_Place,case when d.admissiondate='1900-01-01 00:00:00:000' then '___/___/______' when d.admissiondate!='1900-01-01 00:00:00:000' then convert(varchar(12),d.admissiondate,103) end admissiondate,no,School_Name,isnull(UPPER(LEFT(a.Religion,1))+LOWER(SUBSTRING(a.Religion,2,LEN(a.Religion))),'') Religion,ISNULL(UPPER(LEFT(a.Category,1))+LOWER(SUBSTRING(a.Category,2,LEN(a.Category))),'')Category,a.mother_tounge,a.sub_caste,
                //isnull(convert(varchar(12),Last_atted_date,103),'') Last_atted_date,isnull(e.Progess,'') Progess,isnull(e.Reason,'') Reason,isnull(e.conduct,'') conduct,c.companyname,c.address
                //from tblstudentmaster a,tblbatchmaster b,tblcompanymaster c,tbladmissionfeemaster d,tblleavingcertificatedetails e,tblclassmaster f 
                //where e.class_name=f.class_name and  a.student_code=e.studentcode and b.batchcode = d.batch_code and convert(varchar,a.student_code) = convert(varchar,applicant_type) and 
                //lower(d.applicant_type)!='new' and b.acadmic_year = c.CompanyCode and d.Acadmic_Year=f.Acadmic_year and d.Acadmic_Year=b.Acadmic_Year 
                //and b.batchcode='{0}' and a.student_code={1} and b.acadmic_year={2} and isnull(Isissued,0)=1
                //            ", ilist[1], ilist[0], ilist[2], ilist[7] == "1" ? 1 : 0);

                SsqlLeavingREqForm = string.Format(@"select distinct UPPER(LEFT(a.name,1))+UPPER(SUBSTRING(a.name,2,LEN(a.name)))+' '+UPPER(LEFT(a.father_name
,1))+UPPER(SUBSTRING(a.father_name,2,LEN(a.father_name)))+ ' '+UPPER(LEFT(a.surname,1))+UPPER(SUBSTRING(a.surname,2,LEN(a.surname))) as'name',Roman_Keyword class,d.Class_name,
upper(e.Division) division,c.acadmicyear,b.BatchCode,convert(varchar(12),Birth_date,103) date,Gender,(case when caste IN ('', NULL,'NA','na',null,'null') THEN '' else caste end) + ' /' + (case when Sub_Caste IN ('', NULL,'NA','na',null,'null') THEN '' else Sub_Caste end ) as 'caste',
a.Gr_Number,UPPER(LEFT(a.Mother_Name,1))+UPPER(SUBSTRING(a.Mother_Name,2,LEN(a.Mother_Name))) Mother_Name,(a.Father_Name) Father_Name,isnull(convert(varchar(12),Birth_date,105),'') Birth_date,e.remarks,d.class_name,a.uid ,a.aAdharcard,
Birth_Place,case when d.admissiondate='1900-01-01 00:00:00:000' then '05/03/1900' when d.admissiondate!='1900-01-01 00:00:00:000' then convert(varchar(12),d.admissiondate,103) end admissiondate,no,School_Name,isnull(UPPER(LEFT(a.Religion,1))+LOWER(SUBSTRING(a.Religion,2,LEN(a.Religion))),'') Religion,ISNULL(UPPER(LEFT(a.Category,1))+LOWER(SUBSTRING(a.Category,2,LEN(a.Category))),'')Category,a.mother_tounge,a.sub_caste,
isnull(convert(varchar(12),Last_atted_date,103),'') Last_atted_date,isnull(e.Progess,'') Progess,isnull(e.Reason,'') Reason,isnull(e.conduct,'') conduct,c.companyname,c.address
from tblstudentmaster a,tblbatchmaster b,tblcompanymaster c,tbladmissionfeemaster d,tblleavingcertificatedetails e,tblclassmaster f 
where e.class_name=f.class_name and  a.student_code=e.studentcode and b.batchcode = d.batch_code and convert(varchar,a.student_code) = convert(varchar,applicant_type) and 
lower(d.applicant_type)!='new' and b.acadmic_year = c.CompanyCode and d.Acadmic_Year=f.Acadmic_year and d.Acadmic_Year=b.Acadmic_Year 
and b.batchcode='{0}' and a.student_code={1} and b.acadmic_year={2} and isnull(Isissued,0)=1
            ", ilist[1], ilist[0], ilist[2], ilist[7] == "1" ? 1 : 0);

                operation = new OperationClass();
                DataSet dfs = operation.GetDataSet4Command(SsqlLeavingREqForm);

                dt_lc = operation.GetTable4Command(SsqlLeavingREqForm);

            }

            else
            {
                string SsqlLeavingREqForm = string.Format(@"select distinct (a.surname) +' '+(a.name)+' '+substring((a.father_name),1,1) as'name',Roman_Keyword class,upper(e.Division) division,acadmicyear,b.BatchCode,convert(varchar(12),Birth_date,103) date,Gender,Caste +' '+Sub_Caste Caste,a.Gr_Number,Mother_Name,a.Father_Name,Birth_date,Birth_Place,convert(varchar(12),a.AdmissionDate,103) admissiondate,Birth_Place,no
from tblstudentmaster a,tblbatchmaster b,tblcompanymaster c,tbladmissionfeemaster d,tblleavingcertificatedetails e,tblclassmaster f where e.class_name=f.class_name and  a.student_code=e.studentcode and b.batchcode = d.batch_code and 
convert(varchar,a.student_code) = convert(varchar,applicant_type) and lower(d.applicant_type)!='new' and b.acadmic_year = c.CompanyCode and b.batchcode='{0}' and a.student_code={1} and b.acadmic_year={2} and isnull(Isissued,0)=0
            ", ilist[1], ilist[0], ilist[2], ilist[7] == "1" ? 1 : 0);

                DataTable dt = operation.GetTable4Command(SsqlLeavingREqForm);
                if (dt != null && dt.Rows.Count > 0)
                {
                    string strNo = "0";
                    strNo = operation.ExecuteScalar4Command(string.Format(@"update tblleavingcertificatedetails set 
Last_atted_date='{2}',Progess='{3}',conduct='{4}',Reason='{5}',isissued=1,remarks='{7}' where no={6} select {6}", ilist[0], ilist[1], ilist[3],
    ilist[4], ilist[5], ilist[6].Replace("'", "''"), Convert.ToString(dt.Rows[0]["no"]), ilist[8]));

                    operation.ExecuteScalar4Command(string.Format(@"update tblstudentmaster set LC_No={0},LC_Date='{1}',Leave_Date='{2}',Reason_Leaving='{3}',
Remarks='{3}' where student_code={4}", strNo, DateTime.Today.ToShortDateString(), ilist[3], ilist[6], ilist[0]));
                    operation.ExecuteScalar4Command(string.Format(@"update tbladmissionfeemaster set iscancelled=1,IsLc=1 where Applicant_type='{0}' and Acadmic_Year={1}",
                   ilist[0], ilist[2]));

                    strmsg = "Success";
                }
                SsqlLeavingREqForm = string.Format(@"select distinct UPPER(LEFT(a.name,1))+UPPER(SUBSTRING(a.name,2,LEN(a.name)))+' '+UPPER(LEFT(a.father_name
,1))+UPPER(SUBSTRING(a.father_name,2,LEN(a.father_name)))+ ' '+UPPER(LEFT(a.surname,1))+UPPER(SUBSTRING(a.surname,2,LEN(a.surname))) as'name',Roman_Keyword class,d.Class_name,
upper(e.Division) division,c.acadmicyear,b.BatchCode,convert(varchar(12),Birth_date,103) date,Gender,(case when caste IN ('', NULL,'NA','na',null,'null') THEN '' else caste end) + '/ ' + (case when Sub_Caste IN ('', NULL,'NA','na',null,'null') THEN '' else Sub_Caste end ) as 'caste',
d.Gr_Number,UPPER(LEFT(a.Mother_Name,1))+UPPER(SUBSTRING(a.Mother_Name,2,LEN(a.Mother_Name))) Mother_Name,upper(a.Father_Name) Father_Name,isnull(convert(varchar(12),Birth_date,105),'') Birth_date,
Birth_Place,case when d.admissiondate='1900-01-01 00:00:00:000' then '05/03/1900' when d.admissiondate!='1900-01-01 00:00:00:000' then convert(varchar(12),d.admissiondate,103) end admissiondate,no,School_Name,isnull(UPPER(LEFT(a.Religion,1))+LOWER(SUBSTRING(a.Religion,2,LEN(a.Religion))),'') Religion,ISNULL(UPPER(LEFT(a.Category,1))+LOWER(SUBSTRING(a.Category,2,LEN(a.Category))),'')Category,
isnull(convert(varchar(12),Last_atted_date,103),'') Last_atted_date,isnull(e.Progess,'') Progess,isnull(e.Reason,'') Reason,
isnull(e.conduct,'') conduct,c.companyname,c.address,e.remarks,d.class_name,a.uid,a.mother_tounge,a.aAdharcard,a.sub_caste
from tblstudentmaster a,tblbatchmaster b,tblcompanymaster c,tbladmissionfeemaster d,tblleavingcertificatedetails e,tblclassmaster f 
where e.class_name=f.class_name and  a.student_code=e.studentcode and b.batchcode = d.batch_code and convert(varchar,a.student_code) = convert(varchar,applicant_type) and 
lower(d.applicant_type)!='new' and b.acadmic_year = c.CompanyCode and d.Acadmic_Year=f.Acadmic_year and d.Acadmic_Year=b.Acadmic_Year 
and b.batchcode='{0}' and a.student_code={1} and b.acadmic_year={2} and isnull(Isissued,0)=1
            ", ilist[1], ilist[0], ilist[2], ilist[7] == "1" ? 1 : 0);



                operation = new OperationClass();
                DataSet dfs = operation.GetDataSet4Command(SsqlLeavingREqForm);
                dt_lc = operation.GetTable4Command(SsqlLeavingREqForm);
            }


            HttpContext.Current.Session["sesssionlastDate"] = ilist[9];


            Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
            string dates = Convert.ToString(dt_lc.Rows[0]["date"]);
            //  string dates = Convert.ToString(dt_lc.Rows[0]["Birth_date"]);
            string admissiondate = Convert.ToString(dt_lc.Rows[0]["Last_atted_date"]);
            string romann = Convert.ToString(dt_lc.Rows[0]["Class_name"]);

            string newadmission = Convert.ToString(dt_lc.Rows[0]["admissiondate"]);
            string Wordadmission = "";
            DateTime dt4 = DateTime.ParseExact(dates, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            DateTime dt5 = DateTime.ParseExact(admissiondate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            DateTime dt6 = DateTime.ParseExact(newadmission, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);

            Wordadmission = DateToTextt(dt6, true);

            words = DateToText(dt4, true);
            words1 = DateToTextt(dt5, true);

            var word = words.Split(' ');
            for (int ii = 0; ii < word.Length; ii++)
            {
                if (ii < 3)
                    a = a + " " + word[ii];
                else
                    b = b + " " + word[ii];
            }
            if (dt_lc.Rows.Count > 0)
            {
                DataSet ds = new DataSet();
                ds = new LeavingCertificate();
                DataRow dr1 = ds.Tables["LeavingCertificates"].NewRow();
                dr1["RefNo"] = Convert.ToInt32(dt_lc.Rows[0]["no"]);
                dr1["AdharCard"] = Convert.ToString(dt_lc.Rows[0]["aAdharcard"]);
                dr1["subcaste"] = Convert.ToString(dt_lc.Rows[0]["sub_caste"] == "" ? "-" : dt_lc.Rows[0]["sub_caste"]).ToLowerInvariant();
                dr1["GrNo"] = Convert.ToString(dt_lc.Rows[0]["Gr_Number"] == DBNull.Value ? "" : dt_lc.Rows[0]["Gr_Number"]);
                dr1["MotherTounge"] = Convert.ToString(dt_lc.Rows[0]["mother_tounge"] == "" ? "-" : dt_lc.Rows[0]["mother_tounge"]);
                dr1["Name"] = Convert.ToString(dt_lc.Rows[0]["name"]).Trim();
                dr1["Religion"] = Convert.ToString(dt_lc.Rows[0]["Religion"] == "" ? "-" : dt_lc.Rows[0]["Religion"]).Trim();
                dr1["Caste"] = Convert.ToString(dt_lc.Rows[0]["caste"]);
                dr1["DOB"] = Convert.ToString(dt_lc.Rows[0]["Birth_date"]);
                dr1["Category"] = Convert.ToString(dt_lc.Rows[0]["Category"] == "" ? "-" : dt_lc.Rows[0]["Category"]);
                dr1["PlaceofBorth"] = Convert.ToString(dt_lc.Rows[0]["Birth_Place"]);
                dr1["LastSchool"] = Convert.ToString(dt_lc.Rows[0]["School_Name"]);

                //dr1["DOA"] = Convert.ToString(dt_lc.Rows[0]["admissiondate"]) + "-&nbsp;" + Convert.ToString(dt_lc.Rows[0]["class_name"]);
                dr1["DOA"] = Convert.ToString(dt_lc.Rows[0]["admissiondate"] == DBNull.Value ? "-" : dt_lc.Rows[0]["admissiondate"]);


                //  dr1["admissionstd"] = Convert.ToString(dt_lc.Rows[0]["AdmissionStd"] == DBNull.Value ? "-" : dt_lc.Rows[0]["AdmissionStd"]);

                #region roman
                if (romann == "I")
                {
                    dr1["Standard"] = "First";
                }
                if (romann == "II")
                {
                    dr1["Standard"] = "Second";
                }
                if (romann == "III")
                {
                    dr1["Standard"] = "Third";
                }
                if (romann == "IV")
                {
                    dr1["Standard"] = "Fourth";
                }
                if (romann == "V")
                {
                    dr1["Standard"] = "Fifth";
                }
                if (romann == "VI")
                {
                    dr1["Standard"] = "Sixth";
                }
                if (romann == "VII")
                {
                    dr1["Standard"] = "Senveth";
                }
                if (romann == "VIII")
                {
                    dr1["Standard"] = "Eight";
                }
                if (romann == "IX")
                {
                    dr1["Standard"] = "Ninth";
                }
                if (romann == "X")
                {
                    dr1["Standard"] = "Tenth";
                }


                //if (romann.ToUpper() == "FIRST")
                //{
                //    dr1["Standard"] = "First";
                //}
                //if (romann == "SECOND")
                //{
                //    dr1["Standard"] = "Second";
                //}
                //if (romann == "THIRD")
                //{
                //    dr1["Standard"] = "Third";
                //}
                //if (romann == "FOURTH")
                //{
                //    dr1["Standard"] = "Fourth";
                //}
                //if (romann == "FIFTH")
                //{
                //    dr1["Standard"] = "Fifth";
                //}
                //if (romann == "SIXTH")
                //{
                //    dr1["Standard"] = "Sixth";
                //}
                //if (romann == "SEVENTH")
                //{
                //    dr1["Standard"] = "Senveth";
                //}
                //if (romann == "EIGTH")
                //{
                //    dr1["Standard"] = "Eigth";
                //}
                //if (romann == "NINTH")
                //{
                //    dr1["Standard"] = "Ninth";
                //}
                //if (romann == "Tenth")
                //{
                //    dr1["Standard"] = "Tenth";
                //}
                #endregion roman
                dr1["Progress"] = Convert.ToString(dt_lc.Rows[0]["Progess"]);
                //romannnn=RomanToInteger(romann);
                //string converroman = NumberToTextt(romannnn, true);

                dr1["Conduct"] = Convert.ToString(dt_lc.Rows[0]["conduct"]).Trim();
                //dr1["Dateofleaving"] = Convert.ToString(dt_lc.Rows[0]["Last_atted_date"]);
                dr1["Dateofleaving"] = Convert.ToString(dt_lc.Rows[0]["Last_atted_date"]);
                //dr1["Standard"] = Convert.ToString(dt_lc.Rows[0]["Class_name"]);
                //dr1["Standard"] = converroman;

                dr1["Std"] = Convert.ToString(dt_lc.Rows[0]["class"]).ToUpper();
                dr1["BatchCode"] = Convert.ToString(dt_lc.Rows[0]["BatchCode"]).ToUpper();
                dr1["remarks"] = Convert.ToString(dt_lc.Rows[0]["uid"] == DBNull.Value ? 0 : dt_lc.Rows[0]["uid"] == "" ? "0" : (dt_lc.Rows[0]["uid"]));


                dr1["Dobirth"] = words;
                dr1["Reason"] = Convert.ToString(dt_lc.Rows[0]["Reason"]);
                dr1["Remark"] = Convert.ToString(dt_lc.Rows[0]["remarks"] == DBNull.Value ? "" : dt_lc.Rows[0]["remarks"]);
                //dr1["When"] = words1;

                //dr1["When"] = "June Two Thousand Sixteen";   // Wordadmission
                dr1["When"] = Wordadmission;
                dr1["Mother"] = Convert.ToString(dt_lc.Rows[0]["Mother_Name"]);

                ds.Tables["LeavingCertificates"].Rows.Add(dr1);
                HttpContext.Current.Session["LeavingCertificate"] = ds;

                DataTable dta = ds.Tables[0];

                if (dta.Rows.Count > 0)
                {
                    HttpContext.Current.Session["Studentlist1"] = dta;
                    leav.createLeavingCertificateinHtml11(dta, "LeavingCertificate1", "LEAVING CERTIFICATE1");
                }
                strmsg = "Success";
            }
        }
        catch (Exception ex)
        {
            strmsg = "Error";
        }
        return strmsg;
    }
    public void createLeavingCertificateinHtml11(DataTable dt, string FileName, string HeaderName)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<BR>");


            if (dt.Rows.Count < 65536)
            {
                OperationClass operation = new OperationClass();

                string lcdate = Convert.ToString(HttpContext.Current.Session["sesssionlastDate"]);


                DataTable dtmain = operation.GetTable4Command(string.Format(@"select distinct CompanyCode,CompanyName,phonenumber,Address,emailaddress,acadmicyear from tblcompanymaster  
	            where CompanyCode={0}", Convert.ToInt32(HttpContext.Current.Session["year"])));
                DataTable dttrust = operation.GetTable4Command(string.Format(@"select trust,schoolregistration from tblorgmaster"));
                string batch = Convert.ToString(HttpContext.Current.Session["BatchFor"]);
                //string batch = "primary";
                DataTable uid = operation.GetTable4Command(string.Format(@"select uid_no from tblUidNumber where batch='{0}'", batch));
                string medium = operation.ExecuteScalar4Command("select medium from tblorgmaster");
                string indexno = operation.ExecuteScalar4Command("select IndexNumber from tblorgmaster");

              //  string FitstSchool = operation.ExecuteScalar4Command("select  top 1(class_name) from tbladmissionfeemaster  a where applicant_type='1395' order by a.Acadmic_year asc",);
                string date = System.DateTime.Today.ToString("dd/MM/yyyy");

                string address = Convert.ToString(dtmain.Rows[0]["Address"]);
                string stdword = "";
                var str = address.Split(','); string a = "", b = "";
                for (int ie = 0; ie < str.Length; ie++)
                {
                    if (ie > 2)
                        b = b + " " + str[ie];
                    else if (ie < 3)
                        a = a + " " + str[ie];
                }


                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "I")
                {
                    stdword = "FIRST";
                }

                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "II")
                {
                    stdword = "SECOND";
                }
                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "III")
                {
                    stdword = "THIRD";
                }
                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "IV")
                {
                    stdword = "FIRTH";
                }
                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "V")
                {
                    stdword = "FIFTH";
                }
                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "VI")
                {
                    stdword = "SIXTH";
                }
                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "VII")
                {
                    stdword = "SEVENTH";
                }
                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "VIII")
                {
                    stdword = "EIGHTH";
                }
                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "IX")
                {
                    stdword = "NINETH";
                }
                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "X")
                {
                    stdword = "TENTH";
                }
                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "XI-COMMERCE")
                {
                    stdword = "ELEVENTH-COMMERCE";
                }
                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "XI-SCIENCE")
                {
                    stdword = "ELEVENTH-SCIENCE";
                }
                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "XII-COMMERCE")
                {
                    stdword = "TWELVETH-COMMERCE";
                }
                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "XII-SCIENCE")
                {
                    stdword = "TWELVETH-SCIENCE";
                }



                string birthword = Convert.ToString(Convert.ToString(dt.Rows[0]["Dobirth"]).ToUpper());

                var str1 = birthword.Split(','); string c = "", d = "";
                for (int ie = 0; ie < str.Length; ie++)
                {
                    if (ie > 2)
                        b = b + " " + str[ie];
                    else if (ie < 3)
                        a = a + " " + str[ie];
                }


                string Stasndard = Convert.ToString(dt.Rows[0]["Std"]);


                sb.Append("<div>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white; margin:0px auto;'>");
                sb.Append("<tr><td colspan=3>&nbsp;</td></tr>");
                sb.Append("<tr><td colspan=3>&nbsp;</td></tr>");
                sb.Append("<tr><td colspan=3>&nbsp;</td></tr>");
                sb.Append("<tr><td colspan=3>&nbsp;</td></tr>");
                sb.Append("<tr><td colspan=3>&nbsp;</td></tr>");
                sb.Append("<tr><td colspan=3>&nbsp;</td></tr>");
                sb.Append("<tr><td colspan=3>&nbsp;</td></tr>");
                sb.Append("<tr><td colspan=3>  _________________________________________________________________________________________________</td></tr>");
                sb.Append("<tr><td  style='width:100%; font-size:17.5pt; font-family:Times New Roman; font-weight:bolder; text-align:center;' colspan='3'> " + " LEAVING CERTIFICATE" + "</td></tr>");


                //sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px; ' colspan='3'>&emsp;&emsp;&nbsp;&nbsp;Student ID &nbsp;&nbsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["remarks"]) + "</td></tr>");



                sb.Append("<Table border='0'  cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:Times New Roman; width:100%;background:white; margin:0px auto;'>");



                sb.Append("<tr><td  style='font-size:13pt;line-height: 25px; width:310px; ' colspan='0'>&emsp;&emsp; LC.Sr.No. </td><td style='text-transform: capitalize;font-size:13pt;'>" + " : " + Convert.ToString(dt.Rows[0]["RefNo"]) + "</td></tr>");
                sb.Append("<tr><td  style='font-size:13pt;line-height: 25px; width:310px; ' colspan='0'>&emsp;&emsp; GR No. </td><td style='text-transform: capitalize;font-size:13pt;'>" + " : " + Convert.ToString(dt.Rows[0]["GrNo"]) + "</td></tr>");


                sb.Append("<tr><td  style='font-size:13pt;line-height: 25px; width:310px; ' colspan='0'>&emsp;&emsp; Student UID No. </td><td style='text-transform: capitalize;font-size:13pt;'>" + " : " + Convert.ToString(dt.Rows[0]["remarks"]) + "</td></tr>");
                

                sb.Append("<tr><td  style='font-size:13pt;line-height: 25px; width:310px; ' colspan='0'>&emsp;&emsp; Student Aadhar No.</td><td style='text-transform: capitalize;font-size:13pt;'>" + " : " + Convert.ToString(dt.Rows[0]["AdharCard"]) + "</td></tr>");
                sb.Append("<tr><td  style='font-size:13pt;line-height: 25px; width:310px; ' colspan='0'>&emsp;&emsp; Name of the Pupil in Full </td><td style='text-transform: capitalize;font-size:13pt;'>" + " : " + Convert.ToString(dt.Rows[0]["Name"]) + "</td></tr>");

                sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp;  Mother's Name</td><td style='font-size:13pt; '>" + " : " + Convert.ToString(dt.Rows[0]["Mother"]) + "</td></tr>");
                sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp; Nationality</td><td style='font-size:13pt; '>" + " : " + "INDIAN" + "</td></tr>");
                sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp; Mother Tongue</td><td style='font-size:13pt; '>" + " : " + Convert.ToString(dt.Rows[0]["MotherTounge"]) + "</td></tr>");
                //sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp; Religion/Caste/Subcaste </td><td style='font-size:13pt; '>" + " : " + Convert.ToString(dt.Rows[0]["Religion"]) + "/" + Convert.ToString(dt.Rows[0]["caste"]) + "</td></tr>");
                sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp; Religion </td><td style='font-size:13pt; '>" + " : " + Convert.ToString(dt.Rows[0]["Religion"]).ToUpper() + "</td></tr>");
                sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp; Place of Birth</td><td style='font-size:13pt; '>" + " : " + Convert.ToString(dt.Rows[0]["PlaceofBorth"]) + "</td></tr>");
                sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp; Date of Birth</td><td style='font-size:13pt; '>" + " : " + Convert.ToString(dt.Rows[0]["DOB"]) + "</td></tr>");
                sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp; (in words and figures)</td><td style='font-size:13pt; '>" + " : " + Convert.ToString(dt.Rows[0]["Dobirth"]).ToUpper() + "</td> </tr>");
                sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp; Last School Attended</td><td style='font-size:13pt; '>" + " : " + Convert.ToString(dt.Rows[0]["Dateofleaving"]).ToUpper() + "</td></tr>");
                //sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp; Date of Admission and Standard</td><td style='font-size:13pt; '>" + " : " + Convert.ToString(dt.Rows[0]["DOA"]) + " & " + Convert.ToString(dt.Rows[0]["AdmissionStd"]) + "</td></tr>");
                sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp; Date of Admission</td><td style='font-size:13pt; '>" + " : " + Convert.ToString(dt.Rows[0]["DOA"]) + "</td></tr>");
                sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp; Class to Which Admitted</td><td style='font-size:13pt; '>" + " : " + Convert.ToString(dt.Rows[0]["DOA"]) + "</td></tr>");

                sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp; Std in Which Studying</td><td style='font-size:13pt; '>" + " : " + Convert.ToString(dt.Rows[0]["Std"]) + "</td></tr>");
                sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp; (in Words and Figures)</td><td style='font-size:13pt;'>" + " : " + stdword + "</td></tr>");
                sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp; Since When ?</td><td style='font-size:13pt; '>" + " : " + Convert.ToString(dt.Rows[0]["When"]).ToUpper() + "</td></tr>");



                sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp; Progress</td><td style='font-size:13pt; '>" + " : " + Convert.ToString(dt.Rows[0]["Progress"]).ToUpper() + "</td></tr>");
                sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp; Conduct </td><td style='font-size:13pt; '>" + " : " + Convert.ToString(dt.Rows[0]["Conduct"]).ToUpper() + "</td></tr>");
                sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp; Date of Leaving School</td><td style='font-size:13pt; '>" + " : " + Convert.ToString(dt.Rows[0]["Dateofleaving"]) + "</td></tr>");


                //sb.Append("<tr><td style='font-size:13pt;font-weight: bold;line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp;&nbsp;&nbsp;4. Whether the Student belongs</td><td style='font-size:13pt;font-weight: bold; '>" + " : " + Convert.ToString(dt.Rows[0]["Caste"]) + "</td></tr>");
                //sb.Append("<tr><td style='font-size:13pt;font-weight: bold;line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp;&emsp; &nbsp;to Schedule Caste</td></tr>");

                sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp; Reason of Leaving School</td><td style='font-size:13pt;; '>" + " : " + Convert.ToString(dt.Rows[0]["Reason"]).ToUpper() + "</td></tr>");
                sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp; Remarks</td><td style='font-size:13pt; '>" + " : " + Convert.ToString(dt.Rows[0]["Remark"]).ToUpper() + "</td></tr>");

                sb.Append("<tr><td style='font-family:Arial;' colspan='3'>____________________________________________________________________________________</td></tr>");
                sb.Append("</Table>");

                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:Times New Roman; width:100%;background:white; margin:0px auto;'>");
                //sb.Append("<tr><td style='height:10px;' colspan='3'></td></tr>");
                sb.Append("<tr><td style='font-size:12pt;' colspan='0'>&emsp;&emsp;Certified that the above information is in accordance with the School General Register.<br/>&emsp;&emsp;Date&nbsp;&nbsp;:&nbsp;&nbsp;" + HttpContext.Current.Session["sesssionlastDate"] + "<br/><br/></td></tr><br/>");
                //sb.Append("<td>&emsp;</td>");
                sb.Append("<tr><td colspan=3>&nbsp;</td></tr>");
                sb.Append("<tr><td colspan=3>&nbsp;</td></tr>");
                sb.Append("<tr><td colspan=3>&nbsp;</td></tr>");




                sb.Append("<tr><td style='font-size:14pt; font-family:Arial; line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp;____________&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;__________&emsp;&emsp;&nbsp;  &emsp;&emsp;&emsp;&emsp; ___________<br/></td></tr>");
                sb.Append("<tr><td style='font-size:14pt;line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp;&emsp;Prepared By&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;Checked By&emsp; &emsp;&emsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&emsp;&emsp;&nbsp;Principal</td></tr>");
                sb.Append("<tr><td style='font-family:Arial;' colspan='3'>_____________________________________________________________________________________</td></tr>");
                sb.Append("<div>");
                sb.Append("<tr><td>1.No change in entries in this certificate shall be made except by the authority issuing it and any infringement in this is liable to involve the imposition of penalty such as rustication.  </td></tr>");
                sb.Append("</div>");
                sb.Append("</Table>");
                //sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white; margin:0px auto;'>");
                //sb.Append("<tr><td style='font-size:17pt;font-weight: bold;line-height: 30px; ' colspan='3'>&emsp;&emsp;&emsp; &emsp;&emsp;&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp; &emsp;&emsp; &emsp;&emsp;&emsp;&emsp; Your's Faithfully,</td></tr>");
                //sb.Append("<tr><td style='width:189px; font-size:17pt; font-weight: bold;line-height: 30px;' colspan='5'>&emsp; &emsp;&emsp;&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp; &emsp;&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;Guardian / Parent's <br /><br /></td></tr>");
                //sb.Append("<tr><td style='font-size:17pt;font-weight: bold; ' colspan='3'>&emsp;&emsp;&emsp;Principal</td></tr>");

                sb.Append("</Table>");
                sb.Append("</div>");
                if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
                    Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));

                FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".DOC");
                FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".DOC");
                if (ff.Exists)
                    ff.Delete();
                if (ff1.Exists)
                    ff1.Delete();

                //StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls", false);
                StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".DOC", false);
                StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".DOC", false);
                sw.WriteLine(sb);
                sw.Close();

                sw1.WriteLine(sb);
                sw1.Close();
                sb = null;
            }
        }
        catch (Exception d)
        {

        }
    }
    public void createLeavingCertificateinHtml1(DataTable dt, string FileName, string HeaderName)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<BR>");


            if (dt.Rows.Count < 65536)
            {
                OperationClass operation = new OperationClass();

                string lcdate = Convert.ToString(HttpContext.Current.Session["sesssionlastDate"]);


                DataTable dtmain = operation.GetTable4Command(string.Format(@"select distinct CompanyCode,CompanyName,phonenumber,Address,emailaddress,acadmicyear from tblcompanymaster  
	            where CompanyCode={0}", Convert.ToInt32(HttpContext.Current.Session["year"])));
                DataTable dttrust = operation.GetTable4Command(string.Format(@"select trust,schoolregistration,SchoolMedium,SchoolIndexNo,SchoolBoard from tblorgmaster"));
                string batch = Convert.ToString(HttpContext.Current.Session["BatchFor"]);
                //string batch = "primary";
                string and = operation.ExecuteScalar4Command(string.Format(@"select uid_no from tblUidNumber where batch='{0}'", batch));
                //if(batch.ToUpper()=="SECONDARY")
                //{
                //    if(Convert.ToString(dt.Rows[0]["std"]).ToUpper()=="IX" || Convert.ToString(dt.Rows[0]["std"]).ToUpper()=="X")
                //    {
                //        and = "27230700409";
                //    }
                //}
                DataTable uid = new DataTable(and);
                string School_reg = operation.ExecuteScalar4Command("select schoolregistration from tblorgmaster");
                string medium = operation.ExecuteScalar4Command("select SchoolMedium from tblorgmaster");
                string indexno = operation.ExecuteScalar4Command("select SchoolIndexNo from tblorgmaster");



                //string gr = Convert.ToString(dt.Rows[0]["GrNo"]);
                //DataTable studentcod = operation.GetTable4Command(string.Format(@"select  applicant_type from tbladmissionfeemaster   where gr_number='{0}'  and batch_code='{1}'", gr, batch));


                string stdword1 = "";

                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "I")
                {
                    stdword1 = "I";
                }

                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "II")
                {
                    stdword1 = "II";
                }
                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "III")
                {
                    stdword1 = "III";
                }
                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "IV")
                {
                    stdword1 = "IV";
                }
                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "V")
                {
                    stdword1 = "V";
                }
                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "VI")
                {
                    stdword1 = "VI";
                }
                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "VII")
                {
                    stdword1 = "VII";
                }
                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "VIII")
                {
                    stdword1 = "VIII";
                }
                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "VIII" && Convert.ToString(HttpContext.Current.Session["year"]) == "6")
                {
                    stdword1 = "VIII";
                }
                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "IX")
                {
                    stdword1 = "IX";
                }
                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "X")
                {
                    stdword1 = "X";
                }
                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "XI-COMMERCE")
                {
                    stdword1 = "XI-COMMERCE";
                }
                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "XI-SCIENCE")
                {
                    stdword1 = "XI-SCIENCE";
                }
                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "XII-COMMERCE")
                {
                    stdword1 = "XII-COMMERCE";
                }
                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "XII-SCIENCE")
                {
                    stdword1 = "XII-SCIENCE";
                }





                string gr = Convert.ToString(dt.Rows[0]["GrNo"] == DBNull.Value ? "0" : dt.Rows[0]["GrNo"]);
                DataTable studentcod = new DataTable();

                if (HttpContext.Current.Session["BatchFor"].ToString() == "JR.COLLEGE")
                {
                    studentcod = operation.GetTable4Command(string.Format(@"select  applicant_type from tbladmissionfeemaster   where gr_number='{0}'  and batch_code='{1}' ", gr, batch));
                }
                else if (HttpContext.Current.Session["BatchFor"].ToString() == "PRE-PRIMARY")
                {
                    studentcod = operation.GetTable4Command(string.Format(@"select  applicant_type from tbladmissionfeemaster   where gr_number='{0}'  and batch_code='{1}' and applicant_type='{2}'", gr, batch, Convert.ToString(dt.Rows[0]["Studentcode"])));
                }
                else
                {
                    studentcod = operation.GetTable4Command(string.Format(@"select  applicant_type from tbladmissionfeemaster   where gr_number='{0}'  and batch_code='{1}' and class_name='{2}' and applicant_type='{3}'", gr, batch, stdword1, Convert.ToString(dt.Rows[0]["Studentcode"])));
                }

                DataTable FitstSchool = operation.GetTable4Command(string.Format(@"select  top 1(class_name) from tbladmissionfeemaster  a where applicant_type='{0}' order by a.Acadmic_year asc", Convert.ToString(studentcod.Rows[0]["applicant_type"])));

                string FitstSchool1 = "";
                if (FitstSchool.Rows[0]["Class_name"].ToString().ToUpper() == "SENIOUR K.G.")
                {
                    FitstSchool1 = "senior K.G";
                }
                else
                {
                    FitstSchool1 = FitstSchool.Rows[0]["Class_name"].ToString().ToLower();
                }


                string jrclass = "", jrclassnew = "";

                jrclass = operation.ExecuteScalar4Command(string.Format(@"select  distinct substring(class_name,3,1),class_name from tbladmissionfeemaster 
a where batch_code='JR.COLLEGE'  and class_name like '11%' and applicant_type='{0}'", Convert.ToString(studentcod.Rows[0]["applicant_type"])));

                if (HttpContext.Current.Session["BatchFor"].ToString() == "JR.COLLEGE")
                {

                    if (jrclass.ToString() == "S")
                    {
                        jrclassnew = "XI-SCIENCE";
                    }
                    else
                    {
                        jrclassnew = "XI-COMMERCE";
                    }
                }

                //                DataTable Subcast = operation.GetTable4Command(string.Format(@"select   caste+ ' / '+ sub_caste as caste  from tblstudentmaster  a where student_code='{0}'
                //order by a.Acadmic_year asc", Convert.ToString(studentcod.Rows[0]["applicant_type"])));

                DataTable Subcast = operation.GetTable4Command(string.Format(@"select   caste, sub_caste   from tblstudentmaster  a where student_code='{0}'
                order by a.Acadmic_year asc", Convert.ToString(studentcod.Rows[0]["applicant_type"])));


                DataTable School = operation.GetTable4Command(string.Format(@"select lower(School_name) School_name   from tblstudentmaster  a where student_code='{0}'
order by a.Acadmic_year asc", Convert.ToString(studentcod.Rows[0]["applicant_type"])));




                //  Convert.ToString(FitstSchool.Rows[0]["class_name"]);

                string date = System.DateTime.Today.ToString("dd/MM/yyyy");

                string address = Convert.ToString(dtmain.Rows[0]["Address"]);
                string stdword = "";
                var str = address.Split(','); string a = "", b = "";
                for (int ie = 0; ie < str.Length; ie++)
                {
                    if (ie > 2)
                        b = b + " " + str[ie];
                    else if (ie < 3)
                        a = a + " " + str[ie];
                }


                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "I")
                {
                    stdword = "FIRST";
                }

                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "II")
                {
                    stdword = "SECOND";
                }
                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "III")
                {
                    stdword = "THIRD";
                }
                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "IV")
                {
                    stdword = "FOURTH";
                }
                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "V")
                {
                    stdword = "FIFTH";
                }
                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "VI")
                {
                    stdword = "SIXTH";
                }
                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "VII")
                {
                    stdword = "SEVENTH";
                }
                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "VIII")
                {
                    stdword = "EIGHTH";
                }
                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "VIII" && Convert.ToString(HttpContext.Current.Session["year"]) == "6")
                {
                    stdword = "EIGHT";
                }
                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "IX")
                {
                    stdword = "NINETH";
                }
                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "X")
                {
                    stdword = "TENTH";
                }
                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "XI-COMMERCE")
                {
                    stdword = "ELEVENTH-COMMERCE";
                }
                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "XI-SCIENCE")
                {
                    stdword = "ELEVENTH-SCIENCE";
                }
                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "XII-COMMERCE")
                {
                    stdword = "TWELVETH-COMMERCE";
                }
                if (Convert.ToString(dt.Rows[0]["Std"]).ToUpper() == "XII-SCIENCE")
                {
                    stdword = "TWELVETH-SCIENCE";
                }



                string birthword = Convert.ToString(Convert.ToString(dt.Rows[0]["Dobirth"]).ToUpper());

                var str1 = birthword.Split(','); string c = "", d = "";
                for (int ie = 0; ie < str.Length; ie++)
                {
                    if (ie > 2)
                        b = b + " " + str[ie];
                    else if (ie < 3)
                        a = a + " " + str[ie];
                }


                string Stasndard = Convert.ToString(dt.Rows[0]["Std"]);


                sb.Append("<div>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white; margin-left: -33px'>");

                //sb.Append("<tr><td colspan=3>  _________________________________________________________________________________________________</td></tr>");
               // sb.Append("<tr><td  style='width:150%; font-size:8.5pt; font-family:Times New Roman; font-weight:bolder; text-align:center;' colspan='3'><u> " + "AFFILIATED TO THE ARCHDIOCESAN BOARD OF EDUCATION" + "</u></td></tr>");
                sb.Append("<tr><td  style='width:100%; font-size:12.5pt; font-family:Times New Roman; font-weight:bolder; text-align:center;' colspan='3'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; " + dttrust.Rows[0]["trust"] + "</td></tr>");
                sb.Append("<tr><td  style='width:150%; font-size:17.5pt; padding-left: 110px; font-family:Times New Roman; font-weight:bolder; text-align:center; color:#89190e;' colspan='3'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; " + dtmain.Rows[0]["CompanyName"] + "</td></tr>");
                
                //sb.Append("<tr><td  style='width:150%; font-size:11.5pt; font-family:Times New Roman; text-align:center;' colspan='3'> " + "(Recognised & Aided by the Government of Maharashtra)" + "</td></tr>");
              //  sb.Append("<tr><td  style='width:150%; font-size:8.5pt; font-family:Times New Roman; text-align:center;' colspan='3'> " + "Vide Reference No.2050 of 21-04-1998 and 6.4.2.11 of 23-05-1940 School Index No.:31.03.028" + "</td></tr>");
                sb.Append("<tr><td  style='width:150%; font-size:10pt; font-family:Times New Roman;padding-left: 110px; text-align:center;' colspan='3'>&nbsp;&nbsp;&nbsp;&nbsp&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; " + dtmain.Rows[0]["Address"] + "</td></tr>");
                sb.Append("<tr><td  style='width:150%; font-size:11.5pt; font-family:Times New Roman; text-align:center;' colspan='3'><b>&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;" + dt.Rows[0]["BatchCode"] + " SECTION</b></td></tr>");
                //sb.Append("<tr><td  style='width:150%; font-size:11.5pt; font-family:Times New Roman; text-align:center;' colspan='3'><b>&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;Medium : </b> English</td></tr>");
                //sb.Append("<tr><td  style='width:56%; font-size:11.5pt; font-family:Times New Roman; text-align:left; padding-left: 155px;' rowspan='1'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; " + "Tel.:+91- " + dtmain.Rows[0]["phonenumber"] + "</td><td  style='width:150%; font-size:11.5pt; font-family:Times New Roman; text-align:left;' colspan='1'> " + "Email: " + dtmain.Rows[0]["emailaddress"].ToString().ToLower() + "</td></tr>");
                //sb.Append("<div style=' margin-top: -5px;  border: solid 10px; border-image: url(border.png) 30 round;'>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white; margin:0px auto;'>");
                //                sb.Append("<Tr><Td align='center'  style='margin:0px;'>");
                //                sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:13.5pt; marin:0px;'>&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;</font><br/>
                //                                <font style='font-size:14.5pt; font-family:cooper black; marin:0px;'>&emsp;" + Convert.ToString(dttrust.Rows[0]["trust"]) + "</font></Td></tr>");

                sb.Append("<Tr><Td align='left' rowspan='1' style='margin:0px;'>");
                //sb.Append("<img style='width:90px; margin:10px; margin-left:38px; margin-top:-125px; height:115px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                sb.Append("<img style='/*width:89px;*/ margin:16px; margin-left:38px; margin-top:-120px; height:100px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");

                //if (batch == "SECONDARY" || batch == "PRE-PRIMARY" || batch == "PRIMARY" || batch == "PRE-PRIMERY SECTION" || batch == "PRIMERY SECTION II" || batch == "PRIMERY SECTION" || batch == "SECONDARY SECTION" || batch == "PRIMARY SECTION 1" || batch == "PRIMERY SECTION II")
                //{
                //    sb.Append("<tr><td  style='width:150%; font-size:15.5pt; font-family:Times New Roman; font-weight:bolder; text-align:center;' colspan='3'> " + "Vide Ch.||, Sec.|||, Rule 17." + "</td></tr>");
                //    sb.Append("<tr><td  style='width:150%; font-size:15.5pt; font-family:Times New Roman; font-weight:bolder; text-align:center;' colspan='3'> " + "ST.ISABEL'S HIGH SCHOOL" + "</td></tr>");
                //}
                //else
                //{
                //    sb.Append("<tr><td  style='width:150%; font-size:15.5pt; font-family:Times New Roman; font-weight:bolder; text-align:center;' colspan='3'> " + "Vide Ch.||, Sec.|||, Rule 17." + "</td></tr>");
                //    sb.Append("<tr><td  style='width:150%; font-size:15.5pt; font-family:Times New Roman; font-weight:bolder; text-align:center;' colspan='3'> " + "ST.ISABEL'S HIGH SCHOOL" + "</td></tr>");
                //}

               // sb.Append("<tr><td style='word-wrap: break-word;margin-top:0px;font-family:Times New Roman;text-align:center;    font-size: 13px;padding-right: 328px;'>(Recognised & Aided by the Government of Maharashtra)</td></tr>");
               // sb.Append("<tr><td style='word-wrap: break-word;margin-top:0px;font-family:Times New Roman;text-align:left;    font-size: 13px;padding-left: 272px;'>Vide Reference No.2050 of 21-04-1998 and 6.4.2.11 of 23-05-1940 School Index No.:31.03.028</td></tr>");
               // sb.Append("<tr><td style='word-wrap: break-word;margin-top:0px;font-family:Times New Roman;text-align:center;    font-size: 13px;padding-right: 94px;'>Dr.Mascarenhas Road,Mazagaon,Mumbai-400 010</td></tr>");
                if (batch == "PRIMARY" || batch == "PRIMERY SECTION II" || batch == "PRIMERY SECTION" || batch == "PRIMARY SECTION 1")
                {
                    //sb.Append("<tr><td style=height:25px' colspan='3'>&emsp;&emsp;&emsp;&nbsp; &emsp;&emsp;&emsp;&nbsp;&emsp;&emsp;&emsp;&nbsp;&emsp;&nbsp;PRIMERY SECTION</td></tr>");
                    //sb.Append("</td></tr>");

                }
                if (batch == "SECONDARY" || batch == "SECONDARY SECTION")
                {
                    //sb.Append("<tr><td style=height:25px' colspan='3'>&emsp;&emsp;&emsp;&nbsp; &emsp;&emsp;&emsp;&nbsp;&emsp;&emsp;&emsp;&nbsp;&emsp;&nbsp;SECONDARY SECTION</td></tr>");
                    //sb.Append("</td></tr>");
                }
                else
                { }


                //sb.Append("<tr><td style=height:25px' colspan='3'><center>MEDIUM: ENGLISH</center></td></tr>");



                //sb.Append("<tr><td style='word-wrap: break-word;margin-top:0px;font-family:Times New Roman;text-align:center;    font-size: 13px;padding-right: 94px;'> GENERAL A.K. VAIDYA MARG, MALAD (E), MUMBAI- 400097, 9920444602</td></tr>");


                if (batch == "PRE-PRIMARY" || batch == "PRIMARY" || batch == "PRE-PRIMERY SECTION" || batch == "PRIMERY SECTION II" || batch == "PRIMERY SECTION" || batch == "PRIMARY SECTION 1" || batch == "PRIMERY SECTION II")
                {
                    //sb.Append("<tr><td style=height:25px' colspan='3'><center>Permanent Recognition No.:" + " 59 dt 2/5/1969 vid sr. no. SAS/Grant/148 " + "</center></td></tr>");
                    //sb.Append("</td></tr>");

                }
                if (batch == "SECONDARY" || batch == "SECONDARY SECTION")
                {
                    //sb.Append("<tr><td style=height:25px;font-family:Times New Roman; colspan='3'>&emsp;&emsp;&emsp;&nbsp; &emsp;&emsp;&emsp;&nbsp;Recognition No.:" + " DDE/SS/U-1/1216-62 " + "</td></tr>");
                    //sb.Append("</td></tr>");
                }


                if (batch == "SECONDARY" || batch == "SECONDARY SECTION")
                {
                  //  sb.Append("<tr><td  style='font-size:13pt;line-height: 25px; width:310px; ' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp; 1. LC.Sr.No. </td><td style='text-transform: capitalize;font-size:13pt;'>" + " : " + Convert.ToString(dt.Rows[0]["RefNo"]) + "</td></tr>");
                    // sb.Append("<tr><td  style='height:25px; font-family:Times New Roman;' colspan='3'>&emsp;&emsp;&emsp;&nbsp;LC.Sr.No. " + " : " + Convert.ToString(dt.Rows[0]["RefNo"]) + "</u></h1></td></tr>");

                }
                else
                {
                    //sb.Append("<tr><td  style='font-size:13pt;line-height: 25px; width:310px; ' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp; 1. LC.Sr.No. </td><td style='text-transform: capitalize;font-size:13pt;'>" + " : " + Convert.ToString(dt.Rows[0]["RefNo"]) + "</td></tr>");
                    // sb.Append("<tr><td  style='height:25px; font-family:Times New Roman;' colspan='3'>&emsp;&emsp;&emsp;&nbsp;LC.Sr.No. + " : " + Convert.ToString(dt.Rows[0]["RefNo"]) + "</u></h1></td></tr>");
                }

                if (batch == "PRE-PRIMARY" || batch == "PRIMARY" || batch == "PRE-PRIMERY SECTION" || batch == "PRIMERY SECTION II" || batch == "PRIMERY SECTION" || batch == "PRIMARY SECTION 1" || batch == "PRIMERY SECTION II")
                {
                    sb.Append("<tr><td align='left' rowspan='1' style='height:25px; font-family:Times New Roman; padding-left:81px;' colspan='2'><b>LC.Sr.No.</b> " + " : " + Convert.ToString(dt.Rows[0]["RefNo"]) + "</u></h1></td><td  style='height:25px; font-family:Times New Roman;' colspan='2'><center style='padding-right:31px;'  ><b>G. R. No.</b>" + Convert.ToString(dt.Rows[0]["GrNo"]) + "</center></u></h1></td></tr>");

                }
                if (batch == "SECONDARY" || batch == "SECONDARY SECTION")
                {
                    sb.Append("<tr><td align='left' rowspan='1' style='height:25px; font-family:Times New Roman; padding-left:81px;' colspan='2'><b>LC.Sr.No.</b> " + " : " + Convert.ToString(dt.Rows[0]["RefNo"]) + "</u></h1></td><td  style='height:25px; font-family:Times New Roman;' colspan='2'><center style='padding-right:31px;'><b>G. R. No.</b>" + Convert.ToString(dt.Rows[0]["GrNo"]) + "</u></h1></td></tr>");
                }

                if (batch == "PRIMARY")
                {
                    sb.Append("<tr><td align='left' rowspan='1' style='height:25px; font-family:Times New Roman; padding-left:81px;' colspan='2'><b>School Regn. No.</b>" + Convert.ToString(dttrust.Rows[0]["schoolregistration"]) + " </u></h1></td><td  style='height:25px; font-family:Times New Roman;' colspan='3'><center style='padding-right:31px;'><b>Medium:</b> " + Convert.ToString(dttrust.Rows[0]["SchoolMedium"]) + "</u></h1></td></tr>");
                    //sb.Append("<tr><td align='left' rowspan='1' style='height:25px; font-family:Times New Roman; padding-left:81px;' colspan='3'><b>School Regn. No.</b> क्र. शिउसं / माध्य-३/प्र.मा./प्र.क्र.१२३/२०२१-२२/०१ </u></h1></td></tr>");

                }
                if (batch == "SECONDARY")
                {
                    sb.Append("<tr><td align='left' rowspan='1' style='height:25px; font-family:Times New Roman; padding-left:81px;' colspan='2'><b>School Regn. No.</b>" + Convert.ToString(dttrust.Rows[0]["schoolregistration"]) + "  </u></h1></td><td  style='height:25px; font-family:Times New Roman;' colspan='3'><center style='padding-right:31px;'><b>Medium:</b>  " + Convert.ToString(dttrust.Rows[0]["SchoolMedium"]) + "</u></h1></td></tr>");
                   // sb.Append("<tr><td align='left' rowspan='1' style='height:25px; font-family:Times New Roman; padding-left:81px;' colspan='3'><b>School Regn. No.</b> क्र. शिउसं / माध्य-३/प्र.मा./प्र.क्र.१२३/२०२१-२२/०१ </u></h1></td></tr>");

                }
              //  sb.Append("<tr><td align='left' rowspan='1' style='height:25px; font-family:Times New Roman; padding-left:81px;' colspan='2'>School Regn. No. 2050 of 21-04-1988 & 6.4.2.11 of 23-05-1940 </u></h1></td><td  style='height:25px; font-family:Times New Roman;' colspan='3'><center style='padding-right:31px;'>Medium: English</u></h1></td></tr>");

                if (batch == "PRIMARY")
                {
                    //sb.Append("<tr><td align='left' rowspan='1' style='height:25px; font-family:Times New Roman; padding-left:81px; width: 162px;' colspan='1'>U. Dise No. " + uid.Rows[0]["uid_no"] + "</u></h1></td><td  style='height:25px; font-family:Times New Roman;' colspan='1'><center style='padding-right:31px;'  >Board S.S.C</center></u></h1></td><td  style='height:25px; font-family:Times New Roman;' colspan='1'><center style='padding-right:93px;'  >School Index No. " + indexno + "</center></u></h1></td></tr>");
                    sb.Append("<tr><td align='left' rowspan='1' style='height:25px; font-family:Times New Roman; padding-left:81px; width: 162px;' colspan='1'><b>U. Dise No.</b> " + and + "</u></h1></td><td  style='height:25px; font-family:Times New Roman;' colspan='1'><center style='padding-right:31px;'  ><b>Board:</b>" + Convert.ToString(dttrust.Rows[0]["SchoolBoard"]) + " </center></u></h1></td><td  style='height:25px; font-family:Times New Roman;' colspan='1'><center style='padding-right:93px;'  ><b>School Index No. </b>" + Convert.ToString(dttrust.Rows[0]["SchoolIndexNo"]) + "</center></u></h1></td></tr>");
                    

                }
                if (batch == "SECONDARY")
                {
                    //sb.Append("<tr><td align='left' rowspan='1' style='height:25px; font-family:Times New Roman; padding-left:81px; width: 162px;' colspan='1'>U. Dise No. " + uid.Rows[0]["uid_no"] + "</u></h1></td><td  style='height:25px; font-family:Times New Roman;' colspan='1'><center style='padding-right:31px;'  >Board S.S.C</center></u></h1></td><td  style='height:25px; font-family:Times New Roman;' colspan='1'><center style='padding-right:93px;'  >School Index No. " + indexno + "</center></u></h1></td></tr>");
                    sb.Append("<tr><td align='left' rowspan='1' style='height:25px; font-family:Times New Roman; padding-left:81px; width: 162px;' colspan='1'><b>U. Dise No.</b> " + and + "</u></h1></td><td  style='height:25px; font-family:Times New Roman;' colspan='1'><center style='padding-right:31px;'  ><b>Board:</b>" + Convert.ToString(dttrust.Rows[0]["SchoolBoard"]) + "</center></u></h1></td><td  style='height:25px; font-family:Times New Roman;' colspan='1'><center style='padding-right:93px;'  ><b>School Index No.</b> " + Convert.ToString(dttrust.Rows[0]["SchoolIndexNo"]) + "</center></u></h1></td></tr>");
                }

               // sb.Append("<tr><td  style='text-align: center;font-family:Times New Roman;' colspan='3'><center><b>Phone: 022-26361249 / Email: <u>anthony61padua@rediffmail.com </u></b></center></td></tr>");





                sb.Append("<tr><td colspan=3>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;____________________________________________________________________________________________</td></tr>");
                sb.Append("<tr><td  style='width:100%; font-size:15.5pt; font-family:Times New Roman; font-weight:bolder; text-align:center; color:#0606a7' colspan='3'> " + "LEAVING CERTIFICATE" + "</td></tr>");

                //sb.Append("<tr><td  style='width:100%; font-size:17.5pt; font-family:Times New Roman; font-weight:bolder; text-align:center;' colspan='3'> " + " LEAVING CERTIFICATE" + "</td></tr>");


                //sb.Append("<tr><td style='font-size:14pt;font-weight: bold;line-height: 30px; ' colspan='3'>&emsp;&emsp;&nbsp;&nbsp;Student ID &nbsp;&nbsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["remarks"]) + "</td></tr>");

                string sname = Convert.ToString(dt.Rows[0]["Name"]);
              
                var names = sname.Split(' ');
                string firstName = names[0];
                string lastName = "";
                if (names.Length == 5)
                {
                    lastName = names[1] + " " + names[2] + " " + names[3];
                }
                else if (names.Length == 4)
                {
                    lastName = names[1] + " " + names[2] ;
                }
                else
                {
                    lastName = names[1];
                }
                if (lastName == "")
                {
                     lastName = names[2];
                }
                 string vikas = "";
                 if (names.Length == 5)
                 {
                     vikas = names[4];
                 }
                 else if (names.Length == 4)
                 {
                     vikas = names[3];
                 }
                 else
                 {
                     vikas = names[2];
                 }


                 if (vikas == lastName)
                 {
                     vikas = names[3];
                }

                string aa = "";
                string bb = "";
                string cc = "";

             
                aa = char.ToUpper(firstName.First()) + firstName.Substring(1).ToLower();
                bb = char.ToUpper(vikas.First()) + vikas.Substring(1).ToLower();
                cc = char.ToUpper(lastName.First()) + lastName.Substring(1).ToLower();
               
               

                // string[] x = sname.Split(' ');
                // string bb = "";
                //for (int y = 0; y < x.Length; y++)
                //{
                //    string aa = "";
                //    //aa=x[y].First().ToString().ToUpper()+x[y].ToLower().Substring(1);
                //    // bb = aa+bb;
                //    if (x[y] != "")
                //    {
                //        aa = " " + x[y].First().ToString().ToUpper() + x[y].ToLower().Substring(1);
                //        bb = bb + aa;
                //    }


                //}

            



                string mname = Convert.ToString(dt.Rows[0]["Mother"]);
                string[] x1 = mname.Split(' ');
                string bb1 = "";

                for (int y = 0; y < x1.Length; y++)
                {
                    string aa1 = "";
                    //aa=x[y].First().ToString().ToUpper()+x[y].ToLower().Substring(1);
                    // bb = aa+bb;
                    if (x1[y] != "")
                    {
                        aa1 = " " + x1[y].First().ToString().ToUpper() + x1[y].ToLower().Substring(1);
                        bb1 = bb1 + aa1;
                    }


                }


                sb.Append("<Table border='0'  cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:Times New Roman; width:100%;background:white; margin-left: -33px'>");



                // sb.Append("<tr><td  style='font-size:13pt;line-height: 25px; width:310px; ' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp; 1. LC.Sr.No. </td><td style='text-transform: capitalize;font-size:13pt;'>" + " : " + Convert.ToString(dt.Rows[0]["RefNo"]) + "</td></tr>");
                // sb.Append("<tr><td  style='font-size:13pt;line-height: 25px; width:310px; ' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp; 1. GR No. </td><td style='text-transform: capitalize;font-size:13pt;'>" + " : " + Convert.ToString(dt.Rows[0]["GrNo"]) + "</td></tr>");
                string PenID = operation.Arvind_SpReturnValue("sp_GetPENdataForStudent", new string[] { "@Student_Code" }, new object[] { dt.Rows[0]["StudentCode"].ToString() });
                //if (dt.Rows[0]["remarks"].ToString() != "" && dt.Rows[0]["remarks"].ToString() != "")
                if (PenID.ToString() != "" && PenID.ToString() != "")
                {

                    //sb.Append("<tr><td  style='font-size:13pt;line-height: 25px; width:310px; ' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp; Student I.D. No. </td><td style='font-size:13pt;'>" + " : " + Convert.ToString(dt.Rows[0]["remarks"]).First().ToString().ToUpper() + Convert.ToString(dt.Rows[0]["remarks"]).Substring(1) + "</td></tr>");
                    sb.Append("<tr><td  style='font-size:13pt;line-height: 25px; width:310px; ' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp; Student PEN No. </td><td style='font-size:13pt;'>" + " : " + Convert.ToString(PenID).First().ToString().ToUpper() + Convert.ToString(PenID).Substring(1) + "</td></tr>");

                }
                else
                {
                    sb.Append("<tr><td  style='font-size:13pt;line-height: 25px; width:310px; ' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp; Student PEN No. </td><td style='font-size:13pt;'>" + " : </td></tr>");
                }

                //if (dt.Rows[0]["remarks"].ToString() != "" && dt.Rows[0]["remarks"].ToString() != "" && dt.Rows[0]["remarks"].ToString() != "0")
                //{
                    
                //    sb.Append("<tr><td  style='font-size:13pt;line-height: 25px; width:310px; ' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp; Student I.D. No. </td><td style='font-size:13pt;'>" + " : " + Convert.ToString(dt.Rows[0]["remarks"]).First().ToString().ToUpper() + Convert.ToString(dt.Rows[0]["remarks"]).Substring(1) + "</td></tr>");
                    
                //}
                //else
                //{
                //    sb.Append("<tr><td  style='font-size:13pt;line-height: 25px; width:310px; ' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp; Student I.D. No. </td><td style='font-size:13pt;'>" + " : </td></tr>");
                //}
                if (dt.Rows[0]["AdharCard"].ToString() != "" && dt.Rows[0]["AdharCard"].ToString() != "" && dt.Rows[0]["AdharCard"].ToString() != "0")
                {
                    sb.Append("<tr><td  style='font-size:13pt;line-height: 25px; width:310px; ' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp;  U.I.D. No. (Aadhar Card No.)</td><td style='font-size:13pt;'>" + " : " + Convert.ToString(dt.Rows[0]["AdharCard"]) + "</td></tr>");
                }
                else
                {                    
                    sb.Append("<tr><td  style='font-size:13pt;line-height: 25px; width:310px; ' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp;  U.I.D. No. (Aadhar Card No.)</td><td style='font-size:13pt;'>" + " :</td></tr>");
                }
                sb.Append("<tr><td  style='font-size:13pt;line-height: 25px; width:360px; ' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp;  Student’s Full Name (First Name)</td><td style='font-size:13pt;'>" + " : " +  aa + "</td></tr>");
                sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp;   Father’s Name</td><td style='font-size:13pt; '>" + " : " + cc + "</td></tr>");
                sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp;   Surname</td><td style='font-size:13pt; '>" + " : " + bb + "</td></tr>");                
                sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp;   Mother's Name</td><td style='font-size:13pt; '>" + " : " + bb1 + "</td></tr>");
                sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp;  Nationality</td><td style='font-size:13pt; '>" + " : " + "Indian" + "</td></tr>");

                if (dt.Rows[0]["MotherTounge"].ToString() != "" && dt.Rows[0]["MotherTounge"].ToString() != null)
                {
                    sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp;  Mother Tongue</td><td style='font-size:13pt; '>" + " : " + (Convert.ToString(dt.Rows[0]["MotherTounge"]).ToLower()).First().ToString().ToUpper() + (Convert.ToString(dt.Rows[0]["MotherTounge"]).ToLower()).Substring(1) + "</td></tr>");
                }
                else
                {
                    sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp;  Mother Tongue</td><td style='font-size:13pt; '>" + " :  " + "</td></tr>");

                }

                //sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp; Religion/Caste/Subcaste </td><td style='font-size:13pt; '>" + " : " + Convert.ToString(dt.Rows[0]["Religion"]) + "/" + Convert.ToString(dt.Rows[0]["caste"]) + "</td></tr>");
                sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp;  Religion </td><td style='font-size:13pt; '>" + " : " + Convert.ToString(dt.Rows[0]["Religion"]).First().ToString().ToUpper() + Convert.ToString(dt.Rows[0]["Religion"]).Substring(1) + "</td></tr>");

                  if (Subcast.Rows[0]["caste"].ToString() != "")
                {
                    if (Subcast.Rows[0]["sub_caste"].ToString() != "")
                    {
                        sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp;  Caste </td><td style='font-size:13pt; '>" + "<span style='float: left; width: 150px;'> : " + Convert.ToString(Subcast.Rows[0]["caste"]).ToUpper() + " </span><span style='float: left;width: 75px;'> Sub-Caste  </span> " + " : " + (Convert.ToString(Subcast.Rows[0]["sub_caste"]).ToLower()).First().ToString().ToUpper() + (Convert.ToString(Subcast.Rows[0]["sub_caste"]).ToLower()).Substring(1) + "</td></tr>");
                    }
                    else
                    {

                        sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp;  Caste </td><td style='font-size:13pt; '>" + "<span style='float: left; width: 150px;'> : " + Convert.ToString(Subcast.Rows[0]["caste"]).ToUpper() + " </span><span style='float: left;width: 75px;'> Sub-Caste  </span> " + " :  " + "</td></tr>");



                    }


                }
                else
                {
                    sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp;  Caste </td><td style='font-size:13pt; '>" + "<span style='float: left; width: 150px;'> : - " + " </span> <span style='float: left;width: 75px;'> Sub-Caste  </span> " + " : ----- " + " </td></tr>");
                }

                if (dt.Rows[0]["PlaceofBorth"].ToString() != "")
                {
                    if (dt.Rows[0]["Taluka"].ToString() != "")
                    {
                        sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp; Place of Birth (Village/City)</td><td style='font-size:13pt; '>" + "<span style='float: left; width: 150px;'> : " + (Convert.ToString(dt.Rows[0]["PlaceofBorth"]).ToLower()).First().ToString().ToUpper() + (Convert.ToString(dt.Rows[0]["PlaceofBorth"]).ToLower()).Substring(1) + " </span><span style='float: left;width: 75px;'> Taluka </span> " + " : " + " " + (Convert.ToString(dt.Rows[0]["Taluka"]).ToLower()).First().ToString().ToUpper() + (Convert.ToString(dt.Rows[0]["Taluka"]).ToLower()).Substring(1) + " </td></tr>");
                    }
                    else
                    {
                        sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp;  Place of Birth (Village/City)</td><td style='font-size:13pt; '>" + "<span style='float: left; width: 150px;'> : " + (Convert.ToString(dt.Rows[0]["PlaceofBorth"]).ToLower()).First().ToString().ToUpper() + (Convert.ToString(dt.Rows[0]["PlaceofBorth"]).ToLower()).Substring(1) + "</span> <span style='float: left;width: 75px;'> Taluka </span> " + " : ----- " + " </td></tr>");
                    }
                }
                else
                {
                    sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp; Place of Birth (Village/City)</td><td style='font-size:13pt; '>" + "<span style='float: left; width: 150px;'> : - " + " </span> <span style='float: left;width: 75px;'> Taluka </span> " + " : ----- " + "</td></tr>");
                }

                if (dt.Rows[0]["District"].ToString() != "")
                {
                    if (dt.Rows[0]["Taluka"].ToString() != "")
                    {
                        sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp;  District</td><td style='font-size:13pt; '>" + "<span style='float: left; width: 150px;'> : " + (Convert.ToString(dt.Rows[0]["District"]).ToLower()).First().ToString().ToUpper() + (Convert.ToString(dt.Rows[0]["District"]).ToLower()).Substring(1) + " </span> <span style='float: left;width: 75px;'> State </span> " + " : " + " " + (Convert.ToString(dt.Rows[0]["State"]).ToLower()).First().ToString().ToUpper() + (Convert.ToString(dt.Rows[0]["State"]).ToLower()).Substring(1) + " </td></tr>");
                    }
                    else
                    {
                        sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp;  District</td><td style='font-size:13pt; '>" + "<span style='float: left; width: 150px;'> : " + (Convert.ToString(dt.Rows[0]["District"]).ToLower()).First().ToString().ToUpper() + (Convert.ToString(dt.Rows[0]["District"]).ToLower()).Substring(1) + " </span>  <span style='float: left;width: 75px;'> State </span> " + " : ----- " + "  </td></tr>");
                    }

                }
                else
                {
                    sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp;  District</td><td style='font-size:13pt; '>" + "<span style='float: left; width: 150px;'> : ---- " + " </span> <span style='float: left;width: 75px;'> State </span> " + " : ----- " + "</td></tr>");
                }






                sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp;  Country</td><td style='font-size:13pt; '>" + " : India</td></tr>");

                sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp; Date of Birth(In Figures)</td><td style='font-size:13pt; '>" + " : " + Convert.ToString(dt.Rows[0]["DOB"]) + "</td></tr>");


                string dobirth = Convert.ToString(dt.Rows[0]["Dobirth"]).First().ToString().ToUpper() + Convert.ToString(dt.Rows[0]["Dobirth"]).Substring(1);
                if (dobirth.Length > 40)
                {                    
                    sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; (in words)</td><td style='font-size:13pt; '>" + " : " + dobirth.Substring(0, 40) + "</td></tr>");
                    if ((dobirth.Trim()).Substring(40).Length > 0)
                    {
                        sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</td><td style='font-size:13pt;'>&nbsp;&nbsp;" + dobirth.Substring(40) + "</td></tr>");
                    }
                }
                else
                {
                    sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; (in words)</td><td style='font-size:13pt; '>" + " : " + Convert.ToString(dt.Rows[0]["Dobirth"]).First().ToString().ToUpper() + Convert.ToString(dt.Rows[0]["Dobirth"]).Substring(1) + "</td> </tr>");
                }
                //sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; (in words)</td><td style='font-size:13pt; '>" + " : " + Convert.ToString(dt.Rows[0]["Dobirth"]).First().ToString().ToUpper() + Convert.ToString(dt.Rows[0]["Dobirth"]).Substring(1) + "</td> </tr>");

                


                //sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp; 13. Last School Attended</td><td style='font-size:13pt; '>" + " : " + Convert.ToString(dt.Rows[0]["Dateofleaving"]).First().ToString().ToUpper() + Convert.ToString(dt.Rows[0]["Dateofleaving"]).Substring(1) + "</td></tr>");
                //  sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp; 13. Last School Attended</td><td style='font-size:13pt; '>" + " : " + Convert.ToString(School.Rows[0]["School_name"]).First().ToString().ToUpper() + Convert.ToString(School.Rows[0]["School_name"]).Substring(1) + "</td></tr>");




                if (School.Rows[0]["School_name"].ToString() != "")
                {
                    //sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp; 13. Last School Attended</td><td style='font-size:13pt; '>" + " : " + Convert.ToString(School.Rows[0]["School_name"]).First().ToString().ToUpper() + Convert.ToString(School.Rows[0]["School_name"]).Substring(1) + "</td></tr>");
                    sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp; Previous School Attended & Standard</td><td style='font-size:13pt; '>" + " : " + Convert.ToString(School.Rows[0]["School_name"]).ToUpper() + " &nbsp;&nbsp;&nbsp;Standard " + " :" + Convert.ToString(dt.Rows[0]["Std"]) + "</td></tr>");

                }
                else
                {
                    sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp;  Previous School Attended & Standard</td><td style='font-size:13pt; '>" + " : " + " &nbsp;&nbsp;Standard " + " :" + Convert.ToString(dt.Rows[0]["Std"]) + "</td></tr>");
                }




                //sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp; Date of Admission and Standard</td><td style='font-size:13pt; '>" + " : " + Convert.ToString(dt.Rows[0]["DOA"]) + " & " + Convert.ToString(dt.Rows[0]["AdmissionStd"]) + "</td></tr>");
                sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp; Date of Admission</td><td style='font-size:13pt; '>" + " : " + Convert.ToString(dt.Rows[0]["DOA"]) +  "</td></tr>");
                //sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp;&nbsp; b)Class to Which Admitted</td><td style='font-size:13pt; '>" + " : " + (Convert.ToString(FitstSchool1).ToLower()).First().ToString().ToUpper() + (Convert.ToString(FitstSchool1).ToLower()).Substring(1) + "</td></tr>");

               


                sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp; Progress in Studies</td><td style='font-size:13pt; '>" + " : " + Convert.ToString(dt.Rows[0]["Progress"]).First().ToString().ToUpper() + Convert.ToString(dt.Rows[0]["Progress"]).Substring(1) + "</td></tr>");
                sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp;  Conduct </td><td style='font-size:13pt; '>" + " : " + Convert.ToString(dt.Rows[0]["Conduct"]).First().ToString().ToUpper() + Convert.ToString(dt.Rows[0]["Conduct"]).Substring(1) + "</td></tr>");
                sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp;  Date of Leaving School</td><td style='font-size:13pt; '>" + " : " + Convert.ToString(dt.Rows[0]["Dateofleaving"]) + "</td></tr>");
                if (HttpContext.Current.Session["BatchFor"].ToString() == "JR.COLLEGE")
                {
                    sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp;&nbsp;Standard in which studying since</td><td style='font-size:13pt; '>" + " : " + jrclassnew.ToUpper() + "</td></tr>");
                }
                else
                {
                    sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp;&nbsp;Standard in which studying since</td><td style='font-size:13pt; '>" + " : " + (Convert.ToString(FitstSchool1).ToUpper()).First().ToString().ToUpper() + (Convert.ToString(FitstSchool1).ToUpper()).Substring(1) + "</td></tr>");
                }

                //   sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp; 15. a) Std in Which Studying</td><td style='font-size:13pt; '>" + " : " + Convert.ToString(dt.Rows[0]["Std"]) + "</td></tr>");
                // sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp; 14. a) Std in Which Studying</td><td style='font-size:13pt; '>" + " : Std. " + Convert.ToString(dt.Rows[0]["Std"]) + " / " + (stdword.ToLower()).First().ToString().ToUpper() + (stdword.ToLower()).Substring(1) + "</td></tr>");
                //   sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; (in Words and Figures)</td><td style='font-size:13pt;'>" + " : " + (stdword.ToLower()).First().ToString().ToUpper() + (stdword.ToLower()).Substring(1) + "</td></tr>");

                string whendsad = Convert.ToString(dt.Rows[0]["when"]).First().ToString().ToUpper() + Convert.ToString(dt.Rows[0]["when"]).Substring(1);
                if (whendsad.Length > 42)
                {                    
                    sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp;&nbsp;  when? (Figures & Words)</td><td style='font-size:13pt; '>" + " : Since " + whendsad.Substring(0, 42) + "</td></tr>");
                    if ((whendsad.Trim()).Substring(42).Length > 0)
                    {
                        //sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp;&nbsp;</td><td style='font-size:13pt;'>&nbsp;&nbsp;" + whendsad.Substring(40) + "</td></tr>");
                        sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp;&nbsp;                         </td><td style='font-size:13pt; '>" + "         " + whendsad.Substring(42) + "</td></tr>");
                    }
                }
                else
                {
                    sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp;&nbsp;  when? (Figures & Words)</td><td style='font-size:13pt; '>" + " : Since " + Convert.ToString(dt.Rows[0]["when"]).First().ToString().ToUpper() + Convert.ToString(dt.Rows[0]["when"]).Substring(1) + "</td></tr>");
                }
                


                //sb.Append("<tr><td style='font-size:13pt;font-weight: bold;line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp;&nbsp;&nbsp;4. Whether the Student belongs</td><td style='font-size:13pt;font-weight: bold; '>" + " : " + Convert.ToString(dt.Rows[0]["Caste"]) + "</td></tr>");
                //sb.Append("<tr><td style='font-size:13pt;font-weight: bold;line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp;&emsp; &nbsp;to Schedule Caste</td></tr>");

                //sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp; 20. Reason of Leaving School</td><td style='font-size:13pt;; '>" + " : " + Convert.ToString(dt.Rows[0]["Reason"]).First().ToString().ToUpper() + Convert.ToString(dt.Rows[0]["Reason"]).Substring(1) + "</td></tr>");
                //sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp; 21. Remarks</td><td style='font-size:13pt; '>" + " : " + Convert.ToString(dt.Rows[0]["Remark"]).First().ToString().ToUpper() + Convert.ToString(dt.Rows[0]["Remark"]).Substring(1) + "</td></tr>");


                sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp;  Reason for Leaving School</td><td style='font-size:13pt;; '>" + " : " + dt.Rows[0]["Reason"].ToString() + "</td></tr>");
                sb.Append("<tr><td style='font-size:13pt;line-height: 25px; width:310px;' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;&nbsp;&nbsp;  Remarks</td><td style='font-size:13pt; '>" + " : " + dt.Rows[0]["Remark"].ToString() + "</td></tr>");

                sb.Append("<tr><td style='font-family:Arial;' colspan='3'>&emsp;&emsp;&emsp;&ensp;&ensp;&ensp;&nbsp;&nbsp;______________________________________________________________________________</td></tr>");
                sb.Append("</Table>");

                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:Times New Roman; width:100%;background:white; margin:0px auto;'>");
                //sb.Append("<tr><td style='height:10px;' colspan='3'></td></tr>");
                sb.Append("<tr><td style='font-size:12pt;' colspan='0'>&emsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Certified that the above information is in accordance with the School General Register.</td></tr>");
                //sb.Append("<td>&emsp;</td>");
                sb.Append("<tr><td style='font-size:14pt;line-height: 25px; width:310px;' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Date&nbsp;&nbsp;:&nbsp;&nbsp;" + HttpContext.Current.Session["sesssionlastDate"] + "</td></tr>");
                sb.Append("<tr><td colspan=3>&nbsp;</td></tr>");
                // sb.Append("<tr><td colspan=3>&nbsp;</td></tr>");
                //sb.Append("<tr><td colspan=3>&nbsp;</td></tr>");

                //sb.Append("<tr><td colspan=3>&nbsp;</td></tr>");
                //sb.Append("<tr><td colspan=3>&nbsp;</td></tr>");
                //sb.Append("<tr><td colspan=3>&nbsp;</td></tr>");

                //sb.Append("<tr><td style='font-size:14pt; font-family:Arial; line-height: 25px; width:310px;' colspan='0'>&emsp;&emsp;&emsp;&nbsp;&nbsp;____________&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;__________&emsp;&emsp;&nbsp;  &emsp;&emsp;&emsp;&emsp; ___________<br/></td></tr>");   

                string moti = string.Format(@" https://barcode.tec-it.com/barcode.ashx?data=School+Name%3A{0}%0AAcadmic+Year%3A{1}%0AStudent+Name%3A+{2}%0AStudent+Code%3A+{3}%0ALC+No%3A+{4}%0ADate%3A+{5}&code=QRCode&translate-esc=true&imagetype=Png&dmsize=Default&eclevel=L", dtmain.Rows[0]["CompanyName"], dtmain.Rows[0]["acadmicyear"], (bb + " "+ aa), dt.Rows[0]["studentcode"], dt.Rows[0]["refno"], HttpContext.Current.Session["sesssionlastDate"]);

                //string moti = string.Format(@" https://barcode.tec-it.com/barcode.ashx?data=Name%3A{1}%0AStudent+Code%3A{0}%0AGR+Number%3A+{2}%0ALC+Sr.No%3A+{3}&code=QRCode&translate-esc=true&imagetype=Png&dmsize=Default&eclevel=L", dt.Rows[0]["studentcode"], dt.Rows[0]["Name"], dt.Rows[0]["grno"], dt.Rows[0]["refno"]);                              
                //sb.Append("<tr><td style='font-size:14pt;line-height: 25px; width:310px;' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<img style='width:87px;height:75px;margin-bottom: -15px' src=\"" + moti + "\"/>&nbsp;&nbsp;&nbsp;&emsp;&emsp;Class Teacher&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;Clerk&emsp;&emsp;&emsp;&nbsp;&emsp;&nbsp;&emsp;Headmistress</td></tr>");
                sb.Append("<tr><td style='font-size:14pt;line-height: 25px; width:310px;' colspan='0'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<img style='width:87px;height:75px;margin-bottom: -15px' src=\"" + moti + "\"/>&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;Clerk&emsp;&emsp;&emsp;&nbsp;&emsp;&nbsp;&emsp;Headmistress</td></tr>");
                sb.Append("<tr><td style='font-family:Arial;' colspan='3'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;______________________________________________________________________________</td></tr>");
                //    sb.Append("<div>");
                sb.Append("<tr><td>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;N.B.: &nbsp;&nbsp; Legal action will be taken for any changes made in the Leaving Certificate. <br/> </td></tr>");
               // sb.Append("<tr><td>&emsp;&emsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;2)&nbsp;&nbsp;ALL entries should be in manuscript and not type written. </td></tr>");
              //  sb.Append("<tr><td>&emsp;&emsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;3)&nbsp;&nbsp;Accelerated promotion earned by the pupil during her school career should be specified in the <br/>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;  Remarks cc indicating the standard,year and the accelerated promotion was given.  </td></tr>");
               // sb.Append("<tr><td>&emsp;&emsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;4)&nbsp;&nbsp;No change in entries in this certificate shall be made except by the authority issuing it and any <br/>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;infringement in this is liable to involve the imposition of penalty such as rustication.  </td></tr>");
                sb.Append("</div>");
                //    sb.Append("</Table>");
                //sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white; margin:0px auto;'>");
                //sb.Append("<tr><td style='font-size:17pt;font-weight: bold;line-height: 30px; ' colspan='3'>&emsp;&emsp;&emsp; &emsp;&emsp;&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp; &emsp;&emsp; &emsp;&emsp;&emsp;&emsp; Your's Faithfully,</td></tr>");
                //sb.Append("<tr><td style='width:189px; font-size:17pt; font-weight: bold;line-height: 30px;' colspan='5'>&emsp; &emsp;&emsp;&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp; &emsp;&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;Guardian / Parent's <br /><br /></td></tr>");
                //sb.Append("<tr><td style='font-size:17pt;font-weight: bold; ' colspan='3'>&emsp;&emsp;&emsp;Principal</td></tr>");

                sb.Append("</Table>");
                sb.Append("</div>");
                if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
                    Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));

                FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls");
                FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html");
                if (ff.Exists)
                    ff.Delete();
                if (ff1.Exists)
                    ff1.Delete();

                //StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls", false);
                StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
                StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
                sw.WriteLine(sb);
                sw.Close();

                sw1.WriteLine(sb);
                sw1.Close();
                sb = null;
            }
        }
        catch (Exception d)
        {

        }
    }
    public static void CreateWordFile(DataTable dt, string strNo, List<string> ilist)
    {
        OperationClass operation = new OperationClass();
        try
        {

            StringBuilder strmomreport = new StringBuilder();
            string path = HttpContext.Current.Server.MapPath("../Images/Picture3.png");
            string dataLogo = "";
            using (FileStream fs = new FileStream(path, FileMode.Open))
            {
                byte[] byt = new byte[fs.Length];
                fs.Read(byt, 0, (int)fs.Length);
                dataLogo = HexEncoding.ToString(byt);
            }

            strmomreport.Append(@"{\rtf1");
            strmomreport.Append(@"{\fonttbl{\fswiss Verdana;}}{\colortbl;\red0\green0\blue0;\red0\green0\blue255;");
            strmomreport.Append(@"\red0\green255\blue255;\red0\green255\blue0;");
            strmomreport.Append(@"\red255\green0\blue255;\red255\green0\blue0;");
            strmomreport.Append(@"\red255\green255\blue0;\red255\green255\blue255;}");
            strmomreport.Append(@"{\info{\title Sample RTF Document}{\author Microsoft Developer Support}}");

            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            strmomreport.Append(@"{\pict\wmetafile8\picw170\pich60\picscalex60\picscaley40\picwgoal1979\pichgoal2399 " + dataLogo + @" }\tab");
            strmomreport.Append(@"\fs28  \b " + SchoolName.ToUpper() + @"\b0 \cf0\qj");
            string Address = operation.ExecuteScalar4Command("select upper(address) from tblcompanymaster where Isselected=1");
            var strs = Address.Split(','); string a = "", b = "", cc = "";
            for (int i = 0; i < strs.Length; i++)
            {
                if (i > 2)
                    b = b + " " + strs[i];
                else if (i < 3)
                    a = a + " " + strs[i] + ",";
            }

            strmomreport.Append(@"\par \fs20 \b " + a + @"\b0 \cf0\qc");
            strmomreport.Append(@"\par \fs20 \b " + b + @"\b0 \cf0\qc");
            strmomreport.Append(@"\par \fs20 \b _________________________________________________________________\cf0\ql");
            strmomreport.Append(@"\par");
            string SendDate = String.Format(" {0:dd/MM/yyyy}", DateTime.Now);
            if (ilist[7] == "1")
                strmomreport.Append(@"\par");
            else
                strmomreport.Append(@"\par\fs22 \b Duplicate \b0\cf0\qr ");
            strmomreport.Append(@"\par\fs26\ul \b LEAVING CERTIFICATE \b0 \ul0\cf0\qc");
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par \fs20 \b \tab [No change in any entry in this certificate shall be made except by  the \b0 \cf0\ql");
            strmomreport.Append(@"\par \fs20 \b \tab authority issuing it and if any infringement in this is liable to invoice the \b0 \cf0\ql");
            strmomreport.Append(@"\par \fs20 \b \tab imposition of a penalty such as that of rustication.] \b0 \cf0\ql");
            strmomreport.Append(@"\par");
            strmomreport.Append("");
            strNo = strNo.Length == 1 ? "0" + strNo : strNo;
            strmomreport.Append(@"\par \fs24\tab General Register No: " + Convert.ToString(dt.Rows[0]["Gr_number"]).Trim().PadLeft(4, '0') + @"\tab\tab\tab Leaving Certificate No. " + strNo + @"\cf0\ql");
            strmomreport.Append(@"\par\fs24\tab________________________________________________________\b0 \cf0\ql");
            strmomreport.Append(@"\par");
            string MrMrs = Convert.ToString(dt.Rows[0]["gender"]).Trim().ToLower() == "male" ? "Kumar" : "Kumari";
            string cast = Convert.ToString(dt.Rows[0]["Caste"]).ToUpper() == "NULL" ? "" : Convert.ToString(dt.Rows[0]["Caste"]) == null ? "" : Convert.ToString(dt.Rows[0]["Caste"]);
            strmomreport.Append(@"\par \fs24\tab 1.  Name of Pupil (in full)        : " + Convert.ToString(dt.Rows[0]["Name"]).Trim() + @" \cf0\ql");
            strmomreport.Append(@"\par \fs24\tab     Father's Name                  : Mr." + Convert.ToString(dt.Rows[0]["Father_Name"]).Trim() + @"\cf0\ql");
            strmomreport.Append(@"\par \fs24\tab     Mother's Name                  : Mrs." + Convert.ToString(dt.Rows[0]["Mother_Name"]).Trim() + @"\cf0\ql");
            strmomreport.Append(@"\par \fs24\tab 2.  Caste & Sub-Caste (Only in     : " + Convert.ToString(cast).Trim() + @"\cf0\ql");
            strmomreport.Append(@"\par \fs24\tab     the Case of BC, SC/ST Pupil)\cf0\ql");
            strmomreport.Append(@"\par \fs24\tab 3.  Nationality                    : Indian \cf0\ql");
            strmomreport.Append(@"\par \fs24\tab 4.  Place of Birth                 : " + Convert.ToString(dt.Rows[0]["Birth_Place"]).Trim() + @"\cf0\ql");
            strmomreport.Append(@"\par \fs24\tab 5.  Date of Birth,Month & Year     : " + Convert.ToString(dt.Rows[0]["date"]).Trim() + @"\cf0\ql");
            strmomreport.Append(@"\par \fs24\tab     according to the Christian     : " + "" + @"\cf0\ql");
            strmomreport.Append(@"\par \fs24\tab     both in words & figures\cf0\ql");
            strmomreport.Append(@"\par \fs24\tab 6.  Last School / College attended : " + ilist[3] + @" \cf0\ql");
            strmomreport.Append(@"\par \fs24\tab 7.  (a)Date of Admission           : " + Convert.ToString(dt.Rows[0]["admissiondate"]).Trim() + @" \cf0\ql");
            strmomreport.Append(@"\par \fs24\tab     (b)Class to which admitted     : " + Convert.ToString(dt.Rows[0]["class"]).Trim() + @" \cf0\ql");
            strmomreport.Append(@"\par \fs24\tab 8.  Progress                       : " + ilist[4].ToUpper() + @" \cf0\ql");
            strmomreport.Append(@"\par \fs24\tab 8.  Conduct                        : " + ilist[5].ToUpper() + @" \cf0\ql");
            strmomreport.Append(@"\par \fs24\tab 8.  Standard in which studying     : " + Convert.ToString(dt.Rows[0]["class"]).Trim() + @" \cf0\ql");
            strmomreport.Append(@"\par \fs24\tab     and since when                 : " + Convert.ToString(dt.Rows[0]["admissiondate"]).Trim() + @" \cf0\ql");
            strmomreport.Append(@"\par \fs24\tab 9.  Date of Leaving                : " + ilist[3] + @" \cf0\ql");
            strmomreport.Append(@"\par \fs24\tab 10. Reason of Leaving              : " + ilist[6].ToUpper() + @" \cf0\ql");
            strmomreport.Append(@"\par \fs24\tab 11. Remarks                        : " + ' ' + @" \cf0\ql");
            strmomreport.Append(@"\par\fs24\tab________________________________________________________\b0 \cf0\ql");

            strmomreport.Append(@"\par \fs19\tab Certified that the above information is in accordance with the College General Register.\cf0\ql");
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par \fs24\tab Office Assistant\tab:\cf0\ql");
            strmomreport.Append(@"\par \fs24\tab Checked By\tab:\cf0\ql");
            strmomreport.Append(@"\par \fs24\tab Date:\cf0\ql");

            strmomreport.Append(@"\par");

            strmomreport.Append(@"\par \fs26 \b Principle \b0 \cf0\qr");

            strmomreport.Append("}");

            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/LeavingCertificate.doc"), false))
            {
                sw.Write(strmomreport);
                sw.Close();
                strmomreport = null;
            }
        }
        catch (Exception)
        {
        }
    }

    [WebMethod]
    public static string GetDateinWords(string Dates)
    {

        OperationClass opration = new OperationClass();
        string words = "";
        try
        {
            Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
            DateTime dt4 = DateTime.Parse(Dates);
            words = DateToText(dt4, true);
        }
        catch (Exception ex)
        {
        }
        return words;
    }

    public static string DateToText(DateTime dt, bool isUK)
    {
        string[] ordinals =
        {
           "First","Second","Third","Fourth","Fifth","Sixth","Seventh","Eighth","Ninth","Ten","Eleventh","Twelfth","Thirteenth","Fourteenth","Fifteenth",
           "Sixteenth","Seventeenth","Eighteenth","Nineteenth","Twentieth","Twenty First","Twenty Second","Twenty Third","Twenty Fourth", 
           "Twenty Fifth","Twenty Sixth","Twenty Seventh","Twenty Eighth","Twenty Ninth","Thirtieth","Thirty First"
        };
        int day = dt.Day;
        int month = dt.Month;
        int year = (dt.Year);
        DateTime dtm = new DateTime(1, month, 1);
        string date;
        if (isUK)
        {
            date = ordinals[day - 1] + " " + dtm.ToString("MMMM") + " " + NumberToText(year, true);
        }
        else
        {
            date = dtm.ToString("MMMM") + " " + ordinals[day - 1] + " " + NumberToText(year, false);
        }

        return date;
    }

    public static string DateToTextt(DateTime dt, bool isUK)
    {
        string[] ordinals =
        {
           "First","Second","Third","Fourth","Fifth","Sixth","Seventh","Eighth","Ninth","Ten","Eleventh","Twelfth","Thirteenth","Fourteenth","Fifteenth",
           "Sixteenth","Seventeenth","Eighteenth","Nineteenth","Twentieth","Twenty First","Twenty Second","Twenty Third","Twenty Fourth", 
           "Twenty Fifth","Twenty Sixth","Twenty Seventh","Twenty Eighth","Twenty Ninth","Thirtieth","Thirty First"
        };
        int day = dt.Day;
        int month = dt.Month;
      
        //int year = (dt.Year) - 1;
        int year = (dt.Year);
        DateTime dtm = new DateTime(1, month, 1);
        string date;
        if (isUK)
        {
            //date = ordinals[day - 1] + " " + dtm.ToString("MMMM") + " " + NumberToText(year, true);
            date =  dtm.ToString("MMMM") + " " + NumberToText(year, true);
        }
        else
        {
            date = dtm.ToString("MMMM") + " " + ordinals[day - 1] + " " + NumberToText(year, false);
        }

        return date;
    }

    public static string NumberToText(int number, bool isUK)
    {
        if (number == 0) return "Zero";
        string and = isUK ? "and " : ""; // deals with UK or US numbering
        if (number == -2147483648) return "Minus Two Billion One Hundred " + and +
        "Forty Seven Million Four Hundred " + and + "Eighty Three Thousand " +
        "Six Hundred " + and + "Forty Eight";
        int[] num = new int[4];
        int first = 0;
        int u, h, t;
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        if (number < 0)
        {
            sb.Append("Minus ");
            number = -number;
        }
        string[] words0 = { "", "One ", "Two ", "Three ", "Four ", "Five ", "Six ", "Seven ", "Eight ", "Nine" };
        string[] words1 = { "Ten", "Eleven ", "Twelve ", "Thirteen ", "Fourteen ", "Fifteen ", "Sixteen ", "Seventeen ", "Eighteen ", "Nineteen " };
        string[] words2 = { "Twenty ", "Thirty ", "Forty ", "Fifty ", "Sixty ", "Seventy ", "Eighty ", "Ninety " };
        string[] words3 = { "Thousand ", "Million ", "Billion " };
        num[0] = number % 1000;           // units
        num[1] = number / 1000;
        num[2] = number / 1000000;
        num[1] = num[1] - 1000 * num[2];  // thousands
        num[3] = number / 1000000000;     // billions
        num[2] = num[2] - 1000 * num[3];  // millions
        for (int i = 3; i > 0; i--)
        {
            if (num[i] != 0)
            {
                first = i;
                break;
            }
        }
        for (int i = first; i >= 0; i--)
        {
            if (num[i] == 0) continue;
            u = num[i] % 10;              // ones
            t = num[i] / 10;
            h = num[i] / 100;             // hundreds
            t = t - 10 * h;               // tens
            if (h > 0) sb.Append(words0[h] + "Hundred ");
            if (u > 0 || t > 0)
            {
                if (h > 0 || i < first) sb.Append(and);
                if (t == 0)
                    sb.Append(words0[u]);
                else if (t == 1)
                    sb.Append(words1[u]);
                else
                    sb.Append(words2[t - 2] + words0[u]);
            }
            if (i != 0) sb.Append(words3[i - 1]);
        }
        return sb.ToString().TrimEnd();
    }

    public static string NumberToTextt(int number, bool isUK)
    {
        if (number == 0) return "Zero";
        string and = isUK ? "and " : ""; // deals with UK or US numbering
        if (number == -2147483648) return "Minus Two Billion One Hundred " + and +
        "Forty Seven Million Four Hundred " + and + "Eighty Three Thousand " +
        "Six Hundred " + and + "Forty Eight";
        int[] num = new int[4];
        int first = 0;
        int u, h, t;
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        if (number < 0)
        {
            sb.Append("Minus ");
            number = -number;
        }
        string[] words0 = { "", "First ", "Second ", "Third ", "Fourth ", "Fifth ", "Sixth ", "Seventh ", "Eighth ", "Ninth " };
        string[] words1 = { "Tenth", "Eleven ", "Twelve ", "Thirteen ", "Fourteen ", "Fifteen ", "Sixteen ", "Seventeen ", "Eighteen ", "Nineteen " };
        string[] words2 = { "Twenty ", "Thirty ", "Forty ", "Fifty ", "Sixty ", "Seventy ", "Eighty ", "Ninety " };
        string[] words3 = { "Thousand ", "Million ", "Billion " };
        num[0] = number % 1000;           // units
        num[1] = number / 1000;
        num[2] = number / 1000000;
        num[1] = num[1] - 1000 * num[2];  // thousands
        num[3] = number / 1000000000;     // billions
        num[2] = num[2] - 1000 * num[3];  // millions
        for (int i = 3; i > 0; i--)
        {
            if (num[i] != 0)
            {
                first = i;
                break;
            }
        }
        for (int i = first; i >= 0; i--)
        {
            if (num[i] == 0) continue;
            u = num[i] % 10;              // ones
            t = num[i] / 10;
            h = num[i] / 100;             // hundreds
            t = t - 10 * h;               // tens
            if (h > 0) sb.Append(words0[h] + "Hundred ");
            if (u > 0 || t > 0)
            {
                if (h > 0 || i < first) sb.Append(and);
                if (t == 0)
                    sb.Append(words0[u]);
                else if (t == 1)
                    sb.Append(words1[u]);
                else
                    sb.Append(words2[t - 2] + words0[u]);
            }
            if (i != 0) sb.Append(words3[i - 1]);
        }
        return sb.ToString().TrimEnd();
    }


    private static Dictionary<char, int> RomanMap = new Dictionary<char, int>()
    {
        {'I', 1},
        {'m', 2},
        {'X', 10},
        {'V', 5},
        {'C', 100},
        {'D', 500},
        {'M', 1000}
    };


    public static int RomanToInteger(string roman)
    {
        int number = 0;
        for (int i = 0; i < roman.Length; i++)
        {
            if (i + 1 < roman.Length && RomanMap[roman[i]] < RomanMap[roman[i + 1]])
            {
                number -= RomanMap[roman[i]];
            }
            else
            {
                number += RomanMap[roman[i]];
            }
        }
        return number;
    }
}
