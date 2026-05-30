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

public partial class Reports_DayboardingReport : System.Web.UI.Page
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
            string Access = myCookie["Access"].ToString();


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
            HttpContext.Current.Session["Access"] = Access;
        }


        if (Request.QueryString["Name"] == "Student Bus Register")
            normalexcelfileSummaryReport("StudentBusRegister", "Student Bus Register");

    }


    private void normalexcelfileSummaryReport(string FileName, string HearderName)
    {
        try
        {
            // DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            //  DataTable dt = (DataTable)HttpContext.Current.Session["dt"];

            decimal Total = 0, Paid = 0, Discount = 0, Balance = 0, latefee = 0;
            DataTable dt = new DataTable();

            dt = (DataTable)HttpContext.Current.Session["dtbusregistration"];

            if (dt.Rows.Count > 0)
            {

                DataView dvfilter = new DataView(dt);
                dt = dvfilter.ToTable(true, "code", "Name", "Std", "roll_number", "registrationdate", "Destination", "BusFee", "Self_Moblie_Number");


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
                    context.Response.Write("<td><b>Student Name</b></td>");
                    context.Response.Write("<td><b>Standard / Division</b></td>");

                    context.Response.Write("<td><b> Roll Number</b></td>");
                    context.Response.Write("<td><b>Registration Date</b></td>");
                    context.Response.Write("<td><b>Destination</b></td>");
                    context.Response.Write("<td><b>Bus Amount</b></td>");
                    context.Response.Write("<td><b>Contact No.</b></td>");


                    context.Response.Write("</TR>");

                    int count = 1;
                    //foreach (DataRow row in dt.Rows)

                    for (int j = 0; j < dt.Rows.Count; j++)
                    {
                        context.Response.Write("<TR>");
                        context.Response.Write("<Td> " + count + "</td>");
                        dt = dvfilter.ToTable(true, "code", "Name", "Std", "roll_number", "registrationdate", "Destination", "BusFee", "Self_Moblie_Number");

                        context.Response.Write("<td style='text-align:left;width:5%;' class='righttopborder'>" + dt.Rows[j]["code"].ToString() + "</td>");
                        context.Response.Write("<td style='text-align:center;width:10%;' class='righttopborder'>" + dt.Rows[j]["Name"].ToString() + "</td>");
                        context.Response.Write("<td style='text-align:center;width:5%;' class='righttopborder'>" + dt.Rows[j]["Std"].ToString() + "</td>");
                        context.Response.Write("<td style='text-align:left;width:20%;' class='righttopborder'>" + dt.Rows[j]["roll_number"].ToString() + "</td>");
                        context.Response.Write("<td style='text-align:right;width:10%;' class='righttopborder'>" + dt.Rows[j]["registrationdate"].ToString() + "</td>");
                        context.Response.Write("<td style='text-align:right;width:10%;' class='righttopborder'>" + dt.Rows[j]["Destination"].ToString() + "</td>");
                        context.Response.Write("<td style='text-align:right;width:10%;' class='righttopborder'>" + dt.Rows[j]["BusFee"].ToString() + "</td>");
                        context.Response.Write("<td style='text-align:right;width:10%;' class='righttopborder'>" + dt.Rows[j]["Self_Moblie_Number"].ToString() + "</td>");

                        Total += Convert.ToDecimal(dt.Rows[j]["BusFee"].ToString());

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
                context.Response.Write("<Td align='center' colspan='7'><b>Total</b></Td>");

                context.Response.Write("<Td  align='right' colspan='2'><b>" + Total + "</b></Td>");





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
    public static List<BusinessEntities> GetDayboardingregistration(string Academic_year, string BatchCode, string ClassID, string Division)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        string sql = "", condition = "";
        decimal DanceFee = 0, GrandTotal=0;
        DataTable dtbusreg = new DataTable();
        try
        {
            if (BatchCode != "Select" && BatchCode != "0")
            {
                if (BatchCode.ToLower() != "yyy")
                {
                    condition = " and a.batch_code = '" + BatchCode + "'";
                }
            }
            if (ClassID != "" && ClassID != "0")
            {
                condition += " and a.class_name=ltrim(rtrim('" + ClassID + "'))";
            }
            if (Division != "" && Division != "0" && Division != "null" && Division != "Select")
            {
                condition += " and lower(a.division)='" + Division + "'";
            }

            if (BatchCode != "" || BatchCode != "0" || BatchCode != "select")
            {
                if (ClassID == "yyy" || ClassID == "YYY" || ClassID == "0" || ClassID == "Select")
                {
                    sql = string.Format(@"select distinct convert(varchar,applicant_type) 'Code',a.roll_number,a.gr_number,
upper(name) +' '+upper(father_name) +' '+upper(surname) as 'Name',Roman_Keyword+'-'+upper(a.Division)  'Std',b.batchcode 'Batch',
convert(varchar,a.registrationdate,103)registrationdate ,c.Self_Moblie_Number ,a.DanceFee, a.DanceType
from tblStudentRegisterforDance a,tblclassmaster b ,tblstudentmaster c
where a.class_name=b.class_name and applicant_type=student_code and a.division=b.division and a.batch_code=b.BatchCode and a.acadmic_year={0}
order by  b.batchcode asc", Academic_year);

                }
                else
                {
                    sql = string.Format(@"select distinct convert(varchar,applicant_type) 'Code',a.roll_number,a.gr_number,
upper(name) +' '+upper(father_name) +' '+upper(surname) as 'Name',Roman_Keyword+'-'+upper(a.Division)  'Std',b.batchcode 'Batch',
convert(varchar,a.registrationdate,103)registrationdate ,c.Self_Moblie_Number ,a.DanceFee, a.DanceType
from tblStudentRegisterforDance a,tblclassmaster b ,tblstudentmaster c
where a.class_name=b.class_name and applicant_type=student_code and a.division=b.division and a.batch_code=b.BatchCode and a.acadmic_year={0}
and a.batch_code='{1}' and a.class_name='{2}' and a.division='{3}'
order by  b.batchcode asc", Academic_year, BatchCode, ClassID, Division);
                }
                dtbusreg = opration.GetTable4Command(sql);

                HttpContext.Current.Session["dtbusregistration"] = dtbusreg;
                if (dtbusreg.Rows.Count > 0)
                {
                    Int32 count = 1;
                    foreach (DataRow row in dtbusreg.Rows)
                    {
                        BusinessEntities bussiness = new BusinessEntities();
                        bussiness.UserCount = count;
                        bussiness.strClass = Convert.ToString(row["STD"]);
                        bussiness.BatchCode = Convert.ToString(row["Batch"]);
                        bussiness.RollNumber = Convert.ToInt32(row["roll_number"]);
                        bussiness.Name = Convert.ToString(row["Name"]);
                        bussiness.StudentCode = Convert.ToString(row["Code"]).Trim();
                        bussiness.Date = Convert.ToString(row["registrationdate"]).Trim();
                        bussiness.Destination = Convert.ToString(row["DanceType"]);
                        bussiness.Amount = Convert.ToDecimal(row["DanceFee"]);
                        GrandTotal += Convert.ToDecimal(row["DanceFee"] == DBNull.Value ? 0 : row["DanceFee"]);
                        bussiness.GrandTotal = GrandTotal;
                        //bussiness.Source = Convert.ToString(row["source"]);
                        bussiness.ContactNo = Convert.ToString(row["Self_Moblie_Number"]);
                        count++;
                        ilist.Add(bussiness);

                    }
                }
            }

        }
        catch (Exception)
        {
        }


        return ilist;
    }


    [WebMethod]
    public static void ViewFile()
    {
        try
        {
            OperationClass operation = new OperationClass();
            Reports_DayboardingReport Dayboardingreport = new Reports_DayboardingReport();
            DataTable dtadmission = (DataTable)HttpContext.Current.Session["dtbusregistration"];
            //-= operation.createhtmlFeecol(dtadmission, "FeeCollectionRegister", "Fee Collection Register", 0);
            Dayboardingreport.createhtmlFeecol(dtadmission, "Studentdayboardingregister", "Day Boarding Register", 0);
        }
        catch (Exception)
        {
            throw;
        }

    }

    public void createhtmlFeecol(DataTable dt, string FileName, string HearderName, Int32 MinusColumn)
    {
        try
        {
            string date = (string)HttpContext.Current.Session["date"];
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<div style='width:100%'>");
            Int32 columncount = dt.Columns.Count - MinusColumn;
            decimal TotalFee = 0;
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; margin:0px auto; width:80%; font-family:Calibri; background:white;'> <TR>");
            decimal TotalPaid = 0, amount = 0, Tuition = 0, Term = 0, Cheque = 0, Cash = 0, Totalpaid = 0;
            if (dt.Rows.Count <= 65536)
            {
                Int32 count = 1;
                int m = 28;
                int ma = 1;
                sb.Append("<TD colspan='" + dt.Columns.Count + "'>");
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                sb.Append("<div align='center' style='width:900px; font-family:algerian;'><font size='4px'>" + SchoolName + "</font></div>");
                //-=-sb.Append("<div align='center' style='width:900px;'><font size='3px'><b>" + HearderName + "-" + date + "</b></font></div>");
                sb.Append("<div align='center' style='width:100%;font-weight:bold;font-size:11pt; font-family:calibri;'>" + HearderName + ":-" + DateTime.Today.ToString("dd/MM/yyyy") + "</div>");
                //sb.Append("<div align='center' style='width:900px;'><font size='4px'>" + date + "</font></div>");
                sb.Append("</td></TR><TR>");

                sb.Append("<Td align='center'><B>Sr.No</B></Td>");
                sb.Append("<Td align='center'><B>Student Code</B></Td>");
                sb.Append("<Td align='center'><B>Student Name</B></Td>");
                sb.Append("<Td align='center'><B>Standard/Division</B></Td>");
                sb.Append("<Td align='center'><B>Roll Number</B></Td>");
               
                sb.Append("<Td align='center'><B>Registration Date</B></Td>");
                sb.Append("<Td align='center'><B>Boarding Type</B></Td>");
                sb.Append("<Td align='center'><B>Boarding Fee</B></Td>");
                sb.Append("<Td align='center'><B>Contact No.</B></Td>");
                sb.Append("</TR>");

                foreach (DataRow row in dt.Rows)
                {
                    sb.Append("<TR>");
                    //sb.Append("<Td align='center'><b>" + row["Sr.No"] + "</b>");
                    sb.Append("<Td align='left'><b>" + count + "</b>");
                    sb.Append("<Td align='left'><b>" + row["Code"] + "</b>");
                    sb.Append("<Td align='left'><b>" + row["Name"] + "</b>");
                    sb.Append("<Td align='center'><b>" + row["Std"] + "</b>");
                    sb.Append("<Td align='center'><b>" + row["roll_number"] + "</b>");
                    
                    sb.Append("<Td align='left'><b>" + row["registrationdate"] + "</b>");
                    sb.Append("<Td align='left'><b>" + row["DanceType"] + "</b>");
                    sb.Append("<Td align='right'><b>" + row["DanceFee"] + "</b>");
                    sb.Append("<Td align='right'><b>" + row["Self_Moblie_Number"] + "</b>");

                    TotalFee += Convert.ToDecimal(Convert.ToString(row["DanceFee"]) == "" ? "0.00" : row["DanceFee"]);
                        
                    sb.Append("</TR>");
                    count++;
                }

                sb.Append("<TR>");
                sb.Append("<Td align='center' colspan='7'><b>Total</b></Td>");
                //sb.Append("<Td align='right'><b>" + count + "</b></Td>");
                sb.Append("<Td align='right'><b>" + TotalFee + "</b></Td>");
                sb.Append("<Td align='right'></Td>");

                sb.Append("</TR>");
                //sb.Append("</TR>");
                sb.Append("</Table>");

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

    [WebMethod]
    public static string GetAcadmicyear()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        DataTable dt = new DataTable();

        string qry = string.Format(@"select CompanyCode,acadmicyear from tblcompanymaster ORDER BY CompanyCode;");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }
}