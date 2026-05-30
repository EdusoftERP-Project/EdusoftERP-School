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
using System;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Web;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Globalization;
//using System.IO.Packaging;
using System.Text;
using System.Reflection;
using Microsoft.Office.Interop.Word;
using PdfToImage;

public partial class Account_ChequeBounceEnrty : System.Web.UI.Page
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
    public static void ViewFile(string ReceiptNo)
    {
        try
        {
            string abc = "";


            OperationClass operationclass = new OperationClass();

            System.Data.DataTable dt = operationclass.GetTable4Command(string.Format(@"select Expenditure_type,Expenditure_date,Amount,Discriptions,Payement_Type,Who,cheque_no,cheque_date,bank_name,branch_name from tblExpenditure_Entry where ID={0} and Acadmic_year={1}"
                , ReceiptNo, Convert.ToInt32(HttpContext.Current.Session["Year"]), HttpContext.Current.Session["UserId"]));

            Account_ChequeBounceEnrty expanditure = new Account_ChequeBounceEnrty();
            expanditure.createTextFile_in_HTML_forCast(dt, "ExpanditureEntryRecord", "Expenditure Entry");
        }
        catch (Exception ex)
        {
            throw;
        }
    }
    public string createTextFile_in_HTML_forCast(System.Data.DataTable dt, string FileName, string HeaderName)
    {

        StringBuilder sb = new StringBuilder();

        sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
        //sb.Append("<BR>");
        if (dt.Rows.Count <= 65536)
        {
            OperationClass operation = new OperationClass();

            sb.Append("<header valign='top'>");
            sb.Append("<Table border='0' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; margin:0px; font-family:Book Antiqua; width:135%; background:white;'>");
            sb.Append("<Tr><Td align='left' style='margin:0px; width:60px;' rowspan='3'>");
            //sb.Append("<img style='width:95px;margin:0px;height:90px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/OEC COLLEGE LOGO.jpg")) + "\"/></td>");

            sb.Append("<Td align='left'>");
            //sb.Append("<span style='font-size:9.5pt; font-family:Book Antiqua;'>&emsp;&emsp;&emsp;UPANAGAR SHIKHSHAN MANDAL</span><br/>");
            sb.Append("<span style='font-size:9.5pt; font-family:Book Antiqua;'>&emsp;&emsp;&emsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;NABAJYOTI CHARITABLE TRUST'S</span><br/>");
            //sb.Append("<span style='font-size:10.0pt; font-family:Book Antiqua;font-weight:Bold;'>KAMLA RAHEJA VIDYANIDHI INSTITUTE FOR</span><br/>");
            sb.Append("<span style='font-size:15.0pt; font-family:Book Antiqua;font-weight:Bold;'>ORISSA ENGINEERING COLLEGE</span>");
            //sb.Append("<Tr><Td align='center'>" + Convert.ToString(dt.Rows[0]["Address"]) + "</Td></Tr>");
            //sb.Append("<tr><td align='left'><span style='font-size:9.5pt; font-family:Book Antiqua;'>VIDYANIDHI BHAWAN II,VIDYANIDHI MARG,JVPD,<br/>SCHEME MUMBAI-4000 49,MAHARASHTRA, INDIA.</span><br/>");
            sb.Append("<tr><td align='left'><span style='font-size:9.5pt; font-family:Book Antiqua;'>&nbsp;&nbsp;&nbsp;Nabajyoti Vihar, Nijigarh Kurki, Post Harirajpur, Jatni,<br> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Bhubaneswar, Odisha 752050</span><br/>");
            //sb.Append("<span style='font-size:9.5pt; font-family:Book Antiqua;'>&emsp;&emsp;&emsp;&emsp;&emsp;TEL NO.: 26700918</span></Td></Tr>");
            sb.Append("<span style='font-size:9.5pt; font-family:Book Antiqua;'>&emsp;&emsp;&emsp;&emsp;&emsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;TEL NO.: 06758 239 723</span></Td></Tr>");
            sb.Append("</Td></Tr></TABLE>");
            sb.Append("</header>");

            //sb.Append("<tr><Td align='center'><font>" + Convert.ToString(dt.Rows[0]["Address"]) + "</font></br><font>TEL: 022-28353002</font></Td></tr>");



            sb.Append("<table align='center'><tr><td align='left' colspan='3'><font style='font-size:9.5pt; font-family:Book Antiqua;'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; " + "ADMISSION-RECEIPT " + "</font></td></tr></table>");

            sb.Append("<table border='0' align='left' cellpadding='0' cellspacing='0'border='0'>");
            sb.Append("<tr><td colspan='9'>___________________________________________________________________________</td></tr>");
            //sb.Append("<tr><td colspan='3'>");
            sb.Append("<tr>");

            sb.Append("<td style='width:120px;'><font style='font-size:8.5t; font-family:Book Antiqua;'>Academic Year</font></td>");
            sb.Append("<td style='width:20px;'>:</td>");
            //  sb.Append("<td style='width:140px;'><font style='font-size:8.5t; font-family:Book Antiqua;'>" + Convert.ToString(HttpContext.Current.Session["acadmicyear"]) + "</font></td>");

            sb.Append("<td style='width:70px;'><font style='font-size:8.5t; font-family:Book Antiqua;'>&nbsp;</font></td>");
            sb.Append("<td style='width:20px;'>&nbsp;</td>");
            sb.Append("<td style='width:90px;'><font style='font-size:8.5t; font-family:Book Antiqua;'>&nbsp;</font></td>");

            sb.Append("</tr>");

            sb.Append("<tr>");

            sb.Append("<td style='width:120px;'><font style='font-size:8.5t; font-family:Book Antiqua;'>Receipt No</font></td>");
            sb.Append("<td style='width:20px;'>:</td>");
            //sb.Append("<td style='width:140px;'><font style='font-size:8.5t; font-family:Book Antiqua;'>" + Convert.ToString(dt.Rows[0]["ReceiptNo"]).ToUpper() + "</font></td>");

            sb.Append("<td style='width:70px; text-align:left;'><font style='font-size:8.5t; font-family:Book Antiqua;'>Date</font></td>");
            sb.Append("<td style='width:20px;'>:</td>");
            // sb.Append("<td style='width:90px;'><font style='font-size:8.5t; font-family:Book Antiqua;'>" + Convert.ToString(dt.Rows[0]["Date"]).ToUpper() + "</font></td>");

            sb.Append("</tr>");

            sb.Append("<tr>");

            sb.Append("<td style='width:120px;'><font style='font-size:8.5t; font-family:Book Antiqua;'>Student Name</font></td>");
            sb.Append("<td style='width:20px;'>:</td>");
            // sb.Append("<td colspan='4' style='width:90px;'><font style='font-size:8.5t; font-family:Book Antiqua;'>" + Convert.ToString(dt.Rows[0]["Name"]).ToUpper() + "</font></td>");
            //sb.Append("<td style='width:20px;'>&nbsp;</td>");
            //sb.Append("<td style='width:90px;'><font style='font-size:8.5t; font-family:Book Antiqua;'>&nbsp;</font></td>");

            sb.Append("</tr>");

            sb.Append("<tr>");

            sb.Append("<td style='width:120px;'><font style='font-size:8.5t; font-family:Book Antiqua;'>Batch</font></td>");
            sb.Append("<td style='width:20px;'>:</td>");
            // sb.Append("<td style='width:140px;'><font style='font-size:8.5t; font-family:Book Antiqua;'>" + Convert.ToString(dt.Rows[0]["BatchCode"]).ToUpper() + "</font></td>");

            sb.Append("<td style='width:70px; text-align:left;'><font style='font-size:8.5t; font-family:Book Antiqua;'>Code</font></td>");
            sb.Append("<td style='width:20px;'>:</td>");
            //  sb.Append("<td style='width:90px;'><font style='font-size:8.5t; font-family:Book Antiqua;'>" + Convert.ToString(dt.Rows[0]["code"]).ToUpper() + "</font></td>");

            sb.Append("</tr>");

            sb.Append("<tr>");

            sb.Append("<td style='width:120px;'><font style='font-size:8.5t; font-family:Book Antiqua;'>Stream</font></td>");
            sb.Append("<td style='width:20px;'>:</td>");
            // sb.Append("<td style='width:140px;'><font style='font-size:8.5t; font-family:Book Antiqua;'>" + Convert.ToString(dt.Rows[0]["Stream"]).ToUpper() + "</font></td>");

            sb.Append("<td style='width:70px; text-align:left;'><font style='font-size:8.5t; font-family:Book Antiqua;'>Roll No</font></td>");
            sb.Append("<td style='width:20px;'>:</td>");
            // sb.Append("<td style='width:90px;'><font style='font-size:8.5t; font-family:Book Antiqua;'>" + Convert.ToString(dt.Rows[0]["RollNumber"]).ToUpper() + "</font></td>");

            sb.Append("</tr>");

            sb.Append("<tr>");

            sb.Append("<td style='width:120px;'><font style='font-size:8.5t; font-family:Book Antiqua;'>Form Number</font></td>");
            sb.Append("<td style='width:20px;'>:</td>");
            //  sb.Append("<td style='width:140px;'><font style='font-size:8.5t; font-family:Book Antiqua;'>" + Convert.ToString(dt.Rows[0]["FormNumber"]).ToUpper() + "</font></td>");

            sb.Append("<td style='width:70px; text-align:left;'><font style='font-size:8.5t; font-family:Book Antiqua;'>Division</font></td>");
            sb.Append("<td style='width:20px;'>:</td>");
            //  sb.Append("<td style='width:90px;'><font style='font-size:8.5t; font-family:Book Antiqua;'>" + Convert.ToString(dt.Rows[0]["division"]).ToUpper() + "</font></td>");

            sb.Append("</tr>");

            sb.Append("<tr>");

            sb.Append("<td style='width:120px;'><font style='font-size:8.5t; font-family:Book Antiqua;'>Class Group</font></td>");
            sb.Append("<td style='width:20px;'>:</td>");
            //sb.Append("<td style='width:140px;'><font style='font-size:8.5t; font-family:Book Antiqua;'>" + Convert.ToString(dt.Rows[0]["Class_Group"]).ToUpper() + "</font></td>");

            sb.Append("<td style='width:70px; text-align:left;'><font style='font-size:8.5t; font-family:Book Antiqua;'>Class</font></td>");
            sb.Append("<td style='width:20px;'>:</td>");
            //   sb.Append("<td style='width:90px;'><font style='font-size:8.5t; font-family:Book Antiqua;'>" + Convert.ToString(dt.Rows[0]["class"]).ToUpper() + "</font></td>");

            sb.Append("</tr>");

            sb.Append("</table>");

            sb.Append("<table  align='center' cellpadding='0' cellspacing='0'border='0'>");


            sb.Append("<tr><td colspan='2' align='left'>___________________________________________________________________________</td></tr><tr><td style='width:30% border:1px solid red;'>");


            sb.Append("<tr><td style='width:30% border:1px solid red;'><font style='font-size:12.0pt; font-family:Book Antiqua;'>Sr.No  </font>");
            sb.Append("<span style='width:15px;'></span>");
            sb.Append("<font style='font-size:11.0pt; font-family:Book Antiqua;'> Particular's </font></td>");
            sb.Append("<td style='width:30%'>");
            sb.Append("<font style='font-size:11.0pt; font-family:Book Antiqua;'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&emsp;&emsp;Amount(Rs.)&emsp;&emsp;&emsp;&emsp;</font>");
            sb.Append("</td></tr>");
            sb.Append("<tr><td colspan='2' align='left'>___________________________________________________________________________</td></tr><tr><td style='width:30%'>");




            sb.Append("</td></tr><tr><td colspan='3' align='left'>___________________________________________________________________________</td></tr><tr><td align='center' style='width:30%'>");
            sb.Append("</td></tr>");

            sb.Append("<tr><td align='left' style='width:30%'>");
            sb.Append("<font style='font-size:11.0pt; font-family:Book Antiqua;'>TOTAL FEE &emsp;&emsp;&emsp;&emsp;</font>");
            sb.Append("</td><td style='text-align:right;'>");
            // sb.Append("<font style='font-size:11.0pt; font-family:Book Antiqua; margin-right:120;'>" + Convert.ToString(dt.Rows[0]["Total_Fee"]).PadLeft(10, ' ') + "&emsp;&emsp;</font>");
            sb.Append("</td></tr>");



            sb.Append("<tr><td align='left' style='width:30%'>");
            sb.Append("<font style='font-size:11.0pt; font-family:Book Antiqua;'>NET FEE &emsp;&emsp;&emsp;&emsp;</font>");
            sb.Append("</td><td style='text-align:right;'>");
            // sb.Append("<font style='font-size:11.0pt; font-family:Book Antiqua; margin-right:120;'>" + Convert.ToString(dt.Rows[0]["TotalFee"]).PadLeft(10, ' ') + "&emsp;&emsp;</font>");
            sb.Append("</td></tr>");

            sb.Append("<tr><td align='left' style='width:30%'>");
            sb.Append("<font style='font-size:11.0pt; font-family:Book Antiqua;'>RECEIVED &emsp;&emsp;&emsp;&emsp;</font>");
            sb.Append("</td><td style='text-align:right;'>");
            // sb.Append("<font style='font-size:11.0pt; font-family:Book Antiqua; margin-right:120;'>" + Convert.ToString(dt.Rows[0]["PaidFee"]).PadLeft(10, ' ') + "&emsp;&emsp;</font>");
            sb.Append("</td></tr>");


            sb.Append("<tr><td align='left' style='width:30%'>");
            sb.Append("<font style='font-size:11.0pt; font-family:Book Antiqua;'>BALANCE &emsp;&emsp;&emsp;&emsp;</font>");
            sb.Append("</td><td style='text-align:right;'>");
            //  sb.Append("<font style='font-size:11.0pt; font-family:Book Antiqua; margin-right:120;'>" + Convert.ToString(d).PadLeft(10, ' ') + ".00&emsp;&emsp;</font>");
            sb.Append("</td></tr><tr><td align='right' style='width:30%'>");


            sb.Append("</td></tr><tr><td colspan='3' align='left'>___________________________________________________________________________</td></tr><tr><td align='right' style='width:30%'>");
            sb.Append("</td></tr>");
            //sb.Append("</td><td align='right'>");
            sb.Append("<tr><td align='right' style='width:30%'>");


            sb.Append("</td></tr>");
            sb.Append("<tr><td style='width:30%'>");
            // sb.Append("<font style='font-size:11.0pt; font-family:Book Antiqua;'>User ID:" + Convert.ToString(HttpContext.Current.Session["Username"]) + "</font>");
            sb.Append("</td><td>");
            sb.Append("<font style='font-size:11.0pt; font-family:Book Antiqua;'>&emsp;&emsp;Receiver's Signature &emsp;&emsp;&emsp;&emsp;</font>");

            sb.Append("</td></tr></table>");
            //sb.Append("<footer style='margin-down:0px'>");
            //sb.Append("<table><tr>");
            //sb.Append("<td height='40px' colspan='3'></td></tr>");
            //sb.Append("<tr><td colspan='3'>");
            //sb.Append("<font style='font-size:10.0pt; font-family:Book Antiqua;'>Note: After admission, total fees/ part of fees, once paid will not be refunded or transferable or adjustable to the fees of the other student for cancellation of admission under any circumstances.</font>");
            //sb.Append("</td></tr></table>");
            //sb.Append("</footer>");

            // sb.Append("<footer style='margin-down:0px'>");
            //sb.Append("<table border='1' width:130%;  colspan='3'>");
            sb.Append("<Table border='0' cellSpacing='0' cellPadding='0' style='font-size:9.0pt; font-family:Calibri; width:130%; background:white;'>");
            sb.Append("<tr><td height='40px'></td></tr>");
            sb.Append("</br>");

            sb.Append("<tr style='color:red' ><td colspan='3'>");
            sb.Append("<span><font style='font-size:9.0pt; font-family:Book Antiqua;'>Note: After admission, total fees/ part of fees, once paid will not be refunded or</font></span></br>");
            sb.Append("<span><font style='font-size:9.0pt; font-family:Book Antiqua;'>transferable or adjustable to the fees of the other student for cancellation of admission</font></span></br>");
            sb.Append("<span><font style='font-size:9.0pt; font-family:Book Antiqua;'>under any circumstances.</font></span>");
            sb.Append("</td></tr>");
            //sb.Append("<font style='font-size:10.5pt; font-family:Book Antiqua;'>NOTE:" + Convert.ToString(dt.Rows[0]["Note"]) + "</font>");
            sb.Append("</td></tr>");
            sb.Append("</table>");
            // sb.Append("</footer>");
        }
        if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/Admin/")))
            Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/Admin/"));

        FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/Admin/") + "/" + FileName + ".html");
        if (ff1.Exists)
            ff1.Delete();
        StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/Admin/") + FileName + ".html", false);
        {
            sw.WriteLine(sb);
            sw.Close();
            sb = null;
        }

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
    //insert company details
    [WebMethod]
    public static string InsertupdateExpenditureDetails(List<string> ilist)
    {
        string strResult = "";

        OperationClass operationclass = new OperationClass();

        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            string insertstatement = "";
            if (ilist[0] == "1")
            {
                insertstatement = string.Format(@"if exists(select * from tbl_AccountBankAccount where accountType={7}) 
begin insert into tblChequeBounce_Entry 
(Expenditure_Date,cheque_no,Remarks,Acadmic_year,Created_On,Created_By,bank_name,branch_name,account)
  values('{0}',{1},'{2}',{3},getdate(),'{4}',{5},{6},{7})
  select 100 end else begin select 150 end", ilist[1], ilist[3], ilist[2], Convert.ToInt32(HttpContext.Current.Session["Year"]),
                                           HttpContext.Current.Session["UserID"], ilist[4], ilist[5], ilist[6]);
            }
            else
            {
                insertstatement = string.Format(@"if exists(select * from tblChequeBounce_Entry where ID={8}) 
    begin update tblChequeBounce_Entry  
    set Expenditure_Date = '{0}',cheque_no={1},Remarks='{2}',Acadmic_year={3},Modified_On= GETDATE(),
                                    Modified_By= {4},bank_name={5},branch_name={6},account={7}
                                    where ID={8} select 50 end else begin select 150 end ", ilist[1], ilist[3], ilist[2],Convert.ToInt32(HttpContext.Current.Session["Year"]),
                                           HttpContext.Current.Session["UserID"], ilist[4], ilist[5], ilist[6], ilist[7]);

            }
            strResult = operationclass.ExecuteScalar4Command(insertstatement);

        }
        catch (Exception ex)
        {
            return null;
        }
        return strResult;
    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingExpenditureDetailsforAddtable()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format("select ID,Expenditure_Date,cheque_no,Remarks,Acadmic_year,Created_On,Created_By,bank_name,branch_name,account from tblChequeBounce_Entry where  Acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            System.Data.DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.CollgCode = Convert.ToString(row["ID"]);
                    bussiness.FatherName = Convert.ToString(row["Expenditure_date"]);
                  
                    bussiness.CreatedDate = Convert.ToString(row["Remarks"]);
                    bussiness.ChequeDate = Convert.ToString(row["cheque_no"]);
                
                    bussiness.BankName = Convert.ToString(row["bank_name"]);
                    bussiness.BranchName = Convert.ToString(row["branch_name"]);

                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }


    [WebMethod]
    public static string fnGetExistingReceiptDetails()
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        System.Data.DataTable dt = new System.Data.DataTable();
        OperationClass operation = new OperationClass();

        qry = string.Format(@"SELECT MAX(ID)+1 as ID FROM tblExpenditure_Entry;");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static string GetBankList()
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        System.Data.DataTable dtBanks = new System.Data.DataTable();
        OperationClass operation = new OperationClass();

        qry = string.Format(@"SELECT DISTINCT BankName, Id FROM TBL_ACCOUNTBANKLIST ORDER BY BankName;");
        dtBanks = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dtBanks);

        return strResult;
    }

    [WebMethod]
    public static string GetAccountNumbers(string BankId, string BranchId)
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        System.Data.DataTable dt = new System.Data.DataTable();
        OperationClass operation = new OperationClass();

        qry = string.Format(@"SELECT Id, AccountNo FROM tbl_AccountBankAccount WHERE BankId = {0} AND Branch = {1};", BankId, BranchId);
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }



    [WebMethod]
    public static string fnGetExistingReceiptAtferSubmit()
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        System.Data.DataTable dt = new System.Data.DataTable();
        OperationClass operation = new OperationClass();

        qry = string.Format(@"SELECT MAX(ID) as ID FROM tblExpenditure_Entry;");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static string GetBranchList()
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        System.Data.DataTable dt = new System.Data.DataTable();
        OperationClass operation = new OperationClass();

        qry = string.Format(@"SELECT Expenditure_code,Expenditure_Name FROM dbo.tblExpenditureMaster where is_Cancel_Expenditure=0;");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }


    [WebMethod]
    public static List<BusinessEntities> GetExistingExpenditureDetails(int ReceptNo)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format("select ID,Expenditure_Date,cheque_no,Remarks,Acadmic_year,Created_On,Created_By,bank_name,branch_name,account from tblChequeBounce_Entry where  ID={0} and Acadmic_year={1}", ReceptNo, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            System.Data.DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.CollgCode = Convert.ToString(row["ID"]);
                    bussiness.FatherName = Convert.ToString(row["Expenditure_date"]); 
                    bussiness.CreatedDate = Convert.ToString(row["Remarks"]);
                    bussiness.ChequeDate = Convert.ToString(row["cheque_no"]);
                    bussiness.BankName = Convert.ToString(row["bank_name"]);
                    bussiness.BranchName = Convert.ToString(row["branch_name"]);
                    bussiness.Access = Convert.ToString(row["account"]);
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static string GetBranchList1(string BankId)
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        System.Data.DataTable dt = new System.Data.DataTable();
        OperationClass operation = new OperationClass();

        qry = string.Format(@"SELECT Id, Branch FROM tbl_AccountBankMaster WHERE BankName = {0};", BankId);
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

}