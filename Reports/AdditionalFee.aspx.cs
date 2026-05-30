using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Data;
using System.Globalization;
using System.Collections;

public partial class Reports_SummaryReports : System.Web.UI.Page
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

    }

    [WebMethod]
    public static List<BusinessEntities> feedetails(string startdate, string enddate, string student, string batchcode, string ClassID, string Division)
    {

        OperationClass operation = new OperationClass();
        DataTable dta = new DataTable();
        DataTable Dfee = new DataTable();
        DataTable d = new DataTable();
        decimal totalAdmission = 0;
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "", condition1 = "", orderClause = "", conn = "", conn1 = "";

            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();

            if (startdate != "" && enddate == "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                condition = condition + " and  DATEDIFF(d,convert(varchar,a.Admission_Date,101),'" + startdate + "')=0";
                orderClause = " order by aconvert(varchar,a.Admission_Date,103) asc";
            }
            if (startdate != "" && enddate != "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");

                conn = condition + " and  DATEDIFF(d,convert(varchar,a.Admission_Date,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.Admission_Date,101),'" + enddate + "')>=0";
                conn1 = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101),'" + enddate + "')>=0";
                orderClause = " order by convert(varchar,a.Admission_Date,103) asc";
            }
            if (student != "")
            {
                if (student.ToLower() != "yyy")
                {
                    condition = condition + " and  rtrim(ltrim(lower(applicant_type))) ='" + student.ToLower().Trim() + "'";
                    condition1 = condition1 + " and  rtrim(ltrim(lower(applicant_no))) ='" + student.ToLower().Trim() + "'";
                }
                orderClause = "  order by batch_id asc";

            }
            if (batchcode != "")
            {
                if (batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select")
                {
                    condition = condition + " and convert(varchar,a.batch_code) in (select distinct BatchCode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                    condition1 = condition1 + " and convert(varchar,a.batch_code) in (select distinct BatchCode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                }
                orderClause = " order by convert(varchar,a.Admission_Date,103) asc";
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
            DataTable dtadmin = new DataTable();

            string did = string.Format(@"select distinct a.batch_code,a.class_name,a.division,roman_keyword+'/'+a.division std
from tbladmissionfeemaster a,tblclassmaster b
where a.acadmic_year={0} {1} and a.acadmic_year=b.acadmic_year and a.class_name=b.class_name and lower(Applicant_type)!='new'
order by batch_code,class_name,division asc  ", Convert.ToInt32(HttpContext.Current.Session["year"]), condition);
            DataTable Data = operation.GetTable4Command(did);

            int op = 1;
            if (Data.Rows.Count > 0)
            {
                dta.Columns.AddRange(new DataColumn[]
                                {
                                new DataColumn("Sr no"), new DataColumn("Batch"),  new DataColumn("Standard") ,               //2
                                new DataColumn("Admission"),     new DataColumn("Computer"),    new DataColumn("IDCard"),    new DataColumn("Installment Fee"),   //6        
                                new DataColumn("Book"),        new DataColumn("Uniform"), new DataColumn("Exam"), new DataColumn("Other"),//10
                                new DataColumn("Bus"),
                                });
                DataTable data1 = new DataTable();
                //data1 = Data.Clone();

                DataView dvfilter = new DataView(Data);
                int counts = 1; decimal TotalAmt = 0, PaidAmt = 0;
                DataTable dt = dvfilter.ToTable(true, "batch_code", "class_name", "division");
                foreach (DataRow rows in dt.Rows)
                {
                    DataView dvstudentwise = new DataView();
                    if (ClassID != "0" && ClassID != "Select")
                        dvstudentwise = new DataView(Data, " batch_code='" + Convert.ToString(rows["batch_code"]) + "' and class_name='" + ClassID + "' ", "division", DataViewRowState.OriginalRows);
                    else
                        dvstudentwise = new DataView(Data, " batch_code='" + Convert.ToString(rows["batch_code"]) + "'", "division", DataViewRowState.OriginalRows);

                    string insertment = string.Format(@"select distinct batch_code, a.class_name,a.division,
(select ISNULL(SUM(Addmission_Fee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0)AdmissionFee,

(select ISNULL(SUM(formfee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new'  and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0) FormFee,
((select ISNULL(SUM(Bookfee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0)+
 (select ISNULL(SUM(ExamFee),0)-ISNULL(SUM(penalty_amount),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=9 and Class_ID='{0}' and Division='{1}' {4}   and ISNULL(Isbounced,0)=0))ExamFee,

(select ISNULL(SUM(IDCard),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0) IDcard,

((select ISNULL(SUM(uniform_fee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0)+
 (select (ISNULL(SUM(uniform_fee),0)) -ISNULL(SUM(penalty_amount),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=5 and Class_ID='{0}' and Division='{1}' {4}   and ISNULL(Isbounced,0)=0)) uniformfee,

((select ISNULL(SUM(ITLabfee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0)+
 (select ISNULL(SUM(computer_fee),0)-ISNULL(SUM(penalty_amount),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=9 and Class_ID='{0}' and Division='{1}' {4}   and ISNULL(Isbounced,0)=0))labfee,

((select isnull(sum(book_fee),0)* isnull(sum(noofbookset),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0)+
(select (isnull(sum(book_fee),0)*isnull(sum(no_of_set),0)) -isnull(sum(penalty_amount),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=6 and Class_ID='{0}' and Division='{1}' {4}   and ISNULL(Isbounced,0)=0)) bookfee,
 
(select ISNULL(SUM(installmentfee),0)-ISNULL(SUM(penalty_amount),0) from tblfeemaster where fee_type=12 and Acadmic_Year={2} and Class_name='{0}' and Division='{1}' {4}   and IsCancelled=0) installmentfee,

(select ISNULL(SUM(bus_fee),0)-ISNULL(SUM(penalty_amount),0) from tblfeemaster where fee_type=11 and Acadmic_Year={2} and Class_name='{0}' and Division='{1}' {4}   and IsCancelled=0)busfee,

(select isnull(sum(other_fee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0) otherfee
            from tbladmissionfeemaster a where Acadmic_Year={2} and iscancelled=0 and Class_name='{0}'", Convert.ToString(rows["class_name"]), Convert.ToString(rows["division"]), Convert.ToInt32(HttpContext.Current.Session["year"]), conn, conn1);



                    Dfee = operation.GetTable4Command(insertment);
                    if (Dfee.Rows.Count > 0)
                    {
                        DataRow row = dta.NewRow();
                        row[4] = "0"; row[5] = "0"; row[6] = "0"; row[7] = "0"; row[8] = "0"; row[9] = "0"; row[10] = "0";
                        row[11] = "0";
                        foreach (DataRow rr in dvstudentwise.ToTable().Rows)
                        {
                            row[0] = op++; row[1] = rr["batch_code"]; row[2] = rr["std"];
                            row[3] = Convert.ToDecimal(Dfee.Rows[0]["AdmissionFee"]);
                            row[4] = Convert.ToDecimal(Dfee.Rows[0]["labfee"]);
                            row[5] = Convert.ToDecimal(Dfee.Rows[0]["IDcard"]);
                            row[6] = Convert.ToDecimal(Dfee.Rows[0]["installmentfee"]);
                            row[7] = Convert.ToDecimal(Dfee.Rows[0]["bookfee"]);
                            row[8] = Convert.ToDecimal(Dfee.Rows[0]["uniformfee"]);
                            row[9] = Convert.ToDecimal(Dfee.Rows[0]["ExamFee"]);
                            row[10] = Convert.ToDecimal(Dfee.Rows[0]["otherfee"]);
                            row[11] = Convert.ToDecimal(Dfee.Rows[0]["busfee"]);
                            row[12] = Convert.ToDecimal(Dfee.Rows[0]["Smart"]);
                            row[13] = Convert.ToDecimal(Dfee.Rows[0]["Lab"]);
                            row[14] = Convert.ToDecimal(Dfee.Rows[0]["Snack"]);

                        }
                        dta.Rows.Add(row);
                    }
                }
                int cnt = 0;
                decimal GrandAdmission = 0, total = 0, GrandIDCard = 0, p = 0, m = 0, q = 0, r = 0, s = 0, t = 0, u = 0, v = 0, w = 0, x=0, y=0, z=0, totalpaid = 0, totalbus = 0, totalinstallment = 0, totalother = 0, totalbook = 0, totalcomputer = 0, totalIdCard = 0, totalexam = 0, totaluniform = 0, totalSmart = 0, totalLab = 0, totalSnack = 0;
                foreach (DataRow row in dta.Rows)
                {


                    cnt += 1;
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.SrNo = cnt;


                    p = Convert.ToDecimal(row["Admission"]);
                    bussiness.GrandAdmission = p;

                    m = Convert.ToDecimal(row["IDCard"]);
                    bussiness.GrandIDCard = m;

                    q = Convert.ToDecimal(row["Uniform"]);
                    bussiness.GrandUniform = q;

                    r = Convert.ToDecimal(row["Exam"]);
                    bussiness.GrandExam = r;

                    s = Convert.ToDecimal(row["computer"]);
                    bussiness.GrandComputer = s;

                    t = Convert.ToDecimal(row["Book"]);
                    bussiness.GrandBook = t;

                    u = Convert.ToDecimal(row["Installment Fee"]);
                    bussiness.Grandsport = u;

                    v = Convert.ToDecimal(row["Bus"]);
                    bussiness.GrandBus = v;

                    //bussiness.BankName = Convert.ToString(row["division"]);
                    bussiness.strClass = Convert.ToString(row["standard"]);
                    // bussiness.Division = Convert.ToString(row["Batch"]);

                    w = Convert.ToDecimal(row["Other"]);
                    bussiness.GrandOther = w;

                    x = Convert.ToDecimal(row["Smart"]);
                    bussiness.GrandAdmission = x;

                    y = Convert.ToDecimal(row["Lab"]);
                    bussiness.GrandAdmission = y;

                    z = Convert.ToDecimal(row["Snack"]);
                    bussiness.GrandAdmission = z;


                    ilist.Add(bussiness);


                    totalAdmission += Convert.ToDecimal(row["Admission"]);
                    bussiness.AdmissionFee = totalAdmission;

                    totalcomputer += Convert.ToDecimal(row["computer"]);
                    bussiness.ComputerFee = totalcomputer;

                    totalIdCard += Convert.ToDecimal(row["IDCard"]);
                    bussiness.IDCardFee = totalIdCard;

                    totalexam += Convert.ToDecimal(row["Exam"]);
                    bussiness.ExamFee = totalexam;


                    totaluniform += Convert.ToDecimal(row["Uniform"]);
                    bussiness.GrandTermI = totaluniform;


                    totalbook += Convert.ToDecimal(row["Book"]);
                    bussiness.bookfees = totalbook;

                    totalother += Convert.ToDecimal(row["Other"]);
                    bussiness.OtherFee = totalother;

                    totalinstallment += Convert.ToDecimal(row["Installment Fee"]);
                    bussiness.InstallmentFee = totalinstallment;

                    totalbus += Convert.ToDecimal(row["Bus"]);
                    bussiness.Busfee = totalbus;

                    totalbus += Convert.ToDecimal(row["Smart"]);
                    bussiness.Busfee = totalSmart;

                    totalbus += Convert.ToDecimal(row["Lab"]);
                    bussiness.Busfee = totalLab;

                    totalbus += Convert.ToDecimal(row["Snack"]);
                  //  totalSmart = 0, totalLab = 0, totalSnack = 0;
                    bussiness.Busfee = totalSnack;

                    totalpaid = Convert.ToDecimal(totalAdmission + totalcomputer + totalIdCard + totalexam + totaluniform + totalbook + totalother + totalinstallment + totalbus + totalSmart + totalLab + totalSnack);

                    bussiness.TotalFee = totalpaid;

                    total = Convert.ToDecimal(m + p + q + r + s + t + u + v + w +x +y +z);

                    bussiness.GrandTotalFee = total;

                    //data1.ImportRow(row);


                }


                DataTable dtrow = dta;
                HttpContext.Current.Session["dt"] = dtrow;





                //d = dta.DefaultView.ToTable(true, "Sr no", "Batch", "Standard", "Admission", "Computer", "IDCard", "InstallmentFee", "uniformfee", "Book", "Uniform", "Exam", "Other", "Bus");
                //HttpContext.Current.Session["dt"] = d;


            }
        }
        catch (Exception ex)
        {
            return null;
        }

        return ilist;





    }


    //code by vicky

    [WebMethod]
    public static List<BusinessEntities> summaryfeedetails(string startdate, string enddate, string student, string batchcode, string ClassID, string Division)
    {
        OperationClass operation = new OperationClass();
        DataTable dta = new DataTable();
        DataTable Dfee = new DataTable();
        DataTable Dfee1 = new DataTable();
        DataTable d = new DataTable();
        DataTable Data = new DataTable();
        decimal totalAdmission = 0;
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "", condition1 = "", orderClause = "", conn = "", conn1 = "", conn2 = "";
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();
            string stdate = "", eddate = "";
            HttpContext.Current.Session["stdate"] = startdate;
            HttpContext.Current.Session["eddate"] = enddate;
            if (startdate != "" && enddate == "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");
                condition = condition + " and  DATEDIFF(d,convert(varchar,a.Created_On,101),'" + startdate + "')=0";
                orderClause = " order by aconvert(varchar,a.Admission_Date,103) asc";
            }
            if (startdate != "" && enddate != "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");
                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");
                conn = condition + " and  DATEDIFF(d,convert(varchar,a.Created_On,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.Created_On,101),'" + enddate + "')>=0";
                conn2 = condition + " and  DATEDIFF(d,convert(varchar,d.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,d.created_on,101),'" + enddate + "')>=0";
                conn1 = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101),'" + enddate + "')>=0";
                orderClause = " order by convert(varchar,a.Admission_Date,103) asc";
            }
            if (student != "")
            {
                if (student.ToLower() != "yyy")
                {
                    condition = condition + " and  rtrim(ltrim(lower(applicant_type))) ='" + student.ToLower().Trim() + "'";
                    condition1 = condition1 + " and  rtrim(ltrim(lower(applicant_no))) ='" + student.ToLower().Trim() + "'";
                }
                orderClause = "  order by batch_id asc";
            }
            if (batchcode != "")
            {
                if (batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select")
                {
                    condition = condition + " and convert(varchar,a.batch_code) in (select distinct BatchCode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                    condition1 = condition1 + " and convert(varchar,a.batch_code) in (select distinct BatchCode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                }
                orderClause = " order by convert(varchar,a.Admission_Date,103) asc";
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
            DataTable dtadmin = new DataTable();
            if (student.ToUpper() != "YYY" && batchcode.ToUpper() != "YYY")
            {
                string did = string.Format(@"select distinct a.batch_code,a.class_name,a.division,roman_keyword+'/'+a.division std
from tbladmissionfeemaster a,tblclassmaster b
where a.acadmic_year={0} {1} and a.acadmic_year=b.acadmic_year and a.class_name=b.class_name and lower(Applicant_type)!='new'
order by batch_code,class_name,division asc  ", Convert.ToInt32(HttpContext.Current.Session["year"]), condition);
                Data = operation.GetTable4Command(did);
            }
            else
            {
                string did = string.Format(@"select distinct top 1(a.batch_code),a.class_name,a.division,roman_keyword+'/'+a.division std
from tbladmissionfeemaster a,tblclassmaster b
where a.acadmic_year={0} {1} and a.acadmic_year=b.acadmic_year and a.class_name=b.class_name and lower(Applicant_type)!='new'
order by batch_code,class_name,division asc  ", Convert.ToInt32(HttpContext.Current.Session["year"]), condition);
                Data = operation.GetTable4Command(did);
            }

            int op = 1;
            if (Data.Rows.Count > 0)
            {
                dta.Columns.AddRange(new DataColumn[]
                                {
                                new DataColumn("Sr no"),new DataColumn("Date"), new DataColumn("Batch"),  new DataColumn("Standard") , new DataColumn("Name"), //4              
                                new DataColumn("Admission"),     new DataColumn("AdmissionFee"), new DataColumn("Computer"), new DataColumn("Exam"),   new DataColumn("Uniform"), //9
                                new DataColumn("Book"),   new DataColumn("Otherfee"), new DataColumn("Installment Fee"),new DataColumn("Bus"),//13
                                new DataColumn("DanceFee"),new DataColumn("AdditionalFee"),new DataColumn("LateFees"),new DataColumn("ChequeBounce"), new DataColumn("Smart"),//18
                                new DataColumn("Lab"),new DataColumn("Snack"), new DataColumn("Tuition"), new DataColumn("TermI"),   new DataColumn("TermII")//23
                                });
                //dta.Columns.AddRange(new DataColumn[]
                //                {
                //                new DataColumn("Sr no"), new DataColumn("Batch"),  new DataColumn("Standard") ,new DataColumn("Name"),               //2
                //                new DataColumn("Admission"),     new DataColumn("Computer"),    new DataColumn("IDCard"),    new DataColumn("Installment Fee"),   //6        
                //                new DataColumn("Book"),        new DataColumn("Uniform"), new DataColumn("Exam"), new DataColumn("Other"),//10
                //                new DataColumn("Bus"), new DataColumn("FormFee"), new DataColumn("division"), new DataColumn("AdmissionFee"), 
                //                });
                DataTable data1 = new DataTable();
                //data1 = Data.Clone();

                DataView dvfilter = new DataView(Data);
                int counts = 1; decimal TotalAmt = 0, PaidAmt = 0;
                DataTable dt = dvfilter.ToTable(true, "batch_code", "class_name", "division");
                foreach (DataRow rows in dt.Rows)
                {
                    string insertment = "";
                    DataView dvstudentwise = new DataView();
                    if (ClassID != "0" && ClassID != "Select")
                        dvstudentwise = new DataView(Data, " batch_code='" + Convert.ToString(rows["batch_code"]) + "' and class_name='" + ClassID + "' ", "division", DataViewRowState.OriginalRows);
                    else
                        dvstudentwise = new DataView(Data, " batch_code='" + Convert.ToString(rows["batch_code"]) + "'", "division", DataViewRowState.OriginalRows);

                    //                    string insertment = string.Format(@"select distinct batch_code, a.class_name,a.division,
                    //(select ISNULL(SUM(Addmission_Fee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0)AdmissionFee,
                    //
                    //(select ISNULL(SUM(formfee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new'  and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0) FormFee,
                    //((select ISNULL(SUM(Bookfee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0)+
                    // (select ISNULL(SUM(ExamFee),0)-ISNULL(SUM(penalty_amount),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=9 and Class_ID='{0}' and Division='{1}' {4}   and ISNULL(Isbounced,0)=0))ExamFee,
                    //
                    //(select ISNULL(SUM(IDCard),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0) IDcard,
                    //
                    //((select ISNULL(SUM(uniform_fee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0)+
                    // (select (ISNULL(SUM(uniform_fee),0)) -ISNULL(SUM(penalty_amount),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=5 and Class_ID='{0}' and Division='{1}' {4}   and ISNULL(Isbounced,0)=0)) uniformfee,
                    //
                    //((select ISNULL(SUM(ITLabfee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0)+
                    // (select ISNULL(SUM(computer_fee),0)-ISNULL(SUM(penalty_amount),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=9 and Class_ID='{0}' and Division='{1}' {4}   and ISNULL(Isbounced,0)=0))labfee,
                    //
                    //((select isnull(sum(book_fee),0)* isnull(sum(noofbookset),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0)+
                    //(select (isnull(sum(book_fee),0)*isnull(sum(convert(int,no_of_set)),0)) -isnull(sum(penalty_amount),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=6 and Class_ID='{0}' and Division='{1}' {4}   and ISNULL(Isbounced,0)=0)) bookfee,
                    // 
                    //(select ISNULL(SUM(installmentfee),0)-ISNULL(SUM(penalty_amount),0) from tblfeemaster where fee_type=12 and Acadmic_Year={2} and Class_name='{0}' and Division='{1}' {4}   and IsCancelled=0) installmentfee,
                    //
                    //(select ISNULL(SUM(bus_fee),0)-ISNULL(SUM(penalty_amount),0) from tblfeemaster where fee_type=11 and Acadmic_Year={2} and Class_name='{0}' and Division='{1}' {4}   and IsCancelled=0)busfee,
                    //
                    //(select isnull(sum(other_fee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0) otherfee
                    //            from tbladmissionfeemaster a where Acadmic_Year={2} and iscancelled=0 and Class_name='{0}'", Convert.ToString(rows["class_name"]), Convert.ToString(rows["division"]), Convert.ToInt32(HttpContext.Current.Session["year"]), conn,conn1);

                    if (student.ToUpper() == "YYY" && batchcode.ToUpper() == "YYY")
                    {
                        //                        DataTable totalstudent = operation.GetTable4Command(string.Format(@"select Applicant_type,Class_name,
                        //Division from tbladmissionfeemaster where Acadmic_Year={0} and Applicant_type!='NEW' and  
                        //DATEDIFF(d,convert(varchar,Admission_Date,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,Admission_Date,101),'" + enddate + "')>=0 order by Created_On", Convert.ToString(HttpContext.Current.Session["Year"]), batchcode, ClassID, Division));
                        DataTable totalstudent = operation.GetTable4Command(string.Format(@"select distinct(a.Applicant_type) as Applicant_type,a.Class_name,a.Division from tbladmissionfeemaster a,tblfeemaster b
where a.Acadmic_Year={0} and a.Applicant_type!='NEW' and  a.acadmic_year=b.acadmic_year and 
DATEDIFF(d,convert(varchar,a.Admission_Date,101),'" + startdate + "' )<=0 and DATEDIFF(d,convert(varchar,a.Admission_Date,101),'" + enddate + "')>=0 union select distinct(b.applicant_no) as Applicant_type,b.Class_ID as Class_name,b.Division from tbladmissionfeemaster a,tblfeemaster b where a.Acadmic_Year={0} and a.Applicant_type!='NEW' and  a.acadmic_year=b.acadmic_year and DATEDIFF(d,convert(varchar,b.Created_On,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,b.Created_On,101),'" + enddate + "')>=0 and b.applicant_no not in (select distinct(a.Applicant_type) as Applicant_type from tbladmissionfeemaster a,tblfeemaster b where a.Acadmic_Year=5 and a.Applicant_type!='NEW' and  a.acadmic_year=b.acadmic_year and DATEDIFF(d,convert(varchar,a.Admission_Date,101),'11/28/2016')<=0 and DATEDIFF(d,convert(varchar,a.Admission_Date,101),'11/28/2016')>=0 and a.applicant_type=b.applicant_no )", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                        if (totalstudent.Rows.Count > 0)
                        {
                            Dfee1.Columns.AddRange(new DataColumn[]
                                {
                                new DataColumn("batch_code"),new DataColumn("class_name"), new DataColumn("division"),  new DataColumn("Name") , new DataColumn("AdmissionFee"),               //2
                                new DataColumn("Receipt_Amount"),     new DataColumn("Fee_Amount"), new DataColumn("Dance_Fee"),   //6        
                                new DataColumn("Date"),        new DataColumn("Total"), new DataColumn("FormFee"),//10
                                new DataColumn("ExamFee"), new DataColumn("IDcard"),new DataColumn("uniformfee"),new DataColumn("labfee"),new DataColumn("bookfee"),new DataColumn("installmentfee"),new DataColumn("busfee"),
                                new DataColumn("otherfee"),        new DataColumn("LateFees"), new DataColumn("Smart"),new DataColumn("Fee_Paid"), new DataColumn("Lab"),new DataColumn("Snack"),new DataColumn("ChequeBounce"),
                                new DataColumn("Tuition"),        new DataColumn("TermI"), new DataColumn("TermII")
                                });
                        }

                        foreach (DataRow yy in totalstudent.Rows)
                        {
                            insertment = string.Format(@"
select distinct a.batch_code, a.Class_name+'/'+a.division as class_name,a.division,( a.Surname + ' ' +  a.Name+' '+a.Father_Name)as Name,(a.Addmission_Fee+a.formfee+a.MaterialCharge+a.IDCard+a.SchoolActivities+a.Sportsfee+a.Other_Fee) as AdmissionFee,b.Receipt_Amount,convert(varchar,convert(decimal(10,2),ISNULL(c.Fee_Amount,0))) Fee_Amount,ISNULL(d.dance_fee,0) Dance_Fee,
(select ISNULL(SUM(Addmission_Fee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0 and Applicant_type='{5}')Total,CONVERT(varchar,a.Created_On,103)as Date,

(select ISNULL(SUM(formfee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new'  and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0 and Applicant_type='{5}') FormFee,
((select ISNULL(SUM(Bookfee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0 and Applicant_type='{5}')+
 (select ISNULL(SUM(ExamFee),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=9 and d.Class_ID='{0}' and Division='{1}' {6}   and ISNULL(Isbounced,0)=0 and Applicant_No={5}))ExamFee,

(select ISNULL(SUM(IDCard),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0) IDcard,

((select ISNULL(SUM(uniform_fee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0 and Applicant_type='{5}')+
 (select (ISNULL(SUM(uniform_fee),0)) -ISNULL(SUM(penalty_amount),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=5 and d.Class_ID='{0}' and Division='{1}' {6}   and ISNULL(Isbounced,0)=0 and Applicant_No={5})) uniformfee,

(((select ISNULL(SUM(noofcomputermonth),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0 and Applicant_type='{5}')+
(select ISNULL(SUM(Nofocompmonth),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=9 and d.Class_ID='{0}' and Division='{1}' {6}   and ISNULL(Isbounced,0)=0 and Applicant_No={5}))*
(select ITLabfee from tblbatchmaster where Acadmic_Year={2} and Batch_for='{0}'))labfee,

((select isnull(sum(book_fee),0)* isnull(sum(noofbookset),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0 and Applicant_type='{5}')+
(select (isnull(sum(book_fee),0)*isnull(sum(convert(int,no_of_set)),0)) -isnull(sum(penalty_amount),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=6 and Class_ID='{0}' and Division='{1}' {6}   and ISNULL(Isbounced,0)=0 and Applicant_No={5})) bookfee,
 
(select ISNULL(SUM(installmentfee),0)-ISNULL(SUM(penalty_amount),0) from tblfeemaster where fee_type=12 and Acadmic_Year={2} and a.Class_name='{0}' and Division='{1}' {6}   and IsCancelled=0 and Applicant_No={5}) installmentfee,

(select ISNULL(SUM(Receipt_Amount),0)-ISNULL(SUM(penalty_amount),0) from tblfeemaster where fee_type=11 and Acadmic_Year={2} and d.Class_Id='{0}' and Division='{1}' {6}   and isnull(IsCancelled,0)=0 and Applicant_No={5})busfee,

(select  isnull(Receipt_Amount,0) from tblotherfee where Acadmic_Year={2} and Applicant_No={5}) otherfee,
((select isnull(sum(LateFees),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and a.Class_name='{0}' and Division='{1}'  {4}   and isnull(IsCancelled,0)=0 and Applicant_type='{5}') +
(select ISNULL(SUM(latefee),0) from tblfeemaster where Acadmic_Year={2} and d.Class_Id='{0}' and Division='{1}' {6}   and isnull(IsCancelled,0)=0 and Applicant_No={5}))LateFees,
isnull((select ISNULL(Total,0) from tblCharitableEntry where Applicanttype={5} and AcadmicYear={2}),0) Charity,schoolfund,isnull(SecurityDeposite,0) SecurityDeposite,
(select ISNULL(SUM(Receipt_Amount),0) from tblfeemaster where Acadmic_Year={2} and Class_ID='{0}' and Division='{1}' {4}  and isnull(IsCancelled,0)=0 and Applicant_No={5})Fee_Paid,
Case 
when isnull(d.Isbounced,0)=1 then '500.00'
when isnull(d.Isbounced,0)=0 then '0.00'
End 'Cheque',




(((select ISNULL(SUM(No_Month_Fees),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {4}   and IsCancelled=0 and Applicant_type='{5}')+
(select ISNULL(SUM(No_month_fees),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=9 and d.Class_ID='II' and Division='{1}'  {4} and ISNULL(Isbounced,0)=0 and Applicant_No={5}))*
(select month_fee from tblbatchmaster where Acadmic_Year={2} and Batch_for='{0}'))Tuition,


((select ISNULL(SUM(Term_Fee_I),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {4}  and IsCancelled=0 and Applicant_type='{5}')+
 (select ISNULL(SUM(term_fee_I),0) from tblfeemaster where Acadmic_Year={2}  and Class_ID='{0}' and Division='A'  {4}  and ISNULL(Isbounced,0)=0 and Applicant_No={5})) TermI,

((select ISNULL(SUM(Term_Fee_II),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}'  {4}   and IsCancelled=0 and Applicant_type='{5}')+
 (select ISNULL(SUM(term_fee_II),0) from tblfeemaster where Acadmic_Year={2} and Class_ID='{0}' and Division='A' {4}  and ISNULL(Isbounced,0)=0 and Applicant_No={5})) TermII

 ,
					 0 'snack',0'Lab',0'Smart'
            from tblfeemaster d left join tbladmissionfeemaster a on a.Batch_Code=d.Batch_Code and a.Class_name=d.Class_ID
 and a.Division=d.Division and a.Acadmic_Year=d.acadmic_year and a.Acadmic_Year=d.Acadmic_Year 
left join tblotherfee b on a.Batch_Code=b.Batch_code and 
a.Class_name=b.Class_name and a.Division=b.Division and a.Acadmic_Year=b.Acadmic_Year left join 
tbladditionalfeemaster c on a.Batch_Code=c.Batchcode and a.Class_name=c.Class_name and a.Division=c.Division 
and a.Acadmic_Year=c.Acadmic_Year where d.Acadmic_Year={2} and a.iscancelled=0 and d.Class_Id='{0}' and d.Division='{1}' {6} and d.Applicant_No={5} and a.Applicant_Type='{5}'", Convert.ToString(yy["class_name"]), Convert.ToString(yy["division"]), Convert.ToInt32(HttpContext.Current.Session["year"]), conn, conn1, yy["Applicant_type"], conn2);
                            //DataTable Dfee1 = operation.GetTable4Command(insertment);

                            DataTable yydt = operation.GetTable4Command(insertment);

                            if (yydt.Rows.Count > 0)
                            {
                                DataRow row = Dfee1.NewRow();
                                row[4] = "0"; row[5] = "0"; row[6] = "0"; row[7] = "0"; row[8] = "0"; row[9] = "0"; row[10] = "0";
                                row[11] = "0";
                                foreach (DataRow rr in yydt.Rows)
                                {

                                    row[0] = rr["batch_code"];
                                    row[1] = rr["class_name"];
                                    row[2] = rr["division"];
                                    row[3] = rr["Name"];
                                    row[4] = rr["AdmissionFee"] == DBNull.Value ? "0" : rr["AdmissionFee"];
                                    row[5] = rr["Receipt_Amount"] == DBNull.Value ? "0" : rr["Receipt_Amount"];
                                    row[6] = rr["Fee_Amount"];
                                    row[7] = rr["Dance_Fee"];
                                    row[8] = rr["Date"];
                                    row[9] = rr["Total"];
                                    row[10] = rr["FormFee"];
                                    row[11] = rr["ExamFee"];
                                    row[12] = rr["IDcard"];
                                    row[13] = rr["uniformfee"];
                                    row[14] = rr["labfee"];
                                    row[15] = rr["bookfee"];
                                    row[16] = rr["installmentfee"];
                                    row[17] = rr["busfee"];
                                    row[18] = rr["otherfee"];
                                    row[19] = rr["LateFees"];
                                    row[20] = rr["Smart"];//row[20] = rr["schoolfund"];
                                    row[21] = rr["Fee_Paid"];
                                    row[22] = rr["Lab"]; //row[22] = rr["Charity"];
                                    row[23] = rr["Snack"];// row[23] = rr["SecurityDeposite"];
                                    row[24] = rr["Cheque"];
                                    row[25] = rr["Tuition"];
                                    row[26] = rr["TermI"];
                                    row[27] = rr["TermII"];
                                }
                                Dfee1.Rows.Add(row);
                            }
                        }
                        Dfee = Dfee1;
                    }
                    #region
                    else if (student.ToUpper() == "YYY")
                    {
                        //DataTable totalstudent = operation.GetTable4Command(string.Format(@"select Applicant_type from tbladmissionfeemaster where Acadmic_Year={0} and Batch_Code='{1}' and Class_name='{2}' and Division='{3}' and Applicant_type!='NEW' and  DATEDIFF(d,convert(varchar,Admission_Date,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,Admission_Date,101),'" + enddate + "')>=0 order by Created_On", Convert.ToString(HttpContext.Current.Session["Year"]), batchcode, ClassID, Division));
                        DataTable totalstudent = operation.GetTable4Command(string.Format(@"select distinct(a.Applicant_type) as Applicant_type from tbladmissionfeemaster a
where a.Acadmic_Year={0} and a.Batch_Code='{1}' and 
a.Class_name='{2}' and a.Division='{3}' and a.Applicant_type!='NEW' and 
DATEDIFF(d,convert(varchar,a.Admission_Date,101),'" + startdate + "' )<=0 and DATEDIFF(d,convert(varchar,a.Admission_Date,101),'" + enddate + "')>=0  union select distinct(b.applicant_no) as Applicant_type from tblfeemaster b where b.Acadmic_Year={0} and b.Batch_Code='{1}' and b.Class_ID='{2}' and b.Division='{3}'  and DATEDIFF(d,convert(varchar,b.Created_On,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,b.Created_On,101),'" + enddate + "')>=0 and b.applicant_no not in (select distinct(a.Applicant_type) as Applicant_type from tbladmissionfeemaster a,tblfeemaster b where a.Acadmic_Year=5 and a.Applicant_type!='NEW' and  a.acadmic_year=b.acadmic_year and DATEDIFF(d,convert(varchar,a.Admission_Date,101),'11/28/2016')<=0 and DATEDIFF(d,convert(varchar,a.Created_On,101),'11/28/2016')>=0 and a.applicant_type=b.applicant_no )", Convert.ToString(HttpContext.Current.Session["Year"]), batchcode, ClassID, Division));
                        if (totalstudent.Rows.Count > 0)
                        {
                            Dfee1.Columns.AddRange(new DataColumn[]
                                {
                                new DataColumn("batch_code"),new DataColumn("class_name"), new DataColumn("division"),  new DataColumn("Name") , new DataColumn("AdmissionFee"),               //2
                                new DataColumn("Receipt_Amount"),     new DataColumn("Fee_Amount"), new DataColumn("Dance_Fee"),   //6        
                                new DataColumn("Date"),        new DataColumn("Total"), new DataColumn("FormFee"),//10
                                new DataColumn("ExamFee"), new DataColumn("IDcard"),new DataColumn("uniformfee"),new DataColumn("labfee"),new DataColumn("bookfee"),new DataColumn("installmentfee"),new DataColumn("busfee"),
                                new DataColumn("otherfee"),        new DataColumn("LateFees"), new DataColumn("Smart"),new DataColumn("Fee_Paid"), new DataColumn("Lab"),new DataColumn("Snack"),new DataColumn("ChequeBounce"),
                                new DataColumn("Tuition"),        new DataColumn("TermI"), new DataColumn("TermII")
                                });
                        }

                        foreach (DataRow yy in totalstudent.Rows)
                        {
                            insertment = string.Format(@"
select distinct a.batch_code, a.Class_name+'/'+a.division as class_name,a.division,( a.Surname + ' ' +  a.Name+' '+a.Father_Name)as Name,(a.Addmission_Fee+a.formfee+a.MaterialCharge+a.IDCard+a.SchoolActivities+a.Sportsfee+a.Other_Fee) as AdmissionFee,b.Receipt_Amount,convert(varchar,convert(decimal(10,2),ISNULL(c.Fee_Amount,0))) Fee_Amount,ISNULL(d.dance_fee,0) Dance_Fee,
(select ISNULL(SUM(Addmission_Fee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0 and Applicant_type='{5}')Total,CONVERT(varchar,a.Created_On,103)as Date,

(select ISNULL(SUM(formfee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new'  and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0 and Applicant_type='{5}') FormFee,
((select ISNULL(SUM(Bookfee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0 and Applicant_type='{5}')+
 (select ISNULL(SUM(ExamFee),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=9 and d.Class_ID='{0}' and Division='{1}' {6}   and ISNULL(Isbounced,0)=0 and Applicant_No={5}))ExamFee,

(select ISNULL(SUM(IDCard),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0) IDcard,

((select ISNULL(SUM(uniform_fee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0 and Applicant_type='{5}')+
 (select (ISNULL(SUM(uniform_fee),0)) -ISNULL(SUM(penalty_amount),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=5 and d.Class_ID='{0}' and Division='{1}' {6}   and ISNULL(Isbounced,0)=0 and Applicant_No={5})) uniformfee,

(((select ISNULL(SUM(noofcomputermonth),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0 and Applicant_type='{5}')+
(select ISNULL(SUM(Nofocompmonth),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=9 and d.Class_ID='{0}' and Division='{1}' {6}   and ISNULL(Isbounced,0)=0 and Applicant_No={5}))*
(select ITLabfee from tblbatchmaster where Acadmic_Year={2} and Batch_for='{0}'))labfee,

((select isnull(sum(book_fee),0)* isnull(sum(noofbookset),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0 and Applicant_type='{5}')+
(select (isnull(sum(book_fee),0)*isnull(sum(convert(int,no_of_set)),0)) -isnull(sum(penalty_amount),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=6 and Class_ID='{0}' and Division='{1}' {6}   and ISNULL(Isbounced,0)=0 and Applicant_No={5})) bookfee,
 
(select ISNULL(SUM(installmentfee),0)-ISNULL(SUM(penalty_amount),0) from tblfeemaster where fee_type=12 and Acadmic_Year={2} and a.Class_name='{0}' and Division='{1}' {6}   and IsCancelled=0 and Applicant_No={5}) installmentfee,

(select ISNULL(SUM(Receipt_Amount),0)-ISNULL(SUM(penalty_amount),0) from tblfeemaster where fee_type=11 and Acadmic_Year={2} and d.Class_Id='{0}' and Division='{1}' {6}   and isnull(IsCancelled,0)=0 and Applicant_No={5})busfee,

(select  isnull(Receipt_Amount,0) from tblotherfee where Acadmic_Year={2} and Applicant_No={5}) otherfee,
((select isnull(sum(LateFees),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and a.Class_name='{0}' and Division='{1}'  {4}   and isnull(IsCancelled,0)=0 and Applicant_type='{5}') +
(select ISNULL(SUM(latefee),0) from tblfeemaster where Acadmic_Year={2} and d.Class_Id='{0}' and Division='{1}' {6}   and isnull(IsCancelled,0)=0 and Applicant_No={5}))LateFees,
isnull((select ISNULL(Total,0) from tblCharitableEntry where Applicanttype={5} and AcadmicYear={2}),0) Charity,schoolfund,isnull(SecurityDeposite,0) SecurityDeposite,
(select ISNULL(SUM(Receipt_Amount),0) from tblfeemaster where Acadmic_Year={2} and Class_ID='{0}' and Division='{1}' {4}  and isnull(IsCancelled,0)=0 and Applicant_No={5})Fee_Paid,
Case 
when isnull(d.Isbounced,0)=1 then '500.00'
when isnull(d.Isbounced,0)=0 then '0.00'
End 'Cheque',




(((select ISNULL(SUM(No_Month_Fees),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {4}   and IsCancelled=0 and Applicant_type='{5}')+
(select ISNULL(SUM(No_month_fees),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=9 and d.Class_ID='II' and Division='{1}'  {4} and ISNULL(Isbounced,0)=0 and Applicant_No={5}))*
(select month_fee from tblbatchmaster where Acadmic_Year={2} and Batch_for='{0}'))Tuition,


((select ISNULL(SUM(Term_Fee_I),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {4}  and IsCancelled=0 and Applicant_type='{5}')+
 (select ISNULL(SUM(term_fee_I),0) from tblfeemaster where Acadmic_Year={2}  and Class_ID='{0}' and Division='A'  {4}  and ISNULL(Isbounced,0)=0 and Applicant_No={5})) TermI,

((select ISNULL(SUM(Term_Fee_II),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}'  {4}   and IsCancelled=0 and Applicant_type='{5}')+
 (select ISNULL(SUM(term_fee_II),0) from tblfeemaster where Acadmic_Year={2} and Class_ID='{0}' and Division='A' {4}  and ISNULL(Isbounced,0)=0 and Applicant_No={5})) TermII
                                    			 ,
					 0 'snack',0'Lab',0'Smart'

            from tblfeemaster d left join tbladmissionfeemaster a on a.Batch_Code=d.Batch_Code and a.Class_name=d.Class_ID
 and a.Division=d.Division and a.Acadmic_Year=d.acadmic_year and a.Acadmic_Year=d.Acadmic_Year 
left join tblotherfee b on a.Batch_Code=b.Batch_code and 
a.Class_name=b.Class_name and a.Division=b.Division and a.Acadmic_Year=b.Acadmic_Year left join 
tbladditionalfeemaster c on a.Batch_Code=c.Batchcode and a.Class_name=c.Class_name and a.Division=c.Division 
and a.Acadmic_Year=c.Acadmic_Year where d.Acadmic_Year={2} and a.iscancelled=0 and d.Class_Id='{0}' and d.Division='{1}' {6} and d.Applicant_No={5} and a.Applicant_Type='{5}'", Convert.ToString(rows["class_name"]), Convert.ToString(rows["division"]), Convert.ToInt32(HttpContext.Current.Session["year"]), conn, conn1, yy["Applicant_type"], conn2);
                            //DataTable Dfee1 = operation.GetTable4Command(insertment);
                            DataTable yydt = operation.GetTable4Command(insertment);

                            if (yydt.Rows.Count > 0)
                            {
                                DataRow row = Dfee1.NewRow();
                                row[4] = "0"; row[5] = "0"; row[6] = "0"; row[7] = "0"; row[8] = "0"; row[9] = "0"; row[10] = "0";
                                row[11] = "0";
                                foreach (DataRow rr in yydt.Rows)
                                {
                                    row[0] = rr["batch_code"];
                                    row[1] = rr["class_name"];
                                    row[2] = rr["division"];
                                    row[3] = rr["Name"];
                                    row[4] = rr["AdmissionFee"] == DBNull.Value ? "0" : rr["AdmissionFee"];
                                    row[5] = rr["Receipt_Amount"] == DBNull.Value ? "0" : rr["Receipt_Amount"];
                                    row[6] = rr["Fee_Amount"];
                                    row[7] = rr["Dance_Fee"];
                                    row[8] = rr["Date"];
                                    row[9] = rr["Total"];
                                    row[10] = rr["FormFee"];
                                    row[11] = rr["ExamFee"];
                                    row[12] = rr["IDcard"];
                                    row[13] = rr["uniformfee"];
                                    row[14] = rr["labfee"];
                                    row[15] = rr["bookfee"];
                                    row[16] = rr["installmentfee"];
                                    row[17] = rr["busfee"];
                                    //row[18] = rr["otherfee"];
                                    row[19] = rr["LateFees"];
                                    row[20] = rr["Smart"];
                                    row[21] = rr["Fee_Paid"];
                                    row[22] = rr["Lab"];
                                    row[23] = rr["Snack"];
                                    row[24] = rr["Cheque"];
                                    row[25] = rr["Tuition"];
                                    row[26] = rr["TermI"];
                                    row[27] = rr["TermII"];
                                }
                                Dfee1.Rows.Add(row);
                            }
                        }
                        Dfee = Dfee1;
                    }
                    #endregion
                    #region
                    else
                    {
                        DataTable totalstudent = operation.GetTable4Command(string.Format(@"select distinct(a.Applicant_type) as Applicant_type 
from tbladmissionfeemaster a
where a.Acadmic_Year={0}  
 {1} and a.Applicant_type!='NEW'  and 
DATEDIFF(d,convert(varchar,a.Admission_Date,101),'" + startdate + "' )<=0 and DATEDIFF(d,convert(varchar,a.Admission_Date,101),'" + enddate + "')>=0 union select distinct(b.applicant_no) as Applicant_type from tblfeemaster b where b.Acadmic_Year={0} {2} and DATEDIFF(d,convert(varchar,b.Created_On,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,b.Created_On,101),'" + enddate + "')>=0", Convert.ToString(HttpContext.Current.Session["Year"]),condition,condition1, student));
                        if (totalstudent.Rows.Count > 0)
                        {
                            Dfee1.Columns.AddRange(new DataColumn[]
                                {
                                new DataColumn("batch_code"),new DataColumn("class_name"), new DataColumn("division"),  new DataColumn("Name") , new DataColumn("AdmissionFee"),               //2
                                new DataColumn("Receipt_Amount"),     new DataColumn("Fee_Amount"), new DataColumn("Dance_Fee"),   //6        
                                new DataColumn("Date"),        new DataColumn("Total"), new DataColumn("FormFee"),//10
                                new DataColumn("ExamFee"), new DataColumn("IDcard"),new DataColumn("uniformfee"),new DataColumn("labfee"),new DataColumn("bookfee"),new DataColumn("installmentfee"),new DataColumn("busfee"),
                                new DataColumn("otherfee"),        new DataColumn("LateFees"), new DataColumn("Smart"),new DataColumn("Fee_Paid"), new DataColumn("Lab"),new DataColumn("Snack"),new DataColumn("ChequeBounce"),
                                new DataColumn("Tuition"),        new DataColumn("TermI"), new DataColumn("TermII")
                                });
                        }
                        foreach (DataRow yy in totalstudent.Rows)
                        {
//                            insertment = string.Format(@"select distinct a.batch_code, a.Class_name+'/'+a.division as class_name,a.division,(a.Name+' '+a.Father_Name + ' '+a.Surname)as Name,(isnull(a.Addmission_Fee,0)+isnull(a.formfee,0)+isnull(a.MaterialCharge,0)+isnull(a.IDCard,0)+isnull(a.SchoolActivities,0)+isnull(a.Sportsfee,0)+isnull(a.Other_Fee,0)) as AdmissionFee,b.Receipt_Amount,convert(varchar,convert(decimal(10,2),ISNULL(c.Fee_Amount,0))) Fee_Amount,ISNULL(d.dance_fee,0) Dance_Fee,CONVERT(varchar,a.Admission_Date,103)as Date,
//(select ISNULL(SUM(Addmission_Fee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0 and Applicant_type='{6}')Total,
//
//(select ISNULL(SUM(formfee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new'  and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0 and Applicant_type='{6}') FormFee,
//((select ISNULL(SUM(Bookfee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0 and Applicant_type='{6}')+
// (select ISNULL(SUM(ExamFee),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=9 and Class_ID='{0}' and Division='{1}' {4}   and ISNULL(Isbounced,0)=0 and Applicant_No={6}))ExamFee,
//
//(select ISNULL(SUM(IDCard),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0) IDcard,
//
//((select ISNULL(SUM(uniform_fee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0 and Applicant_type='{6}')+
// (select (ISNULL(SUM(uniform_fee),0)) -ISNULL(SUM(penalty_amount),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=5 and Class_ID='{0}' and Division='{1}' {4}   and ISNULL(Isbounced,0)=0 and Applicant_No={6})) uniformfee,
//
//((select ISNULL(SUM(ITLabfee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0 and Applicant_type='{6}')+
//(select ISNULL(SUM(computer_fee),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=9 and Class_ID='{0}' and Division='{1}' {4}   and ISNULL(Isbounced,0)=0 and Applicant_No={6}))labfee,
//
//((select isnull(sum(book_fee),0)* isnull(sum(noofbookset),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0 and Applicant_type='{6}')+
//(select (isnull(sum(book_fee),0)*isnull(sum(convert(int,no_of_set)),0)) -isnull(sum(penalty_amount),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=6 and Class_ID='{0}' and Division='{1}' {4}   and ISNULL(Isbounced,0)=0 and Applicant_No={6})) bookfee,
// 
//(select ISNULL(SUM(installmentfee),0)-ISNULL(SUM(penalty_amount),0) from tblfeemaster where fee_type=12 and Acadmic_Year={2} and a.Class_name='{0}' and Division='{1}' {4}   and IsCancelled=0 and Applicant_No={6}) installmentfee,
//
//(select ISNULL(SUM(bus_fee),0)-ISNULL(SUM(penalty_amount),0) from tblfeemaster where fee_type=11 and Acadmic_Year={2} and a.Class_name='{0}' and Division='{1}' {4}   and IsCancelled=0)busfee,
//
//(select  isnull(Receipt_Amount,0) from tblotherfee where Acadmic_Year={2} and Applicant_No={6}) otherfee,
//((select isnull(sum(LateFees),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and a.Class_name='{0}' and Division='{1}'  {4}   and isnull(IsCancelled,0)=0 and Applicant_type='{6}') +
//(select ISNULL(SUM(latefee),0) from tblfeemaster where Acadmic_Year={2} and a.Class_name='{0}' and Division='{1}' {4}   and isnull(IsCancelled,0)=0 and Applicant_No={6}))LateFees,
//isnull((select ISNULL(Total,0) from tblCharitableEntry where Applicanttype={6} and AcadmicYear={2}),0) Charity,schoolfund,isnull(SecurityDeposite,0) SecurityDeposite,a.Fee_Paid,
//Case 
//when isnull(a.Isbounced,0)=1 or isnull(d.Isbounced,0)=1 then '500.00'
//when isnull(a.Isbounced,0)=0 or isnull(d.Isbounced,0)=0 then '0.00'
//End 'Cheque',
//((select ISNULL(SUM(smartclassfee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0 and Applicant_type='{6}')+
//(select (ISNULL(SUM(smart_fee),0)* ISNULL(SUM(no_smart_fee),0)) from tblfeemaster where Acadmic_Year={2} and Fee_Type=9 and d.Class_ID='{0}' and Division='{1}' {7}   and ISNULL(Isbounced,0)=0 and Applicant_No={6}))Smart,
//
//((select ISNULL(SUM(laboratry),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0 and Applicant_type='{6}')+
//(select (ISNULL(SUM(laboratory_fee),0)* ISNULL(SUM(no_lab_fee),0)) from tblfeemaster where Acadmic_Year={2} and Fee_Type=9 and d.Class_ID='{0}' and Division='{1}' {7}   and ISNULL(Isbounced,0)=0 and Applicant_No={6}))Lab,
//
//((select ISNULL(SUM(snacks),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0 and Applicant_type='{6}')+
//(select (ISNULL(SUM(snack_fee),0)* ISNULL(SUM(no_snack_fee),0)) from tblfeemaster where Acadmic_Year={2} and Fee_Type=9 and d.Class_ID='{0}' and Division='{1}' {7}   and ISNULL(Isbounced,0)=0 and Applicant_No={6}))Snack
//            from tbladmissionfeemaster a left join tblotherfee b on a.Batch_Code=b.Batch_code and a.Class_name=b.Class_name and a.Division=b.Division and a.Acadmic_Year=b.Acadmic_Year left join tbladditionalfeemaster c on a.Batch_Code=c.Batchcode and a.Class_name=c.Class_name and a.Division=c.Division and a.Acadmic_Year=c.Acadmic_Year left join tblfeemaster d on a.Batch_Code=d.Batch_Code and a.Class_name=d.Class_ID and a.Division=d.Division and a.Acadmic_Year=d.acadmic_year where a.Acadmic_Year={2} and a.iscancelled=0 and a.Class_name='{0}' and a.Division='{1}' {5} {3} 
//union all
//
//select distinct a.batch_code, a.Class_name+'/'+a.division as class_name,a.division,( a.Surname + ' ' +  a.Name+' '+a.Father_Name)as Name,(a.Addmission_Fee+a.formfee+a.MaterialCharge+a.IDCard+a.SchoolActivities+a.Sportsfee+a.Other_Fee) as AdmissionFee,b.Receipt_Amount,convert(varchar,convert(decimal(10,2),ISNULL(c.Fee_Amount,0))) Fee_Amount,ISNULL(d.dance_fee,0) Dance_Fee,CONVERT(varchar,a.Admission_Date,103)as Date,
//(select ISNULL(SUM(Addmission_Fee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0 and Applicant_type='{6}')Total,
//
//(select ISNULL(SUM(formfee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new'  and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0 and Applicant_type='{6}') FormFee,
//((select ISNULL(SUM(Bookfee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0 and Applicant_type='{6}')+
// (select ISNULL(SUM(ExamFee),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=9 and d.Class_ID='{0}' and Division='{1}' {7}   and ISNULL(Isbounced,0)=0 and Applicant_No={6}))ExamFee,
//
//(select ISNULL(SUM(IDCard),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0) IDcard,
//
//((select ISNULL(SUM(uniform_fee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0 and Applicant_type='{6}')+
// (select (ISNULL(SUM(uniform_fee),0)) -ISNULL(SUM(penalty_amount),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=5 and d.Class_ID='{0}' and Division='{1}' {7}   and ISNULL(Isbounced,0)=0 and Applicant_No={6})) uniformfee,
//
//((select ISNULL(SUM(ITLabfee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0 and Applicant_type='{6}')+
//(select ISNULL(SUM(computer_fee),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=9 and d.Class_ID='{0}' and Division='{1}' {7}   and ISNULL(Isbounced,0)=0 and Applicant_No={6}))labfee,
//
//((select isnull(sum(book_fee),0)* isnull(sum(noofbookset),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0 and Applicant_type='{6}')+
//(select (isnull(sum(book_fee),0)*isnull(sum(convert(int,no_of_set)),0)) -isnull(sum(penalty_amount),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=6 and Class_ID='{0}' and Division='{1}' {7}   and ISNULL(Isbounced,0)=0 and Applicant_No={6})) bookfee,
// 
//(select ISNULL(SUM(installmentfee),0)-ISNULL(SUM(penalty_amount),0) from tblfeemaster where fee_type=12 and Acadmic_Year={2} and a.Class_name='{0}' and Division='{1}' {7}   and IsCancelled=0 and Applicant_No={6}) installmentfee,
//
//(select ISNULL(SUM(Receipt_Amount),0)-ISNULL(SUM(penalty_amount),0) from tblfeemaster where fee_type=11 and Acadmic_Year={2} and d.Class_Id='{0}' and Division='{1}' {7}   and isnull(IsCancelled,0)=0 and Applicant_No={6})busfee,
//
//(select  isnull(Receipt_Amount,0) from tblotherfee where Acadmic_Year={2} and Applicant_No={6}) otherfee,
//((select isnull(sum(LateFees),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and a.Class_name='{0}' and Division='{1}'  {4}   and isnull(IsCancelled,0)=0 and Applicant_type='{6}') +
//(select ISNULL(SUM(latefee),0) from tblfeemaster where Acadmic_Year={2} and d.Class_Id='{0}' and Division='{1}' {7}   and isnull(IsCancelled,0)=0 and Applicant_No={6}))LateFees,
//isnull((select ISNULL(Total,0) from tblCharitableEntry where Applicanttype={6} and AcadmicYear={2}),0) Charity,schoolfund,isnull(SecurityDeposite,0) SecurityDeposite,d.Receipt_Amount as Fee_Paid,
//Case 
//when isnull(a.Isbounced,0)=1 or isnull(d.Isbounced,0)=1 then '500.00'
//when isnull(a.Isbounced,0)=0 or isnull(d.Isbounced,0)=0 then '0.00'
//End 'Cheque',
//
//((select ISNULL(SUM(smartclassfee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0 and Applicant_type='{6}')+
//(select (ISNULL(SUM(smart_fee),0)* ISNULL(SUM(no_smart_fee),0)) from tblfeemaster where Acadmic_Year={2} and Fee_Type=9 and d.Class_ID='{0}' and Division='{1}' {7}   and ISNULL(Isbounced,0)=0 and Applicant_No={6}))Smart,
//
//((select ISNULL(SUM(laboratry),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0 and Applicant_type='{6}')+
//(select (ISNULL(SUM(laboratory_fee),0)* ISNULL(SUM(no_lab_fee),0)) from tblfeemaster where Acadmic_Year={2} and Fee_Type=9 and d.Class_ID='{0}' and Division='{1}' {7}   and ISNULL(Isbounced,0)=0 and Applicant_No={6}))Lab,
//
//((select ISNULL(SUM(snacks),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0 and Applicant_type='{6}')+
//(select (ISNULL(SUM(snack_fee),0)* ISNULL(SUM(no_snack_fee),0)) from tblfeemaster where Acadmic_Year={2} and Fee_Type=9 and d.Class_ID='{0}' and Division='{1}' {7}   and ISNULL(Isbounced,0)=0 and Applicant_No={6}))Snack
//
//
//            from tblfeemaster d left join tbladmissionfeemaster a on a.Batch_Code=d.Batch_Code and a.Class_name=d.Class_ID
// and a.Division=d.Division and a.Acadmic_Year=d.acadmic_year and a.Acadmic_Year=d.Acadmic_Year 
//left join tblotherfee b on a.Batch_Code=b.Batch_code and 
//a.Class_name=b.Class_name and a.Division=b.Division and a.Acadmic_Year=b.Acadmic_Year left join 
//tbladditionalfeemaster c on a.Batch_Code=c.Batchcode and a.Class_name=c.Class_name and a.Division=c.Division 
//and a.Acadmic_Year=c.Acadmic_Year where d.Acadmic_Year={2} and a.iscancelled=0 and d.Class_Id='{0}' and d.Division='{1}' {7} and d.Applicant_No={6} and a.Applicant_Type='{6}' order by Date
//", Convert.ToString(rows["class_name"]), Convert.ToString(rows["division"]), Convert.ToInt32(HttpContext.Current.Session["year"]), conn, conn1, condition, student, conn2);

                            insertment = string.Format(@"
select distinct a.batch_code, a.Class_name+'/'+a.division as class_name,a.division,( a.Surname + ' ' +  a.Name+' '+a.Father_Name)as Name,(a.Addmission_Fee+a.formfee+a.MaterialCharge+a.IDCard+a.SchoolActivities+a.Sportsfee+a.Other_Fee) as AdmissionFee,b.Receipt_Amount,convert(varchar,convert(decimal(10,2),ISNULL(c.Fee_Amount,0))) Fee_Amount,ISNULL(d.dance_fee,0) Dance_Fee,
(select ISNULL(SUM(Addmission_Fee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0 and Applicant_type='{5}')Total,CONVERT(varchar,a.Created_On,103)as Date,

(select ISNULL(SUM(formfee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new'  and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0 and Applicant_type='{5}') FormFee,
((select ISNULL(SUM(Bookfee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0 and Applicant_type='{5}')+
 (select ISNULL(SUM(ExamFee),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=9 and d.Class_ID='{0}' and Division='{1}' {6}   and ISNULL(Isbounced,0)=0 and Applicant_No={5}))ExamFee,

(select ISNULL(SUM(IDCard),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0) IDcard,

((select ISNULL(SUM(uniform_fee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0 and Applicant_type='{5}')+
 (select (ISNULL(SUM(uniform_fee),0)) -ISNULL(SUM(penalty_amount),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=5 and d.Class_ID='{0}' and Division='{1}' {6}   and ISNULL(Isbounced,0)=0 and Applicant_No={5})) uniformfee,

(((select ISNULL(SUM(noofcomputermonth),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0 and Applicant_type='{5}')+
(select ISNULL(SUM(Nofocompmonth),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=9 and d.Class_ID='{0}' and Division='{1}' {6}   and ISNULL(Isbounced,0)=0 and Applicant_No={5}))*
(select ITLabfee from tblbatchmaster where Acadmic_Year={2} and Batch_for='{0}'))labfee,

((select isnull(sum(book_fee),0)* isnull(sum(noofbookset),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and IsCancelled=0 and Applicant_type='{5}')+
(select (isnull(sum(book_fee),0)*isnull(sum(convert(int,no_of_set)),0)) -isnull(sum(penalty_amount),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=6 and Class_ID='{0}' and Division='{1}' {6}   and ISNULL(Isbounced,0)=0 and Applicant_No={5})) bookfee,
 
(select ISNULL(SUM(installmentfee),0)-ISNULL(SUM(penalty_amount),0) from tblfeemaster where fee_type=12 and Acadmic_Year={2} and a.Class_name='{0}' and Division='{1}' {6}   and IsCancelled=0 and Applicant_No={5}) installmentfee,

(select ISNULL(SUM(Receipt_Amount),0)-ISNULL(SUM(penalty_amount),0) from tblfeemaster where fee_type=11 and Acadmic_Year={2} and d.Class_Id='{0}' and Division='{1}' {6}   and isnull(IsCancelled,0)=0 and Applicant_No={5})busfee,

(select  isnull(Receipt_Amount,0) from tblotherfee where Acadmic_Year={2} and Applicant_No={5}) otherfee,
((select isnull(sum(LateFees),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and a.Class_name='{0}' and Division='{1}'  {4}   and isnull(IsCancelled,0)=0 and Applicant_type='{5}') +
(select ISNULL(SUM(latefee),0) from tblfeemaster where Acadmic_Year={2} and d.Class_Id='{0}' and Division='{1}' {6}   and isnull(IsCancelled,0)=0 and Applicant_No={5}))LateFees,
isnull((select ISNULL(Total,0) from tblCharitableEntry where Applicanttype={5} and AcadmicYear={2}),0) Charity,schoolfund,isnull(SecurityDeposite,0) SecurityDeposite,
(select ISNULL(SUM(Receipt_Amount),0) from tblfeemaster where Acadmic_Year={2} and Class_ID='{0}' and Division='{1}' {4}  and isnull(IsCancelled,0)=0 and Applicant_No={5})Fee_Paid,
Case 
when isnull(d.Isbounced,0)=1 then '500.00'
when isnull(d.Isbounced,0)=0 then '0.00'
End 'Cheque',

(((select ISNULL(SUM(no_of_monthsmart),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {4}   and IsCancelled=0 and Applicant_type='{5}')+
(select ISNULL(SUM(no_smart_fee),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=9 and d.Class_ID='{0}' and Division='{1}' {6}   and ISNULL(Isbounced,0)=0 and Applicant_No={5}))*
(select smart_fee from tblbatchmaster where Acadmic_Year={2} and Batch_for='{0}'))Smart,

(((select ISNULL(SUM(no_of_monthlab),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {4}   and IsCancelled=0 and Applicant_type='{5}')+
(select ISNULL(SUM(no_lab_fee),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=9 and d.Class_ID='{0}' and Division='{1}' {6}   and ISNULL(Isbounced,0)=0 and Applicant_No={5}))*
(select laboratory_fee from tblbatchmaster where Acadmic_Year={2} and Batch_for='{0}'))Lab,

(((select ISNULL(SUM(no_of_monthsnacks),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {4}   and IsCancelled=0 and Applicant_type='{5}')+
(select ISNULL(SUM(no_snack_fee),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=9 and d.Class_ID='{0}' and Division='{1}' {6}   and ISNULL(Isbounced,0)=0 and Applicant_No={5}))*
(select snack_fee from tblbatchmaster where Acadmic_Year={2} and Batch_for='{0}'))Snack,


(((select ISNULL(SUM(No_Month_Fees),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {4}   and IsCancelled=0 and Applicant_type='{5}')+
(select ISNULL(SUM(No_month_fees),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=9 and d.Class_ID='II' and Division='{1}'  {4} and ISNULL(Isbounced,0)=0 and Applicant_No={5}))*
(select month_fee from tblbatchmaster where Acadmic_Year={2} and Batch_for='{0}'))Tuition,


((select ISNULL(SUM(Term_Fee_I),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {4}  and IsCancelled=0 and Applicant_type='{5}')+
 (select ISNULL(SUM(term_fee_I),0) from tblfeemaster where Acadmic_Year={2}  and Class_ID='{0}' and Division='A'  {4}  and ISNULL(Isbounced,0)=0 and Applicant_No={5})) TermI,

((select ISNULL(SUM(Term_Fee_II),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}'  {4}   and IsCancelled=0 and Applicant_type='{5}')+
 (select ISNULL(SUM(term_fee_II),0) from tblfeemaster where Acadmic_Year={2} and Class_ID='{0}' and Division='A' {4}  and ISNULL(Isbounced,0)=0 and Applicant_No={5})) TermII
 ,
					 0 'snack',0'Lab',0'Smart'


            from tblfeemaster d left join tbladmissionfeemaster a on a.Batch_Code=d.Batch_Code and a.Class_name=d.Class_ID
 and a.Division=d.Division and a.Acadmic_Year=d.acadmic_year and a.Acadmic_Year=d.Acadmic_Year 
left join tblotherfee b on a.Batch_Code=b.Batch_code and 
a.Class_name=b.Class_name and a.Division=b.Division and a.Acadmic_Year=b.Acadmic_Year left join 
tbladditionalfeemaster c on a.Batch_Code=c.Batchcode and a.Class_name=c.Class_name and a.Division=c.Division 
and a.Acadmic_Year=c.Acadmic_Year where d.Acadmic_Year={2} and a.iscancelled=0 and d.Class_Id='{0}' and d.Division='{1}' {6} and d.Applicant_No={5} and a.Applicant_Type='{5}'", Convert.ToString(rows["class_name"]), Convert.ToString(rows["division"]), Convert.ToInt32(HttpContext.Current.Session["year"]), conn, conn1, yy["Applicant_type"], conn2);
                            
                            DataTable yydt = operation.GetTable4Command(insertment);

                            if (yydt.Rows.Count > 0)
                            {
                                DataRow row = Dfee1.NewRow();
                                row[4] = "0"; row[5] = "0"; row[6] = "0"; row[7] = "0"; row[8] = "0"; row[9] = "0"; row[10] = "0";
                                row[11] = "0";
                                foreach (DataRow rr in yydt.Rows)
                                {

                                    row[0] = rr["batch_code"];
                                    row[1] = rr["class_name"];
                                    row[2] = rr["division"];
                                    row[3] = rr["Name"];
                                    row[4] = rr["AdmissionFee"] == DBNull.Value ? "0" : rr["AdmissionFee"];
                                    row[5] = rr["Receipt_Amount"] == DBNull.Value ? "0" : rr["Receipt_Amount"];
                                    row[6] = rr["Fee_Amount"];
                                    row[7] = rr["Dance_Fee"];
                                    row[8] = rr["Date"];
                                    row[9] = rr["Total"];
                                    row[10] = rr["FormFee"];
                                    row[11] = rr["ExamFee"];
                                    row[12] = rr["IDcard"];
                                    row[13] = rr["uniformfee"];
                                    row[14] = rr["labfee"];
                                    row[15] = rr["bookfee"];
                                    row[16] = rr["installmentfee"];
                                    row[17] = rr["busfee"];
                                    row[18] = rr["otherfee"];
                                    row[19] = rr["LateFees"];
                                    row[20] = rr["Smart"];
                                    row[21] = rr["Fee_Paid"];
                                    row[22] = rr["Lab"];
                                    row[23] = rr["Snack"];
                                    row[24] = rr["Cheque"];
                                    row[25] = rr["Tuition"];
                                    row[26] = rr["TermI"];
                                    row[27] = rr["TermII"];
                                }
                                Dfee1.Rows.Add(row);
                            }
                        }
                        Dfee = Dfee1;
                    }
                    #endregion

                    if (Dfee.Rows.Count > 0)
                    {
                        DataRow row = dta.NewRow();
                        row[2] = "0";
                        row[4] = "0"; row[5] = "0"; row[6] = "0"; row[7] = "0"; row[8] = "0"; row[9] = "0"; row[10] = "0";
                        row[11] = "0"; row[12] = "0"; row[13] = "0"; row[14] = "0"; row[15] = "0"; row[16] = "0"; row[17] = "0";
                        //foreach (DataRow rr in Dfee.Rows)
                        //{
                        //    row[0] = op++; row[1] = rr["batch_code"]; row[2] = rr["std"]; row[3] = Convert.ToString(Dfee.Rows[0]["Name"]);
                        //    row[4] = Convert.ToDecimal(Dfee.Rows[0]["Total"]);
                        //    row[5] = Convert.ToDecimal(Dfee.Rows[0]["labfee"]);
                        //    row[6] = Convert.ToDecimal(Dfee.Rows[0]["IDcard"]);
                        //    row[7] = Convert.ToDecimal(Dfee.Rows[0]["installmentfee"]);
                        //    row[8] = Convert.ToDecimal(Dfee.Rows[0]["bookfee"]);
                        //    row[9] = Convert.ToDecimal(Dfee.Rows[0]["uniformfee"]);
                        //    row[10] = Convert.ToDecimal(Dfee.Rows[0]["ExamFee"]);
                        //    row[11] = Convert.ToDecimal(Dfee.Rows[0]["otherfee"]);
                        //    row[12] = Convert.ToDecimal(Dfee.Rows[0]["busfee"]);
                        //}

                        for (int i = 0; i <= Dfee.Rows.Count - 1; i++)
                        {
                            row = dta.NewRow();
                            row[0] = op++; row[1] = Convert.ToString(Dfee.Rows[i]["Date"]); row[2] = Dfee.Rows[i]["batch_code"]; row[3] = Dfee.Rows[i]["class_name"]; row[4] = Convert.ToString(Dfee.Rows[i]["Name"]);
                            row[5] = Convert.ToDecimal(Dfee.Rows[i]["Total"]);
                            row[7] = Convert.ToDecimal(Dfee.Rows[i]["labfee"]);
                            //row[6] = Convert.ToDecimal(Dfee.Rows[i]["IDcard"]);
                            row[12] = Convert.ToDecimal(Dfee.Rows[i]["installmentfee"]);
                            row[10] = Convert.ToDecimal(Dfee.Rows[i]["bookfee"]);
                            row[9] = Convert.ToDecimal(Dfee.Rows[i]["uniformfee"]);
                            row[8] = Convert.ToDecimal(Dfee.Rows[i]["ExamFee"]);
                           // row[11] = Convert.ToDecimal(Dfee.Rows[i]["otherfee"] == DBNull.Value ? "0" : Dfee.Rows[i]["otherfee"]);
                            row[13] = Convert.ToDecimal(Dfee.Rows[i]["busfee"]);

                           // row[14] = Convert.ToDecimal(Dfee.Rows[i]["Dance_Fee"]); 


                            //row[15] = Convert.ToDecimal(Dfee.Rows[i]["laboratory"]); 
                            //row[16] = Convert.ToDecimal(Dfee.Rows[i]["snacks"]);

                            if (student == "YYY")
                            {
                                if (Convert.ToDecimal(Dfee.Rows[i]["AdmissionFee"] == DBNull.Value ? "0" : Dfee.Rows[i]["AdmissionFee"]) >= Convert.ToDecimal(Dfee.Rows[i]["Fee_Paid"]))
                                {
                                    row[6] = Convert.ToDecimal(Dfee.Rows[i]["Fee_Paid"]);
                                }
                                else
                                {
                                    row[6] = Convert.ToDecimal(Dfee.Rows[i]["AdmissionFee"] == DBNull.Value ? "0" : Dfee.Rows[i]["AdmissionFee"]);
                                }
                            }
                            else
                            {
                                if (Convert.ToDecimal(Dfee.Rows[i]["AdmissionFee"] == DBNull.Value ? "0" : Dfee.Rows[i]["AdmissionFee"]) >= Convert.ToDecimal(Dfee.Rows[i]["Fee_Paid"]))
                                {
                                    row[6] = Convert.ToDecimal(Dfee.Rows[i]["Fee_Paid"]);
                                }
                                else
                                {
                                    row[6] = Convert.ToDecimal(Dfee.Rows[i]["AdmissionFee"] == DBNull.Value ? "0" : Dfee.Rows[i]["AdmissionFee"]);
                                }
                            }
                            row[11] = Convert.ToDecimal(Dfee.Rows[i]["otherfee"].ToString() == "" ? "0" : Dfee.Rows[i]["otherfee"]);
                            row[15] = Convert.ToDecimal(Dfee.Rows[i]["Fee_Amount"]);
                            row[14] = Convert.ToDecimal(Dfee.Rows[i]["Dance_Fee"]);
                            row[16] = Convert.ToString(Dfee.Rows[i]["LateFees"]);
                            row[19] = Convert.ToString(Dfee.Rows[i]["Lab"]);
                        
                            row[20] = Convert.ToString(Dfee.Rows[i]["Snack"]);
                            row[18] = Convert.ToString(Dfee.Rows[i]["Smart"]);
                            row[17] = Convert.ToString(Dfee.Rows[i]["ChequeBounce"]);
                            row[21] = Convert.ToString(Dfee.Rows[i]["Tuition"]);
                            row[22] = Convert.ToString(Dfee.Rows[i]["TermI"]);
                            row[23] = Convert.ToString(Dfee.Rows[i]["TermII"]);

                            dta.Rows.Add(row);
                        }
                    }

                    //Dfee = operation.GetTable4Command(insertment);
                    //if (Dfee.Rows.Count > 0)
                    //{
                    //    DataRow row = dta.NewRow();
                    //    row[2] = "0";
                    //    row[4] = "0"; row[5] = "0"; row[6] = "0"; row[7] = "0"; row[8] = "0"; row[9] = "0"; row[10] = "0";
                    //    row[11] = "0"; row[12] = "0"; row[13] = "0"; row[14] = "0"; row[15] = "0";

                    //    foreach (DataRow rr in Dfee.Rows)
                    //    {
                    //        BusinessEntities buss = new BusinessEntities();
                    //        buss.SrNo = op++;
                    //        buss.BatchCode = Convert.ToString(rr["batch_code"]);
                    //        buss.Classname = Convert.ToString(rr["class_name"]);
                    //        buss.Name = Convert.ToString(rr["Name"]);
                    //        buss.TotalFee = Convert.ToDecimal(rr["Total"]);
                    //        buss.LateFee = Convert.ToDecimal(rr["labfee"]);
                    //        buss.IDCardFee = Convert.ToDecimal(rr["IDcard"]);
                    //        buss.InstallmentFee = Convert.ToDecimal(rr["installmentfee"]);
                    //        buss.bookfees = Convert.ToDecimal(rr["bookfee"]);
                    //        buss.UniformFee = Convert.ToDecimal(rr["uniformfee"]);
                    //        buss.ExamFee = Convert.ToDecimal(rr["ExamFee"]);
                    //        buss.OtherFee = Convert.ToDecimal(rr["otherfee"]);
                    //        buss.Busfee = Convert.ToDecimal(rr["busfee"]);
                    //        buss.DiscountFee = Convert.ToDecimal(rr["FormFee"]);
                    //        buss.Division = Convert.ToString(rr["division"]);
                    //        buss.AdmissionFee = Convert.ToDecimal(rr["AdmissionFee"]);
                    //        ilist.Add(buss);
                    //    }

                    //    dta.Rows.Add(ilist);
                    //}

                }
                int cnt = 0;
                decimal GrandAdmission = 0, total = 0, GrandIDCard = 0, a = 0, b = 0, c = 0, l = 0, p = 0, m = 0, q = 0, r = 0, s = 0,
                    t = 0, u = 0, v = 0, w = 0, x = 0, y = 0, z = 0, e = 0, f = 0, g = 0, totalpaid = 0, totalbus = 0, totalinstallment = 0,
                    totalother = 0, totalbook = 0, totalcomputer = 0, totalIdCard = 0, totalexam = 0, totallatefees = 0, totalSmart = 0, 
                    totaluniform = 0, totalotherfee = 0, totaldancefee = 0, totaladditionalfee = 0, totalLab = 0, totalSnack = 0, 
                    totalchequebounce = 0, totaltuition = 0, totaltermI = 0, totaltermII = 0 ;
                foreach (DataRow row in dta.Rows)
                {
                    cnt += 1;
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.SrNo = cnt;
                    //p = Convert.ToDecimal(row["AdmissionFee"]);
                    p = Convert.ToDecimal(row["Admission"]);
                    bussiness.GrandAdmission = p;
                    //m = Convert.ToDecimal(row["IDCard"]);
                    //bussiness.GrandIDCard = m;
                    q = Convert.ToDecimal(row["Uniform"]);
                    bussiness.GrandUniform = q;
                    r = Convert.ToDecimal(row["Exam"]);
                    bussiness.GrandExam = r;
                    s = Convert.ToDecimal(row["computer"]);
                    bussiness.GrandComputer = s;
                    t = Convert.ToDecimal(row["Book"]);
                    bussiness.GrandBook = t;
                    u = Convert.ToDecimal(row["Installment Fee"]);
                    bussiness.Grandsport = u;
                    v = Convert.ToDecimal(row["Bus"]);
                    bussiness.GrandBus = v;
                    //x = Convert.ToDecimal(row["Otherfee"]);
                    //bussiness.OtherFee = x;
                    y = Convert.ToDecimal(row["DanceFee"]);
                    bussiness.GrandDance = y;
                    z = Convert.ToDecimal(row["AdditionalFee"]);
                    bussiness.GrandAdditionalFee = z;
                    a = Convert.ToDecimal(row["LateFees"]);
                    bussiness.LateFee = a;
                    b = Convert.ToDecimal(row["Smart"]==""?0:row["Smart"]);     
                    bussiness.Schoolfund = b;
                    c = Convert.ToDecimal(row["Lab"]==""?0:row["Lab"]);
                    bussiness.Charitablefee = c;
                    l = Convert.ToDecimal(row["Snack"]==""?0:row["Snack"]);
                    bussiness.NEWAmount = l;
                    w = Convert.ToDecimal(row["ChequeBounce"]);
                    bussiness.GrandUniforms = w;
                    e = Convert.ToDecimal(row["Tuition"]);
                    bussiness.GrandTuition = e;
                    f = Convert.ToDecimal(row["TermI"]);
                    bussiness.ElectronicFee = f;
                    g = Convert.ToDecimal(row["TermII"]);
                    bussiness.GrandTermII = g;
                    bussiness.Name = Convert.ToString(row["Name"]);
                    bussiness.strClass = Convert.ToString(row["standard"]);
                    bussiness.Date = Convert.ToString(row["Date"]);
                    // bussiness.Division = Convert.ToString(row["Batch"]);
                    //w = Convert.ToDecimal(row["Other"]);
                    //bussiness.GrandOther = w;
                    ilist.Add(bussiness);
                    totalAdmission += Convert.ToDecimal(row["Admission"]);
                    //totalAdmission += Convert.ToDecimal(row["AdmissionFee"]);
                    bussiness.AdmissionFee = totalAdmission;
                    totalcomputer += Convert.ToDecimal(row["computer"]);
                    bussiness.ComputerFee = totalcomputer;
                    //totalIdCard += Convert.ToDecimal(row["IDCard"]);
                    //bussiness.IDCardFee = totalIdCard;
                    totalexam += Convert.ToDecimal(row["Exam"]);
                    bussiness.ExamFee = totalexam;
                    totaluniform += Convert.ToDecimal(row["Uniform"]);
                    bussiness.GrandTermI = totaluniform;
                    totalbook += Convert.ToDecimal(row["Book"]);
                    bussiness.bookfees = totalbook;
                    //totalother += Convert.ToDecimal(row["Other"]);
                    //bussiness.OtherFee = totalother;
                    totalinstallment += Convert.ToDecimal(row["Installment Fee"]);
                    bussiness.InstallmentFee = totalinstallment;
                    totalbus += Convert.ToDecimal(row["Bus"]);
                    bussiness.Busfee = totalbus;
                    totalotherfee += Convert.ToDecimal(row["Otherfee"]);
                    bussiness.GrandOther = totalotherfee;
                    totaldancefee += Convert.ToDecimal(row["DanceFee"]);
                    bussiness.dancefee = totaldancefee;
                    totallatefees += Convert.ToDecimal(row["LateFees"]);
                    bussiness.PaidFeeNEW = totallatefees;
                    totalSmart += Convert.ToDecimal(row["Smart"]==""?0:row["Smart"]);
                    bussiness.RenewAmount = totalSmart;
                    totaladditionalfee += Convert.ToDecimal(row["AdditionalFee"]);
                    bussiness.AdditionalFee = totaladditionalfee;
                    totalLab += Convert.ToDecimal(row["Lab"]==""?0:row["Lab"]);
                    bussiness.GrandMaterialCharge = totalLab;
                    totalSnack += Convert.ToDecimal(row["Snack"] == "" ? 0 : row["Snack"]);
                    bussiness.TotalFeeNEW = totalSnack;
                    totalchequebounce += Convert.ToDecimal(row["ChequeBounce"]==""?0:row["ChequeBounce"]);
                    bussiness.StuGender = totalchequebounce;
                    totaltuition += Convert.ToDecimal(row["Tuition"]);
                    bussiness.monthfee = totaltuition;
                    totaltermI += Convert.ToDecimal(row["TermI"]);
                    bussiness.TermFee1 = totaltermI;
                    totaltermII += Convert.ToDecimal(row["TermII"]);
                    bussiness.TermFee2 = totaltermII;
                    
                    //Commented NK
                    //totalpaid = Convert.ToDecimal(totalAdmission + totalcomputer + totalexam + totaluniform + totalbook + totalinstallment + totalbus + totalotherfee + 
                    //    totaladditionalfee + totaldancefee + totallatefees + totalSmart + totalLab + totalSnack + totalchequebounce + totaltuition + totaltermI + totaltermII);
                    //bussiness.TotalFee = totalpaid;//bottom total
                    //total = Convert.ToDecimal(b + p + q + r + s + t + u + v + x + y + z + c + l + w + e + f + g);//right site total


                    //Code NK Removed Other(Miscellanious)
                    totalpaid = Convert.ToDecimal(totalAdmission + totalcomputer + totalexam + totaluniform + totalbook + totalinstallment + totalbus  +
                        totaladditionalfee + totaldancefee + totallatefees + totalSmart + totalLab + totalSnack + totalchequebounce + totaltuition + totaltermI + totaltermII);
                    bussiness.TotalFee = totalpaid;//bottom total
                    total = Convert.ToDecimal(b + p + q + r + s + t + u + v + y + z + c + l + w + e + f + g);//right site total



                    
                    bussiness.GrandTotalFee = total;
                    //data1.ImportRow(row);
                }
                DataTable dtrow = dta;
                HttpContext.Current.Session["dt1"] = dtrow;
                //d = dta.DefaultView.ToTable(true, "Sr no", "Batch", "Standard", "Admission", "Computer", "IDCard", "InstallmentFee", "uniformfee", "Book", "Uniform", "Exam", "Other", "Bus");
                //HttpContext.Current.Session["dt"] = d;
            }
        }
        catch (Exception ex)
        {
            return null;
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
    [WebMethod]
    public static void ViewFile()
    {
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt"];

            operation.createsummary(dtadmission, "SummaryReports", "SummaryReports", 0);


        }
        catch (Exception ex)
        {
            throw;
        }

    }

    [WebMethod]
    public static void SummerViewFile()
    {
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt1"];

            operation.createsummarydisplay(dtadmission, "SummaryReports", "SummaryReports", 0);


        }
        catch (Exception ex)
        {
            throw;
        }

    }

}

