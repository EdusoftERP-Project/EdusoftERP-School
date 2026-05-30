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
using System.IO;
using System.Text;
using System.Globalization;


public partial class HR_Downloadfile_EmpAttendance : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        HttpContext.Current.Request.Cookies.Clear();
        DataTable dt = (DataTable)HttpContext.Current.Session["dtbio"];
        //DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
        //DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
        string month = "", post = "", Class = "13",year = "";
        if (Request.QueryString["month"] != null)
        {
            month = Request.QueryString["month"].ToString();
        }
        if (Request.QueryString["post"] != null)
        {
            post = Request.QueryString["post"].ToString();
        }
        if (Request.QueryString["year"] != null)
        {
            year = Request.QueryString["year"].ToString();
        }
        //if (dt!=null && dt.Rows.Count > 0)
        //{
        //    createhtmlgreensheet(dt, Convert.ToString(Request.QueryString["semester"]), Convert.ToString(Request.QueryString["batchid"]));
        //}
        if (Request.QueryString["name"] != null)
        {
            if (Request.QueryString["name"].ToString() != "")
            {
                if (Request.QueryString["name"].ToString() == "junior")
                {
                    //createhtmlgreensheetjunior_old(dt, batchid, semester);
                }
                else
                {
                    createattendancereport(dt, month, post, year);
                }
            }
        }
    }


    //NK Orginal code is commented below this
    public string createattendancereport(DataTable dta, string month, string post, string year)
    {
        
        OperationClass operation = new OperationClass();
        HttpContext context = HttpContext.Current;
        string HearderName = "ATTENDANCE REPORT";
        string Address = operation.ExecuteScalar4Command(string.Format(@"select address from tblcompanymaster where companycode=7"));
        context.Response.Clear();
        context.Response.ClearContent();
        context.Response.ClearHeaders();
        context.Response.Buffer = true;
        context.Response.ContentType = "application/vnd.ms-excel";
        context.Response.AddHeader("content-disposition", "attachment;filename=Attendancereport.xls");
        context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
        context.Response.Write("<BR>");

        DateTime date1 = DateTime.ParseExact(DateTime.Now.ToString("dd/mm/yyyy"), "dd/mm/yyyy", CultureInfo.InvariantCulture);
        string formattedDate = date1.ToString("MMMM dd,yyyy");
      
        StringBuilder sb = new StringBuilder();

        

        if (dta.Rows.Count <= 65536)
        {
            try
            {
                string monthname = "";
                if (month == "1")
                {
                    monthname = "JANUARY";
                }
                else if (month == "2")
                {
                    monthname = "FEBRUARY";
                }
                else if (month == "3")
                {
                    monthname = "MARCH";
                }
                else if (month == "4")
                {
                    monthname = "APRIL";
                }
                else if (month == "5")
                {
                    monthname = "MAY";
                }
                else if (month == "6")
                {
                    monthname = "JUNE";
                }
                else if (month == "7")
                {
                    monthname = "JULY";
                }
                else if (month == "8")
                {
                    monthname = "AUGUST";
                }
                else if (month == "9")
                {
                    monthname = "SEPTEMBER";
                }
                else if (month == "10")
                {
                    monthname = "OCTOBER";
                }
                else if (month == "11")
                {
                    monthname = "NOVEMBER";
                }
                else if (month == "12")
                {
                    monthname = "DECEMBER";
                }



                context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                context.Response.Write("<Html><head>");
                context.Response.Write("<style type=\"text/css\">");


                context.Response.Write(".tdleft { border: solid 1px; border-left: none;}");
                context.Response.Write(".tdtop { border: solid 1px; border-top: none;}");
                context.Response.Write(".tdtopleft{border: solid 1px; border-left: none;border-top: none;}");
                context.Response.Write(".tdall{border: solid 1px;}");
                context.Response.Write(".tdbottomleft{border: solid 1px; border-bottom: none; border-left: none;}");

                context.Response.Write("</style>");
                context.Response.Write("</head>");

                context.Response.Write("<div style='font-size: 15.0px; font-family:Calibri; border: 0px; border-style: solid;' >");
                context.Response.Write("<div align='center' style='margin-bottom: 5px; margin-top: 5px; margin-right:10px;margin-left:10px;'>");
                context.Response.Write("<div align='center' style='width:100%;'><Table border='0' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");

                context.Response.Write("<tr><td colspan='30' align='center' style='font-size:10.0pt; font-family:Cooper Black;font=weight:bold;'>UPANAGAR SHIKSHAN MANDAL'S</td></tr>");
                context.Response.Write("<Tr><Td rowspan='4'>");
                context.Response.Write("<img style='width:80px;height:80px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                context.Response.Write("<Td align='center' colspan='30'><font style='font-size:18.0pt; font-family:Cooper Black;'>KAMLA RAHEJA VIDYANIDHI INSTITUTE FOR ARCHITECTURE AND ENVIRONMENTAL STUDIES</font></td>");
                context.Response.Write("</tr>");
                context.Response.Write("<tr>");
                context.Response.Write("<td colspan='30' align='center'><b>Attendance Report of " + monthname + " - " + year + " " + (post == "YYY" ? " of all Posts" : " for the post of " + post) + "</b></td>");
                context.Response.Write("</tr>");
                context.Response.Write("</table>");

                context.Response.Write("<table border='1' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; width:100%; background:white; table-layout:fixed;'>");
                context.Response.Write("<tr>");
                context.Response.Write("<td>SR.NO</td>");
                context.Response.Write("<td>Staff ID</td>");
                context.Response.Write("<td>Name</td>");
                if (dta.Rows.Count > 0)
                {
                    int columnlimit = dta.Columns.Count - 4;
                    for (int z = 1; z <= columnlimit; z++)
                    {
                        context.Response.Write("<td align='center'>" + z + "</td>");
                    }
                    context.Response.Write("<td>Total</td>");
                    context.Response.Write("</tr>");

                    int count = 0;

                    for (int z = 0; z < dta.Rows.Count; z++)
                    {
                        int columnlimitdata = dta.Columns.Count - 2;
                        count++;
                        context.Response.Write("<tr>");
                        context.Response.Write("<td>" + count + "</td>");
                        for (int y = 1; y <= columnlimitdata; y++)
                        {
                            if (y >= 3)
                            {
                                string time = Convert.ToString(dta.Rows[z][y]);
                                if (time != "")
                                {
                                    string[] tokens = time.Split('-');
                                    string inttime = tokens[0];
                                    string outtime = tokens[1];
                                    context.Response.Write(@"<td>" + inttime + "<br/>" + outtime + "</td>");
                                }
                                else
                                {
                                    context.Response.Write("<td>" + dta.Rows[z][y] + "</td>");
                                }
                            }
                            else
                            {
                                context.Response.Write("<td>" + dta.Rows[z][y] + "</td>");
                            }
                        }
                        context.Response.Write("<td align='left'>" + dta.Rows[z]["Total"] + "</td>");
                        context.Response.Write("</tr>");
                    }
                }
                context.Response.Write("</table>");
            }
            catch (Exception ex)
            {

                throw;
            }
            context.Response.Flush();
            context.Response.End();



            return "Attendancereport.xls";
        }
        return "Attendancereport.xls";
    }


    public static string MakeImageSrcData(string filename)
    {
        FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);
        byte[] filebytes = new byte[fs.Length];
        fs.Read(filebytes, 0, Convert.ToInt32(fs.Length));
        return "data:image/png;base64," +
          Convert.ToBase64String(filebytes, Base64FormattingOptions.None);
    }

}