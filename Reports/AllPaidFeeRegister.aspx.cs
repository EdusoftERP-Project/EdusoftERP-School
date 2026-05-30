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

public partial class Reports_AllPaidFeeRegister : System.Web.UI.Page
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
    public static List<BusinessEntities> GetFeeDetails(string batchcode, string ClassID, string Division, string student, string radio)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            int ii = 0;
            DataTable dta = new DataTable();
            DataTable dtmain = new DataTable();
            DataTable dtmains = new DataTable();
            string sqlstatement = "", sqlstatement1 = "";
            DataTable dtadmission = new DataTable();
            string condition1 = "", condition = "", orderClause = "";

            if (student != "")
            {
                if (student.ToLower() != "yyy")
                {
                    condition += " and applicant_type=" + student.ToLower().Trim();
                    condition1 += " and applicant_no=" + student.ToLower().Trim();
                }
                orderClause = "  order by a.class_id asc";
            }
            if (batchcode != "")
            {
                if (batchcode.ToLower() != "yyy")
                {
                    condition += " and a.batch_code in (select Batchcode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                    condition1 += " and a.batch_code in (select Batchcode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                }
                orderClause = " order by convert(varchar,a.created_on,103) asc";
            }

            if (ClassID != "" && ClassID != "0")
            {
                condition += " and a.class_name='" + ClassID + "'";
                condition1 += " and a.class_id='" + ClassID + "'";
            }

            if (Division != "" && Division != "0" && Division != "null" && Division != "Select")
            {
                condition += " and lower(a.division)='" + Division + "'";
                condition1 += " and lower(a.division)='" + Division + "'";
            }
            if (radio != "")
            {
                condition1 += " and fee_type=" + radio;
            }

            #region TUITION/MONTH/COMPUTER

            if (radio == "2"  || radio == "9")
            {
                sqlstatement = string.Format(@"select distinct applicant_type code,upper(b.surname+ ' ' +b.Name + ' ' + b.Father_name) as 'Name',
a.batch_code,a.class_name,a.roll_number 'RN',a.gr_number 'GR',isnull(d.ITLabfee,0) 'Computer',a.receipt_no,isnull(a.ITLabfee,0) 'ITLab',
isnull(d.month_fee,0) 'Monthfee',isnull(d.Tution_Fee,0) 'TutionFee',isnull(a.Tuition_Fees,0) 'TuitionFee',isnull(d.Noofcomputermonth,0) 'Noofcomputermonth',
isnull(NoofTuitionmonth,0) 'nooftuitionmonth',a.No_Month_Fees,roman_keyword +'/'+ a.division as STD,isnull(a.Noofcomputermonth,0) 'admission1',isnull(term_feeII,0) 'termfee' 
from tbladmissionfeemaster a,tblstudentmaster b ,tblbatchmaster d,tblclassmaster c 
where convert(varchar,applicant_type)=convert(varchar,student_code) and a.class_name=d.batch_for and 
a.acadmic_year=b.acadmic_year and a.division=c.division  and d.acadmic_year=1 and a.class_name=c.class_name and iscancelled=0  
and c.class_name=d.batch_for and a.acadmic_year={0} {1} 
order by a.batch_code,a.class_name, a.roll_number",
                        Convert.ToInt32(HttpContext.Current.Session["year"]), condition, condition1);
            }
            else if (radio == "3")
            {
                sqlstatement = string.Format(@"select distinct applicant_type code,upper(b.surname+ ' ' +b.Name + ' ' + b.Father_name) as 'Name',
a.batch_code,a.class_name,a.roll_number 'RN',a.gr_number 'GR',isnull(d.ITLabfee,0) 'Computer',a.receipt_no,isnull(a.ITLabfee,0) 'ITLab',
isnull(d.month_fee,0) 'Monthfee',isnull(d.Tution_Fee,0) 'TutionFee',isnull(a.Tuition_Fees,0) 'TuitionFee',isnull(d.Noofcomputermonth,0) 'Noofcomputermonth',
isnull(NoofTuitionmonth,0) 'nooftuitionmonth',a.No_Month_Fees,roman_keyword +'/'+ a.division as STD,isnull(a.Noofcomputermonth,0) 'admission1',isnull(term_feeII,0) 'termfee' 
from tbladmissionfeemaster a,tblstudentmaster b ,tblbatchmaster d,tblclassmaster c 
where convert(varchar,applicant_type)=convert(varchar,student_code) and a.class_name=d.batch_for and 
a.acadmic_year=b.acadmic_year and a.division=c.division  and d.acadmic_year=1 and a.class_name=c.class_name and iscancelled=0  
and c.class_name=d.batch_for and ISNULL(d.Noofcomputermonth,0)!=0 and a.acadmic_year={0} {1} 
order by a.batch_code,a.class_name, a.roll_number",
                        Convert.ToInt32(HttpContext.Current.Session["year"]), condition, condition1);
            }
           else if (radio == "13")
            {
                sqlstatement = string.Format(@"if not exists(select distinct isnull(Bookfee,0) from tblbatchmaster  
where  Acadmic_Year={0} and BatchCode='{3}' and ISNULL(Bookfee,0)!=0 and ISNULL(convert(varchar,Bookfee),'')!='') 
 begin select 50 end else begin select distinct * from 
(select distinct applicant_type code,a.receipt_no,'1' tables,a.surname+ ' ' +a.Name + ' ' + a.Father_name as 'Name',
a.batch_code,a.class_name,a.roll_number 'RN',a.gr_number 'GR',isnull(exam,0) Exam,isnull(c.bookfee,0) Examfee,
a.term_fee_II 'term_Fee_II_fee',a.division ,roman_keyword +'/'+ a.division as STD,isnull(term_feeII,0) 'termfee' 
from tbladmissionfeemaster a,tblbatchmaster c, tblclassmaster d,tblusermaster f
where a.class_name =c.batch_for  and a.division=d.division  and a.class_name=d.class_name and 
f.userid=a.created_by and isnull(iscancelled,0)=0  and a.applicant_type!='NEW' and a.acadmic_year={0} and isnull(exam,0)!='0' {1}
union all 
select distinct applicant_no code,a.receipt_no,'2' tables,f.surname+ ' ' +f.Name + ' ' + f.Father_name as 'Name',
a.batch_code,a.class_id,a.roll_number 'RN',a.gr_number 'GR',isnull(exams,0) Exam,isnull(c.bookfee,0) Examfee,
a.term_fee_II 'term_Fee_II_fee',a.division,roman_keyword +'/'+ a.division as STD,isnull(term_feeII,0) 'termfee' 
from tblfeemaster a,tblbatchmaster c, tblclassmaster d,tblstudentmaster f,tblusermaster g
where a.class_id =c.batch_for and a.division=d.division and a.applicant_no=f.student_code and isnull(isbounced,0)!=1 and
a.class_id=d.class_name and g.userid=a.created_by and a.acadmic_year={0} and fee_type=13 {2}) temp
order by receipt_no end",
                        Convert.ToInt32(HttpContext.Current.Session["year"]), condition, condition1, batchcode);
            }
            #endregion

            #region Term

           else if (radio == "4")
            {
                sqlstatement = string.Format(@"select distinct * from 
(select distinct applicant_type code,a.receipt_no,'1' tables,a.surname+ ' ' +a.Name + ' ' + a.Father_name as 'Name',
a.batch_code,a.class_name,a.roll_number 'RN',a.gr_number 'GR',
a.term_fee_II 'term_Fee_II_fee',a.division ,roman_keyword +'/'+ a.division as STD,isnull(term_feeII,0) 'termfee' 
from tbladmissionfeemaster a,tblbatchmaster c, tblclassmaster d,tblusermaster f
where a.class_name =c.batch_for  and a.division=d.division  and a.class_name=d.class_name and 
f.userid=a.created_by and a.applicant_type!='NEW' and a.acadmic_year={0} and a.term_fee_II !=0 {1}
union all 
select distinct applicant_no code,a.receipt_no,'2' tables,f.surname+ ' ' +f.Name + ' ' + f.Father_name as 'Name',
a.batch_code,a.class_id,a.roll_number 'RN',a.gr_number 'GR',
a.term_fee_II 'term_Fee_II_fee',a.division,roman_keyword +'/'+ a.division as STD,isnull(term_feeII,0) 'termfee' 
from tblfeemaster a,tblbatchmaster c, tblclassmaster d,tblstudentmaster f,tblusermaster g
where a.class_id =c.batch_for and a.division=d.division and a.applicant_no=f.student_code and 
a.class_id=d.class_name and g.userid=a.created_by and fee_type=4 and a.acadmic_year={0} {2}) temp
order by receipt_no",
            Convert.ToInt32(HttpContext.Current.Session["year"]), condition, condition1);
            }

            #endregion

            #region BUS

           else if (radio == "11")
            {
                sqlstatement = string.Format(@"if not exists(select distinct isnull(Source,0) from tblbusmaster  
where  Acadmic_Year=1 and ISNULL(convert(varchar,Source),'')!='') 
 begin select 50 end else begin if not exists(select distinct (class_name) from tblStudentRegisterforBus where 
 Acadmic_year=1 and ISNULL(class_name,'')!='') begin select 60 end else begin select distinct applicant_type code,b.surname+ ' ' +b.Name + ' ' + b.Father_name as 'Name',
a.batch_code,a.class_name,a.roll_number 'RN',a.gr_number 'GR',0 'receipt_no',
0 'No_Month_Fees',roman_keyword +'/'+ a.division as STD
from tbladmissionfeemaster a,tblstudentmaster b ,tblclassmaster c,tblfeemaster f
where convert(varchar,applicant_type)=convert(varchar,student_code) and a.class_name=f.class_id and 
convert(varchar,applicant_type)=convert(varchar,applicant_no) and fee_type=11 and
 a.class_name=c.class_name and applicant_type in(select distinct applicant_type from 	tblStudentRegisterforBus
where acadmic_year=1) and iscancelled=0 and istransfer=0 and a.acadmic_year={0} {1} end end",
                        Convert.ToInt32(HttpContext.Current.Session["year"]), condition, condition1);
            }

            #endregion

            #region DANCE

          else  if (radio == "10")
            {
                sqlstatement = string.Format(@"if not exists(select distinct isnull(Dance_Type,0) from tbldancefeemaster  
where  Acadmic_Year={0} and ISNULL(convert(varchar,Dance_Type),'')!='') 
 begin select 50 end else begin if not exists(select distinct (class_name) from tblStudentRegisterforDance where 
 Acadmic_year={0} and ISNULL(class_name,'')!='') begin select 60 end else begin select distinct applicant_type code,b.surname+ ' ' +b.Name + ' ' + b.Father_name as 'Name',
a.batch_code,a.class_name,a.roll_number 'RN',a.gr_number 'GR',roman_keyword +'/'+ a.division as STD,0 'receipt_no'
from tbladmissionfeemaster a,tblstudentmaster b ,tblclassmaster c,tblfeemaster f
where convert(varchar,applicant_type)=convert(varchar,student_code) and a.class_name=f.class_id and 
convert(varchar,applicant_type)=convert(varchar,applicant_no) and fee_type=10 and a.class_name=c.class_name and 
applicant_type in(select distinct applicant_type from tblStudentRegisterfordance where acadmic_year=1) and iscancelled=0 and 
istransfer=0 and a.acadmic_year={0} {1} end end ",
                            Convert.ToInt32(HttpContext.Current.Session["year"]), condition, condition1);
            }

            #endregion
            string radio13 = operation.ExecuteScalar4Command(sqlstatement);

            dtadmission = operation.GetTable4Command(sqlstatement);
            if (radio == "3")
            {
                if (Convert.ToString(dtadmission.Rows[0]["Noofcomputermonth"]) == "")
                    return null;
            }
            if (radio == "13" || radio == "10" || radio == "11")
            {
                if (radio13 == "50" || radio13 == "60")
                    return null; ;
            }
            if (dtadmission.Rows.Count > 0)
            {

                dtmain.Columns.AddRange(new DataColumn[]
                                {
                                new DataColumn("Studentcode"),         new DataColumn("Name"),
                                new DataColumn("Batch"),   new DataColumn("STD"),       
                                new DataColumn("GR"),    new DataColumn("RN"),        
                                new DataColumn("Tuition"),               //6     
                                new DataColumn("Month"),      new DataColumn("Computer"),             
                                new DataColumn("Bus"),          new DataColumn("Dance"),//10
                                new DataColumn("MonthFee"),             new DataColumn("ComputerFee"),
                                new DataColumn("BusFee"),              new DataColumn("DanceFee"),
                                new DataColumn("TuitionFee")  ,  //15
                                new DataColumn("Term-II"),new DataColumn("Termfee"),new DataColumn("Sr No"),//18
                                new DataColumn("Exam"),              new DataColumn("ExamFee"),
                                });
                DataView dvfilter = new DataView(dtadmission);
                DataTable dttr=new DataTable();
                DataTable dt = dvfilter.ToTable(true, "code", "batch_code", "class_name","receipt_no");

                foreach (DataRow rows in dt.Rows)
                {
                    ii++;
                    string nomonth = "0";
                    DataView dvstudentwise = new DataView();
                    if (ClassID != "0" && ClassID != "Select")
                        dvstudentwise = new DataView(dtadmission, " code='" + Convert.ToString(rows["code"]) + "' and batch_code='" + batchcode + "' and class_name='" + ClassID + "' and receipt_no='" + Convert.ToInt32(rows["receipt_no"]) + "' ", "RN", DataViewRowState.OriginalRows);
                    else
                        dvstudentwise = new DataView(dtadmission, " code='" + Convert.ToString(rows["code"]) + "' and receipt_no='" + Convert.ToInt32(rows["receipt_no"]) + "' ", "RN", DataViewRowState.OriginalRows);
                    DataRow row = dtmain.NewRow();

                     nomonth = operation.ExecuteScalar4Command(string.Format(@"select 
                    (select  isnull(sum(no_month_fees),0) NoOfMonth from tblfeemaster 
                    where acadmic_year={0} and applicant_no={1} and isnull(isbounced,0) !=1 and fee_type=9) 
                    +(select   isnull(sum(no_month_fees),0) NoOfMonth from tbladmissionfeemaster 
                    where acadmic_year={0} and applicant_type='{1}'  and isnull(isbounced,0) !=1 )",
                                Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(rows["code"])));

                    if (Convert.ToInt32(nomonth) > 0)
                    {
                        row[6] = "0"; row[7] = "0"; row[8] = "0"; row[9] = "0"; row[10] = "0"; row[11] = "0"; row[12] = "0";
                        row[13] = "0"; row[14] = "0"; row[16] = "0"; row[18] = Convert.ToString(ii);
                        row[19] = "0"; row[20] = "0";
                        foreach (DataRow rr in dvstudentwise.ToTable().Rows)
                        {
                            row[0] = rr["code"]; row[1] = rr["Name"];
                            row[2] = rr["batch_code"]; row[3] = rr["STD"];
                            row[4] = rr["GR"]; row[5] = rr["RN"];

                            #region Month

                            if (radio == "9")
                            {
                                Int32 strmon2 = 0, strmon21 = 0;
                                string monthdetail = "";
                                string c2 = Convert.ToString(operation.GetMMonth("1"));
                                string b2 = Convert.ToString(operation.GetMMonth(nomonth));
                                if (c2 == b2)
                                {
                                    monthdetail = Convert.ToString(c2);
                                }
                                else if (c2 != b2)
                                {
                                    monthdetail = Convert.ToString(c2 + "-" + b2);
                                }

                                row[11] = Convert.ToDecimal(rr["Monthfee"]) * Convert.ToInt32(nomonth);
                                row[6] = monthdetail;
                            }

                            #endregion

                            #region Exam

                            if (radio == "13")
                            {
                                string sem = "", strResult = "";

                                string[] id = Convert.ToString(rr["Exam"]).Split(',');

                                for (int j = 0; j < id.Length; j++)
                                {
                                    if (id[j] == "1")
                                    {
                                        strResult = "Sem-I";
                                    }
                                    else if (id[j] == "2")
                                    {
                                        strResult = "Sem-II";
                                    }
                                    if (sem != "" && id[j] == "2")
                                    {
                                        sem = sem + "&" + strResult;
                                    }
                                    else
                                    {
                                        sem = strResult;
                                    }
                                }
                                row[19] = sem;
                                row[20] = Convert.ToDecimal(rr["ExamFee"]);
                            }
                            #endregion

                            #region computer

                            var acomp = 0;
                            if (radio == "3")
                            {
                                decimal batch1 = Convert.ToDecimal(rr["Computer"] == "" ? 0 : rr["Computer"] == null ? 0 : rr["Computer"]);
                                decimal admission1 = Convert.ToDecimal(rr["ITLab"] == "" ? 0 : rr["ITLab"] == null ? 0 : rr["ITLab"]);

                                Int32 strmon1 = 0, strmon2 = 0;
                                string compmonth = "";
                                if (Convert.ToInt32(rr["Noofcomputermonth"]) == 1)
                                {
                                    compmonth = operation.ExecuteScalar4Command(string.Format(@"select {2} + isnull(sum(no_month_fees),0) NoOfMonth from tblfeemaster where acadmic_year={0} and applicant_no={1} and isnull(isbounced,0)!=1 and fee_type=3",
                                       Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(rr["code"]), Convert.ToInt32(rr["admission1"])));
                                    strmon2 = Convert.ToInt32(compmonth);
                                }
                                if (Convert.ToInt32(rr["Noofcomputermonth"]) == 2)
                                {
                                    compmonth = operation.ExecuteScalar4Command(string.Format(@"select {2} + isnull(sum(no_month_fees),0) NoOfMonth from tblfeemaster where acadmic_year={0} and applicant_no={1} and isnull(isbounced,0)!=1 and fee_type=3",
                                       Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(rr["code"]), Convert.ToInt32(rr["admission1"])));
                                    strmon2 = Convert.ToInt32(compmonth) * 3;
                                }
                                if (Convert.ToInt32(rr["Noofcomputermonth"]) == 3)
                                {
                                    compmonth = operation.ExecuteScalar4Command(string.Format(@"select {2} + isnull(sum(no_month_fees),0) NoOfMonth from tblfeemaster where acadmic_year={0} and applicant_no={1} and isnull(isbounced,0)!=1 and fee_type=3",
                                       Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(rr["code"]), Convert.ToInt32(rr["admission1"])));
                                    strmon2 = Convert.ToInt32(compmonth) * 6;
                                }
                                if (Convert.ToInt32(rr["Noofcomputermonth"]) == 4)
                                {
                                    compmonth = operation.ExecuteScalar4Command(string.Format(@"select {2} + isnull(sum(no_month_fees),0) NoOfMonth from tblfeemaster where acadmic_year={0} and applicant_no={1} and isnull(isbounced,0)!=1 and fee_type=3",
                                       Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(rr["code"]), Convert.ToInt32(rr["admission1"])));
                                    strmon2 = Convert.ToInt32(compmonth) * 12;
                                }
                                if (compmonth == "" || compmonth == null)
                                {
                                    compmonth = "0";
                                }
                                row[12] = Convert.ToDecimal(rr["Computer"]) * Convert.ToInt32(compmonth);
                                string c1 = Convert.ToString(operation.GetMMonth("1"));
                                string b1 = Convert.ToString(operation.GetMMonth(strmon2.ToString()));
                                row[8] = Convert.ToString(c1 + "-" + b1);
                            }

                            #endregion

                            #region DANCE

                            string Caste = "", Joindate = "";
                            Int32 a = 0, noofmonth = 0;
                            if (radio == "10")
                            {
                                dtmains = operation.GetTable4Command(string.Format(@"select distinct duration,a.dancefee,convert(varchar(12),c.created_on,103),
Dmonth=(select sum(isnull(no_month_fees,0)) 'Dmonth' from tblfeemaster where fee_type=10 and isnull(isbounced,0)!=1 and applicant_no={0} and 
acadmic_year={1}),month(c.registrationdate) 'date'from tbldancefeemaster a,tblfeemaster b,tblStudentRegisterforDance c 
where ltrim(rtrim(a.Code))=ltrim(rtrim(c.dancetype)) and b.applicant_no=c.applicant_type and isnull(isbounced,0)!=1 and applicant_type='{0}' and 
c.acadmic_year={1} group by duration,a.dancefee,c.created_on,applicant_type,c.acadmic_year",
                                   Convert.ToString(rr["code"]), Convert.ToInt32(HttpContext.Current.Session["year"])));

                                Int32 danc = Convert.ToInt32(dtmains.Rows[0]["date"]);

                                //string datetime = Convert.ToDateTime(dtmains.Rows[0]["created_on"]).ToString("MM").TrimStart('0');

                                string datetime = Convert.ToString(dtmains.Rows[0]["date"]);
                                noofmonth = Convert.ToInt32(dtmains.Rows[0]["Dmonth"]);
                                Int32 total = Convert.ToInt32(danc) + Convert.ToInt32(noofmonth) - 1;

                                for (Int32 i = Convert.ToInt32(danc); i <= total; i++)
                                {
                                    if (Convert.ToInt32(total) > 12)
                                        a = i - 12;
                                    else
                                        a = i;
                                }
                                Joindate = Convert.ToString(operation.GetMonthDan(datetime.ToString()));
                                string dance2 = Convert.ToString(operation.GetMonthDan(a.ToString()));
                                if (Joindate == dance2)
                                {
                                    Caste = Convert.ToString(Joindate);
                                }
                                else
                                {
                                    Caste = Convert.ToString(Joindate + "-" + dance2);
                                }
                                row[10] = Caste;
                                row[14] = Convert.ToInt32(noofmonth) * Convert.ToDecimal(dtmains.Rows[0]["dancefee"]);
                            }

                            #endregion

                            #region BUS

                            string Caste1 = "", Joindate1 = "";
                            Int32 count = 0, noofmonth1 = 0;

                            if (radio == "11")
                            {
                                dtmains = operation.GetTable4Command(string.Format(@"select distinct c.busfee,convert(varchar(12),c.created_on,103),
Dmonth=(select isnull(sum(no_month_fees),0) 'Dmonth' from tblfeemaster where fee_type=11 and isnull(isbounced,0)!=1 and applicant_no={0} and 
acadmic_year={1}),month(c.registrationdate) 'date'from tblbusmaster a,tblfeemaster b,tblStudentRegisterforbus c 
where b.applicant_no=c.applicant_type and applicant_type='{0}' and isnull(isbounced,0)!=1 and c.acadmic_year={1} 
group by c.busfee,c.created_on,applicant_type,c.registrationdate,c.acadmic_year",
                                   Convert.ToString(rr["code"]), Convert.ToInt32(HttpContext.Current.Session["year"])));

                                Int32 danc = Convert.ToInt32(dtmains.Rows[0]["date"]);

                                //string datetime = Convert.ToDateTime(dtmains.Rows[0]["created_on"]).ToString("MM").TrimStart('0');

                                string datetime = Convert.ToString(dtmains.Rows[0]["date"]);
                                noofmonth1 = Convert.ToInt32(dtmains.Rows[0]["Dmonth"]);
                                Int32 total = Convert.ToInt32(danc) + Convert.ToInt32(noofmonth1) - 1;

                                for (Int32 i = Convert.ToInt32(danc); i <= total; i++)
                                {
                                    if (Convert.ToInt32(total) > 12)
                                        count = i - 12;
                                    else
                                        count = i;
                                }
                                Joindate1 = Convert.ToString(operation.GetMonthDan(danc.ToString()));
                                string dance2 = Convert.ToString(operation.GetMonthDan(count.ToString()));
                                if (Joindate1 == dance2)
                                {
                                    Caste1 = Convert.ToString(Joindate1);
                                }
                                else
                                {
                                    Caste1 = Convert.ToString(Joindate1 + "-" + dance2);
                                }
                                row[9] = Caste1;
                                row[13] = Convert.ToInt32(noofmonth1) * Convert.ToDecimal(dtmains.Rows[0]["busfee"]);
                            }
                            #endregion

                            #region Term-II

                            if (radio == "4")
                            {
                                string nomonths = operation.ExecuteScalar4Command(string.Format(@"select 
                            (select  isnull(sum(Term_fee_II),0) 'Term' from tblfeemaster 
                            where acadmic_year={0} and applicant_no={1} and isnull(isbounced,0) !=1 and fee_type=4) 
                            +(select isnull(sum(Term_fee_II),0) 'Term' from tbladmissionfeemaster 
                            where acadmic_year={0} and applicant_type='{1}'  and isnull(isbounced,0) !=1)",
                                      Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(rr["code"])));

                                row[17] = Convert.ToDecimal(rr["termfee"]);
                                row[16] = nomonths;
                            }

                            #endregion
                        }
                        dtmain.Rows.Add(row);
                    }
                }
                foreach (DataRow row in dtmain.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    business.StudentCode = Convert.ToString(row["Studentcode"]);
                    business.Name = Convert.ToString(row["Name"]).ToUpper();
                    business.BatchCode = Convert.ToString(row["Batch"]);
                    business.strClass = Convert.ToString(row["STD"]);
                    business.RollNumber = Convert.ToInt32(row["RN"]);
                    business.GRNumber = Convert.ToString(row["GR"]);
                    if (radio == "9")
                    {
                        business.Source = Convert.ToString(row["Tuition"]);
                        business.monthfee = Convert.ToDecimal(row["monthfee"] == "" ? "0" : row["monthfee"] == null ? "0" : row["monthfee"]);
                    }
                    if (radio == "2")
                    {
                        business.Destination = Convert.ToString(row["Tuition"]);
                        business.TutionFee = Convert.ToDecimal(row["Tuitionfee"] == "" ? "0" : row["Tuitionfee"] == null ? "0" : row["Tuitionfee"]);
                    }
                    if (radio == "3")
                    {
                        business.DriverName = Convert.ToString(row["Computer"]);
                        business.ComputerFee = Convert.ToDecimal(row["ComputerFee"]);
                    }
                    if (radio == "11")
                    {
                        business.Busfee = Convert.ToDecimal(row["BusFee"] == "" ? "0" : row["BusFee"] == null ? "0" : row["BusFee"]);
                        business.HelperName = Convert.ToString(row["Bus"]);
                    }
                    if (radio == "10")
                    {
                        business.DanceFee = Convert.ToDecimal(row["Dancefee"]);
                        business.DanceType = Convert.ToString(row["Dance"]);
                    }
                    if (radio == "4")
                    {
                        business.GrandComputer = Convert.ToDecimal(row["Termfee"]);
                        business.GrandBook = Convert.ToDecimal(row["Term-II"]);
                    }
                    if (radio == "13")
                    {
                        business.ExamType = Convert.ToString(row["Exam"]);
                        business.ExamFee = Convert.ToDecimal(row["ExamFee"]);
                    }
                        ilist.Add(business);
                }
                if (radio == "9")
                    dta = dtmain.DefaultView.ToTable(true, "Sr No", "Name", "STD", "RN", "Tuition", "monthfee");
                else if (radio == "2")
                    dta = dtmain.DefaultView.ToTable(true, "Sr No", "Name", "STD", "GR", "Tuition");
                if (radio == "3")
                    dta = dtmain.DefaultView.ToTable(true, "Sr No", "Name", "STD", "RN", "Computer", "ComputerFee");
                else if (radio == "11")
                    dta = dtmain.DefaultView.ToTable(true, "Sr No", "Name", "STD", "GR", "Bus");
                else if (radio == "10")
                    dta = dtmain.DefaultView.ToTable(true, "Sr No", "Name", "STD", "GR", "Dance");
                else if (radio == "4")
                    dta = dtmain.DefaultView.ToTable(true, "Sr No", "Name", "STD", "GR", "Term-II");
                if (radio == "13")
                    dta = dtmain.DefaultView.ToTable(true, "Sr No", "Name", "STD", "GR", "Exam");
                HttpContext.Current.Session["dt"] = dta;
            }
        }
        catch (Exception ex)
        {

        }
        return ilist;
    }

    [WebMethod]
    public static void ViewFile(string feetype)
    {
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dtview = (DataTable)HttpContext.Current.Session["dt"];
            if (feetype == "3")
                operation.CreateAllFeePendinghtmlComputerpaid(dtview, "ComputerPaidfeeRegister", "Computer Paid Fee Register", 0);

            else if (feetype == "9")
                operation.CreateAllFeePendinghtmlTuitionpaid(dtview, "TuitionPaidfeeRegister", "Tuition Paid Fee Register", 0);

            else if (feetype == "10")
                operation.CreateAllFeePendinghtml(dtview, "DancePaidfeeRegister", "Dance Paid Fee Register", 0);

            else if (feetype == "11")
                operation.CreateAllFeePendinghtml(dtview, "BusPaidfeeRegister", "Bus Paid Fee Register", 0);

            else if (feetype == "4")
                operation.CreateAllFeePendinghtml(dtview, "TermPaidfeeRegister", "Term Paid Fee Register", 0);

            else if (feetype == "6")
                operation.CreateAllFeePendinghtml(dtview, "BookPaidfeeRegister", "Book Paid Fee Register", 0);

            else if (feetype == "5")
                operation.CreateAllFeePendinghtml(dtview, "UniformPaidfeeRegister", "Uniform Paid Fee Register", 0);

            else if (feetype == "7")
                operation.CreateAllFeePendinghtml(dtview, "AdditionalPaidfeeRegister", "Additional Paid Fee Register", 0);

            else if (feetype == "14")
                operation.CreateAllFeePendinghtml(dtview, "OtherPaidfeeRegister", "Other Paid Fee Register", 0);

            else if (feetype == "13")
                operation.CreateAllFeePendinghtml(dtview, "ExamPaidfeeRegister", "Exam Paid Fee Register", 0);
            //operation.CreateAllFeePendinghtml(dtview, "AllFeePaidfeeRegister", "All Fee Paid Register", 0);
        }
        catch (Exception)
        {
            throw;
        }
    }

    [WebMethod]
    public static List<BusinessEntities> GetAdmissionReceipt(string batchcode, string ClassID, string Division, string student, string radio)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition1 = "", condition = "", orderClause = "", AdditionalFeeTypeStr = "", additional = "",
                addition = "", strResult = "", other = "";
            DataTable dtmain = new DataTable();
            DataTable dta = new DataTable();
            
            if (student != "")
            {
                if (student.ToLower() != "yyy")
                {
                    condition += " and applicant_type=" + student.ToLower().Trim();
                    condition1 += " and applicant_no=" + student.ToLower().Trim();
                }
                orderClause = "  order by a.class_id asc";
            }
            if (batchcode != "")
            {
                if (batchcode.ToLower() != "yyy")
                {
                    condition += " and a.batch_code in (select Batchcode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                    condition1 += " and a.batch_code in (select Batchcode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                }
                orderClause = " order by convert(varchar,a.created_on,103) asc";
            }

            if (ClassID != "" && ClassID != "0")
            {
                condition += " and a.class_name='" + ClassID + "'";
                condition1 += " and a.class_id='" + ClassID + "'";
            }

            if (Division != "" && Division != "0" && Division != "null" && Division != "Select")
            {
                condition += " and lower(a.division)='" + Division + "'";
                condition1 += " and lower(a.division)='" + Division + "'";
            }
            if (radio != "")
            {
                condition1 += " and fee_type=" + radio;
            }

            string sql = "";

            #region book

            if (radio == "6")
            {
                sql = string.Format(@"select distinct * from 
(select distinct a.receipt_no 'Receipt No','1' tables,a.applicant_type code,a.gr_number gr_number,upper(surname)+' '+upper(name)+' '+upper(Father_Name) as 'Name',
a.book_fee book_fee,h.booktype,c.batchcode,d.class_name,a.roll_number,a.created_by,f.username,convert(varchar(12),a.created_on,103) 'Date',
a.division,a.noofbookset NoofBookSet, roman_keyword+'/'+a.division 'STD'
from tbladmissionfeemaster a,tblbatchmaster c, tblclassmaster d,tblusermaster f,tblBookTypeMaster h
where convert(varchar,a.batch_code) =convert(varchar,c.batchcode)  and a.class_name=d.class_name and f.userid=a.created_by and 
a.applicant_type!='NEW' and a.book_type!='0' and  h.id=a.book_type 
and a.acadmic_year={0} {1}
union all 
select distinct a.receipt_no 'Receipt No','2' tables,a.applicant_no code,a.gr_number gr_number,upper(f.surname)+' '+upper(f.name)+' '+upper(f.Father_Name) as 'Name',
a.receipt_amount book_fee,h.booktype,c.batchcode,d.class_name,a.roll_number,a.created_by,g.username,convert(varchar(12),a.created_on,103) 'Date',
a.division,a.No_Of_Set NoofBookSet, roman_keyword+'/'+a.division 'STD'
from tblfeemaster a,tblbatchmaster c, tblclassmaster d,tblstudentmaster f,tblBookTypeMaster h,
tblusermaster g where convert(varchar,a.batch_code) =convert(varchar,c.batchcode)  and a.applicant_no=f.student_code and a.class_id=d.class_name and 
g.userid=a.created_by and  h.id=a.book_type and isnull(isbounced,0)!=1  and a.acadmic_year={0} {2}) temp
order by Date,code", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, condition1);
            }
            #endregion

            #region Additional

            if (radio == "7")
            {
                sql = string.Format(@"select distinct ROW_NUMBER() OVER (ORDER BY Receipt_No) AS receipt_no,'1' tables,convert(varchar,Applicant_No) 'Code',
upper(surname)+' '+upper(name)+' '+upper(Father_Name) as 'Name',Roman_Keyword+'/'+a.Division as 'Std',c.roll_number,c.gr_number gr_number,
b.class_name ,Receipt_No 'Receipt No',isnull(Receipt_Amount,0) 'Total' ,isnull(No_month_fees,0) 'NoMonth',
case when Fee_Type=7 then 'ADDITIONAL' else '-' end 'Fee Type',fee_type feetype, roman_keyword+'/'+a.division 'STD',
convert(varchar(12),a.created_on,103) 'Date',case when ltrim(rtrim(Cheque_DD_No))='null' then 0 else isnull(Cheque_DD_No,0) end cno,
convert(varchar(12),Cheque_date,103) cdate,isnull(Bank_Name,'') bank,isnull(Branch,'') Branch ,b.batchcode,a.created_by,
d.username,a.additional_type,convert(varchar(12),a.created_on,103) 'CreatedDate'
from tblfeemaster a,tblclassmaster b ,tblstudentmaster c,tblUserMaster d
where a.class_id=b.class_name and isnull(isbounced,0)!=1 and applicant_no=student_code and d.userid=a.created_by 
and a.division=b.division and a.acadmic_year=b.acadmic_year and a.acadmic_year={0} and fee_type =7 {2}
order by code asc", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, condition1);
            }

            #endregion

            #region uniform
            else if (radio == "5")
            {
                sql = string.Format(@"select distinct * from 
(select a.receipt_no 'Receipt No',a.uniform_type,a.uniform_fee,b.type,e.size ,'1' tables,a.applicant_type code,upper(surname)+' '+upper(name)+' '+upper(Father_Name) as 'Name',
c.batchcode,d.class_name,a.roll_number,a.created_by,f.username,convert(varchar(12),a.created_on,103) 'Date',a.division,
a.noofuniformset noofuniformset, roman_keyword+'/'+a.division 'STD'
from tbladmissionfeemaster a,tblUniformTypeMaster b,tblbatchmaster c, tblclassmaster d,tblUniformFeeMasterNew e,tblusermaster f
where a.uniform_type is not null and a.uniform_type!='0' and a.UNIFORM_type!='UNIFORM' and a.uniform_type=b.id and b.id=e.uniform_type
and e.uniform_type=a.uniform_type and convert(varchar,a.batch_code) =convert(varchar,c.batchcode)  and a.size=e.size and a.class_name=d.class_name and f.userid=a.created_by
and a.applicant_type!='NEW' and a.acadmic_year={0} {1}
union all 
select a.receipt_no 'Receipt No',a.uniform_type,a.receipt_amount,b.type,e.size,'2' tables,a.applicant_no code,
upper(f.surname)+' '+upper(f.name)+' '+upper(f.Father_Name) as 'Name',c.batchcode,d.class_name,a.roll_number,a.created_by,
g.username,convert(varchar(12),a.created_on,103) 'Date',a.division,a.No_Of_set noofuniformset, roman_keyword+'/'+a.division 'STD'
from tblfeemaster a,tblUniformTypeMaster b,tblbatchmaster c,tblclassmaster d,tblUniformFeeMasterNew e,tblstudentmaster f,tblusermaster g
where a.uniform_type is not null and a.uniform_type!='0' and a.UNIFORM_type!='UNIFORM' and a.uniform_type=b.id and b.id=e.uniform_type
and e.uniform_type=a.uniform_type and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code) =convert(varchar,c.batchcode)  and a.uniform_size=e.size and a.applicant_no=f.student_code and a.class_id=d.class_name and 
g.userid=a.created_by and a.acadmic_year={0} {2}) temp
order by Date,code", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, condition1);
            }
            #endregion

            #region Other

            if (radio == "14")
            {
                sql = string.Format(@"select distinct ROW_NUMBER() OVER (ORDER BY Receipt_No) AS Sr,convert(varchar,Applicant_No) 'Code','1' tables,
upper(surname)+' '+upper(name)+' '+upper(Father_Name) as 'Name',b.batchcode,Roman_Keyword+'/'+a.Division as 'Std', c.roll_number,c.gr_number gr_number,b.class_name,
Receipt_No 'Receipt No',isnull(Receipt_Amount,0) 'Total' ,case when Fee_Type=14 then 'OTHER' else '-' end 'Fee Type',
fee_type feetype,convert(varchar(12),a.created_on,103) 'Date',case when ltrim(rtrim(Cheque_DD_No))='null' then 0 
else isnull(Cheque_DD_No,0) end cno,convert(varchar(12),Cheque_date,103) cdate,isnull(Bank_Name,'') bank,isnull(Branch,'') Branch ,
a.created_by,d.username,other_fee_type
from tblfeemaster a,tblclassmaster b ,tblstudentmaster c,tblUserMaster d
where a.class_id=b.class_name and applicant_no=student_code and d.userid=a.created_by  and a.acadmic_year=1 
and a.division=b.division and isnull(isbounced,0)!=1 and a.acadmic_year=b.acadmic_year and fee_type =14 {2}
order by code asc", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, condition1);
            }

            #endregion

            DataTable dtadmission = operation.GetTable4Command(sql);
            if (dtadmission.Rows.Count > 0)
            {
                decimal GrandPaidFee = 0, GrandAdmission = 0, GrandTuition = 0, GrandTermI = 0, GrandTermII = 0,
                    GrandComputer = 0, GrandOther = 0, GrandAdditionalFee = 0;

                dtmain.Columns.AddRange(new DataColumn[]
                                {
                                new DataColumn("Receipt No"),
                                new DataColumn("Student Code"),         new DataColumn("Name"),
                                new DataColumn("Batch"),   new DataColumn("STD"), //4      
                                new DataColumn("RN"),      new DataColumn("Book"),  //6  
                                new DataColumn("Book Fee"),      new DataColumn("No Of Book Set"),//8
                                new DataColumn("Uniform"),new DataColumn("Size"),
                                new DataColumn("Uniform Fee"),new DataColumn("No Of Uniform Set"),//12
                                new DataColumn("Additional Type"),  new DataColumn("Additional Fee"),            
                                new DataColumn("Other Type") ,new DataColumn("Other Fee"),//16
                                new DataColumn("Date"),new DataColumn("UserName"),
                                });
                DataView dvfilter = new DataView(dtadmission);

                DataTable dt = dvfilter.ToTable(true, "Receipt No", "code", "roll_number", "class_name", "tables");

                foreach (DataRow rows in dt.Rows)
                {
                    DataView dvstudentwise = new DataView();

                    if (ClassID != "0" && ClassID != "Select")
                        dvstudentwise = new DataView(dtadmission, " code='" + Convert.ToString(rows["code"]) + "' and [Receipt No]='" + Convert.ToString(rows["Receipt No"]) + "' and batchcode='" + batchcode + "' and class_name='" + ClassID + "' ", "roll_number", DataViewRowState.OriginalRows);
                    else
                        dvstudentwise = new DataView(dtadmission, " code='" + Convert.ToString(rows["code"]) + "'", "roll_number", DataViewRowState.OriginalRows);

                    DataRow row = dtmain.NewRow();
                    row[0] = ""; row[1] = ""; row[2] = ""; row[3] = ""; row[4] = ""; row[5] = "";
                    row[6] = ""; row[7] = "0"; row[8] = "0"; row[9] = ""; row[10] = ""; row[11] = "0"; row[12] = "0";
                    row[13] = ""; row[14] = "0"; row[15] = ""; row[16] = "0"; row[17] = ""; row[18] = "";
                    additional = ""; strResult = ""; other = "";
                    foreach (DataRow rr in dvstudentwise.ToTable().Rows)
                    {
                        row[0] = rr["Receipt No"];
                        row[1] = rr["code"]; row[2] = rr["Name"];
                        row[3] = rr["batchcode"]; row[4] = rr["STD"];
                        row[5] = rr["roll_number"]; row[17] = rr["Date"]; row[18] = rr["username"];
                        if (radio == "6")
                        {
                            row[6] = rr["booktype"]; row[7] = rr["book_fee"]; row[8] = rr["NoofBookSet"];
                        }
                        if (radio == "5")
                        {
                            row[9] = rr["type"]; row[10] = rr["size"]; row[11] = rr["uniform_fee"]; row[12] = rr["noofuniformset"];
                        }
                        if (radio == "7")
                        {
                            addition = operation.ExecuteScalar4Command(string.Format(@"select distinct additional_fee_type from tbladditionfee where applicant_no='{0}' and 
                        acadmic_year={1} and Receipt_no={2}", Convert.ToString(rr["code"]), Convert.ToInt32(HttpContext.Current.Session["Year"]),
                           Convert.ToInt32(rr["Receipt No"])));

                            string[] id = addition.Split(',');

                            for (int j = 0; j < id.Length; j++)
                            {
                                if (id[j] != "0")
                                {
                                    strResult = operation.ExecuteScalar4Command(string.Format(@"select distinct additional_type
from tbladditionaltypemaster a,tbladditionalfeemaster b where a.id={0} and acadmic_year={1}  and a.id=b.additional_type_id ", Convert.ToInt32(id[j]), Convert.ToInt32(HttpContext.Current.Session["year"])));
                                }
                                if (additional != "")
                                {
                                    additional = additional + "," + strResult;
                                    row[13] = additional;
                                }
                                else
                                {
                                    additional = strResult;
                                    row[13] = additional;
                                }
                            }
                            row[14] = rr["Total"];
                        }
                        if (radio == "14")
                        {
                            addition = operation.ExecuteScalar4Command(string.Format(@"select distinct other_fee_type from tblotherfee where applicant_no='{0}' and 
                            acadmic_year={1} and receipt_no={2}", Convert.ToString(rr["Code"]), Convert.ToInt32(HttpContext.Current.Session["Year"]),
                           Convert.ToInt32(row["Receipt No"])));
                            string[] id = addition.Split(',');

                            for (int j = 0; j < id.Length; j++)
                            {
                                if (id[j] != "0")
                                {
                                    strResult = operation.ExecuteScalar4Command(string.Format(@"select distinct other_type
from tblothertypemaster a,tblotherfeemaster b where a.id={0} and b.acadmic_year={1}  and a.id=b.other_type_id ", Convert.ToInt32(id[j]), Convert.ToInt32(HttpContext.Current.Session["year"])));
                                }
                                if (other != "")
                                {
                                    other = other + "," + strResult;
                                    row[15] = other;
                                }
                                else
                                {
                                    other = strResult;
                                    row[15] = other;
                                }
                            }
                            row[16] = rr["Total"];
                        }
                    }
                    dtmain.Rows.Add(row);
                }
                #region bookdata
                if (radio == "6")//book
                {
                    foreach (DataRow row in dtmain.Rows)
                    {
                        BusinessEntities bussiness = new BusinessEntities();
                        bussiness.ReceiptNo = Convert.ToInt32(row["Receipt No"]);
                        bussiness.RollNumber = Convert.ToInt32(row["RN"]);
                        bussiness.StudentCode = Convert.ToString(row["Student Code"]);
                        bussiness.Name = Convert.ToString(row["Name"]);
                        bussiness.strClass = Convert.ToString(row["STD"]);
                        bussiness.UserName = Convert.ToString(row["username"]);
                        bussiness.CreatedDate = Convert.ToString(row["Date"]);
                       
                        bussiness.BookFee = Convert.ToString(row["Book Fee"]);
                        GrandPaidFee += Convert.ToDecimal(row["Book Fee"]);
                        bussiness.NoofBookset = Convert.ToDecimal(row["No Of Book Set"]);
                        bussiness.GrandTotalPaidFee = GrandPaidFee;
                        bussiness.BookType = Convert.ToString(row["Book"]);
                        ilist.Add(bussiness);
                    }
                }
                #endregion

                #region uniformdata
                else if (radio == "5")//uniform
                {
                    foreach (DataRow row in dtmain.Rows)
                    {
                        BusinessEntities bussiness = new BusinessEntities();

                        bussiness.ReceiptNo = Convert.ToInt32(row["Receipt No"]);

                        bussiness.RollNumber = Convert.ToInt32(row["RN"]);
                        bussiness.StudentCode = Convert.ToString(row["Student Code"]);
                        bussiness.Name = Convert.ToString(row["Name"]);
                        bussiness.strClass = Convert.ToString(row["STD"]);
                        bussiness.UserName = Convert.ToString(row["username"]);
                        bussiness.CreatedDate = Convert.ToString(row["Date"]);

                        bussiness.NoofUniformSet = Convert.ToInt32(row["No Of Uniform Set"]);
                        bussiness.UniformTypeStr = Convert.ToString(row["Uniform"]);
                        bussiness.size = Convert.ToString(row["Size"]);
                        bussiness.UniformFee = Convert.ToDecimal(row["Uniform Fee"]);
                        GrandPaidFee += Convert.ToDecimal(row["Uniform Fee"]);
                        bussiness.PaidFee = GrandPaidFee;
                        ilist.Add(bussiness);
                    }
                }
                #endregion

                #region Additional

                if (radio == "7")
                {
                    foreach (DataRow row in dtmain.Rows)
                    {
                        BusinessEntities bussiness = new BusinessEntities();

                        bussiness.ReceiptNo = Convert.ToInt32(row["Receipt No"]);
                        bussiness.RollNumber = Convert.ToInt32(row["RN"]);
                        bussiness.StudentCode = Convert.ToString(row["Student Code"]);
                        bussiness.Name = Convert.ToString(row["Name"]);
                        bussiness.strClass = Convert.ToString(row["STD"]);
                        bussiness.UserName = Convert.ToString(row["username"]);
                        bussiness.CreatedDate = Convert.ToString(row["Date"]);
                        bussiness.AdditionalFeeTypeStr = Convert.ToString(row["Additional Type"]);
                        bussiness.AdditionalFee = Convert.ToDecimal(row["Additional Fee"]);
                        GrandAdditionalFee += Convert.ToDecimal(row["Additional Fee"]);
                        bussiness.GrandAdditionalFee = GrandAdditionalFee;

                        ilist.Add(bussiness);
                    }
                }

                #endregion

                #region Other

                if (radio == "14")
                {
                    foreach (DataRow row in dtmain.Rows)
                    {
                        BusinessEntities bussiness = new BusinessEntities();

                        bussiness.ReceiptNo = Convert.ToInt32(row["Receipt No"]);
                        bussiness.RollNumber = Convert.ToInt32(row["RN"]);
                        bussiness.StudentCode = Convert.ToString(row["Student Code"]);
                        bussiness.Name = Convert.ToString(row["Name"]);
                        bussiness.strClass = Convert.ToString(row["STD"]);
                        bussiness.UserName = Convert.ToString(row["username"]);
                        bussiness.CreatedDate = Convert.ToString(row["Date"]);
                        bussiness.AdditionalFeeTypeStr = Convert.ToString(row["Other Type"]);
                        bussiness.AdditionalFee = Convert.ToDecimal(row["Other Fee"]);
                        GrandAdditionalFee += Convert.ToDecimal(row["Other Fee"]);
                        bussiness.GrandAdditionalFee = GrandAdditionalFee;

                        ilist.Add(bussiness);
                    }
                }
                #endregion

                if (radio == "5")
                {
                    dta = dtmain.DefaultView.ToTable(true, "Receipt No", "Student Code", "Name", "RN", "STD", "Date", "Uniform", "Size", "Uniform Fee", "No Of Uniform Set");
                }
                if (radio == "6")
                {
                    dta = dtmain.DefaultView.ToTable(true, "Receipt No", "Student Code", "Name", "RN", "STD", "Date", "Book", "Book Fee", "No Of Book Set");
                }
                if (radio == "7")
                {
                    dta = dtmain.DefaultView.ToTable(true, "Receipt No", "Student Code", "Name", "RN", "STD", "Date", "Additional Type", "Additional Fee");
                }
                if (radio == "14")
                {
                    dta = dtmain.DefaultView.ToTable(true, "Receipt No", "Student Code", "Name", "RN", "STD", "Date", "Other Type", "Other Fee");
                }
                HttpContext.Current.Session["dt"] = dta;
            }
        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }

}
