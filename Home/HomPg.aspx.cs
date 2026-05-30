using System;
using System.Data;
using System.Collections;
using System.Collections.Generic;
using System.Web;
using System.Web.Services;
using System.IO;
using System.Text;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using System.Linq;
using System.Web.Configuration;
using System.Net.Http;
using System.Net;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

public partial class Groupanduser_DisplayUser : System.Web.UI.Page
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
            string version = myCookie["version"].ToString();

            string New_UserName_forDisplay = myCookie["New_UserName_forDisplay"].ToString().ToUpper();


            HttpContext.Current.Session["New_UserName_forDisplay"] = New_UserName_forDisplay;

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
            HttpContext.Current.Session["version"] = version;
            //add new 
            HttpContext.Current.Session["Male"] = null;
            HttpContext.Current.Session["FeMale"] = null;
            HttpContext.Current.Session["TRANSGENDER"] = null;
            HttpContext.Current.Session["NGSC"] = null;
            OperationClass operation = new OperationClass();
            string NGSC = operation.ExecuteScalar4Command(string.Format(@"SELECT COUNT(applicant_type) AS NEW from tbladmissionfeemaster where Acadmic_Year ={0}  and isnull(iscancelled,0)!=1 and applicant_type='New'", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            string TRANSGENDER = operation.ExecuteScalar4Command(string.Format(@"select count(gender)from tblstudentmaster a,tbladmissionfeemaster b 
where gender in ('TRANSGENDER','SELECT') and (convert(varchar,a.Student_Code)=b.Applicant_type) and b.Acadmic_Year={0} and isnull(IsCancelled,0)!=1", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            string Male = operation.ExecuteScalar4Command(string.Format(@"select count(gender)from tblstudentmaster a,tbladmissionfeemaster b 
where gender='male' and (convert(varchar,a.Student_Code)=b.Applicant_type ) and b.Acadmic_Year={0} and isnull(IsCancelled,0)!=1", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            string FeMale = operation.ExecuteScalar4Command(string.Format(@"select count(gender)from tblstudentmaster a,tbladmissionfeemaster b 
where gender='female' and convert(varchar,a.Student_Code)=b.Applicant_type and b.Acadmic_Year={0} and isnull(IsCancelled,0)!=1", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            
            HttpContext.Current.Session["Male143"] = Convert.ToString(Convert.ToInt32(Male));
            HttpContext.Current.Session["FeMale143"] = Convert.ToString(Convert.ToInt32(FeMale));
            HttpContext.Current.Session["TRANSGENDER"] = Convert.ToString(Convert.ToInt32(TRANSGENDER));
            HttpContext.Current.Session["NGSC"] = Convert.ToString(Convert.ToInt32(NGSC));
            //end new 
        }
    }


    [WebMethod]
    public static string GetEnquiryCount()
    {
        OperationClass operation = new OperationClass();
        string count = "0";
        try
        {
            count = operation.ExecuteScalar4Command(string.Format(@"SELECT COUNT(*) FROM EnquiryRegistration WHERE Acadmic_year = {0} AND ISNULL(AdmissionConfirm, 0) != 1", Convert.ToInt32(HttpContext.Current.Session["Year"])));
        }
        catch (Exception)
        {
            count = "0";
        }
        return count;
    }
    [WebMethod]
    public static List<BusinessEntities> GetDashbordEnquery()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass op = new OperationClass();
        string Ay = Convert.ToString(HttpContext.Current.Session["Year"]);
        try
        {
            DataTable dt = new DataTable();
            string[] paramName = { "@AY" };
            object[] paramVal = { Ay };
            dt = op.Arvind_Returndt("sp_DashbordEnqery", paramName, paramVal);
            HttpContext.Current.Session["dt"] = dt;
            foreach (DataRow rows in dt.Rows)
            {
                BusinessEntities business = new BusinessEntities();
                business.Total1 = Convert.ToInt32(Convert.ToString(rows["Total"]) == "" ? "0" : rows["Total"]);
                business.Total2 = Convert.ToInt32(Convert.ToString(rows["Admission"]) == "" ? "0" : rows["Admission"]);
                business.ReturnAmountTostudent = Convert.ToInt32(Convert.ToString(rows["Rejected"]));
                business.ChildCount = Convert.ToInt32(Convert.ToString(rows["Balance"]));

                HttpContext.Current.Session["Date"] = DateTime.Now.ToString("dd MMMM yyyy");
                ilist.Add(business);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;

    }
    protected void Calendar1_DayRender(object sender, DayRenderEventArgs e)
    {        
        System.Data.DataTable dt = GetEvents();        
        DateTime currentDate = DateTime.Today;        
        bool eventAdded = false;        
        foreach (System.Data.DataRow row in dt.Rows)
        {
            DateTime eventDate = Convert.ToDateTime(row["Date"]);            
            if (Convert.ToDateTime(e.Day.Date) == eventDate)
            {                
                e.Cell.BackColor = System.Drawing.Color.Red; 
                string eventDescription = row["Desc"].ToString();
                e.Cell.ToolTip = eventDescription;              
                eventAdded = true;
            }            
        }       
        if (!eventAdded && Convert.ToDateTime(e.Day.Date) == currentDate)
        {
            e.Cell.BackColor = System.Drawing.Color.AntiqueWhite;
        }       
        else if (!eventAdded)
        {
            e.Cell.BackColor = System.Drawing.Color.White;
        }
    }





    private System.Data.DataTable GetEvents()
    {
        string conString = ConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString;
        string query = "SELECT subject as 'Desc',Date FROM tblholidaylist";
        SqlCommand cmd = new SqlCommand(query);
        using (SqlConnection con = new SqlConnection(conString))
        {
            using (SqlDataAdapter sda = new SqlDataAdapter())
            {
                cmd.Connection = con;
                sda.SelectCommand = cmd;
                using (DataTable dt = new DataTable())
                {
                    sda.Fill(dt);
                    return dt;
                }
            }
        }
    }

    protected void Clicked(object sender, EventArgs e)
    {
        string desc = GetEventDesc((sender as Calendar).SelectedDate);
        if (string.IsNullOrEmpty(desc))
        {
            string conString = ConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString;
            string query = "INSERT INTO [tblholidaylist] VALUES(@Desc,@Date)";
            SqlCommand cmd = new SqlCommand(query);
            using (SqlConnection con = new SqlConnection(conString))
            {
                cmd.Connection = con;
                //cmd.Parameters.AddWithValue("@Desc", txtEventDesc.Text);
                cmd.Parameters.AddWithValue("@Date", (sender as Calendar).SelectedDate);
                con.Open();
                //cmd.ExecuteNonQuery();
                con.Close();
            }
        }
        else
        {
            int spaceCount = desc.Count(c => c == ' '); // Count spaces before removing them
            string encodedDesc = desc.Replace("'", "\\'").Replace(" ", "");           
            ClientScript.RegisterClientScriptBlock(this.GetType(), "", "alert('" + encodedDesc + "')", true);
        }
    }

    private string GetEventDesc(DateTime eventDate)
    {
        string eventDesc = "";
        string conString = ConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString;
        string query = "SELECT subject as 'Desc' FROM [tblholidaylist] WHERE Date=@Date";
        SqlCommand cmd = new SqlCommand(query);
        using (SqlConnection con = new SqlConnection(conString))
        {
            cmd.Connection = con;
            cmd.Parameters.AddWithValue("@Date", eventDate);
            con.Open();
            eventDesc = Convert.ToString(cmd.ExecuteScalar());
            con.Close();
        }

        return eventDesc;
    }





    [WebMethod]
    public static List<BusinessEntities> StudentsDeleted()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        // BusinessEntities business = new BusinessEntities();
        OperationClass op = new OperationClass();

        try
        {
            string condition = "", orderClause = "";
            DataTable dta = new DataTable();
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();

            string sql = string.Format(@"SELECT COUNT(Applicant_type) AS TotalStudent,FORMAT((GETDATE()), 'dd MMMM yyyy')  AS Date
FROM tbladmissiondeletedstudent
WHERE CONVERT(VARCHAR, CreatedOn, 101) = CONVERT(VARCHAR,GETDATE(),101)");

            System.Data.DataTable dt = op.GetTable4Command(sql);
            HttpContext.Current.Session["dt"] = dt;
            foreach (DataRow rows in dt.Rows)
            {
                BusinessEntities business = new BusinessEntities();
                business.BookSetNo = Convert.ToInt32(rows["TotalStudent"]);
                business.Date = Convert.ToString(rows["DATE"]);
                if (Convert.IsDBNull(rows["TotalStudent"]))
                {
                    business.BookSetNo = 0;
                }

                ilist.Add(business);


            }



        }
        catch (Exception ex)
        {

        }
        return ilist;

    }
    [WebMethod]
    public static List<BusinessEntities> StudentsDeletedReceipt()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        // BusinessEntities business = new BusinessEntities();
        OperationClass op = new OperationClass();

        try
        {
            string condition = "", orderClause = "";
            DataTable dta = new DataTable();
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();

            string sql = string.Format(@"SELECT COUNT(Applicant_No) AS TotalStudentReceipt,FORMAT((GETDATE()), 'dd MMMM yyyy')  AS Date
FROM tblinstallmentfeedelete
WHERE CONVERT(VARCHAR, created_on, 101) = CONVERT(VARCHAR,GETDATE(),101)
");

            System.Data.DataTable dt = op.GetTable4Command(sql);
            HttpContext.Current.Session["dt"] = dt;
            foreach (DataRow rows in dt.Rows)
            {
                BusinessEntities business = new BusinessEntities();
                business.BookSetNo = Convert.ToInt32(rows["TotalStudentReceipt"]);
                business.Date = Convert.ToString(rows["DATE"]);
                if (Convert.IsDBNull(rows["TotalStudentReceipt"]))
                {
                    business.BookSetNo = 0;
                }

                ilist.Add(business);


            }



        }
        catch (Exception ex)
        {

        }
        return ilist;

    }

    [WebMethod]
    public static List<BusinessEntities> GetDailyCollection()
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {

            string startdate = "", enddate = "", batchcode = "", ClassID = "", Division = "";
            string condition = "", condition1 = "";
            DateTime datestart = new DateTime();
            DataTable data = new DataTable();
            DateTime dateend = new DateTime();
            string Month = "";
            string date2 = startdate + "-" + enddate;
            HttpContext.Current.Session["date"] = date2;

            startdate = DateTime.Now.ToString("MM/dd/yyyy");
            enddate = DateTime.Now.ToString("MM/dd/yyyy");

            condition1 = condition1 + " and  DATEDIFF(d,convert(varchar,a.admission_date,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.admission_date,101), '" + enddate + "')>=0";
            condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101), ' " + enddate + "')>=0";
            //}
            if (batchcode != "" && batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select")
            {
                condition1 += "and a.Batch_Code='" + batchcode + "'";
                condition += "and a.Batch_Code='" + batchcode + "'";
            }
            if (ClassID != "" && ClassID != "0" && ClassID.ToLower() != "select" && ClassID.ToLower() != "yyy")
            {
                condition1 += "and a.class_name='" + ClassID + "'";
                condition += "and a.class_id='" + ClassID + "'";
            }
            if (Division != "" && Division != "0" && Division != "null" && Division.ToLower() != "select" && Division.ToLower() != "yyy")
            {
                condition1 += "and lower(a.division)='" + Division + "'";
                condition += "and lower(a.division)='" + Division + "'";
            }

            string selectstatement = string.Format(@"select distinct receipt_no 'Receipt No',gr_number 'GR No',a.paymentmode,applicant_type
'Student Code',a.roll_number 'Roll No',name+' '+surname as 'Name',(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.admission_date,101) 'Date',
'ADMISSION' 'Fee Type',a.Batch_Code,d.class_Name+'/'+a.Division 'Std',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when a.paymentmode=1 then 'Cash' when a.paymentmode=2 then 'Cheque / '+Cheque_DD_No
when a.paymentmode=3 and Cheque_DD_No is not null then 'Online / '+Cheque_DD_No  
when a.paymentmode=3 and Cheque_DD_No is null then 'Online' 
when a.paymentmode=4 then 'Payorder / '+Cheque_DD_No when a.paymentmode=5 then 'Card / '+Cheque_DD_No end 'payment',
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II'  
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division {2} 
union all
select distinct receipt_no 'Receipt No',a.gr_number 'GR No',a.paymentmode,convert(varchar,applicant_no) 'Student Code',a.roll_number 'Roll No',
name+' '+surname as 'Name',receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=5 then 'UNIFORM'  when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'ADDITIONAL' when Fee_Type=8 then 'Transfer' 
when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' when Fee_Type=16 then 'LIBRARY FINE' when Fee_Type=88 then 'BATCH TRANSFER FEE'
END	 'Fee Type',a.Batch_Code,e.class_Name+'/'+a.Division 'Std',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,
case  when a.paymentmode=1 then 'Cash' when a.paymentmode=2 then 'Cheque / '+Cheque_DD_No
when a.paymentmode=3 and Cheque_DD_No is not null then 'Online / '+Cheque_DD_No  
when a.paymentmode=3 and Cheque_DD_No is null then 'Online' 
when a.paymentmode=4 then 'Payorder / '+Cheque_DD_No when a.paymentmode=5 then 'Card / '+Cheque_DD_No end 'payment',
a.No_Month_Fees  'No of month',a.id,isnull(a.Term_Fee_I,0) 'Term Fee I', ISNULL(a.Term_Fee_II,0) 'Term Fee II'  
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name 
{0} order by receipt_no asc", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1);
            decimal Cash = 0, Cheque = 0, Online = 0;
            DataTable dtadmission = operation.GetTable4Command(selectstatement);
            if (dtadmission.Rows.Count > 0)
            {

                dtadmission.Columns.AddRange(new DataColumn[]{
                    new DataColumn("Month"),
                    });
                DataRow row1 = dtadmission.NewRow();
                foreach (DataRow dr in dtadmission.Rows)
                {

                    if (Convert.ToString(dr["Fee Type"]).ToUpper() == "ADMISSION")
                    {
                        Int32 intMonth = Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"]));
                        if (intMonth != 0)
                            Month = operation.GetMonth(6);
                        for (int i = 0; i < intMonth; i++)
                        {
                            if (i == intMonth - 1)
                                if (intMonth <= 6)
                                {
                                    if ((i + 6) != 6)
                                        Month = Month + "-" + operation.GetMonth(i + 6) + "|" + intMonth;
                                }
                                else
                                    Month = Month + "-" + operation.GetMonth(i - 6) + "|" + intMonth;
                        }
                    }
                    else if (Convert.ToString(dr["Fee Type"]) == "TU/CM/T-II/EX/IN" || Convert.ToString(dr["Fee Type"]).ToLower() == "fee")
                    {
                        string previousmonth = operation.ExecuteScalar4Command(string.Format(@"select isnull(No_Month_Fees,0) from tbladmissionfeemaster where applicant_type='{0}' and acadmic_year={1} and isnull(iscancelled,0)=0", Convert.ToInt32(dr["student code"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));
                        string NoofMonth_fee = operation.ExecuteScalar4Command(string.Format(@"select sum(No_Month_Fees) from  tblfeemaster where applicant_no={0} and fee_type=9 and acadmic_year={1} and id<{2}", Convert.ToInt32(dr["student code"]), Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(dr["id"])));
                        Int32 NMonth = Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee);

                        Int32 PMonth = Convert.ToInt32(previousmonth == "" ? "0" : previousmonth) + NMonth;
                        Int32 intMonth = PMonth + Convert.ToInt32(Convert.ToString(dr["No of month"]) == "" ? "0" : Convert.ToString(dr["No of month"]));

                        if (intMonth <= 6)
                        {
                            Month = operation.GetMonth(PMonth + 6);
                            if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1)) != PMonth + 6)
                                Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1);
                        }
                        else
                        {
                            intMonth = PMonth + 6;
                            if (intMonth <= 6)
                            {
                                Month = operation.GetMonth(PMonth + 6);
                                if (((PMonth + 6) + (Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1)) != PMonth + 6)
                                    Month = Month + "-" + operation.GetMonth(PMonth + 6 + Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"]))) - 1);
                            }
                            else
                            {
                                if (intMonth > 12)
                                    Month = operation.GetMonth(intMonth - 12);
                                else
                                    Month = operation.GetMonth(intMonth);
                                int MonthNew = Convert.ToInt32(Convert.ToString(Convert.ToString(dr["No of month"])) == "" ? "0" : Convert.ToString(Convert.ToString(dr["No of month"])));
                                for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                                {
                                    if (i == (MonthNew + intMonth) - 1)
                                    {
                                        if (i > 12)
                                            Month = Month + "-" + operation.GetMonth(i - 12);
                                        else
                                            Month = Month + "-" + operation.GetMonth(i);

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
                //data = dtadmission.DefaultView.ToTable(true, "Date", "Name", "Std", "Roll No", "Student Code", "Receipt No", "Fee Type", "Amount", "paymentmode", "Month");

                //   data = dtadmission.DefaultView.ToTable(true, "Date", "Name", "Std", "Student Code", "Amount", "paymentmode");


                HttpContext.Current.Session["dt"] = dtadmission;


                DataTable dtadmission1 = (DataTable)HttpContext.Current.Session["dt"];
                DataTable dtadmission2 = (DataTable)HttpContext.Current.Session["dt2"];
                DataTable dtadmission3 = (DataTable)HttpContext.Current.Session["dt3"];
                DataTable dtadmission4 = (DataTable)HttpContext.Current.Session["dt4"];
                Groupanduser_DisplayUser ho = new Groupanduser_DisplayUser();

                createhtmlDailyCollection1pp(dtadmission1, "DailyCollectionRegister");

            }
            else
            {
                return null;
            }
        }
        catch (Exception b)
        {
            return null;
        }
        return ilist;
    }


    public static string createhtmlDailyCollection1pp(DataTable dt, string FileName)
    {
        Int32 i = 0;
        OperationClass operation = new OperationClass();
        try
        {
            string dataLogo = "";
            string path = HttpContext.Current.Server.MapPath("../Images/Picture3.png");


            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));
            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + FileName + ".html"));
            if (ff.Exists)
                ff.Delete();


            string schoolName = string.Format(@"select companyname from tblcompanymaster where isselected=1");
            string name = operation.ExecuteScalar4Command(schoolName);
            string schoolAddress = string.Format(@"select address from tblcompanymaster where isselected=1");
            string AcadmicYear = operation.ExecuteScalar4Command(string.Format(@"select acadmicyear from tblcompanymaster where Companycode={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            string address = operation.ExecuteScalar4Command(schoolAddress);
            StringBuilder sb = new StringBuilder();
            DataTable dtGetWorkingDay = new DataTable();

            DataView dvV = new DataView(dt);
            //DataTable dtfilter = dvV.ToTable(true, "StudentCode", "Name", "Roll_No");
            //    DataTable dtfilter = dvV.ToTable(true, "Date", "Name", "Std", "Student Code", "Amount", "paymentmode");

            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<head>");
            sb.Append("<style type='text/css'>  .outertabletoptd  { text-align: center; border: solid 1px; border-color:#000000; border-left:0; } ");
            sb.Append(" .signborder { border:solid 1px; text-align: center; border-bottom:0; border-right:0;}");
            sb.Append(" .rightborder  { border-right:solid 1px; text-align: center; }");
            sb.Append(" .bottomborder  { border-bottom:solid 1px; text-align: center; }");
            sb.Append(" .bottomtopborder  { border-bottom:solid 1px; border-top:solid 1px; text-align: center; }");
            sb.Append(" .righttopborder  { border-top:solid 1px; border-right:solid 1px; text-align: center; }");
            sb.Append(" .startborder  { border-top:solid 1px; border-right:0; text-align: center; border-left: }");
            sb.Append(" .topborder  { border-top:solid 1px; text-align: center; }");
            sb.Append(" .leftborder  { border-left:solid 1px; text-align: center; }");
            sb.Append(" .lefttopborder  { border-left:solid 1px; border-top:solid 1px; text-align: center; }");
            sb.Append(" .leftbottomborder  { border-left:solid 1px; border-bottom:solid 1px;  text-align: center; }");
            sb.Append(" .leftbottomtopborder  { border-left:solid 1px; border-bottom:solid 1px; border-top:solid 1px;  text-align: center; }");
            sb.Append(" .leftbottomrightborder  { border-left:solid 1px;border-right:solid 1px;border-top:solid 1px;  text-align: center; }");
            sb.Append(" .zerorightborder  { border:solid 1px; }");
            sb.Append("div { border-top:solid 1px; border-bottom:solid 1px;  }");
            //sb.Append("table , tr, td, thead, tbody {page-break-inside: avoid !important;}");
            //sb.Append("thead, tbody {page-break-inside: avoid; page-break-before: always;}");
            sb.Append("</style>");
            sb.Append("</head>");
            sb.Append("<div style='font-size:8.0pt; font-family:Book Antiqua; border: solid 1px;'>");
            sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:30.0pt; font-family:Book Antiqua; width:100%;'>");
            sb.Append("<tr>");
            sb.Append("<td rowspan='3' style='text-align:left; width:15%; display: table-header-group;' >&emsp;");
            sb.Append("<td rowspan='3' style='    padding-left: 102px;' colspan='2'><table>");
            sb.Append("<tr>");
            sb.Append("<td style='font-family:Book Antiqua; font-size:14pt; text-align:center; color:blue;'>" + name + "</td>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td style='font-family:Book Antiqua; font-size:10pt; text-align:center;'>" + address + "</td>");
            sb.Append("</tr></table></td>");
            sb.Append("</tr>");

            sb.Append("<br/>");
            sb.Append("</table>");
            //sb.Append("<center><font size='5px';family='Book Antiqua'>Staff Birthday Students:-" + AcadmicYear + "</font></center>");
            sb.Append("<center><font size='4px';family='Book Antiqua'>Daily Collection</font></center>");
            sb.Append("<div>");
            sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:11.0pt; font-family:Book Antiqua; width:100%;'>");
            sb.Append("<tr>");
            sb.Append("<td style=' width:8%' class='rightborder'><b>Sr No.</b></td>");
            //   sb.Append("<td style=' width:10%' class='rightborder' ><b>Staff ID</b></td>");
            sb.Append("<td style=' width:10%' class='rightborder'><b>Date</b></td>");
            sb.Append("<td style=' width:20%' class='rightborder'><b>Name</b></td>");
            sb.Append("<td style=' width:15%' class='rightborder'><b>Class/Div</b></td>");
            sb.Append("<td style=' width:5%'  class='rightborder'><b>Amount</b></td>");
            sb.Append("<td style=' width:5%'  class='rightborder'><b>Paymentmode</b></td>");
            sb.Append("</tr>");

            int y;
            int os = 1000;

            for (y = 0; y < dt.Rows.Count; y++)
            {

                sb.Append("<td style=' width:8%;text-align:center;' class='righttopborder'>" + (y + 1) + "</td>");
                //   sb.Append("<td style=' width:10%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Staff_ID"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:10%;text-align:left;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Date"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:20%;text-align:left;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Name"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:15%;text-align:left;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Std"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:15%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["Amount"]).ToUpper() + "</td>");
                sb.Append("<td style=' width:15%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt.Rows[y]["payment"]).ToUpper() + "</td>");

                sb.Append("</tr>");
                if (os - (y + 1) == 0)
                {
                    sb.Append("</table>");
                    sb.Append("</div>");
                    sb.Append("</div>");
                    sb.Append("<p style='page-break-after:always'></p>");
                }

            }
            if (os - (y + 1) != 0)
            {
                sb.Append("</table>");
                sb.Append("</div>");
                sb.Append("</div>");
            }
            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false))
            {
                sw.WriteLine(sb);
                sw.Close();
                sb = null;
            }
        }
        catch (Exception m)
        {

        }
        return FileName + ".html";
    }



    [WebMethod]
    public static List<DashBoardData> GetChartData()
    {
        DataTable dt = new DataTable();
        OperationClass operation = new OperationClass();
        List<DashBoardData> dashboard = new List<DashBoardData>();
        try
        {

            

            string selectstatement = string.Format(@"SELECT top 3 acadmicyear, 
    SUM(CASE WHEN Gender='MALE' THEN 1 ELSE 0 END) as Boys,
    SUM(CASE WHEN Gender='FEMALE' THEN 1 ELSE 0 END) as Girls
    ,count(applicant_type) as Totalstudents
    FROM tbladmissionfeemaster a, tblcompanymaster b , tblstudentmaster s
    WHERE a.Acadmic_Year=b.CompanyCode AND isnull(iscancelled,0)=0 
    and a.Applicant_type=convert(varchar,s.Student_Code)
    GROUP BY acadmicyear ORDER BY acadmicyear desc");


            DataTable datatable = new DataTable();
            datatable.Columns.Add("Boys");
            datatable.Columns.Add("Girls");
            datatable.Columns.Add("Year");
            datatable.Columns.Add("Totalstudents");
            System.Data.SqlClient.SqlDataReader dr = operation.ExecuteReader4Command(selectstatement);
            do
            {
                while (dr.Read())
                {
                    DataRow row = datatable.NewRow();
                    row["Boys"] = dr["Boys"].ToString();
                    row["Girls"] = dr["Girls"].ToString();
                    row["Year"] = dr["acadmicyear"].ToString();
                    row["Totalstudents"] = dr["Totalstudents"].ToString();
                    datatable.Rows.Add(row);
                }
            } while (dr.NextResult());
            dr.Close();



            string selectstatement1 = string.Format(@"SELECT acadmicyear, 
    SUM(CASE WHEN Gender='MALE' THEN 1 ELSE 0 END) as Boys,
    SUM(CASE WHEN Gender='FEMALE' THEN 1 ELSE 0 END) as Girls
    ,count(applicant_type) as Totalstudents
    FROM tbladmissionfeemaster a, tblcompanymaster b , tblstudentmaster s
    WHERE a.Acadmic_Year=b.CompanyCode AND isnull(iscancelled,0)=0 
    and a.Applicant_type=convert(varchar,s.Student_Code)
    GROUP BY acadmicyear ORDER BY acadmicyear desc");

            DataTable datatable1 = new DataTable();
            datatable1.Columns.Add("Boys");
            datatable1.Columns.Add("Girls");
            datatable1.Columns.Add("Year");
            datatable1.Columns.Add("Totalstudents");
            System.Data.SqlClient.SqlDataReader dr1 = operation.ExecuteReader4Command(selectstatement1);
            do
            {
                while (dr1.Read())
                {
                    DataRow row = datatable1.NewRow();
                    row["Boys"] = dr1["Boys"].ToString();
                    row["Girls"] = dr1["Girls"].ToString();
                    row["Year"] = dr1["acadmicyear"].ToString();
                    row["Totalstudents"] = dr1["Totalstudents"].ToString();
                    datatable1.Rows.Add(row);
                }
            } while (dr1.NextResult());
            dr1.Close();

            if (datatable.Rows.Count > 0)
{
    foreach (DataRow rows in datatable.Rows)
    {
        DashBoardData dashboards = new DashBoardData();
        dashboards.monthpp1 = rows["Year"].ToString();      // Year name
        dashboards.monthp1 = rows["Boys"].ToString();       // Boys count  
        dashboards.monthp2 = rows["Girls"].ToString();      // Girls count (Naya add kiya)
        dashboards.monthp3 = rows["Totalstudents"].ToString();      // Girls count (Naya add kiya)
        dashboard.Add(dashboards);
    }
}

        }
        catch (Exception ex)
        {
        }

        return dashboard;
    }


    [WebMethod]
    public static List<DashBoardData> GetChartDatanew()
    {
        DataTable dt = new DataTable();
        OperationClass operation = new OperationClass();
        List<DashBoardData> dashboard = new List<DashBoardData>();
        try
        {

            string selectstatement = string.Format(@"select count(applicant_type)Active,'Active' Acadmic_Year from tbladmissionfeemaster
         where  Acadmic_Year={0} 
         and isnull(iscancelled,0)=0 
         group by  Acadmic_Year
          union all
         
          select count(applicant_type) Inactive,'LEFT' Acadmic_Year from tbladmissionfeemaster
         where  Acadmic_Year={0} 
        and isnull(iscancelled,0)=1  
                 union all 
          select count(applicant_type)Total,'Total' Acadmic_Year from tbladmissionfeemaster
         where  Acadmic_Year={0} 
         group by  Acadmic_Year
                 
", Convert.ToInt32(HttpContext.Current.Session["Year"]));


            DataTable datatable = new DataTable();
            datatable.Columns.Add("Active");
            datatable.Columns.Add("Acadmic_Year");
            System.Data.SqlClient.SqlDataReader dr = operation.ExecuteReader4Command(selectstatement);
            do
            {
                while (dr.Read())
                {
                    System.Data.DataRow row = datatable.NewRow();
                    row[0] = dr[0].ToString();
                    row[1] = dr[1].ToString().ToUpper();
                    //   row[2] = dr[2].ToString().ToUpper();
                    datatable.Rows.Add(row);
                }
            } while (dr.NextResult());

            dr.Close();

            string selectstatement1 = string.Format(@"select count(applicant_type)Active,'Active' Acadmic_Year from tbladmissionfeemaster
         where  Acadmic_Year={0} 
         and isnull(iscancelled,0)=0 
         group by  Acadmic_Year
          union all
         
          select count(applicant_type) Inactive,'LEFT' Acadmic_Year from tbladmissionfeemaster
         where  Acadmic_Year={0} 
        and isnull(iscancelled,0)=1 
                 union all 
          select count(applicant_type)Total,'Total' Acadmic_Year from tbladmissionfeemaster
         where  Acadmic_Year={0}
         group by  Acadmic_Year
         
         
", Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable datatable1 = new DataTable();
            datatable1.Columns.Add("Active1");
            datatable1.Columns.Add("Acadmic_Year1");

            System.Data.SqlClient.SqlDataReader dr1 = operation.ExecuteReader4Command(selectstatement1);
            do
            {
                while (dr1.Read())
                {
                    System.Data.DataRow row = datatable1.NewRow();
                    row[0] = dr1[0].ToString();
                    row[1] = dr1[1].ToString().ToUpper();
                    datatable1.Rows.Add(row);
                }
            } while (dr1.NextResult());

            dr1.Close();
            DataView dv1 = datatable1.AsDataView();
            dv1.Sort = "Acadmic_Year1";
            datatable1 = dv1.ToTable();


            DataView dv = datatable.DefaultView;
            dv.Sort = "Acadmic_Year";
            datatable = dv.ToTable();
            if (datatable.Rows.Count > 0)
            {
                foreach (DataRow rows in datatable.Rows)
                {
                    DashBoardData dashboards = new DashBoardData();

                    dashboards.monthp1 = Convert.ToString(rows["Active"]);
                    dashboards.monthpp1 = Convert.ToString(rows["Acadmic_Year"].ToString());
                    dashboard.Add(dashboards);
                }
            }


        }
        catch (Exception ex)
        {
        }

        return dashboard;
    }


    [WebMethod]
    public static List<PieData> GetPieData()
    {
        List<PieData> pie = new List<PieData>();
        OperationClass operation = new OperationClass();

        string selectStatement = string.Format(@"SELECT COUNT(applicant_type) AS StudentCount, BatchCode AS Batch
FROM tbladmissionfeemaster a
inner join tblbatchcodeMaster b ON a.Acadmic_Year = b.Acadmic_year AND a.Batch_code = b.BatchCode
WHERE a.Acadmic_Year = {0}
    and isnull(iscancelled,0)!=1
    
GROUP BY seqence_no, BatchCode, BatchId
ORDER BY seqence_no
        ", Convert.ToInt32(HttpContext.Current.Session["Year"]));

        DataTable dt = operation.GetTable4Command(selectStatement);
      
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow dr in dt.Rows)
            {
                PieData data = new PieData();
                data.Student = Convert.ToInt32(dr["StudentCount"]);
                data.Batch = Convert.ToString(dr["Batch"]).ToUpper();                
                pie.Add(data);
            }
        }

        return pie;
    }

    [WebMethod]
    public static List<PieData2> GetPieData2()
    {
        List<PieData2> pie = new List<PieData2>();
        OperationClass operation = new OperationClass();
        string selectStatement = string.Format(@"select distinct batch_for Batch,BatchCode,COUNT(Applicant_type) StudentCount
from tblbatchmaster a,tbladmissionfeemaster b where a.Acadmic_Year={0} and isnull(iscancelled,0)=0 and
a.Acadmic_Year=b.Acadmic_Year and a.Batch_for in (select distinct Class_name from 
tbladmissionfeemaster where acadmic_year={0}) and a.BatchCode=b.Batch_code and a.Batch_for=b.Class_name
group by batchcode,batch_for order by batchcode", Convert.ToInt32(HttpContext.Current.Session["Year"]));

        DataTable dt = operation.GetTable4Command(selectStatement);
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow dr in dt.Rows)
            {
                PieData2 data = new PieData2();
                data.Student1 = Convert.ToInt32(dr["StudentCount"]);
                data.Batch1 = Convert.ToString(dr["Batch"]).ToUpper();
                pie.Add(data);
            }
        }
        return pie;
    }

    [WebMethod]
    public static List<PieData> GetPieData1()
    {
        List<PieData> pie = new List<PieData>();
        OperationClass operation = new OperationClass();
        DataTable dt2 = operation.GetTable4Command(string.Format(@"SELECT distinct case when a.gender='1' then 'Male' else 'Female' end 'Name',
                                    count(a.Gender)  Gender  
   FROM tbl_HRInterviewMasternew a,tbl_HRstaffnew b
   where  a.Id=b.Staff_ID and  isnull(iscancelled,0)!=1 and a.Id not in(select id from tbl_HRresignation) and acadmic_year={0}
   group by a.Gender", HttpContext.Current.Session["Year"]));
        if (dt2.Rows.Count > 0)
        {
            foreach (DataRow dr in dt2.Rows)
            {
                PieData data = new PieData();
                data.Student = Convert.ToInt32(dr["Gender"]);
                data.Batch = Convert.ToString(dr["Name"]);
                pie.Add(data);
            }
        }

        return pie;
    }

    [WebMethod]
    public static List<BusinessEntities> TodaysCollection()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        // BusinessEntities business = new BusinessEntities();
        OperationClass op = new OperationClass();

        try
        {
            string condition = "", orderClause = "";
            DataTable dta = new DataTable();
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();
            
            string sql = string.Format(@"SELECT SUM(isnull(Amount,0)) AS TotalFeePaid,FORMAT((GETDATE()), 'dd MMMM yyyy')  AS DATE FROM 
(
SELECT (isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount' FROM  tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division 
and convert(varchar,a.admission_date,101)=convert(varchar,GETDATE(),101)
UNION ALl
select  isnull(receipt_amount,0) 'Amount' 
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name  and convert(varchar,a.created_on,101)=convert(varchar,GETDATE(),101)
UNION ALl
select  isnull(a.receipt_amount,0) 'Amount' from tblfeemaster a     
   left join tbladditionfee d on a.Applicant_No=d.Applicant_No and a.Acadmic_Year=d.Acadmic_Year and a.Receipt_No=d.Receipt_No,  
   tblcompanymaster c where     
    a.Acadmic_Year=c.CompanyCode and Fee_Type=7  and isnull(a.applicant_no,0)=0 and convert(varchar,a.created_on,101)=convert(varchar,GETDATE(),101)
)as moti");

            System.Data.DataTable dt = op.GetTable4Command(sql);
            HttpContext.Current.Session["dt"] = dt;
            foreach (DataRow rows in dt.Rows)
            {
                BusinessEntities business = new BusinessEntities();
                business.BookSetNo = Convert.ToInt32(rows["TotalFeePaid"] == DBNull.Value ? 0 : rows["TotalFeePaid"]);
                business.Date = Convert.ToString(rows["DATE"]);                
                ilist.Add(business);


            }



        }
        catch (Exception ex)
        {

        }
        return ilist;

    }

    [WebMethod]
    public static List<BusinessEntities> GetTodayAdmission()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();        
        OperationClass op = new OperationClass();
        
        try
        {
            DataTable dt = new DataTable();          
            string[] paramName = { };
            object[] paramVal = { };
            dt = op.Arvind_Returndt("Arvind_TodayAdmissionData", paramName,paramVal);
            HttpContext.Current.Session["dt"] = dt;            
            foreach (DataRow rows in dt.Rows)
            {
                BusinessEntities business = new BusinessEntities();
                business.TotalFee = Convert.ToInt32(Convert.ToString(rows["TotalStudent"]) == "" ? "0" : rows["TotalStudent"]);                
                HttpContext.Current.Session["Date"] = DateTime.Now.ToString("dd MMMM yyyy");              
                ilist.Add(business);
            }



        }
        catch (Exception ex)
        {

        }
        return ilist;

    }


    [WebMethod]
    public static List<BusinessEntities> GetDashbordFeeData()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass op = new OperationClass();
        string Ay = Convert.ToString(HttpContext.Current.Session["Year"]);
        try
        {
            DataTable dt = new DataTable();
            string[] paramName = { "@AY"};
            object[] paramVal = { Ay };
            dt = op.Arvind_Returndt("sp_DashbordFeeDataForERP", paramName, paramVal);
            HttpContext.Current.Session["dt"] = dt;
            foreach (DataRow rows in dt.Rows)
            {
                BusinessEntities business = new BusinessEntities();
                business.TotalFee = Convert.ToInt32(Convert.ToString(rows["Total_Fee"]) == "" ? "0" : rows["Total_Fee"]);
                business.PaidFee = Convert.ToInt32(Convert.ToString(rows["Total_Receipts"]) == "" ? "0" : rows["Total_Receipts"]);
                business.DiscountFee = Convert.ToDecimal(Convert.ToString(rows["Total_Discount"]));
                business.lateFee = Convert.ToDecimal(Convert.ToString(rows["Total_Late_Fees"]));
                business.isInOutPaid = Convert.ToString(Convert.ToString(rows["Total_Pending"]));
                HttpContext.Current.Session["Date"] = DateTime.Now.ToString("dd MMMM yyyy");
                ilist.Add(business);
            }



        }
        catch (Exception ex)
        {

        }
        return ilist;

    }

    [WebMethod]
    public static List<BusinessEntities> StaffAttendence()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        // BusinessEntities business = new BusinessEntities();
        OperationClass op = new OperationClass();

        try
        {
            string condition = "", orderClause = "";
            DataTable dta = new DataTable();
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();

            string sql = string.Format(@"SELECT COUNT(Present) AS TotalPresent,FORMAT((GETDATE()), 'dd MMMM yyyy')  AS Date
FROM tblstaffattendence
WHERE Present = 'P' and CONVERT(VARCHAR, AttendenceDate, 101) = CONVERT(VARCHAR,GETDATE(),101)
");

            System.Data.DataTable dt = op.GetTable4Command(sql);
            HttpContext.Current.Session["dt"] = dt;
            foreach (DataRow rows in dt.Rows)
            {
                BusinessEntities business = new BusinessEntities();
                business.BookSetNo = Convert.ToInt32(rows["TotalPresent"]);
                business.Date = Convert.ToString(rows["DATE"]);
                if (Convert.IsDBNull(rows["TotalPresent"]))
                {
                    business.BookSetNo = 0;
                }

                ilist.Add(business);


            }



        }
        catch (Exception ex)
        {

        }
        return ilist;

    }

    [WebMethod]
    public static List<BusinessEntities> StudentsAttendence()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        // BusinessEntities business = new BusinessEntities();
        OperationClass op = new OperationClass();

        try
        {
            string condition = "", orderClause = "";
            DataTable dta = new DataTable();
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();

            string sql = string.Format(@"SELECT COUNT(Present) AS TotalPresent,FORMAT((GETDATE()), 'dd MMMM yyyy')  AS Date
FROM tblstudentAttendencedetails
WHERE Present = 'P' and CONVERT(VARCHAR, AttendenceDate, 101) = CONVERT(VARCHAR,GETDATE(),101)
");

            System.Data.DataTable dt = op.GetTable4Command(sql);
            HttpContext.Current.Session["dt"] = dt;
            foreach (DataRow rows in dt.Rows)
            {
                BusinessEntities business = new BusinessEntities();
                business.BookSetNo = Convert.ToInt32(rows["TotalPresent"]);
                business.Date = Convert.ToString(rows["DATE"]);
                if (Convert.IsDBNull(rows["TotalPresent"]))
                {
                    business.BookSetNo = 0;
                }

                ilist.Add(business);


            }



        }
        catch (Exception ex)
        {

        }
        return ilist;

    }



    [WebMethod]
    public static List<BusinessEntities> TodaysEnquriy()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass op = new OperationClass();

        try
        {
            string condition = "", orderClause = "";
            DataTable dta = new DataTable();
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();

            string sql = string.Format(@"SELECT
    COUNT(*) AS DailyVisits,FORMAT((GETDATE()), 'dd MMMM yyyy')  AS Date
FROM
    EnquiryRegistration
WHERE
    convert(varchar,Date,103) = convert(varchar,GETDATE(),103) ");

            System.Data.DataTable dt = op.GetTable4Command(sql);
            HttpContext.Current.Session["dt"] = dt;
            foreach (DataRow rows in dt.Rows)
            {
                BusinessEntities business = new BusinessEntities();
                business.BookSetNo = Convert.ToInt32(rows["DailyVisits"]);
                business.Date = Convert.ToString(rows["DATE"]);
                if (Convert.ToInt32(rows["DailyVisits"]) == 0)
                {
                    business.BookSetNo = 0;
                }

                ilist.Add(business);


            }



        }
        catch (Exception ex)
        {

        }
        return ilist;

    }

    [WebMethod]
    public static List<BusinessEntities> Visitorreport()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        // BusinessEntities business = new BusinessEntities();
        OperationClass op = new OperationClass();

        try
        {
            string condition = "", orderClause = "";
            DataTable dta = new DataTable();
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();

            string sql = string.Format(@"SELECT
    COUNT(*) AS DailyVisits,FORMAT((GETDATE()), 'dd MMMM yyyy')  AS Date
FROM
    tblVisitorEntry
WHERE
    convert(varchar,Date1,103) = convert(varchar,GETDATE(),103)");

            System.Data.DataTable dt = op.GetTable4Command(sql);
            HttpContext.Current.Session["dt"] = dt;
            foreach (DataRow rows in dt.Rows)
            {
                BusinessEntities business = new BusinessEntities();
                business.BookSetNo = Convert.ToInt32(rows["DailyVisits"]);
                business.Date = Convert.ToString(rows["Date"]);
                if (Convert.ToInt32(rows["DailyVisits"]) == 0)
                {
                    business.BookSetNo = 0;
                }

                ilist.Add(business);


            }



        }
        catch (Exception ex)
        {

        }
        return ilist;

    }


    #region Admission
    //*** Today Admission ******

    [WebMethod]
    public static List<BusinessEntities> Todayadmission()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        // BusinessEntities business = new BusinessEntities();
        OperationClass op = new OperationClass();

        try
        {
            string condition = "", orderClause = "";
            DataTable dta = new DataTable();
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();
            //string date = startdate + "-" + enddate;
            //HttpContext.Current.Session["date"] = date;
            string sql = string.Format(@"select Applicant_type,  Name +' '+ Surname name , Batch_Code,Class_Name,Division , convert(varchar,Admission_Date,103) CreatedOn   from tbladmissionfeemaster 
where acadmic_year={0} and applicant_type!='NEW' and
datepart(month, Admission_Date) = datepart(month, getdate()) 
and datepart(day, Admission_Date) = datepart(day, getdate()) 
AND datepart(year, Admission_Date) = datepart(year, getdate())",
               Convert.ToInt32(HttpContext.Current.Session["Year"])
               );

            System.Data.DataTable dt = op.GetTable4Command(sql);
            HttpContext.Current.Session["dt"] = dt;
            foreach (DataRow rows in dt.Rows)
            {
                BusinessEntities business = new BusinessEntities();
                business.ID += 1;

                business.Alternateno = Convert.ToInt32(rows["Applicant_type"]);
                business.Name = Convert.ToString(rows["name"]).ToUpper();
                business.ClassFor = Convert.ToString(rows["Batch_Code"]);
                business.BirthDate = Convert.ToString(rows["Class_Name"]);
                business.BirthDate = Convert.ToString(rows["Division"]);
                business.BirthDate = Convert.ToString(rows["CreatedOn"]);


                ilist.Add(business);

            }
            CreateStudentListinHtml11(dt, "Admission");
        }
        catch (Exception ex)
        {

        }
        return ilist;

    }

    public static string CreateStudentListinHtml11(DataTable dt, string FileName)
    {
        Int32 i = 0;
        OperationClass operation = new OperationClass();
        try
        {
            string dataLogo = "";
            string path = HttpContext.Current.Server.MapPath("../Images/Picture3.png");

            //using (FileStream fs = new FileStream(path, FileMode.Open))
            //{
            //    byte[] byt = new byte[fs.Length];
            //    fs.Read(byt, 0, (int)fs.Length);
            //    dataLogo = HexEncoding.ToString(byt);
            //}
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));
            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + FileName + ".html"));
            if (ff.Exists)
                ff.Delete();


            string schoolName = string.Format(@"select companyname from tblcompanymaster where isselected=1");
            string name = operation.ExecuteScalar4Command(schoolName);
            string schoolAddress = string.Format(@"select address from tblcompanymaster where isselected=1");
            string AcadmicYear = operation.ExecuteScalar4Command(string.Format(@"select acadmicyear from tblcompanymaster where Companycode={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            string address = operation.ExecuteScalar4Command(schoolAddress);
            StringBuilder sb = new StringBuilder();
            DataTable dtGetWorkingDay = new DataTable();

            DataView dvV = new DataView(dt);
            //DataTable dtfilter = dvV.ToTable(true, "StudentCode", "Name", "Roll_No");
            DataTable dtfilter = dvV.ToTable(true, "Applicant_type", "name", "Batch_Code", "Class_Name", "Division", "CreatedOn");

            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<head>");
            sb.Append("<style type='text/css'>  .outertabletoptd  { text-align: center; border: solid 1px; border-color:#000000; border-left:0; } ");
            sb.Append(" .signborder { border:solid 1px; text-align: center; border-bottom:0; border-right:0;}");
            sb.Append(" .rightborder  { border-right:solid 1px; text-align: center; }");
            sb.Append(" .bottomborder  { border-bottom:solid 1px; text-align: center; }");
            sb.Append(" .bottomtopborder  { border-bottom:solid 1px; border-top:solid 1px; text-align: center; }");
            sb.Append(" .righttopborder  { border-top:solid 1px; border-right:solid 1px; text-align: center; }");
            sb.Append(" .startborder  { border-top:solid 1px; border-right:0; text-align: center; border-left: }");
            sb.Append(" .topborder  { border-top:solid 1px; text-align: center; }");
            sb.Append(" .leftborder  { border-left:solid 1px; text-align: center; }");
            sb.Append(" .lefttopborder  { border-left:solid 1px; border-top:solid 1px; text-align: center; }");
            sb.Append(" .leftbottomborder  { border-left:solid 1px; border-bottom:solid 1px;  text-align: center; }");
            sb.Append(" .leftbottomtopborder  { border-left:solid 1px; border-bottom:solid 1px; border-top:solid 1px;  text-align: center; }");
            sb.Append(" .leftbottomrightborder  { border-left:solid 1px;border-right:solid 1px;border-top:solid 1px;  text-align: center; }");
            sb.Append(" .zerorightborder  { border:solid 1px; }");
            sb.Append("div { border-top:solid 1px; border-bottom:solid 1px;  }");
            //sb.Append("table , tr, td, thead, tbody {page-break-inside: avoid !important;}");
            //sb.Append("thead, tbody {page-break-inside: avoid; page-break-before: always;}");
            sb.Append("</style>");
            sb.Append("</head>");
            sb.Append("<div style='font-size:8.0pt; font-family:Book Antiqua; border: solid 1px;'>");
            sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:30.0pt; font-family:Book Antiqua; width:100%;'>");
            sb.Append("<tr>");
            sb.Append("<td rowspan='3' style='text-align:left; width:15%; display: table-header-group;' >&emsp;");
            // sb.Append("<img style='width:120px;height:100px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
            //sb.Append("<td style='font-family:Lucida Fax; font-size:14pt; text-align:left;' rowspan='1'>" + name + "</td>");
            //sb.Append("<td rowspan='2' style='font-family:Lucida Fax; font-size:10pt; text-align:left;'>" + address + "</td>");
            sb.Append("<td rowspan='3' colspan='2'><table>");
            sb.Append("<tr>");
            sb.Append("<td style='font-family:Book Antiqua; font-size:14pt; text-align:center; color:blue;'>" + name + "</td>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td style='font-family:Book Antiqua; font-size:10pt; text-align:center;'>" + address + "</td>");
            sb.Append("</tr></table></td>");
            sb.Append("</tr>");
            //sb.Append("<tr><td style='font-family:Lucida Fax; font-size:10pt; text-align:center;'  >" + address + "</td></tr>");
            //sb.Append("<tr><td style='font-family:Lucida Fax; font-size:12pt; text-align:center;' >&nbsp;</td></tr>");
            sb.Append("<br/>");
            sb.Append("</table>");
            //sb.Append("<center><font size='5px';family='Book Antiqua'>Student List:-" + AcadmicYear + "</font></center>");
            sb.Append("<center><font size='4px';family='Book Antiqua'>Students Admissions</font></center>");
            sb.Append("<div>");
            sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:11.0pt; font-family:Book Antiqua; width:100%;'>");
            sb.Append("<tr>");
            sb.Append("<td style=' width:8%' class='rightborder'><b>Sr No.</b></td>");
            sb.Append("<td style=' width:10%' class='rightborder' ><b>Student Code</b></td>");
            sb.Append("<td style=' width:40%' class='rightborder'><b>Student Name</b></td>");
            sb.Append("<td style=' width:15%' class='rightborder'><b>Section</b></td>");
            sb.Append("<td style=' width:5%'  class='rightborder'><b>Class</b></td>");
            sb.Append("<td style=' width:8%' class='rightborder' ><b>Division</b></td>");
            sb.Append("<td style=' width:15%' class='rightborder'><b>Admission Date</b></td>");
            //sb.Append("<td style=' width:5%'  class='rightborder'><b>GR No</b></td>");
            //sb.Append("<td style=' width:8%' class='rightborder' ><b>Uid</b></td>");
            //sb.Append("<td style=' width:15%' class='rightborder'><b>Contact No</b></td>");
            // sb.Append("<td style=' width:15%' class='rightborder'><b>Res Address</b></td>");
            sb.Append("</tr>");
            //sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:11.0pt; font-family:Book Antiqua; width:100%;'>");
            //sb.Append("<thead>");

            //sb.Append("</thead>");

            //sb.Append("<tbody>");
            int y;
            int os = 30;

            for (y = 0; y < dtfilter.Rows.Count; y++)
            {
                // DataView dvdetails = new DataView(dt, "StudentCode= " + Convert.ToString(dtfiler.Rows[y][0]), " ", DataViewRowState.CurrentRows);
                //DataView dvdetails = new DataView(dt, "StudentCode= " + Convert.ToString(dtfilter.Rows[y]["StudentCode"]), "", DataViewRowState.CurrentRows);
                DataView dvdetails = new DataView(dt, "Applicant_type= " + Convert.ToString(dtfilter.Rows[y]["Applicant_type"]), "", DataViewRowState.CurrentRows);
                //Applicant_type
                DataTable dtnew = dvdetails.ToTable();
                if (y >= os)
                {
                    if (y == os)
                    {
                        sb.Append("<div style='font-size:8.0pt; font-family:Book Antiqua; border: solid 1px;'>");
                        //   sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:30.0pt; font-family:Lucida Fax; width:100%;'>");
                        //   sb.Append("<tr>");
                        //   sb.Append("<td rowspan='3' style='text-align:left; width:15%; display: table-header-group;' >");
                        //   sb.Append("<img style='width:160px;height:115px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                        //   sb.Append("<td style='font-family:Lucida Fax; font-size:14pt; text-align:center;'>" + name + "</td>");
                        //   sb.Append("<td rowspan='3' style='text-align:left; width:15%;' ></td>");
                        //   sb.Append("</tr>");
                        //   sb.Append("<tr><td style='font-family:Lucida Fax; font-size:10pt; text-align:center;'  >" + address + "</td></tr>");
                        //   sb.Append("<tr><td style='font-family:Lucida Fax; font-size:12pt; text-align:center;' >&nbsp;</td></tr>");
                        //   sb.Append("<br/>");
                        //   sb.Append("</table>");
                        sb.Append("<center><font size='5px';family='Book Antiqua'>STUDENTS LIST:-" + AcadmicYear + "</font></center>");
                        sb.Append("<div>");

                        sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:11.0pt; font-family:Book Antiqua; width:100%;'>");

                        os = os + 35;
                        sb.Append("<tr>");
                        sb.Append("<td style=' width:8%' class='rightborder'><b>Sr No.</b></td>");
                        sb.Append("<td style=' width:10%' class='rightborder' ><b>Student Code</b></td>");
                        sb.Append("<td style=' width:40%' class='rightborder'><b>Name</b></td>");
                        sb.Append("<td style=' width:15%' class='rightborder'><b>Section</b></td>");
                        sb.Append("<td style=' width:5%'  class='rightborder'><b>Class</b></td>");
                        sb.Append("<td style=' width:8%' class='rightborder' ><b>Division</b></td>");
                        sb.Append("<td style=' width:15%' class='rightborder'><b>Admission Date</b></td>");
                        // sb.Append("<td style=' width:15%' class='rightborder'><b>Res Address</b></td>");
                        sb.Append("</tr>");

                        sb.Append("<tr>");
                        sb.Append("<td style=' width:8%;text-align:center;' class='righttopborder'>" + (y + 1) + "</td>");
                        sb.Append("<td style=' width:10%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Applicant_type"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:40%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["name"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:15%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Batch_Code"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:5%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Class_Name"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:8%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Division"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:10%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["CreatedOn"]).ToUpper() + "</td>");
                        //sb.Append("<td style=' width:5%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["GR_No"]).ToUpper() + "</td>");
                        //sb.Append("<td style=' width:15%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Uid"]).ToUpper() + "</td>");
                        //sb.Append("<td style=' width:15%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["ContactNo"]).ToUpper() + "</td>");
                        // sb.Append("<td style=' width:15%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Res_Address"]).ToUpper() + "</td>");
                        sb.Append("</tr>");
                    }
                    if ((y + 1) == dtfilter.Rows.Count)
                    {
                        sb.Append("<td style=' width:8%;text-align:center;' class='righttopborder'>" + (y + 1) + "</td>");
                        sb.Append("<td style=' width:10%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Applicant_type"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:40%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["name"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:15%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Batch_Code"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:5%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Class_Name"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:8%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Division"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:10%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["CreatedOn"]).ToUpper() + "</td>");
                        // sb.Append("<td style=' width:15%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Res_Address"]).ToUpper() + "</td>");
                        sb.Append("</tr>");
                    }
                }
                else
                {
                    sb.Append("<td style=' width:8%;text-align:center;' class='righttopborder'>" + (y + 1) + "</td>");
                    sb.Append("<td style=' width:10%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Applicant_type"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:40%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["name"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:15%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Batch_Code"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:5%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Class_Name"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:8%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Division"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:10%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["CreatedOn"]).ToUpper() + "</td>");
                    // sb.Append("<td style=' width:15%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Res_Address"]).ToUpper() + "</td>");
                    sb.Append("</tr>");
                    if (os - (y + 1) == 0)
                    {
                        sb.Append("</table>");
                        sb.Append("</div>");
                        sb.Append("</div>");
                        sb.Append("<p style='page-break-after:always'></p>");
                    }
                }
            }
            //sb.Append("</tbody>");
            if (os - (y + 1) != 0)
            {
                sb.Append("</table>");
                sb.Append("</div>");
                sb.Append("</div>");
            }
            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false))
            {
                sw.WriteLine(sb);
                sw.Close();
                sb = null;
            }
        }
        catch (Exception m)
        {

        }
        return FileName + ".html";
    }


    //*** Today Admission End******
    #endregion Admission

    #region Birthday


    [WebMethod]
    public static List<BusinessEntities> Birthday()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        // BusinessEntities business = new BusinessEntities();
        OperationClass op = new OperationClass();

        try
        {
            string condition = "", orderClause = "";
            DataTable dta = new DataTable();
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();
            //string date = startdate + "-" + enddate;
            //HttpContext.Current.Session["date"] = date;
            //            string sql = string.Format(@"select Student_Code,   a.Name+' '+ a.SurName name
            //,CONVERT(VARCHAR(101), a.Birth_date, 103) AS Birthdate,a.Self_Moblie_Number,b.Class_name+'/'+Division as class
            //from tblstudentmaster a , tbladmissionfeemaster b
            //where 
            //datepart(month, Birth_date) = datepart(month, getdate()) 
            //and datepart(day, Birth_date) = datepart(day, getdate()) 
            //and a.Acadmic_year=b.Acadmic_Year and b.Applicant_type!='NEW' and a.Student_Code=b.Applicant_type and a.Form_Number=b.Form_Number ",
            //               Convert.ToInt32(HttpContext.Current.Session["Year"])
            //               );



            string sql = string.Format(@" select Student_Code,   a.Name+' '+ a.SurName name
,CONVERT(VARCHAR(101), a.Birth_date, 103) AS Birthdate,a.Self_Moblie_Number,b.Class_name+'/'+b.Division as class
FROM tblstudentmaster a,tbladmissionfeemaster b,tblclassmaster c,tblbatchmaster d 
where lower(b.applicant_type)!= 'new' and a.student_code=b.applicant_type and 
b.Acadmic_Year=c.Acadmic_Year and b.class_name=d.batch_for and b.class_name=c.class_name and isnull(b.iscancelled,0)=0 and
c.Acadmic_year=d.Acadmic_Year and b.Division=c.division 
and b.acadmic_year={0}   and
datepart(month, Birth_date) = datepart(month, getdate())  
and datepart(day, Birth_date) = datepart(day, getdate()) 
order by birth_Date ", Convert.ToInt32(HttpContext.Current.Session["Year"])
              );

            System.Data.DataTable dt = op.GetTable4Command(sql);
            HttpContext.Current.Session["dt"] = dt;

            CreateBirthdayHtml(dt, "Birthday");
        }
        catch (Exception ex)
        {

        }
        return ilist;

    }

    public static string CreateBirthdayHtml(DataTable dt, string FileName)
    {
        Int32 i = 0;
        OperationClass operation = new OperationClass();
        try
        {
            string dataLogo = "";
            string path = HttpContext.Current.Server.MapPath("../Images/Picture3.png");


            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));
            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + FileName + ".html"));
            if (ff.Exists)
                ff.Delete();


            string schoolName = string.Format(@"select companyname from tblcompanymaster where isselected=1");
            string name = operation.ExecuteScalar4Command(schoolName);
            string schoolAddress = string.Format(@"select address from tblcompanymaster where isselected=1");
            string AcadmicYear = operation.ExecuteScalar4Command(string.Format(@"select acadmicyear from tblcompanymaster where Companycode={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            string address = operation.ExecuteScalar4Command(schoolAddress);
            StringBuilder sb = new StringBuilder();
            DataTable dtGetWorkingDay = new DataTable();

            DataView dvV = new DataView(dt);
            //DataTable dtfilter = dvV.ToTable(true, "StudentCode", "Name", "Roll_No");
            DataTable dtfilter = dvV.ToTable(true, "Student_Code", "name", "Birthdate", "Self_Moblie_Number");

            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<head>");
            sb.Append("<style type='text/css'>  .outertabletoptd  { text-align: center; border: solid 1px; border-color:#000000; border-left:0; } ");
            sb.Append(" .signborder { border:solid 1px; text-align: center; border-bottom:0; border-right:0;}");
            sb.Append(" .rightborder  { border-right:solid 1px; text-align: center; }");
            sb.Append(" .bottomborder  { border-bottom:solid 1px; text-align: center; }");
            sb.Append(" .bottomtopborder  { border-bottom:solid 1px; border-top:solid 1px; text-align: center; }");
            sb.Append(" .righttopborder  { border-top:solid 1px; border-right:solid 1px; text-align: center; }");
            sb.Append(" .startborder  { border-top:solid 1px; border-right:0; text-align: center; border-left: }");
            sb.Append(" .topborder  { border-top:solid 1px; text-align: center; }");
            sb.Append(" .leftborder  { border-left:solid 1px; text-align: center; }");
            sb.Append(" .lefttopborder  { border-left:solid 1px; border-top:solid 1px; text-align: center; }");
            sb.Append(" .leftbottomborder  { border-left:solid 1px; border-bottom:solid 1px;  text-align: center; }");
            sb.Append(" .leftbottomtopborder  { border-left:solid 1px; border-bottom:solid 1px; border-top:solid 1px;  text-align: center; }");
            sb.Append(" .leftbottomrightborder  { border-left:solid 1px;border-right:solid 1px;border-top:solid 1px;  text-align: center; }");
            sb.Append(" .zerorightborder  { border:solid 1px; }");
            sb.Append("div { border-top:solid 1px; border-bottom:solid 1px;  }");

            sb.Append("</style>");
            sb.Append("</head>");
            sb.Append("<div style='font-size:8.0pt; font-family:Book Antiqua; border: solid 1px;'>");
            sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:30.0pt; font-family:Book Antiqua; width:100%;'>");
            sb.Append("<tr>");
            sb.Append("<td rowspan='3' style='text-align:left; width:15%; display: table-header-group;' >&emsp;");

            sb.Append("<td rowspan='3' colspan='2'><table>");
            sb.Append("<tr>");
            sb.Append("<td style='font-family:Book Antiqua; font-size:14pt; text-align:center; color:blue;'>" + name + "</td>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td style='font-family:Book Antiqua; font-size:10pt; text-align:center;'>" + address + "</td>");
            sb.Append("</tr></table></td>");
            sb.Append("</tr>");

            sb.Append("<br/>");
            sb.Append("</table>");
            //sb.Append("<center><font size='5px';family='Book Antiqua'>Birthday Students:-" + AcadmicYear + "</font></center>");
            sb.Append("<center><font size='4px';family='Book Antiqua'>Birthday Students</font></center>");
            sb.Append("<div>");
            sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:11.0pt; font-family:Book Antiqua; width:100%;'>");
            sb.Append("<tr>");
            sb.Append("<td style=' width:8%' class='rightborder'><b>Sr No.</b></td>");
            // sb.Append("<td style=' width:10%' class='rightborder' ><b>Student Code</b></td>");
            sb.Append("<td style=' width:40%' class='rightborder'><b>Student Name</b></td>");
            sb.Append("<td style=' width:40%' class='rightborder'><b>Class/Div</b></td>");
            sb.Append("<td style=' width:15%' class='rightborder'><b>Birth Date</b></td>");
            sb.Append("<td style=' width:5%'  class='rightborder'><b>Contact No.</b></td>");

            sb.Append("</tr>");

            int y;
            int os = 30;

            for (y = 0; y < dtfilter.Rows.Count; y++)
            {
                DataView dvdetails = new DataView(dt, "Student_Code= " + Convert.ToString(dtfilter.Rows[y]["Student_Code"]), "", DataViewRowState.CurrentRows);
                //Applicant_type
                DataTable dtnew = dvdetails.ToTable();
                if (y >= os)
                {
                }
                else
                {
                    sb.Append("<td style=' width:8%;text-align:center;' class='righttopborder'>" + (y + 1) + "</td>");
                    //  sb.Append("<td style=' width:10%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Student_Code"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:40%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["name"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:40%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["class"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:15%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Birthdate"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:5%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Self_Moblie_Number"]).ToUpper() + "</td>");

                    sb.Append("</tr>");
                    if (os - (y + 1) == 0)
                    {
                        sb.Append("</table>");
                        sb.Append("</div>");
                        sb.Append("</div>");
                        sb.Append("<p style='page-break-after:always'></p>");
                    }
                }
            }
            //sb.Append("</tbody>");
            if (os - (y + 1) != 0)
            {
                sb.Append("</table>");
                sb.Append("</div>");
                sb.Append("</div>");
            }

            sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:11.0pt; font-family:Book Antiqua; width:100%;'>");
            sb.Append("<tr>");
            sb.Append("<td style=' width:5%'  class='rightborder'><a href='http://demo.edusofterp.co.in/Reports/BirthdayRegister.aspx' target='_blank'><b>SEND SMS<b></a></td>");

            // onclick="window.location='../Home/HomeDashboard'"
            sb.Append("</tr>");
            sb.Append("</table>");

            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false))
            {
                sw.WriteLine(sb);
                sw.Close();
                sb = null;
            }
        }
        catch (Exception m)
        {

        }
        return FileName + ".html";
    }

    #endregion Birthday


    #region Bonafied
    //*** bonastart ******

    [WebMethod]
    public static List<BusinessEntities> getlistForbonafied()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        // BusinessEntities business = new BusinessEntities();
        OperationClass op = new OperationClass();

        try
        {
            string condition = "", orderClause = "";
            DataTable dta = new DataTable();
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();

            string sql = string.Format(@"select studentCode,Name,Batch_id asBatch_Code,class_name,Division,convert(varchar,created_on,103) CreatedOn
 from tblbonafieddetails
where Isissued=0 and acadmic_year={0} and
datepart(month, created_on) = datepart(month, getdate()) 
and datepart(day, created_on) = datepart(day, getdate())  ",
               Convert.ToInt32(HttpContext.Current.Session["Year"])
               );

            System.Data.DataTable dt = op.GetTable4Command(sql);
            HttpContext.Current.Session["dt"] = dt;

            createBonafiedfile(dt, "BonaReport1");

        }
        catch (Exception ex)
        {

        }
        return ilist;

    }

    public static string createBonafiedfile(DataTable dt, string FileName)
    {
        Int32 i = 0;
        OperationClass operation = new OperationClass();
        try
        {
            string dataLogo = "";
            string path = HttpContext.Current.Server.MapPath("../Images/Picture3.png");
            string schoolName = string.Format(@"select companyname from tblcompanymaster where isselected=1");
            string name = operation.ExecuteScalar4Command(schoolName);
            string schoolAddress = string.Format(@"select address from tblcompanymaster where isselected=1");
            string AcadmicYear = operation.ExecuteScalar4Command(string.Format(@"select acadmicyear from tblcompanymaster where Companycode={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            string address = operation.ExecuteScalar4Command(schoolAddress);
            StringBuilder sb = new StringBuilder();
            DataTable dtGetWorkingDay = new DataTable();

            DataView dvV = new DataView(dt);

            DataTable dtfilter = dvV.ToTable(true, "studentCode", "Name", "Batch_code", "class_name", "Division", "CreatedOn");

            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<head>");
            sb.Append("<style type='text/css'>  .outertabletoptd  { text-align: center; border: solid 1px; border-color:#000000; border-left:0; } ");
            sb.Append(" .signborder { border:solid 1px; text-align: center; border-bottom:0; border-right:0;}");
            sb.Append(" .rightborder  { border-right:solid 1px; text-align: center; }");
            sb.Append(" .bottomborder  { border-bottom:solid 1px; text-align: center; }");
            sb.Append(" .bottomtopborder  { border-bottom:solid 1px; border-top:solid 1px; text-align: center; }");
            sb.Append(" .righttopborder  { border-top:solid 1px; border-right:solid 1px; text-align: center; }");
            sb.Append(" .startborder  { border-top:solid 1px; border-right:0; text-align: center; border-left: }");
            sb.Append(" .topborder  { border-top:solid 1px; text-align: center; }");
            sb.Append(" .leftborder  { border-left:solid 1px; text-align: center; }");
            sb.Append(" .lefttopborder  { border-left:solid 1px; border-top:solid 1px; text-align: center; }");
            sb.Append(" .leftbottomborder  { border-left:solid 1px; border-bottom:solid 1px;  text-align: center; }");
            sb.Append(" .leftbottomtopborder  { border-left:solid 1px; border-bottom:solid 1px; border-top:solid 1px;  text-align: center; }");
            sb.Append(" .leftbottomrightborder  { border-left:solid 1px;border-right:solid 1px;border-top:solid 1px;  text-align: center; }");
            sb.Append(" .zerorightborder  { border:solid 1px; }");
            sb.Append("div { border-top:solid 1px; border-bottom:solid 1px;  }");

            sb.Append("</style>");
            sb.Append("</head>");
            sb.Append("<div style='font-size:8.0pt; font-family:Book Antiqua; border: solid 1px;'>");
            sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:30.0pt; font-family:Book Antiqua; width:100%;'>");
            sb.Append("<tr>");
            sb.Append("<td rowspan='3' style='text-align:left; width:15%; display: table-header-group;' >&emsp;");

            sb.Append("<td rowspan='3' colspan='2'><table>");
            sb.Append("<tr>");
            sb.Append("<td style='font-family:Book Antiqua; font-size:14pt; text-align:center; color:blue;'>" + name + "</td>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td style='font-family:Book Antiqua; font-size:10pt; text-align:center;'>" + address + "</td>");
            sb.Append("</tr></table></td>");
            sb.Append("</tr>");

            sb.Append("<br/>");
            sb.Append("</table>");
            //sb.Append("<center><font size='5px';family='Book Antiqua'>BONAFIED Report:-" + AcadmicYear + "</font></center>");
            sb.Append("<center><font size='4px';family='Book Antiqua'>Bonafied Report</font></center>");
            sb.Append("<div>");
            sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:11.0pt; font-family:Book Antiqua; width:100%;'>");
            sb.Append("<tr>");
            sb.Append("<td style=' width:8%' class='rightborder'><b>Sr No.</b></td>");
            sb.Append("<td style=' width:8%' class='rightborder'><b>Date</b></td>");
            sb.Append("<td style=' width:40%' class='rightborder'><b>Student Name</b></td>");
            sb.Append("<td style=' width:8%' class='rightborder' ><b>Class/Division</b></td>");
            sb.Append("<td style=' width:10%' class='rightborder' ><b>Student Code</b></td>");
            sb.Append("<td style=' width:15%' class='rightborder'><b>Reason</b></td>");


            sb.Append("</tr>");

            int y;
            int os = 30;

            for (y = 0; y < dtfilter.Rows.Count; y++)
            {

                DataView dvdetails = new DataView(dt, "studentCode= " + Convert.ToString(dtfilter.Rows[y]["studentCode"]), "", DataViewRowState.CurrentRows);
                //Applicant_type
                DataTable dtnew = dvdetails.ToTable();
                if (y >= os)
                {
                }
                else
                {
                    sb.Append("<td style=' width:8%;text-align:center;' class='righttopborder'>" + (y + 1) + "</td>");
                    sb.Append("<td style=' width:10%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["CreatedOn"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:40%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Name"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:5%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["class_name"]).ToUpper() + "/" + Convert.ToString(dtnew.Rows[0]["Division"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:10%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["studentCode"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:15%;text-align:left;' class='righttopborder'>-</td>");


                    sb.Append("</tr>");
                    if (os - (y + 1) == 0)
                    {
                        sb.Append("</table>");
                        sb.Append("</div>");
                        sb.Append("</div>");
                        sb.Append("<p style='page-break-after:always'></p>");
                    }
                }
            }
            //sb.Append("</tbody>");
            if (os - (y + 1) != 0)
            {
                sb.Append("</table>");
                sb.Append("</div>");
                sb.Append("</div>");
            }

            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));
            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + FileName + ".html"));
            if (ff.Exists)
                ff.Delete();
            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false))
            {
                sw.WriteLine(sb);
                sw.Close();
                sb = null;
            }
        }
        catch (Exception m)
        {

        }
        return FileName + ".html";
    }


    //*** bona end ******

    #endregion Bonafied

    #region StaffBirthday


    [WebMethod]
    public static List<BusinessEntities> staffBirthday()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        // BusinessEntities business = new BusinessEntities();
        OperationClass op = new OperationClass();

        try
        {
            string condition = "", orderClause = "";
            DataTable dta = new DataTable();
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();
            //string date = startdate + "-" + enddate;
            //HttpContext.Current.Session["date"] = date;
            string sql = string.Format(@"select Staff_ID, Name,CONVERT(VARCHAR(101), DOB, 103) AS Birthdate,ContactNo,Designation from tbl_HRStaffnew
where acadmic_year={0} and 
datepart(month, dob) = datepart(month, getdate()) 
and datepart(day, dob) = datepart(day, getdate())",
               Convert.ToInt32(HttpContext.Current.Session["Year"])
               );

            System.Data.DataTable dt = op.GetTable4Command(sql);
            HttpContext.Current.Session["dt"] = dt;

            CreateStaffBirthdayHtml(dt, "SaffBirthday");
        }
        catch (Exception ex)
        {

        }
        return ilist;

    }

    public static string CreateStaffBirthdayHtml(DataTable dt, string FileName)
    {
        Int32 i = 0;
        OperationClass operation = new OperationClass();
        try
        {
            string dataLogo = "";
            string path = HttpContext.Current.Server.MapPath("../Images/Picture3.png");


            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));
            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + FileName + ".html"));
            if (ff.Exists)
                ff.Delete();


            string schoolName = string.Format(@"select companyname from tblcompanymaster where isselected=1");
            string name = operation.ExecuteScalar4Command(schoolName);
            string schoolAddress = string.Format(@"select address from tblcompanymaster where isselected=1");
            string AcadmicYear = operation.ExecuteScalar4Command(string.Format(@"select acadmicyear from tblcompanymaster where Companycode={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            string address = operation.ExecuteScalar4Command(schoolAddress);
            StringBuilder sb = new StringBuilder();
            DataTable dtGetWorkingDay = new DataTable();

            DataView dvV = new DataView(dt);
            //DataTable dtfilter = dvV.ToTable(true, "StudentCode", "Name", "Roll_No");
            DataTable dtfilter = dvV.ToTable(true, "Staff_ID", "Name", "Birthdate", "ContactNo", "Designation");

            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<head>");
            sb.Append("<style type='text/css'>  .outertabletoptd  { text-align: center; border: solid 1px; border-color:#000000; border-left:0; } ");
            sb.Append(" .signborder { border:solid 1px; text-align: center; border-bottom:0; border-right:0;}");
            sb.Append(" .rightborder  { border-right:solid 1px; text-align: center; }");
            sb.Append(" .bottomborder  { border-bottom:solid 1px; text-align: center; }");
            sb.Append(" .bottomtopborder  { border-bottom:solid 1px; border-top:solid 1px; text-align: center; }");
            sb.Append(" .righttopborder  { border-top:solid 1px; border-right:solid 1px; text-align: center; }");
            sb.Append(" .startborder  { border-top:solid 1px; border-right:0; text-align: center; border-left: }");
            sb.Append(" .topborder  { border-top:solid 1px; text-align: center; }");
            sb.Append(" .leftborder  { border-left:solid 1px; text-align: center; }");
            sb.Append(" .lefttopborder  { border-left:solid 1px; border-top:solid 1px; text-align: center; }");
            sb.Append(" .leftbottomborder  { border-left:solid 1px; border-bottom:solid 1px;  text-align: center; }");
            sb.Append(" .leftbottomtopborder  { border-left:solid 1px; border-bottom:solid 1px; border-top:solid 1px;  text-align: center; }");
            sb.Append(" .leftbottomrightborder  { border-left:solid 1px;border-right:solid 1px;border-top:solid 1px;  text-align: center; }");
            sb.Append(" .zerorightborder  { border:solid 1px; }");
            sb.Append("div { border-top:solid 1px; border-bottom:solid 1px;  }");
            //sb.Append("table , tr, td, thead, tbody {page-break-inside: avoid !important;}");
            //sb.Append("thead, tbody {page-break-inside: avoid; page-break-before: always;}");
            sb.Append("</style>");
            sb.Append("</head>");
            sb.Append("<div style='font-size:8.0pt; font-family:Book Antiqua; border: solid 1px;'>");
            sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:30.0pt; font-family:Book Antiqua; width:100%;'>");
            sb.Append("<tr>");
            sb.Append("<td rowspan='3' style='text-align:left; width:15%; display: table-header-group;' >&emsp;");
            sb.Append("<td rowspan='3' colspan='2'><table>");
            sb.Append("<tr>");
            sb.Append("<td style='font-family:Book Antiqua; font-size:14pt; text-align:center; color:blue;'>" + name + "</td>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td style='font-family:Book Antiqua; font-size:10pt; text-align:center;'>" + address + "</td>");
            sb.Append("</tr></table></td>");
            sb.Append("</tr>");

            sb.Append("<br/>");
            sb.Append("</table>");
            //sb.Append("<center><font size='5px';family='Book Antiqua'>Staff Birthday Students:-" + AcadmicYear + "</font></center>");
            sb.Append("<center><font size='4px';family='Book Antiqua'>Staff Birthday Students</font></center>");
            sb.Append("<div>");
            sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:11.0pt; font-family:Book Antiqua; width:100%;'>");
            sb.Append("<tr>");
            sb.Append("<td style=' width:8%' class='rightborder'><b>Sr No.</b></td>");
            //   sb.Append("<td style=' width:10%' class='rightborder' ><b>Staff ID</b></td>");
            sb.Append("<td style=' width:40%' class='rightborder'><b>Name</b></td>");
            sb.Append("<td style=' width:40%' class='rightborder'><b>Designation</b></td>");
            sb.Append("<td style=' width:15%' class='rightborder'><b>Birth Date</b></td>");
            sb.Append("<td style=' width:5%'  class='rightborder'><b>Contact No.</b></td>");

            sb.Append("</tr>");

            int y;
            int os = 30;

            for (y = 0; y < dtfilter.Rows.Count; y++)
            {
                DataView dvdetails = new DataView(dt, "Staff_ID= " + Convert.ToString(dtfilter.Rows[y]["Staff_ID"]), "", DataViewRowState.CurrentRows);
                //Applicant_type
                DataTable dtnew = dvdetails.ToTable();
                if (y >= os)
                {

                }
                else
                {
                    sb.Append("<td style=' width:8%;text-align:center;' class='righttopborder'>" + (y + 1) + "</td>");
                    //   sb.Append("<td style=' width:10%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Staff_ID"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:40%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Name"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:40%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Designation"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:15%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Birthdate"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:5%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["ContactNo"]).ToUpper() + "</td>");

                    sb.Append("</tr>");
                    if (os - (y + 1) == 0)
                    {
                        sb.Append("</table>");
                        sb.Append("</div>");
                        sb.Append("</div>");
                        sb.Append("<p style='page-break-after:always'></p>");
                    }
                }
            }
            //sb.Append("</tbody>");
            if (os - (y + 1) != 0)
            {
                sb.Append("</table>");
                sb.Append("</div>");
                sb.Append("</div>");
            }
            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false))
            {
                sw.WriteLine(sb);
                sw.Close();
                sb = null;
            }
        }
        catch (Exception m)
        {

        }
        return FileName + ".html";
    }

    #endregion StaffBirthday



    [WebMethod]
    public static List<BusinessEntities> getlistForbonafied1()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        // BusinessEntities business = new BusinessEntities();
        OperationClass op = new OperationClass();

        try
        {
            string condition = "", orderClause = "";
            DataTable dta = new DataTable();
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();
            //string date = startdate + "-" + enddate;
            //HttpContext.Current.Session["date"] = date;
            string sql = string.Format(@"select  count(studentCode) as BonaCount from tblbonafieddetails 
where Isissued=0 and acadmic_year={0} and
datepart(month, created_on) = datepart(month, getdate()) 
and datepart(day, created_on) = datepart(day, getdate())  ",
               Convert.ToInt32(HttpContext.Current.Session["Year"])
               );

            System.Data.DataTable dt = op.GetTable4Command(sql);
            HttpContext.Current.Session["dt"] = dt;
            foreach (DataRow rows in dt.Rows)
            {
                BusinessEntities business = new BusinessEntities();
                business.Amount = Convert.ToInt32(rows["BonaCount"]);

                ilist.Add(business);

            }
            //  createLCfile(dt, "LCReport");
            //CreateStudentListinHtml11(dt, "Admission");
        }
        catch (Exception ex)
        {

        }
        return ilist;

    }
    [WebMethod]
    public static List<BusinessEntities> getlistForHomepage1()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        // BusinessEntities business = new BusinessEntities();
        OperationClass op = new OperationClass();

        try
        {
            string condition = "", orderClause = "";
            DataTable dta = new DataTable();
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();
            //string date = startdate + "-" + enddate;
            //HttpContext.Current.Session["date"] = date;
            string sql = string.Format(@"select  count(studentCode) as LCCount from tblleavingcertificatedetails 
where Isissued=0 and acadmic_year={0} and
datepart(month, created_on) = datepart(month, getdate()) 
and datepart(day, created_on) = datepart(day, getdate())  ",
               Convert.ToInt32(HttpContext.Current.Session["Year"])
               );

            System.Data.DataTable dt = op.GetTable4Command(sql);
            HttpContext.Current.Session["dt"] = dt;
            foreach (DataRow rows in dt.Rows)
            {
                BusinessEntities business = new BusinessEntities();
                business.ID = Convert.ToInt32(rows["LCCount"]);

                ilist.Add(business);

            }
            //  createLCfile(dt, "LCReport");
            //CreateStudentListinHtml11(dt, "Admission");
        }
        catch (Exception ex)
        {

        }
        return ilist;

    }
    [WebMethod]
    public static List<BusinessEntities> Todayadmission1()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        // BusinessEntities business = new BusinessEntities();
        OperationClass op = new OperationClass();

        try
        {
            string condition = "", orderClause = "";
            DataTable dta = new DataTable();
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();
            //string date = startdate + "-" + enddate;
            //HttpContext.Current.Session["date"] = date;
            string sql = string.Format(@"select  count(Applicant_type) as addmission from tbladmissionfeemaster 
where  acadmic_year={0} and  applicant_type!='NEW' and
datepart(month, Admission_Date) = datepart(month, getdate()) 
and datepart(day, Admission_Date) = datepart(day, getdate())  
AND datepart(year, Admission_Date) = datepart(year, getdate())",
               Convert.ToInt32(HttpContext.Current.Session["Year"])
               );

            System.Data.DataTable dt = op.GetTable4Command(sql);
            HttpContext.Current.Session["dt"] = dt;
            foreach (DataRow rows in dt.Rows)
            {
                BusinessEntities business = new BusinessEntities();
                business.Alternateno = Convert.ToInt32(rows["addmission"]);

                ilist.Add(business);

            }
            //  createLCfile(dt, "LCReport");
            //CreateStudentListinHtml11(dt, "Admission");
        }
        catch (Exception ex)
        {

        }
        return ilist;

    }
    [WebMethod]
    public static List<BusinessEntities> TodaysStudentBirthday()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();        
        OperationClass op = new OperationClass();

        try
        {            
            DataTable dta = new DataTable();                      
            string sql = string.Format(@"
select FORMAT((GETDATE()), 'dd MMMM yyyy')  AS Date,birthdaycount from (
select  count(Student_Code) birthdaycount
FROM tblstudentmaster a,tbladmissionfeemaster b
where lower(b.applicant_type)!= 'new' and a.student_code=b.applicant_type and isnull(b.iscancelled,0)=0 
and b.acadmic_year={0} 
and datepart(month, Birth_date) = datepart(month, getdate())  
and datepart(day, Birth_date) = datepart(day, getdate()) 
)as aru ",
                Convert.ToInt32(HttpContext.Current.Session["Year"]));

            System.Data.DataTable dt = op.GetTable4Command(sql);
            HttpContext.Current.Session["dt"] = dt;
            foreach (DataRow rows in dt.Rows)
            {
                BusinessEntities business = new BusinessEntities();
                business.BookSetNo = Convert.ToInt32(rows["birthdaycount"]);
                business.Date = Convert.ToString(rows["Date"]);
                if (Convert.ToInt32(rows["birthdaycount"]) == 0)
                {
                    business.BookSetNo = 0;
                }
                ilist.Add(business);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;

    }
    [WebMethod]
    public static List<BusinessEntities> TodaysStaffBirthday()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();        
        OperationClass op = new OperationClass();

        try
        {            
            DataTable dta = new DataTable();            
            string sql = string.Format(@"select count(Staff_ID) staffbirthdaycount,FORMAT((GETDATE()), 'dd MMMM yyyy')  AS Date
from tbl_HRStaffnew where  acadmic_year={0}
and datepart(month, dob) = datepart(month, getdate()) 
and datepart(day, dob) = datepart(day, getdate())
", Convert.ToInt32(HttpContext.Current.Session["Year"])
               );
            System.Data.DataTable dt = op.GetTable4Command(sql);
            HttpContext.Current.Session["dt"] = dt;
            foreach (DataRow rows in dt.Rows)
            {
                BusinessEntities business = new BusinessEntities();
                business.BookSetNo = Convert.ToInt32(rows["staffbirthdaycount"]);
                business.Date = Convert.ToString(rows["Date"]);
                if (Convert.ToInt32(rows["staffbirthdaycount"]) == 0)
                {
                    business.BookSetNo = 0;
                }
                ilist.Add(business);
            }
        }
        catch (Exception ex)
        {

        }
        return ilist;

    }
    [WebMethod]
    public static List<BusinessEntities> TodaysStudentsTransportReg()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass op = new OperationClass();

        try
        {
            DataTable dta = new DataTable();
            string sql = string.Format(@"select isnull(sum(TotalStudent),0)TotalStudent,isnull(sum(MaleCount),0)MaleCount ,isnull(sum(FeMaleCount),0)FeMaleCount,    FORMAT(GETDATE(), 'dd MMMM yyyy') AS Date from (SELECT 
    COUNT(Applicant_type) AS TotalStudent,
    SUM(CASE WHEN Gender = 'Male' THEN 1 ELSE 0 END) AS MaleCount,
    SUM(CASE WHEN Gender = 'Female' THEN 1 ELSE 0 END) AS FeMaleCount

FROM 
    tblStudentRegisterforBus AS a
LEFT JOIN 
    tblstudentmaster ON a.applicant_type = tblstudentmaster.Student_code
WHERE 
    a.acadmic_year = {0}
    AND (ISNULL(a.IsCanceled, 0) = 0 OR a.IsCanceled IS NULL)--and CONVERT(VARCHAR, a.created_on, 101) = CONVERT(VARCHAR,GETDATE(),101)
GROUP BY 
    Gender)as a
", Convert.ToInt32(HttpContext.Current.Session["Year"])
               );
            System.Data.DataTable dt = op.GetTable4Command(sql);
            HttpContext.Current.Session["dt"] = dt;
            foreach (DataRow rows in dt.Rows)
            {
                BusinessEntities business = new BusinessEntities();
                business.BookSetNo = Convert.ToInt32(rows["TotalStudent"]);
                business.Date = Convert.ToString(rows["Date"]);
                business.Gender = Convert.ToString(rows["MaleCount"]);
                business.grades = Convert.ToString(rows["FeMaleCount"]);
                if (Convert.ToInt32(rows["TotalStudent"]) == 0)
                {
                    business.BookSetNo = 0;
                    business.Gender = "0";
                    business.grades = "0";
                }
                ilist.Add(business);
            }
        }
        catch (Exception ex)
        {

        }
        return ilist;

    }
    [WebMethod]
    public static List<BusinessEntities> TodaysStudentsHostelReg()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass op = new OperationClass();

        try
        {
            DataTable dta = new DataTable();
            string sql = string.Format(@"select isnull(sum(TotalStudent),0)TotalStudent,isnull(sum(MaleCount),0)MaleCount ,isnull(sum(FeMaleCount),0)FeMaleCount,   
FORMAT(GETDATE(), 'dd MMMM yyyy') AS Date from (
select COUNT( a.StudentCode) AS TotalStudent,SUM(CASE WHEN c.Gender = 'Male' THEN 1 ELSE 0 END) AS MaleCount,
    SUM(CASE WHEN c.Gender = 'Female' THEN 1 ELSE 0 END) AS FeMaleCount
 from  tblhostelregistration a left join tblstudentmaster c on a.StudentCode=c.Student_Code
where  a.Acadmic_Year={0}
--and CONVERT(VARCHAR, a.created_on, 101) = CONVERT(VARCHAR,GETDATE(),101)
)as ar
", Convert.ToInt32(HttpContext.Current.Session["Year"])
               );
            System.Data.DataTable dt = op.GetTable4Command(sql);
            HttpContext.Current.Session["dt"] = dt;
            foreach (DataRow rows in dt.Rows)
            {
                BusinessEntities business = new BusinessEntities();
                business.BookSetNo = Convert.ToInt32(rows["TotalStudent"]);
                business.Date = Convert.ToString(rows["Date"]);
                business.Gender = Convert.ToString(rows["MaleCount"]);
                business.grades = Convert.ToString(rows["FeMaleCount"]);
                if (Convert.ToInt32(rows["TotalStudent"]) == 0)
                {
                    business.BookSetNo = 0;
                    business.Gender = "0";
                    business.grades = "0";
                }
                ilist.Add(business);
            }
        }
        catch (Exception ex)
        {

        }
        return ilist;

    }
    [WebMethod]
    public static List<BusinessEntities> TodaysStudentsDayBoardingReg()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass op = new OperationClass();

        try
        {
            DataTable dta = new DataTable();
            string sql = string.Format(@"select isnull(sum(TotalStudent),0)TotalStudent,isnull(sum(MaleCount),0)MaleCount ,isnull(sum(FeMaleCount),0)FeMaleCount,   
FORMAT(GETDATE(), 'dd MMMM yyyy') AS Date from (
select COUNT( a.applicant_type) AS TotalStudent,SUM(CASE WHEN c.Gender = 'Male' THEN 1 ELSE 0 END) AS MaleCount,
    SUM(CASE WHEN c.Gender = 'Female' THEN 1 ELSE 0 END) AS FeMaleCount
 from  tblStudentRegisterforDance a left join tblstudentmaster c on a.applicant_type=c.Student_Code
where  a.Acadmic_Year={0}
--and CONVERT(VARCHAR, a.created_on, 101) = CONVERT(VARCHAR,GETDATE(),101)
)as aru
", Convert.ToInt32(HttpContext.Current.Session["Year"])
               );
            System.Data.DataTable dt = op.GetTable4Command(sql);
            HttpContext.Current.Session["dt"] = dt;
            foreach (DataRow rows in dt.Rows)
            {
                BusinessEntities business = new BusinessEntities();
                business.BookSetNo = Convert.ToInt32(rows["TotalStudent"]);
                business.Date = Convert.ToString(rows["Date"]);
                business.Gender = Convert.ToString(rows["MaleCount"]);
                business.grades = Convert.ToString(rows["FeMaleCount"]);
                if (Convert.ToInt32(rows["TotalStudent"]) == 0)
                {
                    business.BookSetNo = 0;
                    business.Gender = "0";
                    business.grades = "0";
                }
                ilist.Add(business);
            }
        }
        catch (Exception ex)
        {

        }
        return ilist;

    }
    [WebMethod]
    public static List<BusinessEntities> Birthday1()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        // BusinessEntities business = new BusinessEntities();
        OperationClass op = new OperationClass();

        try
        {
            string condition = "", orderClause = "";
            DataTable dta = new DataTable();
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();
            //string date = startdate + "-" + enddate;
            //HttpContext.Current.Session["date"] = date;
            string sql = string.Format(@"select count (Student_Code) birthdaycount
FROM tblstudentmaster a,tbladmissionfeemaster b,tblclassmaster c,tblbatchmaster d 
where lower(b.applicant_type)!= 'new' and a.student_code=b.applicant_type and 
b.Acadmic_Year=c.Acadmic_Year and b.class_name=d.batch_for and b.class_name=c.class_name and isnull(b.iscancelled,0)=0 and
c.Acadmic_year=d.Acadmic_Year and b.Division=c.division 
and b.acadmic_year={0}   and
datepart(month, Birth_date) = datepart(month, getdate())  
and datepart(day, Birth_date) = datepart(day, getdate()) ",
                Convert.ToInt32(HttpContext.Current.Session["Year"]));

            System.Data.DataTable dt = op.GetTable4Command(sql);
            HttpContext.Current.Session["dt"] = dt;
            foreach (DataRow rows in dt.Rows)
            {
                BusinessEntities business = new BusinessEntities();
                business.BookSetNo = Convert.ToInt32(rows["birthdaycount"]);

                ilist.Add(business);

            }
            //  createLCfile(dt, "LCReport");
            //CreateStudentListinHtml11(dt, "Admission");
        }
        catch (Exception ex)
        {

        }
        return ilist;

    }

    [WebMethod]
    public static List<BusinessEntities> staffBirthday1()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        // BusinessEntities business = new BusinessEntities();
        OperationClass op = new OperationClass();

        try
        {
            string condition = "", orderClause = "";
            DataTable dta = new DataTable();
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();
            //string date = startdate + "-" + enddate;
            //HttpContext.Current.Session["date"] = date;
            string sql = string.Format(@"select count(Staff_ID) staffbirthdaycount from tbl_HRStaffnew where  acadmic_year={0} and   
datepart(month, dob) = datepart(month, getdate()) 
and datepart(day, dob) = datepart(day, getdate())", Convert.ToInt32(HttpContext.Current.Session["Year"])
               );

            System.Data.DataTable dt = op.GetTable4Command(sql);
            HttpContext.Current.Session["dt"] = dt;
            foreach (DataRow rows in dt.Rows)
            {
                BusinessEntities business = new BusinessEntities();
                business.PaidFee = Convert.ToInt32(rows["staffbirthdaycount"]);

                ilist.Add(business);

            }
            //  createLCfile(dt, "LCReport");
            //CreateStudentListinHtml11(dt, "Admission");
        }
        catch (Exception ex)
        {

        }
        return ilist;

    }
    [WebMethod]
    public static List<BusinessEntities> GetChequeDetails1()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        // BusinessEntities business = new BusinessEntities();
        OperationClass op = new OperationClass();

        try
        {
            string condition = "", orderClause = "";
            DataTable dta = new DataTable();
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();
            //string date = startdate + "-" + enddate;
            //HttpContext.Current.Session["date"] = date;
            string sql = string.Format(@"select count(Staff_ID) staffbirthdaycount from tbl_HRStaff"
               );

            System.Data.DataTable dt = op.GetTable4Command(sql);
            HttpContext.Current.Session["dt"] = dt;
            foreach (DataRow rows in dt.Rows)
            {
                BusinessEntities business = new BusinessEntities();
                business.balanceamount = Convert.ToInt32(rows["staffbirthdaycount"]);


                ilist.Add(business);

            }
            //  createLCfile(dt, "LCReport");
            //CreateStudentListinHtml11(dt, "Admission");
        }
        catch (Exception ex)
        {

        }
        return ilist;

    }


    [WebMethod]
    public static Int32 SendBirthdayWish(string Wish)
    {
        OperationClass op = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            op.AcadmicYear();

        int successCount = 0;

        try
        {
            string sql = string.Format(@" select Student_Code,   a.Name+' '+ a.SurName name
            ,CONVERT(VARCHAR(101), a.Birth_date, 103) AS Birthdate,a.Self_Moblie_Number,b.Class_name,b.Division,b.Batch_Code
            FROM tblstudentmaster a,tbladmissionfeemaster b,tblclassmaster c,tblbatchmaster d 
            where lower(b.applicant_type)!= 'new' and a.student_code=b.applicant_type and 
            b.Acadmic_Year=c.Acadmic_Year and b.class_name=d.batch_for and b.class_name=c.class_name and isnull(b.iscancelled,0)=0 and
            c.Acadmic_year=d.Acadmic_Year and b.Division=c.division 
            and b.acadmic_year={0}   and
            datepart(month, Birth_date) = datepart(month, getdate())  
            and datepart(day, Birth_date) = datepart(day, getdate()) 
            order by birth_Date ", Convert.ToInt32(HttpContext.Current.Session["Year"])
              );

            DataTable dt = op.GetTable4Command(sql);

            if (dt.Rows.Count > 0)
            {
                string connStr = WebConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString;

                foreach (DataRow row in dt.Rows)
                {
                    using (SqlConnection con = new SqlConnection(connStr))
                    {
                        con.Open();
                        using (SqlCommand cmd = new SqlCommand("Sk_SendStudentBirthdayWish", con))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@student_code", row["Student_Code"].ToString());
                            cmd.Parameters.AddWithValue("@Section", row["Batch_Code"].ToString());
                            cmd.Parameters.AddWithValue("@std", row["Class_name"].ToString());
                            cmd.Parameters.AddWithValue("@div", row["Division"].ToString());
                            cmd.Parameters.AddWithValue("@acadmic_year", HttpContext.Current.Session["Year"]);
                            cmd.Parameters.AddWithValue("@created_by", HttpContext.Current.Session["username"].ToString());
                            cmd.Parameters.AddWithValue("@wish", Wish); // Use the wish!

                            cmd.ExecuteNonQuery();
                            successCount++;
                        }
                    }
                    SendNotificationdata(row["Batch_Code"].ToString(), row["Class_name"].ToString(), row["Division"].ToString(),row["Student_Code"].ToString(), "Wish you Happy Birthday");
                }
                return successCount;
            }
            return 0;
        }
        catch (Exception ex)
        {
            return -1;
        }
    }

    [WebMethod]
    public static Int32 SendBirthdayWishToStaff(string Wish)
    {
        OperationClass op = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            op.AcadmicYear();

        int successCount = 0;

        try
        {
            string sql = string.Format(@"select Department,Staff_ID from tbl_hrstaffnew where 
datepart(month, DOB) = datepart(month, getdate()) and datepart(day, DOB) = datepart(day, getdate()) and acadmic_year={0} ", Convert.ToInt32(HttpContext.Current.Session["Year"])
              );

            DataTable dt = op.GetTable4Command(sql);
            string Subject = "Wish you Happy Birthday";

            if (dt.Rows.Count > 0)
            {
                string connStr = WebConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString;

                foreach (DataRow row in dt.Rows)
                {
                    using (SqlConnection con = new SqlConnection(connStr))
                    {
                        con.Open();
                        using (SqlCommand cmd = new SqlCommand("Sk_SendStudentBirthdayWishforStaff", con))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@StaffID", row["Staff_ID"].ToString());
                            cmd.Parameters.AddWithValue("@Department", row["Department"].ToString());
                            cmd.Parameters.AddWithValue("@acadmic_year", HttpContext.Current.Session["Year"]);
                            cmd.Parameters.AddWithValue("@created_by", HttpContext.Current.Session["UserID"].ToString());
                            cmd.Parameters.AddWithValue("@Subject", Subject);
                            cmd.Parameters.AddWithValue("@wish", Wish); // Use the wish!

                            cmd.ExecuteNonQuery();
                            successCount++;
                        }
                    }
                    SendNotificationdataStaff(Subject, Wish.Replace("'", "''").Trim(), row["Staff_ID"].ToString(), row["Department"].ToString().ToUpper());
                }
                return successCount;
            }
            return 0;
        }
        catch (Exception ex)
        {
            return -1;
        }
    }


    [WebMethod]
    public static string SendNotificationdataStaff(string Subject, string description, string ForStaff, string ForDepartment)
    {
        string result = "1";
        string url = "";
        OperationClass operation = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operation.AcadmicYear();
        try
        {
            string msg1 = "Subject : " + Subject + "";
            string msg2 = "";
            msg2 = Regex.Replace(msg2, @"\r\n", @"%0A");
            msg2 = Regex.Replace(msg2, @" ", @"");
            IEnumerable<string> description1 = description.Replace("&", "").Split().Take(20);
            description = String.Join(Environment.NewLine, description1.ToArray()) + " .......";
            description = description.Replace("\n", " ");
            SqlConnection con = new SqlConnection(WebConfigurationManager.ConnectionStrings["SqlCon"].ToString());
            con.Open();
            SqlCommand cmd = new SqlCommand("SkApi_SendNoticeNotificationStaffdata", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Acadmic_Year", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            cmd.Parameters.AddWithValue("@Forstaff", ForStaff);
            cmd.Parameters.AddWithValue("@ForDepartment", ForDepartment);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable Studentdt = new DataTable();
            sda.Fill(Studentdt);
            con.Close();
            Task.Run(() =>
            {
                Task.Delay(5000).Wait();
                foreach (DataRow dtRow in Studentdt.Rows)
                {
                    url = string.Format(@"https://cnotify.edusofterp.co.in/PostNotification.aspx?DeviceTokens={0}&Body={1}&Title={2}&Notice=Notice&SenderModule=Teacher&ProjectID=EDUSSH",
                                             Convert.ToString(dtRow["DeviceID"].ToString().Trim()), description, msg1);
                    ServicePointManager.Expect100Continue = true;
                    ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                    ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
                    HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                    request.Method = "GET";
                    HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                }
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine("StartSending", url + ex.Message);
        }
        return result;
    }

    [WebMethod]
    public static string SendNotificationdata(string Section, string Standard, string Division, string StudentCode, string description)
    {
        string result = "1";
        string url = "";
        OperationClass operation = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operation.AcadmicYear();
        try
        {
            string msg1 = "Subject : " + "" + "";
            string msg2 = "";
            msg2 = Regex.Replace(msg2, @"\r\n", @"%0A");
            msg2 = Regex.Replace(msg2, @" ", @"");
            IEnumerable<string> description1 = description.Replace("&", "").Split().Take(20);
            description = String.Join(Environment.NewLine, description1.ToArray()) + " .......";
            description = description.Replace("\n", " ");
            SqlConnection con = new SqlConnection(WebConfigurationManager.ConnectionStrings["SqlCon"].ToString());
            con.Open();
            SqlCommand cmd = new SqlCommand("SkApi_SendAnnouncementNotificationStudentdata", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Batch_Code", Section);
            cmd.Parameters.AddWithValue("@Class_Name", Standard);
            cmd.Parameters.AddWithValue("@Division", Division);
            cmd.Parameters.AddWithValue("@studentcode", StudentCode);
            cmd.Parameters.AddWithValue("@Acadmic_Year", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable Studentdt = new DataTable();
            sda.Fill(Studentdt);
            con.Close();
            Task.Run(() =>
            {
                Task.Delay(5000).Wait();
                foreach (DataRow dtRow in Studentdt.Rows)
                {
                    url = string.Format(@"https://cnotify.edusofterp.co.in/PostNotification.aspx?DeviceTokens={0}&Body={1}&Title={2}&Notice=Announcement&SenderModule=Student&ProjectID=EDUSSH",
                                             Convert.ToString(dtRow["DeviceID"].ToString().Trim()), description, msg1);
                    ServicePointManager.Expect100Continue = true;
                    ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                    ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
                    HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                    request.Method = "GET";
                    HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                }
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine("StartSending", url + ex.Message);
        }
        return result;
    }
    public static List<BusinessEntities> CheckSectionBatchmaster(Int32 Year, Int32 Userid)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string sql = string.Format(@"if exists(select 1 from  tblbatchcodemaster where acadmic_year={0} AND isnull(isactive, 0)=1 and IsAssignedSection=iif((select UserName from tblusermaster where userid ={1}) IN ('admin', 'superadmin'),IsAssignedSection,(select UserName from tblusermaster where userid ={1})))
      begin
          select BatchCode, batchId from tblbatchcodemaster where acadmic_year={0} and isnull(isactive, 0) = 1 and IsAssignedSection=iif((select UserName from tblusermaster where userid = {1}) IN ('admin', 'superadmin'),IsAssignedSection,(select UserName from tblusermaster where userid={1}))
      	  order by seqence_no
      end
else
   begin
    select BatchCode, batchId  from tblbatchcodemaster where acadmic_year={0} and isnull(isactive, 0)=1
	and BatchId=iif((select isnull(class,'admin') from tbl_hrstaffnew where StaffUser=(select UserName from tblusermaster where userid={1})and acadmic_year={0}) in ('admin', 'superadmin','0'),BatchId,(select isnull(class,'admin') from tbl_hrstaffnew where StaffUser=(select UserName from tblusermaster where userid={1})and acadmic_year={0}))	 
    order by seqence_no
   end",
                   Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            DataTable dtstandard = operation.GetTable4Command(sql);
            for (int i = 0; i < dtstandard.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();

                business.BatchCode = Convert.ToString(dtstandard.Rows[i]["batchcode"]);
                ilist.Add(business);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }




    #region LCRequest
    //*** Today Lc ******

    [WebMethod]
    public static List<BusinessEntities> getlistForHomepage()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        // BusinessEntities business = new BusinessEntities();
        OperationClass op = new OperationClass();

        try
        {
            string condition = "", orderClause = "";
            DataTable dta = new DataTable();
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();
            string sql = string.Format(@"select studentCode,Name,Batchcode,class_name,Division,convert(varchar,created_on,103) CreatedOn from tblleavingcertificatedetails 
where Isissued=0 and acadmic_year={0} and
datepart(month, created_on) = datepart(month, getdate()) 
and datepart(day, created_on) = datepart(day, getdate())  ",
               Convert.ToInt32(HttpContext.Current.Session["Year"])
               );

            System.Data.DataTable dt = op.GetTable4Command(sql);
            HttpContext.Current.Session["dt"] = dt;
            foreach (DataRow rows in dt.Rows)
            {
                BusinessEntities business = new BusinessEntities();
                business.ID += 1;
                business.Alternateno = Convert.ToInt32(rows["studentCode"]);
                business.Name = Convert.ToString(rows["Name"]).ToUpper();
                business.ClassFor = Convert.ToString(rows["Batchcode"]);
                business.BirthDate = Convert.ToString(rows["class_name"]);
                business.BirthDate = Convert.ToString(rows["Division"]);
                business.BirthDate = Convert.ToString(rows["CreatedOn"]);


                ilist.Add(business);

            }
            createLCfile(dt, "LCReport");
            //CreateStudentListinHtml11(dt, "Admission");
        }
        catch (Exception ex)
        {

        }
        return ilist;

    }




    public static string createLCfile(DataTable dt, string FileName)
    {
        Int32 i = 0;
        OperationClass operation = new OperationClass();
        try
        {
            string dataLogo = "";
            string path = HttpContext.Current.Server.MapPath("../Images/Picture3.png");


            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));
            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + FileName + ".html"));
            if (ff.Exists)
                ff.Delete();


            string schoolName = string.Format(@"select companyname from tblcompanymaster where isselected=1");
            string name = operation.ExecuteScalar4Command(schoolName);
            string schoolAddress = string.Format(@"select address from tblcompanymaster where isselected=1");
            string AcadmicYear = operation.ExecuteScalar4Command(string.Format(@"select acadmicyear from tblcompanymaster where Companycode={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            string address = operation.ExecuteScalar4Command(schoolAddress);
            StringBuilder sb = new StringBuilder();
            DataTable dtGetWorkingDay = new DataTable();

            DataView dvV = new DataView(dt);

            DataTable dtfilter = dvV.ToTable(true, "studentCode", "Name", "Batchcode", "class_name", "Division", "CreatedOn");

            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<head>");
            sb.Append("<style type='text/css'>  .outertabletoptd  { text-align: center; border: solid 1px; border-color:#000000; border-left:0; } ");
            sb.Append(" .signborder { border:solid 1px; text-align: center; border-bottom:0; border-right:0;}");
            sb.Append(" .rightborder  { border-right:solid 1px; text-align: center; }");
            sb.Append(" .bottomborder  { border-bottom:solid 1px; text-align: center; }");
            sb.Append(" .bottomtopborder  { border-bottom:solid 1px; border-top:solid 1px; text-align: center; }");
            sb.Append(" .righttopborder  { border-top:solid 1px; border-right:solid 1px; text-align: center; }");
            sb.Append(" .startborder  { border-top:solid 1px; border-right:0; text-align: center; border-left: }");
            sb.Append(" .topborder  { border-top:solid 1px; text-align: center; }");
            sb.Append(" .leftborder  { border-left:solid 1px; text-align: center; }");
            sb.Append(" .lefttopborder  { border-left:solid 1px; border-top:solid 1px; text-align: center; }");
            sb.Append(" .leftbottomborder  { border-left:solid 1px; border-bottom:solid 1px;  text-align: center; }");
            sb.Append(" .leftbottomtopborder  { border-left:solid 1px; border-bottom:solid 1px; border-top:solid 1px;  text-align: center; }");
            sb.Append(" .leftbottomrightborder  { border-left:solid 1px;border-right:solid 1px;border-top:solid 1px;  text-align: center; }");
            sb.Append(" .zerorightborder  { border:solid 1px; }");
            sb.Append("div { border-top:solid 1px; border-bottom:solid 1px;  }");

            sb.Append("</style>");
            sb.Append("</head>");
            sb.Append("<div style='font-size:8.0pt; font-family:Book Antiqua; border: solid 1px;'>");
            sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:30.0pt; font-family:Book Antiqua; width:100%;'>");
            sb.Append("<tr>");
            sb.Append("<td rowspan='3' style='text-align:left; width:15%; display: table-header-group;' >&emsp;");

            sb.Append("<td rowspan='3' colspan='2'><table>");
            sb.Append("<tr>");
            sb.Append("<td style='font-family:Book Antiqua; font-size:14pt; text-align:center; color:blue;'>" + name + "</td>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td style='font-family:Book Antiqua; font-size:10pt; text-align:center;'>" + address + "</td>");
            sb.Append("</tr></table></td>");
            sb.Append("</tr>");

            sb.Append("<br/>");
            sb.Append("</table>");
            // sb.Append("<center><font size='5px';family='Book Antiqua'>LC Report:-" + AcadmicYear + "</font></center>");
            sb.Append("<center><font size='4px';family='Book Antiqua'>LC Report</font></center>");
            sb.Append("<div>");
            sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:11.0pt; font-family:Book Antiqua; width:100%;'>");
            sb.Append("<tr>");
            sb.Append("<td style=' width:8%' class='rightborder'><b>Sr No.</b></td>");
            sb.Append("<td style=' width:8%' class='rightborder'><b>Date</b></td>");
            sb.Append("<td style=' width:40%' class='rightborder'><b>Student Name</b></td>");
            sb.Append("<td style=' width:5%'  class='rightborder'><b>Class/Division</b></td>");
            sb.Append("<td style=' width:10%' class='rightborder' ><b>Student Code</b></td>");

            sb.Append("<td style=' width:15%' class='rightborder'><b>Reason</b></td>");


            sb.Append("</tr>");

            int y;
            int os = 30;

            for (y = 0; y < dtfilter.Rows.Count; y++)
            {

                DataView dvdetails = new DataView(dt, "studentCode= " + Convert.ToString(dtfilter.Rows[y]["studentCode"]), "", DataViewRowState.CurrentRows);
                //Applicant_type
                DataTable dtnew = dvdetails.ToTable();
                if (y >= os)
                {

                }
                else
                {
                    sb.Append("<td style=' width:8%;text-align:center;' class='righttopborder'>" + (y + 1) + "</td>");
                    sb.Append("<td style=' width:10%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["CreatedOn"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:40%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Name"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:5%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["class_name"]).ToUpper() + "/" + Convert.ToString(dtnew.Rows[0]["Division"]).ToUpper() + "</td>");



                    sb.Append("<td style=' width:10%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["studentCode"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:10%;text-align:center;' class='righttopborder'>-</td>");

                    sb.Append("</tr>");
                    if (os - (y + 1) == 0)
                    {
                        sb.Append("</table>");
                        sb.Append("</div>");
                        sb.Append("</div>");
                        sb.Append("<p style='page-break-after:always'></p>");
                    }
                }
            }
            //sb.Append("</tbody>");
            if (os - (y + 1) != 0)
            {
                sb.Append("</table>");
                sb.Append("</div>");
                sb.Append("</div>");
            }
            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false))
            {
                sw.WriteLine(sb);
                sw.Close();
                sb = null;
            }
        }
        catch (Exception m)
        {

        }
        return FileName + ".html";
    }

    //*** Today Lc ******
    #endregion LCRequest


    #region CHEQUE

    [WebMethod]
    public static List<BusinessEntities> GetChequeDetails()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        // BusinessEntities business = new BusinessEntities();
        OperationClass op = new OperationClass();

        try
        {
            string condition = "", orderClause = "";
            DataTable dta = new DataTable();
            string today = DateTime.Now.ToString("MM/dd/yyyy");



            //string date = startdate + "-" + enddate;
            //HttpContext.Current.Session["date"] = date;
            string sql1 = string.Format(@"select distinct c.student_code,b.Batch_for,a.Batch_Code,a.roll_number 'roll',
 upper(a.name) +' '+ upper(a.surname)  as'name',a.Class_name +'/'+a.Division Division,case when isnull(Father_Mobile_number,0) != 0   then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)     when ISNULL(Mother_Mobile_Number,0) !=0 then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number)
else convert(varchar,Self_Moblie_Number) end 'contact' ,fee_paid,cheque_dd_no,convert(varchar(12),cheque_date,103) cheque_date,upper(bank_name)bank_name,Branch,'admissiondate' as type
from tbladmissionfeemaster a,tblbatchmaster b,tblstudentmaster c ,tblclassmaster d
where applicant_type = convert(varchar,c.student_code) and a.class_name=d.class_name
and a.class_name=b.Batch_for and a.division=d.division and isnull(iscancelled,0) = 0 and isnull(cheque_dd_no,0)!=0 and a.acadmic_year=b.acadmic_year and a.acadmic_year={0}  and 
convert(varchar,a.created_on,101)='{1}'
union all
select distinct c.student_code,b.Batch_for,b.BatchCode,a.roll_number 'roll',
 upper(c.name) +' '+ upper(c.surname) as'name',a.Class_ID +'/'+a.Division Division,case when isnull(Father_Mobile_number,0) != 0   then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)    
when ISNULL(Mother_Mobile_Number,0) !=0 then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number) else convert(varchar,Self_Moblie_Number) end 'contact' ,Receipt_Amount fee_paid,cheque_dd_no,convert(varchar(12),cheque_date,103)
cheque_date,upper(bank_name)bank_name,Branch,'fee' as type

from tblfeemaster a,tblbatchmaster b,tblstudentmaster c ,tblclassmaster d
where Applicant_No = student_code and 
ltrim(rtrim(a.class_id))=ltrim(rtrim(d.class_name)) and a.division=d.division and ltrim(rtrim(a.class_id))=ltrim(rtrim(b.batch_for))
and a.batch_code=b.batchcode and a.acadmic_year=b.acadmic_year and a.acadmic_year={0}  and  
convert(varchar,a.created_on,101)='{1}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), today);

            System.Data.DataTable dt = op.GetTable4Command(sql1);
            HttpContext.Current.Session["dt"] = dt;
            //foreach (DataRow rows in dt.Rows)
            //{
            //    BusinessEntities business = new BusinessEntities();
            //    business.ID += 1;
            //    business.Alternateno = Convert.ToInt32(rows["student_code"]);
            //    //business.Student1 = Convert.ToString(rows["batch_id"]);
            //    business.Name = Convert.ToString(rows["Batch_for"]).ToUpper();
            //    business.ClassFor = Convert.ToString(rows["Batch_Code"]);
            //    //business.BirthDate = Convert.ToString(rows["STD"]);
            //    business.size = Convert.ToString(rows["roll"]);
            //    business.BatchFor = Convert.ToString(rows["name"]);
            //    //business.subject3 = Convert.ToString(rows["class"]);
            //    business.Stream = Convert.ToString(rows["Division"]);
            //    business.feetype_words = Convert.ToString(rows["contact"]);
            //    business.TW = Convert.ToString(rows["fee_paid"]);
            //    business.TP = Convert.ToString(rows["cheque_dd_no"]);
            //    business.tablename = Convert.ToString(rows["cheque_date"]);
            //    business.Applicant = Convert.ToString(rows["bank_name"]);
            //    //business.subject10 = Convert.ToString(rows["branch"]);
            //    //business.MotherMail = Convert.ToString(rows["Fee Type"]);


            //    ilist.Add(business);

            //}
            CreateStudentListinHtml22(dt, "Cheque", 0);
        }
        catch (Exception ex)
        {

        }
        return ilist;

    }

    public static string CreateStudentListinHtml22(DataTable dt, string FileName, Int32 MinusColumn)
    {

        try
        {
            OperationClass operation = new OperationClass();
            decimal amount = 0;
            decimal total = 0;
            StringBuilder sb = new StringBuilder();
            string date = (string)HttpContext.Current.Session["date"];
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Book Antiqua;'>");
            sb.Append("<BR><BR><BR>");
            Int32 columncount = dt.Columns.Count - MinusColumn;

            sb.Append("</font>");

            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls");
            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html");
            if (ff.Exists)
                ff.Delete();
            if (ff1.Exists)
                ff1.Delete();
            string schoolName = string.Format(@"select companyname from tblcompanymaster where isselected=1");
            string name = operation.ExecuteScalar4Command(schoolName);
            string schoolAddress = string.Format(@"select address from tblcompanymaster where isselected=1");
            string AcadmicYear = operation.ExecuteScalar4Command(string.Format(@"select acadmicyear from tblcompanymaster where Companycode={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            string address = operation.ExecuteScalar4Command(schoolAddress);
            //StringBuilder sb = new StringBuilder();
            DataTable dtGetWorkingDay = new DataTable();

            DataView dvV = new DataView(dt);
            //DataTable dtfilter = dvV.ToTable(true, "StudentCode", "Name", "Roll_No");
            DataTable dtfilter = dvV.ToTable(true, "student_code", "Batch_for", "Batch_Code", "roll", "name", "Division", "contact", "fee_paid", "cheque_dd_no", "cheque_date", "bank_name");

            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<head>");
            sb.Append("<style type='text/css'>  .outertabletoptd  { text-align: center; border: solid 1px; border-color:#000000; border-left:0; } ");
            sb.Append(" .signborder { border:solid 1px; text-align: center; border-bottom:0; border-right:0;}");
            sb.Append(" .rightborder  { border-right:solid 1px; text-align: center; }");
            sb.Append(" .bottomborder  { border-bottom:solid 1px; text-align: center; }");
            sb.Append(" .bottomtopborder  { border-bottom:solid 1px; border-top:solid 1px; text-align: center; }");
            sb.Append(" .righttopborder  { border-top:solid 1px; border-right:solid 1px; text-align: center; }");
            sb.Append(" .startborder  { border-top:solid 1px; border-right:0; text-align: center; border-left: }");
            sb.Append(" .topborder  { border-top:solid 1px; text-align: center; }");
            sb.Append(" .leftborder  { border-left:solid 1px; text-align: center; }");
            sb.Append(" .lefttopborder  { border-left:solid 1px; border-top:solid 1px; text-align: center; }");
            sb.Append(" .leftbottomborder  { border-left:solid 1px; border-bottom:solid 1px;  text-align: center; }");
            sb.Append(" .leftbottomtopborder  { border-left:solid 1px; border-bottom:solid 1px; border-top:solid 1px;  text-align: center; }");
            sb.Append(" .leftbottomrightborder  { border-left:solid 1px;border-right:solid 1px;border-top:solid 1px;  text-align: center; }");
            sb.Append(" .zerorightborder  { border:solid 1px; }");
            sb.Append("div { border-top:solid 1px; border-bottom:solid 1px;  }");
            //sb.Append("table , tr, td, thead, tbody {page-break-inside: avoid !important;}");
            //sb.Append("thead, tbody {page-break-inside: avoid; page-break-before: always;}");
            sb.Append("</style>");
            sb.Append("</head>");
            sb.Append("<div style='font-size:8.0pt; font-family:Book Antiqua; border: solid 1px;'>");
            sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:30.0pt; font-family:Book Antiqua; width:100%;'>");
            sb.Append("<tr>");
            sb.Append("<td rowspan='3' style='text-align:left; width:15%; display: table-header-group;' >&emsp;");
            sb.Append("<td rowspan='3' colspan='2'><table>");
            sb.Append("<tr>");
            sb.Append("<td style='font-family:Book Antiqua; width:10500px; font-size:14pt; text-align:center; color:blue;'>" + name + "</td>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td style='font-family:Book Antiqua; font-size:10pt; text-align:center;'>" + address + "</td>");
            sb.Append("</tr></table></td>");
            sb.Append("</tr>");

            sb.Append("<br/>");
            sb.Append("</table>");
            // sb.Append("<center><font size='5px';family='Book Antiqua'>Cheque Details:-" + AcadmicYear + "</font></center>");
            sb.Append("<center><font size='4px';family='Book Antiqua'>Cheque Details</font></center>");
            sb.Append("<div>");
            sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:11.0pt; font-family:Book Antiqua; width:100%;'>");
            sb.Append("<tr>");
            sb.Append("<td style=' width:8%' class='rightborder'><b>Sr No</b></td>");
            sb.Append("<td style=' width:10%' class='rightborder'><b>Date</b></td>");
            sb.Append("<td style=' width:10%' class='rightborder' ><b>Student Code</b></td>");
            sb.Append("<td style=' width:30%'  class='rightborder'><b>Student Name</b></td>");
            sb.Append("<td style=' width:10%' class='rightborder'><b>Class/Division</b></td>");
            // sb.Append("<td style=' width:5%' class='rightborder'><b>Roll Number</b></td>");

            //  sb.Append("<td style=' width:5%'  class='rightborder'><b>Division</b></td>");
            sb.Append("<td style=' width:8%' class='rightborder' ><b>Contact No</b></td>");
            sb.Append("<td style=' width:10%' class='rightborder'><b>Amount</></td>");
            sb.Append("<td style=' width:10%' class='rightborder'><b>Fees Type</></td>");
            sb.Append("<td style=' width:10%' class='rightborder'><b>Cheque Number</b></td>");

            sb.Append("<td style=' width:20%' class='rightborder'><b>Bank Name</b></td>");
            sb.Append("<td style=' width:20%' class='rightborder'><b>Branch</b></td>");

            sb.Append("</tr>");

            int y;
            int os = 30;

            for (y = 0; y < dtfilter.Rows.Count; y++)
            {
                DataView dvdetails = new DataView(dt, "student_code= " + Convert.ToString(dtfilter.Rows[y]["student_code"]), "", DataViewRowState.CurrentRows);
                //Applicant_type
                DataTable dtnew = dvdetails.ToTable();
                if (y >= os)
                {
                }
                else
                {
                    sb.Append("<td style=' width:8%;text-align:center;' class='righttopborder'>" + (y + 1) + "</td>");
                    sb.Append("<td style=' width:10%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["cheque_date"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:10%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["student_code"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:30%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["name"]).ToUpper() + "</td>");
                    //  sb.Append("<td style=' width:10%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Batch_for"]).ToUpper() + "</td>");
                    //  sb.Append("<td style=' width:5%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["roll"]).ToUpper() + "</td>");

                    sb.Append("<td style=' width:5%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Division"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:10%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["contact"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:10%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["fee_paid"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:20%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["type"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:10%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["cheque_dd_no"]).ToUpper() + "</td>");

                    sb.Append("<td style=' width:20%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["bank_name"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:20%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Branch"]).ToUpper() + "</td>");
                    sb.Append("</tr>");
                    if (os - (y + 1) == 0)
                    {
                        sb.Append("</table>");
                        sb.Append("</div>");
                        sb.Append("</div>");
                        sb.Append("<p style='page-break-after:always'></p>");
                    }
                }
            }

            //sb.Append("</tbody>");
            if (os - (y + 1) != 0)
            {
                sb.Append("</table>");
                sb.Append("</div>");
                sb.Append("</div>");
            }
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
        return FileName + ".html";
    }

    #endregion CHEQUE


    #region todayAdmission
    [webmethod]
    public static void gettodayadmission1()
    {
        OperationClass opration = new OperationClass();
        string sql = "";


        try
        {
            sql = string.Format(@"select distinct Applicant_type,a.Batch_Code,LTRIM(RTRIM(upper(a.surname) +' '+upper(a.name)+' '+isnull(upper(a.father_name),''))) as's_name',d.Mother_name,convert(varchar,d.Birth_date,103)DOB,d.Uid,
    a.gr_number,a.roll_number,a.Division,convert(varchar(12),a.created_on,103) date,a.class_name 'class',a.class_name, isnull
    (Self_Moblie_Number,0) 'Self_Mobile',isnull(Mother_Mobile_Number,0) 'Mother_Mobile',isnull(Father_Mobile_number,0) 
    'Father_Mobile',convert(varchar(12),a.created_on,103) date,case when isnull(Father_Mobile_number,0) != 0   then 
    convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)when ISNULL(Mother_Mobile_Number,0) !=0 
    then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+','+convert(varchar,Mother_Mobile_Number)
    else convert(varchar,Self_Moblie_Number) end 'contact',d.Gender,a.Father_Name,c.CLASS_Id,Discount_Note
    from  tbladmissionfeemaster a,tblclassmaster c,tblstudentmaster d 
    where a.Batch_Code=c.BatchCode and a.class_name=c.class_name  and isnull(iscancelled,0)=0  and a.acadmic_year=c.acadmic_year and
    a.division=c.division  and a.Applicant_type=CONVERT(varchar,student_code) and a.acadmic_year={1} {0} 
    order by c.CLASS_Id, a.class_name,a.Batch_Code,d.Gender,s_name, a.father_Name,a.roll_number", Convert.ToInt32(HttpContext.Current.Session["year"]));

            DataTable dt = opration.GetTable4Command(sql);
            DataSet ds = new DataSet();

            DataTable dts = ds.Tables[0];

            HttpContext.Current.Session["Studentlist"] = dts.DefaultView.ToTable(true, "Sr_No", "StudentCode", "Name", "Mother_name", "Standard", "Roll_No", "Birth_date", "GR_No", "Uid", "ContactNo");
            HttpContext.Current.Session["StudentList1"] = ds;
            CreateStudentListinHtml();



        }
        catch (Exception)
        {
        }


    }



    public static string CreateStudentListinHtml()
    {
        string strmsg = "Error";
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dta = (DataTable)HttpContext.Current.Session["Studentlist"];
            CreateHTMLFileStudent(dta, "StudentsList");
        }
        catch (Exception es)
        {

        }
        return strmsg;
    }

    public static string CreateHTMLFileStudent(DataTable dt, string FileName)
    {
        Int32 i = 0;
        OperationClass operation = new OperationClass();
        try
        {
            string dataLogo = "";
            string path = HttpContext.Current.Server.MapPath("../Images/Picture3.png");

            //using (FileStream fs = new FileStream(path, FileMode.Open))
            //{
            //    byte[] byt = new byte[fs.Length];
            //    fs.Read(byt, 0, (int)fs.Length);
            //    dataLogo = HexEncoding.ToString(byt);
            //}
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));
            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + FileName + ".html"));
            if (ff.Exists)
                ff.Delete();


            string schoolName = string.Format(@"select companyname from tblcompanymaster where isselected=1");
            string name = operation.ExecuteScalar4Command(schoolName);
            string schoolAddress = string.Format(@"select address from tblcompanymaster where isselected=1");
            string AcadmicYear = operation.ExecuteScalar4Command(string.Format(@"select acadmicyear from tblcompanymaster where Companycode={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));
            string address = operation.ExecuteScalar4Command(schoolAddress);
            StringBuilder sb = new StringBuilder();
            DataTable dtGetWorkingDay = new DataTable();

            DataView dvV = new DataView(dt);
            DataTable dtfilter = dvV.ToTable(true, "StudentCode", "Name", "Roll_No");

            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<head>");
            sb.Append("<style type='text/css'>  .outertabletoptd  { text-align: center; border: solid 1px; border-color:#000000; border-left:0; } ");
            sb.Append(" .signborder { border:solid 1px; text-align: center; border-bottom:0; border-right:0;}");
            sb.Append(" .rightborder  { border-right:solid 1px; text-align: center; }");
            sb.Append(" .bottomborder  { border-bottom:solid 1px; text-align: center; }");
            sb.Append(" .bottomtopborder  { border-bottom:solid 1px; border-top:solid 1px; text-align: center; }");
            sb.Append(" .righttopborder  { border-top:solid 1px; border-right:solid 1px; text-align: center; }");
            sb.Append(" .startborder  { border-top:solid 1px; border-right:0; text-align: center; border-left: }");
            sb.Append(" .topborder  { border-top:solid 1px; text-align: center; }");
            sb.Append(" .leftborder  { border-left:solid 1px; text-align: center; }");
            sb.Append(" .lefttopborder  { border-left:solid 1px; border-top:solid 1px; text-align: center; }");
            sb.Append(" .leftbottomborder  { border-left:solid 1px; border-bottom:solid 1px;  text-align: center; }");
            sb.Append(" .leftbottomtopborder  { border-left:solid 1px; border-bottom:solid 1px; border-top:solid 1px;  text-align: center; }");
            sb.Append(" .leftbottomrightborder  { border-left:solid 1px;border-right:solid 1px;border-top:solid 1px;  text-align: center; }");
            sb.Append(" .zerorightborder  { border:solid 1px; }");
            sb.Append("div { border-top:solid 1px; border-bottom:solid 1px;  }");
            //sb.Append("table , tr, td, thead, tbody {page-break-inside: avoid !important;}");
            //sb.Append("thead, tbody {page-break-inside: avoid; page-break-before: always;}");
            sb.Append("</style>");
            sb.Append("</head>");
            sb.Append("<div style='font-size:8.0pt; font-family:Book Antiqua; border: solid 1px;'>");
            sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:30.0pt; font-family:Book Antiqua; width:100%;'>");
            sb.Append("<tr>");
            sb.Append("<td rowspan='3' style='text-align:left; width:15%; display: table-header-group;' >&emsp;");
            // sb.Append("<img style='width:120px;height:100px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
            //sb.Append("<td style='font-family:Lucida Fax; font-size:14pt; text-align:left;' rowspan='1'>" + name + "</td>");
            //sb.Append("<td rowspan='2' style='font-family:Lucida Fax; font-size:10pt; text-align:left;'>" + address + "</td>");
            sb.Append("<td rowspan='3' colspan='2'><table>");
            sb.Append("<tr>");
            sb.Append("<td style='font-family:Book Antiqua; font-size:14pt; text-align:center; color:blue;'>" + name + "</td>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td style='font-family:Book Antiqua; font-size:10pt; text-align:center;'>" + address + "</td>");
            sb.Append("</tr></table></td>");
            sb.Append("</tr>");
            //sb.Append("<tr><td style='font-family:Lucida Fax; font-size:10pt; text-align:center;'  >" + address + "</td></tr>");
            //sb.Append("<tr><td style='font-family:Lucida Fax; font-size:12pt; text-align:center;' >&nbsp;</td></tr>");
            sb.Append("<br/>");
            sb.Append("</table>");
            sb.Append("<center><font size='5px';family='Book Antiqua'>STUDENTS LIST:-" + AcadmicYear + "</font></center>");
            sb.Append("<div>");
            sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:11.0pt; font-family:Book Antiqua; width:100%;'>");
            sb.Append("<tr>");
            sb.Append("<td style=' width:8%' class='rightborder'><b>Sr No.</b></td>");
            sb.Append("<td style=' width:10%' class='rightborder' ><b>Student Code</b></td>");
            sb.Append("<td style=' width:40%' class='rightborder'><b>Name</b></td>");
            sb.Append("<td style=' width:15%' class='rightborder'><b>Mother Name</b></td>");
            sb.Append("<td style=' width:5%'  class='rightborder'><b>Std</b></td>");
            sb.Append("<td style=' width:8%' class='rightborder' ><b>Roll No</b></td>");
            sb.Append("<td style=' width:15%' class='rightborder'><b>Birth Date</b></td>");
            sb.Append("<td style=' width:5%'  class='rightborder'><b>GR No</b></td>");
            sb.Append("<td style=' width:8%' class='rightborder' ><b>Uid</b></td>");
            sb.Append("<td style=' width:15%' class='rightborder'><b>Contact No</b></td>");
            // sb.Append("<td style=' width:15%' class='rightborder'><b>Res Address</b></td>");
            sb.Append("</tr>");
            //sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:11.0pt; font-family:Book Antiqua; width:100%;'>");
            //sb.Append("<thead>");

            //sb.Append("</thead>");

            //sb.Append("<tbody>");
            int y;
            int os = 30;

            for (y = 0; y < dtfilter.Rows.Count; y++)
            {
                // DataView dvdetails = new DataView(dt, "StudentCode= " + Convert.ToString(dtfiler.Rows[y][0]), " ", DataViewRowState.CurrentRows);
                DataView dvdetails = new DataView(dt, "StudentCode= " + Convert.ToString(dtfilter.Rows[y]["StudentCode"]), "", DataViewRowState.CurrentRows);
                DataTable dtnew = dvdetails.ToTable();
                if (y >= os)
                {
                    if (y == os)
                    {
                        sb.Append("<div style='font-size:8.0pt; font-family:Book Antiqua; border: solid 1px;'>");
                        //   sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:30.0pt; font-family:Lucida Fax; width:100%;'>");
                        //   sb.Append("<tr>");
                        //   sb.Append("<td rowspan='3' style='text-align:left; width:15%; display: table-header-group;' >");
                        //   sb.Append("<img style='width:160px;height:115px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                        //   sb.Append("<td style='font-family:Lucida Fax; font-size:14pt; text-align:center;'>" + name + "</td>");
                        //   sb.Append("<td rowspan='3' style='text-align:left; width:15%;' ></td>");
                        //   sb.Append("</tr>");
                        //   sb.Append("<tr><td style='font-family:Lucida Fax; font-size:10pt; text-align:center;'  >" + address + "</td></tr>");
                        //   sb.Append("<tr><td style='font-family:Lucida Fax; font-size:12pt; text-align:center;' >&nbsp;</td></tr>");
                        //   sb.Append("<br/>");
                        //   sb.Append("</table>");
                        sb.Append("<center><font size='5px';family='Book Antiqua'>STUDENTS LIST:-" + AcadmicYear + "</font></center>");
                        sb.Append("<div>");

                        sb.Append("<table cellSpacing='0' cellPadding='2' style='font-size:11.0pt; font-family:Book Antiqua; width:100%;'>");

                        os = os + 35;
                        sb.Append("<tr>");
                        sb.Append("<td style=' width:8%' class='rightborder'><b>Sr No.</b></td>");
                        sb.Append("<td style=' width:10%' class='rightborder' ><b>Student Code</b></td>");
                        sb.Append("<td style=' width:40%' class='rightborder'><b>Name</b></td>");
                        sb.Append("<td style=' width:15%' class='rightborder'><b>Mother Name</b></td>");
                        sb.Append("<td style=' width:5%'  class='rightborder'><b>Std</b></td>");
                        sb.Append("<td style=' width:8%' class='rightborder' ><b>Roll No</b></td>");
                        sb.Append("<td style=' width:15%' class='rightborder'><b>Birth Date</b></td>");
                        sb.Append("<td style=' width:5%'  class='rightborder'><b>GR No</b></td>");
                        sb.Append("<td style=' width:8%' class='rightborder' ><b>Uid</b></td>");
                        sb.Append("<td style=' width:15%' class='rightborder'><b>Contact No</b></td>");
                        // sb.Append("<td style=' width:15%' class='rightborder'><b>Res Address</b></td>");
                        sb.Append("</tr>");

                        sb.Append("<tr>");
                        sb.Append("<td style=' width:8%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Sr_No"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:10%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["StudentCode"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:40%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Name"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:15%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Mother_name"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:5%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Standard"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:8%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Roll_No"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:10%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Birth_date"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:5%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["GR_No"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:15%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Uid"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:15%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["ContactNo"]).ToUpper() + "</td>");
                        // sb.Append("<td style=' width:15%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Res_Address"]).ToUpper() + "</td>");
                        sb.Append("</tr>");
                    }
                    if ((y + 1) == dtfilter.Rows.Count)
                    {
                        sb.Append("<tr>");
                        sb.Append("<td style=' width:8%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Sr_No"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:10%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["StudentCode"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:40%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Name"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:15%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Mother_name"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:5%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Standard"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:8%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Roll_No"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:10%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Birth_date"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:5%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["GR_No"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:15%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Uid"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:15%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["ContactNo"]).ToUpper() + "</td>");
                        // sb.Append("<td style=' width:15%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Res_Address"]).ToUpper() + "</td>");
                        sb.Append("</tr>");
                    }
                }
                else
                {
                    sb.Append("<tr>");
                    sb.Append("<td style=' width:8%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Sr_No"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:10%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["StudentCode"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:40%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Name"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:15%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Mother_name"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:5%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Standard"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:8%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Roll_No"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:10%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Birth_date"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:5%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["GR_No"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:15%;text-align:center;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Uid"]).ToUpper() + "</td>");
                    sb.Append("<td style=' width:15%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["ContactNo"]).ToUpper() + "</td>");
                    // sb.Append("<td style=' width:15%;text-align:left;' class='righttopborder'>" + Convert.ToString(dtnew.Rows[0]["Res_Address"]).ToUpper() + "</td>");
                    sb.Append("</tr>");
                    if (os - (y + 1) == 0)
                    {
                        sb.Append("</table>");
                        sb.Append("</div>");
                        sb.Append("</div>");
                        sb.Append("<p style='page-break-after:always'></p>");
                    }
                }
            }
            //sb.Append("</tbody>");
            if (os - (y + 1) != 0)
            {
                sb.Append("</table>");
                sb.Append("</div>");
                sb.Append("</div>");
            }
            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false))
            {
                sw.WriteLine(sb);
                sw.Close();
                sb = null;
            }
        }
        catch (Exception m)
        {

        }
        return FileName + ".html";
    }
    #endregion  todayAdmission

    [WebMethod]
    public static List<HolidayData> GetHolidayList(string acadmicYear)
    {
        OperationClass operation = new OperationClass();
        List<HolidayData> list = new List<HolidayData>();

        try
        {
            string query = string.Format(@"
             SELECT Distinct
        CONVERT(VARCHAR(10), [date], 120) AS HolidayDate,
        subject
    FROM tblholidaylist WHERE ISNULL(active,1)=1 AND YEAR([date]) = {0} ", acadmicYear);

            using (System.Data.SqlClient.SqlDataReader dr = operation.ExecuteReader4Command(query))
            {
                while (dr.Read())
                {
                    HolidayData obj = new HolidayData();
                    obj.Date = dr["HolidayDate"].ToString(); // yyyy-MM-dd
                    obj.Subject = dr["subject"].ToString();

                    list.Add(obj);
                }
            }
        }
        catch (Exception ex)
        {
            // log if needed
        }

        return list;
    }
    public class HolidayData
    {
        public string Date { get; set; }
        public string Subject { get; set; }
    }
   
    public class PieData
    {
        public string Batch { get; set; }
        public int Student { get; set; }
        public int male { get;  set; }
        public int female { get;  set; }
    }

    public class PieData2
    {
        public string Batch1 { get; set; }
        public int Student1 { get; set; }
    }

    public class DashBoardData
    {
        public string monthp1 { get; set; }
        public string monthp2 { get; set; }
        public string monthp3 { get; set; }
        public string monthp4 { get; set; }
        public string monthp5 { get; set; }
        public string monthp6 { get; set; }
        public string monthp7 { get; set; }
        public string monthp8 { get; set; }
        public string monthp9 { get; set; }
        public string monthp10 { get; set; }
        public string monthp11 { get; set; }
        public string monthp12 { get; set; }

        public string monthpp1 { get; set; }
        public string monthpp2 { get; set; }
        public string monthpp3 { get; set; }
        public string monthpp4 { get; set; }
        public string monthpp5 { get; set; }
        public string monthpp6 { get; set; }
        public string monthpp7 { get; set; }
        public string monthpp8 { get; set; }
        public string monthpp9 { get; set; }
        public string monthpp10 { get; set; }
        public string monthpp11 { get; set; }
        public string monthpp12 { get; set; }

        public int monthss1 { get; set; }
        public int monthss2 { get; set; }
        public int monthss3 { get; set; }
        public int monthss4 { get; set; }
        public int monthss5 { get; set; }
        public int monthss6 { get; set; }
        public int monthss7 { get; set; }
        public int monthss8 { get; set; }
        public int monthss9 { get; set; }
        public int monthss10 { get; set; }
        public int monthss11 { get; set; }
        public int monthss12 { get; set; }
    }
}




