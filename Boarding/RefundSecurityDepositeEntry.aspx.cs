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

public partial class Boarding_RefundSecurityDepositeEntry : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserName"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
    }
    [WebMethod]
    public static List<string> GetstudentCodeByClass(string StudentCode)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatement = string.Format(@"select distinct Applicant_type, a.SurName,a.Name,a.Father_Name,c.RoomNo ,c.ID,c.SecurityDeposite from tbladmissionfeemaster a ,tblBoarding_HostelRegister b,tblBoarding_RoomMaster c where RTRIM(LTRIM(lower(a.applicant_type)))!='new' and a.Applicant_type=b.StudentCode and b.RoomNo=c.Roomno and 
(Ltrim(Rtrim(a.surname)) like '{0}%' or Ltrim(Rtrim(a.name)) like '{0}%' or Ltrim(Rtrim(a.Applicant_type)) like '{0}%') and a.Acadmic_Year={1};", StudentCode, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(selectstatement);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    ilist.Add(Convert.ToString(rows["Applicant_type"]) + "  |  " +
                        Convert.ToString(rows["SurName"]).ToUpper() + "  |  " +
                        Convert.ToString(rows["Name"]).ToUpper() + "  |  " +
                        Convert.ToString(rows["Father_Name"]).ToUpper() + " | " +
                        Convert.ToString(rows["RoomNo"]).ToUpper() + "|" +
                        Convert.ToString(rows["ID"]) + "|" +
                        Convert.ToString(rows["SecurityDeposite"]));
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }


    public static string GetDetailsOnStudentCode(string ID)
    {
        OperationClass opration = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        string qry = "";
        qry = string.Format(@"select distinct a.Applicant_Type ,a.SurName,a.Name,a.Father_Name ,c.RoomNo,c.ID,c.SecurityDeposite from tbladmissionfeemaster a,
tblBoarding_HostelRegister b,tblBoarding_RoomMaster c where RTRIM(LTRIM(lower(a.applicant_type)))!='new' and a.Applicant_type=b.StudentCode and
b.RoomNo=c.ID and  a.acadmic_year={0} and lower(a.Applicant_type)!='new' and applicant_type='{1}' and isnull(iscancelled,0)=0 ",
Convert.ToInt32(HttpContext.Current.Session["Year"]), ID);
        DataTable dt = opration.GetTable4Command(qry);
        //strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static string InsertData(string Date, string StudentCode, string RoomNo, string ReturnAmt, string BalanceAmt, string Val, String Remark, int IsSelected)
    {
        string strResult = string.Empty;
        string qry = ""; string qry1 = "";
        DateTime Date1 = DateTime.Now;
        OperationClass operation = new OperationClass();
        try
        {




            if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
                operation.AcadmicYear();

            if (Val == "1")
            {
                Date1 = DateTime.ParseExact(Date, "dd/MM/yyyy", CultureInfo.InvariantCulture);

                qry = string.Format(@"if not exists(select * from tblBoarding_RefundSecurityDeposite where studentcode='{7}')
begin insert into 
tblBoarding_RefundSecurityDeposite(date,StudentCode,RoomNo,ReturnAmt,BalanceAmt,Academic_year,Created_by,Created_On,Remark,IsSelected)
VALUES('{0}', '{1}', '{2}', '{3}', {4}, {5},{6}, GETDATE(),'{7}','{8}')
SELECT @@IDENTITY end else begin select -2 end",
                        Date1,
                        StudentCode,
                        RoomNo,
                        ReturnAmt,
                        BalanceAmt,
                        Convert.ToInt32(HttpContext.Current.Session["Year"]),
                        Convert.ToInt32(HttpContext.Current.Session["UserId"]),
                        Remark,
                        IsSelected


                        );

                qry1 = operation.ExecuteScalar4Command(string.Format(@" update tblBoarding_HostelRegister set SecurityDeposite='{0}' , IsRefundSecDeposite=1 where StudentCode='{1}'", BalanceAmt, StudentCode));

            }

            strResult = operation.ExecuteScalar4Command(qry);
        }
        catch(Exception ex)
        {
        
        
        }
        return strResult;
    }

    [WebMethod]
    public static string DisplayRefundSecurityAmt()
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();
        Boarding_RefundSecurityDepositeEntry br = new Boarding_RefundSecurityDepositeEntry();
        qry = string.Format(@"select distinct c.ReceiptNo,isnull(convert(varchar,c.date,103),'')Date,c.StudentCode,c.RoomNo,d.SecurityDeposite,c.ReturnAmt,c.BalanceAmt from tblBoarding_HostelRegister a,tblBoarding_FeeEntry b,tblBoarding_RefundSecurityDeposite c,tblBoarding_RoomMaster d where a.StudentCode=b.StudentCode and a.RoomNo=b.RoomNo   and c.Academic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
        dt = operation.GetTable4Command(qry);
        strResult = br.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static string EditRefundAmt3(string ID)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();
        Boarding_RefundSecurityDepositeEntry br = new Boarding_RefundSecurityDepositeEntry();
        qry = string.Format(@"select distinct c.ReceiptNo,isnull(convert(varchar,c.date,103),'')Date,c.StudentCode,e.SurName,e.Name,
e.Father_Name,c.RoomNo,d.SecurityDeposite,c.ReturnAmt,c.BalanceAmt,d.RoomNo as 'RoomNo1' from tblBoarding_RefundSecurityDeposite c,
tblBoarding_RoomMaster d,tbladmissionfeemaster e  where c.StudentCode=e.Applicant_type and c.RoomNo=d.RoomNo and c.Academic_year={1} and c.ReceiptNo={0};",
 ID, Convert.ToInt32(HttpContext.Current.Session["Year"]));
        dt = operation.GetTable4Command(qry);
        strResult = br.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static string UpdateRefundInfo(string Date, string StudentCode, string RoomNo, string ReturnAmt, string BalanceAmt, string Val, string ID)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = "";
        DateTime Date1 = DateTime.Now;
        OperationClass operation = new OperationClass();
        if (Val == "2")
        {

            Date1 = DateTime.ParseExact(Date, "dd/MM/yyyy", CultureInfo.InvariantCulture);

            qry = string.Format(@"update tblBoarding_RefundSecurityDeposite set date='{0}',StudentCode='{1}',RoomNo='{2}',ReturnAmt='{3}',BalanceAmt='{4}',Academic_year='{5}',Modified_by={6},Modified_on= GETDATE() where ReceiptNo={7};
	SELECT '200';", Date1,
                    StudentCode,
                    RoomNo,
                    ReturnAmt,
                    BalanceAmt,
                    Convert.ToInt32(HttpContext.Current.Session["Year"]),
                    Convert.ToInt32(HttpContext.Current.Session["UserId"]), ID);
            dt = operation.GetTable4Command(qry);
        }

        //strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static void ViewFile(string ReceiptNo)
    {
        try
        {

            OperationClass operationclass = new OperationClass();
            DataTable dt = operationclass.GetTable4Command(string.Format(@"select e.ReceiptNo Receiptno,Roll_Number RollNumber,upper(Name+' '+Father_Name+' '+SurName) as 'Name',
case when isnull(cast(Gr_Number as bigint),0)=0 then 'N.A' else Gr_Number end 'GRNumber',
Rtrim(ltrim(upper(Form_Number))) 'FormNumber',upper(Applicant_type) 'code',f.SecurityDeposite,e.ReturnAmt,e.BalanceAmt,convert(varchar,e.date,103) Date,Batch_for 'Class', 
isnull(upper(Division),'') division,upper(Companyname)Collegename,
Address,Class_name 'Std',convert(varchar,due_date,103) 'DueDate'
from tbladmissionfeemaster a,tblbatchmaster b,tblcompanymaster c,tblBoarding_RefundSecurityDeposite e,tblBoarding_RoomMaster f where  a.class_name=b.batch_for and a.Applicant_type=e.StudentCode and e.RoomNo=f.RoomNo and  e.ReceiptNo={0}  and a.acadmic_year=e.academic_year and 
e.Academic_year={1} and companycode={1} and a.acadmic_year=b.acadmic_year", ReceiptNo, Convert.ToInt32(HttpContext.Current.Session["Year"]),
 Convert.ToInt32(HttpContext.Current.Session["UserID"])));

            createHtmlSecurityRefundAmt(dt, "RefundSecurityDepositeReceipt", "Refund Security Deposite Receipt");
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public static string createHtmlSecurityRefundAmt(DataTable dt, string FileName, string HeaderName)
    {
        if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/")))
            Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/"));

        FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/" + FileName + ".html"));
        if (ff.Exists)
            ff.Delete();

        StringBuilder sb = new StringBuilder();

        sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
        sb.Append("<BR>");
        if (dt.Rows.Count <= 65536)
        {
            OperationClass operation = new OperationClass();
            sb.Append("<header valign='top'>");
            sb.Append("<Table border='0' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");
            sb.Append("<Tr><Td align='right' style='margin-top:0px;' rowspan='3'>");
            //sb.Append("<img style='width:50px;height:50ox;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../images/logo.gif")) + "\"/></td><td>");
            sb.Append("<td>");
            sb.Append("<Td align='center'><font style='font-size:10.0pt;'><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Maitreya Bahuuddeshiya Sevabhavi Santha's</i></font><br/><font style='font-size:12.0pt; font-family:Cooper Black;'>" + Convert.ToString(dt.Rows[0]["Collegename"]) + "</font></br><font>" + Convert.ToString(dt.Rows[0]["Address"]).Substring(0, 46) + "</br>" + Convert.ToString(dt.Rows[0]["Address"]).Substring(46) + "</font></td>");
            sb.Append("</TABLE>");
            sb.Append("</header>");
            sb.Append("<table align='center'><tr><td align='center'><font style='font-size:12.0pt; font-family:Times New Roman; font-weight:bold;'> RECEIPT(" + HeaderName.ToUpper() + ")</font></td></tr></table>");

            sb.Append("<table align='center' cellSpacing='0' cellPadding='0'><tr><td colspan='3'>_____________________________________________________________________</td></tr><tr><td>");
            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;'>Acadmic Year&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(HttpContext.Current.Session["acadmicyear"]) + "</font>");
            sb.Append("</td></tr><tr><td style='width:30%'>");
            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;'>Receipt No&nbsp;&nbsp&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["ReceiptNo"]) + "</font>");
            sb.Append("</td><td style='width:30%'></td><td style='width:30%' >");

            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;' align='left'>Date&nbsp;&nbsp&nbsp;&nbsp;&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["Date"]) + "</font>");
            sb.Append("</td></tr><tr><td colspan='3'>");
            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;' >Student Name&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["Name"]).ToUpper() + "</font>");
            sb.Append("</td>");
            sb.Append("<tr><td style='width:30%'>");
            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;' align='left'>Code&nbsp&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["Code"]).ToUpper() + "</font>");
            sb.Append("</td><td style='width:30%'><td style='width:30%'>");
            //sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;' align='left'>Stream&nbsp;&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["stream"]).ToUpper() + "</font>");
            sb.Append("</td></tr>");
            // sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;' >GR Number&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["GRNumber"]).ToUpper() + "</font>");

            sb.Append("<tr><td style='width:30%'>");
            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;' >Class&nbsp;&nbsp&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["Class"]).ToUpper() + "</font>");
            sb.Append("</td><td style='width:30%'><td style='width:30%'>");
            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;' align='left'>Roll No&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["RollNumber"]).ToUpper() + "</font>");
            sb.Append("</td></tr>");
            sb.Append("<tr><td style='width:30%'>");
            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;' >Division&nbsp;&nbsp&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["division"]).ToUpper() + "</font>");
            sb.Append("</td></tr>");
            sb.Append("<tr><td style='width:30%'>");
            sb.Append("</td></tr><tr><td colspan='3'>_____________________________________________________________________</td></tr><tr><td align='center' style='width:30%'>");
            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;'>SECURITY DEPOSITE AMT</font>");
            sb.Append("</td><td></td><td style='text-align:right;'>");
            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman; margin-right:120;'>" + Convert.ToString(dt.Rows[0]["SecurityDeposite"]).PadLeft(10, ' ') + "");
            sb.Append("</td></tr><tr><td align='center' style='width:30%'>");
            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;'>RETURN AMT</font>");
            sb.Append("</td><td></td><td style='text-align:right;'>");
            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman; margin-right:120;'>" + Convert.ToString(dt.Rows[0]["ReturnAmt"]).PadLeft(10, ' ') + "</font>");
            sb.Append("</td></tr><tr><td align='center' style='width:30%'>");
            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;'>BALANCE AMT</font>");
            sb.Append("</td><td></td><td style='text-align:right;'>");
            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman; margin-right:120;'>" + Convert.ToString(dt.Rows[0]["BalanceAmt"]).PadLeft(10, ' ') + "</font>");
            sb.Append("</td></tr><tr><td align='right' style='width:30%'>");

            sb.Append("</td></tr><tr><td height='60px' colspan='3'></td></tr>");
            sb.Append("<tr><td style='width:30%'>");
            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;'>User ID:" + Convert.ToString(HttpContext.Current.Session["Username"]) + "</font>");
            sb.Append("</td><td style='width:10%'></td><td>");
            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;'>Receiver's Signature</font>");

            sb.Append("</td></tr></table>");

            sb.Append("<footer style='margin-down:0px'>");
            sb.Append("<table>");
            sb.Append("<tr><td height='40px' colspan='3'></td></tr>");
            sb.Append("</table>");
            sb.Append("</footer>");
        }
        StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
        StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
        sw.WriteLine(sb);
        sw.Close();

        sw1.WriteLine(sb);
        sw1.Close();
        sb = null;
        return FileName + ".html";
    }

    public string MakeImageSrcData(string filename)
    {
        FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);
        byte[] filebytes = new byte[fs.Length];
        fs.Read(filebytes, 0, Convert.ToInt32(fs.Length));
        return "data:image/png;base64," +
          Convert.ToBase64String(filebytes, Base64FormattingOptions.None);
    }

    public String ConvertDataTableTojSonString(DataTable dataTable)
    {
        System.Web.Script.Serialization.JavaScriptSerializer serializer =
               new System.Web.Script.Serialization.JavaScriptSerializer();

        List<Dictionary<String, Object>> tableRows = new List<Dictionary<String, Object>>();

        Dictionary<String, Object> row;

        foreach (DataRow dr in dataTable.Rows)
        {
            row = new Dictionary<String, Object>();
            foreach (DataColumn col in dataTable.Columns)
            {
                row.Add(col.ColumnName, dr[col]);
            }
            tableRows.Add(row);
        }
        return serializer.Serialize(tableRows);
    }
}