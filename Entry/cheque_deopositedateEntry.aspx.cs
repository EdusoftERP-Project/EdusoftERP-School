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
using System.Text;
using System.Web.Services;
using System.IO;
using System.Globalization;

public partial class Entry_cheque_deopositedateEntry : System.Web.UI.Page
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
    public static List<BusinessEntities> GetChequeDetails(string startdate, string enddate, string student, string batchcode, Int32 code)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            //code = 3;
            string condition = "", orderClause = "", condition1 = "";
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();
            DataTable data = new DataTable();
            DataTable dtmain = new DataTable();
            Int32 i = 0;
            HttpContext.Current.Session["date"] = startdate + " - " + enddate;
            if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
                operation.AcadmicYear();
            DataTable dtadmission = new DataTable();
            if (startdate != "" && enddate == "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')=0";
                orderClause = " order by a.created_on asc";
            }
            if (startdate != "" && enddate != "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");

                condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101),'" + enddate + "')>=0";
                condition1 = condition1 + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101),'" + enddate + "')>=0";

                orderClause = " order by a.created_on asc";
            }
            if (student != "" && student.ToLower() != "yyy")
            {
                condition = condition + " and applicant_no=" + student.Trim();
                condition1 = condition1 + " and c.student_code=" + student.Trim();
                //orderClause = "  order by a.batch_id asc";

            }
            if (batchcode != "" && batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select")
            {
                condition = condition + " and a.batch_code in (select distinct BatchCode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                condition1 = condition1 + " and a.batch_code in (select distinct BatchCode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";

                //orderClause = " order by a.created_on asc";
            }
            if (Convert.ToInt32(code )== 1)
            {
                //                dtadmission = operation.GetTable4Command(
                //                       string.Format(@"select distinct c.student_code,b.batch_id,b.Batch_for,a.Batch_Code,roman_keyword+'/'+a.division 'STD',a.roll_number 'roll',
                //upper(a.surname) +' '+upper(a.name)+' '+upper(a.father_name) as'name',Roman_Keyword class,a.Division,case when isnull(Father_Mobile_number,0) != 0   then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)     when ISNULL(Mother_Mobile_Number,0) !=0 then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number) else convert(varchar,Self_Moblie_Number) end 'contact' ,fee_paid,cheque_dd_no,convert(varchar(12),cheque_date,103) cheque_date,upper(bank_name)bank_name,upper(branch)branch,'AF' as 'Fee Type'
                //from tbladmissionfeemaster a,tblbatchmaster b,tblstudentmaster c ,tblclassmaster d
                //where applicant_type = convert(varchar,c.student_code) and a.class_name=d.class_name
                //and a.class_name=b.Batch_for and a.division=d.division and isnull(iscancelled,0) = 0 and isnull(cheque_dd_no,0)!=0 and (isnull(isbounced,0)=1 or isnull(isbounced,0)=0) and a.acadmic_year=b.acadmic_year and a.acadmic_year={0} {3} 
                //union all
                //select distinct c.student_code,b.batch_id,b.Batch_for,b.BatchCode,roman_keyword+'/'+a.division 'STD',a.roll_number 'roll',
                //upper(c.surname) +' '+upper(c.name) +' '+upper(c.father_name) as'name',Roman_Keyword class,a.Division,case when isnull(Father_Mobile_number,0) != 0   then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)     when ISNULL(Mother_Mobile_Number,0) !=0 then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number) else convert(varchar,Self_Moblie_Number) end 'contact' ,Receipt_Amount fee_paid,cheque_dd_no,convert(varchar(12),cheque_date,103) cheque_date,upper(bank_name)bank_name,upper(branch)branch,
                //case 	 
                //     when Fee_Type=5 then 'UF' 
                //	 when Fee_Type=6 then 'BF' 
                //	 when Fee_Type=7 then 'AF'
                //     when Fee_Type=9 then 'TU/CM/T-II/EX/IN' 
                //	 when Fee_Type=10 then 'DF' 
                //	 when Fee_Type=11 then 'BF' 
                //	 when Fee_Type=14 then 'OF' 
                //END	 'Fee Type'
                //from tblfeemaster a,tblbatchmaster b,tblstudentmaster c ,tblclassmaster d
                //where Applicant_No = student_code and 
                //ltrim(rtrim(a.class_id))=ltrim(rtrim(d.class_name)) and a.division=d.division and ltrim(rtrim(a.class_id))=ltrim(rtrim(b.batch_for))
                //and a.batch_code=b.batchcode  and isnull(cheque_dd_no,0)!=0 and isnull(isbounced,0)=0 and a.acadmic_year=b.acadmic_year and a.acadmic_year={0} {1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, orderClause, condition1));
                //            }
                //            else
                //            {
                //                dtadmission = operation.GetTable4Command(
                //                       string.Format(@"select distinct c.student_code,b.batch_id,b.Batch_for,a.Batch_Code,roman_keyword+'/'+a.division 'STD',a.roll_number 'roll',
                //upper(a.surname) +' '+upper(a.name)+' '+upper(a.father_name) as'name',Roman_Keyword class,a.Division,case when isnull(Father_Mobile_number,0) != 0   then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)     when ISNULL(Mother_Mobile_Number,0) !=0 then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number) else convert(varchar,Self_Moblie_Number) end 'contact' ,fee_paid,cheque_dd_no,convert(varchar(12),cheque_date,103) cheque_date,upper(bank_name)bank_name,upper(branch)branch,'AF' as 'Fee Type'
                //from tbladmissionfeemaster a,tblbatchmaster b,tblstudentmaster c ,tblclassmaster d
                //where applicant_type = convert(varchar,c.student_code) and a.class_name=d.class_name
                //and a.class_name=b.Batch_for and a.division=d.division and isnull(iscancelled,0) = 0 and isnull(cheque_dd_no,0)!=0 and  isnull(isbounced,0)=1 and a.acadmic_year=b.acadmic_year and a.acadmic_year={0} {3} 
                //union all
                //select distinct c.student_code,b.batch_id,b.Batch_for,b.BatchCode,roman_keyword+'/'+a.division 'STD',a.roll_number 'roll',
                //upper(c.surname) +' '+upper(c.name) +' '+upper(c.father_name) as'name',Roman_Keyword class,a.Division,case when isnull(Father_Mobile_number,0) != 0   then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)     when ISNULL(Mother_Mobile_Number,0) !=0 then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number) else convert(varchar,Self_Moblie_Number) end 'contact' ,Receipt_Amount fee_paid,cheque_dd_no,convert(varchar(12),cheque_date,103) cheque_date,upper(bank_name)bank_name,upper(branch)branch,
                //case 
                //     when Fee_Type=5 then 'UF' 
                //	 when Fee_Type=6 then 'BF' 
                //	 when Fee_Type=7 then 'AF'
                //     when Fee_Type=9 then 'TU/CM/T-II/EX/IN' 
                //	 when Fee_Type=10 then 'DF' 
                //	 when Fee_Type=11 then 'BF' 
                //	 when Fee_Type=14 then 'OF' 
                //END	 'Fee Type'
                //from tblfeemaster a,tblbatchmaster b,tblstudentmaster c ,tblclassmaster d
                //where Applicant_No = student_code and 
                //ltrim(rtrim(a.class_id))=ltrim(rtrim(d.class_name)) and ltrim(rtrim(a.class_id))=ltrim(rtrim(b.batch_for))
                //and a.acadmic_year=b.acadmic_year and a.division=d.division and isnull(cheque_dd_no,0)!=0 and isnull(isbounced,0)=1 and a.batch_code=b.batchcode  and 
                //isnull(cheque_dd_no,0)!=0 and a.acadmic_year={0} {1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, orderClause, condition1));


                //code by vatsla


                dtadmission = operation.GetTable4Command(
                       string.Format(@"select distinct c.student_code,b.batch_id,b.Batch_for,a.Batch_Code,roman_keyword+'/'+a.division 'Standard',a.roll_number 'roll',
upper(a.surname) +' '+upper(a.name)+' '+upper(a.father_name) as'name',Roman_Keyword class,a.Division,case when isnull(Father_Mobile_number,0) != 0   then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)     when ISNULL(Mother_Mobile_Number,0) !=0 then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number) else convert(varchar,Self_Moblie_Number) end 'contact' ,fee_paid,a.cheque_dd_no,convert(varchar, a.created_on, 103) cheque_date,a.created_on,upper(bank_name)bank_name,upper(a.branch)branch,'AF' as 'Fee Type'
from tbladmissionfeemaster a,tblbatchmaster b,tblstudentmaster c ,tblclassmaster d,tblchequebouncedetails e
where applicant_type = convert(varchar,c.student_code) and a.class_name=d.class_name and paymentmode=2 and a.cheque_dd_no in(select  cheque_dd_no from tblchequebouncedetails where acadmic_year={0})
and a.class_name=b.Batch_for and a.division=d.division and isnull(iscancelled,0) = 0 and isnull(a.cheque_dd_no,0)!='0' and isnull(isbounced,0)=0 and a.acadmic_year=b.acadmic_year and a.acadmic_year={0} {3} 
union all
select distinct c.student_code,b.batch_id,b.Batch_for,b.BatchCode,roman_keyword+'/'+a.division 'Standard',a.roll_number 'roll',
upper(c.surname) +' '+upper(c.name) +' '+upper(c.father_name) as'name',Roman_Keyword class,a.Division,case when isnull(Father_Mobile_number,0) != 0   then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)     when ISNULL(Mother_Mobile_Number,0) !=0 then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number) else convert(varchar,Self_Moblie_Number) end 'contact' ,Receipt_Amount fee_paid,a.cheque_dd_no,convert(varchar, a.created_on, 103) cheque_date,a.created_on,upper(bank_name)bank_name,upper(a.branch)branch,
case 	 
     when Fee_Type=5 then 'UF' 
	 when Fee_Type=6 then 'BF' 
	 when Fee_Type=7 then 'AF'
     when Fee_Type=9 then 'TU/CM/T-II/EX/IN' 
	 when Fee_Type=10 then 'DF' 
	 when Fee_Type=11 then 'BF' 
	 when Fee_Type=14 then 'OF' 
END	 'Fee Type'
from tblfeemaster a,tblbatchmaster b,tblstudentmaster c ,tblclassmaster d,tblchequebouncedetails e
where Applicant_No = c.student_code and paymentmode=2 and 
ltrim(rtrim(a.class_id))=ltrim(rtrim(d.class_name)) and a.division=d.division and ltrim(rtrim(a.class_id))=ltrim(rtrim(b.batch_for)) and a.cheque_dd_no in(select  cheque_dd_no from tblchequebouncedetails where acadmic_year={0})
and a.batch_code=b.batchcode  and isnull(a.cheque_dd_no,0)!='0' and isnull(isbounced,0)=0 and a.acadmic_year=b.acadmic_year and a.acadmic_year={0} {1}   ORDER BY a.created_on asc", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, orderClause, condition1));
            }
            else if (Convert.ToInt32(code) == 2)
            {
                dtadmission = operation.GetTable4Command(
                       string.Format(@"select distinct c.student_code,b.batch_id,b.Batch_for,a.Batch_Code,roman_keyword+'/'+a.division 'Standard',a.roll_number 'roll',
upper(a.surname) +' '+upper(a.name)+' '+upper(a.father_name) as'name',Roman_Keyword class,a.Division,case when isnull(Father_Mobile_number,0) != 0   then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)     when ISNULL(Mother_Mobile_Number,0) !=0 then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number) else convert(varchar,Self_Moblie_Number) end 'contact' ,fee_paid,cheque_dd_no,convert(varchar, a.created_on, 103) cheque_date,a.created_on,upper(bank_name)bank_name,upper(branch)branch,'AF' as 'Fee Type'
from tbladmissionfeemaster a,tblbatchmaster b,tblstudentmaster c ,tblclassmaster d
where applicant_type = convert(varchar,c.student_code) and a.class_name=d.class_name and paymentmode=2
and a.class_name=b.Batch_for and a.division=d.division and isnull(iscancelled,0) = 0 and isnull(cheque_dd_no,0)!='0' and  isnull(isbounced,0)=1 and a.acadmic_year=b.acadmic_year and a.acadmic_year={0} {3} 
union all
select distinct c.student_code,b.batch_id,b.Batch_for,b.BatchCode,roman_keyword+'/'+a.division 'Standard',a.roll_number 'roll',
upper(c.surname) +' '+upper(c.name) +' '+upper(c.father_name) as'name',Roman_Keyword class,a.Division,case when isnull(Father_Mobile_number,0) != 0   then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)     when ISNULL(Mother_Mobile_Number,0) !=0 then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number) else convert(varchar,Self_Moblie_Number) end 'contact' ,Receipt_Amount fee_paid,cheque_dd_no,convert(varchar, a.created_on, 103) cheque_date,a.created_on,upper(bank_name)bank_name,upper(branch)branch,
case 
     when Fee_Type=5 then 'UF' 
	 when Fee_Type=6 then 'BF' 
	 when Fee_Type=7 then 'AF'
     when Fee_Type=9 then 'TU/CM/T-II/EX/IN' 
	 when Fee_Type=10 then 'DF' 
	 when Fee_Type=11 then 'BF' 
	 when Fee_Type=14 then 'OF' 
END	 'Fee Type'
from tblfeemaster a,tblbatchmaster b,tblstudentmaster c ,tblclassmaster d
where Applicant_No = student_code and paymentmode=2 and 
ltrim(rtrim(a.class_id))=ltrim(rtrim(d.class_name)) and ltrim(rtrim(a.class_id))=ltrim(rtrim(b.batch_for))
and a.acadmic_year=b.acadmic_year and a.division=d.division and isnull(cheque_dd_no,0)!='0' and isnull(isbounced,0)=1 and a.batch_code=b.batchcode  and 
isnull(cheque_dd_no,0)!=0 and a.acadmic_year={0} {1}  ORDER BY a.created_on asc", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, orderClause, condition1));



            }
            else if (Convert.ToInt32(code) == 3)
            {
                dtadmission = operation.GetTable4Command(
                        string.Format(@"select distinct c.student_code,b.batch_id,b.Batch_for,a.Batch_Code,roman_keyword+'/'+a.division 'Standard',a.roll_number 'roll',
upper(a.surname) +' '+upper(a.name)+' '+upper(a.father_name) as'name',Roman_Keyword class,a.Division,case when isnull(Father_Mobile_number,0) != 0   then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)     when ISNULL(Mother_Mobile_Number,0) !=0 then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number) else convert(varchar,Self_Moblie_Number) end 'contact' ,fee_paid,cheque_dd_no collate database_default as cheque_dd_no,convert(varchar, a.created_on, 103) cheque_date,a.created_on,upper(bank_name)bank_name,upper(branch)branch,'AF' as 'Fee Type',convert(varchar(10),getdate(),103) as today,a.receipt_no,a.chkDepositeDate
from tbladmissionfeemaster a,tblbatchmaster b,tblstudentmaster c ,tblclassmaster d
where applicant_type = convert(varchar,c.student_code) and a.class_name=d.class_name and paymentmode=2
and a.class_name=b.Batch_for and a.division=d.division and isnull(iscancelled,0) = 0 and isnull(cheque_dd_no,0)!='0'
and isnull(a.chkDepositeDate,null) is null and a.acadmic_year=b.acadmic_year and a.acadmic_year={0} {3} 
union all
select distinct c.student_code,b.batch_id,b.Batch_for,b.BatchCode,roman_keyword+'/'+a.division 'Standard',a.roll_number 'roll',
upper(c.surname) +' '+upper(c.name) +' '+upper(c.father_name) as'name',Roman_Keyword class,a.Division,case when isnull(Father_Mobile_number,0) != 0   then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)     when ISNULL(Mother_Mobile_Number,0) !=0 then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number) else convert(varchar,Self_Moblie_Number) end 'contact' ,Receipt_Amount fee_paid,cheque_dd_no collate database_default as cheque_dd_no,convert(varchar, a.created_on, 103) cheque_date,a.created_on,upper(bank_name)bank_name,upper(branch)branch,
case 	 
     when Fee_Type=5 then 'UF' 
	 when Fee_Type=6 then 'BF' 
	 when Fee_Type=7 then 'AF'
     when Fee_Type=9 then 'TU/CM/T-II/EX/IN' 
	 when Fee_Type=10 then 'DF' 
	 when Fee_Type=11 then 'BF' 
	 when Fee_Type=14 then 'OF' 
END	 'Fee Type',convert(varchar(10),getdate(),103) as today,a.receipt_no,a.chkDepositeDate
from tblfeemaster a,tblbatchmaster b,tblstudentmaster c ,tblclassmaster d
where Applicant_No = student_code and paymentmode=2 and 
ltrim(rtrim(a.class_id))=ltrim(rtrim(d.class_name)) and a.division=d.division and ltrim(rtrim(a.class_id))=ltrim(rtrim(b.batch_for))
and a.batch_code=b.batchcode  and isnull(cheque_dd_no,0)!='0' and isnull(a.chkDepositeDate,null) is null and a.acadmic_year=b.acadmic_year and a.acadmic_year={0} {1}  ORDER BY a.created_on asc", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, orderClause, condition1));
            }
            else if (Convert.ToInt32(code) == 5)
            {
                dtadmission = operation.GetTable4Command(
                        string.Format(@"select distinct c.student_code,b.batch_id,b.Batch_for,a.Batch_Code,roman_keyword+'/'+a.division 'Standard',a.roll_number 'roll',
upper(a.surname) +' '+upper(a.name)+' '+upper(a.father_name) as'name',Roman_Keyword class,a.Division,case when isnull(Father_Mobile_number,0) != 0   then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)     when ISNULL(Mother_Mobile_Number,0) !=0 then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number) else convert(varchar,Self_Moblie_Number) end 'contact' ,fee_paid,cheque_dd_no collate database_default as cheque_dd_no,convert(varchar, a.created_on, 103) cheque_date,a.created_on,upper(bank_name)bank_name,upper(branch)branch,'AF' as 'Fee Type',convert(varchar(10),getdate(),103) as today,a.receipt_no,a.chkDepositeDate
from tbladmissionfeemaster a,tblbatchmaster b,tblstudentmaster c ,tblclassmaster d
where applicant_type = convert(varchar,c.student_code) and a.class_name=d.class_name and paymentmode=2
and a.class_name=b.Batch_for and a.division=d.division and isnull(iscancelled,0) = 0
and isnull(cheque_dd_no,0)!='0' and isnull(a.chkDepositeDate,null) is not null and a.acadmic_year=b.acadmic_year and a.acadmic_year={0} {3} 
union all
select distinct c.student_code,b.batch_id,b.Batch_for,b.BatchCode,roman_keyword+'/'+a.division 'Standard',a.roll_number 'roll',
upper(c.surname) +' '+upper(c.name) +' '+upper(c.father_name) as'name',Roman_Keyword class,a.Division,case when isnull(Father_Mobile_number,0) != 0   then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)     when ISNULL(Mother_Mobile_Number,0) !=0 then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number) else convert(varchar,Self_Moblie_Number) end 'contact' ,Receipt_Amount fee_paid,cheque_dd_no collate database_default as cheque_dd_no,convert(varchar, a.created_on, 103) cheque_date,a.created_on,upper(bank_name)bank_name,upper(branch)branch,
case 	 
     when Fee_Type=5 then 'UF' 
	 when Fee_Type=6 then 'BF' 
	 when Fee_Type=7 then 'AF'
     when Fee_Type=9 then 'TU/CM/T-II/EX/IN' 
	 when Fee_Type=10 then 'DF' 
	 when Fee_Type=11 then 'BF' 
	 when Fee_Type=14 then 'OF' 
END	 'Fee Type',convert(varchar(10),getdate(),103) as today,a.receipt_no,a.chkDepositeDate
from tblfeemaster a,tblbatchmaster b,tblstudentmaster c ,tblclassmaster d
where Applicant_No = student_code and paymentmode=2 and 
ltrim(rtrim(a.class_id))=ltrim(rtrim(d.class_name)) and a.division=d.division and ltrim(rtrim(a.class_id))=ltrim(rtrim(b.batch_for))
and a.batch_code=b.batchcode  and isnull(cheque_dd_no,0)!='0' and isnull(a.chkDepositeDate,null) is not null and a.acadmic_year=b.acadmic_year and a.acadmic_year={0} {1}  ORDER BY a.created_on asc", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, orderClause, condition1));
            }
            else
            {
                dtadmission = operation.GetTable4Command(
                      string.Format(@"select distinct c.student_code,b.batch_id,b.Batch_for,a.Batch_Code,roman_keyword+'/'+a.division 'Standard',a.roll_number 'roll',
upper(a.surname) +' '+upper(a.name)+' '+upper(a.father_name) as'name',Roman_Keyword class,a.Division,case when isnull(Father_Mobile_number,0) != 0   then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)     when ISNULL(Mother_Mobile_Number,0) !=0 then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number) else convert(varchar,Self_Moblie_Number) end 'contact' ,fee_paid,a.cheque_dd_no collate database_default as cheque_dd_no,convert(varchar, a.created_on, 103) cheque_date,a.created_on,upper(a.bank_name)bank_name,upper(a.branch)branch,'AF' as 'Fee Type'
from tbladmissionfeemaster a,tblbatchmaster b,tblstudentmaster c ,tblclassmaster d
where applicant_type = convert(varchar,c.student_code) and a.class_name=d.class_name and paymentmode=2
and a.class_name=b.Batch_for and a.division=d.division and isnull(iscancelled,0) = 0 and isnull(a.cheque_dd_no,0)!='0' and a.acadmic_year=b.acadmic_year and a.acadmic_year={0} {3} 
and a.cheque_dd_no not in(select  cheque_dd_no from tblchequebouncedetails where acadmic_year={0})
union all
select distinct c.student_code,b.batch_id,b.Batch_for,b.BatchCode,roman_keyword+'/'+a.division 'Standard',a.roll_number 'roll',
upper(c.surname) +' '+upper(c.name) +' '+upper(c.father_name) as'name',Roman_Keyword class,a.Division,case when isnull(Father_Mobile_number,0) != 0   then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)     when ISNULL(Mother_Mobile_Number,0) !=0 then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number) else convert(varchar,Self_Moblie_Number) end 'contact' ,Receipt_Amount fee_paid,a.cheque_dd_no  collate database_default as cheque_dd_no,convert(varchar, a.created_on, 103) cheque_date,a.created_on,upper(a.bank_name)bank_name,upper(a.branch)branch,
case 	 
     when Fee_Type=5 then 'UF' 
	 when Fee_Type=6 then 'BF' 
	 when Fee_Type=7 then 'AF'
     when Fee_Type=9 then 'TU/CM/T-II/EX/IN' 
	 when Fee_Type=10 then 'DF' 
	 when Fee_Type=11 then 'BF' 
	 when Fee_Type=14 then 'OF' 
END	 'Fee Type'
from tblfeemaster a,tblbatchmaster b,tblstudentmaster c ,tblclassmaster d
where Applicant_No = c.student_code and paymentmode=2 and 
ltrim(rtrim(a.class_id))=ltrim(rtrim(d.class_name)) and a.division=d.division and ltrim(rtrim(a.class_id))=ltrim(rtrim(b.batch_for))
and a.batch_code=b.batchcode  and isnull(a.cheque_dd_no,0)!='0' and a.acadmic_year=b.acadmic_year and a.acadmic_year={0} {1} and 
a.cheque_dd_no not in(select  cheque_dd_no from tblchequebouncedetails where acadmic_year={0})  ORDER BY a.created_on asc", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, orderClause, condition1));

            }
            if (dtadmission.Rows.Count > 0)
            {
                dtmain.Columns.AddRange(new DataColumn[]
                    {                                     
                    new DataColumn("Sr No."),  new DataColumn("Name"),              
                     new DataColumn("Standard"),new DataColumn("Roll No"),new DataColumn("Amount"),
                     new DataColumn("Cheque No"),new DataColumn("Date"),new DataColumn("Bank"),
                     new DataColumn("Branch"),new DataColumn("Contact No", typeof (String)),new DataColumn("Fee Type"),
                    });

                foreach (DataRow rr in dtadmission.Rows)
                {
                    DataRow row = dtmain.NewRow();
                    i++;
                    row[0] = Convert.ToString(i);
                    row[1] = rr["Name"]; row[2] = rr["Standard"]; row[3] = rr["roll"]; row[4] = rr["fee_paid"]; row[5] = rr["cheque_dd_no"];
                    row[6] = rr["cheque_date"]; row[7] = rr["bank_name"]; row[8] = rr["branch"]; row[9] = rr["contact"]; row[10] = rr["Fee Type"];
                    dtmain.Rows.Add(row);
                }
                HttpContext.Current.Session["dt"] = dtmain.DefaultView.ToTable(true, "Sr No.", "Date", "Name", "Standard", "Roll No", "Cheque No", "Bank", "Branch", "Amount", "Contact No");
                int cnt = 0;
                decimal Gradtotal = 0;
                foreach (DataRow row in dtadmission.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.ChequeDate = Convert.ToString(row["chkDepositeDate"]) == DBNull.Value.ToString() ? "" : Convert.ToString(row["chkDepositeDate"]);
                    bussiness.ReceiptNo = Convert.ToInt32(row["receipt_no"]);
                    bussiness.Datenew = Convert.ToString(row["today"]);
                    bussiness.ID = Convert.ToInt32(row["Batch_ID"]);
                    bussiness.BatchCode = Convert.ToString(row["Batch_Code"]);
                    bussiness.Name = Convert.ToString(row["name"]);
                    bussiness.Division = Convert.ToString(row["Division"]).ToUpper() == "NULL" ? Convert.ToString(row["Class"]) : Convert.ToString(row["Class"]) + "/" + Convert.ToString(row["Division"]).ToUpper();
                    bussiness.StudentCode = Convert.ToString(row["student_code"]);
                    bussiness.SelfMobile = Convert.ToString(row["contact"]).ToUpper() == "" ? "-" : Convert.ToString(row["contact"]);
                    bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(row["fee_paid"]).PadLeft(10, ' '));
                    Gradtotal += Convert.ToDecimal(row["fee_paid"]);
                    bussiness.strClass = Convert.ToString(row["Standard"]);
                    bussiness.RollNumber = Convert.ToInt32(row["roll"]);
                    bussiness.GrandTotalFee = Gradtotal;
                    bussiness.ChequeNo = Convert.ToInt32(row["cheque_dd_no"]);
                    bussiness.BankName = Convert.ToString(row["bank_name"]).ToUpper();
                    bussiness.BranchName = Convert.ToString(row["branch"]).ToUpper();
                    bussiness.Date = Convert.ToString(row["cheque_date"]) == "01/01/1900" ? "" : Convert.ToString(row["cheque_date"]);
                    bussiness.Remarks = Convert.ToString(row["Fee type"]);
                    string sqlsmsquery = string.Format(@"select isnull(Self_Moblie_Number,'0') 'Self_Moblie_Number',isnull(Father_Mobile_number,'0') 'Father_Mobile_number',
isnull(Mother_Mobile_Number,'0') 'Mother_Mobile_Number',isnull(Father_Email_Address,'') Father_Email_Address,isnull(Mother_Email_Address,'')Mother_Email_Address
from tblstudentmaster where Convert(varchar,student_code)='{0}'", Convert.ToString(row["student_code"]));
                    DataTable dt1 = operation.GetTable4Command(sqlsmsquery);
                    if (dt1.Rows.Count > 0)
                    {
                        string sm = "", fm = "", mm = "";
                        if (dt1.Rows[0]["Father_Email_Address"] != null || dt1.Rows[0]["Father_Email_Address"] != "0")
                            if (Convert.ToString(dt1.Rows[0]["Father_Email_Address"]).Length > 5)
                                fm = Convert.ToString(dt1.Rows[0]["Father_Email_Address"]);
                        if (dt1.Rows[0]["Mother_Email_Address"] != null || dt1.Rows[0]["Mother_Email_Address"] != "0")
                            if (Convert.ToString(dt1.Rows[0]["Mother_Email_Address"]).Length > 5)
                                mm = Convert.ToString(dt1.Rows[0]["Mother_Email_Address"]);
                        string sph = "", fph = "", mph = "";
                        if (dt1.Rows[0]["Self_Moblie_Number"] != null || dt1.Rows[0]["Self_Moblie_Number"] != "0")
                            if (Convert.ToString(dt1.Rows[0]["Self_Moblie_Number"]).Length > 9)
                                sph = Convert.ToString(dt1.Rows[0]["Self_Moblie_Number"]);
                        if (dt1.Rows[0]["Father_Mobile_number"] != null || dt1.Rows[0]["Father_Mobile_number"] != "0")
                            if (Convert.ToString(dt1.Rows[0]["Father_Mobile_number"]).Length > 9)
                                fph = Convert.ToString(dt1.Rows[0]["Father_Mobile_number"]);
                        if (dt1.Rows[0]["Mother_Mobile_Number"] != null || dt1.Rows[0]["Mother_Mobile_Number"] != "0")
                            if (Convert.ToString(dt1.Rows[0]["Mother_Mobile_Number"]).Length > 9)
                                mph = Convert.ToString(dt1.Rows[0]["Mother_Mobile_Number"]);
                        bussiness.FatherMobile = (sph + " " + fph + " " + mph).Trim();
                    }
                    else
                    {
                        //bussiness.SelfMail = "";
                        bussiness.FatherMobile = "";
                    }
                    string bounce = operation.ExecuteScalar4Command(string.Format(@"select Convert(int,isnull(Isbounce,0)) from tblchequebouncedetails where cheque_dd_no={0} and student_code={1}", Convert.ToInt32(row["cheque_dd_no"]), Convert.ToString(row["student_code"])));
                    bussiness.Isselected = Convert.ToBoolean(bounce == "" ? 0 : Convert.ToInt32(bounce));

                    ilist.Add(bussiness);
                }
            }

        }
        catch (Exception rt)
        {
            return null;
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetChequeDetailsOnBatchEnter(string startdate, string enddate, string student, string batchcode)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "", orderClause = "";
            DateTime datestart = new DateTime();
            Int32 i = 0;
            DateTime dateend = new DateTime();
            DataTable data = new DataTable();
            DataTable dtmain = new DataTable();
            if (startdate != "" && enddate == "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')=0";

                orderClause = " order by a.created_on asc";
            }
            if (startdate != "" && enddate != "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");


                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");

                condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101),'" + enddate + "')>=0";

                orderClause = " order by a.created_on asc";
            }
            if (batchcode != "")
            {
                if (batchcode.ToLower() != "yyy")
                {
                    //condition = condition + " and  rtrim(ltrim(lower(batchcode)))='" + batchcode.ToLower().Trim() + "'";
                    condition = condition + " and a.batch_code in (select BatchCode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))like '" + batchcode.ToLower().Trim() + "%' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                }
                orderClause = " order by BatchCode asc";
            }

            DataTable dtadmission = operation.GetTable4Command(
                    string.Format(@"select distinct c.student_code,b.Batch_for,a.Batch_Code,
upper(a.surname) +' '+upper(a.name)+' '+upper(a.father_name) as'name',Roman_Keyword class,a.Division,case when isnull(Father_Mobile_number,0) != 0   then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)     when ISNULL(Mother_Mobile_Number,0) !=0 then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number) else convert(varchar,Self_Moblie_Number) end 'contact' ,fee_paid,cheque_dd_no,convert(varchar(12),cheque_date,103) cheque_date,bank_name,branch,'AF' as 'Fee Type'
from tbladmissionfeemaster a,tblbatchmaster b,tblstudentmaster c ,tblclassmaster d
where applicant_type = convert(varchar,c.student_code) and a.class_name=d.class_name
and a.batch_code=b.batchcode  and isnull(iscancelled,0) = 0 and isnull(cheque_dd_no,0)!=0  and a.acadmic_year={0} {1} 

union all
select distinct c.student_code,a.batch_id,b.Batch_for,a.Batch_Code,upper(c.name) +' '+upper(c.father_name)+' '+upper(c.surname) as'name',Roman_Keyword class,a.Division,case when isnull(Father_Mobile_number,0) != 0   then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)     when ISNULL(Mother_Mobile_Number,0) !=0 then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number) else convert(varchar,Self_Moblie_Number) end 'contact' ,Receipt_Amount fee_paid,cheque_dd_no,convert(varchar(12),cheque_date,103) cheque_date,bank_name,branch,case when Fee_Type=2 then 'IF' 
	 when Fee_Type=3 then 'EF' 
	 when Fee_Type=4 then 'MF' 
	 when Fee_Type=5 then 'CBF' 
	 when Fee_Type=6 then 'ITF' 
	 when Fee_Type=7 then 'SLB'
     when Fee_Type=8 then 'TF'
     when Fee_Type=9 then 'CF' 
END	 'Fee Type'
from tblfeemaster a,tblbatchmaster b,tblstudentmaster c ,tblclassmaster d
where Applicant_No = student_code and a.class_id=d.class_name
and a.batchcode=b.batchcode  and isnull(cheque_dd_no,0)!=0 and a.acadmic_year={0} {1} ", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, orderClause));

            if (dtadmission.Rows.Count > 0 && dtadmission != null)
            {
                dtmain.Columns.AddRange(new DataColumn[]
                    {                                     
                    new DataColumn("Sr No."),  new DataColumn("Name"),              
                     new DataColumn("Standard"),new DataColumn("Roll No"),new DataColumn("Amount"),
                     new DataColumn("Cheque No"),new DataColumn("Date"),new DataColumn("Bank"),
                     new DataColumn("Branch"),new DataColumn("Contact No"),new DataColumn("Fee Type"),
                    });

                foreach (DataRow rr in dtadmission.Rows)
                {
                    DataRow row = dtmain.NewRow();
                    i++;
                    row[0] = Convert.ToString(i);
                    row[1] = rr["Name"]; row[2] = rr["Standard"]; row[3] = rr["roll"]; row[4] = rr["fee_paid"]; row[5] = rr["cheque_dd_no"];
                    row[6] = rr["cheque_date"]; row[7] = rr["bank_name"]; row[8] = rr["branch"]; row[9] = rr["contact"]; row[10] = rr["Fee Type"];
                    dtmain.Rows.Add(row);
                }
                //HttpContext.Current.Session["dt"] = dtadmission;
                int cnt = 0;
                decimal Gradtotal = 0;
                foreach (DataRow row in dtmain.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.ID = Convert.ToInt32(row["Batch_ID"]);
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                    bussiness.Name = Convert.ToString(row["name"]);
                    //bussiness.Class = Convert.ToString(row["Class"]);
                    bussiness.Division = Convert.ToString(row["Division"]).ToUpper() == "NULL" ? Convert.ToString(row["Class"]) : Convert.ToString(row["Class"]) + "/" + Convert.ToString(row["Division"]).ToUpper();
                    bussiness.StudentCode = Convert.ToString(row["student_code"]);
                    bussiness.SelfMobile = Convert.ToString(row["contact"]).ToUpper() == "" ? "-" : Convert.ToString(row["contact"]);
                    bussiness.PaidFee = Convert.ToDecimal(row["fee_paid"]);
                    Gradtotal += Convert.ToDecimal(row["fee_paid"]);
                    bussiness.GrandTotalFee = Gradtotal;
                    bussiness.ChequeNo = Convert.ToInt32(row["cheque_dd_no"]);
                    bussiness.BankName = Convert.ToString(row["bank_name"]);
                    bussiness.BranchName = Convert.ToString(row["branch"]);
                    bussiness.Date = Convert.ToString(row["cheque_date"]) == "01/01/1900" ? "" : Convert.ToString(row["cheque_date"]);
                    string bounce = operation.ExecuteScalar4Command(string.Format(@"select Convert(int,isnull(Isbounce,0)) from tblchequebouncedetails where cheque_dd_no={0} and student_code={1}", Convert.ToInt32(row["cheque_dd_no"]), Convert.ToString(row["student_code"])));
                    bussiness.Isselected = Convert.ToBoolean(bounce == "" ? 0 : Convert.ToInt32(bounce));
                    bussiness.Remarks = Convert.ToString(row["Fee type"]);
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
    public static List<BusinessEntities> GetChequeDetailsOnStudentEnter(string startdate, string enddate, string student, string batchcode)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "", orderClause = "", condition1 = "";
            if (student != "")
            {
                if (student.ToLower() != "yyy")
                {
                    condition = condition + " and applicant_no=" + student.Trim();
                    condition1 = condition1 + " and c.student_code=" + student.Trim();
                }
                orderClause = "  order by a.batch_code asc";

            }

            DataTable dtadmission = operation.GetTable4Command(
                    string.Format(@"select distinct c.student_code,b.Batch_for,a.Batch_Code,
upper(a.surname) +' '+upper(a.name)+' '+upper(a.father_name) as'name',Roman_Keyword class,a.Division,case when isnull(Father_Mobile_number,0) != 0   then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)     when ISNULL(Mother_Mobile_Number,0) !=0 then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number) else convert(varchar,Self_Moblie_Number) end 'contact' ,fee_paid,cheque_dd_no,convert(varchar(12),cheque_date,103) cheque_date,bank_name,branch,'AF' as 'Fee Type'
from tbladmissionfeemaster a,tblbatchmaster b,tblstudentmaster c ,tblclassmaster d
where applicant_type = convert(varchar,c.student_code) and a.class_name=d.class_name
and a.batch_code=b.batchcode  and isnull(iscancelled,0) = 0 and isnull(cheque_dd_no,0)!=0  and a.acadmic_year={0} {2} 

union all
select distinct c.student_code,a.batch_id,b.Batch_for,a.Batch_Code,upper(c.surname) +' '+upper(c.name)+' '+upper(c.father_name) as'name',Roman_Keyword class,Division,case when isnull(Father_Mobile_number,0) != 0   then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)     when ISNULL(Mother_Mobile_Number,0) !=0 then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number) else convert(varchar,Self_Moblie_Number) end 'contact' ,Receipt_Amount fee_paid,cheque_dd_no,convert(varchar(12),cheque_date,103) cheque_date,bank_name,branch,case when Fee_Type=2 then 'IF' 
	 when Fee_Type=3 then 'EF' 
	 when Fee_Type=4 then 'MF' 
	 when Fee_Type=5 then 'CBF' 
	 when Fee_Type=6 then 'ITF' 
	 when Fee_Type=7 then 'SLB'
     when Fee_Type=8 then 'TF'
     when Fee_Type=9 then 'CF' 
END	 'Fee Type'
from tblfeemaster a,tblbatchmaster b,tblstudentmaster c ,tblclassmaster d
where Applicant_No = student_code and a.class_id=d.class_name
and a.batchcode=b.batchcode  and isnull(cheque_dd_no,0)!=0  and a.acadmic_year={0} {1} ", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, condition1, orderClause));

            if (dtadmission.Rows.Count > 0)
            {
                //save datatable for download
                HttpContext.Current.Session["dt"] = dtadmission;

                //operation.createhtml(dtadmission, "MisReceiptRegister", "Mis Receipt Register");
                int cnt = 0; decimal Gradtotal = 0;
                foreach (DataRow row in dtadmission.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.ID = Convert.ToInt32(row["Batch_ID"]);
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                    bussiness.Name = Convert.ToString(row["name"]);
                    //bussiness.Class = Convert.ToString(row["Class"]);
                    bussiness.Division = Convert.ToString(row["Division"]).ToUpper() == "NULL" ? Convert.ToString(row["Class"]) : Convert.ToString(row["Class"]) + "/" + Convert.ToString(row["Division"]).ToUpper();
                    bussiness.StudentCode = Convert.ToString(row["student_code"]);
                    bussiness.SelfMobile = Convert.ToString(row["contact"]).ToUpper() == "" ? "-" : Convert.ToString(row["contact"]);
                    bussiness.PaidFee = Convert.ToDecimal(row["fee_paid"]);
                    Gradtotal += Convert.ToDecimal(row["fee_paid"]);
                    bussiness.GrandTotalFee = Gradtotal;
                    bussiness.ChequeNo = Convert.ToInt32(row["cheque_dd_no"]);
                    bussiness.BankName = Convert.ToString(row["bank_name"]);
                    bussiness.BranchName = Convert.ToString(row["branch"]);
                    bussiness.Date = Convert.ToString(row["cheque_date"]) == "01/01/1900" ? "" : Convert.ToString(row["cheque_date"]);
                    bussiness.Remarks = Convert.ToString(row["Fee type"]);
                    string bounce = operation.ExecuteScalar4Command(string.Format(@"select Convert(int,isnull(Isbounce,0)) from tblchequebouncedetails where cheque_dd_no={0} and student_code={1}", Convert.ToInt32(row["cheque_dd_no"]), Convert.ToString(row["student_code"])));
                    bussiness.Isselected = Convert.ToBoolean(bounce == "" ? 0 : Convert.ToInt32(bounce));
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
    public static string InsertupdateMarkDetails(List<string> ilist)
    
    {
        string strResult = "", condition = "";
        OperationClass operationclass = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();


        //if (ilist[1] != "")
        //{
        //    DateTime date1 = DateTime.ParseExact(ilist[1], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
        //    ilist[1] = date1.ToString("MM/dd/yyyy");
        //}

     
        try
        {
            string insertstatement = "";

            string chk = "";

            chk = operationclass.ExecuteScalar4Command(string.Format(@"if exists(select * from tbladmissionfeemaster where acadmic_year={0}  and receipt_no={1} and applicant_type='{2}' and Cheque_DD_No={3}) select 0  else select 2", Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[4], ilist[0],ilist[3]));

            if (chk == "0")
            {
                insertstatement = string.Format(@"if exists(select * from tbladmissionfeemaster where acadmic_year={0} and 
Applicant_type='{3}' and Cheque_DD_No={4})
begin update tbladmissionfeemaster set chkDepositeDate='{2}',Modified_on=getdate(),
Modified_by={1} where applicant_type='{3}' and acadmic_year={0} and cheque_dd_no={4}
select {1}
end else begin select -3 end", Convert.ToInt32(HttpContext.Current.Session["Year"]),
                                Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[1], ilist[0], ilist[3]);

            }
            else
            {
                insertstatement = string.Format(@"if exists(select * from tblfeemaster where acadmic_year={0} and 
Applicant_no='{3}' and Cheque_DD_No={4})
begin update tblfeemaster set chkDepositeDate='{2}',Modified_on=getdate(),
Modified_by={1} where applicant_no='{3}' and acadmic_year={0} and cheque_dd_no={4}
select {1}
end else begin select -3 end", Convert.ToInt32(HttpContext.Current.Session["Year"]),
                                Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[1], ilist[0], ilist[3]);

            }



            strResult = operationclass.ExecuteScalar4Command(insertstatement);
        }
        catch (Exception ex)
        {
            return null;
        }
        return strResult;
    }
   


  
}