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

public partial class Entry_VideoLink : System.Web.UI.Page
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
        string query = string.Format(@"if exists(Select * from tblFiles where Videoid='{0}')
begin delete from tblFiles where Videoid='{0}'
 Select 100
end else begin select -100 end
 ", ID);
        strResult = operation.ExecuteScalar4Command(query);
        return strResult;
    }

    [WebMethod]
    public static List<BusinessEntities> GetSubjectType(string strclass)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select distinct subjectCode,Title from tblcoursemaster 
where class_name='{0}' and acadmic_year={1} ", strclass.Trim(), Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.Title = Convert.ToString(rows["Title"]).ToUpper();
                    business.Code = Convert.ToString(rows["subjectCode"]);
                    ilist.Add(business);
                }

            }

        }
        catch (Exception ec)
        {
            return null;
        }
        return ilist;
    }


    [WebMethod]
    public static string insertnotice(List<string> ilist)
    {
        string insertstr = "", strresult = "", conn11 = "";
        OperationClass operation = new OperationClass();
        DateTime date = new DateTime();
        //if (ilist[7] != "1")
        //{
        //    int id = Convert.ToInt32(HttpContext.Current.Session["ID"]);

        //}

        ilist[4] = ilist[4].Replace("'", "''");
        ilist[5] = ilist[5].Replace("'", "''");
        ilist[6] = ilist[6].Replace("'", "''");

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
            string lastsrno = operation.ExecuteScalar4Command(string.Format(@"select MAX(Videoid)+1 from tblFiles"));
            if (lastsrno == "") {
                lastsrno = "1";
                
            }
            if (ilist[8] == "1")
            {
                insertstr = string.Format(@"insert into tblFiles (Date,section,std,div,Subject,Name,Link,Acadmic_year,Active,Createdby,Createdon)
values('{1}','{2}','{3}','{4}','{6}','{5}','{8}','{9}','1','{10}',getdate())
select 1 ", lastsrno, conn11, ilist[1], ilist[2], ilist[3], ilist[4], ilist[5], conn11, ilist[6], HttpContext.Current.Session["Year"] ,HttpContext.Current.Session["username"]);
            }
            else
            {
                int id = Convert.ToInt32(HttpContext.Current.Session["ID"]);
                string ID1 = id.ToString();
                insertstr = string.Format(@"update  tblFiles set  Subject='{6}',Name='{5}',Link='{8}',date='{1}' where  Videoid={9} select 2",
      lastsrno, conn11, ilist[1], ilist[2], ilist[3], ilist[4], ilist[5], conn11, ilist[6], ID1, HttpContext.Current.Session["Year"], HttpContext.Current.Session["username"]);
            }
            strresult = operation.ExecuteScalar4Command(insertstr);

        }
        catch (Exception ex)
        {
        }
        return strresult;
    }

    [WebMethod]
    public static List<BusinessEntities> getdetails()
    {
        string details = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            if (Convert.ToString(HttpContext.Current.Session["UserID"]) == "1")
            {
                details = string.Format(@"select Videoid,Date,section,std,div,Subject,Name,Link from tblFiles where Acadmic_year={0}
                order by Createdon desc", HttpContext.Current.Session["Year"]);
                DataTable dt = operation.GetTable4Command(details);
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow rows in dt.Rows)
                    {
                        BusinessEntities buss = new BusinessEntities();
                        buss.ID = Convert.ToInt32(rows["Videoid"]);
                        buss.Date = Convert.ToString(rows["Date"]);
                        buss.Time = Convert.ToString(rows["Section"]);
                        buss.Subject = Convert.ToString(rows["std"]);
                        buss.School = Convert.ToString(rows["div"]);

                        buss.Name = Convert.ToString(rows["Subject"]);
                        buss.Name1 = Convert.ToString(rows["Name"]);
                        buss.GRNumber = Convert.ToString(rows["Link"]);
      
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


    [WebMethod]
    public static List<BusinessEntities> fetchdetails(int Id)
    {
        string details = "", result = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        HttpContext.Current.Session["ID"] = Id;
        try
        {
            details = string.Format(@"select Videoid,section,std,div,convert(varchar,Date,103) as 'Date',Subject,Name,Link,Active from tblFiles where  Videoid={0}", Id);
            DataTable dt = operation.GetTable4Command(details);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities buss = new BusinessEntities();
                    buss.ID = Convert.ToInt32(rows["Videoid"]);
                    buss.Date = Convert.ToString(rows["Date"]);
                    buss.Time = Convert.ToString(rows["section"]);
                    buss.Subject = Convert.ToString(rows["std"]);
                    buss.School = Convert.ToString(rows["div"]);


                    buss.Applicant = Convert.ToString(rows["Subject"]);
                    buss.GRNumber = Convert.ToString(rows["Name"]);
                    buss.Name1 = Convert.ToString(rows["Link"]);
                    buss.AccountId = Convert.ToInt16(rows["Active"]);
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