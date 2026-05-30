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
using System.Text;
using System.IO;

public partial class HOSTEL_SecurityDepositeRegister : System.Web.UI.Page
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
    public static string GetYear()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        DataTable dt = new DataTable();

        string qry = string.Format(@"select distinct CompanyCode, acadmicyear from tblcompanymaster order by acadmicyear");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static string DisplayData(string AcadymicYear, string StudentCode, string RoomNo)
    {
        string qry = "";
        string result = "";
        string condition = "";
        OperationClass op = new OperationClass();
        DataTable dt = new DataTable();

        if (StudentCode.ToLower() != "yyy")
        {
            condition += "and d.StudentCode='" + StudentCode + "'";
        }
        if (RoomNo.ToLower() != "yyy")
        {
            condition += "and a.RoomNo='" + RoomNo + "'";
        }

        qry = string.Format(@"select distinct convert(varchar,a.Date,101) as date, a.Surname+' '+a.Name +'  '+ a.FatherName as StudentName, a.StudentCode, a.SecurityFees,a.RoomNo  
from tblhostelregistration a ,tblstudentmaster b ,tbl_Hostelfeeentry d
where  a.StudentCode=d.StudentCode and d.AcadmicYear=a.Year and d.AcadmicYear='{1}' {0}", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), AcadymicYear, RoomNo, StudentCode);

        dt = op.GetTable4Command(qry);
        result = op.ConvertDataTableTojSonString(dt);
        HttpContext.Current.Session["dt1"] = dt;

        //        if(StudentCode == "YYY" || StudentCode == "yyy")
        //        {
        //            qry = string.Format(@"select distinct a.StudentCode, a.Surname+' '+a.Name +'  '+ a.FatherName as name, a.SecurityFees,a.RoomNo, convert(varchar,a.Date,101) as date 
        //from tblhostelregistration a ,tblstudentmaster b ,tbl_Hostelfeeentry d
        //where  a.StudentCode=d.StudentCode and d.AcadmicYear=a.Year and d.StudentCode='{4}'",  condition, Convert.ToInt32(HttpContext.Current.Session["Year"]),  AcadymicYear, RoomNo,StudentCode);

        //            dt = op.GetTable4Command(qry);
        //             result = op.ConvertDataTableTojSonString(dt);
        //            HttpContext.Current.Session["dt1"] = dt;
        //        }

        //        else if ( RoomNo != "YYY")
        //        {
        //            qry = string.Format(@"select distinct a.StudentCode, a.Surname+' '+a.Name +'  '+ a.FatherName as name, a.SecurityFees,a.RoomNo, convert(varchar,a.Date,101) as date 
        //from tblhostelregistration a ,tblstudentmaster b ,tbl_Hostelfeeentry d
        //where  a.StudentCode=d.StudentCode and
        //d.AcadmicYear=a.Year and d.StudentCode='{4}'",  condition, Convert.ToInt32(HttpContext.Current.Session["Year"]),  AcadymicYear, RoomNo,StudentCode);


        //            dt = op.GetTable4Command(qry);
        //             result = op.ConvertDataTableTojSonString(dt);
        //            HttpContext.Current.Session["dt1"] = dt;
        //        }
        //        else
        //        {
        //            qry = string.Format(@"select distinct a.StudentCode, a.Surname+' '+a.Name +'  '+ a.FatherName as name, a.SecurityFees,a.RoomNo, convert(varchar,a.Date,101) as date 
        //from tblhostelregistration a ,tblstudentmaster b ,tbl_Hostelfeeentry d
        //where  a.StudentCode=d.StudentCode and
        //d.AcadmicYear=a.Year and d.StudentCode='{4}'",  condition, Convert.ToInt32(HttpContext.Current.Session["Year"]),  AcadymicYear, RoomNo,StudentCode);
        //            dt = op.GetTable4Command(qry);
        //        }
        //        result = op.ConvertDataTableTojSonString(dt);
        //        HttpContext.Current.Session["dt1"] = dt;

        return result;
    }


    //    public static string DisplayData(string StartDate, string EndDate)
    //    {
    //        string qry = "";
    //        string result = "";
    //        string condition = "";
    //        OperationClass op = new OperationClass();
    //        DataTable dt = new DataTable();

    //        DateTime datestart = new DateTime();
    //        DateTime dateend = new DateTime();
    //        string date = StartDate + "-" + EndDate;
    //        HttpContext.Current.Session["date"] = date;

    //        if (StartDate != "" && EndDate == "")
    //        {

    //            datestart = DateTime.ParseExact(StartDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
    //            StartDate = datestart.ToString("MM/dd/yyyy");
    //            condition = condition + " and  DATEDIFF(d,convert(varchar,c.date,101),'" + StartDate + "')=0";

    //        }
    //        if (StartDate != "" && EndDate != "")
    //        {
    //            datestart = DateTime.ParseExact(StartDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
    //            StartDate = datestart.ToString("MM/dd/yyyy");

    //            dateend = DateTime.ParseExact(EndDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
    //            EndDate = dateend.ToString("MM/dd/yyyy");

    //            condition = condition + " and  DATEDIFF(d,convert(varchar,c.date,101),'" + StartDate + "')<=0 and DATEDIFF(d,convert(varchar,c.date,101),'" + EndDate + "')>=0";

    //        }

    //        qry = string.Format(@"select distinct ROW_NUMBER() OVER (ORDER BY a.name)as 'Sr.No',c.StudentCode as 'Student_Code',
    //a.Name +'  '+ a.Father_Name +'  '+ a.Surname as 'Name',b.RoomNo,b.SecurityDeposite,e.AmountPay,e.RemainingAmt,(select SUM(b.SecurityDeposite)from tblBoarding_RoomMaster b where Academic_year={1}) as'Total1'
    //from tbladmissionfeemaster a,tblBoarding_HostelRegister c ,tblstudentmaster d ,tblBoarding_RoomMaster b,tblBoarding_FeeEntry e  where 
    // lower(applicant_type)!='new' and isnull(iscancelled,0)=0 and a.Applicant_type=c.StudentCode and c.StudentCode=d.Student_Code and c.StudentCode=e.StudentCode and b.ID=e.RoomNo and b.ID=c.RoomNo 
    //and a.acadmic_year={1} {0}", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]));
    //        dt = op.GetTable4Command(qry);
    //        result = op.ConvertDataTableTojSonString(dt);
    //        HttpContext.Current.Session["dt1"] = dt;
    //        return result;
    //    }

    [WebMethod]
    public static void ViewFile()
    {
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt1"];
            createhtmlSecurityDeposite(dtadmission, "SecurityDeposite", "Security Deposite List", 0);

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

    public static string createhtmlSecurityDeposite(DataTable dt, string FileName, string HearderName, Int32 MinusColumn)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            OperationClass operation = new OperationClass();
            string date = (string)HttpContext.Current.Session["date"];
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:10.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");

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

            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR style='border:1px solid black;'>");
            Int32 columncount = dt.Columns.Count - MinusColumn;
            if (dt.Rows.Count <= 65536)
            {
                sb.Append("<TD style='border:1px solid black;' colspan='" + (columncount + 1) + "'>");
                sb.Append("<header valign='top'>");
                sb.Append("<Table border='0' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");
                sb.Append("<Tr><Td align='right' style='margin-top:0px; width:200px;' rowspan='3' colspan='3'>");
                // sb.Append("<img style='width:95px;margin-top:0px;height:90px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/gks_logo10.jpg")) + "\"/></td>");
                sb.Append("<img style='width:95px;margin-top:0px;height:90px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");


                sb.Append("<Td align='left'>");
                sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;&emsp;&emsp;&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/><font style='font-size:11.0pt;text-align:center; font-family:cooper black; marin:0px; color:blue;'>" + Convert.ToString(companyname) + "</font></Td>");
                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:left;'>&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td></Tr>");

                sb.Append("</Td></Tr></TABLE>");
                
                sb.Append("</header>");
                //}
                Hashtable htEmpInformaiton = (Hashtable)HttpContext.Current.Session["BatchFor"];
                if (HttpContext.Current.Session["BatchFor"] != null)
                {

                    sb.Append("<tr style='border:1px solid black'><td colspan='26'style='border-right:0px;'>"); sb.Append("<div align='left' style='width:4  0%;'><font size='3px'><b>" + htEmpInformaiton["BatchFor"].ToString() + "</b><b> Div:" + htEmpInformaiton["div"].ToString() + "</b> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<b>" + htEmpInformaiton["MONTH"].ToString() + "</b></font></div>");
                    //  sb.Append("</td><td align='right'style='border-left:0px; border-right:0px;'><div align='left' style='width:70%;'><font size='3px'><b>" + htEmpInformaiton["MONTH"].ToString() +" </b></font></div></td></tr>");

                }
                sb.Append("<tr><td style='text-align:center; font-size:11.5pt; font-family:Book Antiqua;font-weight:Bold;' colspan=" + (columncount + 1) + ">" + HearderName + "</td></tr>");
                sb.Append("<tr style='border:1px solid black;'>");


                //ForHeader
                sb.Append("<Td style='border:1px solid black;text-align:center;'>SR No</td>");
                for (Int32 z = 0; z < columncount; z++)
                {
                    //Write in new column 
                    sb.Append("<Td style='border:1px solid black;text-align:center;'>");
                    //Get column headers  and make it as bold in excel columns 
                    sb.Append("<B>");
                    sb.Append(dt.Columns[z].ColumnName);
                    sb.Append("</B>");
                    sb.Append("</Td>");
                }
                sb.Append("</TR>");

                int sr = 1;
                // Get DataTable Column's Row 
                foreach (DataRow row in dt.Rows)
                {
                    //Write in new row 
                    sb.Append("<TR style='border:1px solid black;'>");
                    sb.Append("<Td style='border:1px solid black; width:300px '>" + sr + "</td>");
                    for (int i = 0; i <= columncount - 1; i++)
                    {
                        sb.Append("<Td style='border:1px solid black; width:300px;text-align:center'>");
                        sb.Append(row[i].ToString());
                        sb.Append("</Td>");
                    }
                    sb.Append("</TR>");
                    sr++;
                }
            }
            sb.Append("</Table>");
            sb.Append("</font>");


            ;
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