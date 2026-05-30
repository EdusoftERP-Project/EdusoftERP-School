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

public partial class Reports_PaidfeeReport : System.Web.UI.Page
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

        DataTable dtview = (DataTable)HttpContext.Current.Session["computer"];

        if (Request.QueryString["Name"] == "ComputerPaidFeeRegister")
        {
            normalexcelfileSummaryReport(dtview, "ComputerPaidFeeRegister", "Computer Paid Fee Register");
        }
        else if (Request.QueryString["Name"] == "Miscellaneous Paid Fee Report" && Request.QueryString["Name"] != null)
        {
            Arvind("0");
        }       
         
    }
    private void Arvind(string MinusColumn)
    {
        try
        {
            DataTable dt = (DataTable)HttpContext.Current.Session["Arvind"];
            string startdate = (string)HttpContext.Current.Session["stdate"];
            string enddate = (string)HttpContext.Current.Session["endate"];
            if (dt.Rows.Count > 0)
            {
                HttpContext context = HttpContext.Current;
                context.Response.Clear();
                context.Response.ClearContent();
                context.Response.ClearHeaders();
                context.Response.Buffer = true;
                context.Response.ContentType = "application/vnd.ms-excel";
                context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                context.Response.AddHeader("content-disposition", "attachment;filename=" + Convert.ToString(Request.QueryString["Heading"]) + "_" + DateTime.Now + ".xls");
                context.Response.ContentEncoding = Encoding.UTF8;
                context.Response.Charset = "";
                context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
                context.Response.Write("<BR><BR><BR>");
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                context.Response.Write("<div align='center'  style='width:100%;font-weight:bold;  font-family:algerian;color:blue'><font size='14.0pt'>" + SchoolName.ToUpper() + "</font></div>");
                //context.Response.Write("<div align='center'  style='width:100%; color:red;font-weight:bold'><font size='12.0pt'>" + Convert.ToString(Request.QueryString["Heading"]) + "-" + DateTime.Today.ToString("dd/MM/yyyy") + "</font></div>");
                context.Response.Write("<div align='center' style='width:100%;font-weight:bold; font-family:book-antiqua; color:red'><font size='3px'>" + Convert.ToString(Request.QueryString["Heading"]) + " : " + startdate + " - " + enddate + "</font></div>");
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
                decimal moti = 0;
                int count = 1;
                context.Response.Write("<Td align='center' style='font-weight:bold;'><B>Sr. No.</B></Td>");
                if (dt.Rows.Count <= 65536)
                {
                    int ColumnNo = dt.Columns.Count;
                    if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                        ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
                    for (int i = 0; i < ColumnNo; i++)
                    {
                        context.Response.Write("<Td>");
                        context.Response.Write("<B>");
                        context.Response.Write(dt.Columns[i].ColumnName.ToUpper());
                        context.Response.Write("</B>");
                        context.Response.Write("</Td>");
                    }
                    foreach (DataRow row in dt.Rows)
                    {
                        context.Response.Write("<TR>");
                        context.Response.Write("<Td align='center'>" + count + "</td>");
                        for (int i = 0; i < ColumnNo; i++)
                        {
                            if (i == 3 || i == 1 || i == 4)
                            {
                                context.Response.Write("<Td style='text-align:center;'>");
                                context.Response.Write(row[i].ToString());
                            }
                            else
                            {
                                context.Response.Write("<Td>");
                                context.Response.Write(row[i].ToString());
                            }                                                        
                            if (i == 8)
                            {
                                moti += Convert.ToDecimal(row[i] == "" ? " " : row[i]);
                            }
                            context.Response.Write("</Td>");
                        }
                        count++;
                        context.Response.Write("</TR>");
                        
                    }
                    context.Response.Write("<TR>");
                    context.Response.Write("<Td style='text-align:right; font-weight:bold; ' colspan='9'>TOTAL</td>");
                    context.Response.Write("<Td style=' text-align:right; font-weight:bold;'>" + moti + "</td>");
                    context.Response.Write("</TR>");
                }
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
    public static List<BusinessEntities> GetFeeDetails(string batchcode, string ClassID, string Division, string student, Int32 Isupdate,string Additionvalue)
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

            if (student != "" && student.ToLower() != "yyy")
            {
                condition += " and applicant_type=" + student.ToLower().Trim();
                condition1 += " and applicant_no=" + student.ToLower().Trim();
                //orderClause = "  order by a.class_id asc";
            }
            if (batchcode != "" && batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select")
            {
                condition += " and a.batch_code in (select distinct Batchcode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                condition1 += " and a.batch_code in (select distinct Batchcode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";

                //orderClause = " order by convert(varchar,a.created_on,103) asc";
            }

            if (ClassID != "" && ClassID != "0" && ClassID.ToLower() != "select")
            {
                condition += " and a.class_name='" + ClassID + "'";
                condition1 += " and a.class_id='" + ClassID + "'";
            }

            if (Division != "" && Division != "0" && Division != "null" && Division.ToLower() != "select")
            {
                condition += " and lower(a.division)='" + Division + "'";
                condition1 += " and lower(a.division)='" + Division + "'";
            }
            if (Additionvalue != "" && Additionvalue != "0" && Additionvalue != "null" && Additionvalue.ToLower() != "select" && Additionvalue!= "YYY")
            {
                if (Isupdate != 14)
                {
                    condition += " and a.additional_type=" + Additionvalue + "";
                    condition1 += " and a.additional_type=" + Additionvalue + "";
                }
            }

            sqlstatement = string.Format(@"select distinct Applicant_type Code,UPPER(a.Surname+' '+a.Name+' '+a.Father_Name) Name,a.Division,a.Roll_Number 'Roll No',
Batch_Code,b.Term_FeeII,a.Class_name,ISNULL(a.Fee_Paid,0) Fee_Paid,a.Net_Fee,a.Term_Fee_II,a.Exam,a.noofcomputermonth ,a.No_Month_Fees,Isdiscount,b.Noofcomputermonth Duration,
TrustDiscount,ISNULL(b.month_fee,0) month_fee,ISNULL(b.ITLabfee,0) ITLabfee,ISNULL(b.Bookfee,0) ExamFee,ISNULL(b.Total_Fee,0) Total_Fee,
ISNULL(a.Discount_Fee,0) Discount_Fee,Roman_Keyword+'/'+a.Division Std
from tbladmissionfeemaster a,tblbatchmaster b ,tblclassmaster c  
where a.batch_code=b.batchcode and a.class_name=b.Batch_for and a.Division=c.division and b.Batch_for=c.Class_Name and a.acadmic_year=b.acadmic_year and b.acadmic_year=c.Acadmic_year
and lower(Applicant_type)!='new' and ISNULL(Isdiscount,0)=0 and iscancelled=0 and a.Acadmic_Year={0} {1}
order by a.Batch_Code,a.Class_name,a.Roll_Number", Convert.ToInt32(HttpContext.Current.Session["year"]), condition);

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
                                new DataColumn("Exam"),             new DataColumn("Exam Fee"),
                                new DataColumn("Installment"),              new DataColumn("Total Paid"),//13
                                new DataColumn("Bus"),             new DataColumn("Bus Fee"),//15
                                new DataColumn("Dance"),             new DataColumn("Dance Fee"),//17
                                });
                DataView dvfilter = new DataView(dtadmission);
                DataTable dttr = new DataTable();
                DataTable dt = dvfilter.ToTable(true, "Code", "Name", "Roll No", "Std");
                decimal GrandPaid = 0;
                foreach (DataRow rows in dt.Rows)
                {
                    ii++;

                    decimal TuitionMonth = 0, ComputerMonth = 0, TermII = 0, Installment = 0, Duration = 0;
                    string ExamType = "", Exam1 = "", Exam2 = ""; string[] Exm12;

                    DataView dvstudentwise = new DataView();
                    if (ClassID != "0" && ClassID != "Select")
                        dvstudentwise = new DataView(dtadmission, " Code='" + Convert.ToString(rows["Code"]) + "' and Batch_Code='" + batchcode + "' and Class_name='" + ClassID + "' ", "Roll No", DataViewRowState.OriginalRows);
                    else
                        dvstudentwise = new DataView(dtadmission, " Code='" + Convert.ToString(rows["Code"]) + "'  ", "Roll No", DataViewRowState.OriginalRows);
                    DataRow row = dtmain.NewRow();

                    DataTable DtFeemaster = operation.GetTable4Command(string.Format(@"select distinct applicant_no,
(select ISNULL(SUM(No_month_fees),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) NoofMonthT,
(select ISNULL(SUM(Nofocompmonth),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) NoofMonthC,
(select ISNULL(SUM(term_fee_II),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) Termii,
(select ISNULL(SUM(installmentfee),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) Installment
from tblfeemaster where Acadmic_Year={0} and Applicant_No={1}", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(rows["Code"])));

                    if (DtFeemaster.Rows.Count > 0)
                    {
                        foreach (DataRow rows1 in DtFeemaster.Rows)
                        {
                            TuitionMonth = Convert.ToDecimal(rows1["NoofMonthT"]);
                            ComputerMonth = Convert.ToDecimal(rows1["NoofMonthC"]);
                            TermII = Convert.ToDecimal(rows1["Termii"]);
                            Installment = Convert.ToDecimal(rows1["Installment"]);
                            ExamType = operation.ExecuteScalar4Command(string.Format(@"SELECT distinct Stuff(
  (SELECT N', ' + Exams FROM tblfeemaster where Applicant_No={1} and Fee_Type=9 and 
isnull(convert(varchar,Exams),0)!='0' and ISNULL(IsBounced,0)=0 and Acadmic_Year={0} FOR XML PATH(''),TYPE)
  .value('text()[1]','nvarchar(max)'),1,2,N'') 'Exam'
 from tblfeemaster", 
                                 Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(rows["Code"])));

                            //string[] jhj = ExamType;
                        }
                    }
                    else
                    {
                        TuitionMonth = 0; ComputerMonth = 0; TermII = 0; Installment = 0; ExamType = "0";
                    }

                    row[6] = 0; row[8] = 0; row[11] = 0; row[12] = 0; row[13] = 0;
                    foreach (DataRow rr in dvstudentwise.ToTable().Rows)
                    {
                        row[0] = Convert.ToInt32(ii);
                        row[1] = rr["Code"]; row[2] = rr["Name"];
                        row[3] = rr["Roll No"]; row[4] = rr["Std"];
                        decimal TotalPaid = 0;

                        #region Tuition

                        Int32 MonthT = Convert.ToInt32(Convert.ToInt32(TuitionMonth) + Convert.ToInt32(rr["No_Month_Fees"]));
                        string monthdetail = "";
                        string c2 = Convert.ToString(operation.GetMMonth("1"));
                        string b2 = Convert.ToString(operation.GetMMonth(MonthT.ToString()));
                        if (c2 == b2)
                            monthdetail = Convert.ToString(c2);
                        else if (c2 != b2)
                            monthdetail = Convert.ToString(c2 + "-" + b2);
                        row[5] = monthdetail;
                        row[6] = MonthT * Convert.ToInt32(rr["month_fee"]);
                        TotalPaid += MonthT * Convert.ToInt32(rr["month_fee"]);
                        GrandPaid += MonthT * Convert.ToInt32(rr["month_fee"]);

                        #endregion

                        #region Term

                        decimal Term = Convert.ToDecimal(Convert.ToDecimal(rr["Term_Fee_II"]) + Convert.ToDecimal(TermII.ToString() == "" ? 0 : TermII));
                        row[9] = Convert.ToDecimal(Term);
                        TotalPaid += Convert.ToDecimal(Term);
                        GrandPaid += Convert.ToDecimal(Term);

                        #endregion

                        #region Exam

                        int Exax = 0, a = 0, b = 0;
                        string ExamA = Convert.ToString(row["Exam"]);
                        string[] Exm2 = ExamType.Split(',');
                        string[] Exm1 = ExamA.Split(',');
                        Exm12 = Exm2.Concat(Exm1).ToArray();
                        foreach (string pqr in Exm12)
                        {
                            if (pqr.Trim() == "1")
                                a = 1;
                            else if (pqr.Trim() == "2")
                                b = 2;
                        }
                        row[10] = Convert.ToString(a.ToString() == "1" && b.ToString() == "2" ? "Sem-I & Sem-II" : a.ToString() == "1" && b.ToString() != "2" ? "Sem-I" : a.ToString() != "1" && b.ToString() == "2" ? "Sem-II" : a.ToString() == "0" ? "--" : a.ToString());
                        row[11] = Convert.ToDecimal(a.ToString() == "1" && b.ToString() == "2" ? Convert.ToDecimal(Convert.ToDecimal(rr["ExamFee"]) * 2).ToString() : a.ToString() == "1" && b.ToString() != "2" ? Convert.ToDecimal(rr["ExamFee"]).ToString() : a.ToString() != "1" && b.ToString() == "2" ? Convert.ToDecimal(rr["ExamFee"]).ToString() : a.ToString() != "1" && b.ToString() != "2" ? "0" : a.ToString());
                        TotalPaid += Convert.ToDecimal(row[11]);
                        GrandPaid += Convert.ToDecimal(row[11]);

                        #endregion

                        #region Installment

                        row[12] = Convert.ToDecimal(Installment.ToString() == "" ? "0" : Installment.ToString());
                        TotalPaid += Convert.ToDecimal(Installment.ToString() == "" ? "0" : Installment.ToString());
                        GrandPaid += Convert.ToDecimal(Installment.ToString() == "" ? "0" : Installment.ToString());

                        #endregion

                        #region Computer

                        Int32 strmon2 = 0;
                        if (Convert.ToInt32(rr["Duration"]) != 0 && Convert.ToInt32(rr["Duration"]).ToString() != "")
                        {
                            Duration = (Convert.ToInt32(rr["noofcomputermonth"]) + Convert.ToInt32(ComputerMonth));

                            if (Convert.ToInt32(rr["Duration"]) == 1)
                                strmon2 = Convert.ToInt32(Duration);
                            else if (Convert.ToInt32(rr["Duration"]) == 2)
                                strmon2 = Convert.ToInt32(Duration) * 3;
                            else if (Convert.ToInt32(rr["Duration"]) == 3)
                                strmon2 = Convert.ToInt32(Duration) * 6;
                            else if (Convert.ToInt32(rr["Duration"]) == 4)
                                strmon2 = Convert.ToInt32(Duration) * 12;

                            string c1 = Convert.ToString(operation.GetMMonth("1"));
                            string b1 = Convert.ToString(operation.GetMMonth(strmon2.ToString()));

                            row[7] = Convert.ToString(c1 + "-" + b1);
                            row[8] = Convert.ToInt32(Duration) * Convert.ToDecimal(rr["ITLabfee"]);
                            TotalPaid += Convert.ToInt32(Duration) * Convert.ToDecimal(rr["ITLabfee"]);
                            GrandPaid += Convert.ToInt32(Duration) * Convert.ToDecimal(rr["ITLabfee"]);
                        }
                        #endregion

                        #region Bus

                        string BusMonth = "", Caste1 = "", Joindate1 = "";
                        Int32 count = 0, noofmonth1 = 0;

                        string GetBusdetails = operation.ExecuteScalar4Command(string.Format(@"if exists(select * from tblstudentregisterforbus
                            where acadmic_year={1} and applicant_type='{0}')begin select 2 end else begin select  0 end",
                            Convert.ToString(rr["code"]), Convert.ToInt32(HttpContext.Current.Session["year"])));

                        if (Convert.ToInt32(GetBusdetails) == 2)
                        {
                            DataTable dtBus = operation.GetTable4Command(string.Format(@"select distinct c.busfee,convert(varchar(12),c.created_on,103),
Dmonth=(select isnull(sum(no_month_fees),0) 'Dmonth' from tblfeemaster where fee_type=11 and isnull(isbounced,0)!=1 and applicant_no={0} and acadmic_year={1}),month(c.registrationdate) 'date'
from tblbusmaster a,tblfeemaster b,tblStudentRegisterforbus c 
where b.applicant_no=c.applicant_type and applicant_type='{0}' and isnull(isbounced,0)!=1 and c.acadmic_year={1} 
group by c.busfee,c.created_on,applicant_type,c.registrationdate,c.acadmic_year", Convert.ToString(rr["code"]), Convert.ToInt32(HttpContext.Current.Session["year"])));
                            noofmonth1 = Convert.ToInt32(dtBus.Rows[0]["Dmonth"]);

                            if (noofmonth1 > 0)
                            {
                                Int32 danc = Convert.ToInt32(dtBus.Rows[0]["date"]);
                                Int32 total = Convert.ToInt32(danc) + Convert.ToInt32(noofmonth1) - 1;

                                for (Int32 i = Convert.ToInt32(danc); i <= total; i++)
                                {
                                    if (Convert.ToInt32(total) > 12)
                                        count = i - 12;
                                    else
                                        count = i;
                                }
                                Joindate1 = Convert.ToString(operation.GetMonthDan(danc.ToString()));
                                string BusL = Convert.ToString(operation.GetMonthDan(count.ToString()));
                                if (Joindate1 == BusL)
                                    row[14] = Convert.ToString(Joindate1);
                                else
                                    row[14] = Convert.ToString(Joindate1 + "-" + BusL);
                                row[15] = Convert.ToInt32(noofmonth1) * Convert.ToDecimal(dtBus.Rows[0]["busfee"]);
                            }
                            else
                            {
                                row[14] = "--";
                                row[15] = 0;
                            }
                        }
                        else
                        {
                            row[14] = "--";
                            row[15] = 0;
                        }
                        GrandPaid += Convert.ToDecimal(row[15]);
                        TotalPaid += Convert.ToDecimal(row[15]);

                        #endregion

                        #region Dance

                        string Caste = "", Joindate = ""; Int32 a1 = 0, noofmonth = 0;
                        string GetDancedetails = operation.ExecuteScalar4Command(string.Format(@"if exists(select * from tblstudentregisterforbus
                            where acadmic_year={1} and applicant_type='{0}')begin select 2 end else begin select  0 end",
                            Convert.ToString(rr["code"]), Convert.ToInt32(HttpContext.Current.Session["year"])));

                        if (Convert.ToInt32(GetDancedetails) == 2)
                        {
                            DataTable dtDance = operation.GetTable4Command(string.Format(@"select distinct duration,a.dancefee,convert(varchar(12),c.created_on,103),
Dmonth=(select sum(isnull(no_month_fees,0)) 'Dmonth' from tblfeemaster where fee_type=10 and isnull(isbounced,0)!=1 and applicant_no={0} and 
acadmic_year={1}),month(c.registrationdate) 'date'from tbldancefeemaster a,tblfeemaster b,tblStudentRegisterforDance c 
where ltrim(rtrim(a.Code))=ltrim(rtrim(c.dancetype)) and b.applicant_no=c.applicant_type and isnull(isbounced,0)!=1 and applicant_type='{0}' and 
c.acadmic_year={1} group by duration,a.dancefee,c.created_on,c.registrationdate,applicant_type,c.acadmic_year",
                                   Convert.ToString(rr["code"]), Convert.ToInt32(HttpContext.Current.Session["year"])));
                            noofmonth = Convert.ToInt32(dtDance.Rows[0]["Dmonth"] == DBNull.Value ? 0 : dtDance.Rows[0]["Dmonth"] == "" ? 0 : dtDance.Rows[0]["Dmonth"]);
                            if (noofmonth > 0)
                            {
                                Int32 danc = Convert.ToInt32(dtDance.Rows[0]["date"]);

                                Int32 total = Convert.ToInt32(danc) + Convert.ToInt32(noofmonth) - 1;

                                for (Int32 i = Convert.ToInt32(danc); i <= total; i++)
                                {
                                    if (Convert.ToInt32(total) > 12)
                                        a = i - 12;
                                    else
                                        a = i;
                                }
                                Joindate = Convert.ToString(operation.GetMonthDan(danc.ToString()));
                                string DanceL = Convert.ToString(operation.GetMonthDan(a.ToString()));
                                if (Joindate == DanceL)
                                    row[16] = Joindate;
                                else
                                    row[16] = Convert.ToString(Joindate + "-" + DanceL);
                                row[17] = Convert.ToInt32(noofmonth) * Convert.ToDecimal(dtDance.Rows[0]["dancefee"]);
                            }
                            else
                            {
                                row[16] = "--";
                                row[17] = 0;
                            }
                        }
                        else
                        {
                            row[16] = "--";
                            row[17] = 0;
                        }
                        GrandPaid += Convert.ToDecimal(row[17]);
                        TotalPaid += Convert.ToDecimal(row[17]);

                        #endregion

                        row[13] = TotalPaid;
                    }
                    dtmain.Rows.Add(row);
                }
                decimal Monthfee = 0, Computerfee = 0, Installmentfee = 0, Termfee = 0, Examfee = 0,DanceFee=0,BusFee=0, Total = 0;
                foreach (DataRow row in dtmain.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    decimal StudentTotal = 0;

                    business.Name = Convert.ToString(row["Name"]);
                    business.RollNumber = Convert.ToInt32(row["Roll No"]);
                    business.StudentCode = Convert.ToString(row["Code"]);
                    business.strClass = Convert.ToString(row["Std"]);

                    business.Source = Convert.ToString(row["Tuition"]);
                    Monthfee += Convert.ToDecimal(row["Tuition Fee"]);
                    business.GrandMonth = Convert.ToDecimal(Monthfee);
                    Total += Convert.ToDecimal(row["Tuition Fee"]);
                    StudentTotal += Convert.ToDecimal(row["Tuition Fee"]);

                    business.Destination = Convert.ToString(row["Computer"]);
                    Computerfee += Convert.ToDecimal(row["Computer Fee"]);
                    business.GrandComputer = Convert.ToDecimal(Computerfee);
                    Total += Convert.ToDecimal(row["Computer Fee"]);
                    StudentTotal += Convert.ToDecimal(row["Computer Fee"]);

                    business.InstallmentFee = Convert.ToDecimal(row["Installment"]);
                    Installmentfee += Convert.ToDecimal(row["Installment"]);
                    business.GrandIDCard = Convert.ToDecimal(Installmentfee);
                    Total += Convert.ToDecimal(row["Installment"]);
                    StudentTotal += Convert.ToDecimal(row["Installment"]);

                    business.TermFee2 = Convert.ToDecimal(row["Term-II"]);
                    Termfee += Convert.ToDecimal(row["Term-II"]);
                    business.GrandTermII = Convert.ToDecimal(Termfee);
                    Total += Convert.ToDecimal(row["Term-II"]);
                    StudentTotal += Convert.ToDecimal(row["Term-II"]);

                    business.ExamType = Convert.ToString(row["Exam"]);
                    Examfee += Convert.ToDecimal(row["Exam Fee"]);
                    business.GrandExam = Convert.ToDecimal(Examfee);
                    Total += Convert.ToDecimal(row["Exam Fee"]);
                    StudentTotal += Convert.ToDecimal(row["Exam Fee"]);

                    business.uniform = Convert.ToString(row["Bus"]);
                    business.Busfee = Convert.ToDecimal(row["Bus Fee"] == "--" ? "0" : row["Bus Fee"] == "" ? "0" : row["Bus Fee"]);
                    BusFee += Convert.ToDecimal(row["Bus Fee"] == "--" ? "0" : row["Bus Fee"] == "" ? "0" : row["Bus Fee"]);
                    business.GrandBus = BusFee;
                    Total += Convert.ToDecimal(row["Bus Fee"] == "--" ? "0" : row["Bus Fee"] == "" ? "0" : row["Bus Fee"]);
                    StudentTotal += Convert.ToDecimal(row["Bus Fee"] == "--" ? "0" : row["Bus Fee"] == "" ? "0" : row["Bus Fee"]);

                    business.BookName = Convert.ToString(row["Dance"]);
                    business.DanceFee = Convert.ToDecimal(row["Dance Fee"]);
                    DanceFee += Convert.ToDecimal(row["Dance Fee"] == "--" ? "0" : row["Dance Fee"] == "" ? "0" : row["Dance Fee"]);
                    business.GrandDance = DanceFee;
                    Total += Convert.ToDecimal(row["Dance Fee"] == "--" ? "0" : row["Dance Fee"] == "" ? "0" : row["Dance Fee"]);
                    StudentTotal += Convert.ToDecimal(row["Dance Fee"] == "--" ? "0" : row["Dance Fee"] == "" ? "0" : row["Dance Fee"]);

                    business.GrandTotal = StudentTotal;
                    business.TotalFee = Convert.ToDecimal(Total);

                    ilist.Add(business);
                }
                HttpContext.Current.Session["dt"] = dtmain.DefaultView.ToTable(true, "Sr No", "Name", "Roll No", "Std", "Tuition", "Computer", "Term-II", "Exam", "Installment", "Bus", "Dance", "Total Paid", "Tuition Fee", "Computer Fee", "Exam Fee", "Bus Fee", "Dance Fee");
                //HttpContext.Current.Session["dt"] = dtmain.DefaultView.ToTable(true, "Sr No", "Name", "Roll No", "Std", "Tuition", "Tuition Fee", "Computer", "Computer Fee", "Term-II", "Exam", "Exam Fee", "Installment", "Total Paid");
            }
        }
        catch (Exception es)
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
            DataTable dtview1 = (DataTable)HttpContext.Current.Session["bus"];
            DataTable dtview2 = (DataTable)HttpContext.Current.Session["dance"];
            DataTable dtview3 = (DataTable)HttpContext.Current.Session["computer"];
            
            Reports_PaidfeeReport pr = new Reports_PaidfeeReport();
            if (feetype == "1")
                operation.CreatePaidfeeinhtml(dtview, "PaidFeesReport", "Paid Fees Report", 5, feetype);
            else if (feetype == "6")
                operation.CreatePaidfeeinhtml(dtview, "BookPaidfeeReport", "Book Paid Fee Report", 0, feetype);
            else if (feetype == "3")
                pr.CreatePaidfeeCompinhtml(dtview3, "ComputerPaidfeeReport", "Computer Paid Fee Report", 0, feetype);
            else if (feetype == "5")
                operation.CreatePaidfeeinhtml(dtview, "UniformPaidfeeReport", "Uniform Paid Fee Report", 0, feetype);

            else if (feetype == "7")
            {
                DataTable moti = (DataTable)HttpContext.Current.Session["Arvind"];
                pr.moti_html(moti, "MiscellaneousPaidfeeReport", "Miscellaneous Paid Fee Report", 0);
                //operation.CreatePaidfeeinhtml(dtview, "MiscellaneousPaidfeeReport", "Miscellaneous Paid Fee Report", 0, feetype);
            }
                

            else if (feetype == "14")
                operation.CreatePaidfeeinhtml(dtview, "OtherPaidfeeReport", "Other Paid Fee Report", 0, feetype);
            else if (feetype == "11")
                pr.Createbuspaidfeeinhtml(dtview1, "BusPaidfeeReport", "Bus Paid Fee Report", 0, feetype);
            else if (feetype == "10")
                pr.Createdancepaidfeeinhtml(dtview2, "DancePaidfeeReport", "Dance Paid Fee Report", 0, feetype);
           
            
        }
        catch (Exception ex)
        {

        }
    }
    public void moti_html(DataTable dt, string FileName, string HearderName, Int32 MinusColumn)
    {
        try
        {
            OperationClass operation = new OperationClass();
            StringBuilder sb = new StringBuilder();
            string startdate = (string)HttpContext.Current.Session["stdate"];
            string enddate = (string)HttpContext.Current.Session["endate"];
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            Int32 columncount = dt.Columns.Count - MinusColumn;
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;'> <TR>");
            if (dt.Rows.Count <= 65536)
            {
                sb.Append("<TD colspan='" + (dt.Columns.Count + 1) + "'>");

                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");

                sb.Append("<div align='center' style='width:100%; font-size:21px; font-weight:bold; font-family:book-antiqua;'>" + SchoolName + "</div>");
                sb.Append("<div align='center' style='width:100%; font-size:15px; font-weight:bold; font-family:book-antiqua;'>" + Address + "</div>");
                sb.Append("<div align='center' style='width:100%;font-weight:bold; font-family:book-antiqua; color:red'><font size='3px'>" + HearderName + " : " + startdate + " -" + enddate + "</font></div>");

                sb.Append("</td></TR><TR>");
                sb.Append("<Td align='center' style='font-weight:bold;'><B>Sr. No.</B></Td>");
                for (Int32 z = 0; z < columncount; z++)
                {

                    sb.Append("<Td align='center' style='font-weight:bold;'>");
                    sb.Append("<B>");

                    sb.Append(dt.Columns[z].ColumnName);
                    sb.Append("</B>");
                    sb.Append("</Td>");
                }
                sb.Append("</TR>");
                // Get DataTable Column's Row 
                int count = 1;
                decimal moti = 0;
                foreach (DataRow row in dt.Rows)
                {
                    //Write in new row 
                    sb.Append("<TR>");
                    sb.Append("<Td align='center'>" + count + "</td>");
                    for (int i = 0; i <= columncount - 1; i++)
                    {
                        
                        if(i==8)
                        {
                            sb.Append("<Td align='right'>");
                            sb.Append(row[i].ToString() == "" ? " " : row[i].ToString()); 
                        }
                        else
                        {
                            sb.Append("<Td align='left'>");
                            sb.Append(row[i].ToString() == "" ? " " : row[i].ToString()); 
                        }                      
                        if(i==8)
                        {
                            moti += Convert.ToDecimal(row[i] == "" ? " " : row[i]);
                        }
                        sb.Append("</Td>");


                    }
                    
                    count++;
                    sb.Append("</TR>");
                }
                sb.Append("<TR>");
                sb.Append("<Td style='text-align:right; font-weight:bold; ' colspan='9'>TOTAL</td>");
                sb.Append("<Td style=' text-align:right; font-weight:bold;'>" + moti + "</td>");
                sb.Append("</TR>");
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

    public void CreatePaidfeeCompinhtml(DataTable dt, string FileName, string HearderName, Int32 MinusColumn, string feetype)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11px; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            Int32 columncount = dt.Columns.Count - MinusColumn;
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11px;width:80%; font-family:Calibri; background:white;'> <TR>");
            if (dt.Rows.Count <= 65536)
            {
                sb.Append("<TD colspan='" + dt.Columns.Count + "'>");
                OperationClass operation = new OperationClass();
                string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                sb.Append("<div align='center' style='width:100%; font-size:15px; font-weight:bold; font-family:algerian;'>" + SchoolName + "</div>");
                sb.Append("<div align='center' style='width:100%; font-size:9.5px; font-weight:bold; font-family:calibri;'>" + Address + "</div>");
                sb.Append("<div align='center' style='width:100%;font-size:10.5px; font-weight:bold; font-family:calibri;'>" + HearderName + " :- " + DateTime.Today.ToString("MM/dd/yyyy") + "</div>");
                sb.Append("</td></TR><TR>");

                sb.Append("<td><b>Sr.No</b></td>");
                sb.Append("<td><b>Date</b></td>");
                sb.Append("<td><b>Standard/Div</b></td>");
                sb.Append("<td><b>Roll No.</b></td>");
                sb.Append("<td><b> Student Name</b></td>");
                sb.Append("<td><b>	Student Code</b></td>");
                sb.Append("<td><b>Receipt No</b></td>");
                sb.Append("<td align='right' ><b>Amount</b></td>");

                sb.Append("</TR>");
                int ss = 1;
                decimal Totalpaid = 0, Month = 0, Computer = 0, TermII = 0, Installment = 0, Exam = 0, Totalfee = 0, BusFee = 0, DanceFee = 0;
                decimal Additional = 0, Other = 0, Uniform = 0, Book = 0;

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if (Convert.ToString(dt.Rows[i]["iscancelled"]).ToLower() == "true")
                    {
                        sb.Append("<TR style='color:red;'>");
                    }
                    else
                    {
                        sb.Append("<TR>");
                    }
                    sb.Append("<TR>");
                    sb.Append("<Td align='left'>" + ss + "</Td>");
                    sb.Append("<Td align='left'>" + dt.Rows[i]["Date"] + "</Td>");
                    sb.Append("<Td align='left'>" + dt.Rows[i]["std"] + "</Td>");
                    sb.Append("<Td align='left'>" + dt.Rows[i]["roll_number"] + "</Td>");
                    if (Convert.ToString(dt.Rows[i]["iscancelled"]).ToLower() == "true")
                    {
                        sb.Append("<Td align='left' style='color:red;'>" + dt.Rows[i]["Name"] + " (Cancelled)</Td>");
                    }
                    else
                    {
                        sb.Append("<Td align='left'>" + dt.Rows[i]["Name"] + "</Td>");
                    }
                    sb.Append("<Td align='left'>" + dt.Rows[i]["Code"] + "</Td>");
                    sb.Append("<Td align='left'>" + dt.Rows[i]["Receipt No"] + "</Td>");
                    sb.Append("<Td align='right'>" + dt.Rows[i]["Total"] + "</Td>");
                    Totalfee += Convert.ToDecimal(dt.Rows[i]["Total"]);
                    sb.Append("</TR>");
                    ss++;
                }

                sb.Append("<TR>");
                sb.Append("<Td style='font-weight:bold;' colspan='7' align='center'>Total</Td>");
                sb.Append("<Td style='font-weight:bold;' align='right'>" + Convert.ToDecimal(Totalfee) + "</Td>");
                sb.Append("</TR>");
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
        catch (Exception m)
        {

        }
    }

    private void normalexcelfileSummaryReport(DataTable dt, string FileName, string HearderName)
    {
        try
        {
            // DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            //  DataTable dt = (DataTable)HttpContext.Current.Session["dt"];

            decimal Total = 0, Paid = 0, Discount = 0, Balance = 0, latefee = 0;

            if (dt.Rows.Count > 0)
            {
                HttpContext context = HttpContext.Current;
                context.Response.Clear();
                context.Response.ClearContent();
                context.Response.ClearHeaders();
                context.Response.Buffer = true;
                context.Response.ContentType = "application/vnd.ms-excel";
                context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                context.Response.AddHeader("content-disposition", "attachment;filename=Report_" + DateTime.Now + ".xls");
                context.Response.ContentEncoding = Encoding.UTF8;
                context.Response.Charset = "";
                context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
                context.Response.Write("<BR><BR><BR>");
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                context.Response.Write("<div align='center'  style='width:100%;font-weight:bold;  font-family:algerian;'><font size='14.0pt'>" + SchoolName.ToUpper() + "</font></div>");
                //  context.Response.Write("<div align='center'  style='width:100%;font-weight:bold'><font size='12.0pt'>" + Convert.ToString(Request.QueryString["Heading"]) + " for " + Convert.ToString(dt.Rows[0]["Standard"]) + " - " + DateTime.Today.ToString("dd/MM/yyyy") + "</font></div>");
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
                if (dt.Rows.Count <= 65536)
                {
                    int ColumnNo = dt.Columns.Count;
                    //if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                    //    ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
                    ////for (int i = 0; i < ColumnNo; i++)
                    //{
                    //    context.Response.Write("<Td>");
                    //    context.Response.Write("<B>");
                    //    context.Response.Write(dt.Columns[i].ColumnName.ToUpper());
                    //    context.Response.Write("</B>");
                    //    context.Response.Write("</Td>");
                    //}
                    context.Response.Write("<td><b>Sr.No</b></td>");
                    context.Response.Write("<td><b>Date</b></td>");
                    context.Response.Write("<td><b>Standard/Div</b></td>");
                    context.Response.Write("<td><b>Roll No.</b></td>");
                    context.Response.Write("<td><b> Student Name</b></td>");
                    context.Response.Write("<td><b>	Student Code</b></td>");
                    context.Response.Write("<td><b>Receipt No</b></td>");
                    context.Response.Write("<td align='right' ><b>Amount</b></td>");

                    context.Response.Write("</TR>");

                    int count = 1;
                    //foreach (DataRow row in dt.Rows)

                    for (int j = 0; j < dt.Rows.Count; j++)
                    {
                        if (Convert.ToString(dt.Rows[j]["iscancelled"]).ToLower() == "true")
                        {
                            context.Response.Write("<TR style='color:red;'>");
                        }
                        else
                        {
                            context.Response.Write("<TR>");
                        }
                        context.Response.Write("<Td> " + count + "</td>");

                        context.Response.Write("<td style='text-align:left;' class='righttopborder'>" + dt.Rows[j]["Date"].ToString() + "</td>");
                        context.Response.Write("<td style='text-align:left;' class='righttopborder'>" + dt.Rows[j]["std"].ToString() + "</td>");
                        context.Response.Write("<td style='text-align:left;' class='righttopborder'>" + dt.Rows[j]["roll_number"].ToString() + "</td>");
                        if (Convert.ToString(dt.Rows[j]["iscancelled"]).ToLower() == "true")
                        {
                            context.Response.Write("<td style='text-align:left;' class='righttopborder'>" + dt.Rows[j]["Name"].ToString() + " (Cancelled)</td>");
                        }
                        else
                        {
                            context.Response.Write("<td style='text-align:left;' class='righttopborder'>" + dt.Rows[j]["Name"].ToString() + "</td>");
                        }
                        context.Response.Write("<td style='text-align:left;' class='righttopborder'>" + dt.Rows[j]["Code"].ToString() + "</td>");
                        context.Response.Write("<td style='text-align:left;' class='righttopborder'>" + dt.Rows[j]["Receipt No"].ToString() + "</td>");
                        context.Response.Write("<td style='text-align:right;' class='righttopborder'>" + dt.Rows[j]["Total"].ToString() + "</td>");
                        
                        Total += Convert.ToDecimal(dt.Rows[j]["Total"].ToString());
                        
                        context.Response.Write("</TR>");
                        count++;
                    }
                }

                context.Response.Write("<TR>");
                context.Response.Write("<Td align='center' colspan='7'><b>Total</b></Td>");

                context.Response.Write("<Td align='right'><b>" + Total + "</b></Td>");
                context.Response.Write("</TR>");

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
    public static List<BusinessEntities> GetFeeDetailsOthers(string batchcode, string ClassID, string Division, string student, Int32 Isupdate, string Additionvalue, string startdate, string endatate)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition1 = "", condition = "", orderClause = "", AdditionalFeeTypeStr = "", additional = "",condition11="",
                addition = "", strResult = "", other = "";
            DataTable dtmain = new DataTable();
            DataTable dta = new DataTable();
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();
            HttpContext.Current.Session["stdate"] = startdate;
            HttpContext.Current.Session["endate"] = endatate;
            if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
                operation.AcadmicYear();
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
                if (batchcode.ToLower() != "yyy" )
                {
                    condition += " and a.batch_code in (select Batchcode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                    condition1 += " and a.batch_code in (select Batchcode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                }
                orderClause = " order by convert(varchar,a.created_on,103) asc";
            }

            if (ClassID != "" && ClassID != "0")
            {
                condition += " and a.class_id='" + ClassID + "'";
                condition1 += " and b.class_id='" + ClassID + "'";
            }

            if (Division != "" && Division != "0" && Division != "null" && Division != "Select")
            {
                condition += " and lower(a.division)='" + Division + "'";
                condition1 += " and lower(a.division)='" + Division + "'";
            }
            if (Additionvalue != "" && Additionvalue != "0"  && Additionvalue != "null" && Additionvalue.ToLower() != "select" && Additionvalue != "YYY")
            {
                if (Isupdate == 6)
                {
                    condition1 += " and h.id='" + Additionvalue + "'";
                    condition += " and h.id='" + Additionvalue + "'";
                }
                else if (Isupdate == 5)
                {
                    condition1 += " and a.Uniform_type like'" + Additionvalue + "%'";
                    condition += " and a.Uniform_type like'" + Additionvalue + "%'";
                }
                else
                {
                    
                    //condition += " and a.additional_type=" + Additionvalue + "";
                    //condition1 += " and a.additional_type=" + Additionvalue + "";
                }
            }
            if (Isupdate.ToString() != "")
            {
               
               
                    condition += " and fee_type=" + Isupdate;
               
            }

            if (startdate != "" && endatate == "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                condition = condition + " and  DATEDIFF(d,convert(varchar,a.Admission_Date,101),'" + startdate + "')=0";
                orderClause = " order by aconvert(varchar,a.Admission_Date,103) asc";
            }
            if (startdate != "" && endatate != "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                dateend = DateTime.ParseExact(endatate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                endatate = dateend.ToString("MM/dd/yyyy");
                condition += " and  DATEDIFF(d,convert(varchar,a.Created_On,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.Created_On,101),'" + endatate + "')>=0";
                condition1 += " and  DATEDIFF(d,convert(varchar,a.Created_On,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.Created_On,101),'" + endatate + "')>=0";

                condition11 =  " and  DATEDIFF(d,convert(varchar,a.Created_On,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.Created_On,101),'" + endatate + "')>=0";
                orderClause = " order by convert(varchar,a.Admission_Date,103) asc";
            }

            string sql = "";
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
            #region book

            if (Isupdate == 6)
            {
                sql = string.Format(@"select distinct * from 
(select distinct a.receipt_no 'Receipt No','1' tables,a.applicant_type code,a.gr_number gr_number,upper(surname)+' '+upper(name)+' '+upper(Father_Name) as 'Name',
a.book_fee book_fee,h.booktype,c.batchcode,d.class_name,a.roll_number,a.created_by,f.username,convert(varchar(12),a.created_on,103) 'Date',
a.division,a.noofbookset NoofBookSet, roman_keyword+'/'+a.division 'STD'
from tbladmissionfeemaster a,tblbatchmaster c, tblclassmaster d,tblusermaster f,tblBookTypeMaster h
where convert(varchar,a.batch_code) =convert(varchar,c.batchcode)  and a.class_name=d.class_name and f.userid=a.created_by and 
a.applicant_type!='NEW' and a.book_type!='0' and  h.id=a.book_type  
and a.acadmic_year={0} {2}
union all 
select distinct a.receipt_no 'Receipt No','2' tables,a.applicant_no code,a.gr_number gr_number,upper(f.surname)+' '+upper(f.name)+' '+upper(f.Father_Name) as 'Name',
a.receipt_amount book_fee,h.booktype,c.batchcode,d.class_name,a.roll_number,a.created_by,g.username,convert(varchar(12),a.created_on,103) 'Date',
a.division,a.No_Of_Set NoofBookSet, roman_keyword+'/'+a.division 'STD'
from tblfeemaster a,tblbatchmaster c, tblclassmaster d,tblstudentmaster f,tblBookTypeMaster h,
tblusermaster g where convert(varchar,a.batch_code) =convert(varchar,c.batchcode)  and a.applicant_no=f.student_code and a.class_id=d.class_name and 
g.userid=a.created_by and  h.id=a.book_type and isnull(isbounced,0)!=1  and a.acadmic_year={0} {1} {3}) temp
order by class_name,[Receipt No]", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, condition1, condition11);
            }
            #endregion

            #region Additional

            if (Isupdate == 7)
            {
                #region old
                //                sql = string.Format(@"select distinct ROW_NUMBER() OVER (ORDER BY Receipt_No) AS receipt_no,'1' tables,convert(varchar,Applicant_No) 'Code',
//upper(surname)+' '+upper(name)+' '+upper(Father_Name) as 'Name',Roman_Keyword+'/'+a.Division as 'Std',c.roll_number,c.gr_number gr_number,
//b.class_name ,Receipt_No 'Receipt No',isnull(Receipt_Amount,0) 'Total' ,isnull(No_month_fees,0) 'NoMonth',
//case when Fee_Type=7 then 'Miscellaneous' else '-' end 'Fee Type',fee_type feetype, roman_keyword+'/'+a.division 'STD',
//convert(varchar(12),a.created_on,103) 'Date',
//--case when ltrim(rtrim(Cheque_DD_No))='null' then 0 else isnull(Cheque_DD_No,0) end cno,
//case when ltrim(rtrim(Cheque_DD_No))='null' then CAST(Cheque_DD_No AS VARCHAR(50))  else CAST(0 AS VARCHAR(50)) end cno,
//convert(varchar(12),Cheque_date,103) cdate,isnull(Bank_Name,'') bank,isnull(Branch,'') Branch ,b.batchcode,a.created_by,
//d.username,a.additional_type,convert(varchar(12),a.created_on,103) 'CreatedDate'
//from tblfeemaster a,tblclassmaster b ,tblstudentmaster c,tblUserMaster d
//where a.class_id=b.class_name and isnull(isbounced,0)!=1 and applicant_no=student_code and d.userid=a.created_by 
//and a.division=b.division and a.acadmic_year=b.acadmic_year and a.acadmic_year={0}  {2}{1}
                //order by Date,receipt_no asc", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, condition1);
                #endregion
                sql = string.Format(@"select distinct convert(varchar,Applicant_No) as 'Student Code',
upper(surname)+' '+upper(name)+' '+upper(Father_Name) as 'Name',Roman_Keyword+'/'+a.Division as 'Standard/Div',c.roll_number,c.gr_number gr_number,
b.class_name ,Receipt_No 'Receipt No',isnull(Receipt_Amount,0) 'Amount' ,
case when Fee_Type=7 then 'Miscellaneous' else '-' end 'Fee Type',
convert(varchar(12),a.created_on,103) 'Date',
case when ltrim(rtrim(Cheque_DD_No))='null' then CAST(Cheque_DD_No AS VARCHAR(50))  else CAST(0 AS VARCHAR(50)) end cno,
convert(varchar(12),Cheque_date,103) cdate,isnull(Bank_Name,'') bank,isnull(Branch,'') Branch ,b.batchcode,a.created_by,
d.username,upper(dbo.fnfeename(a.additional_type)) as 'Miscellaneous Type',convert(varchar(12),a.created_on,103) 'CreatedDate',Self_Moblie_Number 'Contact Number',
case  when  paymentmode=2 then 'Cheque / '+Cheque_DD_No when  paymentmode=3  and Cheque_DD_No is not null then 'Online /'+Cheque_DD_No 
when  paymentmode=4 then 'DD /'+Cheque_DD_No  when  paymentmode=5 then 'UPI /'+Cheque_DD_No   
when paymentmode=3 and Cheque_DD_No  is null then 'Online'  
else 'Cash' end 'Payment Mode',a.paymentmode as paymode
from tblfeemaster a,tblclassmaster b ,tblstudentmaster c,tblUserMaster d
where a.class_id=b.class_name and isnull(isbounced,0)!=1 and applicant_no=student_code and d.userid=a.created_by 
and a.division=b.division and a.acadmic_year=b.acadmic_year and a.acadmic_year={0} and a.batch_code in ({3}) {1}

union all 

select distinct case when isnull(b.Applicant_No,0)=0 then 'NEW' else
convert(varchar,b.Applicant_No) end 'Student Code',
upper(surname)+' '+upper(name)+' '+upper(Father_Name) as 'Name','-' as 'Standard/Div',a.Roll_Number,'-' gr_number,
'-' Class_Name ,b.Receipt_No 'Receipt No',isnull(b.Receipt_Amount,0) 'Amount',
case when Fee_Type=7 then 'Miscellaneous' else '-' end 'Fee Type',
convert(varchar(12),a.Created_On,103) 'Date',
case when ltrim(rtrim(b.Cheque_DD_No))='null' then CAST(b.Cheque_DD_No AS VARCHAR(50))  else CAST(0 AS VARCHAR(50)) end cno,
convert(varchar(12),b.Cheque_date,103) cdate,isnull(b.Bank_Name,'') bank,isnull(b.Branch,'') Branch ,'-' 'batchcode',a.created_by,
c.username,upper(dbo.fnfeename(b.additional_type)) as 'Miscellaneous Type',convert(varchar(12),b.created_on,103) 'CreatedDate',contact 'Contact Number',
case  when  b.paymentmode=2 then 'Cheque / '+b.Cheque_DD_No when  b.paymentmode=3  and b.Cheque_DD_No is not null then 'Online /'+b.Cheque_DD_No 
when  b.paymentmode=4 then 'DD /'+b.Cheque_DD_No  when  b.paymentmode=5 then 'UPI /'+b.Cheque_DD_No   
when b.paymentmode=3 and b.Cheque_DD_No  is null then 'Online'  
else 'Cash' end 'Payment Mode',b.paymentmode as paymode
from tbladditionfee as  a left join tblfeemaster as b  on  a.Applicant_No=b.Applicant_No and a.acadmic_year=b.acadmic_year and a.Receipt_No=b.Receipt_No
left join tblUserMaster as c on b.created_by= c.userid where  b.acadmic_year={0}   and  
isnull(a.Applicant_No,0)=0 {2}

order by Date,receipt_no asc", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, condition1, BatchCodeList);
            }

            #endregion

            #region uniform
            else if (Isupdate == 5)
            {
                sql = string.Format(@"select distinct * from 
(select distinct a.receipt_no 'Receipt No',convert(varchar,a.uniform_type) uniform_type,a.uniform_fee,'1' tables,a.applicant_type code,upper(surname)+' '+upper(name)+' '+upper(Father_Name) as 'Name',
c.batchcode,d.class_name,a.roll_number,a.created_by,f.username,convert(varchar(12),a.created_on,103) 'Date',a.division,
convert(varchar,a.noofuniformset) noofuniformset, roman_keyword+'/'+a.division 'STD',a.size
from tbladmissionfeemaster a,tblbatchmaster c, tblclassmaster d,tblusermaster f
where a.uniform_type is not null and a.uniform_type!='0' and a.UNIFORM_type!='UNIFORM' 
 and convert(varchar,a.batch_code) =convert(varchar,c.batchcode)   and a.class_name=d.class_name and f.userid=a.created_by
and a.applicant_type!='NEW' and a.acadmic_year={0} {1} 
union all 
select distinct a.receipt_no 'Receipt No',convert(varchar,a.uniform_type) uniform_type,a.receipt_amount,'2' tables,a.applicant_no code,
upper(f.surname)+' '+upper(f.name)+' '+upper(f.Father_Name) as 'Name',c.batchcode,d.class_name,a.roll_number,a.created_by,
g.username,convert(varchar(12),a.created_on,103) 'Date',a.division,convert(varchar,a.No_Of_set) noofuniformset, roman_keyword+'/'+a.division 'STD',Uniform_size size
from tblfeemaster a,tblbatchmaster c,tblclassmaster d,tblstudentmaster f,tblusermaster g
where a.uniform_type is not null and a.uniform_type!='0' and lower(a.UNIFORM_type)!='select' 
 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code) =convert(varchar,c.batchcode) and a.applicant_no=f.student_code and a.class_id=d.class_name and 
g.userid=a.created_by and a.acadmic_year={0} {2}{3}  and fee_type=5) temp
order by Date,[Receipt No]", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1, condition11,condition);
            }
            #endregion

            #region Other

            if (Isupdate == 14)
            {
//                sql = string.Format(@"select distinct ROW_NUMBER() OVER (ORDER BY Receipt_No) AS Sr,convert(varchar,Applicant_No) 'Code','1' tables,
//upper(surname)+' '+upper(name)+' '+upper(Father_Name) as 'Name',b.batchcode,Roman_Keyword+'/'+a.Division as 'Std', c.roll_number,c.gr_number gr_number,b.class_name,
//Receipt_No 'Receipt No',isnull(Receipt_Amount,0) 'Total' ,case when Fee_Type=14 then 'OTHER' else '-' end 'Fee Type',
//fee_type feetype,convert(varchar(12),a.created_on,103) 'Date',case when ltrim(rtrim(Cheque_DD_No))='null' then 0 
//else isnull(Cheque_DD_No,0) end cno,convert(varchar(12),Cheque_date,103) cdate,isnull(Bank_Name,'') bank,isnull(Branch,'') Branch ,
//a.created_by,d.username,other_fee_type
//from tblfeemaster a,tblclassmaster b ,tblstudentmaster c,tblUserMaster d
//where a.class_id=b.class_name and applicant_no=student_code and d.userid=a.created_by  and a.acadmic_year={0} 
//and a.division=b.division and isnull(isbounced,0)!=1 and a.acadmic_year=b.acadmic_year and fee_type =14 {2}
//order by Date,Receipt_No asc", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, condition1);
                sql = string.Format(@"select distinct convert(varchar,Applicant_No) 'Code','1' tables,
upper(c.surname)+' '+upper(c.name)+' '+upper(c.Father_Name) as 'Name',b.batchcode,Roman_Keyword+'/'+a.Division as 'Std', c.roll_number,c.gr_number gr_number,b.class_name,
a.Receipt_No 'Receipt No',isnull(Receipt_Amount,0) 'Total' ,case when Fee_Type=14 then 'OTHER' else '-' end 'Fee Type',s.gender,
fee_type feetype,convert(varchar(12),a.created_on,103) 'Date',case when ltrim(rtrim(a.Cheque_DD_No))='null' then 0 
else isnull(a.Cheque_DD_No,0) end cno,convert(varchar(12),a.Cheque_date,103) cdate,isnull(a.Bank_Name,'') bank,isnull(a.Branch,'') Branch ,
a.created_by,d.username,other_fee_type
from tblfeemaster a,tblclassmaster b ,tbladmissionfeemaster c,tblUserMaster d,tblstudentmaster s
where a.class_id=b.class_name and c.Gr_number=s.Gr_number and convert(varchar,applicant_no)=applicant_type and d.userid=a.created_by  and a.acadmic_year={0} 
and a.acadmic_year=c.acadmic_year and isnull(c.iscancelled,0)=0 and a.division=b.division and isnull(a.isbounced,0)!=1 and a.acadmic_year=b.acadmic_year and fee_type =14 {1}{2}
order by s.gender,Date asc", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, condition1);
            }

            #endregion          

            DataTable dtadmission = operation.GetTable4Command(sql);
            
            if (dtadmission.Rows.Count > 0)
            {
                //decimal GrandPaidFee = 0, GrandAdmission = 0, GrandTuition = 0, GrandTermI = 0, GrandTermII = 0,
                //    GrandComputer = 0, GrandOther = 0, GrandAdditionalFee = 0;

                //dtmain.Columns.AddRange(new DataColumn[]
                //                {
                //                new DataColumn("Receipt No"),
                //                new DataColumn("Code"),         new DataColumn("Name"),
                //                new DataColumn("Batch"),   new DataColumn("STD"), //4      
                //                new DataColumn("RN"),      new DataColumn("Book"),  //6  
                //                new DataColumn("Book Fee"),      new DataColumn("Book_Set"),//8
                //                new DataColumn("Uniform"),new DataColumn("Size"),
                //                new DataColumn("Unfrm Fee"),new DataColumn("Unfrm_Set"),//12
                //                new DataColumn("Miscellaneous Type"),  new DataColumn("Miscellaneous Fee"),            
                //                new DataColumn("Othr Type") ,new DataColumn("Othr Fee"),//16
                //                new DataColumn("Date"),new DataColumn("UserName"),new DataColumn("Sr No"),
                //                });
                //DataView dvfilter = new DataView(dtadmission);

                //DataTable dt = dvfilter.ToTable(true, "Receipt No", "code", "roll_number", "class_name", "tables");
                //int ss = 1;
                //foreach (DataRow rows in dt.Rows)
//                {
//                    DataView dvstudentwise = new DataView();
//                    string unifrm = "",unitype="",type1="";
//                    if (ClassID != "0" && ClassID != "Select")
//                        dvstudentwise = new DataView(dtadmission, " code='" + Convert.ToString(rows["code"]) + "' and [Receipt No]='" + Convert.ToString(rows["Receipt No"]) + "' and batchcode='" + batchcode + "' and class_name='" + ClassID + "'", "", DataViewRowState.OriginalRows);
//                    else
//                        dvstudentwise = new DataView(dtadmission, " code='" + Convert.ToString(rows["code"]) + "'", "roll_number", DataViewRowState.OriginalRows);

//                    DataRow row = dtmain.NewRow();
//                    row[0] = ""; row[1] = ""; row[2] = ""; row[3] = ""; row[4] = ""; row[5] = "";
//                    row[6] = ""; row[7] = "0"; row[8] = "0"; row[9] = ""; row[10] = ""; row[11] = "0"; row[12] = "0";
//                    row[13] = ""; row[14] = "0"; row[15] = ""; row[16] = "0"; row[17] = ""; row[18] = "";
//                    additional = ""; strResult = ""; other = "";
//                    #region
//                    foreach (DataRow rr in dvstudentwise.ToTable().Rows)
//                    {
//                        row[0] = rr["Receipt No"];
//                        row[1] = rr["code"]; row[2] = rr["Name"];
//                        row[3] = rr["batchcode"]; row[4] = rr["STD"];
//                        row[5] = rr["roll_number"]; row[17] = rr["Date"]; row[18] = rr["username"]; row[19] = ss++;
//                        if (Isupdate == 6)
//                        {
//                            row[6] = rr["booktype"]; row[7] = rr["book_fee"]; row[8] = rr["NoofBookSet"];
//                        }
//                        if (Isupdate == 5)
//                        {
//                            unifrm = Convert.ToString(Additionvalue);
//                            string[] type = unifrm.Split(',');
//                            for (int s = 0; s < type.Length; s++)
//                            {
//                                unitype = operation.ExecuteScalar4Command(string.Format(@"select distinct Type from tblUniformTypeMaster where ID={0} and acadmic_year={1}",
//                                    type[s], Convert.ToInt32(HttpContext.Current.Session["year"])));
//                                if (type1 != "")
//                                    type1 = type1 + "," + unitype;
//                                else
//                                    type1 = unitype;
//                            }
//                                row[9] = type1; row[10] = rr["size"]; row[11] = rr["uniform_fee"]; row[12] = rr["noofuniformset"];
//                        }
//                        if (Isupdate == 7)
//                        {
//                            addition = operation.ExecuteScalar4Command(string.Format(@"select distinct additional_fee_type from tbladditionfee where applicant_no='{0}' and 
//                        acadmic_year={1} and Receipt_no={2}", Convert.ToString(rr["code"]), Convert.ToInt32(HttpContext.Current.Session["Year"]),
//                           Convert.ToInt32(rr["Receipt No"])));

//                            string[] id = addition.Split(',');

//                            for (int j = 0; j < id.Length; j++)
//                            {
//                                if (id[j] != "0" && id[j] != "")
//                                {
////                                    strResult = operation.ExecuteScalar4Command(string.Format(@"select distinct additional_type
////from tbladditionaltypemaster a,tbladditionalfeemaster b where a.Additional_Type='{0}' and acadmic_year={1}  and a.id=b.additional_type_id ", Convert.ToInt32(id[j]), Convert.ToInt32(HttpContext.Current.Session["year"])));
//                                    strResult = operation.ExecuteScalar4Command(string.Format(@"  select distinct a.additional_type
//from tbladditionaltypemaster a,tbladditionfee b where a.Additional_Type='{0}' and b.acadmic_year={1}  and a.additional_type collate Latin1_General_CI_AI=b.Additional_Fee_Type ", Convert.ToString(id[j]), Convert.ToInt32(HttpContext.Current.Session["year"])));
//                                }
//                                if (additional != "" )
//                                {
//                                    if (addition == strResult)
//                                    {
//                                        additional = strResult;
//                                        row[13] = additional;
//                                    }
//                                    else
//                                    {
//                                        additional = additional + "," + strResult;
//                                        row[13] = additional;
//                                    }                                    
//                                }
//                                else
//                                {
//                                    additional = strResult;
//                                    row[13] = additional;
//                                }
//                            }
//                            row[14] = rr["Total"];
//                        }
                        #region
//                        if (Isupdate == 14)
//                        {
//                            addition = operation.ExecuteScalar4Command(string.Format(@"select distinct other_fee_type from tblotherfee where applicant_no='{0}' and 
//                            acadmic_year={1} and receipt_no={2}", Convert.ToString(rr["Code"]), Convert.ToInt32(HttpContext.Current.Session["Year"]),
//                           Convert.ToInt32(row["Rcpt No"])));
//                            string[] id = addition.Split(',');

//                            for (int j = 0; j < id.Length; j++)
//                            {
//                                if (id[j] != "0")
//                                {
//                                    strResult = operation.ExecuteScalar4Command(string.Format(@"select distinct other_type
//from tblothertypemaster a,tblotherfeemaster b where a.id={0} and b.acadmic_year={1}  and a.id=b.other_type_id ", Convert.ToInt32(id[j]), Convert.ToInt32(HttpContext.Current.Session["year"])));
//                                }
//                                if (other != "")
//                                {
//                                    other = other + "," + strResult;
//                                    row[15] = other;
//                                }
//                                else
//                                {
//                                    other = strResult;
//                                    row[15] = other;
//                                }
//                            }
//                            row[16] = rr["Total"];
//                        }
//                    }
                        #endregion
                //    #endregion
                    //dtmain.Rows.Add(row);
            //    }
                #region bookdata
                //if (Isupdate == 6)//book
                //{
                //    foreach (DataRow row in dtmain.Rows)
                //    {
                //        BusinessEntities bussiness = new BusinessEntities();
                //        bussiness.ReceiptNo = Convert.ToInt32(row["Rcpt No"]);
                //        bussiness.RollNumber = Convert.ToInt32(row["RN"]);
                //        bussiness.StudentCode = Convert.ToString(row["Code"]);
                //        bussiness.Name = Convert.ToString(row["Name"]);
                //        bussiness.strClass = Convert.ToString(row["STD"]);
                //        bussiness.UserName = Convert.ToString(row["username"]);
                //        bussiness.CreatedDate = Convert.ToString(row["Date"]);

                //        bussiness.BookFee = Convert.ToString(row["Book Fee"]);
                //        GrandPaidFee += Convert.ToDecimal(row["Book Fee"]);
                //        bussiness.NoofBookset = Convert.ToDecimal(row["Book_Set"]);
                //        bussiness.GrandTotalPaidFee = GrandPaidFee;
                //        bussiness.BookType = Convert.ToString(row["Book"]);
                //        ilist.Add(bussiness);
                //    }
                //}
                #endregion

                #region uniformdata
                //else if (Isupdate == 5)//uniform
                //{
                //    foreach (DataRow row in dtmain.Rows)
                //    {
                //        BusinessEntities bussiness = new BusinessEntities();

                //        bussiness.ReceiptNo = Convert.ToInt32(row["Rcpt No"]);

                //        bussiness.RollNumber = Convert.ToInt32(row["RN"]);
                //        bussiness.StudentCode = Convert.ToString(row["Code"]);
                //        bussiness.Name = Convert.ToString(row["Name"]);
                //        bussiness.strClass = Convert.ToString(row["STD"]);
                //        bussiness.UserName = Convert.ToString(row["username"]);
                //        bussiness.CreatedDate = Convert.ToString(row["Date"]);

                //        bussiness.Source = Convert.ToString(row["Unfrm_Set"]);
                //        bussiness.UniformTypeStr = Convert.ToString(row["Uniform"]);
                //        bussiness.size = Convert.ToString(row["Size"]);
                //        bussiness.UniformFee = Convert.ToDecimal(row["Unfrm Fee"]);
                //        GrandPaidFee += Convert.ToDecimal(row["Unfrm Fee"]);
                //        bussiness.PaidFee = GrandPaidFee;
                //        ilist.Add(bussiness);
                //    }
                //}
                #endregion

                #region Additional 
                decimal GrandAdditionalFee = 0;
               
                if (Isupdate == 7)
                    {
                        DataView dvfilter = new DataView(dtadmission);
                        DataTable moti = dvfilter.ToTable(true, "Date", "Receipt No", "Name", "Student Code", "Standard/Div", "Contact Number", "Miscellaneous Type", "Payment Mode","Amount");
                        HttpContext.Current.Session["Arvind"] = moti;
                        foreach (DataRow row in moti.Rows)
                         {
                              BusinessEntities bussiness = new BusinessEntities();
                              bussiness.CreatedDate = Convert.ToString(row["Date"]);
                              bussiness.ReceiptNo = Convert.ToInt32(row["Receipt No"]);
                              bussiness.Name = Convert.ToString(row["Name"]);
                              bussiness.StudentCode = Convert.ToString(row["Student Code"]);
                              bussiness.Handicap_Des = Convert.ToString(row["Contact Number"]);
                              bussiness.PNRStatus = Convert.ToString(row["Standard/Div"]);
                              bussiness.AdditionalFeeTypeStr = Convert.ToString(row["Miscellaneous Type"]);
                              bussiness.strClass = Convert.ToString(row["Payment Mode"]);                                                                                       
                              bussiness.AdditionalFee = Convert.ToDecimal(row["Amount"]);
                              GrandAdditionalFee += Convert.ToDecimal(row["Amount"]);
                              bussiness.GrandAdditionalFee = GrandAdditionalFee;
                              ilist.Add(bussiness);
                        }
                }

                #endregion

                #region Other

                //if (Isupdate == 14)
                //{
                //    foreach (DataRow row in dtmain.Rows)
                //    {
                //        BusinessEntities bussiness = new BusinessEntities();

                //        bussiness.ReceiptNo = Convert.ToInt32(row["Rcpt No"]);
                //        bussiness.RollNumber = Convert.ToInt32(row["RN"]);
                //        bussiness.StudentCode = Convert.ToString(row["Code"]);
                //        bussiness.Name = Convert.ToString(row["Name"]);
                //        bussiness.strClass = Convert.ToString(row["STD"]);
                //        bussiness.UserName = Convert.ToString(row["username"]);
                //        bussiness.CreatedDate = Convert.ToString(row["Date"]);
                //        bussiness.AdditionalFeeTypeStr = Convert.ToString(row["Othr Type"]);
                //        bussiness.AdditionalFee = Convert.ToDecimal(row["Othr Fee"]);
                //        GrandAdditionalFee += Convert.ToDecimal(row["Othr Fee"]);
                //        bussiness.GrandAdditionalFee = GrandAdditionalFee;

                //        ilist.Add(bussiness);
                //    }
                //}
                #endregion

                //if (Isupdate == 5)
                //{
                //    dta = dtmain.DefaultView.ToTable(true, "Sr No", "Rcpt No", "Name", "RN", "STD", "Date", "Uniform", "Size", "Unfrm_Set", "Unfrm Fee");
                //}
                //if (Isupdate == 6)
                //{
                //    dta = dtmain.DefaultView.ToTable(true, "Sr No", "Rcpt No", "Name", "RN", "STD", "Date", "Book", "Book_Set", "Book Fee");
                //}
                if (Isupdate == 7)
                {
                    DataView dvfilter = new DataView(dtadmission);
                    DataTable moti = dvfilter.ToTable(true, "Date", "Receipt No", "Name", "Student Code", "Contact Number", "Miscellaneous Type", "Payment Mode", "Amount");
                   // dta = dtmain.DefaultView.ToTable(true, "Sr No", "Receipt No", "Name", "RN", "STD", "Date", "Miscellaneous Type", "Miscellaneous Fee");
                }
                //if (Isupdate == 14)
                //{
                //    dta = dtmain.DefaultView.ToTable(true, "Sr No", "Rcpt No", "Name", "RN", "STD", "Date", "Othr Type", "Othr Fee");
                //}
                HttpContext.Current.Session["dt"] = dta;
            }

        }
        catch (Exception es)
        {

        }
        return ilist;
    }
    [WebMethod]
    public static List<BusinessEntities> GetBusFeeDetails(string batchcode, string ClassID, string Division, string student, Int32 Isupdate, string startdate, string endatate)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass op = new OperationClass();
        DataTable dt = new DataTable();
        DataTable dtman = new DataTable();
        DataTable dtmain = new DataTable();
        DataTable dta = new DataTable();
        DateTime datestart = new DateTime();
        DateTime dateend = new DateTime();
        string sql = "", condition = "", orderClause = "", condition1 = "";
        decimal total = 0;
        try
        {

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
            if (Isupdate.ToString() != "")
            {
                condition1 += " and fee_type=" + Isupdate;
            }


            if (startdate != "" && endatate != "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                dateend = DateTime.ParseExact(endatate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                endatate = dateend.ToString("MM/dd/yyyy");
                condition1 = " and  DATEDIFF(d,convert(varchar,a.Created_On,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.Created_On,101),'" + endatate + "')>=0";

                condition1 = " and  DATEDIFF(d,convert(varchar,a.Created_On,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.Created_On,101),'" + endatate + "')>=0";
                orderClause = " order by convert(varchar,a.Admission_Date,103) asc";
            }
            sql = string.Format(@"select  distinct convert(varchar,Applicant_No) 'Code',rank() OVER (ORDER BY c.roll_number) 'Sr.No',
upper(surname)+' '+upper(name)+' '+upper(Father_Name) as 'Name',b.batchcode,Roman_Keyword+'/'+a.Division as 'Std', 
c.roll_number,c.gr_number gr_number,b.class_name,e.source,e.destination,
Receipt_No 'Receipt No',isnull(Receipt_Amount,0) 'Total' ,
case when Fee_Type=11 then 'BUS' else '-' end 'Fee Type',
fee_type feetype,convert(varchar(12),a.created_on,103) 'Date',case when ltrim(rtrim(Cheque_DD_No))='null' then 0 
else isnull(Cheque_DD_No,0) end cno,convert(varchar(12),Cheque_date,103) cdate,isnull(Bank_Name,'') bank,
isnull(Branch,'') Branch,
a.created_by,d.username
from tblfeemaster a,tblclassmaster b ,tblstudentmaster c,tblUserMaster d,tblStudentRegisterforbus e, tblbusmaster f
where a.class_id=b.class_name and applicant_no=student_code and d.userid=a.created_by  and f.acadmic_year={0} and 

 a.division=b.division and isnull(isbounced,0)!=1 and a.acadmic_year=b.acadmic_year and e.acadmic_year=f.acadmic_year and fee_type =11  and 
a.applicant_no=e.applicant_Type
{2}
order by Date,Receipt_No asc", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, condition1);
            dt = op.GetTable4Command(sql);

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    BusinessEntities bs = new BusinessEntities();
                    bs.StudentCode = Convert.ToString(dr["Code"]);
                    bs.Name = Convert.ToString(dr["Name"]);
                    bs.BatchCode = Convert.ToString(dr["batchcode"]);
                    bs.BatchCode1 = Convert.ToString(dr["Std"]);
                    bs.RollNumber = Convert.ToInt32(dr["roll_number"]);
                    bs.Classname = Convert.ToString(dr["class_name"]);
                    bs.Source = Convert.ToString(dr["source"]);
                    bs.Destination = Convert.ToString(dr["destination"]);
                    bs.Busfee = Convert.ToInt32(dr["Total"]);
                    bs.Date = Convert.ToString(dr["Date"]);
                    total += Convert.ToInt32(dr["Total"]);
                    bs.GrandTotal = total;
                    ilist.Add(bs);
                }
            }
            dtman = dt.DefaultView.ToTable(true, "Sr.No", "Code", "Date", "Name", "Std", "roll_number", "source", "destination", "Total");
            HttpContext.Current.Session["bus"] = dtman;
        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }
    public void Createbuspaidfeeinhtml(DataTable dt, string FileName, string HeaderName, Int32 MinusColumn, string feetype)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            OperationClass operation = new OperationClass();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11px; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
            decimal busfee = 0, totalbussfee = 0;
            Int32 columncount = dt.Columns.Count - MinusColumn;
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11px;width:100%; font-family:Calibri; background:white;'> <TR>");
            if (dt.Rows.Count <= 65536)
            {
                sb.Append("<TD colspan='" + dt.Columns.Count + 1 + "'>");

                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                sb.Append("<div align='center' style='width:100%; font-size:15px; font-weight:bold; font-family:algerian;'>" + SchoolName + "</div>");
                sb.Append("<div align='center' style='width:100%; font-size:9px; font-weight:bold; font-family:calibri;'>" + Address + "</div>");
                sb.Append("<div align='center' style='width:100%;font-weight:bold;font-size:10px; font-family:calibri;'>" + HeaderName + ":-" + DateTime.Today.ToString("dd/MM/yyyy") + "</div>");

                sb.Append("</td></TR><TR>");
                //for (Int32 z = 0; z < columncount; z++)
                //{

                //    sb.Append("<Td align='center'>");
                //    sb.Append("<B>");
                //    sb.Append(dt.Columns[z].ColumnName);
                //    sb.Append("</B>");
                //    sb.Append("</Td>");

                //}
                sb.Append("<Td align='center'><B>Sr.No</B></Td>");
                sb.Append("<Td align='center'><B>Student Code</B></Td>");
                sb.Append("<Td align='center'><B>Date</B></Td>");
                sb.Append("<Td align='center'><B>Name</B></Td>");
                sb.Append("<Td align='center'><B>Standard</B></Td>");
                sb.Append("<Td align='center'><B>Roll Number</B></Td>");
                sb.Append("<Td align='center'><B>Source</B></Td>");
                sb.Append("<Td align='center'><B>Destination</B></Td>");
                sb.Append("<Td align='right'><B>Bus Fees</B></Td>");                                
                sb.Append("</TR>");

                foreach (DataRow row in dt.Rows)
                {
                    sb.Append("<TR>");
                    sb.Append("<Td align='center'><b>" + row["Sr.No"] + "</b>");
                    sb.Append("<Td align='center'><b>" + row["Code"] + "</b>");
                    sb.Append("<Td align='center'><b>" + row["Date"] + "</b>");
                    sb.Append("<Td align='center'><b>" + row["Name"] + "</b>");
                    sb.Append("<Td align='center'><b>" + row["Std"] + "</b>");
                    sb.Append("<Td align='center'><b>" + row["roll_number"] + "</b>");
                    sb.Append("<Td align='center'><b>" + row["source"] + "</b>");
                    sb.Append("<Td align='center'><b>" + row["destination"] + "</b>");
                    busfee += Convert.ToDecimal(Convert.ToString(row["Total"]) == "" ? "0.00" : row["Total"]);
                    sb.Append("<Td align='right'><b>" + busfee + "</b>");
                    //for (int i = 0; i < columncount; i++)
                    //{                       
                    //        if (i == 0)
                    //            sb.Append("<Td align='center'><b>" + dt.Columns[i].ColumnName + "</b>");
                    //        else if (i == 1)
                    //            sb.Append("<Td align='center'><b>" + dt.Columns[i].ColumnName + "</b>");
                    //        else if (i == 2)
                    //            sb.Append("<Td align='center'><b>" + dt.Columns[i].ColumnName + "</b>");
                    //        if (i == 3)
                    //            sb.Append("<Td align='center'><b>" + dt.Columns[i].ColumnName + "</b>");
                    //        else if (i == 4)
                    //            sb.Append("<Td align='center'><b>" + dt.Columns[i].ColumnName + "</b>");
                    //        else if (i == 5)
                    //            sb.Append("<Td align='center'><b>" + dt.Columns[i].ColumnName + "</b>");
                    //        else if (i == 6)
                    //            sb.Append("<Td align='center'><b>" + dt.Columns[i].ColumnName + "</b>");
                    //        else if (i == 7)
                    //            sb.Append("<Td align='center'><b>" + dt.Columns[i].ColumnName + "</b>");
                    //        else if (i == 8)
                    //        {
                    //            busfee += Convert.ToDecimal(Convert.ToString(row[i]) == "" ? "0.00" : row[i]);
                    //            sb.Append("<Td align='right'>");
                    //        }



                    //        sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());

                    //        sb.Append("</Td>");



                    //    }
                    
                    sb.Append("</TR>");
                }
            }
            totalbussfee = busfee;
            sb.Append("<TR>");
            sb.Append("<Td align='center' colspan='8'><b>Total</b></Td>");
            sb.Append("<Td align='right'><b>" + totalbussfee+ "</b></Td>");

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
        catch (Exception ex)
        {
        }
    }
    [WebMethod]
    public static List<BusinessEntities> GetDanceFeeDetails(string batchcode, string ClassID, string Division, string student, Int32 Isupdate, string Additionvalue, string startdate, string endatate)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass op=new OperationClass ();
        decimal total = 0;
        string str = "", condition = "", condition1 = "", orderClause = "";
        DataTable dt = new DataTable();
        DataTable dt1 = new DataTable();
        DataTable dtmain = new DataTable();
        DataTable dta = new DataTable();
        DateTime datestart = new DateTime();
        DateTime dateend = new DateTime();
        try
        {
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
            if (Isupdate.ToString() != "")
            {
                //condition1 += " and fee_type=" + Isupdate;
            }

            if (startdate != "" && endatate != "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                dateend = DateTime.ParseExact(endatate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                endatate = dateend.ToString("MM/dd/yyyy");
                condition1 = " and  DATEDIFF(d,convert(varchar,a.Created_On,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.Created_On,101),'" + endatate + "')>=0";

                
            }

            if (Additionvalue != "YYY")
            {
                condition1 += "and f.code='" + Additionvalue + "'";
            }



            str = string.Format(@" select  distinct convert(varchar,Applicant_No) 'Code',rank() OVER (ORDER BY c.roll_number) 'Sr.No',
upper(surname)+' '+upper(name)+' '+upper(Father_Name) as 'Name',b.batchcode,Roman_Keyword+'/'+a.Division as 'Std', 
c.roll_number,c.gr_number gr_number,b.class_name,f.code,f.Dance_type,
Receipt_No 'Receipt No',isnull(Receipt_Amount,0) 'Total' ,
case when Fee_Type=10 then 'DANCE' else '-' end 'Fee Type',
fee_type feetype,convert(varchar(12),a.created_on,103) 'Date',case when ltrim(rtrim(Cheque_DD_No))='null' then 0 
else isnull(Cheque_DD_No,0) end cno,convert(varchar(12),Cheque_date,103) cdate,isnull(Bank_Name,'') bank,
isnull(Branch,'') Branch ,
a.created_by,d.username
from tblfeemaster a,tblclassmaster b ,tblstudentmaster c,tblUserMaster d,tblStudentRegisterforDance e, tbldancefeemaster f
where a.class_id=b.class_name and applicant_no=student_code and d.userid=a.created_by  and f.acadmic_year={0} and 

 a.division=b.division and isnull(isbounced,0)!=1 and a.acadmic_year=b.acadmic_year and e.acadmic_year=f.acadmic_year
   and 
a.applicant_no=e.applicant_Type {2}
order by Date,Receipt_No asc", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, condition1);
            dt = op.GetTable4Command(str);
            dt1 = dt.DefaultView.ToTable(true, "Sr.No", "Code", "Date", "Name", "Std", "roll_number", "Dance_type", "Total");
            HttpContext.Current.Session["dance"] = dt1;
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    BusinessEntities bs = new BusinessEntities();
                    bs.StudentCode = Convert.ToString(dr["Code"]);
                    bs.Name = Convert.ToString(dr["Name"]);
                    bs.BatchCode1 = Convert.ToString(dr["Std"]);
                    bs.RollNumber = Convert.ToInt32(dr["roll_number"]);
                    bs.DanceType = Convert.ToString(dr["Dance_type"]);
                    bs.Date = Convert.ToString(dr["Date"]);
                    bs.dancefee = Convert.ToDecimal(dr["Total"]);
                    total += Convert.ToDecimal(dr["Total"]);
                    bs.GrandTotal = total;
                    ilist.Add(bs);
                }
            
            
            }
        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }
    public void Createdancepaidfeeinhtml(DataTable dt, string FileName, string HeardeName, Int32 MinusColumn, string feetype)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            OperationClass operation = new OperationClass();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11px; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
            decimal dancefee = 0, totaldancefee = 0;
            Int32 columncount = dt.Columns.Count - MinusColumn;
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11px;width:100%; font-family:Calibri; background:white;'> <TR>");
            if (dt.Rows.Count <= 65536)
            {
                sb.Append("<TD colspan='" + dt.Columns.Count + "'>");

                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                sb.Append("<div align='center' style='width:100%; font-size:15px; font-weight:bold; font-family:algerian;'>" + SchoolName + "</div>");
                sb.Append("<div align='center' style='width:100%; font-size:9px; font-weight:bold; font-family:calibri;'>" + Address + "</div>");
                sb.Append("<div align='center' style='width:100%;font-weight:bold;font-size:10px; font-family:calibri;'>" + HeardeName + ":-" + DateTime.Today.ToString("dd/MM/yyyy") + "</div>");

                sb.Append("</td></TR><TR>");
                //for (Int32 z = 0; z < columncount; z++)
                //{

                //    sb.Append("<Td align='center'>");
                //    sb.Append("<B>");
                //    sb.Append(dt.Columns[z].ColumnName);
                //    sb.Append("</B>");
                //    sb.Append("</Td>");

                //}
                sb.Append("<Td align='center'><B>Sr.No</B></Td>");
                sb.Append("<Td align='center'><B>Student Code</B></Td>");
                sb.Append("<Td align='center'><B>Date</B></Td>");
                sb.Append("<Td align='center'><B>Name</B></Td>");
                sb.Append("<Td align='center'><B>Standard</B></Td>");
                sb.Append("<Td align='center'><B>Roll Number</B></Td>");                
                sb.Append("<Td align='center'><B>Dance Type</B></Td>");
                sb.Append("<Td align='right'><B>Dance Fees</B></Td>");                                
                sb.Append("</TR>");              
                foreach (DataRow row in dt.Rows)
                {
                    sb.Append("<TR>");
                    sb.Append("<TR>");
                    sb.Append("<Td align='center'><b>" + row["Sr.No"] + "</b>");
                    sb.Append("<Td align='center'><b>" + row["Code"] + "</b>");
                    sb.Append("<Td align='center'><b>" + row["Date"] + "</b>");
                    sb.Append("<Td align='center'><b>" + row["Name"] + "</b>");
                    sb.Append("<Td align='center'><b>" + row["Std"] + "</b>");
                    sb.Append("<Td align='center'><b>" + row["roll_number"] + "</b>");
                    sb.Append("<Td align='center'><b>" + row["Dance_type"] + "</b>");                    
                    dancefee += Convert.ToDecimal(Convert.ToString(row["Total"]) == "" ? "0.00" : row["Total"]);
                    sb.Append("<Td align='right'><b>" + dancefee + "</b>");
                    //for (int i = 0; i <= columncount - 1; i++)
                    //{

                    //    if (i == 0)
                    //        sb.Append("<Td align='center'>");
                    //    else if (i == 1)
                    //        sb.Append("<Td align='center'>");
                    //    else if (i == 2)
                    //        sb.Append("<Td align='center'>");
                    //    if (i == 3)
                    //        sb.Append("<Td align='center'>");
                    //    else if (i == 4)
                    //        sb.Append("<Td align='center'>");
                    //    else if (i == 5)
                    //    {
                    //        dancefee += Convert.ToDecimal(Convert.ToString(row[i]) == "" ? "0.00" : row[i]);
                    //        sb.Append("<Td align='center'>");
                    //    }
                      



                    //    sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());

                    //    sb.Append("</Td>");



                    //}
                    sb.Append("</TR>");
                }
            }
            totaldancefee = dancefee;
            sb.Append("<TR>");
            sb.Append("<Td align='center' colspan='7'><b>Total</b></Td>");
            sb.Append("<Td align='right'><b>" + totaldancefee + "</b></Td>");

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
        catch (Exception ex)
        {

        }
    }
    [WebMethod]
    public static List<BusinessEntities> additiontype(int type)
    {
        string result = "";
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        DataTable dt = new DataTable();
        try
        {
            if (type == 7)
            {
                dt = operation.GetTable4Command(string.Format(@"select ID,Additional_Type from tbladditionaltypemaster where acadmic_year={0} ORDER BY ID asc", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            }
            else if (type == 14)
            {
                dt = operation.GetTable4Command(string.Format(@"select ID,other_type as Additional_Type from tblothertypemaster ", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            }
            else if (type == 6)
            {
                dt = operation.GetTable4Command(string.Format(@"select category_id ID,booktype as Additional_Type from tblbooktypemaster where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            }
            else if (type == 5)
            {
                dt = operation.GetTable4Command(string.Format(@"select ID,type as Additional_Type from tbluniformtypemaster where acadmic_year={0} ", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            }
            else if (type == 10)
            {
                dt = operation.GetTable4Command(string.Format(@"select code as ID, dance_type as Additional_Type from tbldancefeemaster where acadmic_year={0} ", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            }
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    BusinessEntities buss = new BusinessEntities();
                    buss.ID = Convert.ToInt32(dr["ID"]);
                    buss.AdditionalFeeTypeStr = Convert.ToString(dr["Additional_Type"]);

                    ilist.Add(buss);
                }
            }
        }
        catch (Exception ex)
        {

        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetComputerFeeDetails(string batchcode, string ClassID, string Division, string student, Int32 Isupdate, string startdate, string endatate)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass op = new OperationClass();
        DataTable dt = new DataTable();
        DataTable dtman = new DataTable();
        DataTable dtmain = new DataTable();
        DataTable dta = new DataTable();
        DataTable data = new DataTable();   // new add
        DateTime datestart = new DateTime();
        DateTime dateend = new DateTime();
        string Month = "";  // new add
        string sql = "", condition = "", orderClause = "", condition1 = "";
        decimal total = 0;
        try
        {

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
            if (Isupdate.ToString() != "")
            {
                condition1 += " and fee_type=" + Isupdate;

            }


            if (startdate != "" && endatate != "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                dateend = DateTime.ParseExact(endatate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                endatate = dateend.ToString("MM/dd/yyyy");
                condition1 += " and  DATEDIFF(d,convert(varchar,a.Created_On,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.Created_On,101),'" + endatate + "')>=0";

                // condition1 += " and  DATEDIFF(d,convert(varchar,a.Created_On,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.Created_On,101),'" + endatate + "')>=0";
                orderClause = " order by convert(varchar,a.Admission_Date,103) asc";
            }
            sql = string.Format(@"select  distinct convert(varchar,Applicant_No) 'Code', a.ID,
upper(d.surname)+' '+upper(d.name)+' '+upper(d.Father_Name) as 'Name',b.batchcode,Roman_Keyword+'/'+a.Division as 'Std', 
a.roll_number,c.gr_number gr_number,b.class_name,a.Division,
a.Receipt_No 'Receipt No',isnull(Receipt_Amount,0) 'Total' ,
case when Fee_Type=3 then 'Computer' else '-' end 'Fee Type',  a.Nofocompmonth,
fee_type feetype,convert(varchar(12),a.created_on,103) 'Date', case when a.Cheque_DD_No!='' then +a.Cheque_DD_No when a.Cheque_DD_No='0' then 'Cash' when a.Cheque_DD_No='' then 'Cash' end mode,convert(varchar(12),a.Cheque_date,103) cdate,isnull(a.Bank_Name,'') bank,
isnull(a.Branch,'') Branch , isnull(d.iscancelled,0) iscancelled
from tblfeemaster a,tblclassmaster b ,tblstudentmaster c , tbladmissionfeemaster d
where a.class_id=b.class_name and applicant_no=student_code and Receipt_Amount!=0 and a.acadmic_year=d.acadmic_year and convert(varchar,applicant_no)=d.applicant_type and 
 a.division=b.division and isnull(a.isbounced,0)!=1 and a.acadmic_year=b.acadmic_year and fee_type =3 {2} and a.acadmic_year={0}
  order by b.batchcode,b.class_name, a.Division,a.roll_number ", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, condition1);

          //  order by Date,Receipt_No asc",
            dt = op.GetTable4Command(sql);

            if (dt.Rows.Count > 0)
            {
                // ***  MOnth ***

                dt.Columns.AddRange(new DataColumn[]{
                new DataColumn("Month"),
                });
                DataRow row1 = dt.NewRow();
                foreach (DataRow dr in dt.Rows)
                {
                    if (Convert.ToString(dr["Fee Type"]) == "Computer")
                    {
                        string previousmonth = op.ExecuteScalar4Command(string.Format(@"select isnull(Nofocompmonth,0) from tbladmissionfeemaster where applicant_type='{0}' and acadmic_year={1}", Convert.ToInt32(dr["Code"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
                        string NoofMonth_fee = op.ExecuteScalar4Command(string.Format(@"select sum(Nofocompmonth) from  tblfeemaster where applicant_no={0} and fee_type=3 and acadmic_year={1} and id<{2}", Convert.ToInt32(dr["Code"]), Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dr["ID"])));
                        Int32 NMonth = Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);

                        Int32 PMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + NMonth;
                        Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dr["Nofocompmonth"]) == "" ? "0" : Convert.ToString(dr["Nofocompmonth"]));

                        if (intMonth <= 6)
                        {
                            Month = op.GetMonth(PMonth + 6);
                            if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["Nofocompmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["Nofocompmonth"]))) - 1)) != PMonth + 6)
                                Month = Month + "-" + op.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dr["Nofocompmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["Nofocompmonth"]))) - 1);
                        }
                        else
                        {
                            intMonth = PMonth + 6;
                            if (intMonth <= 6)
                            {
                                Month = op.GetMonth(PMonth + 6);
                                if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["Nofocompmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["Nofocompmonth"]))) - 1)) != PMonth + 6)
                                    Month = Month + "-" + op.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dr["Nofocompmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["Nofocompmonth"]))) - 1);
                            }
                            else
                            {
                                if (intMonth > 12)
                                    Month = op.GetMonth(intMonth - 12);
                                else
                                    Month = op.GetMonth(intMonth);
                                int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dr["Nofocompmonth"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["Nofocompmonth"])));
                                for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                                {
                                    if (i == (MonthNew + intMonth) - 1)
                                    {
                                        if (i > 12)
                                            Month = Month + "-" + op.GetMonth(i - 12);
                                        else
                                            Month = Month + "-" + op.GetMonth(i);

                                    }
                                }
                            }
                        }

                    }
                    if (Month.Length == 6)
                        Month = Month.Remove(0, 1);

                    dr["Month"] = Month;
                    Month = "";
                }

                // ***  MOnth ***



                foreach (DataRow dr in dt.Rows)
                {
                    BusinessEntities bs = new BusinessEntities();
                    string terms = "";
                    // DateTime dt1 = DateTime.ParseExact(Convert.ToString(dr["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                    // string s = dt1.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);


                    bs.BranchName = Convert.ToString(dr["iscancelled"]);
                    bs.StudentCode = Convert.ToString(dr["Code"]);
                    bs.Name = Convert.ToString(dr["Name"]);
                    //---bs.BatchCode = Convert.ToString(dr["batchcode"]);
                  //  bs.BatchCode1 = Convert.ToString(dr["batchcode"]);
                     bs.BatchCode1 = Convert.ToString(dr["Std"]);
                    bs.ReceiptNo = Convert.ToInt32(dr["Receipt No"]);
                    bs.RollNumber = Convert.ToInt32(dr["roll_number"]);
                    bs.Classname = Convert.ToString(dr["class_name"]);
                    bs.ParentName = Convert.ToString(dr["mode"]);
                    bs.StuAge = Convert.ToInt32(dr["Total"]);
                    bs.Date = Convert.ToString(dr["Date"]);
                    // bs.Noof_month_set = Convert.ToString(dr["Nofocompmonth"]);  // Added
                    bs.Mother_Office_Address = Convert.ToString(dr["Month"] == DBNull.Value ? "" : dr["Month"]);  // Added
                    total += Convert.ToInt32(dr["Total"]);
                    bs.GrandTotal = total;
                    ilist.Add(bs);
                }
                dtman = dt.DefaultView.ToTable(true, "Name", "Receipt No", "std", "roll_number", "Code", "Date", "Month", "mode", "Total", "iscancelled");  //9
            }
            // dtman = dt.DefaultView.ToTable(true, "Name", "Receipt No", "std", "roll_number", "Code", "Date", "cno", "Total");  //8

            HttpContext.Current.Session["computer"] = dtman;

            //data = dt.DefaultView.ToTable(true, "Student Code", "Name", "Roll No", "Std", "Receipt No", "Fee Type", "Date", "payment", "Term Fee I", "Term Fee II", "Month", "Amount", "Batch_Code");
            //HttpContext.Current.Session["dt"] = data;

        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }

}