using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.Services;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Text;
using System.IO;
public partial class Key_Downloadfile : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        HttpContext.Current.Request.Cookies.Clear();
        if (Convert.ToInt32(HttpContext.Current.Session["Reportid"]) == 1)//GetPendingfees
            NormalExcelFileAllPending("0");
        else if (Request.QueryString["Name"] == "Installment" || Request.QueryString["Name"] == "Computer" || Request.QueryString["Name"] == "TermII" || Request.QueryString["Name"] == "Tuition" || Request.QueryString["Name"] == "Dance" || Request.QueryString["Name"] == "Bus")//GetIndividualPendingfeesall
            NormalExcelFileAllFeePending("0");
        else if (Request.QueryString["Name"] == "Daily Collection Register")
            NormalExcelFileCollection("0");
        else if (Request.QueryString["Name"] == "Daily Collection Register For ALL Batches")
            NormalExcelFileCollection1("0");
        else if (Request.QueryString["Name"] == "Admission Cancellation Register")
            Cancellation("0");
        else if (Request.QueryString["Name"] == "FeePending")
            NormalExcelFilePendingALL("0");
        else if (Request.QueryString["Name"] == "Birthday")
            NormalExcelFileBirthday("0");
        else if (Request.QueryString["Name"] == "Admission Register")
            NormalExcelFileAdmissionReg("0");
        else if (Request.QueryString["Name"] == "FeeCollection")
            NormalExcelFileFeeCollect("0");
        else if (Request.QueryString["Name"] == "Student Transfer List")
            NormalExcelFile("0");
        else if (Request.QueryString["Name"] == "RTE Student Register" || Request.QueryString["Name"] == "Concession Student Register")
            NormalExcelFileConsession("0");
        else if (Request.QueryString["Name"] == "StudentPaidFeesRegister" || Request.QueryString["Name"] == "BookPaidFeeRegister" || Request.QueryString["Name"] == "UniformPaidFeeRegister" || Request.QueryString["Name"] == "AdditionalPaidFeeRegister" || Request.QueryString["Name"] == "OtherPaidFeeRegister")
            NormalExcelFilePaidFeeReg("0");
        else if (Request.QueryString["Name"] == "GRRegister")
            NormalExcelFileGr("0");
        else if (Request.QueryString["Name"] == "Attendance Register")
            NormalExcelFile("0");
        else if (Request.QueryString["Name"] == "Student Attendance Report")
            NormalExcelFile("0");
        else if (Request.QueryString["Name"] == "Summery Report")
            NormalExcelFileSummery("0");
        else if (Convert.ToInt32(HttpContext.Current.Session["Reportid"]) == 4)
            NormalExcelFileFeeChart("0");
        else if (Convert.ToInt32(HttpContext.Current.Session["Reportid"]) == 5)
            NormalExcelFileAdmissionReg("0");
        else if (Request.QueryString["Name"] == "Currency Details Report")
            NormalExcelFileCurrencyDetails("0");
        else if (Request.QueryString["Name"] == "Currency Details Report For ALL Batches")
            NormalExcelFileCurrencyDetails("0");

        else if (Request.QueryString["Name"] == "MonthlyCollection ")
        {   
            string batch = Request.QueryString["BatchId"];
            string name = Request.QueryString["Name"];
            string month = Request.QueryString["month"];
            string Division = Request.QueryString["Division"];
            string ClassID = Request.QueryString["ClassID"];
            Int32 year = Convert.ToInt32(Request.QueryString["year"]);


            NormalExcelFileMonthly(batch, name, month, Division, ClassID, 0, year); 
        }
        //NormalExcelFileMonthly("0");

        else if (Request.QueryString["Name"] == "MonthlyComputerCollection ")
        {
            string batch = Request.QueryString["BatchId"];
            string name = Request.QueryString["Name"];
            string month = Request.QueryString["month"];
            string Division = Request.QueryString["Division"];
            string ClassID = Request.QueryString["ClassID"];

            NormalExcelFileComputerMonthly(batch, name, month, Division, ClassID, 0);
        }

        else if (Request.QueryString["Name"] != null)
        {
            if (Request.QueryString["Name"].ToString() != "")
            {
                DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
                //DataTable dt = (DataTable)HttpContext.Current.Session["feechat"];
                if (Request.QueryString["Name"].ToString() == "Monthly")
                {
                    if (dt.Rows.Count > 0)
                    {
                        HttpContext context = HttpContext.Current;
                        context.Response.Clear();
                        context.Response.ClearContent();
                        context.Response.ClearHeaders();
                        context.Response.Buffer = true;
                        context.Response.ContentType = "application/vnd.ms-excel";
                        context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                        context.Response.AddHeader("content-disposition", "attachment;filename=MonthlyReport_" + DateTime.Now + ".xls");
                        context.Response.ContentEncoding = Encoding.UTF8;
                        context.Response.Charset = "";
                        // EnableViewState = false;
                        //Set Fonts 
                        context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
                        context.Response.Write("<BR><BR><BR>");
                        //Sets the table border, cell spacing, border color, font of the text, background, 
                        //foreground, font height 
                        OperationClass operation = new OperationClass();
                        string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                        context.Response.Write("<div align='center'  style='width:100%;font-weight:bold; font-family:algerian;'><font size='14.0pt'>" + SchoolName.ToUpper() + "</font></div>");
                        context.Response.Write("<div align='center'  style='width:100%;font-weight:bold;'><font size='12.0pt'>" + Convert.ToString(Request.QueryString["Heading"]) + " - " + DateTime.Today.ToString("dd/MM/yyyy") + "</font></div>");

                        context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
                        // Check not to increase number of records more than 65k according to excel,03 
                        if (dt.Rows.Count <= 65536)
                        {
                            // Get DataTable Column's Header 
                            string[] array = { "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "TermII", "Dec", "Jan", "Feb", "Mar", "Apr", "May", "Pending" };
                            foreach (DataColumn column in dt.Columns)
                            {
                                //Write in new column 

                                if (column.ColumnName.ToLower() == "nomonth")
                                {
                                    for (int z = 0; z < 14; z++)
                                    {
                                        context.Response.Write("<Td>");
                                        //Get column headers  and make it as bold in excel columns 
                                        context.Response.Write("<B>");
                                        context.Response.Write(array[z]);
                                        context.Response.Write("</B>");
                                        context.Response.Write("</Td>");
                                    }
                                    break;
                                }
                                else
                                {
                                    context.Response.Write("<Td>");
                                    //Get column headers  and make it as bold in excel columns 
                                    context.Response.Write("<B>");
                                    context.Response.Write(column);
                                    context.Response.Write("</B>");
                                    context.Response.Write("</Td>");
                                }

                            }
                            context.Response.Write("</TR>");
                            // Get DataTable Column's Row 
                            foreach (DataRow row in dt.Rows)
                            {
                                //Write in new row 
                                context.Response.Write("<TR>");
                                for (int i = 0; i <= dt.Columns.Count - 1; i++)
                                {
                                    if (dt.Columns[i].ColumnName.ToLower() == "nomonth")
                                    {
                                        int nomonth = Convert.ToInt32(row[dt.Columns[i].ColumnName.ToLower()].ToString());
                                        decimal pending = 0;
                                        for (int z = 0; z < 14; z++)
                                        {
                                            context.Response.Write("<Td>");
                                            if (z == 6)
                                            {
                                                context.Response.Write(row["Tuition"].ToString());
                                                if (row["Tuition"].ToString() == "0" || row["Tuition"].ToString() == "0.00")
                                                    pending += Convert.ToDecimal(row["Tuition"].ToString());
                                            }
                                            else if (z == 13)
                                            {
                                                context.Response.Write(pending.ToString());
                                            }
                                            else
                                                if (z < nomonth - 1)
                                                    context.Response.Write(row["Tuition"].ToString());
                                                else
                                                {
                                                    pending += Convert.ToDecimal(row["Tuition"].ToString());
                                                    context.Response.Write("-");
                                                }
                                            context.Response.Write("</Td>");
                                        }
                                        break;
                                    }
                                    else
                                    {
                                        context.Response.Write("<Td>");
                                        context.Response.Write(row[i].ToString());
                                        context.Response.Write("</Td>");
                                    }
                                }
                                context.Response.Write("</TR>");
                            }
                        }
                        context.Response.Write("</Table>");
                        context.Response.Write("</font>");
                        //context.Response.TransmitFile(Server.MapPath(".")+"\\Report_"+DateTime.Now+".xls");
                        context.Response.Flush();
                        context.Response.End();
                    }
                }
                else if (Request.QueryString["Name"].ToString() == "Bus")
                {

                    if (dt.Rows.Count > 0)
                    {
                        HttpContext context = HttpContext.Current;
                        context.Response.Clear();
                        context.Response.ClearContent();
                        context.Response.ClearHeaders();
                        context.Response.Buffer = true;
                        context.Response.ContentType = "application/vnd.ms-excel";
                        context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                        context.Response.AddHeader("content-disposition", "attachment;filename=BusReport_" + DateTime.Now + ".xls");
                        context.Response.ContentEncoding = Encoding.UTF8;
                        context.Response.Charset = "";
                        // EnableViewState = false;
                        //Set Fonts 
                        context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
                        context.Response.Write("<BR><BR><BR>");
                        //Sets the table border, cell spacing, border color, font of the text, background, 
                        //foreground, font height 
                        OperationClass operation = new OperationClass();
                        string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                        context.Response.Write("<div align='center'  style='width:100%;font-weight:bold;  font-family:algerian;'><font size='14.0pt'>" + SchoolName.ToUpper() + "</font></div>");
                        context.Response.Write("<div align='center'  style='width:100%;font-weight:bold;'><font size='12.0pt'>" + Convert.ToString(Request.QueryString["Heading"]) + " - " + DateTime.Today.ToString("dd/MM/yyyy") + "</font></div>");

                        context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
                        // Check not to increase number of records more than 65k according to excel,03 
                        if (dt.Rows.Count <= 65536)
                        {
                            // Get DataTable Column's Header 
                            string[] array = { "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "TermII", "Dec", "Jan", "Feb", "Mar", "Apr", "May", "Pending" };
                            foreach (DataColumn column in dt.Columns)
                            {
                                //Write in new column 

                                if (column.ColumnName.ToLower() == "nomonth")
                                {
                                    for (int z = 0; z < 14; z++)
                                    {
                                        context.Response.Write("<Td>");
                                        //Get column headers  and make it as bold in excel columns 
                                        context.Response.Write("<B>");
                                        context.Response.Write(array[z]);
                                        context.Response.Write("</B>");
                                        context.Response.Write("</Td>");
                                    }
                                    break;
                                }
                                else
                                {
                                    context.Response.Write("<Td>");
                                    //Get column headers  and make it as bold in excel columns 
                                    context.Response.Write("<B>");
                                    context.Response.Write(column);
                                    context.Response.Write("</B>");
                                    context.Response.Write("</Td>");
                                }

                            }
                            context.Response.Write("</TR>");
                            // Get DataTable Column's Row 
                            foreach (DataRow row in dt.Rows)
                            {
                                //Write in new row 
                                context.Response.Write("<TR>");
                                for (int i = 0; i <= dt.Columns.Count - 1; i++)
                                {
                                    if (dt.Columns[i].ColumnName.ToLower() == "nomonth")
                                    {
                                        int nomonth = Convert.ToInt32(row[dt.Columns[i].ColumnName.ToLower()].ToString());
                                        decimal pending = 0;
                                        for (int z = 0; z < 14; z++)
                                        {
                                            context.Response.Write("<Td>");
                                            if (z == 6)
                                            {
                                                context.Response.Write(row["Term II"].ToString());
                                                if (row["Term II"].ToString() == "0" || row["Term II"].ToString() == "0.00")
                                                    pending += Convert.ToDecimal(row["Term II"].ToString());
                                            }
                                            else if (z == 13)
                                            {
                                                context.Response.Write(pending.ToString());
                                            }
                                            else
                                                if (z < nomonth - 1)
                                                    context.Response.Write(row["Tuition"].ToString());
                                                else
                                                {
                                                    pending += Convert.ToDecimal(Convert.ToString(row["Tuition"]) == "" ? "0" : Convert.ToString(row["Tuition"]) == "NULL" ? "0" : Convert.ToString(row["Tuition"]));
                                                    context.Response.Write("-");
                                                }
                                            context.Response.Write("</Td>");
                                        }
                                        break;
                                    }
                                    else
                                    {
                                        context.Response.Write("<Td>");
                                        context.Response.Write(row[i].ToString());
                                        context.Response.Write("</Td>");
                                    }
                                }
                                context.Response.Write("</TR>");
                            }
                        }
                        context.Response.Write("</Table>");
                        context.Response.Write("</font>");
                        //context.Response.TransmitFile(Server.MapPath(".")+"\\Report_"+DateTime.Now+".xls");
                        context.Response.Flush();
                        context.Response.End();
                    }
                }
                else if (Request.QueryString["Name"].ToString() == "BankDeposit")
                {
                    BankDeposit(Convert.ToString(Request.QueryString["Heading"]));
                }
                else if (Request.QueryString["Name"].ToString() == "attendenceRegister")
                {
                    NormalExcelFile("0");
                }
                else if (Request.QueryString["Name"].ToString() == "Paid")
                {
                    PaidFeeExcelFile();
                }
                else if (Request.QueryString["Name"].ToString() == "Attendance")
                {
                    AttendanceExcelFile();
                }

                //else if (Request.QueryString["Name"].ToString() == "SecondaryGreenSheet")
                //{
                //    DownloadSecondaryGreensheet(Convert.ToString(Request.QueryString["Heading"]));
                //}
                else if (Request.QueryString["Name"].ToString() == "DownloadSecondaryGreensheet_original")
                {
                    DownloadSecondaryGreensheet_original(Convert.ToString(Request.QueryString["Heading"]));
                }
                else if (Request.QueryString["Name"].ToString() == "DownloadPrimaryGreensheets")
                {
                    DownloadPrimaryGreensheets(Convert.ToString(Request.QueryString["Heading"]));
                }
                else if (Request.QueryString["Name"].ToString() == "DownloadPrePrimaryGreensheets")
                {
                    DownloadPrePrimaryGreensheets(Convert.ToString(Request.QueryString["Heading"]));
                }
                else if (Request.QueryString["Name"].ToString() == "Birthday")
                {
                    NormalExcelFile("0");
                }
                else if (Request.QueryString["Name"].ToString() == "Activity")
                {
                    ActivityExcelFile("0");
                }
                else if (Request.QueryString["Name"].ToString() == "Daily Collection Register" || Request.QueryString["Name"].ToString() == "Tuition Paid Fee Register" || Request.QueryString["Name"].ToString() == "Computer Paid Fee Register")
                {
                    NormalExcelFile("0");
                }
                else if (Request.QueryString["Name"].ToString() == "Dance Paid Fee Register" || Request.QueryString["Name"].ToString() == "Bus Paid Fee Register" || Request.QueryString["Name"].ToString() == "Term Paid Fee Register")
                {
                    NormalExcelFile("0");
                }
                else if (Request.QueryString["Name"].ToString() == "Book Paid Fee Register" || Request.QueryString["Name"].ToString() == "Uniform Paid Fee Register")
                {
                    NormalExcelFile("0");
                }
                else if ( Request.QueryString["Name"].ToString() == "Miscellaneous Paid Fee Report")
                {
                    MiscellaneousNormalExcelFile("0");
                }
                else if (Request.QueryString["Name"].ToString() == "Other Paid Fee Register" || Request.QueryString["Name"].ToString() == "Exam Paid Fee Register" || Request.QueryString["Name"].ToString() == "Cheque Clear Register" || Request.QueryString["Name"].ToString() == "Cheque Bounce Register")
                {
                    NormalExcelFile("0");
                }
                else
                {
                    if (dt.Rows.Count > 0)
                    {
                        HttpContext context = HttpContext.Current;
                        context.Response.Clear();
                        context.Response.ClearContent();
                        context.Response.ClearHeaders();
                        context.Response.Buffer = true;
                        context.Response.ContentType = "application/vnd.ms-excel";
                        context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                        context.Response.AddHeader("content-disposition", "attachment;filename=PendingReport_" + DateTime.Now + ".xls");
                        context.Response.ContentEncoding = Encoding.UTF8;
                        context.Response.Charset = "";
                        // EnableViewState = false;
                        //Set Fonts 
                        context.Response.Write("<font style='font-size:12.0pt; font-family:Calibri;'>");
                        context.Response.Write("<BR><BR><BR>");
                        //Sets the table border, cell spacing, border color, font of the text, background, 
                        //foreground, font height 
                        OperationClass operation = new OperationClass();
                        string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");

                        context.Response.Write("<div align='center'  style='width:100%;font-weight:bold;  font-family:algerian;'><font size='16.0pt'>" + SchoolName.ToUpper() + "</font></div>");
                        context.Response.Write("<div align='center'  style='width:100%;font-weight:bold;'><font size='14.0pt' bold='true'>" + Convert.ToString(Request.QueryString["Heading"]) + " - " + DateTime.Today.ToString("dd/MM/yyyy") + "</font></div>");
                        context.Response.Write("<div align='center'  style='width:100%;font-weight:bold;'><font size='10.0pt'> Standard: " + Convert.ToString(dt.Rows[0]["Batch_code"]) + "/ " + Convert.ToString(dt.Rows[0]["division"]) + " - " + Convert.ToString(HttpContext.Current.Session["acadmicyear"]) + "</font></div>");

                        context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
                        // Check not to increase number of records more than 65k according to excel,03 
                        if (dt.Rows.Count <= 65536)
                        {
                            // Get DataTable Column's Header 
                            string[] array = { "RN", "Code", "Name", "Term II", "Upto " + Convert.ToString(Request.QueryString["strmonth"]) };
                            for (Int32 z = 0; z < array.Length; z++)
                            {
                                //Write in new column 

                                context.Response.Write("<Td>");
                                //Get column headers  and make it as bold in excel columns 
                                context.Response.Write("<B>");
                                context.Response.Write(array[z]);
                                context.Response.Write("</B>");
                                context.Response.Write("</Td>");

                            }
                            context.Response.Write("</TR>");
                            // Get DataTable Column's Row 

                            decimal total = 0, termtotal = 0;
                            foreach (DataRow row in dt.Rows)
                            {
                                string NoOfMonth = operation.ExecuteScalar4Command
                                    (
                    string.Format(@"select No_Month_Fees+(select isnull(sum(No_month_fees),0) from tblfeemaster where convert(varchar(10),applicant_no)='{1}' and acadmic_year={0} and fee_type=2) 'NoMonth' from tbladmissionfeemaster where applicant_type='{1}' and acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(row["code"])));

                                int MonthDiff = Convert.ToInt32(Request.QueryString["month"] == "" ? "0" : Request.QueryString["month"] == "null" ? "0" : Request.QueryString["month"]) - Convert.ToInt32(NoOfMonth == "" ? "0" : NoOfMonth == "null" ? "0" : NoOfMonth);
                                if (MonthDiff > 0)
                                {
                                    context.Response.Write("<TR>");

                                    for (int i = 0; i < array.Length; i++)
                                    {
                                        context.Response.Write("<Td>");
                                        switch (i)
                                        {
                                            case 0:
                                                context.Response.Write(row["RN"].ToString());
                                                break;
                                            case 1:
                                                context.Response.Write(row["code"].ToString());
                                                break;
                                            case 2:
                                                context.Response.Write(row["Name"].ToString());
                                                break;
                                            case 3:
                                                string termFEE = operation.ExecuteScalar4Command(string.Format(@"select 
(select isnull(sum(term_fee_II),0) term_fee_II from tblfeemaster a,tblbatchmaster b 
where a.batch_id=b.batch_id  and  a.acadmic_year={1} and convert(varchar,applicant_no)='{0}')
+(select isnull(sum(Term_Fee_II),0) Term_Fee_II from tbladmissionfeemaster a,tblbatchmaster b 
where a.batch_id=b.batch_id  and  a.acadmic_year={1} and applicant_type='{0}')", Convert.ToString(row["code"]), Convert.ToInt32(HttpContext.Current.Session["Year"])));

                                                context.Response.Write(Convert.ToString(Convert.ToDecimal(Convert.ToString(row["Term_FeeII"]) == "" ? "0" : Convert.ToString(row["Term_FeeII"]) == "null" ? "0" : row["Term_FeeII"]) - Convert.ToDecimal(termFEE == "" ? "0" : termFEE == "null" ? "0" : termFEE)));
                                                termtotal += Convert.ToDecimal(Convert.ToString(row["Term_FeeII"]) == "" ? "0" : Convert.ToString(row["Term_FeeII"]) == "null" ? "0" : row["Term_FeeII"]) - Convert.ToDecimal(termFEE == "" ? "0" : termFEE == "null" ? "0" : termFEE);
                                                break;
                                            case 4:
                                                context.Response.Write(Convert.ToString(Convert.ToDecimal(Convert.ToString(row["Tution_Fee"]) == "" ? "0" : Convert.ToString(row["Tution_Fee"]) == "null" ? "0" : row["Tution_Fee"]) * MonthDiff));
                                                total += Convert.ToDecimal(Convert.ToString(row["Tution_Fee"]) == "" ? "0" : Convert.ToString(row["Tution_Fee"]) == "null" ? "0" : row["Tution_Fee"]) * MonthDiff;
                                                break;
                                        }
                                        context.Response.Write("</Td>");
                                    }
                                    context.Response.Write("</TR>");
                                }

                            }
                            //total column
                            context.Response.Write("<TR>");
                            for (int t = 0; t < 5; t++)
                            {
                                context.Response.Write("<Td>");
                                if (t == 3)
                                    context.Response.Write(termtotal.ToString());
                                else if (t == 4)
                                    context.Response.Write(total.ToString());
                                else
                                    context.Response.Write("");
                                context.Response.Write("</Td>");
                            }
                            context.Response.Write("</TR>");
                        }
                        context.Response.Write("</Table>");
                        context.Response.Write("</font>");
                        //context.Response.TransmitFile(Server.MapPath(".")+"\\Report_"+DateTime.Now+".xls");
                        context.Response.Flush();
                        context.Response.End();
                    }
                }
            }
            else
            {
                if (Request.QueryString["Column"] != null)
                    NormalExcelFile(Request.QueryString["Column"].ToString());
                else
                    NormalExcelFile("0");
            }
        }
        else
        {
            if (Request.QueryString["Column"] != null)
                NormalExcelFile(Request.QueryString["Column"].ToString());
            else
            {
                if (Request.QueryString["Heading123"] != null)
                    NormalExcelFile1("0");
                else
                    NormalExcelFile("0");
            }

        }

    }
    private void MiscellaneousNormalExcelFile(string MinusColumn)
    {
        try
        {
            DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            // DataTable dt = (DataTable)HttpContext.Current.Session["feechat"];
            if (dt.Rows.Count > 0)
            {
                HttpContext context = HttpContext.Current;
                context.Response.Clear();
                context.Response.ClearContent();
                context.Response.ClearHeaders();
                context.Response.Buffer = true;
                context.Response.ContentType = "application/vnd.ms-excel";
                context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                context.Response.AddHeader("content-disposition", "attachment;filename=MiscellaneousPaidFeeReport_" + DateTime.Now + ".xls");
                context.Response.ContentEncoding = Encoding.UTF8;
                context.Response.Charset = "";
                context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
                context.Response.Write("<BR><BR><BR>");
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                context.Response.Write("<div align='center'  style='color:blue;width:100%;font-weight:bold;  font-family:algerian;'><font size='14.0pt'>" + SchoolName.ToUpper() + "</font></div>");
                context.Response.Write("<div align='center'  style='color:red;width:100%;font-weight:bold'><font size='12.0pt'>" + Convert.ToString(Request.QueryString["Heading"]) + " - " + DateTime.Today.ToString("dd/MM/yyyy") + "</font></div>");
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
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
                    context.Response.Write("</TR>");
                    foreach (DataRow row in dt.Rows)
                    {
                        context.Response.Write("<TR>");
                        for (int i = 0; i < ColumnNo; i++)
                        {
                            context.Response.Write("<Td>");
                            context.Response.Write(row[i].ToString());
                            context.Response.Write("</Td>");
                        }
                        context.Response.Write("</TR>");
                    }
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
    private void ActivityExcelFile(string p)
    {
        throw new NotImplementedException();
    }
    private void NormalExcelFileCurrencyDetails(string MinusColumn)
    {
        try
        {
            DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            DataTable dta = (DataTable)HttpContext.Current.Session["Cancel"];
            decimal Cash1 = 0, Cheque1 = 0;
            string date = (string)HttpContext.Current.Session["date"];
            if (dt.Rows.Count > 0)
            {
                HttpContext context = HttpContext.Current;
                context.Response.Clear();
                context.Response.ClearContent();
                context.Response.ClearHeaders();
                context.Response.Buffer = true;
                context.Response.ContentType = "application/vnd.ms-excel";
                context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                context.Response.AddHeader("content-disposition", "attachment;filename=Currency_Report_" + DateTime.Now + ".xls");
                context.Response.ContentEncoding = Encoding.UTF8;
                context.Response.Charset = "";
                context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
                context.Response.Write("<BR><BR><BR>");
                OperationClass operation = new OperationClass();
                string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
                string Acadmicyear = operation.ExecuteScalar4Command("select (acadmicyear) from tblcompanymaster where Isselected=1");
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                context.Response.Write("<div align='center'  style='width:100%; font-family:algerian;color:blue;font-size:20px;font-weight:bold;'>" + SchoolName.ToUpper() + "</div>");
                context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:13px;font-weight:bold;'>" + Address.ToUpper() + "</div>");
                context.Response.Write("<div align='center'  style='width:100%;font-family:Arial;font-size:14px;color:red;font-weight:bold;'>" + Convert.ToString(Request.QueryString["Heading"]) + " :- " + date + "</div>");
                //context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:15px;font-weight:bold;'>Academic Year:-" + Acadmicyear + "</div>");
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' class='data-table' style='font-size:10.0pt; font-family:Calibri; background:white;'> ");
                context.Response.Write("<tr><td align='center' colspan='10'><b>Currency Details Report</b></td></tr>");
                context.Response.Write("<TR>");

                decimal Total = 0, CancelTotal = 0, Cash = 0, Cheque = 0;
                if (dt.Rows.Count <= 65536)
                {
                    int ColumnNo = dt.Columns.Count;
                    if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                        ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
                    for (int i = 0; i < ColumnNo; i++)
                    {
                        context.Response.Write("<Td align='center'>");
                        context.Response.Write("<B>");
                        context.Response.Write(dt.Columns[i].ColumnName.ToUpper());
                        context.Response.Write("</B>");
                        context.Response.Write("</Td>");
                    }
                    context.Response.Write("</TR>");
                    foreach (DataRow row in dt.Rows)
                    {
                        context.Response.Write("<TR>");
                        for (int i = 0; i < ColumnNo; i++)
                        {
                            if (i == 8)
                            {
                                context.Response.Write("<Td>");
                                Total += Convert.ToDecimal(row[i]);
                            }
                            else
                                context.Response.Write("<Td style='text-align:left;'>");

                            if (Convert.ToString(row[7]).ToLower() == "cash" && i == 7)
                                Cash += Convert.ToDecimal(Convert.ToString(row[8]) == "" ? "0.00" : row[8]);
                            else if (Convert.ToString(row[7]).ToLower() == "cheque" && i == 7)
                                Cheque += Convert.ToDecimal(Convert.ToString(row[8]) == "" ? "0.00" : row[8]);
                            context.Response.Write(row[i].ToString());
                            context.Response.Write("</Td>");
                        }
                        context.Response.Write("</TR>");
                    }
                    context.Response.Write("<TR>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='8'>Total</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' >" + Total + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' ></Td>");
                    context.Response.Write("</TR>");
                }
                context.Response.Write("</Table>");

                if (dta != null)
                {
                    if (dta.Rows.Count > 0)
                    {
                        context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
                        if (dta.Rows.Count <= 65536)
                        {
                            int ColumnNo = dta.Columns.Count;
                            if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                                ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
                            for (int i = 0; i < ColumnNo; i++)
                            {
                                context.Response.Write("<Td>");
                                context.Response.Write("<B>");
                                context.Response.Write(dta.Columns[i].ColumnName.ToUpper());
                                context.Response.Write("</B>");
                                context.Response.Write("</Td>");
                            }
                            context.Response.Write("</TR>");
                            foreach (DataRow row in dta.Rows)
                            {
                                context.Response.Write("<TR>");
                                for (int i = 0; i < ColumnNo; i++)
                                {
                                    if (i == 9)
                                    {
                                        context.Response.Write("<Td>");
                                        CancelTotal += Convert.ToDecimal(row[i]);
                                    }
                                    else
                                        context.Response.Write("<Td style='text-align:left;'>");

                                    if (Convert.ToString(row[8]).ToLower() == "cash" && i == 8)
                                        Cash1 += Convert.ToDecimal(Convert.ToString(row[9]) == "" ? "0.00" : row[9]);
                                    else if (Convert.ToString(row[8]).ToLower() == "cheque" && i == 8)
                                        Cheque1 += Convert.ToDecimal(Convert.ToString(row[9]) == "" ? "0.00" : row[9]);

                                    context.Response.Write(row[i].ToString());
                                    context.Response.Write("</Td>");
                                }
                                context.Response.Write("</TR>");
                            }
                            context.Response.Write("<TR>");
                            context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + Cash1 + "</Td>");
                            context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='4'>Cheque&emsp;&emsp;" + Cheque1 + "</Td>");
                            context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Total&emsp;&emsp;" + CancelTotal + "</Td>");
                            context.Response.Write("</TR>");
                        }
                        context.Response.Write("</Table>");
                    }
                }

                context.Response.Write("</font>");
                context.Response.Flush();
                context.Response.End();

            }
        }
        catch (Exception ex)
        {

        }
    }

    private void NormalExcelFile(string MinusColumn)
    {
        try
        {
            DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            // DataTable dt = (DataTable)HttpContext.Current.Session["feechat"];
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
                context.Response.Write("<div align='center'  style='color:blue;width:100%;font-weight:bold;  font-family:algerian;'><font size='14.0pt'>" + SchoolName.ToUpper() + "</font></div>");
                context.Response.Write("<div align='center'  style='color:red;width:100%;font-weight:bold'><font size='12.0pt'>" + Convert.ToString(Request.QueryString["Heading"]) + " - " + DateTime.Today.ToString("dd/MM/yyyy") + "</font></div>");
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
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
                    context.Response.Write("</TR>");
                    foreach (DataRow row in dt.Rows)
                    {
                        context.Response.Write("<TR>");
                        for (int i = 0; i < ColumnNo; i++)
                        {
                            context.Response.Write("<Td>");
                            context.Response.Write(row[i].ToString());
                            context.Response.Write("</Td>");
                        }
                        context.Response.Write("</TR>");
                    }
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

    //private void NormalExcelFile(string MinusColumn)
    //{
    //    int imt = 0, imt1 = 0, imt2 = 0, imt3 = 0;
    //    try
    //    {
    //        DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
    //        string dates = (string)HttpContext.Current.Session["date"];
    //        if (dt.Rows.Count > 0)
    //        {
    //            HttpContext context = HttpContext.Current;
    //            context.Response.Clear();
    //            context.Response.ClearContent();
    //            context.Response.ClearHeaders();
    //            context.Response.Buffer = true;
    //            context.Response.ContentType = "application/vnd.ms-excel";
    //            context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
    //            context.Response.AddHeader("content-disposition", "attachment;filename=Report_" + Convert.ToString(Request.QueryString["Heading"]) + "_" + DateTime.Now + ".xls");
    //            context.Response.ContentEncoding = Encoding.UTF8;
    //            context.Response.Charset = "";
    //            context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
    //            context.Response.Write("<BR><BR><BR>");
    //            OperationClass operation = new OperationClass();
    //            DataTable dts = new DataTable();
    //            dts = operation.GetTable4Command("select upper(CompanyName) as CompanyName, Address,AcadmicYear from tblcompanymaster where Isselected=1");
    //            context.Response.Write("<div align='center'  style='width:100%; font-weight:bold; font-size:21px; font-family:algerian;'>" + Convert.ToString(dts.Rows[0]["CompanyName"]).ToUpper() + "</div>");
    //            context.Response.Write("<div align='center'  style='width:100%; font-size:14px;  font-weight:bold;'>" + Convert.ToString(dts.Rows[0]["Address"]) + "</div>");
    //            context.Response.Write("<div align='center'  style='width:100%; font-weight:bold; font-size:16px;'>" + Convert.ToString(Request.QueryString["Heading"]) + " :- " + dates + "</div>");
    //            context.Response.Write("<div align='center'  style='width:100%; font-weight:bold; font-size:14px;'> Acadmic-Year : " + Convert.ToString(dts.Rows[0]["AcadmicYear"]) + "</div>");
    //            context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' align='center' cellPadding='0' style='font-size:14px; font-family:Calibri; background:white; width:400px;'> <TR>");
    //            if (dt.Rows.Count <= 65536)
    //            {
    //                int ColumnNo = dt.Columns.Count;
    //                if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
    //                    ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
    //                if (Request.QueryString["Name"].ToString() == "Student Transfer List")
    //                {
    //                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' >Receipt No</Td>");
    //                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' >Student Code</Td>");
    //                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' >Name</Td>");
    //                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' >Std</Td>");
    //                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' >Roll No</Td>");
    //                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' >Total Fee</Td>");
    //                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' >Net Fee</Td>");
    //                }
    //                else
    //                {
    //                    for (int i = 0; i < ColumnNo; i++)
    //                    {
    //                        context.Response.Write("<Td style='text-align:center;' >");
    //                        context.Response.Write("<B>");
    //                        context.Response.Write(dt.Columns[i].ColumnName.ToUpper());
    //                        context.Response.Write("</B>");
    //                        context.Response.Write("</Td>");
    //                    }
    //                }
    //                context.Response.Write("</TR>");
    //                foreach (DataRow row in dt.Rows)
    //                {
    //                    if (Request.QueryString["Name"].ToString() == "Student Transfer List")
    //                    {
    //                        context.Response.Write("<TR>");
    //                        context.Response.Write("<Td style='text-align:left;'>" + Convert.ToString(row["Receipt_No"]) + "</Td>");
    //                        context.Response.Write("<Td style='text-align:left;'>" + Convert.ToString(row["Applicant_type"]) + "</Td>");
    //                        context.Response.Write("<Td style='text-align:left;'>" + Convert.ToString(row["Name"]) + "</Td>");
    //                        context.Response.Write("<Td style='text-align:left;'>" + Convert.ToString(row["Std"]) + "</Td>");
    //                        context.Response.Write("<Td style='text-align:left;'>" + Convert.ToString(row["Roll_Number"]) + "</Td>");
    //                        context.Response.Write("<Td style='text-align:left;'>" + Convert.ToString(row["Total_Fee"]) + "</Td>");
    //                        context.Response.Write("<Td style='text-align:left;'>" + Convert.ToString(row["Net_Fee"]) + "</Td>");
    //                        context.Response.Write("</TR>");
    //                    }
    //                    else
    //                    {
    //                        context.Response.Write("<TR>");
    //                        for (int i = 0; i < ColumnNo; i++)
    //                        {

    //                            #region BirthDay Register
    //                            if (Request.QueryString["Name"].ToString() == "Birthday")
    //                            {
    //                                if (i == 4 || i == 5)
    //                                {
    //                                    context.Response.Write("<Td style='text-align:right;'>");
    //                                    context.Response.Write(row[i].ToString());
    //                                    context.Response.Write("</Td>");
    //                                }
    //                                else
    //                                {
    //                                    context.Response.Write("<Td style='text-align:left;'>");
    //                                    context.Response.Write(row[i].ToString());
    //                                    context.Response.Write("</Td>");
    //                                }
    //                            }

    //                            #endregion

    //                            #region Daily Collectio Register
    //                            else if (Request.QueryString["Name"].ToString() == "Daily Collection Register")
    //                            {
    //                                if (i == 7 || i == 8)
    //                                {
    //                                    context.Response.Write("<Td style='text-align:right;'>");

    //                                    if (i != 7)
    //                                    {
    //                                        context.Response.Write(row[i].ToString());
    //                                    }
    //                                    else if (i == 7)
    //                                    {
    //                                        context.Response.Write(row[i].ToString());
    //                                        imt = Convert.ToInt32(Convert.ToDouble(row[i]));
    //                                    }
    //                                    context.Response.Write("</Td>");
    //                                }
    //                                else
    //                                {

    //                                    context.Response.Write("<Td style='text-align:left;'>");
    //                                    context.Response.Write(row[i].ToString());
    //                                    context.Response.Write("</Td>");

    //                                }
    //                            }
    //                            #endregion

    //                            #region Cheque
    //                            else if (Request.QueryString["Name"].ToString() == "Cheque Clear Register" || Request.QueryString["Name"].ToString() == "Cheque Bounce Register")
    //                            {
    //                                if (i == 8)
    //                                {

    //                                    context.Response.Write("<Td style='text-align:right;'>");
    //                                    context.Response.Write(row[i].ToString());
    //                                    imt += Convert.ToInt32(Convert.ToDouble(row[i]));
    //                                    context.Response.Write("</Td>");
    //                                }
    //                                else
    //                                {

    //                                    context.Response.Write("<Td style='text-align:left;'>");
    //                                    if (i == 8)
    //                                        context.Response.Write("'" + Convert.ToString(row[i]));
    //                                    else
    //                                        context.Response.Write(row[i].ToString());
    //                                    context.Response.Write("</Td>");
    //                                }
    //                            }
    //                            #endregion

    //                            #region Attendance
    //                            else if (Request.QueryString["Name"].ToString() == "Attendance Register")
    //                            {
    //                                context.Response.Write("<Td style='text-align:left;'>");
    //                                context.Response.Write(row[i].ToString());
    //                                context.Response.Write("</Td>");
    //                            }
    //                            #endregion

    //                            else
    //                            {
    //                                context.Response.Write("<Td style='text-align:left;'>");
    //                                context.Response.Write(row[i].ToString());
    //                                context.Response.Write("</Td>");
    //                            }

    //                        }
    //                        context.Response.Write("</TR>");
    //                    }
    //                }

    //                if (Request.QueryString["Name"].ToString() == "Tuition Paid Fee Register" || Request.QueryString["Name"].ToString() == "Computer Paid Fee Register")
    //                {
    //                    context.Response.Write("<TR>");
    //                    context.Response.Write("<TD colspan='6' style='Font-Weight:bold; text-align:right;'> Total Fees = &emsp; ");
    //                    context.Response.Write("</TD>");
    //                    context.Response.Write("<TD style='Font-Weight:bold; text-align:right;'>");
    //                    context.Response.Write(imt.ToString());
    //                    context.Response.Write(".00</TD>");
    //                    context.Response.Write("</TR>");
    //                }
    //                else if (Request.QueryString["Name"].ToString() == "Term Paid Fee Register")
    //                {
    //                    context.Response.Write("<TR>");
    //                    context.Response.Write("<TD colspan='5' style='Font-Weight:bold; text-align:right;'> Total Fees = &emsp; ");
    //                    context.Response.Write("</TD>");
    //                    context.Response.Write("<TD style='Font-Weight:bold; text-align:right;'>");
    //                    context.Response.Write(imt.ToString());
    //                    context.Response.Write(".00</TD>");
    //                    context.Response.Write("</TR>");
    //                }
    //                else if (Request.QueryString["Name"].ToString() == "Additional Paid Fee Register" || Request.QueryString["Name"].ToString() == "Other Paid Fee Register" || Request.QueryString["Name"].ToString() == "Book Paid Fee Register" || Request.QueryString["Name"].ToString() == "Uniform Paid Fee Register")
    //                {
    //                    context.Response.Write("<TR>");
    //                    context.Response.Write("<TD colspan='7' style='Font-Weight:bold; text-align:right;'> Total Fees = &emsp; ");
    //                    context.Response.Write("</TD>");
    //                    context.Response.Write("<TD style='Font-Weight:bold; text-align:right;'>");
    //                    context.Response.Write(imt.ToString());
    //                    context.Response.Write(".00</TD>");
    //                    context.Response.Write("</TR>");
    //                }
    //                else if (Request.QueryString["Name"].ToString() == "Cheque Clear Register" || Request.QueryString["Name"].ToString() == "Cheque Bounce Register")
    //                {
    //                    context.Response.Write("<TR>");
    //                    context.Response.Write("<TD colspan='8' style='Font-Weight:bold; text-align:right;'> Total Fees = &emsp; ");
    //                    context.Response.Write("</TD>");
    //                    context.Response.Write("<TD style='Font-Weight:bold; text-align:right;'>");
    //                    context.Response.Write(imt.ToString());
    //                    context.Response.Write(".00</TD>");
    //                    context.Response.Write("</TR>");
    //                }
    //                context.Response.Write("</Table>");
    //                context.Response.Write("</font>");
    //                //context.Response.Write("<Div style='width:100%; '>Created By :- &emsp;<b>" + HttpContext.Current.Session["Username"].ToString() + "</b></Div>");
    //                context.Response.Flush();
    //                context.Response.End();
    //            }
    //        }
    //    }
    //    catch (Exception e)
    //    {

    //    }
    //}

    private void NormalExcelFile1(string MinusColumn)
    {
        try
        {
            // DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            DataTable dt = (DataTable)HttpContext.Current.Session["feechat"];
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
                context.Response.Write("<div align='center'  style='color:blue;width:100%;font-weight:bold;  font-family:algerian;'><font size='14.0pt'>" + SchoolName.ToUpper() + "</font></div>");
                context.Response.Write("<div align='center'  style='color:red;width:100%;font-weight:bold'><font size='12.0pt'>" + Convert.ToString(Request.QueryString["Heading"]) + " - " + DateTime.Today.ToString("dd/MM/yyyy") + "</font></div>");
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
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
                    context.Response.Write("</TR>");
                    foreach (DataRow row in dt.Rows)
                    {
                        context.Response.Write("<TR>");
                        for (int i = 0; i < ColumnNo; i++)
                        {
                            context.Response.Write("<Td>");
                            context.Response.Write(row[i].ToString());
                            context.Response.Write("</Td>");
                        }
                        context.Response.Write("</TR>");
                    }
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

    private void PaidFeeExcelFile()
    {
        DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
        // DataTable dt = (DataTable)HttpContext.Current.Session["feechat"];
        OperationClass operation = new OperationClass();
        if (dt.Rows.Count > 0)
        {
            HttpContext context = HttpContext.Current;
            context.Response.Clear();
            context.Response.ClearContent();
            context.Response.ClearHeaders();
            context.Response.Buffer = true;
            context.Response.ContentType = "application/vnd.ms-excel";
            context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            context.Response.AddHeader("content-disposition", "attachment;filename=PaidReport_" + DateTime.Now + ".xls");
            context.Response.ContentEncoding = Encoding.UTF8;
            context.Response.Charset = "";
            // EnableViewState = false;
            //Set Fonts 
            context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
            context.Response.Write("<BR><BR><BR>");
            //Sets the table border, cell spacing, border color, font of the text, background, 
            //foreground, font height 

            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            context.Response.Write("<div align='center'  style='color:blue;width:100%;font-weight:bold;  font-family:algerian;'><font size='12.0pt'>" + SchoolName.ToUpper() + "</font></div>");
            context.Response.Write("<div align='center'  style='color:red;width:100%;font-weight:bold;'><font size='12.0pt'>" + Convert.ToString(Request.QueryString["Heading"]) + " - " + DateTime.Today.ToString("dd/MM/yyyy") + "</font></div>");

            context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
            // Check not to increase number of records more than 65k according to excel,03 
            if (dt.Rows.Count <= 65536)
            {
                // Get DataTable Column's Header 
                // foreach (DataColumn column in dt.Columns)
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    //Write in new column 
                    context.Response.Write("<Td>");
                    //Get column headers  and make it as bold in excel columns 
                    context.Response.Write("<B>");
                    context.Response.Write(dt.Columns[i].ColumnName);
                    context.Response.Write("</B>");
                    context.Response.Write("</Td>");
                }
                context.Response.Write("</TR>");
                // Get DataTable Column's Row 
                decimal GrandPaidFee = 0, GrandAdmission = 0, GrandTuition = 0, GrandTermI = 0, GrandAudioVisualFees = 0, GrandTermII = 0, GrandComputer = 0, GrandOther = 0;
                foreach (DataRow row in dt.Rows)
                {
                    //Write in new row 
                    context.Response.Write("<TR>");
                    //get month
                    string Month = "";
                    if (Convert.ToString(row["feetype"]) == "1" || Convert.ToString(row["feetype"]) == "2")
                    {
                        Int32 intMonth = Convert.ToInt32(Convert.ToString(row["NoMonth"]) == "" ? "0" : Convert.ToString(row["NoMonth"]));
                        if (Convert.ToString(row["Fee Type"]) == "Admission")
                        {
                            Month = operation.GetMonth(6);
                            for (int i = 0; i < intMonth; i++)
                            {
                                if (i == intMonth - 1)
                                {
                                    if (i + 6 != 6)
                                    {
                                        if (intMonth <= 6)
                                            Month = Month + "-" + operation.GetMonth(i + 6);
                                        else
                                            Month = Month + "-" + operation.GetMonth(i - 6);
                                    }
                                }
                            }
                        }
                        else
                        {

                            string NoofMonth = operation.ExecuteScalar4Command(
string.Format(@"select isnull(No_Month_Fees,0)
 from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c where b.batch_id=c.batch_id and convert(varchar,student_code)=applicant_type and ispassed=0 and b.acadmic_year={1} and isnull(iscancelled,0)=0 and student_code={0}", Convert.ToString(row["Code"]).Trim(), Convert.ToInt32(HttpContext.Current.Session["Year"])));

                            string NoofMonth_fee = operation.ExecuteScalar4Command(
        string.Format(@"select isnull(sum(No_Month_Fees),0)
 from tblfeemaster a,tblbatchmaster b where a.batch_id=b.batch_id and a.acadmic_year={1} and applicant_no={0} and receipt_no!={2}", Convert.ToString(row["Code"]).Trim(), Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(row["RN"])));

                            Month = "";
                            string PreviousMonth = Convert.ToString(Convert.ToInt32(NoofMonth == "" ? "0" : NoofMonth) + Convert.ToInt32(NoofMonth_fee == "" ? "0" : NoofMonth_fee));
                            intMonth = Convert.ToInt32(PreviousMonth == "0" ? "0" : PreviousMonth) + 6;
                            if (intMonth <= 6)
                            {
                                Month = operation.GetMonth(Convert.ToInt32(PreviousMonth == "0" ? "0" : PreviousMonth) + 6);
                                if (((Convert.ToInt32(PreviousMonth == "0" ? "0" : PreviousMonth) + 6) + (Convert.ToInt32(Convert.ToString(row["NoMonth"]) == "" ? "0" : Convert.ToString(row["NoMonth"])) - 1)) != Convert.ToInt32(PreviousMonth == "0" ? "0" : PreviousMonth) + 6)
                                    Month = Month + "-" + operation.GetMonth(Convert.ToInt32(PreviousMonth == "0" ? "0" : PreviousMonth) + 6 + Convert.ToInt32(Convert.ToString(row["NoMonth"]) == "" ? "0" : Convert.ToString(row["NoMonth"])) - 1);
                            }
                            else
                            {
                                Month = operation.GetMonth(intMonth);
                                int MonthNew = Convert.ToInt32(Convert.ToString(row["NoMonth"]) == "" ? "0" : Convert.ToString(row["NoMonth"]));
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
                    for (int i = 0; i < dt.Columns.Count - 7; i++)
                    {
                        context.Response.Write("<Td>");
                        if (i == dt.Columns.Count - 8)
                            if (Convert.ToString(row["cno"]) != "0")
                                context.Response.Write(Month + "-" + Convert.ToString(row["cno"]) + "-" + Convert.ToString(row["bank"]));
                            else
                                context.Response.Write(Month);
                        else
                            context.Response.Write(row[i].ToString());
                        context.Response.Write("</Td>");
                    }
                    //GrandAdmission += Convert.ToDecimal(row["Adm"]);
                    //GrandTuition += Convert.ToDecimal(row["Tuition"]);
                    //GrandTermI += Convert.ToDecimal(row["Term I"]);
                    //GrandAudioVisualFees += Convert.ToDecimal(row["AudioVisualFees"]);

                    GrandTermII += Convert.ToDecimal(row["Term II"]);
                    GrandComputer += Convert.ToDecimal(row["Com"]);
                    GrandOther += Convert.ToDecimal(row["other_fee"]);
                    GrandPaidFee += Convert.ToDecimal(row["Total"]);

                    context.Response.Write("</TR>");
                }
                //total cloumn values
                context.Response.Write("<TR>");
                for (int i = 0; i < dt.Columns.Count - 8; i++)
                {

                    switch (i)
                    {
                        case 5:
                            context.Response.Write("<Td colspan='6' align='center'>");
                            context.Response.Write("Total");
                            context.Response.Write("</Td>");
                            break;
                        case 6:
                            context.Response.Write("<Td>");
                            context.Response.Write(GrandAdmission.ToString());
                            context.Response.Write("</Td>");
                            break;
                        case 7:
                            context.Response.Write("<Td>");
                            context.Response.Write(GrandTuition.ToString());
                            context.Response.Write("</Td>");
                            break;
                        case 8:
                            context.Response.Write("<Td>");
                            context.Response.Write(GrandTermI.ToString());
                            context.Response.Write("</Td>");
                            break;
                        case 9:
                            context.Response.Write("<Td>");
                            context.Response.Write(GrandAudioVisualFees.ToString());
                            context.Response.Write("</Td>");
                            break;
                        case 10:
                            context.Response.Write("<Td>");
                            context.Response.Write(GrandTermII.ToString());
                            context.Response.Write("</Td>");
                            break;
                        case 11:
                            context.Response.Write("<Td>");
                            context.Response.Write(GrandComputer.ToString());
                            context.Response.Write("</Td>");
                            break;
                        case 12:
                            context.Response.Write("<Td>");
                            context.Response.Write(GrandOther.ToString());
                            context.Response.Write("</Td>");
                            break;
                        case 13:
                            context.Response.Write("<Td>");
                            context.Response.Write(GrandPaidFee.ToString());
                            context.Response.Write("</Td>");
                            break;
                    }

                }
                context.Response.Write("</TR>");
            }
            context.Response.Write("</Table>");
            context.Response.Write("</font>");
            //context.Response.TransmitFile(Server.MapPath(".")+"\\Report_"+DateTime.Now+".xls");
            context.Response.Flush();
            context.Response.End();
        }
    }

    private void AttendanceExcelFile()
    {
        try
        {
            DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            // DataTable dt = (DataTable)HttpContext.Current.Session["feechat"];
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
                // EnableViewState = false;
                //Set Fonts 
                context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
                context.Response.Write("<BR><BR><BR>");
                //Sets the table border, cell spacing, border color, font of the text, background, 
                //foreground, font height 
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                context.Response.Write("<div align='center'  style='color:blue;width:100%;font-weight:bold;  font-family:algerian;'><font size='12.0pt'>" + SchoolName.ToUpper() + "</font></div>");
                context.Response.Write("<div align='center'  style='color:red;width:100%;font-weight:bold;'><font size='12.0pt'>" + Convert.ToString(Request.QueryString["Heading"]) + " - " + dt.Rows[0]["class"].ToString() + "/" + dt.Rows[0]["division"].ToString() + " - " + DateTime.Today.ToString("dd/MM/yyyy") + "</font></div>");

                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
                // Check not to increase number of records more than 65k according to excel,03 

                // Check not to increase number of records more than 65k according to excel,03 
                if (dt.Rows.Count <= 65536)
                {
                    // Get DataTable Column's Header 
                    for (int z = 0; z < dt.Columns.Count - 5; z++)
                    {
                        //Write in new column 
                        context.Response.Write("<Td>");
                        //Get column headers  and make it as bold in excel columns 
                        context.Response.Write("<B>");
                        context.Response.Write(dt.Columns[z].ColumnName);
                        context.Response.Write("</B>");
                        context.Response.Write("</Td>");
                    }

                    //add additional columns
                    DataView dv = new DataView(dt, "", "", DataViewRowState.CurrentRows);
                    DataTable dtcolumns = dv.ToTable(true, "Date");
                    foreach (DataRow column in dtcolumns.Rows)
                    {
                        //Write in new column 
                        context.Response.Write("<Td>");
                        //Get column headers  and make it as bold in excel columns 
                        context.Response.Write("<B>");
                        context.Response.Write(column[0].ToString());
                        context.Response.Write("</B>");
                        context.Response.Write("</Td>");
                    }
                    context.Response.Write("</TR>");
                    // Get DataTable Column's Row 
                    DataTable dtrows = dv.ToTable(true, "RN", "GR", "Code", "Name");
                    foreach (DataRow row in dtrows.Rows)
                    {
                        //Write in new row 
                        context.Response.Write("<TR>");
                        for (int i = 0; i < dt.Columns.Count - 5; i++)
                        {
                            context.Response.Write("<Td>");
                            context.Response.Write(row[i].ToString());
                            context.Response.Write("</Td>");
                        }
                        //get vallue
                        foreach (DataRow rr in dtcolumns.Rows)
                        {
                            dv = new DataView(dt, "Date='" + rr[0].ToString() + "' and Code='" + row["code"].ToString() + "'", "", DataViewRowState.CurrentRows);
                            if (dv.Count > 0)
                            {
                                context.Response.Write("<Td>");
                                context.Response.Write(dv[0]["Y/N"].ToString().ToUpper());
                                context.Response.Write("</Td>");
                            }
                        }
                        context.Response.Write("</TR>");
                    }

                }
                context.Response.Write("</Table>");
                context.Response.Write("</font>");
                //context.Response.TransmitFile(Server.MapPath(".")+"\\Report_"+DateTime.Now+".xls");

                context.Response.Flush();
                context.Response.End();

            }
        }
        catch (Exception)
        {

        }
    }

    private void ActivityExcelFile()
    {
        try
        {
            DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            // DataTable dt = (DataTable)HttpContext.Current.Session["feechat"];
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
                // EnableViewState = false;
                //Set Fonts 
                context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
                context.Response.Write("<BR><BR><BR>");
                //Sets the table border, cell spacing, border color, font of the text, background, 
                //foreground, font height 
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                context.Response.Write("<div align='center'  style='color:blue;width:100%;font-weight:bold;  font-family:algerian;'><font size='12.0pt'>" + SchoolName.ToUpper() + "</font></div>");
                context.Response.Write("<div align='center'  style='color:red;width:100%;font-weight:bold;'><font size='12.0pt'>" + Convert.ToString(Request.QueryString["Heading"]) + " - " + dt.Rows[0]["class"].ToString() + "/" + dt.Rows[0]["division"].ToString() + " - " + DateTime.Today.ToString("dd/MM/yyyy") + "</font></div>");

                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
                // Check not to increase number of records more than 65k according to excel,03 

                // Check not to increase number of records more than 65k according to excel,03 
                if (dt.Rows.Count <= 65536)
                {
                    // Get DataTable Column's Header 
                    for (int z = 0; z < dt.Columns.Count - 5; z++)
                    {
                        //Write in new column 
                        context.Response.Write("<Td>");
                        //Get column headers  and make it as bold in excel columns 
                        context.Response.Write("<B>");
                        context.Response.Write(dt.Columns[z].ColumnName);
                        context.Response.Write("</B>");
                        context.Response.Write("</Td>");
                    }

                    //add additional columns
                    DataView dv = new DataView(dt, "", "", DataViewRowState.CurrentRows);
                    DataTable dtcolumns = dv.ToTable(true, "Date");
                    foreach (DataRow column in dtcolumns.Rows)
                    {
                        //Write in new column 
                        context.Response.Write("<Td>");
                        //Get column headers  and make it as bold in excel columns 
                        context.Response.Write("<B>");
                        context.Response.Write(column[0].ToString());
                        context.Response.Write("</B>");
                        context.Response.Write("</Td>");
                    }
                    context.Response.Write("</TR>");
                    // Get DataTable Column's Row 
                    DataTable dtrows = dv.ToTable(true, "RN", "GR", "Code", "Name");
                    foreach (DataRow row in dtrows.Rows)
                    {
                        //Write in new row 
                        context.Response.Write("<TR>");
                        for (int i = 0; i < dt.Columns.Count - 5; i++)
                        {
                            context.Response.Write("<Td>");
                            context.Response.Write(row[i].ToString());
                            context.Response.Write("</Td>");
                        }
                        //get vallue
                        foreach (DataRow rr in dtcolumns.Rows)
                        {
                            dv = new DataView(dt, "Date='" + rr[0].ToString() + "' and Code='" + row["code"].ToString() + "'", "", DataViewRowState.CurrentRows);
                            if (dv.Count > 0)
                            {
                                context.Response.Write("<Td>");
                                context.Response.Write(dv[0]["Y/N"].ToString().ToUpper());
                                context.Response.Write("</Td>");
                            }
                        }
                        context.Response.Write("</TR>");
                    }

                }
                context.Response.Write("</Table>");
                context.Response.Write("</font>");
                //context.Response.TransmitFile(Server.MapPath(".")+"\\Report_"+DateTime.Now+".xls");

                context.Response.Flush();
                context.Response.End();

            }
        }
        catch (Exception)
        {

        }
    }


    //[WebMethod]
    //public string DownloadSecondaryGreensheet(string HearderName)
    //{
    //    //try
    //    //{
    //    string semester = Request.QueryString[0];
    //    string subject = Request.QueryString[1];
    //    string BatchId = Request.QueryString[2];
    //    string standard = Request.QueryString[3];
    //    OperationClass operation = new OperationClass();
    //    string address = operation.ExecuteScalar4Command(string.Format(@"select address from tblcompanymaster where Isselected=1"));
    //    DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
    //    HttpContext context = HttpContext.Current;
    //    context.Response.Clear();
    //    context.Response.ClearContent();
    //    context.Response.ClearHeaders();
    //    context.Response.Buffer = true;
    //    context.Response.ContentType = "application/vnd.ms-excel";
    //    context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
    //    context.Response.AddHeader("content-disposition", "attachment;filename=SecondaryGreensheet.xls");
    //    context.Response.ContentEncoding = Encoding.UTF8;
    //    context.Response.Charset = "";
    //    context.Response.Write("<BR>");
    //    DataTable dtsubjecSem1 = new DataTable(); DataTable dtsubjecSem2 = new DataTable();
    //    string sqlsubject1 = ""; string sqlsubject2 = ""; string sqlsubject = "";

    //    if (subject == "")
    //        sqlsubject = string.Format(@"select distinct subjectcode,title from tblcoursemaster where semester={0} and batch_id={1} and class_id={2} and acadmic_year={3} order by subjectcode", semester, BatchId, standard, Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //    else
    //        sqlsubject = string.Format(@"select distinct subjectcode,title from tblcoursemaster where semester={0} and batch_id={1} and class_id={2} and title like '%{3}%' and acadmic_year={4} order by subjectcode", semester, BatchId, standard, subject, Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //    dtsubjecSem1 = operation.GetTable4Command(sqlsubject);
    //    //Sets the table border, cell spacing, border color, font of the text, background, 
    //    //foreground, font height 
    //    //Check not to increase number of records more than 65k according to excel,03
    //    if (dt.Rows.Count <= 65536)
    //    {
    //        context.Response.Write("<div align='center' style='width:100%;'><table><tr><td>");
    //        context.Response.Write("<img style='width:50px;height:50ox;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../images/ht.jpg")) + "\"/></td><td>");
    //        context.Response.Write("<font style='font-size:15.0pt; font-family:algerian;'>" + Convert.ToString(dt.Rows[0]["SchoolName"]).ToUpper() + "</font></td></tr></table></div>");
    //        context.Response.Write("<div align='center' style='width:100%;'><font style='font-size:13.0pt; font-family:arial;'>________________________________________________________________________________________________</font></div>");
    //        context.Response.Write("<div align='center' style='width:100%;'><font style='font-size:9.0pt; font-family:arial;'>" + Convert.ToString(dt.Rows[0]["SchoolAddress"]).ToUpper() + "</font></div>");
    //        context.Response.Write("<div align='center' style='width:100%;'><font style='font-size:14.0pt; font-family:arial;'><u>" + HearderName + "</u></font></div>");
    //        context.Response.Write("<div align='center' style='width:100%;'><font size='4px'> Std/Div.: " + Convert.ToString(dt.Rows[0]["Roman"]) + "/" + Convert.ToString(dt.Rows[0]["Division"]).ToUpper() + "\t\t YEAR: " + Convert.ToString(dt.Rows[0]["acadmicyear"]) + "\t\t  Sub.: " + Convert.ToString(dt.Rows[0]["subjecttitle"]).ToUpper() + "</font></div>");
    //        context.Response.Write("<font style='font-size:9.0pt; font-family:Calibri;'>");
    //        context.Response.Write("<Table border='1px' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:9.0pt; font-family:Calibri; background:white;'>");
    //        context.Response.Write("<tr>");
    //        context.Response.Write("<td rowspan='4' align='center' style='width:3%;'>SN</td><td rowspan='4' align='center' style='width:10%;'>NAME</td><td rowspan='4' align='center' style='width:10%;'>SUBJECT</td>");

    //        int termTotal1 = 0, termTotal2 = 0;
    //        int ss2 = 0, prac2 = 0, unit2 = 0, total2 = 0, prj2 = 0, oral2 = 0, written2 = 0, ddo2 = 0, maxallsubject = 0;
    //        int ss1 = 0, prac1 = 0, unit1 = 0, total1 = 0, prj1 = 0, oral1 = 0, written1 = 0, ddo1 = 0, maxtotal = 0, maxtotala = 0, maxtotalb = 0;
    //        decimal total = 0;
    //        DataView dvV = null;
    //        int maxsem1 = 0;
    //        dvV = new DataView(dt, "Exam1DayObserv<>'' and Exam2SelfStudy<>'' and Exam3UnitTest<>'' and Exam4Projects<>'' and Exam5Practical<>'' and Exam6Written<>'' and Exam7Oral<>''", "", DataViewRowState.CurrentRows);
    //        DataTable dtfiler = dvV.ToTable(true, "Student_Code", "Name", "RollNumber");
    //        for (int y = 0; y < dtfiler.Rows.Count; y++)
    //        {
    //            DataView dvdetails = new DataView(dt, "student_Code=" + Convert.ToString(dtfiler.Rows[y][0]), "", DataViewRowState.CurrentRows);
    //            for (int z = 0; z < dvdetails.ToTable().Rows.Count; z++)
    //            {
    //                decimal maxTotal = 0, average = 0;
    //                total = 0;
    //                DataTable dtnew = dvdetails.ToTable(true);
    //                if (dtnew != null && dtnew.Rows.Count > 0)
    //                {
    //                    DataTable dtmaxMarks = new DataTable();
    //                    if (y == 0)
    //                    {
    //                        if (semester == "1")
    //                            context.Response.Write("<tr><td  align='center' colspan='11' style='font-weight:bold;'>FIRST TERMINAL</td>");
    //                        else if (semester == "2")
    //                            context.Response.Write("<tr><td  align='center' colspan='11' style='font-weight:bold;'>SECOND TERMINAL</td>");
    //                        else if (semester == "3")
    //                            context.Response.Write("<tr><td  align='center' colspan='11' style='font-weight:bold;'>FIRST UNIT TEST</td>");
    //                        else if (semester == "4")
    //                            context.Response.Write("<tr><td  align='center' colspan='11' style='font-weight:bold;'>SECOND UNIT TEST</td>");
    //                        context.Response.Write("<td rowspan='3'>Total</td>");
    //                        context.Response.Write("<td rowspan='3'>Average</td>");
    //                        context.Response.Write("<td rowspan='3'>Grade</td>");
    //                        context.Response.Write("</tr>");
    //                        context.Response.Write("<tr>");
    //                        context.Response.Write("<td  align='center' colspan='5' style='font-weight:bold;'>FORMATIVE EVALUATION</td>");
    //                        context.Response.Write("<td  align='center' colspan='2' style='font-weight:bold;'>SUMMATIVE EVALUATION</td>");
    //                        context.Response.Write("<td  align='center' colspan='4' style='font-weight:bold;'>&nbsp;</td>");
    //                        context.Response.Write("</tr>");
    //                        context.Response.Write("<tr>");
    //                        context.Response.Write("<td>DDO</td> <td>SS</td><td>UT</td><td>PRO</td><td>PRACT</td><td>WRT</td><td>ORAL</td>");
    //                        context.Response.Write("<td>TOTAL(A)</td> <td>TOTAL(B)</td><td>C1=TOTAL(A+B)</td><td>GRADE</td>");
    //                        context.Response.Write("</tr>");
    //                    }
    //                    string sqlminmax = "";
    //                    termTotal1 = oral1 + written1 + prac1 + unit1 + ss1 + prj1;
    //                    context.Response.Write("</Tr>");
    //                    maxallsubject = 0;
    //                    DataTable dtsubwisemew = new DataTable();
    //                    for (int x = 0; x < dtsubjecSem1.Rows.Count; x++)
    //                    {
    //                        #region if sem1
    //                        if (dtsubjecSem1.Rows.Count > 0)
    //                        {
    //                            context.Response.Write("<TR>");
    //                            context.Response.Write("<Td align='center' style='width:3%;'>" + (y + 1).ToString() + "</Td>");                                                 //roll number td
    //                            context.Response.Write("<Td align='left' style='width:8%;'>" + dtfiler.Rows[y]["Name"].ToString() + "</Td>");
    //                            total = 0; total1 = 0; total2 = 0;
    //                            DataView dvsubjectwise = new DataView(dtnew, "subjecttitle='" + Convert.ToString(dtsubjecSem1.Rows[x][1]) + "'", "", DataViewRowState.CurrentRows);
    //                            dtsubwisemew = dvsubjectwise.ToTable();
    //                            if (dtsubwisemew != null && dtsubwisemew.Rows.Count > 0)
    //                            {
    //                                for (var m = 0; m < dtsubwisemew.Rows.Count; m++)
    //                                {
    //                                    context.Response.Write("<Td align='center' style='width:3%;'>" + Convert.ToString(dtsubjecSem1.Rows[x][1]) + "</Td>");
    //                                    #region for
    //                                    for (int i = 0; i < 11; i++)
    //                                    {
    //                                        switch (i)
    //                                        {
    //                                            case 0:
    //                                                context.Response.Write("<td align='center' style='width:3%;'>" + dtsubwisemew.Rows[m]["Exam1DayObserv"].ToString().ToUpper() + "</td> ");
    //                                                total1 += Convert.ToInt32(dtsubwisemew.Rows[m]["Exam1DayObserv"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam1DayObserv"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam1DayObserv"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam1DayObserv"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["Exam1DayObserv"].ToString());
    //                                                total += Convert.ToDecimal(dtsubwisemew.Rows[m]["Exam1DayObserv"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam1DayObserv"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam1DayObserv"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam1DayObserv"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["Exam1DayObserv"].ToString());
    //                                                break;
    //                                            case 1:
    //                                                context.Response.Write("<td align='center' style='width:3%;'>" + dtsubwisemew.Rows[m]["Exam2SelfStudy"].ToString().ToUpper() + "</td> ");
    //                                                total += Convert.ToDecimal(dtsubwisemew.Rows[m]["Exam2SelfStudy"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam2SelfStudy"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam2SelfStudy"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam2SelfStudy"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["Exam2SelfStudy"].ToString());
    //                                                total1 += Convert.ToInt32(dtsubwisemew.Rows[m]["Exam2SelfStudy"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam2SelfStudy"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam2SelfStudy"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam2SelfStudy"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["Exam2SelfStudy"].ToString());
    //                                                break;
    //                                            case 2:
    //                                                context.Response.Write("<td align='center' style='width:3%;'>" + dtsubwisemew.Rows[m]["Exam3UnitTest"].ToString().ToUpper() + "</td> ");
    //                                                total += Convert.ToDecimal(dtsubwisemew.Rows[m]["Exam3UnitTest"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam3UnitTest"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam3UnitTest"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam3UnitTest"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["Exam3UnitTest"].ToString());
    //                                                total1 += Convert.ToInt32(dtsubwisemew.Rows[m]["Exam3UnitTest"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam3UnitTest"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam3UnitTest"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam3UnitTest"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["Exam3UnitTest"].ToString());
    //                                                break;
    //                                            case 3:
    //                                                context.Response.Write("<td align='center' style='width:3%;'>" + dtsubwisemew.Rows[m]["Exam4Projects"].ToString().ToUpper() + "</td> ");
    //                                                total += Convert.ToDecimal(dtsubwisemew.Rows[m]["Exam4Projects"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam4Projects"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam4Projects"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam4Projects"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["Exam4Projects"].ToString());
    //                                                total1 += Convert.ToInt32(dtsubwisemew.Rows[m]["Exam4Projects"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam4Projects"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam4Projects"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam4Projects"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["Exam4Projects"].ToString());
    //                                                break;
    //                                            case 4:
    //                                                context.Response.Write("<td align='center' style='width:3%;'>" + dtsubwisemew.Rows[m]["Exam5Practical"].ToString().ToUpper() + "</td> ");
    //                                                total += Convert.ToDecimal(dtsubwisemew.Rows[m]["Exam5Practical"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam5Practical"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam5Practical"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam5Practical"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["Exam5Practical"].ToString());
    //                                                total1 += Convert.ToInt32(dtsubwisemew.Rows[m]["Exam5Practical"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam5Practical"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam5Practical"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam5Practical"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["Exam5Practical"].ToString());
    //                                                break;
    //                                            case 5:
    //                                                context.Response.Write("<td align='center' style='width:3%;'>" + dtsubwisemew.Rows[m]["Exam6Written"].ToString().ToUpper() + "</td> ");
    //                                                total += Convert.ToDecimal(dtsubwisemew.Rows[m]["Exam6Written"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam6Written"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam6Written"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam6Written"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["Exam6Written"].ToString());
    //                                                total2 += Convert.ToInt32(dtsubwisemew.Rows[m]["Exam6Written"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam6Written"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam6Written"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam6Written"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["Exam6Written"].ToString());
    //                                                break;
    //                                            case 6:
    //                                                context.Response.Write("<td align='center' style='width:3%;'>" + dtsubwisemew.Rows[m]["Exam7Oral"].ToString().ToUpper() + "</td> ");
    //                                                total1 += Convert.ToInt32(dtsubwisemew.Rows[m]["Exam7Oral"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam7Oral"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam7Oral"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam7Oral"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["Exam7Oral"].ToString());
    //                                                total += Convert.ToDecimal(dtsubwisemew.Rows[m]["Exam7Oral"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam7Oral"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam7Oral"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam7Oral"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["Exam7Oral"].ToString());
    //                                                break;
    //                                            case 7:
    //                                                if (total1.ToString() != "")
    //                                                    context.Response.Write("<td align='center' style='width:3%;'>" + total1 + "</td> ");
    //                                                else
    //                                                    context.Response.Write("<td align='center' style='width:3%;'>&NBSP;</td> ");
    //                                                break;
    //                                            case 8:
    //                                                if (total2.ToString() != "")
    //                                                    context.Response.Write("<td align='center' style='width:3%;'>" + total2 + "</td> ");
    //                                                else
    //                                                    context.Response.Write("<td align='center' style='width:3%;'>&NBSP;</td> ");
    //                                                break;
    //                                            case 9:
    //                                                maxtotal += Convert.ToInt32(total);
    //                                                maxallsubject += Convert.ToInt32(total);
    //                                                if (total.ToString() != "")
    //                                                    context.Response.Write("<td align='center' style='width:3%;'>" + total + "</td> ");
    //                                                else
    //                                                    context.Response.Write("<td align='center' style='width:3%;'>&NBSP;</td> ");
    //                                                break;
    //                                            case 10:
    //                                                string g = Getgradepoints(total, maxsem1 / 2, 0);
    //                                                if (g == "")
    //                                                    context.Response.Write("<td align='center' style='width:3%;'>&nbsp;</td> ");
    //                                                else
    //                                                    context.Response.Write("<td align='center' style='width:3%;'>" + g + "</td> ");
    //                                                break;
    //                                        }//switch
    //                                    }//for i
    //                                    context.Response.Write("<Td align='center' style='width:3%;'>" + maxallsubject + "</Td>");
    //                                    average = maxallsubject / 2;
    //                                    context.Response.Write("<Td align='center' style='width:3%;'>" + average + "</Td>");
    //                                    string grd = Getgradepoints(maxallsubject, maxsem1, 0);
    //                                    if (grd == "")
    //                                        context.Response.Write("<Td align='center' style='width:3%;'>&nbsp;</Td>");
    //                                    else
    //                                        context.Response.Write("<Td align='center' style='width:3%;'>" + grd + "</Td>");
    //                                    break;
    //                                    #endregion
    //                                }//for dtsubwisemew                                        
    //                            }//if dtsubwisemew null
    //                            else
    //                            {
    //                                context.Response.Write("<td>" + Convert.ToString(dtsubjecSem1.Rows[x][1]) + "</td>");
    //                                for (int i = 0; i < 10; i++)
    //                                    context.Response.Write("<td>-</td>");
    //                            }
    //                        }//if
    //                        #endregion
    //                    }//for
    //                    break;
    //                } //dtnew
    //            }//dvdetails
    //            context.Response.Write("</tr>");
    //        }//dtfiler
    //    }
    //    context.Response.Write("</Table>");
    //    context.Response.Write("</font>");
    //    context.Response.Flush();
    //    context.Response.End();

    //    //}
    //    //catch (Exception e)
    //    //{ 
    //    //}
    //    return "SecondaryGreensheet.xls";
    //}

    //    public void DownloadPrimaryGreensheet(string HeaderName)
    //    {
    //        string Heading = Request.QueryString[0];
    //        string name = Request.QueryString[1];
    //        string semester = Request.QueryString[2];       
    //        string BatchId = Request.QueryString[3];
    //        string standard = Request.QueryString[4];
    //        string division = Request.QueryString[5];
    //        try
    //        {
    //            OperationClass operation = new OperationClass();
    //            string address = operation.ExecuteScalar4Command(string.Format(@"select address from tblcompanymaster where Isselected=1"));
    //            DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
    //            HttpContext context = HttpContext.Current;
    //            context.Response.Clear();
    //            context.Response.ClearContent();
    //            context.Response.ClearHeaders();
    //            context.Response.Buffer = true;
    //            context.Response.ContentType = "application/vnd.ms-excel";
    //            context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
    //            context.Response.AddHeader("content-disposition", "attachment;filename=PrimaryGreensheet_" + DateTime.Now + ".xls");
    //            context.Response.ContentEncoding = Encoding.UTF8;
    //            context.Response.Charset = "";
    //            context.Response.Write("<BR>");
    //            //Sets the table border, cell spacing, border color, font of the text, background, 
    //            //foreground, font height 
    //            // Check not to increase number of records more than 65k according to excel,03 
    //            if (dt.Rows.Count <= 65536)
    //            {
    //                context.Response.Write("<div align='center' style='width:100%;font-weight:bold;'><table><tr><td colspan='36' align='center'>");
    //                context.Response.Write("<font style='font-size:15.0pt; font-family:arial;'>" + Convert.ToString(dt.Rows[0]["SchoolName"]).ToUpper() + "</font></td></tr></table></div>");
    //                context.Response.Write("<div align='center' style='width:100%;font-weight:bold;'><font size='4px'>STD.:" + Convert.ToString(dt.Rows[0]["Roman"]) + "\t\t DIV.:" + Convert.ToString(dt.Rows[0]["division"]) + "\t\tACADEMIC YEAR " + Convert.ToString(dt.Rows[0]["acadmicyear"]) + "</font></div>");

    //                //first column
    //                context.Response.Write("<font style='font-size:6.0pt; font-family:Calibri;'>");

    //                context.Response.Write("<Table border='1px' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:8.0pt; font-family:Calibri; background:white;width:100%;'><TR>");
    //                context.Response.Write("<Td align='center' rowspan='4'>");
    //                context.Response.Write("Roll No");
    //                context.Response.Write("</Td>");
    //                context.Response.Write("<Td align='center' rowspan='4' >");
    //                context.Response.Write("GR NO");
    //                context.Response.Write("</Td>");
    //                context.Response.Write("<Td rowspan='4' align='center'>");
    //                context.Response.Write("NAME");
    //                context.Response.Write("</Td>");
    //                context.Response.Write("<Td rowspan='3' align='center'");
    //                context.Response.Write("Subject");
    //                context.Response.Write("</Td>");
    //                context.Response.Write(" <td colspan='14' align='center' style='font-weight: bold' >First Semester</td>");
    //                context.Response.Write("<td colspan='14' style='font-weight: bold' align='center'>Second Semester</td>");
    //                context.Response.Write(" <td rowspan='3' align='center'>Grand<br />Total<br />c1+c2</td><td rowspan='3' align='center'>Grade</td>");
    //                context.Response.Write("<td rowspan='3' align='center'>Remark</td><td rowspan='3' align='center'>Computer</td>");
    //                context.Response.Write("</TR>");
    //                context.Response.Write("<TR>");
    //                context.Response.Write("<td colspan='9' align='center'>Formative Evaluation</td><td colspan='3' align='center'>Summative Evaluation</td>");
    //                context.Response.Write(" <td rowspan='2' align='center'>C1<br />Total<br />(A+B)</td><td rowspan='2' align='center'>Grade</td>");
    //                context.Response.Write("<td colspan='9' align='center'>Formative Evaluation</td><td colspan='3' align='center'>Summative Evaluation</td>");
    //                context.Response.Write(" <td rowspan='2' align='center'>C2<br />Total<br />(A+B)</td><td rowspan='2' align='center'>Grade</td>");
    //                context.Response.Write("</TR>");
    //                context.Response.Write("<TR>");
    //                DataTable dtExam = operation.GetTable4Command(string.Format(@"select Exam_id,exam,keyword from dbo.tblexammaster where exam_id between 8 and 17  order by exam_id"));
    //                if (dtExam.Rows.Count > 0)
    //                {
    //                    for (int k = 0; k < 2; k++)
    //                    {
    //                        for (int i = 0; i < 8; i++)
    //                        {
    //                            context.Response.Write("<Td align='center'>");
    //                            context.Response.Write(Convert.ToString(dtExam.Rows[i]["keyword"]).ToUpper().Trim());
    //                            context.Response.Write("</Td>");
    //                        }
    //                        context.Response.Write("<Td align='center'>");
    //                        context.Response.Write("Total<br/>(A)");
    //                        context.Response.Write("</Td>");
    //                        for (int i = 0; i < 10; i++)
    //                        {
    //                            if (Convert.ToString(dtExam.Rows[i]["Exam_id"]) == "16" || Convert.ToString(dtExam.Rows[i]["Exam_id"]) == "17")
    //                            {
    //                                context.Response.Write("<Td align='center'>");
    //                                context.Response.Write(Convert.ToString(dtExam.Rows[i]["keyword"]).ToUpper().Trim());
    //                                context.Response.Write("</Td>");
    //                            }
    //                        }
    //                        context.Response.Write("<Td align='center'>");
    //                        context.Response.Write("Total<br/>(B)");
    //                        context.Response.Write("</Td>");
    //                    }
    //                }
    //                context.Response.Write("</TR>");

    //                context.Response.Write("<TR>");
    //                context.Response.Write("<TD>");
    //                context.Response.Write("Max Marks");
    //                context.Response.Write("</TD>");
    //                decimal total_a = 0, total_b = 0;
    //                for (int k = 0; k < 2; k++)
    //                {
    //                    context.Response.Write("<Td align='center'>");
    //                    string DDO = dt.Rows[0]["Exam8DayObservMax"].ToString() == "" ? "0" : dt.Rows[0]["Exam8DayObservMax"].ToString() == "null" ? "0" : dt.Rows[0]["Exam8DayObservMax"].ToString().ToUpper() == "NA" ? "0" : dt.Rows[0]["Exam8DayObservMax"].ToString();
    //                    context.Response.Write(DDO);
    //                    context.Response.Write("</Td>");
    //                    context.Response.Write("<Td align='center'>");
    //                    string OW = dt.Rows[0]["Exam9OralWorkMax"].ToString() == "" ? "0" : dt.Rows[0]["Exam9OralWorkMax"].ToString() == "null" ? "0" : dt.Rows[0]["Exam9OralWorkMax"].ToString().ToUpper() == "NA" ? "0" : dt.Rows[0]["Exam9OralWorkMax"].ToString();
    //                    context.Response.Write(OW);
    //                    context.Response.Write("</Td>");
    //                    context.Response.Write("<Td align='center'>");
    //                    string PE = dt.Rows[0]["Exam10PractExeperienceMax"].ToString() == "" ? "0" : dt.Rows[0]["Exam10PractExeperienceMax"].ToString() == "null" ? "0" : dt.Rows[0]["Exam10PractExeperienceMax"].ToString().ToUpper() == "NA" ? "0" : dt.Rows[0]["Exam10PractExeperienceMax"].ToString();
    //                    context.Response.Write(PE);
    //                    context.Response.Write("</Td>");
    //                    context.Response.Write("<Td align='center'>");
    //                    string AC = dt.Rows[0]["Exam11ActivityMax"].ToString() == "" ? "0" : dt.Rows[0]["Exam11ActivityMax"].ToString() == "null" ? "0" : dt.Rows[0]["Exam11ActivityMax"].ToString().ToUpper() == "NA" ? "0" : dt.Rows[0]["Exam11ActivityMax"].ToString();
    //                    context.Response.Write(AC);
    //                    context.Response.Write("</Td>");
    //                    context.Response.Write("<Td align='center'>");
    //                    string PRO = dt.Rows[0]["Exam12ProjectMax"].ToString() == "" ? "0" : dt.Rows[0]["Exam12ProjectMax"].ToString() == "null" ? "0" : dt.Rows[0]["Exam12ProjectMax"].ToString().ToUpper() == "NA" ? "0" : dt.Rows[0]["Exam12ProjectMax"].ToString();
    //                    context.Response.Write(PRO);
    //                    context.Response.Write("</Td>");
    //                    context.Response.Write("<Td align='center'>");
    //                    string TOB = dt.Rows[0]["Exam13TxtOpenBkMax"].ToString() == "" ? "0" : dt.Rows[0]["Exam13TxtOpenBkMax"].ToString() == "null" ? "0" : dt.Rows[0]["Exam13TxtOpenBkMax"].ToString().ToUpper() == "NA" ? "0" : dt.Rows[0]["Exam13TxtOpenBkMax"].ToString();
    //                    context.Response.Write(TOB);
    //                    context.Response.Write("</Td>");
    //                    context.Response.Write("<Td align='center'>");
    //                    string HCW = dt.Rows[0]["Exam14HmClswrkMax"].ToString() == "" ? "0" : dt.Rows[0]["Exam14HmClswrkMax"].ToString() == "null" ? "0" : dt.Rows[0]["Exam14HmClswrkMax"].ToString().ToUpper() == "NA" ? "0" : dt.Rows[0]["Exam14HmClswrkMax"].ToString();
    //                    context.Response.Write(HCW);
    //                    context.Response.Write("</Td>");
    //                    context.Response.Write("<Td align='center'>");
    //                    string OTH = dt.Rows[0]["Exam15OthersMax"].ToString() == "" ? "0" : dt.Rows[0]["Exam15OthersMax"].ToString() == "null" ? "0" : dt.Rows[0]["Exam15OthersMax"].ToString().ToUpper() == "NA" ? "0" : dt.Rows[0]["Exam15OthersMax"].ToString();
    //                    context.Response.Write(OTH);
    //                    context.Response.Write("</Td>");

    //                    total_a = Convert.ToDecimal(DDO) + Convert.ToDecimal(OW) + Convert.ToDecimal(PE) + Convert.ToDecimal(AC) + Convert.ToDecimal(PRO) + Convert.ToDecimal(TOB) + Convert.ToDecimal(HCW) + Convert.ToDecimal(OTH);
    //                    context.Response.Write("<Td align='center'>");
    //                    context.Response.Write(total_a);
    //                    context.Response.Write("</Td>");

    //                    context.Response.Write("<Td align='center'>");
    //                    string THE = dt.Rows[0]["Exam16TheoryMax"].ToString() == "" ? "0" : dt.Rows[0]["Exam16TheoryMax"].ToString() == "null" ? "0" : dt.Rows[0]["Exam16TheoryMax"].ToString().ToUpper() == "NA" ? "0" : dt.Rows[0]["Exam16TheoryMax"].ToString();
    //                    context.Response.Write(THE);
    //                    context.Response.Write("</Td>");

    //                    context.Response.Write("<Td align='center'>");
    //                    string OP = dt.Rows[0]["Exam17OralPracMax"].ToString() == "" ? "0" : dt.Rows[0]["Exam17OralPracMax"].ToString() == "null" ? "0" : dt.Rows[0]["Exam17OralPracMax"].ToString().ToUpper() == "NA" ? "0" : dt.Rows[0]["Exam17OralPracMax"].ToString();
    //                    context.Response.Write(OP);
    //                    context.Response.Write("</Td>");
    //                    total_b = Convert.ToDecimal(Convert.ToDecimal(THE) + Convert.ToDecimal(OP));
    //                    context.Response.Write("<Td align='center'>");
    //                    context.Response.Write(total_b);
    //                    context.Response.Write("</Td>");
    //                    context.Response.Write("<Td align='center'>");
    //                    context.Response.Write(total_a + total_b);
    //                    context.Response.Write("</Td>");
    //                    context.Response.Write("<Td align='center'>");
    //                    context.Response.Write("");
    //                    context.Response.Write("</Td>");
    //                }
    //                for (int k = 0; k < 4; k++)
    //                {
    //                    if (k == 0)
    //                    {
    //                        context.Response.Write("<Td align='center' >");
    //                        context.Response.Write(2 * (total_a + total_b));
    //                        context.Response.Write("</Td>");
    //                    }
    //                    else
    //                    {
    //                        context.Response.Write("<Td align='center' >");
    //                        context.Response.Write("");
    //                        context.Response.Write("</Td>");
    //                    }
    //                }
    //                context.Response.Write("</TR>");
    //                DataTable dtsubject = operation.GetTable4Command(string.Format(@"select distinct subject_id,subjectcode,title from tblcoursemaster a,tblclassmaster b
    //where a.class_id=b.class_id and a.batch_id={0} and a.acadmic_year={1} and b.Class_Name='{2}' and semester=1 and exam=10  
    //order by subject_id", dt.Rows[0]["BatchID"].ToString(), Convert.ToString(HttpContext.Current.Session["Year"]), dt.Rows[0]["ClassName"].ToString()));
    //                int rowspan = 9;
    //                if (dtsubject.Rows.Count > 0)
    //                    rowspan = dtsubject.Rows.Count;

    //                DataView dvstudent = new DataView(dt);//Filter dt datatable with student code only.
    //                foreach (DataRow row in dvstudent.ToTable(true, "student_code", "rollnumber", "GRNumber", "Name").Rows)
    //                {
    //                    decimal MaxMarks = 0;
    //                    for (int z = 0; z < dtsubject.Rows.Count; z++)
    //                    {
    //                        int FirstCount = 0, SecountCount = 0;
    //                        decimal total_b1 = 0, total_ab1 = 0, total_b2 = 0, total_ab2 = 0, grandTot = 0;
    //                        string grd = "";
    //                        context.Response.Write("<TR>");//Start Student
    //                        if (z == 0)
    //                        {
    //                            context.Response.Write("<Td align='center' rowspan='" + rowspan + "' valign='middle'>");
    //                            context.Response.Write(Convert.ToString(row["rollnumber"]));
    //                            context.Response.Write("</Td>");

    //                            context.Response.Write("<Td align='center'  rowspan='" + rowspan + "' valign='middle'>");
    //                            context.Response.Write(Convert.ToString(row["GRNumber"]));
    //                            context.Response.Write("</Td>");

    //                            context.Response.Write("<Td align='center' rowspan='" + rowspan + "' valign='middle'>");
    //                            context.Response.Write(Convert.ToString(row["Name"]));
    //                            context.Response.Write("</Td>");
    //                        }
    //                        DataView dvstudent1 = new DataView(dt, "subjecttitle='" + dtsubject.Rows[z]["title"].ToString() + "' and student_code=" + row["student_code"], "", DataViewRowState.CurrentRows);//Filter dt datatable with student code only.

    //                        context.Response.Write("<Td align='center'>");
    //                        context.Response.Write(dtsubject.Rows[z]["title"].ToString());
    //                        context.Response.Write("</Td>");
    //                        foreach (DataRow rows in dvstudent1.ToTable().Rows)
    //                        {
    //                            string semester = Convert.ToString(rows["semester"]);

    //                            MaxMarks = Convert.ToDecimal(
    //               Convert.ToDecimal(rows["Exam8DayObservMax"].ToString() == "" ? "0" : rows["Exam8DayObservMax"].ToString() == "null" ? "0" : rows["Exam8DayObservMax"].ToString().ToUpper() == "NA" ? "0" : rows["Exam8DayObservMax"]) +
    //               Convert.ToDecimal(rows["Exam9OralWorkMax"].ToString() == "" ? "0" : rows["Exam9OralWorkMax"].ToString() == "null" ? "0" : rows["Exam9OralWorkMax"].ToString().ToUpper() == "NA" ? "0" : rows["Exam9OralWorkMax"]) +
    //               Convert.ToDecimal(rows["Exam10PractExeperienceMax"].ToString() == "" ? "0" : rows["Exam10PractExeperienceMax"].ToString() == "null" ? "0" : rows["Exam10PractExeperienceMax"].ToString().ToUpper() == "NA" ? "0" : rows["Exam10PractExeperienceMax"]) +
    //               Convert.ToDecimal(rows["Exam11ActivityMax"].ToString() == "" ? "0" : rows["Exam11ActivityMax"].ToString() == "null" ? "0" : rows["Exam11ActivityMax"].ToString().ToUpper() == "NA" ? "0" : rows["Exam11ActivityMax"]) +
    //               Convert.ToDecimal(rows["Exam12ProjectMax"].ToString() == "" ? "0" : rows["Exam12ProjectMax"].ToString() == "null" ? "0" : rows["Exam12ProjectMax"].ToString().ToUpper() == "NA" ? "0" : rows["Exam12ProjectMax"]) +
    //               Convert.ToDecimal(rows["Exam13TxtOpenBkMax"].ToString() == "" ? "0" : rows["Exam13TxtOpenBkMax"].ToString() == "null" ? "0" : rows["Exam13TxtOpenBkMax"].ToString().ToUpper() == "NA" ? "0" : rows["Exam13TxtOpenBkMax"]) +
    //               Convert.ToDecimal(rows["Exam14HmClswrkMax"].ToString() == "" ? "0" : rows["Exam14HmClswrkMax"].ToString() == "null" ? "0" : rows["Exam14HmClswrkMax"].ToString().ToUpper() == "NA" ? "0" : rows["Exam14HmClswrkMax"]) +
    //               Convert.ToDecimal(rows["Exam15OthersMax"].ToString() == "" ? "0" : rows["Exam15OthersMax"].ToString() == "null" ? "0" : rows["Exam15OthersMax"].ToString().ToUpper() == "NA" ? "0" : rows["Exam15OthersMax"]) +
    //               Convert.ToDecimal(rows["Exam16TheoryMax"].ToString() == "" ? "0" : rows["Exam16TheoryMax"].ToString() == "null" ? "0" : rows["Exam16TheoryMax"].ToString().ToUpper() == "NA" ? "0" : rows["Exam16TheoryMax"]) +
    //               Convert.ToDecimal(rows["Exam17OralPracMax"].ToString() == "" ? "0" : rows["Exam17OralPracMax"].ToString() == "null" ? "0" : rows["Exam17OralPracMax"].ToString().ToUpper() == "NA" ? "0" : rows["Exam17OralPracMax"]));
    //                            for (int y = 0; y < 14; y++)
    //                            {
    //                                context.Response.Write("<Td align='center'>");
    //                                if (semester == "1")
    //                                {
    //                                    FirstCount++;
    //                                    switch (y)
    //                                    {
    //                                        case 0:
    //                                            context.Response.Write(Convert.ToString(rows["Exam8DayObserv"].ToString() == "" ? "0" : rows["Exam8DayObserv"].ToString() == "null" ? "0" : rows["Exam8DayObserv"].ToString().ToUpper() == "NA" ? "0" : rows["Exam8DayObserv"]));
    //                                            break;
    //                                        case 1:
    //                                            context.Response.Write(Convert.ToString(rows["Exam9OralWork"].ToString() == "" ? "0" : rows["Exam9OralWork"].ToString() == "null" ? "0" : rows["Exam9OralWork"].ToString().ToUpper() == "NA" ? "0" : rows["Exam9OralWork"]));
    //                                            break;
    //                                        case 2:
    //                                            context.Response.Write(Convert.ToString(rows["Exam10PractExeperience"].ToString() == "" ? "0" : rows["Exam10PractExeperience"].ToString() == "null" ? "0" : rows["Exam10PractExeperience"].ToString().ToUpper() == "NA" ? "0" : rows["Exam10PractExeperience"]));
    //                                            break;
    //                                        case 3:
    //                                            context.Response.Write(Convert.ToString(rows["Exam11Activity"].ToString() == "" ? "0" : rows["Exam11Activity"].ToString() == "null" ? "0" : rows["Exam11Activity"].ToString().ToUpper() == "NA" ? "0" : rows["Exam11Activity"]));
    //                                            break;
    //                                        case 4:
    //                                            context.Response.Write(Convert.ToString(rows["Exam12Project"].ToString() == "" ? "0" : rows["Exam12Project"].ToString() == "null" ? "0" : rows["Exam12Project"].ToString().ToUpper() == "NA" ? "0" : rows["Exam12Project"]));
    //                                            break;
    //                                        case 5:
    //                                            context.Response.Write(Convert.ToString(rows["Exam13TxtOpenBk"].ToString() == "" ? "0" : rows["Exam8DayObserv"].ToString() == "null" ? "0" : rows["Exam13TxtOpenBk"].ToString().ToUpper() == "NA" ? "0" : rows["Exam13TxtOpenBk"]));
    //                                            break;
    //                                        case 6:
    //                                            context.Response.Write(Convert.ToString(rows["Exam14HmClswrk"].ToString() == "" ? "0" : rows["Exam14HmClswrk"].ToString() == "null" ? "0" : rows["Exam14HmClswrk"].ToString().ToUpper() == "NA" ? "0" : rows["Exam14HmClswrk"]));
    //                                            break;
    //                                        case 7:
    //                                            context.Response.Write(Convert.ToString(rows["Exam15Others"].ToString() == "" ? "0" : rows["Exam15Others"].ToString() == "null" ? "0" : rows["Exam15Others"].ToString().ToUpper() == "NA" ? "0" : rows["Exam15Others"]));
    //                                            break;
    //                                        case 8:
    //                                            total_ab1 = Convert.ToDecimal(rows["Exam8DayObserv"].ToString() == "" ? "0" : rows["Exam8DayObserv"].ToString() == "null" ? "0" : rows["Exam8DayObserv"].ToString().ToUpper() == "NA" ? "0" : rows["Exam8DayObserv"]) +
    //        Convert.ToDecimal(rows["Exam9OralWork"].ToString() == "" ? "0" : rows["Exam9OralWork"].ToString() == "null" ? "0" : rows["Exam9OralWork"].ToString().ToUpper() == "NA" ? "0" : rows["Exam9OralWork"]) +
    //        Convert.ToDecimal(rows["Exam10PractExeperience"].ToString() == "" ? "0" : rows["Exam10PractExeperience"].ToString() == "null" ? "0" : rows["Exam10PractExeperience"].ToString().ToUpper() == "NA" ? "0" : rows["Exam10PractExeperience"]) +
    //        Convert.ToDecimal(rows["Exam11Activity"].ToString() == "" ? "0" : rows["Exam11Activity"].ToString() == "null" ? "0" : rows["Exam11Activity"].ToString().ToUpper() == "NA" ? "0" : rows["Exam11Activity"]) +
    //        Convert.ToDecimal(rows["Exam12Project"].ToString() == "" ? "0" : rows["Exam12Project"].ToString() == "null" ? "0" : rows["Exam12Project"].ToString().ToUpper() == "NA" ? "0" : rows["Exam12Project"]) +
    //        Convert.ToDecimal(rows["Exam13TxtOpenBk"].ToString() == "" ? "0" : rows["Exam13TxtOpenBk"].ToString() == "null" ? "0" : rows["Exam13TxtOpenBk"].ToString().ToUpper() == "NA" ? "0" : rows["Exam13TxtOpenBk"]) +
    //        Convert.ToDecimal(rows["Exam14HmClswrk"].ToString() == "" ? "0" : rows["Exam14HmClswrk"].ToString() == "null" ? "0" : rows["Exam14HmClswrk"].ToString().ToUpper() == "NA" ? "0" : rows["Exam14HmClswrk"]) +
    //        Convert.ToDecimal(rows["Exam15Others"].ToString() == "" ? "0" : rows["Exam15Others"].ToString() == "null" ? "0" : rows["Exam15Others"].ToString().ToUpper() == "NA" ? "0" : rows["Exam15Others"]);
    //                                            context.Response.Write(total_ab1);

    //                                            break;
    //                                        case 9:
    //                                            context.Response.Write(Convert.ToString(rows["Exam16Theory"].ToString() == "" ? "0" : rows["Exam16Theory"].ToString() == "null" ? "0" : rows["Exam16Theory"].ToString().ToUpper() == "NA" ? "0" : rows["Exam16Theory"]));
    //                                            break;
    //                                        case 10:
    //                                            context.Response.Write(Convert.ToString(rows["Exam17OralPrac"].ToString() == "" ? "0" : rows["Exam17OralPrac"].ToString() == "null" ? "0" : rows["Exam17OralPrac"].ToString().ToUpper() == "NA" ? "0" : rows["Exam17OralPrac"]));
    //                                            break;
    //                                        case 11:
    //                                            total_b1 = Convert.ToDecimal(rows["Exam16Theory"].ToString() == "" ? "0" : rows["Exam16Theory"].ToString() == "null" ? "0" : rows["Exam16Theory"].ToString().ToUpper() == "NA" ? "0" : rows["Exam16Theory"]) +
    //       Convert.ToDecimal(rows["Exam17OralPrac"].ToString() == "" ? "0" : rows["Exam17OralPrac"].ToString() == "null" ? "0" : rows["Exam17OralPrac"].ToString().ToUpper() == "NA" ? "0" : rows["Exam17OralPrac"]);
    //                                            context.Response.Write(total_b1);
    //                                            total_ab1 += total_b1;
    //                                            grandTot += total_ab1;
    //                                            break;
    //                                        case 12:
    //                                            context.Response.Write(total_ab1);
    //                                            break;
    //                                        case 13:
    //                                            grd = Getgradeandpoints(total_ab1, MaxMarks, 0);
    //                                            context.Response.Write(grd);
    //                                            break;
    //                                    }
    //                                }
    //                                else
    //                                {
    //                                    SecountCount++;
    //                                    if (FirstCount == 0)
    //                                    {
    //                                        for (int t = 0; t < 14; t++)
    //                                        {
    //                                            context.Response.Write("<Td align='center'>");
    //                                            context.Response.Write("-");
    //                                            context.Response.Write("</Td>");
    //                                        }
    //                                    }
    //                                    switch (y)
    //                                    {
    //                                        case 0:
    //                                            context.Response.Write(Convert.ToString(rows["Exam8DayObserv"].ToString() == "" ? "0" : rows["Exam8DayObserv"].ToString() == "null" ? "0" : rows["Exam8DayObserv"].ToString().ToUpper() == "NA" ? "0" : rows["Exam8DayObserv"]));
    //                                            break;
    //                                        case 1:
    //                                            context.Response.Write(Convert.ToString(rows["Exam9OralWork"].ToString() == "" ? "0" : rows["Exam9OralWork"].ToString() == "null" ? "0" : rows["Exam9OralWork"].ToString().ToUpper() == "NA" ? "0" : rows["Exam9OralWork"]));
    //                                            break;
    //                                        case 2:
    //                                            context.Response.Write(Convert.ToString(rows["Exam10PractExeperience"].ToString() == "" ? "0" : rows["Exam10PractExeperience"].ToString() == "null" ? "0" : rows["Exam10PractExeperience"].ToString().ToUpper() == "NA" ? "0" : rows["Exam10PractExeperience"]));
    //                                            break;
    //                                        case 3:
    //                                            context.Response.Write(Convert.ToString(rows["Exam11Activity"].ToString() == "" ? "0" : rows["Exam11Activity"].ToString() == "null" ? "0" : rows["Exam11Activity"].ToString().ToUpper() == "NA" ? "0" : rows["Exam11Activity"]));
    //                                            break;
    //                                        case 4:
    //                                            context.Response.Write(Convert.ToString(rows["Exam12Project"].ToString() == "" ? "0" : rows["Exam12Project"].ToString() == "null" ? "0" : rows["Exam12Project"].ToString().ToUpper() == "NA" ? "0" : rows["Exam12Project"]));
    //                                            break;
    //                                        case 5:
    //                                            context.Response.Write(Convert.ToString(rows["Exam13TxtOpenBk"].ToString() == "" ? "0" : rows["Exam8DayObserv"].ToString() == "null" ? "0" : rows["Exam13TxtOpenBk"].ToString().ToUpper() == "NA" ? "0" : rows["Exam13TxtOpenBk"]));
    //                                            break;
    //                                        case 6:
    //                                            context.Response.Write(Convert.ToString(rows["Exam14HmClswrk"].ToString() == "" ? "0" : rows["Exam14HmClswrk"].ToString() == "null" ? "0" : rows["Exam14HmClswrk"].ToString().ToUpper() == "NA" ? "0" : rows["Exam14HmClswrk"]));
    //                                            break;
    //                                        case 7:
    //                                            context.Response.Write(Convert.ToString(rows["Exam15Others"].ToString() == "" ? "0" : rows["Exam15Others"].ToString() == "null" ? "0" : rows["Exam15Others"].ToString().ToUpper() == "NA" ? "0" : rows["Exam15Others"]));
    //                                            break;
    //                                        case 8:
    //                                            total_ab2 = Convert.ToDecimal(rows["Exam8DayObserv"].ToString() == "" ? "0" : rows["Exam8DayObserv"].ToString() == "null" ? "0" : rows["Exam8DayObserv"].ToString().ToUpper() == "NA" ? "0" : rows["Exam8DayObserv"]) +
    //       Convert.ToDecimal(rows["Exam9OralWork"].ToString() == "" ? "0" : rows["Exam9OralWork"].ToString() == "null" ? "0" : rows["Exam9OralWork"].ToString().ToUpper() == "NA" ? "0" : rows["Exam9OralWork"]) +
    //       Convert.ToDecimal(rows["Exam10PractExeperience"].ToString() == "" ? "0" : rows["Exam10PractExeperience"].ToString() == "null" ? "0" : rows["Exam10PractExeperience"].ToString().ToUpper() == "NA" ? "0" : rows["Exam10PractExeperience"]) +
    //       Convert.ToDecimal(rows["Exam11Activity"].ToString() == "" ? "0" : rows["Exam11Activity"].ToString() == "null" ? "0" : rows["Exam11Activity"].ToString().ToUpper() == "NA" ? "0" : rows["Exam11Activity"]) +
    //       Convert.ToDecimal(rows["Exam12Project"].ToString() == "" ? "0" : rows["Exam12Project"].ToString() == "null" ? "0" : rows["Exam12Project"].ToString().ToUpper() == "NA" ? "0" : rows["Exam12Project"]) +
    //       Convert.ToDecimal(rows["Exam13TxtOpenBk"].ToString() == "" ? "0" : rows["Exam13TxtOpenBk"].ToString() == "null" ? "0" : rows["Exam13TxtOpenBk"].ToString().ToUpper() == "NA" ? "0" : rows["Exam13TxtOpenBk"]) +
    //       Convert.ToDecimal(rows["Exam14HmClswrk"].ToString() == "" ? "0" : rows["Exam14HmClswrk"].ToString() == "null" ? "0" : rows["Exam14HmClswrk"].ToString().ToUpper() == "NA" ? "0" : rows["Exam14HmClswrk"]) +
    //       Convert.ToDecimal(rows["Exam15Others"].ToString() == "" ? "0" : rows["Exam15Others"].ToString() == "null" ? "0" : rows["Exam15Others"].ToString().ToUpper() == "NA" ? "0" : rows["Exam15Others"]);
    //                                            context.Response.Write(total_ab2);
    //                                            break;
    //                                        case 9:
    //                                            context.Response.Write(Convert.ToString(rows["Exam16Theory"].ToString() == "" ? "0" : rows["Exam16Theory"].ToString() == "null" ? "0" : rows["Exam16Theory"].ToString().ToUpper() == "NA" ? "0" : rows["Exam16Theory"]));
    //                                            break;
    //                                        case 10:
    //                                            context.Response.Write(Convert.ToString(rows["Exam17OralPrac"].ToString() == "" ? "0" : rows["Exam17OralPrac"].ToString() == "null" ? "0" : rows["Exam17OralPrac"].ToString().ToUpper() == "NA" ? "0" : rows["Exam17OralPrac"]));
    //                                            break;
    //                                        case 11:
    //                                            total_b2 = Convert.ToDecimal(rows["Exam16Theory"].ToString() == "" ? "0" : rows["Exam16Theory"].ToString() == "null" ? "0" : rows["Exam16Theory"].ToString().ToUpper() == "NA" ? "0" : rows["Exam16Theory"]) +
    //         Convert.ToDecimal(rows["Exam17OralPrac"].ToString() == "" ? "0" : rows["Exam17OralPrac"].ToString() == "null" ? "0" : rows["Exam17OralPrac"].ToString().ToUpper() == "NA" ? "0" : rows["Exam17OralPrac"]);
    //                                            context.Response.Write(total_b2);
    //                                            total_ab2 += total_b2;
    //                                            grandTot += total_ab2;
    //                                            break;
    //                                        case 12:
    //                                            context.Response.Write(total_ab2);
    //                                            break;
    //                                        case 13:
    //                                            grd = Getgradeandpoints(total_ab2, MaxMarks, 0);
    //                                            context.Response.Write(grd);
    //                                            break;
    //                                    }
    //                                }
    //                                //  x++;
    //                                context.Response.Write("</Td>");
    //                            }

    //                        }
    //                        if (FirstCount == 0)
    //                        {
    //                            for (int t = 0; t < 14; t++)
    //                            {
    //                                context.Response.Write("<Td align='center'>");
    //                                context.Response.Write("-");
    //                                context.Response.Write("</Td>");
    //                            }
    //                        }
    //                        if (SecountCount == 0)
    //                        {
    //                            for (int t = 14; t < 28; t++)
    //                            {
    //                                context.Response.Write("<Td align='center'>");
    //                                context.Response.Write("-");
    //                                context.Response.Write("</Td>");
    //                            }
    //                        }
    //                        //grand total detail td
    //                        for (int t = 0; t < 4; t++)
    //                        {
    //                            context.Response.Write("<Td align='center'>");
    //                            switch (t)
    //                            {
    //                                case 0:
    //                                    context.Response.Write(grandTot);
    //                                    break;
    //                                case 1:
    //                                    //grd =operation.Getgradeandpoints(grandTot, (2 * MaxMarks), 0);
    //                                    context.Response.Write(grd);
    //                                    break;
    //                                case 2:
    //                                    context.Response.Write("");
    //                                    break;
    //                                case 3:
    //                                    context.Response.Write("");
    //                                    break;
    //                            }
    //                        }
    //                        context.Response.Write("</TR>");//end Student
    //                    }
    //                }
    //            }
    //            context.Response.Write("</Table>");
    //            context.Response.Write("</font>");
    //            context.Response.Flush();
    //            context.Response.End();
    //        }
    //        catch (Exception)
    //        { }
    //    }

    public static string Getgradeandpoints(decimal total, decimal outofmarks, decimal percent)
    {
        OperationClass operation = new OperationClass();
        string Grade = "", grd = ""; decimal GP = 0;
        try
        {
            DataTable dtgrade = operation.GetTable4Command("select * from tblgrademaster");
            if (percent == 0)
                percent = Convert.ToDecimal(total / outofmarks) * 100;
            foreach (DataRow rgrade in dtgrade.Rows)
            {
                bool isgrade = false;
                string[] splititem = Convert.ToString(rgrade["marks"]).Split('-');

                if (splititem.Length > 1)
                {
                    foreach (string ss in splititem)
                        if (Convert.ToDecimal(ss) <= percent)
                        {
                            Grade = Convert.ToString(rgrade["Grades"]);
                            GP = Convert.ToDecimal(rgrade["gradepoint"]);
                            isgrade = true;
                            break;
                        }
                        else
                        {
                            GP = 1;
                            Grade = "F";
                        }
                }
                else
                {
                    if (Convert.ToDecimal(rgrade["marks"]) <= percent)
                    {
                        Grade = Convert.ToString(rgrade["Grades"]);
                        GP = Convert.ToDecimal(rgrade["gradepoint"]);
                        isgrade = true;
                        break;
                    }
                    else
                    {
                        GP = 1;
                        Grade = "F";
                    }
                }
                if (isgrade)
                    break;
            }
            grd = Grade;
        }
        catch (Exception)
        {
            return null;
        }
        return grd;
    }

    public void BankDeposit(string HeaderName)
    {
        try
        {
            List<BusinessEntities> Sessionilist = (List<BusinessEntities>)HttpContext.Current.Session["ilist"];
            List<BusinessEntities> AccountInfo = (List<BusinessEntities>)HttpContext.Current.Session["accountInfo"];
            OperationClass operation = new OperationClass();
            HttpContext context = HttpContext.Current;
            context.Response.Clear();
            context.Response.ClearContent();
            context.Response.ClearHeaders();
            context.Response.Buffer = true;
            context.Response.ContentType = "application/vnd.ms-excel";
            context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            context.Response.AddHeader("content-disposition", "attachment;filename=BankDeposite " + DateTime.Now + ".xls");
            context.Response.ContentEncoding = Encoding.UTF8;
            context.Response.Charset = "";
            context.Response.Write("<BR>");
            context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
            // Check not to increase number of records more than 65k according to excel,03 
            if (Sessionilist.Count <= 65536)
            {
                context.Response.Write("<TD colspan='10'>");
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                context.Response.Write("<div align='center' style='color:blue;width:100%;font-weight:bold; font-family:algerian;'><font size='14px'>" + SchoolName + "</font></div>");
                context.Response.Write("<div align='center' style='color:red;width:100%;font-weight:bold'><font size='11px'>" + HeaderName + "-" + Sessionilist[0].Date + "</font></div>");
                context.Response.Write("</td></TR><TR>");
                // Get DataTable Column's Header 
                //Write in new column 
                context.Response.Write("<Td align='center'>");
                //Get column headers  and make it as bold in excel columns 
                context.Response.Write("<B>");
                context.Response.Write("Sr");
                context.Response.Write("</B>");
                context.Response.Write("</Td>");
                context.Response.Write("<Td align='center'>");
                context.Response.Write("<B>");
                context.Response.Write("BatchCode");
                context.Response.Write("</B>");
                context.Response.Write("</Td>");
                context.Response.Write("<Td align='center'>");
                context.Response.Write("<B>");
                context.Response.Write("Admission");
                context.Response.Write("</B>");
                context.Response.Write("</Td>");
                context.Response.Write("<Td align='center'>");
                context.Response.Write("<B>");
                context.Response.Write("Tuition");
                context.Response.Write("</B>");
                context.Response.Write("</Td>");
                context.Response.Write("<Td align='center'>");
                context.Response.Write("<B>");
                context.Response.Write("Term I");
                context.Response.Write("</B>");
                context.Response.Write("</Td>");
                context.Response.Write("<Td align='center'>");
                context.Response.Write("<B>");
                context.Response.Write("Term II");
                context.Response.Write("</B>");
                context.Response.Write("</Td>");
                context.Response.Write("<Td align='center'>");
                context.Response.Write("<B>");
                context.Response.Write("Computer");
                context.Response.Write("</B>");
                context.Response.Write("</Td>");
                context.Response.Write("<Td align='center'>");
                context.Response.Write("<B>");
                context.Response.Write("Other");
                context.Response.Write("</B>");
                context.Response.Write("</Td>");
                context.Response.Write("<Td align='center'>");
                context.Response.Write("<B>");
                context.Response.Write("Fund");
                context.Response.Write("</B>");
                context.Response.Write("</Td>");
                context.Response.Write("<Td align='center'>");
                context.Response.Write("<B>");
                context.Response.Write("Total");
                context.Response.Write("</B>");
                context.Response.Write("</Td>");
                context.Response.Write("</TR>");
                decimal grandtot = 0, grandadm = 0, grandterm1 = 0, grandterm2 = 0, grandtuition = 0;
                decimal grandcomp = 0, grandoth = 0, grandfund = 0, other = 0, fund = 0;
                // Get DataTable Column's Row              
                for (int i = 0; i < Sessionilist.Count; i++)
                {
                    decimal total = 0;
                    //Write in new row 
                    context.Response.Write("<TR>");
                    //for (int i = 0; i <= 10; i++)
                    //{
                    context.Response.Write("<Td align='center'>");
                    context.Response.Write(i + 1);
                    context.Response.Write("</Td>");
                    context.Response.Write("<Td align='center'>");
                    context.Response.Write(Sessionilist[i].BatchCode);
                    context.Response.Write("</Td>");
                    context.Response.Write("<Td align='center'>");
                    context.Response.Write(Sessionilist[i].AdmissionFee);
                    total += Convert.ToDecimal(Sessionilist[i].AdmissionFee);
                    context.Response.Write("</Td>");
                    context.Response.Write("<Td align='center'>");
                    context.Response.Write(Sessionilist[i].TutionFee);
                    total += Convert.ToDecimal(Sessionilist[i].TutionFee);
                    context.Response.Write("</Td>");
                    context.Response.Write("<Td align='center'>");
                    context.Response.Write(Sessionilist[i].TermFee);
                    total += Convert.ToDecimal(Sessionilist[i].TermFee);
                    context.Response.Write("</Td>");
                    context.Response.Write("<Td align='center'>");
                    context.Response.Write(Sessionilist[i].ExaminationFee);
                    total += Convert.ToDecimal(Sessionilist[i].ExaminationFee);
                    context.Response.Write("</Td>");
                    context.Response.Write("<Td align='center'>");
                    context.Response.Write(Sessionilist[i].ComputerFee);
                    total += Convert.ToDecimal(Sessionilist[i].ComputerFee);
                    context.Response.Write("</Td>");
                    context.Response.Write("<Td align='center'>");
                    context.Response.Write(Sessionilist[i].GrandOther);
                    total += Convert.ToDecimal(Sessionilist[i].GrandOther);
                    context.Response.Write("</Td>");
                    context.Response.Write("<Td align='center'>");
                    context.Response.Write(Sessionilist[i].Fund);
                    total += Convert.ToDecimal(Sessionilist[i].Fund);
                    context.Response.Write("</Td>");
                    context.Response.Write("<Td align='center'>");
                    context.Response.Write(total.ToString());
                    grandtot += total;
                    context.Response.Write("</Td>");
                    context.Response.Write("</TR>");
                }
                for (int k = 0; k < Sessionilist.Count; k++)
                {
                    grandadm = Sessionilist[k].GrandAdmission;
                    grandcomp = Sessionilist[k].GrandComputer;
                    //other = Sessionilist[k].GrandOther;
                    grandoth += Sessionilist[k].GrandOther;
                    grandfund += Sessionilist[k].Fund;
                    //fund = Sessionilist[k].Fund;
                    grandterm1 = Sessionilist[k].GrandTermI;
                    grandterm2 = Sessionilist[k].GrandTermII;
                    grandtuition = Sessionilist[k].GrandTuition;
                }
                context.Response.Write("<TR>");
                context.Response.Write("<Td colspan='2' align='center'>");
                context.Response.Write("<B>");
                context.Response.Write("Total");
                context.Response.Write("</B>");
                context.Response.Write("</Td>");
                context.Response.Write("<Td align='center'>");
                context.Response.Write(grandadm.ToString());
                context.Response.Write("</Td>");
                context.Response.Write("<Td align='center'>");
                context.Response.Write(grandtuition.ToString());
                context.Response.Write("</Td>");
                context.Response.Write("<Td align='center'>");
                context.Response.Write(grandterm1.ToString());
                context.Response.Write("</Td>");
                context.Response.Write("<Td align='center'>");
                context.Response.Write(grandterm2.ToString());
                context.Response.Write("</Td>");
                context.Response.Write("<Td align='center'>");
                context.Response.Write(grandcomp.ToString());
                context.Response.Write("</Td>");
                context.Response.Write("<Td align='center'>");
                context.Response.Write(grandoth.ToString());
                context.Response.Write("</Td>");
                context.Response.Write("<Td align='center'>");
                context.Response.Write(grandfund.ToString());
                context.Response.Write("</Td>");
                context.Response.Write("<Td align='center'>");
                context.Response.Write(grandtot);
                context.Response.Write("</Td>");
                context.Response.Write("</TR>");

                context.Response.Write("<TR>");
                context.Response.Write("</TR>");

                if (Sessionilist[0].Arrparticular != null)
                {
                    context.Response.Write("<TR>");
                    context.Response.Write("<Td align='center'>");
                    context.Response.Write("Sr. No.");
                    context.Response.Write("</Td>");
                    context.Response.Write("<Td align='center'>");
                    context.Response.Write("<B>");
                    context.Response.Write("Particulars");
                    context.Response.Write("</B>");
                    context.Response.Write("</Td>");
                    context.Response.Write("<Td>");
                    context.Response.Write("");
                    context.Response.Write("</Td>");
                    context.Response.Write("<Td>");
                    context.Response.Write("");
                    context.Response.Write("</Td>");
                    context.Response.Write("<Td>");
                    context.Response.Write("");
                    context.Response.Write("</Td>");
                    context.Response.Write("<Td>");
                    context.Response.Write("");
                    context.Response.Write("</Td>");
                    context.Response.Write("<Td>");
                    context.Response.Write("");
                    context.Response.Write("</Td>");
                    context.Response.Write("<Td>");
                    context.Response.Write("");
                    context.Response.Write("</Td>");
                    context.Response.Write("<Td>");
                    context.Response.Write("");
                    context.Response.Write("</Td>");
                    context.Response.Write("<Td align='center'>");
                    context.Response.Write("<B>");
                    context.Response.Write("Amount");
                    context.Response.Write("</B>");
                    context.Response.Write("</Td>");
                    context.Response.Write("</TR>");
                }
                for (int i = 0; i < Sessionilist.Count; i++)
                {
                    if (Sessionilist[i].Arrparticular != null)
                    {
                        for (int y = 0; y < Sessionilist[i].Arrparticular.Length; y++)
                        {
                            context.Response.Write("<TR>");
                            context.Response.Write("<Td align='center'>");
                            context.Response.Write(y + 1);
                            context.Response.Write("</Td>");
                            context.Response.Write("<Td align='center'>");
                            context.Response.Write(Sessionilist[i].Arrparticular[y]);
                            context.Response.Write("</Td>");
                            context.Response.Write("<Td>");
                            context.Response.Write("");
                            context.Response.Write("</Td>");
                            context.Response.Write("<Td>");
                            context.Response.Write("");
                            context.Response.Write("</Td>");
                            context.Response.Write("<Td>");
                            context.Response.Write("");
                            context.Response.Write("</Td>");
                            context.Response.Write("<Td>");
                            context.Response.Write("");
                            context.Response.Write("</Td>");
                            context.Response.Write("<Td>");
                            context.Response.Write("");
                            context.Response.Write("</Td>");
                            context.Response.Write("<Td>");
                            context.Response.Write("");
                            context.Response.Write("</Td>");
                            context.Response.Write("<Td align='center'>");
                            context.Response.Write(Sessionilist[i].ArrAmount[y]);
                            context.Response.Write("</Td>");
                            context.Response.Write("</TR>");
                        }
                    }
                }
            }
            context.Response.Write("</Table>");
            context.Response.Write("<Div>");
            context.Response.Write("</Div>");
            context.Response.Write("<Table border='1' width='100%' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;width:100%'> <TR>");
            if (AccountInfo.Count <= 65536)
            {
                context.Response.Write("<TR>");
                context.Response.Write("<Td align='center'>");
                context.Response.Write("<B>");
                context.Response.Write("Sr. No.");
                context.Response.Write("</B>");
                context.Response.Write("</Td>");
                context.Response.Write("<Td align='center' width='30%'>");
                context.Response.Write("<B>");
                context.Response.Write("Account No");
                context.Response.Write("</B>");
                context.Response.Write("</Td>");
                context.Response.Write("<Td align='center'>");
                context.Response.Write("<B>");
                context.Response.Write("Deposited Amount");
                context.Response.Write("</B>");
                context.Response.Write("</Td>");
                context.Response.Write("</TR>");
                for (int z = 0; z < AccountInfo.Count; z++)
                {
                    decimal total = 0;
                    context.Response.Write("<TR>");
                    context.Response.Write("<Td align='center'>");
                    context.Response.Write(z + 1);
                    context.Response.Write("</Td>");
                    context.Response.Write("<Td align='center' width='30%'>");
                    context.Response.Write(AccountInfo[z].AccountNo);
                    context.Response.Write("</Td>");
                    context.Response.Write("<Td align='center'>");
                    context.Response.Write(AccountInfo[z].GrandTotalFee);
                    context.Response.Write("</Td>");
                    context.Response.Write("</TR>");
                }
            }
            context.Response.Write("</Table>");
            context.Response.Write("</font>");
            context.Response.Flush();
            context.Response.End();
        }
        catch (Exception)
        {
        }
    }

    public static string MakeImageSrcData(string filename)
    {
        FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);
        byte[] filebytes = new byte[fs.Length];
        fs.Read(filebytes, 0, Convert.ToInt32(fs.Length));
        return "data:image/png;base64," +
          Convert.ToBase64String(filebytes, Base64FormattingOptions.None);
    }

    [WebMethod]
    public string DownloadSecondaryGreensheet_original(string HeaderName)
    {
        string id0 = Request.QueryString[0];
        string id1 = Request.QueryString[1];
        string semester = Request.QueryString[2];
        string subject = "";
        if (Request.QueryString[3] == "")
            subject = "";
        else
            subject = Request.QueryString[3];
        string BatchId = Request.QueryString[4];
        string standard = Request.QueryString[5];
        string division = Request.QueryString[6];
        OperationClass operation = new OperationClass();
        string address = operation.ExecuteScalar4Command(string.Format(@"select address from tblcompanymaster where Isselected=1"));
        DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
        HttpContext context = HttpContext.Current;
        context.Response.Clear();
        context.Response.ClearContent();
        context.Response.ClearHeaders();
        context.Response.Buffer = true;
        context.Response.ContentType = "application/vnd.ms-excel";
        context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
        context.Response.AddHeader("content-disposition", "attachment;filename=SecondaryGreensheet.xls");
        context.Response.ContentEncoding = Encoding.UTF8;
        context.Response.Charset = "";
        context.Response.Write("<BR>");
        DataTable dtsubjecSem1 = new DataTable();
        string sqlsubject = "";
        if (subject == "")
            sqlsubject = string.Format(@"select distinct subjectcode,title,sum(convert(int,replace(maxmarks,'NA',''))) from tblcoursemaster where semester={0} and upper(Batchcode)='{1}' and 
class_name='{2}' and acadmic_year={3} group by subjectcode,title order by subjectcode", semester, BatchId.ToUpper(), standard, Convert.ToInt32(HttpContext.Current.Session["Year"]));
        else
            sqlsubject = string.Format(@"select distinct subjectcode,title,sum(convert(int,replace(maxmarks,'NA',''))) from tblcoursemaster where semester={0} and upper(Batchcode)='{1}' and 
class_name='{2}' and title like '%{3}%' and acadmic_year={4} group by subjectcode,title order by subjectcode", semester, BatchId.ToUpper(), standard, subject, Convert.ToInt32(HttpContext.Current.Session["Year"]));
        dtsubjecSem1 = operation.GetTable4Command(sqlsubject);
        try
        {
            context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            if (dt.Rows.Count <= 65536)
            {
                string dataLogo = "";
                context.Response.Write("<div align='center' style='width:100%;'><table border='1'><tr><td colspan='1'>");
                string path = HttpContext.Current.Server.MapPath("../images/Picture3.png");
                using (FileStream fs = new FileStream(path, FileMode.Open))
                {
                    byte[] byt = new byte[fs.Length];
                    fs.Read(byt, 0, (int)fs.Length);
                    dataLogo = HexEncoding.ToString(byt);
                }
                context.Response.Write("<img style='width:100px;height:100px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/>");
                //context.Response.Write("<img style='width:50px;height:50px;' src='../images/ht.jpg' />");
                context.Response.Write("</td><td colspan='16' align='center'><font style='color:blue;font-size:15.0pt;  font-family:algerian;'><b>");
                context.Response.Write(Convert.ToString(dt.Rows[0]["SchoolName"]).ToUpper() + "</b></font></td></tr></table></div>");
                context.Response.Write("<div align='center' style='width:100%;'><font style='font-size:9.0pt; font-family:arial;'>" + Convert.ToString(dt.Rows[0]["SchoolAddress"]).ToUpper() + "</font></div>");
                context.Response.Write("<div align='center' style='color:red;width:100%;'><font style='font-size:14.0pt; font-family:arial;'><u>" + HeaderName + "</u></font></div>");
                if (subject == "")
                    context.Response.Write("<div align='center' style='width:100%;'><font size='4px'> Std/Div.: " + Convert.ToString(dt.Rows[0]["Roman"]) + "/" + Convert.ToString(dt.Rows[0]["Division"]).ToUpper() + "\t\t YEAR: " + Convert.ToString(dt.Rows[0]["acadmicyear"]) + "\t\t</font></div>");
                else
                    context.Response.Write("<div align='center' style='width:100%;'><font size='4px'> Std/Div.: " + Convert.ToString(dt.Rows[0]["Roman"]) + "/" + Convert.ToString(dt.Rows[0]["Division"]).ToUpper() + "\t\t YEAR: " + Convert.ToString(dt.Rows[0]["acadmicyear"]) + "\t\t  Sub.: " + Convert.ToString(dt.Rows[0]["subjecttitle"]).ToUpper() + "</font></div>");
                context.Response.Write("<font style='font-size:9.0pt; font-family:Calibri;'>");
                context.Response.Write("<Table border='1px' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white;'>");
                context.Response.Write("<tr>");
                context.Response.Write("<td rowspan='4' align='center' style='width:3%; vertical-align:middle'>SN</td><td rowspan='4' align='center' style='width:10%;vertical-align:middle'>NAME</td><td rowspan='4' align='center' style='width:10%;vertical-align:middle'>SUBJECT</td>");
                int termTotal1 = 0, termTotal2 = 0;
                int ss2 = 0, prac2 = 0, unit2 = 0, total2 = 0, prj2 = 0, oral2 = 0, written2 = 0, ddo2 = 0, maxallsubject = 0;
                int ss1 = 0, prac1 = 0, unit1 = 0, total1 = 0, prj1 = 0, oral1 = 0, written1 = 0, ddo1 = 0, maxtotal = 0, maxtotala = 0, maxtotalb = 0;
                decimal total = 0;
                DataView dvV = null;
                int maxsem1 = 0;
                dvV = new DataView(dt, "Exam1DayObserv<>'' and Exam2SelfStudy<>'' and Exam3UnitTest<>'' and Exam4Projects<>'' and Exam5Practical<>'' and Exam6Written<>'' and Exam7Oral<>''", "", DataViewRowState.CurrentRows);
                DataTable dtfiler = dvV.ToTable(true, "Student_Code", "Name", "RollNumber");
                for (int y = 0; y < dtfiler.Rows.Count; y++)
                {
                    DataView dvdetails = new DataView(dt, "student_Code=" + Convert.ToString(dtfiler.Rows[y][0]), "", DataViewRowState.CurrentRows);
                    for (int z = 0; z < dvdetails.ToTable().Rows.Count; z++)
                    {
                        decimal maxTotal = 0, average = 0;
                        total = 0;
                        DataTable dtnew = dvdetails.ToTable(true);
                        if (dtnew != null && dtnew.Rows.Count > 0)
                        {
                            DataTable dtmaxMarks = new DataTable();
                            if (y == 0)
                            {
                                if (semester == "1")
                                    context.Response.Write("<tr><td  align='center' colspan='11' style='font-weight:bold;'>FIRST TERMINAL</td>");
                                else if (semester == "2")
                                    context.Response.Write("<tr><td  align='center' colspan='11' style='font-weight:bold;'>SECOND TERMINAL</td>");
                                else if (semester == "3")
                                    context.Response.Write("<tr><td  align='center' colspan='11' style='font-weight:bold;'>FIRST UNIT TEST</td>");
                                else if (semester == "4")
                                    context.Response.Write("<tr><td  align='center' colspan='11' style='font-weight:bold;'>SECOND UNIT TEST</td>");
                                context.Response.Write("<td rowspan='3' style='vertical-align:middle'>Total</td>");
                                context.Response.Write("<td rowspan='3' style='vertical-align:middle'>Average</td>");
                                //context.Response.Write("<td rowspan='3' style='vertical-align:middle'>Grade</td>");
                                context.Response.Write("</tr>");
                                context.Response.Write("<tr>");
                                context.Response.Write("<td  align='center' colspan='5' style='font-weight:bold;'>FORMATIVE EVALUATION</td>");
                                context.Response.Write("<td  align='center' colspan='2' style='font-weight:bold;'>SUMMATIVE EVALUATION</td>");
                                context.Response.Write("<td  align='center' colspan='4' style='font-weight:bold;'>&nbsp;</td>");
                                context.Response.Write("</tr>");
                                context.Response.Write("<tr>");
                                context.Response.Write("<td>DDO</td> <td>SS</td><td>UT</td><td>PRO</td><td>PRACT</td><td>WRT</td><td>ORAL</td>");
                                context.Response.Write("<td>TOTAL(A)</td> <td>TOTAL(B)</td><td>C1=TOTAL(A+B)</td><td>GRADE</td>");
                                context.Response.Write("</tr>");
                            }
                            string sqlminmax = "";
                            termTotal1 = oral1 + written1 + prac1 + unit1 + ss1 + prj1;
                            context.Response.Write("</Tr>");
                            maxallsubject = 0;
                            DataTable dtsubwisemew = new DataTable();
                            for (int x = 0; x < dtsubjecSem1.Rows.Count; x++)
                            {
                                #region if sem1
                                if (dtsubjecSem1.Rows.Count > 0)
                                {
                                    context.Response.Write("<TR>");
                                    context.Response.Write("<Td align='center' style='width:3%;'>" + (y + 1).ToString() + "</Td>");                                                 //roll number td
                                    context.Response.Write("<Td align='left' style='width:8%;'>" + dtfiler.Rows[y]["Name"].ToString() + "</Td>");
                                    total = 0; total1 = 0; total2 = 0;
                                    DataView dvsubjectwise = new DataView(dtnew, "subjecttitle='" + Convert.ToString(dtsubjecSem1.Rows[x][1]) + "'", "", DataViewRowState.CurrentRows);
                                    dtsubwisemew = dvsubjectwise.ToTable();
                                    if (dtsubwisemew != null && dtsubwisemew.Rows.Count > 0)
                                    {
                                        for (var m = 0; m < dtsubwisemew.Rows.Count; m++)
                                        {
                                            context.Response.Write("<Td align='center' style='width:3%;'>" + Convert.ToString(dtsubjecSem1.Rows[x][1]) + "</Td>");
                                            #region for
                                            for (int i = 0; i < 11; i++)
                                            {
                                                switch (i)
                                                {
                                                    case 0:
                                                        context.Response.Write("<td align='center' style='width:3%;'>" + dtsubwisemew.Rows[m]["Exam1DayObserv"].ToString().ToUpper() + "</td> ");
                                                        total1 += Convert.ToInt32(dtsubwisemew.Rows[m]["Exam1DayObserv"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam1DayObserv"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam1DayObserv"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam1DayObserv"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["Exam1DayObserv"].ToString());
                                                        total += Convert.ToDecimal(dtsubwisemew.Rows[m]["Exam1DayObserv"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam1DayObserv"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam1DayObserv"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam1DayObserv"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["Exam1DayObserv"].ToString());
                                                        break;
                                                    case 1:
                                                        context.Response.Write("<td align='center' style='width:3%;'>" + dtsubwisemew.Rows[m]["Exam2SelfStudy"].ToString().ToUpper() + "</td> ");
                                                        total += Convert.ToDecimal(dtsubwisemew.Rows[m]["Exam2SelfStudy"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam2SelfStudy"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam2SelfStudy"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam2SelfStudy"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["Exam2SelfStudy"].ToString());
                                                        total1 += Convert.ToInt32(dtsubwisemew.Rows[m]["Exam2SelfStudy"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam2SelfStudy"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam2SelfStudy"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam2SelfStudy"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["Exam2SelfStudy"].ToString());
                                                        break;
                                                    case 2:
                                                        context.Response.Write("<td align='center' style='width:3%;'>" + dtsubwisemew.Rows[m]["Exam3UnitTest"].ToString().ToUpper() + "</td> ");
                                                        total += Convert.ToDecimal(dtsubwisemew.Rows[m]["Exam3UnitTest"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam3UnitTest"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam3UnitTest"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam3UnitTest"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["Exam3UnitTest"].ToString());
                                                        total1 += Convert.ToInt32(dtsubwisemew.Rows[m]["Exam3UnitTest"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam3UnitTest"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam3UnitTest"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam3UnitTest"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["Exam3UnitTest"].ToString());
                                                        break;
                                                    case 3:
                                                        context.Response.Write("<td align='center' style='width:3%;'>" + dtsubwisemew.Rows[m]["Exam4Projects"].ToString().ToUpper() + "</td> ");
                                                        total += Convert.ToDecimal(dtsubwisemew.Rows[m]["Exam4Projects"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam4Projects"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam4Projects"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam4Projects"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["Exam4Projects"].ToString());
                                                        total1 += Convert.ToInt32(dtsubwisemew.Rows[m]["Exam4Projects"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam4Projects"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam4Projects"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam4Projects"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["Exam4Projects"].ToString());
                                                        break;
                                                    case 4:
                                                        context.Response.Write("<td align='center' style='width:3%;'>" + dtsubwisemew.Rows[m]["Exam5Practical"].ToString().ToUpper() + "</td> ");
                                                        total += Convert.ToDecimal(dtsubwisemew.Rows[m]["Exam5Practical"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam5Practical"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam5Practical"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam5Practical"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["Exam5Practical"].ToString());
                                                        total1 += Convert.ToInt32(dtsubwisemew.Rows[m]["Exam5Practical"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam5Practical"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam5Practical"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam5Practical"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["Exam5Practical"].ToString());
                                                        break;
                                                    case 5:
                                                        context.Response.Write("<td align='center' style='width:3%;'>" + dtsubwisemew.Rows[m]["Exam6Written"].ToString().ToUpper() + "</td> ");
                                                        total += Convert.ToDecimal(dtsubwisemew.Rows[m]["Exam6Written"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam6Written"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam6Written"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam6Written"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["Exam6Written"].ToString());
                                                        total2 += Convert.ToInt32(dtsubwisemew.Rows[m]["Exam6Written"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam6Written"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam6Written"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam6Written"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["Exam6Written"].ToString());
                                                        break;
                                                    case 6:
                                                        context.Response.Write("<td align='center' style='width:3%;'>" + dtsubwisemew.Rows[m]["Exam7Oral"].ToString().ToUpper() + "</td> ");
                                                        total1 += Convert.ToInt32(dtsubwisemew.Rows[m]["Exam7Oral"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam7Oral"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam7Oral"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam7Oral"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["Exam7Oral"].ToString());
                                                        total += Convert.ToDecimal(dtsubwisemew.Rows[m]["Exam7Oral"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam7Oral"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam7Oral"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam7Oral"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["Exam7Oral"].ToString());
                                                        break;
                                                    case 7:
                                                        if (total1.ToString() != "")
                                                            context.Response.Write("<td align='center' style='width:3%;'>" + total1 + "</td> ");
                                                        else
                                                            context.Response.Write("<td align='center' style='width:3%;'>&NBSP;</td> ");
                                                        break;
                                                    case 8:
                                                        if (total2.ToString() != "")
                                                            context.Response.Write("<td align='center' style='width:3%;'>" + total2 + "</td> ");
                                                        else
                                                            context.Response.Write("<td align='center' style='width:3%;'>&NBSP;</td> ");
                                                        break;
                                                    case 9:
                                                        maxtotal += Convert.ToInt32(total);
                                                        maxallsubject += Convert.ToInt32(total);
                                                        if (total.ToString() != "")
                                                            context.Response.Write("<td align='center' style='width:3%;'>" + total + "</td> ");
                                                        else
                                                            context.Response.Write("<td align='center' style='width:3%;'>&NBSP;</td> ");
                                                        break;
                                                    case 10:
                                                        maxsem1 = Convert.ToInt32(dtsubjecSem1.Rows[x][2]);
                                                        string g = Getgradepoints(total, maxsem1, 0);
                                                        if (g == "")
                                                            context.Response.Write("<td align='center' style='width:3%;'>&nbsp;</td> ");
                                                        else
                                                            context.Response.Write("<td align='center' style='width:3%;'>" + g + "</td> ");
                                                        break;
                                                }//switch
                                            }//for i
                                            context.Response.Write("<Td align='center' style='width:3%;'>" + maxallsubject + "</Td>");
                                            average = maxallsubject / 2;
                                            context.Response.Write("<Td align='center' style='width:3%;'>" + average + "</Td>");
                                            //string grd = Getgradepoints(maxallsubject, maxsem1, 0);
                                            //if (grd == "")
                                            //    context.Response.Write("<Td align='center' style='width:3%;'>&nbsp;</Td>");
                                            //else
                                            //    context.Response.Write("<Td align='center' style='width:3%;'>" + grd + "</Td>");
                                            //break;
                                            #endregion
                                        }// for dtsubwisemew                                        
                                    }// if dtsubwisemew null
                                    else
                                    {
                                        context.Response.Write("<td>" + Convert.ToString(dtsubjecSem1.Rows[x][1]) + "</td>");
                                        for (int i = 0; i < 10; i++)
                                            context.Response.Write("<td>-</td>");
                                    }
                                }//if
                                #endregion
                            }//for
                            break;
                        } //dtnew
                    }//dvdetails
                    context.Response.Write("</tr>");
                }//dtfiler
            }
        }
        catch (Exception e)
        {
        }
        context.Response.Write("</Table>");
        context.Response.Write("</font>");
        context.Response.Flush();
        context.Response.End();
        return "SecondaryGreensheet.xls";
    }

    public string DownloadPrimaryGreensheets(string HeaderName)
    {
        string Heading = Request.QueryString[0];
        string name = Request.QueryString[1];
        string semester = Request.QueryString[2];
        string BatchId = Request.QueryString[3];
        string standard = Request.QueryString[4];
        string division = Request.QueryString[5];
        string subject = Request.QueryString[6];
        OperationClass operation = new OperationClass();
        string address = operation.ExecuteScalar4Command(string.Format(@"select address from tblcompanymaster where Isselected=1"));
        DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
        HttpContext context = HttpContext.Current;
        try
        {

            context.Response.Clear();
            context.Response.ClearContent();
            context.Response.ClearHeaders();
            context.Response.Buffer = true;
            context.Response.ContentType = "application/vnd.ms-excel";
            context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            context.Response.AddHeader("content-disposition", "attachment;filename=PrimaryGreensheet.xls");
            context.Response.ContentEncoding = Encoding.UTF8;
            context.Response.Charset = "";
            context.Response.Write("<BR>");
            DataTable dtsubjecSem2 = new DataTable();
            DataTable dtsubject = new DataTable();
            string sqlsubject = "", sqlsubject1 = "", sqlsubject2 = "";
            if (subject == "")
                sqlsubject = string.Format(@"select distinct subjectcode,title,sum(convert(int,replace(maxmarks,'NA',''))) from tblcoursemaster where semester={0} and upper(BatchCode)='{1}' and
class_name='{2}' and acadmic_year={3} group by subjectcode,title order by subjectcode", semester, BatchId.ToUpper(), standard, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            else
                sqlsubject = string.Format(@"select distinct subjectcode,title,sum(convert(int,replace(maxmarks,'NA',''))) from tblcoursemaster where semester={0} and upper(BatchCode)='{1}' and 
class_name='{2}' and subjectCode like '%{3}%' and acadmic_year={4} group by subjectcode,title order by subjectcode", semester, BatchId.ToUpper(), standard, subject, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            dtsubject = operation.GetTable4Command(sqlsubject);
            if (dt.Rows.Count <= 65536)
            {
                context.Response.Write("<div align='center' style='width:100%;'><table><tr><td>");
                context.Response.Write("<img style='width:50px;height:50ox;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../images/Picture3.png")) + "\"/></td><td colspan='19' align='center'>");
                context.Response.Write("<font style='color:blue;font-size:15.0pt; font-family:algerian;'>" + Convert.ToString(dt.Rows[0]["SchoolName"]).ToUpper() + "</font></td></tr></table></div>");
                context.Response.Write("<div align='center' style='width:100%;'><font style='font-size:9.0pt; font-family:arial;'>" + Convert.ToString(dt.Rows[0]["SchoolAddress"]).ToUpper() + "</font></div>");
                context.Response.Write("<div align='center' style='width:100%;'><font style='color:red;font-size:14.0pt; font-family:arial;'><u>" + HeaderName + "</u></font></div>");
                if (subject == "")
                    context.Response.Write("<div align='center' style='width:100%;'><font size='4px'> Std/Div.: " + Convert.ToString(dt.Rows[0]["Roman"]) + "/" + Convert.ToString(dt.Rows[0]["Division"]).ToUpper() + "\t\t YEAR: " + Convert.ToString(dt.Rows[0]["acadmicyear"]) + "\t\t</font></div>");
                else
                    context.Response.Write("<div align='center' style='width:100%;'><font size='4px'> Std/Div.: " + Convert.ToString(dt.Rows[0]["Roman"]) + "/" + Convert.ToString(dt.Rows[0]["Division"]).ToUpper() + "\t\t YEAR: " + Convert.ToString(dt.Rows[0]["acadmicyear"]) + "\t\t  Sub.: " + Convert.ToString(subject).ToUpper() + "</font></div>");
                context.Response.Write("<font style='font-size:9.0pt; font-family:Calibri;'>");
                context.Response.Write("<Table border='1px' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white;'>");
                context.Response.Write("<b><tr>");
                context.Response.Write("<td rowspan='3' align='center' style='width:2%;vertical-align:middle'>SN</td><td rowspan='3' align='center' style='width:2%;vertical-align:middle'>NAME</td><td rowspan='3' align='center' style='width:2%;vertical-align:middle'>SUBJECT</td>");
                int termTotal1 = 0, termTotal2 = 0, ss2 = 0, prac2 = 0, unit2 = 0, total2 = 0, prj2 = 0, oral2 = 0, written2 = 0, ddo2 = 0, maxtotalb = 0, maxallsubject = 0, ss1 = 0, prac1 = 0, unit1 = 0, total1 = 0, prj1 = 0, oral1 = 0, written1 = 0, ddo1 = 0, maxtotal = 0, maxtotala = 0;
                decimal total = 0;
                int ddo11 = 0, ow11 = 0, pe11 = 0, ac11 = 0, pro11 = 0, tob11 = 0, hcw11 = 0, oth11 = 0, the11 = 0, op11 = 0, ddo22 = 0, ow22 = 0, pe22 = 0, ac22 = 0, pro22 = 0, tob22 = 0, hcw22 = 0, oth22 = 0, the22 = 0, op22 = 0;
                DataView dvV = null;
                int maxsem1 = 0;
                dvV = new DataView(dt, "Exam8DayObserv<>'' and Exam9OralWork<>'' and Exam10PractExeperience<>'' and Exam11Activity<>'' and Exam12Project<>'' and Exam13TxtOpenBk<>'' and Exam14HmClswrk<>'' and Exam15Others<>'' and Exam16Theory<>'' and Exam17OralPrac<>''", "", DataViewRowState.CurrentRows);
                if (semester == "1")
                    context.Response.Write("<tr><td  align='center' colspan='15' style='font-weight:bold;'>FIRST TERMINAL</td>");
                else if (semester == "2")
                    context.Response.Write("<tr><td  align='center' colspan='15' style='font-weight:bold;'>SECOND TERMINAL</td>");
                else if (semester == "3")
                    context.Response.Write("<tr><td  align='center' colspan='15' style='font-weight:bold;'>FIRST UNIT TEST</td>");
                else if (semester == "4")
                    context.Response.Write("<tr><td  align='center' colspan='15' style='font-weight:bold;'>SECOND UNIT TEST</td>");

                //context.Response.Write("<td rowspan='2' style='vertical-align:middle'>Total</td><td rowspan='2' style='vertical-align:middle'>Average</td><td rowspan='2' style='vertical-align:middle'>Grade</td></tr>");
                context.Response.Write("<td rowspan='2' style='vertical-align:middle'>Total</td><td rowspan='2' style='vertical-align:middle'>Average</td></tr>");
                context.Response.Write("<tr>");
                context.Response.Write("<td>DDO</td><td>OW</td><td>PE</td><td>AC</td><td>PRO</td><td>TOB</td><td>HCW</td><td>OTH</td><td>THE</td><td>OP</td><td>PRAC</td>");
                context.Response.Write("<td>TOTAL(A)</td><td>TOTAL(B)</td><td>TOTAL(A+B)</td><td>GRADE</td>");
                context.Response.Write("</tr>");
                DataTable dtfiler = dvV.ToTable(true, "Student_Code", "Name", "RollNumber");
                for (int y = 0; y < dtfiler.Rows.Count; y++)
                {
                    DataView dvdetails = new DataView(dt, "student_Code=" + Convert.ToString(dtfiler.Rows[y][0]), "", DataViewRowState.CurrentRows);
                    decimal maxTotal = 0, average = 0;
                    total = 0;
                    DataTable dtnew = dvdetails.ToTable(true);
                    if (dtnew != null && dtnew.Rows.Count > 0)
                    {
                        DataTable dtmaxMarks = new DataTable();
                        string sqlminmax = "";

                        maxallsubject = 0;
                        DataTable dtsubwisemew = new DataTable();

                        #region 1st marks
                        if (dtsubject != null && dtsubject.Rows.Count > 0)
                        {
                            for (int x = 0; x < dtsubject.Rows.Count; x++)
                            {
                                total = 0; total1 = 0; total2 = 0;
                                DataView dvsubjectwise = new DataView(dtnew, "subjecttitle='" + Convert.ToString(dtsubject.Rows[x][1]) + "'", "", DataViewRowState.CurrentRows);
                                context.Response.Write("<TR><Td align='center' style='width:2%;'>" + (y + 1).ToString() + "</Td>");
                                context.Response.Write("<Td align='left' style='width:4%;'>" + dtfiler.Rows[y]["Name"].ToString() + "</Td>");
                                context.Response.Write("<Td align='left' style='width:4%;'>" + Convert.ToString(dtsubject.Rows[x][1]) + "</Td>");
                                dtsubwisemew = dvsubjectwise.ToTable();
                                if (dtsubwisemew != null && dtsubwisemew.Rows.Count > 0)
                                {
                                    for (var m = 0; m < dtsubwisemew.Rows.Count; m++)
                                    {
                                        for (int i = 0; i < 15; i++)
                                        {
                                            switch (i)
                                            {
                                                case 0:
                                                    context.Response.Write("<td align='center' style='width:2%;'>" + dtsubwisemew.Rows[m]["Exam8DayObserv"].ToString().ToUpper() + "</td> ");
                                                    total1 += Convert.ToInt32(dtsubwisemew.Rows[m]["Exam8DayObserv"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam8DayObserv"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam8DayObserv"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam8DayObserv"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["Exam8DayObserv"].ToString());
                                                    total += Convert.ToDecimal(dtsubwisemew.Rows[m]["Exam8DayObserv"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam8DayObserv"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam8DayObserv"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam8DayObserv"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["Exam8DayObserv"].ToString());
                                                    break;
                                                case 1:
                                                    context.Response.Write("<td align='center' style='width:2%;'>" + dtsubwisemew.Rows[m]["Exam9OralWork"].ToString().ToUpper() + "</td> ");
                                                    total += Convert.ToDecimal(dtsubwisemew.Rows[m]["Exam9OralWork"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam9OralWork"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam9OralWork"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam9OralWork"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["Exam9OralWork"].ToString());
                                                    total1 += Convert.ToInt32(dtsubwisemew.Rows[m]["Exam9OralWork"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam9OralWork"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam9OralWork"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam9OralWork"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["Exam9OralWork"].ToString());
                                                    break;
                                                case 2:
                                                    context.Response.Write("<td align='center' style='width:2%;'>" + dtsubwisemew.Rows[m]["Exam10PractExeperience"].ToString().ToUpper() + "</td> ");
                                                    total += Convert.ToDecimal(dtsubwisemew.Rows[m]["Exam10PractExeperience"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam10PractExeperience"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam10PractExeperience"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam10PractExeperience"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["Exam10PractExeperience"].ToString());
                                                    total1 += Convert.ToInt32(dtsubwisemew.Rows[m]["Exam10PractExeperience"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam10PractExeperience"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam10PractExeperience"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam10PractExeperience"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["Exam10PractExeperience"].ToString());
                                                    break;
                                                case 3:
                                                    context.Response.Write("<td align='center' style='width:2%;'>" + dtsubwisemew.Rows[m]["Exam11Activity"].ToString().ToUpper() + "</td> ");
                                                    total += Convert.ToDecimal(dtsubwisemew.Rows[m]["Exam11Activity"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam11Activity"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam11Activity"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam11Activity"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["Exam11Activity"].ToString());
                                                    total1 += Convert.ToInt32(dtsubwisemew.Rows[m]["Exam11Activity"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam11Activity"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam11Activity"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam11Activity"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["Exam11Activity"].ToString());
                                                    break;
                                                case 4:
                                                    context.Response.Write("<td align='center' style='width:2%;'>" + dtsubwisemew.Rows[m]["Exam12Project"].ToString().ToUpper() + "</td> ");
                                                    total += Convert.ToDecimal(dtsubwisemew.Rows[m]["Exam12Project"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam12Project"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam12Project"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam12Project"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["Exam12Project"].ToString());
                                                    total1 += Convert.ToInt32(dtsubwisemew.Rows[m]["Exam12Project"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam12Project"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam12Project"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam12Project"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["Exam12Project"].ToString());
                                                    break;
                                                case 5:
                                                    context.Response.Write("<td align='center' style='width:2%;'>" + dtsubwisemew.Rows[m]["Exam13TxtOpenBk"].ToString().ToUpper() + "</td> ");
                                                    total += Convert.ToDecimal(dtsubwisemew.Rows[m]["Exam13TxtOpenBk"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam13TxtOpenBk"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam13TxtOpenBk"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam13TxtOpenBk"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["Exam13TxtOpenBk"].ToString());
                                                    total1 += Convert.ToInt32(dtsubwisemew.Rows[m]["Exam13TxtOpenBk"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam13TxtOpenBk"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam13TxtOpenBk"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam13TxtOpenBk"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["Exam13TxtOpenBk"].ToString());
                                                    break;
                                                case 6:
                                                    context.Response.Write("<td align='center' style='width:2%;'>" + dtsubwisemew.Rows[m]["Exam14HmClswrk"].ToString().ToUpper() + "</td> ");
                                                    total1 += Convert.ToInt32(dtsubwisemew.Rows[m]["Exam14HmClswrk"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam14HmClswrk"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam14HmClswrk"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam14HmClswrk"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["Exam14HmClswrk"].ToString());
                                                    total += Convert.ToDecimal(dtsubwisemew.Rows[m]["Exam14HmClswrk"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam14HmClswrk"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam14HmClswrk"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam14HmClswrk"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["Exam14HmClswrk"].ToString());
                                                    break;
                                                case 7:
                                                    context.Response.Write("<td align='center' style='width:2%;'>" + dtsubwisemew.Rows[m]["Exam15Others"].ToString().ToUpper() + "</td> ");
                                                    total += Convert.ToDecimal(dtsubwisemew.Rows[m]["Exam15Others"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam15Others"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam15Others"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam15Others"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["Exam15Others"].ToString());
                                                    total1 += Convert.ToInt32(dtsubwisemew.Rows[m]["Exam15Others"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam15Others"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam15Others"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam15Others"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["Exam15Others"].ToString());
                                                    break;
                                                case 8:
                                                    context.Response.Write("<td align='center' style='width:2%;'>" + dtsubwisemew.Rows[m]["Exam16Theory"].ToString().ToUpper() + "</td> ");
                                                    total += Convert.ToDecimal(dtsubwisemew.Rows[m]["Exam16Theory"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam16Theory"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam16Theory"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam16Theory"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["Exam16Theory"].ToString());
                                                    total2 += Convert.ToInt32(dtsubwisemew.Rows[m]["Exam16Theory"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam16Theory"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam16Theory"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam16Theory"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["Exam16Theory"].ToString());
                                                    break;
                                                case 9:
                                                    context.Response.Write("<td align='center' style='width:2%;'>" + dtsubwisemew.Rows[m]["Exam17Prac"].ToString().ToUpper() + "</td> ");
                                                    total += Convert.ToDecimal(dtsubwisemew.Rows[m]["Exam17Prac"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam17Prac"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam17Prac"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam17Prac"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["Exam17Prac"].ToString());
                                                    total2 += Convert.ToInt32(dtsubwisemew.Rows[m]["Exam17Prac"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam17Prac"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam17Prac"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam17Prac"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["Exam17Prac"].ToString());
                                                    break;
                                                case 10:
                                                    context.Response.Write("<td align='center' style='width:2%;'>" + dtsubwisemew.Rows[m]["Exam17OralPrac"].ToString().ToUpper() + "</td> ");
                                                    total2 += Convert.ToInt32(dtsubwisemew.Rows[m]["Exam17OralPrac"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam17OralPrac"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam17OralPrac"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam17OralPrac"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["Exam17OralPrac"].ToString());
                                                    total += Convert.ToDecimal(dtsubwisemew.Rows[m]["Exam17OralPrac"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["Exam17OralPrac"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["Exam17OralPrac"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["Exam17OralPrac"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["Exam17OralPrac"].ToString());
                                                    break;
                                                case 11:
                                                    if (total1.ToString() != "")
                                                        context.Response.Write("<td align='center' style='width:2%;'>" + total1 + "</td> ");
                                                    else
                                                        context.Response.Write("<td align='center' style='width:2%;'>-</td> ");
                                                    break;
                                                case 12:
                                                    if (total2.ToString() != "")
                                                        context.Response.Write("<td align='center' style='width:2%;'>" + total2 + "</td> ");
                                                    else
                                                        context.Response.Write("<td align='center' style='width:2%;'>-</td> ");
                                                    break;
                                                case 13:
                                                    maxallsubject += Convert.ToInt32(total);
                                                    if (total.ToString() != "")
                                                        context.Response.Write("<td align='center' style='width:2%;'>" + total + "</td> ");
                                                    else
                                                        context.Response.Write("<td align='center' style='width:2%;'>-</td> ");
                                                    break;
                                                case 14:
                                                    maxtotal = Convert.ToInt32(dtsubject.Rows[x][2]);
                                                    string grd = Getgradepoints(total, maxtotal, 0);
                                                    if (grd != "")
                                                        context.Response.Write("<td align='center' style='width:2%;'>" + grd + "</td> ");
                                                    else
                                                        context.Response.Write("<td align='center' style='width:2%;'>&nbsp;</td> ");
                                                    break;
                                            }//switch
                                        }//for i
                                    }//for dtsubwisemew 
                                }//if dtsubwisemew null
                                else
                                {
                                    for (int i = 0; i < 14; i++)
                                        context.Response.Write("<td align='center' style='width:2%;'>-</td>");
                                    context.Response.Write("</tr>");
                                }
                                context.Response.Write("<Td align='center' style='width:2%;'>" + maxallsubject + "</Td>");
                                average = maxallsubject / 2;
                                context.Response.Write("<Td align='center' style='width:2%;'>" + average + "</Td>");
                                maxsem1 = Convert.ToInt32(dtsubject.Rows[x][2]);
                                //string grdD = Getgradepoints(maxallsubject, maxsem1, 0);
                                //if (grdD != "")
                                //    context.Response.Write("<Td align='center' style='width:2%;'>" + grdD + "</Td>");
                                //else
                                //    context.Response.Write("<Td align='center' style='width:2%;'>&nbsp;</Td>");
                                context.Response.Write("</tr>");
                            }//for
                        }//if    
                        #endregion

                    }//if dtnew null
                }//for (int y = 0; y < dtfiler.Rows.Count; y++)
            }


            //context.Response.End();
        }
        catch (Exception ex)
        {
        }
        context.Response.Write("</Table>");
        context.Response.Write("</font>");
        context.Response.Flush();
        Context.Response.End();
        return "PrimaryGreensheet.xls";
    }

    public static string Getgradepoints(decimal total, decimal outofmarks, decimal percent)
    {
        OperationClass operation = new OperationClass();
        string Grade = "";
        try
        {
            DataTable dtgrade = operation.GetTable4Command("select * from tblgrade");
            if (percent == 0)
            {
                if (outofmarks != 0)
                    percent = Convert.ToDecimal(total / outofmarks) * 100;
                else
                    percent = -1;
            }
            if (outofmarks != 0)
            {
                foreach (DataRow rgrade in dtgrade.Rows)
                {
                    bool isgrade = false;
                    string[] splititem = Convert.ToString(rgrade["marks"]).Split('-');
                    if (splititem.Length > 1)
                    {
                        foreach (string ss in splititem)
                            if (Convert.ToDecimal(ss) <= percent)
                            {
                                Grade = Convert.ToString(rgrade["Grades"]);
                                isgrade = true;
                                break;
                            }
                            else
                                Grade = "F";
                    }
                    else
                    {
                        if (Convert.ToDecimal(rgrade["marks"]) <= percent)
                        {
                            Grade = Convert.ToString(rgrade["Grades"]);
                            isgrade = true;
                            break;
                        }
                        else
                            Grade = "F";
                    }
                    if (isgrade)
                        break;
                }
            }
            else
                Grade = "";
        }
        catch (Exception)
        {
            return null;
        }
        return Grade;
    }

    [WebMethod]
    public string DownloadPrePrimaryGreensheets(string HeaderName)
    {
        string id0 = Request.QueryString[0];
        string id1 = Request.QueryString[1];
        string semester = Request.QueryString[2];
        string subject = "";
        if (Request.QueryString[3] == "")
            subject = "";
        else
            subject = Request.QueryString[3];
        string BatchId = Request.QueryString[4];
        string standard = Request.QueryString[5];
        string division = Request.QueryString[6];
        OperationClass operation = new OperationClass();
        string address = operation.ExecuteScalar4Command(string.Format(@"select address from tblcompanymaster where Isselected=1"));
        DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
        HttpContext context = HttpContext.Current;
        context.Response.Clear();
        context.Response.ClearContent();
        context.Response.ClearHeaders();
        context.Response.Buffer = true;
        context.Response.ContentType = "application/vnd.ms-excel";
        context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
        context.Response.AddHeader("content-disposition", "attachment;filename=Pre-primaryGreensheet.xls");
        context.Response.ContentEncoding = Encoding.UTF8;
        context.Response.Charset = "";
        context.Response.Write("<BR>");
        DataTable dtsubjecSem1 = new DataTable();
        string sqlsubject = "";
        if (subject == "")
            sqlsubject = string.Format(@"select distinct subjectcode,title,sum(convert(int,replace(maxmarks,'NA',''))) from tblcoursemaster where semester={0} and upper(Batchcode)='{1}' and 
class_name='{2}' and acadmic_year={3} group by subjectcode,title order by subjectcode", semester, BatchId.ToUpper(), standard, Convert.ToInt32(HttpContext.Current.Session["Year"]));
        else
            sqlsubject = string.Format(@"select distinct subjectcode,title,sum(convert(int,replace(maxmarks,'NA',''))) from tblcoursemaster where semester={0} and upper(Batchcode)='{1}' and 
class_name='{2}' and title like '%{3}%' and acadmic_year={4} group by subjectcode,title order by subjectcode", semester, BatchId.ToUpper(), standard, subject, Convert.ToInt32(HttpContext.Current.Session["Year"]));
        dtsubjecSem1 = operation.GetTable4Command(sqlsubject);
        try
        {
            context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            if (dt.Rows.Count <= 65536)
            {
                string dataLogo = "";
                context.Response.Write("<div align='center' style='width:100%;'><table border='1'><tr><td colspan='1'>");
                string path = HttpContext.Current.Server.MapPath("../images/Picture3.png");
                using (FileStream fs = new FileStream(path, FileMode.Open))
                {
                    byte[] byt = new byte[fs.Length];
                    fs.Read(byt, 0, (int)fs.Length);
                    dataLogo = HexEncoding.ToString(byt);
                }
                context.Response.Write("<img style='width:100px;height:100px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/>");
                //context.Response.Write("<img style='width:50px;height:50px;' src='../images/ht.jpg' />");
                context.Response.Write("</td><td colspan='16' align='center'><font style='color:blue;font-size:15.0pt;  font-family:algerian;'><b>");
                context.Response.Write(Convert.ToString(dt.Rows[0]["SchoolName"]).ToUpper() + "</b></font></td></tr></table></div>");
                context.Response.Write("<div align='center' style='width:100%;'><font style='font-size:9.0pt; font-family:arial;'>" + Convert.ToString(dt.Rows[0]["SchoolAddress"]).ToUpper() + "</font></div>");
                context.Response.Write("<div align='center' style='width:100%;'><font style='color:red;font-size:14.0pt; font-family:arial;'><u>PRE-PRIMARY " + HeaderName + "</u></font></div>");
                if (subject == "")
                    context.Response.Write("<div align='center' style='width:100%;'><font size='4px'> Std/Div.: " + Convert.ToString(dt.Rows[0]["Roman"]) + "/" + Convert.ToString(dt.Rows[0]["Division"]).ToUpper() + "\t\t YEAR: " + Convert.ToString(dt.Rows[0]["acadmicyear"]) + "\t\t</font></div>");
                else
                    context.Response.Write("<div align='center' style='width:100%;'><font size='4px'> Std/Div.: " + Convert.ToString(dt.Rows[0]["Roman"]) + "/" + Convert.ToString(dt.Rows[0]["Division"]).ToUpper() + "\t\t YEAR: " + Convert.ToString(dt.Rows[0]["acadmicyear"]) + "\t\t  Sub.: " + Convert.ToString(dt.Rows[0]["subjecttitle"]).ToUpper() + "</font></div>");
                context.Response.Write("<font style='font-size:9.0pt; font-family:Calibri;'>");
                context.Response.Write("<Table border='1px' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white;'>");
                context.Response.Write("<tr>");
                context.Response.Write("<td rowspan='4' align='center' style='width:3%; vertical-align:middle'>SN</td><td rowspan='4' align='center' style='width:10%;vertical-align:middle'>NAME</td><td rowspan='4' align='center' style='width:10%;vertical-align:middle'>SUBJECT</td>");
                int termTotal1 = 0, termTotal2 = 0;
                int ss2 = 0, prac2 = 0, unit2 = 0, total2 = 0, prj2 = 0, oral2 = 0, written2 = 0, ddo2 = 0, maxallsubject = 0;
                int ss1 = 0, prac1 = 0, unit1 = 0, total1 = 0, prj1 = 0, oral1 = 0, written1 = 0, ddo1 = 0, maxtotal = 0, maxtotala = 0, maxtotalb = 0;
                decimal total = 0;
                DataView dvV = null;
                int maxsem1 = 0;
                dvV = new DataView(dt, "ExamUniform<>'' and ExamBehaviour<>'' and ExamSubmision<>'' and ExamAttendence<>'' and ExamPractical<>'' and ExamWritten<>'' and ExamOral<>''", "", DataViewRowState.CurrentRows);
                DataTable dtfiler = dvV.ToTable(true, "Student_Code", "Name", "RollNumber");
                for (int y = 0; y < dtfiler.Rows.Count; y++)
                {
                    DataView dvdetails = new DataView(dt, "student_Code=" + Convert.ToString(dtfiler.Rows[y][0]), "", DataViewRowState.CurrentRows);
                    for (int z = 0; z < dvdetails.ToTable().Rows.Count; z++)
                    {
                        decimal maxTotal = 0, average = 0;
                        total = 0;
                        DataTable dtnew = dvdetails.ToTable(true);
                        if (dtnew != null && dtnew.Rows.Count > 0)
                        {
                            DataTable dtmaxMarks = new DataTable();
                            if (y == 0)
                            {
                                if (semester == "1")
                                    context.Response.Write("<tr><td  align='center' colspan='11' style='font-weight:bold;'>FIRST TERMINAL</td>");
                                else if (semester == "2")
                                    context.Response.Write("<tr><td  align='center' colspan='11' style='font-weight:bold;'>SECOND TERMINAL</td>");
                                else if (semester == "3")
                                    context.Response.Write("<tr><td  align='center' colspan='11' style='font-weight:bold;'>FIRST UNIT TEST</td>");
                                else if (semester == "4")
                                    context.Response.Write("<tr><td  align='center' colspan='11' style='font-weight:bold;'>SECOND UNIT TEST</td>");
                                context.Response.Write("<td rowspan='3' style='vertical-align:middle'>Total</td>");
                                context.Response.Write("<td rowspan='3' style='vertical-align:middle'>Average</td>");
                                //context.Response.Write("<td rowspan='3' style='vertical-align:middle'>Grade</td>");
                                context.Response.Write("</tr>");
                                context.Response.Write("<tr>");
                                context.Response.Write("<td  align='center' colspan='5' style='font-weight:bold;'>FORMATIVE EVALUATION</td>");
                                context.Response.Write("<td  align='center' colspan='2' style='font-weight:bold;'>SUMMATIVE EVALUATION</td>");
                                context.Response.Write("<td  align='center' colspan='4' style='font-weight:bold;'>&nbsp;</td>");
                                context.Response.Write("</tr>");
                                context.Response.Write("<tr>");
                                context.Response.Write("<td>UNM</td> <td>BHR</td><td>SBM</td><td>ATD</td><td>PRAC</td><td>WRT</td><td>ORAL</td>");
                                context.Response.Write("<td>TOTAL(A)</td> <td>TOTAL(B)</td><td>C1=TOTAL(A+B)</td><td>GRADE</td>");
                                context.Response.Write("</tr>");
                            }
                            string sqlminmax = "";
                            termTotal1 = oral1 + written1 + prac1 + unit1 + ss1 + prj1;
                            context.Response.Write("</Tr>");
                            maxallsubject = 0;
                            DataTable dtsubwisemew = new DataTable();
                            for (int x = 0; x < dtsubjecSem1.Rows.Count; x++)
                            {
                                #region if sem1
                                if (dtsubjecSem1.Rows.Count > 0)
                                {
                                    context.Response.Write("<TR>");
                                    context.Response.Write("<Td align='center' style='width:3%;'>" + (y + 1).ToString() + "</Td>");                                                 //roll number td
                                    context.Response.Write("<Td align='left' style='width:8%;'>" + dtfiler.Rows[y]["Name"].ToString() + "</Td>");
                                    total = 0; total1 = 0; total2 = 0;
                                    DataView dvsubjectwise = new DataView(dtnew, "subjecttitle='" + Convert.ToString(dtsubjecSem1.Rows[x][1]) + "'", "", DataViewRowState.CurrentRows);
                                    dtsubwisemew = dvsubjectwise.ToTable();
                                    if (dtsubwisemew != null && dtsubwisemew.Rows.Count > 0)
                                    {
                                        for (var m = 0; m < dtsubwisemew.Rows.Count; m++)
                                        {
                                            context.Response.Write("<Td align='center' style='width:3%;'>" + Convert.ToString(dtsubjecSem1.Rows[x][1]) + "</Td>");
                                            #region for
                                            for (int i = 0; i < 11; i++)
                                            {
                                                switch (i)
                                                {
                                                    case 0:
                                                        context.Response.Write("<td align='center' style='width:3%;'>" + dtsubwisemew.Rows[m]["ExamUniform"].ToString().ToUpper() + "</td> ");
                                                        total1 += Convert.ToInt32(dtsubwisemew.Rows[m]["ExamUniform"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["ExamUniform"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["ExamUniform"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["ExamUniform"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["ExamUniform"].ToString());
                                                        total += Convert.ToDecimal(dtsubwisemew.Rows[m]["ExamUniform"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["ExamUniform"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["ExamUniform"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["ExamUniform"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["ExamUniform"].ToString());
                                                        break;
                                                    case 1:
                                                        context.Response.Write("<td align='center' style='width:3%;'>" + dtsubwisemew.Rows[m]["ExamBehaviour"].ToString().ToUpper() + "</td> ");
                                                        total += Convert.ToDecimal(dtsubwisemew.Rows[m]["ExamBehaviour"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["ExamBehaviour"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["ExamBehaviour"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["ExamBehaviour"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["ExamBehaviour"].ToString());
                                                        total1 += Convert.ToInt32(dtsubwisemew.Rows[m]["ExamBehaviour"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["ExamBehaviour"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["ExamBehaviour"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["ExamBehaviour"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["ExamBehaviour"].ToString());
                                                        break;
                                                    case 2:
                                                        context.Response.Write("<td align='center' style='width:3%;'>" + dtsubwisemew.Rows[m]["ExamSubmision"].ToString().ToUpper() + "</td> ");
                                                        total += Convert.ToDecimal(dtsubwisemew.Rows[m]["ExamSubmision"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["ExamSubmision"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["ExamSubmision"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["ExamSubmision"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["ExamSubmision"].ToString());
                                                        total1 += Convert.ToInt32(dtsubwisemew.Rows[m]["ExamSubmision"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["ExamSubmision"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["ExamSubmision"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["ExamSubmision"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["ExamSubmision"].ToString());
                                                        break;
                                                    case 3:
                                                        context.Response.Write("<td align='center' style='width:3%;'>" + dtsubwisemew.Rows[m]["ExamAttendence"].ToString().ToUpper() + "</td> ");
                                                        total += Convert.ToDecimal(dtsubwisemew.Rows[m]["ExamAttendence"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["ExamAttendence"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["ExamAttendence"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["ExamAttendence"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["ExamAttendence"].ToString());
                                                        total1 += Convert.ToInt32(dtsubwisemew.Rows[m]["ExamAttendence"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["ExamAttendence"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["ExamAttendence"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["ExamAttendence"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["ExamAttendence"].ToString());
                                                        break;
                                                    case 4:
                                                        context.Response.Write("<td align='center' style='width:3%;'>" + dtsubwisemew.Rows[m]["ExamPractical"].ToString().ToUpper() + "</td> ");
                                                        total += Convert.ToDecimal(dtsubwisemew.Rows[m]["ExamPractical"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["ExamPractical"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["ExamPractical"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["ExamPractical"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["ExamPractical"].ToString());
                                                        total1 += Convert.ToInt32(dtsubwisemew.Rows[m]["ExamPractical"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["ExamPractical"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["ExamPractical"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["ExamPractical"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["ExamPractical"].ToString());
                                                        break;
                                                    case 5:
                                                        context.Response.Write("<td align='center' style='width:3%;'>" + dtsubwisemew.Rows[m]["ExamWritten"].ToString().ToUpper() + "</td> ");
                                                        total += Convert.ToDecimal(dtsubwisemew.Rows[m]["ExamWritten"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["ExamWritten"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["ExamWritten"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["ExamWritten"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["ExamWritten"].ToString());
                                                        total2 += Convert.ToInt32(dtsubwisemew.Rows[m]["ExamWritten"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["ExamWritten"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["ExamWritten"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["ExamWritten"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["ExamWritten"].ToString());
                                                        break;
                                                    case 6:
                                                        context.Response.Write("<td align='center' style='width:3%;'>" + dtsubwisemew.Rows[m]["ExamOral"].ToString().ToUpper() + "</td> ");
                                                        total1 += Convert.ToInt32(dtsubwisemew.Rows[m]["ExamOral"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["ExamOral"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["ExamOral"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["ExamOral"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["ExamOral"].ToString());
                                                        total += Convert.ToDecimal(dtsubwisemew.Rows[m]["ExamOral"].ToString() == "" ? "0" : dtsubwisemew.Rows[m]["ExamOral"].ToString() == "null" ? "0" : dtsubwisemew.Rows[m]["ExamOral"].ToString().ToLower() == "a" ? "0" : dtsubwisemew.Rows[m]["ExamOral"].ToString().ToLower() == "na" ? "0" : dtsubwisemew.Rows[m]["ExamOral"].ToString());
                                                        break;
                                                    case 7:
                                                        if (total1.ToString() != "")
                                                            context.Response.Write("<td align='center' style='width:3%;'>" + total1 + "</td> ");
                                                        else
                                                            context.Response.Write("<td align='center' style='width:3%;'>&NBSP;</td> ");
                                                        break;
                                                    case 8:
                                                        if (total2.ToString() != "")
                                                            context.Response.Write("<td align='center' style='width:3%;'>" + total2 + "</td> ");
                                                        else
                                                            context.Response.Write("<td align='center' style='width:3%;'>&NBSP;</td> ");
                                                        break;
                                                    case 9:
                                                        maxtotal += Convert.ToInt32(total);
                                                        maxallsubject += Convert.ToInt32(total);
                                                        if (total.ToString() != "")
                                                            context.Response.Write("<td align='center' style='width:3%;'>" + total + "</td> ");
                                                        else
                                                            context.Response.Write("<td align='center' style='width:3%;'>&NBSP;</td> ");
                                                        break;
                                                    case 10:
                                                        maxsem1 = Convert.ToInt32(dtsubjecSem1.Rows[x][2]);
                                                        string g = Getgradepoints(total, maxsem1, 0);
                                                        if (g == "")
                                                            context.Response.Write("<td align='center' style='width:3%;'>&nbsp;</td> ");
                                                        else
                                                            context.Response.Write("<td align='center' style='width:3%;'>" + g + "</td> ");
                                                        break;
                                                }//switch
                                            }//for i
                                            context.Response.Write("<Td align='center' style='width:3%;'>" + maxallsubject + "</Td>");
                                            average = maxallsubject / 2;
                                            context.Response.Write("<Td align='center' style='width:3%;'>" + average + "</Td>");
                                            //string grd = Getgradepoints(maxallsubject, maxsem1, 0);
                                            //if (grd == "")
                                            //    context.Response.Write("<Td align='center' style='width:3%;'>&nbsp;</Td>");
                                            //else
                                            //    context.Response.Write("<Td align='center' style='width:3%;'>" + grd + "</Td>");
                                            //break;
                                            #endregion
                                        }// for dtsubwisemew                                        
                                    }// if dtsubwisemew null
                                    else
                                    {
                                        context.Response.Write("<td>" + Convert.ToString(dtsubjecSem1.Rows[x][1]) + "</td>");
                                        for (int i = 0; i < 10; i++)
                                            context.Response.Write("<td>-</td>");
                                    }
                                }//if
                                #endregion
                            }//for
                            break;
                        } //dtnew
                    }//dvdetails
                    context.Response.Write("</tr>");
                }//dtfiler
            }
        }
        catch (Exception e)
        {
        }
        context.Response.Write("</Table>");
        context.Response.Write("</font>");
        context.Response.Flush();
        context.Response.End();
        return "Pre-primaryGreensheet.xls";
    }

    private void NormalExcelFileAllPending(string MinusColumn)
    {
        try
        {
            DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            // DataTable dt = (DataTable)HttpContext.Current.Session["feechat"];
            if (dt.Rows.Count > 0)
            {
                HttpContext context = HttpContext.Current;
                context.Response.Clear();
                context.Response.ClearContent();
                context.Response.ClearHeaders();
                context.Response.Buffer = true;
                context.Response.ContentType = "application/vnd.ms-excel";
                context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                context.Response.AddHeader("content-disposition", "attachment;filename=Report_" + Convert.ToString(Request.QueryString["Heading"]) + " - " + DateTime.Now + ".xls");
                context.Response.ContentEncoding = Encoding.UTF8;
                context.Response.Charset = "";
                context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
                context.Response.Write("<BR><BR><BR>");
                OperationClass operation = new OperationClass();
                DataTable dts = new DataTable();
                dts = operation.GetTable4Command("select upper(CompanyName) as CompanyName, Address from tblcompanymaster where Isselected=1");
                context.Response.Write("<div align='center'  style='color:blue;width:100%;font-weight:bold; font-size:18px;  font-family:algerian; margin:0px;'>" + Convert.ToString(dts.Rows[0]["CompanyName"]) + "</div>");
                context.Response.Write("<div align='center'  style='width:100%;font-weight:bold; font-size:12px; font-family:arial; margin:0px;'>" + Convert.ToString(dts.Rows[0]["Address"]) + "</font></div>");
                context.Response.Write("<div align='center'  style='color:red;width:100%;font-weight:bold; font-size:12px; font-family:arial; margin:0px;'>" + Convert.ToString(Request.QueryString["Heading"]) + " :- " + DateTime.Today.ToString("dd/MM/yyyy") + "</font></div>");
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
                decimal termfee = 0, installfee = 0, totalfee = 0, busfee = 0, dancefee = 0, monthfee = 0, computerfee = 0, examfee = 0;

                if (dt.Rows.Count <= 65536)
                {
                    int ColumnNo = dt.Columns.Count;
                    if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                        ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
                    for (int i = 0; i < ColumnNo; i++)
                    {
                        if (i < 12)
                        {
                            context.Response.Write("<Td>");
                            context.Response.Write("<B>");
                            context.Response.Write(dt.Columns[i].ColumnName.ToUpper());
                            context.Response.Write("</B>");
                            context.Response.Write("</Td>");
                        }
                    }
                    context.Response.Write("</TR>");
                    foreach (DataRow row in dt.Rows)
                    {
                        context.Response.Write("<TR>");
                        for (int i = 0; i < ColumnNo; i++)
                        {
                            if (i < 12)
                            {
                                context.Response.Write("<Td>");
                                context.Response.Write(row[i].ToString());
                                context.Response.Write("</Td>");
                            }
                            if (Convert.ToInt32(HttpContext.Current.Session["Reportid"]) == 1)
                            {
                                if (i == 6)
                                    installfee += Convert.ToDecimal(row[6]);
                                else if (i == 7)
                                    termfee += Convert.ToDecimal(row[7]);
                                else if (i == 12)
                                    monthfee += Convert.ToDecimal(row[12]);
                                else if (i == 13)
                                    computerfee += Convert.ToDecimal(row[13]);
                                else if (i == 14)
                                    busfee += Convert.ToDecimal(row[14]);
                                else if (i == 15)
                                    dancefee += Convert.ToDecimal(row[15]);
                                else if (i == 16)
                                    examfee += Convert.ToDecimal(row[16]);
                            }
                        }
                        context.Response.Write("</TR>");
                    }
                }
                totalfee = installfee + termfee + monthfee + computerfee + busfee + dancefee + examfee;
                #region id=1
                if (Convert.ToInt32(HttpContext.Current.Session["Reportid"]) == 1)
                {
                    context.Response.Write("<TR>");
                    context.Response.Write("<Td align='center' colspan='4'><b>Total</b></Td>");

                    context.Response.Write("<Td><b>" + decimal.Round(monthfee, 2) + "</b></Td>");
                    context.Response.Write("<Td><b>" + decimal.Round(computerfee, 2) + "</b></Td>");
                    context.Response.Write("<Td><b>" + decimal.Round(installfee, 2) + "</b></Td>");
                    context.Response.Write("<Td><b>" + decimal.Round(termfee, 2) + "</b></Td>");
                    context.Response.Write("<Td><b>" + decimal.Round(examfee, 2) + "</b></Td>");
                    context.Response.Write("<Td><b>" + decimal.Round(busfee, 2) + "</b></Td>");
                    context.Response.Write("<Td><b>" + decimal.Round(dancefee, 2) + "</b></Td>");
                    context.Response.Write("<Td><b>" + decimal.Round(totalfee, 2) + "</b></Td>");
                    context.Response.Write("</TR>");
                }
                #endregion

                context.Response.Write("</Table>");
                context.Response.Write("</font>");
                HttpContext.Current.Session["Reportid"] = "0";
                context.Response.Flush();
                context.Response.End();

            }
        }
        catch (Exception e)
        {

        }
    }

    private void NormalExcelFileFeeChart(string MinusColumn)
    {
        try
        {
            DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            //string date = (string)HttpContext.Current.Session["date"];
            OperationClass opera = new OperationClass();
            // DataTable dt = (DataTable)HttpContext.Current.Session["feechat"];
            if (dt.Rows.Count > 0)
            {
                HttpContext context = HttpContext.Current;
                context.Response.Clear();
                context.Response.ClearContent();
                context.Response.ClearHeaders();
                context.Response.Buffer = true;
                context.Response.ContentType = "application/vnd.ms-excel";
                context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                context.Response.AddHeader("content-disposition", "attachment;filename=Report_" + Convert.ToString(Request.QueryString["Heading"]) + "_" + DateTime.Now + ".xls");
                context.Response.ContentEncoding = Encoding.UTF8;
                context.Response.Charset = "";
                string Acadmicyear = opera.ExecuteScalar4Command("select (acadmicyear) from tblcompanymaster where Isselected=1");
                context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
                context.Response.Write("<BR><BR><BR>");
                OperationClass operation = new OperationClass();
                DataTable dts = operation.GetTable4Command("select upper(CompanyName) as CompanyName,Address,acadmicyear from tblcompanymaster where Isselected=1");
                context.Response.Write("<div align='center'  style='color:blue;width:100%;font-weight:bold; font-size:18px; font-family:algerian; margin:0px;'>" + Convert.ToString(dts.Rows[0]["CompanyName"]) + "</div>");
                context.Response.Write("<div align='center'  style='width:100%;font-weight:bold; font-size:12px; font-family:arial; margin:0px;'>" + Convert.ToString(dts.Rows[0]["Address"]) + "</font></div>");
                context.Response.Write("<div align='center'  style='color:red;width:100%;font-weight:bold; font-size:12px; font-family:arial; margin:0px;'>" + Convert.ToString(Request.QueryString["Heading"]) + " :- " + DateTime.Today.ToString("dd/MM/yyyy") + "</font></div>");
                //context.Response.Write("<div align='center'  style='width:100%;font-weight:bold; font-size:12px; font-family:arial; margin:0px; font margin:0px;'> Acadmic Yeat :&emsp;" + Acadmicyear + "</div>");
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
                decimal Total = 0, Paid = 0, Discount = 0, Balance = 0, latefee = 0;

                if (dt.Rows.Count <= 65536)
                {
                    int ColumnNo = dt.Columns.Count;
                    if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                        ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
                    for (int i = 0; i < ColumnNo; i++)
                    {
                        if (i != 8)
                        {
                            context.Response.Write("<Td>");
                            context.Response.Write("<B>");
                            context.Response.Write(dt.Columns[i].ColumnName.ToUpper());
                            context.Response.Write("</B>");
                            context.Response.Write("</Td>");
                        }
                    }
                    context.Response.Write("</TR>");
                    foreach (DataRow row in dt.Rows)
                    {
                        context.Response.Write("<TR>");
                        for (int i = 0; i < ColumnNo; i++)
                        {
                            if (i != 8)
                            {
                                if (i < 4)
                                {
                                    if (i == 1)
                                        context.Response.Write("<Td style='width:180px;' align='left'>");
                                    else
                                        context.Response.Write("<Td style='width:80px;' align='left'>");
                                }
                                else
                                    context.Response.Write("<Td style='width:80px;' align='right'>");
                                context.Response.Write(row[i].ToString());
                                context.Response.Write("</Td>");
                            }

                            if (i == 4 && Convert.ToString(row[6]) != "RTE")
                                Total += Convert.ToDecimal(row[4]);
                            else if (i == 5)
                                Paid += Convert.ToDecimal(row[5]);
                            else if (i == 8)
                                Discount += Convert.ToDecimal(row[8]);
                            else if (i == 7)
                                Balance += Convert.ToDecimal(row[7]);
                            else if (i == 9)
                            {
                                latefee += Convert.ToDecimal(row[9]);
                            }
                        }
                        context.Response.Write("</TR>");
                    }
                }
                context.Response.Write("<TR>");
                context.Response.Write("<Td align='center' colspan='4'><b>Total</b></Td>");

                context.Response.Write("<Td><b>" + Total + "</b></Td>");
                context.Response.Write("<Td><b>" + Paid + "</b></Td>");
                context.Response.Write("<Td>" + Discount + "</b></Td>");
                context.Response.Write("<Td><b>" + Balance + "</b></Td>");
                context.Response.Write("<Td><b>" + latefee + "</b></Td>");

                context.Response.Write("</TR>");

                context.Response.Write("</Table>");
                context.Response.Write("</font>");
                HttpContext.Current.Session["Reportid"] = "0";
                context.Response.Flush();
                context.Response.End();
            }
        }
        catch (Exception e)
        {

        }
    }

    private void NormalExcelFileAdmissionReg(string MinusColumn)
    {
        try
        {
            DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            OperationClass opera = new OperationClass();
            // DataTable dt = (DataTable)HttpContext.Current.Session["feechat"];
            if (dt.Rows.Count > 0)
            {
                HttpContext context = HttpContext.Current;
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
                context.Response.Write("<div align='center'  style='width:100%; font-family:algerian;font-size:20px;font-weight:bold;color:blue;'>" + SchoolName.ToUpper() + "</div>");
                context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:13px;font-weight:bold;'>" + Address.ToUpper() + "</div>");
                context.Response.Write("<div align='center'  style='width:100%;font-family:Arial;font-size:14px;font-weight:bold;color:red;'>" + Convert.ToString(Request.QueryString["Heading"]) + " :- " + date + "</div>");
                //context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:15px;font-weight:bold;'>Academic Year:-" + Acadmicyear + "</div>");
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
                decimal Totalfee = 0, Paidfee = 0, Admission = 0, Termi = 0, Termii = 0, Form = 0, Exam = 0, Other = 0, Lab = 0, Activity = 0,  conssesion = 0,
                sports = 0, material = 0, Icard = 0, Fund = 0, Tuition = 0, Balance = 0, Totalnet=0,    concession=0;
                int Count = 0;


                 context.Response.Write("</td></TR><TR>");
               //  context.Response.Write("<td>Sr.No</td>");
                 context.Response.Write("<td>Date</td>");
                 context.Response.Write("<td>Section</td>");
                 context.Response.Write("<td>Standard</td>");
                 context.Response.Write("<td>Division</td>");
                 context.Response.Write("<td>Admission type</td>");
                 context.Response.Write("<td>Student Name</td>");
                 context.Response.Write("<td>Receipt No</td>");
                 context.Response.Write("<td>Total Yearly Fees</td>");
                 context.Response.Write("<td>Total Amount For Admission</td>");
                 context.Response.Write("<td>Concession</td>");
                 context.Response.Write("<td>Paid</td>");
                 context.Response.Write("<td>Balance</td>");

                 if (dt.Rows.Count <= 65536)
                 {
                     int ColumnNo = dt.Columns.Count;
                     if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                         ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
                //    for (int i = 0; i < ColumnNo; i++)
                //    {
                //        context.Response.Write("<Td>");
                //        context.Response.Write("<B>");
                //        //context.Response.Write("<Td align='center'>");
                //        // context.Response.Write("<B>");
                //         if (dt.Columns[i].ColumnName == "materialcharge")
                //    {
                //        context.Response.Write("material");
                //    }
                //    else if (dt.Columns[i].ColumnName == "Other")
                //    {
                //        context.Response.Write("Miscellaneous");
                //    }
                //    else if (dt.Columns[i].ColumnName == "Sports")
                //    {
                //        context.Response.Write("A.V");
                //    }
                //    else if (dt.Columns[i].ColumnName == "ICard")
                //    {
                //        context.Response.Write("ID");

                //    }
                //    else if (dt.Columns[i].ColumnName== "IT(L.B.F)")
                //    {
                //        context.Response.Write("IT");
                //    }
                //    else
                //    {
                //        context.Response.Write(dt.Columns[i].ColumnName);
                //    }
                //    context.Response.Write("</B>");
                //    context.Response.Write("</Td>");
                
                //    }
                    context.Response.Write("</TR>");
                    foreach (DataRow row in dt.Rows)
                    {
                        
                        context.Response.Write("<TR>");
                        for (int i = 0; i < ColumnNo; i++)
                        {
                            context.Response.Write("<Td>");
                            context.Response.Write(row[i].ToString());
                            context.Response.Write("</Td>");

                            //if (i == 6)
                            //    Admission += Convert.ToDecimal(row[6]);
                            //else if (i == 7)
                            //    Form += Convert.ToDecimal(row[7]);
                            //else if (i == 11)
                            //    Tuition += Convert.ToDecimal(row[11]);
                            //else if (i == 8)
                            //    Termi += Convert.ToDecimal(row[8]);
                            //else if (i == 9)
                            //    Termii += Convert.ToDecimal(row[9]);
                            //else if (i == 10)
                            //    Lab += Convert.ToDecimal(row[10]);
                            //else if (i == 15)
                            //    Other += Convert.ToDecimal(row[15]);
                            //else if (i == 13)
                            //    material += Convert.ToDecimal(row[13]);
                            //else if (i == 14)
                            //    Icard += Convert.ToDecimal(row[14]);
                            //else if (i == 12)
                            //    Exam += Convert.ToDecimal(row[12]);
                            //else if (i == 17)
                            //    Activity += Convert.ToDecimal(row[17]);
                            //else if (i == 16)
                            //    sports += Convert.ToDecimal(row[16]);
                            //else if (i == 18)
                            //   Fund  += Convert.ToDecimal(row[18]);
                            ////else if (i == 17)
                            ////    securitydeposite += Convert.ToDecimal(row[17]);
                            ////else if (i == 18)
                            ////    charity += Convert.ToDecimal(row[18]);
                            //else if (i == 19)
                            //    Totalfee += Convert.ToDecimal(row[17]);
                            //else if (i == 20)
                            //    conssesion += Convert.ToDecimal(row[18]);
                            //else if (i == 21)
                            //    Paidfee += Convert.ToDecimal(row[19]);
                            //else if (i == 22)
                            //    Balance += Convert.ToDecimal(row[20]);

                            //        if (i == 7)
                            //    Admission += Convert.ToDecimal(row[7] == DBNull.Value ? 0.00 : row[7]);
                            //else if (i == 6)
                            //    Form += Convert.ToDecimal(row[6]);
                            //else if (i == 8)
                            //    Tuition += Convert.ToDecimal(row[8]);
                            //else if (i == 9)
                            //    Termi += Convert.ToDecimal(row[9] == DBNull.Value ? 0.00 : row[9]);
                            //else if (i == 10)
                            //    Termii += Convert.ToDecimal(row[10]);
                            ////else if (i == 10)
                            ////    Lab += Convert.ToDecimal(row[8] == DBNull.Value ? 0.00 : row[8]);
                            //else if (i == 15)
                            //    Other += Convert.ToDecimal(row[15]);
                            //else if (i == 11)
                            //    material += Convert.ToDecimal(row[11]);
                            //else if (i == 12)
                            //    Icard += Convert.ToDecimal(row[12]);
                            //else if (i == 16)
                            //    Exam += Convert.ToDecimal(row[16]);
                            //else if (i == 13)
                            //    Activity += Convert.ToDecimal(row[13]);
                            //else if (i == 14)
                            //    sports += Convert.ToDecimal(row[14]);
                            //else if (i == 19)
                            //    conssesion += Convert.ToDecimal(row[19]);
                            //else if (i == 17)
                            //    Fund += Convert.ToDecimal(row[17]);
                            ////else if (i == 17)
                            ////    security += Convert.ToDecimal(row[17]);
                            ////else if (i == 18)
                            //    //charity += Convert.ToDecimal(row[18]);
                            //else if (i == 18)
                            //    Totalfee += Convert.ToDecimal(row[18]);
                            //else if (i == 20)
                            //    Paidfee += Convert.ToDecimal(row[20]);
                            //else if (i == 21)
                            //    Balance += Convert.ToDecimal(row[21]);


                            if (i == 7)
                                Totalfee += Convert.ToDecimal(row[7] == DBNull.Value ? 0.00 : row[7]);
                            else if (i == 8)
                                Totalnet += Convert.ToDecimal(row[8]);
                            else if (i == 9)
                                concession += Convert.ToDecimal(row[9]);
                            else if (i == 10)
                                Paidfee += Convert.ToDecimal(row[10] == DBNull.Value ? 0.00 : row[10]);
                            else if (i == 11)
                                Balance += Convert.ToDecimal(row[11]);
                          
                        }
                        Count++;
                        context.Response.Write("</TR>");
                    }
                }
                context.Response.Write("<TR>");
      


                context.Response.Write("<Td align='center' colspan='6'><b>Total</b></Td>");
                context.Response.Write("<Td align='right'><b>" + Count + "</b></Td>");
                context.Response.Write("<Td align='right'><b>" + Totalfee + "</b></Td>");
                context.Response.Write("<Td align='right'><b>" + Totalnet + "</b></Td>");
                context.Response.Write("<Td align='right'><b>" + concession + "</b></Td>");
                context.Response.Write("<Td align='right'><b>" + Paidfee + "</b></Td>");
                context.Response.Write("<Td align='right'><b>" + Balance + "</b></Td>");
       


                context.Response.Write("</TR>");

                context.Response.Write("</Table>");
                context.Response.Write("</font>");
                HttpContext.Current.Session["Reportid"] = "0";
                context.Response.Flush();
                context.Response.End();
            }
        }
        catch (Exception e)
        {

        }
    }

    //private void NormalExcelFileSummery(string MinusColumn)
    //{
    //    try
    //    {
    //        DataTable dt = (DataTable)HttpContext.Current.Session["dt1"];
    //        OperationClass opera = new OperationClass();

    //        decimal total = 0, admission = 0, computer = 0, Idcard = 0, exam = 0, uniform = 0, book = 0, other = 0, bus = 0, installment = 0, additionalfee = 0, otherfee = 0, dancefee = 0, latefee = 0, schoolfund = 0, charity = 0, securitydeposite = 0, chequebounce = 0;

    //        // DataTable dt = (DataTable)HttpContext.Current.Session["feechat"];
    //        if (dt.Rows.Count > 0)
    //        {
    //            HttpContext context = HttpContext.Current;
    //            context.Response.Clear();
    //            string date = (string)HttpContext.Current.Session["date"];
    //            context.Response.ClearContent();
    //            context.Response.ClearHeaders();
    //            context.Response.Buffer = true;
    //            string Address = opera.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
    //            context.Response.ContentType = "application/vnd.ms-excel";
    //            context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
    //            context.Response.AddHeader("content-disposition", "attachment;filename=Report_" + DateTime.Now + ".xls");
    //            context.Response.ContentEncoding = Encoding.UTF8;
    //            context.Response.Charset = "";
    //            string Acadmicyear = opera.ExecuteScalar4Command("select (acadmicyear) from tblcompanymaster where Isselected=1");
    //            context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
    //            context.Response.Write("<BR><BR><BR>");
    //            OperationClass operation = new OperationClass();
    //            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
    //            context.Response.Write("<div align='center'  style='width:100%; font-family:algerian;font-size:20px;font-weight:bold;'>" + SchoolName.ToUpper() + "</div>");
    //            context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:13px;font-weight:bold;'>" + Address.ToUpper() + "</div>");
    //            context.Response.Write("<div align='center'  style='width:100%;font-family:Arial;font-size:14px;font-weight:bold;'>" + Convert.ToString(Request.QueryString["Heading"]) + " &emsp;From:&nbsp;" + HttpContext.Current.Session["stdate"] + "&emsp;To:&nbsp;" + HttpContext.Current.Session["eddate"] + "</div>");
    //            //context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:15px;font-weight:bold;'>Academic Year:-" + Acadmicyear + "</div>");
    //            context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
    //            decimal Totalfee = 0, Paidfee = 0, Admission = 0, Termi = 0, Termii = 0, Form = 0, Exam = 0, Other = 0, Lab = 0, Activity = 0,
    //            sports = 0, material = 0, Icard = 0, Fund = 0, Tuition = 0;

    //            if (dt.Rows.Count <= 65536)
    //            {
    //                int ColumnNo = dt.Columns.Count;
    //                if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
    //                    ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
    //                for (int i = 0; i < ColumnNo; i++)
    //                {
    //                    if (dt.Columns[i].ColumnName.ToUpper() != "ADMISSION")
    //                    {
    //                        if (dt.Columns[i].ColumnName.ToUpper() != "STANDARD")
    //                        {
    //                            context.Response.Write("<Td align='center'>");
    //                            context.Response.Write("<B>");
    //                            context.Response.Write(dt.Columns[i].ColumnName.ToUpper());
    //                            context.Response.Write("</B>");
    //                            context.Response.Write("</Td>");
    //                        }
    //                        else
    //                        {
    //                            context.Response.Write("<Td align='center'>");
    //                            context.Response.Write("<B>");
    //                            context.Response.Write(dt.Columns[i].ColumnName.ToUpper());
    //                            context.Response.Write("</B>");
    //                            context.Response.Write("</Td>");
    //                        }
    //                    }
    //                }
    //                context.Response.Write("<Td align='center'>");
    //                context.Response.Write("<B>");
    //                context.Response.Write("TOTAL");
    //                context.Response.Write("</B>");
    //                context.Response.Write("</Td>");
    //                context.Response.Write("</TR>");
    //                foreach (DataRow row in dt.Rows)
    //                {
    //                    decimal tot = 0;
    //                    context.Response.Write("<TR>");
    //                    for (int i = 0; i < ColumnNo; i++)
    //                    {
    //                        //context.Response.Write("<Td align='center'>");
    //                        //context.Response.Write(row[i].ToString());
    //                        //context.Response.Write("</Td>");
    //                        if (i >= 6 && i <= 20)
    //                        {
    //                            tot += Convert.ToDecimal(row[i]==""?0:row[i]);
    //                        }
    //                        if (i != 5)
    //                        {
    //                            context.Response.Write("<Td align='center'>");
    //                            context.Response.Write(row[i].ToString());
    //                            context.Response.Write("</Td>");
    //                        }
    //                        else
    //                        {
    //                            i++;
    //                            computer += Convert.ToDecimal(row[i]);
    //                            if (i == 6)
    //                            {
    //                                tot += Convert.ToDecimal(row[i] == "" ? 0 : row[i]);
    //                            }
    //                            context.Response.Write("<Td align='center'>");
    //                            context.Response.Write(row[i].ToString());
    //                            context.Response.Write("</Td>");
    //                        }
    //                        //if (i == 6)
    //                        //{
    //                        //    computer += Convert.ToDecimal(row[i]);
    //                        //}
    //                        //if (i == 6)
    //                        //{
    //                        //    Idcard += Convert.ToDecimal(row[i]);
    //                        //}
    //                        if (i == 8)
    //                        {
    //                            book += Convert.ToDecimal(row[i]);
    //                        }
    //                        if (i == 9)
    //                        {
    //                            uniform += Convert.ToDecimal(row[i]);
    //                        }
    //                        if (i == 10)
    //                        {
    //                            exam += Convert.ToDecimal(row[i]);
    //                        }
    //                        if (i == 11)
    //                        {
    //                            bus += Convert.ToDecimal(row[i]);
    //                        }
    //                        if (i == 7)
    //                        {
    //                            installment += Convert.ToDecimal(row[i]);
    //                        }
    //                        if (i == 12)
    //                        {
    //                            admission += Convert.ToDecimal(row[i]);
    //                        }
    //                        if (i == 14)
    //                        {
    //                            additionalfee += Convert.ToDecimal(row[i]);
    //                        }
    //                        if (i == 13)
    //                        {
    //                            otherfee += Convert.ToDecimal(row[i]);
    //                        }
    //                        if (i == 15)
    //                        {
    //                            dancefee += Convert.ToDecimal(row[i]);
    //                        }
    //                        if (i == 16)
    //                        {
    //                            latefee += Convert.ToDecimal(row[i]);
    //                        }
    //                        if (i == 17)
    //                        {
    //                            schoolfund += Convert.ToDecimal(row[i] == "" ? 0 : row[i]);
    //                        }
    //                        if (i == 18)
    //                        {
    //                            charity += Convert.ToDecimal(row[i] == "" ? 0 : row[i]);
    //                        }
    //                        if (i == 19)
    //                        {
    //                            securitydeposite += Convert.ToDecimal(row[i] == "" ? 0 : row[i]);
    //                        }
    //                        if (i == 20)
    //                        {
    //                            chequebounce += Convert.ToDecimal(row[i] == "" ? 0 : row[i]);
    //                        }
    //                    }
    //                    context.Response.Write("<TD align='center'>" + tot + "</TD>");
    //                    context.Response.Write("</TR>");
    //                }
    //            }
    //            context.Response.Write("<TR>");
    //            context.Response.Write("<Td align='center' colspan='5'><b>Total</b></Td>");
    //            context.Response.Write("<Td align='center'><b>" + computer + "</b></Td>");
    //            context.Response.Write("<Td align='center'><b>" + installment + "</b></Td>");
    //            context.Response.Write("<Td align='center'><b>" + book + "</b></Td>");
    //            context.Response.Write("<Td align='center'><b>" + uniform + "</b></Td>");
    //            context.Response.Write("<Td align='center'><b>" + exam + "</b></Td>");
    //            context.Response.Write("<Td align='center'><b>" + bus + "</b></Td>");
    //            context.Response.Write("<Td align='center'><b>" + admission + "</b></Td>");
    //            context.Response.Write("<Td align='center'><b>" + otherfee + "</b></Td>");
    //            context.Response.Write("<Td align='center'><b>" + additionalfee + "</b></Td>");
    //            context.Response.Write("<Td align='center'><b>" + dancefee + "</b></Td>");
    //            context.Response.Write("<Td align='center'><b>" + latefee + "</b></Td>");
    //            context.Response.Write("<Td align='center'><b>" + schoolfund + "</b></Td>");
    //            context.Response.Write("<Td align='center'><b>" + charity + "</b></Td>");
    //            context.Response.Write("<Td align='center'><b>" + securitydeposite + "</b></Td>");
    //            context.Response.Write("<Td align='center'><b>" + chequebounce + "</b></Td>");
    //            //context.Response.Write("<Td><b>" + sports + "</b></Td>");
    //            //context.Response.Write("<Td></Td>");
    //            //context.Response.Write("<Td><b>" + Fund + "</b></Td>");
    //            total = computer + installment + book + uniform + exam + bus + admission + otherfee + additionalfee + dancefee + latefee + schoolfund + charity + securitydeposite + chequebounce;
    //            context.Response.Write("<td align='center'><b>" + total + "</b></td>");
    //            //context.Response.Write("<Td><b>" + Paidfee + "</b></Td>");

    //            context.Response.Write("</TR>");

    //            context.Response.Write("</Table>");
    //            context.Response.Write("</font>");
    //            context.Response.Flush();
    //            context.Response.End();
    //        }
    //    }
    //    catch (Exception e)
    //    {

    //    }
    //}


    #region OldSummaryReport
    // old Summary Report
    //private void NormalExcelFileSummery(string MinusColumn)
    //{
    //    try
    //    {
    //        DataTable dt = (DataTable)HttpContext.Current.Session["dt1"];
    //        OperationClass opera = new OperationClass();

    //        decimal total = 0, admission = 0, computer = 0, Idcard = 0, exam = 0, uniform = 0, book = 0, other = 0, bus = 0, installment = 0, additionalfee = 0, otherfee = 0, dancefee = 0, latefee = 0, schoolfund = 0, charity = 0, securitydeposite = 0, chequebounce = 0;

    //        // DataTable dt = (DataTable)HttpContext.Current.Session["feechat"];
    //        if (dt.Rows.Count > 0)
    //        {
    //            HttpContext context = HttpContext.Current;
    //            context.Response.Clear();
    //            string date = (string)HttpContext.Current.Session["date"];
    //            context.Response.ClearContent();
    //            context.Response.ClearHeaders();
    //            context.Response.Buffer = true;
    //            string Address = opera.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
    //            context.Response.ContentType = "application/vnd.ms-excel";
    //            context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
    //            context.Response.AddHeader("content-disposition", "attachment;filename=Report_" + DateTime.Now + ".xls");
    //            context.Response.ContentEncoding = Encoding.UTF8;
    //            context.Response.Charset = "";
    //            string Acadmicyear = opera.ExecuteScalar4Command("select (acadmicyear) from tblcompanymaster where Isselected=1");
    //            context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
    //            context.Response.Write("<BR><BR><BR>");
    //            OperationClass operation = new OperationClass();
    //            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
    //            context.Response.Write("<div align='center'  style='color:blue;width:100%; font-family:algerian;font-size:20px;font-weight:bold;'>" + SchoolName.ToUpper() + "</div>");
    //            context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:13px;font-weight:bold;'>" + Address.ToUpper() + "</div>");
    //            context.Response.Write("<div align='center'  style='color:red;width:100%;font-family:Arial;font-size:14px;font-weight:bold;'>" + Convert.ToString(Request.QueryString["Heading"]) + " &emsp;From:&nbsp;" + HttpContext.Current.Session["stdate"] + "&emsp;To:&nbsp;" + HttpContext.Current.Session["eddate"] + "</div>");
    //            //context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:15px;font-weight:bold;'>Academic Year:-" + Acadmicyear + "</div>");
    //            context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");

    //            decimal Totalfee = 0, Paidfee = 0, Admission = 0, Form = 0, Exam = 0, Other = 0, Lab = 0, Activity = 0,
    //            sports = 0, material = 0, Icard = 0, Fund = 0, Tuition = 0, Termi = 0, Termii = 0;

    //            if (dt.Rows.Count <= 65536)
    //            {
    //                int ColumnNo = dt.Columns.Count;
    //                if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
    //                    ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
    //                for (int i = 0; i < ColumnNo; i++)
    //                {
    //                    if (dt.Columns[i].ColumnName.ToUpper() != "ADMISSION")
    //                    {
    //                        if (dt.Columns[i].ColumnName.ToUpper() != "STANDARD")
    //                        {
    //                            context.Response.Write("<Td align='center'>");
    //                            context.Response.Write("<B>");
    //                            context.Response.Write(dt.Columns[i].ColumnName.ToUpper());
    //                            context.Response.Write("</B>");
    //                            context.Response.Write("</Td>");
    //                        }
    //                        else
    //                        {
    //                            context.Response.Write("<Td align='center'>");
    //                            context.Response.Write("<B>");
    //                            context.Response.Write(dt.Columns[i].ColumnName.ToUpper());
    //                            context.Response.Write("</B>");
    //                            context.Response.Write("</Td>");
    //                        }
    //                    }
    //                }
    //                context.Response.Write("<Td align='center'>");
    //                context.Response.Write("<B>");
    //                context.Response.Write("TOTAL");
    //                context.Response.Write("</B>");
    //                context.Response.Write("</Td>");
    //                context.Response.Write("</TR>");
    //                foreach (DataRow row in dt.Rows)
    //                {
    //                    decimal tot = 0;
    //                    context.Response.Write("<TR>");
    //                    for (int i = 0; i < ColumnNo; i++)
    //                    {
    //                        //context.Response.Write("<Td align='center'>");
    //                        //context.Response.Write(row[i].ToString());
    //                        //context.Response.Write("</Td>");
    //                        if (i >= 6 && i <= 21)
    //                        {
    //                            tot += Convert.ToDecimal(row[i] == "" ? 0 : row[i]);
    //                        }
    //                        //if (i != 5)
    //                        //{
    //                        context.Response.Write("<Td align='Right'>");
    //                        context.Response.Write(row[i].ToString());
    //                        context.Response.Write("</Td>");
    //                        //}
    //                        //else
    //                        //{
    //                        //    i++;
    //                        //    computer += Convert.ToDecimal(row[i]);
    //                        //    if (i == 6)
    //                        //    {
    //                        //        tot += Convert.ToDecimal(row[i] == "" ? 0 : row[i]);
    //                        //    }
    //                        //    context.Response.Write("<Td align='center'>");
    //                        //    context.Response.Write(row[i].ToString());
    //                        //    context.Response.Write("</Td>");
    //                        //}
    //                        if (i == 6)
    //                        {
    //                            computer += Convert.ToDecimal(row[i]);
    //                        }
    //                        //if (i == 6)
    //                        //{
    //                        //    Idcard += Convert.ToDecimal(row[i]);
    //                        //}
    //                        if (i == 8)
    //                        {
    //                            book += Convert.ToDecimal(row[i]);
    //                        }
    //                        if (i == 9)
    //                        {
    //                            uniform += Convert.ToDecimal(row[i]);
    //                        }
    //                        if (i == 10)
    //                        {
    //                            exam += Convert.ToDecimal(row[i]);
    //                        }
    //                        if (i == 11)
    //                        {
    //                            bus += Convert.ToDecimal(row[i]);
    //                        }
    //                        if (i == 7)
    //                        {
    //                            installment += Convert.ToDecimal(row[i]);
    //                        }
    //                        if (i == 12)
    //                        {
    //                            admission += Convert.ToDecimal(row[i]);
    //                        }
    //                        if (i == 14)
    //                        {
    //                            additionalfee += Convert.ToDecimal(row[i]);
    //                        }
    //                        if (i == 13)
    //                        {
    //                            otherfee += Convert.ToDecimal(row[i]);
    //                        }
    //                        if (i == 15)
    //                        {
    //                            dancefee += Convert.ToDecimal(row[i]);
    //                        }
    //                        if (i == 16)
    //                        {
    //                            latefee += Convert.ToDecimal(row[i]);
    //                        }
    //                        if (i == 17)
    //                        {
    //                            Termi += Convert.ToDecimal(row[i] == "" ? 0 : row[i]);
    //                        }
    //                        if (i == 18)
    //                        {
    //                            Termii += Convert.ToDecimal(row[i] == "" ? 0 : row[i]);
    //                        }
    //                        if (i == 19)
    //                        {
    //                            Tuition += Convert.ToDecimal(row[i] == "" ? 0 : row[i]);
    //                        }
    //                        if (i == 20)
    //                        {
    //                            chequebounce += Convert.ToDecimal(row[i] == "" ? 0 : row[i]);
    //                        }
    //                    }
    //                    context.Response.Write("<TD align='Right'>" + tot + "</TD>");
    //                    context.Response.Write("</TR>");
    //                }
    //            }
    //            context.Response.Write("<TR>");
    //            context.Response.Write("<Td align='center' colspan='6'><b>Total</b></Td>");
    //            context.Response.Write("<Td align='Right'><b>" + computer + "</b></Td>");
    //            context.Response.Write("<Td align='Right'><b>" + installment + "</b></Td>");
    //            context.Response.Write("<Td align='Right'><b>" + book + "</b></Td>");
    //            context.Response.Write("<Td align='Right'><b>" + uniform + "</b></Td>");
    //            context.Response.Write("<Td align='Right'><b>" + exam + "</b></Td>");
    //            context.Response.Write("<Td align='Right'><b>" + bus + "</b></Td>");
    //            context.Response.Write("<Td align='Right'><b>" + admission + "</b></Td>");
    //            context.Response.Write("<Td align='Right'><b>" + otherfee + "</b></Td>");
    //            context.Response.Write("<Td align='Right'><b>" + additionalfee + "</b></Td>");
    //            context.Response.Write("<Td align='Right'><b>" + dancefee + "</b></Td>");
    //            context.Response.Write("<Td align='Right'><b>" + latefee + "</b></Td>");
    //            context.Response.Write("<Td align='Right'><b>" + Termi + "</b></Td>");
    //            context.Response.Write("<Td align='Right'><b>" + Termii + "</b></Td>");
    //            context.Response.Write("<Td align='Right'><b>" + Tuition + "</b></Td>");
    //            context.Response.Write("<Td align='Right'><b>" + chequebounce + "</b></Td>");
    //            //context.Response.Write("<Td><b>" + sports + "</b></Td>");
    //            //context.Response.Write("<Td></Td>");
    //            //context.Response.Write("<Td><b>" + Fund + "</b></Td>");
    //            total = computer + installment + book + uniform + exam + bus + admission + otherfee + additionalfee + dancefee + latefee + Termi + Termii + Tuition + chequebounce;
    //            context.Response.Write("<td align='Right'><b>" + total + "</b></td>");
    //            //context.Response.Write("<Td><b>" + Paidfee + "</b></Td>");

    //            context.Response.Write("</TR>");

    //            context.Response.Write("</Table>");
    //            context.Response.Write("</font>");
    //            context.Response.Flush();
    //            context.Response.End();
    //        }
    //    }
    //    catch (Exception e)
    //    {

    //    }
    //}
    // old Summary Report
    #endregion OldSummaryReport

    // NEW SUMMARY REPORT

    private void NormalExcelFileSummery(string MinusColumn)
    {
        try
        {
            DataTable dt = (DataTable)HttpContext.Current.Session["dt1"];
            OperationClass opera = new OperationClass();

            decimal total = 0, admission = 0, computer = 0, Idcard = 0, exam = 0, uniform = 0, book = 0, other = 0, bus = 0, installment = 0, additionalfee = 0, otherfee = 0, dancefee = 0, latefee = 0, schoolfund = 0, charity = 0, securitydeposite = 0, chequebounce = 0;

            // DataTable dt = (DataTable)HttpContext.Current.Session["feechat"];
            if (dt.Rows.Count > 0)
            {
                HttpContext context = HttpContext.Current;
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
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
                decimal Totalfee = 0, Paidfee = 0, Admission = 0, Termi = 0, Termii = 0, Form = 0, Exam = 0, Other = 0, Lab = 0, Activity = 0,
                sports = 0, material = 0, Icard = 0, Fund = 0, Tuition = 0;

                if (dt.Rows.Count <= 65536)
                {
                    int ColumnNo = dt.Columns.Count;
                    if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                        ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
                    for (int i = 0; i < ColumnNo; i++)
                    {
                        if (dt.Columns[i].ColumnName.ToUpper() != "ADMISSION")
                        {
                            if (dt.Columns[i].ColumnName.ToUpper() != "STANDARD")
                            {
                                context.Response.Write("<Td align='center'>");
                                context.Response.Write("<B>");
                                context.Response.Write(dt.Columns[i].ColumnName.ToUpper());
                                context.Response.Write("</B>");
                                context.Response.Write("</Td>");
                            }
                            else
                            {
                                context.Response.Write("<Td align='center'>");
                                context.Response.Write("<B>");
                                context.Response.Write(dt.Columns[i].ColumnName.ToUpper());
                                context.Response.Write("</B>");
                                context.Response.Write("</Td>");
                            }
                        }
                    }
                    context.Response.Write("<Td align='center'>");
                    context.Response.Write("<B>");
                    context.Response.Write("TOTAL");
                    context.Response.Write("</B>");
                    context.Response.Write("</Td>");
                    context.Response.Write("</TR>");
                    foreach (DataRow row in dt.Rows)
                    {
                        decimal tot = 0;
                        context.Response.Write("<TR>");
                        for (int i = 0; i < ColumnNo; i++)
                        {
                            //context.Response.Write("<Td align='center'>");
                            //context.Response.Write(row[i].ToString());
                            //context.Response.Write("</Td>");
                            if (i >= 6 && i <= 20)
                            {
                                tot += Convert.ToDecimal(row[i] == "" ? 0 : row[i]);
                            }
                            if (i != 5)
                            {
                                context.Response.Write("<Td align='center'>");
                                context.Response.Write(row[i].ToString());
                                context.Response.Write("</Td>");
                            }
                            else
                            {
                                i++;
                                computer += Convert.ToDecimal(row[i]);
                                if (i == 6)
                                {
                                    tot += Convert.ToDecimal(row[i] == "" ? 0 : row[i]);
                                }
                                context.Response.Write("<Td align='center'>");
                                context.Response.Write(row[i].ToString());
                                context.Response.Write("</Td>");
                            }
                            //if (i == 6)
                            //{
                            //    computer += Convert.ToDecimal(row[i]);
                            //}
                            //if (i == 6)
                            //{
                            //    Idcard += Convert.ToDecimal(row[i]);
                            //}
                            if (i == 8)
                            {
                                book += Convert.ToDecimal(row[i]);
                            }
                            if (i == 9)
                            {
                                uniform += Convert.ToDecimal(row[i]);
                            }
                            if (i == 10)
                            {
                                exam += Convert.ToDecimal(row[i]);
                            }
                            if (i == 11)
                            {
                                bus += Convert.ToDecimal(row[i]);
                            }
                            if (i == 7)
                            {
                                installment += Convert.ToDecimal(row[i]);
                            }
                            if (i == 12)
                            {
                                admission += Convert.ToDecimal(row[i]);
                            }
                            if (i == 14)
                            {
                                additionalfee += Convert.ToDecimal(row[i]);
                            }
                            if (i == 13)
                            {
                                otherfee += Convert.ToDecimal(row[i]);
                            }
                            if (i == 15)
                            {
                                dancefee += Convert.ToDecimal(row[i]);
                            }
                            if (i == 16)
                            {
                                latefee += Convert.ToDecimal(row[i]);
                            }
                            if (i == 17)
                            {
                                schoolfund += Convert.ToDecimal(row[i] == "" ? 0 : row[i]);
                            }
                            if (i == 18)
                            {
                                charity += Convert.ToDecimal(row[i] == "" ? 0 : row[i]);
                            }
                            if (i == 19)
                            {
                                securitydeposite += Convert.ToDecimal(row[i] == "" ? 0 : row[i]);
                            }
                            if (i == 20)
                            {
                                chequebounce += Convert.ToDecimal(row[i] == "" ? 0 : row[i]);
                            }
                        }
                        context.Response.Write("<TD align='center'>" + tot + "</TD>");
                        context.Response.Write("</TR>");
                    }
                }
                context.Response.Write("<TR>");
                context.Response.Write("<Td align='center' colspan='5'><b>Total</b></Td>");
                context.Response.Write("<Td align='center'><b>" + computer + "</b></Td>");
                context.Response.Write("<Td align='center'><b>" + installment + "</b></Td>");
                context.Response.Write("<Td align='center'><b>" + book + "</b></Td>");
                context.Response.Write("<Td align='center'><b>" + uniform + "</b></Td>");
                context.Response.Write("<Td align='center'><b>" + exam + "</b></Td>");
                context.Response.Write("<Td align='center'><b>" + bus + "</b></Td>");
                context.Response.Write("<Td align='center'><b>" + admission + "</b></Td>");
                context.Response.Write("<Td align='center'><b>" + otherfee + "</b></Td>");
                context.Response.Write("<Td align='center'><b>" + additionalfee + "</b></Td>");
                context.Response.Write("<Td align='center'><b>" + dancefee + "</b></Td>");
                context.Response.Write("<Td align='center'><b>" + latefee + "</b></Td>");
                context.Response.Write("<Td align='center'><b>" + schoolfund + "</b></Td>");
                context.Response.Write("<Td align='center'><b>" + charity + "</b></Td>");
                context.Response.Write("<Td align='center'><b>" + securitydeposite + "</b></Td>");
                context.Response.Write("<Td align='center'><b>" + chequebounce + "</b></Td>");
                //context.Response.Write("<Td><b>" + sports + "</b></Td>");
                //context.Response.Write("<Td></Td>");
                //context.Response.Write("<Td><b>" + Fund + "</b></Td>");
                total = computer + installment + book + uniform + exam + bus + admission + otherfee + additionalfee + dancefee + latefee + schoolfund + charity + securitydeposite + chequebounce;
                context.Response.Write("<td align='center'><b>" + total + "</b></td>");
                //context.Response.Write("<Td><b>" + Paidfee + "</b></Td>");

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


    // NEW SUMMARY REPORT

    private void NormalExcelFileAllFeePending(string MinusColumn)
    {
        try
        {
            DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            Int32 type = 0;
            if (Request.QueryString["Name"] == "Installment")
                type = 12;
            if (Request.QueryString["Name"] == "Computer")
                type = 3;
            if (Request.QueryString["Name"] == "TermII")
                type = 4;
            if (Request.QueryString["Name"] == "Tuition")
                type = 9;
            if (Request.QueryString["Name"] == "Dance")
                type = 10;
            if (Request.QueryString["Name"] == "Bus")
                type = 11;
            // DataTable dt = (DataTable)HttpContext.Current.Session["feechat"];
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
                context.Response.Write("<div align='center'  style='color:blue;width:100%;font-weight:bold; font-family:algerian;'><font size='14.0pt'>" + SchoolName.ToUpper() + "</font></div>");
                context.Response.Write("<div align='center'  style='color:red;width:100%;font-weight:bold'><font size='12.0pt'>" + Convert.ToString(Request.QueryString["Heading"]) + " - " + DateTime.Today.ToString("dd/MM/yyyy") + "</font></div>");
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
                decimal Tuitionfee = 0, Computerfee = 0, Termii = 0, Examfee = 0, installment = 0, dancefee = 0, busfee = 0;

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
                    context.Response.Write("</TR>");
                    foreach (DataRow row in dt.Rows)
                    {
                        context.Response.Write("<TR>");
                        for (int i = 0; i < ColumnNo; i++)
                        {
                            context.Response.Write("<Td>");
                            context.Response.Write(row[i].ToString());
                            context.Response.Write("</Td>");

                            if (type == 4 && i == 4)
                                Termii += Convert.ToDecimal(row[4]);
                            if (type == 12 && i == 4)
                                installment += Convert.ToDecimal(row[4]);
                            if (type == 3 && i == 5)
                                Computerfee += Convert.ToDecimal(row[5]);
                            if (type == 10 && i == 5)
                                dancefee += Convert.ToDecimal(row[5]);
                            if (type == 11 && i == 5)
                                busfee += Convert.ToDecimal(row[5]);
                            if (type == 9 && i == 5)
                                Tuitionfee += Convert.ToDecimal(row[5]);
                            if (type == 24)
                            {
                                if (i == 5)
                                    Tuitionfee += Convert.ToDecimal(row[5]);
                                if (i == 7)
                                    Computerfee += Convert.ToDecimal(row[7]);
                                if (i == 8)
                                    Termii += Convert.ToDecimal(row[8]);
                                if (i == 10)
                                    Examfee += Convert.ToDecimal(row[10]);
                            }
                        }
                        context.Response.Write("</TR>");
                    }
                }
                context.Response.Write("<TR>");
                if (type == 12)
                {
                    context.Response.Write("<Td align='center' colspan='4'><b>Total</b></Td>");
                    context.Response.Write("<Td><b>" + installment + "</b></Td>");
                }
                if (type == 4)
                {
                    context.Response.Write("<Td align='center' colspan='4'><b>Total</b></Td>");
                    context.Response.Write("<Td><b>" + Termii + "</b></Td>");
                }
                else if (type == 3 || type == 9 || type == 10 || type == 11)
                    context.Response.Write("<Td align='center' colspan='5'><b>Total</b></Td>");
                if (type == 3)
                    context.Response.Write("<Td><b>" + Computerfee + "</b></Td>");
                else if (type == 9)
                    context.Response.Write("<Td><b>" + Tuitionfee + "</b></Td>");
                else if (type == 10)
                    context.Response.Write("<Td><b>" + dancefee + "</b></Td>");
                else if (type == 11)
                    context.Response.Write("<Td><b>" + busfee + "</b></Td>");
                if (type == 24)
                {
                    context.Response.Write("<Td align='center' colspan='5'><b>Total</b></Td>");
                    context.Response.Write("<Td><b>" + Tuitionfee + "</b></Td>");
                    context.Response.Write("<Td></Td>");
                    context.Response.Write("<Td><b>" + Computerfee + "</b></Td>");
                    context.Response.Write("<Td><b>" + Termii + "</b></Td>");
                    context.Response.Write("<Td></Td>");
                    context.Response.Write("<Td><b>" + Examfee + "</b></Td>");
                }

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

    private void NormalExcelFileCollection(string MinusColumn)
    {
        try
        {
            DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            DataTable dta = (DataTable)HttpContext.Current.Session["Cancel"];
            decimal Cash1 = 0, Cheque1 = 0;
            string date = (string)HttpContext.Current.Session["date"];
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
                string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
                string Acadmicyear = operation.ExecuteScalar4Command("select (acadmicyear) from tblcompanymaster where Isselected=1");
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                context.Response.Write("<div align='center'  style='color:blue;width:100%; font-family:algerian;font-size:20px;font-weight:bold;'>" + SchoolName.ToUpper() + "</div>");
                context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:13px;font-weight:bold;'>" + Address.ToUpper() + "</div>");
                context.Response.Write("<div align='center'  style='color:red;width:100%;font-family:Arial;font-size:14px;font-weight:bold;'>" + Convert.ToString(Request.QueryString["Heading"]) + " :- " + date + "</div>");
                //context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:15px;font-weight:bold;'>Academic Year:-" + Acadmicyear + "</div>");
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> ");
                context.Response.Write("<tr><td align='center' colspan='10'><b>Collection Details</b></td></tr>");
                context.Response.Write("<TR>");

                decimal Total = 0, CancelTotal = 0, Cash = 0, Cheque = 0;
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
                    context.Response.Write("</TR>");
                    foreach (DataRow row in dt.Rows)
                    {
                        context.Response.Write("<TR>");
                        for (int i = 0; i < ColumnNo; i++)
                        {
                            if (i == 9)
                            {
                                context.Response.Write("<Td>");
                                Total += Convert.ToDecimal(row[i]);
                            }
                            else
                                context.Response.Write("<Td style='text-align:left;'>");

                            if (Convert.ToString(row[7]).ToLower() == "cash" && i == 7)
                                Cash += Convert.ToDecimal(Convert.ToString(row[9]) == "" ? "0.00" : row[9]);
                            else if (i == 7)
                                Cheque += Convert.ToDecimal(Convert.ToString(row[9]) == "" ? "0.00" : row[9]);
                            context.Response.Write(row[i].ToString());
                            context.Response.Write("</Td>");
                        }
                        context.Response.Write("</TR>");
                    }
                    context.Response.Write("<TR>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + Cash + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cheque&emsp;&emsp;" + Cheque + "</Td>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='4'>Total&emsp;&emsp;" + Total + "</Td>");
                    context.Response.Write("</TR>");
                }
                context.Response.Write("</Table>");
           
                if (dta != null)
                {
                    if (dta.Rows.Count > 0)
                    {
                        context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
                        if (dta.Rows.Count <= 65536)
                        {
                            int ColumnNo = dta.Columns.Count;
                            if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                                ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
                            for (int i = 0; i < ColumnNo; i++)
                            {
                                context.Response.Write("<Td>");
                                context.Response.Write("<B>");
                                context.Response.Write(dta.Columns[i].ColumnName.ToUpper());
                                context.Response.Write("</B>");
                                context.Response.Write("</Td>");
                            }
                            context.Response.Write("</TR>");
                            foreach (DataRow row in dta.Rows)
                            {
                                context.Response.Write("<TR>");
                                for (int i = 0; i < ColumnNo; i++)
                                {
                                    if (i == 9)
                                    {
                                        context.Response.Write("<Td>");
                                        CancelTotal += Convert.ToDecimal(row[i]);
                                    }
                                    else
                                        context.Response.Write("<Td style='text-align:left;'>");

                                    if (Convert.ToString(row[8]).ToLower() == "cash" && i == 8)
                                        Cash1 += Convert.ToDecimal(Convert.ToString(row[9]) == "" ? "0.00" : row[9]);
                                    else if (Convert.ToString(row[8]).ToLower() == "cheque" && i == 8)
                                        Cheque1 += Convert.ToDecimal(Convert.ToString(row[9]) == "" ? "0.00" : row[9]);

                                    context.Response.Write(row[i].ToString());
                                    context.Response.Write("</Td>");
                                }
                                context.Response.Write("</TR>");
                            }
                            context.Response.Write("<TR>");
                            context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + Cash1 + "</Td>");
                            context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cheque&emsp;&emsp;" + Cheque1 + "</Td>");
                            context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='4'>Total&emsp;&emsp;" + CancelTotal + "</Td>");
                            context.Response.Write("</TR>");
                        }
                        context.Response.Write("</Table>");
                    }
                }
              
                    context.Response.Write("</font>");
                    context.Response.Flush();
                    context.Response.End();
                
            }
        }
        catch (Exception ex)
        {

        }
    }

  

    private void NormalExcelFileCollection1(string MinusColumn)
    {
        try
        {
            DataTable dtadmission1 = (DataTable)HttpContext.Current.Session["dt1"];
            DataTable dtadmission2 = (DataTable)HttpContext.Current.Session["dt2"];
            DataTable dtadmission3 = (DataTable)HttpContext.Current.Session["dt3"];
            DataTable dtadmission4 = (DataTable)HttpContext.Current.Session["dt4"];
            //decimal Cash1 = 0, Cheque1 = 0;
            string date = (string)HttpContext.Current.Session["date"];
        
             decimal Total3 = 0, Cash3 = 0, Cheque3 = 0;
                    decimal Total = 0, CancelTotal = 0, Cash = 0, Cheque = 0;
                  decimal Total1 = 0, Cash1 = 0, Cheque1 = 0;
                   decimal Total2 = 0, Cash2 = 0, Cheque2 = 0;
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
                string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
                string Acadmicyear = operation.ExecuteScalar4Command("select (acadmicyear) from tblcompanymaster where Isselected=1");
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                context.Response.Write("<div align='center'  style='color:blue;width:100%; font-family:algerian;font-size:20px;font-weight:bold;'>" + SchoolName.ToUpper() + "</div>");
                context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:13px;font-weight:bold;'>" + Address.ToUpper() + "</div>");
                context.Response.Write("<div align='center'  style='color:red;width:100%;font-family:Arial;font-size:14px;font-weight:bold;'>" + Convert.ToString(Request.QueryString["Heading"]) + " :- " + date + "</div>");
                //context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:15px;font-weight:bold;'>Academic Year:-" + Acadmicyear + "</div>");
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> ");
                context.Response.Write("<tr><td align='center' colspan='10'><b>Collection Details</b></td></tr>");

                if (dtadmission4 != null)
                {
                context.Response.Write("<TR><TD align='center' colspan='10'>"+dtadmission4.Rows[0]["Batch_Code"]+"</TD></TR>");
        
         
                    if (dtadmission4.Rows.Count <= 65536)
                    {
                        int ColumnNo = dtadmission4.Columns.Count;
                        if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                            ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
                        for (int i = 0; i < ColumnNo - 1; i++)
                        {
                            context.Response.Write("<Td>");
                            context.Response.Write("<B>");
                            context.Response.Write(dtadmission4.Columns[i].ColumnName.ToUpper());
                            context.Response.Write("</B>");
                            context.Response.Write("</Td>");
                        }
                        context.Response.Write("</TR>");
                        foreach (DataRow row in dtadmission4.Rows)
                        {
                            context.Response.Write("<TR>");
                            for (int i = 0; i < ColumnNo - 1; i++)
                            {
                                if (i == 9)
                                {
                                    context.Response.Write("<Td>");
                                    Total += Convert.ToDecimal(row[i]);
                                }
                                else
                                    context.Response.Write("<Td style='text-align:left;'>");

                                if (Convert.ToString(row[7]).ToLower() == "cash" && i == 7)
                                    Cash += Convert.ToDecimal(Convert.ToString(row[9]) == "" ? "0.00" : row[9]);
                                else if (i == 7)
                                    Cheque += Convert.ToDecimal(Convert.ToString(row[9]) == "" ? "0.00" : row[9]);
                                context.Response.Write(row[i].ToString());
                                context.Response.Write("</Td>");
                            }
                            context.Response.Write("</TR>");
                        }
                        context.Response.Write("<TR>");
                        context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + Cash + "</Td>");
                        context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cheque&emsp;&emsp;" + Cheque + "</Td>");
                        context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='4'>Total&emsp;&emsp;" + Total + "</Td>");
                        context.Response.Write("</TR>");
                    }
                    context.Response.Write("</Table>");
                }
                context.Response.Write("<BR><BR><BR>");

                if (dtadmission1 != null)
                {
                    context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> ");

             
                    context.Response.Write("<TR><TD align='center' colspan='10'>" + dtadmission1.Rows[0]["Batch_Code"] + "</TD></TR>");
              
                    if (dtadmission1.Rows.Count <= 65536)
                    {
                        int ColumnNo = dtadmission1.Columns.Count;
                        if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                            ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
                        for (int i = 0; i < ColumnNo - 1; i++)
                        {
                            context.Response.Write("<Td>");
                            context.Response.Write("<B>");
                            context.Response.Write(dtadmission1.Columns[i].ColumnName.ToUpper());
                            context.Response.Write("</B>");
                            context.Response.Write("</Td>");
                        }
                        context.Response.Write("</TR>");
                        foreach (DataRow row in dtadmission1.Rows)
                        {
                            context.Response.Write("<TR>");
                            for (int i = 0; i < ColumnNo - 1; i++)
                            {
                                if (i == 9)
                                {
                                    context.Response.Write("<Td>");
                                    Total1 += Convert.ToDecimal(row[i]);
                                }
                                else
                                    context.Response.Write("<Td style='text-align:left;'>");

                                if (Convert.ToString(row[7]).ToLower() == "cash" && i == 7)
                                    Cash1 += Convert.ToDecimal(Convert.ToString(row[9]) == "" ? "0.00" : row[9]);
                                else if (i == 7)
                                    Cheque1 += Convert.ToDecimal(Convert.ToString(row[9]) == "" ? "0.00" : row[9]);
                                context.Response.Write(row[i].ToString());
                                context.Response.Write("</Td>");
                            }
                            context.Response.Write("</TR>");
                        }
                        context.Response.Write("<TR>");
                        context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + Cash1 + "</Td>");
                        context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cheque&emsp;&emsp;" + Cheque1 + "</Td>");
                        context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='4'>Total&emsp;&emsp;" + Total1 + "</Td>");
                        context.Response.Write("</TR>");
                    }
                    context.Response.Write("</Table>");
                }
                context.Response.Write("<BR><BR><BR>");
                if (dtadmission2 != null)
                {
                    context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> ");

               
                    context.Response.Write("<TR><TD align='center' colspan='10'>" + dtadmission2.Rows[0]["Batch_Code"] + "</TD></TR>");
             
                    if (dtadmission2.Rows.Count <= 65536)
                    {
                        int ColumnNo = dtadmission2.Columns.Count;
                        if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                            ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
                        for (int i = 0; i < ColumnNo - 1; i++)
                        {
                            context.Response.Write("<Td>");
                            context.Response.Write("<B>");
                            context.Response.Write(dtadmission2.Columns[i].ColumnName.ToUpper());
                            context.Response.Write("</B>");
                            context.Response.Write("</Td>");
                        }
                        context.Response.Write("</TR>");
                        foreach (DataRow row in dtadmission2.Rows)
                        {
                            context.Response.Write("<TR>");
                            for (int i = 0; i < ColumnNo - 1; i++)
                            {
                                if (i == 9)
                                {
                                    context.Response.Write("<Td>");
                                    Total2 += Convert.ToDecimal(row[i]);
                                }
                                else
                                    context.Response.Write("<Td style='text-align:left;'>");

                                if (Convert.ToString(row[7]).ToLower() == "cash" && i == 7)
                                    Cash2 += Convert.ToDecimal(Convert.ToString(row[9]) == "" ? "0.00" : row[9]);
                                else if (i == 7)
                                    Cheque2 += Convert.ToDecimal(Convert.ToString(row[9]) == "" ? "0.00" : row[9]);
                                context.Response.Write(row[i].ToString());
                                context.Response.Write("</Td>");
                            }
                            context.Response.Write("</TR>");
                        }
                        context.Response.Write("<TR>");
                        context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + Cash2 + "</Td>");
                        context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cheque&emsp;&emsp;" + Cheque2 + "</Td>");
                        context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='4'>Total&emsp;&emsp;" + Total2 + "</Td>");
                        context.Response.Write("</TR>");
                    }
                    context.Response.Write("</Table>");
                }
                context.Response.Write("<BR><BR><BR>");
                if (dtadmission3 != null)
                {
                    context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> ");
             
                    context.Response.Write("<TR><TD align='center' colspan='10'>" + dtadmission3.Rows[0]["Batch_Code"] + "</TD></TR>");
               
                    if (dtadmission3.Rows.Count <= 65536)
                    {
                        int ColumnNo = dtadmission3.Columns.Count;
                        if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                            ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
                        for (int i = 0; i < ColumnNo - 1; i++)
                        {
                            context.Response.Write("<Td>");
                            context.Response.Write("<B>");
                            context.Response.Write(dtadmission3.Columns[i].ColumnName.ToUpper());
                            context.Response.Write("</B>");
                            context.Response.Write("</Td>");
                        }
                        context.Response.Write("</TR>");
                        foreach (DataRow row in dtadmission3.Rows)
                        {
                            context.Response.Write("<TR>");
                            for (int i = 0; i < ColumnNo - 1; i++)
                            {
                                if (i == 9)
                                {
                                    context.Response.Write("<Td>");
                                    Total3 += Convert.ToDecimal(row[i]);
                                }
                                else
                                    context.Response.Write("<Td style='text-align:left;'>");

                                if (Convert.ToString(row[7]).ToLower() == "cash" && i == 7)
                                    Cash3 += Convert.ToDecimal(Convert.ToString(row[9]) == "" ? "0.00" : row[9]);
                                else if (i == 7)
                                    Cheque3 += Convert.ToDecimal(Convert.ToString(row[9]) == "" ? "0.00" : row[9]);
                                context.Response.Write(row[i].ToString());
                                context.Response.Write("</Td>");
                            }
                            context.Response.Write("</TR>");
                        }
                        context.Response.Write("<TR>");
                        context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + Cash3 + "</Td>");
                        context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cheque&emsp;&emsp;" + Cheque3 + "</Td>");
                        context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='4'>Total&emsp;&emsp;" + Total3 + "</Td>");
                        context.Response.Write("</TR>");
                    }
                    context.Response.Write("</Table>");

                }
                //if (dta != null)
                //{
                //    if (dta.Rows.Count > 0)
                //    {
                //        context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
                //        if (dta.Rows.Count <= 65536)
                //        {
                //            int ColumnNo = dta.Columns.Count;
                //            if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                //                ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
                //            for (int i = 0; i < ColumnNo; i++)
                //            {
                //                context.Response.Write("<Td>");
                //                context.Response.Write("<B>");
                //                context.Response.Write(dta.Columns[i].ColumnName.ToUpper());
                //                context.Response.Write("</B>");
                //                context.Response.Write("</Td>");
                //            }
                //            context.Response.Write("</TR>");
                //            foreach (DataRow row in dta.Rows)
                //            {
                //                context.Response.Write("<TR>");
                //                for (int i = 0; i < ColumnNo; i++)
                //                {
                //                    if (i == 9)
                //                    {
                //                        context.Response.Write("<Td>");
                //                        CancelTotal += Convert.ToDecimal(row[i]);
                //                    }
                //                    else
                //                        context.Response.Write("<Td style='text-align:left;'>");

                //                    if (Convert.ToString(row[8]).ToLower() == "cash" && i == 8)
                //                        Cash1 += Convert.ToDecimal(Convert.ToString(row[9]) == "" ? "0.00" : row[9]);
                //                    else if (Convert.ToString(row[8]).ToLower() == "cheque" && i == 8)
                //                        Cheque1 += Convert.ToDecimal(Convert.ToString(row[9]) == "" ? "0.00" : row[9]);

                //                    context.Response.Write(row[i].ToString());
                //                    context.Response.Write("</Td>");
                //                }
                //                context.Response.Write("</TR>");
                //            }
                //            context.Response.Write("<TR>");
                //            context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + Cash1 + "</Td>");
                //            context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cheque&emsp;&emsp;" + Cheque1 + "</Td>");
                //            context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='4'>Total&emsp;&emsp;" + CancelTotal + "</Td>");
                //            context.Response.Write("</TR>");
                //        }
                //        context.Response.Write("</Table>");
                //    }
                //}
                decimal alltotal = Total + Total1 + Total2 + Total3;
                decimal cashall = Cash + Cash1 + Cash2 + Cash3;
                decimal chequeall = Cheque + Cheque1 + Cheque2 + Cheque3;
                context.Response.Write("</font>");
                context.Response.Write("<BR><BR>");
                context.Response.Write("<table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'>");
                context.Response.Write("<TR><td colspan='9' align='center'>TOTAL</td></tr>");
                context.Response.Write("<TR>");
                context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + cashall + "</Td>");
                context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cheque&emsp;&emsp;" + chequeall + "</Td>");
                context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='3'>Total&emsp;&emsp;" + alltotal + "</Td>");
                context.Response.Write("</TR></table>");
                context.Response.Flush();
                context.Response.End();

            
        }
        catch (Exception ex)
        {

        }
    }

    private void NormalExcelFilePendingALL(string MinusColumn)
    {
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            if (dt.Rows.Count > 0)
            {
                string moti = "All Fee Pending Report";
                HttpContext context = HttpContext.Current;
                context.Response.Clear();
                context.Response.ClearContent();
                context.Response.ClearHeaders();
                string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
                context.Response.Buffer = true;
                context.Response.ContentType = "application/vnd.ms-excel";
                context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
               // context.Response.AddHeader("content-disposition", "attachment;filename=Report_" + Convert.ToString(Request.QueryString["Heading"]) + ".xls");
                context.Response.AddHeader("content-disposition", "attachment;filename=AllFeePendingReport_" + Convert.ToString(Request.QueryString["Heading"]) + ".xls");
                context.Response.ContentEncoding = Encoding.UTF8;
                context.Response.Charset = "";
                context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
                context.Response.Write("<BR><BR><BR>");
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");

                context.Response.Write("<div align='center'  style='color:black;width:100%; font-family:book antiqua;font-size:20px;font-weight:bold;'>" + SchoolName.ToUpper() + "</div>");
                context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:13px;font-weight:bold;'>" + Address.ToUpper() + "</div>");
                context.Response.Write("<div align='center'  style='color:red;width:100%;font-family:Arial;font-size:14px;font-weight:bold;'>" + Convert.ToString(Request.QueryString["Heading"]) + " :- " + DateTime.Today.ToString("dd/MM/yyyy") + "</div>");

                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
                decimal Tuition = 0, Computer = 0, Term = 0, Exam = 0, Bus = 0, Dance = 0, installfee = 0, TotalPending = 0;
                if (dt.Rows.Count <= 65536)
                {
                    int ColumnNo = dt.Columns.Count;
                    if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                        ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);

                    //for (int i = 0; i < ColumnNo; i++)
                    //{
                    //    if (i != 6 && i != 8 && i != 12 && i != 14 && i != 16)
                    //    {
                    //        context.Response.Write("<Td>");
                    //        context.Response.Write("<B>");
                    //        context.Response.Write(dt.Columns[i].ColumnName.ToUpper());
                    //        context.Response.Write("</B>");
                    //        context.Response.Write("</Td>");
                    //    }
                    //}

                    context.Response.Write("<Td><b> Sr No  </b></Td>");
                    context.Response.Write("<Td><b> Student Name  </b></Td>");
                    context.Response.Write("<Td><b> Roll No  </b></Td>");
                    context.Response.Write("<Td><b> Class-Div  </b></Td>");
                    context.Response.Write("<Td><b> Tuition  </b></Td>");
                    context.Response.Write("<Td><b> Computer  </b></Td>");
                    context.Response.Write("<Td><b>Term I</b></Td>");
                    context.Response.Write("<Td><b> Term II  </b></Td>");
                    context.Response.Write("<Td><b> Installment  </b></Td>");
                    context.Response.Write("<Td><b> Exam  </b></Td>");
                    context.Response.Write("<Td><b> Bus  </b></Td>");
                    context.Response.Write("<Td><b> Day Boarding  </b></Td>");
                    context.Response.Write("<Td><b> Total Pending  </b></Td>");
                 
                    context.Response.Write("</TR>");

                    DataView dvfilter = new DataView(dt);
                     dt = dvfilter.ToTable(true, "Name", "Roll No", "Std", "Tuition", "Computer", "Term-I", "Term-II", "Installment", "Exam", "Bus", "Dance", "Total");
                     int pp = 1;
                    foreach (DataRow row in dt.Rows)
                    {
                        context.Response.Write("<TR>");
                        context.Response.Write("<Td>");
                        context.Response.Write(pp.ToString());
                        context.Response.Write("</Td>");


                        for (int i = 0; i < 12; i++)
                        {
                            //if (i == 10)
                            //    installfee += Convert.ToDecimal(Convert.ToString(row[i] == "" ? "0" : row[i]));
                            //else if (i == 9)
                            //    Term += Convert.ToDecimal(Convert.ToString(row[i] == "" ? "0" : row[i]));
                            //if (i == 6)
                            //    Tuition += Convert.ToDecimal(Convert.ToString(row[i] =="" ? "0" : row[i]));
                            //else if (i == 8)
                            //    Computer += Convert.ToDecimal(Convert.ToString(row[i] == "" ? "0" : row[i]));
                            //else if (i == 12)
                            //    Exam += Convert.ToDecimal(Convert.ToString(row[i] == "" ? "0" : row[i]));
                            //else if (i == 14)
                            //    Bus += Convert.ToDecimal(Convert.ToString(row[i] == "" ? "0" : row[i]));
                            //else if (i == 16)
                            //    Dance += Convert.ToDecimal(Convert.ToString(row[i] == "" ? "0" : row[i]));

                         
                              
                                context.Response.Write("<Td>");
                                context.Response.Write(row[i].ToString());
                                context.Response.Write("</Td>");
                           
                        }
                        pp++;
                        context.Response.Write("</TR>");
                    }




                    //TotalPending = Tuition + Computer + Term + Bus + Dance + installfee + Exam;
                    //context.Response.Write("<TR>");
                    //context.Response.Write("<Td colspan='5' align='center'><b>Total</b></Td>");

                    //context.Response.Write("<Td align='right'><b>" + Tuition + "</b></Td>");
                    //context.Response.Write("<Td align='right'><b>" + Computer + "</b></Td>");
                    //context.Response.Write("<Td align='right'><b>" + Term + "</b></Td>");
                    //context.Response.Write("<Td align='right'><b>" + installfee + "</b></Td>");
                    //context.Response.Write("<Td align='right'><b>" + Exam + "</b></Td>");
                    //context.Response.Write("<Td align='right'><b>" + Bus + "</b></Td>");
                    //context.Response.Write("<Td align='right'><b>" + Dance + "</b></Td>");
                    //context.Response.Write("<Td align='right'><b>" + TotalPending + "</b></Td>");
                    //context.Response.Write("</TR>");

                    //context.Response.Write("<Td></Td>");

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

    private void NormalExcelFilePaidFeeReg(string MinusColumn)
    {
        try
        {
            DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            Int32 Feetype = 0;
            string type = Request.QueryString["Type"];
            if (type == "Book")
                Feetype = 6;
            else if (type == "Uniform")
                Feetype = 5;
            else if (type == "Additional")
                Feetype = 7;
            else if (type == "Other")
                Feetype = 14;
            else if (type == "All")
                Feetype = 1;

            //string date = (string)HttpContext.Current.Session["date"];
            if (dt.Rows.Count > 0)
            {
                HttpContext context = HttpContext.Current;
                context.Response.Clear();
                context.Response.ClearContent();
                context.Response.ClearHeaders();
                context.Response.Buffer = true;
                context.Response.ContentType = "application/vnd.ms-excel";
                context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                context.Response.AddHeader("content-disposition", "attachment;filename=Report_" + Request.QueryString["Name"] + ".xls");
                context.Response.ContentEncoding = Encoding.UTF8;
                context.Response.Charset = "";
                context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
                context.Response.Write("<BR><BR><BR>");
                OperationClass operation = new OperationClass();
                string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
                string Acadmicyear = operation.ExecuteScalar4Command("select (acadmicyear) from tblcompanymaster where Isselected=1");
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                context.Response.Write("<div align='center'  style='color:blue;width:100%; font-family:algerian;font-size:20px;font-weight:bold;'>" + SchoolName.ToUpper() + "</div>");
                context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:13px;font-weight:bold;'>" + Address.ToUpper() + "</div>");
                context.Response.Write("<div align='center'  style='color:red;width:100%;font-family:Arial;font-size:14px;font-weight:bold;'>" + Convert.ToString(Request.QueryString["Heading"]) + " :- " + DateTime.Today.ToString("dd/MM/yyyy") + "</div>");
                //context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:15px;font-weight:bold;'>Academic Year:-" + Acadmicyear + "</div>");
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
                decimal Totalpaid = 0, Month = 0, Computer = 0, TermII = 0, Installment = 0, Exam = 0, BusFee = 0, DanceFee = 0;
                if (dt.Rows.Count <= 65536)
                {
                    int ColumnNo = dt.Columns.Count;
                    if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                    {
                        if (Request.QueryString["Name"] == "StudentPaidFeesRegister")
                            ColumnNo = Convert.ToInt32(ColumnNo - 5);
                        else
                            ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
                    }
                    for (int i = 0; i < ColumnNo; i++)
                    {
                        context.Response.Write("<Td>");
                        context.Response.Write("<B>");
                        context.Response.Write(dt.Columns[i].ColumnName.ToUpper());
                        context.Response.Write("</B>");
                        context.Response.Write("</Td>");
                    }
                    context.Response.Write("</TR>");
                    decimal Additional = 0, Other = 0, Uniform = 0, Book = 0;
                    foreach (DataRow row in dt.Rows)
                    {
                        context.Response.Write("<TR>");
                        for (int i = 0; i < ColumnNo; i++)
                        {
                            if ((i != 6 && i != 11 && Feetype == 1) || (Feetype == 5 && i != 9) || (Feetype == 6 && i != 8) || (Feetype == 14 && i != 7) || (Feetype == 7 && i != 7))
                                context.Response.Write("<Td style='text-align:left;'>");
                            else
                                context.Response.Write("<Td style='text-align:right;'>");
                            context.Response.Write(row[i].ToString());
                            context.Response.Write("</Td>");

                            if (Feetype == 1 && i == 4)
                            {
                                Month += Convert.ToDecimal(row[12] == DBNull.Value ? "0" : row[12]);
                                TermII += Convert.ToDecimal(row[6] == DBNull.Value ? "0" : row[6]);
                                Computer += Convert.ToDecimal(row[13] == DBNull.Value ? "0" : row[13]);
                                Exam += Convert.ToDecimal(row[14] == DBNull.Value ? "0" : row[14]);
                                Installment += Convert.ToDecimal(row[8] == DBNull.Value ? "0" : row[8]);
                                BusFee += Convert.ToDecimal(row[15] == DBNull.Value ? "0" : row[15]);
                                DanceFee += Convert.ToDecimal(row[16] == DBNull.Value ? "0" : row[16]);
                            }
                            if (i == 11 && Feetype == 1)
                                Totalpaid += Convert.ToDecimal(row[i]);
                            if (i == 9 && Feetype == 5)
                                Uniform += Convert.ToDecimal(row[i]);
                            if (i == 8 && Feetype == 6)
                                Book += Convert.ToDecimal(row[i]);
                            if (i == 7 && Feetype == 7)
                                Additional += Convert.ToDecimal(row[i]);
                            if (i == 7 && Feetype == 14)
                                Other += Convert.ToDecimal(row[i]);
                        }
                        context.Response.Write("</TR>");
                    }
                    context.Response.Write("<TR>");
                    if (Feetype == 1)
                    {
                        context.Response.Write("<Td align='center' colspan='4'><b>Total</b></Td>");
                        context.Response.Write("<Td style='font-weight:bold;' align='right'>" + Month + "</Td>");
                        context.Response.Write("<Td style='font-weight:bold;' align='right'>" + Computer + "</Td>");
                        context.Response.Write("<Td style='font-weight:bold;' align='right'>" + TermII + "</Td>");
                        context.Response.Write("<Td style='font-weight:bold;' align='right'>" + Exam + "</Td>");
                        context.Response.Write("<Td style='font-weight:bold;' align='right'>" + Installment + "</Td>");
                        context.Response.Write("<Td style='font-weight:bold;' align='right'>" + BusFee + "</Td>");
                        context.Response.Write("<Td style='font-weight:bold;' align='right'>" + DanceFee + "</Td>");
                        context.Response.Write("<Td style='font-weight:bold;' align='right'>" + Totalpaid + "</Td>");
                    }
                    else if (Feetype == 5)
                    {
                        context.Response.Write("<Td align='center' colspan='9'><b>Total</b></Td>");
                        context.Response.Write("<Td style='font-weight:bold;' align='right'>" + Uniform + "</Td>");
                    }
                    else if (Feetype == 6)
                    {
                        context.Response.Write("<Td align='center' colspan='8'><b>Total</b></Td>");
                        context.Response.Write("<Td style='font-weight:bold;' align='right'>" + Book + "</Td>");
                    }
                    else if (Feetype == 7)
                    {
                        context.Response.Write("<Td align='center' colspan='7'><b>Total</b></Td>");
                        context.Response.Write("<Td style='font-weight:bold;' align='right'>" + Additional + "</Td>");
                    }
                    else if (Feetype == 14)
                    {
                        context.Response.Write("<Td align='center' colspan='7'><b>Total</b></Td>");
                        context.Response.Write("<Td style='font-weight:bold;' align='right'>" + Other + "</Td>");
                    }
                    context.Response.Write("</TR>");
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

    private void NormalExcelFileBirthday(string MinusColumn)
    {
        try
        {
            DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            string date = (string)HttpContext.Current.Session["date"];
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
                string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
                string Acadmicyear = operation.ExecuteScalar4Command("select (acadmicyear) from tblcompanymaster where Isselected=1");
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                context.Response.Write("<div align='center'  style='width:100%; font-family:algerian;font-size:20px;font-weight:bold;'>" + SchoolName.ToUpper() + "</div>");
                context.Response.Write("<div align='center'  style='color:blue;width:100%;font-family:Calibri;font-size:13px;font-weight:bold;'>" + Address.ToUpper() + "</div>");
                context.Response.Write("<div align='center'  style='color:red;width:100%;font-family:Arial;font-size:14px;font-weight:bold;'>" + Convert.ToString(Request.QueryString["Heading"]) + " :- " + date + "</div>");
                //context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:15px;font-weight:bold;'>Academic Year:-" + Acadmicyear + "</div>");
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
                decimal Total = 0;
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
                    context.Response.Write("</TR>");
                    int count = 1;
                    foreach (DataRow row in dt.Rows)
                    {
                        context.Response.Write("<TR>");
                        for (int i = 0; i < ColumnNo; i++)
                        {

                            context.Response.Write("<Td style='text-align:left;'>");
                            if (i == 0)
                            {
                                context.Response.Write(count++);
                            }
                            else
                            {
                                context.Response.Write(row[i].ToString());
                            }
                            context.Response.Write("</Td>");
                        }
                        context.Response.Write("</TR>");
                    }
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

    private void NormalExcelFileConsession(string MinusColumn)
    {
        try
        {
            // DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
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
                context.Response.Write("<div align='center'  style='width:100%;font-weight:bold;font-size:16.0pt; font-family:algerian;color:blue;'><font size='14.0pt'>" + SchoolName.ToUpper() + "</font></div>");
                context.Response.Write("<div align='center'  style='width:100%;font-weight:bold;font-size:10.0pt;font-family:Arial;color:red;'><font size='12.0pt'>" + Convert.ToString(Request.QueryString["Heading"]) + " - " + DateTime.Today.ToString("dd/MM/yyyy") + "</font></div>");
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri;width:100%; background:white;'> <TR>");
                if (dt.Rows.Count <= 65536)
                {
                    int ColumnNo = dt.Columns.Count;
                    if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                        ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
                    for (int i = 0; i < ColumnNo; i++)
                    {

                        if (i != 4)
                        {
                            context.Response.Write("<Td style='text-align:center;'>");
                            context.Response.Write("<B>");
                            context.Response.Write(dt.Columns[i].ColumnName.ToUpper());
                            context.Response.Write("</B>");
                            context.Response.Write("</Td>");
                        }



                        //if (i != 5)
                        //{
                        //    context.Response.Write("<Td style='text-align:center;'>");
                        //    context.Response.Write("<B>");
                        //    context.Response.Write(dt.Columns[i].ColumnName.ToUpper());
                        //    context.Response.Write("</B>");
                        //    context.Response.Write("</Td>");
                        //}
                    }
                    context.Response.Write("</TR>");
                    foreach (DataRow row in dt.Rows)
                    {
                        context.Response.Write("<TR>");
                        for (int i = 0; i < ColumnNo; i++)
                        {

                            if (i != 4)
                            {
                                context.Response.Write("<Td style='text-align:left;'>");
                                context.Response.Write(row[i].ToString());
                                context.Response.Write("</Td>");
                            }




                            //if (i != 5)
                            //{
                            //    context.Response.Write("<Td style='text-align:left;'>");
                            //    context.Response.Write(row[i].ToString());
                            //    context.Response.Write("</Td>");
                            //}
                        }
                        context.Response.Write("</TR>");
                    }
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

    private void NormalExcelFileGr(string MinusColumn)
    {
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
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
                    context.Response.Write("</TR>");
                    foreach (DataRow row in dt.Rows)
                    {
                        context.Response.Write("<TR>");
                        for (int i = 0; i < ColumnNo; i++)
                        {
                            context.Response.Write("<Td align='left'>");
                            context.Response.Write(row[i].ToString());
                            context.Response.Write("</Td>");
                        }
                        context.Response.Write("</TR>");
                    }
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

    private void NormalExcelFileFeeCollect(string MinusColumn)
    {
        try
        {
            string date = (string)HttpContext.Current.Session["date"];
            DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            // DataTable dt = (DataTable)HttpContext.Current.Session["feechat"];
            if (dt.Rows.Count > 0)
            {
                HttpContext context = HttpContext.Current;
                context.Response.Clear();
                context.Response.ClearContent();
                context.Response.ClearHeaders();
                context.Response.Buffer = true;
                context.Response.ContentType = "application/vnd.ms-excel";
                context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                context.Response.AddHeader("content-disposition", "attachment;filename=Report_" + Convert.ToString(Request.QueryString["Heading"]) + " - " + DateTime.Now + ".xls");
                context.Response.ContentEncoding = Encoding.UTF8;
                context.Response.Charset = "";
                context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
                context.Response.Write("<BR><BR><BR>");
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                context.Response.Write("<div align='center'  style='color:blue;width:100%;font-weight:bold;font-size:20px; font-family:algerian;'>" + SchoolName.ToUpper() + "</div>");
                context.Response.Write("<div align='center'  style='color:red;width:100%;font-weight:bold;font-size:15px;'>" + Convert.ToString(Request.QueryString["Heading"]) + " - " + date + "</div>");
                //context.Response.Write("<div align='center'  style='width:100%;font-weight:bold'><font size='14.0pt'>" + date + "</font></div>");
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
                decimal TotalPaid = 0, amount = 0, Tuition = 0, Term = 0, Cheque = 0, Cash = 0, amount1 = 0;

                if (dt.Rows.Count <= 65536)
                {
                    int ColumnNo = dt.Columns.Count;
                    if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                        ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
                    for (int i = 0; i < ColumnNo; i++)
                    {
                        if (i != 11)
                        {
                            context.Response.Write("<Td>");
                            context.Response.Write("<B>");
                            context.Response.Write(dt.Columns[i].ColumnName.ToUpper());
                            context.Response.Write("</B>");
                            context.Response.Write("</Td>");
                        }
                    }
                    context.Response.Write("</TR>");
                    int za = 0;
                    foreach (DataRow row in dt.Rows)
                    {
                        za++; decimal TuitionTerm = 0;
                        context.Response.Write("<TR>");
                        for (int i = 0; i < ColumnNo; i++)
                        {
                            if (i == 6)
                            {
                                amount += Convert.ToDecimal(row[i]);
                                TuitionTerm += Convert.ToDecimal(row[i]);
                                Term += Convert.ToDecimal(row[i]);
                            }
                            else if (i == 7)
                            {
                                //amount += Convert.ToDecimal(Convert.ToDecimal(row[i]) * Convert.ToDecimal(row[11]));
                                //TuitionTerm += Convert.ToDecimal(Convert.ToDecimal(row[i]) * Convert.ToDecimal(row[11]));
                                //Tuition += Convert.ToDecimal(Convert.ToDecimal(row[i]) * Convert.ToDecimal(row[11]));
                                amount += Convert.ToDecimal(Convert.ToDecimal(row[i]));
                                TuitionTerm += Convert.ToDecimal(Convert.ToDecimal(row[i]));
                                Tuition += Convert.ToDecimal(Convert.ToDecimal(row[i]));
                            }
                            if (Convert.ToString(row[i]) == "Cheque")
                                Cheque += Convert.ToDecimal(TuitionTerm);
                            else if (Convert.ToString(row[i]) == "Cash")
                                Cash += Convert.ToDecimal(TuitionTerm);

                            //if (i == 0)
                            //    context.Response.Write("<Td align='center'>" + Convert.ToString(za));
                            //else
                            //{
                            if (i != 11)
                            {
                                if ((i <= 5) || i == 8 || i == 10)
                                    context.Response.Write("<Td align='left'>");
                                else
                                    context.Response.Write("<Td align='right'>");
                                if (i == 9)
                                {
                                    amount1 = Convert.ToDecimal(Convert.ToDecimal(row[i]));
                                    context.Response.Write(amount1);
                                }
                                else
                                    context.Response.Write(row[i].ToString() == "" ? "-" : row[i].ToString());
                            }
                            //}
                            context.Response.Write("</Td>");
                        }
                        context.Response.Write("</TR>");
                    }
                }
                context.Response.Write("<TR>");
                context.Response.Write("<Td align='center' colspan='6'><b>Total</b></Td>");
                context.Response.Write("<Td><b>" + Term + "</b></Td>");
                context.Response.Write("<Td><b>" + Tuition + "</b></Td>");
                context.Response.Write("<Td></Td>");
                context.Response.Write("<Td><b>" + amount + "</b></Td>");
                context.Response.Write("<Td></Td>");
                context.Response.Write("</TR>");

                context.Response.Write("<TR>");
                context.Response.Write("<Td align='center' colspan='6'><b>By Cheque&emsp;:&emsp;" + Cheque + "</b></Td>");
                context.Response.Write("<Td align='center' colspan='5'><b>By Cash&emsp;:&emsp;" + Cash + "</b></Td>");
                context.Response.Write("</TR>");
                context.Response.Write("</Table>");
                context.Response.Write("</font>");
                HttpContext.Current.Session["Reportid"] = "0";
                context.Response.Flush();
                context.Response.End();
            }
        }
        catch (Exception e)
        {

        }
    }


//    public void NormalExcelFileMonthly(string batchcode, string filename, string month, string Division, string ClassID, Int32 MinusColumn)
//    {
//     // Request.QueryString["Name"] = "0";
//        try
//        {
//            decimal totaltermfee = 0, totalbookfee = 0, totaluniformfee = 0, totalother = 0, totaltutionfee = 0, totaladmissionfee = 0, totaldance = 0, totalbus = 0;
//            string condition1 = "";
//            string condition = "";
//            if (batchcode != "" && batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select")
//            {
//                condition1 += "and  Batch_Code='" + batchcode + "'";
//                condition += "and  Batch_Code='" + batchcode + "'";
//            }
//            if (ClassID != "" && ClassID != "0" && ClassID.ToLower() != "select")
//            {
//                //condition1 += "and a.class_name='" + ClassID + "'";
//                //condition += "and a.class_id='" + ClassID + "'";
//                condition1 += "and class_name='" + ClassID + "'";
//                condition += "and class_id='" + ClassID + "'";
//            }
//            if (Division != "" && Division != "0" && Division != "null" && Division.ToLower() != "select")
//            {
//                //condition1 += "and lower(a.division)='" + Division + "'";
//                //condition += "and lower(a.division)='" + Division + "'";
//                condition1 += "and lower(division)='" + Division + "'";
//                condition += "and lower(division)='" + Division + "'";
//            }
//            string date = (string)HttpContext.Current.Session["date"];

            
//            HttpContext context = HttpContext.Current;
//            context.Response.Clear();
//            context.Response.ClearContent();
//            context.Response.ClearHeaders();
//            context.Response.Buffer = true;
//            context.Response.ContentType = "application/vnd.ms-excel";
//            context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
//            //context.Response.AddHeader("content-disposition", "attachment;filename=Report_" + DateTime.Now + ".xls");
//            context.Response.AddHeader("content-disposition", "attachment;filename=MonthlyCollectionReport.xls");
            
//            context.Response.ContentEncoding = Encoding.UTF8;
//            context.Response.Charset = "";
//            context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
//            context.Response.Write("<BR><BR><BR>");
//            StringBuilder sb = new StringBuilder();
//            OperationClass operation = new OperationClass();
//            string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
//            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
//            string Acadmicyear = operation.ExecuteScalar4Command("select (acadmicyear) from tblcompanymaster where Isselected=1");
//            var str = Address.Split(','); string a = "", b = "";
//            for (int ie = 0; ie < str.Length; ie++)
//            {
//                if (ie > 2)
//                    b = b + " " + str[ie];
//                else if (ie < 3)
//                    a = a + " " + str[ie];
//            }

//            string selectstatement = string.Format(@"select distinct Convert(varchar,created_on,103),Batch_Code,class_name,division from tbladmissionfeemaster where datepart(MM,created_on)={0}  and Batch_Code='{1}'  {2}
//       union 
//	   select distinct Convert(varchar,created_on,103),Batch_Code,class_id, division from tblfeemaster where datepart(MM,created_on)={0}  and Batch_Code='{1}' {3}", month, batchcode, condition1, condition);


//            DataTable dtadmission = operation.GetTable4Command(selectstatement);
////            if (Convert.ToString(dtadmission.Rows[0]["Batch_Code"]) == "PRE-PRIMARY")
////            {
////                context.Response.Write("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;'>");
////                context.Response.Write("<Tr><Td align='right' rowspan='3' style='margin:0px;'></td>");
////                //sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
////                context.Response.Write(@"<Td style='text-align:center;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;&emsp;&emsp;</font><br/>
////                  <font style='font-size:14.0pt;text-align:center; font-family:cooper black; marin:0px;color:blue'>&emsp;OUR LADY OF HEALTH CHURCH,VERSOVA</font></Td>");
////                // sb.Append("<tr><Td style='word-wrap: break-word; font-size:15.0pt; margin-top:0px; text-align:center;'>&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
////                //   sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td></Tr>");
////                context.Response.Write("</td></tr></Table>");
////            }
////            else
//            {
//                context.Response.Write("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;'>");
//                context.Response.Write("<Tr><Td align='center' rowspan='3' style='margin:0px;'>");
//                // sb.Append("<img style='width:85px; margin:0px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
//                //sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
//                context.Response.Write("<div align='center'  style='color:blue;width:100%; font-family:algerian;font-size:17px;font-weight:bold;'>" + SchoolName.ToUpper() + "</div>");
//                context.Response.Write("<div align='center'  style='color:red;width:100%;font-family:Calibri;font-size:13px;font-weight:bold;'>" + Address.ToUpper() + "</div>");
//                // context.Response.Write("<div align='center'  style='width:100%;font-family:Arial;font-size:14px;font-weight:bold;'>" + Convert.ToString(Request.QueryString["Heading"]) + " :- " + date + "</div>");
//                context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:15px;font-weight:bold;'> Academic Year:-" + Acadmicyear + "</div>");
//                 context.Response.Write("</td></tr></Table>");
//            }
           
//            context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> ");
//            context.Response.Write("<tr><td align='center' colspan='6'><b>Collection Details</b></td></tr>");

//            context.Response.Write("<tr>");
   
//            context.Response.Write("<td style= text-align:center;>Date</td>");
//            context.Response.Write("<td>Admission Fee</td>");
//            context.Response.Write("<td>Term Fee</td>");
//            context.Response.Write("<td>Tution Fee</td>");
//            //context.Response.Write("<td>Uniform Fee</td>");
//            //context.Response.Write("<td>Book Fee</td>");
//            //context.Response.Write("<td>Activity</td>");
//            context.Response.Write("<td>Computer</td>");
//            context.Response.Write("<td>BUS</td>");
//            context.Response.Write("</tr>");

//            if (dtadmission.Rows.Count > 0)
//            {
//                for (int z = 0; z < dtadmission.Rows.Count; z++)
//                {

//                     string termfeeselection = string.Format(@"select (isnull((select sum(term_fee_I) from tbladmissionfeemaster where Batch_Code='{1}' and  Convert(varchar,created_on,103)='{0}'),0)+
//isnull((select sum(term_fee_I) from tblfeemaster where Batch_Code='{1}' and Convert(varchar,created_on,103)='{0}'),0)+
//isnull((select sum(term_fee_II) from tbladmissionfeemaster where Batch_Code='{1}' and Convert(varchar,created_on,103)='{0}'),0)+
//isnull((select sum(term_fee_II) from tblfeemaster where Batch_Code='{1}' and Class_ID='{2}' and Division='{3}'  and Convert(varchar,created_on,103)='{0}'),0)) as 'Term' ", dtadmission.Rows[z][0], batchcode, ClassID, Division);
//                    DataTable dt = operation.GetTable4Command(termfeeselection);

//                    string bookfeeselection = string.Format(@"select isnull((select sum(book_fee) from tblfeemaster where Batch_Code='{1}' and Class_ID='{2}' and Division='{3}'  and Convert(varchar,created_on,103)='{0}'),0)	book_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
//                    DataTable dtbook = operation.GetTable4Command(bookfeeselection);


//                    string uniformfeeselction = string.Format(@"select isnull((select sum(uniform_fee) from tblfeemaster where Batch_Code='{1}' and Class_ID='{2}' and Division='{3}'  and  Convert(varchar,created_on,103)='{0}'),0) uniform_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
//                    DataTable dtuniform = operation.GetTable4Command(uniformfeeselction);

//                    string otherfeeselection = string.Format(@"select isnull((select sum(other_fee) from tblfeemaster where Batch_Code='{1}' and Class_ID='{2}' and Division='{3}'  and  Convert(varchar,created_on,103)='{0}'),0)	other_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
//                    DataTable dtotherfeee = operation.GetTable4Command(otherfeeselection);

//                    string tutionfeeselection = string.Format(@"select isnull((select sum(month_fee) from tblfeemaster where Batch_Code='{1}' and Class_ID='{2}' and Division='{3}'  and  Convert(varchar,created_on,103)='{0}'),0)	Tutionfee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
//                    DataTable dttutionfee = operation.GetTable4Command(tutionfeeselection);

//                    string admissionfee = string.Format(@"select isnull((select sum(Addmission_Fee) from tbladmissionfeemaster where Batch_Code='{1}' and Class_name='{2}' and Division='{3}'  and Convert(varchar,created_on,103)='{0}'),0)Addmission_Fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
//                    DataTable dtadmissionfeee = operation.GetTable4Command(admissionfee);

//                    string computerfee = string.Format(@"select isnull((select sum(computer_fee) from tblfeemaster where Convert(varchar,created_on,103)='{0}'),0)computer_fee", dtadmission.Rows[z][0]);
//                    DataTable dtcomputer = operation.GetTable4Command(computerfee);

//                    string bus = string.Format(@"select isnull((select sum(bus_Fee) from tblfeemaster where Batch_Code='{1}' and Class_ID='{2}' and Division='{3}'  and Convert(varchar,created_on,103)='{0}'),0)	bus_Fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
//                    DataTable dtbus = operation.GetTable4Command(bus);

//                    decimal termfee = Convert.ToDecimal(dt.Rows[0][0]);
//                    totaltermfee += termfee;

//                    decimal bookfee = Convert.ToDecimal(dtbook.Rows[0][0]);
//                    totalbookfee += bookfee;

//                    decimal uniformfee = Convert.ToDecimal(dtuniform.Rows[0][0]);
//                    totaluniformfee += uniformfee;

//                    decimal otherfee = Convert.ToDecimal(dtotherfeee.Rows[0][0]);
//                    totalother += otherfee;

//                    decimal tutionfee = Convert.ToDecimal(dttutionfee.Rows[0][0]);
//                    totaltutionfee += tutionfee;

//                    decimal admissionfeeexam = Convert.ToDecimal(dtadmissionfeee.Rows[0][0]);
//                    totaladmissionfee += admissionfeeexam;

//                     decimal dance = Convert.ToDecimal(dtcomputer.Rows[0][0]);
//                     totaldance += dance;

//                     decimal ExamFee = Convert.ToDecimal(dtbus.Rows[0][0]);
//                     totalbus += ExamFee;

//                     context.Response.Write("<tr>");
//                     context.Response.Write("<td style= text-align:center;>" + dtadmission.Rows[z][0] + "</td>");
//                     context.Response.Write("<td>" + dtadmissionfeee.Rows[0][0] + "</td>");
//                     context.Response.Write("<td>" + dt.Rows[0][0] + "</td>");
//                     context.Response.Write("<td>" + dttutionfee.Rows[0][0] + "</td>");
//                     //context.Response.Write("<td>" + dtuniform.Rows[0][0] + "</td>");
//                     //context.Response.Write("<td>" + dtbook.Rows[0][0] + "</td>");
//                     //context.Response.Write("<td>" + dtotherfeee.Rows[0][0] + "</td>");
//                     context.Response.Write("<td>" + dtcomputer.Rows[0][0] + "</td>");
//                     context.Response.Write("<td>" + dtbus.Rows[0][0] + "</td>");
//                     context.Response.Write("</tr>");
//                }
//            }

//             context.Response.Write("<tr>");
//             context.Response.Write("<td style= text-align:center;>TOTAL</td>");
//             context.Response.Write("<td>" + totaladmissionfee + "</td>");
//             context.Response.Write("<td>" + totaltermfee + "</td>");
//             context.Response.Write("<td>" + totaltutionfee + "</td>");
//             //context.Response.Write("<td>" + totaluniformfee + "</td>");
//             //context.Response.Write("<td>" + totalbookfee + "</td>");
//             //context.Response.Write("<td>" + totalother + "</td>");
//             context.Response.Write("<td>" + totaldance + "</td>");
//             context.Response.Write("<td>" + totalbus + "</td>");
//             context.Response.Write("</tr>");

//             context.Response.Write("</table>");
//             context.Response.Write("</font>");
//             context.Response.Write("<BR><BR>");
           
//            context.Response.Flush();
//            context.Response.End();

            
//        }
//        catch (Exception ex)
//        {

//        }
//    }


    public void NormalExcelFileMonthly(string batchcode, string filename, string month, string Division, string ClassID, Int32 MinusColumn, Int32 year)
    {
        // Request.QueryString["Name"] = "0";
        try
        {
            decimal totaltermfee = 0, totalbookfee = 0, totaluniformfee = 0, totalother = 0, totaltutionfee = 0,grandtotaldsdsd=0, totaladmissionfee = 0, totaldance = 0, totalbus = 0, counter = 1;
            string condition1 = "";
            string condition = "", selectstatement = "";
            if (batchcode != "" && batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select")
            {
                condition1 += "and  Batch_Code='" + batchcode + "'";
                condition += "and  Batch_Code='" + batchcode + "'";
            }
            if (ClassID != "" && ClassID != "0  " && ClassID.ToLower() != "select")
            {
                //condition1 += "and a.class_name='" + ClassID + "'";
                //condition += "and a.class_id='" + ClassID + "'";
                condition1 += "and class_name='" + ClassID + "'";
                condition += "and class_id='" + ClassID + "'";
            }
            if (Division != "" && Division != "0" && Division != "null" && Division.ToLower() != "select")
            {
                //condition1 += "and lower(a.division)='" + Division + "'";
                //condition += "and lower(a.division)='" + Division + "'";
                condition1 += "and lower(division)='" + Division + "'";
                condition += "and lower(division)='" + Division + "'";
            }
            string date = (string)HttpContext.Current.Session["date"];

          

            HttpContext context = HttpContext.Current;
            context.Response.Clear();
            context.Response.ClearContent();
            context.Response.ClearHeaders();
            context.Response.Buffer = true;
            context.Response.ContentType = "application/vnd.ms-excel";
            context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            //context.Response.AddHeader("content-disposition", "attachment;filename=Report_" + DateTime.Now + ".xls");
            context.Response.AddHeader("content-disposition", "attachment;filename=MonthlyCollectionReport.xls");

            context.Response.ContentEncoding = Encoding.UTF8;
            context.Response.Charset = "";
            context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
            context.Response.Write("<BR><BR><BR>");
            StringBuilder sb = new StringBuilder();
            OperationClass operation = new OperationClass();
            string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            string Acadmicyear = operation.ExecuteScalar4Command("select (acadmicyear) from tblcompanymaster where Isselected=1");
            string y = operation.ExecuteScalar4Command("select (companycode) from tblcompanymaster where Isselected=1");

            var str = Address.Split(','); string a = "", b = "";
            for (int ie = 0; ie < str.Length; ie++)
            {
                if (ie > 2)
                    b = b + " " + str[ie];
                else if (ie < 3)
                    a = a + " " + str[ie];
            }

//            if (batchcode == "YYY ")
//            {
//                selectstatement = string.Format(@"select distinct Convert(varchar,created_on,103),Batch_Code from tbladmissionfeemaster where datepart(MM,created_on)={0}    and acadmic_year='{2}'
//       union 
//	   select distinct Convert(varchar,created_on,103),Batch_Code from tblfeemaster where datepart(MM,created_on)={0}  and acadmic_year='{2}' order by batch_code", month, batchcode, y);

//            }
//            else
//            {
//                selectstatement = string.Format(@"select distinct Convert(varchar,created_on,103),Batch_Code from tbladmissionfeemaster where datepart(MM,created_on)={0}    {2} and acadmic_year={4}
//       union 
//	   select distinct Convert(varchar,created_on,103),Batch_Code from tblfeemaster where datepart(MM,created_on)={0}   {3} and acadmic_year={4} order by batch_code", month, batchcode, condition1, condition, HttpContext.Current.Session["Year"]);
//            }
          
            if (batchcode.ToUpper() == "YYY")
            {

                //                selectstatement = string.Format(@"select Convert(varchar,created_on,103),Batch_Code,class_name,division, acadmic_year from tbladmissionfeemaster where datepart(MM,created_on)={0}  {2} and acadmic_year={4}
                //       union all
                //	   select Convert(varchar,created_on,103),Batch_Code,class_id, division,acadmic_year from tblfeemaster where datepart(MM,created_on)={0}  {3} and acadmic_year={4}", month, batchcode, condition1, condition, HttpContext.Current.Session["Year"]);

                selectstatement = string.Format(@"select distinct Convert(varchar,created_on,103), acadmic_year from tbladmissionfeemaster where datepart(MM,created_on)={0}   and acadmic_year={4}
       union all
	   select distinct Convert(varchar,created_on,103),acadmic_year from tblfeemaster where datepart(MM,created_on)={0}   and acadmic_year={4}", month, batchcode, condition1, condition, HttpContext.Current.Session["Year"]);


            }
            else
            {

                //                selectstatement = string.Format(@"select distinct Convert(varchar,created_on,103),Batch_Code from tbladmissionfeemaster
                //                 where datepart(MM,created_on)={0}  and Batch_Code='{1}'and acadmic_year={4}
                //                  union 
                //                 select distinct Convert(varchar,created_on,103),Batch_Code from tblfeemaster
                //                  where datepart(MM,created_on)={0}  and Batch_Code='{1}' and acadmic_year={4}", month, batchcode, condition1, condition, HttpContext.Current.Session["Year"]);

                selectstatement = string.Format(@"select distinct Convert(varchar,created_on,103),Batch_Code from tbladmissionfeemaster
                 where datepart(MM,created_on)={0} and datepart(yy,created_on)={4} and Batch_Code='{1}'
                  union 
                 select distinct Convert(varchar,created_on,103),Batch_Code from tblfeemaster
                  where datepart(MM,created_on)={0} and datepart(yy,created_on)={4} and Batch_Code='{1}'", month, batchcode, condition1, condition, year);
            }

            DataTable dtadmission = operation.GetTable4Command(selectstatement);





            //            if (Convert.ToString(dtadmission.Rows[0]["Batch_Code"]) == "PRE-PRIMARY")
            //            {
            //                context.Response.Write("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;'>");
            //                context.Response.Write("<Tr><Td align='right' rowspan='3' style='margin:0px;'></td>");
            //                //sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
            //                context.Response.Write(@"<Td style='text-align:center;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;&emsp;&emsp;</font><br/>
            //                  <font style='font-size:14.0pt;text-align:center; font-family:cooper black; marin:0px;color:blue'>&emsp;OUR LADY OF HEALTH CHURCH,VERSOVA</font></Td>");
            //                // sb.Append("<tr><Td style='word-wrap: break-word; font-size:15.0pt; margin-top:0px; text-align:center;'>&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
            //                //   sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td></Tr>");
            //                context.Response.Write("</td></tr></Table>");
            //            }
            //            else
            {
                context.Response.Write("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;'>");
                context.Response.Write("<Tr><Td align='center' rowspan='3' style='margin:0px;'>");
                // sb.Append("<img style='width:85px; margin:0px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                //sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
                context.Response.Write("<div align='center'  style='color:blue;width:100%; font-family:algerian;font-size:17px;font-weight:bold;'>" + SchoolName.ToUpper() + "</div>");
                context.Response.Write("<div align='center'  style='color:red;width:100%;font-family:Calibri;font-size:13px;font-weight:bold;'>" + Address.ToUpper() + "</div>");
                // context.Response.Write("<div align='center'  style='width:100%;font-family:Arial;font-size:14px;font-weight:bold;'>" + Convert.ToString(Request.QueryString["Heading"]) + " :- " + date + "</div>");
                context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:15px;font-weight:bold;'> Academic Year:-" + Acadmicyear + "</div>");
                context.Response.Write("</td></tr></Table>");
            }

            context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> ");
            context.Response.Write("<tr><td align='center' colspan='8'><b>Collection Details</b></td></tr>");

            context.Response.Write("<tr>");
            context.Response.Write("<td>Sr.No</td>");
            context.Response.Write("<td>Date</td>");
            context.Response.Write("<td>Admission Fee</td>");
            context.Response.Write("<td>Term Fee</td>");
            context.Response.Write("<td>Tution Fee</td>");
            context.Response.Write("<td>Uniform Fee</td>");
            context.Response.Write("<td>Book Fee</td>");
            context.Response.Write("<td>Computer Fee</td>");
            //context.Response.Write("<td>Section</td>");
            context.Response.Write("</tr>");

            if (batchcode != "" && batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select" && ClassID != "" && ClassID != "0" && ClassID.ToLower() != "select" && Division != "" && Division != "0" && Division != "null" && Division.ToLower() != "select")
            {
                if (dtadmission.Rows.Count > 0)
                {
                    for (int z = 0; z < dtadmission.Rows.Count; z++)
                    {

//                        string termfeeselection = string.Format(@"select (isnull((select sum(term_fee_I) from tbladmissionfeemaster where Batch_Code='{1}' and  Convert(varchar,created_on,103)='{0}'),0)+
//isnull((select sum(term_fee_I) from tblfeemaster where Batch_Code='{1}' and Convert(varchar,created_on,103)='{0}'),0)+
//isnull((select sum(term_fee_II) from tbladmissionfeemaster where Batch_Code='{1}' and Convert(varchar,created_on,103)='{0}'),0)+
//isnull((select sum(term_fee_II) from tblfeemaster where Batch_Code='{1}'  and Class_ID='{2}' and Division='{3}'   and Convert(varchar,created_on,103)='{0}'),0)) as 'Term' ", dtadmission.Rows[z][0], batchcode, ClassID, Division);
//                        DataTable dt = operation.GetTable4Command(termfeeselection);

//                        string bookfeeselection = string.Format(@"select isnull((select sum(book_fee) from tblfeemaster where Batch_Code='{1}'  and Class_ID='{2}' and Division='{3}'  and Convert(varchar,created_on,103)='{0}'),0)	book_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
//                        DataTable dtbook = operation.GetTable4Command(bookfeeselection);


//                        string uniformfeeselction = string.Format(@"select isnull((select sum(uniform_fee) from tblfeemaster where Batch_Code='{1}'  and Class_ID='{2}' and Division='{3}'   and  Convert(varchar,created_on,103)='{0}'),0) uniform_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
//                        DataTable dtuniform = operation.GetTable4Command(uniformfeeselction);

//                        string otherfeeselection = string.Format(@"select isnull((select sum(other_fee) from tblfeemaster where Batch_Code='{1}'  and Class_ID='{2}' and Division='{3}'  and  Convert(varchar,created_on,103)='{0}'),0)	other_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
//                        DataTable dtotherfeee = operation.GetTable4Command(otherfeeselection);

//                        string tutionfeeselection = string.Format(@"select isnull((select sum(month_fee) from tblfeemaster where Batch_Code='{1}'  and Class_ID='{2}' and Division='{3}'  and  Convert(varchar,created_on,103)='{0}'),0)	Tutionfee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
//                        DataTable dttutionfee = operation.GetTable4Command(tutionfeeselection);

//                        string admissionfee = string.Format(@"select isnull((select sum(Addmission_Fee) from tbladmissionfeemaster where Batch_Code='{1}'  and Class_name='{2}' and Division='{3}'   and Convert(varchar,created_on,103)='{0}'),0)Addmission_Fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
//                        DataTable dtadmissionfeee = operation.GetTable4Command(admissionfee);

//                        string computerfee = string.Format(@"select isnull((select sum(computer_fee) from tblfeemaster where Batch_Code='{1}' and Class_ID='{2}' and Division='{3}' and Convert(varchar,created_on,103)='{0}'),0)computer_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
//                        DataTable dtcomputer = operation.GetTable4Command(computerfee);


//                        decimal termfee = Convert.ToDecimal(dt.Rows[0][0]);
//                        totaltermfee += termfee;

//                        decimal bookfee = Convert.ToDecimal(dtbook.Rows[0][0]);
//                        totalbookfee += bookfee;

//                        decimal uniformfee = Convert.ToDecimal(dtuniform.Rows[0][0]);
//                        totaluniformfee += uniformfee;

//                        decimal otherfee = Convert.ToDecimal(dtotherfeee.Rows[0][0]);
//                        totalother += otherfee;

//                        decimal tutionfee = Convert.ToDecimal(dttutionfee.Rows[0][0]);
//                        totaltutionfee += tutionfee;

//                        decimal admissionfeeexam = Convert.ToDecimal(dtadmissionfeee.Rows[0][0]);
//                        totaladmissionfee += admissionfeeexam;

                        string termfeeselection = string.Format(@"select (isnull((select sum(term_fee_I) from tbladmissionfeemaster where Batch_Code='{1}' and acadmic_year={4} and datepart(MM,Created_On)={5}  and Convert(varchar,created_on,103)='{0}' and datepart(yy,created_on)={6} ),0)+
isnull((select sum(term_fee_I) from tblfeemaster where Batch_Code='{1}' and acadmic_year={4} and datepart(MM,Created_On)={5}  and Convert(varchar,created_on,103)='{0}' and datepart(yy,created_on)={6}),0)+
isnull((select sum(term_fee_II) from tbladmissionfeemaster where Batch_Code='{1}' and acadmic_year={4} and datepart(MM,Created_On)={5}   and Convert(varchar,created_on,103)='{0}' and datepart(yy,created_on)={6}),0)+
isnull((select sum(term_fee_II) from tblfeemaster where Batch_Code='{1}' and Class_ID='{2}' and Division='{3}'  and acadmic_year={4} and datepart(MM,Created_On)={5}  and Convert(varchar,created_on,103)='{0}' and datepart(yy,created_on)={6}),0)) as 'Term' ", dtadmission.Rows[z][0], batchcode, ClassID, Division, Convert.ToInt32(HttpContext.Current.Session["Year"]), month, year);
                        DataTable dt = operation.GetTable4Command(termfeeselection);

                        string bookfeeselection = string.Format(@"select isnull((select sum(book_fee) from tblfeemaster where Batch_Code='{1}' and Class_ID='{2}' and Division='{3}' and acadmic_year={4} and datepart(MM,Created_On)={5}  and Convert(varchar,created_on,103)='{0}' and datepart(yy,created_on)={6}),0)	book_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division, Convert.ToInt32(HttpContext.Current.Session["Year"]), month, year);
                        DataTable dtbook = operation.GetTable4Command(bookfeeselection);


                        string uniformfeeselction = string.Format(@"select isnull((select sum(uniform_fee) from tblfeemaster where Batch_Code='{1}' and Class_ID='{2}' and Division='{3}'  and acadmic_year={4} and datepart(MM,Created_On)={5}  and Convert(varchar,created_on,103)='{0}' and datepart(yy,created_on)={6}),0) uniform_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division, Convert.ToInt32(HttpContext.Current.Session["Year"]), month, year);
                        DataTable dtuniform = operation.GetTable4Command(uniformfeeselction);

                        string otherfeeselection = string.Format(@"select isnull((select sum(other_fee) from tblfeemaster where Batch_Code='{1}' and Class_ID='{2}' and Division='{3}'  and acadmic_year={4} and datepart(MM,Created_On)={5}  and Convert(varchar,created_on,103)='{0}' and datepart(yy,created_on)={6}),0)	other_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division, Convert.ToInt32(HttpContext.Current.Session["Year"]), month, year);
                        DataTable dtotherfeee = operation.GetTable4Command(otherfeeselection);

                        string tutionfeeselection = string.Format(@"select isnull((select sum(month_fee) from tblfeemaster where Batch_Code='{1}' and Class_ID='{2}' and Division='{3}'  and acadmic_year={4} and datepart(MM,Created_On)={5}  and Convert(varchar,created_on,103)='{0}' and datepart(yy,created_on)={6}),0)	Tutionfee", dtadmission.Rows[z][0], batchcode, ClassID, Division, Convert.ToInt32(HttpContext.Current.Session["Year"]), month, year);
                        DataTable dttutionfee = operation.GetTable4Command(tutionfeeselection);

                        string admissionfee = string.Format(@"select isnull((select sum(Addmission_Fee) from tbladmissionfeemaster where Batch_Code='{1}' and Class_name='{2}' and Division='{3}'  and acadmic_year={4} and datepart(MM,Created_On)={5}  and Convert(varchar,created_on,103)='{0}' and datepart(yy,created_on)={6}),0)Addmission_Fee", dtadmission.Rows[z][0], batchcode, ClassID, Division, Convert.ToInt32(HttpContext.Current.Session["Year"]), month, year);
                        DataTable dtadmissionfeee = operation.GetTable4Command(admissionfee);

                        string bus = string.Format(@"select isnull((select sum(bus_Fee) from tblfeemaster where Batch_Code='{1}' and Class_ID='{2}' and Division='{3}' and acadmic_year={4} and datepart(MM,Created_On)={5}  and Convert(varchar,created_on,103)='{0}' and datepart(yy,created_on)={6}),0)	bus_Fee", dtadmission.Rows[z][0], batchcode, ClassID, Division, Convert.ToInt32(HttpContext.Current.Session["Year"]), month, year);
                        DataTable dtbus = operation.GetTable4Command(bus);

                        string computerfee = string.Format(@"select isnull((select sum(computer_fee) from tblfeemaster where Batch_Code='{1}' and Class_ID='{2}' and Division='{3}' and acadmic_year={4} and datepart(MM,Created_On)={5}  and Convert(varchar,created_on,103)='{0}' and datepart(yy,created_on)={6}),0)computer_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division, Convert.ToInt32(HttpContext.Current.Session["Year"]), month, year);
                        DataTable dtcomputer = operation.GetTable4Command(computerfee);


                        decimal termfee = Convert.ToDecimal(dt.Rows[0][0]);
                        totaltermfee += termfee;

                        decimal bookfee = Convert.ToDecimal(dtbook.Rows[0][0]);
                        totalbookfee += bookfee;

                        decimal uniformfee = Convert.ToDecimal(dtuniform.Rows[0][0]);
                        totaluniformfee += uniformfee;

                        decimal otherfee = Convert.ToDecimal(dtcomputer.Rows[0][0]);
                        totalother += otherfee;

                        decimal tutionfee = Convert.ToDecimal(dttutionfee.Rows[0][0]);
                        totaltutionfee += tutionfee;

                        decimal admissionfeeexam = Convert.ToDecimal(dtadmissionfeee.Rows[0][0]);
                        totaladmissionfee += admissionfeeexam;


                        context.Response.Write("<tr>");
                        context.Response.Write("<td>" + counter + "</td>");
                        context.Response.Write("<td>" + dtadmission.Rows[z][0] + "</td>");
                        context.Response.Write("<td>" + dtadmissionfeee.Rows[0][0] + "</td>");
                        context.Response.Write("<td>" + dt.Rows[0][0] + "</td>");
                        context.Response.Write("<td>" + dttutionfee.Rows[0][0] + "</td>");
                        context.Response.Write("<td>" + dtuniform.Rows[0][0] + "</td>");
                        context.Response.Write("<td>" + dtbook.Rows[0][0] + "</td>");
                        context.Response.Write("<td>" + dtcomputer.Rows[0][0] + "</td>");
                        // sb.Append("<td>" + batchcode + "</td>");
                        context.Response.Write("</tr>");

                        counter += 1;

                        //context.Response.Write("<tr>");
                        //context.Response.Write("<td>" + dtadmission.Rows[z][0] + "</td>");
                        //context.Response.Write("<td>" + dtadmissionfeee.Rows[0][0] + "</td>");
                        //context.Response.Write("<td>" + dt.Rows[0][0] + "</td>");
                        //context.Response.Write("<td>" + dttutionfee.Rows[0][0] + "</td>");
                        //context.Response.Write("<td>" + dtuniform.Rows[0][0] + "</td>");
                        //context.Response.Write("<td>" + dtbook.Rows[0][0] + "</td>");
                        //context.Response.Write("<td>" + dtcomputer.Rows[0][0] + "</td>");
                        //context.Response.Write("</tr>");

                    }
                    context.Response.Write("<tr>");
                    context.Response.Write("</tr>");
                    context.Response.Write("<tr style='background-color: cornsilk;'>");
                    context.Response.Write("<td colspan='2' ><b>TOTAL</b></td>");
                    context.Response.Write("<td> <b>" + totaladmissionfee + "</b></td>");
                    context.Response.Write("<td><b>" + totaltermfee + "</b></td>");
                    context.Response.Write("<td><b>" + totaltutionfee + "</b></td>");
                    context.Response.Write("<td><b>" + totaluniformfee + "</b></td>");
                    context.Response.Write("<td><b>" + totalbookfee + "</b></td>");
                    context.Response.Write("<td><b>" + totalother + "</b></td>");

                    //    decimal alltotal = totaltermfee + totalbookfee + totaluniformfee + totalother + totaltutionfee + totaladmissionfee + totaldance + totalbus;
                    context.Response.Write("</tr>");

                }
                grandtotaldsdsd = Convert.ToDecimal(totaladmissionfee + totaltermfee + totaltutionfee + totaluniformfee + totalbookfee + totalother);

                
                context.Response.Write("<tr>");
                context.Response.Write("</tr>");
                context.Response.Write("</table>");
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width: 88%;'><br/>");
                context.Response.Write("<tr style='background-color: cornsilk;'>");
                context.Response.Write("<td colspan='7'> <b>GRAND TOTAL</b></td>");
                context.Response.Write("<td><b>" + grandtotaldsdsd + "</b></td>");

                context.Response.Write("</tr>");

                context.Response.Write("</table>");

            }
            else
            {
                if (dtadmission.Rows.Count > 0)
                {

                    for (int z = 0; z < dtadmission.Rows.Count; z++)
                    {

                        if (Convert.ToString(dtadmission.Rows[z]["Batch_Code"]) == "PRE-PRIMARY")
                        {
                            batchcode = "PRE-PRIMARY";

                            string termfeeselection = string.Format(@"select (isnull((select sum(term_fee_I) from tbladmissionfeemaster where Batch_Code='{1}' and  Convert(varchar,created_on,103)='{0}'),0)+
isnull((select sum(term_fee_I) from tblfeemaster where Batch_Code='{1}' and Convert(varchar,created_on,103)='{0}'),0)+
isnull((select sum(term_fee_II) from tbladmissionfeemaster where Batch_Code='{1}' and Convert(varchar,created_on,103)='{0}'),0)+
isnull((select sum(term_fee_II) from tblfeemaster where Batch_Code='{1}'   and Convert(varchar,created_on,103)='{0}'),0)) as 'Term' ", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dt = operation.GetTable4Command(termfeeselection);

                            string bookfeeselection = string.Format(@"select isnull((select sum(book_fee) from tblfeemaster where Batch_Code='{1}'  and Convert(varchar,created_on,103)='{0}'),0)	book_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dtbook = operation.GetTable4Command(bookfeeselection);


                            string uniformfeeselction = string.Format(@"select isnull((select sum(uniform_fee) from tblfeemaster where Batch_Code='{1}'   and  Convert(varchar,created_on,103)='{0}'),0) uniform_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dtuniform = operation.GetTable4Command(uniformfeeselction);

                            string otherfeeselection = string.Format(@"select isnull((select sum(other_fee) from tblfeemaster where Batch_Code='{1}'  and  Convert(varchar,created_on,103)='{0}'),0)	other_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dtotherfeee = operation.GetTable4Command(otherfeeselection);

                            string tutionfeeselection = string.Format(@"select isnull((select sum(month_fee) from tblfeemaster where Batch_Code='{1}'  and  Convert(varchar,created_on,103)='{0}'),0)	Tutionfee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dttutionfee = operation.GetTable4Command(tutionfeeselection);

                            string admissionfee = string.Format(@"select isnull((select sum(Addmission_Fee) from tbladmissionfeemaster where Batch_Code='{1}'   and Convert(varchar,created_on,103)='{0}'),0)Addmission_Fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dtadmissionfeee = operation.GetTable4Command(admissionfee);

                            string computerfee = string.Format(@"select isnull((select sum(computer_fee) from tblfeemaster where Batch_Code='{1}'  and Convert(varchar,created_on,103)='{0}'),0)computer_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dtcomputer = operation.GetTable4Command(computerfee);


                            decimal termfee = Convert.ToDecimal(dt.Rows[0][0]);
                            totaltermfee += termfee;

                            decimal bookfee = Convert.ToDecimal(dtbook.Rows[0][0]);
                            totalbookfee += bookfee;

                            decimal uniformfee = Convert.ToDecimal(dtuniform.Rows[0][0]);
                            totaluniformfee += uniformfee;

                            decimal otherfee = Convert.ToDecimal(dtcomputer.Rows[0][0]);
                            totalother += otherfee;

                            decimal tutionfee = Convert.ToDecimal(dttutionfee.Rows[0][0]);
                            totaltutionfee += tutionfee;

                            decimal admissionfeeexam = Convert.ToDecimal(dtadmissionfeee.Rows[0][0]);
                            totaladmissionfee += admissionfeeexam;


                            context.Response.Write("<tr>");
                            context.Response.Write("<td>" + dtadmission.Rows[z][0] + "</td>");
                            context.Response.Write("<td>" + dtadmissionfeee.Rows[0][0] + "</td>");
                            context.Response.Write("<td>" + dt.Rows[0][0] + "</td>");
                            context.Response.Write("<td>" + dttutionfee.Rows[0][0] + "</td>");
                            context.Response.Write("<td>" + dtuniform.Rows[0][0] + "</td>");
                            context.Response.Write("<td>" + dtbook.Rows[0][0] + "</td>");
                            context.Response.Write("<td>" + dtcomputer.Rows[0][0] + "</td>");
                            context.Response.Write("<td>" + batchcode + "</td>");
                            context.Response.Write("</tr>");


                        }

                        else if (Convert.ToString(dtadmission.Rows[z]["Batch_Code"]) == "PRIMARY")
                        {
                            batchcode = "PRIMARY";

                            string termfeeselection = string.Format(@"select (isnull((select sum(term_fee_I) from tbladmissionfeemaster where Batch_Code='{1}' and  Convert(varchar,created_on,103)='{0}'),0)+
isnull((select sum(term_fee_I) from tblfeemaster where Batch_Code='{1}' and Convert(varchar,created_on,103)='{0}'),0)+
isnull((select sum(term_fee_II) from tbladmissionfeemaster where Batch_Code='{1}' and Convert(varchar,created_on,103)='{0}'),0)+
isnull((select sum(term_fee_II) from tblfeemaster where Batch_Code='{1}'   and Convert(varchar,created_on,103)='{0}'),0)) as 'Term' ", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dt = operation.GetTable4Command(termfeeselection);

                            string bookfeeselection = string.Format(@"select isnull((select sum(book_fee) from tblfeemaster where Batch_Code='{1}'  and Convert(varchar,created_on,103)='{0}'),0)	book_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dtbook = operation.GetTable4Command(bookfeeselection);


                            string uniformfeeselction = string.Format(@"select isnull((select sum(uniform_fee) from tblfeemaster where Batch_Code='{1}'   and  Convert(varchar,created_on,103)='{0}'),0) uniform_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dtuniform = operation.GetTable4Command(uniformfeeselction);

                            string otherfeeselection = string.Format(@"select isnull((select sum(other_fee) from tblfeemaster where Batch_Code='{1}'  and  Convert(varchar,created_on,103)='{0}'),0)	other_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dtotherfeee = operation.GetTable4Command(otherfeeselection);

                            string tutionfeeselection = string.Format(@"select isnull((select sum(month_fee) from tblfeemaster where Batch_Code='{1}'  and  Convert(varchar,created_on,103)='{0}'),0)	Tutionfee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dttutionfee = operation.GetTable4Command(tutionfeeselection);

                            string admissionfee = string.Format(@"select isnull((select sum(Addmission_Fee) from tbladmissionfeemaster where Batch_Code='{1}'   and Convert(varchar,created_on,103)='{0}'),0)Addmission_Fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dtadmissionfeee = operation.GetTable4Command(admissionfee);

                            string computerfee = string.Format(@"select isnull((select sum(computer_fee) from tblfeemaster where Batch_Code='{1}'  and Convert(varchar,created_on,103)='{0}'),0)computer_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dtcomputer = operation.GetTable4Command(computerfee);


                            decimal termfee = Convert.ToDecimal(dt.Rows[0][0]);
                            totaltermfee += termfee;

                            decimal bookfee = Convert.ToDecimal(dtbook.Rows[0][0]);
                            totalbookfee += bookfee;

                            decimal uniformfee = Convert.ToDecimal(dtuniform.Rows[0][0]);
                            totaluniformfee += uniformfee;

                            decimal otherfee = Convert.ToDecimal(dtcomputer.Rows[0][0]);
                            totalother += otherfee;

                            decimal tutionfee = Convert.ToDecimal(dttutionfee.Rows[0][0]);
                            totaltutionfee += tutionfee;

                            decimal admissionfeeexam = Convert.ToDecimal(dtadmissionfeee.Rows[0][0]);
                            totaladmissionfee += admissionfeeexam;


                            context.Response.Write("<tr>");
                            context.Response.Write("<td>" + dtadmission.Rows[z][0] + "</td>");
                            context.Response.Write("<td>" + dtadmissionfeee.Rows[0][0] + "</td>");
                            context.Response.Write("<td>" + dt.Rows[0][0] + "</td>");
                            context.Response.Write("<td>" + dttutionfee.Rows[0][0] + "</td>");
                            context.Response.Write("<td>" + dtuniform.Rows[0][0] + "</td>");
                            context.Response.Write("<td>" + dtbook.Rows[0][0] + "</td>");
                            context.Response.Write("<td>" + dtcomputer.Rows[0][0] + "</td>");
                            context.Response.Write("<td>" + batchcode + "</td>");
                            context.Response.Write("</tr>");



                        }
                        else if (Convert.ToString(dtadmission.Rows[z]["Batch_Code"]) == "SECONDARY")
                        {
                            batchcode = "SECONDARY";

                            string termfeeselection = string.Format(@"select (isnull((select sum(term_fee_I) from tbladmissionfeemaster where Batch_Code='{1}' and  Convert(varchar,created_on,103)='{0}'),0)+
isnull((select sum(term_fee_I) from tblfeemaster where Batch_Code='{1}' and Convert(varchar,created_on,103)='{0}'),0)+
isnull((select sum(term_fee_II) from tbladmissionfeemaster where Batch_Code='{1}' and Convert(varchar,created_on,103)='{0}'),0)+
isnull((select sum(term_fee_II) from tblfeemaster where Batch_Code='{1}'   and Convert(varchar,created_on,103)='{0}'),0)) as 'Term' ", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dt = operation.GetTable4Command(termfeeselection);

                            string bookfeeselection = string.Format(@"select isnull((select sum(book_fee) from tblfeemaster where Batch_Code='{1}'  and Convert(varchar,created_on,103)='{0}'),0)	book_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dtbook = operation.GetTable4Command(bookfeeselection);


                            string uniformfeeselction = string.Format(@"select isnull((select sum(uniform_fee) from tblfeemaster where Batch_Code='{1}'   and  Convert(varchar,created_on,103)='{0}'),0) uniform_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dtuniform = operation.GetTable4Command(uniformfeeselction);

                            string otherfeeselection = string.Format(@"select isnull((select sum(other_fee) from tblfeemaster where Batch_Code='{1}'  and  Convert(varchar,created_on,103)='{0}'),0)	other_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dtotherfeee = operation.GetTable4Command(otherfeeselection);

                            string tutionfeeselection = string.Format(@"select isnull((select sum(month_fee) from tblfeemaster where Batch_Code='{1}'  and  Convert(varchar,created_on,103)='{0}'),0)	Tutionfee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dttutionfee = operation.GetTable4Command(tutionfeeselection);

                            string admissionfee = string.Format(@"select isnull((select sum(Addmission_Fee) from tbladmissionfeemaster where Batch_Code='{1}'   and Convert(varchar,created_on,103)='{0}'),0)Addmission_Fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dtadmissionfeee = operation.GetTable4Command(admissionfee);

                            string computerfee = string.Format(@"select isnull((select sum(computer_fee) from tblfeemaster where Batch_Code='{1}'  and Convert(varchar,created_on,103)='{0}'),0)computer_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dtcomputer = operation.GetTable4Command(computerfee);


                            decimal termfee = Convert.ToDecimal(dt.Rows[0][0]);
                            totaltermfee += termfee;

                            decimal bookfee = Convert.ToDecimal(dtbook.Rows[0][0]);
                            totalbookfee += bookfee;

                            decimal uniformfee = Convert.ToDecimal(dtuniform.Rows[0][0]);
                            totaluniformfee += uniformfee;

                            decimal otherfee = Convert.ToDecimal(dtcomputer.Rows[0][0]);
                            totalother += otherfee;

                            decimal tutionfee = Convert.ToDecimal(dttutionfee.Rows[0][0]);
                            totaltutionfee += tutionfee;

                            decimal admissionfeeexam = Convert.ToDecimal(dtadmissionfeee.Rows[0][0]);
                            totaladmissionfee += admissionfeeexam;


                            context.Response.Write("<tr>");
                            context.Response.Write("<td>" + dtadmission.Rows[z][0] + "</td>");
                            context.Response.Write("<td>" + dtadmissionfeee.Rows[0][0] + "</td>");
                            context.Response.Write("<td>" + dt.Rows[0][0] + "</td>");
                            context.Response.Write("<td>" + dttutionfee.Rows[0][0] + "</td>");
                            context.Response.Write("<td>" + dtuniform.Rows[0][0] + "</td>");
                            context.Response.Write("<td>" + dtbook.Rows[0][0] + "</td>");
                            context.Response.Write("<td>" + dtcomputer.Rows[0][0] + "</td>");
                            context.Response.Write("<td>" + batchcode + "</td>");
                            context.Response.Write("</tr>");


                        }

                        else
                        {
                            batchcode = "JR.COLLEGE";

                            string termfeeselection = string.Format(@"select (isnull((select sum(term_fee_I) from tbladmissionfeemaster where Batch_Code='{1}' and  Convert(varchar,created_on,103)='{0}'),0)+
isnull((select sum(term_fee_I) from tblfeemaster where Batch_Code='{1}' and Convert(varchar,created_on,103)='{0}'),0)+
isnull((select sum(term_fee_II) from tbladmissionfeemaster where Batch_Code='{1}' and Convert(varchar,created_on,103)='{0}'),0)+
isnull((select sum(term_fee_II) from tblfeemaster where Batch_Code='{1}'   and Convert(varchar,created_on,103)='{0}'),0)) as 'Term' ", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dt = operation.GetTable4Command(termfeeselection);

                            string bookfeeselection = string.Format(@"select isnull((select sum(book_fee) from tblfeemaster where Batch_Code='{1}'  and Convert(varchar,created_on,103)='{0}'),0)	book_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dtbook = operation.GetTable4Command(bookfeeselection);


                            string uniformfeeselction = string.Format(@"select isnull((select sum(uniform_fee) from tblfeemaster where Batch_Code='{1}'   and  Convert(varchar,created_on,103)='{0}'),0) uniform_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dtuniform = operation.GetTable4Command(uniformfeeselction);

                            string otherfeeselection = string.Format(@"select isnull((select sum(other_fee) from tblfeemaster where Batch_Code='{1}'  and  Convert(varchar,created_on,103)='{0}'),0)	other_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dtotherfeee = operation.GetTable4Command(otherfeeselection);

                            string tutionfeeselection = string.Format(@"select isnull((select sum(month_fee) from tblfeemaster where Batch_Code='{1}'  and  Convert(varchar,created_on,103)='{0}'),0)	Tutionfee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dttutionfee = operation.GetTable4Command(tutionfeeselection);

                            string admissionfee = string.Format(@"select isnull((select sum(Addmission_Fee) from tbladmissionfeemaster where Batch_Code='{1}'   and Convert(varchar,created_on,103)='{0}'),0)Addmission_Fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dtadmissionfeee = operation.GetTable4Command(admissionfee);

                            string computerfee = string.Format(@"select isnull((select sum(computer_fee) from tblfeemaster where Batch_Code='{1}'  and Convert(varchar,created_on,103)='{0}'),0)computer_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                            DataTable dtcomputer = operation.GetTable4Command(computerfee);


                            decimal termfee = Convert.ToDecimal(dt.Rows[0][0]);
                            totaltermfee += termfee;

                            decimal bookfee = Convert.ToDecimal(dtbook.Rows[0][0]);
                            totalbookfee += bookfee;

                            decimal uniformfee = Convert.ToDecimal(dtuniform.Rows[0][0]);
                            totaluniformfee += uniformfee;

                            decimal otherfee = Convert.ToDecimal(dtcomputer.Rows[0][0]);
                            totalother += otherfee;

                            decimal tutionfee = Convert.ToDecimal(dttutionfee.Rows[0][0]);
                            totaltutionfee += tutionfee;

                            decimal admissionfeeexam = Convert.ToDecimal(dtadmissionfeee.Rows[0][0]);
                            totaladmissionfee += admissionfeeexam;


                            context.Response.Write("<tr>");
                            context.Response.Write("<td>" + dtadmission.Rows[z][0] + "</td>");
                            context.Response.Write("<td>" + dtadmissionfeee.Rows[0][0] + "</td>");
                            context.Response.Write("<td>" + dt.Rows[0][0] + "</td>");
                            context.Response.Write("<td>" + dttutionfee.Rows[0][0] + "</td>");
                            context.Response.Write("<td>" + dtuniform.Rows[0][0] + "</td>");
                            context.Response.Write("<td>" + dtbook.Rows[0][0] + "</td>");
                            context.Response.Write("<td>" + dtcomputer.Rows[0][0] + "</td>");
                            context.Response.Write("<td>" + batchcode + "</td>");
                            context.Response.Write("</tr>");
                        }


                    }
                }


            }
            if (batchcode != "" && batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select" && ClassID != "" && ClassID != "0" && ClassID.ToLower() != "select" && Division != "" && Division != "0" && Division != "null" && Division.ToLower() != "select")
            { }
            else
            {
                context.Response.Write("<tr>");
                context.Response.Write("<td>TOTAL</td>");
                context.Response.Write("<td>" + totaladmissionfee + "</td>");
                context.Response.Write("<td>" + totaltermfee + "</td>");
                context.Response.Write("<td>" + totaltutionfee + "</td>");
                context.Response.Write("<td>" + totaluniformfee + "</td>");
                context.Response.Write("<td>" + totalbookfee + "</td>");
                context.Response.Write("<td>" + totalother + "</td>");

                context.Response.Write("</tr>");

                context.Response.Write("</table>");

                decimal tot = totaladmissionfee + totaltermfee + totaltutionfee + totaluniformfee + totalbookfee + totalother;

                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:14.0pt;width:80%; font-family:Calibri; background:white; margin:0px auto;'><br/>");
                context.Response.Write("<tr>");
                context.Response.Write("<td colspan='7'>GRAND TOTAL</td>");
                context.Response.Write("<td>" + tot + "</td>");

                context.Response.Write("</tr>");

                context.Response.Write("</table>");
            }

            context.Response.Flush();
            context.Response.End();


        }
        catch (Exception ex)
        {

        }
    }

  


    public void NormalExcelFileComputerMonthly(string batchcode, string filename, string month, string Division, string ClassID, Int32 MinusColumn)
    {
        // Request.QueryString["Name"] = "0";
        try
        {
            decimal totaltermfee = 0, totalbookfee = 0, totaluniformfee = 0, totalother = 0, totaltutionfee = 0, totaladmissionfee = 0, totaldance = 0;
            string condition1 = "";
            string condition = "";
            if (batchcode != "" && batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select")
            {
                condition1 += "and  Batch_Code='" + batchcode + "'";
                condition += "and  Batch_Code='" + batchcode + "'";
            }
            if (ClassID != "" && ClassID != "0" && ClassID.ToLower() != "select")
            {
                //condition1 += "and a.class_name='" + ClassID + "'";
                //condition += "and a.class_id='" + ClassID + "'";
                condition1 += "and class_name='" + ClassID + "'";
                condition += "and class_id='" + ClassID + "'";
            }
            if (Division != "" && Division != "0" && Division != "null" && Division.ToLower() != "select")
            {
                //condition1 += "and lower(a.division)='" + Division + "'";
                //condition += "and lower(a.division)='" + Division + "'";
                condition1 += "and lower(division)='" + Division + "'";
                condition += "and lower(division)='" + Division + "'";
            }
            string date = (string)HttpContext.Current.Session["date"];


            HttpContext context = HttpContext.Current;
            context.Response.Clear();
            context.Response.ClearContent();
            context.Response.ClearHeaders();
            context.Response.Buffer = true;
            context.Response.ContentType = "application/vnd.ms-excel";
            context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            //context.Response.AddHeader("content-disposition", "attachment;filename=Report_" + DateTime.Now + ".xls");
            context.Response.AddHeader("content-disposition", "attachment;filename=MonthlyCollectionReport.xls");

            context.Response.ContentEncoding = Encoding.UTF8;
            context.Response.Charset = "";
            context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
            context.Response.Write("<BR><BR><BR>");
            StringBuilder sb = new StringBuilder();
            OperationClass operation = new OperationClass();
            string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            string Acadmicyear = operation.ExecuteScalar4Command("select (acadmicyear) from tblcompanymaster where Isselected=1");
            var str = Address.Split(','); string a = "", b = "";
            for (int ie = 0; ie < str.Length; ie++)
            {
                if (ie > 2)
                    b = b + " " + str[ie];
                else if (ie < 3)
                    a = a + " " + str[ie];
            }

            string selectstatement = string.Format(@"select distinct Convert(varchar,created_on,103),Batch_Code,class_id, division from tblfeemaster where datepart(MM,created_on)='{0}'  and computer_fee is not null and computer_fee !=0 and Batch_Code='{1}' {3}", month, batchcode, condition1, condition);


            DataTable dtadmission = operation.GetTable4Command(selectstatement);
            if (Convert.ToString(dtadmission.Rows[0]["Batch_Code"]) == "PRE-PRIMARY")
            {
                context.Response.Write("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;'>");
                context.Response.Write("<Tr><Td align='right' rowspan='3' style='margin:0px;'></td>");
                //sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
                context.Response.Write(@"<Td style='text-align:center;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;&emsp;&emsp;</font><br/>
                  <font style='font-size:14.0pt;text-align:center; font-family:cooper black; marin:0px;color:blue'>&emsp;OUR LADY OF HEALTH CHURCH,VERSOVA</font></Td>");
                // sb.Append("<tr><Td style='word-wrap: break-word; font-size:15.0pt; margin-top:0px; text-align:center;'>&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
                //   sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td></Tr>");
                context.Response.Write("</td></tr></Table>");
            }
            else
            {
                context.Response.Write("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri; width:100%;background:white;'>");
                context.Response.Write("<Tr><Td align='center' rowspan='3' style='margin:0px;'>");
                // sb.Append("<img style='width:85px; margin:0px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                //sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
                context.Response.Write("<div align='center'  style=' color:blue;width:100%; font-family:algerian;font-size:17px;font-weight:bold;'>" + SchoolName.ToUpper() + "</div>");
                context.Response.Write("<div align='center'  style='color:red;width:100%;font-family:Calibri;font-size:13px;font-weight:bold;'>" + Address.ToUpper() + "</div>");
                // context.Response.Write("<div align='center'  style='width:100%;font-family:Arial;font-size:14px;font-weight:bold;'>" + Convert.ToString(Request.QueryString["Heading"]) + " :- " + date + "</div>");
                context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:15px;font-weight:bold;'> Academic Year:-" + Acadmicyear + "</div>");
                context.Response.Write("</td></tr></Table>");
            }

            context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; align='center' font-family:Calibri; background:white;'> ");
            context.Response.Write("<tr><td align='center' colspan='2'><b>Collection Details</b></td></tr>");

            context.Response.Write("<tr>");

            context.Response.Write("<td style= text-align:center;>Date</td>");
            context.Response.Write("<td>Computer Fee</td>");
           
            context.Response.Write("</tr>");

            if (dtadmission.Rows.Count > 0)
            {
                for (int z = 0; z < dtadmission.Rows.Count; z++)
                {

                    string computerfee = string.Format(@"select isnull((select sum(computer_fee) from tblfeemaster   where Batch_Code='{1}' and Class_ID='{2}' and Division='{3}' and Convert(varchar,created_on,103)='{0}'),0)computer_fee", dtadmission.Rows[z][0], batchcode, ClassID, Division);
                    DataTable dtcomputer = operation.GetTable4Command(computerfee);

                    DataTable dtstr = new DataTable();


                    dtstr.AcceptChanges();


                    HttpContext.Current.Session["dt"] = dtcomputer;


                    decimal dance = Convert.ToDecimal(dtcomputer.Rows[0][0]);
                    totaldance += dance;


                    context.Response.Write("<tr>");
                    context.Response.Write("<td style= text-align:center;>" + dtadmission.Rows[z][0] + "</td>");
                    context.Response.Write("<td>" + dtcomputer.Rows[0][0] + "</td>");
                  
                    context.Response.Write("</tr>");
                }
            }

            context.Response.Write("<tr>");
            context.Response.Write("<td style= text-align:center;>TOTAL</td>");
            context.Response.Write("<td>" + totaldance + "</td>");
           

            context.Response.Write("</tr>");

            context.Response.Write("</table>");
            context.Response.Write("</font>");
            context.Response.Write("<BR><BR>");

            context.Response.Flush();
            context.Response.End();


        }
        catch (Exception ex)
        {

        }
    }


    private void Cancellation(string MinusColumn)
    {
        try
        {
            string dtt = (string)HttpContext.Current.Session["date"];
            DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            if (dt.Rows.Count > 0)
            {
                HttpContext context = HttpContext.Current;
                context.Response.Clear();
                context.Response.ClearContent();
                context.Response.ClearHeaders();
                context.Response.Buffer = true;
                context.Response.ContentType = "application/vnd.ms-excel";
                context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                context.Response.AddHeader("content-disposition", "attachment;filename=Report_" + dtt + ".xls");
                context.Response.ContentEncoding = Encoding.UTF8;
                context.Response.Charset = "";
                context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
                context.Response.Write("<BR><BR><BR>");
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                context.Response.Write("<div align='center'  style='color:blue;width:100%;font-weight:bold;  font-family:algerian;'><font size='14.0pt'>" + SchoolName.ToUpper() + "</font></div>");
                context.Response.Write("<div align='center'  style='color:red;width:100%;font-weight:bold'><font size='12.0pt'>" + Convert.ToString(Request.QueryString["Heading"]) + " - " + dtt + "</font></div>");
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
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
                    context.Response.Write("</TR>");
                    foreach (DataRow row in dt.Rows)
                    {
                        context.Response.Write("<TR>");
                        for (int i = 0; i < ColumnNo; i++)
                        {
                            if (row[i] == "9")
                            {
                                context.Response.Write("<Td colspan='10'  style='width:50px;'>");
                                context.Response.Write(row[i].ToString());
                                context.Response.Write("</Td>");
                            }
                            else
                            {
                                context.Response.Write("<Td>");
                                context.Response.Write(row[i].ToString());
                                context.Response.Write("</Td>");
                            }
                        }
                        context.Response.Write("</TR>");
                    }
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

}

