using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Globalization;
using System.IO;
using System.Text;

public partial class Hostel_Concession : System.Web.UI.Page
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

    }

    [WebMethod]
    public static string DisplayData(string StudentCode, string RoomNo)
    {
        string qry = "";
        string result = "";
        OperationClass op = new OperationClass();
        DataTable dt = new DataTable();

        if (StudentCode == "yyy" || StudentCode == "YYY" && RoomNo == "YYY" || RoomNo == "yyy")
        {
            qry = string.Format(@" select distinct  a.RoomNo,b.StudentCode ,a.Surname+' '+a.Name+' '+a.FatherName as name ,
 (select  sum(Concession)  from tbl_HostelFeeEntry where a.StudentCode=b.StudentCode and a.StudentCode=c.StudentCode ) HostelConcession,
(select  sum(Concession)  from tbl_MessFeeEntry where  a.StudentCode=b.StudentCode and a.StudentCode=c.StudentCode)MessConcession
from tblhostelregistration a , tbl_HostelFeeEntry b,tbl_MessFeeEntry c
where a.StudentCode=b.StudentCode and a.StudentCode=c.StudentCode 

and a.year=b.acadmicyear and a.year=c.acadmicyear and a.Acadmic_Year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            dt = op.GetTable4Command(qry);
        }

        else if (StudentCode == "yyy" || StudentCode == "YYY")
        {
            qry = string.Format(@"select a.RoomNo,b.StudentCode ,a.Surname+' '+a.Name+' '+a.FatherName as name , b.Concession as HostelConcession,c.Concession as MessConcession
from tblhostelregistration a , tbl_HostelFeeEntry b,tbl_MessFeeEntry c
where a.StudentCode=b.StudentCode and a.StudentCode=c.StudentCode and a.year=b.acadmicyear and a.year=c.acadmicyear  and a.RoomNo={1} and b.Concession!=0", Convert.ToInt32(HttpContext.Current.Session["Year"]), RoomNo);
            dt = op.GetTable4Command(qry);
        }
        else
        {
            qry = string.Format(@" select a.RoomNo,b.StudentCode ,a.Surname+' '+a.Name+' '+a.FatherName as name , b.Concession as HostelConcession,c.Concession as MessConcession
from tblhostelregistration a , tbl_HostelFeeEntry b,tbl_MessFeeEntry c
where a.StudentCode=b.StudentCode and a.year=b.acadmicyear and a.year=c.acadmicyear and  b.StudentCode=c.studentcode
  and a.StudentCode='55' and b.Concession!=0 and  c.Concession!=0", Convert.ToInt32(HttpContext.Current.Session["Year"]), StudentCode, RoomNo);
            dt = op.GetTable4Command(qry);
        }

        result = op.ConvertDataTableTojSonString(dt);

        HttpContext.Current.Session["dt1"] = dt;
        return result;
    }

    [WebMethod]
    public static void ViewFile()
    {
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt1"];
            createhtmlConcessionList(dtadmission, "ConcessionList", "Concession  List", 0);

        }
        catch (Exception ex)
        {

            throw;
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

    public static string createhtmlConcessionList(DataTable dt, string FileName, string HearderName, Int32 MinusColumn)
    {
        try
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:10.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR style='border:1px solid black;'>");
            Int32 columncount = dt.Columns.Count - MinusColumn;

            if (dt.Rows.Count <= 65536)
            {
                sb.Append("<TD style='border:1px solid black;' colspan='" + columncount + "'>");
                OperationClass operation = new OperationClass();
                string select = string.Format(@"select * from tblcompanymaster   where isselected ='1'");
                DataTable dt1 = operation.GetTable4Command(select);
                DataTable orgdt = operation.GetTable4Command("Select * from tblOrgMaster");
                string companyname = Convert.ToString(dt1.Rows[0]["CompanyName"]);

                string address = Convert.ToString(dt1.Rows[0]["Address"]);
                var str = address.Split(','); string a = "", b = "";
                for (int ie = 0; ie < str.Length; ie++)
                {
                    if (ie > 2)
                        b = b + " " + str[ie];
                    else if (ie < 3)
                        a = a + " " + str[ie];
                }
                //string CollegeName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                //sb.Append("<div align='center' style='colour:#ffffff; border:1px solid black;'><font size='5px'>" + CollegeName + "</font></div>");

                sb.Append("<header valign='top'>");
                sb.Append("<Table border='0' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");
                sb.Append("<Tr><Td align='left' style='margin-top:0px; width:160px;' rowspan='3' colspan='1'>");
                sb.Append("<img style='width:115px;margin-top:0px;height:110px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                //OperationClass operation = new OperationClass();

                sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;&emsp;&emsp;&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/><font style='font-size:11.0pt;text-align:center; font-family:cooper black; marin:0px; color:blue;'>" + Convert.ToString(companyname) + "</font></Td>");
                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:left;'>&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td></Tr>");
               

                sb.Append("</Td></Tr></TABLE>");
                sb.Append("</header>");
                sb.Append("<div align='center' style='width:100%; color:black; border:1px solid black;'><font size='5px'>" + HearderName + "</font></div>");

                sb.Append("</td></TR>");

                sb.Append("<tr style='border:1px solid black;'>");
                for (Int32 z = 0; z < columncount ; z++)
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
                    for (int i = 0; i < columncount ; i++)
                    {
                        sb.Append("<Td style='border:1px solid black;'>");
                        sb.Append(row[i].ToString());
                        sb.Append("</Td>");
                    }
                    sb.Append("</TR>");
                }
                //  sb.Append("<TR><td colspan='4' style='border:1px solid black; text-align:center;'>");
                //  sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman; text-align='center'>Total Amount" + "</font> </td>");
                //  sb.Append("<td colspan='3'>" + Convert.ToString(dt.Rows[0]["Total1"]).ToUpper() + "</td>");
            }
            sb.Append("</Table>");
            sb.Append("</font>");
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));

            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + "/" + FileName + ".html");
            if (ff1.Exists)
                ff1.Delete();
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
            sw.WriteLine(sb);
            sw.Close();
            sb = null;


        }
        catch (Exception ex)
        {
            throw ex;
        }
        return FileName + ".html";
    }


}