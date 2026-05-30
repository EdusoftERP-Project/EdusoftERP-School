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

public partial class Reports_AllPendingFeeRegister : System.Web.UI.Page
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
    public static List<BusinessEntities> GetPendingfees(string batchcode, string ClassID, string Division, string Applicant, string radio)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        DataTable dtmain = new DataTable(); DataTable dtmains = new DataTable();
        DataTable dtadmission = new DataTable();
        try
        {
            decimal Termfee = 0, Installfee = 0, Totalfee = 0;
            string condition = "",feetypeinword = "", condition1 = "", orderClause = "", bus_fee = ""; decimal Busfee = 0, monthfee = 0, TutionFee = 0, ComputerFee = 0, DanceFee = 0;
            if (batchcode != "")
                if (batchcode.ToLower() != "yyy")
                    condition += " and a.batch_code in (select Batchcode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
            if (ClassID != "" && ClassID != "0")
                condition += " and a.class_name='" + ClassID + "'";
            if (Division != "" && Division != "0" && Division != "null" && Division.Trim() != "Select")
                condition += " and lower(a.division)='" + Division + "'";
            if (Applicant != "")
                if (Applicant.ToLower() != "yyy")
                    condition = condition + " and applicant_type='" + Applicant.Trim() + "'";

             dtadmission = operation.GetTable4Command(string.Format(@"select distinct applicant_type code,Upper(b.surname+ ' ' +b.Name + ' ' + b.Father_name) as 'Name',
a.batch_code,a.class_name,a.roll_number,a.gr_number,isnull(d.Term_FeeI,0) TermFeeI,isnull(d.Tution_Fee,0) TutionFee,isnull(a.Tuition_Fees,0) TuitionFee,
isnull(d.Term_FeeII,0) TermFeeII,isnull(d.ITLabfee,0) Computer,isnull(a.itlabfee,0) 'ITLab',d.Noofcomputermonth,nooftuitionmonth,isnull(d.month_fee,0) Monthfee,a.No_Month_Fees,
roman_keyword +'/'+ a.division as STD,a.Noofcomputermonth 'paidMonth',isnull(isdiscount,0) Isdiscount,isnull(d.bookfee,0) Examfee,isnull(TrustDiscount,0) TrustDiscount,
isnull(Discount_Fee,0) Discount_Fee,isnull(a.Total_Fee,0) Total_Fee
from tbladmissionfeemaster a,tblstudentmaster b ,tblbatchmaster d,tblclassmaster c
where convert(varchar,applicant_type)=convert(varchar,student_code) and a.division=c.division and a.class_name=d.batch_for and a.acadmic_year=b.acadmic_year 
and iscancelled=0 and c.class_name=d.batch_for and isnull(isdiscount,0)!=1 and d.acadmic_year=a.acadmic_year and  a.acadmic_year={0} {1} {2}
order by a.batch_code,a.roll_number", Convert.ToInt32(HttpContext.Current.Session["year"]), condition, orderClause));

            if (dtadmission.Rows.Count > 0)
            {
                dtmain.Columns.AddRange(new DataColumn[]
                    {
                    new DataColumn("SR NO"),         new DataColumn("Name"),new DataColumn("STD"),       new DataColumn("RN"),    //3    
                    new DataColumn("Tuition"),      new DataColumn("Month"),      new DataColumn("Computer"),        //6     
                    new DataColumn("IntallmentFee"),        new DataColumn("TermII"), new DataColumn("Bus"),          new DataColumn("Dance"),//10
                    new DataColumn("MonthFee"),             new DataColumn("ComputerFee"),//12
                    new DataColumn("BusFee"),              new DataColumn("DanceFee"), new DataColumn("TuitionFee")  ,  //15
                    new DataColumn("Discount")  ,  new DataColumn("Exam"),new DataColumn("ExamFee")  ,//18
                    new DataColumn("TuitionMn")  ,  new DataColumn("ComputerMn"),new DataColumn("TermMn")  ,
                    new DataColumn("BusMn")  ,  new DataColumn("DanceMn"),//23
                    new DataColumn("StudPending") //24
                    });
                DataView dvfilter = new DataView(dtadmission);
                int counts = 1;
                DataTable dt = dvfilter.ToTable(true, "code", "batch_code", "class_name");
                foreach (DataRow rows in dt.Rows)
                {
                    DataView dvstudentwise = new DataView();
                    if (ClassID != "0" && ClassID != "Select")
                        dvstudentwise = new DataView(dtadmission, " code='" + Convert.ToString(rows["code"]) + "' and batch_code='" + batchcode + "' and class_name='" + ClassID + "' ", "roll_number", DataViewRowState.OriginalRows);
                    else
                        dvstudentwise = new DataView(dtadmission, " code='" + Convert.ToString(rows["code"]) + "'", "roll_number", DataViewRowState.OriginalRows);

                    DataRow row = dtmain.NewRow();
                    row[4] = "0"; row[5] = "0"; row[6] = "0"; row[7] = "0"; row[8] = "0"; row[9] = "0"; row[10] = "0";
                    row[11] = "0"; row[12] = "0"; row[13] = "0"; row[14] = "0"; row[15] = "0"; row[17] = "0"; row[18] = "0";
                    row[19] = "0"; row[20] = "0"; row[21] = "0"; row[22] = "0"; row[23] = 0; row[24] = "0";
                    foreach (DataRow rr in dvstudentwise.ToTable().Rows)
                    {
                        row[0] = counts++; row[1] = rr["Name"]; row[2] = rr["STD"]; row[3] = rr["roll_number"];
                        if (Convert.ToBoolean(rr["Isdiscount"]) == true)
                            row[16] = "RTE";
                        else
                            row[16] = 0.00;

                        #region Exam
                        if (Convert.ToDecimal(rr["Examfee"]) != 0)
                        {
                            string strResults = ""; int x = 0;

                            string type = operation.ExecuteScalar4Command(string.Format(@"Select  max(Exams) Exams from tblfeemaster where fee_type=13 and isnull(isbounced,0)=0 and
                        applicant_no={0} and acadmic_year={1}", Convert.ToString(rows["code"]), Convert.ToInt32(HttpContext.Current.Session["year"])));
                            string types = operation.ExecuteScalar4Command(string.Format(@"Select  min(Exams) Exams from tblfeemaster where fee_type=13 and isnull(isbounced,0)=0 and
                        applicant_no={0} and acadmic_year={1} and isnull(Exams,0)!=0", Convert.ToString(rows["code"]), Convert.ToInt32(HttpContext.Current.Session["year"])));

                            string feexam = types + ',' + type;

                            string admexam = operation.ExecuteScalar4Command(string.Format(@"select  isnull(exam,'') exam2  from tbladmissionfeemaster 
                        where acadmic_year={0} and applicant_type='{1}'",
                                        Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(rr["code"])));

                            string[] exam1 = feexam.Split(','); string[] exam2 = admexam.Split(',');

                            string[] addexam = exam2.Concat(exam1).ToArray();

                            int addexamLength = addexam.Length;
                            foreach (string exm in addexam)
                            {
                                if (exm == "" || exm == "0")
                                    addexamLength = 1;
                                else if (exm == "1")
                                    x = 2;
                                else if (exm == "2")
                                    x = 3;
                            }
                            if (addexamLength == 1 && (x != 2 && x != 3))
                                strResults = "Sem-I & Sem-II";
                            else if (addexamLength == 1 && (x == 2 && x != 3))
                                strResults = "Sem-II";
                            else
                                strResults = "--";

                            if (Convert.ToString(strResults) != "")
                            {
                                row[17] = strResults;
                                if (addexamLength == 1 && (x != 2 && x != 3))
                                    row[18] = Convert.ToDecimal(rr["Examfee"]) * 2;
                                else if (addexamLength == 1 && (x == 2 && x != 3))
                                    row[18] = Convert.ToDecimal(rr["Examfee"]);
                                else
                                    row[18] = 0;
                            }
                        }
                        else
                            row[18] = 0;

                        #endregion

                        #region Installment

                        DataTable dft = operation.GetTable4Command(string.Format(@"select isnull(b.net_fee,0) Netfee,isnull(b.balance_fee,0) Balance_Fee ,isnull(b.Discount_Fee,0) Discount_Fee,isnull(b.TrustDiscount,0) TrustDiscount,
b.fee_paid +(select ISNULL(sum(installmentfee),0) from tblfeemaster where Applicant_No='{1}' and Acadmic_Year={0} and isnull(isbounced,0)!=1) 'paidfee'
from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c
where convert(varchar,b.batch_code) =convert(varchar,c.batchcode) and convert(varchar,student_code)=applicant_type and 
ispassed=0 and b.acadmic_year={0} and ltrim(rtrim(b.class_name))=ltrim(rtrim(c.batch_for)) and isnull(iscancelled,0)=0  
and b.acadmic_year=c.acadmic_year and Applicant_type='{1}'", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(rr["code"])));

                        decimal discountamt = 0;
                        if (Convert.ToDecimal(rr["TrustDiscount"]) == 2)
                            discountamt = (Convert.ToDecimal(rr["Discount_Fee"]) / 100) * Convert.ToDecimal(rr["Total_Fee"]);
                        else if (Convert.ToDecimal(rr["TrustDiscount"]) == 1)
                            discountamt = Convert.ToDecimal(rr["Discount_Fee"]);

                        if (Convert.ToInt32(rr["Isdiscount"]) != 1)
                            row[7] = decimal.Round(Convert.ToDecimal(dft.Rows[0]["Netfee"]) - (Convert.ToDecimal(dft.Rows[0]["paidfee"]) + Convert.ToDecimal(discountamt)), 2);
                        else
                            row[7] = 0;

                        #endregion

                        #region term_II

                        string term2 = operation.ExecuteScalar4Command(string.Format(@"(select
(select isnull(sum(Term_Fee_II),0) Term_FeeII from tblfeemaster 
where acadmic_year={0} and applicant_no={1} and isnull(isbounced,0) !=1 and fee_type=4) 
+(select (isnull(sum(Term_Fee_II),0) - isnull(penalty_amount,0))Term_FeeII from tbladmissionfeemaster 
where acadmic_year={0} and applicant_type='{1}'  and isnull(isbounced,0) !=1 group by penalty_amount))",
                       Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(rr["code"]), ClassID));

                        decimal termII = Convert.ToDecimal(rr["TermFeeII"]) - Convert.ToDecimal(term2);
                        if (Convert.ToInt32(rr["Isdiscount"]) != 1)
                            row[8] = decimal.Round(termII, 2);
                        else
                            row[8] = 0;
                        #endregion

                        #region bus

                        Int32 strmon = 0, count = 0; string Caste = "";
                        string selectall = operation.ExecuteScalar4Command(string.Format(@"if exists(select * from tblstudentregisterforbus
                            where acadmic_year={1} and applicant_type='{0}')begin select 2 end else begin select  0 end",
                            Convert.ToString(rr["code"]), Convert.ToInt32(HttpContext.Current.Session["year"])));
                        if (Convert.ToInt32(selectall) == 2)
                        {
                            dtmains = operation.GetTable4Command(string.Format(@"select distinct c.busfee,convert(varchar(12),c.created_on,103),
                                    Dmonth=(select isnull(sum(no_month_fees),0) 'Dmonth' from tblfeemaster where fee_type=11 and isnull(isbounced,0)!=1 and applicant_no={0} and 
                                    acadmic_year={1}),month(c.registrationdate) 'date'from tblbusmaster a,tblStudentRegisterforbus c 
                                    where applicant_type='{0}' and c.acadmic_year={1} group by c.busfee,c.created_on,applicant_type,registrationdate,
                                    c.acadmic_year", Convert.ToString(rr["code"]), Convert.ToInt32(HttpContext.Current.Session["year"])));

                            Int32 danc = Convert.ToInt32(dtmains.Rows[0]["date"]);
                            bus_fee = operation.ExecuteScalar4Command(string.Format(@"select distinct busfee  from tblStudentRegisterforBus where acadmic_year={0} and applicant_type='{1}'",
                            Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(rr["code"]), ClassID));
                            
                            strmon = 12 - Convert.ToInt32(dtmains.Rows[0]["Dmonth"] == "" ? "0" : dtmains.Rows[0]["Dmonth"] == null ? "0" : dtmains.Rows[0]["Dmonth"]);
                            row[22] = strmon;
                            row[13] = Convert.ToDecimal(bus_fee == "" ? "0" : bus_fee == null ? "0" : bus_fee) * Convert.ToInt32(strmon);

                            if (dtmains.Rows[0]["Dmonth"] == "" || dtmains.Rows[0]["Dmonth"] == null)
                                dtmains.Rows[0]["Dmonth"] = "0";
                            Int32 aa1 = Convert.ToInt32(dtmains.Rows[0]["Dmonth"]) + danc;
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
                                    Caste = Convert.ToString(b) + " | " + strmon;
                                else
                                    Caste = Convert.ToString(b + "-" + c) + " | " + strmon;
                            }
                            else
                                Caste = "0";
                        }
                        else
                        {
                            Caste = "--";
                        }
                        row[9] = Caste;

                        #endregion

                        #region dance

                        string Category = ""; Int32 Dancemonth = 0; var a = 0;
                        string selectalll = operation.ExecuteScalar4Command(string.Format(@"if exists(select * from tblstudentregisterfordance
                            where acadmic_year={1} and applicant_type='{0}')begin select 2 end else begin select  0 end",
                        Convert.ToString(rr["code"]), Convert.ToInt32(HttpContext.Current.Session["year"])));

                        if (Convert.ToInt32(selectalll) == 2)
                        {
                            DataTable dance = operation.GetTable4Command(string.Format(@"select distinct duration,a.dancefee,convert(varchar(12),c.created_on,103),
                            month(c.registrationdate) 'date' ,(select sum(isnull(no_month_fees,0)) from tblfeemaster 
                            where fee_type=10 and applicant_no={0} and isnull(isbounced,0)!=1 and acadmic_year={1}) noofmonth
                            from tbldancefeemaster a,tblStudentRegisterforDance c where ltrim(rtrim(a.Code))=ltrim(rtrim(c.dancetype))  
                            and applicant_type='{0}' and c.acadmic_year={1} group by duration,a.dancefee,c.created_on,registrationdate",
                                           Convert.ToString(rr["code"]), Convert.ToInt32(HttpContext.Current.Session["year"])));

                            Dancemonth = Convert.ToInt32(dance.Rows[0]["duration"] == "" ? "0" : dance.Rows[0]["duration"] == null ? "0" : dance.Rows[0]["duration"]) - Convert.ToInt32(dance.Rows[0]["noofmonth"].ToString() == "" ? "0" : dance.Rows[0]["noofmonth"].ToString());
                            row[23] = Dancemonth;
                            string paidmonth = Convert.ToString(dance.Rows[0]["noofmonth"].ToString() == "" ? "0" : dance.Rows[0]["noofmonth"].ToString());
                            if (Convert.ToString(paidmonth) == "" || Convert.ToString(paidmonth) == null)
                                paidmonth = "0";
                            Int32 danc = Convert.ToInt32(dance.Rows[0]["date"]) + Convert.ToInt32(paidmonth);
                            Int32 danc1 = Convert.ToInt32(dance.Rows[0]["duration"]);
                            
                            string dat = Convert.ToString(danc); string dur = Convert.ToString(danc1);

                            row[14] = Convert.ToDecimal(dance.Rows[0]["dancefee"]) * Convert.ToInt32(Dancemonth == null ? 0 : Dancemonth);
                            Int32 total = Convert.ToInt32(dat) + Convert.ToInt32(dur) - Convert.ToInt32(paidmonth);

                            if (Dancemonth != 0)
                            {
                                if (Convert.ToInt32(dat) > 12)
                                {
                                    var datt = Convert.ToInt32(dat) - 12;
                                    dat = (datt.ToString());
                                }
                                string getmonth = Convert.ToString(operation.GetMonthDan(dat));
                                for (Int32 i = Convert.ToInt32(dat); i < total; i++)
                                {
                                    if (i > 12)
                                        a = i - 12;
                                    else
                                        a = i;
                                }
                                string getmonth1 = Convert.ToString(operation.GetMonthDan(a.ToString()));
                                if (getmonth == getmonth1)
                                    Category = Convert.ToString(getmonth) + " | " + Dancemonth;
                                else
                                    Category = Convert.ToString(getmonth + "-" + Convert.ToString(getmonth1)) + " | " + Dancemonth;
                            }
                            else Category = "0";
                        }
                        else
                        {
                            Category = "--";
                        }
                        row[10] = Category;

                        #endregion

                        #region month

                        Int32 strmon2 = 0, strmon21 = 0; string monthdetail = "";

                        string nomonth = operation.ExecuteScalar4Command(string.Format(@"select 
                    (select  isnull(sum(no_month_fees),0) NoOfMonth from tblfeemaster 
                    where acadmic_year={0} and applicant_no={1} and isnull(isbounced,0) !=1 and fee_type=9) 
                    +(select   isnull(sum(no_month_fees),0) NoOfMonth from tbladmissionfeemaster 
                    where acadmic_year={0} and applicant_type='{1}'  and isnull(isbounced,0) !=1 )", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(rr["code"])));

                        strmon2 = 12 - Convert.ToInt32(nomonth == "" ? "0" : nomonth == null ? "0" : nomonth);
                        row[19] = strmon2;
                        strmon21 = 12 - strmon2 + 1;
                        if (Convert.ToString(strmon2) != "0")
                        {
                            string b2 = Convert.ToString(operation.GetMMonth(strmon21.ToString()));
                            string c2 = Convert.ToString(operation.GetMMonth("12"));
                            if (b2 == c2)
                                monthdetail = Convert.ToString(b2) + " | " + strmon2;
                            else
                                monthdetail = Convert.ToString(b2 + "-" + c2) + " | " + strmon2;
                        }
                        else
                            monthdetail = "0";
                        row[11] = Convert.ToDecimal(rr["Monthfee"]) * Convert.ToInt32(strmon2);
                        if (Convert.ToInt32(rr["Isdiscount"]) != 1)
                            row[4] = monthdetail;
                        else
                            row[4] = 0;

                        #endregion

                        #region computer

                        Int32 strmon1 = 0, compmonth1 = 0;
                        string compmonth = "";
                        compmonth = operation.ExecuteScalar4Command(string.Format(@"select {2} + isnull(sum(no_month_fees),0) NoOfMonth from tblfeemaster where acadmic_year={0} and applicant_no={1} and isnull(isbounced,0)!=1 and fee_type=3",
                            Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(rr["code"]), Convert.ToInt32(rr["paidMonth"] == DBNull.Value ? 0 : rr["paidMonth"])));
                        if (Convert.ToString(rr["Noofcomputermonth"]) != "")
                        {
                            if (Convert.ToInt32(rr["Noofcomputermonth"]) == 1)
                            {
                                compmonth1 = Convert.ToInt32(compmonth) * 1;
                                strmon1 = 12 - Convert.ToInt32(compmonth == "" ? "0" : compmonth == null ? "0" : compmonth);
                            }
                            if (Convert.ToInt32(rr["Noofcomputermonth"]) == 2)
                            {
                                compmonth1 = Convert.ToInt32(compmonth) * 3;
                                strmon1 = 4 - (Convert.ToInt32(compmonth == "" ? "0" : compmonth == null ? "0" : compmonth));
                            }
                            if (Convert.ToInt32(rr["Noofcomputermonth"]) == 3)
                            {
                                compmonth1 = Convert.ToInt32(compmonth) * 6;
                                strmon1 = 2 - (Convert.ToInt32(compmonth == "" ? "0" : compmonth == null ? "0" : compmonth));
                            }
                            if (Convert.ToInt32(rr["Noofcomputermonth"]) == 4)
                            {
                                compmonth1 = Convert.ToInt32(compmonth) * 12;
                                strmon1 = 1 - (Convert.ToInt32(compmonth == "" ? "0" : compmonth == null ? "0" : compmonth));
                            }
                            if (compmonth1.ToString() == null || compmonth1.ToString() == "")
                                compmonth1 = 0;
                            row[12] = Convert.ToDecimal(rr["Computer"]) * Convert.ToInt32(strmon1);
                            row[20] = strmon1;
                            Int32 a11 = Convert.ToInt32(compmonth1) + 1;
                            if (Convert.ToString(a11) != "0" && strmon1 != 0 && Convert.ToInt32(rr["Isdiscount"]) != 1)
                            {
                                string b1 = Convert.ToString(operation.GetMMonth(a11.ToString()));
                                string c1 = Convert.ToString(operation.GetMMonth("12"));
                                row[6] = Convert.ToString(b1 + "-" + c1) + " | " + strmon1;
                            }
                            else
                                row[6] = "0";
                        }
                        else
                            row[6] = "0";
                        #endregion

                        row[24] = decimal.Round(Convert.ToDecimal(row[18]) + Convert.ToDecimal(row[7]) + Convert.ToDecimal(row[8]) + Convert.ToDecimal(row[13]) + Convert.ToDecimal(row[14]) + Convert.ToDecimal(row[11]) + Convert.ToDecimal(row[12]), 2);
                    }
                    
                    dtmain.Rows.Add(row);
                }
                foreach (DataRow row in dtmain.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    int htc = 1;
                    business.Name = Convert.ToString(row["Name"]).ToUpper();
                    business.RollNumber = Convert.ToInt32(row["RN"]);
                    business.TermFee1 = Convert.ToDecimal(row["IntallmentFee"]);
                    business.TermFee2 = Convert.ToDecimal(row["TermII"]);
                    business.strClass = Convert.ToString(row["STD"]);
                    business.Source = Convert.ToString(row["Tuition"]);
                    business.Destination = Convert.ToString(row["Computer"]);
                    business.ComputerFee = Convert.ToDecimal(row["ComputerFee"]);
                    business.DanceFee = Convert.ToDecimal(row["DanceFee"]);
                    business.BusNo = Convert.ToString(row["Bus"]);
                    business.DanceType = Convert.ToString(row["Dance"]);
                    business.Busfee = Convert.ToDecimal(row["BusFee"]);
                    business.monthfee = Convert.ToDecimal(row["MonthFee"]);
                    business.Exam = Convert.ToString(row["Exam"]);
                    business.ExamFee = Convert.ToDecimal(row["ExamFee"]);
                    if (Convert.ToString(row["Discount"]) == "0")
                        business.num = 0;
                    else
                        business.num = 1;

                    ilist.Add(business);
                }
                DataTable dta = dtmain.DefaultView.ToTable(true, "SR NO", "Name", "STD", "RN", "Tuition", "Computer", "IntallmentFee", "TermII", "Exam", "Bus", "Dance", "StudPending", "MonthFee", "ComputerFee", "BusFee", "DanceFee", "ExamFee");
                HttpContext.Current.Session["Reportid"] = "1";
                HttpContext.Current.Session["dt"] = dta;
            }
        }
        catch (Exception ex)
        {

        }
        return ilist;
    }

    [WebMethod]
    public static void ViewFile(string month, Int32 feetype, Int32 radio)
    {
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dtadmin1 = (DataTable)HttpContext.Current.Session["dt"];

            if (Convert.ToInt32(radio) == 1)
            {
                operation.CreateAllFeePendingReg(dtadmin1, "AllFeePendingRegister", "All Fee Pending Register", 0);
            }
            else
            {
                if (feetype == 3)
                    operation.createhtmlTuitionPending(dtadmin1, "ComputerPendingfeeRegister", "Computer Fee Pending Register", 0, 3);
                else if (feetype == 4)
                    operation.createhtmlTuitionPending(dtadmin1, "TermPendingfeeRegister", "Term Fee Pending Register", 0, 4);
                else if (feetype == 9)
                    operation.createhtmlTuitionPending(dtadmin1, "TuitionPendingfeeRegister", "Tuition Fee Pending Register", 0, 9);
                else if (feetype == 10)
                    operation.createhtmlTuitionPending(dtadmin1, "DancePendingfeeRegister", "Dance Fee Pending Register", 0, 10);
                else if (feetype == 11)
                    operation.createhtmlTuitionPending(dtadmin1, "BusPendingfeeRegister", "Bus Pending Fee Register", 0, 11);
                else if (feetype == 13 && Convert.ToString(month) == "14")
                    operation.createhtml1(dtadmin1, "Sem-IPendingfeeRegister", "Sem-I Pending Fee Register", 0);
                else if (feetype == 13 && Convert.ToString(month) == "15")
                    operation.createhtml1(dtadmin1, "Sem-IIPendingfeeRegister", "Sem-II Pending Fee Register", 0);
                else if (feetype == 20)
                    operation.createhtmlAllPendingReg(dtadmin1, "PendingFeeRegister", "Pending Fee Register", 0);
                else if (feetype == 12)
                    operation.createhtmlTuitionPending(dtadmin1, "InstallmentPendingfeeRegister", "Installment Pending Fee Register", 0, 12);
            }
        }
        catch (Exception)
        {
            throw;
        }
    }

    [WebMethod]
    public static List<BusinessEntities> GetIndividualPendingfees(string batchcode, string ClassID, string Division, string Applicant, string month, string feetype)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        DataTable dtadmission = new DataTable(); DataTable dtadmin = new DataTable(); DataTable dtrow = new DataTable(); DataTable dta = new DataTable();
        try
        {
            string[] parmaName = { "@Year", "@student", "@batchcode", "@Class_Name", "@Division", "@FeeTye" };
            object[] parmValue = { HttpContext.Current.Session["Year"], Applicant.ToLower().Trim() == "yyy" ? "" : Applicant, batchcode == "yyy" ? "" : batchcode, ClassID == "0" ? "" : ClassID, Division, feetype };
            dtadmin = operation.GetTable("[SP_AllFeePaidReport]", parmaName, parmValue);

            if (feetype == "3")
            {
                if (Convert.ToString(dtadmin.Rows[0]["CompMonth"]) == "" || Convert.ToString(dtadmin.Rows[0]["CompMonth"]) == "0")
                    return null;
            }
            if (feetype == "10")
            {
                //if (Convert.ToString(dtadmin.Rows[0]["DanceMonth"]) == "" || Convert.ToDecimal(dtadmin.Rows[0]["DanceFee"]) == 0)
                if (dtadmin.Rows.Count == 0)
                    return null;
            }
            if (feetype == "11")
            {
                //if (Convert.ToString(dtadmin.Rows[0]["BusMonth"]) == "" || Convert.ToDecimal(dtadmin.Rows[0]["BusFee"]) == 0)
                if (dtadmin.Rows.Count == 0)
                    return null;
            }
            if (feetype == "13")
            {
                if (Convert.ToString(dtadmin.Rows[0]["Examfee"]) == "" || Convert.ToDecimal(dtadmin.Rows[0]["Examfee"]) == 0)
                    return null;
            }
            if (dtadmin.Rows.Count > 0)
            {
                dta.Columns.AddRange(new DataColumn[]
                                {
                                new DataColumn("StudentCode"), new DataColumn("Name"),  new DataColumn("STD"),         new DataColumn("Roll No"),        //3
                                new DataColumn("Tuition"),     new DataColumn("Tuition Fee"),    new DataColumn("Computer"),    new DataColumn("Computer Fee"),   //7          
                                new DataColumn("Exam"),        new DataColumn("Exam Fee"), new DataColumn("Term-II"), new DataColumn("Sr No"),//11
                                new DataColumn("Dance"), new DataColumn("Dance Fee"),  new DataColumn("Bus"), new DataColumn("Bus Fee"),//15
                                new DataColumn("Installment Fee")//16
                                });
                DataTable data = new DataTable();
                data = dtadmin.Clone();
                Int32 BusMonth1 = 0, DanceMonth1 = 0, BusMonth = 0, DanceMonth = 0, compmonth = 0, xa = 0; string P = "0", Q = "0", R = "0";
                foreach (DataRow row in dtadmin.Rows)
                {
                    int a = 0;
                    BusinessEntities business = new BusinessEntities();

                    #region Installment
                    if (feetype == "12")
                    {
                        DataTable dft = operation.GetTable4Command(string.Format(@"select isnull(b.net_fee,0) Netfee,isnull(b.balance_fee,0) Balance_Fee ,isnull(b.Discount_Fee,0) Discount_Fee,isnull(b.TrustDiscount,0) TrustDiscount,
b.fee_paid - (SUM(ISNULL(uniform_fee,0))+SUM(ISNULL(book_fee,0))) + (select ISNULL(sum(installmentfee),0) from tblfeemaster where Applicant_No='{1}' and Acadmic_Year={0} and isnull(isbounced,0)!=1) 'paidfee'
from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c
where convert(varchar,b.batch_code) =convert(varchar,c.batchcode) and convert(varchar,student_code)=applicant_type and 
ispassed=0 and b.acadmic_year={0} and ltrim(rtrim(b.class_name))=ltrim(rtrim(c.batch_for)) and isnull(iscancelled,0)=0  
and b.acadmic_year=c.acadmic_year and Applicant_type='{1}' group by b.net_fee,b.balance_fee,b.Discount_Fee,b.TrustDiscount,b.fee_paid", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(row["ID"])));

                        decimal discountamt = 0;
                        if (Convert.ToDecimal(row["TrustDiscount"]) == 2)
                            discountamt = (Convert.ToDecimal(row["Discount_Fee"]) / 100) * Convert.ToDecimal(row["Total_Fee"]);
                        else if (Convert.ToDecimal(row["TrustDiscount"]) == 1)
                            discountamt = Convert.ToDecimal(row["Discount_Fee"]);
                        decimal installamt = Convert.ToDecimal(dft.Rows[0]["Netfee"]) - (Convert.ToDecimal(dft.Rows[0]["paidfee"]) + Convert.ToDecimal(discountamt));

                        if (installamt != 0)
                        {
                            business.Name = Convert.ToString(row["name"]).ToUpper();
                            business.RollNumber = Convert.ToInt32(row["rn"]);
                            if (Convert.ToInt32(row["Isdiscount"]) != 1)
                                business.InstallmentFee = installamt;
                            else
                                business.InstallmentFee = 0;
                            data.ImportRow(row); ilist.Add(business);
                        }
                    }

                    #endregion
                    else
                    {
                        #region
                        if (Convert.ToInt32(feetype) == 10 || Convert.ToInt32(feetype) == 11)
                        {
                            if (Convert.ToString(row["DanceMonth"]) == "" || Convert.ToString(row["DanceMonth"]) == "null" || Convert.ToString(row["BusMonth"]) == "" || Convert.ToString(row["BusMonth"]) == "null")
                                DanceMonth = 0; BusMonth = 0;
                            if (Convert.ToString(row["BusMonth"]) != "" && Convert.ToString(row["BusMonth"]) != "")
                                BusMonth1 = Convert.ToInt32(row["BusMonth"]);
                            if (Convert.ToString(row["DanceMonth"]) != "null" && Convert.ToString(row["DanceMonth"]) != "")
                                DanceMonth1 = Convert.ToInt32(row["DanceMonth"]);
                            if ((Convert.ToInt32(BusMonth1) == 6 && Convert.ToInt32(feetype) == 11) || (Convert.ToInt32(DanceMonth1) == 6 && Convert.ToInt32(feetype) == 10))
                            {
                                BusMonth = 1; DanceMonth = 1;
                            }
                            if ((Convert.ToInt32(BusMonth1) == 7 && Convert.ToInt32(feetype) == 11) || (Convert.ToInt32(DanceMonth1) == 7 && Convert.ToInt32(feetype) == 10))
                            {
                                BusMonth = 2; DanceMonth = 2;
                            }
                            if ((Convert.ToInt32(BusMonth1) == 8 && Convert.ToInt32(feetype) == 11) || (Convert.ToInt32(DanceMonth1) == 8 && Convert.ToInt32(feetype) == 10))
                            {
                                BusMonth = 3; DanceMonth = 3;
                            }
                            if ((Convert.ToInt32(BusMonth1) == 9 && Convert.ToInt32(feetype) == 11) || (Convert.ToInt32(DanceMonth1) == 9 && Convert.ToInt32(feetype) == 10))
                            {
                                BusMonth = 4; DanceMonth = 4;
                            }
                            if ((Convert.ToInt32(BusMonth1) == 10 && Convert.ToInt32(feetype) == 11) || (Convert.ToInt32(DanceMonth1) == 10 && Convert.ToInt32(feetype) == 10))
                            {
                                BusMonth = 5; DanceMonth = 5;
                            }
                            if ((Convert.ToInt32(BusMonth1) == 11 && Convert.ToInt32(feetype) == 11) || (Convert.ToInt32(DanceMonth1) == 11 && Convert.ToInt32(feetype) == 10))
                            {
                                BusMonth = 6; DanceMonth = 6;
                            }
                            if ((Convert.ToInt32(BusMonth1) == 12 && Convert.ToInt32(feetype) == 11) || (Convert.ToInt32(DanceMonth1) == 12 && Convert.ToInt32(feetype) == 10))
                            {
                                BusMonth = 7; DanceMonth = 7;
                            }
                            if ((Convert.ToInt32(BusMonth1) == 1 && Convert.ToInt32(feetype) == 11) || (Convert.ToInt32(DanceMonth1) == 1 && Convert.ToInt32(feetype) == 10))
                            {
                                BusMonth = 8; DanceMonth = 8;
                            }
                            if ((Convert.ToInt32(BusMonth1) == 2 && Convert.ToInt32(feetype) == 11) || (Convert.ToInt32(DanceMonth1) == 2 && Convert.ToInt32(feetype) == 10))
                            {
                                BusMonth = 9; DanceMonth = 9;
                            }
                            if ((Convert.ToInt32(BusMonth1) == 3 && Convert.ToInt32(feetype) == 11) || (Convert.ToInt32(DanceMonth1) == 3 && Convert.ToInt32(feetype) == 10))
                            {
                                BusMonth = 10; DanceMonth = 10;
                            }
                        }
                        #endregion

                        #region Computer

                        if (Convert.ToInt32(row["CompMonth"]) == 1)
                        {
                            compmonth = Convert.ToInt32(row["CompNoMonth"]);
                            if (Convert.ToInt32(month) == 1) a = 1; else if (Convert.ToInt32(month) == 2) a = 2; else if (Convert.ToInt32(month) == 3) a = 3; else if (Convert.ToInt32(month) == 4) a = 4; else if (Convert.ToInt32(month) == 5) a = 5; else if (Convert.ToInt32(month) == 6) a = 6; else if (Convert.ToInt32(month) == 7) a = 7; else if (Convert.ToInt32(month) == 8) a = 8; else if (Convert.ToInt32(month) == 9) a = 9; else if (Convert.ToInt32(month) == 10) a = 10; else if (Convert.ToInt32(month) == 11) a = 11;
                        }
                        else if (Convert.ToInt32(row["CompMonth"]) == 2)
                        {
                            compmonth = Convert.ToInt32(row["CompNoMonth"]) * 3;
                            if (Convert.ToInt32(month) == 1 || Convert.ToInt32(month) == 2 || Convert.ToInt32(month) == 3)
                                a = 1;
                            else if (Convert.ToInt32(month) == 4 || Convert.ToInt32(month) == 5 || Convert.ToInt32(month) == 6)
                                a = 2;
                            else if (Convert.ToInt32(month) == 7 || Convert.ToInt32(month) == 8 || Convert.ToInt32(month) == 9)
                                a = 3;
                            else if (Convert.ToInt32(month) == 10 || Convert.ToInt32(month) == 11 || Convert.ToInt32(month) == 12)
                                a = 4;
                        }
                        else if (Convert.ToInt32(row["CompMonth"]) == 3)
                        {
                            compmonth = Convert.ToInt32(row["CompNoMonth"]) * 6;
                            if (Convert.ToInt32(month) == 1 || Convert.ToInt32(month) == 2 || Convert.ToInt32(month) == 3 || Convert.ToInt32(month) == 4 || Convert.ToInt32(month) == 5 || Convert.ToInt32(month) == 6)
                                a = 1;
                            else if (Convert.ToInt32(month) == 7 || Convert.ToInt32(month) == 8 || Convert.ToInt32(month) == 9 || Convert.ToInt32(month) == 10 || Convert.ToInt32(month) == 11 || Convert.ToInt32(month) == 12)
                                a = 2;
                        }
                        else if (Convert.ToInt32(row["CompMonth"]) == 4)
                        {
                            compmonth = Convert.ToInt32(row["CompNoMonth"]) * 12; a = 1;
                        }

                        #endregion

                        Int32 count = 0, count1 = 0, count2 = 0;

                        if (Convert.ToInt32(row["NOMONTH"]) < Convert.ToInt32(month))
                            count = Convert.ToInt32(month) - Convert.ToInt32(row["NOMONTH"]);

                        if (Convert.ToInt32(row["NoMonthDance"]) <= Convert.ToInt32(DanceMonth))
                            count1 = Convert.ToInt32(month) - Convert.ToInt32(DanceMonth) - Convert.ToInt32(row["NoMonthDance"]) + 1;

                        if (Convert.ToInt32(row["NoMonthBus"]) <= Convert.ToInt32(BusMonth))
                            count2 = Convert.ToInt32(month) - Convert.ToInt32(BusMonth) - Convert.ToInt32(row["NoMonthBus"]) + 1;
                        if (Convert.ToInt32(feetype) == 11)
                        {
                            P = Convert.ToString((Convert.ToInt32(row["NoMonthBus"]) + Convert.ToInt32(row["BusMonth"])));
                            for (int i = Convert.ToInt32(row["BusMonth"]); i < Convert.ToInt32(P); i++)
                            {
                                if (Convert.ToInt32(P) > 12)
                                    xa = Convert.ToInt32(P) - 12;
                                else
                                    xa = Convert.ToInt32(P);
                                Q = operation.GetMonthDan(xa.ToString());
                            }
                            if (Convert.ToInt32(row["BusMonth"]) == Convert.ToInt32(P))
                                Q = operation.GetMonthDan(P);
                        }
                        else if (Convert.ToInt32(feetype) == 10)
                        {
                            P = Convert.ToString((Convert.ToInt32(row["NoMonthDance"]) + Convert.ToInt32(row["DanceMonth"])));
                            for (int i = Convert.ToInt32(row["DanceMonth"]); i < Convert.ToInt32(P); i++)
                            {
                                if (Convert.ToInt32(P) > 12)
                                    xa = Convert.ToInt32(P) - 12;
                                else
                                    xa = Convert.ToInt32(P);
                                Q = operation.GetMonthDan(xa.ToString());
                            }
                            if (Convert.ToInt32(row["DanceMonth"]) == Convert.ToInt32(P))
                                Q = operation.GetMonthDan(P);
                        }
                        #region

                        if (Convert.ToInt32(month) == 1)
                            if (((Convert.ToInt32(compmonth)) < 1 && Convert.ToInt32(feetype) == 3 && Convert.ToInt32(row["Isdiscount"]) != 1) || (Convert.ToInt32(row["NOMONTH"]) < 1 && Convert.ToInt32(feetype) == 9 && Convert.ToInt32(row["Isdiscount"]) != 1) ||
                                 ((Convert.ToInt32(row["NoMonthDance"]) + Convert.ToInt32(DanceMonth) - 1) < 1 && Convert.ToInt32(feetype) == 10) || ((Convert.ToInt32(BusMonth) + Convert.ToInt32(row["NoMonthBus"]) - 1) < 1 && Convert.ToInt32(feetype) == 11))
                            {
                                business.Name = Convert.ToString(row["name"]).ToUpper();
                                business.RollNumber = Convert.ToInt32(row["rn"]);
                                if (Convert.ToInt32(row["CompNoMonth"]) < a)
                                    business.ComputerFee = Convert.ToDecimal(row["Computer"]) * (a - Convert.ToInt32(row["CompNoMonth"]));
                                business.TermFee = Convert.ToDecimal(row["Term II Fee"]);
                                business.monthfee = Convert.ToDecimal(row["Monthfee"]) * count;
                                if (Convert.ToInt32(feetype) == 9)
                                    P = Convert.ToString(Convert.ToInt32(row["NOMONTH"]) + 1);
                                else if (Convert.ToInt32(feetype) == 3)
                                    P = Convert.ToString(Convert.ToInt32(compmonth) + 1);
                                else if (Convert.ToInt32(feetype) == 10)
                                    business.DanceFee = Convert.ToDecimal(row["DanceFee"] == "" ? "0" : row["DanceFee"] == null ? "0" : row["DanceFee"]) * count1;
                                else if (Convert.ToInt32(feetype) == 11)
                                    business.Busfee = Convert.ToDecimal(row["BusFee"] == "" ? "0" : row["BusFee"] == null ? "0" : row["BusFee"]) * count2;
                                if (Convert.ToInt32(feetype) == 3 || Convert.ToInt32(feetype) == 9)
                                    Q = operation.GetMMonth(P);
                                R = Convert.ToString(operation.GetMMonth("1"));
                                business.Destination = Q + "-" + R;
                                data.ImportRow(row); ilist.Add(business);
                            }
                        if (Convert.ToInt32(month) == 2)
                            if (((Convert.ToInt32(compmonth)) < 2 && Convert.ToInt32(feetype) == 3 && Convert.ToInt32(row["Isdiscount"]) != 1) || (Convert.ToInt32(row["NOMONTH"]) < 2 && Convert.ToInt32(feetype) == 9 && Convert.ToInt32(row["Isdiscount"]) != 1) ||
                                 ((Convert.ToInt32(row["NoMonthDance"]) + Convert.ToInt32(DanceMonth) - 1) < 2 && Convert.ToInt32(feetype) == 10) || ((Convert.ToInt32(BusMonth) + Convert.ToInt32(row["NoMonthBus"]) - 1) < 2 && Convert.ToInt32(feetype) == 11))
                            {
                                business.Name = Convert.ToString(row["name"]).ToUpper();
                                business.RollNumber = Convert.ToInt32(row["rn"]);
                                if (Convert.ToInt32(row["CompNoMonth"]) < a)
                                    business.ComputerFee = Convert.ToDecimal(row["Computer"]) * (a - Convert.ToInt32(row["CompNoMonth"]));
                                business.TermFee = Convert.ToDecimal(row["Term II Fee"]);
                                business.monthfee = Convert.ToDecimal(row["Monthfee"]) * count;
                                if (Convert.ToInt32(feetype) == 9)
                                    P = Convert.ToString(Convert.ToInt32(row["NOMONTH"]) + 1);
                                else if (Convert.ToInt32(feetype) == 3)
                                    P = Convert.ToString(Convert.ToInt32(compmonth) + 1);
                                else if (Convert.ToInt32(feetype) == 10)
                                    business.DanceFee = Convert.ToDecimal(row["DanceFee"] == "" ? "0" : row["DanceFee"] == null ? "0" : row["DanceFee"]) * count1;
                                else if (Convert.ToInt32(feetype) == 11)
                                    business.Busfee = Convert.ToDecimal(row["BusFee"] == "" ? "0" : row["BusFee"] == null ? "0" : row["BusFee"]) * count2;
                                if (Convert.ToInt32(feetype) == 3 || Convert.ToInt32(feetype) == 9)
                                    Q = operation.GetMMonth(P);
                                R = Convert.ToString(operation.GetMMonth("2"));
                                business.Destination = Q + "-" + R;
                                data.ImportRow(row); ilist.Add(business);
                            }
                        if (Convert.ToInt32(month) == 3)
                            if (((Convert.ToInt32(compmonth)) < 3 && Convert.ToInt32(feetype) == 3 && Convert.ToInt32(row["Isdiscount"]) != 1) || (Convert.ToInt32(row["NOMONTH"]) < 3 && Convert.ToInt32(feetype) == 9 && Convert.ToInt32(row["Isdiscount"]) != 1) ||
                                 ((Convert.ToInt32(row["NoMonthDance"]) + Convert.ToInt32(DanceMonth) - 1) < 3 && Convert.ToInt32(feetype) == 10) || ((Convert.ToInt32(BusMonth) + Convert.ToInt32(row["NoMonthBus"]) - 1) < 3 && Convert.ToInt32(feetype) == 11))
                            {
                                business.Name = Convert.ToString(row["name"]).ToUpper();
                                business.RollNumber = Convert.ToInt32(row["rn"]);
                                if (Convert.ToInt32(row["CompNoMonth"]) < a)
                                    business.ComputerFee = Convert.ToDecimal(row["Computer"]) * (a - Convert.ToInt32(row["CompNoMonth"]));
                                business.TermFee = Convert.ToDecimal(row["Term II Fee"]);
                                business.monthfee = Convert.ToDecimal(row["Monthfee"]) * count;
                                if (Convert.ToInt32(feetype) == 9)
                                    P = Convert.ToString(Convert.ToInt32(row["NOMONTH"]) + 1);
                                else if (Convert.ToInt32(feetype) == 3)
                                    P = Convert.ToString(Convert.ToInt32(compmonth) + 1);
                                else if (Convert.ToInt32(feetype) == 10)
                                    business.DanceFee = Convert.ToDecimal(row["DanceFee"] == "" ? "0" : row["DanceFee"] == null ? "0" : row["DanceFee"]) * count1;
                                else if (Convert.ToInt32(feetype) == 11)
                                    business.Busfee = Convert.ToDecimal(row["BusFee"] == "" ? "0" : row["BusFee"] == null ? "0" : row["BusFee"]) * count2;
                                if (Convert.ToInt32(feetype) == 3 || Convert.ToInt32(feetype) == 9)
                                    Q = operation.GetMMonth(P);
                                R = Convert.ToString(operation.GetMMonth("3"));
                                business.Destination = Q + "-" + R;
                                data.ImportRow(row); ilist.Add(business);
                            }
                        if (Convert.ToInt32(month) == 4)
                            if (((Convert.ToInt32(compmonth)) < 4 && Convert.ToInt32(feetype) == 3 && Convert.ToInt32(row["Isdiscount"]) != 1) || (Convert.ToInt32(row["NOMONTH"]) < 4 && Convert.ToInt32(feetype) == 9 && Convert.ToInt32(row["Isdiscount"]) != 1) ||
                                 ((Convert.ToInt32(row["NoMonthDance"]) + Convert.ToInt32(DanceMonth) - 1) < 4 && Convert.ToInt32(feetype) == 10) || ((Convert.ToInt32(BusMonth) + Convert.ToInt32(row["NoMonthBus"]) - 1) < 4 && Convert.ToInt32(feetype) == 11))
                            {
                                business.Name = Convert.ToString(row["name"]).ToUpper();
                                business.RollNumber = Convert.ToInt32(row["rn"]);
                                if (Convert.ToInt32(row["CompNoMonth"]) < a)
                                    business.ComputerFee = Convert.ToDecimal(row["Computer"]) * (a - Convert.ToInt32(row["CompNoMonth"]));
                                business.TermFee = Convert.ToDecimal(row["Term II Fee"]);
                                business.monthfee = Convert.ToDecimal(row["Monthfee"]) * count;
                                if (Convert.ToInt32(feetype) == 9)
                                    P = Convert.ToString(Convert.ToInt32(row["NOMONTH"]) + 1);
                                else if (Convert.ToInt32(feetype) == 3)
                                    P = Convert.ToString(Convert.ToInt32(compmonth) + 1);
                                else if (Convert.ToInt32(feetype) == 10)
                                    business.DanceFee = Convert.ToDecimal(row["DanceFee"] == "" ? "0" : row["DanceFee"] == null ? "0" : row["DanceFee"]) * count1;
                                else if (Convert.ToInt32(feetype) == 11)
                                    business.Busfee = Convert.ToDecimal(row["BusFee"] == "" ? "0" : row["BusFee"] == null ? "0" : row["BusFee"]) * count2;
                                if (Convert.ToInt32(feetype) == 3 || Convert.ToInt32(feetype) == 9)
                                    Q = operation.GetMMonth(P);
                                R = Convert.ToString(operation.GetMMonth("4"));
                                business.Destination = Q + "-" + R;
                                data.ImportRow(row); ilist.Add(business);
                            }
                        if (Convert.ToInt32(month) == 5)
                            if (((Convert.ToInt32(compmonth)) < 5 && Convert.ToInt32(feetype) == 3 && Convert.ToInt32(row["Isdiscount"]) != 1) || (Convert.ToInt32(row["NOMONTH"]) < 5 && Convert.ToInt32(feetype) == 9 && Convert.ToInt32(row["Isdiscount"]) != 1) ||
                                 ((Convert.ToInt32(row["NoMonthDance"]) + Convert.ToInt32(DanceMonth) - 1) < 5 && Convert.ToInt32(feetype) == 10) || ((Convert.ToInt32(BusMonth) + Convert.ToInt32(row["NoMonthBus"]) - 1) < 5 && Convert.ToInt32(feetype) == 11))
                            {
                                business.Name = Convert.ToString(row["name"]).ToUpper();
                                business.RollNumber = Convert.ToInt32(row["rn"]);
                                if (Convert.ToInt32(row["CompNoMonth"]) < a)
                                    business.ComputerFee = Convert.ToDecimal(row["Computer"]) * (a - Convert.ToInt32(row["CompNoMonth"]));
                                business.TermFee = Convert.ToDecimal(row["Term II Fee"]);
                                business.monthfee = Convert.ToDecimal(row["Monthfee"]) * count;
                                if (Convert.ToInt32(feetype) == 9)
                                    P = Convert.ToString(Convert.ToInt32(row["NOMONTH"]) + 1);
                                else if (Convert.ToInt32(feetype) == 3)
                                    P = Convert.ToString(Convert.ToInt32(compmonth) + 1);
                                else if (Convert.ToInt32(feetype) == 10)
                                    business.DanceFee = Convert.ToDecimal(row["DanceFee"] == "" ? "0" : row["DanceFee"] == null ? "0" : row["DanceFee"]) * count1;
                                else if (Convert.ToInt32(feetype) == 11)
                                    business.Busfee = Convert.ToDecimal(row["BusFee"] == "" ? "0" : row["BusFee"] == null ? "0" : row["BusFee"]) * count2;
                                if (Convert.ToInt32(feetype) == 3 || Convert.ToInt32(feetype) == 9)
                                    Q = operation.GetMMonth(P);
                                R = Convert.ToString(operation.GetMMonth("5"));
                                business.Destination = Q + "-" + R;
                                data.ImportRow(row); ilist.Add(business);
                            }
                        if (Convert.ToInt32(month) == 6)
                            if (((Convert.ToInt32(compmonth)) < 6 && Convert.ToInt32(feetype) == 3 && Convert.ToInt32(row["Isdiscount"]) != 1) || (Convert.ToInt32(row["NOMONTH"]) < 6 && Convert.ToInt32(feetype) == 9 && Convert.ToInt32(row["Isdiscount"]) != 1) ||
                                 ((Convert.ToInt32(row["NoMonthDance"]) + Convert.ToInt32(DanceMonth) - 1) < 6 && Convert.ToInt32(feetype) == 10) || ((Convert.ToInt32(BusMonth) + Convert.ToInt32(row["NoMonthBus"]) - 1) < 6 && Convert.ToInt32(feetype) == 11))
                            {
                                business.Name = Convert.ToString(row["name"]).ToUpper();
                                business.RollNumber = Convert.ToInt32(row["rn"]);
                                if (Convert.ToInt32(row["CompNoMonth"]) < a)
                                    business.ComputerFee = Convert.ToDecimal(row["Computer"]) * (a - Convert.ToInt32(row["CompNoMonth"]));
                                business.TermFee = Convert.ToDecimal(row["Term II Fee"]);
                                business.monthfee = Convert.ToDecimal(row["Monthfee"]) * count;
                                if (Convert.ToInt32(feetype) == 9)
                                    P = Convert.ToString(Convert.ToInt32(row["NOMONTH"]) + 1);
                                else if (Convert.ToInt32(feetype) == 3)
                                    P = Convert.ToString(Convert.ToInt32(compmonth) + 1);
                                else if (Convert.ToInt32(feetype) == 10)
                                    business.DanceFee = Convert.ToDecimal(row["DanceFee"] == "" ? "0" : row["DanceFee"] == null ? "0" : row["DanceFee"]) * count1;
                                else if (Convert.ToInt32(feetype) == 11)
                                    business.Busfee = Convert.ToDecimal(row["BusFee"] == "" ? "0" : row["BusFee"] == null ? "0" : row["BusFee"]) * count2;
                                if (Convert.ToInt32(feetype) == 3 || Convert.ToInt32(feetype) == 9)
                                    Q = operation.GetMMonth(P);
                                R = Convert.ToString(operation.GetMMonth("6"));
                                business.Destination = Q + "-" + R;
                                data.ImportRow(row); ilist.Add(business);
                            }
                        if (Convert.ToInt32(month) == 7)
                            if (((Convert.ToInt32(compmonth)) < 7 && Convert.ToInt32(feetype) == 3 && Convert.ToInt32(row["Isdiscount"]) != 1) || (Convert.ToDecimal(row["Term II"]) == 0 && Convert.ToInt32(feetype) == 4 && Convert.ToInt32(row["Isdiscount"]) != 1) || (Convert.ToInt32(row["NOMONTH"]) < 7 && Convert.ToInt32(feetype) == 9 && Convert.ToInt32(row["Isdiscount"]) != 1) ||
                                 ((Convert.ToInt32(row["NoMonthDance"]) + Convert.ToInt32(DanceMonth) - 1) < 7 && Convert.ToInt32(feetype) == 10) || ((Convert.ToInt32(BusMonth) + Convert.ToInt32(row["NoMonthBus"]) - 1) < 7 && Convert.ToInt32(feetype) == 11))
                            {
                                business.Name = Convert.ToString(row["name"]).ToUpper();
                                business.RollNumber = Convert.ToInt32(row["rn"]);
                                if (Convert.ToInt32(row["CompNoMonth"]) < a)
                                    business.ComputerFee = Convert.ToDecimal(row["Computer"]) * (a - Convert.ToInt32(row["CompNoMonth"]));
                                business.TermFee = Convert.ToDecimal(row["Term II Fee"]);
                                business.monthfee = Convert.ToDecimal(row["Monthfee"]) * count;
                                if (Convert.ToInt32(feetype) == 9)
                                    P = Convert.ToString(Convert.ToInt32(row["NOMONTH"]) + 1);
                                else if (Convert.ToInt32(feetype) == 3)
                                    P = Convert.ToString(Convert.ToInt32(compmonth) + 1);
                                else if (Convert.ToInt32(feetype) == 10)
                                    business.DanceFee = Convert.ToDecimal(row["DanceFee"] == "" ? "0" : row["DanceFee"] == null ? "0" : row["DanceFee"]) * count1;
                                else if (Convert.ToInt32(feetype) == 11)
                                    business.Busfee = Convert.ToDecimal(row["BusFee"] == "" ? "0" : row["BusFee"] == null ? "0" : row["BusFee"]) * count2;
                                if (Convert.ToInt32(feetype) == 3 || Convert.ToInt32(feetype) == 9)
                                    Q = operation.GetMMonth(P);
                                R = Convert.ToString(operation.GetMMonth("7"));
                                business.Destination = Q + "-" + R;
                                data.ImportRow(row); ilist.Add(business);
                            }
                        if (Convert.ToInt32(month) == 8)
                            if (((Convert.ToInt32(compmonth)) < 8 && Convert.ToInt32(feetype) == 3 && Convert.ToInt32(row["Isdiscount"]) != 1) || (Convert.ToDecimal(row["Term II"]) == 0 && Convert.ToInt32(feetype) == 4 && Convert.ToInt32(row["Isdiscount"]) != 1) || (Convert.ToInt32(row["NOMONTH"]) < 8 && Convert.ToInt32(feetype) == 9 && Convert.ToInt32(row["Isdiscount"]) != 1) ||
                                 ((Convert.ToInt32(row["NoMonthDance"]) + Convert.ToInt32(DanceMonth) - 1) < 8 && Convert.ToInt32(feetype) == 10) || ((Convert.ToInt32(BusMonth) + Convert.ToInt32(row["NoMonthBus"]) - 1) < 8 && Convert.ToInt32(feetype) == 11))
                            {
                                business.Name = Convert.ToString(row["name"]).ToUpper();
                                business.RollNumber = Convert.ToInt32(row["rn"]);
                                if (Convert.ToInt32(row["CompNoMonth"]) < a)
                                    business.ComputerFee = Convert.ToDecimal(row["Computer"]) * (a - Convert.ToInt32(row["CompNoMonth"]));
                                business.TermFee = Convert.ToDecimal(row["Term II Fee"]);
                                business.monthfee = Convert.ToDecimal(row["Monthfee"]) * count;
                                if (Convert.ToInt32(feetype) == 9)
                                    P = Convert.ToString(Convert.ToInt32(row["NOMONTH"]) + 1);
                                else if (Convert.ToInt32(feetype) == 3)
                                    P = Convert.ToString(Convert.ToInt32(compmonth) + 1);
                                else if (Convert.ToInt32(feetype) == 10)
                                    business.DanceFee = Convert.ToDecimal(row["DanceFee"] == "" ? "0" : row["DanceFee"] == null ? "0" : row["DanceFee"]) * count1;
                                else if (Convert.ToInt32(feetype) == 11)
                                    business.Busfee = Convert.ToDecimal(row["BusFee"] == "" ? "0" : row["BusFee"] == null ? "0" : row["BusFee"]) * count2;
                                if (Convert.ToInt32(feetype) == 3 || Convert.ToInt32(feetype) == 9)
                                    Q = operation.GetMMonth(P);
                                R = Convert.ToString(operation.GetMMonth("8"));
                                business.Destination = Q + "-" + R;
                                data.ImportRow(row); ilist.Add(business);
                            }
                        if (Convert.ToInt32(month) == 9)
                            if (((Convert.ToInt32(compmonth)) < 9 && Convert.ToInt32(feetype) == 3 && Convert.ToInt32(row["Isdiscount"]) != 1) || (Convert.ToDecimal(row["Term II"]) == 0 && Convert.ToInt32(feetype) == 4 && Convert.ToInt32(row["Isdiscount"]) != 1) || (Convert.ToInt32(row["NOMONTH"]) < 9 && Convert.ToInt32(feetype) == 9 && Convert.ToInt32(row["Isdiscount"]) != 1) ||
                                 ((Convert.ToInt32(row["NoMonthDance"]) + Convert.ToInt32(DanceMonth) - 1) < 9 && Convert.ToInt32(feetype) == 10) || ((Convert.ToInt32(BusMonth) + Convert.ToInt32(row["NoMonthBus"]) - 1) < 9 && Convert.ToInt32(feetype) == 11))
                            {
                                business.Name = Convert.ToString(row["name"]).ToUpper();
                                business.RollNumber = Convert.ToInt32(row["rn"]);
                                if (Convert.ToInt32(row["CompNoMonth"]) < a)
                                    business.ComputerFee = Convert.ToDecimal(row["Computer"]) * (a - Convert.ToInt32(row["CompNoMonth"]));
                                business.TermFee = Convert.ToDecimal(row["Term II Fee"]);
                                business.monthfee = Convert.ToDecimal(row["Monthfee"]) * count;
                                if (Convert.ToInt32(feetype) == 9)
                                    P = Convert.ToString(Convert.ToInt32(row["NOMONTH"]) + 1);
                                else if (Convert.ToInt32(feetype) == 3)
                                    P = Convert.ToString(Convert.ToInt32(compmonth) + 1);
                                else if (Convert.ToInt32(feetype) == 10)
                                    business.DanceFee = Convert.ToDecimal(row["DanceFee"] == "" ? "0" : row["DanceFee"] == null ? "0" : row["DanceFee"]) * count1;
                                else if (Convert.ToInt32(feetype) == 11)
                                    business.Busfee = Convert.ToDecimal(row["BusFee"] == "" ? "0" : row["BusFee"] == null ? "0" : row["BusFee"]) * count2;
                                if (Convert.ToInt32(feetype) == 3 || Convert.ToInt32(feetype) == 9)
                                    Q = operation.GetMMonth(P);
                                R = Convert.ToString(operation.GetMMonth("9"));
                                business.Destination = Q + "-" + R;
                                data.ImportRow(row); ilist.Add(business);
                            }
                        if (Convert.ToInt32(month) == 10)
                            if (((Convert.ToInt32(compmonth)) < 10 && Convert.ToInt32(feetype) == 3 && Convert.ToInt32(row["Isdiscount"]) != 1) || (Convert.ToDecimal(row["Term II"]) == 0 && Convert.ToInt32(feetype) == 4 && Convert.ToInt32(row["Isdiscount"]) != 1) || (Convert.ToInt32(row["NOMONTH"]) < 10 && Convert.ToInt32(feetype) == 9 && Convert.ToInt32(row["Isdiscount"]) != 1) ||
                                 ((Convert.ToInt32(row["NoMonthDance"]) + Convert.ToInt32(DanceMonth) - 1) < 10 && Convert.ToInt32(feetype) == 10) || ((Convert.ToInt32(BusMonth) + Convert.ToInt32(row["NoMonthBus"]) - 1) < 10 && Convert.ToInt32(feetype) == 11))
                            {
                                business.Name = Convert.ToString(row["name"]).ToUpper();
                                business.RollNumber = Convert.ToInt32(row["rn"]);
                                if (Convert.ToInt32(row["CompNoMonth"]) < a)
                                    business.ComputerFee = Convert.ToDecimal(row["Computer"]) * (a - Convert.ToInt32(row["CompNoMonth"]));
                                business.TermFee = Convert.ToDecimal(row["Term II Fee"]);
                                business.monthfee = Convert.ToDecimal(row["Monthfee"]) * count;
                                if (Convert.ToInt32(feetype) == 9)
                                    P = Convert.ToString(Convert.ToInt32(row["NOMONTH"]) + 1);
                                else if (Convert.ToInt32(feetype) == 3)
                                    P = Convert.ToString(Convert.ToInt32(compmonth) + 1);
                                else if (Convert.ToInt32(feetype) == 10)
                                    business.DanceFee = Convert.ToDecimal(row["DanceFee"] == "" ? "0" : row["DanceFee"] == null ? "0" : row["DanceFee"]) * count1;
                                else if (Convert.ToInt32(feetype) == 11)
                                    business.Busfee = Convert.ToDecimal(row["BusFee"] == "" ? "0" : row["BusFee"] == null ? "0" : row["BusFee"]) * count2;
                                if (Convert.ToInt32(feetype) == 3 || Convert.ToInt32(feetype) == 9)
                                    Q = operation.GetMMonth(P);
                                R = Convert.ToString(operation.GetMMonth("10"));
                                business.Destination = Q + "-" + R;
                                data.ImportRow(row); ilist.Add(business);
                            }
                        if (Convert.ToInt32(month) == 11)
                            if (((Convert.ToInt32(compmonth)) < 11 && Convert.ToInt32(feetype) == 3 && Convert.ToInt32(row["Isdiscount"]) != 1) || (Convert.ToDecimal(row["Term II"]) == 0 && Convert.ToInt32(feetype) == 4 && Convert.ToInt32(row["Isdiscount"]) != 1) || (Convert.ToInt32(row["NOMONTH"]) < 11 && Convert.ToInt32(feetype) == 9 && Convert.ToInt32(row["Isdiscount"]) != 1) ||
                                 ((Convert.ToInt32(row["NoMonthDance"]) + Convert.ToInt32(DanceMonth) - 1) < 11 && Convert.ToInt32(feetype) == 10) || ((Convert.ToInt32(BusMonth) + Convert.ToInt32(row["NoMonthBus"]) - 1) < 11 && Convert.ToInt32(feetype) == 11))
                            {
                                business.Name = Convert.ToString(row["name"]).ToUpper();
                                business.RollNumber = Convert.ToInt32(row["rn"]);
                                if (Convert.ToInt32(row["CompNoMonth"]) < a)
                                    business.ComputerFee = Convert.ToDecimal(row["Computer"]) * (a - Convert.ToInt32(row["CompNoMonth"]));
                                business.TermFee = Convert.ToDecimal(row["Term II Fee"]);
                                business.monthfee = Convert.ToDecimal(row["Monthfee"]) * count;
                                if (Convert.ToInt32(feetype) == 9)
                                    P = Convert.ToString(Convert.ToInt32(row["NOMONTH"]) + 1);
                                else if (Convert.ToInt32(feetype) == 3)
                                    P = Convert.ToString(Convert.ToInt32(compmonth) + 1);
                                else if (Convert.ToInt32(feetype) == 10)
                                    business.DanceFee = Convert.ToDecimal(row["DanceFee"] == "" ? "0" : row["DanceFee"] == null ? "0" : row["DanceFee"]) * count1;
                                else if (Convert.ToInt32(feetype) == 11)
                                    business.Busfee = Convert.ToDecimal(row["BusFee"] == "" ? "0" : row["BusFee"] == null ? "0" : row["BusFee"]) * count2;
                                if (Convert.ToInt32(feetype) == 3 || Convert.ToInt32(feetype) == 9)
                                    Q = operation.GetMMonth(P);
                                R = Convert.ToString(operation.GetMMonth("11"));
                                business.Destination = Q + "-" + R;
                                data.ImportRow(row); ilist.Add(business);
                            }
                        if (Convert.ToInt32(month) == 12)
                            if (((Convert.ToInt32(compmonth)) < 12 && Convert.ToInt32(feetype) == 3 && Convert.ToInt32(row["Isdiscount"]) != 1) || (Convert.ToDecimal(row["Term II"]) == 0 && Convert.ToInt32(feetype) == 4 && Convert.ToInt32(row["Isdiscount"]) != 1) || (Convert.ToInt32(row["NOMONTH"]) < 12 && Convert.ToInt32(feetype) == 9 && Convert.ToInt32(row["Isdiscount"]) != 1) ||
                                 ((Convert.ToInt32(row["NoMonthDance"]) + Convert.ToInt32(DanceMonth) - 1) < 12 && Convert.ToInt32(feetype) == 10) || ((Convert.ToInt32(BusMonth) + Convert.ToInt32(row["NoMonthBus"]) - 1) < 12 && Convert.ToInt32(feetype) == 11))
                            {
                                business.Name = Convert.ToString(row["name"]).ToUpper();
                                business.RollNumber = Convert.ToInt32(row["rn"]);
                                if (Convert.ToInt32(row["CompNoMonth"]) < a)
                                    business.ComputerFee = Convert.ToDecimal(row["Computer"]) * (a - Convert.ToInt32(row["CompNoMonth"]));
                                business.TermFee = Convert.ToDecimal(row["Term II Fee"]);
                                business.monthfee = Convert.ToDecimal(row["Monthfee"]) * count;
                                if (Convert.ToInt32(feetype) == 9)
                                    P = Convert.ToString(Convert.ToInt32(row["NOMONTH"]) + 1);
                                else if (Convert.ToInt32(feetype) == 3)
                                    P = Convert.ToString(Convert.ToInt32(compmonth) + 1);
                                else if (Convert.ToInt32(feetype) == 10)
                                    business.DanceFee = Convert.ToDecimal(row["DanceFee"] == "" ? "0" : row["DanceFee"] == null ? "0" : row["DanceFee"]) * count1;
                                else if (Convert.ToInt32(feetype) == 11)
                                    business.Busfee = Convert.ToDecimal(row["BusFee"] == "" ? "0" : row["BusFee"] == null ? "0" : row["BusFee"]) * count2;
                                if (Convert.ToInt32(feetype) == 3 || Convert.ToInt32(feetype) == 9)
                                    Q = operation.GetMMonth(P);
                                R = Convert.ToString(operation.GetMMonth("12"));
                                business.Destination = Q + "-" + R;
                                data.ImportRow(row); ilist.Add(business);
                            }

                        string strResults = "", sem = ""; int x = 0;

                        DataTable type = operation.GetTable4Command(string.Format(@"Select  isnull(max(Exams),0) Exams,isnull(min(Exams),0) Examss from tblfeemaster where fee_type=13 and isnull(isbounced,0)=0 and
                        applicant_no={0} and acadmic_year={1} and isnull(Exams,0)!=0", Convert.ToString(row["ID"]), Convert.ToInt32(HttpContext.Current.Session["year"])));

                        string feexam = type.Rows[0]["Examss"] + "," + type.Rows[0]["Exams"];

                        string admexam = operation.ExecuteScalar4Command(string.Format(@"select   isnull(exam,'') exam2  from tbladmissionfeemaster 
                        where acadmic_year={0} and applicant_type='{1}'",
                                    Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(row["ID"])));
                        string[] exam1 = feexam.Split(','); string[] exam2 = admexam.Split(',');

                        string[] addexam = exam2.Concat(exam1).ToArray();
                        int addexamLength = addexam.Length;
                        if (Convert.ToInt32(feetype) == 13)
                        {
                            foreach (string exm in addexam)
                            {
                                if ((exm == "" || exm == "0") && Convert.ToString(month) == "14")
                                    addexamLength = 1;
                                else if (Convert.ToString(month) == "14")
                                    x = 2;
                                if ((exm != "2") && Convert.ToString(month) == "15")
                                    addexamLength = 1;
                                else if (exm == "2" && Convert.ToString(month) == "15")
                                    x = 2;
                            }
                            if ((addexamLength == 1 && x != 2) || (addexamLength == 1 && x != 2))
                            {
                                if (Convert.ToString(month) == "14")
                                    strResults = "Sem-I";
                                else if (Convert.ToString(month) == "15")
                                    strResults = "Sem-II";
                                business.Name = Convert.ToString(row["name"]).ToUpper();
                                business.RollNumber = Convert.ToInt32(row["rn"]);
                                business.ExamFee = Convert.ToDecimal(row["Examfee"]);
                                business.Source = strResults;
                                data.ImportRow(row); ilist.Add(business);
                            }
                        }

                        #endregion
                    }
                    if (data.Rows.Count > 0)
                    {
                        DataView dvfilter = new DataView(data);
                        int ii = 0;
                        DataTable dt = dvfilter.ToTable(true, "ID", "STD");
                        foreach (DataRow rows in dt.Rows)
                        {
                            ii++;
                            DataView dvstudentwise = new DataView();
                            dvstudentwise = new DataView(data, " ID='" + Convert.ToString(rows["ID"]) + "' and STD='" + ClassID + "' ", "RN", DataViewRowState.OriginalRows);
                            DataRow rrow = dta.NewRow();

                            foreach (DataRow rr in dvstudentwise.ToTable().Rows)
                            {
                                rrow[0] = rr["ID"]; rrow[1] = rr["Name"]; rrow[2] = rr["Standard"]; rrow[3] = rr["RN"];
                                rrow[4] = business.Destination; rrow[5] = business.monthfee; rrow[6] = business.Destination;
                                rrow[7] = business.ComputerFee; rrow[8] = business.Source; rrow[9] = business.ExamFee;
                                rrow[10] = business.TermFee; rrow[11] = Convert.ToString(ii); rrow[12] = business.Destination;
                                rrow[13] = business.DanceFee; rrow[14] = business.Destination; rrow[15] = business.Busfee;
                                rrow[16] = decimal.Round(Convert.ToDecimal(business.InstallmentFee), 2);
                            }
                            dta.Rows.Add(rrow);
                        }
                    }
                }
                dtrow = dta;
                DataTable dtRemoveDuplicate = new DataTable();
                dta = DeleteDuplicateFromDataTable(dta, "StudentCode");

                HttpContext.Current.Session["dt"] = data;
                if (Convert.ToInt32(feetype) == 3)
                    data = dtrow.DefaultView.ToTable(true, "Sr No", "Name", "STD", "Roll No", "Computer", "Computer Fee");
                else if (Convert.ToInt32(feetype) == 4)
                    data = dtrow.DefaultView.ToTable(true, "Sr No", "Name", "STD", "Roll No", "Term-II");
                else if (Convert.ToInt32(feetype) == 9)
                    data = dtrow.DefaultView.ToTable(true, "Sr No", "Name", "STD", "Roll No", "Tuition", "Tuition Fee");
                else if (Convert.ToInt32(feetype) == 10)
                    data = dtrow.DefaultView.ToTable(true, "Sr No", "Name", "STD", "Roll No", "Dance", "Dance Fee");
                else if (Convert.ToInt32(feetype) == 11)
                    data = dtrow.DefaultView.ToTable(true, "Sr No", "Name", "STD", "Roll No", "Bus", "Bus Fee");
                else if (Convert.ToInt32(feetype) == 13)
                    data = dtrow.DefaultView.ToTable(true, "Sr No", "Name", "STD", "Roll No", "Exam", "Exam Fee");
                else if (Convert.ToInt32(feetype) == 12)
                    data = dtrow.DefaultView.ToTable(true, "Sr No", "Name", "STD", "Roll No", "Installment Fee");
                HttpContext.Current.Session["dt"] = data;
            }
        }
        catch (Exception ex)
        {

        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetIndividualPendingfeesall(string batchcode, string ClassID, string Division, string Applicant, string month, string feetype)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        DataTable dtadmission = new DataTable(); DataTable dtadmin = new DataTable(); DataTable dtrow = new DataTable(); DataTable dta = new DataTable();
        try
        {
            string[] parmaName = { "@Year", "@student", "@batchcode", "@Class_Name", "@Division", "@FeeTye" };
            object[] parmValue = { HttpContext.Current.Session["Year"], Applicant.ToLower().Trim() == "yyy" ? "" : Applicant, batchcode == "yyy" ? "" : batchcode, ClassID == "0" ? "" : ClassID, Division, feetype };
            dtadmin = operation.GetTable("[SP_AllFeePending]", parmaName, parmValue);
            if (dtadmin.Rows.Count > 0)
            {
                DataTable data = new DataTable();
                data = dtadmin.Clone();
                Int32 BusMonth = 0, DanceMonth = 0, compmonth = 0, ii = 0, count = 0, counts = 0, a = 0;
                string P = "0", Q = "0", R = "0", M = "0", N = "0";
                dta.Columns.AddRange(new DataColumn[]
                                {
                                new DataColumn("StudentCode"), new DataColumn("Name"),  new DataColumn("STD"),         new DataColumn("Roll No"),        //3
                                new DataColumn("Tuition"),     new DataColumn("Tuition Fee"),  new DataColumn("Computer"),    new DataColumn("Computer Fee"),   //7          
                                new DataColumn("Exam"),        new DataColumn("Exam Fee"), new DataColumn("Term-II Fee"), new DataColumn("Sr No"),//11
                                });
                foreach (DataRow row in dtadmin.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    decimal dtr = 0, strInstall = 0; string T = "";



                    #region Computer

                    if (Convert.ToInt32(row["CompMonth"]) == 1)
                    {
                        compmonth = Convert.ToInt32(row["CompNoMonth"]);
                        if (Convert.ToInt32(month) == 1) a = 1; else if (Convert.ToInt32(month) == 2) a = 2; else if (Convert.ToInt32(month) == 3) a = 3; else if (Convert.ToInt32(month) == 4) a = 4; else if (Convert.ToInt32(month) == 5) a = 5; else if (Convert.ToInt32(month) == 6) a = 6; else if (Convert.ToInt32(month) == 7) a = 7; else if (Convert.ToInt32(month) == 8) a = 8; else if (Convert.ToInt32(month) == 9) a = 9; else if (Convert.ToInt32(month) == 10) a = 10; else if (Convert.ToInt32(month) == 11) a = 11; else if (Convert.ToInt32(month) == 12) a = 12;
                    }
                    else if (Convert.ToInt32(row["CompMonth"]) == 2)
                    {
                        compmonth = Convert.ToInt32(row["CompNoMonth"]) * 3;
                        if (Convert.ToInt32(month) == 1 || Convert.ToInt32(month) == 2 || Convert.ToInt32(month) == 3) a = 1; else if (Convert.ToInt32(month) == 4 || Convert.ToInt32(month) == 5 || Convert.ToInt32(month) == 6) a = 2; else if (Convert.ToInt32(month) == 7 || Convert.ToInt32(month) == 8 || Convert.ToInt32(month) == 9) a = 3; else if (Convert.ToInt32(month) == 10 || Convert.ToInt32(month) == 11 || Convert.ToInt32(month) == 12) a = 4;
                    }
                    else if (Convert.ToInt32(row["CompMonth"]) == 3)
                    {
                        compmonth = Convert.ToInt32(row["CompNoMonth"]) * 6;
                        if (Convert.ToInt32(month) == 1 || Convert.ToInt32(month) == 2 || Convert.ToInt32(month) == 3 || Convert.ToInt32(month) == 4 || Convert.ToInt32(month) == 5 || Convert.ToInt32(month) == 6) a = 1; else if (Convert.ToInt32(month) == 7 || Convert.ToInt32(month) == 8 || Convert.ToInt32(month) == 9 || Convert.ToInt32(month) == 10 || Convert.ToInt32(month) == 11 || Convert.ToInt32(month) == 12) a = 2;
                    }
                    else if (Convert.ToInt32(row["CompMonth"]) == 4)
                    {
                        compmonth = Convert.ToInt32(row["CompNoMonth"]) * 12; a = 1;
                    }
                    
                    if (Convert.ToInt32(row["CompMonth"]) != 0)
                    {
                        if (Convert.ToInt32(row["NOMONTH"]) < Convert.ToInt32(month))
                            count = Convert.ToInt32(month) - Convert.ToInt32(row["NOMONTH"]);
                        else
                            count = 0;
                    }
                    else
                        count = 0;

                    #endregion

                    #region Exam
                    if (Convert.ToDecimal(row["Examfee"]) != 0)
                    {
                        string strResults = ""; int x = 0;

                        string type = operation.ExecuteScalar4Command(string.Format(@"Select  max(Exams) Exams from tblfeemaster where fee_type=13 and isnull(isbounced,0)=0 and
                        applicant_no={0} and acadmic_year={1}", Convert.ToString(row["ID"]), Convert.ToInt32(HttpContext.Current.Session["year"])));
                        string types = operation.ExecuteScalar4Command(string.Format(@"Select  min(Exams) Exams from tblfeemaster where fee_type=13 and isnull(isbounced,0)=0 and
                        applicant_no={0} and acadmic_year={1} and Exams!=0", Convert.ToString(row["ID"]), Convert.ToInt32(HttpContext.Current.Session["year"])));
                        string feexam = types + ',' + type;

                        string admexam = operation.ExecuteScalar4Command(string.Format(@"select  isnull(exam,'') exam2  from tbladmissionfeemaster 
                        where acadmic_year={0} and applicant_type='{1}' and iscancelled=0",
                                    Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(row["ID"])));

                        string[] exam1 = feexam.Split(','); string[] exam2 = admexam.Split(',');

                        string[] addexam = exam2.Concat(exam1).ToArray();

                        int addexamLength = addexam.Length;
                        foreach (string exm in addexam)
                        {
                            if (exm == "" || exm == "0")
                                addexamLength = 1;
                            else if (exm == "1")
                                x = 2;
                            else if (exm == "2")
                                x = 3;
                        }
                        if (addexamLength == 1 && (x != 2 && x != 3))
                            strResults = "Sem-I & Sem-II";
                        else if (addexamLength == 1 && (x == 2 && x != 3))
                            strResults = "Sem-II";
                        else
                            strResults = "--";

                        if (addexamLength == 1 && (x != 2 && x != 3))
                            business.ExamFee = Convert.ToDecimal(row["Examfee"]) * 2;
                        else if (addexamLength == 1 && (x == 2 && x != 3))
                            business.ExamFee = Convert.ToDecimal(row["Examfee"]);
                        else
                            business.ExamFee = dtr;

                        business.Source = strResults;
                    }
                    else
                    {
                        business.ExamFee = dtr;
                        business.Source = "--";
                    }
                    #endregion

                    DataTable dft = operation.GetTable4Command(string.Format(@"select isnull(b.net_fee,0) Netfee,b.Total_Fee,isnull(b.balance_fee,0) Balance_Fee ,isnull(b.Discount_Fee,0) Discount_Fee,isnull(b.TrustDiscount,0) TrustDiscount,
b.fee_paid +(select ISNULL(sum(installmentfee),0) from tblfeemaster where Applicant_No='{1}' and Acadmic_Year={0} and isnull(isbounced,0)!=1) 'paidfee'
from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c
where convert(varchar,b.batch_code) =convert(varchar,c.batchcode) and convert(varchar,student_code)=applicant_type and 
ispassed=0 and b.acadmic_year={0} and ltrim(rtrim(b.class_name))=ltrim(rtrim(c.batch_for)) and isnull(iscancelled,0)=0  
and b.acadmic_year=c.acadmic_year and Applicant_type='{1}'", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(row["ID"])));

                    decimal discountamt = 0;
                    if (Convert.ToDecimal(dft.Rows[0]["TrustDiscount"]) == 2)
                        discountamt = (Convert.ToDecimal(dft.Rows[0]["Discount_Fee"]) / 100) * Convert.ToDecimal(dft.Rows[0]["Total_Fee"]);
                    else if (Convert.ToDecimal(dft.Rows[0]["TrustDiscount"]) == 1)
                        discountamt = Convert.ToDecimal(dft.Rows[0]["Discount_Fee"]);

                    if (Convert.ToInt32(row["Isdiscount"]) != 1)
                        strInstall = Convert.ToDecimal(dft.Rows[0]["Netfee"]) - (Convert.ToDecimal(dft.Rows[0]["paidfee"]) + Convert.ToDecimal(discountamt));
                   
                    #region

                    if (Convert.ToInt32(month) == 1)
                        if (((Convert.ToInt32(compmonth)) < 1 && Convert.ToInt32(row["Isdiscount"]) != 1) || (Convert.ToInt32(row["NOMONTH"]) < 1 && Convert.ToInt32(row["Isdiscount"]) != 1))
                        {
                            business.Name = Convert.ToString(row["name"]).ToUpper();
                            business.RollNumber = Convert.ToInt32(row["rn"]);
                            if (Convert.ToInt32(compmonth) < 1 && Convert.ToInt32(row["CompNoMonth"]) < a)
                                business.ComputerFee = Convert.ToDecimal(row["Computer"]) * (a - Convert.ToInt32(row["CompNoMonth"]));
                            else
                                business.ComputerFee = dtr;
                            if (Convert.ToInt32(row["NOMONTH"]) < 1)
                                business.monthfee = Convert.ToDecimal(row["Monthfee"]) * count;
                            else
                                business.monthfee = dtr;
                            business.TermFee = dtr;
                            business.InstallmentFee = strInstall;
                            N = Convert.ToString(Convert.ToInt32(compmonth) + 1);
                            M = operation.GetMMonth(N);
                            P = Convert.ToString(Convert.ToInt32(row["NOMONTH"]) + 1);
                            Q = operation.GetMMonth(P);
                            R = Convert.ToString(operation.GetMMonth("1"));
                            business.Destination = Q + "-" + R;
                            if (Convert.ToInt32(compmonth) < 1)
                                business.UniformType = M + "-" + R;
                            else
                                business.UniformType = "0";
                            data.ImportRow(row); ilist.Add(business);
                        }
                    if (Convert.ToInt32(month) == 2)
                        if (((Convert.ToInt32(compmonth)) < 2 && Convert.ToInt32(row["Isdiscount"]) != 1) || (Convert.ToInt32(row["NOMONTH"]) < 2 && Convert.ToInt32(row["Isdiscount"]) != 1))
                        {
                            business.Name = Convert.ToString(row["name"]).ToUpper();
                            business.RollNumber = Convert.ToInt32(row["rn"]);
                            if (Convert.ToInt32(compmonth) < 2 && Convert.ToInt32(row["CompNoMonth"]) < a)
                                business.ComputerFee = Convert.ToDecimal(row["Computer"]) * (a - Convert.ToInt32(row["CompNoMonth"]));
                            else
                                business.ComputerFee = dtr;
                            if (Convert.ToInt32(row["NOMONTH"]) < 2)
                                business.monthfee = Convert.ToDecimal(row["Monthfee"]) * count;
                            else
                                business.monthfee = dtr;
                            business.InstallmentFee = strInstall;
                            N = Convert.ToString(Convert.ToInt32(compmonth) + 1);
                            M = operation.GetMMonth(N);
                            business.TermFee = dtr;
                            P = Convert.ToString(Convert.ToInt32(row["NOMONTH"]) + 1);
                            Q = operation.GetMMonth(P);
                            R = Convert.ToString(operation.GetMMonth("2"));
                            business.Destination = Q + "-" + R;
                            if (Convert.ToInt32(compmonth) < 2)
                                business.UniformType = M + "-" + R;
                            else
                                business.UniformType = "0";
                            data.ImportRow(row); ilist.Add(business);
                        }
                    if (Convert.ToInt32(month) == 3)
                        if (((Convert.ToInt32(compmonth)) < 3 && Convert.ToInt32(row["Isdiscount"]) != 1) || (Convert.ToInt32(row["NOMONTH"]) < 3 && Convert.ToInt32(row["Isdiscount"]) != 1))
                        {
                            business.Name = Convert.ToString(row["name"]).ToUpper();
                            business.RollNumber = Convert.ToInt32(row["rn"]);
                            if (Convert.ToInt32(compmonth) < 3 && Convert.ToInt32(row["CompNoMonth"]) < a)
                                business.ComputerFee = Convert.ToDecimal(row["Computer"]) * (a - Convert.ToInt32(row["CompNoMonth"]));
                            else
                                business.ComputerFee = dtr;
                            if (Convert.ToInt32(row["NOMONTH"]) < 3)
                                business.monthfee = Convert.ToDecimal(row["Monthfee"]) * count;
                            else
                                business.monthfee = dtr;
                            business.TermFee = dtr;
                            business.InstallmentFee = strInstall;
                            N = Convert.ToString(Convert.ToInt32(compmonth) + 1);
                            M = operation.GetMMonth(N);
                            P = Convert.ToString(Convert.ToInt32(row["NOMONTH"]) + 1);
                            Q = operation.GetMMonth(P);
                            R = Convert.ToString(operation.GetMMonth("3"));
                            business.Destination = Q + "-" + R;
                            if (Convert.ToInt32(compmonth) < 3)
                                business.UniformType = M + "-" + R;
                            else
                                business.UniformType = "0";
                            data.ImportRow(row); ilist.Add(business);
                        }
                    if (Convert.ToInt32(month) == 4)
                        if (((Convert.ToInt32(compmonth)) < 4 && Convert.ToInt32(row["Isdiscount"]) != 1) || (Convert.ToInt32(row["NOMONTH"]) < 4 && Convert.ToInt32(row["Isdiscount"]) != 1))
                        {
                            business.Name = Convert.ToString(row["name"]).ToUpper();
                            business.RollNumber = Convert.ToInt32(row["rn"]);
                            if (Convert.ToInt32(compmonth) < 4 && Convert.ToInt32(row["CompNoMonth"]) < a)
                                business.ComputerFee = Convert.ToDecimal(row["Computer"]) * (a - Convert.ToInt32(row["CompNoMonth"]));
                            else
                                business.ComputerFee = dtr;
                            if (Convert.ToInt32(row["NOMONTH"]) < 4)
                                business.monthfee = Convert.ToDecimal(row["Monthfee"]) * count;
                            else
                                business.monthfee = dtr;
                            business.TermFee = dtr;
                            business.InstallmentFee = strInstall;
                            N = Convert.ToString(Convert.ToInt32(compmonth) + 1);
                            M = operation.GetMMonth(N);
                            P = Convert.ToString(Convert.ToInt32(row["NOMONTH"]) + 1);
                            Q = operation.GetMMonth(P);
                            R = Convert.ToString(operation.GetMMonth("4"));
                            business.Destination = Q + "-" + R;
                            if (Convert.ToInt32(compmonth) < 4)
                                business.UniformType = M + "-" + R;
                            else
                                business.UniformType = "0";
                            data.ImportRow(row); ilist.Add(business);
                        }
                    if (Convert.ToInt32(month) == 5)
                        if (((Convert.ToInt32(compmonth)) < 5 && Convert.ToInt32(row["Isdiscount"]) != 1) || (Convert.ToInt32(row["NOMONTH"]) < 5 && Convert.ToInt32(row["Isdiscount"]) != 1))
                        {
                            business.Name = Convert.ToString(row["name"]).ToUpper();
                            business.RollNumber = Convert.ToInt32(row["rn"]);
                            if (Convert.ToInt32(compmonth) < 5 && Convert.ToInt32(row["CompNoMonth"]) < a)
                                business.ComputerFee = Convert.ToDecimal(row["Computer"]) * (a - Convert.ToInt32(row["CompNoMonth"]));
                            else
                                business.ComputerFee = dtr;
                            if (Convert.ToInt32(row["NOMONTH"]) < 5)
                                business.monthfee = Convert.ToDecimal(row["Monthfee"]) * count;
                            else
                                business.monthfee = dtr;
                            business.TermFee = dtr;
                            business.InstallmentFee = strInstall;
                            N = Convert.ToString(Convert.ToInt32(compmonth) + 1);
                            M = operation.GetMMonth(N);
                            P = Convert.ToString(Convert.ToInt32(row["NOMONTH"]) + 1);
                            Q = operation.GetMMonth(P);
                            R = Convert.ToString(operation.GetMMonth("5"));
                            business.Destination = Q + "-" + R;
                            if (Convert.ToInt32(compmonth) < 5)
                                business.UniformType = M + "-" + R;
                            else
                                business.UniformType = "0";
                            data.ImportRow(row); ilist.Add(business);
                        }
                    if (Convert.ToInt32(month) == 6)
                        if (((Convert.ToInt32(compmonth)) < 6 && Convert.ToInt32(row["Isdiscount"]) != 1) || (Convert.ToInt32(row["NOMONTH"]) < 6 && Convert.ToInt32(row["Isdiscount"]) != 1))
                        {
                            business.Name = Convert.ToString(row["name"]).ToUpper();
                            business.RollNumber = Convert.ToInt32(row["rn"]);
                            if (Convert.ToInt32(compmonth) < 6 && Convert.ToInt32(row["CompNoMonth"]) < a)
                                business.ComputerFee = Convert.ToDecimal(row["Computer"]) * (a - Convert.ToInt32(row["CompNoMonth"]));
                            else
                                business.ComputerFee = dtr;
                            if (Convert.ToInt32(row["NOMONTH"]) < 6)
                                business.monthfee = Convert.ToDecimal(row["Monthfee"]) * count;
                            else
                                business.monthfee = dtr;
                            business.TermFee = dtr;
                            business.InstallmentFee = strInstall;
                            N = Convert.ToString(Convert.ToInt32(compmonth) + 1);
                            M = operation.GetMMonth(N);
                            P = Convert.ToString(Convert.ToInt32(row["NOMONTH"]) + 1);
                            Q = operation.GetMMonth(P);
                            R = Convert.ToString(operation.GetMMonth("6"));
                            business.Destination = Q + "-" + R;
                            if (Convert.ToInt32(compmonth) < 6)
                                business.UniformType = M + "-" + R;
                            else
                                business.UniformType = "0";
                            data.ImportRow(row); ilist.Add(business);
                        }
                    if (Convert.ToInt32(month) == 7)
                        if (((Convert.ToInt32(compmonth)) < 7 && Convert.ToInt32(row["Isdiscount"]) != 1) || (Convert.ToDecimal(row["Term II"]) == 0 && Convert.ToInt32(row["Isdiscount"]) != 1) || (Convert.ToInt32(row["NOMONTH"]) < 7 && Convert.ToInt32(row["Isdiscount"]) != 1))
                        {
                            business.Name = Convert.ToString(row["name"]).ToUpper();
                            business.RollNumber = Convert.ToInt32(row["rn"]);
                            if (Convert.ToInt32(compmonth) < 7 && Convert.ToInt32(row["CompNoMonth"]) < a)
                                business.ComputerFee = Convert.ToDecimal(row["Computer"]) * (a - Convert.ToInt32(row["CompNoMonth"]));
                            else
                                business.ComputerFee = dtr;
                            if (Convert.ToDecimal(row["Term II"]) == 0)
                                business.TermFee = Convert.ToDecimal(row["Term II Fee"]);
                            else
                                business.TermFee = dtr;
                            if (Convert.ToInt32(row["NOMONTH"]) < 7)
                                business.monthfee = Convert.ToDecimal(row["Monthfee"]) * count;
                            else
                                business.monthfee = dtr;
                            business.InstallmentFee = strInstall;
                            N = Convert.ToString(Convert.ToInt32(compmonth) + 1);
                            M = operation.GetMMonth(N);
                            P = Convert.ToString(Convert.ToInt32(row["NOMONTH"]) + 1);
                            Q = operation.GetMMonth(P);
                            R = Convert.ToString(operation.GetMMonth("7"));
                            business.Destination = Q + "-" + R;
                            if (Convert.ToInt32(compmonth) < 7)
                                business.UniformType = M + "-" + R;
                            else
                                business.UniformType = "0";
                            data.ImportRow(row); ilist.Add(business);
                        }
                    if (Convert.ToInt32(month) == 8)
                        if (((Convert.ToInt32(compmonth)) < 8 && Convert.ToInt32(row["Isdiscount"]) != 1) ||
                            (Convert.ToDecimal(row["Term II"]) == 0 && Convert.ToInt32(row["Isdiscount"]) != 1) || (Convert.ToInt32(row["NOMONTH"]) < 8 && Convert.ToInt32(row["Isdiscount"]) != 1))
                        {
                            business.Name = Convert.ToString(row["name"]).ToUpper();
                            business.RollNumber = Convert.ToInt32(row["rn"]);
                            if (Convert.ToInt32(compmonth) < 8 && Convert.ToInt32(row["CompNoMonth"]) < a)
                                business.ComputerFee = Convert.ToDecimal(row["Computer"]) * (a - Convert.ToInt32(row["CompNoMonth"]));
                            else
                                business.ComputerFee = dtr;
                            if (Convert.ToDecimal(row["Term II"]) == 0)
                                business.TermFee = Convert.ToDecimal(row["Term II Fee"]);
                            else
                                business.TermFee = dtr;
                            if (Convert.ToInt32(row["NOMONTH"]) < 8)
                                business.monthfee = Convert.ToDecimal(row["Monthfee"]) * count;
                            else
                                business.monthfee = dtr;
                            business.InstallmentFee = strInstall;
                            N = Convert.ToString(Convert.ToInt32(compmonth) + 1);
                            M = operation.GetMMonth(N);
                            P = Convert.ToString(Convert.ToInt32(row["NOMONTH"]) + 1);
                            Q = operation.GetMMonth(P);
                            R = Convert.ToString(operation.GetMMonth("8"));
                            business.Destination = Q + "-" + R;
                            if (Convert.ToInt32(compmonth) < 8)
                                business.UniformType = M + "-" + R;
                            else
                                business.UniformType = "0";
                            data.ImportRow(row); ilist.Add(business);
                        }
                    if (Convert.ToInt32(month) == 9)
                        if (((Convert.ToInt32(compmonth)) < 9 && Convert.ToInt32(row["Isdiscount"]) != 1) ||
                            (Convert.ToDecimal(row["Term II"]) == 0 && Convert.ToInt32(row["Isdiscount"]) != 1) || (Convert.ToInt32(row["NOMONTH"]) < 9 && Convert.ToInt32(row["Isdiscount"]) != 1))
                        {
                            business.Name = Convert.ToString(row["name"]).ToUpper();
                            business.RollNumber = Convert.ToInt32(row["rn"]);
                            if (Convert.ToInt32(compmonth) < 9 && Convert.ToInt32(row["CompNoMonth"]) < a)
                                business.ComputerFee = Convert.ToDecimal(row["Computer"]) * (a - Convert.ToInt32(row["CompNoMonth"]));
                            else
                                business.ComputerFee = dtr;
                            if (Convert.ToDecimal(row["Term II"]) == 0)
                                business.TermFee = Convert.ToDecimal(row["Term II Fee"]);
                            else
                                business.TermFee = dtr;
                            if (Convert.ToInt32(row["NOMONTH"]) < 9)
                                business.monthfee = Convert.ToDecimal(row["Monthfee"]) * count;
                            else
                                business.monthfee = dtr;
                            business.InstallmentFee = strInstall;
                            N = Convert.ToString(Convert.ToInt32(compmonth) + 1);
                            M = operation.GetMMonth(N);
                            P = Convert.ToString(Convert.ToInt32(row["NOMONTH"]) + 1);
                            Q = operation.GetMMonth(P);
                            R = Convert.ToString(operation.GetMMonth("9"));
                            business.Destination = Q + "-" + R;
                            if (Convert.ToInt32(compmonth) < 9)
                                business.UniformType = M + "-" + R;
                            else
                                business.UniformType = "0";
                            data.ImportRow(row); ilist.Add(business);
                        }
                    if (Convert.ToInt32(month) == 10)
                        if (((Convert.ToInt32(compmonth)) < 10 && Convert.ToInt32(row["Isdiscount"]) != 1) ||
                            (Convert.ToDecimal(row["Term II"]) == 0 && Convert.ToInt32(row["Isdiscount"]) != 1) || (Convert.ToInt32(row["NOMONTH"]) < 10 && Convert.ToInt32(row["Isdiscount"]) != 1))
                        {
                            business.Name = Convert.ToString(row["name"]).ToUpper();
                            business.RollNumber = Convert.ToInt32(row["rn"]);
                            if (Convert.ToInt32(compmonth) < 10 && Convert.ToInt32(row["CompNoMonth"]) < a)
                                business.ComputerFee = Convert.ToDecimal(row["Computer"]) * (a - Convert.ToInt32(row["CompNoMonth"]));
                            else
                                business.ComputerFee = dtr;
                            if (Convert.ToDecimal(row["Term II"]) == 0)
                                business.TermFee = Convert.ToDecimal(row["Term II Fee"]);
                            else
                                business.TermFee = dtr;
                            if (Convert.ToInt32(row["NOMONTH"]) < 10)
                                business.monthfee = Convert.ToDecimal(row["Monthfee"]) * count;
                            else
                                business.monthfee = dtr;
                            business.InstallmentFee = strInstall;
                            N = Convert.ToString(Convert.ToInt32(compmonth) + 1);
                            M = operation.GetMMonth(N);
                            P = Convert.ToString(Convert.ToInt32(row["NOMONTH"]) + 1);
                            Q = operation.GetMMonth(P);
                            R = Convert.ToString(operation.GetMMonth("10"));
                            business.Destination = Q + "-" + R;
                            if (Convert.ToInt32(compmonth) < 10)
                                business.UniformType = M + "-" + R;
                            else
                                business.UniformType = "0";
                            data.ImportRow(row); ilist.Add(business);
                        }
                    if (Convert.ToInt32(month) == 11)
                        if (((Convert.ToInt32(compmonth)) < 11 && Convert.ToInt32(row["Isdiscount"]) != 1) ||
                            (Convert.ToDecimal(row["Term II"]) == 0 && Convert.ToInt32(row["Isdiscount"]) != 1) || (Convert.ToInt32(row["NOMONTH"]) < 11 && Convert.ToInt32(row["Isdiscount"]) != 1))
                        {
                            business.Name = Convert.ToString(row["name"]).ToUpper();
                            business.RollNumber = Convert.ToInt32(row["rn"]);
                            if (Convert.ToInt32(compmonth) < 11 && Convert.ToInt32(row["CompNoMonth"]) < a)
                                business.ComputerFee = Convert.ToDecimal(row["Computer"]) * (a - Convert.ToInt32(row["CompNoMonth"]));
                            else
                                business.ComputerFee = dtr;
                            if (Convert.ToDecimal(row["Term II"]) == 0)
                                business.TermFee = Convert.ToDecimal(row["Term II Fee"]);
                            else
                                business.TermFee = dtr;
                            if (Convert.ToInt32(row["NOMONTH"]) < 11)
                                business.monthfee = Convert.ToDecimal(row["Monthfee"]) * count;
                            else
                                business.monthfee = dtr;
                            business.InstallmentFee = strInstall;
                            N = Convert.ToString(Convert.ToInt32(compmonth) + 1);
                            M = operation.GetMMonth(N);
                            P = Convert.ToString(Convert.ToInt32(row["NOMONTH"]) + 1);
                            Q = operation.GetMMonth(P);
                            R = Convert.ToString(operation.GetMMonth("11"));
                            business.Destination = Q + "-" + R;
                            if (Convert.ToInt32(compmonth) < 11)
                                business.UniformType = M + "-" + R;
                            else
                                business.UniformType = "0";
                            data.ImportRow(row); ilist.Add(business);
                        }
                    if (Convert.ToInt32(month) == 12)
                        if (((Convert.ToInt32(compmonth)) < 12 && Convert.ToInt32(row["Isdiscount"]) != 1) ||
                            (Convert.ToDecimal(row["Term II"]) == 0 && Convert.ToInt32(row["Isdiscount"]) != 1) || (Convert.ToInt32(row["NOMONTH"]) < 12 && Convert.ToInt32(row["Isdiscount"]) != 1))
                        {
                            business.Name = Convert.ToString(row["name"]).ToUpper();
                            business.RollNumber = Convert.ToInt32(row["rn"]);
                            if (Convert.ToInt32(compmonth) < 12 && Convert.ToInt32(row["CompNoMonth"]) < a)
                                business.ComputerFee = Convert.ToDecimal(row["Computer"]) * (a - Convert.ToInt32(row["CompNoMonth"]));
                            else
                                business.ComputerFee = dtr;
                            if (Convert.ToDecimal(row["Term II"]) == 0)
                                business.TermFee = Convert.ToDecimal(row["Term II Fee"]);
                            else
                                business.TermFee = dtr;
                            if (Convert.ToInt32(row["NOMONTH"]) < 12)
                                business.monthfee = Convert.ToDecimal(row["Monthfee"]) * count;
                            else
                                business.monthfee = dtr;
                           
                            business.InstallmentFee = strInstall;
                            N = Convert.ToString(Convert.ToInt32(compmonth) + 1);
                            M = operation.GetMMonth(N);
                            P = Convert.ToString(Convert.ToInt32(row["NOMONTH"]) + 1);
                            Q = operation.GetMMonth(P);
                            R = Convert.ToString(operation.GetMMonth("12"));
                            business.Destination = Q + "-" + R;
                            if (Convert.ToInt32(compmonth) < 12)
                                business.UniformType = M + "-" + R;
                            else
                                business.UniformType = "0";
                            data.ImportRow(row); ilist.Add(business);
                        }

                    #endregion

                    if (data.Rows.Count > 0)
                    {
                        DataView dvfilter = new DataView(data);

                        DataTable dt = dvfilter.ToTable(true, "ID", "STD");
                        foreach (DataRow rows in dt.Rows)
                        {
                            ii++;
                            DataView dvstudentwise = new DataView();
                            dvstudentwise = new DataView(data, " ID='" + Convert.ToString(rows["ID"]) + "' and STD='" + ClassID + "' ", "RN", DataViewRowState.OriginalRows);
                            DataRow rrow = dta.NewRow();

                            foreach (DataRow rr in dvstudentwise.ToTable().Rows)
                            {
                                rrow[0] = rr["ID"]; rrow[1] = rr["Name"]; rrow[2] = rr["Standard"]; rrow[3] = rr["RN"];
                                rrow[4] = business.Destination; rrow[5] = business.monthfee; rrow[6] = business.UniformType;
                                rrow[7] = business.ComputerFee; rrow[8] = business.Source; rrow[9] = business.ExamFee;
                                rrow[10] = business.TermFee; rrow[11] = Convert.ToString(ii);
                            }
                            dta.Rows.Add(rrow);
                        }
                    }
                }
                dtrow = dta;
                DataTable dtRemoveDuplicate = new DataTable();
                dta = DeleteDuplicateFromDataTable(dta, "StudentCode");
                data = dtrow.DefaultView.ToTable(true, "Sr No", "Name", "STD", "Roll No", "Tuition", "Tuition Fee", "Computer", "Computer Fee", "Term-II Fee", "Exam", "Exam Fee");
                HttpContext.Current.Session["dt"] = data;
                //HttpContext.Current.Session["Reportid"] = "2";
            }
        }
        catch (Exception ex)
        {

        }
        return ilist;
    }

    public static DataTable DeleteDuplicateFromDataTable(DataTable dtDuplicate, string columnName)
    {
        DataTable finaldt = dtDuplicate;
        try
        {
            Hashtable hashT = new Hashtable();
            ArrayList arrDuplicate = new ArrayList();
            foreach (DataRow row in dtDuplicate.Rows)
            {
                if (hashT.Contains(row[columnName]))
                    arrDuplicate.Add(row);
                else
                    hashT.Add(row[columnName], string.Empty);
            }
            foreach (DataRow row in arrDuplicate)
                finaldt.Rows.Remove(row);
        }
        catch (Exception e)
        {
        }
        return finaldt;
    }
}
