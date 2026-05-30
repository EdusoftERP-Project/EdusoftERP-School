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
using System.IO;
using System.Globalization;
//using System.IO.Packaging;
using System.Text;
using System.Reflection;
using Microsoft.Office.Interop.Word;
using PdfToImage;

public partial class Account_Expanditure_Entry : System.Web.UI.Page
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
                ,ReceiptNo, Convert.ToInt32(HttpContext.Current.Session["Year"]), HttpContext.Current.Session["UserId"]));

            Account_Expanditure_Entry expanditure = new Account_Expanditure_Entry();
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
       string  maibalance = "";
        OperationClass operationclass = new OperationClass();
        if (ilist[1]=="2")
      	{
		 
        string sql1 = operationclass.ExecuteScalar4Command(string.Format("select Amount from tblExpenditure_Entry  where  ID={0} and Expenditure_type={1} ", ilist[11], ilist[0]));
        string checkprevopenbalance1 = operationclass.ExecuteScalar4Command(string.Format(@"
select openingbalance from tbl_accountbankaccount where  bankid='{0}' and AccountNo='{2}' /*id='{2}'*/ and branch='{1}' and Acadamic_Year={3}", ilist[7], ilist[8], ilist[9],Convert.ToInt32(HttpContext.Current.Session["year"])));
        string updateopenbalance1 = operationclass.ExecuteScalar4Command(string.Format(@"update tbl_accountbankaccount set openingbalance={0}+{3} where bankid='{4}' and branch='{1}' and AccountNo='{2}' /*id='{2}'*/ ",
                   checkprevopenbalance1, ilist[8], ilist[9], sql1, ilist[7]));
        }




        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            maibalance = operationclass.ExecuteScalar4Command(string.Format(@"select OpeningBalance from tbl_AccountBankAccount where AccountNo='{0}' 
 and Branch='{1}'and bankid='{2}' and Acadamic_Year={3}", ilist[9], ilist[8], ilist[7], Convert.ToInt32(HttpContext.Current.Session["Year"])));
          
            ilist[5] = ilist[5].Replace("'","''");
            string insertstatement = "";
         if (Convert.ToDecimal(maibalance) >= Convert.ToDecimal(ilist[4]))
          {

                if (ilist[1] == "1")
                {
                    insertstatement = string.Format(@"if exists(select * from tblExpenditureMaster where Expenditure_Code={0} and Acadamic_Year={6}) 
begin insert into tblExpenditure_Entry 
(Expenditure_Type,Expenditure_Date,Amount,Discriptions,Payement_type,Who,Acadmic_year,CreatedOn,Created_By,cheque_no,bank_name,branch_name,VOUCHER_NO, account,AccountHolderName,AccountHolderName1)
  values('{0}','{1}',{2},'{3}','{4}','{5}',{6},getdate(),'{7}','{8}','{9}','{10}','{11}', '{12}','{13}','{14}')
  select 100 end else begin select 150 end", ilist[0], ilist[3], ilist[14], ilist[15], ilist[2], ilist[11], Convert.ToInt32(HttpContext.Current.Session["Year"]),
                                               HttpContext.Current.Session["UserID"], ilist[13], ilist[7], ilist[8], ilist[10], ilist[9], ilist[16],ilist[17]);
                }
                else if (ilist[1] == "2")
                {
                    {
                        insertstatement = string.Format(@"if exists(select * from tblExpenditure_Entry where ID={12}) 
    begin update tblExpenditure_Entry  
    set Expenditure_Type = '{0}', Expenditure_Date='{1}',Amount={2},Discriptions='{3}',Payement_type='{4}',Who='{5}',Acadmic_year={6},Modified_On= GETDATE(),
                                    Modified_By= {7},bank_name='{9}',branch_name='{10}',VOUCHER_NO='{11}', cheque_no='{13}', account='{14}',AccountHolderName='{15}',AccountHolderName1='{16}'
                                    where ID={12} select 50 end else begin select 150 end ", ilist[0], ilist[3], ilist[4], ilist[5], ilist[2], ilist[11], Convert.ToInt32(HttpContext.Current.Session["Year"]),
                                                   HttpContext.Current.Session["UserID"], ilist[6], ilist[7], ilist[8], ilist[10], ilist[11], ilist[6], ilist[9], ilist[12],ilist[14]);

                    }
                }
            strResult = operationclass.ExecuteScalar4Command(insertstatement);

            decimal convertamount = Convert.ToDecimal(ilist[4]);

           // string checkprevopenbalance = operationclass.ExecuteScalar4Command(string.Format(@"select openingbalance from tbl_accountbankaccount where bankid='{0}' and branch='{1}' and Account_No='{2}'", ilist[7], ilist[8], ilist[9]));

            string checkprevopenbalance = operationclass.ExecuteScalar4Command(string.Format(@"select openingbalance from tbl_accountbankaccount where  bankid='{0}' and AccountNo='{2}' and Acadamic_Year='{3}'
  and Branch='{1}'", ilist[7], ilist[8], ilist[9], Convert.ToInt32(HttpContext.Current.Session["Year"])));

            string updateopenbalance = operationclass.ExecuteScalar4Command(string.Format(@"Update tbl_accountbankaccount set openingbalance={0}-{3} where bankid='{4}' and Branch='{1}' and AccountNo='{2}'", checkprevopenbalance, ilist[8], ilist[9], convertamount, ilist[7]));

        }
       }
        catch (Exception ex)
        {
            return null;
        }
        return strResult;
    } 

    [WebMethod]
    public static List<BusinessEntities> GetExistingExpenditureDetailsforAddtable(string BankName, string Branch)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();

        try
        {
            System.Data.DataTable dt = null;
            string[] paramName = { "@Acadmic_year" };
            object[] paramValue = { Convert.ToInt32(HttpContext.Current.Session["Year"]) };
            dt = opration.Arvind_Returndt("sp_ExpenseDisplay", paramName, paramValue);
          if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)

                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.CollgCode = Convert.ToString(row["ID"]);
                    bussiness.ID = Convert.ToInt32(row["Expenditure_Code"]);
                    bussiness.Name = Convert.ToString(row["Expenditure_Name"]).ToUpper();
                    bussiness.FatherName = Convert.ToString(row["Expenditure_date"]);
                    bussiness.SurName = Convert.ToString(row["Amount"]);
                    bussiness.GRNumber = Convert.ToString(row["Discriptions"]);
                    bussiness.FormNumber = Convert.ToString(row["Payement_Type"]);
                    bussiness.CreatedDate = Convert.ToString(row["Who"]);
                    bussiness.ChequeDate = Convert.ToString(row["cheque_no"]);
                    bussiness.DueDate = Convert.ToString(row["cheque_date"]);
                    bussiness.BankName = Convert.ToString(row["BankName"]);
                    bussiness.AccountType = Convert.ToString(row["AccountNo"]);
                    //bussiness.BranchName = Convert.ToString(row["branch_name"]);
                   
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
    public static string Getexpens(string AccountHolderName)
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        System.Data.DataTable dtBanks = new System.Data.DataTable();
        OperationClass operation = new OperationClass();
       
        qry = string.Format(@"select Expenditure_Name,Expenditure_Code from tblExpenditureMaster where  Acadamic_Year={1} and AccountHolderName='{0}'", AccountHolderName, Convert.ToInt32(HttpContext.Current.Session["year"]));
        dtBanks = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dtBanks);

        return strResult;
    }


    [WebMethod]
    public static string GetBankList1()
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
    public static string GetAccountNumbers(string BankName, string Branch, string accountholder)
    {
        string strResult = string.Empty;
        string qry = string.Empty;
         string qry1 = string.Empty;
        System.Data.DataTable dt = new System.Data.DataTable();
        System.Data.DataTable BankName1 = new System.Data.DataTable();
        OperationClass operation = new OperationClass();

 

//        qry = string.Format(@" SELECT a.Id, a.AccountNo FROM tbl_AccountBankAccount a, TBL_ACCOUNTBANKLIST b, tbl_AccountBankMaster c
//WHERE b.id='{0}' AND a.Branch = '{1}' and c.BankName=b.id and   a.Acadamic_Year=c.Acadmic_year and  acadmic_year={2} ", BankName, Branch, Convert.ToInt32(HttpContext.Current.Session["year"]));


        qry = string.Format(@" select
AccountNo Id, AccountNo
  from tbl_AccountBankAccount where Acadamic_Year={2} 
  and AccountHolderName1='{3}' and BankId='{0}' and Branch='{1}'", BankName, Branch, Convert.ToInt32(HttpContext.Current.Session["year"]), accountholder);

        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }





    [WebMethod]
    public static string GetAccountNumbers1(string Bankid, string Branchid)
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        string qry1 = string.Empty;
        System.Data.DataTable dt = new System.Data.DataTable();
        System.Data.DataTable BankName1 = new System.Data.DataTable();
        OperationClass operation = new OperationClass();
        qry = string.Format(@" SELECT a.Id, a.AccountNo FROM tbl_AccountBankAccount a, tbl_AccountBankMaster c
WHERE a.BankId='{0}' AND a.Branch = '{1}'and  a.BankId=c.BankName and  a.Acadamic_Year=c.Acadmic_year and  Acadamic_Year={2}", Bankid, Branchid, Convert.ToInt32(HttpContext.Current.Session["year"]));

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
    public static string GetBranchList(string AccountHolderName)
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        System.Data.DataTable dt = new System.Data.DataTable();
        OperationClass operation = new OperationClass();
        //qry = string.Format(@"SELECT Expenditure_code,Expenditure_Name FROM dbo.tblExpenditureMaster where is_Cancel_Expenditure=0 and AccountHolder='{0}' ", AccountHolderName);
        qry = string.Format(@"select Bankname ,BankId  from tbl_AccountBankAccount 
where Acadamic_Year='{1}' and AccountHolderName1='{0}' group by Bankname ,BankId", AccountHolderName, Convert.ToInt32(HttpContext.Current.Session["year"]));

        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }



    [WebMethod]
    public static string GetBranchList1()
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
    public static List<BusinessEntities> GetExistingExpenditureDetails(int ReceptNo, string ExpenditureID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format(@"
select A.ID,Expenditure_type,Expenditure_Name,Expenditure_date,a.Amount,Discriptions,Payement_Type,
                                    Who,cheque_no,cheque_date,e.Id as bankid,E.BankName,d.Id as branchid,D.Branch,
                                     c.Id as accountid,AccountNo, VOUCHER_NO,f.ID as pettyid,f.PettyCashType
                                   from tblExpenditure_Entry a,tblExpenditureMaster b, tbl_AccountBankAccount c,tbl_AccountBankMaster d,TBL_ACCOUNTBANKLIST e, tbl_PettyCashEntry f
                                  where b.Expenditure_Code=a.Expenditure_type and A.ID={0}
                                   and c.BankId=a.bank_name and c.Branch=a.branch_name and  a.account=c.AccountNo 
                                   and c.BankId=a.bank_name and c.Branch=a.branch_name --and c.BankId=d.BankName 
                                   and e.Id=a.bank_name and Expenditure_type={1}  and A.Acadmic_year={2} 
                                   and f.AccountHolderName=a.AccountHolderName

", ReceptNo, ExpenditureID, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            System.Data.DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {

////                    string checkprevopenbalance = opration.ExecuteScalar4Command(string.Format(@"select openingbalance
////                    from tbl_accountbankaccount where  bankid in (select  id from tbl_accountBankList where BankName='{0}')  and AccountNo='{2}'
////                      and branch in (select ID FROM tbl_AccountBankMaster  WHERE BRANCH='{1}')", Convert.ToString(row["bank_name"]), Convert.ToString(row["branch_name"]), Convert.ToString(row["account"])));
////                    string updateopenbalance = opration.ExecuteScalar4Command(string.Format(@"update tbl_accountbankaccount set openingbalance={0}+{3} where bankid in (select  id from tbl_accountBankList where BankName='{4}') and branch in (select ID FROM tbl_AccountBankMaster  WHERE BRANCH='{1}') and AccountNo='{2}'", 
////                  checkprevopenbalance, Convert.ToString(row["branch_name"]), Convert.ToString(row["account"]), Convert.ToString(row["Amount"]), Convert.ToString(row["bank_name"])));


                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.CollgCode = Convert.ToString(row["ID"]);
                    bussiness.ID = Convert.ToInt32(row["Expenditure_type"]);
                    bussiness.Name = Convert.ToString(row["Expenditure_Name"]).ToUpper();
                    bussiness.FatherName = Convert.ToString(row["Expenditure_date"]);
                    bussiness.SurName = Convert.ToString(row["Amount"]);
                    bussiness.GRNumber = Convert.ToString(row["Discriptions"]);
                    bussiness.FormNumber = Convert.ToString(row["Payement_Type"]);
                    bussiness.CreatedDate = Convert.ToString(row["Who"]);
                    bussiness.ChequeDate = Convert.ToString(row["cheque_no"]);
                    bussiness.DueDate = Convert.ToString(row["cheque_date"]);
                    bussiness.BankName = Convert.ToString(row["BankName"]);
                    bussiness.BranchName = Convert.ToString(row["Branch"]);
                    bussiness.FatherMail = Convert.ToString(row["AccountNo"]);
                    bussiness.MotherMail = Convert.ToString(row["VOUCHER_NO"]);
                    bussiness.AccountType = Convert.ToString(row["PettyCashType"]);

                    bussiness.admissionstd = Convert.ToString(row["bankid"]);
                    bussiness.Author = Convert.ToString(row["branchid"]);
                    bussiness.BatchFor = Convert.ToString(row["accountid"]);
                    bussiness.AgencyName = Convert.ToString(row["pettyid"]);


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
    public static string GetBranchList1(string BankId , string Accountholder)
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        System.Data.DataTable dt = new System.Data.DataTable();
        OperationClass operation = new OperationClass();


        //qry = string.Format(@"SELECT Id, Branch FROM tbl_AccountBankMaster WHERE BankName = '{0}';", BankId);

//        qry = string.Format(@"SELECT b.BankName  BankName, a.Branch Branch,a.id FROM tbl_AccountBankMaster a, TBL_ACCOUNTBANKLIST b 
//WHERE b.Id  = '{0}' and a.BankName=b.id and a.BankName=b.Id and   Acadmic_year={1};", BankId, Convert.ToInt32(HttpContext.Current.Session["year"]));
//        qry = string.Format(@"SELECT a.BankName  BankName, a.Branch Branch,a.IFSCCode id FROM tbl_AccountBankMaster a, TBL_ACCOUNTBANKLIST b 
//WHERE b.BankName  = '{0}' and b.BankName=a.BankName and   Acadmic_year={1};", BankId, Convert.ToInt32(HttpContext.Current.Session["year"]));
        qry = string.Format(@"SELECT  Branch ,IFSCCode
   from tbl_AccountBankAccount where Acadamic_Year={1} 
  and AccountHolderName1='{2}' and Bankname='{0}' 
  group by Branch ,IFSCCode;", BankId, Convert.ToInt32(HttpContext.Current.Session["year"]), Accountholder);



        //qry = string.Format(@"SELECT Branch FROM tblbankMaster WHERE Bank_Name = '{0}';", BankId);
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static string GetBranchList2(string BankName)
    {
        string strResult = string.Empty;
        string qry = string.Empty;
        System.Data.DataTable dt = new System.Data.DataTable();
        OperationClass operation = new OperationClass();
        //qry = string.Format(@"SELECT Id, Branch FROM tbl_AccountBankMaster WHERE BankName = '{0}';", BankId);
        qry = string.Format(@"SELECT b.BankName  BankName, a.Branch Branch,a.id FROM tbl_AccountBankMaster a, TBL_ACCOUNTBANKLIST b 
WHERE a.BankName= '{0}' and a.BankName=b.id  and Acadmic_year={1};", BankName, Convert.ToInt32(HttpContext.Current.Session["year"]));

        //qry = string.Format(@"SELECT Branch FROM tblbankMaster WHERE Bank_Name = '{0}';", BankId);
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }


    [WebMethod]
    public static string Getsection()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        System.Data.DataTable dt = new System.Data.DataTable();

        string qry = string.Format(@"select  distinct  AccountHolderName 'PettyCashType',AccountHolder 'ID' from tblExpenditureMaster where Acadamic_Year={0} and AccountHolderName is not null;", Convert.ToInt32(HttpContext.Current.Session["year"]));
        //y

        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }
}