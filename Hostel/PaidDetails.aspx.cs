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

public partial class HOSTEL_PaidDetails : System.Web.UI.Page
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
    public static string DisplayData(string StartDate, string EndDate, string RoomNo, string StudentCode)
    {
        string qry = "";
        string result = "";
        string condition = "";
        OperationClass op = new OperationClass();
        DataTable dt = new DataTable();

        DateTime datestart = new DateTime();
        DateTime dateend = new DateTime();
        string date = StartDate + "-" + EndDate;
        HttpContext.Current.Session["date"] = date;


        if (StartDate != "" && EndDate == "")
        {

            datestart = DateTime.ParseExact(StartDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            StartDate = datestart.ToString("MM/dd/yyyy");
            condition = condition + " and  DATEDIFF(d,convert(varchar,date,101),'" + StartDate + "')=0";

        }
        if (StartDate != "" && EndDate != "")
        {
            datestart = DateTime.ParseExact(StartDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            
            StartDate = datestart.ToString("MM/dd/yyyy");

            dateend = DateTime.ParseExact(EndDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
           EndDate = dateend.ToString("MM/dd/yyyy");
 condition = condition + " and  DATEDIFF(d,convert(varchar,c.createdon,101),'" + StartDate + "')<=0 and DATEDIFF(d,convert(varchar,c.createdon,101),'" + EndDate + "')>=0";
        }

        if ((StudentCode == "YYY" || StudentCode == "YYY") && (RoomNo == "YYY" || RoomNo == "yyy"))
        {
            qry = string.Format(@"select distinct convert(varchar,a.Date,103) as Date, a.StudentCode, a.Name +' '+ a.Surname as Name,
 a.RoomNo	  ,c.receiptamount PaidFee,c.remaining   Balence
from tblhostelregistration a ,tblBoarding_RoomMaster b, tbl_Hostelfeeentry c ,  tblstudentmaster d
where c.StudentCode=a.StudentCode  and c.AcadmicYear=a.Year {1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);
            dt = op.GetTable4Command(qry);
            result = op.ConvertDataTableTojSonString(dt);
            HttpContext.Current.Session["dt1"] = dt;


        }
        else if (RoomNo != "YYY" && StudentCode == "YYY")
        {
            qry = string.Format(@"select distinct convert(varchar,a.Date,103) as Date, a.StudentCode,  a.Name +' '+ a.Surname as Name,
 a.RoomNo	  ,c.receiptamount PaidFee,c.remaining   Balence
from tblhostelregistration a ,tblBoarding_RoomMaster b, tbl_Hostelfeeentry c ,  tblstudentmaster d
where c.AcadmicYear={0} and  a.TotalFees=b.Total  and d.Student_Code=a.StudentCode   and a.RoomNo={2}", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, RoomNo);
            dt = op.GetTable4Command(qry);
            result = op.ConvertDataTableTojSonString(dt);
            HttpContext.Current.Session["dt1"] = dt;
        }
        else if (RoomNo == "YYY" && StudentCode != "YYY")
        {
            qry = string.Format(@"select distinct convert(varchar,a.Date,103) as Date, a.StudentCode,  a.Name +' '+ a.Surname as Name,
 a.RoomNo	 ,c.receiptamount PaidFee,c.remaining   Balence
from tblhostelregistration a ,tblBoarding_RoomMaster b, tbl_Hostelfeeentry c ,  tblstudentmaster d
where c.Acadmicyear={1} and  a.TotalFees=b.Total and c.NetFee=b.Total    and  
d.Student_Code=a.StudentCode and
c.StudentCode='{2}' {0}", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), StudentCode);
            dt = op.GetTable4Command(qry);
            result = op.ConvertDataTableTojSonString(dt);
            HttpContext.Current.Session["dt1"] = dt;
        }

        else if (RoomNo == "YYY" || RoomNo == "YYY")
        {
            qry = string.Format(@"select distinct convert(varchar,a.Date,103) as Date, a.StudentCode, a.Surname +' '+ a.Name +' '+ a.FatherName as Name,
 a.RoomNo	 ,c.receiptamount PaidFee,c.remaining   Balence
from tblhostelregistration a ,tblBoarding_RoomMaster b, tbl_Hostelfeeentry c ,  tblstudentmaster d
where c.Acadmicyear={1} and  a.TotalFees=b.Total and c.NetFee=b.Total    and  
d.Student_Code=a.StudentCode and
c.StudentCode='{2}' {0}", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), StudentCode);
            dt = op.GetTable4Command(qry);
            result = op.ConvertDataTableTojSonString(dt);
            HttpContext.Current.Session["dt1"] = dt;
        }
        else
        {
            qry = string.Format(@"select distinct convert(varchar,a.Date,103) as Date, a.StudentCode, a.Surname +' '+ a.Name +' '+ a.FatherName as Name,
 a.RoomNo	  ,c.receiptamount PaidFee,c.remaining   Balence
from tblhostelregistration a ,tblBoarding_RoomMaster b, tbl_Hostelfeeentry c ,  tblstudentmaster d
where a.StudentCode=c.StudentCode and c.Acadmicyear={1}  {0} and d.Student_Code=a.StudentCode and c.StudentCode={2} and a.RoomNo={3}",
condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), StudentCode, RoomNo);
            dt = op.GetTable4Command(qry);
            result = op.ConvertDataTableTojSonString(dt);
            HttpContext.Current.Session["dt1"] = dt;
        }
//        if ((StudentCode == "YYY" || StudentCode == "YYY") && (RoomNo == "YYY" || RoomNo == "yyy"))
//        {
//            qry = string.Format(@"select distinct convert(varchar,a.Date,103) as Date, a.Surname +' '+ a.Name +' '+ a.FatherName as Name, 
//a.StudentCode, c.ReceiptNo,
//a.TotalFees,c.Concession, c.NetFee, c.FeePaid, a.RoomNo,convert(varchar,c.CreatedOn,103) as Date from tblhostelregistration a , tbl_Hostelfeeentry c 
//where c.StudentCode=a.StudentCode  and c.AcadmicYear=a.Year  ", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);
//            dt = op.GetTable4Command(qry);
//            result = op.ConvertDataTableTojSonString(dt);
//            HttpContext.Current.Session["dt1"] = dt;


//        }
//        // If StudentCode is 'YYY'
//        else if (StudentCode == "YYY" || StudentCode == "YYY")
//        {
//            qry = string.Format(@"select distinct convert(varchar,a.Date,103) as Date, a.Surname +' '+ a.Name +' '+ a.FatherName as Name, a.StudentCode, 
//a.TotalFees,c.Concession, c.NetFee, c.FeePaid, a.RoomNo
//from tblhostelregistration a , tbl_Hostelfeeentry c 
//where c.AcadmicYear=a.Year  and   a.StudentCode=c.StudentCode and RoomNo='{2}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, RoomNo);
//            dt = op.GetTable4Command(qry);
//            result = op.ConvertDataTableTojSonString(dt);
//            HttpContext.Current.Session["dt1"] = dt;
//        }

//        // if Room no is 'YYY'
//        //else if (RoomNo == "YYY" || RoomNo == "YYY")
//        //{ }
//        else if (RoomNo == "YYY" || RoomNo == "YYY")
//        {
//            qry = string.Format(@"select distinct convert(varchar,a.Date,103) as Date, a.Surname +' '+ a.Name +' '+ a.FatherName as Name, a.StudentCode, 
//a.TotalFees,c.Concession, c.NetFee, c.FeePaid, a.RoomNo
//from tblhostelregistration a , tbl_Hostelfeeentry c 
//where c.AcadmicYear=a.Year  and   a.StudentCode=c.StudentCode and RoomNo='{0}'", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), StudentCode);
//            dt = op.GetTable4Command(qry);
//            result = op.ConvertDataTableTojSonString(dt);
//            HttpContext.Current.Session["dt1"] = dt;
//        }
//        else
//        {
//            qry = string.Format(@"select distinct convert(varchar,a.Date,103) as Date,a.Surname +' '+ a.Name +' '+ a.FatherName as Name,  a.StudentCode, 
//a.TotalFees,c.Concession, c.NetFee, c.FeePaid, a.RoomNo
//from tblhostelregistration a , tbl_Hostelfeeentry c 
//where c.AcadmicYear=a.Year  and   a.StudentCode=c.StudentCode and RoomNo='{0}' ",
//condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), StudentCode, RoomNo);
//            dt = op.GetTable4Command(qry);
//            result = op.ConvertDataTableTojSonString(dt);
//            HttpContext.Current.Session["dt1"] = dt;
//        }
        return result;
    }

    // MESS--------------------------------
    [WebMethod]
    public static string DisplayDataMess(string StartDate1, string EndDate1, string StudentCode1)
    {
        string qry = "";
        string result = "";
        string condition = "";
        OperationClass op = new OperationClass();
        DataTable dt = new DataTable();

        DateTime datestart = new DateTime();
        DateTime dateend = new DateTime();
        string date = StartDate1 + "-" + EndDate1;
        HttpContext.Current.Session["date"] = date;


        if (StartDate1 != "" && EndDate1 == "")
        {

            datestart = DateTime.ParseExact(StartDate1, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            StartDate1 = datestart.ToString("MM/dd/yyyy");
            condition = condition + " and  DATEDIFF(d,convert(varchar,date,101),'" + StartDate1 + "')=0";

        }
        if (StartDate1 != "" && EndDate1 != "")
        {
            datestart = DateTime.ParseExact(StartDate1, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);

            StartDate1 = datestart.ToString("MM/dd/yyyy");

            dateend = DateTime.ParseExact(EndDate1, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);

            EndDate1 = dateend.ToString("MM/dd/yyyy");


            condition = condition + " and  DATEDIFF(d,convert(varchar,c.createdon,101),'" + StartDate1 + "')<=0 and DATEDIFF(d,convert(varchar,c.createdon,101),'" + EndDate1 + "')>=0";
        }


        if (StudentCode1 == "YYY" || StudentCode1 == "YYY")
        {
            qry = string.Format(@"select distinct convert(varchar,c.CreatedOn,103) as Date,c.ReceiptNo, a.StudentCode, a.Surname +' '+ a.Name +' '+ a.FatherName as Name, 
  c.receiptamount FeePaid  ,c.remaining Remaining
from tblMessregistration a , tblstudentmaster b , tbl_MessFeeEntry c 
where c.StudentCode=a.StudentCode  and c.AcadmicYear=a.Year and  a.StudentCode=b.Student_Code {1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);
            dt = op.GetTable4Command(qry);
            result = op.ConvertDataTableTojSonString(dt);
            HttpContext.Current.Session["dt1"] = dt;


        }

        else
        {
            qry = string.Format(@"select distinct convert(varchar,a.Date,103) as Date, a.StudentCode, a.Surname +' '+ a.Name +' '+ a.FatherName as Name, 
  c.receiptamount FeePaid  ,c.remaining Remaining
from tblMessregistration a ,tblBoarding_RoomMaster b, tbl_MessFeeEntry c , tblstudentmaster d
where a.StudentCode=c.StudentCode and c.AcadmicYear={1}  {0}  and d.Student_Code=a.StudentCode and c.StudentCode={2} ",
condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), StudentCode1);
            dt = op.GetTable4Command(qry);
            result = op.ConvertDataTableTojSonString(dt);
            HttpContext.Current.Session["dt1"] = dt;
        }
        return result;
    }

    //[WebMethod]
    //public static void ViewFile1()
    //{
    //    try
    //    {
    //        OperationClass operation = new OperationClass();
    //        DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt1"];
    //        createhtmlPaidDetails(dtadmission, "FeePaidList", "Fee Paid List", 0);

    //    }
    //    catch (Exception ex)
    //    {

    //        throw;
    //    }

    //}

    //[WebMethod]
    //public static void ViewFile()
    //{
    //    try
    //    {
    //        OperationClass operation = new OperationClass();
    //        DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt1"];
    //        createhtmlPaidDetails(dtadmission, "FeePaidList", "Fee Paid List", 0);

    //    }
    //    catch (Exception ex)
    //    {

    //        throw;
    //    }

    //}

  


    //    # region previous_DisplayData
    //    [WebMethod]
    //    public static string DisplayData(string StartDate, string EndDate,int RoomNo,string StudentCode)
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
    //            StartDate = datestart.ToString("dd/MM/yyyy");

    //            dateend = DateTime.ParseExact(EndDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
    //            EndDate = dateend.ToString("dd/MM/yyyy");

    //            condition = condition + " and  DATEDIFF(d,convert(varchar,c.date,101),'" + StartDate + "')<=0 and DATEDIFF(d,convert(varchar,c.date,101),'" + EndDate + "')>=0";

    //        }


    //        if (StudentCode == "YYY" || StudentCode == "YYY")
    //        {
    //            qry = string.Format(@"select distinct convert(varchar,a.Date,101) as Date, a.StudentCode, a.Surname +' '+ a.Name +' '+ a.FatherName as Name, a.TotalFees,c.AmountPay, c.Concession, c.RemainingAmt, a.RoomNo, d.Self_Moblie_Number as Contact_No
    //from tblhostelregistration a ,tblBoarding_RoomMaster b, tblBoarding_FeeEntry c ,  tblstudentmaster d
    //where c.Academic_year={0} and  a.TotalFees=b.Total and c.Total=b.Total and d.Student_Code=a.StudentCode   {1} and a.RoomNo={2}", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, RoomNo);
    //        dt = op.GetTable4Command(qry);
    //        result = op.ConvertDataTableTojSonString(dt);
    //        HttpContext.Current.Session["dt1"] = dt;


    //            }

    //        else
    //        { 
    //            qry = string.Format(@"select distinct convert(varchar,a.Date,101) as Date, a.StudentCode, a.Surname +' '+ a.Name +' '+ a.FatherName as Name,
    // a.TotalFees,c.AmountPay, c.RemainingAmt, a.RoomNo, d.Self_Moblie_Number as Contact_No
    //from tblhostelregistration a ,tblBoarding_RoomMaster b, tblBoarding_FeeEntry c , tblstudentmaster d
    //where c.Academic_year={1} and  a.TotalFees=b.Total and c.Total=b.Total    and  
    //d.Student_Code=a.StudentCode and
    //c.StudentCode='{3}' {0} and a.RoomNo={2}", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), RoomNo, StudentCode);
    //        dt = op.GetTable4Command(qry);
    //        result = op.ConvertDataTableTojSonString(dt);
    //        HttpContext.Current.Session["dt1"] = dt;
    //        }
    //        return result;
    //    }

    //    [WebMethod]
    //    public static void ViewFile()
    //    {
    //        try
    //        {
    //            OperationClass operation = new OperationClass();
    //            DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt1"];
    //            createhtmlPaidDetails(dtadmission, "FeePaidList", "Fee Paid List", 0);

    //        }
    //        catch (Exception ex)
    //        {

    //            throw;
    //        }

    //    }

    //    # endregion Previous_DisplayData

    //public static string MakeImageSrcData(string filename)
    //{
    //    FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);
    //    byte[] filebytes = new byte[fs.Length];
    //    fs.Read(filebytes, 0, Convert.ToInt32(fs.Length));
    //    return "data:image/png;base64," +
    //      Convert.ToBase64String(filebytes, Base64FormattingOptions.None);
    //}

    //public static string createhtmlPaidDetails(DataTable dt, string FileName, string HearderName, Int32 MinusColumn)
    //{
    //    try
    //    {
    //        StringBuilder sb = new StringBuilder();

    //        sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
    //        sb.Append("<font style='font-size:10.0pt; font-family:Calibri;'>");
    //        sb.Append("<BR><BR><BR>");
    //        sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR style='border:1px solid black;'>");
    //        Int32 columncount = dt.Columns.Count - MinusColumn;
    //        if (dt.Rows.Count <= 65536)
    //        {
    //            decimal GrandAmountPay = 0;
    //            sb.Append("<TD style='border:1px solid black;' colspan='" + columncount + "'>");
    //            OperationClass operation = new OperationClass();
    //             string CollegeName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");

    //            //  sb.Append("<div align='center' style='colour:#ffffff; border:1px solid black;'><font size='5px'>" + CollegeName + "</font></div>");
    //            sb.Append("<header valign='top'>");
    //            sb.Append("<Table border='0' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");
    //            sb.Append("<Tr><Td align='left' style='margin-top:0px; width:160px;' rowspan='3' colspan='1'>");
    //            sb.Append("<img style='width:115px;margin-top:0px;height:110px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/gks_logo10.png")) + "\"/></td>");
    //            //OperationClass operation = new OperationClass();
    //            sb.Append("<Td align='left'>");
    //            //sb.Append("<span style='font-size:11.0pt; font-family:algerian;'>&nbsp;&nbsp;&emsp;&emsp;NABAJYOTI CHARITABLE TRUST'S</span><br/>");
    //            //sb.Append("<span style='font-size:11.5pt; font-family:Book Antiqua;font-weight:Bold;'>KAMLA RAHEJA VIDYANIDHI INSTITUTE FOR</span><br/>");
    //           // sb.Append("<span style='font-size:11.5pt; font-family:Book Antiqua;font-weight:Bold;'>IRIS INTERNATIONAL SCHOOL</span>");
    //            //sb.Append("<Tr><Td align='center'>" + Convert.ToString(dt.Rows[0]["Address"]) + "</Td></Tr>");
    //           // sb.Append("<tr><td align='left'><span style='font-size:11.0pt; font-family:Calibri;'>Nabajyoti Vihar, Nijigarh Kurki, Post Harirajpur, Jatni,<br/>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Bhubaneswar, Odisha 752050</span><br/>");
    //            //sb.Append("<span style='font-size:11.0pt; font-family:Calibri;'>&emsp;&emsp;&emsp;&emsp;&emsp;TEL NO.: 06758 239 723</span></Td></Tr>");
    //            sb.Append("</Td></Tr></TABLE>");
    //            sb.Append("</header>");
    //            sb.Append("<div align='center' style='width:100%; color:black; border:1px solid black;'><font size='5px'>" + HearderName + "</font></div>");



    //            sb.Append("</td></TR>");

    //            sb.Append("<tr style='border:1px solid black;'>");
    //            for (Int32 z = 0; z < columncount - 1; z++)
    //            {
    //                sb.Append("<Td style='border:1px solid black;'>");
    //                sb.Append("<B>");
    //                sb.Append(dt.Columns[z].ColumnName);
    //                sb.Append("</B>");
    //                sb.Append("</Td>");
    //            }
    //            sb.Append("</TR>");
    //            foreach (DataRow row in dt.Rows)
    //            {
    //                sb.Append("<TR style='border:1px solid black;'>");
    //                for (int i = 0; i <= columncount - 2; i++)
    //                {
    //                    sb.Append("<Td style='border:1px solid black;'>");
    //                    sb.Append(row[i].ToString());
    //                    sb.Append("</Td>");
    //                    if (i == 10)
    //                    {
    //                        GrandAmountPay = GrandAmountPay + (Convert.ToDecimal(row[i]));
    //                    }
    //                }
    //                sb.Append("</TR>");
    //            }

    //            sb.Append("<TR><td colspan='6' style='border:1px solid black; text-align:center;'>");
    //            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman; text-align='center'>Total Amount" + "</font> </td>");
    //            sb.Append("<td colspan='6'>" + GrandAmountPay + "</td>");
    //        }
    //        sb.Append("</Table>");
    //        sb.Append("</font>");
    //        if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
    //            Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));

    //        FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + "/" + FileName + ".html");
    //        if (ff1.Exists)
    //            ff1.Delete();
    //        StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
    //        sw.WriteLine(sb);
    //        sw.Close();
    //        sb = null;


    //    }
    //    catch (Exception ex)
    //    {
    //        throw ex;
    //    }
    //    return FileName + ".html";
    //}


    [WebMethod]
    public static void ViewFile()
    {
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt1"];
            createhtmlPaidDetails(dtadmission, "FeePaidList", "Fee Paid List", 0);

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

    public static string createhtmlPaidDetails(DataTable dt, string FileName, string HearderName, Int32 MinusColumn)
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
                    if (z != 6)
                    {
                    
                    }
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
                    sb.Append("<Td style='border:1px solid black; width:300px'>" + sr + "</td>");
                    for (int i = 0; i <= columncount - 1; i++)
                    {
                        sb.Append("<Td style='border:1px solid black; width:300px'>");
                        sb.Append(row[i].ToString());
                        sb.Append("</Td>");
                    }
                    sb.Append("</TR>");
                    sr++;
                }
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

    [WebMethod]
    public static void ViewFile1()
    {
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt1"];
            createhtmlPaidDetails(dtadmission, "FeePaidList1", "Fee Paid List", 0);

        }
        catch (Exception ex)
        {

            throw;
        }

    }
    public static string MakeImageSrcData1(string filename)
    {
        FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);
        byte[] filebytes = new byte[fs.Length];
        fs.Read(filebytes, 0, Convert.ToInt32(fs.Length));
        return "data:image/png;base64," +
          Convert.ToBase64String(filebytes, Base64FormattingOptions.None);
    }

    public static string createhtmlPaidDetails1(DataTable dt, string FileName, string HearderName, Int32 MinusColumn)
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
                //sb.Append("<span style='font-size:11.5pt; font-family:Book Antiqua;font-weight:Bold;'>ST.ANTHONY'S HIGH SCHOOL,VERSOVA</span>");
                //sb.Append("<tr><td align='left'><span style='font-size:11.0pt; font-family:Calibri;'><br/>YARI ROAD, VERSOVA, MUMBAI-400061</span><br/>");
                //sb.Append("<span style='font-size:11.0pt; font-family:Calibri;'>&emsp;&emsp;&emsp;&emsp;&emsp;TEL NO.:2226361249</span></Td></Tr>");
                DataTable qry = operation.GetTable4Command(string.Format(@"SELECT CompanyName,Address,phonenumber FROM tblcompanymaster WHERE CompanyCode = {0};", Convert.ToString(HttpContext.Current.Session["Year"].ToString())));

                sb.Append("<Td align='left'>");
                sb.Append("<div style='text-align: center; font-family:Times New Roman;font-weight:bold; color:blue; font-size: 15px;'><h3>" + qry.Rows[0]["CompanyName"] + "</h3></div>");
                sb.Append("<div style='text-align: center; font-family:Times New Roman;font-weight:bold; line-height: 0.0; padding-right: 60px;'><h3>" + qry.Rows[0]["Address"] + "</h3></div>");
                sb.Append("<div style='text-align: center; font-family:Times New Roman;font-weight:bold;'><h3>TEL NO.:" + qry.Rows[0]["phonenumber"] + "</h3></div>");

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
                    sb.Append("<Td style='border:1px solid black; width:300px'>" + sr + "</td>");
                    for (int i = 0; i <= columncount - 1; i++)
                    {
                        sb.Append("<Td style='border:1px solid black; width:300px'>");
                        sb.Append(row[i].ToString());
                        sb.Append("</Td>");
                    }
                    sb.Append("</TR>");
                    sr++;
                }
            }
            sb.Append("</Table>");
            sb.Append("</font>");


            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/Admin/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/Admin/"));

            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/Admin/") + "/" + FileName + ".html");
            if (ff1.Exists)
                ff1.Delete();
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/Admin/") + FileName + ".html", false);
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

    [WebMethod]
    public static string GetRoomNo()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        DataTable dt = new DataTable();
        string qry = string.Format(@"select distinct RoomNo from tblBoarding_RoomMaster order by RoomNo");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;

    }
}