using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Globalization;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.Net;
using System;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Web;
using System.Net.Mail;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Globalization;
using System.Text;
using System.Reflection;
//using Microsoft.Office.Interop.Word;
using PdfToImage;
using QRCoder;
using System.Drawing;
using System.Drawing.Imaging;

public partial class Entry_AdmissionEntry : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["UserName"] == null)
        //{

        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}
        //if (Session["Acadmicyear"] == null)
        //{
        //    Response.Redirect("~/Master/CompanyMaster.aspx", false);
        //    return;
        //}
        //HttpContext.Current.Session["UserName"] = Session["UserName"];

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
    public static string GetQRCode(string amount)
    {
        string upiId = "edusofterp@uco";
        string name = "EdusoftERP";
        return GenerateUPIQRCode(upiId, name, Convert.ToDecimal(amount), "~/Images/Picture3.png");
    }
    public static string GenerateUPIQRCode(string upiId, string name, decimal amount, string logoPath)
    {
        string upiUrl = string.Format(@"upi://pay?pa={0}&pn={1}&am={2}&cu=INR", upiId, name, amount);

        using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
        {
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(upiUrl, QRCodeGenerator.ECCLevel.Q);
            using (QRCode qrCode = new QRCode(qrCodeData))
            {
                // ✅ Resolve server path safely
                string physicalLogoPath = HttpContext.Current.Server.MapPath(logoPath);
                Bitmap logo = (Bitmap)System.Drawing.Image.FromFile(physicalLogoPath);
                Bitmap qrCodeImage = qrCode.GetGraphic(20, Color.Black, Color.White, logo, 25, 8, false);
                using (MemoryStream ms = new MemoryStream())
                {
                    qrCodeImage.Save(ms, ImageFormat.Png);
                    string base64 = Convert.ToBase64String(ms.ToArray());
                    return string.Format(@"data:image/png;base64,{0}", base64);

                }
            }
        }
    }
    [WebMethod]
    public static string GetLastFormNumberold()
    {
        string lastFormNo = "0";
        try
        {
            OperationClass op = new OperationClass();
            object result = op.ExecuteScalar4Command(string.Format(@"select cast(isnull(max(try_cast(form_number as int)), 0) + 1 as varchar(50)) as NextFormNumber from tbladmissionfeemaster"));
            if (result != null)lastFormNo = result.ToString();           
        }
        catch (Exception)
        {
            lastFormNo = "Error";
        }
        return lastFormNo;
    }

    [WebMethod]
    public static string GetLastFormNumber()
    {
        string formNumber = "0";
        try
        {
            OperationClass op = new OperationClass();
            if (HttpContext.Current.Session["Year"] == null)
                return "unable to generate form number at the moment. please try again later.";
            string queryyear = string.Format(@"select acadmicyear from tblcompanymaster where companycode = {0}",HttpContext.Current.Session["Year"]);
            DataTable dtYear = op.GetTable4Command(queryyear);
            if (dtYear.Rows.Count == 0)
                return "unable to generate form number at the moment. please try again later.";
            object acadYearObj = dtYear.Rows[0]["acadmicyear"];
            if (acadYearObj == null)
                return "unable to generate form number at the moment. please try again later.";
            string acadYear = acadYearObj.ToString();
            string prefix = acadYear.Split('-')[0];
            string querymax = string.Format(@"select max(try_cast(form_number as bigint)) from tbladmissionfeemaster where form_number like '{0}%'", prefix);
            object result = op.ExecuteScalar4Command(querymax);
            long nextNumber;
            if (result != null && result.ToString() != "")
            {
                string maxStr = result.ToString();

                if (maxStr.StartsWith(prefix))
                {
                    string suffix = maxStr.Substring(prefix.Length);
                    if (string.IsNullOrEmpty(suffix))
                    {
                        nextNumber = Convert.ToInt64(prefix + "01");
                    }
                    else
                    {
                        int suffixLength = suffix.Length;
                        long nextSuffix = Convert.ToInt64(suffix) + 1;
                        string newSuffix = nextSuffix.ToString().PadLeft(suffixLength, '0');
                        string generated = prefix + newSuffix;
                        nextNumber = Convert.ToInt64(generated);
                    }
                }
                else
                {
                    nextNumber = Convert.ToInt64(prefix + "01");
                }
            }
            else
            {
                nextNumber = Convert.ToInt64(prefix + "01");
            }
            while (true)
            {
                string checkquery = string.Format(@"select count(1) from tbladmissionfeemaster where form_number = '{0}'", nextNumber);
                int exists = Convert.ToInt32(op.ExecuteScalar4Command(checkquery));
                if (exists == 0)
                {
                    formNumber = nextNumber.ToString();
                    break;
                }
                nextNumber++;
            }
        }
        catch (Exception)
        {
            formNumber = "unable to generate form number at the moment. please try again later.";
        }

        return formNumber;
    }
    [WebMethod]
    public static string getsee()
    {
        string jaishreeram = "", paymodename = "";
        DataTable dtmoti = null;
        OperationClass moti = new OperationClass();
        try
        {

            dtmoti = (DataTable)HttpContext.Current.Session["moti"];
            if (dtmoti != null)
            {
                if (Convert.ToString(dtmoti.Rows[0]["paymentmode"]) == "1")
                {
                    if (Convert.ToString(dtmoti.Rows[0]["Isdiscount"]).ToLower() == "true" || dtmoti.Rows[0]["Isdiscount"] == "1")
                    {
                        paymodename = "THIS STUDENT IS RTE STUDENT";
                    }
                    else
                        paymodename = "CASH";
                }
                else if (Convert.ToString(dtmoti.Rows[0]["paymentmode"]) == "2")
                {
                    // paymodename="CHEQUE/";                  
                    paymodename += "Cheque No:" + Convert.ToString(dtmoti.Rows[0]["cno"]) + " of " + Convert.ToString(dtmoti.Rows[0]["bank"] == DBNull.Value ? "" : dtmoti.Rows[0]["bank"] == "Select" ? "" : dtmoti.Rows[0]["bank"]).ToUpper();
                    // Convert.ToString(dt.Rows[0]["Branch"]).ToUpper();                  
                }
                else if (Convert.ToString(dtmoti.Rows[0]["paymentmode"]) == "4")
                {
                    // paymodename = "DD/";
                    paymodename += "DD No." + Convert.ToString(dtmoti.Rows[0]["cno"]) + " of " + Convert.ToString(dtmoti.Rows[0]["bank"] == DBNull.Value ? "" : dtmoti.Rows[0]["bank"] == "Select" ? "" : dtmoti.Rows[0]["bank"]).ToUpper();
                    // Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() ;                  
                }
                else if (Convert.ToString(dtmoti.Rows[0]["paymentmode"]) == "3")
                {
                    paymodename = "ONLINE/";
                    paymodename += "Reference No." + Convert.ToString(dtmoti.Rows[0]["cno"]) + " of " + Convert.ToString(dtmoti.Rows[0]["bank"] == DBNull.Value ? "" : dtmoti.Rows[0]["bank"] == "Select" ? "" : dtmoti.Rows[0]["bank"]).ToUpper();
                    // Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() ;
                }

                else if (Convert.ToString(dtmoti.Rows[0]["paymentmode"]) == "5")
                {

                    paymodename = "UPI ";
                    paymodename = Convert.ToString(dtmoti.Rows[0]["cno"]) + " of " + Convert.ToString(dtmoti.Rows[0]["bank"] == DBNull.Value ? "" : dtmoti.Rows[0]["bank"] == "Select" ? "" : dtmoti.Rows[0]["bank"]).ToUpper();
                    //Convert.ToString(dt.Rows[0]["bank"]).ToUpper();
                }
                DataTable kgnl = moti.GetTable4Command(string.Format(@"select Contact_no from tbladmissionfeemaster where upper(Applicant_type)='{0}' and Acadmic_Year='{1}' and Receipt_No={2}", Convert.ToString(dtmoti.Rows[0]["code"]), Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(dtmoti.Rows[0]["receiptno"])));
                string motoparents = "Dear Parents\n, Your Admission has been done in academic year " + HttpContext.Current.Session["acadmicyear"] + " in standard " + dtmoti.Rows[0]["Class"] + ".\n You have paid the amount Rs-" + dtmoti.Rows[0]["PaidFee"] + " by " + paymodename + " with the receipt no:" + dtmoti.Rows[0]["receiptno"] + ", For: " + dtmoti.Rows[0]["Name"] + "\n Regards," + Convert.ToString(HttpContext.Current.Session["Sname"]).ToUpper() + "";
                string motiwhatsappno = Convert.ToString(kgnl.Rows[0]["contact_no"] == DBNull.Value ? "" : kgnl.Rows[0]["contact_no"]);
                string motino = motiwhatsappno;
                motino = Regex.Replace(motino, @"\r\n", @"%0A");
                motino = Regex.Replace(motino, @" ", @"");
                if (motino.Length <= 0)
                {
                    motino = "+91" + motino;
                }
                motino = motino.Replace(" ", "");
                string babuapi = ConfigurationManager.AppSettings["sona"].ToString();
                jaishreeram = (babuapi + motino + "&text=" + motoparents + "&source=&data=&app_absent&target=_blank");
            }

        }

        catch (Exception sanku)
        {
            Console.WriteLine("\nMessage ---\n{0}", sanku.Message);
        }
        return jaishreeram;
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
            {
                //selectstatment = string.Format(@"select Student_Code,SurName,Name,Father_Name,Gr_Number,Form_Number from tblstudentmaster a where (rtrim(ltrim(lower(a.surname))) like '%{0}%' or rtrim(ltrim(a.student_code)) like '%{0}%' or  rtrim(ltrim(a.name)) like '%{0}%') and student_code in(select convert(int,applicant_type) from tbladmissionfeemaster where lower(applicant_type)!='new') order by a.surname", surname, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                selectstatment = string.Format(@"select distinct Student_Code,a.SurName,a.Name,a.Father_Name,b.Gr_Number,b.Form_Number,Batch_Code,Class_name,Division,imagepath from tblstudentmaster a, tbladmissionfeemaster b where (rtrim(ltrim(lower(a.surname))) like '%{0}%' or rtrim(ltrim(a.student_code)) like '%{0}%' or  rtrim(ltrim(a.name)) like '%{0}%')  and convert(varchar,a.Student_Code)=b.Applicant_type and convert(varchar,student_code) in(select applicant_type from tbladmissionfeemaster where lower(applicant_type)!='new') order by a.surname", surname, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            }
            else if (isCondition == 2)
            {
                selectstatment = string.Format(@"select distinct Applicant_Type Student_Code, a.SurName,a.Name,a.Father_Name,batchCode,a.Gr_Number,Batch_for,a.roll_number,Balance_fee,convert(varchar,Due_Date,103) Due_Date,c.batch_id from tblbatchmaster c, tbladmissionfeemaster a where a.batch_id=c.batch_id and a.acadmic_year={0} and lower(applicant_type)!='new' and lower(a.surname) like '%{1}%' or lower(a.gr_number) like '%{1}%' order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 3)
            {
                selectstatment = string.Format(@"select Student_Code,SurName,Name,Father_Name,Gr_Number,roll_number,Self_Moblie_Number,Father_Mobile_number,Mother_Mobile_Number from tblstudentmaster a where lower(surname) like '%{0}%' order by student_code", surname);
            }
            else if (isCondition == 4)
            {
                selectstatment = string.Format(@"select distinct Applicant_Type Student_Code, a.SurName,a.Name,a.Father_Name,
batch_Code,a.Gr_Number,class_name,a.roll_number,Balance_fee from tblbatchmaster c, tbladmissionfeemaster a where (ltrim(rtrim(a.class_name)))=(ltrim(rtrim(c.batch_for))) and 
upper(ltrim(rtrim(a.batch_code)))=upper(ltrim(rtrim(c.batchcode))) and a.acadmic_year={0}  and lower(applicant_type)!='new' and isnull(a.iscancelled,0)=0
and  lower(a.applicant_type) like '%{1}%' or lower(a.surname) like '%{1}%'  order by Applicant_Type", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 7)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, a.SurName,a.Name,a.Father_Name,batchCode,a.batch_id from tbladmissionfeemaster a,tblbatchmaster c where a.batch_id=c.batch_id and a.acadmic_year={0} and (lower(surname) like '%{1}%' or lower(a.gr_number like '%{1}%') order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 8)
            {
                selectstatment = string.Format(@"select distinct Applicant_type, a.SurName,a.Name,a.Father_Name,batchCode,
a.batch_id,Batch_for from tbladmissionfeemaster a,tblbatchmaster c where a.batch_id=c.batch_id and a.acadmic_year={0} and 
rtrim(ltrim(lower(a.applicant_type)))!='new' and (lower(a.surname) like '%{1}%' or lower(a.gr_number like '%{1}%') order by
batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 9)
            {
                selectstatment = string.Format(@"select distinct Student_Code,a.SurName,a.Name,a.Father_Name,b.Gr_Number,b.roll_number,Class,
batchCode from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c,tblclassmaster d where b.batch_id=c.batch_id and 
convert(varchar,student_code)=applicant_type and (rtrim(ltrim(lower(a.surname))) like '%{0}%' or rtrim(ltrim(b.gr_number)) 
like '%{0}%') and Ispassed =1  and b.acadmic_year=({1}-1)  and b.class_id=d.class_id and isnull(iscancelled,0)=0 
order by a.surname,a.name", surname, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            }
            else if (isCondition == 10)
                selectstatment = string.Format(@"select distinct Student_Code,a.SurName,a.Name,a.Father_Name,b.Gr_Number,
b.roll_number,b.Class_name,b.batch_Code,division,b.acadmic_year from tblstudentmaster a,
tbladmissionfeemaster b,tblbatchmaster c where convert(varchar,b.batch_code) 
=convert(varchar,c.batchcode)  and convert(varchar,student_code)=applicant_type and 
(rtrim(ltrim(lower(a.surname))) like '%{0}%' or rtrim(ltrim(b.Applicant_type)) like '%{0}%' or rtrim(ltrim(b.gr_number)) like '%{0}%') and (b.acadmic_year={1} OR 
b.acadmic_year={1}-1) and isnull(iscancelled,0)=0 order by b.acadmic_year desc", surname, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            else if (isCondition == 11)
            {
                selectstatment = string.Format(@"select distinct a.Receipt_no, b.SurName,b.Name,b.Father_Name,a.class_id,a.dance_fee,
a.batch_code,a.division,b.no_month_fees,a.applicant_no,a.Roll_number from tblfeemaster a,tbladmissionfeemaster b,tblbatchmaster c where a.acadmic_year={0} and
convert(varchar,a.batch_code) =convert(varchar,c.batchcode)  and
a.receipt_no!=b.receipt_no and a.class_id=b.class_name and a.applicant_no=b.applicant_type and a.receipt_no='{1}' and fee_type=10 and b.applicant_type !='NEW' 
order by a.Receipt_no, b.SurName,b.Name,b.Father_Name,a.class_id,a.dance_fee,a.batch_code", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 12)
            {
                selectstatment = string.Format(@"select distinct a.Receipt_no,class_Name, b.SurName,b.Name,b.Father_Name,batchCode,a.batch_code from tblfeemaster a,tbladmissionfeemaster b,
tblbatchmaster c where convert(varchar,a.batch_code) 
=convert(varchar,c.batchcode)  and b.applicant_type=a.applicant_no and a.roll_number=b.roll_number and a.acadmic_year={0} and (a.receipt_no='{1}' or 
rtrim(ltrim(a.gr_number)) like '%{1}%') and fee_type=3 and b.applicant_type !='new' order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 13)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, a.SurName,a.Name,a.Father_Name,batchCode,a.batch_id 
from tblfeemaster a,tblbatchmaster c where a.batch_id=c.batch_id and a.acadmic_year={0} and (rtrim(ltrim(lower(a.surname))) 
like '%{1}%' or rtrim(ltrim(a.gr_number)) like '%{1}%') and fee_type=4 order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else

                if (isCondition == 14)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, a.SurName,a.Name,a.Father_Name,batchCode from tbladmissionfeemaster a,tblbatchmaster c where convert(varchar,a.batch_code)=convert(varchar,c.batchcode)  and a.acadmic_year={0} and (rtrim(ltrim(lower(a.surname))) 
 like '%{1}%' or rtrim(ltrim(a.gr_number)) like '%{1}%' or rtrim(ltrim(a.receipt_no)) like '%{1}%') and 
((lower(admission_type)!='new' or lower(admission_type)='new')) and isnull(iscancelled,0)=0 and a.acadmic_year=c.acadmic_year
order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 15)
            {
                //used in renew admission entry
                selectstatment = string.Format(@"select distinct Receipt_no, a.SurName,a.Name,a.Father_Name,batchCode,a.batch_id 
from tbladmissionfeemaster a,tblbatchmaster c where a.batch_id=c.batch_id and a.acadmic_year={0} and (rtrim(ltrim(lower(a.surname))) like '%{1}%' 
or rtrim(ltrim(a.gr_number)) like '%{1}%') and lower(admission_type)='rewnew' order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 16)
            {
                selectstatment = string.Format(@"select distinct Applicant_Type Student_Code, a.SurName,a.Name,a.Father_Name,
a.Gr_Number,Batch_for,a.roll_number,Balance_fee,convert(varchar,Due_Date,103) Due_Date,c.batchcode 
from tblbatchmaster c, tbladmissionfeemaster a 
where a.batch_code=c.batchcode and c.batch_for=a.class_name and isnull(a.iscancelled,0)=0 and a.acadmic_year={0} and lower(applicant_type)!='new' and (rtrim(ltrim(lower(a.surname))) like '%{1}%' or rtrim(ltrim(a.applicant_type)) like '%{1}%') order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 17)
            {
                selectstatment = string.Format(@"select distinct Applicant_Type Student_Code, a.SurName,a.Name,a.Father_Name,
batchCode,a.Gr_Number,Batch_for,a.roll_number,Balance_fee,convert(varchar,Due_Date,103) Due_Date,c.batch_id from
tblbatchmaster c, tbladmissionfeemaster a where a.batch_id=c.batch_id and a.acadmic_year={0}  and lower(applicant_type)!='new' 
and (rtrim(ltrim(lower(a.surname))) like '%{0}%' or rtrim(ltrim(a.gr_number)) like '%{1}%') and lower(admission_type)='renew'
order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 18)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, a.SurName,a.Name,a.Father_Name,batchCode,
a.batch_id from tblfeemaster a,tblbatchmaster c where a.batch_id=c.batch_id and a.acadmic_year={0} and (rtrim(ltrim(lower(a.surname))) like '{1}%' or 
rtrim(ltrim(a.gr_number)) like '%{1}%') and fee_type=5 order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 19)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, a.SurName,a.Name,a.Father_Name,batchCode,
a.batch_id from tblfeemaster a,tblbatchmaster c where a.batch_id=c.batch_id and a.acadmic_year={0} and (rtrim(ltrim(lower(a.surname))) like '%{1}%'
or rtrim(ltrim(a.gr_number)) like '%{1}%') and fee_type=6 order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 20)
            {
                selectstatment = string.Format(@"select distinct Applicant_Type Student_Code, a.SurName,a.Name,a.Father_Name,
batchCode,a.Gr_Number,Batch_for,a.roll_number,Balance_fee,convert(varchar,Due_Date,103) Due_Date,c.batch_id from 
tblbatchmaster c, tbladmissionfeemaster a where c.batchcode=a.batch_code and c.batch_for=a.class_name and a.acadmic_year={0}  and (rtrim(ltrim(lower(a.surname))) like '%{1}%' or rtrim(ltrim(a.gr_number)) like '%{1}%')  order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 21)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, a.SurName,a.Name,a.Father_Name,batchCode,
a.batch_id from tbladditionfee a,tblbatchmaster c where a.batch_id=c.batch_id and a.acadmic_year={0} and 
(rtrim(ltrim(lower(a.surname))) like '%{1}%' or rtrim(ltrim(a.gr_number)) like '%{1}%') order by a.SurName", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 22)
            {
                selectstatment = string.Format(@"select Student_Code,b.SurName,b.Name,b.Father_Name,b.Gr_Number,b.roll_number 
from tblstudentmaster a,tbladmissionfeemaster b where (rtrim(ltrim(lower(b.surname))) like '%{0}%' or rtrim(ltrim(b.gr_number)) like '%{0}%') and 
convert(varchar,student_code)= applicant_type and isnull(iscancelled,0)=1 and ispassed=1 order by b.surname,b.name", surname, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            }
            else if (isCondition == 23)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, a.SurName,a.Name,a.Father_Name,batchCode,
a.batch_id from tbladmissionfeemaster a,tblbatchmaster c where a.batch_id=c.batch_id and a.acadmic_year={0} and 
(rtrim(ltrim(lower(a.surname))) like '%{0}%' or rtrim(ltrim(a.gr_number)) like '%{0}%') and lower(admission_type)='new'order 
by roll_number asc", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 25)
            {
                selectstatment = string.Format(@"select distinct a.Receipt_no, b.SurName,b.Name,b.Father_Name,a.class_id,a.dance_fee,
a.batch_code,a.division,b.no_month_fees,a.applicant_no,a.Roll_number from tblfeemaster a,tbladmissionfeemaster b,tblbatchmaster c where a.acadmic_year={0} and
convert(varchar,a.batch_code) =convert(varchar,c.batchcode)  and
a.receipt_no!=b.receipt_no and a.class_id=b.class_name and a.applicant_no=b.applicant_type and a.receipt_no='{1}' and fee_type=9 and b.applicant_type !='NEW' 
order by a.Receipt_no, b.SurName,b.Name,b.Father_Name,a.class_id,a.dance_fee,a.batch_code", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 24)
                selectstatment = string.Format(@"select distinct Student_Code,a.SurName,a.Name,a.Father_Name,b.Gr_Number,b.roll_number,
Class_name,b.batch_code,division from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c where
convert(varchar,b.batch_code) =convert(varchar,c.batchcode)    and convert(varchar,student_code)=applicant_type and (rtrim(ltrim(lower(a.surname))) like '%{0}%' or 
rtrim(ltrim(lower(a.Name))) like '%{0}%' or rtrim(ltrim(a.student_code)) like '%{0}%')  and b.acadmic_year={1} and isnull(iscancelled,0)=0 and batch_for=class_name order by student_code", surname, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            else if (isCondition == 31)
                selectstatment = string.Format(@"select distinct Student_Code,a.SurName,a.Name,a.Father_Name,b.Gr_Number,b.roll_number,
Class_name,b.batch_code,division from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c where
convert(varchar,b.batch_code) =convert(varchar,c.batchcode)    and convert(varchar,student_code)=applicant_type and (rtrim(ltrim(lower(a.surname))) like '%{0}%' or 
rtrim(ltrim(lower(a.Name))) like '%{0}%' or rtrim(ltrim(a.student_code)) like '%{0}%')  and b.acadmic_year={1} and isnull(iscancelled,0)=1 and batch_for=class_name order by student_code", surname, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            else
                selectstatment = string.Format(@"select distinct Applicant_Type Student_Code, a.SurName,a.Name,a.Father_Name,
batchCode,a.Gr_Number,Batch_for,a.roll_number,Balance_fee,convert(varchar,Due_Date,103) Due_Date,c.batch_code,class_name,
division from tblbatchmaster c, tbladmissionfeemaster a where convert(varchar,a.batch_code) =convert(varchar,c.batchcode)  and ispending=1 and a.acadmic_year={0}  
and lower(applicant_type)!='new' and lower(a.surname) like '%{1}%' order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    if (isCondition == 0)
                        ilist.Add(Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Student_Code"]) + "|" + Convert.ToString(rows["Form_Number"]) + "|" + Convert.ToString(rows["Batch_Code"]) + "|" + Convert.ToString(rows["Class_name"]) + "|" + Convert.ToString(rows["Division"]) + "|" + Convert.ToString(rows["gr_Number"]) + "|" + Convert.ToString(rows["imagepath"]));
                    else if (isCondition == 2)
                        ilist.Add(Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Batch_for"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_id"]).ToUpper() + "  |  " + Convert.ToString(rows["Student_Code"]));
                    else if (isCondition == 3)
                        ilist.Add(Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + "  |  " + Convert.ToString(rows["Self_Moblie_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Mobile_number"]).ToUpper() + "  |  " + Convert.ToString(rows["Mother_Mobile_number"]).ToUpper() + "  |  " + Convert.ToString(rows["Student_Code"]));
                    else if (isCondition == 4)
                        ilist.Add(Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_Code"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Student_Code"]));
                    else if (isCondition == 7)
                        ilist.Add(Convert.ToString(rows["Receipt_no"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_id"]).ToUpper());
                    else if (isCondition == 8)
                        ilist.Add(Convert.ToString(rows["Applicant_type"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_id"]).ToUpper() + "  |  " + Convert.ToString(rows["Batch_for"]).ToUpper());
                    else if (isCondition == 9)
                    {
                        string ClassID = opration.ExecuteScalar4Command(string.Format(@"select class_id from tblclassmaster where acadmic_year={0} and class={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(rows["Class"])));
                        ilist.Add(Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + " | " + Convert.ToString(rows["Student_Code"]) + " | " + ClassID + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper());
                    }
                    else if (isCondition == 10)
                        ilist.Add(Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + " | " + Convert.ToString(rows["Student_Code"]) + " | " + Convert.ToString(rows["Class_name"]) + "  |  " + Convert.ToString(rows["batch_Code"]).ToUpper() + "  |  " + Convert.ToString(rows["division"]).ToUpper() + "  |  " + Convert.ToString(rows["division"]).ToUpper() + "  |  " + Convert.ToString(rows["acadmic_year"]).ToUpper());
                    //(Convert.ToString(rows["batch_id"]).ToUpper() + "  |  "
                    else if (isCondition == 11)
                        ilist.Add(Convert.ToString(rows["Receipt_no"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_Code"]).ToUpper() + "  |  " + Convert.ToString(rows["Class_ID"]).ToUpper() + "  |  " + Convert.ToString(rows["division"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + "  |  " + Convert.ToString(rows["dance_fee"]).ToUpper() + " | " + Convert.ToString(rows["no_month_fees"]).ToUpper() + " | " + Convert.ToString(rows["applicant_no"]).ToUpper());
                    else if (isCondition == 12)
                        ilist.Add(Convert.ToString(rows["Receipt_no"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_Code"]).ToUpper() + "  |  " + Convert.ToString(rows["Class_name"]).ToUpper());
                    else if (isCondition == 13)
                        ilist.Add(Convert.ToString(rows["Receipt_no"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_id"]).ToUpper());
                    else if (isCondition == 14)
                        ilist.Add(Convert.ToString(rows["Receipt_no"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper());
                    else if (isCondition == 15)
                        ilist.Add(Convert.ToString(rows["Receipt_no"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper());
                    else if (isCondition == 16)
                        ilist.Add(Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Student_Code"]));
                    else if (isCondition == 18)
                        ilist.Add(Convert.ToString(rows["Receipt_no"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_id"]).ToUpper());
                    else if (isCondition == 19)
                        ilist.Add(Convert.ToString(rows["Receipt_no"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_id"]).ToUpper());
                    else if (isCondition == 20)
                        ilist.Add(Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Student_Code"]));
                    else if (isCondition == 21)
                        ilist.Add(Convert.ToString(rows["Receipt_no"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_id"]).ToUpper());
                    else if (isCondition == 22)
                        ilist.Add(Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + " | " + Convert.ToString(rows["Student_Code"]));
                    else if (isCondition == 23)
                        ilist.Add(Convert.ToString(rows["Receipt_no"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_id"]).ToUpper());
                    else if (isCondition == 24)
                        ilist.Add(Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + " | " + Convert.ToString(rows["Student_Code"]) + " | " + Convert.ToString(rows["Class_name"]) + "  |  " + Convert.ToString(rows["batch_code"]).ToUpper() + "  |  " + Convert.ToString(rows["division"]).ToUpper() + "  |  " + Convert.ToString(rows["division"]).ToUpper());
                    else if (isCondition == 31)
                        ilist.Add(Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + " | " + Convert.ToString(rows["Student_Code"]) + " | " + Convert.ToString(rows["Class_name"]) + "  |  " + Convert.ToString(rows["batch_code"]).ToUpper() + "  |  " + Convert.ToString(rows["division"]).ToUpper() + "  |  " + Convert.ToString(rows["division"]).ToUpper());
                    else
                        ilist.Add(Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Batch_for"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + "  |  " + Convert.ToString(rows["Balance_fee"]).ToUpper() + "  |  " + Convert.ToString(rows["Due_Date"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_id"]).ToUpper() + "  |  " + Convert.ToString(rows["Student_Code"]) + "  |  " + Convert.ToString(rows["Class"]) + "  |  " + Convert.ToString(rows["Division"]));
                }
            }
        }

        catch (Exception EX)
        {
        }
        return ilist;
    }


    [WebMethod]
    public static string GetStudentCodeFromRef(string RefNO)
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        string selectStatement = string.Format(@"If Exists(Select * from tblstudentmaster where Ref_No={0})
begin Select Student_Code from tblstudentmaster where Ref_No={0} end else begin select -10 end", RefNO);

        strResult = operation.ExecuteScalar4Command(selectStatement);

        return strResult;
    }
    [WebMethod]
    public static string InsertupdateAdmissionForm(List<string> ilist)
    {
        Decimal dis = 0;
        string strResult = "Error", admision_type = "", find_Duplicate_stdCode = "", find_Duplicate_form_number = "", check_renew = "0";
        string sqlDuplicate_chk_formno = "", sqlDuplicate_chk_stdcode = "", find_Duplicate_rcpt = "", sqlDuplicate_chk_rcpt = "", MaxStudent = "";
        OperationClass operationclass = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            admision_type = ilist[0].ToUpper().Trim() == "NEW" ? "NEW" : "RENEW";
            if (admision_type.ToUpper() == "NEW")
                check_renew = "0";
            if (admision_type.ToUpper() == "RENEW")
                check_renew = "1";
            ilist[0] = ilist[0].ToUpper().Replace("'", "''").Trim();
            ilist[1] = ilist[1].ToUpper().Replace("'", "''").Trim();
            ilist[2] = ilist[2].ToUpper().Replace("'", "''").Trim();
            ilist[3] = ilist[3].ToUpper().Replace("'", "''").Trim();
            ilist[4] = ilist[4].ToUpper().Replace("'", "''").Trim();
            ilist[5] = ilist[5] == "" ? "0" : ilist[5].ToLower() == "null" ? "0" : ilist[5] == null ? "0" : ilist[5];
            ilist[11] = ilist[11] == "" ? "0" : ilist[11] == "null" ? "0" : ilist[11] == null ? "0" : ilist[11];
            ilist[12] = ilist[12] == "null" ? "0" : ilist[12] == "" ? "0" : ilist[12] == null ? "0" : ilist[12];
            //ilist[13] = ilist[13] == "null" ? "0" : ilist[13] == "" ? "0" : ilist[13] == null ? "0" : ilist[13];
            //ilist[14] = ilist[14] == "null" ? "0" : ilist[14] == "" ? "0" : ilist[14] == null ? "0" : ilist[14];
            ilist[15] = ilist[15].ToUpper() == "NULL" ? "" : ilist[15] == null ? "" : ilist[15];
            ilist[16] = ilist[16].ToUpper() == "NULL" ? "" : ilist[16] == null ? "" : ilist[16];
            ilist[22] = ilist[22].ToUpper() == "NULL" ? "../Images/Student/NoPhoto.jpg" : ilist[22] == "" ? "../Images/Student/NoPhoto.jpg" : ilist[22] == null ? "../Images/Student/NoPhoto.jpg" : ilist[22];
            ilist[34] = ilist[34] == "" ? "0" : ilist[34].ToUpper() == "NULL" ? "0" : ilist[34] == "0.00" ? "0" : ilist[34] == ".00" ? "0" : ilist[34];//BOOKFEE
            ilist[37] = ilist[37] == "" ? "0" : ilist[37].ToUpper() == "NULL" ? "0" : ilist[37] == "0.00" ? "0" : ilist[37] == ".00" ? "0" : ilist[37];//BOOKFEE
            ilist[40] = ilist[40] == "null" ? "0" : ilist[40] == "" ? "0" : ilist[40] == null ? "0" : ilist[40];
            if (ilist[54] != "null" && ilist[54] != "" && ilist[54] != null)
            {
                ilist[10] = Convert.ToDecimal(Convert.ToDecimal(ilist[10]) - Convert.ToDecimal(ilist[54])).ToString();
                ilist[9] = Convert.ToDecimal(Convert.ToDecimal(ilist[9]) - Convert.ToDecimal(ilist[54])).ToString();
            }
            #region
            DateTime date = new DateTime();
            if (ilist[14] != "null" && ilist[14] != "" && ilist[14] != "dd/MM/yyyy" && ilist[14] != null)
            {
                date = DateTime.ParseExact(ilist[14], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[14] = date.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[14] = null;
            }
            if (ilist[13] != "null" && ilist[13] != "" && ilist[13] != "dd/MM/yyyy" && ilist[13] != null)
            {
                date = DateTime.ParseExact(ilist[13], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);

                //Commented NK
                //ilist[13] = date.ToString("MM/dd/yyyy");
                ilist[13] = date.ToString("dd/MM/yyyy");
            }
            else
            {
                ilist[13] = null;
            }

            if (ilist[23] != "null" && ilist[23] != "" && ilist[23] != "dd/MM/yyyy" && ilist[23] != null)
            {
                date = DateTime.ParseExact(ilist[23], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                //   ilist[23] = date.ToString("MM/dd/yyyy");
                var Time = DateTime.Now.ToString("HH:mm:ss");
                ilist[23] = date.ToString("MM/dd/yyyy") + ' ' + Time;
            }
            else
            {
                ilist[23] = null;
            }
            if (ilist[20] != "null" && ilist[20] != "" && ilist[20] != "dd/MM/yyyy" && ilist[20] != null)
            {
                date = DateTime.ParseExact(ilist[20], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[20] = date.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[20] = null;
            }

            //Commented NK
            //if (ilist[58] != "null" && ilist[58] != "" && ilist[58] != "dd/MM/yyyy" && ilist[58] != "DD/MM/YYYY" && ilist[58] != null)
            //{
            //    date = DateTime.ParseExact(ilist[58], "dd/MM/YYYY", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //    ilist[58] = date.ToString("MM/dd/YYYY");
            //}
            //else
            //{
            //    ilist[58] = null;
            //}

            if (ilist[58] != "null" && ilist[58] != "" && ilist[58] != "dd/MM/yyyy" && ilist[58] != null)
            {
                date = DateTime.ParseExact(ilist[58], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[58] = date.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[58] = null;
            }

            #endregion

            Int32 ReceiptNo = 0;
            Int32 Ispending = Convert.ToInt32(ilist[11] == "" ? "0" : ilist[11] == "null" ? "0" : ilist[11] == "0.00" ? "0" : ilist[11] == ".00" ? "0" : ilist[11]) == 0 ? 0 : 1;
            string insertstatement = "";

            if (ilist[18] == "1")
            {

                MaxStudent = operationclass.ExecuteScalar4Command(string.Format(@"if((select count(*) 
from tbladmissionfeemaster where batch_code='{0}' and class_name='{2}'  and division='{3}' and Acadmic_Year={1}  and 
isnull(IsCancelled,0)=0) 
>=(select distinct isnull(hiddenmaxstudent,0) from tblclassmaster where batchcode='{0}' and division='{3}' and class_name='{2}'  and Acadmic_Year={1} )) begin 	
select 1 end else begin select 0 end", ilist[4],
Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[24], ilist[25]));
                if (ilist[0].ToString().ToUpper().Trim() != "NEW")//student code. duplicate checks
                {
                    sqlDuplicate_chk_stdcode = string.Format(@"if exists(select * from tbladmissionfeemaster where applicant_type='{0}'
and acadmic_year={1}) begin select -2 end else begin select 0 end", ilist[0], System.Convert.ToInt32(HttpContext.Current.Session["Year"]));
                    find_Duplicate_stdCode = operationclass.ExecuteScalar4Command(sqlDuplicate_chk_stdcode);
                }
                if (ilist[6].ToString().ToUpper().Trim() != "")//form no. duplicate checks
                {
                    sqlDuplicate_chk_formno = string.Format(@"if exists(select * from tbladmissionfeemaster where form_number='{0}'
and acadmic_year={1}) begin select -2 end else begin select 0 end", ilist[6], System.Convert.ToInt32(HttpContext.Current.Session["Year"]));
                    find_Duplicate_form_number = operationclass.ExecuteScalar4Command(sqlDuplicate_chk_formno);
                }
                if (find_Duplicate_stdCode != "-2" && find_Duplicate_form_number != "-2")
                {
                    if (MaxStudent == "" || MaxStudent == "0" || MaxStudent.ToLower() == "null")
                    {
                        Int32 RollNumber = Convert.ToInt32(ilist[21]);
                        string[] parmaName = { "@Batch_Code", "@Class", "@Division", "@Year" };
                        object[] parmValue = { ilist[4], ilist[24], ilist[25].ToUpper().Trim(), Convert.ToInt32(HttpContext.Current.Session["Year"]) };
                        RollNumber = operationclass.ExecuteScalar("ddc_RolledBackOrders", parmaName, parmValue);
                        if (RollNumber == 0 || RollNumber == -1 || RollNumber == null)
                        {

                            RollNumber = Convert.ToInt32(operationclass.ExecuteScalar4Command(string.Format(@"if((select count(*) from 
tbladmissionfeemaster where batch_Code='{0}' and Acadmic_Year={1} and Class_Name='{2}' and lower(Division)=lower('{3}'))=0) begin 	
select isnull(Last_Roll_No,0)+1 from tblbatchmaster where batchcode='{0}' and Acadmic_Year={1} end else begin  
select max(isnull(roll_number,0)+1) from tbladmissionfeemaster where batch_Code='{0}' and Acadmic_Year={1} and Class_Name='{2}' and
lower(Division)=lower('{3}') end", ilist[4], Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[24], ilist[25])));
                        }

                        //                        ReceiptNo = Convert.ToInt32(operationclass.ExecuteScalar4Command(string.Format(@"select isnull(max(receipt_no),0)+1
                        //from tbladmissionfeemaster where acadmic_year={0}", System.Convert.ToInt32(HttpContext.Current.Session["Year"]))));

                        ReceiptNo = Convert.ToInt32(operationclass.ExecuteScalar4Command(string.Format(@"select isnull(max(receipt_no),0)+1  from
(
select isnull(max(receipt_no),0) receipt_no
from tbladmissionfeemaster where acadmic_year={0}
union all
select isnull(max(receipt_no),0) receipt_no
from tblfeemaster where acadmic_year={0}  and fee_type='9'
) as subquery", System.Convert.ToInt32(HttpContext.Current.Session["Year"]))));


                        if (ilist[57] == "2")
                        {

                            dis = Convert.ToDecimal(ilist[9]) - ((Convert.ToDecimal(ilist[8])) * (Convert.ToDecimal(ilist[9])) / 100);
                        }
                        else
                        {
                            dis = Convert.ToDecimal(ilist[8]);
                        }
                        insertstatement = string.Format(@"if not exists(select iscancelled from tbladmissionfeemaster where Acadmic_Year={0}  and isnull(iscancelled,0)=1 and Form_Number='{7}') 
begin insert into tbladmissionfeemaster (Acadmic_Year,Applicant_type,Surname,Name,Father_Name,Batch_code,GR_Number,Form_Number,Box_File_No,Total_Fee,Discount_Fee,Net_Fee,Fee_Paid,
Balance_fee,Cheque_DD_No,Cheque_date,Due_Date,Bank_Name,Branch,Created_On,Created_By,Ispending,Roll_Number,imagepath,Admission_Date,Class_Name,Division,
Addmission_Fee,Month_Fee,Term_Fee_I,ITLabfee, Other_Fee,No_Month_Fees,receipt_no,uniform_type,uniform_fee,noofuniformset,Book_type,
Book_fee,noofbookset,Isdiscount,Discount_Month,Discount_type,
size,Tuition_Fees,materialcharge,IDCard,Term_Fee_II,admission_type,IsRenewed,Bookfee,Sportsfee,SchoolActivities,TrustDiscount,
formfee,noofcomputermonth,Schoolfund,Exam,SecurityDeposite,latefees,admissiondate,charityfee,Currency,Contact_no,Email_id,Discount_Note,card,paymentmode,Mother_Name,concession_reason) 
values({0},'{1}','{2}','{3}','{4}','{5}','{6}','{7}',0,{8},{9},{10},{11},'{12}','{13}','{14}','{15}','{16}','{17}',getdate(),{18},{19},{20},'{21}','{22}','{23}','{24}',
'{25}',{26},{27},{28},{29},{30},{31},'{32}','{33}','{34}','{35}',
'{36}',{37},
{38},{39},{40},
'{43}',{44},{45},{46},{47},'{48}','{49}',{50},{51},{52},'{53}',{54},{55},{56},'{57}',{58},{59},'{60}',{61},'{62}','{63}','{64}','{65}','{66}',{67},'{68}','{69}') select {31} end else begin select -2 end
",
    System.Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0], ilist[1], ilist[2], ilist[3], ilist[4], ilist[5], ilist[6],
    ilist[7], dis, ilist[9], ilist[10], ilist[11], ilist[12], ilist[13], ilist[14], ilist[15].ToUpper(), ilist[16].ToUpper(),
    Convert.ToInt32(HttpContext.Current.Session["UserID"]), Ispending, RollNumber, ilist[22], ilist[23], ilist[24].Trim(), ilist[25], //div
    ilist[26], ilist[27], ilist[28], ilist[29], ilist[43], ilist[32], ReceiptNo, ilist[33], ilist[34], ilist[35], ilist[36],//book type 
    ilist[37], ilist[38], ilist[39], ilist[39] == "1" ? 12 : 0, ilist[39], ilist[39] == "1" ? 12 : 0, ilist[39],
    ilist[40], ilist[41], ilist[30], ilist[31], ilist[42], admision_type, check_renew, ilist[46], ilist[47], ilist[48],
    ilist[49], ilist[50], ilist[51], ilist[52], ilist[53], ilist[55] == "" ? "0" : ilist[55], ilist[56], ilist[58] == null ? ilist[23] : ilist[58],
    ilist[54], ilist[60], ilist[61], ilist[62], ilist[63], ilist[64], ilist[59] == null ? "1" : ilist[59], ilist[65], ilist[66]);


                        strResult = operationclass.ExecuteScalar4Command(insertstatement);

                        if (strResult != "-2" && Convert.ToInt32(ilist[39]) != 1)
                        {
                            operationclass.ExecuteScalar4Command(string.Format(@"insert into tblCharitableEntry(Applicanttype,Receiptno,Batchcode,Classname,Acadmicyear,Schoolfunds,Sports,
Material,Activity,Lab,Karate,Other,Book,Total,Created_on,Created_by ,division,roll_no,form_no,charges)
	select distinct '{3}',{2},Batch_Code,Class_name,{1},b.Schoolfunds,b.Sports,b.Material,b.Activity,b.Lab,b.Karate,
    b.Other,b.Book,{5},a.Created_On,a.Created_By,a.Division,{4},'{0}',b.charges
	from tbladmissionfeemaster  a,tblCharitablemaster b
	where a.batch_code =b.batchcode and a.Acadmic_Year=b.Acadmicyear and a.Class_name=b.Classname and a.Form_Number='{0}' and 
    a.acadmic_year={1} and Receipt_No={2}", ilist[6], Convert.ToInt32(HttpContext.Current.Session["year"]), ReceiptNo,
                                              ilist[3], ilist[21], ilist[54]));
                        }
                        if (Convert.ToInt32(strResult) == Convert.ToInt32(ReceiptNo))
                        {
                            //                            insertstatement = string.Format(@"update tblUniformstock
                            //                        set
                            //                        stock=isnull(stock,0)-{1},borrowed=isnull(borrowed,0)+{1},remaining=isnull(stock,0)-{1},
                            //                        Modified_on=getdate(),Modified_by={2} 
                            //                        where uniform_type={0} and size='{5}'
                            //                        select {4} ", ilist[33], ilist[35], Convert.ToInt32(HttpContext.Current.Session["UserID"]), System.Convert.ToInt32(HttpContext.Current.Session["Year"]), ReceiptNo, ilist[40]);
                            //                            strResult = operationclass.ExecuteScalar4Command(insertstatement);
                        }
                    }
                    else
                    {
                        return "-4";
                    }
                }
                else
                {
                    return "-2";
                }
            }
            else//updation
            {
                if (ilist[6].ToString().ToUpper().Trim() != "")//form no. duplicate checks
                {
                    sqlDuplicate_chk_formno = string.Format(@"if exists(select isnull(count(*),0) from tbladmissionfeemaster where form_number='{0}'
and acadmic_year={1} having count(*)=1) begin select 0 end else begin select -2 end", ilist[6], System.Convert.ToInt32(HttpContext.Current.Session["Year"]));
                    find_Duplicate_form_number = operationclass.ExecuteScalar4Command(sqlDuplicate_chk_formno);
                }
                if (ilist[0].ToString().ToUpper().Trim() != "NEW")//student code duplicate checks
                {
                    sqlDuplicate_chk_stdcode = string.Format(@"if exists(select isnull(count(*),0) from tbladmissionfeemaster where applicant_type='{0}'
and acadmic_year={1} having count(*)=1) begin select 0 end else begin select -2 end", ilist[0], System.Convert.ToInt32(HttpContext.Current.Session["Year"]));
                    find_Duplicate_stdCode = operationclass.ExecuteScalar4Command(sqlDuplicate_chk_stdcode);
                }
                if (ilist[17].ToString().ToUpper().Trim() != "")//RECEPT duplicate checks
                {
                    sqlDuplicate_chk_rcpt = string.Format(@"if exists(select isnull(count(*),0) from tbladmissionfeemaster where 
receipt_no='{0}' and acadmic_year={1} having count(*)=1) begin select 0 end else begin select -2 end", ilist[17],
System.Convert.ToInt32(HttpContext.Current.Session["Year"]));
                    find_Duplicate_rcpt = operationclass.ExecuteScalar4Command(sqlDuplicate_chk_rcpt);
                }
                if ((ilist[18] == "2" || find_Duplicate_stdCode == "0") && find_Duplicate_form_number == "0" && find_Duplicate_rcpt == "0")//check duplicate std code and form number in updation
                {
                    insertstatement = string.Format(@"if exists(select * from tbladmissionfeemaster where 
upper(form_number)=upper('{7}') and receipt_no={30} and acadmic_year={0}) 
begin update tbladmissionfeemaster set 
Acadmic_Year={0},Applicant_type='{1}',Surname='{2}',Name='{3}',Father_Name='{4}',Batch_code='{5}',GR_Number='{6}',Form_Number='{7}',
Total_Fee={8},Discount_Fee={9},Net_Fee={10},Fee_Paid={11},Balance_fee={12},Cheque_DD_No='{13}',Cheque_date='{14}',Due_Date=getdate(),
Bank_Name='{15}',Branch='{16}',Modified_on=getdate(),Modified_By={17},
Ispending={18},
imagepath='{20}',Admission_Date='{21}',Class_Name='{22}',Division='{23}',Addmission_Fee={24},Month_Fee={25},
Term_Fee_I={26},ITLabfee={27}, Other_Fee={28},No_Month_Fees={29},receipt_no={30},uniform_type='{31}',uniform_fee={32},
noofuniformset='{33}',Book_type='{34}',Book_fee={35},noofbookset={36},Isdiscount={37},

Discount_Month={38},Discount_type={39},   
size='{40}',Tuition_Fees={41},MaterialCharge={42},IDCard={43},Term_Fee_II={44},IsCancelled={45} ,
Bookfee={46},Sportsfee={47},SchoolActivities={48},TrustDiscount='{49}',formfee={50},noofcomputermonth={51},Schoolfund={52},Exam='{53}',latefees={55},admissiondate={57},charityfee={58},Currency='{59}',Contact_no='{60}',Email_id='{61}',Discount_Note='{62}',card='{63}',paymentmode={64}
,concession_reason='{65}'
where receipt_no={30} and acadmic_year={0} 
select {30} 
end else begin select -2 end",
    System.Convert.ToInt32(HttpContext.Current.Session["Year"]),
    ilist[0], ilist[1], ilist[2], ilist[3], ilist[4], ilist[5], ilist[6], ilist[7], ilist[8], ilist[9], ilist[10],
    ilist[11], ilist[12], ilist[13], ilist[15].ToUpper(), ilist[16].ToUpper(),
    Convert.ToInt32(HttpContext.Current.Session["UserID"]),
    Convert.ToInt32(ilist[11] == "" ? "0" : ilist[11] == "null" ? "0" : ilist[11] == "0.00" ? "0" : ilist[11] == ".00" ? "0" : ilist[11]) == 0 ? 0 : 1,   //19
    ilist[21], ilist[22], ilist[23], ilist[24].Trim(), ilist[25], //div24
    ilist[26], ilist[27], ilist[28], ilist[29], ilist[43], ilist[32], ilist[17], ilist[33], ilist[34], ilist[35], ilist[36],//book type 35
    ilist[37], ilist[38], ilist[39], ilist[39] == "1" ? 12 : 0, ilist[39], //40
    ilist[40], ilist[41], ilist[30], ilist[31], ilist[42], ilist[44], ilist[46], ilist[47], ilist[48], ilist[49], ilist[50], //51
    ilist[51], ilist[52], ilist[53], ilist[54], ilist[56], ilist[58], ilist[20], ilist[54], ilist[60], ilist[61], ilist[62], ilist[63], ilist[64], ilist[59] == null ? "1" : ilist[59], ilist[66]

    );
                    strResult = operationclass.ExecuteScalar4Command(insertstatement);

                    if (Convert.ToInt32(strResult) == Convert.ToInt32(ilist[17]))
                    {
                        //                        if (Convert.ToInt32(ilist[45]) < Convert.ToInt32(ilist[35]))
                        //                        {
                        //                            Int32 actualset = Convert.ToInt32(ilist[35]) - Convert.ToInt32(ilist[45]);
                        //                            insertstatement = string.Format(@"update tblUniformstock
                        //                        set
                        //                       stock=isnull(stock,0)-{1},  borrowed=isnull(borrowed,0)+{1},remaining=isnull(remaining,0)-{1},
                        //                        Modified_on=getdate(),Modified_by={2} 
                        //                        where uniform_type={0} and size='{5}'
                        //                        select {4} ", ilist[33], actualset, Convert.ToInt32(HttpContext.Current.Session["UserID"]), System.Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[17], ilist[40]);
                        //                            strResult = operationclass.ExecuteScalar4Command(insertstatement);
                        //                        }
                        //                        else if (Convert.ToInt32(ilist[45]) > Convert.ToInt32(ilist[35]))
                        //                        
                        //                            Int32 actualset = Convert.ToInt32(ilist[45]) - Convert.ToInt32(ilist[35]);

                        //                            insertstatement = string.Format(@"update tblUniformstock
                        //                        set
                        //                        stock=isnull(stock,0)+{1},  borrowed=isnull(borrowed,0)-{1},remaining=isnull(remaining,0)+{1},
                        //                        Modified_on=getdate(),Modified_by={2} 
                        //                        where uniform_type={0} and size='{5}'
                        //                        select {4} ", ilist[33], actualset, Convert.ToInt32(HttpContext.Current.Session["UserID"]), System.Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[17], ilist[40]);
                        //                            strResult = operationclass.ExecuteScalar4Command(insertstatement);
                        //                        }

                    }

                }
                else
                {
                    return "-2";
                }
            }

            if (strResult != "null" && strResult != "-2" && strResult != "")
            {
                if (ilist[18] == "1")
                {
                    operationclass.ExecuteScalar4Command(string.Format(@"update tblclassmaster set 
MaxStudentPerClas=(isnull(MaxStudentPerClas,0)-1) where batchcode='{0}' and class_name='{2}' and Acadmic_Year={1} and division='{3}'", ilist[4].ToUpper().Trim(),
  Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[24], ilist[25]));
                }
            }
        }
        catch (Exception ex)
        {
            return ex.Message;
        }
        return strResult;
    }

    private static string getdate()
    {
        throw new NotImplementedException();
    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingadmissionFormDetails(Int32 ReceiptNumber)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();
        try
        {
            #region
            //string sql = string.Format(@"select Receipt_No,a.Acadmic_Year,isnull(Roll_Number,0) Roll_Number,Applicant_type,
            //isnull(Surname,'')Surname,isnull(Name,'') Name,isnull(Father_Name,'') Father_Name,a.Batch_ID,isnull(GR_Number,0) GR_Number,
            //Box_File_No,a.Total_Fee,Discount_Fee,Net_Fee,Fee_Paid,isnull(Balance_fee,0) Balance_fee,isnull(Cheque_DD_No,0) Cheque_DD_No,
            //isnull(Bank_Name,'') Bank_Name,isnull(Branch,'') Branch,upper(BatchCode) BatchCode,upper(Batch_for) Batch_for,
            //isnull(a.Total_Fee,0) Total_Fee ,Form_Number,convert(varchar,Cheque_date,103) Chequedate,convert(varchar,Due_Date,103) DueDate,
            //convert(varchar,a.Admission_Date,106) CreatedOn,convert(varchar,a.Created_On,103) Created_On,
            //convert(varchar,a.Admission_Date,103) Admission_Date,imagepath,isnull(IsTransfer,0) IsTransfer,Class_ID,Division,
            //isnull(Addmission_Fee,0) Addmission_Fee,isnull(Tuition_Fees,0) Tuition_Fees,isnull(Term_Fee_I,0) Term_Fee_I,
            //isnull(Term_Fee_II,0) Term_Fee_II,isnull(Computer_Fee,0) Computer_Fee,isnull(a.Other_Fee,0) Other_Fee,
            //isnull(No_Month_Fees,0) No_Month_Fees,isnull(uniform_type,0) uniform_type,isnull(uniform_fee,0) uniform_fee,
            //isnull(noofuniformset,0) noofuniformset,isnull(Book_type,0) Book_type,isnull(Book_fee,0) Book_fee,
            //isnull(noofbookset,0) noofbookset,isnull(isdiscount,0) isdiscount,size from tbladmissionfeemaster a,tblbatchmaster b 
            //where a.batch_id =b.Batch_ID and lower(admission_type)='new' and Receipt_No={0} and a.Acadmic_Year={1} and
            // isnull(IsCancelled,0)=0", ReceiptNumber,Convert.ToInt32(HttpContext.Current.Session["Year"]));
            #endregion
            string sql = string.Format(@"select distinct Receipt_No,a.Acadmic_Year,isnull(Roll_Number,0) Roll_Number,Applicant_type,a.SecurityDeposite,a.currency,a.Contact_no,a.Email_id,a.Discount_Note,card,
isnull(Surname,'')Surname,isnull(Name,'') Name,isnull(Father_Name,'') Father_Name,isnull(Mother_Name,'') Mother_Name,a.Batch_Code,isnull(GR_Number,0) GR_Number,
Box_File_No,a.Total_Fee,b.total_fee 'batchtotal',Discount_Fee,Net_Fee,Fee_Paid,isnull(Balance_fee,0) Balance_fee,isnull(Cheque_DD_No,'0') Cheque_DD_No,
isnull(Bank_Name,'') Bank_Name,isnull(Branch,'') Branch,upper(BatchCode) BatchCode,upper(Batch_for) Batch_for,isnull(a.Schoolfund,0) 'Schoolfund',
isnull(a.Total_Fee,0) Total_Fee ,Form_Number,convert(varchar,Cheque_date,103) Chequedate,convert(varchar,Due_Date,103) DueDate,Convert(varchar,admissiondate,103)admissiondate,
convert(varchar,a.Admission_Date,106) CreatedOn,convert(varchar,a.Created_On,103) Created_On,isnull(b.noofcomputermonth,0) noofcomputermonth,
convert(varchar,a.Admission_Date,103) Admission_Date,imagepath,isnull(IsTransfer,0) IsTransfer,Class_Name,Division,isnull(paymentmode,0) Paymentmode,
isnull(Addmission_Fee,0) Addmission_Fee,isnull(Tuition_Fees,0) Tuition_Fees,isnull(Term_Fee_I,0) Term_Fee_I,
isnull(ITLabfee1,0) ITLabfee1,isnull(Term_Fee_II,0) Term_Fee_II,isnull(a.noofcomputermonth,0) 'LabMonth',
isnull(a.Month_Fee,0) Month_Fee,isnull(a.MaterialCharge,0) MaterialCharge,isnull(a.IDCard,0) IDCard,isnull(trustdiscount,0) trustdiscount,
isnull(a.ITLabfee,0) ITLabfee,isnull(a.Other_Fee,0) Other_Fee,isnull(a.SchoolActivities,0) SchoolActivities,
isnull(a.Sportsfee,0) Sportsfee,isnull(a.Bookfee,0) Bookfee,isnull(b.Bookfee,0) Bookfees,isnull(a.formfee,0) formfee,
isnull(No_Month_Fees,0) No_Month_Fees,isnull(uniform_type,0) uniform_type,isnull(uniform_fee,0) uniform_fee,
isnull(noofuniformset,0) noofuniformset,isnull(Book_type,0) Book_type,isnull(Book_fee,0) Book_fee,isnull(Exam,0) Exam,
isnull(noofbookset,0) noofbookset,isnull(isdiscount,0) isdiscount,size,b.Term_FeeI,b.Term_FeeII ,isnull(b.idcard,0) idcards,latefees,b.month_fee,b.ITLabfee
,isnull(concession_reason,'')concession_reason
from tbladmissionfeemaster a,tblbatchmaster b where convert(varchar,a.batch_code)=convert(varchar,b.batchcode) and a.class_name=b.batch_for  and 
Receipt_No={0} and a.Acadmic_Year={1} and a.Acadmic_Year=b.Acadmic_Year  and isnull(IsCancelled,0)=0", ReceiptNumber, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    //bussiness.ID = Convert.ToInt32(row["Batch_ID"]);
                    bussiness.AtktExamAttempt = Convert.ToString(row["currency"]);
                    bussiness.Exam = Convert.ToString(row["card"]);
                    bussiness.institute = Convert.ToString(row["Discount_Note"]);
                    bussiness.LateFee = Convert.ToInt32(row["latefees"].ToString() == "" ? 0 : row["latefees"]);
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                    bussiness.April = Convert.ToInt32(row["SecurityDeposite"] == DBNull.Value ? "0" : row["SecurityDeposite"]);
                    bussiness.BatchFor = Convert.ToString(row["Batch_for"]);
                    bussiness.AdmissionFee = Convert.ToDecimal(row["Addmission_Fee"]);
                    bussiness.monthfee = Convert.ToDecimal(row["Month_Fee"]);
                    bussiness.NewAmount = Convert.ToDecimal(row["month_fee1"]);
                    bussiness.ITFee = Convert.ToDecimal(row["ITLabfee2"] == DBNull.Value ? 0 : row["ITLabfee2"]);
                    bussiness.TermFee = Convert.ToDecimal(row["Term_Fee_I"]);
                    bussiness.TermFee2 = Convert.ToDecimal(row["Term_Fee_II"]);
                    bussiness.calenderfee = Convert.ToDecimal(row["MaterialCharge"] == null ? 0 : row["MaterialCharge"] == "" ? 0 : row["MaterialCharge"]);
                    bussiness.IDCardFee = Convert.ToDecimal(row["IDCard"] == null ? 0 : row["IDCard"] == "" ? 0 : row["IDCard"]);
                    bussiness.ComputerFee = Convert.ToDecimal(row["ITLabfee"] == null ? 0 : row["ITLabfee"] == "" ? 0 : row["ITLabfee"]);
                    bussiness.TutionFee = Convert.ToDecimal(row["Tuition_Fees"] == null ? 0 : row["Tuition_Fees"] == "" ? 0 : row["Tuition_Fees"]);
                    bussiness.OtherFee = Convert.ToDecimal(row["Other_Fee"] == null ? 0 : row["Other_Fee"] == "" ? 0 : row["Other_Fee"]);
                    bussiness.TotalFee = Convert.ToDecimal(row["Total_Fee"] == null ? 0 : Convert.ToDecimal(row["Total_Fee"]));
                    bussiness.PaidFeeNEW = Convert.ToDecimal(row["formfee"] == null ? 0 : row["formfee"] == "" ? 0 : row["formfee"]);
                    bussiness.TermFee1 = Convert.ToDecimal(row["Term_FeeII"] == null ? 0 : row["Term_FeeII"] == "" ? 0 : row["Term_FeeII"]);
                    bussiness.GrandTermI = Convert.ToDecimal(row["Term_FeeI"] == null ? 0 : row["Term_FeeI"] == "" ? 0 : row["Term_FeeI"]);
                    bussiness.GrandIDCard = Convert.ToDecimal(row["idcards"]);
                    bussiness.DanceCode = Convert.ToInt32(row["Paymentmode"] == "0" ? 1 : Convert.ToDecimal(row["Paymentmode"]));
                    string Discount = opration.ExecuteScalar4Command(string.Format(@"select Discount_Fee from tbladmissionfeemaster where receipt_no={0} and acadmic_year={1}", ReceiptNumber, Convert.ToInt32(HttpContext.Current.Session["Year"])));
                    bussiness.Wednesday = Convert.ToString(row["concession_reason"]) == "NULL" ? "" : Convert.ToString(row["concession_reason"]).ToUpper();

                    //bussiness.DiscountFee = Convert.ToDecimal(Discount == null ? 0 : Discount == " " ? 0 : Discount);
                    bussiness.GrandComputer = Convert.ToInt32(row["LabMonth"] == null ? 0 : row["LabMonth"]);
                    if (Discount == null)
                        bussiness.DiscountFee = 0;
                    else if (Discount == "")
                        bussiness.DiscountFee = 0;
                    else
                        bussiness.DiscountFee = Convert.ToDecimal(row["Discount_Fee"] == null ? 0 : row["Discount_Fee"] == "" ? 0 : row["Discount_Fee"]);

                    bussiness.Name = Convert.ToString(row["Name"]) == "NULL" ? "" : Convert.ToString(row["Name"]).ToUpper();
                    bussiness.FatherName = Convert.ToString(row["Father_Name"]) == "NULL" ? "" : Convert.ToString(row["Father_Name"]).ToUpper();
                    bussiness.MotherName = Convert.ToString(row["Mother_Name"]) == "NULL" ? "" : Convert.ToString(row["Mother_Name"]).ToUpper();
                    bussiness.SurName = Convert.ToString(row["SurName"]) == "NULL" ? "" : Convert.ToString(row["SurName"]).ToUpper();
                    bussiness.NetFee = Convert.ToDecimal(row["Net_Fee"] == null ? 0 : Convert.ToDecimal(row["Net_Fee"]));
                    bussiness.PaidFee = Convert.ToDecimal(row["Fee_Paid"] == null ? 0 : Convert.ToDecimal(row["Fee_Paid"]));
                    bussiness.BalanceFee = Convert.ToDecimal(row["Balance_fee"] == null ? 0 : Convert.ToDecimal(row["Balance_fee"]));
                    bussiness.Thursday = Convert.ToString(row["Cheque_DD_No"] == "" ? "0" : row["Cheque_DD_No"] == DBNull.Value ? "0" : row["Cheque_DD_No"]);
                    bussiness.BankName = Convert.ToString(row["Bank_Name"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Bank_Name"]);
                    bussiness.BranchName = Convert.ToString(row["Branch"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Branch"]);
                    bussiness.ChequeDate = Convert.ToString(row["Chequedate"]) == "01/01/1900" ? "" : Convert.ToString(row["Chequedate"]); ;
                    bussiness.DueDate = Convert.ToString(row["DueDate"]) == "01/01/1900" ? "" : Convert.ToString(row["DueDate"]);
                    bussiness.CreatedDate = Convert.ToString(row["Admission_Date"]) == "" ? Convert.ToString(row["Created_On"]) : Convert.ToString(row["Admission_Date"]) == "01/01/1900" ? Convert.ToString(row["Created_On"]) : Convert.ToString(row["Admission_Date"]);
                    bussiness.Applicant = Convert.ToString(row["applicant_type"]);
                    bussiness.GRNumber = Convert.ToString(row["Gr_Number"]);
                    bussiness.FormNumber = Convert.ToString(row["Form_Number"]);
                    bussiness.ContactNo = Convert.ToString(row["contact_no"]);
                    bussiness.EmailAddress = Convert.ToString(row["email_id"] == DBNull.Value ? "0" : row["email_id"] == "NULL" ? "" : row["email_id"]);
                    bussiness.Date = Convert.ToString(row["Created_On"]);
                    bussiness.Imagepath = Convert.ToString(row["imagepath"]);
                    bussiness.RollNumber = Convert.ToInt32(row["Roll_Number"].ToString());
                    bussiness.ClassFor = Convert.ToString(row["Class_Name"]);
                    bussiness.Division = Convert.ToString(row["Division"]).ToUpper();
                    bussiness.IsTransfer = Convert.ToBoolean(row["IsTransfer"]);
                    bussiness.NO = Convert.ToInt32(row["No_Month_Fees"] == null ? 0 : Convert.ToDecimal(row["No_Month_Fees"]));
                    //bussiness.UniformType = Convert.ToString(row["uniform_type"]);
                    //bussiness.UniformFee = Convert.ToString(row["uniform_fee"]);
                    //bussiness.UniformSet = Convert.ToInt32(row["noofuniformset"] == null ? 0 : Convert.ToDecimal(row["noofuniformset"]));

                    if (Convert.ToString(row["admissiondate"]) == "01/01/1900")
                    {
                        bussiness.size = "";
                    }
                    else
                    {
                        bussiness.size = Convert.ToString(row["admissiondate"]);
                    }

                    Int32 set1 = 0, set2 = 0;

                    string type = "", set = "0", size = "", unifee1 = "0", unifee2 = "0", size1 = "", size2 = "";

                    type = Convert.ToString(row["uniform_type"] == "" ? "0" : row["uniform_type"]);
                    set = Convert.ToString(row["noofuniformset"] == "" ? "0" : row["noofuniformset"]);
                    size = Convert.ToString(row["size"]);

                    string[] sts = set.Split(',');
                    string[] tpes = type.Split(',');
                    string[] sizs = size.Split(',');
                    string uni1 = "", uni2 = "";
                    if (type != "0")
                    {
                        for (int p = 0; p < tpes.Length; p++)
                        {
                            if (p == 0)
                            {
                                uni1 = tpes[p];
                                unifee1 = opration.ExecuteScalar4Command(string.Format(@"select ISNULL(NewAmount,0) from tblUniformFeeMasterNew 
                        where Acadmic_Year={0} and Uniform_type={1} and Size='{2}'", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(tpes[p]), Convert.ToString(sizs[p])));
                                set1 = Convert.ToInt32(sts[p]);
                                size1 = Convert.ToString(sizs[p]);
                            }
                            else if (p == 1)
                            {
                                uni2 = tpes[p];
                                unifee2 = opration.ExecuteScalar4Command(string.Format(@"select ISNULL(NewAmount,0) from tblUniformFeeMasterNew 
                        where Acadmic_Year={0} and Uniform_type={1} and Size='{2}'", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(tpes[p]), Convert.ToString(sizs[p])));
                                set2 = Convert.ToInt32(sts[p]);
                                size2 = Convert.ToString(sizs[p]);
                            }
                        }
                    }
                    bussiness.UniformType = Convert.ToString(uni1 == "" ? "0" : uni1);
                    bussiness.UniformType2 = Convert.ToString(uni2 == "" ? "0" : uni2);

                    bussiness.UniformSet = Convert.ToInt32(set1);
                    bussiness.UniformSet2 = Convert.ToInt32(set2);

                    bussiness.Unifomrsize = Convert.ToString(size1);
                    bussiness.Unifomrsize2 = Convert.ToString(size2);

                    bussiness.UniformFee = Convert.ToDecimal(unifee1 == "" ? "0.0" : unifee1);
                    bussiness.UniformFee2 = Convert.ToDecimal(unifee2 == "" ? "0.0" : unifee2);
                    bussiness.BookType = Convert.ToString(row["Book_type"]);

                    bussiness.BookFee = Convert.ToString(row["Book_fee"]);
                    bussiness.BookSet = Convert.ToInt32(row["noofbookset"] == null ? 0 : Convert.ToDecimal(row["noofbookset"]));
                    bussiness.Isselected = Convert.ToBoolean(row["isdiscount"]);
                    bussiness.GrandBook = Convert.ToDecimal(row["Bookfee"]);
                    bussiness.Grandbookfees = Convert.ToDecimal(row["Bookfees"]);
                    bussiness.num = Convert.ToInt32(row["noofcomputermonth"] == "" ? "0" : row["noofcomputermonth"] == DBNull.Value ? 0 : row["noofcomputermonth"]);

                    string charity = opration.ExecuteScalar4Command(string.Format(@"select distinct isnull(Total,0) from tblCharitableEntry where
                    Receiptno='{0}' and acadmicyear={1} and classname='{2}'", ReceiptNumber, Convert.ToInt32(HttpContext.Current.Session["year"]), bussiness.BatchFor));

                    bussiness.Charitablefee = Convert.ToDecimal(charity == "" ? "0" : charity == "null" ? "0" : charity);
                    bussiness.Source = Convert.ToString(row["Exam"] == "null" ? "" : row["Exam"]);
                    bussiness.GrandCalender = Convert.ToDecimal(row["SchoolActivities"] == null ? 0 : row["SchoolActivities"] == "" ? 0 : row["SchoolActivities"]);
                    bussiness.GrandOther = Convert.ToDecimal(row["Sportsfee"] == null ? 0 : row["Sportsfee"] == "" ? 0 : row["Sportsfee"]);

                    bussiness.RollNumber1 = Convert.ToInt32(row["trustdiscount"]);
                    bussiness.GrandBalance = Convert.ToDecimal(row["Schoolfund"] == null ? 0 : row["Schoolfund"] == "" ? 0 : row["Schoolfund"]);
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
    public static List<BusinessEntities> GetSize(string UniformTypeID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select distinct size from tbluniformfeeMasternew where acadmic_year={0} 
and uniform_type={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), UniformTypeID);

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.size = Convert.ToString(rows["size"]).ToUpper();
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
    public static void ViewFile(string ReceiptNo, string currentmonth, string val, string radio)
    {
        try
        {
            OperationClass operationclass = new OperationClass();
            //Create Text File 
            string Month = "";
            Int32 intMonth = Convert.ToInt32(currentmonth == "" ? "0" : currentmonth);
            Month = operationclass.GetMonth(6);
            for (int i = 0; i < intMonth; i++)
            {
                if (i == intMonth - 1)
                    if (intMonth <= 6)
                        Month = Month + "-" + operationclass.GetMonth(i + 6);
                    else
                        Month = Month + "-" + operationclass.GetMonth(i - 6);
            }
            //            DataTable dt = operationclass.GetTable4Command(string.Format(@"select Receipt_no Receiptno,Roll_Number RollNumber,upper(SurName+' '+Name+' '+Father_Name) as 'Name',case when isnull(Gr_Number,0)=0 then 'N.A' else Gr_Number end 'GRNumber',Rtrim(ltrim(upper(Form_Number))) 'FormNumber',upper(Applicant_type) 'code', Net_Fee 'TotalFee',Fee_Paid 'PaidFee',Balance_fee 'Balance',convert(varchar,a.Admission_Date,103) date,Roman_Keyword 'Class',a.Addmission_Fee ,a.Tuition_Fees,a.Term_Fee_I,a.Term_Fee_II,a.ITLabfee,a.Other_Fee,isnull(upper(Division),'') division,No_Month_Fees,a.batch_Id,isnull(uniform_type,0) uniform_type,isnull(uniform_fee,0) uniform_fee,isnull(noofuniformset,0) noofuniformset,isnull(Book_type,0) Book_type,isnull(Book_fee,0) Book_fee,isnull(noofbookset,0) noofbookset,case when ltrim(rtrim(Cheque_DD_No))='null' then 0 else isnull(Cheque_DD_No,0) end cno,convert(varchar(12),Cheque_date,103) cdate,isnull(Bank_Name,'') bank,isnull(Branch,'') Branch from tbladmissionfeemaster a,tblbatchmaster b,tblclassmaster c where a.batch_id=b.batch_Id and a.Class_ID=c.Class_ID and receipt_no={0} and a.acadmic_year={1}", ReceiptNo, Convert.ToInt32(HttpContext.Current.Session["Year"])));
            DataTable dt = operationclass.GetTable4Command(string.Format(@"select distinct upper(companyname) SchoolName,Receipt_no Receiptno,Roll_Number RollNumber,card,
upper(Name+' '+SurName) as 'Name',case when isnull(Gr_Number,0)=0 then 'N.A' else Gr_Number end 'GRNumber',SecurityDeposite,
Rtrim(ltrim(upper(Form_Number))) 'FormNumber',upper(Applicant_type) 'code', Net_Fee 'TotalFee',Fee_Paid 'PaidFee',Balance_fee 'Balance',a.uniform_type,
convert(varchar,a.Admission_Date,103) date,a.class_name  'Class',a.Addmission_Fee ,a.Tuition_Fees,a.Term_Fee_I,isnull(a.ITLabfee1,0),a.Currency,a.latefees,
a.Term_Fee_II,a.ITLabfee,a.Month_Fee,a.materialcharge,a.IDCard,g.address,Discount_fee,isnull(a.SchoolActivities,0) SchoolActivities,isnull(a.Sportsfee,0) Sportsfee,isnull(a.Bookfee,0) Bookfee,
a.Other_Fee,isnull(upper(c.Division),'') division,No_Month_Fees,a.batch_code,a.size,ISNULL(Isdiscount,0) Isdiscount,isnull(b.noofcomputermonth,0) computerduration,
isnull(uniform_fee,0) uniform_fee,isnull(noofuniformset,0) noofuniformset,isnull(Book_type,0) Book_type,isnull(Book_fee,0) Book_fee,
isnull(noofbookset,0) noofbookset,case when ltrim(rtrim(Cheque_DD_No))='null' then '0' else isnull(Cheque_DD_No,0) end cno,convert(varchar(12),Cheque_date,103) cdate,isnull(Bank_Name,'') bank,isnull(Branch,'') Branch , isnull(a.formfee,0) formfee,isnull(a.noofcomputermonth,0) noofcomputermonth,
isnull(a.total_fee,0) 'batchtotal',isnull(a.Schoolfund,0) 'Schoolfund',isnull(exam,0) Exam,concession_reason,
(select distinct isnull(f.Booktype,'') from tblBookTypeMaster f where acadmic_year={1} and f.Category_ID=a.Book_type) Book ,phonenumber,paymentmode,card
from tbladmissionfeemaster a,tblbatchmaster b,tblclassmaster c,tblcompanymaster g
where convert(varchar,a.batch_code)=convert(varchar,c.batchcode) and a.Class_name=b.Batch_for and ltrim(rtrim(a.division))=ltrim(rtrim(c.division))
and a.acadmic_year=g.companycode and a.acadmic_year=b.acadmic_year and 
ltrim(rtrim(a.Class_Name))=ltrim(rtrim(c.Class_Name))  and receipt_no={0} and a.acadmic_year={1}",
                      ReceiptNo, Convert.ToInt32(HttpContext.Current.Session["Year"])));
            if (val == "1")
            {
                Entry_AdmissionEntry rsdsds = new Entry_AdmissionEntry();
                HttpContext.Current.Session["FileName"] = rsdsds.createTextFileNewRenew_inHtml(dt, "admissionreceipt", "Student Admission", Month, 0, radio);
            }
            else if (val == "3")
            {
                HttpContext.Current.Session["FileName"] = operationclass.createTextFilecharity_inHtml(dt, "Charitablereceipt", "Charitable Fee Receipt", Month, 0);
            }
            else if (val == "2")
            {
                HttpContext.Current.Session["FileName"] = operationclass.createUniformTextFile_inHtml(dt, "UniformandBookreceipt", "Uniform and Book Receipt", Month, 0, val);
            }
            //else if (val == "2")
            //{
            //    HttpContext.Current.Session["FileName"] = operationclass.createUniformTextFile_inHtml(dt, "Uniformreceipt", "Uniform Receipt", Month, 0);
            //}
            else if (val == "4")
            {
                HttpContext.Current.Session["FileName"] = operationclass.createUniformTextFile_inHtml(dt, "Bookreceipt", "Book Receipt", Month, 0, val);
            }
            HttpContext.Current.Session["moti"] = dt;
        }
        catch (Exception)
        {
            throw;
        }
    }

    public object createTextFileNewRenew_inHtml(DataTable dt, string FileName, string HeaderName, string Month, Int32 IsDuplicate, string radio)
    {
        try
        {
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["UserName"]))))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["Username"])));
            decimal discount = 0; string sem = "", strResult = "";
            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles") + Convert.ToString(HttpContext.Current.Session["Username"]) + "/" + FileName + ".html");
            if (ff.Exists)
                ff.Delete();

            StringBuilder sb = new StringBuilder();



            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            //sb.Append("<BR>");
            if (dt.Rows.Count < 65536)
            {
                OperationClass operation = new OperationClass();
                DataTable orgdt = operation.GetTable4Command("Select * from tblOrgMaster");
                string address = Convert.ToString(dt.Rows[0]["address"]);
                var str = address.Split(','); string a = "", b = "";

                for (int ie = 0; ie < str.Length; ie++)
                {
                    if (ie > 2)
                    {
                        if (ie == 3)
                        {
                            b = b + " " + str[ie];
                        }
                        else
                        {
                            b = b + "," + str[ie];
                        }
                    }
                    else if (ie < 3)
                    {
                        if (ie != 0)
                        {
                            a = a + "" + str[ie].Trim() + "," + " ";
                        }
                        else
                        {
                            a = a + "" + str[ie] + "," + " ";
                        }
                    }
                }
                sb.Append("<header valign='top'>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:Book Antiqua; width:100%;background:white;'>");
                sb.Append("<Tr><Td align='right' rowspan='4' style='margin:0px;'>");
                sb.Append("<img style='width:85px; margin:0px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                //sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>




                //                sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; color:red; marin:0px;'>&emsp;&emsp;&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
                //                <font style='font-size:16.0pt;text-align:center; font-family:cooper black; marin:0px;color:blue'>&emsp;&emsp;" + Convert.ToString(dt.Rows[0]["SchoolName"]) + "</font></Td>");

                sb.Append("<Td align='left' style='padding-left: 20px;'>");
                // sb.Append("<span style='font-size:13px;'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;SHREE SANATAN DHARAM EDUCATION SOCIETY (REGD.)</span><br/>");
                sb.Append("<span style='font-size:18px; font-family:Book Antiqua;color:#03789c;'><b>" + Convert.ToString(orgdt.Rows[0]["orgname"]) + " </b></span></td>");
                // sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c;  padding-left: 50px;'>" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c;  padding-left: 20px;'>" + Convert.ToString(orgdt.Rows[0]["address"]) + "</Td></Tr>");

                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c; padding-left: 20px;'>Tel: " + Convert.ToString(orgdt.Rows[0]["telephoneno"]) + "  " + Convert.ToString(orgdt.Rows[0]["alternateno"]) + "</Td></Tr>");
                sb.Append("</td></tr></Table>");

                sb.Append("</header>");

                //sb.Append("<Table align='center'><tr><td align='center'><font style='color:red;font-size:23px; font-family:calibri;'> <b>FEE-RECEIPT</b></font></td></tr><tr><td>&emsp;<b>" + Convert.ToString(dt.Rows[0]["batch_code"]) + " ENGLISH MEDIUM</b></td></tr></Table>");

                if (Convert.ToString(dt.Rows[0]["batch_code"]) == "JR.COLLEGE")
                {
                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>ADMISSION - RECEIPT</b></font></td></tr><tr><td align='center'><b>JUNIOR COLLEGE</b></td></tr></Table>");
                }
                else
                {
                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>ADMISSION - RECEIPT</b></font></td></tr><tr><td align='center'><b>" + Convert.ToString(dt.Rows[0]["batch_code"]) + "</b></td></tr></Table>");
                }

                //sb.Append("<Table align='center'><tr><td align='center'><font style='color:red;font-size:23px; font-family:calibri;'> <b>ADMISSION-RECEIPT</b></font></td></tr><tr><td>&emsp;" + Convert.ToString(dt.Rows[0]["batch_code"]) + "(SECTION)</td></tr>");
                //sb.Append("<tr><td>Phone No: " + Convert.ToString(orgdt.Rows[0]["telephoneno"]) + " / " + Convert.ToString(orgdt.Rows[0]["alternateno"]) + "</td></tr></table>");


                sb.Append("<table align='center' cellSpacing='0' cellPadding='0'>");

                if (Convert.ToString(dt.Rows[0]["batch_code"]) == "JR.COLLEGE")
                {
                    sb.AppendFormat(@"<tr><td colspan='4' style='border-top:solid 1px black'>
  <table style='width:100%;font-size:14.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0'>
    <tbody>
      <tr>
      <td style='width:25%;'>Academic Year </td>
      <td style='width:25%;'>:&nbsp;{0} </td>
      <td style='width:25%;'>Date</td>
      <td style='width:25%;'>:&nbsp;{1} </td>
    </tr>
      <tr>
      <td style='width:25%;'>Student Code</td>
      <td style='width:25%;'>:&nbsp;{3} </td>
      <td style='width:25%;'>Receipt No</td>
      <td style='width:25%;'>:&nbsp;{2} </td>
    </tr>
       
      <tr>
      <td style='width:25%;'>Student's Name </td>
      <td  colspan='3'>:&nbsp;{4} </td>
    </tr>
       <tr>
      <td style='width:25%;'>Standard </td>
      <td  colspan='3'>:&nbsp;{5} </td>
    </tr>
      <tr>
      <td style='width:25%;'>Form No </td>
      <td  colspan='3'>:&nbsp;{6} </td>
    </tr>
  </tbody></table>
  </td>
</tr>", Convert.ToString(HttpContext.Current.Session["acadmicyear"]), Convert.ToString(dt.Rows[0]["date"]), Convert.ToString(dt.Rows[0]["ReceiptNo"]), Convert.ToString(dt.Rows[0]["code"]), Convert.ToString(dt.Rows[0]["Name"]), Convert.ToString(dt.Rows[0]["class"]), Convert.ToString(dt.Rows[0]["FormNumber"]));
                }
                else
                {

                    sb.AppendFormat(@"<tr><td colspan='4' style='border-top:solid 1px black'>
  <table style='width:100%;font-size:14.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0'>
    <tbody>
      <tr>
      <td style='width:25%;'>Academic Year </td>
      <td style='width:25%;'>:&nbsp;{0} </td>
      <td style='width:25%;'>Date</td>
      <td style='width:25%;'>:&nbsp;{1} </td>
    </tr>
      <tr>
      <td style='width:15%;'>Student Code</td>
      <td style='width:20%;'>:&nbsp;{3} </td>
      <td style='width:20%;'>Receipt No</td>
      <td style='width:32%;'>:&nbsp;{2} </td>
    </tr>
       
      <tr>
      <td style='width:15%;'>Student's Name </td>
      <td style='width:30%;' colspan='3'>:&nbsp;{4} </td>
    </tr>
       <tr>
      <td style='width:11%;'>Standard </td>
      <td style='width:20%;'>:&nbsp;{5} </td>
      <td style='width:18%;'>Form No </td>
      <td style='width:32%;'>:&nbsp;{6} </td>
    </tr>
  </tbody></table>
  </td>
</tr>", Convert.ToString(HttpContext.Current.Session["acadmicyear"]), Convert.ToString(dt.Rows[0]["date"]), Convert.ToString(dt.Rows[0]["ReceiptNo"]), Convert.ToString(dt.Rows[0]["code"]), Convert.ToString(dt.Rows[0]["Name"]), Convert.ToString(dt.Rows[0]["class"]), Convert.ToString(dt.Rows[0]["FormNumber"]));
                }

                //sb.Append("<tr><td><font style='font-size:11.0pt; font-family:Times New Roman'>Academic Year&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(HttpContext.Current.Session["acadmicyear"]) + "</font></td>");
                //sb.Append("<td style='width:30%'><font style='font-size:11.0pt; font-family:Times New Roman;' align='left'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Date&nbsp;&nbsp&nbsp;&nbsp;&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["date"]) + "</font></td></tr>");

                //sb.Append("<td width='30%'><font style='font-size:11.0pt; font-family:Times New Roman';>Receipt No&nbsp;&nbsp&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["ReceiptNo"]) + "</font></td><td style='width:30%'><font style='font-size:11.0pt; font-family:Times New Roman' align='left'>&emsp;&emsp;&emsp;&emsp;Student Code&nbsp;&nbsp;&nbsp;&nbsp;:&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["code"]) + "</font></td>");
                //sb.Append("<tr><td colspan='3'><font style='font-size:11.0pt; font-family:Times New Roman';>Student's Name&nbsp;&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["Name"]) + "</font></td></tr>");

                //sb.Append("<tr><td style='width:30%'><font style='font-size:11.0pt; font-family:Times New Roman'>Class&emsp;&emsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["class"]) + "</font></td>");
                //sb.Append("<td style='width:30%'><font style='font-size:11.0pt' font-family:Times New Roman' align='left'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Division &nbsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["division"]) + "</font></td></tr>");



                //sb.Append("<tr><td colspan='3'>_________________________________________________________________</td></tr>");
                sb.AppendFormat(@"<td colspan='4' style='border-top:solid 1px black; border-bottom:solid 1px black'>
  <table style='width:100%;font-size:14.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0'>
    <tbody><tr>
      <td style='width:10%;'>Sr No.</td>
      <td style='width:40%;'>Description's</td>
      <td style='width:35%; padding-right:20px;' align='right'>Amount(Rs.)</td>
    </tr>
    </tbody></table>
  </td>");
                //sb.Append("<tr><td><font style='font-size:11.0pt; font-family:Times New Roman;'>Sr No.&nbsp;&nbsp;</font>");
                //sb.Append("<span style='width:15px;'></span>");
                //sb.Append("<span style='width:15px;'></span>");
                //sb.Append("<span style='width:15px;'></span>");
                //sb.Append("<font style='font-size:11.0pt; font-family:Times New Roman;'>Particulars </font>");
                //sb.Append("</td><td style='width:30%'>");
                //sb.Append("<font style='font-size:11.0pt; font-family:Times New Roman;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Amount(Rs.)</font></td></tr>");

                //sb.Append("<tr><td colspan='3'>_________________________________________________________________</td></tr>");
                sb.Append(@"<tr><td colspan='4'>
  <table style='width:100%;font-size:14.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0' border='0'>");
                Int32 i = 1, Computerdur = 0;
                if (Convert.ToInt32(dt.Rows[0]["computerduration"]) == 1)
                    Computerdur = 1;
                else if (Convert.ToInt32(dt.Rows[0]["computerduration"]) == 2)
                    Computerdur = 3;
                else if (Convert.ToInt32(dt.Rows[0]["computerduration"]) == 3)
                    Computerdur = 6;
                else if (Convert.ToInt32(dt.Rows[0]["computerduration"]) == 4)
                    Computerdur = 12;

                Int32 intCMonth = Convert.ToInt32(Convert.ToString(dt.Rows[0]["noofcomputermonth"]) == "" ? "0" : Convert.ToString(dt.Rows[0]["noofcomputermonth"])) * Convert.ToInt32(Computerdur);
                string MonthCst = operation.GetMonth(6);
                for (int ipr = 0; ipr < intCMonth; ipr++)
                {
                    if (ipr == intCMonth - 1)
                        if (intCMonth < 6)
                        {
                            if ((ipr + 6) != 6)
                                MonthCst = MonthCst + "-" + operation.GetMonth(ipr + 6);
                        }
                        else
                            MonthCst = MonthCst + "-" + operation.GetMonth(ipr - 6);
                }

                Int32 intMonth = Convert.ToInt32(Convert.ToString(dt.Rows[0]["No_Month_Fees"]) == "" ? "0" : Convert.ToString(dt.Rows[0]["No_Month_Fees"]));
                string Monthst = operation.GetMonth(6);
                for (int ip = 0; ip < intMonth; ip++)
                {
                    if (ip == intMonth - 1)
                    {
                        if (intMonth <= 6)
                        {
                            if ((ip + 6) != 6)
                                Monthst = Monthst + "-" + operation.GetMonth(ip + 6);
                        }
                        else
                        {
                            if (intMonth > 6 && intMonth < 8)
                            {
                                Monthst = Monthst + "-" + operation.GetMonth(ip + 6);
                            }
                            else
                            {
                                Monthst = Monthst + "-" + operation.GetMonth(ip - 6);
                            }
                        }

                    }
                }
                string acti = Convert.ToString(Convert.ToString(dt.Rows[0]["Exam"]));
                string[] id = acti.Split(',');
                string amount = "0"; decimal amt = 0;
                for (int j = 0; j < id.Length; j++)
                {
                    if (id[j] == "1")
                        strResult = "Sem-I";
                    else if (id[j] == "2")
                        strResult = "Sem-II";
                    if (sem != "")
                        sem = sem + "&" + strResult;
                    else
                        sem = strResult;
                }
                string charity = operation.ExecuteScalar4Command(string.Format(@"select ISNULL(Total,0) from tblCharitableEntry where form_no='{1}' and Receiptno={2} and acadmicyear={0}",
                    Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(dt.Rows[0]["FormNumber"]), Convert.ToInt32(dt.Rows[0]["Receiptno"])));

                amount = operation.ExecuteScalar4Command(string.Format(@"select isnull(fee_paid,0) - ((ISNULL(Book_fee,0)*ISNULL(noofbookset,0))+
(isnull(uniform_fee,0))) from tbladmissionfeemaster a where Receipt_No={0} and roll_number= {1} and a.acadmic_year={2} ",
                  Convert.ToString(dt.Rows[0]["Receiptno"]), Convert.ToInt32(dt.Rows[0]["Rollnumber"]), Convert.ToInt32(HttpContext.Current.Session["year"])));

                if (Convert.ToDecimal(amount) > 0)
                    amt = Convert.ToDecimal(amount);
                //- Convert.ToDecimal(charity == "" ? "0" : charity == null ? "0" : charity);
                decimal totalAmount = 0;
                if (Convert.ToString(dt.Rows[0]["Addmission_Fee"]) != "" && Convert.ToString(dt.Rows[0]["Addmission_Fee"]) != "" && Convert.ToString(dt.Rows[0]["Addmission_Fee"]) != "0" && Convert.ToString(dt.Rows[0]["Addmission_Fee"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>Admission Fee</td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>{1}</td>
                                     </tr>", i, Convert.ToString(dt.Rows[0]["Addmission_Fee"]).PadRight(10, ' '));

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Addmission_Fee"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["formfee"]) != "" && Convert.ToString(dt.Rows[0]["formfee"]) != "" && Convert.ToString(dt.Rows[0]["formfee"]) != "0" && Convert.ToString(dt.Rows[0]["formfee"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>Registration Fee</td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>{1}</td>
                                     </tr>", i, Convert.ToString(dt.Rows[0]["formfee"]).PadRight(10, ' '));

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["formfee"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["Month_Fee"]) != "" && Convert.ToString(dt.Rows[0]["Month_Fee"]) != "" && Convert.ToString(dt.Rows[0]["Month_Fee"]) != "0" && Convert.ToString(dt.Rows[0]["Month_Fee"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:27%;'>Tuition Fee</td>
	                                      <td style='width:32%;'>{2}</td><td style='width:33%;padding-right:40px;text-align:right;'>{1}</td>
                                     </tr>", i, Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["Month_Fee"])), Monthst);

                    totalAmount += Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["Month_Fee"]));
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "0" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>Term I Fee</td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>{1}</td>
                                     </tr>", i, Convert.ToString(dt.Rows[0]["Term_Fee_I"]).PadLeft(10, ' '));

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_I"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "0" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>Term II Fee</td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>{1}</td>
                                     </tr>", i, Convert.ToString(dt.Rows[0]["Term_Fee_II"]).PadLeft(10, ' '));

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_II"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["Tuition_Fees"]) != "" && Convert.ToString(dt.Rows[0]["Tuition_Fees"]) != "" && Convert.ToString(dt.Rows[0]["Tuition_Fees"]) != "0" && Convert.ToString(dt.Rows[0]["Tuition_Fees"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>Monthly Fee</td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>{1}</td>
                                     </tr>", i, Convert.ToString(dt.Rows[0]["Tuition_Fees"]).PadLeft(10, ' '));

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Tuition_Fees"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["ITLabfee"]) != "" && Convert.ToString(dt.Rows[0]["ITLabfee"]) != "" && Convert.ToString(dt.Rows[0]["ITLabfee"]) != "0" && Convert.ToString(dt.Rows[0]["ITLabfee"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>I.T </td>
	                                      <td style='width:32%;'>{2}</td><td style='width:33%;padding-right:40px;text-align:right;'>{1}</td>
                                     </tr>", i, Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["ITLabfee"])), MonthCst);

                    totalAmount += Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["ITLabfee"]) * Convert.ToInt32(dt.Rows[0]["noofcomputermonth"]));
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["other_fee"]) != "" && Convert.ToString(dt.Rows[0]["other_fee"]) != "" && Convert.ToString(dt.Rows[0]["other_fee"]) != "0" && Convert.ToString(dt.Rows[0]["other_fee"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>I.T Fee</td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>&nbsp;&nbsp;{1}</td>
                                     </tr>", i, Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["other_fee"])), Monthst);

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["other_fee"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["MaterialCharge"]) != "" && Convert.ToString(dt.Rows[0]["MaterialCharge"]) != "" && Convert.ToString(dt.Rows[0]["MaterialCharge"]) != "0" && Convert.ToString(dt.Rows[0]["MaterialCharge"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>Lab Fee</td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>&nbsp;&nbsp;{1}</td>
                                     </tr>", i, Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["MaterialCharge"])), Monthst);

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["MaterialCharge"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["IDCard"]) != "" && Convert.ToString(dt.Rows[0]["IDCard"]) != "" && Convert.ToString(dt.Rows[0]["IDCard"]) != "0" && Convert.ToString(dt.Rows[0]["IDCard"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>I-Card & Class Photo </td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>&nbsp;&nbsp;{1}</td>
                                     </tr>", i, Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["IDCard"])), Monthst);

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["IDCard"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["SchoolActivities"]) != "" && Convert.ToString(dt.Rows[0]["SchoolActivities"]) != "" && Convert.ToString(dt.Rows[0]["SchoolActivities"]) != "0" && Convert.ToString(dt.Rows[0]["SchoolActivities"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>Activity Fee</td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>&nbsp;&nbsp;{1}</td>
                                     </tr>", i, Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["SchoolActivities"])), Monthst);

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["SchoolActivities"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["Sportsfee"]) != "" && Convert.ToString(dt.Rows[0]["Sportsfee"]) != "" && Convert.ToString(dt.Rows[0]["Sportsfee"]) != "0" && Convert.ToString(dt.Rows[0]["Sportsfee"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>Smart Class Fee</td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>&nbsp;&nbsp;{1}</td>
                                     </tr>", i, Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["Sportsfee"])), Monthst);

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Sportsfee"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["Bookfee"]) != "" && Convert.ToString(dt.Rows[0]["Bookfee"]) != "" && Convert.ToString(dt.Rows[0]["Bookfee"]) != "0" && Convert.ToString(dt.Rows[0]["Bookfee"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>Exam Fee</td>
	                                      <td style='width:32%;'>[ {2} ]</td><td style='width:33%;padding-right:40px;text-align:right;'>&nbsp;&nbsp;{1}</td>
                                     </tr>", i, Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["Bookfee"])), sem);

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Bookfee"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["Schoolfund"]) != "" && Convert.ToString(dt.Rows[0]["Schoolfund"]) != "" && Convert.ToString(dt.Rows[0]["Schoolfund"]) != "0" && Convert.ToString(dt.Rows[0]["Schoolfund"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>Student Welfare Fund</td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>{1}</td>
                                     </tr>", i, Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["Schoolfund"])));

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Schoolfund"]);
                    i++;
                }
                if (Convert.ToInt32(dt.Rows[0]["Isdiscount"]) == 1 && Convert.ToString(dt.Rows[0]["Isdiscount"]) != "" && Convert.ToInt32(dt.Rows[0]["Isdiscount"]) != 0 && Convert.ToString(dt.Rows[0]["Isdiscount"]) != "null")
                {
                    sb.AppendFormat(@"<tr><td colspan='4'>RTE STUDENT</td></tr>");
                }
                sb.Append("</table></td></tr>");

                string netfee = operation.ExecuteScalar4Command(string.Format(@"select ISNULL(Net_Fee,0)-((ISNULL(Book_fee,0)*ISNULL(noofbookset,0))+
(isnull(uniform_fee,0))) from tbladmissionfeemaster where Receipt_No='{0}' and Acadmic_Year={1}",
                       Convert.ToString(dt.Rows[0]["Receiptno"]), Convert.ToInt32(HttpContext.Current.Session["year"])));
                //sb.Append("<tr><td colspan='2'>_________________________________________________________________</td></tr>");

                //sb.Append("<tr><td style='width:30%'><font style='font-size:11.0pt; font-family:Times New Roman'>TOTAL FEE:</font></td>");
                //sb.Append("<td  style='width:30%; text-align:right;'><font style='font-size:11.0pt; font-family:Times New Roman; margin-right:120; '>" + Convert.ToDecimal(dt.Rows[0]["batchtotal"]) + "</font></td></tr>");
                //sb.Append("<tr><td style='width:30%'><font style='font-size:11.0pt; font-family:Times New Roman'>NET FEE:</font></td>");
                //sb.Append("<td  style='width:30%; text-align:right;'><font style='font-size:11.0pt; font-family:Times New Roman; margin-right:120; '>" + Convert.ToDecimal(netfee) + "</font></td></tr>");
                sb.AppendFormat(@"<tr>
                                  <td colspan='4' style='border-top:solid 1px black'>
                                  <table border='0' style='width:100%;font-size:11.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0'>
                                    <tr>
                                          <td style='width:25%;font-size:14.0pt;'><b>Total Fees</b></td>
                                          <td style='width:15%;font-size:14.0pt;'><b> {0}</b></td>
                                          <td style='width:35%;font-size:14.0pt;'><b>Selected</b></td>
                                          <td style='width:15%;font-size:14.0pt; padding-right:40px;' align='right'><b> {1}</b></td>
                                            
                                    </tr>
                                ", Convert.ToDecimal(dt.Rows[0]["batchtotal"]), Convert.ToDecimal(netfee));

                if (radio == "1")
                {
                    if (Convert.ToDecimal(dt.Rows[0]["Discount_fee"]) > 0)
                    {
                        sb.Append("<tr><td colspan='4'>__________________________________________________________________________</td></tr>");
                        sb.AppendFormat(@"<tr>
                                              <td style='width:25%;font-size:14.0pt;'><b>Concession</b></td>
                                               <td style='width:25%;font-size:14.0pt;'><b>{0}</b></td>
                                                <td style='width:15%;font-size:14.0pt;'><b>Received</b></td>
                                              <td style='width:31%;font-size:14.0pt; padding-right:40px;' align='right'><b>{1}</b></td>
                                                                  </tr>", decimal.Round(Convert.ToDecimal(dt.Rows[0]["Discount_fee"]), 2, MidpointRounding.AwayFromZero), decimal.Round(Convert.ToDecimal(amt), 2, MidpointRounding.AwayFromZero));
                    }

                    else
                    {
                        sb.AppendFormat(@"<tr>
                      <td style='width:25%;'></td>
                      <td style='width:20%;'></td>
                      <td style='width:30%;font-size:14.0pt;'><b>Received</b></td>
                      <td style='width:25%;font-size:14.0pt; padding-right:40px;' align='right'><b>{0}</b></td>
                    </tr>", decimal.Round(Convert.ToDecimal(amt), 2, MidpointRounding.AwayFromZero));
                    }
                    discount = Convert.ToDecimal(dt.Rows[0]["Discount_fee"]);
                }
                else if (radio == "2")
                {
                    if (Convert.ToDecimal(dt.Rows[0]["Discount_fee"]) > 0)
                    {
                        sb.AppendFormat(@"<tr>
      <td style='width:20%;font-size:14.0pt;'><b>Concession</b></td>
      <td style='width:15%;font-size:14.0pt;'><b>{0}</b></td>
      <td style='width:25%;font-size:14.0pt;'><b>Received</b></td>
      <td style='width:40%;font-size:14.0pt; padding-right:40px;' align='right'>  <b>{1} %</b></td>
    </tr>", Convert.ToInt32(dt.Rows[0]["Discount_fee"]), decimal.Round(Convert.ToDecimal(amt), 2, MidpointRounding.AwayFromZero));
                    }
                    else
                    {
                        sb.AppendFormat(@"<tr>
                      <td style='width:25%;'></td>
                      <td style='width:20%;'></td>
                      <td style='width:30%;font-size:14.0pt;'><b>Received</b></td>
                      <td style='width:25%;font-size:14.0pt; padding-right:40px;' align='right'><b>{0}</b></td>
                    </tr>", decimal.Round(Convert.ToDecimal(amt), 2, MidpointRounding.AwayFromZero));
                    }
                    discount = ((Convert.ToDecimal(dt.Rows[0]["Discount_fee"]) / 100) * Convert.ToDecimal(dt.Rows[0]["batchtotal"]));

                }



                sb.Append("<tr><td colspan='4'>__________________________________________________________________________</td></tr>");
                //sb.Append("<tr><td colspan='4' style='border-top:solid 1px black'></td></tr>");
                if (Convert.ToInt32(dt.Rows[0]["Isdiscount"]) != 1)
                {
                    //                    sb.AppendFormat(@"<tr>
                    //		  <td style='width:32%;font-size:14.0pt;'><b>Balance Amount</b></td>
                    //		  <td style='width:15%;font-size:14.0pt;'> {0}</td>
                    //          <td style='width:35%;font-size:14.0pt;'><b>Net Balance</b> </td>
                    //          <td style='width:15%;font-size:14.0pt; padding-right:40px;' align='right'> {1}</td>
                    //      </tr>
                    //      </tr>",
                    //          decimal.Round(Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["batchtotal"]) - Convert.ToDecimal(discount) - Convert.ToDecimal(amt)), 2, MidpointRounding.AwayFromZero), decimal.Round(Convert.ToDecimal(Convert.ToDecimal(netfee) - Convert.ToDecimal(discount) - Convert.ToDecimal(amt)), 2, MidpointRounding.AwayFromZero),
                    //           decimal.Round((Convert.ToDecimal(netfee))-(Convert.ToDecimal(amt))));

                    sb.AppendFormat(@"<tr>
		  <td style='width:32%;font-size:14.0pt;'><b></b></td>
		  <td style='width:15%;font-size:14.0pt;'> </td>
          <td style='width:35%;font-size:14.0pt;'><b>Balance</b> </td>
          <td style='width:15%;font-size:14.0pt; padding-right:40px;' align='right'><b> {0}</b></td>
      </tr>
      </tr>",
          decimal.Round(Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["batchtotal"]) - Convert.ToDecimal(discount) - Convert.ToDecimal(amt)), 2, MidpointRounding.AwayFromZero), decimal.Round(Convert.ToDecimal(Convert.ToDecimal(netfee) - Convert.ToDecimal(discount) - Convert.ToDecimal(amt)), 2, MidpointRounding.AwayFromZero),
           decimal.Round((Convert.ToDecimal(netfee)) - (Convert.ToDecimal(amt))));

                }

                if (Convert.ToString(dt.Rows[0]["Currency"]).Length > 0)
                {
                    //sb.Append("<tr><td colspan='4'>__________________________________________________________________________</td></tr>");
                    sb.AppendFormat(@"<tr>
		  <td style='width:35%;font-size:14.0pt;'><b>Currency</b></td>
		  <td style='font-size:14.0pt;' colspan='3'> {0}</td>
		
	</tr>", Convert.ToString(dt.Rows[0]["Currency"]).ToUpper().PadLeft(10, ' '));
                }


                //                if (Convert.ToString(dt.Rows[0]["Latefees"]).Length > 0)
                //                                {
                //                                    //sb.Append("<tr><td colspan='4'>__________________________________________________________________________</td></tr>");
                //                                    sb.AppendFormat(@"<tr>
                //                		  <td style='width:35%;font-size:14.0pt;'>LateFee: </td>
                //                		  <td style='font-size:14.0pt;' colspan='3'> {0}</td>
                //                		
                //                	</tr>", Convert.ToString(dt.Rows[0]["latefees"]).ToUpper().PadLeft(10, ' '));
                //                }
                //                }
                else if (Convert.ToInt32(dt.Rows[0]["Isdiscount"]) == 1)
                {
                    //                    sb.AppendFormat(@"<tr>
                    //		  <td style='width:32%;font-size:14.0pt;'><b>Balance Amount</b></td>
                    //		  <td style='width:15%;font-size:14.0pt;'> 0.00</td>
                    //		 <td style='width:35%;font-size:14.0pt;'><b>Net Balance</b> </td>
                    //          <td style='width:15%;font-size:14.0pt; padding-right:40px;' align='right'> {1}</td>
                    //	</tr>", decimal.Round((Convert.ToDecimal(netfee))-(Convert.ToDecimal(amt))));

                    sb.AppendFormat(@"<tr>
		  <td style='width:32%;font-size:14.0pt;'><b> </b></td>
		  <td style='width:15%;font-size:14.0pt;'> </td>
		 <td style='width:35%;font-size:14.0pt;'><b>Balance</b> </td>
          <td style='width:15%;font-size:14.0pt; padding-right:40px;' align='right'><b> 0.00</b></td>
	</tr>", decimal.Round((Convert.ToDecimal(netfee)) - (Convert.ToDecimal(amt))));

                }
                //                if (Convert.ToInt32(dt.Rows[0]["SecurityDeposite"] == DBNull.Value ? "0" : dt.Rows[0]["SecurityDeposite"]) != 0)
                //                {
                //                    sb.Append("<tr><td colspan='4'>__________________________________________________________________________</td></tr>");
                //                    sb.AppendFormat(@"<tr>
                //		  <td style='width:35%;font-size:14.0pt;'>Security Deposit</td>
                //		  <td style='font-size:14.0pt;'> {0}.00</td>
                //		
                //	</tr>", Convert.ToInt32(dt.Rows[0]["SecurityDeposite"] == DBNull.Value ? "0" : dt.Rows[0]["SecurityDeposite"]));
                //                }


                sb.Append(@"</table></td></tr>");

                //  sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                sb.Append("<tr><td colspan='3' style='height:30px;'></td></tr>");


                if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "1")
                {
                    if (Convert.ToString(dt.Rows[0]["Isdiscount"]).ToLower() == "true" || dt.Rows[0]["Isdiscount"] == "1")
                    {
                        sb.Append("<tr><td style='width:30%; text-align: center;'><font style='font-size:14.0pt; font-family:Book Antiqua; color: red; font-weight: bold;'>THIS STUDENT IS RTE STUDENT</font></td></tr>");
                    }
                    else
                        sb.Append("<tr><td style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp; CASH</font></td></tr>");

                }
                else if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
                {
                    sb.Append("<tr><td style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp;CHEQUE</font></td></tr>");
                    // sb.Append("<tr><td colspan='3' style='width:30%;border-top:solid 1px black;'><font style='font-size:14.0pt; font-family:Book Antiqua'>Cheque No&nbsp; :" + Convert.ToString(dt.Rows[0]["cno"]).PadLeft(10, ' ') + "</font></td></tr>");
                    sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                    sb.Append("<tr><td colspan='3'><table>");
                    // card
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Cheque No. &nbsp; </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</font></td></tr>");
                    //if (Convert.ToString(dt.Rows[0]["bank"]).Length < 10)
                    //{
                    //    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper().PadLeft(10, ' ') + "</font></td>");
                    //}
                    //else
                    //{
                    //    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper().Substring(0, 10).PadLeft(10, ' ') + "</font></td>");
                    //}
                    //if (Convert.ToString(dt.Rows[0]["Branch"]).Length < 10)
                    //{
                    //    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Branch </td><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper().PadLeft(10, ' ') + "</font></td>");
                    //}
                    //else
                    //{
                    //    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Branch </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper().Substring(0, 10).PadLeft(10, ' ') + "</font></td>");
                    //}
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</font></td>");
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Branch </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() + "</font></td>");

                    sb.Append("</table></td></tr>");
                    //  sb.Append("<tr><td style='font-size:14.0pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");
                }
                else if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "4")
                {
                    sb.Append("<tr><td style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp;DD</font></td></tr>");
                    //  sb.Append("<tr><td colspan='3' style='width:30%;border-top:solid 1px black;'><font style='font-size:14.0pt; font-family:Book Antiqua'>PAYORDER&nbsp; :" + Convert.ToString(dt.Rows[0]["cno"]).PadLeft(10, ' ') + "</font></td></tr>");

                    sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                    sb.Append("<tr><td colspan='3'><table>");
                    // card
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>DD No &nbsp; </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</font></td></tr>");
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</font></td>");
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Branch </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() + "</font></td>");

                    sb.Append("</table></td></tr>");
                }
                else if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "3")
                {
                    sb.Append("<tr><td colspan='3' style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp;ONLINE</font></td></tr>");

                    // card
                    sb.Append("<tr><td style='width:30%;border-top:solid 1px black;' colspan='3'><font style='font-size:14.0pt; font-family:Book Antiqua'>Reference No. &nbsp; :" + Convert.ToString(dt.Rows[0]["cno"]) + "</font></td></tr>");

                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</font></td>");

                }

                else if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "5")
                {
                    sb.Append("<tr><td style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode : UPI</font></td></tr>");
                    sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                    sb.Append("<tr><td colspan='3'><table>");
                    // card
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Reference No. &nbsp; </td><td colspan='1'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</font></td></tr>");
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</font></td>");
                    sb.Append("</table></td></tr>");
                }
                if (Convert.ToString(discount) != "" && Convert.ToString(dt.Rows[0]["concession_reason"]) != "")
                {
                    sb.Append("<tr><td style='width:30%;><font style='font-size:14.0pt; font-family:Book Antiqua'><b>Concession Reason : &nbsp;" + Convert.ToString(dt.Rows[0]["concession_reason"]) + "</b></font></td></tr>");
                    //sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Concession Reason </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["concession_reason"]).ToUpper() + "</font></td></tr>");
                }
                if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
                {
                    sb.Append("<tr><td colspan='3' style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua; color: #d20de8e8;'>Note:If Cheque Bounced,Penalty will be Rs.500/-</font></td></tr>");
                }


                sb.Append("<tr><td style='width:30%; height:90px;'></td>");
                sb.Append("<td style='width:30%; height:90px;'><img style='width:80px; margin:0px; height:69px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/RoundStamp.jpeg")) + "\"/></td></tr>");
                sb.Append("<tr><td style='width:55%'>");
                sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman;'>Generated By:" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</font>");
                sb.Append("</td><td>");
                sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman;margin-right:0;'>Receiver's Signature </font>");

                sb.Append("</td></tr></table>");

                sb.Append("<Table border='0' cellSpacing='0' cellPadding='0' style=' font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");
                sb.Append("<tr><td height='20px'></td></tr>");
                sb.Append("<td>");
                //sb.Append("<tr style='color:red' ><td colspan='3' <font style='font-size:10.5pt;   font-family:Times New Roman; '>NOTE:" + Convert.ToString(dt.Rows[0]["Note"]) + "</font>");
                sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman; color:red;'>Note: After admission, total fees/ part of fees, once paid will not be refunded or transferable or adjustable for cancellation of admission under any circumstances.</font>");
                sb.Append("</td></tr>");
                sb.Append("</table>");

                using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false))
                {
                    sw.WriteLine(sb);
                    sw.Close();
                    sb = null;
                }
            }

        }
        catch (Exception d)
        {

        }

        return FileName + ".html";
    }

    [WebMethod]
    public static string CheckDuplicateFormNumber(string FormNumber)
    {
        string strMessage = "false";
        try
        {
            OperationClass opration = new OperationClass();
            strMessage = opration.ExecuteScalar4Command(string.Format(@"select count(*) from 
tbladmissionfeemaster where ltrim(rtrim(lower(form_number)))=ltrim(rtrim(lower('{0}'))) and acadmic_year={1}
and isnull(iscancelled,0)=0", FormNumber, HttpContext.Current.Session["Year"]));
            if (strMessage != "0" && strMessage != "")
                strMessage = "true";

        }
        catch (Exception ex)
        {
            return ex.Message.ToString();
        }
        return strMessage;
    }

    [WebMethod]
    public static string CheckDuplicateFormNumberOnUpdation(string FormNumber, string Applicant)
    {
        string strMessage = "false";
        try
        {
            OperationClass opration = new OperationClass();
            strMessage = opration.ExecuteScalar4Command(string.Format(@"if exists 
(select * from tbladmissionfeemaster where form_number='{0}' and acadmic_year={1})
begin
select count(*) from tbladmissionfeemaster where form_number='{0}' and acadmic_year={1}
end
else
begin
select -2
end 
", FormNumber, HttpContext.Current.Session["Year"]));
            if (Convert.ToInt32(strMessage) > 1)
                strMessage = "true";
            else
                strMessage = "false";
        }
        catch (Exception ex)
        {
            return ex.Message.ToString();
        }
        return strMessage;
    }

    [WebMethod]
    public static string CheckDuplicateStudentCode(string StudentCode)
    {
        string strMessage = "True";
        string m = "0";
        try
        {
            if (StudentCode.ToString().ToUpper() != "NEW" && StudentCode.ToString().ToUpper() != "")
            {
                OperationClass opration = new OperationClass();

                //                string slqDuplicate = string.Format(@"select distinct iscancelled from 
                //tbladmissionfeemaster where ltrim(rtrim(lower(applicant_Type)))=ltrim(rtrim(lower('{0}'))) and 
                //acadmic_year={1} and isnull(iscancelled,0)=0 or isnull(iscancelled,0)=1 ", StudentCode, HttpContext.Current.Session["Year"]);

                //                strMessage = opration.ExecuteScalar4Command(string.Format(@"select distinct iscancelled from 
                //tbladmissionfeemaster where ltrim(rtrim(lower(applicant_Type)))=ltrim(rtrim(lower('{0}'))) and 
                //acadmic_year={1} and isnull(iscancelled,0)=0 or isnull(iscancelled,0)=1 ", StudentCode, HttpContext.Current.Session["Year"]));

                //                string slqDuplicate = string.Format(@"select distinct iscancelled from 
                //tbladmissionfeemaster where ltrim(rtrim(lower(applicant_Type)))=ltrim(rtrim(lower('{0}'))) and 
                //acadmic_year={1} and isnull(iscancelled,0)=0 or isnull(iscancelled,0)=1 ", StudentCode, HttpContext.Current.Session["Year"]);


                strMessage = opration.ExecuteScalar4Command(string.Format(@"if exists( select distinct iscancelled from 
tbladmissionfeemaster where ltrim(rtrim(lower(applicant_Type)))=ltrim(rtrim(lower('{0}'))) and 
acadmic_year={1} and (isnull(iscancelled,0)=0 or isnull(iscancelled,0)=1))begin Select 1 end else begin select 0 end", StudentCode, HttpContext.Current.Session["Year"]));


                DataTable dt = opration.GetTable4Command(strMessage);

                if (strMessage == "True")
                {
                    m = "1";
                }
                else { m = "0"; }

                //DataTable dt = opration.GetTable4Command(slqDuplicate);
                //strMessage = opration.ExecuteScalar4Command(slqDuplicate);
                //if (strMessage == "1")
                //{
                //    strMessage = "true";
                //}
                //else
                //{
                //    strMessage = "false";
                //}
                //else if (StudentCode.ToString().ToUpper() == "")
                //{
                //    strMessage = "true";
                //}
                //else
                //    strMessage = "false";
            }
        }
        catch (Exception ex)
        {
            return ex.Message.ToString();
        }
        return m;
    }


    [WebMethod]
    public static string CheckDuplicateStudentCode1(string StudentCode)
    {
        string strMessage = "false";
        try
        {
            if (StudentCode.ToString().ToUpper() != "NEW" && StudentCode.ToString().ToUpper() != "")
            {
                OperationClass opration = new OperationClass();
                string slqDuplicate = string.Format(@"select count(*) from 
tbladmissionfeemaster where ltrim(rtrim(lower(applicant_Type)))=ltrim(rtrim(lower('{0}'))) and 
acadmic_year={1} and isnull(iscancelled,0)=1", StudentCode, HttpContext.Current.Session["Year"]);
                strMessage = opration.ExecuteScalar4Command(slqDuplicate);
                if (strMessage != "0" && strMessage != "")
                    strMessage = "true";
            }
            else if (StudentCode.ToString().ToUpper() == "")
            {
                strMessage = "true";
            }
            else
                strMessage = "false";
        }
        catch (Exception ex)
        {
            return ex.Message.ToString();
        }
        return strMessage;
    }

    [WebMethod]
    public static string GetRollNumber(string BatchID, string ClassID, string Division)
    {
        string strMessage = "1";
        try
        {
            OperationClass opration = new OperationClass();

            string sql_getroll = string.Format(@"select isnull(max(roll_number),0)+1 from 
tbladmissionfeemaster where Batch_code='{0}' and class_name ='{1}' and upper(Division)='{3}' and acadmic_year={2}",
 BatchID, ClassID, HttpContext.Current.Session["Year"], Division.ToUpper());
            strMessage = opration.ExecuteScalar4Command(sql_getroll);
        }
        catch (Exception ex)
        {
            return ex.Message.ToString();
        }
        return strMessage;
    }

    [WebMethod]
    public static string CheckDuplicateRollNumber(string RollNumber, string batchid, string classid, string Division)
    {
        string strMessage = "false";
        try
        {
            OperationClass opration = new OperationClass();
            strMessage = opration.ExecuteScalar4Command(string.Format(@"select count(*) from tbladmissionfeemaster where 
ltrim(rtrim(lower(roll_number)))=ltrim(rtrim(lower('{0}'))) and acadmic_year={1} and isnull(iscancelled,0)=0  and batch_id={2} and class_id={3}",
 RollNumber, HttpContext.Current.Session["Year"], batchid, classid));
            if (strMessage != "0" && strMessage != "")
                strMessage = "true";

        }
        catch (Exception ex)
        {
            return ex.Message.ToString();
        }
        return strMessage;
    }

    [WebMethod]
    public static List<string> GetdetailsOnStudentEnter(string student)
    {
        OperationClass operation = new OperationClass();
        List<string> ilist = new List<string>();
        try
        {
            string condition = "";

            if (student.Trim() != "")
            {
                if (student.ToLower() != "new")
                {
                    condition = condition + " and student_code =" + student.ToLower().Trim();
                }
                //string sqlGEtStudentCode = string.Format(@"select student_code code,upper(A.Name) Name ,upper(a.Father_Name) Father_Name, upper(a.Surname) Surname ,
                //upper(b.GR_Number) GR_Number,Class_ID,batchcode,b.acadmic_year from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c 
                //where b.batch_id=c.batch_id and convert(varchar,student_code)=applicant_type and ispassed=1 and isRenewed=0 and isnull(iscancelled,0)=1 
                //{0}", condition);
                string sqlGEtStudentCode = string.Format(@"if not exists(select * form tbladmissionfeemaster where applicant_type='{1}'
and acadmic_year={2}) begin select student_code code,upper(A.Name) Name ,upper(a.Father_Name) Father_Name, upper(a.Surname) Surname ,
upper(b.GR_Number) GR_Number,Class_ID,b.acadmic_year from tblstudentmaster a,tbladmissionfeemaster b 
where b.batch_id=c.batch_id and convert(varchar,student_code)=applicant_type and isnull(iscancelled,0)=0 {0}
end
else
select -2 end ", condition, student,
HttpContext.Current.Session["Year"]);
                DataTable dtadmission = operation.GetTable4Command(sqlGEtStudentCode);
                if (dtadmission.Rows.Count > 0)
                {
                    foreach (DataRow row in dtadmission.Rows)
                    {
                        ilist.Add(Convert.ToString(row["code"]).ToLower() + "|" + Convert.ToString(row["Name"]) + "|"
                        + Convert.ToString(row["Father_name"]) + "|" + Convert.ToString(row["surname"]) + "|"
                        + Convert.ToString(row["GR_Number"]));
                        BusinessEntities bussiness = new BusinessEntities();
                        //bussiness.StudentCode = Convert.ToString(row["code"]).ToLower();
                        //bussiness.Name = Convert.ToString(row["Name"]);
                        //bussiness.FatherName = Convert.ToString(row["Father_name"]);
                        //bussiness.SurName = Convert.ToString(row["surname"]);
                        //bussiness.GRNumber = Convert.ToString(row["GR_Number"]);
                        //bussiness.Class = Convert.ToInt32(row["class_ID"]);
                        //string ClassID = operation.ExecuteScalar4Command(string.Format(@"select class_id from tblclassmaster where acadmic_year={0} and class in(select distinct class from tblclassmaster where class_id={1} and acadmic_year={2})", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(row["class_ID"]), Convert.ToString(row["acadmic_year"])));
                        //bussiness.strClass = ClassID;
                        //bussiness.BatchCode = Convert.ToString(row["batchcode"]);
                        //ilist.Add(bussiness);
                    }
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
    public static decimal GetUniformFees(string Uniformtype, string size, string admissiontype)
    {
        decimal amount = 0;
        try
        {
            OperationClass operationclass = new OperationClass();
            string sql = "";
            if (admissiontype.ToUpper().Trim() == "NEW")
                sql = string.Format(@"select isnull(newamount,'0.00') from tbluniformfeemasternew where lower(uniform_type)=lower('{0}') and
lower(size)=lower('{1}') and acadmic_year={2}", Uniformtype, size, Convert.ToInt32(HttpContext.Current.Session["year"]));

            else
                sql = string.Format(@"select isnull(newamount,'0.00') from tbluniformfeemasternew where lower(uniform_type)=lower('{0}') and 
lower(size)=lower('{1}') and acadmic_year={2}", Uniformtype, size, Convert.ToInt32(HttpContext.Current.Session["year"]));
            string stramt = operationclass.ExecuteScalar4Command(sql);
            amount = Convert.ToDecimal(stramt == "" ? "0.00" : stramt);
        }
        catch (Exception)
        {

            return amount;
        }
        return amount;
    }

    [WebMethod]
    public static decimal GetBookFees(string Booktype, string class_id, string admissiontype)
    {
        decimal amount = 0;
        try
        {
            OperationClass operationclass = new OperationClass();

            string sql = "";

            sql = string.Format(@"select isnull(newamount,'0.00') from tblbooktypefeemaster where BookTypeID={0} and 
                class_name=ltrim(rtrim('{1}'))  and acadmic_year={2}", Booktype, class_id, Convert.ToInt32(HttpContext.Current.Session["year"]));
            string stramt = operationclass.ExecuteScalar4Command(sql);
            amount = Convert.ToDecimal(stramt == "" ? "0.00" : stramt);
        }
        catch (Exception)
        {
            return amount;
        }
        return amount;
    }

    [WebMethod]
    public static Int32 DeleteNewAdmssion(string Applicant, string ReceiptNo, string BatchID, string Classid, string Roll_Number, string Division, string admissiontype, string form_number)
    {
        OperationClass oc = new OperationClass();
        Int32 val = 0;
        string a = "1";
        string sql_renew_Admission = "", sqlstudent_master = "", sqlfee_master = "", result = "";
        try
        {
            result = oc.SendMailAfterDeletion(Applicant, BatchID, Classid, a, ReceiptNo, Roll_Number);
            if (result == "true")
            {
                sql_renew_Admission = string.Format(@"delete from tbladmissionfeemaster where applicant_Type='{0}' and Receipt_No={1}
and acadmic_year={2} and batch_id={3} and class_id={4} and roll_number={5} and division='{6}'
and form_number='{7}'", Applicant, ReceiptNo, HttpContext.Current.Session["Year"], BatchID, Classid, Roll_Number, Division, form_number);
                val = oc.Insert4Command(sql_renew_Admission);
                if (Applicant.ToString().ToUpper() != "NEW")
                {
                    sqlstudent_master = oc.ExecuteScalar4Command(string.Format(@"delete from tblstudentmaster where student_code={0} 
                    and acadmic_year={1}", Applicant, HttpContext.Current.Session["Year"]));
                    val += Convert.ToInt32(oc.Insert4Command(sqlstudent_master));
                    sqlfee_master = oc.ExecuteScalar4Command(string.Format(@"delete from tblfeemaster where applicant_no={0} and 
                    acadmic_year={1}", Applicant, HttpContext.Current.Session["Year"]));
                    val += Convert.ToInt32(oc.Insert4Command(sqlstudent_master));
                }
            }
            else
            {
                val = 0;
            }
        }
        catch (Exception)
        {
            val = 0;
        }
        return val;
    }

    [WebMethod]
    public static List<BusinessEntities> GetBookTypeWithClass(string batchcode, string classname)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {

            string selectstatment = string.Format(@"select booktype,category_id from tblBookTypeMaster where category_id in (select booktypeid from 
tblbooktypefeeMaster where batchcode='{0}' and class_name=ltrim(rtrim('{1}')) and acadmic_year={2})", batchcode, classname, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.BookType = Convert.ToString(rows["BookType"]).ToUpper();
                    business.ID = Convert.ToInt32(rows["ID"]);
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
    public static List<BusinessEntities> GetUniformTypeWithClass(string batchcode, string classid)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sqlgetbatchid = string.Format(@"select batch_id from tblbatchmaster where
            batchcode='{0}' and acadmic_year={1}", batchcode, HttpContext.Current.Session["Year"]);
            string batchcodeid = opration.ExecuteScalar4Command(sqlgetbatchid);
            string selectstatment = string.Format(@"select booktype from tblBookTypeMaster where id in (select booktypeid from 
tblbooktypefeeMaster where batchcode='{0}' and class_name={1} and acadmic_year={2})", batchcodeid, classid, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.UniformType = Convert.ToString(rows["Type"]).ToUpper();
                    business.ID = Convert.ToInt32(rows["ID"]);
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
    public static List<BusinessEntities> GetUniformType()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select type,id from tblUniformTypeMaster where id in
(select uniform_type from tblUniformFeeMasterNew where acadmic_year={0})
", Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.UniformType = Convert.ToString(rows["Type"]).ToUpper();
                    business.ID = Convert.ToInt32(rows["ID"]);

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
    public static string divstudent(string Batchcode, int rollnumber)
    {
        string strresult = "0", maxstudupdate = "0";
        try
        {
            OperationClass operation = new OperationClass();
            strresult = operation.ExecuteScalar4Command(
                string.Format(@"if not exists(select b.hiddenmaxstudent,a.division from tbladmissionfeemaster a, tblclassmaster b where b.hiddenmaxstudent={0} and a.acadmic_year={1} and a.batchcode=b.batchcode and a.class_name=b.class_name)
begin insert into tblclassmaster (MaxStudentPerClas) values ('{2}') end", Convert.ToInt32(HttpContext.Current.Session["UserID"]), rollnumber));

            maxstudupdate = string.Format(@"update tblclassmaster set hiddenmaxstudent={1}-{2} where Batchcode='{0}'and classname='{3}'", Batchcode, rollnumber);
            operation.ExecuteScalar4Command(maxstudupdate);
        }
        catch (Exception ex)
        {
            return null;
        }
        return Batchcode;

    }



    [WebMethod]
    public static string getlimitofstudent(string Batch, string standard, string division)
    {
        OperationClass operation = new OperationClass();
        string strresult = "0", maxstudupdate = "0";
        string right = "0";
        try
        {
            // string strresult = "0", maxstudupdate = "0";
            //strresult = opration.ExecuteScalar4Command(
            //    string.Format(@"select Current_Strength from tblbatchmaster where Batchcode='{0}' and Batch_for='{1}'",Batch,Standard,division, Convert.ToInt32(HttpContext.Current.Session["UserID"])));

            strresult = operation.ExecuteScalar4Command(
               string.Format(@"select sum(hiddenmaxstudent) from tblclassmaster where Batchcode='{0}' and Class_Name='{1}' and division='{2}' and Acadmic_year={3}", Batch, standard, division, Convert.ToInt32(HttpContext.Current.Session["year"])));


            maxstudupdate = operation.ExecuteScalar4Command(
             string.Format(@"select count(Acadmic_Year) Admissiontaken from tbladmissionfeemaster where Batch_code='{0}' and Class_Name='{1}'
and division='{2}' and Acadmic_year={3}", Batch, standard, division, Convert.ToInt32(HttpContext.Current.Session["year"])));

            //       maxstudupdate = string.Format(@"update tblclassmaster set hiddenmaxstudent={1}-{2} where Batchcode='{0}'and classname='{3}'", Batchcode, rollnumber);
            //operation.ExecuteScalar4Command(maxstudupdate);

            if (Convert.ToInt32(maxstudupdate) <= Convert.ToInt32(strresult))
            {
                right = "1";
            }
            else
            {
                right = "2";
            }



        }
        catch (Exception ex)
        {
            return null;
        }
        return right;

    }

    //    [WebMethod]
    //    public static List<BusinessEntities> getlimitofstudent(string Batch, string Standard, string division)
    //    {
    //        List<BusinessEntities> ilist = new List<BusinessEntities>();
    //        OperationClass opration = new OperationClass();
    //        try
    //        {
    //            string strresult = "0", maxstudupdate = "0";
    //            //strresult = opration.ExecuteScalar4Command(
    //            //    string.Format(@"select Current_Strength from tblbatchmaster where Batchcode='{0}' and Batch_for='{1}'",Batch,Standard,division, Convert.ToInt32(HttpContext.Current.Session["UserID"])));

    //            strresult = opration.ExecuteScalar4Command(
    //               string.Format(@"select sum(hiddenmaxstudent) from tblclassmaster where Batchcode='{0}' and Class_Name='{1}' and division='{2}' and Acadmic_year={3}", Batch, Standard, division, Convert.ToInt32(HttpContext.Current.Session["year"])));


    //            maxstudupdate = opration.ExecuteScalar4Command(
    //             string.Format(@"select count(Acadmic_Year) Admissiontaken from tbladmissionfeemaster where Batch_code='{0}' and Class_Name='{1}'
    //and division='{3}' and Acadmic_year={3}", Batch, Standard, division, Convert.ToInt32(HttpContext.Current.Session["year"])));


    //            BusinessEntities business = new BusinessEntities();

    //            if (Convert.ToInt32(maxstudupdate) <= Convert.ToInt32(strresult))
    //            {

    //                business.Class = 1;

    //            }
    //            else 
    //            { 
    //                business.Class = 1;
    //            }



    //            //if (dt.Rows.Count > 0)
    //            //{
    //            //    foreach (DataRow rows in dt.Rows)
    //            //    {
    //            //        BusinessEntities business = new BusinessEntities();

    //            //        business.strClass = Convert.ToString(rows["Class_Name"]).ToUpper();
    //            //        business.Class = Convert.ToInt32(rows["class_id"]);
    //            //        business.Division = Convert.ToString(rows["division"]).ToUpper();
    //            //        business.BatchCode = Convert.ToString(rows["batchcode"]).ToUpper();
    //            //        ilist.Add(business);
    //            //    }
    //            //}
    //        }
    //        catch (Exception)
    //        {
    //        }
    //        return ilist;
    //    }


    [WebMethod]
    public static List<BusinessEntities> GetClassDetails(string Batchcode, string Class, string Code)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select b.batchcode,Class_Name,isnull(Roman_keyword,0) Roman_Keyword,MaxStudentPerClas,
Admission_Fee,Tution_Fee,Term_FeeI,Term_FeeII,ITLabfee,other_fee,total_fee,month_fee,Bookfee,SchoolActivities,Sportsfee,formfee,noofcomputermonth,
MaterialCharge,idcard,isnull(Schoolfund,0) 'Schoolfund',SecurityDeposit
from tblbatchmaster b,tblclassmaster c
where b.batchcode  =c.batchcode  and convert(varchar,batch_for)  
=convert(varchar,class_name)  and b.batchcode='{0}' and class_Name='{1}' and batch_for='{1}' and b.acadmic_year={2} 
", Batchcode, Class, Convert.ToInt32(HttpContext.Current.Session["year"]));

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.BatchCode = Convert.ToString(rows["batchcode"]);
                    business.ClassFor = Convert.ToString(rows["Class_Name"]);
                    business.Remark1 = Convert.ToString(rows["Roman_keyword"]);
                    business.MaxstudentClass = Convert.ToInt16(rows["MaxStudentPerClas"] == DBNull.Value ? 0 : rows["MaxStudentPerClas"]);
                    if (Code.ToUpper() == "NEW")
                    {
                        business.PaidFeeNEW = Convert.ToDecimal(rows["formfee"] == DBNull.Value ? 0 : rows["formfee"]);
                    }
                    ////else if (Convert.ToString(rows["Roman_Keyword"]).ToUpper() == "NR")
                    ////{
                    ////    business.PaidFeeNEW = Convert.ToDecimal(rows["formfee"] == DBNull.Value ? 0 : rows["formfee"]);
                    ////}
                    else if (Convert.ToString(rows["Roman_Keyword"]).ToUpper() == "I")
                    {
                        business.PaidFeeNEW = Convert.ToDecimal(rows["formfee"] == DBNull.Value ? 0 : rows["formfee"]);
                    }
                    else if (Convert.ToString(rows["Roman_Keyword"]).ToUpper() == "V")
                    {
                        business.PaidFeeNEW = Convert.ToDecimal(rows["formfee"] == DBNull.Value ? 0 : rows["formfee"]);

                    }
                    else if (Convert.ToString(rows["Roman_Keyword"]).ToUpper() == "XI-COMMERCE")
                    {
                        business.PaidFeeNEW = Convert.ToDecimal(rows["formfee"] == DBNull.Value ? 0 : rows["formfee"]);
                    }
                    if (Code.ToUpper() == "NEW")
                    {
                        business.AccountId = Convert.ToInt16(rows["SecurityDeposit"] == DBNull.Value ? 0 : rows["SecurityDeposit"]);
                        business.GrandBalance = Convert.ToDecimal(rows["Schoolfund"]);
                    }
                    else
                    {
                        int sd = 0;
                        decimal sf = 0;
                        business.AccountId = sd;
                        business.GrandBalance = sf;

                    }

                    if (Code.ToUpper() == "NEW")
                    //if (Code.ToUpper() == "NEW" )
                    {
                        business.AdmissionFee = Convert.ToDecimal(rows["Admission_Fee"]);

                    }
                    else if (Convert.ToString(rows["Roman_Keyword"]).ToUpper() == "I" || Convert.ToString(rows["Roman_Keyword"]).ToUpper() == "IX")
                    {
                        business.AdmissionFee = Convert.ToDecimal(rows["Admission_Fee"]);
                    }

                    //Commented NK
                    else if (Convert.ToString(rows["Roman_Keyword"]).ToUpper() == "XII-COMMERCE" || Convert.ToString(rows["Roman_Keyword"]).ToUpper() == "XI-COMMERCE" || Convert.ToString(rows["Roman_Keyword"]).ToUpper() == "XI-SCIENCE" || Convert.ToString(rows["Roman_Keyword"]).ToUpper() == "XII-SCIENCE" || Convert.ToString(rows["Roman_Keyword"]).ToUpper() == "XII-ARTS" || Batchcode == "JR.COLLEGE")
                    {
                        business.AdmissionFee = Convert.ToDecimal(rows["Admission_Fee"]);
                    }


                    else
                    {
                        decimal amount, fund;
                        amount = 0; fund = 0;
                        business.AdmissionFee = amount;
                        business.GrandBalance = fund;


                    }
                    //business.TutionFee=Convert.ToDecimal(rows["Tution_Fee"]);
                    business.TermFee = Convert.ToDecimal(rows["Term_FeeI"] == DBNull.Value ? 0 : rows["Term_FeeI"] == null ? 0 : rows["Term_FeeI"]);
                    business.TermFee2 = Convert.ToDecimal(rows["Term_FeeII"] == DBNull.Value ? 0 : rows["Term_FeeII"] == null ? 0 : rows["Term_FeeII"]);
                    business.calenderfee = Convert.ToDecimal(rows["MaterialCharge"] == DBNull.Value ? 0 : rows["MaterialCharge"] == null ? 0 : rows["MaterialCharge"]);
                    business.IDCardFee = Convert.ToDecimal(rows["IDCard"] == DBNull.Value ? 0 : rows["IDCard"] == null ? 0 : rows["IDCard"]);
                    business.ComputerFee = Convert.ToDecimal(rows["ITLabfee"] == DBNull.Value ? 0 : rows["ITLabfee"] == null ? 0 : rows["ITLabfee"]);
                    business.TutionFee = Convert.ToDecimal(rows["Tution_Fee"] == DBNull.Value ? 0 : rows["Tution_Fee"] == null ? 0 : rows["Tution_Fee"]);
                    business.OtherFee = Convert.ToDecimal(rows["other_Fee"] == DBNull.Value ? 0 : rows["other_Fee"] == null ? 0 : rows["other_Fee"]);
                    //if (Code.ToUpper() != "NEW" )
                    if (Code.ToUpper() != "NEW" && Convert.ToString(rows["Roman_Keyword"]).ToUpper() == "NR")
                    {
                        business.TotalFee = (Convert.ToDecimal(rows["total_Fee"] == DBNull.Value ? 0 : rows["total_Fee"] == null ? 0 : rows["total_Fee"])) - (Convert.ToDecimal(rows["Admission_Fee"]) + Convert.ToDecimal(rows["Schoolfund"] == DBNull.Value ? 0 : rows["Schoolfund"] == null ? 0 : rows["Schoolfund"]) + Convert.ToDecimal(rows["formfee"] == DBNull.Value ? 0 : rows["formfee"] == null ? 0 : rows["formfee"]) + Convert.ToDecimal(rows["SecurityDeposit"] == DBNull.Value ? 0 : rows["SecurityDeposit"] == null ? 0 : rows["SecurityDeposit"]));
                    }
                    else if (Code.ToUpper() != "NEW" && Convert.ToString(rows["Roman_Keyword"]).ToUpper() == "JR")
                    {
                        business.TotalFee = (Convert.ToDecimal(rows["total_Fee"] == DBNull.Value ? 0 : rows["total_Fee"] == null ? 0 : rows["total_Fee"])) - (Convert.ToDecimal(rows["Admission_Fee"]) + Convert.ToDecimal(rows["Schoolfund"] == DBNull.Value ? 0 : rows["Schoolfund"] == null ? 0 : rows["Schoolfund"]) + Convert.ToDecimal(rows["formfee"] == DBNull.Value ? 0 : rows["formfee"] == null ? 0 : rows["formfee"]) + Convert.ToDecimal(rows["SecurityDeposit"] == DBNull.Value ? 0 : rows["SecurityDeposit"] == null ? 0 : rows["SecurityDeposit"]));
                    }
                    else if (Code.ToUpper() != "NEW" && Convert.ToString(rows["Roman_Keyword"]).ToUpper() == "SR")
                    {
                        business.TotalFee = (Convert.ToDecimal(rows["total_Fee"] == DBNull.Value ? 0 : rows["total_Fee"] == null ? 0 : rows["total_Fee"])) - (Convert.ToDecimal(rows["Admission_Fee"]) + Convert.ToDecimal(rows["Schoolfund"] == DBNull.Value ? 0 : rows["Schoolfund"] == null ? 0 : rows["Schoolfund"]) + Convert.ToDecimal(rows["formfee"] == DBNull.Value ? 0 : rows["formfee"] == null ? 0 : rows["formfee"]) + Convert.ToDecimal(rows["SecurityDeposit"] == DBNull.Value ? 0 : rows["SecurityDeposit"] == null ? 0 : rows["SecurityDeposit"]));
                    }


                    else if (Code.ToUpper() != "NEW" && Convert.ToString(rows["Roman_Keyword"]).ToUpper() == "II")
                    {
                        business.TotalFee = (Convert.ToDecimal(rows["total_Fee"] == DBNull.Value ? 0 : rows["total_Fee"] == null ? 0 : rows["total_Fee"])) - (Convert.ToDecimal(rows["Admission_Fee"]) + Convert.ToDecimal(rows["Schoolfund"] == DBNull.Value ? 0 : rows["Schoolfund"] == null ? 0 : rows["Schoolfund"]) + Convert.ToDecimal(rows["formfee"] == DBNull.Value ? 0 : rows["formfee"] == null ? 0 : rows["formfee"]) + Convert.ToDecimal(rows["SecurityDeposit"] == DBNull.Value ? 0 : rows["SecurityDeposit"] == null ? 0 : rows["SecurityDeposit"]));
                    }
                    else if (Code.ToUpper() != "NEW" && Convert.ToString(rows["Roman_Keyword"]).ToUpper() == "III")
                    {
                        business.TotalFee = (Convert.ToDecimal(rows["total_Fee"] == DBNull.Value ? 0 : rows["total_Fee"] == null ? 0 : rows["total_Fee"])) - (Convert.ToDecimal(rows["Admission_Fee"]) + Convert.ToDecimal(rows["Schoolfund"] == DBNull.Value ? 0 : rows["Schoolfund"] == null ? 0 : rows["Schoolfund"]) + Convert.ToDecimal(rows["formfee"] == DBNull.Value ? 0 : rows["formfee"] == null ? 0 : rows["formfee"]) + Convert.ToDecimal(rows["SecurityDeposit"] == DBNull.Value ? 0 : rows["SecurityDeposit"] == null ? 0 : rows["SecurityDeposit"]));
                    }
                    else if (Code.ToUpper() != "NEW" && Convert.ToString(rows["Roman_Keyword"]).ToUpper() == "IV")
                    {
                        business.TotalFee = (Convert.ToDecimal(rows["total_Fee"] == DBNull.Value ? 0 : rows["total_Fee"] == null ? 0 : rows["total_Fee"])) - (Convert.ToDecimal(rows["Admission_Fee"]) + Convert.ToDecimal(rows["Schoolfund"] == DBNull.Value ? 0 : rows["Schoolfund"] == null ? 0 : rows["Schoolfund"]) + Convert.ToDecimal(rows["formfee"] == DBNull.Value ? 0 : rows["formfee"] == null ? 0 : rows["formfee"]) + Convert.ToDecimal(rows["SecurityDeposit"] == DBNull.Value ? 0 : rows["SecurityDeposit"] == null ? 0 : rows["SecurityDeposit"]));
                    }
                    else if (Code.ToUpper() != "NEW" && Convert.ToString(rows["Roman_Keyword"]).ToUpper() == "VI")
                    {
                        business.TotalFee = (Convert.ToDecimal(rows["total_Fee"] == DBNull.Value ? 0 : rows["total_Fee"] == null ? 0 : rows["total_Fee"])) - (Convert.ToDecimal(rows["Admission_Fee"]) + Convert.ToDecimal(rows["Schoolfund"] == DBNull.Value ? 0 : rows["Schoolfund"] == null ? 0 : rows["Schoolfund"]) + Convert.ToDecimal(rows["formfee"] == DBNull.Value ? 0 : rows["formfee"] == null ? 0 : rows["formfee"]) + Convert.ToDecimal(rows["SecurityDeposit"] == DBNull.Value ? 0 : rows["SecurityDeposit"] == null ? 0 : rows["SecurityDeposit"]));
                    }

                    else if (Code.ToUpper() != "NEW" && Convert.ToString(rows["Roman_Keyword"]).ToUpper() == "VII")
                    {
                        business.TotalFee = (Convert.ToDecimal(rows["total_Fee"] == DBNull.Value ? 0 : rows["total_Fee"] == null ? 0 : rows["total_Fee"])) - (Convert.ToDecimal(rows["Admission_Fee"]) + Convert.ToDecimal(rows["Schoolfund"] == DBNull.Value ? 0 : rows["Schoolfund"] == null ? 0 : rows["Schoolfund"]) + Convert.ToDecimal(rows["formfee"] == DBNull.Value ? 0 : rows["formfee"] == null ? 0 : rows["formfee"]) + Convert.ToDecimal(rows["SecurityDeposit"] == DBNull.Value ? 0 : rows["SecurityDeposit"] == null ? 0 : rows["SecurityDeposit"]));
                    }

                    else if (Code.ToUpper() != "NEW" && Convert.ToString(rows["Roman_Keyword"]).ToUpper() == "VIII")
                    {
                        business.TotalFee = (Convert.ToDecimal(rows["total_Fee"] == DBNull.Value ? 0 : rows["total_Fee"] == null ? 0 : rows["total_Fee"])) - (Convert.ToDecimal(rows["Admission_Fee"]) + Convert.ToDecimal(rows["Schoolfund"] == DBNull.Value ? 0 : rows["Schoolfund"] == null ? 0 : rows["Schoolfund"]) + Convert.ToDecimal(rows["formfee"] == DBNull.Value ? 0 : rows["formfee"] == null ? 0 : rows["formfee"]) + Convert.ToDecimal(rows["SecurityDeposit"] == DBNull.Value ? 0 : rows["SecurityDeposit"] == null ? 0 : rows["SecurityDeposit"]));
                    }

                    //else if (Code.ToUpper() != "NEW" && Convert.ToString(rows["Roman_Keyword"]).ToUpper() == "IX")
                    //{
                    //    business.TotalFee = (Convert.ToDecimal(rows["total_Fee"] == DBNull.Value ? 0 : rows["total_Fee"] == null ? 0 : rows["total_Fee"])) - (Convert.ToDecimal(rows["Admission_Fee"]) + Convert.ToDecimal(rows["Schoolfund"] == DBNull.Value ? 0 : rows["Schoolfund"] == null ? 0 : rows["Schoolfund"]) + Convert.ToDecimal(rows["formfee"] == DBNull.Value ? 0 : rows["formfee"] == null ? 0 : rows["formfee"]) + Convert.ToDecimal(rows["SecurityDeposit"] == DBNull.Value ? 0 : rows["SecurityDeposit"] == null ? 0 : rows["SecurityDeposit"]));
                    //}

                    else if (Code.ToUpper() != "NEW" && Convert.ToString(rows["Roman_Keyword"]).ToUpper() == "IX")
                    {
                        business.TotalFee = (Convert.ToDecimal(rows["total_Fee"] == DBNull.Value ? 0 : rows["total_Fee"] == null ? 0 : rows["total_Fee"])) - (Convert.ToDecimal(rows["Schoolfund"] == DBNull.Value ? 0 : rows["Schoolfund"] == null ? 0 : rows["Schoolfund"]) + Convert.ToDecimal(rows["formfee"] == DBNull.Value ? 0 : rows["formfee"] == null ? 0 : rows["formfee"]) + Convert.ToDecimal(rows["SecurityDeposit"] == DBNull.Value ? 0 : rows["SecurityDeposit"] == null ? 0 : rows["SecurityDeposit"]));
                    }




                    else if (Code.ToUpper() != "NEW" && Convert.ToString(rows["Roman_Keyword"]).ToUpper() == "X")
                    {
                        business.TotalFee = (Convert.ToDecimal(rows["total_Fee"] == DBNull.Value ? 0 : rows["total_Fee"] == null ? 0 : rows["total_Fee"])) - (Convert.ToDecimal(rows["Admission_Fee"]) + Convert.ToDecimal(rows["Schoolfund"] == DBNull.Value ? 0 : rows["Schoolfund"] == null ? 0 : rows["Schoolfund"]) + Convert.ToDecimal(rows["formfee"] == DBNull.Value ? 0 : rows["formfee"] == null ? 0 : rows["formfee"]) + Convert.ToDecimal(rows["SecurityDeposit"] == DBNull.Value ? 0 : rows["SecurityDeposit"] == null ? 0 : rows["SecurityDeposit"]));
                    }
                    else if (Code.ToUpper() != "NEW" && Convert.ToString(rows["Roman_Keyword"]).ToUpper() == "PG")
                    {
                        //  business.TotalFee = (Convert.ToDecimal(rows["total_Fee"] == DBNull.Value ? 0 : rows["total_Fee"] == null ? 0 : rows["total_Fee"])) - (Convert.ToDecimal(rows["Schoolfund"] == DBNull.Value ? 0 : rows["Schoolfund"] == null ? 0 : rows["Schoolfund"]));
                        business.TotalFee = (Convert.ToDecimal(rows["total_Fee"] == DBNull.Value ? 0 : rows["total_Fee"] == null ? 0 : rows["total_Fee"])) - (Convert.ToDecimal(rows["Schoolfund"] == DBNull.Value ? 0 : rows["Schoolfund"] == null ? 0 : rows["Schoolfund"]) + Convert.ToDecimal(rows["SecurityDeposit"] == DBNull.Value ? 0 : rows["SecurityDeposit"] == null ? 0 : rows["SecurityDeposit"]));

                    }
                    else if (Code.ToUpper() != "NEW" && Convert.ToString(rows["Roman_Keyword"]).ToUpper() == "I")
                    {
                        business.TotalFee = (Convert.ToDecimal(rows["total_Fee"] == DBNull.Value ? 0 : rows["total_Fee"] == null ? 0 : rows["total_Fee"])) - (Convert.ToDecimal(rows["Schoolfund"] == DBNull.Value ? 0 : rows["Schoolfund"] == null ? 0 : rows["Schoolfund"]) + Convert.ToDecimal(rows["SecurityDeposit"] == DBNull.Value ? 0 : rows["SecurityDeposit"] == null ? 0 : rows["SecurityDeposit"]));
                    }
                    else if (Code.ToUpper() != "NEW" && Convert.ToString(rows["Roman_Keyword"]).ToUpper() == "V")
                    {
                        business.TotalFee = (Convert.ToDecimal(rows["total_Fee"] == DBNull.Value ? 0 : rows["total_Fee"] == null ? 0 : rows["total_Fee"])) - Convert.ToDecimal(rows["SecurityDeposit"] == DBNull.Value ? 0 : rows["SecurityDeposit"] == null ? 0 : rows["SecurityDeposit"]);
                    }
                    else if (Code.ToUpper() != "NEW" && Convert.ToString(rows["Roman_Keyword"]).ToUpper() == "XI-COMMERCE")
                    {
                        business.TotalFee = (Convert.ToDecimal(rows["total_Fee"] == DBNull.Value ? 0 : rows["total_Fee"] == null ? 0 : rows["total_Fee"])) - (Convert.ToDecimal(rows["Schoolfund"] == DBNull.Value ? 0 : rows["Schoolfund"] == null ? 0 : rows["Schoolfund"]) + Convert.ToDecimal(rows["SecurityDeposit"] == DBNull.Value ? 0 : rows["SecurityDeposit"] == null ? 0 : rows["SecurityDeposit"]));
                    }
                    else if (Code.ToUpper() != "NEW" && Convert.ToString(rows["Roman_Keyword"]).ToUpper() == "XI-SCIENCE")
                    {
                        business.TotalFee = (Convert.ToDecimal(rows["total_Fee"] == DBNull.Value ? 0 : rows["total_Fee"] == null ? 0 : rows["total_Fee"])) - (Convert.ToDecimal(rows["Schoolfund"] == DBNull.Value ? 0 : rows["Schoolfund"] == null ? 0 : rows["Schoolfund"]) + Convert.ToDecimal(rows["SecurityDeposit"] == DBNull.Value ? 0 : rows["SecurityDeposit"] == null ? 0 : rows["SecurityDeposit"]));
                    }
                    else if (Code.ToUpper() != "NEW" && Convert.ToString(rows["Roman_Keyword"]).ToUpper() == "XI-ARTS")
                    {
                        business.TotalFee = (Convert.ToDecimal(rows["total_Fee"] == DBNull.Value ? 0 : rows["total_Fee"] == null ? 0 : rows["total_Fee"])) - (Convert.ToDecimal(rows["Schoolfund"] == DBNull.Value ? 0 : rows["Schoolfund"] == null ? 0 : rows["Schoolfund"]) + Convert.ToDecimal(rows["SecurityDeposit"] == DBNull.Value ? 0 : rows["SecurityDeposit"] == null ? 0 : rows["SecurityDeposit"]));
                    }
                    else if (Code.ToUpper() != "NEW" && Convert.ToString(rows["Roman_Keyword"]).ToUpper() == "XII-COMMERCE")
                    {
                        business.TotalFee = (Convert.ToDecimal(rows["total_Fee"] == DBNull.Value ? 0 : rows["total_Fee"] == null ? 0 : rows["total_Fee"])) - (Convert.ToDecimal(rows["Schoolfund"] == DBNull.Value ? 0 : rows["Schoolfund"] == null ? 0 : rows["Schoolfund"]) + Convert.ToDecimal(rows["SecurityDeposit"] == DBNull.Value ? 0 : rows["SecurityDeposit"] == null ? 0 : rows["SecurityDeposit"]));
                        //business.TotalFee = (Convert.ToDecimal(rows["total_Fee"] == DBNull.Value ? 0 : rows["total_Fee"] == null ? 0 : rows["total_Fee"])) - (Convert.ToDecimal(rows["Admission_Fee"]) + Convert.ToDecimal(rows["Schoolfund"] == DBNull.Value ? 0 : rows["Schoolfund"] == null ? 0 : rows["Schoolfund"]) + Convert.ToDecimal(rows["SecurityDeposit"] == DBNull.Value ? 0 : rows["SecurityDeposit"] == null ? 0 : rows["SecurityDeposit"]));
                    }
                    else if (Code.ToUpper() != "NEW" && Convert.ToString(rows["Roman_Keyword"]).ToUpper() == "XII-SCIENCE")
                    {
                        business.TotalFee = (Convert.ToDecimal(rows["total_Fee"] == DBNull.Value ? 0 : rows["total_Fee"] == null ? 0 : rows["total_Fee"])) - (Convert.ToDecimal(rows["Schoolfund"] == DBNull.Value ? 0 : rows["Schoolfund"] == null ? 0 : rows["Schoolfund"]) + Convert.ToDecimal(rows["SecurityDeposit"] == DBNull.Value ? 0 : rows["SecurityDeposit"] == null ? 0 : rows["SecurityDeposit"]));
                        //business.TotalFee = (Convert.ToDecimal(rows["total_Fee"] == DBNull.Value ? 0 : rows["total_Fee"] == null ? 0 : rows["total_Fee"])) - (Convert.ToDecimal(rows["Admission_Fee"]) +  Convert.ToDecimal(rows["Schoolfund"] == DBNull.Value ? 0 : rows["Schoolfund"] == null ? 0 : rows["Schoolfund"]) + Convert.ToDecimal(rows["SecurityDeposit"] == DBNull.Value ? 0 : rows["SecurityDeposit"] == null ? 0 : rows["SecurityDeposit"]));
                    }
                    else if (Code.ToUpper() != "NEW" && Convert.ToString(rows["Roman_Keyword"]).ToUpper() == "XII-ARTS")
                    {
                        business.TotalFee = (Convert.ToDecimal(rows["total_Fee"] == DBNull.Value ? 0 : rows["total_Fee"] == null ? 0 : rows["total_Fee"])) - (Convert.ToDecimal(rows["Schoolfund"] == DBNull.Value ? 0 : rows["Schoolfund"] == null ? 0 : rows["Schoolfund"]) + Convert.ToDecimal(rows["SecurityDeposit"] == DBNull.Value ? 0 : rows["SecurityDeposit"] == null ? 0 : rows["SecurityDeposit"]));
                        // business.TotalFee = (Convert.ToDecimal(rows["total_Fee"] == DBNull.Value ? 0 : rows["total_Fee"] == null ? 0 : rows["total_Fee"])) - (Convert.ToDecimal(rows["Admission_Fee"]) + Convert.ToDecimal(rows["Schoolfund"] == DBNull.Value ? 0 : rows["Schoolfund"] == null ? 0 : rows["Schoolfund"]) + Convert.ToDecimal(rows["SecurityDeposit"] == DBNull.Value ? 0 : rows["SecurityDeposit"] == null ? 0 : rows["SecurityDeposit"]));
                    }
                    else
                    {
                        business.TotalFee = Convert.ToDecimal(rows["total_Fee"] == DBNull.Value ? 0 : rows["total_Fee"] == null ? 0 : rows["total_Fee"]);
                    }
                    business.monthfee = Convert.ToDecimal(rows["month_fee"]);
                    business.calenderfee = Convert.ToDecimal(rows["MaterialCharge"] == DBNull.Value ? 0 : rows["MaterialCharge"] == null ? 0 : rows["MaterialCharge"]);

                    business.IDCardFee = Convert.ToDecimal(rows["idcard"]);
                    business.num = Convert.ToInt32(rows["noofcomputermonth"] == DBNull.Value ? 0 : rows["noofcomputermonth"] == null ? 0 : rows["noofcomputermonth"] == "" ? 0 : rows["noofcomputermonth"]);
                    business.GrandBook = Convert.ToDecimal(rows["Bookfee"] == DBNull.Value ? 0 : rows["Bookfee"] == null ? 0 : rows["Bookfee"] == "" ? 0 : rows["Bookfee"]);
                    business.GrandCalender = Convert.ToDecimal(rows["SchoolActivities"] == DBNull.Value ? 0 : rows["SchoolActivities"] == null ? 0 : rows["SchoolActivities"] == "" ? 0 : rows["SchoolActivities"]);
                    business.GrandOther = Convert.ToDecimal(rows["Sportsfee"] == DBNull.Value ? 0 : rows["Sportsfee"] == null ? 0 : rows["Sportsfee"] == "" ? 0 : rows["Sportsfee"]);

                    string charity = opration.ExecuteScalar4Command(string.Format(@"select distinct isnull(total,0) from tblCharitablemaster where
                    classname='{0}' and acadmicyear={1}", Class, Convert.ToInt32(HttpContext.Current.Session["year"])));
                    business.Charitablefee = Convert.ToDecimal(charity == "" ? "0" : charity == "null" ? "0" : charity);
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
    public static List<BusinessEntities> GetDivision(string batchcode, string classname)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select distinct batchcode,Class_Name,division,class_id from tblclassmaster where batchcode='{0}' and Class_Name='{1}' and acadmic_year={2}", batchcode, classname, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    business.strClass = Convert.ToString(rows["Class_Name"]).ToUpper();
                    business.Class = Convert.ToInt32(rows["class_id"]);
                    business.Division = Convert.ToString(rows["division"]).ToUpper();
                    business.BatchCode = Convert.ToString(rows["batchcode"]).ToUpper();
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
    public static string GetAdmissiondata(string batchcode, string classname)
    {
        string Returnvalue = "";
        OperationClass op = new OperationClass();

        Returnvalue = op.ExecuteScalar4Command(string.Format(@"select distinct isnull(isactiveadmission,'')isactiveadmission from tblbatchmaster where batchcode='{0}' and Batch_for='{1}' and acadmic_year={2}", batchcode, classname, Convert.ToInt32(HttpContext.Current.Session["Year"])));

        return Returnvalue;
    }

    [WebMethod]
    public static List<BusinessEntities> GetUniformAlert(Int32 uniform, string size)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {


            string uniformalert = string.Format(@"select isnull(a.stock,0) stock,b.Type,a.size,b.Id from tblUniformstock a,tblUniformTypeMaster b where a.uniform_type=b.id and uniform_type={0} and size='{1}'", uniform, size);

            DataTable dt = opration.GetTable4Command(uniformalert);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.num = Convert.ToInt32(rows["stock"]);
                    business.UniformType = Convert.ToString(rows["Type"]).ToUpper();
                    business.Source = Convert.ToString(rows["Size"]).ToUpper();
                    business.ID = Convert.ToInt32("ID");
                    ilist.Add(business);
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    //    [WebMethod]
    //    public static List<BusinessEntities> GetStudentArrearsdata(string student)
    //    {
    //        List<BusinessEntities> ilist = new List<BusinessEntities>();
    //        OperationClass opration = new OperationClass();
    //        try
    //        {
    //            decimal discountfee = 0, calculatefee = 0;

    //            string selectstatment = string.Format(@"select distinct Applicant_type,isnull(TrustDiscount,0) TrustDiscount,ISNULL(c.Total_Fee,0) addtotal,
    //ISNULL(Discount_Fee,0) Discount_Fee,(ISNULL(Fee_Paid,0) - ISNULL(a.uniform_fee,0)-ISNULL(a.Book_fee,0)) Paidfee,
    //(select ISNULL(SUM(Receipt_Amount),0) - ISNULL(SUM(b.Penalty_amount),0) from tblfeemaster 
    //where Acadmic_Year={1}-1 and Applicant_No={0}) receiptamount 
    //from tbladmissionfeemaster a, tblfeemaster b, tblbatchmaster c
    //where a.Class_name=b.Class_ID and c.Batch_for=a.Class_name and a.Division=b.Division and a.Acadmic_Year=b.Acadmic_Year
    //and a.Acadmic_Year=c.Acadmic_Year and Fee_Type in(3,4,9,12) and ISNULL(b.IsBounced,0)=0 and 
    //a.Acadmic_Year=1 and Applicant_type='{0}' 
    //group by Applicant_type,TrustDiscount,c.Total_Fee,Discount_Fee,Fee_Paid,a.uniform_fee,a.Book_fee", student, Convert.ToInt32(HttpContext.Current.Session["Year"]));

    //            DataTable dt = opration.GetTable4Command(selectstatment);
    //            if (dt.Rows.Count > 0)
    //            {
    //                foreach (DataRow rows in dt.Rows)
    //                {
    //                    BusinessEntities business = new BusinessEntities();

    //                    business.RollNumber = Convert.ToInt32(rows["TrustDiscount"]);
    //                    business.TotalBatchFee = Convert.ToDecimal(Convert.ToDecimal(rows["Paidfee"]) + Convert.ToDecimal(rows["receiptamount"]));
    //                    calculatefee = business.TotalBatchFee;

    //                    if (Convert.ToInt32(rows["TrustDiscount"]) == 1 && Convert.ToDecimal(rows["Discount_Fee"]) > 0)
    //                        discountfee = Convert.ToDecimal(rows["Discount_Fee"]);

    //                    else if (Convert.ToInt32(rows["TrustDiscount"]) == 2 && Convert.ToDecimal(rows["Discount_Fee"]) > 0)
    //                        discountfee = (Convert.ToDecimal(rows["Discount_Fee"]) / 100) * (Convert.ToDecimal(rows["addtotal"]));

    //                    business.PaidFee = Convert.ToDecimal(Convert.ToDecimal(calculatefee) + discountfee);
    //                    business.Arrears = Convert.ToDecimal(rows["addtotal"]) - Convert.ToDecimal(business.PaidFee);

    //                    ilist.Add(business);
    //                }
    //            }
    //        }
    //        catch (Exception)
    //        {
    //        }
    //        return ilist;
    //    }




    [WebMethod]
    public static List<BusinessEntities> GetStudentArrearsdata(string student)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            decimal discountfee = 0, calculatefee = 0;

            string selectstatment = string.Format(@"select distinct Applicant_type,isnull(TrustDiscount,0) TrustDiscount,ISNULL(c.Total_Fee,0) addtotal,
ISNULL(Discount_Fee,0) Discount_Fee,(ISNULL(Fee_Paid,0) - ISNULL(a.uniform_fee,0)-ISNULL(a.Book_fee,0)) Paidfee,
(select ISNULL(SUM(Receipt_Amount),0) - ISNULL(SUM(b.Penalty_amount),0) from tblfeemaster 
where Acadmic_Year={1}-1 and Applicant_No={0}) receiptamount 
from tbladmissionfeemaster a, tblfeemaster b, tblbatchmaster c
where a.Class_name=b.Class_ID and c.Batch_for=a.Class_name and a.Division=b.Division and a.Acadmic_Year=b.Acadmic_Year
and a.Acadmic_Year=c.Acadmic_Year and Fee_Type in(3,4,9,12) and ISNULL(b.IsBounced,0)=0 and 
--a.Acadmic_Year={1}-1 and 
Applicant_type='{0}' 
group by Applicant_type,TrustDiscount,c.Total_Fee,Discount_Fee,Fee_Paid,a.uniform_fee,a.Book_fee", student, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    business.RollNumber = Convert.ToInt32(rows["TrustDiscount"]);
                    business.TotalBatchFee = Convert.ToDecimal(Convert.ToDecimal(rows["Paidfee"]) + Convert.ToDecimal(rows["receiptamount"]));
                    calculatefee = business.TotalBatchFee;

                    if (Convert.ToInt32(rows["TrustDiscount"]) == 1 && Convert.ToDecimal(rows["Discount_Fee"]) > 0)
                        discountfee = Convert.ToDecimal(rows["Discount_Fee"]);

                    else if (Convert.ToInt32(rows["TrustDiscount"]) == 2 && Convert.ToDecimal(rows["Discount_Fee"]) > 0)
                        discountfee = (Convert.ToDecimal(rows["Discount_Fee"]) / 100) * (Convert.ToDecimal(rows["addtotal"]));

                    business.PaidFee = Convert.ToDecimal(Convert.ToDecimal(calculatefee) + discountfee);
                    business.Arrears = Convert.ToDecimal(rows["addtotal"]) - Convert.ToDecimal(business.PaidFee);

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
    public static string GetFormNo(string student)
    {
        OperationClass operation = new OperationClass();
        string Result = "";
        try
        {
            if (student.ToUpper() == "NEW")
                Result = operation.ExecuteScalar4Command(string.Format(@"select MAX(convert(int,form_number)) + 1 from tbladmissionfeemaster", Convert.ToInt32(HttpContext.Current.Session["year"])));
            else
                Result = operation.ExecuteScalar4Command(string.Format(@"select distinct ISNULL(Form_Number,0) from tbladmissionfeemaster 
where Acadmic_Year={0} and Applicant_type='{1}'", Convert.ToInt32(HttpContext.Current.Session["year"]), student));
            if (student.ToUpper() == "NEW" && Result == "")
                Result = "1";
        }
        catch (Exception ex)
        {

        }
        return Result;
    }
    //[WebMethod]
    //public static List<string> getbankname(string bankname)
    //{
    //    OperationClass op = new OperationClass();
    //    List<string> ilist = new List<string>();
    //    try
    //    {
    //        string sql = "";
    //        sql = string.Format(@"select bankid,bankname from tblbankname where rtrim(ltrim(bankname)) like '%{0}%'", bankname);
    //        DataTable dt = op.GetTable4Command(sql);
    //        if (dt.Rows.Count > 0)
    //        {
    //            foreach (DataRow dr in dt.Rows)
    //            {
    //                ilist.Add(Convert.ToInt32(dr["bankid"]) + "|" + Convert.ToString(dr["bankname"]).ToUpper());
    //            }
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        return null;
    //    }
    //    return ilist;
    //}




    //Code to send SMS

    [WebMethod]
    public static string newaddTOSessionMobile(string AdmissionFormNo)
    {
        string result = "";
        OperationClass operation = new OperationClass();
        try
        {
            string SMSUSER = operation.ExecuteScalar4Command(string.Format(@"select * from forsms where SMSUSER='mishra'"));//"signumitechnology123@gmail.com";// use sender’s email id here..

            string SMSPWD = operation.ExecuteScalar4Command(string.Format(@"select * from forsms where SMSPWD='123456'")); //"signum123"; // sender password here…

            string username = operation.ExecuteScalar4Command(string.Format(@"select * from forsms where SMSID='IRISNL'"));


            //string SMSUSER = ConfigurationManager.AppSettings["SMSUSER"].ToString();//"signumitechnology123@gmail.com";// use sender’s email id here..

            //string SMSPWD = ConfigurationManager.AppSettings["SMSPWD"].ToString(); //"signum123"; // sender password here…

            //string username = ConfigurationManager.AppSettings["SMSID"].ToString();

            DataTable dtadmissiondetail = operation.GetTable4Command(string.Format(@"select (Name+' '+ Father_Name+' '+Surname) as Name,Class_Name, Fee_Paid
from tbladmissionfeemaster where Form_Number='{0}' and acadmic_year={1}", AdmissionFormNo, HttpContext.Current.Session["year"]));
            //string Password = operation.ExecuteScalar4Command(string.Format(@"select PasswordRaw from tblstudentmaster where Form_Number={0}", AdmissionFormNo));
            string TotalFee = operation.ExecuteScalar4Command(string.Format(@"select Total_Fee from tbladmissionfeemaster where Form_Number={0}", AdmissionFormNo));
            string studentfatherno = operation.ExecuteScalar4Command(string.Format(@"select contact_no from tbladmissionfeemaster where Form_Number={0}", AdmissionFormNo));
            if (studentfatherno != "0")
            {
                result = "100";
            }
            else
            {
                result = "101";
            }
            //string url = string.Format(@"http://mainadmin.dove-sms.com/sendsms.jsp?user=" + username + "&password=" + password + "&mobiles={0}&sms={1}&senderid=" + userid + "", txtContactNo.Text, txtmessage.Text);
            string msg1 = "Your Admission has been done in standard " + dtadmissiondetail.Rows[0]["Class_Name"] + ",Your Name " + dtadmissiondetail.Rows[0]["Name"] + " and You have paid " + dtadmissiondetail.Rows[0]["Fee_Paid"] + " from Total Amount " + TotalFee + " .";
            //msg1 = Regex.Replace(msg1, @"\r\n", @"%0A");
            string msg2 = studentfatherno;
            msg2 = Regex.Replace(msg2, @"\r\n", @"%0A");
            msg2 = Regex.Replace(msg2, @" ", @"");

            //string url = string.Format(@"http://login.businesslead.co.in:/sendSMS?username=signumit&message=" + msg1 + "&sendername=" + SMSUSER + "&smstype=TRANS&numbers=" + msg2 + "&apikey=f59a7478-c64e-4c16-b00e-8f156db38d39");

            //Commented NK
            //string url = string.Format(@"http://mobicomm.dove-sms.com/mobicomm//submitsms.jsp?user=Shyampat&key=961866f5a9XX&mobile={0}&message={1}&senderid=GPMAND&accusage=1", msg1, msg2);

            //Code NK
            string url = string.Format(@"http://mobicomm.dove-sms.com/mobicomm//submitsms.jsp?user=Mishra&key=ed989ac038XX&mobile={1}&message={0}&senderid=IRISNL&accusage=1", msg1, msg2);

            //System.Diagnostics.Process.Start(url);
            WebRequest req = null;
            WebResponse res = null;
            req = WebRequest.Create(url);
            res = req.GetResponse();

        }
        catch (Exception ex)
        {
            Console.WriteLine("StartSending0", ex.Message);
        }
        return result;
    }

    [WebMethod]
    public static string CheckDuplicateStudentCodeNEW(string StudentCode)
    {
        string strReult = "", Result = "";
        OperationClass op = new OperationClass();
        if (StudentCode.ToString().ToUpper() != "NEW")
        {
            Result = op.ExecuteScalar4Command(string.Format(@"select isnull(Applicant_type,0) Applicant_type  from tbladmissionfeemaster where Applicant_type='{1}' and Acadmic_Year={0}", Convert.ToInt32(HttpContext.Current.Session["year"]), StudentCode));


            strReult = op.ExecuteScalar4Command(string.Format(@"if exists (Select isnull(iscancelled,0) from 
tbladmissionfeemaster where acadmic_year='{0}' and Applicant_type='{1}'
and isnull(iscancelled,0)=1) begin select 1 end else begin select 0 end  ", HttpContext.Current.Session["year"], StudentCode));
            if (Result == "")
            {
                strReult = "0";
            }
            else if (Result == "0" || Result == "" || strReult == "0" || strReult == "0")
            {
                strReult = "2";
            }
        }
        return strReult;
    }

    [WebMethod]
    public static string CheckDuplicateStudentCodeNEW1(string StudentCode)
    {
        string strReult = ""; string strReult111 = "";
        OperationClass op = new OperationClass();
        if (StudentCode.ToString().ToUpper() != "NEW")
        {
            strReult = op.ExecuteScalar4Command(string.Format(@"if exists (Select isnull(iscancelled,0) from tbladmissionfeemaster 
where acadmic_year='{0}' and Applicant_type='{1}'
and isnull(iscancelled,0)=1) begin update tbladmissionfeemaster set iscancelled=0 where  acadmic_year='{0}' and Applicant_type='{1}'
and isnull(iscancelled,0)=1  select 1 end else begin select 0 end", HttpContext.Current.Session["year"], StudentCode));

            strReult111 = op.ExecuteScalar4Command(string.Format(@"if exists (Select isnull(iscancelled,0) from tbladmissioncancellationdetails 
where acadmic_year='{0}' and Applicant_type='{1}'
and isnull(iscancelled,0)=1) begin update tbladmissioncancellationdetails set iscancelled=0 where  acadmic_year='{0}' and Applicant_type='{1}'
and isnull(iscancelled,0)=1  select 1 end else begin select 0 end", HttpContext.Current.Session["year"], StudentCode));

        }
        return strReult;
    }



    //======================================================



    [WebMethod]
    public static string getbankname()
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select bankid,bankname from tblbankname ");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }














}