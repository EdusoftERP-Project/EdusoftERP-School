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
using System.IO;
using System.Text;

public partial class HR_StaffCallectionReport : System.Web.UI.Page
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


        DataTable dtview = (DataTable)HttpContext.Current.Session["dt1"];

        if (Request.QueryString["Name"] == "Staff Cancellation Report")
            normalexcelfileCancellationReport(dtview, "Staff Cancellation Report", "Staff Cancellation Report");

    }
    [WebMethod]
    public static List<BusinessEntities> InsetMethod(string startdate, string enddate)
    {

        string selectStatement = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();


        try
        {
            string condition = "", orderClause = "";
            DataTable dta = new DataTable();
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();
            string date = startdate + "-" + enddate;
            HttpContext.Current.Session["date"] = date;

            if (startdate != "" && enddate == "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                condition = condition + "   DATEDIFF(d,convert(varchar,CancelledDate,101),'" + startdate + "')=0";

            }
            if (startdate != "" && enddate != "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");

                condition = condition + "   DATEDIFF(d,convert(varchar,CancelledDate,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,CancelledDate,101),'" + enddate + "')>=0";

            }

            selectStatement = string.Format(@"Select Convert(varchar,CancelledDate,103)Date,Staff_ID as 'Staff ID',Designation,Name as 'Staff Name',upper(Cancelledremarks) AS 'Reason For Left' from tbl_HRSTaffnew where {0}
             AND acadmic_year={1} and isnull(iscancelled,0)=1 ", condition, HttpContext.Current.Session["YEAR"]);

          
            DataTable dt = operation.GetTable4Command(selectStatement);

            HttpContext.Current.Session["dt1"] = dt;

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Date = Convert.ToString(row["Date"]);
                    bussiness.ID = Convert.ToInt32(row["Staff ID"]);
                    bussiness.Destination = Convert.ToString(row["Designation"]).ToUpper();
                    bussiness.Name = Convert.ToString(row["Staff Name"]).ToString().ToUpper();
                    bussiness.Remarks = Convert.ToString(row["Reason For Left"]);
             
                    ilist.Add(bussiness);
                }
            }

            createhtml(dt, "StaffLeftReport", "Staff Left Report", 0);
        }
        catch (Exception ex)
        {
        }

        return ilist;
    }

    public static string MakeImageSrcData(string filename)
    {
        FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);
        byte[] filebytes = new byte[fs.Length];
        fs.Read(filebytes, 0, Convert.ToInt32(fs.Length));
        return "data:image/png;base64," +
          Convert.ToBase64String(filebytes, Base64FormattingOptions.None);
    }

    public static void createhtml(System.Data.DataTable dt, string FileName, string HearderName, Int32 MinusColumn)
    {
        try
        {
            string date = (string)HttpContext.Current.Session["date"];
            StringBuilder sb = new StringBuilder();


            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:10.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR style='border:1px solid black;'>");
         
            Int32 columncount = dt.Columns.Count - MinusColumn;
            if (dt.Rows.Count <= 65536)
            {
                sb.Append("<TD style='border:1px solid black;' colspan='" + columncount + "'>");
                sb.Append("<header valign='top'>");
                sb.Append("<Table border='0' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");
                sb.Append("<Tr><Td align='right' style='margin-top:0px; width:200px;' rowspan='3' colspan='3'>");

                sb.Append("<img style='width:95px;margin-top:0px;height:90px;padding-right: 60px' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                OperationClass operation = new OperationClass();

                DataTable qry = operation.GetTable4Command(string.Format(@"SELECT CompanyName,Address,phonenumber FROM tblcompanymaster WHERE CompanyCode = {0};", Convert.ToString(HttpContext.Current.Session["Year"].ToString())));


                sb.Append("<Td align='left' style='padding-left: 50px;'>");
              
                sb.Append("<div style='font-family:book antiqua;font-weight:bold; color:blue; font-size: 15px;MARGIN-LEFT: -60px; text-transform: uppercase;'><h3>" + qry.Rows[0]["CompanyName"] + "</h3></div>");
                sb.Append("<div style='font-family:book antiqua;font-weight:bold; font-size:10.5px; line-height: 0.0;MARGIN-LEFT: -60px; padding-right: 60px;text-transform: uppercase;'><h3>" + qry.Rows[0]["Address"] + "</h3></div>");
                sb.Append("<div style='font-family:book antiqua;font-weight:bold; font-size:10.5px; MARGIN-LEFT: -60px;'><h3>TEL NO.:" + qry.Rows[0]["phonenumber"] + "</h3></div>");

                sb.Append("</table>");
                sb.Append("</header>");
                //}
                Hashtable htEmpInformaiton = (Hashtable)HttpContext.Current.Session["BatchFor"];
                if (HttpContext.Current.Session["BatchFor"] != null)
                {

                    sb.Append("<tr style='border:1px solid black'><td colspan='26'style='border-right:0px;'>"); sb.Append("<div align='left' style='width:4  0%;'><font size='3px'><b>" + htEmpInformaiton["BatchFor"].ToString() + "</b><b> Div:" + htEmpInformaiton["div"].ToString() + "</b> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<b>" + htEmpInformaiton["MONTH"].ToString() + "</b></font></div>");
                    
                }
                sb.Append("<tr><td style='text-align:center; font-size:11.5pt; font-family:Book Antiqua;font-weight:Bold;' colspan=" + columncount + ">" + HearderName + "</td></tr>");
                sb.Append("<tr style='border:1px solid black;'>");
              
                for (Int32 z = 0; z < columncount; z++)
                {
                 
                    sb.Append("<Td style='border:1px solid black;'>");
           
                    sb.Append("<B>");
                    sb.Append(dt.Columns[z].ColumnName);
                    sb.Append("</B>");
                    sb.Append("</Td>");
                }
                sb.Append("</TR>");
                foreach (DataRow row in dt.Rows)
                {
                    sb.Append("<TR style='border:1px solid black;'>");
                    for (int i = 0; i <= columncount - 1; i++)
                    {
                        sb.Append("<Td style='border:1px solid black;'>");
                        sb.Append(row[i].ToString());
                        sb.Append("</Td>");
                    }
                    sb.Append("</TR>");
                }
            }
            sb.Append("</Table>");
            sb.Append("</font>");

            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles//")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles//"));

            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles//") + "/" + FileName + ".html");
            if (ff1.Exists)
                ff1.Delete();
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles//") + FileName + ".html", false);
            sw.WriteLine(sb);
            sw.Close();
            sb = null;


        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    private void normalexcelfileCancellationReport(DataTable dt, string FileName, string HearderName)
    {
        try
        {
            // DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            //  DataTable dt = (DataTable)HttpContext.Current.Session["dt"];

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
                // EnableViewState = false;
                //Set Fonts 
                context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
                context.Response.Write("<BR><BR><BR>");
                //Sets the table border, cell spacing, border color, font of the text, background, 
                //foreground, font height 
                OperationClass operation = new OperationClass();

                context.Response.Write("<Td align='center'>");

                DataTable qry = operation.GetTable4Command(string.Format(@"SELECT CompanyName,Address,phonenumber FROM tblcompanymaster WHERE CompanyCode = {0};", Convert.ToString(HttpContext.Current.Session["Year"].ToString())));


                context.Response.Write("<Td align='left' style='padding-left: 50px;'>");

                context.Response.Write("<div style='font-family:book antiqua;font-weight:bold; color:blue; font-size: 15px; text-transform: uppercase;'><h3>" + qry.Rows[0]["CompanyName"] + "</h3></div>");
                context.Response.Write("<div style='font-family:book antiqua;font-weight:bold; line-height: 0.0; text-transform: uppercase;'><h5>" + qry.Rows[0]["Address"] + "</h5></div>");
                context.Response.Write("<div style='font-family:book antiqua;font-weight:bold;'><h5>TEL NO.:" + qry.Rows[0]["phonenumber"] + "</h5></div>");

                context.Response.Write("</Td></Tr></TABLE>");
                context.Response.Write("</header>");
                //}
                Hashtable htEmpInformaiton = (Hashtable)HttpContext.Current.Session["BatchFor"];
                if (HttpContext.Current.Session["BatchFor"] != null)
                {
                    context.Response.Write("<tr><td align='center'><span style='font-size:11.0pt; font-family:Calibri; div align='center'><br/><br/><B>DATE WISE ATTENDANCE REGISTOR</B><br/><br/></Td></Tr>");
                    context.Response.Write("<tr style='border:0'><td colspan='26'style='border-right:0px;'>"); context.Response.Write("<div align='left' style='width:4  0%;'><font size='3px'><b>" + htEmpInformaiton["BatchFor"].ToString() + "</b><b> Div:" + htEmpInformaiton["div"].ToString() + "</b> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<b>" + htEmpInformaiton["MONTH"].ToString() + "</b></font></div>");

                }

                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
                // Check not to increase number of records more than 65k according to excel,03 
                int coulumncount = 0;
                if (dt.Rows.Count <= 65536)
                {
                    if (Convert.ToString(Request.QueryString["column"]) != "")
                        coulumncount = dt.Columns.Count - Convert.ToInt32(Request.QueryString["column"]);
                    else
                        coulumncount = dt.Columns.Count;
                    for (int z = 0; z < coulumncount; z++)
                    {

                        context.Response.Write("<Td>");

                        context.Response.Write("<B>");
                        context.Response.Write(dt.Columns[z].ColumnName);
                        context.Response.Write("</B>");
                        context.Response.Write("</Td>");
                    }
                    context.Response.Write("</TR>");
                    // Get DataTable Column's Row 
                    foreach (DataRow row in dt.Rows)
                    {
                        //Write in new row 
                        context.Response.Write("<TR>");
                        for (int i = 0; i <= coulumncount - 1; i++)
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
                //context.Response.TransmitFile(Server.MapPath(".")+"\\Report_"+DateTime.Now+".xls");
                context.Response.Flush();
                context.Response.End();
            }


        }

        catch (Exception e)
        {

        }
    }

}