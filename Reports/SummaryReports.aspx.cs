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
using System.Text;
using System.IO;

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

        if (Request.QueryString["Name"] == "Summery Report")
            NormalExcelFileSummery("0");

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

            string did = string.Format(@"select distinct a.batch_code,a.class_name,a.division,roman_keyword+'-'+a.division std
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
(select ISNULL(SUM(Addmission_Fee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and isnull(IsCancelled,0)=0)AdmissionFee,

(select ISNULL(SUM(formfee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new'  and Class_name='{0}' and Division='{1}' {3}   and isnull(IsCancelled,0)=0) FormFee,
((select ISNULL(SUM(Bookfee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and isnull(IsCancelled,0)=0)+
 (select ISNULL(SUM(ExamFee),0)-ISNULL(SUM(penalty_amount),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=9 and Class_ID='{0}' and Division='{1}' {4}   and ISNULL(Isbounced,0)=0))ExamFee,

(select ISNULL(SUM(IDCard),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and isnull(IsCancelled,0)=0) IDcard,

((select ISNULL(SUM(uniform_fee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and isnull(IsCancelled,0)=0)+
 (select (ISNULL(SUM(uniform_fee),0)) -ISNULL(SUM(penalty_amount),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=5 and Class_ID='{0}' and Division='{1}' {4}   and ISNULL(Isbounced,0)=0)) uniformfee,

((select ISNULL(SUM(ITLabfee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and isnull(IsCancelled,0)=0)+
 (select ISNULL(SUM(computer_fee),0)-ISNULL(SUM(penalty_amount),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=9 and Class_ID='{0}' and Division='{1}' {4}   and ISNULL(Isbounced,0)=0))labfee,

((select isnull(sum(book_fee),0)* isnull(sum(noofbookset),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and isnull(IsCancelled,0)=0)+
(select (isnull(sum(book_fee),0)*isnull(sum(no_of_set),0)) -isnull(sum(penalty_amount),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=6 and Class_ID='{0}' and Division='{1}' {4}   and ISNULL(Isbounced,0)=0)) bookfee,
 
(select ISNULL(SUM(installmentfee),0)-ISNULL(SUM(penalty_amount),0) from tblfeemaster where fee_type=9 and Acadmic_Year={2} and Class_name='{0}' and Division='{1}' {4}   and isnull(IsCancelled,0)=0) installmentfee,

(select ISNULL(SUM(bus_fee),0)-ISNULL(SUM(penalty_amount),0) from tblfeemaster where fee_type=11 and Acadmic_Year={2} and Class_name='{0}' and Division='{1}' {4}   and isnull(IsCancelled,0)=0)busfee,

(select isnull(sum(other_fee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and isnull(IsCancelled,0)=0) otherfee
            from tbladmissionfeemaster a where Acadmic_Year={2} and isnull(IsCancelled,0)=0 and Class_name='{0}'", Convert.ToString(rows["class_name"]), Convert.ToString(rows["division"]), Convert.ToInt32(HttpContext.Current.Session["year"]), conn, conn1);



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

    [WebMethod]
    public static string summaryfeedetails(string startdate, string enddate, string student, string batchcode, string ClassID, string Division)
    {
       
        try
        {
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();
            if (startdate != "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("yyyy-dd-MM");
            }
            if (enddate != "")
            {
                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("yyyy-dd-MM");
            }
            
            OperationClass operation = new OperationClass();
            StringBuilder sb = new StringBuilder();
            List<int> totalAmountall = new List<int>();

            string[] parName = { "@Applicant_type", "@Batch_Code", "@Class_Name", "@Division", "@StartDate", "@EndDate", "@AcdmicYear" };
            string[] parValue = { student , batchcode , ClassID , Division, startdate , enddate ,HttpContext.Current.Session["Year"].ToString()};
            DataTable dt = operation.GetTable("Sp_SummaryReports", parName, parValue);
            if (dt.Rows.Count == 0)
            {
                return "404";
            }

          
            sb.Append("<tr style='background-color: #55d7d5;'>");
            sb.Append("<Th>SR NO</Th>");
            int CheckCodeIndexNo = 0;
            for (int i = 1; i < dt.Columns.Count; i++)
            {
                sb.Append("<Th style='font-size: 10px;'>" + dt.Columns[i].ColumnName.ToString().ToUpper() + "</Th>");
                if (dt.Columns[i].ColumnName.ToString().ToUpper() == "CODE")
                    CheckCodeIndexNo = i;
            }
            sb.Append("</tr>");

            int SrNo = 0;
            foreach (DataRow ro in dt.Rows)
            {
                SrNo++;
                sb.Append("<tr class='" + (SrNo % 2 == 0 ? "even" : "Odd") + "' " + (Convert.ToBoolean(ro[0]) ? "style='color: red;" : "" )+ "'>");

                sb.Append("<Td>" + SrNo + "</Td>");
                int Count = 0;
                for (int i = 1; i < dt.Columns.Count; i++)
                {
                    if (i > CheckCodeIndexNo)
                    {
                        if (SrNo == 1)
                        {
                            totalAmountall.Add(Convert.ToInt32(ro[i]));
                        }
                        else
                        {
                            totalAmountall[Count] += Convert.ToInt32(ro[i]);
                        }
                        Count++;
                    }
                    
                    sb.Append("<Td>" + ro[i] + "</Td>");
               
                }
                sb.Append("</tr>");
            }

            sb.Append("<tr>");
            sb.Append("<Th Colspan='"+(CheckCodeIndexNo + 1) +"' style='text-align:center;'>Total Amount</Th>");
            for (int i = 0; i < totalAmountall.Count; i++)
            {
                sb.Append("<Th>" + totalAmountall[i].ToString() + ".00</Th>");
            }
            sb.Append("</tr>");
            HttpContext.Current.Session["html"] = sb.ToString();
            return sb.ToString();

        }
        catch (Exception ex)
        {
            return null;
        }
    }


    [WebMethod]
    public static List<BusinessEntities> summaryfeedetailsold(string startdate, string enddate, string student, string batchcode, string ClassID, string Division)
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
                conn2 = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101),'" + enddate + "')>=0";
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
                    if (student != "YYY" || student != "")
                    {
                        condition1 = condition1 + " and convert(varchar,batch_code) in (select distinct BatchCode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                    }
                    else
                    {
                        condition1 = condition1 + " and convert(varchar,a.batch_code) in (select distinct BatchCode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                    }
                 }
                orderClause = " order by convert(varchar,a.Admission_Date,103) asc";
            }

            if (ClassID != "" && ClassID != "0" && ClassID.ToLower() != "select")
            {
                condition += " and a.class_name='" + ClassID + "'";
                if (student != "YYY" || student != "")
                {
                    condition1 += " and class_id='" + ClassID + "'";
                }
                else
                {
                    condition1 += " and a.class_id='" + ClassID + "'";
                }
               
            }

            if (Division != "" && Division != "0" && Division != "null" && Division.ToLower() != "select")
            {
                condition += " and lower(a.division)='" + Division + "'";
                if (student != "YYY" || student != "")
                {
                    condition1 += " and lower(division)='" + Division + "'";
                }
                else
                {
                    condition1 += " and lower(a.division)='" + Division + "'";
                }
            }
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";            
            DataTable dtadmin = new DataTable();
            if (student.ToUpper() != "YYY" && batchcode.ToUpper() != "YYY")
            {
                string did = string.Format(@"select distinct a.batch_code,a.class_name,a.division,roman_keyword+'-'+a.division std
from tbladmissionfeemaster a,tblclassmaster b
where a.acadmic_year={0} and a.batch_code in ({2}) {1} and a.acadmic_year=b.acadmic_year and a.class_name=b.class_name and lower(Applicant_type)!='new'
order by batch_code,class_name,division asc  ", Convert.ToInt32(HttpContext.Current.Session["year"]), condition,BatchCodeList);
                Data = operation.GetTable4Command(did);
            }
            else
            {
//                string did = string.Format(@"select distinct top 1(a.batch_code),a.class_name,a.division,roman_keyword+'/'+a.division std
//from tbladmissionfeemaster a,tblclassmaster b
//where a.acadmic_year={0} {1} and a.acadmic_year=b.acadmic_year and a.class_name=b.class_name and lower(Applicant_type)!='new'
//order by batch_code,class_name,division asc  ", Convert.ToInt32(HttpContext.Current.Session["year"]), condition);

                string did = string.Format(@"select distinct (a.batch_code),a.class_name,a.division,roman_keyword+'-'+a.division std
from tbladmissionfeemaster a,tblclassmaster b
where a.acadmic_year={0} and a.batch_code in ({2}) and a.acadmic_year=b.acadmic_year and a.class_name=b.class_name and lower(Applicant_type)!='new'
{1}
order by batch_code,class_name,division asc  ", Convert.ToInt32(HttpContext.Current.Session["year"]), condition,BatchCodeList);
                //  -- conn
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
                                new DataColumn("Lab"),new DataColumn("Snack"), new DataColumn("Tuition"), new DataColumn("TermI"),   new DataColumn("TermII"),new DataColumn("Paid"),new DataColumn("Iscancelled"),new DataColumn("Studentcode"),new DataColumn("GRNo")//27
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

                Dfee1.Columns.AddRange(new DataColumn[]
                                {
                                new DataColumn("batch_code"),new DataColumn("class_name"), new DataColumn("division"),  new DataColumn("Name") , new DataColumn("AdmissionFee"),               //2
                                new DataColumn("Receipt_Amount"),     new DataColumn("Fee_Amount"), new DataColumn("Dance_Fee"),   //6        
                                new DataColumn("Date"),        new DataColumn("Total"), new DataColumn("FormFee"),//10
                                new DataColumn("ExamFee"), new DataColumn("IDcard"),new DataColumn("uniformfee"),new DataColumn("labfee"),new DataColumn("bookfee"),new DataColumn("installmentfee"),new DataColumn("busfee"),
                                new DataColumn("otherfee"),        new DataColumn("LateFees"), new DataColumn("Smart"),new DataColumn("Fee_Paid"), new DataColumn("Lab"),new DataColumn("Snack"),new DataColumn("ChequeBounce"),
                                new DataColumn("Tuition"),        new DataColumn("TermI"), new DataColumn("TermII"), new DataColumn("additional"),new DataColumn("paid"),new DataColumn("Iscancelled"),new DataColumn("Studentcode"),new DataColumn("GRNo")
                                });

                foreach (DataRow rows in dt.Rows)
                {
                    string insertment = "";
                    DataView dvstudentwise = new DataView();
                    if (ClassID != "0" && ClassID != "Select")
                        dvstudentwise = new DataView(Data, " batch_code='" + Convert.ToString(rows["batch_code"]) + "' and class_name='" + ClassID + "' ", "division", DataViewRowState.OriginalRows);
                    else
                        dvstudentwise = new DataView(Data, " batch_code='" + Convert.ToString(rows["batch_code"]) + "'", "division", DataViewRowState.OriginalRows);

          

                    if (student.ToUpper() == "YYY" && batchcode.ToUpper() == "YYY")
                    {
                        DataTable totalstudent = operation.GetTable4Command(string.Format(@"select distinct(a.Applicant_type) as Applicant_type,a.Class_name,a.Division from tbladmissionfeemaster a,tblfeemaster b
where a.Acadmic_Year={0} and a.Applicant_type!='NEW' and  a.acadmic_year=b.acadmic_year and 
DATEDIFF(d,convert(varchar,a.Admission_Date,101),'" + startdate + "' )<=0 and DATEDIFF(d,convert(varchar,a.Admission_Date,101),'" + enddate + "')>=0 union select distinct(b.applicant_no) as Applicant_type,b.Class_ID as Class_name,b.Division from tbladmissionfeemaster a,tblfeemaster b where a.Acadmic_Year={0} and a.Applicant_type!='NEW' and  a.acadmic_year=b.acadmic_year and DATEDIFF(d,convert(varchar,b.Created_On,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,b.Created_On,101),'" + enddate + "')>=0 and b.applicant_no not in (select distinct(a.Applicant_type) as Applicant_type from tbladmissionfeemaster a,tblfeemaster b where a.Acadmic_Year={0} and a.Applicant_type!='NEW' and  a.acadmic_year=b.acadmic_year and DATEDIFF(d,convert(varchar,a.Admission_Date,101),'" + startdate + "' )<=0 and DATEDIFF(d,convert(varchar,a.Admission_Date,101),'" + startdate + "' )>=0 and  a.applicant_type=b.applicant_no )", Convert.ToInt32(HttpContext.Current.Session["Year"])));
                        if (totalstudent.Rows.Count > 0)
                        {
                            Dfee1.Clear();
                            //Dfee1.Columns.AddRange(new DataColumn[]
                            //    {
                            //    new DataColumn("batch_code"),new DataColumn("class_name"), new DataColumn("division"),  new DataColumn("Name") , new DataColumn("AdmissionFee"),               //2
                            //    new DataColumn("Receipt_Amount"),     new DataColumn("Fee_Amount"), new DataColumn("Dance_Fee"),   //6        
                            //    new DataColumn("Date"),        new DataColumn("Total"), new DataColumn("FormFee"),//10
                            //    new DataColumn("ExamFee"), new DataColumn("IDcard"),new DataColumn("uniformfee"),new DataColumn("labfee"),new DataColumn("bookfee"),new DataColumn("installmentfee"),new DataColumn("busfee"),
                            //    new DataColumn("otherfee"),        new DataColumn("LateFees"), new DataColumn("Smart"),new DataColumn("Fee_Paid"), new DataColumn("Lab"),new DataColumn("Snack"),new DataColumn("ChequeBounce"),
                            //    new DataColumn("Tuition"),        new DataColumn("TermI"), new DataColumn("TermII"), new DataColumn("additional"),new DataColumn("paid")
                            //    });
                        }

                        foreach (DataRow yy in totalstudent.Rows)
                        {
                            #region OLD
                            //                            insertment = string.Format(@"
//select distinct a.batch_code, a.Class_name+'/'+a.division as class_name,a.division,( a.Surname + ' ' +  a.Name+' '+a.Father_Name)as Name,(a.Addmission_Fee+a.formfee+a.MaterialCharge+a.IDCard+a.SchoolActivities+a.Sportsfee+a.Other_Fee) as AdmissionFee,convert(varchar,convert(decimal(10,2),ISNULL(c.Fee_Amount,0))) Fee_Amount,ISNULL(d.dance_fee,0) Dance_Fee,
//(select ISNULL(SUM(Addmission_Fee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and isnull(IsCancelled,0)=0 and Applicant_type='{5}')Total,CONVERT(varchar,a.Created_On,103)as Date,
//
//(select ISNULL(SUM(formfee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new'  and Class_name='{0}' and Division='{1}' {3}   and isnull(IsCancelled,0)=0 and Applicant_type='{5}') FormFee,
//((select ISNULL(SUM(Bookfee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and isnull(IsCancelled,0)=0 and Applicant_type='{5}')+
// (select ISNULL(SUM(ExamFee),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=9 and d.Class_ID='{0}' and Division='{1}' {6}   and ISNULL(Isbounced,0)=0 and Applicant_No={5}))ExamFee,
//
//(select ISNULL(SUM(IDCard),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and isnull(IsCancelled,0)=0) IDcard,
//
//((select ISNULL(SUM(uniform_fee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and isnull(IsCancelled,0)=0 and Applicant_type='{5}')+
// (select (ISNULL(SUM(uniform_fee),0)) -ISNULL(SUM(penalty_amount),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=5 and d.Class_ID='{0}' and Division='{1}' {6}   and ISNULL(Isbounced,0)=0 and Applicant_No={5})) uniformfee,
//
//(((select ISNULL(SUM(noofcomputermonth),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and isnull(IsCancelled,0)=0 and Applicant_type='{5}')+
//(select ISNULL(SUM(Nofocompmonth),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=3 and d.Class_ID='{0}' and Division='{1}' {6}   and ISNULL(Isbounced,0)=0 and Applicant_No={5}))*
//(select ITLabfee from tblbatchmaster where Acadmic_Year={2} and Batch_for='{0}'))labfee,
//
//((select isnull(sum(book_fee),0)* isnull(sum(noofbookset),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and isnull(IsCancelled,0)=0 and Applicant_type='{5}')+
//(select (isnull(sum(book_fee),0)*isnull(sum(convert(int,no_of_set)),0)) -isnull(sum(penalty_amount),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=6 and Class_ID='{0}' and Division='{1}' {6}   and ISNULL(Isbounced,0)=0 and Applicant_No={5})) bookfee,
// 
//(select ISNULL(SUM(installmentfee),0)-ISNULL(SUM(penalty_amount),0) from tblfeemaster where fee_type=9 and Acadmic_Year={2} and a.Class_name='{0}' and Division='{1}' {6}   and isnull(IsCancelled,0)=0 and Applicant_No={5}) installmentfee,
//
//(select ISNULL(SUM(Receipt_Amount),0)-ISNULL(SUM(penalty_amount),0) from tblfeemaster where fee_type=11 and Acadmic_Year={2} and d.Class_Id='{0}' and Division='{1}' {6}   and isnull(IsCancelled,0)=0 and Applicant_No={5})busfee,
//
//(select  isnull(Receipt_Amount,0) from tblotherfee where Acadmic_Year={2} and Applicant_No={5}) otherfee,
//((select isnull(sum(LateFees),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and a.Class_name='{0}' and Division='{1}'  {4}   and isnull(IsCancelled,0)=0 and Applicant_type='{5}') +
//(select ISNULL(SUM(latefee),0) from tblfeemaster where Acadmic_Year={2} and d.Class_Id='{0}' and Division='{1}' {6}   and isnull(IsCancelled,0)=0 and Applicant_No={5}))LateFees,
//isnull((select ISNULL(Total,0) from tblCharitableEntry where Applicanttype={5} and AcadmicYear={2}),0) Charity,schoolfund,isnull(SecurityDeposite,0) SecurityDeposite,
//(select ISNULL(SUM(Receipt_Amount),0) from tblfeemaster where Acadmic_Year={2} and Class_ID='{0}' and Division='{1}' {4}  and isnull(IsCancelled,0)=0 and Applicant_No={5})Receipt_Amount,
//(select ISNULL(SUM(Receipt_Amount),0) from tblfeemaster where Acadmic_Year={2} and Class_ID='{0}' and Division='{1}' {4}  and isnull(IsCancelled,0)=0 and Applicant_No={5})Fee_Paid,
//Case 
//when isnull(d.Isbounced,0)=1 then '500.00'
//when isnull(d.Isbounced,0)=0 then '0.00'
//End 'Cheque',
//
//
//
//
//(((select ISNULL(SUM(No_Month_Fees),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {4}   and isnull(IsCancelled,0)=0 and Applicant_type='{5}')+
//(select ISNULL(SUM(No_month_fees),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=9 and d.Class_ID='{0}' and Division='{1}'  {4} and ISNULL(Isbounced,0)=0 and Applicant_No={5}))*
//(select month_fee from tblbatchmaster where Acadmic_Year={2} and Batch_for='{0}'))Tuition,
//
//
//((select ISNULL(SUM(Term_Fee_I),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {4}  and isnull(IsCancelled,0)=0 and Applicant_type='{5}')+
// (select ISNULL(SUM(term_fee_I),0) from tblfeemaster where Acadmic_Year={2}  and Class_ID='{0}' and Division='{1}'  {4}  and ISNULL(Isbounced,0)=0 and Applicant_No={5})) TermI,
//
//((select ISNULL(SUM(Term_Fee_II),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}'  {4}   and isnull(IsCancelled,0)=0 and Applicant_type='{5}')+
// (select ISNULL(SUM(term_fee_II),0) from tblfeemaster where Acadmic_Year={2} and Class_ID='{0}' and Division='{1}' {4}  and ISNULL(Isbounced,0)=0 and Applicant_No={5})) TermII
//
// ,
//					 0 'snack',0'Lab',0'Smart'
//            from tblfeemaster d left join tbladmissionfeemaster a on a.Batch_Code=d.Batch_Code and a.Class_name=d.Class_ID
// and a.Division=d.Division and a.Acadmic_Year=d.acadmic_year and a.Acadmic_Year=d.Acadmic_Year 
//left join tblotherfee b on a.Batch_Code=b.Batch_code and 
//a.Class_name=b.Class_name and a.Division=b.Division and a.Acadmic_Year=b.Acadmic_Year left join 
//tbladditionalfeemaster c on a.Batch_Code=c.Batchcode and a.Class_name=c.Class_name and a.Division=c.Division 
//and a.Acadmic_Year=c.Acadmic_Year where d.Acadmic_Year={2} and a.iscancelled=0 and d.Class_Id='{0}' and d.Division='{1}' {6} and d.Applicant_No={5} and a.Applicant_Type='{5}'", Convert.ToString(yy["class_name"]), Convert.ToString(yy["division"]), Convert.ToInt32(HttpContext.Current.Session["year"]), conn, conn1, yy["Applicant_type"], conn2);
                            //                           ////// //DataTable Dfee1 = operation.GetTable4Command(insertment);
                            #endregion OLD
                            #region OLD11
//                            insertment = string.Format(@"
//select distinct a.batch_code, a.Class_name+'/'+a.division as class_name,a.division,( a.Surname + ' ' +  a.Name+' '+a.Father_Name)as Name,(a.Addmission_Fee+a.formfee+a.MaterialCharge+a.IDCard+a.SchoolActivities+a.Sportsfee+a.Other_Fee) as AdmissionFee,convert(varchar,convert(decimal(10,2),ISNULL(c.Fee_Amount,0))) Fee_Amount,
//(select ISNULL(SUM(Addmission_Fee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and isnull(IsCancelled,0)=0 and Applicant_type='{5}')Total,CONVERT(varchar,a.Created_On,103)as Date,
//
//(select ISNULL(SUM(formfee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new'  and Class_name='{0}' and Division='{1}' {3}   and isnull(IsCancelled,0)=0 and Applicant_type='{5}') FormFee,
//((select ISNULL(SUM(Bookfee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and isnull(IsCancelled,0)=0 and Applicant_type='{5}')+
// (select ISNULL(SUM(ExamFee),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=9 and d.Class_ID='{0}' and Division='{1}' {6}   and ISNULL(Isbounced,0)=0 and Applicant_No={5}))ExamFee,
//
//(select ISNULL(SUM(IDCard),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and isnull(IsCancelled,0)=0) IDcard,
//
//((select ISNULL(SUM(uniform_fee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and isnull(IsCancelled,0)=0 and Applicant_type='{5}')+
// (select (ISNULL(SUM(uniform_fee),0)) -ISNULL(SUM(penalty_amount),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=5 and d.Class_ID='{0}' and Division='{1}' {6}   and ISNULL(Isbounced,0)=0 and Applicant_No={5})) uniformfee,
//
//(((select ISNULL(SUM(noofcomputermonth),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and isnull(IsCancelled,0)=0 and Applicant_type='{5}')+
//(select ISNULL(SUM(Nofocompmonth),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=3 and d.Class_ID='{0}' and Division='{1}' {6}   and ISNULL(Isbounced,0)=0 and Applicant_No={5}))*
//(select ITLabfee from tblbatchmaster where Acadmic_Year={2} and Batch_for='{0}'))labfee,
//
//((select isnull(sum(book_fee),0)* isnull(sum(noofbookset),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and isnull(IsCancelled,0)=0 and Applicant_type='{5}')+
//(select (isnull(sum(Receipt_Amount),0)) -isnull(sum(penalty_amount),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=6 and Class_ID='{0}' and Division='{1}' {6}   and ISNULL(Isbounced,0)=0 and Applicant_No={5})) bookfee,
// 
//(select ISNULL(SUM(installmentfee),0)-ISNULL(SUM(penalty_amount),0) from tblfeemaster where fee_type=9 and Acadmic_Year={2} and a.Class_name='{0}' and Division='{1}' {6}   and isnull(IsCancelled,0)=0 and Applicant_No={5}) installmentfee,
//
//(select ISNULL(SUM(Receipt_Amount),0)-ISNULL(SUM(penalty_amount),0) from tblfeemaster where fee_type=11 and Acadmic_Year={2} and d.Class_Id='{0}' and Division='{1}' {6}   and isnull(IsCancelled,0)=0 and Applicant_No={5})busfee,
//(select ISNULL(SUM(Receipt_Amount),0)-ISNULL(SUM(penalty_amount),0) from tblfeemaster where fee_type=7 and Acadmic_Year={2} and d.Class_Id='{0}' and Division='{1}'  {6}  and isnull(IsCancelled,0)=0 and Applicant_No={5}) Additional,
// (select ISNULL(SUM(Receipt_Amount),0)-ISNULL(SUM(penalty_amount),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=10 and d.Class_ID='{0}' and Division='{1}' {6}  and ISNULL(Isbounced,0)=0 and Applicant_No={5}) Dance_Fee,
//(select  isnull(Receipt_Amount,0) from tblotherfee where Acadmic_Year={2} and Applicant_No={5}) otherfee,
//((select isnull(sum(LateFees),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and a.Class_name='{0}' and Division='{1}'  {4}   and isnull(IsCancelled,0)=0 and Applicant_type='{5}') +
//(select ISNULL(SUM(latefee),0) from tblfeemaster where Acadmic_Year={2} and d.Class_Id='{0}' and Division='{1}' {6}   and isnull(IsCancelled,0)=0 and Applicant_No={5}))LateFees,
//isnull((select ISNULL(Total,0) from tblCharitableEntry where Applicanttype={5} and AcadmicYear={2}),0) Charity,schoolfund,isnull(SecurityDeposite,0) SecurityDeposite,
//(select ISNULL(SUM(Receipt_Amount),0) from tblfeemaster where Acadmic_Year={2} and Class_ID='{0}' and Division='{1}' {4}  and isnull(IsCancelled,0)=0 and Applicant_No={5})Receipt_Amount,
//(select ISNULL(SUM(Receipt_Amount),0) from tblfeemaster where Acadmic_Year={2} and Class_ID='{0}' and Division='{1}' {4}  and isnull(IsCancelled,0)=0 and Applicant_No={5})Fee_Paid,
//Case 
//when isnull(d.Isbounced,0)=1 then '500.00'
//when isnull(d.Isbounced,0)=0 then '0.00'
//End 'Cheque',
//
//
//
//
//(((select ISNULL(SUM(No_Month_Fees),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {4}   and isnull(IsCancelled,0)=0 and Applicant_type='{5}')+
//(select ISNULL(SUM(No_month_fees),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=9 and d.Class_ID='{0}' and Division='{1}'  {4} and ISNULL(Isbounced,0)=0 and Applicant_No={5}))*
//(select month_fee from tblbatchmaster where Acadmic_Year={2} and Batch_for='{0}'))Tuition,
//
//
//((select ISNULL(SUM(Term_Fee_I),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {4}  and isnull(IsCancelled,0)=0 and Applicant_type='{5}')+
// (select ISNULL(SUM(term_fee_I),0) from tblfeemaster where Acadmic_Year={2}  and Class_ID='{0}' and Division='{1}'  {4}  and ISNULL(Isbounced,0)=0 and Applicant_No={5})) TermI,
//
//((select ISNULL(SUM(Term_Fee_II),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}'  {4}   and isnull(IsCancelled,0)=0 and Applicant_type='{5}')+
// (select ISNULL(SUM(term_fee_II),0) from tblfeemaster where Acadmic_Year={2} and Class_ID='{0}' and Division='{1}' {4}  and ISNULL(Isbounced,0)=0 and Applicant_No={5})) TermII
//
// ,
//					 0 'snack',0'Lab',0'Smart'
//            from tblfeemaster d left join tbladmissionfeemaster a on a.Batch_Code=d.Batch_Code and a.Class_name=d.Class_ID
// and a.Division=d.Division and a.Acadmic_Year=d.acadmic_year and a.Acadmic_Year=d.Acadmic_Year 
//left join tblotherfee b on a.Batch_Code=b.Batch_code and 
//a.Class_name=b.Class_name and a.Division=b.Division and a.Acadmic_Year=b.Acadmic_Year left join 
//tbladditionalfeemaster c on a.Batch_Code=c.Batchcode and a.Class_name=c.Class_name and a.Division=c.Division 
//and a.Acadmic_Year=c.Acadmic_Year where d.Acadmic_Year={2} and a.iscancelled=0 and d.Class_Id='{0}' and d.Division='{1}' {6} and d.Applicant_No={5} and a.Applicant_Type='{5}'", Convert.ToString(yy["class_name"]), Convert.ToString(yy["division"]), Convert.ToInt32(HttpContext.Current.Session["year"]), conn, conn1, yy["Applicant_type"], conn2);
                            ////// //DataTable Dfee1 = operation.GetTable4Command(insertment);

                            #endregion OLD11


                            insertment = string.Format(@"

select distinct a.batch_code, a.Class_name+'-'+a.division as class_name,a.division,( a.Surname + ' ' +  a.Name+' '+a.Father_Name)as Name,applicant_type 'Studentcode', isnull(a.gr_number,0) 'GRNo',
(a.Addmission_Fee+a.formfee+a.MaterialCharge+a.IDCard+a.SchoolActivities+a.Sportsfee+a.Other_Fee+a.Schoolfund) as Total,
(select ISNULL(SUM(Addmission_Fee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}    and Applicant_type='{5}') AdmissionFee ,CONVERT(varchar,a.Created_On,103)as Date,

(select ISNULL(SUM(formfee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new'  and Class_name='{0}' and Division='{1}' {3}   and Applicant_type='{5}') FormFee,
((select ISNULL(SUM(Bookfee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and Applicant_type='{5}')+
 (select ISNULL(SUM(ExamFee),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=9 and d.Class_ID='{0}' and Division='{1}' {6}   and ISNULL(Isbounced,0)=0 and Applicant_No={5}))ExamFee,

(select ISNULL(SUM(IDCard),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3} ) IDcard,

((select ISNULL(SUM(uniform_fee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}  and Applicant_type='{5}')+
 (select (ISNULL(SUM(uniform_fee),0)) -ISNULL(SUM(penalty_amount),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=5 and d.Class_ID='{0}' and Division='{1}' {6}   and ISNULL(Isbounced,0)=0 and Applicant_No={5})) uniformfee,

(((select ISNULL(SUM(noofcomputermonth),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3} and Applicant_type='{5}')+
(select ISNULL(SUM(Nofocompmonth),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=3 and d.Class_ID='{0}' and Division='{1}' {6}   and ISNULL(Isbounced,0)=0 and Applicant_No={5}))*
(select ITLabfee from tblbatchmaster where Acadmic_Year={2} and Batch_for='{0}'))labfee,

((select isnull(sum(book_fee),0)* isnull(sum(noofbookset),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}  and Applicant_type='{5}')+
(select (isnull(sum(Receipt_Amount),0)) -isnull(sum(penalty_amount),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=6 and Class_ID='{0}' and Division='{1}' {6}   and ISNULL(Isbounced,0)=0 and Applicant_No={5})) bookfee,
 
(select ISNULL(SUM(installmentfee),0)-ISNULL(SUM(penalty_amount),0) from tblfeemaster where fee_type=9 and Acadmic_Year={2} and a.Class_name='{0}' and Division='{1}' {6}  and Applicant_No={5}) installmentfee,

(select ISNULL(SUM(Receipt_Amount),0)-ISNULL(SUM(penalty_amount),0) from tblfeemaster where fee_type=11 and Acadmic_Year={2} and d.Class_Id='{0}' and Division='{1}' {6}  and Applicant_No={5})busfee,
(select ISNULL(SUM(Receipt_Amount),0)-ISNULL(SUM(penalty_amount),0) from tblfeemaster where fee_type=7 and Acadmic_Year={2} and d.Class_Id='{0}' and Division='{1}'  {6}  and Applicant_No={5}) Additional,
 (select ISNULL(SUM(Receipt_Amount),0)-ISNULL(SUM(penalty_amount),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=10 and d.Class_ID='{0}' and Division='{1}' {6}  and ISNULL(Isbounced,0)=0 and Applicant_No={5}) Dance_Fee,
(select  ISNULL(SUM(Receipt_Amount),0) from tblotherfee where Acadmic_Year={2} and Applicant_No={5}) otherfee,
((select isnull(sum(LateFees),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and a.Class_name='{0}' and Division='{1}'  {4}   and Applicant_type='{5}') +
(select ISNULL(SUM(latefee),0) from tblfeemaster where Acadmic_Year={2} and d.Class_Id='{0}' and Division='{1}' {6}  and Applicant_No={5}))LateFees,

isnull(SecurityDeposite,0) SecurityDeposite,
(select ISNULL(SUM(Receipt_Amount),0) from tblfeemaster where Acadmic_Year={2} and Class_ID='{0}' and Division='{1}' {4}  and Applicant_No={5})Receipt_Amount,
(select ISNULL(SUM(Receipt_Amount),0) from tblfeemaster where Acadmic_Year={2} and Class_ID='{0}' and Division='{1}' {4}  and Applicant_No={5})Fee_Paid,
Case 
when isnull(d.Isbounced,0)=1 then '500.00'
when isnull(d.Isbounced,0)=0 then '0.00'
End 'Cheque',




(((select ISNULL(SUM(No_Month_Fees),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {4}  and Applicant_type='{5}')+
(select ISNULL(SUM(No_month_fees),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=9 and d.Class_ID='{0}' and Division='{1}'  {4} and ISNULL(Isbounced,0)=0 and Applicant_No={5}))*
(select month_fee from tblbatchmaster where Acadmic_Year={2} and Batch_for='{0}'))Tuition,

(  select
(( (select isnull((
(select fee_paid from tbladmissionfeemaster where Applicant_type='{5}' 
and acadmic_year=(Select MAX(Acadmic_Year) from tbladmissionfeemaster where Applicant_type='{5}') and ISNULL(isbounced,0)=0)),0))
-(select isnull((
(select penalty_amount from tbladmissionfeemaster where Applicant_type='{5}' 
and acadmic_year=(Select MAX(Acadmic_Year) from tbladmissionfeemaster where Applicant_type='{5}') )),0) )
+(select isnull((
select sum(Receipt_amount) from tblfeemaster where Applicant_no='{5}' and acadmic_year=
(Select MAX(Acadmic_Year) from tbladmissionfeemaster where Applicant_type='{5}')
and isbounced!=1 and fee_type in(3,9)),0))
)-(select isnull((
select sum(latefee) from tblfeemaster where Applicant_no='{5}' and acadmic_year=
(Select MAX(Acadmic_Year) from tbladmissionfeemaster where Applicant_type='{5}')),0)))TotalPaid)paid,




((select ISNULL(SUM(Term_Fee_I),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {4}  and Applicant_type='{5}')+
 (select ISNULL(SUM(term_fee_I),0) from tblfeemaster where Acadmic_Year={2}  and Class_ID='{0}' and Division='{1}'  {4}  and ISNULL(Isbounced,0)=0 and Applicant_No={5})) TermI,

((select ISNULL(SUM(Term_Fee_II),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}'  {4}  and Applicant_type='{5}')+
 (select ISNULL(SUM(term_fee_II),0) from tblfeemaster where Acadmic_Year={2} and Class_ID='{0}' and Division='{1}' {4}  and ISNULL(Isbounced,0)=0 and Applicant_No={5})) TermII

 ,
					 0 'snack',0'Lab',0'Smart',  isnull(a.iscancelled,0) iscancelled

from tbladmissionfeemaster a , tblfeemaster d , tblotherfee b ,tbladditionfee c , tblbatchmaster e
where a.Acadmic_Year=7 and lower(Applicant_type)!='new'
 and a.Class_Name='{0}' and a.Division='{1}'  
and a.Acadmic_Year=b.Acadmic_Year and a.Acadmic_Year=d.Acadmic_Year and a.Acadmic_Year=b.Acadmic_Year and a.Acadmic_Year=c.Acadmic_Year 
and a.Acadmic_Year=e.Acadmic_Year 
and a.Batch_Code=d.Batch_Code and a.Class_Name=e.Batch_for
and a.Batch_Code=d.Batch_Code and a.Class_Name=d.Class_ID and a.Division=d.Division 
{3}  and Applicant_type='{5}'
  
 


",
 Convert.ToString(yy["class_name"]), Convert.ToString(yy["division"]), Convert.ToInt32(HttpContext.Current.Session["year"]), conn, conn1, yy["Applicant_type"], conn2);


                            DataTable yydt = operation.GetTable4Command(insertment);

                            if (yydt.Rows.Count > 0)
                            {
                                DataRow row = Dfee1.NewRow();
                                row[4] = "0"; row[5] = "0"; row[6] = "0"; row[7] = "0"; row[8] = "0"; row[9] = "0"; row[10] = "0";
                                row[11] = "0"; row[28] = "0";
                                foreach (DataRow rr in yydt.Rows)
                                {

                                    row[0] = rr["batch_code"];
                                    row[1] = rr["class_name"];
                                    row[2] = rr["division"];
                                    row[3] = rr["Name"];
                                    row[4] = rr["AdmissionFee"] == DBNull.Value ? "0" : rr["AdmissionFee"];
                                    row[5] = rr["Receipt_Amount"] == DBNull.Value ? "0" : rr["Receipt_Amount"];
                                    //row[6] = rr["Fee_Amount"];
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
                                    row[28] = rr["Additional"];
                                    row[29] = rr["paid"];
                                    row[30] = rr["iscancelled"];
                                    row[31] = rr["Studentcode"];
                                    row[32] = rr["GRNo"];
                                    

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
DATEDIFF(d,convert(varchar,a.Admission_Date,101),'" + startdate + "' )<=0 and DATEDIFF(d,convert(varchar,a.Admission_Date,101),'" + enddate + "')>=0  union select distinct(b.applicant_no) as Applicant_type from tblfeemaster b where b.Acadmic_Year={0} and b.Batch_Code='{1}' and b.Class_ID='{2}' and b.Division='{3}'  and DATEDIFF(d,convert(varchar,b.Created_On,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,b.Created_On,101),'" + enddate + "')>=0 and b.applicant_no not in (select distinct(a.Applicant_type) as Applicant_type from tbladmissionfeemaster a,tblfeemaster b where a.Acadmic_Year={0} and a.Applicant_type!='NEW' and  a.acadmic_year=b.acadmic_year and DATEDIFF(d,convert(varchar,a.Admission_Date,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.Created_On,101),'" + enddate + "')>=0 and a.applicant_type=b.applicant_no )", Convert.ToString(HttpContext.Current.Session["Year"]), Convert.ToString(rows["batch_code"]), Convert.ToString(rows["class_name"]), Convert.ToString(rows["division"])));
                        if (totalstudent.Rows.Count > 0)
                        {
                            Dfee1.Clear();
                            //Dfee1.Columns.AddRange(new DataColumn[]
                            //    {
                            //    new DataColumn("batch_code"),new DataColumn("class_name"), new DataColumn("division"),  new DataColumn("Name") , new DataColumn("AdmissionFee"),               //2
                            //    new DataColumn("Receipt_Amount"),     new DataColumn("Fee_Amount"), new DataColumn("Dance_Fee"),   //6        
                            //    new DataColumn("Date"),        new DataColumn("Total"), new DataColumn("FormFee"),//10
                            //    new DataColumn("ExamFee"), new DataColumn("IDcard"),new DataColumn("uniformfee"),new DataColumn("labfee"),new DataColumn("bookfee"),new DataColumn("installmentfee"),new DataColumn("busfee"),
                            //    new DataColumn("otherfee"),        new DataColumn("LateFees"), new DataColumn("Smart"),new DataColumn("Fee_Paid"), new DataColumn("Lab"),new DataColumn("Snack"),new DataColumn("ChequeBounce"),
                            //    new DataColumn("Tuition"),        new DataColumn("TermI"), new DataColumn("TermII"), new DataColumn("additional"),new DataColumn("paid")
                            //    });
                        }

                        foreach (DataRow yy in totalstudent.Rows)
                        {
                            insertment = string.Format(@"
select distinct a.batch_code, a.Class_name+'-'+a.division as class_name,a.division,( a.Surname + ' ' +  a.Name+' '+a.Father_Name)as Name,applicant_type 'Studentcode', isnull(a.gr_number,0) 'GRNo',
(a.Addmission_Fee+a.formfee+a.MaterialCharge+a.IDCard+a.SchoolActivities+a.Sportsfee+a.Other_Fee) as AdmissionFee,convert(varchar,convert(decimal(10,2),ISNULL(c.Fee_Amount,0))) Fee_Amount,ISNULL(d.dance_fee,0) Dance_Fee,
(select ISNULL(SUM(Addmission_Fee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}'  
and Division='{1}'  {3} and isnull(fee_paid,0)!=0.00  and Applicant_type='{5}')
+
(select Addmission_Fee from (select ISNULL(max(Addmission_Fee),0)Addmission_Fee, max(b.receipt_no)receipt_no from tbladmissionfeemaster a, tblfeemaster b where a.Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}'  
and a.Division='{1}'  {3} and a.acadmic_year=b.acadmic_year  and isnull(Receipt_Amount,0)!=0.00 and 
convert(varchar,applicant_type)=applicant_no {3}  and isnull(fee_paid,0)=0.00 and isnull(installmentfee,0)!=0.00 and Applicant_type='{5}') a ) Total,
CONVERT(varchar,a.Created_On,103)as Date,

(select ISNULL(SUM(formfee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new'  and Class_name='{0}' and Division='{1}' {3}  and Applicant_type='{5}') FormFee,
((select ISNULL(SUM(Bookfee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and Applicant_type='{5}')+
 (select ISNULL(SUM(ExamFee),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=9 and d.Class_ID='{0}' and Division='{1}' {6}   and ISNULL(Isbounced,0)=0 and Applicant_No={5}))ExamFee,

(select ISNULL(SUM(IDCard),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3} ) IDcard,

((select ISNULL(SUM(uniform_fee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and Applicant_type='{5}')+
 (select (ISNULL(SUM(uniform_fee),0)) -ISNULL(SUM(penalty_amount),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=5 and d.Class_ID='{0}' and Division='{1}' {6}   and ISNULL(Isbounced,0)=0 and Applicant_No={5})) uniformfee,

(((select ISNULL(SUM(noofcomputermonth),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}  and Applicant_type='{5}')+
(select ISNULL(SUM(Nofocompmonth),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=3 and d.Class_ID='{0}' and Division='{1}' {6}   and ISNULL(Isbounced,0)=0 and Applicant_No={5}))*
(select ITLabfee from tblbatchmaster where Acadmic_Year={2} and Batch_for='{0}'))labfee,

((select isnull(sum(book_fee),0)* isnull(sum(noofbookset),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}  and Applicant_type='{5}')+
(select (isnull(sum(book_fee),0)*isnull(sum(convert(int,no_of_set)),0)) -isnull(sum(penalty_amount),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=6 and Class_ID='{0}' and Division='{1}' {6}   and ISNULL(Isbounced,0)=0 and Applicant_No={5})) bookfee,
 
(select ISNULL(SUM(installmentfee),0)-ISNULL(SUM(penalty_amount),0) from tblfeemaster where fee_type=9 and Acadmic_Year={2} and a.Class_name='{0}' and Division='{1}' {6}  and Applicant_No={5}) installmentfee,

(select ISNULL(SUM(Receipt_Amount),0)-ISNULL(SUM(penalty_amount),0) from tblfeemaster where fee_type=11 and Acadmic_Year={2} and d.Class_Id='{0}' and Division='{1}' {6}  and Applicant_No={5})busfee,

(select  isnull(Receipt_Amount,0) from tblotherfee where Acadmic_Year={2} and Applicant_No={5}) otherfee,
((select isnull(sum(LateFees),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and a.Class_name='{0}' and Division='{1}'  {4}  and Applicant_type='{5}') +
(select ISNULL(SUM(latefee),0) from tblfeemaster where Acadmic_Year={2} and d.Class_Id='{0}' and Division='{1}' {6}  and Applicant_No={5}))LateFees,
isnull((select ISNULL(Total,0) from tblCharitableEntry where Applicanttype={5} and AcadmicYear={2}),0) Charity,schoolfund,isnull(SecurityDeposite,0) SecurityDeposite,
(select ISNULL(SUM(Receipt_Amount),0) from tblfeemaster where Acadmic_Year={2} and Class_ID='{0}' and Division='{1}' {4}   and Applicant_No={5})Receipt_Amount,
(select ISNULL(SUM(Receipt_Amount),0) from tblfeemaster where Acadmic_Year={2} and Class_ID='{0}' and Division='{1}' {4}  and Applicant_No={5})Fee_Paid,
Case 
when isnull(d.Isbounced,0)=1 then '500.00'
when isnull(d.Isbounced,0)=0 then '0.00'
End 'Cheque',

(((select ISNULL(SUM(No_Month_Fees),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {4}  and Applicant_type='{5}')+
(select ISNULL(SUM(No_month_fees),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=9 and d.Class_ID='{0}' and Division='{1}'  {4} and ISNULL(Isbounced,0)=0 and Applicant_No={5}))*
(select month_fee from tblbatchmaster where Acadmic_Year={2} and Batch_for='{0}'))Tuition,

((select ISNULL(SUM(Term_Fee_I),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {4}   and Applicant_type='{5}')+
 (select ISNULL(SUM(term_fee_I),0) from tblfeemaster where Acadmic_Year={2}  and Class_ID='{0}' and Division='{1}'  {4}  and ISNULL(Isbounced,0)=0 and Applicant_No={5})) TermI,

((select ISNULL(SUM(Term_Fee_II),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}'  {4}  and Applicant_type='{5}')+
 (select ISNULL(SUM(term_fee_II),0) from tblfeemaster where Acadmic_Year={2} and Class_ID='{0}' and Division='{1}' {4}  and ISNULL(Isbounced,0)=0 and Applicant_No={5})) TermII
                                    			 ,
					 0 'snack',0'Lab',0'Smart',
(select ISNULL(SUM(Receipt_Amount),0) Receipt_Amount from tblfeemaster where fee_type=7 and Acadmic_Year={2} and d.Class_Id='{0}' and Division='{1}' {6}  and Applicant_No={5})additional,

(  select
(( (select isnull((
(select fee_paid from tbladmissionfeemaster where Applicant_type='{5}' 
and acadmic_year=(Select MAX(Acadmic_Year) from tbladmissionfeemaster where Applicant_type='{5}') and ISNULL(isbounced,0)=0)),0))
-(select isnull((
(select penalty_amount from tbladmissionfeemaster where Applicant_type='{5}' 
and acadmic_year=(Select MAX(Acadmic_Year) from tbladmissionfeemaster where Applicant_type='{5}') )),0) )
+(select isnull((
select sum(Receipt_amount) from tblfeemaster where Applicant_no='{5}' and acadmic_year=
(Select MAX(Acadmic_Year) from tbladmissionfeemaster where Applicant_type='{5}')
and isbounced!=1 and fee_type in(3,9)),0))
)-(select isnull((
select sum(latefee) from tblfeemaster where Applicant_no='{5}' and acadmic_year=
(Select MAX(Acadmic_Year) from tbladmissionfeemaster where Applicant_type='{5}')),0)))TotalPaid)paid , isnull(a.iscancelled,0) iscancelled

            from tblfeemaster d left join tbladmissionfeemaster a on a.Batch_Code=d.Batch_Code and a.Class_name=d.Class_ID
 and a.Division=d.Division and a.Acadmic_Year=d.acadmic_year and a.Acadmic_Year=d.Acadmic_Year 
left join tblotherfee b on a.Batch_Code=b.Batch_code and 
a.Class_name=b.Class_name and a.Division=b.Division and a.Acadmic_Year=b.Acadmic_Year left join 
tbladditionalfeemaster c on a.Batch_Code=c.Batchcode and a.Class_name=c.Class_name and a.Division=c.Division 
and a.Acadmic_Year=c.Acadmic_Year where d.Acadmic_Year={2} and d.Class_Id='{0}' and d.Division='{1}' {6} and d.Applicant_No={5} and a.Applicant_Type='{5}'", Convert.ToString(rows["class_name"]), Convert.ToString(rows["division"]), Convert.ToInt32(HttpContext.Current.Session["year"]), conn, conn1, yy["Applicant_type"], conn2);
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
                                    row[20] = rr["Smart"];
                                    row[21] = rr["Fee_Paid"];
                                    row[22] = rr["Lab"];
                                    row[23] = rr["Snack"];
                                    row[24] = rr["Cheque"];
                                    row[25] = rr["Tuition"];
                                    row[26] = rr["TermI"];
                                    row[27] = rr["TermII"];
                                    row[28] = rr["additional"];
                                    row[29] = rr["paid"];
                                    row[30] = rr["iscancelled"];
                                    row[31] = rr["Studentcode"];
                                    row[32] = rr["GRNo"];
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
                            Dfee1.Clear();
                            //Dfee1.Columns.AddRange(new DataColumn[]
                            //    {
                            //    new DataColumn("batch_code"),new DataColumn("class_name"), new DataColumn("division"),  new DataColumn("Name") , new DataColumn("AdmissionFee"),               //2
                            //    new DataColumn("Receipt_Amount"),     new DataColumn("Fee_Amount"), new DataColumn("Dance_Fee"),   //6        
                            //    new DataColumn("Date"),        new DataColumn("Total"), new DataColumn("FormFee"),//10
                            //    new DataColumn("ExamFee"), new DataColumn("IDcard"),new DataColumn("uniformfee"),new DataColumn("labfee"),new DataColumn("bookfee"),new DataColumn("installmentfee"),new DataColumn("busfee"),
                            //    new DataColumn("otherfee"),        new DataColumn("LateFees"), new DataColumn("Smart"),new DataColumn("Fee_Paid"), new DataColumn("Lab"),new DataColumn("Snack"),new DataColumn("ChequeBounce"),
                            //    new DataColumn("Tuition"),        new DataColumn("TermI"), new DataColumn("TermII"), new DataColumn("additional"),new DataColumn("paid")
                            //    });
                        }
                        foreach (DataRow yy in totalstudent.Rows)
                        {
//                            insertment = string.Format(@"select distinct a.batch_code, a.Class_name+'/'+a.division as class_name,a.division,(a.Name+' '+a.Father_Name + ' '+a.Surname)as Name,(isnull(a.Addmission_Fee,0)+isnull(a.formfee,0)+isnull(a.MaterialCharge,0)+isnull(a.IDCard,0)+isnull(a.SchoolActivities,0)+isnull(a.Sportsfee,0)+isnull(a.Other_Fee,0)) as AdmissionFee,b.Receipt_Amount,convert(varchar,convert(decimal(10,2),ISNULL(c.Fee_Amount,0))) Fee_Amount,ISNULL(d.dance_fee,0) Dance_Fee,CONVERT(varchar,a.Admission_Date,103)as Date,
//(select ISNULL(SUM(Addmission_Fee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and isnull(IsCancelled,0)=0 and Applicant_type='{6}')Total,
//
//(select ISNULL(SUM(formfee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new'  and Class_name='{0}' and Division='{1}' {3}   and isnull(IsCancelled,0)=0 and Applicant_type='{6}') FormFee,
//((select ISNULL(SUM(Bookfee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and isnull(IsCancelled,0)=0 and Applicant_type='{6}')+
// (select ISNULL(SUM(ExamFee),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=9 and Class_ID='{0}' and Division='{1}' {4}   and ISNULL(Isbounced,0)=0 and Applicant_No={6}))ExamFee,
//
//(select ISNULL(SUM(IDCard),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and isnull(IsCancelled,0)=0) IDcard,
//
//((select ISNULL(SUM(uniform_fee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and isnull(IsCancelled,0)=0 and Applicant_type='{6}')+
// (select (ISNULL(SUM(uniform_fee),0)) -ISNULL(SUM(penalty_amount),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=5 and Class_ID='{0}' and Division='{1}' {4}   and ISNULL(Isbounced,0)=0 and Applicant_No={6})) uniformfee,
//
//((select ISNULL(SUM(ITLabfee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and isnull(IsCancelled,0)=0 and Applicant_type='{6}')+
//(select ISNULL(SUM(computer_fee),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=9 and Class_ID='{0}' and Division='{1}' {4}   and ISNULL(Isbounced,0)=0 and Applicant_No={6}))labfee,
//
//((select isnull(sum(book_fee),0)* isnull(sum(noofbookset),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and isnull(IsCancelled,0)=0 and Applicant_type='{6}')+
//(select (isnull(sum(book_fee),0)*isnull(sum(convert(int,no_of_set)),0)) -isnull(sum(penalty_amount),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=6 and Class_ID='{0}' and Division='{1}' {4}   and ISNULL(Isbounced,0)=0 and Applicant_No={6})) bookfee,
// 
//(select ISNULL(SUM(installmentfee),0)-ISNULL(SUM(penalty_amount),0) from tblfeemaster where fee_type=12 and Acadmic_Year={2} and a.Class_name='{0}' and Division='{1}' {4}   and isnull(IsCancelled,0)=0 and Applicant_No={6}) installmentfee,
//
//(select ISNULL(SUM(bus_fee),0)-ISNULL(SUM(penalty_amount),0) from tblfeemaster where fee_type=11 and Acadmic_Year={2} and a.Class_name='{0}' and Division='{1}' {4}   and isnull(IsCancelled,0)=0)busfee,
//
//(select  isnull(Receipt_Amount,0) from tblotherfee where Acadmic_Year={2} and Applicant_No={6}) otherfee,
//((select isnull(sum(LateFees),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and a.Class_name='{0}' and Division='{1}'  {4}   and isnull(IsCancelled,0)=0 and Applicant_type='{6}') +
//(select ISNULL(SUM(latefee),0) from tblfeemaster where Acadmic_Year={2} and a.Class_name='{0}' and Division='{1}' {4}   and isnull(IsCancelled,0)=0 and Applicant_No={6}))LateFees,
//isnull((select ISNULL(Total,0) from tblCharitableEntry where Applicanttype={6} and AcadmicYear={2}),0) Charity,schoolfund,isnull(SecurityDeposite,0) SecurityDeposite,a.Fee_Paid,
//Case 
//when isnull(a.Isbounced,0)=1 or isnull(d.Isbounced,0)=1 then '500.00'
//when isnull(a.Isbounced,0)=0 or isnull(d.Isbounced,0)=0 then '0.00'
//End 'Cheque',
//((select ISNULL(SUM(smartclassfee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and isnull(IsCancelled,0)=0 and Applicant_type='{6}')+
//(select (ISNULL(SUM(smart_fee),0)* ISNULL(SUM(no_smart_fee),0)) from tblfeemaster where Acadmic_Year={2} and Fee_Type=9 and d.Class_ID='{0}' and Division='{1}' {7}   and ISNULL(Isbounced,0)=0 and Applicant_No={6}))Smart,
//
//((select ISNULL(SUM(laboratry),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and isnull(IsCancelled,0)=0 and Applicant_type='{6}')+
//(select (ISNULL(SUM(laboratory_fee),0)* ISNULL(SUM(no_lab_fee),0)) from tblfeemaster where Acadmic_Year={2} and Fee_Type=9 and d.Class_ID='{0}' and Division='{1}' {7}   and ISNULL(Isbounced,0)=0 and Applicant_No={6}))Lab,
//
//((select ISNULL(SUM(snacks),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and isnull(IsCancelled,0)=0 and Applicant_type='{6}')+
//(select (ISNULL(SUM(snack_fee),0)* ISNULL(SUM(no_snack_fee),0)) from tblfeemaster where Acadmic_Year={2} and Fee_Type=9 and d.Class_ID='{0}' and Division='{1}' {7}   and ISNULL(Isbounced,0)=0 and Applicant_No={6}))Snack
//            from tbladmissionfeemaster a left join tblotherfee b on a.Batch_Code=b.Batch_code and a.Class_name=b.Class_name and a.Division=b.Division and a.Acadmic_Year=b.Acadmic_Year left join tbladditionalfeemaster c on a.Batch_Code=c.Batchcode and a.Class_name=c.Class_name and a.Division=c.Division and a.Acadmic_Year=c.Acadmic_Year left join tblfeemaster d on a.Batch_Code=d.Batch_Code and a.Class_name=d.Class_ID and a.Division=d.Division and a.Acadmic_Year=d.acadmic_year where a.Acadmic_Year={2} and a.iscancelled=0 and a.Class_name='{0}' and a.Division='{1}' {5} {3} 
//union all
//
//select distinct a.batch_code, a.Class_name+'/'+a.division as class_name,a.division,( a.Surname + ' ' +  a.Name+' '+a.Father_Name)as Name,(a.Addmission_Fee+a.formfee+a.MaterialCharge+a.IDCard+a.SchoolActivities+a.Sportsfee+a.Other_Fee) as AdmissionFee,b.Receipt_Amount,convert(varchar,convert(decimal(10,2),ISNULL(c.Fee_Amount,0))) Fee_Amount,ISNULL(d.dance_fee,0) Dance_Fee,CONVERT(varchar,a.Admission_Date,103)as Date,
//(select ISNULL(SUM(Addmission_Fee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and isnull(IsCancelled,0)=0 and Applicant_type='{6}')Total,
//
//(select ISNULL(SUM(formfee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new'  and Class_name='{0}' and Division='{1}' {3}   and isnull(IsCancelled,0)=0 and Applicant_type='{6}') FormFee,
//((select ISNULL(SUM(Bookfee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and isnull(IsCancelled,0)=0 and Applicant_type='{6}')+
// (select ISNULL(SUM(ExamFee),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=9 and d.Class_ID='{0}' and Division='{1}' {7}   and ISNULL(Isbounced,0)=0 and Applicant_No={6}))ExamFee,
//
//(select ISNULL(SUM(IDCard),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and isnull(IsCancelled,0)=0) IDcard,
//
//((select ISNULL(SUM(uniform_fee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and isnull(IsCancelled,0)=0 and Applicant_type='{6}')+
// (select (ISNULL(SUM(uniform_fee),0)) -ISNULL(SUM(penalty_amount),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=5 and d.Class_ID='{0}' and Division='{1}' {7}   and ISNULL(Isbounced,0)=0 and Applicant_No={6})) uniformfee,
//
//((select ISNULL(SUM(ITLabfee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and isnull(IsCancelled,0)=0 and Applicant_type='{6}')+
//(select ISNULL(SUM(computer_fee),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=9 and d.Class_ID='{0}' and Division='{1}' {7}   and ISNULL(Isbounced,0)=0 and Applicant_No={6}))labfee,
//
//((select isnull(sum(book_fee),0)* isnull(sum(noofbookset),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and isnull(IsCancelled,0)=0 and Applicant_type='{6}')+
//(select (isnull(sum(book_fee),0)*isnull(sum(convert(int,no_of_set)),0)) -isnull(sum(penalty_amount),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=6 and Class_ID='{0}' and Division='{1}' {7}   and ISNULL(Isbounced,0)=0 and Applicant_No={6})) bookfee,
// 
//(select ISNULL(SUM(installmentfee),0)-ISNULL(SUM(penalty_amount),0) from tblfeemaster where fee_type=12 and Acadmic_Year={2} and a.Class_name='{0}' and Division='{1}' {7}   and isnull(IsCancelled,0)=0 and Applicant_No={6}) installmentfee,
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
//((select ISNULL(SUM(smartclassfee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and isnull(IsCancelled,0)=0 and Applicant_type='{6}')+
//(select (ISNULL(SUM(smart_fee),0)* ISNULL(SUM(no_smart_fee),0)) from tblfeemaster where Acadmic_Year={2} and Fee_Type=9 and d.Class_ID='{0}' and Division='{1}' {7}   and ISNULL(Isbounced,0)=0 and Applicant_No={6}))Smart,
//
//((select ISNULL(SUM(laboratry),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and isnull(IsCancelled,0)=0 and Applicant_type='{6}')+
//(select (ISNULL(SUM(laboratory_fee),0)* ISNULL(SUM(no_lab_fee),0)) from tblfeemaster where Acadmic_Year={2} and Fee_Type=9 and d.Class_ID='{0}' and Division='{1}' {7}   and ISNULL(Isbounced,0)=0 and Applicant_No={6}))Lab,
//
//((select ISNULL(SUM(snacks),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and isnull(IsCancelled,0)=0 and Applicant_type='{6}')+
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
select distinct a.batch_code, a.Class_name+'-'+a.division as class_name,a.division,( a.Surname + ' ' +  a.Name+' '+a.Father_Name)as Name,applicant_type 'Studentcode', isnull(a.gr_number,0) 'GRNo',
(a.Addmission_Fee+a.formfee+a.MaterialCharge+a.IDCard+a.SchoolActivities+a.Sportsfee+a.Other_Fee) as AdmissionFee,convert(varchar,convert(decimal(10,2),ISNULL(c.Fee_Amount,0))) Fee_Amount,ISNULL(d.dance_fee,0) Dance_Fee,
(select ISNULL(SUM(Addmission_Fee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}'  
and Division='{1}'  {3} and isnull(fee_paid,0)!=0.00  and Applicant_type='{5}')
+
(select Addmission_Fee from (select ISNULL(max(Addmission_Fee),0)Addmission_Fee, max(b.receipt_no)receipt_no from tbladmissionfeemaster a, tblfeemaster b where a.Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}'  
and a.Division='{1}'  {3} and a.acadmic_year=b.acadmic_year  and isnull(Receipt_Amount,0)!=0.00 and 
convert(varchar,applicant_type)=applicant_no {3}  and isnull(fee_paid,0)=0.00 and isnull(installmentfee,0)!=0.00 and Applicant_type='{5}') a ) Total,
CONVERT(varchar,a.Created_On,103)as Date,

(select ISNULL(SUM(formfee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new'  and Class_name='{0}' and Division='{1}' {3}   and Applicant_type='{5}') FormFee,
((select ISNULL(SUM(Bookfee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and Applicant_type='{5}')+
 (select ISNULL(SUM(ExamFee),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=9 and d.Class_ID='{0}' and Division='{1}' {6}   and ISNULL(Isbounced,0)=0 and Applicant_No={5}))ExamFee,

(select ISNULL(SUM(IDCard),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3} ) IDcard,

((select ISNULL(SUM(uniform_fee),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}  and Applicant_type='{5}')+
 (select (ISNULL(SUM(uniform_fee),0)) -ISNULL(SUM(penalty_amount),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=5 and d.Class_ID='{0}' and Division='{1}' {6}   and ISNULL(Isbounced,0)=0 and Applicant_No={5})) uniformfee,

(((select ISNULL(SUM(noofcomputermonth),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and Applicant_type='{5}')+
(select ISNULL(SUM(Nofocompmonth),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=3 and d.Class_ID='{0}' and Division='{1}' {6}   and ISNULL(Isbounced,0)=0 and Applicant_No={5}))*
(select ITLabfee from tblbatchmaster where Acadmic_Year={2} and Batch_for='{0}'))labfee,

((select isnull(sum(book_fee),0)* isnull(sum(noofbookset),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {3}   and Applicant_type='{5}')+
(select (isnull(sum(book_fee),0)*isnull(sum(convert(int,no_of_set)),0)) -isnull(sum(penalty_amount),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=6 and Class_ID='{0}' and Division='{1}' {6}   and ISNULL(Isbounced,0)=0 and Applicant_No={5})) bookfee,
 
(select ISNULL(SUM(installmentfee),0)-ISNULL(SUM(penalty_amount),0) from tblfeemaster where fee_type=9 and Acadmic_Year={2} and a.Class_name='{0}' and Division='{1}' {6}    and Applicant_No={5}) installmentfee,

(select ISNULL(SUM(Receipt_Amount),0)-ISNULL(SUM(penalty_amount),0) from tblfeemaster where fee_type=11 and Acadmic_Year={2} and d.Class_Id='{0}' and Division='{1}' {6}   and Applicant_No={5})busfee,

(select  isnull(Receipt_Amount,0) from tblotherfee where Acadmic_Year={2} and Applicant_No={5}) otherfee,
((select isnull(sum(LateFees),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and a.Class_name='{0}' and Division='{1}'  {4}   and Applicant_type='{5}') +
(select ISNULL(SUM(latefee),0) from tblfeemaster where Acadmic_Year={2} and d.Class_Id='{0}' and Division='{1}' {6}   and Applicant_No={5}))LateFees,
isnull((select ISNULL(Total,0) from tblCharitableEntry where Applicanttype={5} and AcadmicYear={2}),0) Charity,schoolfund,isnull(SecurityDeposite,0) SecurityDeposite,
(select ISNULL(SUM(Receipt_Amount),0) from tblfeemaster where Acadmic_Year={2} and Class_ID='{0}' and Division='{1}' {4}  and Applicant_No={5})Receipt_Amount,
(select ISNULL(SUM(Receipt_Amount),0) from tblfeemaster where Acadmic_Year={2} and Class_ID='{0}' and Division='{1}' {4}   and Applicant_No={5})Fee_Paid,
Case 
when isnull(d.Isbounced,0)=1 then '500.00'
when isnull(d.Isbounced,0)=0 then '0.00'
End 'Cheque',




(((select ISNULL(SUM(No_Month_Fees),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {4}   and Applicant_type='{5}')+
(select ISNULL(SUM(No_month_fees),0) from tblfeemaster where Acadmic_Year={2} and Fee_Type=9 and d.Class_ID='{0}' and Division='{1}'  {4} and ISNULL(Isbounced,0)=0 and Applicant_No={5}))*
(select month_fee from tblbatchmaster where Acadmic_Year={2} and Batch_for='{0}'))Tuition,


((select ISNULL(SUM(Term_Fee_I),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}' {4}  and Applicant_type='{5}')+
 (select ISNULL(SUM(term_fee_I),0) from tblfeemaster where Acadmic_Year={2}  and Class_ID='{0}' and Division='{1}'  {4}  and ISNULL(Isbounced,0)=0 and Applicant_No={5})) TermI,

((select ISNULL(SUM(Term_Fee_II),0) from tbladmissionfeemaster where Acadmic_Year={2} and lower(Applicant_type)!='new' and Class_name='{0}' and Division='{1}'  {4}   and Applicant_type='{5}')+
 (select ISNULL(SUM(term_fee_II),0) from tblfeemaster where Acadmic_Year={2} and Class_ID='{0}' and Division='{1}' {4}  and ISNULL(Isbounced,0)=0 and Applicant_No={5})) TermII

 ,
					 0 'snack',0'Lab',0'Smart',
					(select ISNULL(SUM(Receipt_Amount),0) Receipt_Amount from tblfeemaster where fee_type=7 and Acadmic_Year={2} and d.Class_Id='{0}' and Division='{1}' {6}  and Applicant_No={5})additional,

(  select
(( (select isnull((
(select fee_paid from tbladmissionfeemaster where Applicant_type='{5}' 
and acadmic_year=(Select MAX(Acadmic_Year) from tbladmissionfeemaster where Applicant_type='{5}') and ISNULL(isbounced,0)=0)),0))
-(select isnull((
(select penalty_amount from tbladmissionfeemaster where Applicant_type='{5}' 
and acadmic_year=(Select MAX(Acadmic_Year) from tbladmissionfeemaster where Applicant_type='{5}') )),0) )
+(select isnull((
select sum(Receipt_amount) from tblfeemaster where Applicant_no='{5}' and acadmic_year=
(Select MAX(Acadmic_Year) from tbladmissionfeemaster where Applicant_type='{5}')
and isbounced!=1 and fee_type in(3,9)),0))
)-(select isnull((
select sum(latefee) from tblfeemaster where Applicant_no='{5}' and acadmic_year=
(Select MAX(Acadmic_Year) from tbladmissionfeemaster where Applicant_type='{5}')),0)))TotalPaid)paid , isnull(a.iscancelled,0) iscancelled

            from tblfeemaster d left join tbladmissionfeemaster a on a.Batch_Code=d.Batch_Code and a.Class_name=d.Class_ID
 and a.Division=d.Division and a.Acadmic_Year=d.acadmic_year and a.Acadmic_Year=d.Acadmic_Year 
left join tblotherfee b on a.Batch_Code=b.Batch_code and 
a.Class_name=b.Class_name and a.Division=b.Division and a.Acadmic_Year=b.Acadmic_Year left join 
tbladditionalfeemaster c on a.Batch_Code=c.Batchcode and a.Class_name=c.Class_name and a.Division=c.Division 
and a.Acadmic_Year=c.Acadmic_Year where d.Acadmic_Year={2}  and d.Class_Id='{0}' and d.Division='{1}' {6}  and a.Applicant_Type='{5}'", Convert.ToString(rows["class_name"]), Convert.ToString(rows["division"]), Convert.ToInt32(HttpContext.Current.Session["year"]), conn, conn1, yy["Applicant_type"], conn2);
                            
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
                                    row[28] = rr["additional"];
                                    row[29] = rr["paid"];
                                    row[30] = rr["iscancelled"];
                                    row[31] = rr["Studentcode"];
                                    row[32] = rr["GRNo"];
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
              
                         //   row[18] = Convert.ToString(Dfee.Rows[i]["additional"]);
                        
                            row[20] = Convert.ToString(Dfee.Rows[i]["Snack"]);
                            row[18] = Convert.ToString(Dfee.Rows[i]["additional"]);
                            row[17] = Convert.ToString(Dfee.Rows[i]["ChequeBounce"]);
                            row[21] = Convert.ToString(Dfee.Rows[i]["Tuition"]);
                            row[22] = Convert.ToString(Dfee.Rows[i]["TermI"]);
                            row[23] = Convert.ToString(Dfee.Rows[i]["TermII"]);
                            row[24] = Convert.ToString(Dfee.Rows[i]["paid"]);
                            row[25] = Convert.ToString(Dfee.Rows[i]["iscancelled"]);
                            row[26] = Convert.ToString(Dfee.Rows[i]["Studentcode"]);
                            row[27] = Convert.ToString(Dfee.Rows[i]["GRNo"]);
                            dta.Rows.Add(row);
                        }
                    }

                }
                int cnt = 0;
                decimal GrandAdmission = 0, total = 0, GrandIDCard = 0, a = 0, b = 0, c = 0, l = 0, p = 0, m = 0, q = 0, r = 0, s = 0, LFee,
                    t = 0, u = 0, v = 0, w = 0, x = 0, y = 0, z = 0, e = 0, f = 0, g = 0, totalpaid = 0, totalbus = 0, totalinstallment = 0,
                    totalother = 0, totalbook = 0, totalcomputer = 0, totalIdCard = 0, totalexam = 0, totallatefees = 0, totalSmart = 0, 
                    totaluniform = 0, totalotherfee = 0, totaldancefee = 0, totaladditionalfee = 0, totalLab = 0, totalSnack = 0,
                    totalchequebounce = 0, totaltuition = 0, totaltermI = 0, totaltermII = 0, ttpaid = 0; ;
                foreach (DataRow row in dta.Rows)
                {
                    cnt += 1;
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.SrNo = cnt;
                    //p = Convert.ToDecimal(row["AdmissionFee"]);

                    LFee = Convert.ToDecimal(row["LateFees"]);
                    bussiness.BExamFee = LFee;

                    bussiness.BranchName = Convert.ToString(row["iscancelled"]);
                    bussiness.StudentCode = Convert.ToString(row["Studentcode"]);
                    bussiness.gr_number = Convert.ToString(row["GRNo"]);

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
                    x = Convert.ToDecimal(row["Otherfee"]);
                    bussiness.OtherFee = x;
                    y = Convert.ToDecimal(row["DanceFee"]);
                    bussiness.GrandDance = y;
                    //z = Convert.ToDecimal(row["Smart"]);
                    //bussiness.GrandAdditionalFee = z;
                    z = Convert.ToDecimal(row["AdditionalFee"]);
                    bussiness.GrandAdditionalFee = z;
                    a = Convert.ToDecimal(row["LateFees"]);
                    bussiness.LateFee = a;
                    b = Convert.ToDecimal(row["Snack"] == "" ? 0 : row["Snack"]);     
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
                    totalother += Convert.ToDecimal(row["Otherfee"]);
                    bussiness.OtherFee = totalother;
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
                    totalSmart += Convert.ToDecimal(row["Snack"] == "" ? 0 : row["Snack"]);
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


                    ttpaid += Convert.ToDecimal(row["Paid"]);
                    bussiness.UniformFee2 = ttpaid;

                    totalpaid = Convert.ToDecimal(totalAdmission + totalcomputer + totalexam + totaluniform + totalbook + totalinstallment + totalbus + totalotherfee + 
                        totaladditionalfee + totaldancefee + totallatefees + totalSmart + totalLab + totalSnack + totalchequebounce + totaltuition + totaltermI + totaltermII);
                    bussiness.TotalFee = totalpaid;//bottom total
                    total = Convert.ToDecimal(b + p + q + r + s + t + u + v + x + y + z + c + l + w + e + f + g + LFee);//right site total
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

            //operation.createsummary(dtadmission, "SummaryReports", "SummaryReports", 0);
              Reports_SummaryReports summrep = new Reports_SummaryReports();
           /// summrep.createsummarydisplay(dtadmission, "SummaryReports", "SummaryReports", 0);  old
            summrep.createsummarydisplay("SummaryReports", "SummaryReports", 0);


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

            //operation.createsummarydisplay(dtadmission, "SummaryReports", "SummaryReports", 0);
            Reports_SummaryReports summrep = new Reports_SummaryReports();
            summrep.createsummarydisplay("SummaryReports", "SummaryReports", 0);


        }
        catch (Exception ex)
        {
            throw;
        }

    }


    #region Code Arun

    //public void createsummarydisplay(DataTable dt, string FileName, string HearderName, Int32 MinusColumn)
    //{
    //    //decimal total = 0, admission = 0, computer = 0, Idcard = 0, exam = 0, uniform = 0, book = 0, other = 0, bus = 0, installment = 0, additionalfee = 0, otherfee = 0, dancefee = 0, latefee = 0, schoolfund = 0, charity = 0, securitydeposite = 0, chequebounce = 0;
    //    decimal total = 0, admission = 0, computer = 0, Idcard = 0, exam = 0, uniform = 0, book = 0, other = 0, bus = 0, installment = 0, additionalfee = 0, otherfee = 0, dancefee = 0, latefee = 0, chequebounce = 0;

    //    try
    //    {
    //        StringBuilder sb = new StringBuilder();
    //        sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
    //        sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
    //        sb.Append("<BR><BR><BR>");
    //        Int32 columncount = dt.Columns.Count - MinusColumn;
    //        decimal Totalfee = 0, Paidfee = 0, Admission = 0, Termi = 0, Termii = 0, Form = 0, Exam = 0, Other = 0, Lab = 0, Activity = 0,
    //            sports = 0, material = 0, Icard = 0, Fund = 0, Tuition = 0, Additional = 0;
    //        sb.Append("<Table border='2' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white;'> <TR>");
    //        if (dt.Rows.Count <= 85536)
    //        {
    //            sb.Append("<TD colspan='" + dt.Columns.Count + "'>");
    //            OperationClass operation = new OperationClass();
    //            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
    //            string Address = operation.ExecuteScalar4Command("select upper(Address) From tblcompanymaster where Isselected=1");
    //            //sb.Append("<div align='center' style='width:1200px;'><font size='4px'>" + SchoolName + "<br/>");
    //            //sb.Append("" + Address + "</font></div>");
    //            //sb.Append("<tr><td align='center' style='width:1200px;'><font size='3px'>" + HearderName + "-" + DateTime.Today.ToString("MM/dd/yyyy") + "</font></td></tr>");

    //            sb.Append("<tr><td align='center' style='width:1200px;' colspan='" + columncount + "'><font size='4px'><b>" + SchoolName + "<br/>");
    //            sb.Append("" + Address + "</b></font></td></tr>");
    //            sb.Append("<tr><td align='center' style='width:1200px;' colspan='" + columncount + "'><font size='3px'><b>" + HearderName + "&emsp;From:&nbsp;" + HttpContext.Current.Session["stdate"] + "&emsp;To:&nbsp;" + HttpContext.Current.Session["eddate"] + "</b></font></td></tr>");


    //            sb.Append("</td></TR><TR>");

    //            for (Int32 z = 0; z < columncount; z++)
    //            {
    //                if (dt.Columns[z].ColumnName != "Admission")
    //                {
    //                    // int s = 21;
    //                    //  int iz = 11;
    //                    if (z == 6)
    //                    {
    //                        for (int i = 21; i < 24; i++)//Write in new column 
    //                        {
    //                            sb.Append("<Td align='center'>");
    //                            sb.Append("<B>");
    //                            sb.Append(dt.Columns[i].ColumnName);
    //                            sb.Append("</B>");
    //                            sb.Append("</Td>");
    //                            // s++;
    //                        }
    //                    }
    //                    else if (z == 14)
    //                    {
    //                        for (int iz = 11; iz < 15; iz++)//Write in new column 
    //                        {
    //                            if (iz == 11 || iz == 14)
    //                            {
    //                                sb.Append("<Td align='center'>");
    //                                sb.Append("<B>");
    //                                sb.Append(dt.Columns[iz].ColumnName);
    //                                sb.Append("</B>");
    //                                sb.Append("</Td>");
    //                            }
    //                            // s++;
    //                        }

    //                    }
    //                    else
    //                    {
    //                        if (z == 0 || z == 1 || z == 2 || z == 3 || z == 4 || z == 7 || z == 8 || z == 9 || z == 10 || z == 12 || z == 13 || z == 15 || z == 16 || z == 17)
    //                        {
    //                            //Write in new column 
    //                            sb.Append("<Td align='center'>");
    //                            sb.Append("<B>");
    //                            sb.Append(dt.Columns[z].ColumnName);
    //                            sb.Append("</B>");
    //                            sb.Append("</Td>");
    //                        }
    //                    }
    //                }
    //                else
    //                {
    //                    if (z == 5)
    //                    {

    //                        sb.Append("<Td align='center'>");
    //                        sb.Append("<B>");
    //                        sb.Append(dt.Columns[z].ColumnName);
    //                        sb.Append("</B>");
    //                        sb.Append("</Td>");
    //                        // s++;

    //                    }
    //                }
    //            }
                
    //            sb.Append("<B>");
    //            sb.Append("<TD align='right'><b>Total Fees</b></TD>");
    //            sb.Append("</B>");
    //            sb.Append("</TR>");
    //            foreach (DataRow row in dt.Rows)
    //            {
    //                decimal tot = 0;
    //                sb.Append("<TR>");
    //                for (int i = 0; i <= columncount - 1; i++)
    //                {
    //                    //if (i == 0 || i == 1 || i == 2 || i == 3 || i == 4 || i == 5 || i == 21 || i == 22 || i == 23 || i == 7 || i == 8 || i == 9 || i == 10 || i == 12 || i == 13 || i == 11 || i == 14 || i == 18 || i == 16 || i == 17 || i == 5)
    //                    if (i == 0 || i == 1 || i == 2 || i == 3 || i == 4 || i == 5 || i == 21 || i == 22 || i == 23 || i == 7 || i == 8 || i == 9 || i == 10 || i == 11 || i == 12 || i == 13 || i == 11 || i == 14 || i == 18 || i == 16 || i == 17)
    //                    {
    //                        sb.Append("<Td align='center'>");
                          
    //                        sb.Append(row[i].ToString() == "" ? "0" : row[i].ToString());
                           
    //                    }
                     

    //                    else if (i == 6)
    //                    {
    //                        for (int iz = 21; iz < 24; iz++)//Write in new column 
    //                        {
    //                            if (iz == 21 || iz == 22 || iz == 23)
    //                            {
    //                                sb.Append("<Td align='center'>");
                                   
    //                                sb.Append(row[iz].ToString() == "" ? "0" : row[iz].ToString());
    //                                if (iz == 21)
    //                                {
    //                                    Tuition += Convert.ToDecimal(row[iz]);
    //                                }
    //                                else if (iz == 22)
    //                                {
    //                                    Termi += Convert.ToDecimal(row[iz]);
    //                                }
    //                                else
    //                                {
    //                                    Termii += Convert.ToDecimal(row[iz]);
    //                                }
    //                            }
                            
    //                        }

    //                    }

    //                    else if (i == 15 ||i == 16 ||i ==17  || i == 18)
    //                    {
    //                        for (int iz = 12; iz < 19; iz++)//Write in new column 
    //                        {
    //                            if (i == 12 || i == 13 || i == 14 || i == 15 || i == 16 || i == 17 || i == 18)
    //                            {
    //                                sb.Append("<Td align='center'>");

    //                                sb.Append(row[iz].ToString() == "" ? "0" : row[iz].ToString());
    //                                if (iz == 12)
    //                                {
    //                                    installment += Convert.ToDecimal(row[iz]);
    //                                }
    //                                else if (iz == 13)
    //                                {
    //                                    bus += Convert.ToDecimal(row[iz]);
    //                                }
    //                                else if (iz == 14)
    //                                {
    //                                    dancefee += Convert.ToDecimal(row[iz]);
    //                                }
    //                                else if (iz == 15)
    //                                {
    //                                    other += Convert.ToDecimal(row[iz]);
    //                                }
    //                                else if (iz == 16)
    //                                {
    //                                    latefee += Convert.ToDecimal(row[iz]);
    //                                }
    //                                else if (iz == 17)
    //                                {
    //                                    chequebounce += Convert.ToDecimal(row[iz]);
    //                                }
    //                                else if (iz == 18)
    //                                {
    //                                    Additional += Convert.ToDecimal(row[iz]);
    //                                }
    //                                else
    //                                {
    //                                    //Termii += Convert.ToDecimal(row[iz]);
    //                                }
    //                            }

    //                        }

    //                    }

    //                    //else if (i == 8 || i == 9 || i == 10 || i == 12 || i == 13 || i == 11 || i == 14 || i == 18 )
    //                    //{
    //                    //    for (int iz = 8; iz < 19; iz++)//Write in new column 
    //                    //    {
    //                    //        if (i == 8 || i == 9 || i == 10 || i == 12 || i == 13 || i == 11 || i == 14 || i == 18)
    //                    //        {
    //                    //            sb.Append("<Td align='center'>");
    //                    //            sb.Append(row[iz].ToString() == "" ? "0" : row[iz].ToString());
    //                    //            if (iz == 8)
    //                    //            {
    //                    //                computer += Convert.ToDecimal(row[i]);
    //                    //            }
    //                    //            if (iz == 9)
    //                    //            {
    //                    //                exam += Convert.ToDecimal(row[i]);
    //                    //            }
    //                    //            if (iz == 10)
    //                    //            {
    //                    //                uniform += Convert.ToDecimal(row[i]);
    //                    //            }
    //                    //            if (iz == 11)
    //                    //            {
    //                    //                book += Convert.ToDecimal(row[i]);
    //                    //            }
    //                    //            if (iz == 12)
    //                    //            {
    //                    //                installment += Convert.ToDecimal(row[i]);
    //                    //            }
    //                    //            if (iz == 13)
    //                    //            {
    //                    //                bus += Convert.ToDecimal(row[i]);
    //                    //            }
    //                    //            if (iz == 14)
    //                    //            {
    //                    //                other += Convert.ToDecimal(row[i]);
    //                    //            }
    //                    //            if (iz == 18)
    //                    //            {
    //                    //                dancefee += Convert.ToDecimal(row[i]);
    //                    //            }
    //                    //            else
    //                    //            {
                                        
    //                    //            }
    //                    //        }
    //                    //    }
    //                    //}

    //                    //else if (i == 16 || i == 17)
    //                    //{
    //                    //    for (int iz = 16; iz < 18; iz++)//Write in new column 
    //                    //    {
    //                    //        if (iz == 16 || iz == 17 || iz == 18)
    //                    //        {
    //                    //            sb.Append("<Td align='center'>");
                                  
    //                    //            sb.Append(row[iz].ToString() == "" ? "0" : row[iz].ToString());
    //                    //            if (iz == 16)
    //                    //            {
    //                    //                latefee += Convert.ToDecimal(row[i]);
    //                    //            }
    //                    //            else if (iz == 17)
    //                    //            {
    //                    //                chequebounce += Convert.ToDecimal(row[i]);
    //                    //            }
    //                    //            else
    //                    //            {
                                       
    //                    //            }
    //                    //        }
                             
    //                    //    }

    //                    //}


    //                    if (i == 5)
    //                    {

    //                        admission += Convert.ToDecimal(row[i]);

    //                    }
    //                    //if (i == 21)
    //                    //{

    //                    //    Tuition += Convert.ToDecimal(row[i]);

    //                    //}
    //                    //if (i == 22)
    //                    //{

    //                    //    Termi += Convert.ToDecimal(row[i]);

    //                    //}
    //                    //if (i == 23)
    //                    //{

    //                    //    Termii += Convert.ToDecimal(row[i]);

    //                    //}
    //                    if (i == 7)
    //                    {

    //                        computer += Convert.ToDecimal(row[i]);

    //                    }
    //                    if (i == 8)
    //                    {

    //                        exam += Convert.ToDecimal(row[i]);

    //                    }
    //                    if (i == 9)
    //                    {

    //                        uniform += Convert.ToDecimal(row[i]);

    //                    }
    //                    if (i == 10)
    //                    {

    //                        book += Convert.ToDecimal(row[i]);

    //                    }
    //                    if (i == 12)
    //                    {

    //                        installment += Convert.ToDecimal(row[i]);

    //                    }
    //                    if (i == 13)
    //                    {

    //                        bus += Convert.ToDecimal(row[i]);

    //                    }
    //                    if (i == 11)
    //                    {

    //                        other += Convert.ToDecimal(row[i]);

    //                    }
    //                    if (i == 14)
    //                    {

    //                        dancefee += Convert.ToDecimal(row[i]);

    //                    }
    //                    //if (i == 18)
    //                    //{

    //                    //    Additional += Convert.ToDecimal(row[i]);
    //                    //}
    //                    //if (i == 16)
    //                    //{

    //                    //    latefee += Convert.ToDecimal(row[i]);

    //                    //}
    //                    //if (i == 17)
    //                    //{

    //                    //    chequebounce += Convert.ToDecimal(row[i]);

    //                    //}

                        


    //                }
    //                sb.Append("</TD>");

    //                total = admission + Tuition + Termi + Termii + computer + exam + uniform + book + installment + bus + other + dancefee + Additional + latefee + chequebounce;

    //                sb.Append("<TD align='right'>" + total + "</TD>");

    //                sb.Append("</TR>");
    //                sb.Append("<TR>");
    //                sb.Append("<td colspan='5' align='center'><b>Total</b></TD><TD align='right'><b>" + admission + "</b></TD><TD align='right'><b>" + Tuition + "</b></TD><TD align='right'><b>" + Termi + "</b></TD><TD align='right'><b>" + Termii + "</b></TD><TD align='right'><b>" + computer + "</b></TD><TD align='right'><b>" + exam + "</b></TD><TD align='right'><b>" + uniform + "</b></TD><TD align='right'><b>" + book + "</b></TD><TD align='right'><b>" + installment + "</b></TD><TD align='right'><b>" + bus + "</b></TD><TD align='right'><b>" + other + "</b></TD><TD align='right'><b>" + dancefee + "</b></TD><TD align='right'><b>" + Additional + "</b></TD><TD align='right'><b>" + latefee + "</b></TD><TD align='right'><b>" + chequebounce + "</b></TD><TD align='right'><b>" + total + "</b></TD>");
    //                sb.Append("</TR>");
    //                sb.Append("</Table>");
    //                sb.Append("</font>");
    //            }
    //        }

    //                #region old__

    //                //for (int i = 0; i <= columncount - 1; i++)
    //                //{


                       
    //                //    int f = 21;
    //                //    if (i == 6)
    //                //    {
    //                //        for (int s = f; s < 24; s++)//Write in new column 
    //                //        {
    //                //            sb.Append("<Td align='center'>");
    //                //            //  sb.Append("<B>");
    //                //            sb.Append(row[s].ToString() == "" ? "0" : row[s].ToString());
    //                //            //  sb.Append("</B>");
    //                //            sb.Append("</Td>");
    //                //            // s++;
    //                //            if (i == 22)
    //                //            {
    //                //                Termi += Convert.ToDecimal(row[s]);
    //                //            }
    //                //            if (i == 23)
    //                //            {
    //                //                Termii += Convert.ToDecimal(row[s]);
    //                //            }
    //                //            if (i == 21)
    //                //            {
    //                //                Tuition += Convert.ToDecimal(row[s]);
    //                //            }
    //                //        }
    //                //    }
    //                //    if (i == 5)
    //                //    {

    //                //        sb.Append("<Td align='center'>");
    //                //        //sb.Append("<B>");
    //                //        sb.Append(row[i].ToString() == "" ? "0" : row[i].ToString());
    //                //        // sb.Append("</B>");
    //                //        sb.Append("</Td>");
    //                //        // s++;
    //                //        //if (i == 5)
    //                //        //{
    //                //        //    admission += Convert.ToDecimal(row[i]);
    //                //        //}
    //                //    }
    //                //    if (i == 15)
    //                //    {
    //                //        for (int izz = 11; izz < 16; izz++)//Write in new column 
    //                //        {
    //                //            //if (izz == 11 || izz == 15)
    //                //            if (izz == 15)
    //                //            {
    //                //                sb.Append("<Td style='border:1px solid black;'>");
    //                //                //sb.Append(row[i].ToString());
    //                //                //sb.Append("</Td>");
    //                //                sb.Append(row[izz].ToString() == "" ? "-" : row[izz].ToString());
    //                //                sb.Append("</Td>");

    //                //            }
    //                //            // s++;
    //                //        }
    //                //    }
    //                //    // else
    //                //    // {
    //                //    if (i == 0 || i == 1 || i == 2 || i == 3 || i == 4 || i == 5 || i == 6 || i == 7 || i == 8 || i == 9 || i == 10 || i == 11 || i == 12 || i == 13 || i == 14 || i == 15 || i == 16 || i == 17 || i == 18 || i == 21 || i == 22 || i == 23 || i == 24)
    //                //    {
    //                //        if (i == 5 || i == 6 || i == 21 || i == 22 || i == 23 || i == 11 || i == 15)
    //                //        {

    //                //        }
    //                //        else
    //                //        {
    //                //            sb.Append("<Td style='border:1px solid black;'>");
    //                //            sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
    //                //            sb.Append("</Td>");
    //                //        }
                          
    //                //        if (i == 5)
    //                //        {
    //                //            admission += Convert.ToDecimal(row[i]);
    //                //        }
    //                //        if (i == 9)
    //                //        {
    //                //            computer += Convert.ToDecimal(row[i]);
    //                //        }
    //                //        if (i == 10)
    //                //        {
    //                //            exam += Convert.ToDecimal(row[i]);
    //                //        }
    //                //        if (i == 11)
    //                //        {
    //                //            uniform += Convert.ToDecimal(row[i]);
    //                //        }
    //                //        if (i == 12)
    //                //        {
    //                //            book += Convert.ToDecimal(row[i]);
    //                //        }
    //                //        if (i == 13)
    //                //        {
    //                //            otherfee += Convert.ToDecimal(row[i]);
    //                //        }
    //                //        if (i == 14)
    //                //        {
    //                //            installment += Convert.ToDecimal(row[i]);
    //                //        }
    //                //        if (i == 18)
    //                //        {
    //                //            bus += Convert.ToDecimal(row[i]);
    //                //        }
    //                //        if (i == 16)
    //                //        {
    //                //            dancefee += Convert.ToDecimal(row[i]);

    //                //        }
    //                //        if (i == 17)
    //                //        {
    //                //            additionalfee += Convert.ToDecimal(row[i]);
    //                //        }
    //                //        if (i == 18)
    //                //        {
    //                //            latefee += Convert.ToDecimal(row[i]);
    //                //        }
    //                //        if (i == 19)
    //                //        {
    //                //            chequebounce += Convert.ToDecimal(row[i]);
    //                //        }
    //                //        if (i == 20)
    //                //        {
    //                //            Termi += Convert.ToDecimal(row[i]);
    //                //        }
    //                //        if (i == 21)
    //                //        {
    //                //            Termii += Convert.ToDecimal(row[i]);
    //                //        }
    //                //        if (i == 22)
    //                //        {
    //                //            Tuition += Convert.ToDecimal(row[i]);
    //                //        }

    //                //        if (i == 23)
    //                //        {
    //                //            Additional += Convert.ToDecimal(row[i]);
    //                //        }

    //                //    }


    //                    //}

    //              //  }

    //                #endregion old__
    //                //total = admission + computer + exam + uniform + book + installment + bus + dancefee + otherfee + additionalfee + latefee + chequebounce + Tuition + Termi + Termii;
    //                //sb.Append("<TD align='right'>" + total + "</TD>");
    //                //total = admission + computer + exam + uniform + book + otherfee + installment + bus + dancefee + additionalfee + latefee + chequebounce + Tuition + Termi + Termii;



    //                // sb.Append("<TD align='right'>" + tot + "</TD>");

    //        //        sb.Append("</TR>");
    //        //    }
    //        //}
    //        //sb.Append("<TR>");
    //        //// sb.Append("<td >Total</td>");
    //        //// sb.Append("<td colspan='6' align='center'><b>Total</b></TD><TD align='center'><b>" + computer + "</b></TD><TD align='center'><b>" + installment + "</b></TD><TD align='center'><b>" + book + "</b></TD><TD align='center'><b>" + uniform + "</b></TD><TD align='center'><b>" + exam + "</b></TD><TD align='center'><b>" + bus + "</b></TD><TD align='center'><b>" + admission + "</b></TD><TD align='center'><b>" + otherfee + "</b></TD><TD align='center'><b>" + additionalfee + "</b></TD><TD align='center'><b>" + dancefee + "</b></TD><TD align='center'><b>" + latefee + "</b></TD><TD align='center'><b>" + schoolfund + "</b></TD><TD align='center'><b>" + charity + "</b></TD><TD align='center'><b>" + securitydeposite + "</b></TD><TD align='center'><b>" + chequebounce + "</b></TD><TD align='center'><b>" + total + "</b></TD>");

    //        //sb.Append("<td colspan='5' align='center'><b>Total</b></TD><TD align='right'><b>" + admission + "</b></TD><TD align='right'><b>" + Tuition + "</b></TD><TD align='right'><b>" + Termi + "</b></TD><TD align='right'><b>" + Termii + "</b></TD><TD align='right'><b>" + computer + "</b></TD><TD align='right'><b>" + exam + "</b></TD><TD align='right'><b>" + uniform + "</b></TD><TD align='right'><b>" + book + "</b></TD><TD align='right'><b>" + installment + "</b></TD><TD align='right'><b>" + bus + "</b></TD><TD align='right'><b>" + dancefee + "</b></TD><TD align='right'><b>" + additionalfee + "</b></TD><TD align='right'><b>" + latefee + "</b></TD><TD align='right'><b>" + chequebounce + "</b></TD><TD align='right'><b>" + total + "</b></TD><TD align='right'><b>" + total + "</b></TD>");

    //        //sb.Append("</TR>");
    //        //sb.Append("</Table>");
    //        //sb.Append("</font>");

    //        if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
    //            Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));

    //        FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls");
    //        FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html");
    //        if (ff.Exists)
    //            ff.Delete();
    //        if (ff1.Exists)
    //            ff1.Delete();

    //        //StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls", false);
    //        StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
    //        StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
    //        sw.WriteLine(sb);
    //        sw.Close();

    //        sw1.WriteLine(sb);
    //        sw1.Close();
    //        sb = null;
    //    }
    //    catch (Exception m)
    //    {

    //    }
    //}

    #endregion Code Arun

    #region Code NK

    public void createsummarydisplay1(DataTable dt, string FileName, string HearderName, Int32 MinusColumn)
    {
        //decimal total = 0, admission = 0, computer = 0, Idcard = 0, exam = 0, uniform = 0, book = 0, other = 0, bus = 0, installment = 0, additionalfee = 0, otherfee = 0, dancefee = 0, latefee = 0, schoolfund = 0, charity = 0, securitydeposite = 0, chequebounce = 0;
        decimal total = 0, admission = 0, computer = 0, Idcard = 0, exam = 0, uniform = 0, book = 0, other = 0, bus = 0, installment = 0, additionalfee = 0, otherfee = 0, dancefee = 0, latefee = 0, chequebounce = 0;

        try
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            Int32 columncount = dt.Columns.Count - MinusColumn;
            decimal Totalfee = 0, Paidfee = 0, Admission = 0, Termi = 0, Termii = 0, Form = 0, Exam = 0, Other = 0, Lab = 0, Activity = 0,
                sports = 0, material = 0, Icard = 0, Fund = 0, Tuition = 0, Additional = 0;
            
            //Code NK
            decimal TotalAdmission = 0, TotalTutiion = 0, TotalTerm1 = 0, TotalTerm2 = 0;

            decimal Totalcomputer = 0, Totalexam = 0, Totaluniform = 0, Totalbook = 0;
            sb.Append("<Table border='2' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white;'> <TR>");
            if (dt.Rows.Count <= 85536)
            {
                sb.Append("<TD colspan='" + dt.Columns.Count + "'>");
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                string Address = operation.ExecuteScalar4Command("select upper(Address) From tblcompanymaster where Isselected=1");
                
                sb.Append("<tr><td align='center' style='width:1200px;' colspan='" + columncount + "'><font size='4px'><b>" + SchoolName + "<br/>");
                sb.Append("" + Address + "</b></font></td></tr>");
                sb.Append("<tr><td align='center' style='width:1200px;' colspan='" + columncount + "'><font size='3px'><b>" + HearderName + "&emsp;From:&nbsp;" + HttpContext.Current.Session["stdate"] + "&emsp;To:&nbsp;" + HttpContext.Current.Session["eddate"] + "</b></font></td></tr>");


                sb.Append("</td></TR><TR>");

                for (Int32 z = 0; z < columncount; z++)
                {
                    if (dt.Columns[z].ColumnName != "Admission")
                    {
                        // int s = 21;
                        //  int iz = 11;
                        if (z == 6)
                        {
                            for (int i = 21; i < 24; i++)//Write in new column 
                            {
                                sb.Append("<Td align='center'>");
                                sb.Append("<B>");
                                sb.Append(dt.Columns[i].ColumnName);
                                sb.Append("</B>");
                                sb.Append("</Td>");
                                // s++;
                            }
                        }
                        else if (z == 14)
                        {
                            for (int iz = 11; iz < 15; iz++)//Write in new column 
                            {
                                if (iz == 11 || iz == 14)
                                {
                                    sb.Append("<Td align='center'>");
                                    sb.Append("<B>");
                                    sb.Append(dt.Columns[iz].ColumnName);
                                    sb.Append("</B>");
                                    sb.Append("</Td>");
                                }
                                // s++;
                            }

                        }
                        else
                        {
                            if (z == 0 || z == 1 || z == 2 || z == 3 || z == 4 || z == 7 || z == 8 || z == 9 || z == 10 || z == 12 || z == 13 || z == 15 || z == 16 || z == 17)
                            {
                                //Write in new column 
                                sb.Append("<Td align='center'>");
                                sb.Append("<B>");
                                sb.Append(dt.Columns[z].ColumnName);
                                sb.Append("</B>");
                                sb.Append("</Td>");
                            }
                        }
                    }
                    else
                    {
                        if (z == 5)
                        {

                            sb.Append("<Td align='center'>");
                            sb.Append("<B>");
                            sb.Append(dt.Columns[z].ColumnName);
                            sb.Append("</B>");
                            sb.Append("</Td>");
                            // s++;

                        }
                    }
                }

                sb.Append("<B>");
                sb.Append("<TD align='right'><b>Total Fees</b></TD>");
                sb.Append("</B>");
                sb.Append("</TR>");

                #region NK

                //  CODE  NK-----------
                //foreach (DataRow row in dt.Rows)
                //{
                //    sb.Append("<tr>");
                //    for (int i = 0; i <= columncount - 1; i++)
                //    {
                //        if (i <= 5)
                //        {
                //            sb.Append("<td>");
                //            sb.Append(row[i]);
                //            sb.Append("</td>");

                //            if (i == 5)
                //            {
                //                TotalAdmission += Convert.ToDecimal(row[i]);  //Row 5 has AdmissionFee  
                //            }
                //        }
                        
                //        if (i==21|| i == 22 || i == 23)
                //        {
                //            sb.Append("<td>");
                //            sb.Append(row[i]);
                //            sb.Append("</td>");

                             
                //            if (i == 21)
                //            {
                //                TotalTutiion += Convert.ToDecimal(row[i]);  //Row 22 has Tution Fee  
                //            }
                //            if (i == 22)
                //            {
                //                TotalTerm1 += Convert.ToDecimal(row[i]);  //Row 23 has Term 1 Fee  
                //            }
                //            if (i == 23)
                //            {
                //                TotalTerm2 += Convert.ToDecimal(row[i]);  //Row 24 has Term 2 Fee
                //            }

                //        }



                //    }  //For Loop For Column datat Ends Here
                //    sb.Append("</tr>");
                //}


                //  CODE  NK-----------
#endregion NK

                #region OLD

                foreach (DataRow row in dt.Rows)
                {
                    decimal tot = 0;
                    sb.Append("<TR>");
                    for (int i = 0; i <= columncount - 1; i++)
                    {
                        //if (i == 0 || i == 1 || i == 2 || i == 3 || i == 4 || i == 5 || i == 21 || i == 22 || i == 23 || i == 7 || i == 8 || i == 9 || i == 10 || i == 12 || i == 13 || i == 11 || i == 14 || i == 18 || i == 16 || i == 17 || i == 5)
                        if (i == 0 || i == 1 || i == 2 || i == 3 || i == 4 || i == 5  || i == 7 || i == 8 || i == 9 || i == 10   || i == 12 || i == 13)
                        {
                            sb.Append("<Td align='center'>");

                            sb.Append(row[i].ToString() == "" ? "0" : row[i].ToString());

                        }


                        else if (i == 6)
                        {
                            for (int iz = 21; iz < 24; iz++)//Write in new column 
                            {
                                if (iz == 21 || iz == 22 || iz == 23)
                                {
                                    sb.Append("<Td align='center'>");

                                    sb.Append(row[iz].ToString() == "" ? "0" : row[iz].ToString());
                                    if (iz == 21)
                                    {
                                        Tuition += Convert.ToDecimal(row[iz]);
                                    }
                                    else if (iz == 22)
                                    {
                                        Termi += Convert.ToDecimal(row[iz]);
                                    }
                                    else
                                    {
                                        Termii += Convert.ToDecimal(row[iz]);
                                    }
                                }

                            }

                        }

                        else if (i == 14)
                        {
                            for (int iz = 11; iz < 13; iz++)//Write in new column 
                            {
                                if (iz == 11)
                                {
                                    sb.Append("<Td align='center'>");

                                    sb.Append(row[iz].ToString() == "" ? "0" : row[iz].ToString());
                                    if (iz == 11)
                                    {

                                        other += Convert.ToDecimal(row[iz]);

                                    }
                                    
                                }

                            }

                        }
                        else if (i == 15)
                        {
                            for (int iz = 14; iz < 19; iz++)//Write in new column 
                            {
                                if (iz == 14 || iz == 16 || iz == 17 || iz == 18)
                                {
                                    sb.Append("<Td align='center'>");
                                    if(iz==16)
                                    {

                                    sb.Append(row[18].ToString() == "" ? "0" : row[18].ToString());
                                    Additional += Convert.ToDecimal(row[18]);
                                    }
                                     else if (iz == 18)
                                    {
                                        chequebounce += Convert.ToDecimal(row[17]);
                                        sb.Append(row[17].ToString() == "" ? "0" : row[17].ToString());
                                    }
                                    else if (iz == 17)
                                    {

                                        sb.Append(row[16].ToString() == "" ? "0" : row[16].ToString());
                                        latefee += Convert.ToDecimal(row[16]);
                                    }
                                    else
                                    {

                                        sb.Append(row[iz].ToString() == "" ? "0" : row[iz].ToString());
                                    }

                                    if (iz == 14)
                                    {

                                        dancefee += Convert.ToDecimal(row[iz]);

                                    }
                                   

                                }

                            }

                        }





                        if (i == 5)
                        {

                            admission += Convert.ToDecimal(row[i]);

                        }
                        if (i == 7)
                        {

                            computer += Convert.ToDecimal(row[i]);

                        }
                        if (i == 8)
                        {

                            exam += Convert.ToDecimal(row[i]);

                        }
                        if (i == 9)
                        {

                            uniform += Convert.ToDecimal(row[i]);

                        }
                        if (i == 10)
                        {

                            book += Convert.ToDecimal(row[i]);

                        }
                        if (i == 12)
                        {

                            installment += Convert.ToDecimal(row[i]);

                        }
                        if (i == 13)
                        {

                            bus += Convert.ToDecimal(row[i]);

                        }

                        

                    }
                    sb.Append("</TD>");

                    total = admission + Tuition + Termi + Termii + computer + exam + uniform + book + installment + bus + other + dancefee + Additional + latefee + chequebounce;

                    sb.Append("<TD align='right'>" + total + "</TD>");

                    sb.Append("</TR>");
                    sb.Append("<TR>");
                    sb.Append("<td colspan='5' align='center'><b>Total</b></TD><TD align='right'><b>" + admission + "</b></TD><TD align='right'><b>" + Tuition + "</b></TD><TD align='right'><b>" + Termi + "</b></TD><TD align='right'><b>" + Termii + "</b></TD><TD align='right'><b>" + computer + "</b></TD><TD align='right'><b>" + exam + "</b></TD><TD align='right'><b>" + uniform + "</b></TD><TD align='right'><b>" + book + "</b></TD><TD align='right'><b>" + installment + "</b></TD><TD align='right'><b>" + bus + "</b></TD><TD align='right'><b>" + other + "</b></TD><TD align='right'><b>" + dancefee + "</b></TD><TD align='right'><b>" + Additional + "</b></TD><TD align='right'><b>" + latefee + "</b></TD><TD align='right'><b>" + chequebounce + "</b></TD><TD align='right'><b>" + total + "</b></TD>");
                    sb.Append("</TR>");
                    sb.Append("</Table>");
                    sb.Append("</font>");
                }
                
                #endregion Old

            }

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


    public void createsummarydisplay( string FileName, string HearderName, Int32 MinusColumn)
    {
       
        try
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
          
           
            sb.Append("<Table border='2' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white;'> <TR>");
          
                sb.Append("<TD colspan='28'>");
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                string Address = operation.ExecuteScalar4Command("select upper(Address) From tblcompanymaster where Isselected=1");

                sb.Append("<tr><td align='center' style='width:1200px;' colspan='28'><font size='4px'><b>" + SchoolName + "<br/>");
                sb.Append("" + Address + "</b></font></td></tr>");
                sb.Append("<tr><td align='center' style='width:1200px;' colspan='28'><font size='3px'><b>" + HearderName + "&emsp;From:&nbsp;" + HttpContext.Current.Session["stdate"] + "&emsp;To:&nbsp;" + HttpContext.Current.Session["eddate"] + "</b></font></td>");
                sb.Append(HttpContext.Current.Session["html"].ToString());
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
    public void createsummarydisplayold(DataTable dt, string FileName, string HearderName, Int32 MinusColumn)
    {
        //decimal total = 0, admission = 0, computer = 0, Idcard = 0, exam = 0, uniform = 0, book = 0, other = 0, bus = 0, installment = 0, additionalfee = 0, otherfee = 0, dancefee = 0, latefee = 0, schoolfund = 0, charity = 0, securitydeposite = 0, chequebounce = 0;
        decimal total = 0, admission = 0, computer = 0, Idcard = 0, exam = 0, uniform = 0, book = 0, other = 0, bus = 0, installment = 0, additionalfee = 0, otherfee = 0, dancefee = 0, latefee = 0, chequebounce = 0;

        try
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            Int32 columncount = dt.Columns.Count - MinusColumn;
            //decimal Totalfee = 0, Paidfee = 0, Admission = 0, Termi = 0, Termii = 0, Form = 0, Exam = 0, Other = 0, Lab = 0, Activity = 0,
            //    sports = 0, material = 0, Icard = 0, Fund = 0, Tuition = 0, Additional = 0;

            decimal Admission=0, Tuition=0, Termi=0, Termii=0, comp=0, Exam=0, uniforms=0, books=0, install=0,
                dayboard=0, busfee=0, Other=0, Additional=0, late=0, cheque=0, Paidfee=0, Totalfee=0, grandtotal=0, grandtotal2=0;
            int count=1;
            //Code NK
            decimal TotalAdmission = 0, TotalTutiion = 0, TotalTerm1 = 0, TotalTerm2 = 0;

            decimal Totalcomputer = 0, Totalexam = 0, Totaluniform = 0, Totalbook = 0;
            sb.Append("<Table border='2' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white;'> <TR>");
            if (dt.Rows.Count <= 85536)
            {
                sb.Append("<TD colspan='" + dt.Columns.Count + "'>");
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                string Address = operation.ExecuteScalar4Command("select upper(Address) From tblcompanymaster where Isselected=1");

                sb.Append("<tr><td align='center' style='width:1200px;' colspan='" + columncount + "'><font size='4px'><b>" + SchoolName + "<br/>");
                sb.Append("" + Address + "</b></font></td></tr>");
                sb.Append("<tr><td align='center' style='width:1200px;' colspan='" + columncount + "'><font size='3px'><b>" + HearderName + "&emsp;From:&nbsp;" + HttpContext.Current.Session["stdate"] + "&emsp;To:&nbsp;" + HttpContext.Current.Session["eddate"] + "</b></font></td></tr>");


                sb.Append("</td></TR><TR>");
                sb.Append("<Td align='center'><B>Sr.No</B></Td>");
                sb.Append("<Td align='center'><B>Date</B></Td>");
                sb.Append("<Td align='center'><B>Name</B></Td>");
                sb.Append("<Td align='center'><B>Class-Div</B></Td>");
                sb.Append("<Td align='center'><B>Student Code</B></Td>");
                sb.Append("<Td align='center'><B>GR No</B></Td>");
                sb.Append("<Td align='right'><B>Admission</B></Td>");
                sb.Append("<Td align='right'><B>Tuition</B></Td>");
                sb.Append("<Td align='right'><B>Term-I</B></Td>");
                sb.Append("<Td align='right'><B>Term-II</B></Td>");
                sb.Append("<Td align='right'><B>Computer</B></Td>");
                sb.Append("<Td align='right'><B>Exam</B></Td>");
                sb.Append("<Td align='right'><B>Uniform</B></Td>");
                sb.Append("<Td align='right'><B>Books</B></Td>");
                sb.Append("<Td align='right'><B>Installment</B></Td>");
                sb.Append("<Td align='right'><B>Day Boarding</B></Td>");
                sb.Append("<Td align='right'><B>Bus</B></Td>");
                sb.Append("<Td align='right'><B>Other</B></Td>");
                sb.Append("<Td align='right'><B>Miscellaneous</B></Td>");
                sb.Append("<Td align='right'><B>LateFee</B></Td>");
                sb.Append("<Td align='right'><B>ChequeBounce</B></Td>");
                sb.Append("<Td align='right'><B>Total Paid</B></Td>");
                sb.Append("<Td align='right'><B>Total</B></Td>");
                
                sb.Append("</TR>");

                for(int i=0; i<dt.Rows.Count; i++)
                {
                    if (Convert.ToString(dt.Rows[i]["iscancelled"]).ToLower() == "true")
                    {
                        sb.Append("<TR style='color:red;'>");
                    }
                    else
                    {
                        sb.Append("<TR>");
                    }
                    sb.Append("<Td align='left'>"+count+"</Td>");
                    sb.Append("<Td align='left'>"+dt.Rows[i]["Date"]+"</Td>");
                   // sb.Append("<Td align='left'>" + dt.Rows[i]["Name"] + "</Td>");
                    if (Convert.ToString(dt.Rows[i]["iscancelled"]).ToLower() == "true")
                    {
                        sb.Append("<Td align='left'>" + dt.Rows[i]["Name"] + " (Cancelled)</Td>");
                    }
                    else
                    {
                        sb.Append("<Td align='left'>" + dt.Rows[i]["Name"] + "</Td>");
                    }
                    sb.Append("<Td align='left'>"+dt.Rows[i]["standard"]+"</Td>");
                    sb.Append("<Td align='center'>" + dt.Rows[i]["Studentcode"] + "</Td>");
                    sb.Append("<Td align='center'>" + dt.Rows[i]["GRNo"] + "</Td>");
                    sb.Append("<Td align='right'>"+dt.Rows[i]["Admission"]+"</Td>");
                    Admission+= Convert.ToDecimal(dt.Rows[i]["Admission"]);

                    sb.Append("<Td align='right'>"+dt.Rows[i]["Tuition"]+"</Td>");
                    Tuition+= Convert.ToDecimal(dt.Rows[i]["Tuition"]);

                    sb.Append("<Td align='right'>"+dt.Rows[i]["TermI"]+"</Td>");
                    Termi+= Convert.ToDecimal(dt.Rows[i]["TermI"]);

                    sb.Append("<Td align='right'>"+dt.Rows[i]["TermII"]+"</Td>");
                    Termii+= Convert.ToDecimal(dt.Rows[i]["TermII"]);

                    sb.Append("<Td align='right'>"+dt.Rows[i]["computer"]+"</Td>");
                    comp+= Convert.ToDecimal(dt.Rows[i]["computer"]);

                    sb.Append("<Td align='right'>"+dt.Rows[i]["Exam"]+"</Td>");
                    Exam+= Convert.ToDecimal(dt.Rows[i]["Exam"]);

                    sb.Append("<Td align='right'>"+dt.Rows[i]["Uniform"]+"</Td>");
                    uniforms+= Convert.ToDecimal(dt.Rows[i]["Uniform"]);

                    sb.Append("<Td align='right'>"+dt.Rows[i]["Book"]+"</Td>");
                    books+= Convert.ToDecimal(dt.Rows[i]["Book"]);

                    sb.Append("<Td align='right'>"+dt.Rows[i]["Installment Fee"]+"</Td>");
                    install+= Convert.ToDecimal(dt.Rows[i]["Installment Fee"]);

                    sb.Append("<Td align='right'>"+dt.Rows[i]["DanceFee"]+"</Td>");
                    dayboard+= Convert.ToDecimal(dt.Rows[i]["DanceFee"]);

                    sb.Append("<Td align='right'>"+dt.Rows[i]["Bus"]+"</Td>");
                    busfee+= Convert.ToDecimal(dt.Rows[i]["Bus"]);

                    sb.Append("<Td align='right'>"+dt.Rows[i]["Otherfee"]+"</Td>");
                    Other+= Convert.ToDecimal(dt.Rows[i]["Otherfee"]);

                    sb.Append("<Td align='right'>" + dt.Rows[i]["AdditionalFee"] + "</Td>");
                    Additional += Convert.ToDecimal(dt.Rows[i]["AdditionalFee"]);

                    sb.Append("<Td align='right'>"+dt.Rows[i]["LateFees"]+"</Td>");
                    late+= Convert.ToDecimal(dt.Rows[i]["LateFees"]);

                    sb.Append("<Td align='right'>"+dt.Rows[i]["ChequeBounce"]+"</Td>");
                    cheque+= Convert.ToDecimal(dt.Rows[i]["ChequeBounce"]);

                    sb.Append("<Td align='right'>"+dt.Rows[i]["Paid"]+"</Td>");
                    Paidfee+= Convert.ToDecimal(dt.Rows[i]["Paid"]);

                    grandtotal= Convert.ToDecimal(dt.Rows[i]["Admission"]) + Convert.ToDecimal(dt.Rows[i]["Tuition"])+
                    Convert.ToDecimal(dt.Rows[i]["TermI"]) +Convert.ToDecimal(dt.Rows[i]["TermII"])+ Convert.ToDecimal(dt.Rows[i]["computer"])+
                    Convert.ToDecimal(dt.Rows[i]["Exam"]) + Convert.ToDecimal(dt.Rows[i]["Uniform"]) +Convert.ToDecimal(dt.Rows[i]["Book"])+
                    Convert.ToDecimal(dt.Rows[i]["Installment Fee"]) +Convert.ToDecimal(dt.Rows[i]["DanceFee"])+Convert.ToDecimal(dt.Rows[i]["Bus"]) +
                    Convert.ToDecimal(dt.Rows[i]["Otherfee"]) + Convert.ToDecimal(dt.Rows[i]["AdditionalFee"]) + Convert.ToDecimal(dt.Rows[i]["LateFees"]) +
                    Convert.ToDecimal(dt.Rows[i]["ChequeBounce"])  ; // right total
                     
                    grandtotal2 +=grandtotal; // final total
                   
                    sb.Append("<TD align='right'>" + grandtotal + "</TD>");
                     count++;
                    sb.Append("</TR>");
                }
                    
                Totalfee = Admission + Tuition + Termi + Termii + comp + Exam + uniforms + books + install + dayboard + busfee + Other
                        + Additional + late + cheque ; // bottom total

                    sb.Append("<TR>");
                //    sb.Append("<td colspan='5' align='center'><b>Total</b></TD><TD align='right'><b>" + Totalfee + "</b></TD><TD align='right'><b>" + Tuition + "</b></TD><TD align='right'><b>" + Termi + "</b></TD><TD align='right'><b>" + Termii + "</b></TD><TD align='right'><b>" + computer + "</b></TD><TD align='right'><b>" + exam + "</b></TD><TD align='right'><b>" + uniform + "</b></TD><TD align='right'><b>" + book + "</b></TD><TD align='right'><b>" + installment + "</b></TD><TD align='right'><b>" + bus + "</b></TD><TD align='right'><b>" + other + "</b></TD><TD align='right'><b>" + dancefee + "</b></TD><TD align='right'><b>" + Additional + "</b></TD><TD align='right'><b>" + latefee + "</b></TD><TD align='right'><b>" + chequebounce + "</b></TD><TD align='right'><b>" + total + "</b></TD>");
                sb.Append("<td colspan='6' align='center'><b>Total</b></TD>");
                sb.Append("<TD align='right'><b>" + Admission + "</b></TD>");
                sb.Append("<TD align='right'><b>" + Tuition + "</b></TD>");
                sb.Append("<TD align='right'><b>" + Termi + "</b></TD>");
                sb.Append("<TD align='right'><b>" + Termii + "</b></TD>");
                sb.Append("<TD align='right'><b>" + comp + "</b></TD>");
                sb.Append("<TD align='right'><b>" + Exam + "</b></TD>");
                sb.Append("<TD align='right'><b>" + uniforms + "</b></TD>");
                sb.Append("<TD align='right'><b>" + books + "</b></TD>");
                sb.Append("<TD align='right'><b>" + install + "</b></TD>");
                sb.Append("<TD align='right'><b>" + dayboard + "</b></TD>");
                sb.Append("<TD align='right'><b>" + busfee + "</b></TD>");
                sb.Append("<TD align='right'><b>" + Other + "</b></TD>");
                sb.Append("<TD align='right'><b>" + Additional + "</b></TD>");
                sb.Append("<TD align='right'><b>" + late + "</b></TD>");
                sb.Append("<TD align='right'><b>" + cheque + "</b></TD>");
                sb.Append("<TD align='right'><b>" + Paidfee + "</b></TD>");
                sb.Append("<TD align='right'><b>" + Totalfee + "</b></TD>");

                sb.Append("</TR>");
                    sb.Append("</Table>");
                    sb.Append("</font>");
                }

              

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


    #endregion Code NK ENDS


    private void NormalExcelFileSummery(string MinusColumn)
    {
        try
        {
           
                HttpContext context = HttpContext.Current;
            OperationClass opera = new OperationClass();
                context.Response.Clear();
                string date = (string)HttpContext.Current.Session["date"];
                context.Response.ClearContent();
                context.Response.ClearHeaders();
                context.Response.Buffer = true;
                string Address = opera.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
                context.Response.ContentType = "application/vnd.ms-excel";
                context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                context.Response.AddHeader("content-disposition", "attachment;filename=Report_" + DateTime.Now + ".xls");
                context.Response.ContentEncoding = Encoding.UTF8;
                context.Response.Charset = "";
                string Acadmicyear = opera.ExecuteScalar4Command("select (acadmicyear) from tblcompanymaster where Isselected=1");
                context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
                context.Response.Write("<BR><BR><BR>");
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                context.Response.Write("<div align='center'  style='width:100%; font-family:algerian;font-size:20px;font-weight:bold;'>" + SchoolName.ToUpper() + "</div>");
                context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:13px;font-weight:bold;'>" + Address.ToUpper() + "</div>");
                context.Response.Write("<div align='center'  style='width:100%;font-family:Arial;font-size:14px;font-weight:bold;'>" + Convert.ToString(Request.QueryString["Heading"]) + " &emsp;From:&nbsp;" + HttpContext.Current.Session["stdate"] + "&emsp;To:&nbsp;" + HttpContext.Current.Session["eddate"] + "</div>");
                //context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:15px;font-weight:bold;'>Academic Year:-" + Acadmicyear + "</div>");
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'>");
            context.Response.Write(HttpContext.Current.Session["html"].ToString());


            context.Response.Write("</Table>");
                context.Response.Write("</font>");
                context.Response.Flush();
                context.Response.End();
           
        }
        catch (Exception e)
        {

        }
    }



}

