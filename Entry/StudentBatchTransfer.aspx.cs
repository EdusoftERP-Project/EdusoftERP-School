using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;
using System.IO;
using System.Text;

public partial class Entry_StudentBatchTransfer : System.Web.UI.Page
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
    public static string GetStudentCodeFromRef(string RefNO)
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        string selectStatement = string.Format(@"If Exists(Select * from tblstudentmaster where Ref_No='{0}')
begin Select Student_Code from tblstudentmaster where Ref_No='{0}' end else begin select -10 end", RefNO);

        strResult = operation.ExecuteScalar4Command(selectStatement);

        return strResult;
    }

    [WebMethod]
    public static List<BusinessEntities> GetdetailsOnStudentEnter(string Applicant, Int32 Radio)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "", sqlTution = "";
           
            if (Applicant.Trim() != "")
            {
                if (Applicant.ToLower() != "new")
                {
                    condition = condition + " and a.applicant_type ='" + Applicant.ToLower().Trim() + "'";
                }

                if (Convert.ToInt32(Radio) == 1)
                {
//                    sqlTution = string.Format(@"select distinct a.applicant_type ,upper(a.Name) Name ,upper(a.Father_Name) Father_Name, 
//upper(a.Surname) Surname,upper(a.GR_Number) GR_Number,a.Class_Name,a.batch_code,a.division,a.Roll_Number,
//a.Total_fee,a.Fee_Paid,a.Balance_fee,a.Net_Fee,isnull(Refund_Amount,0)Refund_Amount
//from tbladmissionfeemaster a,tblbatchmaster b,tblstudentmaster d
//where convert(varchar,a.applicant_type)=convert(varchar,d.student_code)  and a.class_name=b.batch_for  
//and a.acadmic_year=b.acadmic_year  and a.acadmic_year={1}  and isnull(iscancelled,0)=0 and
//receipt_no not in(select distinct receipt_no from tblstudenttransferdetails where acadmic_year={1}) {0}",
//                          condition, Convert.ToInt32(HttpContext.Current.Session["Year"]));


                    sqlTution = string.Format(@"select distinct a.applicant_type ,upper(a.Name) Name ,upper(a.Father_Name) Father_Name, 
upper(a.Surname) Surname,upper(a.GR_Number) GR_Number,a.Class_Name,a.batch_code,a.division,a.Roll_Number,
a.Total_fee,a.Fee_Paid,a.Balance_fee,a.Net_Fee,isnull(Refund_Amount,0)Refund_Amount
from tbladmissionfeemaster a,tblbatchmaster b,tblstudentmaster d
where convert(varchar,a.applicant_type)=convert(varchar,d.student_code)  and a.class_name=b.batch_for  
and a.acadmic_year=b.acadmic_year  and a.acadmic_year={1}  and isnull(iscancelled,0)=0  {0}",
          condition, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                }
                else
                    sqlTution = string.Format(@"select distinct a.applicant_type ,upper(a.Name) Name ,upper(a.Father_Name) Father_Name, 
upper(a.Surname) Surname,upper(a.GR_Number) GR_Number,a.Class_Name,a.batch_code,a.division,c.division 'Adivision',a.Roll_Number,
a.Total_fee,a.Fee_Paid,a.Balance_fee,a.Net_Fee,isnull(Refund_Amount,0)Refund_Amount
from tblstudenttransferdetails a,tblbatchmaster b,tblstudentmaster d,tbladmissionfeemaster c
where convert(varchar,a.applicant_type)=convert(varchar,d.student_code)  and a.class_name=b.batch_for  
and a.acadmic_year=b.acadmic_year  and a.acadmic_year={1}  and a.acadmic_year=c.acadmic_year  and
a.receipt_no = c.receipt_no {0}",
                          condition, Convert.ToInt32(HttpContext.Current.Session["Year"]));

                DataTable dtadmission = operation.GetTable4Command(sqlTution);
                HttpContext.Current.Session["dtmain"] = dtadmission;
                if (dtadmission.Rows.Count > 0)
                {
                    foreach (DataRow row in dtadmission.Rows)
                    {
                        BusinessEntities bussiness = new BusinessEntities();
                        bussiness.StudentCode = Convert.ToString(row["applicant_type"]).ToLower();
                        bussiness.Name = Convert.ToString(row["Name"]);
                        bussiness.FatherName = Convert.ToString(row["Father_name"]);
                        bussiness.SurName = Convert.ToString(row["surname"]);
                        bussiness.GRNumber = Convert.ToString(row["GR_Number"]);
                        bussiness.strClass = Convert.ToString(row["class_Name"]);
                        if (Convert.ToInt32(Radio) == 2)
                            bussiness.strClass1 = Convert.ToString(row["Adivision"]);
                        bussiness.BatchCode = Convert.ToString(row["batch_code"]);
                        bussiness.Division = Convert.ToString(row["division"]);
                        bussiness.RollNumber = Convert.ToInt32(row["Roll_Number"]);

                        bussiness.Father_Email_Address = Convert.ToString(row["Total_fee"]);
                        bussiness.Education = Convert.ToString(row["Net_Fee"]);
                        bussiness.Mother_Email_Address = Convert.ToString(row["Fee_Paid"]);
                        bussiness.Email = Convert.ToString(row["Balance_fee"]);
                        bussiness.RefundFee = Convert.ToDecimal(row["Refund_Amount"]);

                      
                        ilist.Add(bussiness);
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
    public static List<BusinessEntities> GetBatches(string Section)
    {
        OperationClass operation=new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();

        string selectStatement = string.Format(@"Select distinct Batch_for,seqence_no from tblbatchmaster where BatchCode='{0}' and Acadmic_Year={1} order by seqence_no", Section,
            HttpContext.Current.Session["Year"]);
        DataTable dt = operation.GetTable4Command(selectStatement);

        if (dt.Rows.Count > 0)
        {

            foreach (DataRow row in dt.Rows)
            {
                BusinessEntities bussiness = new BusinessEntities();
                bussiness.SurName = Convert.ToString(row["Batch_for"]);
                ilist.Add(bussiness);
            }
        }

        return ilist;
  
    }




    [WebMethod] 
    public static List<BusinessEntities> GetDivision(string Batch) 
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();

        string selectStatement = string.Format(@"Select distinct Upper(Division)Division from tblclassmaster where Class_Name='{0}' and Acadmic_Year={1}", Batch,
            HttpContext.Current.Session["Year"]);
        DataTable dt = operation.GetTable4Command(selectStatement);

        if (dt.Rows.Count > 0)
        {

            foreach (DataRow row in dt.Rows)
            {
                BusinessEntities bussiness = new BusinessEntities();
                bussiness.SurName = Convert.ToString(row["Division"]);
                ilist.Add(bussiness);
            }
        }

        return ilist;

    }



    [WebMethod]
    public static List<BusinessEntities> GetNewBatchFee(string Section, string Batch, string Applicant, string Division) 
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        DataTable dtmail = (DataTable)HttpContext.Current.Session["dtmain"];
        decimal totalfee,netftoalll, netftoal, netfee = 0;

        string privioustotal = dtmail.Rows[0]["Total_fee"].ToString();
        string priviousnetfee = dtmail.Rows[0]["Net_Fee"].ToString();
        string priviouspaidfee = dtmail.Rows[0]["Fee_Paid"].ToString();

        string strResult = "", strResult1 = "";

        string selectStatement = string.Format(@"Select Total_fee from tblbatchmaster where BatchCode='{0}' and batch_for='{1}' and Acadmic_Year={2} ",
            Section,Batch,HttpContext.Current.Session["year"]);

        strResult = operation.ExecuteScalar4Command(selectStatement);

        totalfee = Convert.ToDecimal(strResult);

        string studentType = GetStudentType(Applicant);
        
            if (studentType == "NEW")
            {
                netfee = totalfee;
                //            strResult1 = operation.ExecuteScalar4Command(string.Format(@"Select Total_Fee from tblbatchmaster where BatchCode='{0}' and batch_for='{1}' 
                //and Acadmic_Year={2}", Section, Batch, HttpContext.Current.Session["year"]));
                //            totalfee = Convert.ToDecimal(strResult1);

                //            strResult = operation.ExecuteScalar4Command(string.Format(@"Select Net_Fee=(isnull(Admission_Fee,0)+ 
                //isnull(SchoolActivities,0)+isnull(Sportsfee,0)+isnull(Other_Fee,0)  +
                //isnull(MaterialCharge,0) +isnull(IDCard,0) ) from tblbatchmaster where BatchCode='{0}' and batch_for='{1}' 
                //and Acadmic_Year={2}", Section, Batch, HttpContext.Current.Session["year"]));
                //            netfee = Convert.ToDecimal(strResult);
                // netftoal = Convert.ToDecimal(priviouspaidfee);
                // netfee = netftoalll - netftoal;
            }
            else
            {
                strResult = operation.ExecuteScalar4Command(string.Format(@"Select (Total_fee-Admission_Fee)NetFee from tblbatchmaster where BatchCode='{0}' and batch_for='{1}' 
and Acadmic_Year={2}", Section, Batch, HttpContext.Current.Session["year"]));
                netfee = Convert.ToDecimal(strResult);
            }        

        selectStatement = string.Format(@"Select isnull(Max(Roll_Number),0) from tbladmissionfeemaster where Batch_Code='{0}' and Class_Name='{1}' and Division='{2}' 
and Acadmic_Year={3} ", Section, Batch, Division, HttpContext.Current.Session["year"]);

        strResult = operation.ExecuteScalar4Command(selectStatement);

        int Newroll = Convert.ToInt32(strResult) + 1;


        BusinessEntities bussiness = new BusinessEntities();
        bussiness.TotalFee= totalfee;
        bussiness.NetFee= netfee;
        bussiness.RollNumber = Newroll;
        ilist.Add(bussiness);

        return ilist;
    }


    [WebMethod]
    public static string GetStudentType(string Applicant)
    {
        OperationClass operation=new OperationClass();
        string strResult = "";

        strResult = operation.ExecuteScalar4Command(string.Format(@"Select admission_type from tbladmissionfeemaster where Applicant_type='{0}' and Acadmic_Year={1} ", 
            Applicant, HttpContext.Current.Session["year"]));

        return strResult;
    }
    
    [WebMethod]
    public static string InsertupdateBatch(List<string> ilist)
    {
        OperationClass operation=new OperationClass();
        string strResult,quryResult = "";
        int maxStud, maxExisting, Newroll,NetNewFee = 0;

        NetNewFee = Convert.ToInt32(ilist[8]) + Convert.ToInt32(ilist[14]);

        string selectMaxStudent = string.Format(@"Select MaxstudentPerClas from tblclassmaster where BatchCode='{0}'
and Class_Name='{1}' and Division='{2}' and Acadmic_Year={3}", ilist[1], ilist[5], ilist[6],HttpContext.Current.Session["year"]);
      
        strResult=operation.ExecuteScalar4Command(selectMaxStudent);

        maxStud = Convert.ToInt32(strResult);

        string selectStatement = string.Format(@"Select Count(*)TotalStud from tbladmissionfeemaster where Batch_Code='{0}' and Class_Name='{1}' and Division='{2}' 
and Acadmic_Year={3} ", ilist[1], ilist[5], ilist[6], HttpContext.Current.Session["year"]);

        strResult=operation.ExecuteScalar4Command(selectStatement);

        maxExisting = Convert.ToInt32(strResult);

        if (maxExisting < maxStud){
            strResult="100";
        }
        else {
            strResult = "-4";
        }


        selectStatement = string.Format(@"Select isnull(Max(Roll_Number),0) from tbladmissionfeemaster where Batch_Code='{0}' and Class_Name='{1}' and Division='{2}' 
and Acadmic_Year={3} ", ilist[1], ilist[5], ilist[6], HttpContext.Current.Session["year"]);

        quryResult = operation.ExecuteScalar4Command(selectStatement);

        Newroll = Convert.ToInt32(quryResult) + 1;


        if (strResult == "100")
        {
            

            #region Old Code
            if (strResult == "100")
            {
                string selectStatement1 = string.Format(@"Select distinct Upper(Division)Division from tblclassmaster 
              where BatchCode='{0}' and Class_Name='{1}' and Division='{2}' and Acadmic_Year={3}", ilist[1], ilist[2], ilist[3], HttpContext.Current.Session["year"]);
                DataTable dt = operation.GetTable4Command(selectStatement1);
                #region


                //                string updateStatement = string.Format(@"If Exists(Select * from tblfeemaster where Batch_Code='{0}' and Class_ID='{1}' and Division='{2}' and Acadmic_Year={3} and Applicant_No='{7}')
                //begin Update tblfeemaster set Class_ID='{4}',Division='{5}',Roll_Number='{6}'
                //where Batch_Code='{0}' and Class_ID='{1}' and Division='{2}' and Applicant_No='{7}' and Acadmic_Year={3} Select 100 end else begin Select -2 end",
                //    ilist[1], ilist[2], ilist[3], HttpContext.Current.Session["year"], ilist[5], ilist[6], Newroll, ilist[0]);

                //                quryResult = operation.ExecuteScalar4Command(updateStatement);

                //                updateStatement = string.Format(@"If Exists(Select * from tblbonafieddetails where Batch_Code='{0}' and Class_Name='{1}' and Division='{2}' and Acadmic_Year={3} and studentCode='{7}' )
                //begin Update tblbonafieddetails set Class_Name='{4}',Division='{5}',Roll_Number='{6}'
                //where Batch_Code='{0}' and Class_Name='{1}' and Division='{2}' and Acadmic_Year={3} and studentCode='{7}' Select 100 end else begin Select -2 end",
                //    ilist[1], ilist[2], ilist[3], HttpContext.Current.Session["year"], ilist[5], ilist[6], Newroll, ilist[0]);

                //                quryResult = operation.ExecuteScalar4Command(updateStatement);

                //                updateStatement = string.Format(@"If Exists(Select * from tblchequebouncedetails where BatchCode='{0}' and Class_ID='{1}' and Division='{2}' and Acadmic_Year={3} and Student_Code='{7}' )
                //begin Update tblchequebouncedetails set Class_ID='{4}',Division='{5}',Roll_Number='{6}'
                //where BatchCode='{0}' and Class_ID='{1}' and Division='{2}' and Acadmic_Year={3} and Student_Code='{7}' Select 100 end else begin Select -2 end",
                //  ilist[1], ilist[2], ilist[3], HttpContext.Current.Session["year"], ilist[5], ilist[6], Newroll, ilist[0]);

                //                quryResult = operation.ExecuteScalar4Command(updateStatement);

                //                strResult = operation.ExecuteScalar4Command(string.Format(@"Select Net_Fee=(isnull(Admission_Fee,0)+ 
                //                isnull(SchoolActivities,0)+isnull(Sportsfee,0)+isnull(Other_Fee,0)  +
                //                isnull(MaterialCharge,0) +isnull(IDCard,0) ) from tblbatchmaster where BatchCode='{0}' and batch_for='{1}' 
                //                and Acadmic_Year={2}", ilist[1], ilist[2], HttpContext.Current.Session["year"]));
                //              decimal  netfee = Convert.ToDecimal(strResult);

                ////                updateStatement = string.Format(@"Update tbladmissionfeemaster set Class_Name='{4}',Division='{5}',Roll_Number='{6}',Total_Fee='{8}',Net_Fee='{9}',
                ////Refund_amount='{11}',Balance_fee='{10}' where Batch_Code='{0}' and Class_Name='{1}' and Division='{2}' and Applicant_type='{7}' and Acadmic_Year={3} ",
                ////ilist[1], ilist[2], ilist[3], HttpContext.Current.Session["year"], ilist[5], ilist[6], Newroll, ilist[0], ilist[12], NetNewFee, ilist[13], ilist[9]);

                //                updateStatement = string.Format(@"Update tbladmissionfeemaster set Class_Name='{4}',Division='{5}',Roll_Number='{6}',Total_Fee='{8}',Net_Fee='{12}',
                //Refund_amount='{11}',Balance_fee='{10}' where Batch_Code='{0}' and Class_Name='{1}' and Division='{2}' and Applicant_type='{7}' and Acadmic_Year={3} ",
                //ilist[1], ilist[2], ilist[3], HttpContext.Current.Session["year"], ilist[5], ilist[6], Newroll, ilist[0], ilist[8], NetNewFee, ilist[13], ilist[9], netfee);


                //                quryResult = operation.ExecuteScalar4Command(updateStatement);

                //                string insertStatement = string.Format(@"Insert into tblstudentbatchtransferdetails 
                //select Receipt_No,Acadmic_Year,Applicant_type,Surname,Name,Father_Name,null,GR_Number,Roll_Number,Total_Fee,Discount_Fee,Net_Fee,Fee_Paid,Balance_fee,
                //GETDATE(),Created_By,null,null,'{0}','{1}','{2}' from tbladmissionfeemaster where Batch_Code='{0}' and Class_Name='{5}' and Division='{6}' and Acadmic_Year={3} and applicant_type='{4}' ",
                //ilist[1], ilist[2], ilist[3], HttpContext.Current.Session["year"], ilist[0],ilist[5], ilist[6]);

                //                quryResult = operation.ExecuteScalar4Command(insertStatement);

                //                string sql_receipt = string.Format(@"select isnull(max(receipt_no),0)+1 from tblfeemaster where acadmic_year={0} and fee_type=88",
                //System.Convert.ToInt32(HttpContext.Current.Session["Year"]));
                //                Int32 ReceiptNo = Convert.ToInt32(operation.ExecuteScalar4Command(sql_receipt));


                //                string ss = string.Format(@"insert into tblfeemaster(Receipt_NO,Acadmic_Year,Applicant_No,GR_Number,Batch_Code,Class_ID,Division,
                //Roll_Number,Receipt_Amount,Particulars,Fee_Type,Created_On,Created_By) 
                //select {6},Acadmic_Year,convert(nvarchar,Applicant_type),GR_Number,'{0}','{1}','{2}',Roll_Number,'{4}','Batch Transfer Fee',88,
                //getdate(),{4} from tbladmissionfeemaster where Batch_Code='{0}' and Class_Name='{1}' and Division='{2}' and Applicant_type='{5}' and Acadmic_Year={3} ",
                //ilist[1], ilist[5], ilist[6], HttpContext.Current.Session["year"], ilist[14], ilist[0], ReceiptNo);

                //quryResult = operation.ExecuteScalar4Command(ss);
                //strResult = Convert.ToString(ReceiptNo);
                #endregion               
                strResult = Convert.ToString(strResult);
            }
            #endregion Old Code
                

        }

        return strResult;
    }




    [WebMethod]
    public static void GetReceipt(string ReceiptNo)
    {
        OperationClass operation=new OperationClass();
        //string strResult = "";

        string selectStatement = string.Format(@"Select a.*,b.acadmicyear,surname+' '+name+' '+father_name as Name,Convert(varchar(10),a.created_on,103)date
from tblfeemaster a,tblcompanymaster b,tbladmissionfeemaster c
where fee_type=88 and a.Applicant_NO=c.Applicant_type and a.acadmic_year=c.acadmic_year and c.Applicant_type!='New' and a.acadmic_year=b.companycode and a.Receipt_No='{0}' ", ReceiptNo);
        DataTable dt = operation.GetTable4Command(selectStatement);

        createReceipt(dt, "TransferFeeReceipt", "Transfer Fee Receipt");
    }


    public static string createReceipt(DataTable dt, string FileName, string HeaderName)
    {
          try
        {
            OperationClass operation = new OperationClass();
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["UserName"]))))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["Username"])));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles") + Convert.ToString(HttpContext.Current.Session["Username"]) + "/" + FileName + ".html");
            if (ff.Exists)
                ff.Delete();
            StringBuilder sb = new StringBuilder();

            DataTable orgdt = operation.GetTable4Command("Select * from tblOrgMaster");
            DataTable feedt = operation.GetTable4Command(string.Format(@"Select * from tblbatchmaster where BatchCode='{0}' and Batch_For='{1}' and Acadmic_Year={2}",
            dt.Rows[0]["batch_code"],dt.Rows[0]["class_id"],HttpContext.Current.Session["year"]));
            DataTable admissiondt = operation.GetTable4Command(string.Format(@"Select * from tbladmissionfeemaster where Batch_Code='{0}' and Class_Name='{1}' and Acadmic_Year={2}
and Applicant_type='{3}'", dt.Rows[0]["batch_code"], dt.Rows[0]["class_id"], HttpContext.Current.Session["year"], dt.Rows[0]["applicant_no"]));


            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<BR>");
            if (dt.Rows.Count < 65536)
            {
                string address = Convert.ToString(orgdt.Rows[0]["address"]);
                var str = address.Split(','); string a = "", b = "";
                for (int ie = 0; ie < str.Length; ie++)
                {
                    if (ie > 2)
                        b = b + " " + str[ie];
                    else if (ie < 3)
                        a = a + " " + str[ie];
                }
                sb.Append("<header valign='top'>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;'>");
                sb.Append("<Tr><Td align='right' rowspan='4' style='margin:0px;'>");
                {
                    sb.Append("<img style='width:85px; margin:0px; height:80px;' src=\"" +operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                    sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;&emsp;&emsp;&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
                    <font style='font-size:11.0pt;text-align:center; font-family:cooper black; marin:0px; color:blue;'>" + Convert.ToString(orgdt.Rows[0]["Orgname"]) + "</font></Td>");
                    sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:left;'>&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
                    sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td></Tr>");
                    sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px;'>&emsp;&emsp;&emsp;&emsp;&emsp;Phone No: " + Convert.ToString(orgdt.Rows[0]["telephoneno"]) + " / " + Convert.ToString(orgdt.Rows[0]["alternateno"]) + "</Td></Tr>");
                }
                sb.Append("</td></tr></Table>");
                sb.Append("</header>");
                
                sb.Append("<Table align='center' border='0'><tr><td align='center'><font style='font-size:23px; color:red; font-family:calibri;color:red;'> &emsp;<b>TRANSFER FEE-RECEIPT</b></font></td></tr><tr><td align='center'>&emsp;" + dt.Rows[0]["batch_code"] + "(SECTION)</td></tr></Table>");
                
                //Commented NK
                //sb.Append("<Table align='center' border='0'><tr><td align='center'><font style='font-size:23px; color:red; font-family:calibri;color:red;'> &emsp;<b>FEE-RECEIPT</b></font></td></tr><tr><td align='center'>&emsp;" + dt.Rows[0]["batch_code"] + "(SECTION)</td></tr>");
                //sb.Append("<tr><td>Phone No: " + Convert.ToString(orgdt.Rows[0]["telephoneno"]) + " / " + Convert.ToString(orgdt.Rows[0]["alternateno"]) + "</td></tr></table>");

                sb.Append("<Table style='width:100%;font-family:Times New Roman;'border='0'>");

                sb.Append("<tr><td colspan='4'>_____________________________________________________________________</td>");


                ////Old Head
                //sb.Append("<tr><td style='font-size:14.0pt;' colspan='4'>&nbsp;Academic Year&nbsp;&nbsp;&nbsp;&nbsp;:&nbsp;" + Convert.ToString(HttpContext.Current.Session["acadmicyear"]) + "&emsp;&emsp;&nbsp;Date&emsp;&emsp;&emsp;&nbsp;&nbsp;&nbsp;:" + Convert.ToString(dt.Rows[0]["date"]) + "</td>");
                //sb.Append("</tr>");
                //sb.Append("<tr><td style='font-size:14.0pt; ' colspan='1'>&nbsp;Receipt No &emsp;&emsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["Receipt_No"]) + "</td><td style='font-size:14.0pt;'colspan='3'>&emsp;&emsp;&emsp;&emsp;Student Code&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["applicant_no"]) + "</td></tr>");
                //sb.Append("<tr><td style='font-size:13.0pt; ' colspan='3'>&nbsp;Student's Name&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["Name"]) + "</td></tr>");
                //sb.Append("<tr><td style='font-size:12.0pt;'colspan='4' >&nbsp;Class &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;:&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["class_id"]) + "&emsp;&emsp;&emsp;&nbsp;&nbsp;Division&emsp;&emsp;&emsp;&nbsp;&nbsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["division"]) + "</td></tr>");
               

                //New Head
                sb.Append("<tr style='font-size:14.0pt;'><td style='width:125px;'>&nbsp;Academic Year</td><td style='width:130px;'>:&nbsp;" + Convert.ToString(HttpContext.Current.Session["acadmicyear"]) + "</td><td style='width:125px;'>Date</td><td style='width:100px;'>:&nbsp;" + Convert.ToString(dt.Rows[0]["date"]) + "</td></tr>");
                sb.Append("<tr style='font-size:14.0pt;'><td style='width:125px;'>&nbsp;Receipt No</td><td style='width:130px;'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Receipt_No"]) + "</td><td style='width:125px;'>Student Code</td><td style='width:100px;'>:&nbsp;" + Convert.ToString(dt.Rows[0]["applicant_no"]) + "</td></tr>");
                sb.Append("<tr><td style='font-size:13.5pt; ' colspan='4'>&nbsp;Student's Name&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["Name"]) + "</td></tr>");
                sb.Append("<tr style='font-size:14.0pt;'><td style='width:125px;'>&nbsp;Class</td><td style='width:130px;'>:&nbsp;" + Convert.ToString(dt.Rows[0]["class_id"]) + "</td><td style='width:125px;'>Division</td><td style='width:100px;'>:&nbsp;" + Convert.ToString(dt.Rows[0]["division"]) + "</td></tr>");


                sb.Append("<tr><td colspan='4'>_____________________________________________________________________</td><tr>");
                sb.Append("<tr><td colspan='3' style='font-size:14.0pt;'>&nbsp;Sr No. &emsp;Particular's</td><td style='font-size:14.0pt; width:200px;'>Amount(Rs.)</td></tr>");
                sb.Append("<tr><td colspan='4'>_____________________________________________________________________</td></tr>");
                Int32 i = 1;
                decimal totalAmount = 0;
                decimal tutionfee=Convert.ToDecimal(feedt.Rows[0]["month_fee"])*12;
                decimal termfee = Convert.ToDecimal(feedt.Rows[0]["Term_FeeI"]) + Convert.ToDecimal(feedt.Rows[0]["Term_FeeII"]);
                sb.Append("<tr><td style='width:189px; font-size:14.0pt;' colspan='2'>&nbsp;" + i + "&emsp;&emsp;&emsp;Tution Fee</td><td style=' width:170px;font-size:14.0pt; '></td>");
                sb.Append("<td style=' width:189px; font-size:14.0pt;text-align:right;padding-right:130px;'> &emsp;" + tutionfee + "</td></tr>");
                totalAmount += tutionfee;
                i++;
                sb.Append("<tr><td style='width:189px; font-size:14.0pt;' colspan='2'>&nbsp;" + i + "&emsp;&emsp;&emsp;Term Fee</td><td style=' width:170px;font-size:14.0pt; '></td>");
                sb.Append("<td style=' width:189px; font-size:14.0pt;text-align:right;padding-right:130px;'> &emsp;" + termfee + "</td></tr>");
                totalAmount += termfee;
                i++;
                sb.Append("<tr><td style='width:189px; font-size:14.0pt;' colspan='2'>&nbsp;" + i + "&emsp;&emsp;&emsp;Identity Card</td><td style=' width:170px;font-size:14.0pt; '></td>");
                sb.Append("<td style=' width:189px; font-size:14.0pt;text-align:right;padding-right:130px;'> &emsp;" + Convert.ToDecimal(feedt.Rows[0]["IDCard"]) + "</td></tr>");
                totalAmount += Convert.ToDecimal(feedt.Rows[0]["IDCard"]);
                i++;
                sb.Append("<tr><td style='width:189px; font-size:14.0pt;' colspan='2'>&nbsp;" + i + "&emsp;&emsp;&emsp;IT Lab Fee</td><td style=' width:170px;font-size:14.0pt; '></td>");
                sb.Append("<td style=' width:189px; font-size:14.0pt;text-align:right;padding-right:130px;'> &emsp;" + Convert.ToDecimal(feedt.Rows[0]["ITLabfee"]) + "</td></tr>");
                totalAmount += Convert.ToDecimal(feedt.Rows[0]["ITLabfee"]);
                i++;
                sb.Append("<tr><td style='width:189px; font-size:14.0pt;' colspan='2'>&nbsp;" + i + "&emsp;&emsp;&emsp;Transfer Fee</td><td style=' width:170px;font-size:14.0pt; '></td>");
                sb.Append("<td style=' width:189px; font-size:14.0pt;text-align:right;padding-right:130px;'> &emsp;" + Convert.ToDecimal(dt.Rows[0]["Receipt_Amount"]) + "</td></tr>");
                totalAmount += Convert.ToDecimal(dt.Rows[0]["Receipt_Amount"]);
                i++;

                if (Convert.ToString(feedt.Rows[0]["CalenderFee"]) != "0" && feedt.Rows[0]["CalenderFee"].ToString() != "")
                {
                    sb.Append("<tr><td style='width:189px; font-size:14.0pt;' colspan='2'>&nbsp;" + i + "&emsp;&emsp;&emsp;Calendar Fee</td><td style=' width:170px;font-size:14.0pt; '></td>");
                    sb.Append("<td style=' width:189px; font-size:14.0pt;text-align:right;padding-right:130px;'> &emsp;" + Convert.ToDecimal(feedt.Rows[0]["CalenderFee"]) + "</td></tr>");
                    totalAmount += Convert.ToDecimal(feedt.Rows[0]["CalenderFee"]);
                    i++;
                }
                

                //sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                //sb.Append("<tr><td style='width:189px; font-size:14pt; '>Paid Fees</td><td style='width:170px '></td>");
                //if (Convert.ToString(dt.Rows[0]["Discount"]) != "0")
                //{
                //    sb.Append("<td style=' width:189px; font-size:14.0pt;  text-align:left;'> &emsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["PaidFee"])).PadLeft(10, ' ') + "</td></tr>");
                //}
                //else
                //{
                //    sb.Append("<td style='width:189px; font-size:14.0pt; text-align:left;'> &emsp;" + Convert.ToString(totalAmount.ToString().Contains(".") == false ? totalAmount.ToString() + ".00" : totalAmount.ToString()).PadLeft(10, ' ') + "</td>");
                //}
                //if (Convert.ToInt32(dt.Rows[0]["Discount"]).ToString() != "0")
                //{
                //    sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td><tr>");
                //    sb.Append("<tr><td style='width:189px; font-size:14.0pt; '>&emsp; &emsp; &nbsp;&emsp;Discount</td><td style=' width:170px;font-size:14.0pt; '>");
                //    sb.Append("<td style=' width:189px; font-size:14.0pt;  text-align:left;'>&emsp;" + Convert.ToString(dt.Rows[0]["Discount"]) + "</td></tr>");
                //}

            sb.Append("<tr><td colspan='4'>_____________________________________________________________________</td><tr>");
            sb.Append("<tr><td style='width:189px; font-size:14.0pt;' colspan='2'>&emsp;&emsp;&emsp;Total Fee</td><td style=' width:170px;font-size:14.0pt; '></td>");
            
            //sb.Append("<td style=' width:189px; font-size:14.0pt;text-align:right;padding-right:130px;''> &emsp;" + totalAmount + "</td></tr>");
            sb.Append("<td style=' width:189px; font-size:14.0pt;text-align:right;padding-right:130px;''> &emsp;" + admissiondt.Rows[0]["Total_Fee"] + "</td></tr>");
                
            sb.Append("<tr><td style='width:189px; font-size:14.0pt;' colspan='2'>&emsp;&emsp;&emsp;Paid Fee</td><td style=' width:170px;font-size:14.0pt; '></td>");
            sb.Append("<td style=' width:189px; font-size:14.0pt;text-align:right;padding-right:130px;''> &emsp;" + admissiondt.Rows[0]["Fee_Paid"] + "</td></tr>");

            if (Convert.ToString(admissiondt.Rows[0]["Refund_amount"]) != "0" && admissiondt.Rows[0]["Refund_amount"].ToString() != "")
            {
                sb.Append("<tr><td style='width:189px; font-size:14.0pt;' colspan='2'>&emsp;&emsp;&emsp;Refunded</td><td style=' width:170px;font-size:14.0pt; '></td>");
                sb.Append("<td style=' width:189px; font-size:14.0pt;text-align:right;padding-right:130px;''> &emsp;" + admissiondt.Rows[0]["Refund_amount"] + "</td></tr>");
            }
            

            }
                   
            sb.Append("<tr><td colspan='4'>_____________________________________________________________________</td><tr>");
            sb.Append("<tr><td style='width:189px; font-size:14.0pt; ' colspan='4'>Received By&emsp;&emsp;&emsp;&emsp;:&nbsp;&nbsp;" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</td></tr>");
            sb.Append("<tr><td style='width:189px; font-size:14.0pt; ' colspan='4'>Receiver's Signature&emsp;:</td></tr>");          
            sb.Append("<br/>");

            sb.Append("</Table>");
            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false))
            {
                sw.WriteLine(sb);
                sw.Close();
                sb = null;
            }

        }
        catch (Exception d)
        {

        }
        return FileName + ".html";
    }

    [WebMethod]
    public static string GetStudentFee(string Applicant)
    {
        string strresult = "0";
        try
        {
            OperationClass opration = new OperationClass();            
            strresult = opration.ExecuteScalar4Command(string.Format(@"select count(applicant_no) as NoOfEntry from tblfeemaster 
where applicant_no='{0}' and Acadmic_Year={1}", Applicant, HttpContext.Current.Session["year"]));
        }
        catch (Exception)
        {
            return "0";
        }
        return strresult;
    }    
}