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
using System.Data.SqlClient;
using System.Web.Configuration;
using System.Text.RegularExpressions;
using System.Net;
using RestSharp;
using System.Threading.Tasks;

public partial class Home_Announcement : System.Web.UI.Page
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
                selectstatment = string.Format(@"select distinct Student_Code,a.SurName,a.Name,a.Father_Name,b.Gr_Number,b.Form_Number,Batch_Code,Class_name,Division from tblstudentmaster a, tbladmissionfeemaster b where (rtrim(ltrim(lower(a.surname))) like '%{0}%' or rtrim(ltrim(a.student_code)) like '%{0}%' or  rtrim(ltrim(a.name)) like '%{0}%')  and convert(varchar,a.Student_Code)=b.Applicant_type and convert(varchar,student_code) in(select applicant_type from tbladmissionfeemaster where lower(applicant_type)!='new') order by a.surname", surname, Convert.ToInt32(HttpContext.Current.Session["Year"]));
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
and lower(a.surname) like '%{1}%' or lower(a.applicant_type) like '%{1}%' order by Applicant_Type", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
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
                        ilist.Add(Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Student_Code"]) + "|" + Convert.ToString(rows["Form_Number"]) + "|" + Convert.ToString(rows["Batch_Code"]) + "|" + Convert.ToString(rows["Class_name"]) + "|" + Convert.ToString(rows["Division"]) + "|" + Convert.ToString(rows["gr_Number"]));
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
    public static string DeleteMssg(string ID)
    {
        OperationClass operation = new OperationClass();
        string strResult = "";
        #region
        //        string query = string.Format(@"if exists(Select * from tblstudentannouncement where Id='{0}')
//begin delete from tblstudentannouncement where Id='{0}'
// Select 100
//end else begin select -100 end
// ", ID);
        //        strResult = operation.ExecuteScalar4Command(query);
        #endregion
        using (SqlConnection heartconnected = new SqlConnection(WebConfigurationManager.ConnectionStrings["SqlCon"].ToString()))
        {
            heartconnected.Open();



            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeList = string.Join(",", batchCodes);
            SqlCommand moti = new SqlCommand("Arvind_GetAnnouncementForMobileFeature", heartconnected);
            moti.CommandType = CommandType.StoredProcedure;
            moti.Parameters.AddWithValue("@Acadmic_Year", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            moti.Parameters.AddWithValue("@Id", ID);
            moti.Parameters.AddWithValue("@DeleteMssg", "delete");
            moti.Parameters.AddWithValue("@BatchCodeList", BatchCodeList);
            int chale_key = moti.ExecuteNonQuery();
            if (chale_key != 0)
            {
                strResult = "100";
            }
            else
            {
                strResult = "-100";
            }

        }
        return strResult;
    }



    [WebMethod]
    public static string insertnotice(List<string> ilist)
    {
        string insertstr = "", strresult = "", conn11 = "";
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

        if (ilist[1] == "YYY")
        {
            ilist[1] = "All";
            ilist[2] = "All";
            ilist[3] = "All";
            ilist[4] = "All";
        }

        if (ilist[2] == "Select")
        {
            ilist[2] = "All";
        }

        if (ilist[3] == "Select")
        {
            ilist[3] = "All";
        }        
        try
        {          
            ilist[5] = ilist[5].Replace("'", "''");
            #region
            //            if (ilist[7] == "1")
//            {
//                insertstr = string.Format(@"insert into tblstudentannouncement (Section,std,div,student_code,notice,issuedate,isactive,acadmic_year)
//                                values('{0}','{1}','{2}','{3}',N'{4}','{5}','{6}',{7}) select 1 ", ilist[1], ilist[2], ilist[3], ilist[4], ilist[5], conn11, ilist[6], HttpContext.Current.Session["Year"]);
//            }
//            else
//            {
//                int id = Convert.ToInt32(HttpContext.Current.Session["ID"]);
//                string ID1 = id.ToString();
//                insertstr = string.Format(@"update tblstudentannouncement set Section='{0}',std='{1}',div='{2}',student_code='{3}',notice=N'{4}',issuedate='{5}',isactive={7}
//                                    where id='{6}' select 2", ilist[1], ilist[2], ilist[3], ilist[4], ilist[5], conn11, ID1, ilist[6]);
//            }
            //            strresult = operation.ExecuteScalar4Command(insertstr);
            #endregion
            using (SqlConnection heartconnected = new SqlConnection(WebConfigurationManager.ConnectionStrings["SqlCon"].ToString()))
            {
                heartconnected.Open();
                SqlCommand moti = new SqlCommand("Arvind_InsertAnnouncementForMobileFeature", heartconnected);
                moti.CommandType = CommandType.StoredProcedure;               
                moti.Parameters.AddWithValue("@Section", ilist[1].Trim().ToString());
                moti.Parameters.AddWithValue("@std", ilist[2].Trim().ToString());
                moti.Parameters.AddWithValue("@div", ilist[3].Trim().ToString());
                moti.Parameters.AddWithValue("@student_code", ilist[4].Trim().ToString());
                moti.Parameters.AddWithValue("@notice", ilist[5].Trim().ToString());
                moti.Parameters.AddWithValue("@issuedate", conn11.ToString());
                moti.Parameters.AddWithValue("@isactive", ilist[6].Trim().ToString());
                moti.Parameters.AddWithValue("@acadmic_year", Convert.ToInt32(HttpContext.Current.Session["Year"]));
                if (Convert.ToString(HttpContext.Current.Session["ID"]) != "" && Convert.ToString(HttpContext.Current.Session["ID"]) != "0")
                {
                    moti.Parameters.AddWithValue("@id", Convert.ToInt32(HttpContext.Current.Session["ID"]));
                }
                else
                {
                    moti.Parameters.AddWithValue("@id",'0');
                }
                int chale_key = moti.ExecuteNonQuery();
                if (ilist[7] == "1")
                {
                    strresult = "143";
                    SendNotificationdata(ilist[1].Trim().ToString(), ilist[2].Trim().ToString(), ilist[3].Trim().ToString(), ilist[4].Trim().ToString(), ilist[5].Trim().ToString());
                }
                else
                {
                    strresult = "766";
                    SendNotificationdata(ilist[1].Trim().ToString(), ilist[2].Trim().ToString(), ilist[3].Trim().ToString(), ilist[4].Trim().ToString(), ilist[5].Trim().ToString());
                }
                heartconnected.Close();
            }

        }
        catch (Exception ex)
        {
        }
        return strresult;
    }

    [WebMethod]
    public static string SendNotificationdata(string Section, string Standard, string Division, string StudentCode, string description)
    {
        string result = "1";
        string url = "";
        OperationClass operation = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operation.AcadmicYear();
        try
        {
            string msg1 = "Subject : " + "" + "";
            string msg2 = "";
            msg2 = Regex.Replace(msg2, @"\r\n", @"%0A");
            msg2 = Regex.Replace(msg2, @" ", @"");
            IEnumerable<string> description1 = description.Replace("&", "").Split().Take(20);
            description = String.Join(Environment.NewLine, description1.ToArray()) + " .......";
            description = description.Replace("\n", " ");
            SqlConnection con = new SqlConnection(WebConfigurationManager.ConnectionStrings["SqlCon"].ToString());
            con.Open();
            SqlCommand cmd = new SqlCommand("SkApi_SendAnnouncementNotificationStudentdata", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Batch_Code", Section);
            cmd.Parameters.AddWithValue("@Class_Name", Standard);
            cmd.Parameters.AddWithValue("@Division", Division);
            cmd.Parameters.AddWithValue("@studentcode", StudentCode);
            cmd.Parameters.AddWithValue("@Acadmic_Year", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable Studentdt = new DataTable();
            sda.Fill(Studentdt);
            con.Close();            
            Task.Run(() =>
            {
                Task.Delay(5000).Wait();
                foreach (DataRow dtRow in Studentdt.Rows)
                {
                    url = string.Format(@"https://cnotify.edusofterp.co.in/PostNotification.aspx?DeviceTokens={0}&Body={1}&Title={2}&Notice=Announcement&SenderModule=Student&ProjectID=EDUDEM",
                                             Convert.ToString(dtRow["DeviceID"].ToString().Trim()), description, msg1);
                    ServicePointManager.Expect100Continue = true;
                    ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                    ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
                    HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                    request.Method = "GET";
                    HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                }
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine("StartSending", url + ex.Message);
        }
        return result;
    }

    [WebMethod]
    public static List<BusinessEntities> getdetails()
    {
        string details = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            //if (Convert.ToString(HttpContext.Current.Session["UserID"]) == "1" || Convert.ToString(HttpContext.Current.Session["UserName"]).ToLower() == "superadmin")
            {
                #region
                //                details = string.Format(@"select Id,Section,std,div,Student_code,notice ,convert(varchar,issuedate,103) as 'Date',isactive from tblstudentannouncement where Acadmic_Year={0} 
//                order by issuedate desc", HttpContext.Current.Session["Year"]);
                //                DataTable dt = operation.GetTable4Command(details);
                #endregion
                DataTable dt = new DataTable();
                 using (SqlConnection moti = new SqlConnection(WebConfigurationManager.ConnectionStrings["SqlCon"].ToString()))
                 {
                     moti.Open();
                    List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
                    List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
                    string BatchCodeList = string.Join(",", batchCodes);
                    SqlCommand di_ = new SqlCommand("Arvind_GetAnnouncementForMobileFeature", moti);
                     di_.CommandType = CommandType.StoredProcedure;
                     di_.Parameters.AddWithValue("@Acadmic_Year", Convert.ToInt32(HttpContext.Current.Session["Year"]));
                     di_.Parameters.AddWithValue("@Id", "0");
                     di_.Parameters.AddWithValue("@DeleteMssg", "Moti");
                    di_.Parameters.AddWithValue("@BatchCodeList", BatchCodeList);
                    SqlDataAdapter da = new SqlDataAdapter(di_);
                     da.Fill(dt);
                     moti.Close();
                     if (dt.Rows.Count > 0)
                     {
                         foreach (DataRow rows in dt.Rows)
                         {
                             BusinessEntities buss = new BusinessEntities();
                             buss.ID = Convert.ToInt32(rows["Id"]);
                             buss.Date = Convert.ToString(rows["Date"]);
                             buss.Time = Convert.ToString(rows["Section"]);
                             buss.Subject = Convert.ToString(rows["std"]);
                             buss.School = Convert.ToString(rows["div"]);
                             buss.Applicant = Convert.ToString(rows["Student_code"]);
                             buss.GRNumber = Convert.ToString(rows["notice"]);
                             buss.AccountId = Convert.ToInt16(rows["isactive"]);
                             ilist.Add(buss);
                         }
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
    public static List<BusinessEntities> fetchdetails(int Id)
    {
        string details = "", result = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        HttpContext.Current.Session["ID"] = Id;
        try
        {
            #region
            //            details = string.Format(@"select  Id,Section,std,div,Student_code,notice,
//             convert(varchar,issuedate,103) as 'Date',isactive  from tblstudentannouncement where Id={0}", Id);
            //            DataTable dt = operation.GetTable4Command(details);
            #endregion
            DataTable dt = new DataTable();
            using (SqlConnection moti = new SqlConnection(WebConfigurationManager.ConnectionStrings["SqlCon"].ToString()))
            {
                moti.Open();
                List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
                List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
                string BatchCodeList = string.Join(",", batchCodes);
                SqlCommand di_ = new SqlCommand("Arvind_GetAnnouncementForMobileFeature", moti);
                di_.CommandType = CommandType.StoredProcedure;
                di_.Parameters.AddWithValue("@Acadmic_Year", Convert.ToInt32(HttpContext.Current.Session["Year"]));
                di_.Parameters.AddWithValue("@Id", Id);
                di_.Parameters.AddWithValue("@DeleteMssg", "Moti");                
                di_.Parameters.AddWithValue("@BatchCodeList", BatchCodeList);                      
                SqlDataAdapter da = new SqlDataAdapter(di_);
                da.Fill(dt);
                moti.Close();
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow rows in dt.Rows)
                    {
                        BusinessEntities buss = new BusinessEntities();
                        buss.ID = Convert.ToInt32(rows["Id"]);
                        buss.Date = Convert.ToString(rows["Date"]);
                        buss.Time = Convert.ToString(rows["Section"]);
                        buss.Subject = Convert.ToString(rows["std"]);
                        buss.School = Convert.ToString(rows["div"]);
                        buss.Applicant = Convert.ToString(rows["Student_code"]);
                        buss.GRNumber = Convert.ToString(rows["notice"]);
                        buss.AccountId = Convert.ToInt16(rows["isactive"]);
                        ilist.Add(buss);
                    }
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }
}