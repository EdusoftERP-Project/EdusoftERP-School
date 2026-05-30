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
using System.Collections.Generic;
using System.Web.Services;
using System.Globalization;
using System.IO;
using System.Text;

public partial class Reports_DancePendingFeeReport : System.Web.UI.Page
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

        if (Request.QueryString["Name"] == "FeePending")
        {
            NormalExcelFilePendingALL(0);
        }
        if (Request.QueryString["Name"] == "FeePendingInd")
        {
            NormalExcelFilePendingInd(0);
        }
        if (Request.QueryString["Name"] == "FeePendingOther")
        {
            NormalExcelFilePendingOther(0);
        }

    }

    [WebMethod]
    public static List<BusinessEntities> GetPendingfees(string Academic_year, string batchcode, string ClassID, string Division, string Applicant, Int32 DropMonth)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        DataTable dtmain = new DataTable(); DataTable dtmains = new DataTable();
        DataTable dtadmission = new DataTable();
        DataTable dtBus = new DataTable(); DataTable dtDance = new DataTable();
        
        try
        {

            int ii = 0, zx = 0, zb = 0, busm = 0;

            if (DropMonth == 6)
                zx = 1;
            else if (DropMonth == 7)
                zx = 2;
            else if (DropMonth == 8)
                zx = 3;
            else if (DropMonth == 9)
                zx = 4;
            else if (DropMonth == 10)
                zx = 5;
            else if (DropMonth == 11)
                zx = 6;
            else if (DropMonth == 12)
                zx = 7;
            else if (DropMonth == 1)
                zx = 8;
            else if (DropMonth == 2)
                zx = 9;
            else if (DropMonth == 3)
                zx = 10;
            else if (DropMonth == 4)
                zx = 11;
            else if (DropMonth == 5)
                zx = 12;

            string condition = "", sqlstatement = "";

            if (batchcode != "" && batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select")
               // condition += " and a.batch_code in (select distinct Batchcode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
            condition += " and a.batch_code in (select distinct Batchcode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Academic_year + ")";
            if (ClassID != "" && ClassID != "0" && ClassID.Trim() != "select")
                condition += " and a.class_name='" + ClassID + "'";
            if (Division != "" && Division != "0" && Division.ToLower() != "select")
                condition += " and lower(a.division)='" + Division + "'";
            if (Applicant != "" && Applicant.ToLower() != "yyy")
                condition = condition + " and applicant_type='" + Applicant.Trim() + "'";

//            sqlstatement = string.Format(@"select distinct Applicant_type Code,UPPER(a.Surname+' '+a.Name+' '+a.Father_Name) Name,a.Division,a.Roll_Number 'Roll No',isbounced,
//Batch_Code,b.Term_FeeI,b.Term_FeeII,a.Class_name,isnull(Fee_Paid,0)-(ISNULL(uniform_fee,0)+(ISNULL(Book_fee,0)*isnull(noofbookset,0))) Fee_Paid,isnull(a.Net_Fee,0)-(ISNULL(uniform_fee,0)+(ISNULL(Book_fee,0)*isnull(noofbookset,0))) Net_Fee,a.Term_Fee_I,a.Term_Fee_II,a.Exam,a.noofcomputermonth ,a.No_Month_Fees,Isdiscount,b.Noofcomputermonth Duration,
//TrustDiscount,ISNULL(b.month_fee,0) month_fee,ISNULL(b.ITLabfee,0) ITLabfee,ISNULL(b.Bookfee,0) ExamFee,ISNULL(b.Total_Fee,0) Total_Fee,
//ISNULL(a.Discount_Fee,0) Discount_Fee,Roman_Keyword+'-'+a.Division Std,d.Father_Mobile_number,d.Mother_Mobile_Number,d.Self_Moblie_Number
//from tbladmissionfeemaster a,tblbatchmaster b ,tblclassmaster c,tblstudentmaster d  
//where a.batch_code=b.batchcode and a.Class_name=b.Batch_for and a.Division=c.division and b.batchcode=c.batchcode and b.Batch_for=c.Class_Name and a.Acadmic_Year=b.acadmic_year and b.acadmic_year=c.acadmic_year 
//and lower(Applicant_type)!='new' and iscancelled=0 and isnull(isdiscount,0)!=1 and
//a.applicant_type=convert(varchar,d.student_code) and a.Acadmic_Year={0} {1}
//order by a.Batch_Code,a.Class_name,a.Roll_Number", Convert.ToInt32(HttpContext.Current.Session["year"]), condition);

            sqlstatement = string.Format(@"select distinct Applicant_type Code,UPPER(a.Surname+' '+a.Name+' '+a.Father_Name) Name,a.Division,a.Roll_Number 'Roll No',isnull(isbounced,0) isbounced,
Batch_Code,b.Term_FeeI,b.Term_FeeII,a.Class_name,isnull(Fee_Paid,0)-(ISNULL(uniform_fee,0)+(ISNULL(Book_fee,0)*isnull(noofbookset,0))) Fee_Paid,isnull(a.Net_Fee,0)-(ISNULL(uniform_fee,0)+(ISNULL(Book_fee,0)*isnull(noofbookset,0))) Net_Fee,a.Term_Fee_I,a.Term_Fee_II,a.Exam,a.noofcomputermonth ,a.No_Month_Fees,Isdiscount,b.Noofcomputermonth Duration,
TrustDiscount,ISNULL(b.month_fee,0) month_fee,ISNULL(b.ITLabfee,0) ITLabfee,ISNULL(b.Bookfee,0) ExamFee,ISNULL(b.Total_Fee,0) Total_Fee,
ISNULL(a.Discount_Fee,0) Discount_Fee,Roman_Keyword+'-'+a.Division Std,d.Father_Mobile_number,d.Mother_Mobile_Number,d.Self_Moblie_Number
from tbladmissionfeemaster a,tblbatchmaster b ,tblclassmaster c,tblstudentmaster d  
where a.batch_code=b.batchcode and a.Class_name=b.Batch_for and a.Division=c.division and b.batchcode=c.batchcode and b.Batch_for=c.Class_Name and a.Acadmic_Year=b.acadmic_year and b.acadmic_year=c.acadmic_year 
and lower(Applicant_type)!='new' and iscancelled=0 and isnull(isdiscount,0)!=1 and
a.applicant_type=convert(varchar,d.student_code) and a.Acadmic_Year={0} {1}
order by a.Batch_Code,a.Class_name,a.Roll_Number", Academic_year, condition);

            dtadmission = operation.GetTable4Command(sqlstatement);

            if (dtadmission.Rows.Count > 0)
            {
                dtmain.Columns.AddRange(new DataColumn[]
                                {
                                    new DataColumn("Sr No"),
                                new DataColumn("Code"),         new DataColumn("Name"),
                                new DataColumn("Roll No"),   new DataColumn("Std"),    //4   
                                new DataColumn("Tuition"),                    
                                new DataColumn("Tuition Fee"),      new DataColumn("Computer"),     //7        
                                new DataColumn("Computer Fee"),         
                               
                                new DataColumn("Term-II"),//9
                                new DataColumn("Exam"),             new DataColumn("Exam Fee"),//11
                                new DataColumn("Installment"),              new DataColumn("Total Pending"),//13
                                new DataColumn("Bus"),             new DataColumn("Bus Fee"),//15
                                new DataColumn("Dance"),             new DataColumn("Dance Fee"),//17
                                new DataColumn("TuitionMon"),      new DataColumn("ComputerMon"),//19
                                new DataColumn("BusMon"),      new DataColumn("DanceMon"),//21
                                 new DataColumn("Term-I"),
                                 new DataColumn("Total"),
                                 new DataColumn("Father_Mobile_number"),//24
                                 new DataColumn("Mother_Mobile_Number"),       new DataColumn("Self_Moblie_Number"), //26
                                  new DataColumn("IsDiscount"), new DataColumn("balance_Amount"), //28
                                });
                DataView dvfilter = new DataView(dtadmission);
                DataTable dttr = new DataTable();
                DataTable dt = dvfilter.ToTable(true, "Code", "Name", "Roll No", "Std");

                foreach (DataRow rows in dt.Rows)
                {
                    ii++;
                    decimal Tuitionrowfe = 0, Computerrowfe = 0, Dancerowfe = 0, Busrowfe = 0, Examrowfe = 0, Termrowfe = 0, Installrowfe = 0, Term1rowfe = 0,
                        TotalTuition = 0, TotalComputer = 0, TotalTerm = 0, TotalInstallmnt = 0, TotalExam = 0,balance_Amount= 0, TotalTerm1 = 0;
                    Int32 Tuitionrowmn = 0, Computerrowmn = 0, Dancerowmn = 0, Busrowmn = 0, RegBus = 0, RegDance = 0, counts = 0;
                    string Tuitionrowty = "", Computerrowty = "", Dancerowty = "", Busrowty = "", Examrowty = "";


                    decimal TuitionMonth = 0, ComputerMonth = 0, TermII = 0, Installment = 0, Duration = 0, TermI = 0;
                    string ExamType = ""; string[] Exm12;

                    Int32 CalMonth = 0;

                    decimal PreviousInstallment = 0;

                    DataView dvstudentwise = new DataView();
                    if (ClassID != "0" && ClassID != "Select")
                        dvstudentwise = new DataView(dtadmission, " Code='" + Convert.ToString(rows["Code"]) + "' and Batch_Code='" + batchcode + "' and Class_name='" + ClassID + "' ", "Roll No", DataViewRowState.OriginalRows);
                    else
                        dvstudentwise = new DataView(dtadmission, " Code='" + Convert.ToString(rows["Code"]) + "'  ", "Roll No", DataViewRowState.OriginalRows);
                    DataRow row = dtmain.NewRow();
//                    dtDance = operation.GetTable4Command(string.Format(@"select distinct duration,a.dancefee,convert(varchar(12),c.created_on,103),
//                            month(c.registrationdate) 'date' ,noofmonth=(select isnull(sum(no_month_fees),0) from tblfeemaster 
//                            where fee_type=10 and applicant_no={0} and isnull(isbounced,0)!=1 and acadmic_year={1}) 
//                            from tbldancefeemaster a,tblStudentRegisterforDance c where ltrim(rtrim(a.Code))=ltrim(rtrim(c.dancetype))  
//                            and applicant_type='{0}' and c.acadmic_year={1} group by duration,a.dancefee,c.created_on,registrationdate",
//                                         Convert.ToString(rows["code"]), Convert.ToInt32(HttpContext.Current.Session["year"])));

//                    dtBus = operation.GetTable4Command(string.Format(@"select distinct c.busfee,convert(varchar(12),c.created_on,103),
//                                    Dmonth=(select isnull(sum(no_month_fees),0) 'Dmonth' from tblfeemaster where fee_type=11 and isnull(isbounced,0)!=1 and applicant_no={0} and 
//                                    acadmic_year={1}),month(c.registrationdate) 'date'from tblbusmaster a,tblStudentRegisterforbus c 
//                                    where applicant_type='{0}' and c.acadmic_year={1} group by c.busfee,c.created_on,applicant_type,registrationdate,
//                                    c.acadmic_year", Convert.ToString(rows["code"]), Convert.ToInt32(HttpContext.Current.Session["year"])));


                    dtDance = operation.GetTable4Command(string.Format(@"select distinct duration,a.dancefee,convert(varchar(12),c.created_on,103),
                            month(c.registrationdate) 'date' ,noofmonth=(select isnull(sum(no_month_fees),0) from tblfeemaster 
                            where fee_type=10 and applicant_no={0} and isnull(isbounced,0)!=1 and acadmic_year={1}) 
                            from tbldancefeemaster a,tblStudentRegisterforDance c where ltrim(rtrim(a.Code))=ltrim(rtrim(c.dancetype))  
                            and applicant_type='{0}' and c.acadmic_year={1} group by duration,a.dancefee,c.created_on,registrationdate",
                                         Convert.ToString(rows["code"]), Academic_year));

                    dtBus = operation.GetTable4Command(string.Format(@"select distinct c.busfee,convert(varchar(12),c.created_on,103),
                                    Dmonth=(select isnull(sum(no_month_fees),0) 'Dmonth' from tblfeemaster where fee_type=11 and isnull(isbounced,0)!=1 and applicant_no={0} and 
                                    acadmic_year={1}),month(c.registrationdate) 'date'from tblbusmaster a,tblStudentRegisterforbus c 
                                    where applicant_type='{0}' and c.acadmic_year={1} group by c.busfee,c.created_on,applicant_type,registrationdate,
                                    c.acadmic_year", Convert.ToString(rows["code"]), Academic_year));

                    if (dtDance.Rows.Count > 0)
                        RegDance = Convert.ToInt32(dtDance.Rows[0]["date"]);
                    if (dtBus.Rows.Count > 0)
                        RegBus = Convert.ToInt32(dtBus.Rows[0]["date"]);

//                    DataTable DtFeemaster = operation.GetTable4Command(string.Format(@"select distinct applicant_no,
//(select ISNULL(SUM(No_month_fees),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) NoofMonthT,
//(select ISNULL(SUM(Nofocompmonth),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=3  and ISNULL(IsBounced,0)=0) NoofMonthC,
//(select ISNULL(SUM(term_fee_I),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) Termi,
//(select ISNULL(SUM(term_fee_II),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) Termii,
//(select ISNULL(SUM(Receipt_Amount),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) Receipt_Amount,
//(select ISNULL(SUM(installmentfee),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) Installment
//from tblfeemaster where Acadmic_Year={0} and Applicant_No={1}", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(rows["Code"])));

                    DataTable DtFeemaster = operation.GetTable4Command(string.Format(@"select distinct applicant_no,
(select ISNULL(SUM(No_month_fees),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) NoofMonthT,
(select ISNULL(SUM(Nofocompmonth),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type in (9,3)  and ISNULL(IsBounced,0)=0) NoofMonthC,
(select ISNULL(SUM(term_fee_I),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) Termi2,
(select ISNULL(SUM(term_fee_II),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) Termii,
(select ISNULL(SUM(Receipt_Amount),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) Receipt_Amount,
(select ISNULL(SUM(installmentfee),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) Installment,
(select top 1  balance_amount from tblfeemaster where Applicant_No={1} and Fee_Type=9 and Acadmic_Year={0} order by receipt_no desc) balance_amount,
(select top 1  PreviousInstallment from tblfeemaster where Applicant_No={1} and Fee_Type=9 and Acadmic_Year={0} order by receipt_no desc) PreviousInstallment
from tblfeemaster where Acadmic_Year={0} and Applicant_No={1}", Academic_year, Convert.ToString(rows["code"])));


                    #region

                    if (RegBus == 6 || RegDance == 6)
                        zb = 1;
                    else if (RegBus == 7 || RegDance == 7)
                        zb = 2;
                    else if (RegBus == 8 || RegDance == 8)
                        zb = 3;
                    else if (RegBus == 9 || RegDance == 9)
                        zb = 4;
                    else if (RegBus == 10 || RegDance == 10)
                        zb = 5;
                    else if (RegBus == 11 || RegDance == 11)
                        zb = 6;
                    else if (RegBus == 12 || RegDance == 12)
                        zb = 7;
                    else if (RegBus == 1 || RegDance == 1)
                        zb = 8;
                    else if (RegBus == 2 || RegDance == 2)
                        zb = 9;
                    else if (RegBus == 3 || RegDance == 3)
                        zb = 10;
                    else if (RegBus == 4 || RegDance == 4)
                        zb = 11;
                    else if (RegBus == 5 || RegDance == 5)
                        zb = 12;

                    busm = 12 - (zb - 1);

                    #endregion

                    if (DtFeemaster.Rows.Count > 0)
                    {
                        foreach (DataRow rows1 in DtFeemaster.Rows)
                        {
                            TuitionMonth = Convert.ToDecimal(rows1["NoofMonthT"]);
                            ComputerMonth = Convert.ToDecimal(rows1["NoofMonthC"]);
                            TermII = Convert.ToDecimal(rows1["Termii"]);
                            TermI = Convert.ToDecimal(rows1["Termi2"]);
                            balance_Amount = Convert.ToDecimal(rows1["balance_Amount"] == DBNull.Value ? 0 : rows1["balance_Amount"]);
                            PreviousInstallment = Convert.ToDecimal(rows1["PreviousInstallment"] == DBNull.Value ? 0 : rows1["PreviousInstallment"]);
                            
                            if (Convert.ToString(dtadmission.Rows[0]["isbounced"]) == "True")
                            {
                                Installment = 0;
                            }
                            else
                                Installment = Convert.ToDecimal(rows1["Installment"]);
                            ExamType = operation.ExecuteScalar4Command(string.Format(@"SELECT distinct Stuff(
  (SELECT N', ' + Exams FROM tblfeemaster where Applicant_No={1} and Fee_Type=9 and 
isnull(convert(varchar,Exams),0)!='0' and ISNULL(IsBounced,0)=0 and Acadmic_Year={0} FOR XML PATH(''),TYPE)
  .value('text()[1]','nvarchar(max)'),1,2,N'') 'Exam'
 from tblfeemaster",
                                  Academic_year, Convert.ToString(rows["Code"])));
                        }
                    }
                    else
                    {
                        TuitionMonth = 0; ComputerMonth = 0; TermII = 0; TermI = 0; Installment = 0; ExamType = "0";
                    }

                    row[6] = 0; row[8] = 0; row[11] = 0; row[12] = 0; row[13] = 0; row[14] = 0; row[15] = 0; row[16] = 0; row[17] = 0; row[20] = 0; row[21] = 0; row[23] = 0;
                    foreach (DataRow rr in dvstudentwise.ToTable().Rows)
                    {
                        decimal GrandPending = 0;
                        decimal totalindividualpending = 0;
                        row[0] = Convert.ToInt32(ii);

                        #region Tuition

                        Int32 strmon21 = 0;
                        Int32 MonthT = Convert.ToInt32(Convert.ToInt32(TuitionMonth) + Convert.ToInt32(rr["No_Month_Fees"]));
                        if (Convert.ToInt32(MonthT) < Convert.ToInt32(zx))
                            counts = Convert.ToInt32(zx) - Convert.ToInt32(MonthT);
                        else
                            counts = 0;

                        if (counts > 0)
                        {
                            CalMonth = Convert.ToInt32(12 - Convert.ToInt32(MonthT.ToString() == "" ? "0" : MonthT.ToString()));

                            strmon21 = 12 - CalMonth + 1;
                            if (strmon21 > 0 && strmon21 < 13)
                            {
                                string b2 = Convert.ToString(operation.GetMMonth(strmon21.ToString()));
                                string c2 = Convert.ToString(operation.GetMonthDan(DropMonth.ToString()));
                                if (b2 == c2)
                                    Tuitionrowty = Convert.ToString(b2) + " | " + counts;
                                else
                                    Tuitionrowty = Convert.ToString(b2 + "-" + c2) + " | " + counts;
                                Tuitionrowfe = Convert.ToDecimal(Convert.ToDecimal(rr["month_fee"]) * Convert.ToInt32(counts.ToString() == "" ? "0" : counts.ToString()));
                                GrandPending += Tuitionrowfe;
                                Tuitionrowmn = counts;
                            }
                        }
                        #endregion

                        #region Computer

                        Int32 strmon2 = 0, compmonth1 = 0;
                        if (Convert.ToInt32(rr["Duration"]) != 0 && Convert.ToInt32(rr["Duration"]).ToString() != "")
                        {
                            Duration = (Convert.ToInt32(rr["noofcomputermonth"]) + Convert.ToInt32(ComputerMonth));

                            if (Convert.ToInt32(rr["Duration"]) == 1)
                            {
                                strmon2 = 12 - Convert.ToInt32(Duration.ToString() == "" ? "0" : Duration.ToString());
                                compmonth1 = Convert.ToInt32(Duration.ToString() == "" ? "0" : Duration.ToString());
                            }
                            else if (Convert.ToInt32(rr["Duration"]) == 2)
                            {
                                strmon2 = 4 - Convert.ToInt32(Duration);
                                compmonth1 = Convert.ToInt32(Duration * 3);
                            }
                            else if (Convert.ToInt32(rr["Duration"]) == 3)
                            {
                                strmon2 = 2 - Convert.ToInt32(Duration);
                                compmonth1 = Convert.ToInt32(Duration * 6);
                            }
                            else if (Convert.ToInt32(rr["Duration"]) == 4)
                            {
                                strmon2 = 1 - Convert.ToInt32(Duration);
                                compmonth1 = Convert.ToInt32(Duration * 12);
                            }
                            Int32 a11 = Convert.ToInt32(compmonth1) + 1;
                            if (a11 > 0 && a11 < 13)
                            {
                                int a11value = 0, a11i = 0;
                                int DropMonthvalue = 0, dmv = 0;
                                int newcomp = 0;
                                string b1 = Convert.ToString(operation.GetMMonth(a11.ToString()));
                                string c1 = Convert.ToString(operation.GetMonthDan(DropMonth.ToString()));
                                if (a11 > 0)
                                {
                                    for (a11i = a11; a11i <= 7; a11i++)
                                    {
                                        a11value++;
                                    }
                                }
                                if (DropMonth > 0)
                                {
                                    if (DropMonth != 1)
                                    {
                                        for (dmv = 1; dmv <= DropMonth; dmv++)
                                        {
                                            DropMonthvalue++;
                                        }
                                    }
                                    else
                                    {
                                        DropMonthvalue++;
                                    }
                                }
                                if (DropMonth <= 5)
                                {
                                    newcomp = Convert.ToInt32(a11value) + Convert.ToInt32(DropMonthvalue);
                                }
                                else
                                {
                                    newcomp = Convert.ToInt32(DropMonthvalue) - Convert.ToInt32(a11value) + 2;
                                }
                                Computerrowty = Convert.ToString(b1 + "-" + c1) + " | " + newcomp;
                                Computerrowfe = Convert.ToDecimal(Convert.ToInt32(strmon2) * Convert.ToDecimal(rr["ITLabfee"]));
                                GrandPending += Computerrowfe;
                                Computerrowmn = compmonth1;
                            }

                        }

                        #endregion

                        #region terms

                        if (DropMonth >= 6 && DropMonth <= 10)
                        {
                            decimal Term1 = Convert.ToDecimal(Convert.ToDecimal(rr["Term_FeeI"]) - Convert.ToDecimal(Convert.ToDecimal(rr["Term_Fee_I"] == DBNull.Value ? "0" : rr["Term_Fee_I"]) + Convert.ToDecimal(TermI.ToString() == "" ? 0 : TermI)));
                            Term1rowfe = Convert.ToDecimal(Term1.ToString() == "" ? "0" : Term1.ToString() == null ? "0" : Term1.ToString());
                            GrandPending += Convert.ToDecimal(Term1rowfe.ToString() == "" ? "0" : Term1rowfe.ToString());
                        }

                        else
                        {

                            decimal Term1 = Convert.ToDecimal(Convert.ToDecimal(rr["Term_FeeI"]) - Convert.ToDecimal(Convert.ToDecimal(rr["Term_Fee_I"] == DBNull.Value ? "0" : rr["Term_Fee_I"]) + Convert.ToDecimal(TermI.ToString() == "" ? 0 : TermI)));
                            Term1rowfe = Convert.ToDecimal(Term1.ToString() == "" ? "0" : Term1.ToString() == null ? "0" : Term1.ToString());
                            GrandPending += Convert.ToDecimal(Term1rowfe.ToString() == "" ? "0" : Term1rowfe.ToString());

                            decimal Term = Convert.ToDecimal(Convert.ToDecimal(rr["Term_FeeII"]) - Convert.ToDecimal(Convert.ToDecimal(rr["Term_Fee_II"] == DBNull.Value ? "0" : rr["Term_Fee_II"]) + Convert.ToDecimal(TermII.ToString() == "" ? 0 : TermII)));
                            Termrowfe = Convert.ToDecimal(Term.ToString() == "" ? "0" : Term.ToString() == null ? "0" : Term.ToString());
                            GrandPending += Convert.ToDecimal(Termrowfe.ToString() == "" ? "0" : Termrowfe.ToString());

                        }

                        #endregion

                        #region Installment
                        int isbounce = 0;
                        string sql1 = operation.ExecuteScalar4Command(string.Format(@"select top 1(Receipt_Amount) from tblfeemaster where
applicant_no={0} and acadmic_year={1}", Convert.ToString(rows["code"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
                        if (sql1 == "")
                        {

                            isbounce = Convert.ToInt16(dtadmission.Rows[0]["isbounced"] == DBNull.Value ? 0 : dtadmission.Rows[0]["isbounced"]);
                        }
                        int Isbounced = 0;
                        Isbounced = isbounce;
                        decimal discountamt = 0;
                        string sql2 = operation.ExecuteScalar4Command(string.Format(@"select top 1(isbounced) from tblfeemaster where Applicant_No={0}
and acadmic_year={1}
order by Created_On desc", Convert.ToString(rows["code"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));

                        if (Convert.ToDecimal(rr["TrustDiscount"] == DBNull.Value ? 0 : rr["TrustDiscount"]) == 2)
                            discountamt = (Convert.ToDecimal(rr["Discount_Fee"]) / 100) * Convert.ToDecimal(rr["Total_Fee"]);
                        else if (Convert.ToDecimal(rr["TrustDiscount"] == DBNull.Value ? 0 : rr["TrustDiscount"]) == 1)
                            discountamt = Convert.ToDecimal(rr["Discount_Fee"]);

                        string str = string.Format(@"select top 1(convert(varchar,created_on,103))date from tblfeemaster  
                        where applicant_no='{0}' and acadmic_year={1}", Applicant, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                        string str1 = operation.ExecuteScalar4Command(str);

                        //Commented NK
                        //if (Isbounced == 1 && str1 == "")
                        //{
                        //    //Installrowfe = Convert.ToDecimal(rr["Net_Fee"]) - Convert.ToDecimal(Convert.ToDecimal(rr["Fee_Paid"]) + Convert.ToDecimal(discountamt) + Convert.ToDecimal(Installment));
                        //    Installrowfe = Convert.ToDecimal(Convert.ToDecimal(rr["Fee_Paid"])) + 500;//change

                        //}

                        //else if (Isbounced == 1 && str1 != "")
                        //{
                        //    Installrowfe = Convert.ToDecimal(rr["Net_Fee"]) - Convert.ToDecimal(Convert.ToDecimal(rr["Fee_Paid"]) + Convert.ToDecimal(discountamt) + Convert.ToDecimal(Installment)) + 500;

                        //}
                        //else if (sql2.ToUpper() == "TRUE")
                        //{
                        //    Installrowfe = Convert.ToDecimal(rr["Net_Fee"]) - Convert.ToDecimal(Convert.ToDecimal(rr["Fee_Paid"]) + Convert.ToDecimal(discountamt) + Convert.ToDecimal(Installment)) + 500;
                        //}
                        //else
                        //    Installrowfe = Convert.ToDecimal(rr["Net_Fee"]) - Convert.ToDecimal(Convert.ToDecimal(rr["Fee_Paid"]) + Convert.ToDecimal(discountamt) + Convert.ToDecimal(Installment));


                        //Code NK
                        if (DtFeemaster.Rows.Count > 0 && Convert.ToString(DtFeemaster.Rows[0]["Receipt_Amount"]) != "0.00")
                        {
                            Installrowfe = PreviousInstallment;
                        }
                        else
                        {
                            if (Isbounced == 1 && str1 == "")
                            {
                                //Installrowfe = Convert.ToDecimal(rr["Net_Fee"]) - Convert.ToDecimal(Convert.ToDecimal(rr["Fee_Paid"]) + Convert.ToDecimal(discountamt) + Convert.ToDecimal(Installment));
                                Installrowfe = Convert.ToDecimal(Convert.ToDecimal(rr["Fee_Paid"])) + 500;//change

                            }

                            else if (Isbounced == 1 && str1 != "")
                            {
                                Installrowfe = Convert.ToDecimal(rr["Net_Fee"]) - Convert.ToDecimal(Convert.ToDecimal(rr["Fee_Paid"]) + Convert.ToDecimal(discountamt) + Convert.ToDecimal(Installment)) + 500;

                            }
                            else if (sql2.ToUpper() == "TRUE")
                            {
                                Installrowfe = Convert.ToDecimal(rr["Net_Fee"]) - Convert.ToDecimal(Convert.ToDecimal(rr["Fee_Paid"]) + Convert.ToDecimal(discountamt) + Convert.ToDecimal(Installment)) + 500;
                            }
                            else
                                Installrowfe = Convert.ToDecimal(rr["Net_Fee"]) - Convert.ToDecimal(Convert.ToDecimal(rr["Fee_Paid"]) + Convert.ToDecimal(discountamt) + Convert.ToDecimal(Installment));
                        }


                        GrandPending += Convert.ToDecimal(Installrowfe.ToString() == "" ? "0" : Installrowfe.ToString());



                        #endregion

                        #region Exam

                        int Exax = 0, a = 0, b11 = 0, b22 = 0;
                        string ExamA = Convert.ToString(rr["Exam"]);
                        string[] Exm2 = ExamType.Split(',');
                        string[] Exm1 = ExamA.Split(',');
                        Exm12 = Exm2.Concat(Exm1).ToArray();
                        foreach (string pqr in Exm12)
                        {
                            if (pqr.Trim() == "" || pqr.Trim() == "0")
                                a = 1;
                            else if (pqr.Trim() == "1")
                                b11 = 1;
                            else if (pqr.Trim() == "2")
                                b22 = 2;
                        }
                        Examrowty = Convert.ToString(b11.ToString() != "1" && b22.ToString() != "2" ? "Sem-I & Sem-II" : b11.ToString() == "1" && b22.ToString() == "2" ? "--" : (b11.ToString() == "1" && b22.ToString() != "2") ? "Sem=II" : b11.ToString());
                        Examrowfe = Convert.ToDecimal(b11.ToString() != "1" && b22.ToString() != "2" ? (Convert.ToDecimal(rr["ExamFee"]) * 2).ToString() : b11.ToString() == "1" && b22.ToString() == "2" ? "0" : (b11.ToString() == "1" && b22.ToString() != "2") ? Convert.ToDecimal(rr["ExamFee"]).ToString() : b11.ToString());
                        GrandPending += Examrowfe;

                        #endregion

                        #region Bus

                        Int32 count = 0;

                        string GetBusdetails = operation.ExecuteScalar4Command(string.Format(@"if exists(select * from tblstudentregisterforbus
                            where acadmic_year={1} and applicant_type='{0}')begin select 2 end else begin select  0 end",
                            Convert.ToString(rr["code"]), Academic_year));

                        if (Convert.ToInt32(GetBusdetails) == 2)
                        {
                            if (dtBus.Rows.Count > 0)
                            {
                                Int32 danc = Convert.ToInt32(dtBus.Rows[0]["date"]);
                                //int asd = Convert.ToInt32(zx - zb - Convert.ToInt32(dtBus.Rows[0]["Dmonth"]) + 1);
                                Busrowmn = (busm) - Convert.ToInt32(dtBus.Rows[0]["Dmonth"] == "" ? "0" : dtBus.Rows[0]["Dmonth"] == null ? "0" : dtBus.Rows[0]["Dmonth"]);

                                Busrowfe = Busrowmn * Convert.ToDecimal(dtBus.Rows[0]["busfee"]);
                                Int32 aa1 = Convert.ToInt32(dtBus.Rows[0]["Dmonth"]) + danc;
                                if (Convert.ToString(aa1) != "0")
                                {
                                    for (Int32 i = Convert.ToInt32(danc); i <= aa1; i++)
                                    {
                                        if (i > 12)
                                            count = i - 12;
                                        else
                                            count = i;
                                    }
                                    string b = Convert.ToString(operation.GetMonthDan(count.ToString()));
                                    string c = Convert.ToString(operation.GetMonthDan("5"));
                                    // string c=  Convert.ToString(operation.GetMonthDan(DropMonth.ToString()));
                                    if (b == c)
                                        Busrowty = Convert.ToString(b) + " | " + Busrowmn;
                                    else
                                        Busrowty = Convert.ToString(b + "-" + c) + " | " + Busrowmn;
                                }
                                GrandPending += Busrowfe;
                            }
                        }

                        #endregion

                        #region Dance

                        string GetDancedetails = operation.ExecuteScalar4Command(string.Format(@"if exists(select * from tblstudentregisterfordance
                            where acadmic_year={1} and applicant_type='{0}')begin select 2 end else begin select  0 end",
                            Convert.ToString(rr["code"]), Academic_year));

                        if (Convert.ToInt32(GetDancedetails) == 2)
                        {

                            if (dtDance.Rows.Count > 0)
                            {
                                Dancerowmn = Convert.ToInt32(dtDance.Rows[0]["duration"] == "" ? "0" : dtDance.Rows[0]["duration"] == null ? "0" : dtDance.Rows[0]["duration"]) - Convert.ToInt32(dtDance.Rows[0]["noofmonth"].ToString() == "" ? "0" : dtDance.Rows[0]["noofmonth"].ToString());
                                string paidmonth = Convert.ToString(dtDance.Rows[0]["noofmonth"].ToString() == "" ? "0" : dtDance.Rows[0]["noofmonth"].ToString());
                                Int32 danc = Convert.ToInt32(dtDance.Rows[0]["date"]) + Convert.ToInt32(paidmonth);
                                Int32 danc1 = Convert.ToInt32(dtDance.Rows[0]["duration"]);

                                Int32 total = Convert.ToInt32(danc) + Convert.ToInt32(danc1) - Convert.ToInt32(paidmonth);
                                if (Dancerowmn != 0)
                                {
                                    if (Convert.ToInt32(danc) > 12)
                                        danc = Convert.ToInt32(danc) - 12;
                                    for (Int32 i = danc; i < total; i++)
                                    {
                                        if (i > 12)
                                            a = i - 12;
                                        else
                                            a = i;
                                    }
                                    string getmonth = Convert.ToString(operation.GetMonthDan(danc.ToString()));
                                    string getmonth1 = Convert.ToString(operation.GetMonthDan(a.ToString()));
                                    if (getmonth == getmonth1)
                                        Dancerowty = Convert.ToString(getmonth) + " | " + Dancerowmn;
                                    else
                                        Dancerowty = Convert.ToString(getmonth + "-" + Convert.ToString(getmonth1)) + " | " + Dancerowmn;
                                    Dancerowfe = Convert.ToDecimal(dtDance.Rows[0]["dancefee"]) * Convert.ToInt32(Dancerowmn == null ? 0 : Dancerowmn);
                                }
                                GrandPending += Dancerowfe;
                            }
                        }
                        #endregion

                        if (Tuitionrowmn <= zx || Computerrowmn < zx || Installrowfe != 0 || Termrowfe != 0 || Term1rowfe != 0)
                        {
                            row[1] = rr["Code"]; row[2] = rr["Name"];
                            row[3] = rr["Roll No"]; row[4] = rr["Std"];
                            row[27] = rr["Isdiscount"];
                            row[28] = balance_Amount;
                            if (Tuitionrowmn <= zx)
                            {
                                row[5] = Tuitionrowty;
                                row[6] = Tuitionrowfe;
                                row[18] = Tuitionrowmn;
                                totalindividualpending += Tuitionrowfe;
                            }
                            if (Computerrowmn < zx)
                            {
                                row[7] = Computerrowty;
                                row[8] = Computerrowfe;
                                row[19] = Computerrowmn;
                                totalindividualpending += Computerrowfe;
                            }
                            if (Examrowty != "--")
                            {
                                row[10] = Examrowty;
                                row[11] = Examrowfe;
                                totalindividualpending += Examrowfe;
                            }
                            if (Installrowfe != 0 || balance_Amount != 0)
                                row[12] = Installrowfe + balance_Amount;
                            totalindividualpending += Installrowfe + balance_Amount;

                            if (DropMonth >= 6 && DropMonth <= 10)
                            {
                                if (Term1rowfe != 0)
                                {
                                    row[22] = Term1rowfe;
                                    totalindividualpending += Termrowfe;
                                }
                            }

                            else
                            {
                                if (Termrowfe != 0 || Term1rowfe != 0)
                                {
                                    row[22] = Term1rowfe;
                                    totalindividualpending += Termrowfe;
                                    row[9] = Termrowfe;
                                    totalindividualpending += Term1rowfe;
                                }
                            }
                            if (RegBus != 0)
                            {
                                if (dtBus.Rows[0]["Dmonth"] != DBNull.Value)
                                {
                                    if (Convert.ToInt32(zb + Convert.ToInt32(dtBus.Rows[0]["Dmonth"]) - 1) < zx)
                                    {
                                        row[14] = Busrowty;
                                        row[15] = Busrowfe;
                                        totalindividualpending += Busrowfe;
                                    }
                                }
                            }
                            if (RegDance != 0)
                            {
                                if (dtDance.Rows[0]["noofmonth"] != DBNull.Value)
                                {
                                    if (Convert.ToInt32(zb + Convert.ToInt32(dtDance.Rows[0]["noofmonth"]) - 1) <= zx)
                                    {
                                        row[16] = Dancerowty;
                                        row[17] = Dancerowfe;
                                        totalindividualpending += Dancerowfe;
                                    }
                                }
                            }
                            row[13] = GrandPending;
                            row[23] = totalindividualpending;


                        }
                    }
                    if (Convert.ToDecimal(row[23]) != 0)
                    {
                        if(Convert.ToDouble(row[23])!=0.00)
                        dtmain.Rows.Add(row);
                    }

                }
                HttpContext.Current.Session["dtPending"] = null;
                if (DropMonth >= 6 && DropMonth <= 10)
                {
                    HttpContext.Current.Session["dtPending"] = dtmain.DefaultView.ToTable(true, "Code", "Name", "Roll No", "Std", "Tuition", "Tuition Fee", "Computer", "Computer Fee", "Term-I", "Term-II", "Installment", "Exam", "Exam Fee", "Bus", "Bus Fee", "Dance", "Dance Fee", "Total");

                }
                else
                {
                    HttpContext.Current.Session["dtPending"] = dtmain.DefaultView.ToTable(true, "Code", "Name", "Roll No", "Std", "Tuition", "Tuition Fee", "Computer", "Computer Fee", "Term-I", "Term-II", "Installment", "Exam", "Exam Fee", "Bus", "Bus Fee", "Dance", "Dance Fee", "Total");

                }
                decimal TotalPending = 0, Tuition = 0, Computer = 0, Termii = 0, Installmnt = 0, Exam = 0, Bus = 0, Dance = 0, Termi = 0, balance_Amount1 = 0;
                foreach (DataRow row in dtmain.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    TotalPending = 0;

                    business.StudentCode = Convert.ToString(row["Code"]);
                    business.Name = Convert.ToString(row["Name"]);
                    business.strClass = Convert.ToString(row["Std"]);
                    business.RollNumber = Convert.ToInt32(row["Roll No"]);
                    business.SelfMobile = Convert.ToString(row["Self_Moblie_Number"] == DBNull.Value ? "0" : row["Self_Moblie_Number"]);
                    business.FatherMobile = Convert.ToString(row["Father_Mobile_number"] == DBNull.Value ? "0" : row["Father_Mobile_number"]);
                    business.MotherMobile = Convert.ToString(row["Mother_Mobile_Number"] == DBNull.Value ? "0" : row["Mother_Mobile_Number"]);
                    business.uniform = Convert.ToString(row["Tuition"]);
                    business.TutionFee = Convert.ToDecimal(row["Tuition Fee"]);
                    TotalPending += Convert.ToDecimal(row["Tuition Fee"]);
                    Tuition += Convert.ToDecimal(row["Tuition Fee"]);
                    business.monthfee = Tuition;

                    if (DropMonth >= 6 && DropMonth <= 10)
                    {
                        business.TermFee1 = Convert.ToDecimal(row["Term-I"] == "" ? "0" : row["Term-I"] == DBNull.Value ? "0" : row["Term-I"]);
                        TotalPending += Convert.ToDecimal(row["Term-I"] == "" ? "0" : row["Term-I"] == DBNull.Value ? "0" : row["Term-I"]);
                        Termi += Convert.ToDecimal(row["Term-I"] == "" ? "0" : row["Term-I"] == DBNull.Value ? "0" : row["Term-I"]);
                        business.GrandTermI = Termi;
                    }
                    else
                    {
                        business.TermFee1 = Convert.ToDecimal(row["Term-I"] == "" ? "0" : row["Term-I"] == DBNull.Value ? "0" : row["Term-I"]);
                        TotalPending += Convert.ToDecimal(row["Term-I"] == "" ? "0" : row["Term-I"] == DBNull.Value ? "0" : row["Term-I"]);
                        Termi += Convert.ToDecimal(row["Term-I"] == "" ? "0" : row["Term-I"] == DBNull.Value ? "0" : row["Term-I"]);
                        business.GrandTermI = Termi;

                        business.TermFee2 = Convert.ToDecimal(row["Term-II"] == "" ? "0" : row["Term-II"] == DBNull.Value ? "0" : row["Term-II"]);
                        TotalPending += Convert.ToDecimal(row["Term-II"] == "" ? "0" : row["Term-II"] == DBNull.Value ? "0" : row["Term-II"]);
                        Termii += Convert.ToDecimal(row["Term-II"] == "" ? "0" : row["Term-II"] == DBNull.Value ? "0" : row["Term-II"]);
                        business.GrandTermII = Termii;
                    }

                      business.Arrears = Convert.ToDecimal(row["balance_Amount"]);
                 
                        //TotalPending += Convert.ToDecimal(row["balance_Amount"]);
           
                    balance_Amount1 += Convert.ToDecimal(row["balance_Amount"]);
                    business.GrandSchoolfund = balance_Amount1;


                    business.InstallmentFee = Convert.ToDecimal(row["Installment"]);
                    TotalPending += Convert.ToDecimal(row["Installment"]);
                    Installmnt += Convert.ToDecimal(row["Installment"]);
                    business.GrandSchoolfund = Installmnt;

                    business.ExamType = Convert.ToString(row["Exam"] == "" ? "--" : row["Exam"] == DBNull.Value ? "0" : row["Exam"]);

                    business.ExamFee = Convert.ToDecimal(row["Exam Fee"]);
                    TotalPending += Convert.ToDecimal(row["Exam Fee"]);
                    Exam += Convert.ToDecimal(row["Exam Fee"]);
                    business.Grandsport = Exam;

                    if (Convert.ToString(row["Computer"]) == "0" || Convert.ToString(row["Computer"]) == "")
                    {
                        row["Computer"] = "0.00";
                    }

                    business.BookName = Convert.ToString(row["Computer"]);
                    business.ComputerFee = Convert.ToDecimal(row["Computer Fee"]);
                    TotalPending += Convert.ToDecimal(row["Computer Fee"]);
                    Computer += Convert.ToDecimal(row["Computer Fee"]);
                    business.GrandComputer = Computer;

                    if (Convert.ToString(row["Dance"]) == "0" || Convert.ToString(row["Dance"]) == "")
                    {
                        row["Dance"] = "0.00";
                    }
                    business.Source = Convert.ToString(row["Dance"]);
                    business.DanceFee = Convert.ToDecimal(row["Dance Fee"]);
                    TotalPending += Convert.ToDecimal(row["Dance Fee"]);
                    Dance += Convert.ToDecimal(row["Dance Fee"]);
                    business.GrandDance = Dance;

                    if (Convert.ToString(row["Bus"]) == "0" || Convert.ToString(row["Bus"]) == "")
                    {
                        row["Bus"] = "0.00";
                    }
                    business.Destination = Convert.ToString(row["Bus"]);
                    business.Busfee = Convert.ToDecimal(row["Bus Fee"]);
                    TotalPending += Convert.ToDecimal(row["Bus Fee"]);
                    Bus += Convert.ToDecimal(row["Bus Fee"]);
                    business.GrandBus = Bus;



                    string str = operation.ExecuteScalar4Command(string.Format(@"select isbounced from tblfeemaster where acadmic_year={0} and 
applicant_no='{1}' order by created_on desc", Academic_year, Convert.ToString(row["Code"])));
                    if (str.ToUpper() == "TRUE")
                    {
                        business.GrandTotal = TotalPending + 500;
                    }
                    else
                        business.GrandTotal = TotalPending;

                    ilist.Add(business);

                }


            }
        }
        catch (Exception es)
        {
            throw es;
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetOtherPendingfees(string Academic_year, string batchcode, string ClassID, string Division, string Applicant, string other)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        DataTable dtmain = new DataTable(); DataTable dtmains = new DataTable();
        DataTable dtadmission = new DataTable();
        DataTable dtBus = new DataTable(); DataTable dtDance = new DataTable();
        try
        {

            string condition = "", sqlstatement = "";
            decimal GrandAdditionalFee = 0;
            if (batchcode != "" && batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select")
                condition += "and a.Applicant_Type not in(select convert(varchar,applicant_No) from tblotherfee where acadmic_year=" + HttpContext.Current.Session["Year"] + " and other_fee_type=b.id) and a.batch_code in (select distinct Batchcode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Academic_year + ")";
            if (ClassID != "" && ClassID != "0" && ClassID.Trim() != "select")
                condition += " and a.class_name='" + ClassID + "'";
            if (Division != "" && Division != "0" && Division.ToLower() != "select")
                condition += " and lower(a.division)='" + Division + "'";
            if (Applicant != "" && Applicant.ToLower() != "yyy")
                condition = condition + " and applicant_type='" + Applicant.Trim() + "'";

            sqlstatement = string.Format(@"select distinct a.Applicant_Type Code,UPPER(a.Surname+' '+a.Name+' '+a.Father_Name) Name,a.Division,a.Roll_Number 'Roll No',
b.other_type,d.fee_amount,a.class_name

from tbladmissionfeemaster a,tblothertypemaster b,tblotherfeemaster d,tblotherfee c
where a.acadmic_year=b.acadmic_year and a.acadmic_year=c.acadmic_year and d.fee_amount=c.receipt_amount  and a.applicant_type!='NEW'  and b.id=d.other_type_id  and isnull(a.iscancelled,0)=0  and b.other_type='{2}' {1} order by a.roll_number",Academic_year, condition, other);

            dtadmission = operation.GetTable4Command(sqlstatement);
            HttpContext.Current.Session["other"] = dtadmission.DefaultView.ToTable(true, "Code", "Name", "Division", "Roll No", "class_name", "other_type", "fee_amount");
            if (dtadmission.Rows.Count > 0)
            {
                foreach (DataRow dr in dtadmission.Rows)
                {
                    BusinessEntities bs = new BusinessEntities();
                    bs.Name = Convert.ToString(dr["Name"]);
                    bs.RollNumber = Convert.ToInt32(dr["Roll No"]);
                    bs.StdPassed = Convert.ToString(dr["Class_name"]);
                    bs.OTH = Convert.ToString(dr["other_type"]);


                    bs.OtherFee = Convert.ToInt32(dr["fee_amount"]);
                    GrandAdditionalFee += Convert.ToDecimal(dr["fee_amount"]);
                    bs.GrandAdditionalFee = GrandAdditionalFee;
                    ilist.Add(bs);
                }


            }


        }
        catch (Exception ex)
        {

        }
        return ilist;
    }


    //[WebMethod]
    //public static void ViewFile(string month)
    //{
    //    try
    //    {
    //        OperationClass operation = new OperationClass();
    //        DataTable dtadmin1 = (DataTable)HttpContext.Current.Session["dt"];

    //        operation.CreateAllFeePendingReg(dtadmin1, "AllFeePendingRegister", "All Fee Pending Register", 0);
    //    }
    //    catch (Exception es)
    //    {

    //    }
    //}

    [WebMethod]
    public static void ViewFile(string pendingfeetype, string feetype)
    {
        if (HttpContext.Current.Session["UserName"] == null)
        {

            HttpContext.Current.Response.Redirect("~/frmlogin.aspx", false);

            return;
        }
        else
        {
            try
            {
                OperationClass operation = new OperationClass();
                Reports_DancePendingFeeReport rp = new Reports_DancePendingFeeReport();

                if (pendingfeetype == "1")
                {
                    DataTable dtadmin1 = (DataTable)HttpContext.Current.Session["dtPending"];
                    rp.CreateAllFeePendingReg(dtadmin1, "AllFeePendingRegister", "All Fee Pending Register", 0, pendingfeetype);
                }
                if (pendingfeetype == "2")
                {
                    DataTable dt = (DataTable)HttpContext.Current.Session["other"];
                    rp.CreateotherFeePendingReg(dt, "OtherPendingfeeRegister", "Other Fee Pending Register", 0);
                }
                if (pendingfeetype == "3")
                {
                    DataTable dtmain = (DataTable)HttpContext.Current.Session["individual"];
                    rp.CreateIndividualFeePendingReg(dtmain, "IndividualpendingfeeRegister", "Individual Fee Pending Register", 0, pendingfeetype, feetype);
                }

            }
            catch (Exception es)
            {

            }
        }
    }
    public void CreateotherFeePendingReg(DataTable dt, string FileName, string HearderName, Int32 MinusColumn)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");

            decimal Total = 0, Totalpaid = 0;
            int count = 1;
            Int32 columncount = dt.Columns.Count - MinusColumn;
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white;'> <TR>");
            if (dt.Rows.Count <= 65536)
            {
                sb.Append("<TD colspan='" + (dt.Columns.Count + 1) + "'>");
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                sb.Append("<div align='center' style='width:1000px;'><font size='4px'>" + SchoolName + "</font></div>");
                sb.Append("<div align='center' style='width:1000px;'><font size='3px'>" + HearderName + "-" + DateTime.Today.ToString("dd/MM/yyyy") + "</font></div>");

                sb.Append("</td></TR><TR>");
                sb.Append("<td>Sr.No</td>");
                for (Int32 z = 0; z < columncount; z++)
                {
                    sb.Append("<Td align='center'>");
                    sb.Append("<B>");
                    sb.Append(dt.Columns[z].ColumnName);
                    sb.Append("</B>");
                    sb.Append("</Td>");
                }
                sb.Append("</TR>");
                //Get DataTable Column's Row 
                foreach (DataRow row in dt.Rows)
                {
                    sb.Append("<TR>");
                    sb.Append("<td>" + count + "</td>");
                    for (int i = 0; i <= columncount - 1; i++)
                    {
                        if (i == 0 || i == 2 || i == 3)

                            sb.Append("<Td align='center'>");
                        else if (i == 1 || i == 4 || i == 5)
                            sb.Append("<Td align='center'>");
                        else
                            sb.Append("<Td align='center'>");
                        if (i != 6)
                        {
                            sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                        }
                        if (i == 6)
                        {
                            sb.Append(row[i].ToString() == "" ? "0.00" : row[i].ToString() + ".00");
                        }
                        sb.Append("</Td>");
                        if (i == 6)
                            Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);

                    }
                    count++;
                    sb.Append("</TR>");
                }
            }

            Total = Totalpaid;
            sb.Append("<TR>");
            sb.Append("</TR>");
            sb.Append("<Tr><Td align='center' colspan='7'><b>Total</b></Td><TD align='center'>" + decimal.Round(Total, 2) + "</TD></TR>");
            sb.Append("</Table>");
            sb.Append("</font>");

            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls");
            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html");
            if (ff.Exists)
                ff.Delete();
            if (ff1.Exists)
                ff1.Delete();

            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
            StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
            sw.WriteLine(sb);
            sw.Close();

            sw1.WriteLine(sb);
            sw1.Close();
            sb = null;
        }
        catch (Exception ex)
        {

        }
    }
    public void CreateIndividualFeePendingReg(DataTable dt, string FileName, string HearderName, Int32 MinusColumn, string pendingfeetype, string feetype)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            int count = 1;
            decimal Tuitionfee = 0, Computerfee = 0, Termii = 0, Examfee = 0, Total = 0, Totalpaid = 0;
            Int32 columncount = dt.Columns.Count - MinusColumn;
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white;'> <TR>");
            if (dt.Rows.Count <= 65536)
            {
                sb.Append("<TD colspan='" + (dt.Columns.Count + 1) + "'>");
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                sb.Append("<div align='center' style='width:1000px;'><font size='4px'><b>" + SchoolName + "</b></font></div>");
                sb.Append("<div align='center' style='width:1000px;'><font size='3px'>" + HearderName + "-" + DateTime.Today.ToString("dd/MM/yyyy") + "</font></div>");

                sb.Append("</td></TR><TR>");
                sb.Append("<td>Sr.No</td>");
                for (Int32 z = 0; z < columncount; z++)
                {
                    sb.Append("<Td align='center'>");
                    sb.Append("<B>");
                    sb.Append(dt.Columns[z].ColumnName);
                    sb.Append("</B>");
                    sb.Append("</Td>");
                }
                sb.Append("</TR>");
                //Get DataTable Column's Row 
                foreach (DataRow row in dt.Rows)
                {
                    sb.Append("<TR>");
                    if (feetype == "9")
                    {
                        if (Convert.ToString(row["Tuition Fee"]) != "0")
                        {
                            sb.Append("<td>" + count + "</td>");
                            for (int i = 0; i <= columncount - 1; i++)
                            {

                                if (i == 0 || i == 2 || i == 3)
                                    sb.Append("<Td align='center'>");
                                else if (i == 1 || i == 4 || i == 6 || i == 9)
                                    sb.Append("<Td align='center'>");
                                else
                                    sb.Append("<Td align='center'>");

                                sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                                sb.Append("</Td>");
                                if (i == 5 && feetype == "9")
                                    Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                if (i == 4 && feetype == "3")
                                    Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                if (i == 4 && feetype == "4")
                                    Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                if (i == 4 && feetype == "12" || i == 4 && feetype == "11")
                                    Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                if (i == 4 && feetype == "10")
                                    Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                if (i == 5 && feetype == "13")
                                    Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                            }
                            count++;
                        }
                    }
                    else if (feetype == "3")
                    {
                        if (Convert.ToString(row["Computer Fee"]) != "0")
                        {
                            sb.Append("<td>" + count + "</td>");
                            for (int i = 0; i <= columncount - 1; i++)
                            {

                                if (i == 0 || i == 2 || i == 3)
                                    sb.Append("<Td align='center'>");
                                else if (i == 1 || i == 4 || i == 6 || i == 9)
                                    sb.Append("<Td align='center'>");
                                else
                                    sb.Append("<Td align='center'>");

                                sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                                sb.Append("</Td>");
                                if (i == 5 && feetype == "9")
                                    Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                if (i == 4 && feetype == "3")
                                    Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                if (i == 4 && feetype == "4")
                                    Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                if (i == 4 && feetype == "12" || i == 4 && feetype == "11")
                                    Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                if (i == 4 && feetype == "10")
                                    Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                if (i == 5 && feetype == "13")
                                    Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                            }
                            count++;
                        }
                    }
                    else if (feetype == "20")
                    {
                        if (Convert.ToString(row["Term-I"]) != "0")
                        {
                            sb.Append("<td>" + count + "</td>");
                            for (int i = 0; i <= columncount - 1; i++)
                            {

                                if (i == 0 || i == 2 || i == 3)
                                    sb.Append("<Td align='center'>");
                                else if (i == 1 || i == 4 || i == 6 || i == 9)
                                    sb.Append("<Td align='center'>");
                                else
                                    sb.Append("<Td align='center'>");

                                sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                                sb.Append("</Td>");
                                if (i == 5 && feetype == "9")
                                    Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                if (i == 4 && feetype == "3")
                                    Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                if (i == 4 && feetype == "4")
                                    Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                if (i == 4 && feetype == "12" || i == 4 && feetype == "11")
                                    Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                if (i == 4 && feetype == "10")
                                    Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                if (i == 5 && feetype == "13")
                                    Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                            }
                            count++;
                        }
                    }
                    else if (feetype == "4")
                    {
                        if (Convert.ToString(row["Term-II"]) != "0")
                        {
                            sb.Append("<td>" + count + "</td>");
                            for (int i = 0; i <= columncount - 1; i++)
                            {

                                if (i == 0 || i == 2 || i == 3)
                                    sb.Append("<Td align='center'>");
                                else if (i == 1 || i == 4 || i == 6 || i == 9)
                                    sb.Append("<Td align='center'>");
                                else
                                    sb.Append("<Td align='center'>");

                                sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                                sb.Append("</Td>");
                                if (i == 5 && feetype == "9")
                                    Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                if (i == 4 && feetype == "3")
                                    Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                if (i == 4 && feetype == "4")
                                    Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                if (i == 4 && feetype == "12" || i == 4 && feetype == "11")
                                    Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                if (i == 4 && feetype == "10")
                                    Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                if (i == 5 && feetype == "13")
                                    Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                            }
                            count++;
                        }
                    }
                    else if (feetype == "12")
                    {
                        if (Convert.ToString(row["Installment"]) != "0")
                        {
                            sb.Append("<td>" + count + "</td>");
                            for (int i = 0; i <= columncount - 1; i++)
                            {

                                if (i == 0 || i == 2 || i == 3)
                                    sb.Append("<Td align='center'>");
                                else if (i == 1 || i == 4 || i == 6 || i == 9)
                                    sb.Append("<Td align='center'>");
                                else
                                    sb.Append("<Td align='center'>");

                                sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                                sb.Append("</Td>");
                                if (i == 5 && feetype == "9")
                                    Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                if (i == 4 && feetype == "3")
                                    Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                if (i == 4 && feetype == "4")
                                    Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                if (i == 4 && feetype == "12" || i == 4 && feetype == "11")
                                    Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                if (i == 4 && feetype == "10")
                                    Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                if (i == 5 && feetype == "13")
                                    Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                            }
                            count++;
                        }
                    }
                    else if (feetype == "11")
                    {
                        if (Convert.ToString(row["Bus Fee"]) != "0")
                        {
                            sb.Append("<td>" + count + "</td>");
                            for (int i = 0; i <= columncount - 1; i++)
                            {

                                if (i == 0 || i == 2 || i == 3)
                                    sb.Append("<Td align='center'>");
                                else if (i == 1 || i == 4 || i == 6 || i == 9)
                                    sb.Append("<Td align='center'>");
                                else
                                    sb.Append("<Td align='center'>");

                                sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                                sb.Append("</Td>");
                                if (i == 5 && feetype == "9")
                                    Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                if (i == 4 && feetype == "3")
                                    Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                if (i == 4 && feetype == "4")
                                    Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                if (i == 4 && feetype == "12" || i == 4 && feetype == "11")
                                    Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                if (i == 4 && feetype == "10")
                                    Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                if (i == 5 && feetype == "13")
                                    Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                            }
                            count++;
                        }
                    }
                    else if (feetype == "10")
                    {
                        if (Convert.ToString(row["Dance Fee"]) != "0")
                        {
                            sb.Append("<td>" + count + "</td>");
                            for (int i = 0; i <= columncount - 1; i++)
                            {

                                if (i == 0 || i == 2 || i == 3)
                                    sb.Append("<Td align='center'>");
                                else if (i == 1 || i == 4 || i == 6 || i == 9)
                                    sb.Append("<Td align='center'>");
                                else
                                    sb.Append("<Td align='center'>");

                                sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                                sb.Append("</Td>");
                                if (i == 5 && feetype == "9")
                                    Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                if (i == 4 && feetype == "3")
                                    Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                if (i == 4 && feetype == "4")
                                    Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                if (i == 4 && feetype == "12" || i == 4 && feetype == "11")
                                    Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                if (i == 4 && feetype == "10")
                                    Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                if (i == 5 && feetype == "13")
                                    Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                            }
                            count++;
                        }
                    }
                    else if (feetype == "13")
                    {
                        if (Convert.ToString(row["Exam Fee"]) != "0")
                        {
                            sb.Append("<td>" + count + "</td>");
                            for (int i = 0; i <= columncount - 1; i++)
                            {

                                if (i == 0 || i == 2 || i == 3)
                                    sb.Append("<Td align='center'>");
                                else if (i == 1 || i == 4 || i == 6 || i == 9)
                                    sb.Append("<Td align='center'>");
                                else
                                    sb.Append("<Td align='center'>");

                                sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                                sb.Append("</Td>");
                                if (i == 5 && feetype == "9")
                                    Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                if (i == 4 && feetype == "3")
                                    Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                if (i == 4 && feetype == "4")
                                    Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                if (i == 4 && feetype == "12" || i == 4 && feetype == "11")
                                    Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                if (i == 4 && feetype == "10")
                                    Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                if (i == 5 && feetype == "13")
                                    Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                            }
                            count++;
                        }
                    }
                    sb.Append("</TR>");
                }
            }
            Total = Totalpaid;

            sb.Append("<TR>");
            sb.Append("</TR>");
            //if(pendingfeetype=)
            //sb.Append("<TR><TD align='center' colspan='5'><b>Total</b></TD><TD align='center'>" + decimal.Round(Total, 2) + "</TD></TR>");
            if (feetype == "9" || feetype == "13")
            {
                sb.Append("<TR><TD align='center' colspan='6'><b>Total</b></TD><TD align='center'>" + decimal.Round(Total, 2) + "</TD></TR>");
            }
            if (feetype == "3")
            {
                sb.Append("<TR><TD align='center' colspan='5'><b>Total</b></TD><TD align='center'>" + decimal.Round(Total, 2) + "</TD></TR>");
            }
            if (feetype == "4" || feetype == "10")
            {
                sb.Append("<TR><TD align='center' colspan='4'><b>Total</b></TD><TD align='center'>" + decimal.Round(Total, 2) + "</TD></TR>");
            }
            if (feetype == "12" || feetype == "11")
            {
                sb.Append("<TR><TD align='center' colspan='4'><b>Total</b></TD><TD align='center'>" + decimal.Round(Total, 2) + "</TD></TR>");
            }


            sb.Append("</Table>");
            sb.Append("</font>");

            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls");
            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html");
            if (ff.Exists)
                ff.Delete();
            if (ff1.Exists)
                ff1.Delete();

            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
            StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
            sw.WriteLine(sb);
            sw.Close();

            sw1.WriteLine(sb);
            sw1.Close();
            sb = null;
        }
        catch (Exception ex)
        {

        }
    }
    public void CreateAllFeePendingReg(DataTable dtPending, string FileName, string HearderName, Int32 MinusColumn, string pendingfeetype)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            OperationClass operation = new OperationClass();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11px; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
            decimal termfee = 0, installfee = 0, totalfee = 0, busfee = 0, dancefee = 0, monthfee = 0, computerfee = 0, examfee = 0, tremfee2 = 0;
            Int32 columncount = dtPending.Columns.Count - MinusColumn;
            int count = 1;
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11px;width:100%; font-family:Calibri; background:white;'> <TR>");
            if (dtPending.Rows.Count <= 65536)
            {
                sb.Append("<TD colspan='" + dtPending.Columns.Count + "'>");

                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                sb.Append("<div align='center' style='width:100%; font-size:15px; font-weight:bold; font-family:algerian;'>" + SchoolName + "</div>");
                sb.Append("<div align='center' style='width:100%; font-size:9px; font-weight:bold; font-family:calibri;'>" + Address + "</div>");
                sb.Append("<div align='center' style='width:100%;font-weight:bold;font-size:10px; font-family:calibri;'>" + HearderName + ":-" + DateTime.Today.ToString("dd/MM/yyyy") + "</div>");

                sb.Append("</td></TR><TR>");
                sb.Append("<td align='center'>Sr.No.</td>");
                for (Int32 z = 0; z < columncount; z++)
                {
                    if (z != 0 && z != 5 && z != 7 && z != 12 && z != 14 && z != 16)
                    {
                        sb.Append("<Td align='center'>");
                        sb.Append("<B>");
                        sb.Append(dtPending.Columns[z].ColumnName);
                        sb.Append("</B>");
                        sb.Append("</Td>");
                    }
                }
                sb.Append("</TR>");

                foreach (DataRow row in dtPending.Rows)
                {
                    sb.Append("<TR>");
                    sb.Append("<td align='center'>"+count+"</td>");
                    for (int i = 0; i <= columncount - 1; i++)
                    {
                        if (i != 0 && i != 5 && i != 7 && i != 12 && i != 13 && i != 15)
                        {
                            if (i == 8 || i == 9 || i == 10 || i == 14 || i == 16 || i == 17)
                                sb.Append("<Td align='right'>");
                            else
                                sb.Append("<Td align='left'>");
                            sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                            sb.Append("</Td>");
                        }
                        if (i == 9)
                            tremfee2 += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                        if (i == 10)
                            installfee += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                        else if (i == 8)
                            termfee += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                        else if (i == 5)
                            monthfee += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                        else if (i == 7)
                            computerfee += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                        else if (i == 14)
                        {
                            if (Convert.ToString(row["Bus Fee"]) == "" || Convert.ToString(row["Bus Fee"]) == "0")
                            {
                                row["Bus"] = "";
                            }
                            busfee += Convert.ToDecimal(row[i] == DBNull.Value ? "-" : row[i] == "" ? 0 : row[i]);
                        }
                        else if (i == 16)
                        {
                            if (Convert.ToString(row["Dance Fee"]) == "" || Convert.ToString(row["Dance Fee"]) == "0")
                            {
                                row["Dance"] = "";
                            }
                            dancefee += Convert.ToDecimal(row[i] == DBNull.Value ? "-" : row[i] == "" ? 0 : row[i]);
                        }
                        else if (i == 12)
                            examfee += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);

                    }
                    sb.Append("</TR>");
                    count++;
                }
            }
            totalfee = installfee + termfee + monthfee + computerfee + busfee + dancefee + examfee + tremfee2;
            sb.Append("<TR>");
            sb.Append("<Td align='center' colspan='4'><b>Total</b></Td>");
            sb.Append("<Td align='right'><b>" + decimal.Round(monthfee, 2) + "</b></Td>");
            sb.Append("<Td align='right'><b>" + decimal.Round(computerfee, 2) + "</b></Td>");

            sb.Append("<Td align='right'><b>" + decimal.Round(termfee, 2) + "</b></Td>");
            sb.Append("<Td align='right'><b>" + decimal.Round(tremfee2, 2) + "</b></Td>");
            sb.Append("<Td align='right'><b>" + decimal.Round(installfee, 2) + "</b></Td>");
            sb.Append("<Td align='right'><b>" + decimal.Round(examfee, 2) + "</b></Td>");
            sb.Append("<Td align='right'><b>" + decimal.Round(busfee, 2) + "</b></Td>");
            sb.Append("<Td align='right'><b>" + decimal.Round(dancefee, 2) + "</b></Td>");
            sb.Append("<Td align='right'><b>" + decimal.Round(totalfee, 2) + "</b></Td>");
            sb.Append("</TR>");

            sb.Append("</Table>");
            sb.Append("</font>");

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
        catch (Exception m)
        {

        }
    }


    [WebMethod]
    public static List<BusinessEntities> GetOtherFees(string Academic_year, string Batchcode, string Classname)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {

            DataTable dtadmission = operation.GetTable4Command(
                    string.Format(@"select b.ID, b.Other_Type,fee_Amount From tblotherfeemaster a,tblothertypemaster b 
Where b.id = a.other_type_id  and a.Batchcode='{0}'  and a.Acadmic_Year={1} and class_name=ltrim(rtrim('{2}'))",
Batchcode, Academic_year, Classname));
            if (dtadmission.Rows.Count > 0)
            {
                foreach (DataRow row in dtadmission.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.ID = Convert.ToInt32(row["ID"]);
                    bussiness.Remark1 = Convert.ToString(row["Other_Type"]);
                    bussiness.Remark2 = Convert.ToString(row["fee_Amount"]);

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
    public static List<BusinessEntities> GetAdditionalfees(string Academic_year, string batchcode, string ClassID)
    {
        OperationClass op = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            DataTable dt = op.GetTable4Command(string.Format(@"select a.id,a.additional_type,b.fee_amount from tbladditionaltypemaster a,tbladditionalfeemaster b
where a.id=b.additional_type_id and b.Batchcode='{0}' and b.acadmic_year={1} and class_name=ltrim(rtrim('{2}'))", batchcode, Academic_year, ClassID));
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    BusinessEntities bs = new BusinessEntities();
                    bs.ID = Convert.ToInt32(dr["id"]);
                    bs.Remark1 = Convert.ToString(dr["additional_type"]);
                    bs.Remark2 = Convert.ToString(dr["fee_amount"]);
                    ilist.Add(bs);
                }
            }
        }
        catch (Exception ex)
        {

        }
        return ilist;
    }
    [WebMethod]
    public static List<BusinessEntities> GetIndividualPendingfees(string Academic_year, string batchcode, string ClassID, string Division, string Applicant, string fees, Int32 DropMonth)
    {

        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        DataTable dtmain = new DataTable(); DataTable dtmains = new DataTable();
        DataTable dtadmission = new DataTable();
        DataTable dtBus = new DataTable(); DataTable dtDance = new DataTable();
        HttpContext.Current.Session["FeeType"] = fees;
        try
        {

            int ii = 0, zx = 0, zb = 0, busm = 0;

            if (DropMonth == 6)
                zx = 1;
            else if (DropMonth == 7)
                zx = 2;
            else if (DropMonth == 8)
                zx = 3;
            else if (DropMonth == 9)
                zx = 4;
            else if (DropMonth == 10)
                zx = 5;
            else if (DropMonth == 11)
                zx = 6;
            else if (DropMonth == 12)
                zx = 7;
            else if (DropMonth == 1)
                zx = 8;
            else if (DropMonth == 2)
                zx = 9;
            else if (DropMonth == 3)
                zx = 10;
            else if (DropMonth == 4)
                zx = 11;
            else if (DropMonth == 5)
                zx = 12;

            string condition = "", sqlstatement = "";

            if (batchcode != "" && batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select")
                condition += " and a.batch_code in (select distinct Batchcode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Academic_year + ")";
            if (ClassID != "" && ClassID != "0" && ClassID.Trim() != "select")
                condition += " and a.class_name='" + ClassID + "'";
            if (Division != "" && Division != "0" && Division.ToLower() != "select")
                condition += " and lower(a.division)='" + Division + "'";
            if (Applicant != "" && Applicant.ToLower() != "yyy")
                condition = condition + " and applicant_type='" + Applicant.Trim() + "'";

            sqlstatement = string.Format(@"
select distinct Applicant_type Code,UPPER(a.Surname+' '+a.Name+' '+a.Father_Name) Name,a.Division,a.Roll_Number 'Roll No',isbounced,
Batch_Code,b.Term_FeeI,b.Term_FeeII,a.Class_name,isnull(Fee_Paid,0)-(ISNULL(uniform_fee,0)+(ISNULL(Book_fee,0)*isnull(noofbookset,0))) Fee_Paid,isnull(a.Net_Fee,0)-(ISNULL(uniform_fee,0)+(ISNULL(Book_fee,0)*isnull(noofbookset,0))) Net_Fee,a.Term_Fee_I,a.Term_Fee_II,a.Exam,a.noofcomputermonth ,a.No_Month_Fees,Isdiscount,b.Noofcomputermonth Duration,
TrustDiscount,ISNULL(b.month_fee,0) month_fee,ISNULL(b.ITLabfee,0) ITLabfee,ISNULL(b.Bookfee,0) ExamFee,ISNULL(b.Total_Fee,0) Total_Fee,
ISNULL(a.Discount_Fee,0) Discount_Fee,Roman_Keyword+'-'+a.Division Std
from tbladmissionfeemaster a,tblbatchmaster b ,tblclassmaster c  
where a.batch_code=b.batchcode and a.Class_name=b.Batch_for and a.Division=c.division and b.batchcode=c.batchcode and b.Batch_for=c.Class_Name and a.Acadmic_Year=b.acadmic_year and b.acadmic_year=c.acadmic_year 
and lower(Applicant_type)!='new' and iscancelled=0 and isnull(isdiscount,0)!=1  and a.Acadmic_Year={0} {1}
order by a.Batch_Code,a.Class_name,a.division,a.Roll_Number", Academic_year, condition);

            dtadmission = operation.GetTable4Command(sqlstatement);

            if (dtadmission.Rows.Count > 0)
            {
                dtmain.Columns.AddRange(new DataColumn[]
                                {
                                    new DataColumn("Sr No"),
                                new DataColumn("Code"),         new DataColumn("Name"),
                                new DataColumn("Roll No"),   new DataColumn("Std"),    //4   
                                new DataColumn("Tuition"),                    
                                new DataColumn("Tuition Fee"),      new DataColumn("Computer"),     //7        
                                new DataColumn("Computer Fee"),          new DataColumn("Term-II"),//9
                                new DataColumn("Exam"),             new DataColumn("Exam Fee"),//11
                                new DataColumn("Installment"),              new DataColumn("Total Pending"),//13
                                new DataColumn("Bus"),             new DataColumn("Bus Fee"),//15
                                new DataColumn("Dance"),             new DataColumn("Dance Fee"),//17
                                new DataColumn("TuitionMon"),      new DataColumn("ComputerMon"),//19
                                new DataColumn("BusMon"),      new DataColumn("DanceMon"),//21
                                new DataColumn("Term-I"),
                                 new DataColumn("Total"),new DataColumn("IsDiscount"), new DataColumn("balance_Amount"),

                                });
                DataView dvfilter = new DataView(dtadmission);
                DataTable dttr = new DataTable();
                DataTable dt = dvfilter.ToTable(true, "Code", "Name", "Roll No", "Std");

                foreach (DataRow rows in dt.Rows)
                {
                    ii++;
                    decimal Tuitionrowfe = 0, Computerrowfe = 0, Dancerowfe = 0, Busrowfe = 0, Examrowfe = 0, Termrowfe = 0, Installrowfe = 0, Term1rowfe = 0,
                       TotalTuition = 0, TotalComputer = 0, TotalTerm = 0, TotalInstallmnt = 0, balance_Amount = 0, TotalExam = 0, TotalTerm1 = 0;
                    Int32 Tuitionrowmn = 0, Computerrowmn = 0, Dancerowmn = 0, Busrowmn = 0, RegBus = 0, RegDance = 0, counts = 0;
                    string Tuitionrowty = "", Computerrowty = "", Dancerowty = "", Busrowty = "", Examrowty = "";
                    
                    decimal PreviousInstallment = 0;

                    decimal TuitionMonth = 0, ComputerMonth = 0, TermII = 0, Installment = 0, Duration = 0, TermI = 0;
                    string ExamType = ""; string[] Exm12;

                    Int32 CalMonth = 0;

                    DataView dvstudentwise = new DataView();
                    if (ClassID != "0" && ClassID != "Select")
                        dvstudentwise = new DataView(dtadmission, " Code='" + Convert.ToString(rows["Code"]) + "' and Batch_Code='" + batchcode + "' and Class_name='" + ClassID + "' ", "Roll No", DataViewRowState.OriginalRows);
                    else
                        dvstudentwise = new DataView(dtadmission, " Code='" + Convert.ToString(rows["Code"]) + "'  ", "Roll No", DataViewRowState.OriginalRows);
                    DataRow row = dtmain.NewRow();
                    dtDance = operation.GetTable4Command(string.Format(@"select distinct duration,a.dancefee,convert(varchar(12),c.created_on,103),
                            month(c.registrationdate) 'date' ,noofmonth=(select isnull(sum(no_month_fees),0) from tblfeemaster 
                            where fee_type=10 and applicant_no={0} and isnull(isbounced,0)!=1 and acadmic_year={1}) 
                            from tbldancefeemaster a,tblStudentRegisterforDance c where ltrim(rtrim(a.Code))=ltrim(rtrim(c.dancetype))  
                            and applicant_type='{0}' and c.acadmic_year={1} group by duration,a.dancefee,c.created_on,registrationdate",
                                         Convert.ToString(rows["code"]), Academic_year));

                    dtBus = operation.GetTable4Command(string.Format(@"select distinct c.busfee,convert(varchar(12),c.created_on,103),
                                    Dmonth=(select isnull(sum(no_month_fees),0) 'Dmonth' from tblfeemaster where fee_type=11 and isnull(isbounced,0)!=1 and applicant_no={0} and 
                                    acadmic_year={1}),month(c.registrationdate) 'date'from tblbusmaster a,tblStudentRegisterforbus c 
                                    where applicant_type='{0}' and c.acadmic_year={1} group by c.busfee,c.created_on,applicant_type,registrationdate,
                                    c.acadmic_year", Convert.ToString(rows["code"]), Academic_year));

                    if (dtDance.Rows.Count > 0)
                        RegDance = Convert.ToInt32(dtDance.Rows[0]["date"]);
                    if (dtBus.Rows.Count > 0)
                        RegBus = Convert.ToInt32(dtBus.Rows[0]["date"]);

                    DataTable DtFeemaster = operation.GetTable4Command(string.Format(@"select distinct applicant_no,
(select ISNULL(SUM(No_month_fees),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) NoofMonthT,
(select ISNULL(SUM(Nofocompmonth),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type in (9,3)  and ISNULL(IsBounced,0)=0) NoofMonthC,
(select ISNULL(SUM(term_fee_I),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) Termi,
(select ISNULL(SUM(term_fee_II),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) Termii,
(select ISNULL(SUM(Receipt_Amount),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) Receipt_Amount,
(select ISNULL(SUM(installmentfee),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) Installment,
(select top 1  balance_amount from tblfeemaster where Applicant_No={1} and Fee_Type=9 and Acadmic_Year={0} order by receipt_no desc) balance_amount,
(select top 1  PreviousInstallment from tblfeemaster where Applicant_No={1} and Fee_Type=9 and Acadmic_Year={0} order by receipt_no desc) PreviousInstallment
from tblfeemaster where Acadmic_Year={0} and Applicant_No={1}", Academic_year, Convert.ToString(rows["Code"])));

                    #region

                    if (RegBus == 6 || RegDance == 6)
                        zb = 1;
                    else if (RegBus == 7 || RegDance == 7)
                        zb = 2;
                    else if (RegBus == 8 || RegDance == 8)
                        zb = 3;
                    else if (RegBus == 9 || RegDance == 9)
                        zb = 4;
                    else if (RegBus == 10 || RegDance == 10)
                        zb = 5;
                    else if (RegBus == 11 || RegDance == 11)
                        zb = 6;
                    else if (RegBus == 12 || RegDance == 12)
                        zb = 7;
                    else if (RegBus == 1 || RegDance == 1)
                        zb = 8;
                    else if (RegBus == 2 || RegDance == 2)
                        zb = 9;
                    else if (RegBus == 3 || RegDance == 3)
                        zb = 10;
                    else if (RegBus == 4 || RegDance == 4)
                        zb = 11;
                    else if (RegBus == 5 || RegDance == 5)
                        zb = 12;

                    busm = 12 - (zb - 1);

                    #endregion

                    if (DtFeemaster.Rows.Count > 0)
                    {
                        foreach (DataRow rows1 in DtFeemaster.Rows)
                        {
                            TuitionMonth = Convert.ToDecimal(rows1["NoofMonthT"]);
                            ComputerMonth = Convert.ToDecimal(rows1["NoofMonthC"]);
                            TermI = Convert.ToDecimal(rows1["Termi"]);
                            TermII = Convert.ToDecimal(rows1["Termii"]);

                            balance_Amount = Convert.ToDecimal(rows1["balance_Amount"] == DBNull.Value ? 0 : rows1["balance_Amount"]);
                            PreviousInstallment = Convert.ToDecimal(rows1["PreviousInstallment"] == DBNull.Value ? 0 : rows1["PreviousInstallment"]);

                            if (Convert.ToString(dtadmission.Rows[0]["isbounced"]) == "True")
                            {
                                Installment = 0;
                            }
                            else
                            Installment = Convert.ToDecimal(rows1["Installment"]);
                            ExamType = operation.ExecuteScalar4Command(string.Format(@"SELECT distinct Stuff(
  (SELECT N', ' + Exams FROM tblfeemaster where Applicant_No={1} and Fee_Type=9 and 
isnull(convert(varchar,Exams),0)!='0' and ISNULL(IsBounced,0)=0 and Acadmic_Year={0} FOR XML PATH(''),TYPE)
  .value('text()[1]','nvarchar(max)'),1,2,N'') 'Exam'
 from tblfeemaster",
                                  Academic_year, Convert.ToString(rows["Code"])));
                        }
                    }
                    else
                    {
                        TuitionMonth = 0; ComputerMonth = 0; TermII = 0; TermI = 0; Installment = 0; ExamType = "0";
                    }

                    row[6] = 0; row[8] = 0; row[11] = 0; row[12] = 0; row[13] = 0; row[14] = 0.00; row[15] = 0; row[16] = 0.00; row[17] = 0; row[20] = 0; row[21] = 0; row[23] = 0;
                    foreach (DataRow rr in dvstudentwise.ToTable().Rows)
                    {
                        decimal GrandPending = 0;
                        decimal totalindividualpending = 0;
                        row[0] = Convert.ToInt32(ii);

                        #region Tuition

                        Int32 strmon21 = 0;
                        Int32 MonthT = Convert.ToInt32(Convert.ToInt32(TuitionMonth) + Convert.ToInt32(rr["No_Month_Fees"]));
                        if (Convert.ToInt32(MonthT) < Convert.ToInt32(zx))
                            counts = Convert.ToInt32(zx) - Convert.ToInt32(MonthT);
                        else
                            counts = 0;

                        if (counts > 0)
                        {
                            CalMonth = Convert.ToInt32(12 - Convert.ToInt32(MonthT.ToString() == "" ? "0" : MonthT.ToString()));

                            strmon21 = 12 - CalMonth + 1;
                            if (strmon21 > 0 && strmon21 < 13)
                            {
                                string b2 = Convert.ToString(operation.GetMMonth(strmon21.ToString()));
                                string c2 = Convert.ToString(operation.GetMonthDan(DropMonth.ToString()));
                                if (b2 == c2)
                                    Tuitionrowty = Convert.ToString(b2) + " | " + counts;
                                else
                                    Tuitionrowty = Convert.ToString(b2 + "-" + c2) + " | " + counts;
                                Tuitionrowfe = Convert.ToDecimal(Convert.ToDecimal(rr["month_fee"]) * Convert.ToInt32(counts.ToString() == "" ? "0" : counts.ToString()));
                                GrandPending += Tuitionrowfe;
                                Tuitionrowmn = counts;
                            }
                        }
                        #endregion

                        #region Computer

                        Int32 strmon2 = 0, compmonth1 = 0;
                        if (Convert.ToInt32(rr["Duration"]) != 0 && Convert.ToInt32(rr["Duration"]).ToString() != "")
                        {
                            Duration = (Convert.ToInt32(rr["noofcomputermonth"]) + Convert.ToInt32(ComputerMonth));

                            if (Convert.ToInt32(rr["Duration"]) == 1)
                            {
                                strmon2 = 12 - Convert.ToInt32(Duration.ToString() == "" ? "0" : Duration.ToString());
                                compmonth1 = Convert.ToInt32(Duration.ToString() == "" ? "0" : Duration.ToString());
                            }
                            else if (Convert.ToInt32(rr["Duration"]) == 2)
                            {
                                strmon2 = 4 - Convert.ToInt32(Duration);
                                compmonth1 = Convert.ToInt32(Duration * 3);
                            }
                            else if (Convert.ToInt32(rr["Duration"]) == 3)
                            {
                                strmon2 = 2 - Convert.ToInt32(Duration);
                                compmonth1 = Convert.ToInt32(Duration * 6);
                            }
                            else if (Convert.ToInt32(rr["Duration"]) == 4)
                            {
                                strmon2 = 1 - Convert.ToInt32(Duration);
                                compmonth1 = Convert.ToInt32(Duration * 12);
                            }
                            Int32 a11 = Convert.ToInt32(compmonth1) + 1;
                            if (a11 > 0 && a11 < 13)
                            {
                                int a11value = 0, a11i = 0;
                                int DropMonthvalue = 0, dmv = 0;
                                int newcomp = 0;
                                string b1 = Convert.ToString(operation.GetMMonth(a11.ToString()));
                                string c1 = Convert.ToString(operation.GetMonthDan(DropMonth.ToString()));
                                if (a11 > 0)
                                {
                                    for (a11i = a11; a11i <= 7; a11i++)
                                    {
                                        a11value++;
                                    }
                                }
                                if (DropMonth > 0)
                                {
                                    if (DropMonth != 1)
                                    {
                                        for (dmv = 1; dmv <= DropMonth; dmv++)
                                        {
                                            DropMonthvalue++;
                                        }
                                    }
                                    else
                                    {
                                        DropMonthvalue++;
                                    }
                                }
                                if (DropMonth <= 5)
                                {
                                    newcomp = Convert.ToInt32(a11value) + Convert.ToInt32(DropMonthvalue);
                                }
                                else
                                {
                                    newcomp = Convert.ToInt32(DropMonthvalue) - Convert.ToInt32(a11value) + 2;
                                }
                                //string b1 = Convert.ToString(operation.GetMMonth(a11.ToString()));
                                //string c1 = Convert.ToString(operation.GetMonthDan(DropMonth.ToString()));
                                Computerrowty = Convert.ToString(b1 + "-" + c1) + " | " + newcomp;
                                Computerrowfe = Convert.ToDecimal(Convert.ToInt32(strmon2) * Convert.ToDecimal(rr["ITLabfee"]));
                                GrandPending += Computerrowfe;
                                Computerrowmn = compmonth1;
                            }
                        }

                        #endregion

                        #region terms


                        decimal Term1 = Convert.ToDecimal(Convert.ToDecimal(rr["Term_FeeI"]) - Convert.ToDecimal(Convert.ToDecimal(rr["Term_Fee_I"] == DBNull.Value ? "0" : rr["Term_Fee_I"]) + Convert.ToDecimal(TermI.ToString() == "" ? 0 : TermI)));
                        Term1rowfe = Convert.ToDecimal(Term1.ToString() == "" ? "0" : Term1.ToString() == null ? "0" : Term1.ToString());
                        GrandPending += Convert.ToDecimal(Term1rowfe.ToString() == "" ? "0" : Term1rowfe.ToString());


                        decimal Term = Convert.ToDecimal(Convert.ToDecimal(rr["Term_FeeII"]) - Convert.ToDecimal(Convert.ToDecimal(rr["Term_Fee_II"] == DBNull.Value ? "0" : rr["Term_Fee_II"]) + Convert.ToDecimal(TermII.ToString() == "" ? 0 : TermII)));
                        Termrowfe = Convert.ToDecimal(Term.ToString() == "" ? "0" : Term.ToString() == null ? "0" : Term.ToString());
                        GrandPending += Convert.ToDecimal(Termrowfe.ToString() == "" ? "0" : Termrowfe.ToString());

                        #endregion

                        #region Installment
                        int isbounce = 0;
                        string sql1 = operation.ExecuteScalar4Command(string.Format(@"select top 1(Receipt_Amount) from tblfeemaster where
applicant_no={0} and acadmic_year={1}", Convert.ToString(rows["code"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
                        if (sql1 == "")
                        {

                            isbounce = Convert.ToInt16(dtadmission.Rows[0]["isbounced"] == DBNull.Value ? 0 : dtadmission.Rows[0]["isbounced"]);
                        }
                        int Isbounced = 0;
                        Isbounced = isbounce;
                        decimal discountamt = 0;
                        string sql2 = operation.ExecuteScalar4Command(string.Format(@"select top 1(isbounced) from tblfeemaster where Applicant_No={0}
and acadmic_year={1}
order by Created_On desc", Convert.ToString(rows["code"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));

                        if (Convert.ToDecimal(rr["TrustDiscount"] == DBNull.Value ? 0 : rr["TrustDiscount"]) == 2)
                            discountamt = (Convert.ToDecimal(rr["Discount_Fee"]) / 100) * Convert.ToDecimal(rr["Total_Fee"]);
                        else if (Convert.ToDecimal(rr["TrustDiscount"] == DBNull.Value ? 0 : rr["TrustDiscount"]) == 1)
                            discountamt = Convert.ToDecimal(rr["Discount_Fee"]);

                        string str = string.Format(@"select top 1(convert(varchar,created_on,103))date from tblfeemaster  
                        where applicant_no='{0}' and acadmic_year={1}", Applicant, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                        string str1 = operation.ExecuteScalar4Command(str);

                        //Commented NK
                        //if (Isbounced == 1 && str1 == "")
                        //{
                        //    //Installrowfe = Convert.ToDecimal(rr["Net_Fee"]) - Convert.ToDecimal(Convert.ToDecimal(rr["Fee_Paid"]) + Convert.ToDecimal(discountamt) + Convert.ToDecimal(Installment));
                        //    Installrowfe = Convert.ToDecimal(Convert.ToDecimal(rr["Fee_Paid"])) + 500;//change

                        //}

                        //else if (Isbounced == 1 && str1 != "")
                        //{
                        //    Installrowfe = Convert.ToDecimal(rr["Net_Fee"]) - Convert.ToDecimal(Convert.ToDecimal(rr["Fee_Paid"]) + Convert.ToDecimal(discountamt) + Convert.ToDecimal(Installment)) + 500;

                        //}
                        //else if (sql2.ToUpper() == "TRUE")
                        //{
                        //    Installrowfe = Convert.ToDecimal(rr["Net_Fee"]) - Convert.ToDecimal(Convert.ToDecimal(rr["Fee_Paid"]) + Convert.ToDecimal(discountamt) + Convert.ToDecimal(Installment)) + 500;
                        //}
                        //else
                        //    Installrowfe = Convert.ToDecimal(rr["Net_Fee"]) - Convert.ToDecimal(Convert.ToDecimal(rr["Fee_Paid"]) + Convert.ToDecimal(discountamt) + Convert.ToDecimal(Installment));


                        //Code NK
                        if (DtFeemaster.Rows.Count > 0)
                        {
                            Installrowfe = PreviousInstallment;
                        }
                        else
                        {
                            if (Isbounced == 1 && str1 == "")
                            {
                                //Installrowfe = Convert.ToDecimal(rr["Net_Fee"]) - Convert.ToDecimal(Convert.ToDecimal(rr["Fee_Paid"]) + Convert.ToDecimal(discountamt) + Convert.ToDecimal(Installment));
                                Installrowfe = Convert.ToDecimal(Convert.ToDecimal(rr["Fee_Paid"])) + 500;//change

                            }

                            else if (Isbounced == 1 && str1 != "")
                            {
                                Installrowfe = Convert.ToDecimal(rr["Net_Fee"]) - Convert.ToDecimal(Convert.ToDecimal(rr["Fee_Paid"]) + Convert.ToDecimal(discountamt) + Convert.ToDecimal(Installment)) + 500;

                            }
                            else if (sql2.ToUpper() == "TRUE")
                            {
                                Installrowfe = Convert.ToDecimal(rr["Net_Fee"]) - Convert.ToDecimal(Convert.ToDecimal(rr["Fee_Paid"]) + Convert.ToDecimal(discountamt) + Convert.ToDecimal(Installment)) + 500;
                            }
                            else
                                Installrowfe = Convert.ToDecimal(rr["Net_Fee"]) - Convert.ToDecimal(Convert.ToDecimal(rr["Fee_Paid"]) + Convert.ToDecimal(discountamt) + Convert.ToDecimal(Installment));
                        }


                        GrandPending += Convert.ToDecimal(Installrowfe.ToString() == "" ? "0" : Installrowfe.ToString());



                        #endregion
                        #region Exam

                        int Exax = 0, a = 0, b11 = 0, b22 = 0;
                        string ExamA = Convert.ToString(rr["Exam"]);
                        string[] Exm2 = ExamType.Split(',');
                        string[] Exm1 = ExamA.Split(',');
                        Exm12 = Exm2.Concat(Exm1).ToArray();
                        foreach (string pqr in Exm12)
                        {
                            if (pqr.Trim() == "" || pqr.Trim() == "0")
                                a = 1;
                            else if (pqr.Trim() == "1")
                                b11 = 1;
                            else if (pqr.Trim() == "2")
                                b22 = 2;
                        }
                        Examrowty = Convert.ToString(b11.ToString() != "1" && b22.ToString() != "2" ? "Sem-I & Sem-II" : b11.ToString() == "1" && b22.ToString() == "2" ? "--" : (b11.ToString() == "1" && b22.ToString() != "2") ? "Sem=II" : b11.ToString());
                        Examrowfe = Convert.ToDecimal(b11.ToString() != "1" && b22.ToString() != "2" ? (Convert.ToDecimal(rr["ExamFee"]) * 2).ToString() : b11.ToString() == "1" && b22.ToString() == "2" ? "0" : (b11.ToString() == "1" && b22.ToString() != "2") ? Convert.ToDecimal(rr["ExamFee"]).ToString() : b11.ToString());
                        GrandPending += Examrowfe;

                        #endregion

                        #region Bus

                        Int32 count = 0;

                        string GetBusdetails = operation.ExecuteScalar4Command(string.Format(@"if exists(select * from tblstudentregisterforbus
                            where acadmic_year={1} and applicant_type='{0}')begin select 2 end else begin select  0 end",
                            Convert.ToString(rr["code"]), Academic_year));

                        if (Convert.ToInt32(GetBusdetails) == 2)
                        {
                            if (dtBus.Rows.Count > 0)
                            {
                                Int32 danc = Convert.ToInt32(dtBus.Rows[0]["date"]);
                                //int asd = Convert.ToInt32(zx - zb - Convert.ToInt32(dtBus.Rows[0]["Dmonth"]) + 1);
                                Busrowmn = (busm) - Convert.ToInt32(dtBus.Rows[0]["Dmonth"] == "" ? "0" : dtBus.Rows[0]["Dmonth"] == null ? "0" : dtBus.Rows[0]["Dmonth"]);

                                Busrowfe = Busrowmn * Convert.ToDecimal(dtBus.Rows[0]["busfee"]);
                                Int32 aa1 = Convert.ToInt32(dtBus.Rows[0]["Dmonth"]) + danc;
                                if (Convert.ToString(aa1) != "0")
                                {
                                    for (Int32 i = Convert.ToInt32(danc); i <= aa1; i++)
                                    {
                                        if (i > 12)
                                            count = i - 12;
                                        else
                                            count = i;
                                    }
                                    string b = Convert.ToString(operation.GetMonthDan(count.ToString()));
                                    string c = Convert.ToString(operation.GetMonthDan("5"));
                                    if (b == c)
                                        Busrowty = Convert.ToString(b) + " | " + Busrowmn;
                                    else
                                        //  Busrowty = Convert.ToString(b + "-" + c) + " | " + Busrowmn;
                                        Busrowty = Convert.ToString(b + "-" + c) + " | " + Busrowmn;
                                }
                                GrandPending += Busrowfe;
                            }
                        }

                        #endregion
                        //                        #region Bus

                        //                        Int32 count = 0;

                        //                        string GetBusdetails = operation.ExecuteScalar4Command(string.Format(@"if exists(select * from tblstudentregisterforbus
                        //                            where acadmic_year={1} and applicant_type='{0}')begin select 2 end else begin select  0 end",
                        //                            Convert.ToString(rr["code"]), Convert.ToInt32(HttpContext.Current.Session["year"])));

                        //                        if (Convert.ToInt32(GetBusdetails) == 2)
                        //                        {
                        //                            if (dtBus.Rows.Count > 0)
                        //                            {
                        //                                Int32 danc = Convert.ToInt32(dtBus.Rows[0]["date"]);
                        //                                //int asd = Convert.ToInt32(zx - zb - Convert.ToInt32(dtBus.Rows[0]["Dmonth"]) + 1);
                        //                                Busrowmn = (busm) - Convert.ToInt32(dtBus.Rows[0]["Dmonth"] == "" ? "0" : dtBus.Rows[0]["Dmonth"] == null ? "0" : dtBus.Rows[0]["Dmonth"]);

                        //                                Busrowfe =Convert.ToDecimal(dtBus.Rows[0]["busfee"]);
                        //                                Int32 aa1 = Convert.ToInt32(dtBus.Rows[0]["Dmonth"]) + danc;
                        //                                if (Convert.ToString(aa1) != "0")
                        //                                {
                        //                                    for (Int32 i = Convert.ToInt32(danc); i <= aa1; i++)
                        //                                    {
                        //                                        if (i > 12)
                        //                                            count = i - 12;
                        //                                        else
                        //                                            count = i;
                        //                                    }
                        //                                    string b = Convert.ToString(operation.GetMonthDan(count.ToString()));
                        //                                    string c = Convert.ToString(operation.GetMonthDan("5"));
                        //                                    if (b == c)
                        //                                        Busrowty = Convert.ToString(Busrowfe);
                        //                                    else
                        //                                        //  Busrowty = Convert.ToString(b + "-" + c) + " | " + Busrowmn;
                        //                                        Busrowty =Convert.ToString( Busrowfe);
                        //                                }
                        //                                GrandPending += Busrowfe;
                        //                            }
                        //                        }

                        //                        #endregion

                        #region Dance

                        string GetDancedetails = operation.ExecuteScalar4Command(string.Format(@"if exists(select * from tblstudentregisterforbus
                            where acadmic_year={1} and applicant_type='{0}')begin select 2 end else begin select  0 end",
                            Convert.ToString(rr["code"]), Academic_year));

                        if (Convert.ToInt32(GetDancedetails) == 2)
                        {
                            if (dtDance.Rows.Count > 0)
                            {
                                Dancerowmn = Convert.ToInt32(dtDance.Rows[0]["duration"] == "" ? "0" : dtDance.Rows[0]["duration"] == null ? "0" : dtDance.Rows[0]["duration"]) - Convert.ToInt32(dtDance.Rows[0]["noofmonth"].ToString() == "" ? "0" : dtDance.Rows[0]["noofmonth"].ToString());
                                string paidmonth = Convert.ToString(dtDance.Rows[0]["noofmonth"].ToString() == "" ? "0" : dtDance.Rows[0]["noofmonth"].ToString());
                                Int32 danc = Convert.ToInt32(dtDance.Rows[0]["date"]) + Convert.ToInt32(paidmonth);
                                Int32 danc1 = Convert.ToInt32(dtDance.Rows[0]["duration"]);

                                Int32 total = Convert.ToInt32(danc) + Convert.ToInt32(danc1) - Convert.ToInt32(paidmonth);
                                if (Dancerowmn != 0)
                                {
                                    if (Convert.ToInt32(danc) > 12)
                                        danc = Convert.ToInt32(danc) - 12;
                                    for (Int32 i = danc; i < total; i++)
                                    {
                                        if (i > 12)
                                            a = i - 12;
                                        else
                                            a = i;
                                    }
                                    string getmonth = Convert.ToString(operation.GetMonthDan(danc.ToString()));
                                    string getmonth1 = Convert.ToString(operation.GetMonthDan(a.ToString()));
                                    if (getmonth == getmonth1)
                                        Dancerowty = Convert.ToString(getmonth) + " | " + Dancerowmn;
                                    else
                                        Dancerowty = Convert.ToString(getmonth + "-" + Convert.ToString(getmonth1)) + " | " + Dancerowmn;
                                    Dancerowfe = Convert.ToDecimal(dtDance.Rows[0]["dancefee"]) * Convert.ToInt32(Dancerowmn == null ? 0 : Dancerowmn);
                                }
                                GrandPending += Dancerowfe;
                            }
                        }
                        #endregion
                        //                        #region Dance

                        //                        string GetDancedetails = operation.ExecuteScalar4Command(string.Format(@"if exists(select * from tblstudentregisterfordance
                        //                            where acadmic_year={1} and applicant_type='{0}')begin select 2 end else begin select  0 end",
                        //                            Convert.ToString(rr["code"]), Convert.ToInt32(HttpContext.Current.Session["year"])));

                        //                        if (Convert.ToInt32(GetDancedetails) == 2)
                        //                        {
                        //                            if (dtDance.Rows.Count > 0)
                        //                            {
                        //                                Dancerowmn = Convert.ToInt32(dtDance.Rows[0]["duration"] == "" ? "0" : dtDance.Rows[0]["duration"] == null ? "0" : dtDance.Rows[0]["duration"]) - Convert.ToInt32(dtDance.Rows[0]["noofmonth"].ToString() == "" ? "0" : dtDance.Rows[0]["noofmonth"].ToString());
                        //                                string paidmonth = Convert.ToString(dtDance.Rows[0]["noofmonth"].ToString() == "" ? "0" : dtDance.Rows[0]["noofmonth"].ToString());
                        //                                Int32 danc = Convert.ToInt32(dtDance.Rows[0]["date"]) + Convert.ToInt32(paidmonth);
                        //                                Int32 danc1 = Convert.ToInt32(dtDance.Rows[0]["duration"]);

                        //                                Int32 total = Convert.ToInt32(danc) + Convert.ToInt32(danc1) - Convert.ToInt32(paidmonth);
                        //                                if (Dancerowmn != 0)
                        //                                {
                        //                                    if (Convert.ToInt32(danc) > 12)
                        //                                        danc = Convert.ToInt32(danc) - 12;
                        //                                    for (Int32 i = danc; i < total; i++)
                        //                                    {
                        //                                        if (i > 12)
                        //                                            a = i - 12;
                        //                                        else
                        //                                            a = i;
                        //                                    }
                        //                                    string getmonth = Convert.ToString(operation.GetMonthDan(danc.ToString()));
                        //                                    string getmonth1 = Convert.ToString(operation.GetMonthDan(a.ToString()));
                        //                                    if (getmonth == getmonth1)
                        //                                        Dancerowty = Convert.ToString(dtDance.Rows[0]["dancefee"]);
                        //                                    else
                        //                                        Dancerowty = Convert.ToString(dtDance.Rows[0]["dancefee"]);
                        //                                    Dancerowfe = Convert.ToDecimal(dtDance.Rows[0]["dancefee"]);
                        //                                }
                        //                                GrandPending += Dancerowfe;
                        //                            }
                        //                        }
                        //                        #endregion

                        if (Tuitionrowmn < zx || Computerrowmn < zx || Installrowfe != 0 || Termrowfe != 0 || Term1rowfe != 0)
                        {
                            row[1] = rr["Code"]; row[2] = rr["Name"];
                            row[3] = rr["Roll No"]; row[4] = rr["Std"];
                            row[24] = rr["Isdiscount"];
                            row[25] = balance_Amount;
                            if (Tuitionrowmn <= zx)
                            {
                                row[5] = Tuitionrowty;
                                row[6] = Tuitionrowfe;
                                row[18] = Tuitionrowmn;
                                totalindividualpending += Tuitionrowfe;
                            }
                            if (Computerrowmn < zx)
                            {
                                row[7] = Computerrowty;
                                row[8] = Computerrowfe;
                                row[19] = Computerrowmn;
                                totalindividualpending += Computerrowfe;
                            }
                            if (Examrowty != "--")
                            {
                                row[10] = Examrowty;
                                row[11] = Examrowfe;
                                totalindividualpending += Examrowfe;
                            }
                            if (Installrowfe != 0 || balance_Amount != 0)
                                row[12] = Installrowfe + balance_Amount;
                            totalindividualpending += Installrowfe + balance_Amount;


                            if (Term1rowfe != 0)
                            {
                                row[22] = Term1rowfe;
                                totalindividualpending += Termrowfe;
                            }



                            if (Termrowfe != 0)
                            {
                                row[9] = Termrowfe;
                                totalindividualpending += Term1rowfe;
                            }

                            if (RegBus != 0)
                            {
                                if (dtBus.Rows[0]["Dmonth"] != DBNull.Value)
                                {
                                    if (Convert.ToInt32(zb + Convert.ToInt32(dtBus.Rows[0]["Dmonth"]) - 1) < zx)
                                    {
                                        row[14] = Busrowty;
                                        row[15] = Busrowfe;
                                        totalindividualpending += Busrowfe;
                                    }
                                }
                            }
                            if (RegDance != 0)
                            {
                                if (dtDance.Rows[0]["noofmonth"] != DBNull.Value)
                                {
                                    if (Convert.ToInt32(zb + Convert.ToInt32(dtDance.Rows[0]["noofmonth"]) - 1) < zx)
                                    {
                                        row[16] = Dancerowty;
                                        row[17] = Dancerowfe;
                                        totalindividualpending += Dancerowfe;
                                    }
                                }
                            }
                            row[13] = GrandPending;
                            row[23] = totalindividualpending;


                        }
                    }
                    if (Convert.ToDecimal(row[13]) != 0)
                    {
                        dtmain.Rows.Add(row);
                    }

                }
                if (DropMonth >= 6 && DropMonth <= 10)
                {
                    HttpContext.Current.Session["dt"] = dtmain.DefaultView.ToTable(true, "Sr No", "Code", "Name", "Roll No", "Std", "Tuition", "Tuition Fee", "Computer", "Computer Fee", "Term-I", "Installment", "Exam", "Exam Fee", "Bus", "Bus Fee", "Dance", "Dance Fee", "Total");

                }
                else
                {
                    HttpContext.Current.Session["dt"] = dtmain.DefaultView.ToTable(true, "Sr No", "Code", "Name", "Roll No", "Std", "Tuition", "Tuition Fee", "Computer", "Computer Fee", "Term-II", "Installment", "Exam", "Exam Fee", "Bus", "Bus Fee", "Dance", "Dance Fee", "Total");

                }
                decimal TotalPending = 0, Tuition = 0, Computer = 0, Termii = 0, Installmnt = 0, Exam = 0, Bus = 0, Dance = 0, Termi = 0, balance_Amount1 = 0;
                foreach (DataRow row in dtmain.Rows)
                {
                    BusinessEntities business = new BusinessEntities();


                    if (fees == "10" && (Convert.ToString((row["Dance Fee"] == DBNull.Value ? "0" : row["Dance Fee"])) != "0" || (Convert.ToString((row["Dance Fee"] == DBNull.Value ? "0" : row["Dance Fee"])) == "0")))
                    {
                        TotalPending = 0;
                        business.StudentCode = Convert.ToString(row["Code"]);
                        business.Name = Convert.ToString(row["Name"]);
                        business.strClass = Convert.ToString(row["Std"]);
                        business.RollNumber = Convert.ToInt32(row["Roll No"]);
                        business.Source = Convert.ToString(row["Dance"]);
                        business.DanceFee = Convert.ToDecimal(row["Dance Fee"]);
                        TotalPending += Convert.ToDecimal(row["Dance Fee"]);
                        Dance += Convert.ToDecimal(row["Dance Fee"]);
                        business.GrandDance = Dance;
                        business.GrandTotal = TotalPending;

                        ilist.Add(business);
                    }

                    if (fees == "9" && Convert.ToString((row["Tuition Fee"] == DBNull.Value ? "0" : row["Tuition Fee"])) != "0")
                    {
                        TotalPending = 0;
                        business.StudentCode = Convert.ToString(row["Code"]);
                        business.Name = Convert.ToString(row["Name"]);
                        business.strClass = Convert.ToString(row["Std"]);
                        business.RollNumber = Convert.ToInt32(row["Roll No"]);
                        business.uniform = Convert.ToString(row["Tuition"]);
                        business.TutionFee = Convert.ToDecimal(row["Tuition Fee"]);
                        TotalPending += Convert.ToDecimal(row["Tuition Fee"]);
                        Tuition += Convert.ToDecimal(row["Tuition Fee"]);
                        business.monthfee = Tuition;
                        business.GrandTotal = TotalPending;

                        ilist.Add(business);

                    }
                    if (fees == "3" && Convert.ToString((row["Computer Fee"] == DBNull.Value ? "0" : row["Computer Fee"])) != "0")
                    {
                        TotalPending = 0;
                        business.StudentCode = Convert.ToString(row["Code"]);
                        business.Name = Convert.ToString(row["Name"]);
                        business.strClass = Convert.ToString(row["Std"]);
                        business.RollNumber = Convert.ToInt32(row["Roll No"]);
                        business.BookName = Convert.ToString(row["Computer"]);
                        business.ComputerFee = Convert.ToDecimal(row["Computer Fee"]);
                        TotalPending += Convert.ToDecimal(row["Computer Fee"]);
                        Computer += Convert.ToDecimal(row["Computer Fee"]);
                        business.GrandComputer = Computer;
                        business.GrandTotal = TotalPending;

                        ilist.Add(business);
                    }

                    if (fees == "20" && Convert.ToString((row["Term-I"] == DBNull.Value ? "0" : row["Term-I"])) != "0")
                    {
                        TotalPending = 0;
                        business.StudentCode = Convert.ToString(row["Code"]);
                        business.Name = Convert.ToString(row["Name"]);
                        business.strClass = Convert.ToString(row["Std"]);
                        business.RollNumber = Convert.ToInt32(row["Roll No"]);
                        business.TermFee1 = Convert.ToDecimal(row["Term-I"] == "" ? "0" : row["Term-I"] == DBNull.Value ? "0" : row["Term-I"]);
                        TotalPending += Convert.ToDecimal(row["Term-I"] == "" ? "0" : row["Term-I"] == DBNull.Value ? "0" : row["Term-I"]);
                        Termi += Convert.ToDecimal(row["Term-I"] == "" ? "0" : row["Term-I"] == DBNull.Value ? "0" : row["Term-I"]);
                        business.GrandTermI = Termi;
                        business.GrandTotal = TotalPending;

                        ilist.Add(business);
                    }

                    if (fees == "4" && Convert.ToString((row["Term-II"] == DBNull.Value ? "0" : row["Term-II"])) != "0")
                    {
                        TotalPending = 0;
                        business.StudentCode = Convert.ToString(row["Code"]);
                        business.Name = Convert.ToString(row["Name"]);
                        business.strClass = Convert.ToString(row["Std"]);
                        business.RollNumber = Convert.ToInt32(row["Roll No"]);
                        business.TermFee2 = Convert.ToDecimal(row["Term-II"] == "" ? "0" : row["Term-II"] == DBNull.Value ? "0" : row["Term-II"]);
                        TotalPending += Convert.ToDecimal(row["Term-II"] == "" ? "0" : row["Term-II"] == DBNull.Value ? "0" : row["Term-II"]);
                        Termii += Convert.ToDecimal(row["Term-II"] == "" ? "0" : row["Term-II"] == DBNull.Value ? "0" : row["Term-II"]);
                        business.GrandTermII = Termii;
                        business.GrandTotal = TotalPending;

                        ilist.Add(business);

                    }
                    if (fees == "12" && Convert.ToString((row["Installment"] == DBNull.Value ? "0" : row["Installment"])) != "0")
                    {
                        TotalPending = 0;
                        business.StudentCode = Convert.ToString(row["Code"]);
                        business.Name = Convert.ToString(row["Name"]);
                        business.strClass = Convert.ToString(row["Std"]);
                        business.RollNumber = Convert.ToInt32(row["Roll No"]);
                        business.InstallmentFee = Convert.ToDecimal(row["Installment"]);
                        TotalPending += Convert.ToDecimal(row["Installment"]);
                        Installmnt += Convert.ToDecimal(row["Installment"]);
                        business.GrandSchoolfund = Installmnt;
                        business.GrandTotal = TotalPending;

                        ilist.Add(business);
                    }
                    if (fees == "13" && Convert.ToString((row["Exam Fee"] == DBNull.Value ? "0.00" : Convert.ToString(row["Exam Fee"]) == "0" ? "0.00" : row["Exam Fee"])) != "0.00")
                    {
                        TotalPending = 0;
                        business.StudentCode = Convert.ToString(row["Code"]);
                        business.Name = Convert.ToString(row["Name"]);
                        business.strClass = Convert.ToString(row["Std"]);
                        business.RollNumber = Convert.ToInt32(row["Roll No"]);
                        business.ExamType = Convert.ToString(row["Exam"] == "" ? "--" : row["Exam"] == DBNull.Value ? "0" : row["Exam"]);

                        business.ExamFee = Convert.ToDecimal(row["Exam Fee"]);
                        TotalPending += Convert.ToDecimal(row["Exam Fee"]);
                        Exam += Convert.ToDecimal(row["Exam Fee"]);
                        business.Grandsport = Exam;
                        business.GrandTotal = TotalPending;

                        ilist.Add(business);

                    }


                    if (fees == "11" && Convert.ToString((row["Bus Fee"] == DBNull.Value ? "0" : row["Bus Fee"])) != "0")
                    {
                        TotalPending = 0;
                        business.StudentCode = Convert.ToString(row["Code"]);
                        business.Name = Convert.ToString(row["Name"]);
                        business.strClass = Convert.ToString(row["Std"]);
                        business.RollNumber = Convert.ToInt32(row["Roll No"]);
                        business.Destination = Convert.ToString(row["Bus"]);
                        business.Busfee = Convert.ToDecimal(row["Bus Fee"]);
                        TotalPending += Convert.ToDecimal(row["Bus Fee"]);
                        Bus += Convert.ToDecimal(row["Bus Fee"]);
                        business.GrandBus = Bus;
                        business.GrandTotal = TotalPending;

                        ilist.Add(business);
                    }

                }
            }
            DataTable dta = new DataTable();
            if (fees == "9")
            {
                dta = dtmain.DefaultView.ToTable(true, "Code", "Name", "Std", "Roll No", "Tuition", "Tuition Fee");
            }
            if (fees == "3")
            {
                dta = dtmain.DefaultView.ToTable(true, "Code", "Name", "Std", "Roll No", "Computer Fee");
            }
            if (fees == "4")
            {
                dta = dtmain.DefaultView.ToTable(true, "Code", "Name", "Std", "Roll No", "Term-II");
            }
            if (fees == "12")
            {
                dta = dtmain.DefaultView.ToTable(true, "Code", "Name", "Std", "Roll No", "Installment");
            }
            if (fees == "11")
            {
                dta = dtmain.DefaultView.ToTable(true, "Code", "Name", "Std", "Roll No", "Bus Fee");
            }
            if (fees == "10")
            {
                dta = dtmain.DefaultView.ToTable(true, "Code", "Name", "Std", "Roll No", "Dance Fee");
            }
            if (fees == "13")
            {
                dta = dtmain.DefaultView.ToTable(true, "Code", "Name", "Std", "Roll No", "Exam", "Exam Fee");
            }
            if (fees == "20")
            {
                dta = dtmain.DefaultView.ToTable(true, "Code", "Name", "Std", "Roll No", "Term-I");
            }
            HttpContext.Current.Session["individual"] = dta;
        }
        catch (Exception es)
        {

        }
        return ilist;
    }
    [WebMethod]
    public static string addTOSessionMobile(string data)
    {
        string returnStr = "a";
        try
        {

            string data1 = data.Replace(" ", ",");
            // data1 = data1.Replace(",,", ",");
            //string[] array=data.Split();
            if (data1.Trim() == "")
            {
                returnStr = "100";
            }
            else
                HttpContext.Current.Session["phonedata"] = data1;
        }
        catch (Exception ex)
        { }
        return returnStr;
    }

    [WebMethod]
    public static string CreateStudentListinHtml()
    {
        string strmsg = "Error";
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dta = (DataTable)HttpContext.Current.Session["Studentlist"];
            operation.CreateHTMLFileStudent(dta, "StudentsList");
        }
        catch (Exception es)
        {

        }
        return strmsg;
    }

    [WebMethod]
    public static string GetAcadmicyear()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        DataTable dt = new DataTable();

        string qry = string.Format(@"select CompanyCode,acadmicyear from tblcompanymaster ORDER BY CompanyCode;");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }


    private void NormalExcelFilePendingALL(Int32 MinusColumn)
    {
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dtPending = (DataTable)HttpContext.Current.Session["dtPending"];
            Int32 columncount = dtPending.Columns.Count - MinusColumn;
            int count = 1;
            if (dtPending.Rows.Count > 0)
            {
                HttpContext context = HttpContext.Current;
                context.Response.Clear();
                context.Response.ClearContent();
                context.Response.ClearHeaders();
                string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
                context.Response.Buffer = true;
                context.Response.ContentType = "application/vnd.ms-excel";
                context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                context.Response.AddHeader("content-disposition", "attachment;filename=Report_" + Convert.ToString(Request.QueryString["Heading"]) + ".xls");
                context.Response.ContentEncoding = Encoding.UTF8;
                context.Response.Charset = "";
                context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
                context.Response.Write("<BR><BR><BR>");
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");

                context.Response.Write("<div align='center'  style='color:blue;width:100%; font-family:algerian;font-size:20px;font-weight:bold;'>" + SchoolName.ToUpper() + "</div>");
                context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:13px;font-weight:bold;'>" + Address.ToUpper() + "</div>");
                context.Response.Write("<div align='center'  style='color:red;width:100%;font-family:Arial;font-size:14px;font-weight:bold;'>" + Convert.ToString(Request.QueryString["Heading"]) + " :- " + DateTime.Today.ToString("dd/MM/yyyy") + "</div>");

                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
                decimal Tuition = 0, Computer = 0, Term = 0, Exam = 0, Bus = 0, Dance = 0, installfee = 0, TotalPending = 0;
                decimal termfee = 0,  totalfee = 0, busfee = 0, dancefee = 0, monthfee = 0, computerfee = 0, examfee = 0, tremfee2 = 0;

                if (dtPending.Rows.Count <= 65536)
                {
                    int ColumnNo = dtPending.Columns.Count;
                   // if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                        ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);


                    context.Response.Write("</td></TR><TR>");
                    context.Response.Write("<td align='center'>Sr.No.</td>");
                    for (Int32 z = 0; z < columncount; z++)
                    {
                        if (z != 0 && z != 5 && z != 7 && z != 12 && z != 14 && z != 16)
                        {
                            context.Response.Write("<Td align='center'>");
                            context.Response.Write("<B>");
                            context.Response.Write(dtPending.Columns[z].ColumnName);
                            context.Response.Write("</B>");
                            context.Response.Write("</Td>");
                        }
                    }
                    context.Response.Write("</TR>");

                    foreach (DataRow row in dtPending.Rows)
                    {
                        context.Response.Write("<TR>");
                        context.Response.Write("<td align='center'>" + count + "</td>");
                        for (int i = 0; i <= columncount - 1; i++)
                        {
                            if (i != 0 && i != 5 && i != 7 && i != 12 && i != 13 && i != 15)
                            {
                                if (i == 8 || i == 9 || i == 10 || i == 14 || i == 16 || i == 17)
                                    context.Response.Write("<Td align='right'>");
                                else
                                    context.Response.Write("<Td align='left'>");
                                context.Response.Write(row[i].ToString() == "" ? "-" : row[i].ToString());
                                context.Response.Write("</Td>");
                            }
                            if (i == 9)
                                tremfee2 += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                            if (i == 10)
                                installfee += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                            else if (i == 8)
                                termfee += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                            else if (i == 5)
                                monthfee += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                            else if (i == 7)
                                computerfee += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                            else if (i == 14)
                            {
                                if (Convert.ToString(row["Bus Fee"]) == "" || Convert.ToString(row["Bus Fee"]) == "0")
                                {
                                    row["Bus"] = "";
                                }
                                busfee += Convert.ToDecimal(row[i] == DBNull.Value ? "-" : row[i] == "" ? 0 : row[i]);
                            }
                            else if (i == 16)
                            {
                                if (Convert.ToString(row["Dance Fee"]) == "" || Convert.ToString(row["Dance Fee"]) == "0")
                                {
                                    row["Dance"] = "";
                                }
                                dancefee += Convert.ToDecimal(row[i] == DBNull.Value ? "-" : row[i] == "" ? 0 : row[i]);
                            }
                            else if (i == 12)
                                examfee += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);

                        }
                        context.Response.Write("</TR>");
                        count++;
                    }
                }
                totalfee = installfee + termfee + monthfee + computerfee + busfee + dancefee + examfee + tremfee2;
                context.Response.Write("<TR>");
                context.Response.Write("<Td align='center' colspan='4'><b>Total</b></Td>");
                context.Response.Write("<Td align='right'><b>" + decimal.Round(monthfee, 2) + "</b></Td>");
                context.Response.Write("<Td align='right'><b>" + decimal.Round(computerfee, 2) + "</b></Td>");

                context.Response.Write("<Td align='right'><b>" + decimal.Round(termfee, 2) + "</b></Td>");
                context.Response.Write("<Td align='right'><b>" + decimal.Round(tremfee2, 2) + "</b></Td>");
                context.Response.Write("<Td align='right'><b>" + decimal.Round(installfee, 2) + "</b></Td>");
                context.Response.Write("<Td align='right'><b>" + decimal.Round(examfee, 2) + "</b></Td>");
                context.Response.Write("<Td align='right'><b>" + decimal.Round(busfee, 2) + "</b></Td>");
                context.Response.Write("<Td align='right'><b>" + decimal.Round(dancefee, 2) + "</b></Td>");
                context.Response.Write("<Td align='right'><b>" + decimal.Round(totalfee, 2) + "</b></Td>");
                context.Response.Write("</TR>");

                context.Response.Write("</Table>");
                context.Response.Write("</font>");
                context.Response.Flush();
                context.Response.End();
            }
        }
        catch (Exception ex)
        {

        }
    }

    private void NormalExcelFilePendingInd(Int32 MinusColumn)
    {
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dt = (DataTable)HttpContext.Current.Session["individual"];
             string feetype = Convert.ToString(HttpContext.Current.Session["FeeType"]);
            Int32 columncount = dt.Columns.Count - MinusColumn;
            int count = 1;
            if (dt.Rows.Count > 0)
            {
                HttpContext context = HttpContext.Current;
                context.Response.Clear();
                context.Response.ClearContent();
                context.Response.ClearHeaders();
                string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
                context.Response.Buffer = true;
                context.Response.ContentType = "application/vnd.ms-excel";
                context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                context.Response.AddHeader("content-disposition", "attachment;filename=Report_" + Convert.ToString(Request.QueryString["Heading"]) + ".xls");
                context.Response.ContentEncoding = Encoding.UTF8;
                context.Response.Charset = "";
                context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
                context.Response.Write("<BR><BR><BR>");
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");

                context.Response.Write("<div align='center'  style='color:blue;width:100%; font-family:algerian;font-size:20px;font-weight:bold;'>" + SchoolName.ToUpper() + "</div>");
                context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:13px;font-weight:bold;'>" + Address.ToUpper() + "</div>");
                context.Response.Write("<div align='center'  style='color:red;width:100%;font-family:Arial;font-size:14px;font-weight:bold;'>" + Convert.ToString(Request.QueryString["Heading"]) + " :- " + DateTime.Today.ToString("dd/MM/yyyy") + "</div>");

                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
                decimal Tuition = 0, Computer = 0, Term = 0, Exam = 0, Bus = 0, Dance = 0, installfee = 0, TotalPending = 0;
                decimal termfee = 0, totalfee = 0, busfee = 0, dancefee = 0, monthfee = 0, computerfee = 0, examfee = 0, tremfee2 = 0;
                decimal Tuitionfee = 0, Computerfee = 0, Termii = 0, Examfee = 0, Total = 0, Totalpaid = 0;

                if (dt.Rows.Count <= 65536)
                {
                    int ColumnNo = dt.Columns.Count;
                    // if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                    ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);


                    context.Response.Write("</td></TR><TR>");
                    context.Response.Write("<td align='center'>Sr.No.</td>");
                    for (Int32 z = 0; z < columncount; z++)
                    {
                        context.Response.Write("<Td align='center'>");
                        context.Response.Write("<B>");
                        context.Response.Write(dt.Columns[z].ColumnName);
                        context.Response.Write("</B>");
                        context.Response.Write("</Td>");
                    }
                    context.Response.Write("</TR>");
                    //Get DataTable Column's Row 
                    foreach (DataRow row in dt.Rows)
                    {
                        context.Response.Write("<TR>");
                        if (feetype == "9")
                        {
                            if (Convert.ToString(row["Tuition Fee"]) != "0")
                            {
                                context.Response.Write("<td>" + count + "</td>");
                                for (int i = 0; i <= columncount - 1; i++)
                                {

                                    if (i == 0 || i == 2 || i == 3)
                                        context.Response.Write("<Td align='center'>");
                                    else if (i == 1 || i == 4 || i == 6 || i == 9)
                                        context.Response.Write("<Td align='center'>");
                                    else
                                        context.Response.Write("<Td align='center'>");

                                    context.Response.Write(row[i].ToString() == "" ? "-" : row[i].ToString());
                                    context.Response.Write("</Td>");
                                    if (i == 5 && feetype == "9")
                                        Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                    if (i == 4 && feetype == "3")
                                        Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                    if (i == 4 && feetype == "4")
                                        Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                    if (i == 4 && feetype == "12" || i == 4 && feetype == "11")
                                        Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                    if (i == 4 && feetype == "10")
                                        Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                    if (i == 5 && feetype == "13")
                                        Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                }
                                count++;
                            }
                        }
                        else if (feetype == "3")
                        {
                            if (Convert.ToString(row["Computer Fee"]) != "0")
                            {
                                context.Response.Write("<td>" + count + "</td>");
                                for (int i = 0; i <= columncount - 1; i++)
                                {

                                    if (i == 0 || i == 2 || i == 3)
                                        context.Response.Write("<Td align='center'>");
                                    else if (i == 1 || i == 4 || i == 6 || i == 9)
                                        context.Response.Write("<Td align='center'>");
                                    else
                                        context.Response.Write("<Td align='center'>");

                                    context.Response.Write(row[i].ToString() == "" ? "-" : row[i].ToString());
                                    context.Response.Write("</Td>");
                                    if (i == 5 && feetype == "9")
                                        Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                    if (i == 4 && feetype == "3")
                                        Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                    if (i == 4 && feetype == "4")
                                        Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                    if (i == 4 && feetype == "12" || i == 4 && feetype == "11")
                                        Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                    if (i == 4 && feetype == "10")
                                        Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                    if (i == 5 && feetype == "13")
                                        Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                }
                                count++;
                            }
                        }
                        else if (feetype == "20")
                        {
                            if (Convert.ToString(row["Term-I"]) != "0")
                            {
                                context.Response.Write("<td>" + count + "</td>");
                                for (int i = 0; i <= columncount - 1; i++)
                                {

                                    if (i == 0 || i == 2 || i == 3)
                                        context.Response.Write("<Td align='center'>");
                                    else if (i == 1 || i == 4 || i == 6 || i == 9)
                                        context.Response.Write("<Td align='center'>");
                                    else
                                        context.Response.Write("<Td align='center'>");

                                    context.Response.Write(row[i].ToString() == "" ? "-" : row[i].ToString());
                                    context.Response.Write("</Td>");
                                    if (i == 5 && feetype == "9")
                                        Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                    if (i == 4 && feetype == "3")
                                        Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                    if (i == 4 && feetype == "4")
                                        Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                    if (i == 4 && feetype == "12" || i == 4 && feetype == "11")
                                        Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                    if (i == 4 && feetype == "10")
                                        Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                    if (i == 5 && feetype == "13")
                                        Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                }
                                count++;
                            }
                        }
                        else if (feetype == "4")
                        {
                            if (Convert.ToString(row["Term-II"]) != "0")
                            {
                                context.Response.Write("<td>" + count + "</td>");
                                for (int i = 0; i <= columncount - 1; i++)
                                {

                                    if (i == 0 || i == 2 || i == 3)
                                        context.Response.Write("<Td align='center'>");
                                    else if (i == 1 || i == 4 || i == 6 || i == 9)
                                        context.Response.Write("<Td align='center'>");
                                    else
                                        context.Response.Write("<Td align='center'>");

                                    context.Response.Write(row[i].ToString() == "" ? "-" : row[i].ToString());
                                    context.Response.Write("</Td>");
                                    if (i == 5 && feetype == "9")
                                        Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                    if (i == 4 && feetype == "3")
                                        Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                    if (i == 4 && feetype == "4")
                                        Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                    if (i == 4 && feetype == "12" || i == 4 && feetype == "11")
                                        Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                    if (i == 4 && feetype == "10")
                                        Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                    if (i == 5 && feetype == "13")
                                        Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                }
                                count++;
                            }
                        }
                        else if (feetype == "12")
                        {
                            if (Convert.ToString(row["Installment"]) != "0")
                            {
                                context.Response.Write("<td>" + count + "</td>");
                                for (int i = 0; i <= columncount - 1; i++)
                                {

                                    if (i == 0 || i == 2 || i == 3)
                                        context.Response.Write("<Td align='center'>");
                                    else if (i == 1 || i == 4 || i == 6 || i == 9)
                                        context.Response.Write("<Td align='center'>");
                                    else
                                        context.Response.Write("<Td align='center'>");

                                    context.Response.Write(row[i].ToString() == "" ? "-" : row[i].ToString());
                                    context.Response.Write("</Td>");
                                    if (i == 5 && feetype == "9")
                                        Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                    if (i == 4 && feetype == "3")
                                        Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                    if (i == 4 && feetype == "4")
                                        Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                    if (i == 4 && feetype == "12" || i == 4 && feetype == "11")
                                        Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                    if (i == 4 && feetype == "10")
                                        Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                    if (i == 5 && feetype == "13")
                                        Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                }
                                count++;
                            }
                        }
                        else if (feetype == "11")
                        {
                            if (Convert.ToString(row["Bus Fee"]) != "0")
                            {
                                context.Response.Write("<td>" + count + "</td>");
                                for (int i = 0; i <= columncount - 1; i++)
                                {

                                    if (i == 0 || i == 2 || i == 3)
                                        context.Response.Write("<Td align='center'>");
                                    else if (i == 1 || i == 4 || i == 6 || i == 9)
                                        context.Response.Write("<Td align='center'>");
                                    else
                                        context.Response.Write("<Td align='center'>");

                                    context.Response.Write(row[i].ToString() == "" ? "-" : row[i].ToString());
                                    context.Response.Write("</Td>");
                                    if (i == 5 && feetype == "9")
                                        Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                    if (i == 4 && feetype == "3")
                                        Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                    if (i == 4 && feetype == "4")
                                        Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                    if (i == 4 && feetype == "12" || i == 4 && feetype == "11")
                                        Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                    if (i == 4 && feetype == "10")
                                        Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                    if (i == 5 && feetype == "13")
                                        Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                }
                                count++;
                            }
                        }
                        else if (feetype == "10")
                        {
                            if (Convert.ToString(row["Dance Fee"]) != "0")
                            {
                                context.Response.Write("<td>" + count + "</td>");
                                for (int i = 0; i <= columncount - 1; i++)
                                {

                                    if (i == 0 || i == 2 || i == 3)
                                        context.Response.Write("<Td align='center'>");
                                    else if (i == 1 || i == 4 || i == 6 || i == 9)
                                        context.Response.Write("<Td align='center'>");
                                    else
                                        context.Response.Write("<Td align='center'>");

                                    context.Response.Write(row[i].ToString() == "" ? "-" : row[i].ToString());
                                    context.Response.Write("</Td>");
                                    if (i == 5 && feetype == "9")
                                        Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                    if (i == 4 && feetype == "3")
                                        Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                    if (i == 4 && feetype == "4")
                                        Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                    if (i == 4 && feetype == "12" || i == 4 && feetype == "11")
                                        Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                    if (i == 4 && feetype == "10")
                                        Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                    if (i == 5 && feetype == "13")
                                        Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                }
                                count++;
                            }
                        }
                        else if (feetype == "13")
                        {
                            if (Convert.ToString(row["Exam Fee"]) != "0")
                            {
                                context.Response.Write("<td>" + count + "</td>");
                                for (int i = 0; i <= columncount - 1; i++)
                                {

                                    if (i == 0 || i == 2 || i == 3)
                                        context.Response.Write("<Td align='center'>");
                                    else if (i == 1 || i == 4 || i == 6 || i == 9)
                                        context.Response.Write("<Td align='center'>");
                                    else
                                        context.Response.Write("<Td align='center'>");

                                    context.Response.Write(row[i].ToString() == "" ? "-" : row[i].ToString());
                                    context.Response.Write("</Td>");
                                    if (i == 5 && feetype == "9")
                                        Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                    if (i == 4 && feetype == "3")
                                        Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                    if (i == 4 && feetype == "4")
                                        Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                    if (i == 4 && feetype == "12" || i == 4 && feetype == "11")
                                        Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                    if (i == 4 && feetype == "10")
                                        Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                    if (i == 5 && feetype == "13")
                                        Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                }
                                count++;
                            }
                        }
                        context.Response.Write("</TR>");
                    }
                }
                Total = Totalpaid;

                context.Response.Write("<TR>");
                context.Response.Write("</TR>");
                //if(pendingfeetype=)
                //sb.Append("<TR><TD align='center' colspan='5'><b>Total</b></TD><TD align='center'>" + decimal.Round(Total, 2) + "</TD></TR>");
                if (feetype == "9" || feetype == "13")
                {
                    context.Response.Write("<TR><TD align='center' colspan='6'><b>Total</b></TD><TD align='center'>" + decimal.Round(Total, 2) + "</TD></TR>");
                }
                if (feetype == "3")
                {
                    context.Response.Write("<TR><TD align='center' colspan='5'><b>Total</b></TD><TD align='center'>" + decimal.Round(Total, 2) + "</TD></TR>");
                }
                if (feetype == "4" || feetype == "10")
                {
                    context.Response.Write("<TR><TD align='center' colspan='4'><b>Total</b></TD><TD align='center'>" + decimal.Round(Total, 2) + "</TD></TR>");
                }
                if (feetype == "12" || feetype == "11")
                {
                    context.Response.Write("<TR><TD align='center' colspan='4'><b>Total</b></TD><TD align='center'>" + decimal.Round(Total, 2) + "</TD></TR>");
                }


                context.Response.Write("</Table>");
                context.Response.Write("</font>");
                context.Response.Flush();
                context.Response.End();
            }
        }
        catch (Exception ex)
        {

        }
    }

    private void NormalExcelFilePendingOther(Int32 MinusColumn)
    {
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dt = (DataTable)HttpContext.Current.Session["other"];
            Int32 columncount = dt.Columns.Count - MinusColumn;
            decimal Total = 0, Totalpaid = 0;
            int count = 1;
            if (dt.Rows.Count > 0)
            {
                HttpContext context = HttpContext.Current;
                context.Response.Clear();
                context.Response.ClearContent();
                context.Response.ClearHeaders();
                string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
                context.Response.Buffer = true;
                context.Response.ContentType = "application/vnd.ms-excel";
                context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                context.Response.AddHeader("content-disposition", "attachment;filename=Report_" + Convert.ToString(Request.QueryString["Heading"]) + ".xls");
                context.Response.ContentEncoding = Encoding.UTF8;
                context.Response.Charset = "";
                context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
                context.Response.Write("<BR><BR><BR>");
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");

                context.Response.Write("<div align='center'  style='color:blue;width:100%; font-family:algerian;font-size:20px;font-weight:bold;'>" + SchoolName.ToUpper() + "</div>");
                context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:13px;font-weight:bold;'>" + Address.ToUpper() + "</div>");
                context.Response.Write("<div align='center'  style='color:red;width:100%;font-family:Arial;font-size:14px;font-weight:bold;'>" + Convert.ToString(Request.QueryString["Heading"]) + " :- " + DateTime.Today.ToString("dd/MM/yyyy") + "</div>");

                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
                decimal Tuition = 0, Computer = 0, Term = 0, Exam = 0, Bus = 0, Dance = 0, installfee = 0, TotalPending = 0;
                decimal termfee = 0, totalfee = 0, busfee = 0, dancefee = 0, monthfee = 0, computerfee = 0, examfee = 0, tremfee2 = 0;

                if (dt.Rows.Count <= 65536)
                {
                    int ColumnNo = dt.Columns.Count;
                    // if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                    ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);


                    context.Response.Write("</td></TR><TR>");
                    context.Response.Write("<td align='center'>Sr.No.</td>");
                    for (Int32 z = 0; z < columncount; z++)
                    {
                        context.Response.Write("<Td align='center'>");
                        context.Response.Write("<B>");
                        context.Response.Write(dt.Columns[z].ColumnName);
                        context.Response.Write("</B>");
                        context.Response.Write("</Td>");
                    }
                    context.Response.Write("</TR>");
                    //Get DataTable Column's Row 
                    foreach (DataRow row in dt.Rows)
                    {
                        context.Response.Write("<TR>");
                        context.Response.Write("<td>" + count + "</td>");
                        for (int i = 0; i <= columncount - 1; i++)
                        {
                            if (i == 0 || i == 2 || i == 3)

                                context.Response.Write("<Td align='center'>");
                            else if (i == 1 || i == 4 || i == 5)
                                context.Response.Write("<Td align='center'>");
                            else
                                context.Response.Write("<Td align='center'>");
                            if (i != 6)
                            {
                                context.Response.Write(row[i].ToString() == "" ? "-" : row[i].ToString());
                            }
                            if (i == 6)
                            {
                                context.Response.Write(row[i].ToString() == "" ? "0.00" : row[i].ToString() + ".00");
                            }
                            context.Response.Write("</Td>");
                            if (i == 6)
                                Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);

                        }
                        count++;
                        context.Response.Write("</TR>");
                    }
                }

                Total = Totalpaid;
                context.Response.Write("<TR>");
                context.Response.Write("</TR>");
                context.Response.Write("<Tr><Td align='center' colspan='7'><b>Total</b></Td><TD align='center'>" + decimal.Round(Total, 2) + "</TD></TR>");
            
                context.Response.Write("</Table>");
                context.Response.Write("</font>");
                context.Response.Flush();
                context.Response.End();
            }
        }
        catch (Exception ex)
        {

        }
    }

}