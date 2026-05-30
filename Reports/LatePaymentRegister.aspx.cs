using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Collections.Generic;
using System.Web.Services;
using System.Globalization;
using System.IO;
using System.Text;
using System.Data;


public partial class Document_LatePaymentRegister : System.Web.UI.Page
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


        if (Request.QueryString["Name"] == "Late Payment Register")
            normalexcelfileSummaryReport("Late Payment Register", "Late Payment Register");

    }


    private void normalexcelfileSummaryReport(string FileName, string HearderName)
    {
        try
        {
            string moti = "Late Fee Report";
            // DataTable dt = new System.Data.DataTable();
            // DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            DataTable dt = (DataTable)HttpContext.Current.Session["dt"];

            decimal Total = 0, Paid = 0, Discount = 0, Balance = 0, latefee = 0;
            decimal b = 0, g = 0, t = 0, ts = 0;
            if (dt.Rows.Count > 0)
            {
                HttpContext context = HttpContext.Current;
                context.Response.Clear();
                context.Response.ClearContent();
                context.Response.ClearHeaders();
                context.Response.Buffer = true;
                context.Response.ContentType = "application/vnd.ms-excel";
                context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                context.Response.AddHeader("content-disposition", "attachment;filename=LateFeeReport_" + DateTime.Now + ".xls");
                context.Response.ContentEncoding = Encoding.UTF8;
                context.Response.Charset = "";
                context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
                context.Response.Write("<BR><BR><BR>");
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                context.Response.Write("<div align='center'  style='width:100%;font-weight:bold;  font-family:algerian;'><font size='14.0pt'>" + SchoolName.ToUpper() + "</font></div>");

                //context.Response.Write("<div align='center'  style='width:100%;font-weight:bold'><font size='12.0pt'>TOTAL LATE FEES for " + Convert.ToString(dt.Rows[0]["standard"]) + " - " + DateTime.Today.ToString("dd/MM/yyyy") + "</font></div>");
                context.Response.Write("<div align='center'  style='width:100%;font-weight:bold'><font size='12.0pt'> " + moti + " - " + DateTime.Today.ToString("dd/MM/yyyy") + "</font></div>");
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
                if (dt.Rows.Count <= 65536)
                {
                    int ColumnNo = dt.Columns.Count;
                  
                    context.Response.Write("<td><b>Sr.No</b></td>");
                    context.Response.Write("<td><b>Date</b></td>");
                    context.Response.Write("<td><b>Student Code</b></td>");
                    context.Response.Write("<td><b>Student Name</b></td>");

                    context.Response.Write("<td><b> Standard/Div</b></td>");
                    context.Response.Write("<td><b>Roll No</b></td>");
                    context.Response.Write("<td><b>Late Fees Paid</b></td>");
                 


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
                        context.Response.Write("<Td align='left' style='width:5%;'>" + count + "</Td>");
                        context.Response.Write("<Td align='left' style='width:10%;'>" + dt.Rows[j]["Date"] + "</Td>");
                        context.Response.Write("<Td align='left' style='width:10%;'>" + dt.Rows[j]["Student Code"] + "</Td>");
                        if (Convert.ToString(dt.Rows[j]["iscancelled"]).ToLower() == "true")
                        {
                            context.Response.Write("<Td align='left' style='width:40%;'>" + dt.Rows[j]["Student Name"] + " (Cancelled)</Td>");
                        }
                        else
                        {
                            context.Response.Write("<Td align='left' style='width:40%;'>" + dt.Rows[j]["Student Name"] + "</Td>");
                        }
                        context.Response.Write("<Td align='left' style='width:15%;'>" + dt.Rows[j]["Standard"] + "</Td>");
                        context.Response.Write("<Td align='left' style='width:10%;'>" + dt.Rows[j]["Roll Number"] + "</Td>");
                        context.Response.Write("<Td align='right' style='width:10%;'>" + dt.Rows[j]["Latefees"] + "</Td>");
                        ts += Convert.ToDecimal(dt.Rows[j]["Latefees"]);
                        context.Response.Write("</TR>");
                        count++;
                    }
                }

                context.Response.Write("<TR>");
                context.Response.Write("<Td align='right' colspan='6'><b>Total</b></Td>");
                context.Response.Write("<Td><b>" + ts + "</b></Td>");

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
    public static List<BusinessEntities> GetFeeReceipt(string startdate, string enddate, string student, string batchcode, string ClassID, string Division)
    {
        OperationClass operation = new OperationClass();
        DataTable data = new DataTable();
        DataTable ddt1 = new DataTable();
        DataTable dtmain = new DataTable();
        DataView dvstudentwise = new DataView();
        decimal percent = 0, discountamount = 0;


        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            decimal discount = 0, balance = 0, paid = 0, total = 0;
            string condition = "", condition1 = "", student_fee = "";

            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();
            //if (startdate != "" && enddate == "")
            //{
            //    datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //    startdate = datestart.ToString("MM/dd/yyyy");
            //    condition = condition + " and  DATEDIFF(d,convert(varchar,e.created_on,101),'" + startdate + "')=0";
            //}
            //if (startdate != "" && enddate != "")
            //{
            //    datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //    startdate = datestart.ToString("MM/dd/yyyy");

            //    dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //    enddate = dateend.ToString("MM/dd/yyyy");

            //    condition1 = condition1 + " and  DATEDIFF(d,convert(varchar,a.admission_date,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.admission_date,101), '" + enddate + "')>=0";
            //    condition = condition + " and  DATEDIFF(d,convert(varchar,e.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,e.created_on,101), ' " + enddate + "')>=0";
            //}
            if (student != "" && student.ToLower() != "yyy")
            {
                condition1 += " and applicant_no=" + student.Trim();
                condition += " and  rtrim(ltrim(lower(applicant_type))) ='" + student.ToLower().Trim() + "'";
            }
            if (batchcode != "" && batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select")
            {
                condition += " and convert(varchar,a.batch_code)  in (select distinct BatchCode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                condition1 += " and convert(varchar,a.batch_code)  in (select distinct Batchcode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
            }
            if (ClassID != "" && ClassID != "0" && ClassID.ToLower() != "select")
            {
                condition += " and a.class_name='" + ClassID + "'";
                condition1 += " and a.class_name='" + ClassID + "'";
            }
            if (Division != "" && Division != "0" && Division != "null" && Division.ToLower() != "select")
            {
                condition += " and lower(a.division)='" + Division + "'";
                condition1 += " and lower(a.division)='" + Division + "'";
            }
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";

            string sqladmission = string.Format(@"select distinct convert(varchar,Applicant_type) as 'Student Code',a.Acadmic_Year,isnull(a.Roll_Number,0) as 'Roll Number',e.Created_on,
upper(a.Name+' '+a.Father_Name+' '+a.Surname) as 'Student Name',a.Batch_Code,a.GR_Number,isnull(a.latefees,0)+isnull(e.latefee,0) as Latefees,a.class_name 'STD',convert(varchar,e.created_on,103) Date,
isnull(a.IsCancelled,0) IsCancelled ,a.applicant_type code,b.total_fee 'Total',a.total_fee,a.isdiscount,
isnull(trustdiscount,0) 'TrustDiscount',isnull(discount_fee,0) 'discount',d.class_name+'-'+a.division 'Standard' 
from tbladmissionfeemaster a , tblbatchmaster b ,tblstudentmaster c,tblclassmaster d,tblfeemaster e
where a.applicant_type!='new' and Applicant_type=CONVERT(varchar,Student_Code) and (isnull(a.latefees,0)+isnull(e.latefee,0) ) !=0 and
 a.division=d.division  and a.acadmic_year=b.acadmic_year and 
d.class_name =b.batch_for and b.Acadmic_Year=d.Acadmic_year and a.Class_Name=d.Class_Name
and applicant_type!='NEW' and a.acadmic_year=  {0} and a.batch_code in ({2}) {1} and a.applicant_type=e.applicant_no
order by date", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition,BatchCodeList);

         
            DataTable dtadmission = operation.GetTable4Command(sqladmission);

            if (dtadmission.Rows.Count > 0)
            {
                dtmain.Columns.AddRange(new DataColumn[]
                    {
                    new DataColumn("SR NO"),         new DataColumn("Name"),
                    new DataColumn("STD"),       new DataColumn("RN"),    //3    
                    new DataColumn("TOTAL"),      new DataColumn("PAID"),//5
                    new DataColumn("DISCOUNT")  ,  new DataColumn("BALANCE"), //7
                    new DataColumn("DISCOUNTAMT")

                    });
                DataView dvfilter = new DataView(dtadmission);
                int counts = 1;
                DataTable dt = dvfilter.ToTable(true, "Student Code", "Batch_Code", "STD");
                foreach (DataRow rows in dt.Rows)
                {
                    if (Convert.ToString(batchcode).ToUpper() != "YYY" && Convert.ToString(ClassID) != "0")
                        dvstudentwise = new DataView(dtadmission, " code='" + Convert.ToString(rows["Student Code"]) + "' and Batch_Code='" + batchcode + "' and STD='" + ClassID + "' ", "Roll Number", DataViewRowState.OriginalRows);
                    else
                        dvstudentwise = new DataView(dtadmission, " code='" + Convert.ToString(rows["Student Code"]) + "' ", "Roll Number", DataViewRowState.OriginalRows);
                    DataRow row = dtmain.NewRow();
                    row[5] = "0"; row[6] = "0"; row[7] = "0"; row[8] = 0;

                    foreach (DataRow rr in dvstudentwise.ToTable().Rows)
                    {
                        string discountpercent = "0"; discountamount = 0;
                        row[0] = counts++; row[1] = rr["Student Name"];
                        row[2] = rr["Standard"]; row[3] = rr["Roll Number"]; row[4] = rr["Total"];

                        string totalpaid = operation.ExecuteScalar4Command(string.Format(@"select
(select (Fee_Paid - (isnull(uniform_fee,0)) + (isnull(book_fee,0)*ISNULL(noofbookset,0))) from tbladmissionfeemaster where applicant_type='{1}' and acadmic_year={0})
+
(select isnull(sum(receipt_amount),0)- isnull(sum(penalty_amount),0) from tblfeemaster   
where convert(varchar,applicant_no)={1} and acadmic_year={0} and fee_type=9 and isnull(isbounced,0)=0)",
                         Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(rr["code"])));

                        if (Convert.ToInt32(rr["TrustDiscount"]) == 2)
                        {
                            discountamount = (Convert.ToDecimal(rr["discount"]) / 100) * Convert.ToDecimal(rr["Total"]);
                            discountpercent = Convert.ToInt32(rr["discount"]).ToString() + "%";
                        }
                        else if (Convert.ToInt32(rr["TrustDiscount"]) == 1)
                            discountamount = Convert.ToDecimal(rr["discount"] == "" ? "0.00" : rr["discount"]);
                        else
                            discountamount = 0;

                        row[5] = totalpaid;


                        if (Convert.ToInt32(rr["isdiscount"]) == 1)
                        {
                            row[6] = "RTE";
                            row[7] = Convert.ToDecimal(rr["Total"]) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)) - Convert.ToDecimal(rr["Total"]);
                        }
                        else
                        {
                            if (Convert.ToInt32(rr["TrustDiscount"]) == 1)
                                row[6] = discountamount;
                            else
                                row[6] = discountpercent;
                            row[7] = decimal.Round(Convert.ToDecimal(rr["Total"]) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaid)), 2, MidpointRounding.AwayFromZero);
                        }
                        row[8] = decimal.Round(discountamount, 2, MidpointRounding.AwayFromZero);
                    }
                    dtmain.Rows.Add(row);
                }
            }
            if (dtadmission.Rows.Count > 0)
            {
                data = dtadmission.Clone();
                decimal totallate = 0;
                for (int i = 0; i < dtadmission.Rows.Count; i++)
                {
                    DataRow row = dtadmission.Rows[i];
                    BusinessEntities bussiness = new BusinessEntities();

                    if (Convert.ToInt32(row["TrustDiscount"]) != 1 && Convert.ToInt32(row["TrustDiscount"]) != 2)
                    {
                        discountamount = 0;
                    }



                    bussiness.StudentCode = Convert.ToString(row["Student Code"]);
                    bussiness.RollNumber = Convert.ToInt32(row["Roll Number"]);
                    bussiness.Name = Convert.ToString(row["Student Name"]).ToUpper();
                    bussiness.BatchCode = Convert.ToString(row["Batch_Code"]);
                    bussiness.strClass = Convert.ToString(row["STD"]);
                    bussiness.RollNumber1 = Convert.ToInt32(row["TrustDiscount"]);
                    bussiness.strClass1 = Convert.ToString(row["Standard"]);
                    bussiness.TotalFee = Convert.ToDecimal(row["Total"]);
                    bussiness.LateFee= Convert.ToDecimal(row["latefees"]);
                    bussiness.Date = Convert.ToString(row["date"]);
                    totallate += Convert.ToDecimal(row["Latefees"]);
                    bussiness.GrandTotalFee = totallate;
                    bussiness.BranchName = Convert.ToString(row["IsCancelled"]);


                    if (Convert.ToInt32(row["isdiscount"]) == 1)
                    total += Convert.ToDecimal(Convert.ToDecimal(row["Total"] == "" ? "0.00" : row["Total"]) - Convert.ToDecimal(bussiness.TotalFee));
                    else
                        total += Convert.ToDecimal(Convert.ToDecimal(row["Total"] == "" ? "0.00" : row["Total"]));
                    bussiness.GrandTotal = total;

                    string totalpaid = operation.ExecuteScalar4Command(string.Format(@"select
(select (Fee_Paid - (isnull(uniform_fee,0)) + (isnull(book_fee,0)*ISNULL(noofbookset,0))) from tbladmissionfeemaster where applicant_type='{1}' and acadmic_year={0})
+
(select isnull(sum(receipt_amount),0)-isnull(sum(penalty_amount),0) from tblfeemaster where convert(varchar,applicant_no)={1} and acadmic_year={0} and fee_type=9 and isnull(isbounced,0)=0)",
                          Convert.ToInt32(HttpContext.Current.Session["year"]), bussiness.StudentCode));

                    bussiness.PaidFee = Convert.ToDecimal(totalpaid == "" ? "0" : totalpaid);
                    paid += Convert.ToDecimal(Convert.ToString(totalpaid == "" ? "0" : totalpaid));
                    bussiness.GrandPaid = paid;

                    bussiness.num = Convert.ToInt32(row["isdiscount"]);

                    if (Convert.ToInt32(row["TrustDiscount"]) == 2)
                    {
                        discountamount = (Convert.ToDecimal(row["discount"]) / 100) * Convert.ToDecimal(row["Total"]);
                    }
                    else if (Convert.ToInt32(row["TrustDiscount"]) == 1)
                    {
                        discountamount = Convert.ToDecimal(row["discount"] == "" ? "0.00" : row["discount"]);
                    }

                    bussiness.DiscountFee = Convert.ToDecimal(row["discount"]);

                    if (Convert.ToInt32(row["TrustDiscount"]) == 2)
                        discount += Convert.ToDecimal(discountamount);
                    else if (Convert.ToInt32(row["TrustDiscount"]) == 1)
                        discount += Convert.ToDecimal(Convert.ToString(row["discount"] == "" ? "0.00" : row["discount"]));
                    bussiness.GrandDiscount = discount;


                    bussiness.balanceamount = Convert.ToDecimal(bussiness.TotalFee) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(bussiness.PaidFee));
                    if (Convert.ToInt32(row["isdiscount"]) == 1)
                        balance += Convert.ToDecimal(Convert.ToDecimal(bussiness.balanceamount) - Convert.ToDecimal(bussiness.TotalFee));
                    else
                        balance += Convert.ToDecimal(bussiness.balanceamount);

                    bussiness.GrandBalance = balance;

                    bussiness.Date = Convert.ToString(row["Date"]);
                    ilist.Add(bussiness);

                }
            }
            //HttpContext.Current.Session["dt"] = ddt1;
            //DataTable dta = dtadmission.DefaultView.ToTable(true, "Code", "Name", "Roll_Number" , "Batch_Code", "Std1", "latefees");
            DataTable dta = dtadmission.DefaultView.ToTable(true, "Date", "Student Code", "Student Name", "Standard", "Roll Number", "Latefees", "IsCancelled");
    
            HttpContext.Current.Session["dt"] = dta;
            HttpContext.Current.Session["Reportid"] = "4";
        }
        catch (Exception o)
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
   //         DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt"];
           DataTable dta = (DataTable)HttpContext.Current.Session["dt"];

           createhtmlLateFeechartReg(dta, "LateFeeReport", "Late  Fee Report", 0);
        }
        catch (Exception m)
        {
            throw;
        }
    }
    public static string createhtmlLateFeechartReg(DataTable dta, string FileName, string HeaderName, Int32 MinusColumn)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            decimal Tuitionfee = 0, Computerfee = 0;
            decimal total=0;
             Int32 columncount = dta.Columns.Count - MinusColumn;
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white;'> <TR>");
            if (dta.Rows.Count <= 65536)
            {
                sb.Append("<TD colspan='7'>");
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                sb.Append("<div align='center' style='color:blue;width:1000px;'><font size='4px'>" + SchoolName + "</font></div>");
                sb.Append("<div align='center' style='color:red;width:1000px;'><font size='3px'>" + HeaderName + "-" + DateTime.Today.ToString("MM/dd/yyyy") + "</font></div>");

                sb.Append("</td></TR><TR>");
                sb.Append("<Td align='left' style='width:5%;'><B>Sr No</B></Td>");
                sb.Append("<Td align='left' style='width:10%;'><B>Date</B></Td>");
                sb.Append("<Td align='left' style='width:10%;'><B>Student Code</B></Td>");
                sb.Append("<Td align='left' style='width:40%;'><B>Student Name</B></Td>");
                sb.Append("<Td align='left' style='width:15%;'><B>Standard/Div</B></Td>");
                sb.Append("<Td align='left' style='width:10%;'><B>Roll No</B></Td>");
                sb.Append("<Td align='right' style='width:10%;'><B>Late Fees Paid</B></Td>");

                sb.Append("</TR>");
                //Get DataTable Column's Row 
                int count = 1;
                for (int i = 0; i < dta.Rows.Count; i++)
                {
                    if (Convert.ToString(dta.Rows[i]["iscancelled"]).ToLower() == "true")
                    {
                        sb.Append("<TR style='color:red;'>");
                    }
                    else
                    {
                        sb.Append("<TR>");
                    }
                    sb.Append("<Td align='left' style='width:5%;'>" + count + "</Td>");
                    sb.Append("<Td align='left' style='width:10%;'>" + dta.Rows[i]["Date"] + "</Td>");
                    sb.Append("<Td align='left' style='width:10%;'>" + dta.Rows[i]["Student Code"] + "</Td>");
                    if (Convert.ToString(dta.Rows[i]["iscancelled"]).ToLower() == "true")
                    {
                        sb.Append("<Td align='left' style='width:40%;'>" + dta.Rows[i]["Student Name"] + " (Cancelled)</Td>");
                    }
                    else
                    {
                        sb.Append("<Td align='left' style='width:40%;'>" + dta.Rows[i]["Student Name"] + "</Td>");
                    }
                    sb.Append("<Td align='left' style='width:15%;'>" + dta.Rows[i]["Standard"] + "</Td>");
                    sb.Append("<Td align='left' style='width:10%;'>" + dta.Rows[i]["Roll Number"] + "</Td>");
                    sb.Append("<Td align='right' style='width:10%;'>" + dta.Rows[i]["Latefees"] + "</Td>");
                    total += Convert.ToDecimal(dta.Rows[i]["Latefees"]);
                    sb.Append("</TR>");
                    count++;
                }
            }
            Computerfee = Tuitionfee;
            sb.Append("<TR><td colspan='6' style='border:1px solid black; text-align:right;'>");
            sb.Append("<font style='font-size :10.0pt; font-family:Times New Roman;text-align='right'><b>Total</b>"+"</font></td>");
            sb.Append("<td align='right'>" + total + "</td></TR>");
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
        return null;
    }




}