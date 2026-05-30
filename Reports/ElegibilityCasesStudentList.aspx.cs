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
using System.Text;
using System.IO;

public partial class Reports_ElegibilityCasesStudentList : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["UserName"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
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


        if (Request.QueryString["Name"] == "Arrears Report")
            normalexcelfileSummaryReport("Arrears Report", "Arrears Report");


    }

    private void normalexcelfileSummaryReport(string FileName, string HearderName)
    {
        try
        {
           // DataTable dt = new System.Data.DataTable();
            // DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            DataTable dt = (DataTable)HttpContext.Current.Session["dt"];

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
                    context.Response.Write("<td><b>Student Code</b></td>");
                    context.Response.Write("<td><b>Standard/Div</b></td>");
                    context.Response.Write("<td><b>Roll No.</b></td>");

                    context.Response.Write("<td><b> Student Name</b></td>");
                    context.Response.Write("<td><b>Total Amount</b></td>");
                    context.Response.Write("<td><b>Paid Fee</b></td>");
                    context.Response.Write("<td><b>Late Fees</b></td>");
                    context.Response.Write("<td><b>Concession Fee</b></td>");
                    context.Response.Write("<td><b>Balance Fee</b></td>");

                    context.Response.Write("</TR>");

                    int count = 1;
                    //foreach (DataRow row in dt.Rows)

                    for (int j = 0; j < dt.Rows.Count; j++)
                    {
                        context.Response.Write("<TR>");
                        context.Response.Write("<Td> " + count + "</td>");

                        context.Response.Write("<td style='text-align:left;width:5%;' class='righttopborder'>" + dt.Rows[j]["STUDENT CODE"].ToString() + "</td>");
                        context.Response.Write("<td style='text-align:center;width:10%;' class='righttopborder'>" + dt.Rows[j]["STANDARDD"].ToString() + "</td>");
                        context.Response.Write("<td style='text-align:center;width:5%;' class='righttopborder'>" + dt.Rows[j]["ROLL NO"].ToString() + "</td>");
                        context.Response.Write("<td style='text-align:left;width:20%;' class='righttopborder'>" + dt.Rows[j]["STUDENT NAME"].ToString() + "</td>");
                        context.Response.Write("<td style='text-align:right;width:10%;' class='righttopborder'>" + dt.Rows[j]["TOTAL AMOUNT"].ToString() + "</td>");
                        context.Response.Write("<td style='text-align:right;width:10%;' class='righttopborder'>" + dt.Rows[j]["PAID FEE"].ToString() + "</td>");
                        context.Response.Write("<td style='text-align:right;width:10%;' class='righttopborder'>" + dt.Rows[j]["LATE FEES"].ToString() + "</td>");
                        context.Response.Write("<td style='text-align:right;width:10%;' class='righttopborder'>" + dt.Rows[j]["DISCOUNT"].ToString() + "</td>");

                        context.Response.Write("<td style='text-align:right;width:10%;' class='righttopborder'>" + (Convert.ToDecimal(dt.Rows[j]["BALANCE"].ToString()) - Convert.ToDecimal(dt.Rows[j]["DISCOUNT"].ToString())) + "</td>");

                        if (dt.Rows[j]["TOTAL AMOUNT"].ToString() != "" && dt.Rows[j]["PAID FEE"].ToString() != "RTE")
                            Total += Convert.ToDecimal(dt.Rows[j]["TOTAL AMOUNT"].ToString());
                        if ((dt.Rows[j]["PAID FEE"].ToString()) != "")
                            Paid += Convert.ToDecimal(dt.Rows[j]["PAID FEE"].ToString());
                        if ((dt.Rows[j]["DISCOUNT"].ToString()) != "")
                            Discount += Convert.ToDecimal(dt.Rows[j]["DISCOUNT"].ToString());
                        if ((dt.Rows[j]["BALANCE"].ToString()) != "")
                            Balance += Convert.ToDecimal(dt.Rows[j]["BALANCE"].ToString()) - Convert.ToDecimal(dt.Rows[j]["DISCOUNT"].ToString());
                        if ((dt.Rows[j]["LATE FEES"].ToString()) != "")
                            latefee += Convert.ToDecimal(dt.Rows[j]["LATE FEES"].ToString());


                        //for (int i = 0; i < ColumnNo; i++)
                        //{
                        //    context.Response.Write("<Td>");
                        //    context.Response.Write(row[i].ToString());
                        //    context.Response.Write("</Td>");
                        //}
                        context.Response.Write("</TR>");
                        count++;
                    }
                }

                context.Response.Write("<TR>");
                context.Response.Write("<Td align='center' colspan='5'><b>Total</b></Td>");

                context.Response.Write("<Td><b>" + Total + "</b></Td>");
                context.Response.Write("<Td><b>" + Paid + "</b></Td>");
                context.Response.Write("<Td><b>" + latefee + "</b></Td>");
                context.Response.Write("<Td><b>" + Discount + "</b></Td>");

                context.Response.Write("<Td><b>" + Balance + "</b></Td>");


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
    public static List<BusinessEntities> Getstudentstatus(string batchcode, string checkbox)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "", orderClause = "";
            string Class = "0";

            if (batchcode.ToLower() != "yyy")
            {
                Class = operation.ExecuteScalar4Command(string.Format(@"select Batch_for from tblbatchmaster 
where LTRIM(RTRIM(batchcode)) like '{0}%' and Acadmic_Year={1}", batchcode, HttpContext.Current.Session["Year"]));
            }

            if (batchcode != "")
            {
                if (Class != "")
                {
                    if (batchcode.Length > 2)
                    {
                        if (batchcode.ToUpper() == "YYY")
                        {
                            condition += @" 
and lower(Board) not like ltrim(rtrim('maha%')) 
  and a.Batch_Code in(select distinct BatchCode 
from tblbatchmaster where  acadmic_year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                            orderClause = " order by BatchCode asc";
                        }
                        else
                        {
                            condition += @" 
and lower(Board) not like ltrim(rtrim('maha%')) 
 and a.Batch_Code in(select distinct BatchCode 
from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "'  and acadmic_year=" +
        Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                            orderClause = " order by Student_Code asc";
                        }
                    }
                    else
                    {
                        condition += @" 
and lower(Board) not like ltrim(rtrim('maha%')) 
 and a.Batch_Code in(select distinct BatchCode 
from tblbatchmaster where rtrim(ltrim(lower(BatchCode))) like '" + batchcode.ToLower().Trim() + "%'  and acadmic_year=" +
Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                        orderClause = " order by Student_Code asc";
                    }
                }
                if (Class == "12" || Class == "13")
                {
                    if (batchcode.Length > 2)
                    {
                        condition += @"and lower(Board_Code) not like ltrim(rtrim('maharashtra%')) and a.batch_id in(select distinct batch_id from tblbatchmaster
where rtrim(ltrim(lower(batchcode)))='" + batchcode.ToLower().Trim() + "' and acadmic_year=" +
Convert.ToInt32(HttpContext.Current.Session["Year"]) + ") and admission_type='NEW'";
                        orderClause = " order by a.roll_number";
                    }
                    else
                    {
                        condition += @"and lower(Board_Code) not like ltrim(rtrim('maharashtra%')) and a.batch_id in(select distinct batch_id from tblbatchmaster
where rtrim(ltrim(lower(batchcode))) like '" + batchcode.ToLower().Trim() + "%' and acadmic_year=" +
Convert.ToInt32(HttpContext.Current.Session["Year"]) + ") and admission_type='NEW'";
                        orderClause = " order by BatchCode,a.roll_number";
                    }
                }
                if (Class == "14" || Class == "15")
                {
                    if (batchcode.Length > 2)
                    {
                        condition += @"and isnull(lower(University_name_new),'') not like ltrim(rtrim('mum%'))  and a.batch_id in(select distinct batch_id 
from tblbatchmaster where rtrim(ltrim(lower(batchcode)))='" + batchcode.ToLower().Trim() + "' and acadmic_year=" +
Convert.ToInt32(HttpContext.Current.Session["Year"]) + ") and admission_type='NEW'";
                        orderClause = " order by a.roll_number";
                    }
                    else
                    {
                        condition += @"and isnull(lower(University_name_new),'') not like ltrim(rtrim('mum%'))  and a.batch_id in(select distinct batch_id 
from tblbatchmaster where rtrim(ltrim(lower(batchcode))) like '" + batchcode.ToLower().Trim() + "%' and acadmic_year=" +
Convert.ToInt32(HttpContext.Current.Session["Year"]) + ") and admission_type='NEW'";
                        orderClause = " order by BatchCode,a.roll_number";
                    }
                }
                if (batchcode.ToLower() == "yyy")
                {
                    condition += @"and (isnull(lower(Board),'') not like ltrim(rtrim('maha%')) and lower(Board) 
not like 'maha%')";
                    orderClause = "  order by BatchCode asc";
                }
            }

            string columnname = "";
            if (checkbox != "")
            {
                string[] val = checkbox.Split(',');
                if (val.Length > 0)
                    foreach (string ss in val)
                        switch (ss)
                        {
                            case "1":
                                if (columnname == "")
                                    columnname += " BatchCode, a.roll_number RN";
                                else
                                    columnname += ", a.roll_number RN";
                                break;
                            case "2":
                                if (columnname == "")
                                    columnname += " BatchCode, b.Name +' '+b.Father_Name+' '+ b.Surname as 'Name'";
                                else
                                    columnname += ", b.Name +' '+b.Father_Name+' '+ b.Surname as 'Name'";
                                break;
                            case "3":
                                if (columnname == "")
                                    columnname += " BatchCode,b.student_code Code";
                                else
                                    columnname += ",b.student_code Code";
                                break;
                            case "4":
                                if (columnname == "")
                                    columnname += " BatchCode,b.GR_Number 'GR'";
                                else
                                    columnname += ", b.GR_Number 'GR'";
                                break;
                            case "5":
                                if (columnname == "")
                                    columnname += " BatchCode, upper(Res_Address) 'Res Address'";
                                else
                                    columnname += ", upper(Res_Address) 'Res Address'";
                                break;
                            case "6":
                                if (columnname == "")
                                    columnname += "  BatchCode,Self_Moblie_Number 'Contact No'";
                                else
                                    columnname += ", Self_Moblie_Number 'Contact No'";
                                break;
                            case "7":
                                if (columnname == "")
                                    columnname += "  BatchCode,upper(Board_Code) 'Board Name'";
                                else
                                    columnname += ", upper(Board) 'Board Name'";
                                break;
                            case "8":
                                if (columnname == "")
                                    columnname += "  BatchCode,upper(university_name_new) 'University Name'";
                                else
                                    columnname += ",upper(Board) 'University Name'";
                                break;

                        }
            }
            else
                columnname = @" a.roll_number RN,b.student_code Code,b.Name +' '+b.Father_Name+' '+ b.Surname as 'Name',b.GR_Number 'GR',convert(varchar,b.Birth_date,103) 'Birth Date' ,Self_Moblie_Number 'Mobile No',Res_Address 'Res Address',School_Name 'School Name' ";
            DataTable dtadmission = operation.GetTable4Command(string.Format(@"select distinct {2} from tblstudentmaster b,tbladmissionfeemaster a,tblbatchmaster c 
where  a.Applicant_type = convert(varchar,b.student_code)  and a.Batch_Code=c.BatchCode and a.Class_Name=c.Batch_for
 and   convert(varchar,b.Student_Code) = applicant_type and lower(applicant_type) != 'new' 
and b.Student_Code=a.Applicant_type
and isnull(iscancelled,0)=0 and a.acadmic_year={0}  {1} and a.Batch_Code=c.BatchCode and a.Class_Name=c.Batch_for
 and   convert(varchar,b.Student_Code) = applicant_type and lower(applicant_type) != 'new' 
and b.Student_Code=a.Applicant_type {3}",
                Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, columnname, orderClause));
            if (dtadmission.Rows.Count > 0)
            {
                //save datatable for download
                HttpContext.Current.Session["dt"] = dtadmission;
                // operation.createhtml(dtadmission, "StudentstatusRegister", "Student Status Register", 0);
                int cnt = 0;
                foreach (DataRow row in dtadmission.Rows)
                {
                    if (Convert.ToString(row["Board Name"]) != "")
                    {
                        BusinessEntities bussiness = new BusinessEntities();
                        bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                        if (checkbox != "")
                        {
                            string[] val = checkbox.Split(',');
                            if (val.Length > 0)
                                foreach (string ss in val)
                                    switch (ss)
                                    {
                                        case "1":
                                            bussiness.RollNumber = Convert.ToInt32(row["RN"]);
                                            break;
                                        case "2":
                                            bussiness.Name = Convert.ToString(row["Name"]);
                                            break;
                                        case "3":
                                            bussiness.StudentCode = Convert.ToString(row["Code"]);
                                            break;
                                        case "4":
                                            bussiness.GRNumber = Convert.ToString(row["GR"]) == "0" ? "" : Convert.ToString(row["GR"]);
                                            break;
                                        case "5":
                                            bussiness.Address = Convert.ToString(row["Res Address"]);
                                            break;
                                        case "6":
                                            bussiness.SelfMobile = Convert.ToString(row["Contact No"]) == "0" ? "" : Convert.ToString(row["Contact No"]);
                                            break;
                                        case "7":
                                            bussiness.Remarks = Convert.ToString(row["Board Name"]);
                                            break;
                                        case "8":
                                            bussiness.Remark1 = Convert.ToString(row["University Name"]);
                                            bussiness.Stream = Convert.ToString(Class);
                                            break;


                                    }
                        }
                        else
                        {
                            bussiness.GRNumber = Convert.ToString(row["GR"]) == "0" ? "" : Convert.ToString(row["GR"]);
                            bussiness.StudentCode = Convert.ToString(row["Code"]);
                            bussiness.Name = Convert.ToString(row["Name"]);
                            bussiness.Address = Convert.ToString(row["Res Address"]);
                            bussiness.SelfMobile = Convert.ToString(row["Contact No"]) == "0" ? "" : Convert.ToString(row["Contact No"]);
                            bussiness.Remarks = Convert.ToString(row["Board Name"]);
                            bussiness.Remark1 = Convert.ToString(row["University Name"]);
                            //  bussiness.BirthDate = Convert.ToString(row["Birth Date"]);
                            bussiness.RollNumber = Convert.ToInt32(row["RN"]);
                            bussiness.Stream = Convert.ToString(Class);
                        }
                        ilist.Add(bussiness);
                    }
                }
            }
        }
        catch (Exception ex)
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

            DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            Reports_ElegibilityCasesStudentList st = new Reports_ElegibilityCasesStudentList();   //if we need to create method of html on same page then it should be necessary to create page name object....
            st.CastwiseReportHTML(dt, "ArrearsReports", "Arrears Reports Last Year", 3);


        }
        catch (Exception ex)
        {
            throw;
        }
    }


    public void CastwiseReportHTML(DataTable dt, string FileName, string HearderName, Int32 MinusColumn)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            string date = (string)HttpContext.Current.Session["date"];
            decimal Balance = 0, NewAmount = 0, GrandTotal = 0;
            int year = Convert.ToInt32(HttpContext.Current.Session["Year"]);
            Int32 previoieyear = year - 1;
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:10.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            //Sets the table border, cell spacing, border color, font of the text, background, 
            //foreground, font height 

            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white; width:100%;'> <TR style='border:1px solid black;'>");

            // Check not to increase number of records more than 65k according to excel,03 
            if (dt != null)
            {
                Int32 columncount = dt.Columns.Count;
                if (dt.Rows.Count <= 65536)
                {
                    int count = 1;
                    sb.Append("<TD style='border:1px solid black;' colspan='" + columncount + "'>");
                    OperationClass operation = new OperationClass();
                    //string CollegeName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");

                    //sb.Append("<div align='center' style='colour:#ffffff; border:1px solid black;'><font size='5px'>" + CollegeName + "</font></div>");
                    sb.Append("<span style='color:blue;font-size:29pt; font-family:algerian;'><center> DEMO SCHOOL</center></span><br/>");
                    sb.Append("<div align='center' style='color:red;width:100%; color:black; border:1px solid black;'><font size='5px'>" + HearderName.ToUpper() + "</font></div>");



                    sb.Append("</td></TR>");


                    Hashtable htEmpInformaiton = (Hashtable)HttpContext.Current.Session["Batchcode"];
                    if (HttpContext.Current.Session["Batchcode"] != null)
                    {

                        sb.Append("<tr style='border:1px solid black'><td colspan='26'style='border-right:0px;'>");

                        sb.Append("<div align='left' style='width:4  0%;'><font size='3px'><b>" + htEmpInformaiton["Batchcode"].ToString() + "</b><b> Div:" + htEmpInformaiton["Category"].ToString() + "</b> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<b>" + htEmpInformaiton["Gender"].ToString() + "</b></font></div>");
                    }

                    sb.Append("<tr style='border:1px solid black;'><Td style='border:1px solid black;' align='center'><B>Sr No.</B></Td>");
                    //  sb.Append("<Td style='border:1px solid black;'><B>Section</B></Td>");


                    sb.Append("<Td style='border:1px solid black;' align='center'><B>Student Code</B></Td>");
                    sb.Append("<Td style='border:1px solid black;' align='center'><B>Student Name</B></Td>");
                    sb.Append("<Td style='border:1px solid black;' align='center'><B>Standard/Division</B></Td>");
                    sb.Append("<Td style='border:1px solid black;' align='center'><B>Roll No</B></Td>");

                    sb.Append("<Td style='border:1px solid black;' align='center'><B>Total Pending</B></Td>");
                    //  sb.Append("<Td style='border:1px solid black;'><B>Contact No</B></Td></TR>");


                    foreach (DataRow row in dt.Rows)
                    {
                        string discountpercent = "0"; decimal discountamount = 0; decimal totalpaidsd = 0;

                        string totalpaid = operation.ExecuteScalar4Command(string.Format(@"select
(select (Fee_Paid - (isnull(uniform_fee,0)) + (isnull(book_fee,0)*ISNULL(noofbookset,0))) from tbladmissionfeemaster where applicant_type='{1}' and acadmic_year={0})
+
(select isnull(sum(receipt_amount),0)- isnull(sum(penalty_amount),0)-isnull(sum(latefee),0) from tblfeemaster   
where convert(varchar,applicant_no)={1} and acadmic_year={0} and fee_type in (9,3) and isnull(isbounced,0)=0)",
                             previoieyear, Convert.ToInt32(row["student_code"])));

                        totalpaidsd = Convert.ToDecimal(totalpaid == "" ? "0" : totalpaid);
                        if (Convert.ToInt32(row["TrustDiscount"]) == 2)
                        {
                            discountamount = (Convert.ToDecimal(row["discount"]) / 100) * Convert.ToDecimal(row["Total"]);
                            discountpercent = Convert.ToInt32(row["discount"]).ToString() + "%";
                        }
                        else if (Convert.ToInt32(row["TrustDiscount"]) == 1)
                            discountamount = Convert.ToDecimal(row["discount"] == "" ? "0.00" : row["discount"]);
                        else
                            discountamount = 0;

                        decimal finalsds = 0;

                        if (Convert.ToString(row["isdiscount"]) == "True")
                        {
                            finalsds = Convert.ToDecimal(row["Total"]) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaidsd)) - Convert.ToDecimal(row["Total"]);
                        }
                        else
                        {
                            finalsds = Convert.ToDecimal(decimal.Round(Convert.ToDecimal(row["Total"]) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaidsd)), 2, MidpointRounding.AwayFromZero));
                        }
                        if (finalsds > 0)
                        {
                            if (Convert.ToString(row["isdiscount"]) == "True")
                            {
                                Balance = Convert.ToDecimal(row["Total"]) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaidsd)) - Convert.ToDecimal(row["Total"]);
                                NewAmount += Convert.ToDecimal(row["Total"]) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaidsd)) - Convert.ToDecimal(row["Total"]);
                                GrandTotal = NewAmount;
                                //bussiness.BalanceFee = Convert.ToDecimal(row["Total"]) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaidsd)) - Convert.ToDecimal(row["Total"]);
                            }
                            else
                            {
                                Balance = Convert.ToDecimal(decimal.Round(Convert.ToDecimal(row["Total"]) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaidsd)), 2, MidpointRounding.AwayFromZero));
                                NewAmount += Convert.ToDecimal(decimal.Round(Convert.ToDecimal(row["Total"]) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaidsd)), 2, MidpointRounding.AwayFromZero));
                                GrandTotal = NewAmount;
                                //bussiness.BalanceFee = Convert.ToDecimal(row["Total"]) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaidsd));
                            }
                            sb.Append("<TR style='border:1px solid black;'>");
                            // for (int i = 0; i <= columncount - 1; i++)
                            // {

                            sb.Append("<Td style='border:1px solid black;' align='center'>");
                            sb.Append(count);
                            sb.Append("</Td>");

                            //sb.Append("<Td style='border:1px solid black;'>");
                            //string Batch = Convert.ToString(row["BatchCode"]);
                            //sb.Append(Batch);
                            //sb.Append("</Td>");

                            sb.Append("<Td style='border:1px solid black;'>");
                            string Studnetcode = Convert.ToString(row["student_code"]);
                            sb.Append(Studnetcode);
                            sb.Append("</Td>");

                            sb.Append("<Td style='border:1px solid black;'>");
                            string Name = Convert.ToString(row["name"]);
                            sb.Append(Name);
                            sb.Append("</Td>");

                            sb.Append("<Td style='border:1px solid black;'>");
                            string Division = Convert.ToString(row["Division"]).ToUpper() == "NULL" ? Convert.ToString(row["Class"]) : Convert.ToString(row["Class"]) + "/" + Convert.ToString(row["Division"]).ToUpper();
                            sb.Append(Division);
                            sb.Append("</Td>");

                            sb.Append("<Td style='border:1px solid black;' align='center'>");
                            Int32 RollNumber = Convert.ToInt32(row["roll_number"]);
                            sb.Append(RollNumber);
                            sb.Append("</Td>");


                            sb.Append("<Td style='border:1px solid black;' align='right'>");
                            sb.Append(Balance);
                            sb.Append("</Td>");


                            //string contact= Convert.ToString(row["contact"]);

                            //sb.Append("<Td style='border:1px solid black;'>");
                            //sb.Append(contact);
                            //sb.Append("</Td>");
                            // // }
                            // sb.Append("</TR>");

                            count += 1;

                        }
                    }

                }
                sb.Append("<TR>");
                sb.Append("<Td align='center' colspan='5'><b>Total</b></Td>");
                sb.Append("<Td align='right'><b>" + GrandTotal + "</b></Td>");

                sb.Append("</TR>");

                sb.Append("</Table>");
                sb.Append("</font>");
            }

            sb.Append("<font style='font-size:10.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            //Sets the table border, cell spacing, border color, font of the text, background, 
            //foreground, font height 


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
            throw ex;
        }
    }


    public static string CreateWordFile(DataTable dt)
    {
        OperationClass operation = new OperationClass();
        try
        {
            string path = "";//Server.MapPath("Images//image002.gif");
            string MinMarks = "0";
            string domfooter = "";//mid(dom1, 5, 2) + "/" + right(dom1, 2) + "/" + left(dom1, 4);
            //FileStream fs = new FileStream(path, FileMode.Open);
            //byte[] byt = new byte[fs.Length];
            //fs.Read(byt, 0, (int)fs.Length);

            string data = "";//HexEncoding.ToString(byt);
            //fs.Dispose();
            //fs.Close();


            StringBuilder strmomreport = new StringBuilder();
            strmomreport.Append(@"{\rtf1");
            strmomreport.Append(@"{\fonttbl{\fswiss verdana;}}{\colortbl;\red0\green0\blue0;\red0\green0\blue255;");
            strmomreport.Append(@"\red0\green255\blue255;\red0\green255\blue0;");
            strmomreport.Append(@"\red255\green0\blue255;\red255\green0\blue0;");
            strmomreport.Append(@"\red255\green255\blue0;\red255\green255\blue255;}");
            strmomreport.Append(@"{\info{\title Sample RTF Document}{\author Microsoft Developer Support}}");
            //strmomreport.Append(@"{\pict\wmetafile8\picw170\pich30\picscalex50\picscaley25\picwgoal1979\pichgoal2399 " + data + " }");
            strmomreport.Append(@"{\footer\pard\qr\brdrt\brdrs\brdrw10\brsp100");
            strmomreport.Append(@"\fs18 Elegibility Case Student List - Page ");
            strmomreport.Append(@"{\field{\*\fldinst PAGE}{\fldrslt 1}} ");
            strmomreport.Append(@"{\field{\*\fldinst}} \par}");
            //strmomreport.Append("Nilesh Sonpasare");
            //strmomreport.Append(@"\par\fs24\cf0\ql");
            //strmomreport.Append("");
            //strmomreport.Append("");
            //strmomreport.Append(@"\par\fs24\cf0\ql");
            string SendDate = String.Format(" {0:MMMM d, yyyy}", DateTime.Now);
            strmomreport.Append(@"\par\fs20" + SendDate + @" \cf0\ql");
            //strmomreport.Append("");
            //strmomreport.Append("");
            strmomreport.Append(@"\par\fs20\cf0\ql");
            strmomreport.Append("");


            strmomreport.Append(@"\par\fs20\ul \b ELEGIBILITY CASES STUDENT LIST \b0 \ul0\cf0\qc");
            // strmomreport.Append("");
            // strmomreport.Append(@"\par\par\fs20 Batch Code: " + Convert.ToString(dt.Rows[0]["BatchCode"]) + @"\b0 \cf0\ql\tab\tab\tab Class: " + Convert.ToString(dt.Rows[0]["Class"]) + @"\tab\tab Division: " + Convert.ToString(dt.Rows[0]["Divison"]).ToUpper());
            strmomreport.Append("");

            //  string[] Array = ExamID.Split(',');

            //strmomreport.Append("");
            strmomreport.Append(@"\par\par\fs20 Batch Code:" + dt.Rows[0]["batchcode"].ToString() + @"\cf0\ql");
            //strmomreport.Append("	");
            //strmomreport.Append(@"\par");
            //strmomreport.Append(@"\par");
            // strmomreport.Append(@"\par\fs26\ If has been decided to hold the following meetings of the Management Committe of the Board as per the date, time and venue herein mentioned below: \cf0");
            //strmomreport.Append("	");
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par");


            strmomreport.Append(@"{");

            strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            //strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth800\clshdrawnil\trowd\trautofit1\cellx1\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            // strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth5000\clshdrawnil\trowd\cellx2\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            //strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth2000\clshdrawnil\trowd\trautofit1\cellx3\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");

            int width = 0;
            for (int o = 1; o < dt.Columns.Count; o++)
            {
                switch (dt.Columns[o].ColumnName.ToLower())
                {
                    case "gr":
                        width = 700;
                        break;
                    case "code":
                    case "rn":
                        width = 600;
                        break;
                    case "contact no":
                    case "birth date":
                        width = 1400;
                        break;
                    case "res address":
                    case "name":
                    case "board name":
                        width = 4000;
                        break;
                }
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth" + width + @"\clshdrawnil\trowd\trautofit1\cellx" + (o) + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            }


            strmomreport.Append(@"}");
            strmomreport.Append(@"{");
            //strmomreport.Append(@"\fs20 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1   SR \b0\cell\qc");
            //strmomreport.Append(@"\fs20 \b Name \b0\cell\qc");
            //strmomreport.Append(@"\fs26 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1   Marks  \b0\cell\qc");

            for (int o = 1; o < dt.Columns.Count; o++)
                strmomreport.Append(@"\fs20 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1 " + dt.Columns[o].ColumnName + @"\b0\cell\qc");


            strmomreport.Append(@"}");

            for (int k = 0; k < dt.Rows.Count; k++)
            {
                strmomreport.Append(@"{");
                strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                // strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth800\clshdrawnil\cellx1\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                // strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth5000\clshdrawnil\cellx2\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");

                for (int o = 1; o < dt.Columns.Count; o++)
                {
                    switch (dt.Columns[o].ColumnName.ToLower())
                    {
                        case "gr":
                            width = 700;
                            break;
                        case "code":
                        case "rn":
                            width = 600;
                            break;
                        case "contact no":
                        case "birth date":
                            width = 1400;
                            break;
                        case "res address":
                        case "name":
                        case "school name":
                            width = 3800;
                            break;
                    }
                    strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth" + width + @"\clshdrawnil\cellx" + (o) + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                }

                strmomreport.Append(@"\row }");

                strmomreport.Append(@"{");
                strmomreport.Append(@"\trowd\intbl\clvertalt\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                //strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth800\clshdrawnil\trowd\trautofit1\cellx1\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                //strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth5000\clshdrawnil\trowd\cellx2\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");

                for (int o = 1; o < dt.Columns.Count; o++)
                {
                    switch (dt.Columns[o].ColumnName.ToLower())
                    {
                        case "gr":
                            width = 700;
                            break;
                        case "code":
                        case "rn":
                            width = 600;
                            break;
                        case "contact no":
                        case "birth date":
                            width = 1400;
                            break;
                        case "res address":
                        case "name":
                        case "board name":
                            width = 4000;
                            break;
                    }
                    strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth" + width + @"\clshdrawnil\trowd\trautofit1\cellx" + (o) + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                }
                strmomreport.Append(@"{");
                // strmomreport.Append(@"\fs20 \insrsid12612071 \hich\af1\dbch\af31505\loch\f1    " + (k + 1) + @" \cell\qc");
                for (int i = 1; i < dt.Columns.Count; i++)
                {
                    string value = dt.Rows[k][dt.Columns[i].ColumnName].ToString().Trim() == "0" ? "" : dt.Rows[k][dt.Columns[i].ColumnName].ToString().Trim();
                    strmomreport.Append(@"\fs20  " + value + @"\cf0\ql \cell\qc");
                }

                strmomreport.Append(@"}");
                strmomreport.Append(@"}");
            }
            strmomreport.Append(@"{");
            strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            //strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth800\clshdrawnil\cellx1\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            //strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth5000\clshdrawnil\cellx2\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");


            for (int o = 1; o < dt.Columns.Count; o++)
            {
                switch (dt.Columns[o].ColumnName.ToLower())
                {
                    case "gr":
                        width = 700;
                        break;
                    case "code":
                        width = 800;
                        break;
                    case "rn":
                        width = 600;
                        break;
                    case "contact no":
                    case "birth date":
                        width = 1400;
                        break;
                    case "res address":
                    case "name":
                    case "board name":
                        width = 4000;
                        break;
                }
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth" + width + @"\clshdrawnil\cellx" + (o) + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            }

            strmomreport.Append(@"\row }");
            // strmomreport.Append(@"\par\par\par\fs20 \b TEACHER NAME \tab\tab\tab\tab\tab\tab\tab\tab SIGN & DATE\b0 \cf0\qc");

            strmomreport.Append(@"}");

            strmomreport.Append("}");



            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/elegibilitystudentcasesreport.doc"), false))
            {
                sw.Write(strmomreport);
                sw.Close();
                strmomreport = null;
            }

        }
        catch (Exception ex)
        {
            return "Error";
        } return "Success";
    }

    [WebMethod]
    public static string CreateReport()
    {
        string strmsg = "Error";
        try
        {
            DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            strmsg = CreateWordFile(dt);
            //strmsg = "Success";
        }
        catch (Exception ex)
        {
            strmsg = "Error";
        }
        return strmsg;
    }
}
