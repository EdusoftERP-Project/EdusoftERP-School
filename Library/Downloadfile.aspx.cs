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
using System.Text;

public partial class Reports_Downloadfile : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        HttpContext.Current.Request.Cookies.Clear();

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
            // EnableViewState = false;
            //Set Fonts 
            context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
            context.Response.Write("<BR><BR><BR>");
            //Sets the table border, cell spacing, border color, font of the text, background, 
            //foreground, font height 
            OperationClass operation = new OperationClass();
            //string CollegeName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            //context.Response.Write("<div align='center'  style='width:100%;'><font size='7'>" + CollegeName + "</font></div>");
            //context.Response.Write("<div align='center'  style='width:100%;'><font size='5'>" + Convert.ToString(Request.QueryString["Heading"]) + "</font></div>");

            //if (Convert.ToString(dt.Rows[0]["class"]) == "11" || Convert.ToString(dt.Rows[0]["class"]) == "12")
            //{
            //    context.Response.Write("<Td align='center'  >");
            //    context.Response.Write("<span style='font-size:12pt; font-family:algerian; align='center'>NABAJYOTI CHARITABLE TRUST'S</span><br/>");
            //    context.Response.Write("<span style='font-size:14.0pt; font-family:Cooper Black; align='center'>ORISSA ENGINEERING COLLEGE</span>");

            //    context.Response.Write("<Td align='center'>");
            //    context.Response.Write("<TR style='font-size:11.0pt; font-family:Calibri; div align='center'><br/>NABAJYOTI VIHAR, NIJIGARH KURKI, POST HARIRAJPUR, JATNI,<br/> BHUBANESHWAR, ODISHA 752050");
            //    context.Response.Write("&nbsp;&nbsp;&nbsp;TEL NO.: 06758 239 723</TR></Td></Tr>");
            //    context.Response.Write("</Td></Tr></TABLE>");
            //    context.Response.Write("</header>");
            //    // sb.Append("<tr><Td align='center'><font style='font-size:12.0pt; font-family:algerian;'><font style='font-size:14.0pt; font-family:Cooper Black;'>" + Convert.ToString(dt.Rows[0]["Collegename"]) + "</font></br><font>" + Convert.ToString(dt.Rows[0]["Address"]) + "</font></td></tr>");
            ////}
            ////else
            ////{

                context.Response.Write("<Td align='center'>");
                context.Response.Write("<center><span style='font-size:12pt; font-family:algerian; align='center'>NABAJYOTI CHARITABLE TRUST'S</span><br/>");
                context.Response.Write("<span style='font-size:16pt; font-family:Cooper Black; align='center'>ORISSA ENGINEERING COLLEGE</span>");

                context.Response.Write("<tr><td align='center'><span style='font-size:11.0pt; font-family:Calibri; div align='center'><br/>NABAJYOTI VIHAR, NIJIGARH KURKI, POST HARIRAJPUR, JATNI,<br/> BHUBANESHWAR, ODISHA 752050");
                context.Response.Write("&nbsp;&nbsp;&nbsp;TEL NO.: 06758 239 723</span></center></Td>");
                context.Response.Write("</Td></Tr></TABLE>");
                context.Response.Write("</header>");
            //}
            Hashtable htEmpInformaiton = (Hashtable)HttpContext.Current.Session["BatchFor"];
            if (HttpContext.Current.Session["BatchFor"] != null)
            {
                context.Response.Write("<tr><td align='center'><span style='font-size:11.0pt; font-family:Calibri; div align='center'><br/><br/><B>DATE WISE ATTENDANCE REGISTOR</B><br/><br/></Td></Tr>");
                context.Response.Write("<tr style='border:0'><td colspan='26'style='border-right:0px;'>"); context.Response.Write("<div align='left' style='width:4  0%;'><font size='3px'><b>" + htEmpInformaiton["BatchFor"].ToString() + "</b><b> Div:" + htEmpInformaiton["div"].ToString() + "</b> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<b>" + htEmpInformaiton["MONTH"].ToString() + "</b></font></div>");
                //  sb.Append("</td><td align='right'style='border-left:0px; border-right:0px;'><div align='left' style='width:70%;'><font size='3px'><b>" + htEmpInformaiton["MONTH"].ToString() +" </b></font></div></td></tr>");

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
                    //Write in new column 
                    context.Response.Write("<Td>");
                    //Get column headers  and make it as bold in excel columns 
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
}