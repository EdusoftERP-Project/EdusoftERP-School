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

public partial class Reports_DailyCollectionAudit : System.Web.UI.Page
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
    public static List<BusinessEntities> GetDailyCollection(string startdate, string enddate, string batchcode, string ClassID, string Division)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "", condition1 = "";
            DateTime datestart = new DateTime();
            DataTable data = new DataTable();
            DateTime dateend = new DateTime();
            string date2 = startdate + "-" + enddate;
            HttpContext.Current.Session["date"] = date2;
            if (startdate != "" && enddate == "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");
                condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')=0";
            }
            if (startdate != "" && enddate != "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");

                condition1 = condition1 + " and  DATEDIFF(d,convert(varchar,a.admission_date,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.admission_date,101), '" + enddate + "')>=0";
                condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101), ' " + enddate + "')>=0";
            }
            if (batchcode != "" && batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select")
            {
                condition1 += "and a.Batch_Code='" + batchcode + "'";
                condition += "and a.Batch_Code='" + batchcode + "'";
            }
            if (ClassID != "" && ClassID != "0" && ClassID.ToLower() != "select")
            {
                condition1 += "and a.class_name='" + ClassID + "'";
                condition += "and a.class_id='" + ClassID + "'";
            }
            if (Division != "" && Division != "0" && Division != "null" && Division.ToLower() != "select")
            {
                condition1 += "and lower(a.division)='" + Division + "'";
                condition += "and lower(a.division)='" + Division + "'";
            }

            string selectstatement = string.Format(@"select distinct receipt_no 'ReceiptNo',gr_number 'GR No',applicant_type
'Student Code',a.roll_number 'Rollno',surname+' '+name+' '+father_name as 'Name',a.addmission_fee 'Admission',a.term_fee_I 'Term - 1',a.term_fee_II 'Term - 2',a.month_fee 'Tuition',acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
'ADMISSION' 'Type',a.Batch_Code,d.Class_name+'/'+a.Division 'Standard',a.isrenewed,a.Acadmic_Year,'SCHOOL' INSTITUTE,
(isnull(a.bookfee,0)+isnull(a.schoolactivities,0)+isnull(a.Sportsfee,0)+isnull(a.schoolfund,0)+isnull(a.other_fee,0)+isnull(a.IDCard,0)+isnull(a.MaterialCharge,0)+isnull(a.audiovisualfees,0)) as 'Stationary',discount_fee 'discount',
case when Cheque_DD_No!=0 then 'Cheque' when Cheque_DD_No=0 then 'Cash' end 'Payment',discount_fee  as 'Discount'  ,a.Fee_Paid
from tbladmissionfeemaster a,tblbatchmaster b, tblcompanymaster c ,tblclassmaster d 
where a.Acadmic_Year = c.CompanyCode and a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.batch_code=b.batchcode and b.BatchCode=d.BatchCode and
fee_paid != '0.00' and a.class_name=d.class_name and batch_for=a.class_name and  a.Division=d.division {2}  
union all
select distinct receipt_no 'ReceiptNo',a.gr_number 'GR No',convert(varchar,applicant_no) 'Student Code',a.roll_number 'Rollno',
surname+' '+name+' '+father_name as 'Name',0,a.term_fee_I 'Term - 1',a.term_fee_II 'Term - 2',(a.month_fee*no_month_fees)month_fee,acadmicyear 'Year',convert(varchar,a.Created_On,101) 'Date',
case when Fee_Type=6 then 'BOOK'  
when Fee_Type=9 then 'FEE'  
END	 'Type',a.Batch_Code,e.class_name+'/'+a.Division 'Standard',a.gr_number 'GR No',a.Acadmic_Year,'SCHOOL' INSTITUTE,
(isnull(installmentfee,0)+isnull(examfee,0))as 'Stationary Fee',discount,
case when Cheque_DD_No!=0 then 'Cheque' when Cheque_DD_No=0 then 'Cash' end 'Payment',discount as 'Discount' ,a.Receipt_Amount 'Fee_Paid'
from tblfeemaster a,tblstudentmaster b, tblbatchmaster c,tblcompanymaster d,tblclassmaster e
where a.applicant_no = b.Student_Code and isnull(Receipt_Amount,0)!=0 and isnull(isbounced,0)!=1 and Fee_Type=9 and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) 
and batch_for=a.class_id and e.class_name=a.class_Id and a.division=e.division and a.acadmic_year=e.acadmic_year and a.Acadmic_Year=d.CompanyCode and a.acadmic_year=c.acadmic_year
and a.class_id=e.class_name
{0} order by date", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition1);
            decimal Cash = 0, Cheque = 0;
            DataTable dtadmission = operation.GetTable4Command(selectstatement);
            if (dtadmission.Rows.Count > 0)
            {
                //data = dtadmission.DefaultView.ToTable(true, "Sr", "Receipt No", "Date", "Student Code", "Name", "Std", "Roll No", "Fee Type", "Amount");

                //data = dtadmission.DefaultView.ToTable(true, "Student Code", "Name", "Roll No", "Std", "Year", "Receipt No", "Fee Type", "Date", "payment", "addmission_fee", "term_fee_I", "term_fee_II", "month_fee", "book", "formfee", "ITLabfee", "Stationary Fee", "Discount", "Fee_Paid");
                data = dtadmission.DefaultView.ToTable(true, "Name", "Standard", "Rollno", "Year", "ReceiptNo", "Type", "Date", "Admission", "Term - 1", "Term - 2", "Tuition", "Stationary", "Payment");
                HttpContext.Current.Session["dt"] = data;

                decimal totalAmount = 0, totaltotalamount = 0, totaladmission = 0, totalterm1 = 0, totalterm2 = 0, totaltuition = 0, totalbook = 0, totalform = 0, totalcomputer = 0, totalactivity = 0, totaldiscount = 0, totalpaid = 0;
                BusinessEntities bussiness = null;

                foreach (DataRow row in dtadmission.Rows)
                {
                    bussiness = new BusinessEntities();

                    DateTime dt = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                    string s = dt.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                    //bussiness.Date = Convert.ToString(row["date"]);

                    bussiness.Date = s;
                    bussiness.Acadmicyear = Convert.ToString(row["year"]).ToUpper();
                    bussiness.RollNumber = Convert.ToInt32(row["Rollno"]);
                    bussiness.ReceiptNo = Convert.ToInt16(row["ReceiptNo"]);
                    bussiness.strClass = Convert.ToString(row["Standard"]);
                    bussiness.BatchCode = Convert.ToString(row["Batch_Code"]);

                    bussiness.AdmissionFee = Convert.ToDecimal(row["Admission"]);
                    totaladmission += Convert.ToDecimal(row["Admission"]);
                    bussiness.Total_Month_Fee = totaladmission;

                    bussiness.TermFee1 = Convert.ToDecimal(row["Term - 1"] == DBNull.Value ? "0" : row["Term - 1"]);
                    totalterm1 += Convert.ToDecimal(row["Term - 1"] == DBNull.Value ? "0" : row["Term - 1"]);
                    bussiness.GrandTermI = totalterm1;

                    bussiness.TermFee2 = Convert.ToDecimal(row["Term - 2"] == DBNull.Value ? "0" : row["Term - 2"]);
                    totalterm2 += Convert.ToDecimal(row["Term - 2"] == DBNull.Value ? "0" : row["Term - 2"]);
                    bussiness.GrandTermII = totalterm2;

                    bussiness.monthfee = Convert.ToDecimal(row["Tuition"] == DBNull.Value ? "0" : row["Tuition"]);
                    totaltuition += Convert.ToDecimal(row["Tuition"] == DBNull.Value ? "0" : row["Tuition"]);
                    bussiness.GrandTuition = totaltuition;

                    //bussiness.bookfees = Convert.ToDecimal(row["book"] == DBNull.Value ? "0" : row["book"]);
                    //totalbook += Convert.ToDecimal(row["book"] == DBNull.Value ? "0" : row["book"]);
                    //bussiness.Grandbookfees = totalbook;

                    //bussiness.ExamFee = Convert.ToDecimal(row["formfee"] == DBNull.Value ? "0" : row["formfee"]);
                    //totalform += Convert.ToDecimal(row["formfee"] == DBNull.Value ? "0" : row["formfee"]);
                    //bussiness.GrandBus = totalform;

                    //bussiness.ITFee = Convert.ToDecimal(row["ITLabfee"] == DBNull.Value ? "0" : row["ITLabfee"]);
                    //totalcomputer += Convert.ToDecimal(row["ITLabfee"] == DBNull.Value ? "0" : row["ITLabfee"]);
                    //bussiness.GrandComputer = totalcomputer;

                    totaltotalamount = Convert.ToDecimal(row["Admission"] == DBNull.Value ? "0" : row["Admission"]) + Convert.ToDecimal(row["Term - 1"] == DBNull.Value ? "0" : row["Term - 1"]) + Convert.ToDecimal(row["Term - 2"] == DBNull.Value ? "0" : row["Term - 2"]) + Convert.ToDecimal(row["Tuition"] == DBNull.Value ? "0" : row["Tuition"]) + Convert.ToDecimal(row["Stationary"] == DBNull.Value ? "0" : row["Stationary"]) - Convert.ToDecimal(row["discount"] == DBNull.Value ? "0" : row["discount"]);
                    bussiness.GRNumber = Convert.ToString(row["Gr No"]).ToUpper();
                    bussiness.GrandTotalFee = totaltotalamount;

                    bussiness.schoolactivity = Convert.ToDecimal(row["Stationary"] == DBNull.Value ? "0" : row["Stationary"]);
                    totalactivity += Convert.ToDecimal(row["Stationary"] == DBNull.Value ? "0" : row["Stationary"]);
                    bussiness.GrandSchoolfund = totalactivity;
                    //bussiness.PaidFee = Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    bussiness.PaidFee = totaltotalamount;
                    //totalAmount += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                    totalAmount += totaltotalamount;
                    bussiness.GrandTotalPaidFee = totalAmount;
                    bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
                    bussiness.StudentCode = Convert.ToString(row["student code"]).ToUpper();
                    bussiness.Remarks = Convert.ToString(row["Type"]);
                    bussiness.institute = Convert.ToString(row["INSTITUTE"]);

                    //bussiness.DiscountFee = Convert.ToDecimal(row["Discount"] == DBNull.Value ? "0" : row["Discount"]);
                    //totaldiscount += Convert.ToDecimal(row["Discount"] == DBNull.Value ? "0" : row["Discount"]);
                    //bussiness.GrandDiscount = totaldiscount;

                    //bussiness.PaidFeeNEW = Convert.ToDecimal(row["Fee_Paid"] == DBNull.Value ? "0" : row["Fee_Paid"]);
                    //totalpaid += Convert.ToDecimal(row["Fee_Paid"] == DBNull.Value ? "0" : row["Fee_Paid"]);
                    //bussiness.GrandPaid = totalpaid;

                    string admin_type;
                    if (Convert.ToString(row["Type"]) == "Admission")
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
                    if (Convert.ToString(row["Payment"]).ToLower() == "cash")
                        //Cash += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                        Cash += Convert.ToDecimal(totaltotalamount);
                    else if (Convert.ToString(row["Payment"]).ToLower() == "cheque")
                        //Cheque += Convert.ToDecimal(Convert.ToString(row["amount"]) == "" ? "0.00" : row["amount"]);
                        Cheque += Convert.ToDecimal(totaltotalamount);

                    bussiness.NewAmount = Cash;
                    bussiness.NEWAmount = Cheque;

                    bussiness.Destination = admin_type;
                    bussiness.TotalFee = totalAmount;
                    bussiness.Source = Convert.ToString(row["Payment"]);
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
            Reports_DailyCollectionAudit rd = new Reports_DailyCollectionAudit();
            OperationClass operation = new OperationClass();
            DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt"];
            //DataTable dtnew = (DataTable)HttpContext.Current.Session["Cancel"];

            rd.createhtmlDailyCollectionAudit(dtadmission, "DailyCollectionAudit", "DailyCollectionAudit", 0);
        }
        catch (Exception)
        {
            throw;
        }

    }




    public void createhtmlDailyCollectionAudit(DataTable dtadmission, string FileName, string HearderName, Int32 MinusColumn)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            string date = (string)HttpContext.Current.Session["date"];
            string strg = "";
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            decimal Total = 0, CancelTotal = 0, totaladmission = 0, totalterm1 = 0, totalterm2 = 0, totaltuition = 0, totalbook = 0, totalform = 0, totalcomputer = 0, totaltotal = 0, totalactivity = 0;
            //int count = 1;
            // Int32 columncount = dtadmission.Columns.Count - MinusColumn;
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;'> <TR>");
            //if (dtadmission.Rows.Count <= 65536)
            //{
            //    sb.Append("<TD colspan='" + (dtadmission.Columns.Count + 1) + "'>");
            OperationClass operation = new OperationClass();
            string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            string Acadmicyear = operation.ExecuteScalar4Command("select (acadmicyear) from tblcompanymaster where Isselected=1");

            sb.Append("<div align='center' style='color:blue;width:900px; font-size:21px; font-weight:bold; font-family:algerian;'>" + SchoolName + "</div>");
            sb.Append("<div align='center' style='width:900px; font-size:15px; font-weight:bold; font-family:calibri;'>" + Address + "</div>");
            sb.Append("<div align='center' style='color:red;width:900px;font-weight:bold; font-family:calibri;'><font size='3px'>" + HearderName + "-" + date + "</font></div>");

            sb.Append("</td></TR><TR>");
            //sb.Append("<td>Sr.No.</td>");
            ////for (Int32 z = 0; z < columncount; z++)
            ////{
            ////    sb.Append("<Td align='center' style='font-weight:bold;'>");
            ////    sb.Append("<B>");
            ////    sb.Append(dt.Columns[z].ColumnName);
            ////    sb.Append("</B>");
            ////    sb.Append("</Td>");
            ////}
            //sb.Append("<td>Student Code</td>");
            //sb.Append("<td>Name</td>");
            //sb.Append("<td>Roll No.</td>");
            //sb.Append("<td>STD</td>");
            //sb.Append("<td>Recipt No.</td>");
            //sb.Append("<td>Type</td>");
            //sb.Append("<td>Date</td>");
            //sb.Append("<td>Payment Mode</td>");
            //sb.Append("<td>Admission Fee</td>");
            //sb.Append("<td>Term I</td>");
            //sb.Append("<td>Term II</td>");
            //sb.Append("<td>Tuition Fee</td>");
            ////sb.Append("<td>Book FeeI</td>");
            ////sb.Append("<td>Form Fee</td>");
            ////sb.Append("<td>Computer Fee</td>");
            //sb.Append("<td>Stationary Fee</td>");

            //sb.Append("</TR>");
            decimal Cash = 0, Cheque = 0;
            //  Get DataTable Column's Row 
            //foreach (DataRow row in dtadmission.Rows)
            //{
            //    decimal totaltotalamount = 0;
            //    totaltotalamount = Convert.ToDecimal(row["addmission_fee"] == DBNull.Value ? "0" : row["addmission_fee"]) + Convert.ToDecimal(row["term_fee_I"] == DBNull.Value ? "0" : row["term_fee_I"]) + Convert.ToDecimal(row["term_fee_II"] == DBNull.Value ? "0" : row["term_fee_II"]) + Convert.ToDecimal(row["month_fee"] == DBNull.Value ? "0" : row["month_fee"]) +  Convert.ToDecimal(row["Stationary Fee"] == DBNull.Value ? "0" : row["Stationary Fee"]);
            //    //Write in new row 
            //    sb.Append("<TR  style='page-break-inside:avoid; page-break-after:auto' align='center'>");
            //    sb.Append("<td>" + count + "</td>");
            //    for (int i = 0; i <= columncount -1; i++)
            //    {
            if (dtadmission != null)
            {
                Int32 columncount = dtadmission.Columns.Count - MinusColumn;
                sb.Append("<Table border='1'  borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;width:900px;'> <TR>");
                if (dtadmission.Rows.Count <= 65536)
                {
                    int count = 1;
                    // sb.Append("<TD colspan='" + (dt.Columns.Count + 1) + "'>");



                    //   sb.Append("</td></TR><tr><td colspan='13'  align='center'>" + dtadmission.Rows[0]["Batch_code"] + "</td></tr><TR>");
                    sb.Append("<td><b>Sr.No.</b></td>");
                    for (Int32 z = 0; z < columncount; z++)
                    {
                        sb.Append("<Td align='center' style='font-weight:bold;'>");
                        sb.Append("<B>");
                        sb.Append(dtadmission.Columns[z].ColumnName);
                        sb.Append("</B>");
                        sb.Append("</Td>");
                    }
                    sb.Append("</TR>");

                    // Get DataTable Column's Row 
                    foreach (DataRow row in dtadmission.Rows)
                    {
                        decimal totaltotalamount = 0;
                        totaltotalamount = Convert.ToDecimal(row["Admission"] == DBNull.Value ? "0" : row["Admission"]) + Convert.ToDecimal(row["Term - 1"] == DBNull.Value ? "0" : row["Term - 1"]) + Convert.ToDecimal(row["Term - 2"] == DBNull.Value ? "0" : row["Term - 2"]) + Convert.ToDecimal(row["Tuition"] == DBNull.Value ? "0" : row["Tuition"]) + Convert.ToDecimal(row["Stationary"] == DBNull.Value ? "0" : row["Stationary"]);
                        //Write in new row 
                        sb.Append("<TR>");
                        sb.Append("<td>" + count + "</td>");
                        for (int i = 0; i <= columncount - 1; i++)
                        {
                            if (i == 8)
                            {
                                sb.Append("<Td align='left'>");
                                Total += totaltotalamount;
                            }
                            else
                                sb.Append("<Td align='left'>");
                            if (i == 6)
                            {
                                DateTime dtime = DateTime.ParseExact(Convert.ToString(row["date"]).ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                                strg = dtime.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                            }

                            if (Convert.ToString(row[7]).ToLower() == "cash" && i == 7)
                                //Cash += Convert.ToDecimal(Convert.ToString(row[8]) == "" ? "0.00" : row[8]);
                                Cash += totaltotalamount;
                            else if (Convert.ToString(row[7]).ToLower() == "cheque" && i == 7)
                                //Cheque += Convert.ToDecimal(Convert.ToString(row[8]) == "" ? "0.00" : row[8]);
                                Cheque += totaltotalamount;
                            if (i == 7)
                            {
                                totaladmission += Convert.ToDecimal(Convert.ToString(row[i]) == "" ? "0.00" : row[i]);
                                totaltotal += totaladmission;
                            }
                            if (i == 8)
                            {
                                totalterm1 += Convert.ToDecimal(Convert.ToString(row[i]) == "" ? "0.00" : row[i]);
                                totaltotal += totalterm1;
                            }
                            if (i == 9)
                            {
                                totalterm2 += Convert.ToDecimal(Convert.ToString(row[i]) == "" ? "0.00" : row[i]);
                                totaltotal += totalterm2;
                            }
                            if (i == 10)
                            {
                                totaltuition += Convert.ToDecimal(Convert.ToString(row[i]) == "" ? "0.00" : row[i]);
                                totaltotal += totaltuition;
                            }
                            //if (i == 12)
                            //{
                            //    totalbook += Convert.ToDecimal(Convert.ToString(row[i]) == "" ? "0.00" : row[i]);
                            //    totaltotal += totalbook;
                            //}
                            //if (i == 13)
                            //{
                            //    totalform += Convert.ToDecimal(Convert.ToString(row[i]) == "" ? "0.00" : row[i]);
                            //    totaltotal += totalform;
                            //}
                            //if (i == 14)
                            //{
                            //    totalcomputer += Convert.ToDecimal(Convert.ToString(row[i]) == "" ? "0.00" : row[i]);
                            //    totaltotal += totalcomputer;
                            //}
                            if (i == 11)
                            {
                                totalactivity += Convert.ToDecimal(Convert.ToString(row[i]) == "" ? "0.00" : row[i]);
                                totaltotal += totalactivity;
                            }
                            Total = totaladmission + totalterm1 + totalterm2 + totaltuition + totalactivity;

                            if (i == 6)
                            {
                                sb.Append(strg);
                            }
                            else
                                sb.Append(row[i].ToString() == "" ? "0" : row[i].ToString());
                            sb.Append("</Td>");

                        }
                        sb.Append("<TR>");
                        count++;
                    }
                    sb.Append("<TR>");
                    sb.Append("<td colspan='8' align='center'><b>Total</b></TD><TD align='right'><b>" + totaladmission + "</b></TD><TD align='right'><b>" + totalterm1 + "</b></TD><TD align='right'><b>" + totalterm2 + "</b></TD><TD align='right'><b>" + totaltuition + "</b></TD><TD align='right'><b>" + totalactivity + "</TD><TD align='Right'><b>" + Total + "</b></TD>");

                    //sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + Cash1 + "</Td>");
                    //sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='5'>Cheque&emsp;&emsp;" + Cheque1 + "</Td>");
                    //sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='5'>Total&emsp;&emsp;" + Total2 + "</Td>");
                    sb.Append("</TR>");

                }


                //    sb.Append("<TR>");
                //    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='9'>TOTAL</Td>");
                //    sb.Append("<Td style='text-align:left;font-weight:bold;' colspan='1'>" + totaladmission + "</Td>");
                //    sb.Append("<Td style='text-align:left;font-weight:bold;' colspan='1'>" + totalterm1 + "</Td>");
                //    sb.Append("<Td style='text-align:left;font-weight:bold;' colspan='1'>" + totalterm2 + "</Td>");
                //    sb.Append("<Td style='text-align:left;font-weight:bold;' colspan='1'>" + totaltuition + "</Td>");
                //    // sb.Append("<Td style='text-align:left;font-weight:bold;' colspan='1'>" + totalbook + "</Td>");
                //    //  sb.Append("<Td style='text-align:left;font-weight:bold;' colspan='1'>" + totalform + "</Td>");
                //    // sb.Append("<Td style='text-align:left;font-weight:bold;' colspan='1'>" + totalcomputer + "</Td>");
                //    sb.Append("<Td style='text-align:left;font-weight:bold;' colspan='1'>" + totalactivity + "</Td>");

                //    sb.Append("</TR>");
                //    sb.Append("<TR>");
                //    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cash&emsp;&emsp;" + Cash + "</Td>");
                //    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='3'>Cheque&emsp;&emsp;" + Cheque + "</Td>");
                //    sb.Append("<Td style='text-align:center;font-weight:bold;' colspan='11'>Total&emsp;&emsp;" + Total + "</Td>");
                //    sb.Append("</TR>");

                sb.Append("</Table>");
                sb.Append("</font>");

            }
            sb.Append("</Table>");
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html");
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
    }