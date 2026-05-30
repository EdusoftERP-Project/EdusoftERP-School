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
using System.Text;
using System.IO;

public partial class Reports_CurrencyDetailsReport : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserName"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
        if(Session["Acadmicyear"]==null)
        {
            Response.Redirect("~/Master/ComponyMaster.aspx",false);
            return;
        }
        if (Session["Sname"] == null)
        {
            Response.Redirect("~/Master/OrganisationMaster.aspx", false);
            return;
        }
         if (Request.QueryString["Name"] == "Currency Details Report")
            NormalExcelFileCurrencyDetails("0");
        if (Request.QueryString["Name"] == "Currency Details Report For ALL Batches")
            NormalExcelFileCurrencyDetails("0");
    }

    [WebMethod]
    public static List<BusinessEntities> GetCurrencyDetails(string startdate, string enddate, string batchcode, string ClassID, string Division)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condtion = "", condtion1 = "";
            DateTime datestart = new DateTime();
            DataTable data = new DataTable();
            DateTime dateend = new DateTime();
            string date2 = startdate + "-" + enddate;
            HttpContext.Current.Session["date"] = date2;

            //if (startdate != "" && enddate == "")
            //{
            //    datestart = DateTime.ParseExact(startdate, "dd/mm/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //    startdate = datestart.ToString("mm/dd/yyyy");
            //    condtion = condtion + " and DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')=0";
            //}
            //if(startdate!="" && enddate!="")
            //{
            //    datestart = DateTime.ParseExact(startdate, "dd/mm/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //    startdate = datestart.ToString("mm/dd/yyyy");

            //    dateend = DateTime.ParseExact(enddate, "dd/mm/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //    enddate = dateend.ToString("mm/dd/yyyy");

            //    condtion1 = condtion1 + " and DATEDIFF(d,convert(varchar,a.admission_date,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.admission_date,101),'" + enddate + "')>=0";
            //    condtion = condtion + " and DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101),'"+enddate+"')>=0";
            //}
            
            if (batchcode != "" && batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select")
            {
                condtion1 += " and a.Batch_Code='" + batchcode + "'";
                condtion += "and a.batch_Code='" + batchcode + "'";
            }
            if (ClassID != "" && ClassID != "0" && ClassID.ToLower() != "select")
            {
                condtion1 += " and a.class_name='" + ClassID + "'";
                condtion += " and a.Class_ID='" + ClassID + "'";
            }
            if (Division != "" && Division != "0" && Division != "null" && Division.ToLower() != "select")
            {
                condtion1 += "and lower(a.division)='" + Division + "'";
                condtion += "and lower(a.division)='" + Division + "'";
            }           
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
            string selectstatement = string.Format(@"select distinct
receipt_no 'Receipt No' ,gr_number 'GR No' , applicant_type 'Student Code',
name+' '+father_name+' '+surname as 'Name',
a.Batch_Code,d.class_name+'/'+a.division 'Standard', a.roll_number 'Roll No',
(isnull(fee_paid,0)+ISNULL(charityfee,0)) 'Amount',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date','ADMISSION' 'Fee Type',
a.Acadmic_Year,'SCHOOl' INSTITUTE,
case when Cheque_DD_No!='0' then 'Cheque' when Cheque_DD_No='0' then 'cash' end 'payment',
case when Currency!='' then Currency  collate database_default end 'Currency Details'
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where Currency!='' and a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year 
and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and a.batch_code in ({3}) 
and Currency!='0' and fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division {2}
union all
select distinct a.receipt_no 'Receipt No',a.GR_Number 'GR No',convert(varchar,applicant_no) 'Student Code',
b.surname+' '+b.name+' '+b.father_name as 'Name',
a.Batch_Code,e.class_name+'/'+a.Division 'Standard', a.roll_number 'Roll No',
receipt_amount 'Amount' ,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date', 
case when Fee_Type=5 then 'UNIFORM'  when Fee_Type=3 then 'COMPUTER' when Fee_Type=6 then 'BOOK' when Fee_Type=7 then 'ADDITIONAL' 
when Fee_Type=8 then 'Transfer' when Fee_Type=9 then 'FEE'  when Fee_Type=10 then 'DANCE' when Fee_Type=11 then 'BUS' when Fee_Type=14 then 'OTHER' 
when Fee_Type=16 then 'LIBRARY FINE' END	 'Fee Type',
a.Acadmic_Year,'SCHOOL' INSTITUTE, 
case when a.Cheque_DD_No!='0' then 'Cheque' when a.Cheque_DD_No='0' then 'Cash' end 'payment' ,
a.currency collate database_default as 'Currency Details' 
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e, tbladmissionfeemaster f
where a.currency!='' and a.applicant_no = b.Student_Code and a.Roll_Number=f.Roll_Number and a.Division=f.Division and a.Class_ID=f.Class_name and isnull(Receipt_Amount,0)!=0 and isnull(a.isbounced,0)!=1 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year 
and a.currency!='0' and a.Class_ID=e.Class_Name and a.Acadmic_Year={1} and a.batch_code in ({3}) {0} order by receipt_no  asc", 
condtion, Convert.ToInt32(HttpContext.Current.Session["Year"]), condtion1,BatchCodeList);
            
            decimal cash = 0, cheque = 0;

            DataTable dtadmission = operation.GetTable4Command(selectstatement);
            if (dtadmission.Rows.Count > 0)
            {
                data = dtadmission.DefaultView.ToTable(true, "Date", "Name", "Standard", "Roll No", "Receipt No", "Fee Type", "Amount", "Currency Details", "Student Code", "payment");
                
                HttpContext.Current.Session["dt"] = null;
                HttpContext.Current.Session["dt"] = data;

                decimal totalAmount = 0;
                BusinessEntities bussiness = null;

                foreach (DataRow row in dtadmission.Rows)
                {
                    bussiness = new BusinessEntities();

                    DateTime dt = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "mm/dd/yyyy", CultureInfo.InvariantCulture);

                    string s = dt.ToString("dd/mm/yyyy", CultureInfo.InvariantCulture);

                    bussiness.Date = s;
                    bussiness.Acadmicyear = Convert.ToString(row["year"]).ToUpper();
                    bussiness.RollNumber = Convert.ToInt32(row["Roll No"]);
                    bussiness.ReceiptNo = Convert.ToInt16(row["receipt no"]);
                    bussiness.strClass = Convert.ToString(row["Standard"]);
                    bussiness.BatchCode = Convert.ToString(row["Batch_Code"]);
                    bussiness.GRNumber = Convert.ToString(row["Gr No"]).ToUpper();
                    bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    totalAmount += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
                    bussiness.StudentCode = Convert.ToString(row["student code"]).ToUpper();
                    bussiness.Remarks = Convert.ToString(row["fee type"]);
                    bussiness.institute = Convert.ToString(row["INSTITUTE"]);
                    string admin_type;
                    if (Convert.ToString(row["fee type"]) == "Admission")
                    {
                        if (Convert.ToInt32(row["isrenewed"]) == 0)
                        {
                            admin_type = "New";
                        }
                        else
                        {
                            admin_type = "ReNew";
                        }
                    }
                    else
                    {
                        admin_type = "-";
                    }
                    if (Convert.ToString(row["payment"]).ToLower() == "cash")
                        cash += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    else if (Convert.ToString(row["payment"]).ToLower() == "cheque")
                        cheque += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);

                    bussiness.NewAmount = cash;
                    bussiness.NEWAmount = cheque;

                    bussiness.Destination = admin_type;
                    bussiness.TotalFee = totalAmount;
                    bussiness.Source = Convert.ToString(row["payment"]);
                    bussiness.Currency = Convert.ToString(row["Currency Details"]);
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception b)
        {
            return null;
        }
        return ilist;
    }
    [WebMethod]
    public static void ViewFile()
    {
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt"];
            DataTable dtnew = (DataTable)HttpContext.Current.Session["Cancel"];

            //operation.createhtmlCurrencyDetails(dtadmission, "CurrencyDetailsReport", "Currency Details Report", 0);
        }
        catch (Exception)
        {
            throw;
        }

    }
    [WebMethod]
    public static void ViewFile1(string startdate, string enddate)
    {
        DateTime datestart = new DateTime();
        DateTime dateend = new DateTime();
        Reports_CurrencyDetailsReport dr = new Reports_CurrencyDetailsReport();
        try
        {
            // if (startdate != "" && enddate == "")
            //{

            //    datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //    startdate = datestart.ToString("MM/dd/yyyy");

               
            //}
            // if (startdate != "" && enddate != "")
            // {

            //     datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //     startdate = datestart.ToString("MM/dd/yyyy");


            //     dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //     enddate = dateend.ToString("MM/dd/yyyy");
            // }
            OperationClass operation = new OperationClass();
            DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt"];
            //DataTable dtadmission2 = (DataTable)HttpContext.Current.Session["dt2"];
            //DataTable dtadmission3 = (DataTable)HttpContext.Current.Session["dt3"];
            //DataTable dtadmission4 = (DataTable)HttpContext.Current.Session["dt4"];


            dr.createhtmlCurrencyDetails(dtadmission, "CurrencyDetailsReport", "Currency Details Report", 0);
        }
        catch (Exception)
        {
            throw;
        }

    }


    public void createhtmlCurrencyDetails(DataTable dt, string FileName, string HearderName, Int32 MinusColumn)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            string date = (string)HttpContext.Current.Session["date"];
            decimal Cash1 = 0, Cheque1 = 0;
            string strg = "";
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            decimal Total2 = 0;
            // int count = 1;
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;'> <TR>");
            OperationClass operation = new OperationClass();
            string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            string Acadmicyear = operation.ExecuteScalar4Command("select (acadmicyear) from tblcompanymaster where Isselected=1");
            sb.Append("<td>");
            sb.Append("<div align='center' style='width:900px; font-size:21px; font-weight:bold; color:blue; font-family:algerian;'>" + SchoolName + "</div>");
            sb.Append("<div align='center' style='width:900px; font-size:15px; font-weight:bold; font-family:calibri;'>" + Address + "</div>");
            sb.Append("<div align='center' style='width:900px;font-weight:bold; color:red; font-family:calibri;'><font size='3px'>" + HearderName +"</font></div></td></tr><br/><br/>");

            if (dt != null)
            {
                Int32 columncount = dt.Columns.Count - MinusColumn;
                sb.Append("<Table border='1'  borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'> <TR>");
                if (dt.Rows.Count <= 65536)
                {
                    int count = 1;
                    // sb.Append("<TD colspan='" + (dt.Columns.Count + 1) + "'>");
                    //sb.Append("</td></TR><tr><td colspan='10'  align='center'>" + dt.Rows[0]["Batch_code"] + "</td></tr><TR>");
                    
                    sb.Append("<td align='center' ><B>Sr.No.</B></td>");
                    sb.Append("<td align='center' ><B>Date</B></td>");
                    sb.Append("<td align='center' ><B>Student Name</B></td>");
                    sb.Append("<td align='center' ><B>Standard/Div</B></td>");
                    sb.Append("<td align='center' ><B>Roll No</B></td>");
                    sb.Append("<td align='center' ><B>Receipt No</B></td>");
                    sb.Append("<td align='center' ><B>Fee Type</B></td>");
                    sb.Append("<td align='center' ><B>Amount</B></td>");
                    sb.Append("<td align='center' ><B>Currency Details</B></td>");

                    //for (Int32 z = 0; z < columncount; z++)
                    //{
                    //    sb.Append("<Td align='center' style='font-weight:bold;'>");
                    //    sb.Append("<B>");
                    //    sb.Append(dt.Columns[z].ColumnName);
                    //    sb.Append("</B>");
                    //    sb.Append("</Td>");
                    //}
                    sb.Append("</TR>");

                    // Get DataTable Column's Row 
                    foreach (DataRow row in dt.Rows)
                    {
                        //Write in new row 
                        sb.Append("<TR>");
                        sb.Append("<td>" + count + "</td>");
                        for (int i = 0; i <= columncount - 3; i++)
                        {
                            if (i == 6)
                            {
                                sb.Append("<Td align='right'>");
                                Total2 += Convert.ToDecimal(row[i]);
                            }
                            else
                                sb.Append("<Td align='left'>");
                            if (i == 0)
                            {
                                DateTime dtime = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                                strg = dtime.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                            }
                            if (Convert.ToString(row[9]).ToLower() == "cash" && i == 9)
                                Cash1 += Convert.ToDecimal(Convert.ToString(row[6]) == "" ? "0.00" : row[6]);
                            else if (Convert.ToString(row[9]).ToLower() == "cheque" && i == 9)
                                Cheque1 += Convert.ToDecimal(Convert.ToString(row[6]) == "" ? "0.00" : row[6]);
                            if (i == 0)
                            {
                                sb.Append(strg);
                            }
                            else
                                sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                            sb.Append("</Td>");

                        }
                        sb.Append("</TR>");
                        count++;
                    }
                    sb.Append("<TR>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='7'>Total</Td>");
                    sb.Append("<Td style='text-align:right;font-weight:bold;' >" + Total2 + "</Td>");
                    sb.Append("<Td style='text-align:center;font-weight:bold;' ></Td>");
                    sb.Append("</TR>");
                }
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

    private void NormalExcelFileCurrencyDetails(string MinusColumn)
    {
        try
        {
            DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            DataTable dta = (DataTable)HttpContext.Current.Session["Cancel"];
            decimal Cash1 = 0, Cheque1 = 0;
            string date = (string)HttpContext.Current.Session["date"];
            string strg = "";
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
                context.Response.Write("<div align='center'  style='width:100%;font-family:Arial;font-size:14px;color:red;font-weight:bold;'>" + Convert.ToString(Request.QueryString["Heading"])  + "</div>");
                //context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:15px;font-weight:bold;'>Academic Year:-" + Acadmicyear + "</div>");
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' class='data-table' style='font-size:10.0pt; font-family:Calibri; background:white;'> ");
                //context.Response.Write("<tr><td align='center' colspan='9'><b>Currency Details Report</b></td></tr>");
                context.Response.Write("<TR>");

                decimal Total = 0, CancelTotal = 0, Cash = 0, Cheque = 0;
                int count = 1;
                if (dt.Rows.Count <= 65536)
                {
                    int ColumnNo = dt.Columns.Count;
                    if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                        ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);

                    context.Response.Write("<Td align='center'><B>Sr No</B></Td>");
                    context.Response.Write("<Td align='center'><B>Date</B></Td>");
                    context.Response.Write("<Td align='center'><B>Student Name</B></Td>");
                    context.Response.Write("<Td align='center'><B>Standard/Div</B></Td>");
                    context.Response.Write("<Td align='center'><B>Roll No</B></Td>");
                    context.Response.Write("<Td align='center'><B>Receipt No</B></Td>");
                    context.Response.Write("<Td align='center'><B>Fee Type</B></Td>");
                    context.Response.Write("<Td align='center'><B>Amount</B></Td>");
                    context.Response.Write("<Td align='center'><B>Currency Details</B></Td>");

                    //for (int i = 0; i < ColumnNo; i++)
                    //{
                    //    context.Response.Write("<Td align='center'>");
                    //    context.Response.Write("<B>");
                    //    context.Response.Write(dt.Columns[i].ColumnName.ToUpper());
                    //    context.Response.Write("</B>");
                    //    context.Response.Write("</Td>");
                    //}
                    context.Response.Write("</TR>");
                    foreach (DataRow row in dt.Rows)
                    {
                        context.Response.Write("<TR>");
                        context.Response.Write("<td>" + count + "</td>");
                        for (int i = 0; i < ColumnNo-2; i++)
                        {
                            if (i == 6)
                            {
                                context.Response.Write("<Td style='text-align:right;'>");
                                Total += Convert.ToDecimal(row[i]);
                            }
                            else
                                context.Response.Write("<Td style='text-align:left;'>");

                            if (i == 0)
                            {
                                DateTime dtime = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                                strg = dtime.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                            }


                            if (Convert.ToString(row[9]).ToLower() == "cash" && i == 9)
                                Cash += Convert.ToDecimal(Convert.ToString(row[6]) == "" ? "0.00" : row[6]);
                            else if (Convert.ToString(row[9]).ToLower() == "cheque" && i == 9)
                                Cheque += Convert.ToDecimal(Convert.ToString(row[6]) == "" ? "0.00" : row[6]);
                            if (i == 0)
                            {
                                context.Response.Write(strg);
                            }
                            else
                            context.Response.Write(row[i].ToString());
                            context.Response.Write("</Td>");
                        }
                        context.Response.Write("</TR>");
                        count++;
                    }
                    context.Response.Write("<TR>");
                    context.Response.Write("<Td style='text-align:center;font-weight:bold;' colspan='7'>Total</Td>");
                    context.Response.Write("<Td style='text-align:right;font-weight:bold;' >" + Total + "</Td>");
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


  }