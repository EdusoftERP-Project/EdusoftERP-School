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
using System.Text;
using System.IO;
using System.Globalization;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html;
using iTextSharp.text.html.simpleparser;
public partial class ParentsLogin_Pendingfeedetails : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["StudentCode"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}
        //if (Session["Acadmicyear"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}
        //HttpContext.Current.Session["StudentCode"] = Session["StudentCode"];
        HttpContext.Current.Session["Transationid"] = null;
        HttpContext.Current.Session["idddd"] = null;
        HttpContext.Current.Session["pageno1"] = null;
        HttpContext.Current.Session["date"] = null;
        HttpContext.Current.Session["sucessss"] = null;
        HttpContext.Current.Session["phonemsg"] = null;
         HttpContext.Current.Session["txtmonthfee"] = null;
         HttpContext.Current.Session["txttermfee"] = null;
         HttpContext.Current.Session["txtexamfee"] = null;
         HttpContext.Current.Session["txtinstallment"] = null;
         HttpContext.Current.Session["strResult"] = null;
         HttpContext.Current.Session["startmonth"] =null;
         HttpContext.Current.Session["NO"] = null;
         HttpContext.Current.Session["txtbusfee"] = null;
         HttpContext.Current.Session["txtsource"] = null;
         HttpContext.Current.Session["Hidden1"] = null;
         HttpContext.Current.Session["Hidden2"] = null;
         HttpContext.Current.Session["Hidden3"] = null;
         HttpContext.Current.Session["Hidden4"] = null;
         HttpContext.Current.Session["txtdestination"] = null;

         HttpContext.Current.Session["txtactualmonth"] = null;
         HttpContext.Current.Session["txtdancefee"] = null;
         HttpContext.Current.Session["txtpreviouscom"] = null;
         HttpContext.Current.Session["txtnoofmonth"] = null;
         HttpContext.Current.Session["ddldancetype"] = null;

         HttpContext.Current.Session["txtpreviouscom"] = null;

         HttpContext.Current.Session["txttotalfee"] = null;
         HttpContext.Current.Session["txtnetfee"] = null;
         HttpContext.Current.Session["txtpaidfee"] = null;

        HttpContext.Current.Session["myValue"] = "0";

        HttpContext.Current.Session["computermonth"] = null;
        HttpContext.Current.Session["tuimonth"] = null;
        HttpContext.Current.Session["Exam"] = null;
        HttpContext.Current.Session["termf1"] = null;
        HttpContext.Current.Session["termf2"] = null;

     
        HttpContext.Current.Session["hiddenmonth"] = null;
        HttpContext.Current.Session["computermonth"] = null;
        HttpCookie motiCookie = Request.Cookies["myCookie"];
        if (motiCookie == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
        }
        else
        {
            string motiName = motiCookie["Studentname"].ToString();
            string AC = motiCookie["AC"].ToString();

            string moticode = motiCookie["StudentCode"].ToString();
            string moticlass = motiCookie["class"].ToString();
            string motibatch = motiCookie["batch"].ToString();
            string Year = motiCookie["Year"].ToString();
            string Sname = motiCookie["Sname"].ToString();
            string trust = motiCookie["trust"].ToString();

            //Yes userId is found. Mission accomplished.
            HttpContext.Current.Session["Studentname"] = motiName;
            HttpContext.Current.Session["acadmicyear"] = AC;

            HttpContext.Current.Session["StudentCode"] = moticode;
            HttpContext.Current.Session["class"] = moticlass;
            HttpContext.Current.Session["batch"] = motibatch;
            HttpContext.Current.Session["Year"] = Year;
            HttpContext.Current.Session["Sname"] = Sname;
            HttpContext.Current.Session["trust"] = trust;
        }

    }
    [WebMethod]
    public static List<BusinessEntities> PendingFeeDetails()
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        DataTable dtmain = new DataTable(); DataTable dtmains = new DataTable();
        DataTable dtadmission = new DataTable();
        DataTable dtBus = new DataTable(); DataTable dtDance = new DataTable();
        try
        {
            string studentCode = Convert.ToString(HttpContext.Current.Session["StudentCode"]);
            string ReceiptNo = Convert.ToString(HttpContext.Current.Session["Receipt_No"]);
            string AcadmicCode = Convert.ToString(HttpContext.Current.Session["Year"]);
            int ii = 0, zx = 12, zb = 0, busm = 0, DropMonth = 5;
            string condition = "", sqlstatement = "";
            sqlstatement = string.Format(@"select distinct Applicant_type Code,UPPER(a.Surname+' '+a.Name+' '+a.Father_Name) Name,a.Division,a.Roll_Number 'Roll No',
Batch_Code,a.Term_Fee_I,a.Class_name,isnull(Fee_Paid,0)-(ISNULL(uniform_fee,0)+(ISNULL(Book_fee,0)*isnull(noofbookset,0))) Fee_Paid,isnull(a.Net_Fee,0)-(ISNULL(uniform_fee,0)+(ISNULL(Book_fee,0)*isnull(noofbookset,0))) Net_Fee,a.Term_Fee_II,a.Exam,a.noofcomputermonth ,a.No_Month_Fees,Isdiscount,b.Noofcomputermonth Duration,
TrustDiscount,ISNULL(b.month_fee,0) month_fee,ISNULL(b.ITLabfee,0) ITLabfee,ISNULL(b.Bookfee,0) ExamFee,ISNULL(b.Total_Fee,0) Total_Fee,b.Term_FeeI,b.Term_FeeII,
ISNULL(a.Discount_Fee,0) Discount_Fee,Roman_Keyword+'/'+a.Division Std
from tbladmissionfeemaster a,tblbatchmaster b ,tblclassmaster c  
where a.Acadmic_Year=b.Acadmic_Year and a.Acadmic_Year=c.Acadmic_year and lower(Applicant_type)!='new' and a.Class_name=b.Batch_for and 
a.Class_name=c.Class_Name and a.Acadmic_Year={0} and applicant_type='{1}'
order by a.Batch_Code,a.Class_name,a.Roll_Number", AcadmicCode, studentCode);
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
                                new DataColumn("IsDiscount"),new DataColumn("Term-I"),
                                });
                DataView dvfilter = new DataView(dtadmission);
                DataTable dttr = new DataTable();
                DataTable dt = dvfilter.ToTable(true, "Code", "Name", "Roll No", "Std");

                foreach (DataRow rows in dt.Rows)
                {
                    ii++;
                    decimal Tuitionrowfe = 0, Computerrowfe = 0, Dancerowfe = 0, Busrowfe = 0, Examrowfe = 0, Termrowfe = 0, Installrowfe = 0, Termrowfe11 = 0, Termrowfe22 = 0,
                        TotalTuition = 0, TotalComputer = 0, TotalTerm = 0, TotalInstallmnt = 0, TotalExam = 0;
                    Int32 Tuitionrowmn = 0, Computerrowmn = 0, Dancerowmn = 0, Busrowmn = 0, RegBus = 0, RegDance = 0, counts = 0;
                    string Tuitionrowty = "", Computerrowty = "", Dancerowty = "", Busrowty = "", Examrowty = "";


                    decimal TuitionMonth = 0, ComputerMonth = 0, TermII = 0, TermI = 0, Installment = 0, Duration = 0;
                    string ExamType = ""; string[] Exm12;

                    Int32 CalMonth = 0;

                    DataView dvstudentwise = new DataView(dtadmission, " Code='" + Convert.ToString(rows["Code"]) + "'  ", "Roll No", DataViewRowState.OriginalRows);
                    DataRow row = dtmain.NewRow();
                    dtDance = operation.GetTable4Command(string.Format(@"select distinct duration,a.dancefee,convert(varchar(12),c.created_on,103),
                            month(c.registrationdate) 'date' ,isnull((select sum(isnull(no_month_fees,0)) from tblfeemaster 
                            where fee_type=10 and applicant_no={0} and isnull(isbounced,0)!=1 and acadmic_year={1}),0) noofmonth
                            from tbldancefeemaster a,tblStudentRegisterforDance c where ltrim(rtrim(a.Code))=ltrim(rtrim(c.dancetype))  
                            and applicant_type='{0}' and c.acadmic_year={1} group by duration,a.dancefee,c.created_on,registrationdate",
                                         studentCode, AcadmicCode));

                    dtBus = operation.GetTable4Command(string.Format(@"select distinct c.busfee,convert(varchar(12),c.created_on,103),
                                    Dmonth=(select isnull(sum(no_month_fees),0) 'Dmonth' from tblfeemaster where fee_type=11 and isnull(isbounced,0)!=1 and applicant_no={0} and 
                                    acadmic_year={1}),month(c.ServiceStart) 'date'from tblbusdetailsinfo a,tblStudentRegisterforbus c 
                                    where applicant_type='{0}' and c.acadmic_year={1} group by c.busfee,c.created_on,applicant_type,ServiceStart,
                                    c.acadmic_year", studentCode, AcadmicCode));

                    if (dtDance.Rows.Count > 0)
                        RegDance = Convert.ToInt32(dtDance.Rows[0]["date"]);
                    if (dtBus.Rows.Count > 0)
                        RegBus = Convert.ToInt32(dtBus.Rows[0]["date"]);

                    DataTable DtFeemaster = operation.GetTable4Command(string.Format(@"select distinct applicant_no,
(select ISNULL(SUM(No_month_fees),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) NoofMonthT,
(select ISNULL(SUM(Nofocompmonth),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=3  and ISNULL(IsBounced,0)=0) NoofMonthC,
(select ISNULL(SUM(term_fee_I),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) Termi,
(select ISNULL(SUM(term_fee_II),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) Termii,
(select ISNULL(SUM(installmentfee),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) Installment
from tblfeemaster where Acadmic_Year={0} and Applicant_No={1}", AcadmicCode, studentCode));


                    DataTable feemaster = operation.GetTable4Command(string.Format(@"select distinct applicant_no,
(select ISNULL(SUM(No_month_fees),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) NoofMonthTfees,
(select ISNULL(SUM(Nofocompmonth),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=3  and ISNULL(IsBounced,0)=0) NoofMonthCfees
from tblfeemaster where Acadmic_Year={0} and Applicant_No={1}", AcadmicCode, studentCode));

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
                    else if (RegBus == 2 && RegDance == 1)
                        zb = 9;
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
                            TermI = Convert.ToDecimal(rows1["Termi"]);
                            Installment = Convert.ToDecimal(rows1["Installment"]);
                            ExamType = operation.ExecuteScalar4Command(string.Format(@"select distinct Exams from tblfeemaster where Applicant_No={1} and Fee_Type=9 and 
isnull(convert(varchar,Exams),0)!='0' and ISNULL(IsBounced,0)=0 and Acadmic_Year={0}",
                                  AcadmicCode, studentCode));
                        }
                    }
                    else
                    {
                        TuitionMonth = 0; ComputerMonth = 0; TermII = 0; Installment = 0; ExamType = "0";
                    }

                    row[6] = 0; row[8] = 0; row[11] = 0; row[12] = 0; row[13] = 0; row[14] = 0; row[15] = 0; row[16] = 0; row[17] = 0; row[20] = 0; row[21] = 0; row[22] = 0;
                    foreach (DataRow rr in dvstudentwise.ToTable().Rows)
                    {
                        decimal GrandPending = 0;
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
                                decimal total1 = Convert.ToDecimal(Convert.ToDecimal(rr["Total_Fee"]) - Convert.ToDecimal(rr["ITLabfee"]));
                                // decimal total1 = Convert.ToDecimal(Convert.ToDecimal(rr["ITLabfee"]));
                                decimal total11 = Convert.ToDecimal(Convert.ToDecimal(rr["Fee_Paid"]));
                                //TotalTuition = Convert.ToDecimal(total1 - total11);

                                TotalTuition = Convert.ToDecimal(Tuitionrowfe);

                                // GrandPending += Tuitionrowfe;
                                GrandPending += TotalTuition;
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
                                string b1 = Convert.ToString(operation.GetMMonth(a11.ToString()));
                                string c1 = Convert.ToString(operation.GetMonthDan(DropMonth.ToString()));
                                Computerrowty = Convert.ToString(b1 + "-" + c1) + " | " + strmon2;
                                Computerrowfe = Convert.ToDecimal(Convert.ToInt32(strmon2) * Convert.ToDecimal(rr["ITLabfee"]));
                                GrandPending += Computerrowfe;
                                Computerrowmn = compmonth1;
                            }
                        }

                        #endregion

                        #region TermII

                        decimal Term1 = Convert.ToDecimal(Convert.ToDecimal(rr["Term_Fee_I"]) == 0 ? TermI : Convert.ToDecimal(rr["Term_Fee_I"]));
                        decimal term2 = Convert.ToDecimal(Convert.ToDecimal(rr["Term_Fee_II"]) == 0 ? TermII : Convert.ToDecimal(rr["Term_Fee_II"]));
                        //   if (Term1 != 0)
                        //  {
                        decimal Term11 = Convert.ToDecimal(Convert.ToDecimal(rr["Term_Fee_I"]) + Convert.ToDecimal(TermI.ToString() == "" ? 0 : TermI));
                        Termrowfe11 = Convert.ToDecimal(Term11.ToString() == "" ? "0" : Term11.ToString() == null ? "0" : Term11.ToString());
                        if (Termrowfe11 != 0)
                        {
                            Termrowfe11 = 0;
                        }
                        else
                        {
                            Termrowfe11 = Convert.ToDecimal(Convert.ToDecimal(rr["Term_FeeI"]) - Convert.ToDecimal(TermII.ToString() == "" ? 0 : TermII));
                        }

                        GrandPending += Convert.ToDecimal(Termrowfe11.ToString() == "" ? "0" : Termrowfe11.ToString());
                        // }
                        //  else 
                        // {
                        decimal Term22 = Convert.ToDecimal(Convert.ToDecimal(Convert.ToDecimal(rr["Term_Fee_II"]) + Convert.ToDecimal(TermII.ToString() == "" ? 0 : TermII)));
                        Termrowfe22 = Convert.ToDecimal(Term22.ToString() == "" ? "0" : Term22.ToString() == null ? "0" : Term22.ToString());
                        if (Termrowfe22 != 0)
                        {
                            Termrowfe22 = 0;
                        }
                        else
                        {
                            Termrowfe22 = Convert.ToDecimal(Convert.ToDecimal(rr["Term_FeeII"]) - Convert.ToDecimal(TermII.ToString() == "" ? 0 : TermII));
                        }
                        GrandPending += Convert.ToDecimal(Termrowfe22.ToString() == "" ? "0" : Termrowfe22.ToString());
                        //  }

                        //decimal Term = Convert.ToDecimal(Convert.ToDecimal(rr["Term_FeeII"]) -  Convert.ToDecimal(TermII.ToString() == "" ? 0 : TermII));
                        //Termrowfe = Convert.ToDecimal(Term.ToString() == "" ? "0" : Term.ToString() == null ? "0" : Term.ToString());

                        //  GrandPending += Convert.ToDecimal(Termrowfe.ToString() == "" ? "0" : Termrowfe.ToString());

                        #endregion

                        #region Installment

                        decimal discountamt = 0;
                        if (Convert.ToDecimal(rr["TrustDiscount"]) == 2)
                            discountamt = (Convert.ToDecimal(rr["Discount_Fee"]) / 100) * Convert.ToDecimal(rr["Total_Fee"]);
                        else if (Convert.ToDecimal(rr["TrustDiscount"]) == 1)
                            discountamt = Convert.ToDecimal(rr["Discount_Fee"]);

                        Installrowfe = Convert.ToDecimal(rr["Net_Fee"]) - Convert.ToDecimal(Convert.ToDecimal(rr["Fee_Paid"]) + Convert.ToDecimal(discountamt) + Convert.ToDecimal(Installment));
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
                            Convert.ToString(rr["code"]), Convert.ToInt32(HttpContext.Current.Session["year"])));

                        if (Convert.ToInt32(GetBusdetails) == 2)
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
                                    Busrowty = Convert.ToString(b + "-" + c) + " | " + Busrowmn;
                            }
                            GrandPending += Busrowfe;
                        }

                        #endregion

                        #region Dance

                        //                        string GetDancedetails = operation.ExecuteScalar4Command(string.Format(@"if exists(select * from tblStudentRegisterforDance
                        //                            where acadmic_year={1} and applicant_type='{0}')begin select 2 end else begin select  0 end",
                        //                            Convert.ToString(rr["code"]), Convert.ToInt32(HttpContext.Current.Session["year"])));

                        //                        if (Convert.ToInt32(GetDancedetails) == 2)
                        //                        {
                        //                            Dancerowmn = Convert.ToInt32(dtDance.Rows[0]["duration"] == "" ? "0" : dtDance.Rows[0]["duration"] == null ? "0" : dtDance.Rows[0]["duration"]) - Convert.ToInt32(dtDance.Rows[0]["noofmonth"].ToString() == "" ? "0" : dtDance.Rows[0]["noofmonth"].ToString());
                        //                            string paidmonth = Convert.ToString(dtDance.Rows[0]["noofmonth"].ToString() == "" ? "0" : dtDance.Rows[0]["noofmonth"].ToString());
                        //                            Int32 danc = Convert.ToInt32(dtDance.Rows[0]["date"]) + Convert.ToInt32(paidmonth);
                        //                            Int32 danc1 = Convert.ToInt32(dtDance.Rows[0]["duration"]);

                        //                            Int32 total = Convert.ToInt32(danc) + Convert.ToInt32(danc1) - Convert.ToInt32(paidmonth);
                        //                            if (Dancerowmn != 0)
                        //                            {
                        //                                if (Convert.ToInt32(danc) > 12)
                        //                                    danc = Convert.ToInt32(danc) - 12;
                        //                                for (Int32 i = danc; i < total; i++)
                        //                                {
                        //                                    if (i > 12)
                        //                                        a = i - 12;
                        //                                    else
                        //                                        a = i;
                        //                                }
                        //                                string getmonth = Convert.ToString(operation.GetMonthDan(danc.ToString()));
                        //                                string getmonth1 = Convert.ToString(operation.GetMonthDan(a.ToString()));
                        //                                if (getmonth == getmonth1)
                        //                                    Dancerowty = Convert.ToString(getmonth) + " | " + Dancerowmn;
                        //                                else
                        //                                    Dancerowty = Convert.ToString(getmonth + "-" + Convert.ToString(getmonth1)) + " | " + Dancerowmn;
                        //                                Dancerowfe = Convert.ToDecimal(dtDance.Rows[0]["dancefee"]) * Convert.ToInt32(Dancerowmn == null ? 0 : Dancerowmn);
                        //                            }
                        //                            GrandPending += Dancerowfe;
                        //                        }
                        #endregion

                        if (Tuitionrowmn < zx || Computerrowmn < zx || Installrowfe != 0 || Termrowfe != 0)
                        {
                            row[1] = rr["Code"]; row[2] = rr["Name"];
                            row[3] = rr["Roll No"]; row[4] = rr["Std"];
                            row[22] = rr["Isdiscount"];
                            if (Tuitionrowmn <= zx)
                            {
                                row[5] = Tuitionrowty;
                                //row[6] = Tuitionrowfe;
                                row[6] = TotalTuition;
                                row[18] = Tuitionrowmn;
                            }
                            if (Computerrowmn <= zx)
                            {
                                row[7] = Computerrowty;
                                row[8] = Computerrowfe;
                                row[19] = Computerrowmn;
                            }
                            if (Examrowty != "--")
                            {
                                row[10] = Examrowty;
                                row[11] = Examrowfe;
                            }
                            if (Installrowfe != 0)
                            {
                                row[12] = Installrowfe;
                            }
                            if (Termrowfe11 != 0)
                            {
                                //  row[9] = Termrowfe;
                                row[23] = Termrowfe11;

                            }
                            else
                            {
                                row[23] = 0;
                            }
                            if (Termrowfe22 != 0)
                            {
                                row[9] = Termrowfe22;
                            }
                            else
                            {

                                row[9] = 0;
                            }
                            if (RegBus != 0)
                            {
                                if (Convert.ToInt32(zb + Convert.ToInt32(dtBus.Rows[0]["Dmonth"]) - 1) < zx)
                                {
                                    row[14] = Busrowty;
                                    row[15] = Busrowfe;
                                }
                            }
                            if (RegDance != 0)
                            {
                                Int32 noofmomnth = Convert.ToInt32(Convert.ToInt32(dtDance.Rows[0]["noofmonth"] == "" ? "0" : dtDance.Rows[0]["noofmonth"]));
                                if (Convert.ToInt32(zb + Convert.ToInt32(noofmomnth) - 1) < zx)
                                {
                                    row[16] = Dancerowty;
                                    row[17] = Dancerowfe;
                                }
                            }
                            row[13] = GrandPending;
                        }
                    }
                    dtmain.Rows.Add(row);
                }
                HttpContext.Current.Session["dt"] = dtmain.DefaultView.ToTable(true, "Sr No", "Code", "Name", "Roll No", "Std", "Tuition", "Tuition Fee", "Computer", "Computer Fee", "Term-II", "Installment", "Exam", "Exam Fee", "Bus", "Bus Fee", "Dance", "Dance Fee", "Total Pending");
                decimal TotalPending = 0, Tuition = 0, Computer = 0, Termii = 0, Termii11 = 0, Installmnt = 0, Exam = 0, Bus = 0, Dance = 0;
                foreach (DataRow row in dtmain.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    TotalPending = 0;

                    business.StudentCode = Convert.ToString(row["Code"]);
                    business.Name = Convert.ToString(row["Name"]);
                    business.strClass = Convert.ToString(row["Std"]);
                    business.RollNumber = Convert.ToInt32(row["Roll No"]);

                    if (Convert.ToBoolean(row["Isdiscount"]) == true)
                        business.num = 1;
                    else
                        business.num = 0;
                    business.uniform = Convert.ToString(row["Tuition"] == "" ? "0" : row["Tuition"]);
                    //business.Total_Month_Fee =Convert.ToDecimal(Convert.ToString(row["Tuition"] == "" ? "0" : row["Tuition"]));
                    business.TutionFee = Convert.ToDecimal(row["Tuition Fee"]);
                    TotalPending += Convert.ToDecimal(row["Tuition Fee"]);
                    Tuition += Convert.ToDecimal(row["Tuition Fee"]);
                    business.monthfee = Tuition;

                    business.ExaminationFee = Convert.ToDecimal(row["Term-I"] == "" ? "0" : row["Term-I"] == DBNull.Value ? "0" : row["Term-I"]);
                    TotalPending += Convert.ToDecimal(row["Term-I"] == "" ? "0" : row["Term-I"] == DBNull.Value ? "0" : row["Term-I"]);
                    Termii11 += Convert.ToDecimal(row["Term-I"] == "" ? "0" : row["Term-I"] == DBNull.Value ? "0" : row["Term-I"]);
                    business.GrandTermI = Termii11;

                    business.TermFee2 = Convert.ToDecimal(row["Term-II"] == "" ? "0" : row["Term-II"] == DBNull.Value ? "0" : row["Term-II"]);
                    TotalPending += Convert.ToDecimal(row["Term-II"] == "" ? "0" : row["Term-II"] == DBNull.Value ? "0" : row["Term-II"]);
                    Termii += Convert.ToDecimal(row["Term-II"] == "" ? "0" : row["Term-II"] == DBNull.Value ? "0" : row["Term-II"]);
                    business.GrandTermII = Termii;

                    business.InstallmentFee = Convert.ToDecimal(row["Installment"]);
                    TotalPending += Convert.ToDecimal(row["Installment"]);
                    Installmnt += Convert.ToDecimal(row["Installment"]);
                    business.GrandSchoolfund = Installmnt;

                    business.ExamType = Convert.ToString(row["Exam"] == "" ? "--" : row["Exam"] == DBNull.Value ? "0" : row["Exam"]);
                    business.ExamFee = Convert.ToDecimal(row["Exam Fee"]);
                    TotalPending += Convert.ToDecimal(row["Exam Fee"]);
                    Exam += Convert.ToDecimal(row["Exam Fee"]);
                    business.Grandsport = Exam;

                    business.BookName = Convert.ToString(row["Computer"]);
                    business.ComputerFee = Convert.ToDecimal(row["Computer Fee"]);
                    TotalPending += Convert.ToDecimal(row["Computer Fee"]);
                    Computer += Convert.ToDecimal(row["Computer Fee"]);
                    business.GrandComputer = Computer;

                    business.Source = Convert.ToString(row["Dance"]);
                    business.DanceFee = Convert.ToDecimal(row["Dance Fee"]);
                    TotalPending += Convert.ToDecimal(row["Dance Fee"]);
                    Dance += Convert.ToDecimal(row["Dance Fee"]);
                    business.GrandDance = Dance;

                    business.Destination = Convert.ToString(row["Bus"]);
                    business.Busfee = Convert.ToDecimal(row["Bus Fee"]);
                    TotalPending += Convert.ToDecimal(row["Bus Fee"]);
                    Bus += Convert.ToDecimal(row["Bus Fee"]);
                    business.GrandBus = Bus;

                    business.GrandTotal = TotalPending;
                    HttpContext.Current.Session["Totals"] = null;
                    HttpContext.Current.Session["Totals"] = TotalPending;
                    ilist.Add(business);
                }
            }
        }
        catch (Exception es)
        {

        }
        return ilist;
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
           else if (isCondition == 24)
                    selectstatment = string.Format(@"select distinct Student_Code,a.SurName,a.Name,a.Father_Name,b.Gr_Number,b.roll_number,
Class_name,b.batch_code,division from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c where
convert(varchar,b.batch_code) =convert(varchar,c.batchcode)    and convert(varchar,student_code)=applicant_type and (rtrim(ltrim(lower(a.surname))) like '%{0}%' or 
rtrim(ltrim(lower(a.Name))) like '%{0}%' or rtrim(ltrim(a.student_code)) like '%{0}%')  and b.acadmic_year={1} and isnull(iscancelled,0)=0 and batch_for=class_name order by student_code", surname, Convert.ToInt32(HttpContext.Current.Session["Year"]));
              

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    if (isCondition == 24)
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
    public static List<BusinessEntities> PendingFeeDetails1()
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        DataTable dtmain = new DataTable(); DataTable dtmains = new DataTable();
        DataTable dtadmission = new DataTable();
        DataTable dtBus = new DataTable(); DataTable dtDance = new DataTable();
        try
        {
            string studentCode = Convert.ToString(HttpContext.Current.Session["StudentCode"]);
            string ReceiptNo = Convert.ToString(HttpContext.Current.Session["Receipt_No"]);
            string AcadmicCode = Convert.ToString(HttpContext.Current.Session["Year"]);
            int ii = 0, zx = 12, zb = 0, busm = 0, DropMonth = 5;
            string condition = "", sqlstatement = "";
            sqlstatement = string.Format(@"select distinct Applicant_type Code,UPPER(a.Surname+' '+a.Name+' '+a.Father_Name) Name,a.Division,a.Roll_Number 'Roll No',
Batch_Code,a.Class_name,Roman_Keyword+'/'+a.Division Std,d.Self_Moblie_Number
from tbladmissionfeemaster a,tblbatchmaster b ,tblclassmaster c,tblstudentmaster d
where a.Acadmic_Year=b.Acadmic_Year and a.Acadmic_Year=c.Acadmic_year and 
lower(Applicant_type)!='new' and a.Class_name=b.Batch_for and a.applicant_type=d.student_code and
a.Class_name=c.Class_Name and a.Acadmic_Year={0} and applicant_type='{1}'
order by a.Batch_Code,a.Class_name,a.Roll_Number
", AcadmicCode, studentCode);
            dtadmission = operation.GetTable4Command(sqlstatement);
            if (dtadmission.Rows.Count > 0)
            {

                foreach (DataRow row in dtadmission.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    business.StudentCode = Convert.ToString(row["Code"]);
                    business.Name = Convert.ToString(row["Name"]);
                    business.strClass = Convert.ToString(row["Std"]);
                    business.RollNumber = Convert.ToInt32(row["Roll No"]);

                    business.uniform = Convert.ToString(row["Self_Moblie_Number"]);
                  //  business.TutionFee = Convert.ToDecimal(row["Tuition Fee"]);
                 

                    ilist.Add(business);
                }
            }
        }
        catch (Exception es)
        {

        }
        return ilist;
    }
}