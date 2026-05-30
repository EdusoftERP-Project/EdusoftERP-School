using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Data;
using System.Globalization;
using System.IO;
using System.Text;

public partial class Hostel_HostelFeeEntry : System.Web.UI.Page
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
    public static string GetTotalPaid(string ID, string RadioVal)
    {
        string strResult = "", selectStatement = "";
        OperationClass operation = new OperationClass();
        List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
        List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code => !string.IsNullOrWhiteSpace(code)).ToList();
        string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
        if (RadioVal == "1")
        {
            selectStatement = string.Format(@"Select isnull(sum(ReceiptAmount),0)TotalReceipt,isnull(sum(FeePaid),0)TotalPaid from tbl_HostelFeeEntry 
where StudentCode='{0}' and acadmicyear='{1}' and BatchID in ({2}) ", ID, HttpContext.Current.Session["Year"], BatchCodeList);
        }
        //strResult = operation.ExecuteScalar4Command(selectStatement);
        DataTable dt = operation.GetTable4Command(selectStatement);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static string GetTotalPaidForUpdate(string ID, string RadioVal, string ReceiptNo)
    {
        string strResult = "", selectStatement = "";
        OperationClass operation = new OperationClass();
        List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
        List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code => !string.IsNullOrWhiteSpace(code)).ToList();
        string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
        if (RadioVal == "1")
        {
            selectStatement = string.Format(@"Select isnull(sum(ReceiptAmount),0)TotalReceipt,isnull(sum(FeePaid),0)TotalPaid from tbl_HostelFeeEntry 
where StudentCode='{0}' and acadmicyear='{1}' and BatchID in ({3}) and CreatedON<(Select CreatedON  from tbl_HostelFeeEntry where StudentCode='{0}' and acadmicyear='{1}' and ReceiptNO='{2}') "
, ID, HttpContext.Current.Session["Year"], ReceiptNo, BatchCodeList);
        }
        //strResult = operation.ExecuteScalar4Command(selectStatement);
        DataTable dt = operation.GetTable4Command(selectStatement);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static string InsertUpdateHostel(List<string> ilist)
    {
        string strResult = "", selectStatement = "";
        DateTime date = new DateTime();
        OperationClass operation = new OperationClass();

        if (ilist[12] != "null" && ilist[12] != "" && ilist[12] != "dd/MM/yyyy" && ilist[12] != null)
        {
            date = DateTime.ParseExact(ilist[12], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            ilist[12] = date.ToString("MM/dd/yyyy");
        }
        else
        {
            ilist[12] = null;
        }

        //For Hostel
        if (ilist[0] == "1")
        {
            //Addition
            if (ilist[1] == "1")
            {
                selectStatement = string.Format(@"Select isnull(max(ReceiptNo),0)+1 ReceiptNo from tbl_HostelFeeEntry
where AcadmicYear='{0}' ", HttpContext.Current.Session["Year"]);


                string ReceiptNo = operation.ExecuteScalar4Command(selectStatement);

                string insertStatement = string.Format(@"if not exists(Select * from tbl_HostelFeeEntry where id='-10') begin insert into tbl_HostelFeeEntry 
(ReceiptNo,StudentCode,BatchID,AcadmicYear,ReceiptAmount,Concession,FeePaid,NetFee,PreviousPaid,BankName,BranchName,ChequeDDNo,ChequeDate,PayMode,CreatedOn,CreatedBy,Remaining,batch,class_name,division,Room_no) values
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}',getDate(),'{14}',{15},'{16}','{17}','{18}',{19})Select 100 end else begin select -100 end",
ReceiptNo, ilist[2], ilist[3], HttpContext.Current.Session["Year"], ilist[7], ilist[4], //5 Till Concession
ilist[8], ilist[5], ilist[6], //8 Till PreviousPaid
ilist[9], ilist[10], ilist[11], ilist[12], ilist[13], HttpContext.Current.Session["UserID"], ilist[15], ilist[16], ilist[17], ilist[18], ilist[19] //14
);
                strResult = operation.ExecuteScalar4Command(insertStatement);
                if (strResult == "100")
                {
                    strResult = ReceiptNo;
                }
            }
            //Updation
            else if (ilist[1] == "2")
            {
                string UpdateStatement = string.Format(@"if exists(Select * from tbl_HostelFeeEntry where ReceiptNo='{0}' and StudentCode='{1}' and AcadmicYear='{2}') 
begin Update tbl_HostelFeeEntry set ReceiptAmount='{3}',Concession='{4}',FeePaid='{5}',NetFee='{6}',PreviousPaid='{7}',BankName='{8}',BranchName='{9}',ChequeDDNo='{10}',
ChequeDate='{11}',PayMode='{12}',ModifiedOn=getDate(),ModifiedBy='{13}',Remaining='{14}' where ReceiptNo='{0}' and StudentCode='{1}' and AcadmicYear='{2}' Select 200 end else begin select -200 end",
ilist[14], ilist[2], HttpContext.Current.Session["Year"], ilist[7], ilist[4], //4 Till Concession
ilist[8], ilist[5], ilist[6], //7 Till PreviousPaid
ilist[9], ilist[10], ilist[11], ilist[12], ilist[13], HttpContext.Current.Session["UserID"],//13
ilist[15]
);
                strResult = operation.ExecuteScalar4Command(UpdateStatement);

            }
        }
        //For Mess    
        else
        {
        }

        return strResult;
    }

    [WebMethod]
    public static string GetHostelReceipt(string ReceiptNo, string RadioVal)
    {
        string strResult = "", selectStatement = "";
        OperationClass operation = new OperationClass();
        List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
        List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code => !string.IsNullOrWhiteSpace(code)).ToList();
        string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
        if (RadioVal == "1")
        {
            selectStatement = string.Format(@"Select a.StudentCode,b.Surname,b.Name,b.FatherName,b.TotalFees,a.Concession,a.NetFee,a.Remaining,a.ReceiptAmount,
a.BankName,a.BranchName,a.ChequeDDNO,Convert(varchar(10),a.ChequeDate,103)ChequeDate,a.PayMode,a.batch,a.class_name,a.division
from tbl_HostelFeeEntry a,tblhostelregistration b
where a.StudentCode=b.StudentCode and a.ReceiptNo='{0}' and a.BatchID in ({1})", ReceiptNo, BatchCodeList);
        }

        DataTable dt = operation.GetTable4Command(selectStatement);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }



    [WebMethod]
    public static List<string> GetDetailsOnStudentCode(string ID, string RadioVal)
    {
        string selectStatement = "";
        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();
        List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
        List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code => !string.IsNullOrWhiteSpace(code)).ToList();
        string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
        if (RadioVal == "1")
        {
            selectStatement = string.Format(@"Select a.Applicant_type,a.Surname,a.Name,a.Father_Name,a.Batch_code,b.TotalFees,b.class_name,b.division,b.roomno from tbladmissionfeemaster a,tblhostelregistration b
where a.Applicant_type=b.StudentCode and a.acadmic_year=b.year and a.applicant_type in (Select distinct StudentCode from tblhostelregistration  where year='{0}' and
StudentCode like '%{1}%') and a.acadmic_year={0} and a.Batch_Code in ({2})", HttpContext.Current.Session["year"], ID, BatchCodeList);
        }

        DataTable dt = operation.GetTable4Command(selectStatement);
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow row in dt.Rows)
            {
                ilist.Add(row["Applicant_type"].ToString() + " | " + row["Surname"].ToString() + " | " + row["Name"].ToString() + " | "
                    + row["Father_Name"].ToString() + " | " + row["Batch_code"].ToString() + " | " + row["class_name"].ToString() + "|" + row["division"].ToString() + "|"
                    + row["TotalFees"].ToString() + " | " + row["roomno"].ToString());
            }
        }

        return ilist;
    }

    [WebMethod]
    public static void ViewFile(string ReceiptNo)
    {
        try
        {
            OperationClass operation = new OperationClass();
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code => !string.IsNullOrWhiteSpace(code)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
            string strResult = string.Format(@"Select distinct c.Applicant_type 'Code',upper(c.SurName+' '+c.Name) as 'Name',c.Roll_Number 'RollNo',b.CompanyName,b.Address,b.acadmicyear,a.ReceiptNo,d.TotalFees,a.Remaining,a.Concession,a.receiptamount ,Convert(varchar(10),a.CreatedOn,103)'Date',a.BankName,a.BranchName,a.ChequeDDNo,convert(varchar(10),ChequeDate,103)ChequeDate,a.PayMode from 
tbl_HostelFeeEntry a, tblcompanymaster b,tbladmissionfeemaster c,tblhostelregistration d    where  a.StudentCode=c.Applicant_type and a.AcadmicYear=b.CompanyCode   
and a.AcadmicYear=c.Acadmic_Year and d.studentcode = a.studentcode and a.ReceiptNo='{0}' and a.BatchID in ({1})", ReceiptNo, BatchCodeList);
            //DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt"];

            DataTable dtadmission = operation.GetTable4Command(strResult);
            createhtml(dtadmission, "HostelFeeReceipt", "HostelFeeEntry", 0);
        }
        catch (Exception ex)
        {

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

    public static void createhtml(System.Data.DataTable dt, string FileName, string HearderName, Int32 MinusColumn)
    {
        StringBuilder sb = new StringBuilder();
        OperationClass operation = new OperationClass();

        try
        {
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<Html><head>");
            sb.Append("<style type=\"text/css\">");

            sb.Append(".tdleft { border: solid 1px; border-left: none;}");
            sb.Append(".tdtop { border: solid 1px; border-top: none;}");
            sb.Append(".tdtopleft{border: solid 1px; border-left: none;border-top: none;}");
            sb.Append(".tdall{border: solid 1px;}");
            sb.Append(".tdbottomleft{border: solid 1px; border-bottom: none; border-left: none;}");

            sb.Append("</style>");
            sb.Append("</head>");

            sb.Append("<div style='font-size: 13.0px; font-family:Book Antiqua; border: 0px; border-style: solid;' >");
            sb.Append("<div align='center' style='margin-bottom: 5px; margin-top: 5px; margin-right:10px;margin-left:10px;'>");
            sb.Append("<div align='center' style='width:100%;'>");

            sb.Append("<Table  border='0' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");
            sb.Append("<Tr><Td align='right' style='margin-top:0px;'>");
            sb.Append("<img style='width:120px;height:100ox;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../images/Picture3.png")) + "\"/></td><td>");
            sb.Append("<td>");
            // sb.Append("<Td align='left'><font style='Book antiqua;font-size:10.0pt;'><i>&nbsp;&nbsp;&nbsp;&nbsp;SMT. SHYAMPATI DEVI MISHRA EDUCATIONAL TRUST'S</i></font><br/><font style='font-size:12.0pt; font-family:Cooper Black;'>" + Convert.ToString(dt.Rows[0]["CompanyName"]) + "</font></td>");

            DataTable qry = operation.GetTable4Command(string.Format(@"SELECT CompanyName,Address,phonenumber FROM tblcompanymaster WHERE CompanyCode = {0};", Convert.ToString(HttpContext.Current.Session["Year"].ToString())));

            sb.Append("<Td align='left'>");
            sb.Append("<div style='text-align: center; font-family:Times New Roman;font-weight:bold; color:blue; font-size: 15px;'><h3>" + qry.Rows[0]["CompanyName"] + "</h3></div>");
            sb.Append("<div style='text-align: center; font-family:Times New Roman;font-weight:bold; line-height: 0.0; padding-right: 60px;'><h3>" + qry.Rows[0]["Address"] + "</h3></div>");
            sb.Append("<div style='text-align: center; font-family:Times New Roman;font-weight:bold;'><h3>TEL NO.:" + qry.Rows[0]["phonenumber"] + "</h3></div>");

            sb.Append("</TABLE>");
            sb.Append("</header>");
            sb.Append("<table align='center'><tr><td align='center'><font style='font-size:15.0pt; font-family:Times New Roman; font-weight:bold;'> RECEIPT</font></td></tr></table>");

            sb.Append("<table align='center' cellSpacing='0' cellPadding='0'><tr><td colspan='3'>_____________________________________________________________________</td></tr><tr><td>");
            sb.Append("<font style='font-size:13.0pt; font-family:Times New Roman;'>Acadmic Year&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(HttpContext.Current.Session["acadmicyear"]) + "</font>");
            sb.Append("</td></tr><tr><td style='width:35%'>");
            sb.Append("<font style='font-size:13.0pt; font-family:Times New Roman;'>Receipt No&nbsp;&nbsp&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["ReceiptNo"]) + "</font>");
            sb.Append("</td><td style='width:35%'></td><td style='width:35%' >");

            sb.Append("<font style='font-size:13.0pt; font-family:Times New Roman;' align='left'>Date&nbsp;&nbsp&nbsp;&nbsp;&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["Date"]) + "</font>");
            sb.Append("</td></tr><tr><td colspan='3'>");
            sb.Append("<font style='font-size:13.0pt; font-family:Times New Roman;' >Student Name&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["Name"]).ToUpper() + "</font>");
            sb.Append("</td>");
            sb.Append("<tr><td style='width:35%'>");
            sb.Append("<font style='font-size:13.0pt; font-family:Times New Roman;' align='left'>Code&nbsp&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["Code"]).ToUpper() + "</font>");
            sb.Append("</td><td style='width:35%'><td style='width:30%'>");


            sb.Append("<font style='font-size:13.0pt; font-family:Times New Roman;' align='left'>Roll No&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["RollNo"]).ToUpper() + "</font>");
            sb.Append("</td></tr>");

            sb.Append("<tr><td style='width:35%'>");
            sb.Append("</td></tr><tr><td colspan='3'>_____________________________________________________________________</td></tr><tr><td align='center' style='width:30%'>");
            sb.Append("<font style='font-size:13.0pt; font-family:Times New Roman;'>Total Fee</font>");
            sb.Append("</td><td></td><td style='text-align:right;'>");
            sb.Append("<font style='font-size:13.0pt; font-family:Times New Roman; margin-right:120;'>" + Convert.ToString(dt.Rows[0]["TotalFees"]).PadLeft(10, ' ') + "");
            sb.Append("</td></tr><tr><td align='center' style='width:30%'>");

            sb.Append("<font style='font-size:13.0pt; font-family:Times New Roman;'>Concession</font>");
            sb.Append("</td><td></td><td style='text-align:right;'>");
            sb.Append("<font style='font-size:13.0pt; font-family:Times New Roman; margin-right:120;'>" + Convert.ToString(dt.Rows[0]["Concession"]).PadLeft(10, ' ') + "</font>");
            sb.Append("</td></tr><tr><td align='center' style='width:30%'>");

            sb.Append("<font style='font-size:13.0pt; font-family:Times New Roman;'>FeePaid</font>");
            sb.Append("</td><td></td><td style='text-align:right;'>");
            sb.Append("<font style='font-size:13.0pt; font-family:Times New Roman; margin-right:120;'>" + Convert.ToString(dt.Rows[0]["receiptamount"]).PadLeft(10, ' ') + "</font>");
            sb.Append("</td></tr><tr><td align='center' style='width:30%'>");


            sb.Append("<font style='font-size:13.0pt; font-family:Times New Remaining;'>Remaining</font>");
            sb.Append("</td><td></td><td style='text-align:right;'>");

            sb.Append("<font style='font-size:13.0pt; font-family:Times New Roman; margin-right:120;'>" + Convert.ToString(dt.Rows[0]["Remaining"]).PadLeft(10, ' ') + "</font>");
            sb.Append("</td></tr><tr><td align='center' style='width:30%'>");

            sb.Append("</td></tr>");

            if (Convert.ToInt32(dt.Rows[0]["PayMode"]) == 2)
            {
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr><tr><td  style='width:30%'>");
                sb.Append("<tr><td style='width:35%'>");
                sb.Append("<font style='font-size:13.0pt; font-family:Times New Roman;'>&nbsp;&nbsp;&nbsp;</font>");
                sb.Append("<span style='width:13px;'></span>");
                sb.Append("<font style='font-size:13.0pt; font-family:Times New Roman;'>Bank Name &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["BankName"]).ToUpper() + " </font>");
                sb.Append("</td></tr> ");

                sb.Append("<tr><td style='width:35%'>");
                sb.Append("<font style='font-size:13.0pt; font-family:Times New Roman;'>&nbsp;&nbsp;&nbsp;</font>");
                sb.Append("<span style='width:13px;'></span>");
                sb.Append("<font style='font-size:13.0pt; font-family:Times New Roman;'>Branch Name &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["BranchName"]).ToUpper() + "</font>");
                sb.Append("</td></tr> ");

                sb.Append("<tr><td style='width:35%'>");
                sb.Append("<font style='font-size:13.0pt; font-family:Times New Roman;'>&nbsp;&nbsp;&nbsp;</font>");
                sb.Append("<span style='width:15px;'></span>");
                sb.Append("<font style='font-size:13.0pt; font-family:Times New Roman;'>Cheque No &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["ChequeDDNo"]).ToUpper() + "</font>");
                sb.Append("</td></tr> ");

                sb.Append("<tr><td style='width:35%'>");
                sb.Append("<font style='font-size:13.0pt; font-family:Times New Roman;'>&nbsp;&nbsp;&nbsp;</font>");
                sb.Append("<span style='width:15px;'></span>");
                sb.Append("<font style='font-size:13.0pt; font-family:Times New Roman;'>Cheque Date &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["ChequeDate"]).ToUpper() + "</font>");
                sb.Append("</td></tr> ");
                sb.Append("</td></tr>");
            }

            sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
            sb.Append("<font style='font-size:15.0pt; font-family:Times New Roman;'>Next Installment Amount </font>");
            sb.Append("<tr><td colspan='3'></td></tr>");


            sb.Append("<tr><td style='width:30%; height:90px;'></td>");
            sb.Append("<td style='width:30%; height:90px;'><img style='width:80px; margin:0px; height:69px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/RoundStamp.jpeg")) + "\"/></td></tr>");
            sb.Append("<tr><td style='width:35%'>");
            sb.Append("<font style='font-size:13.0pt; font-family:Times New Roman;'>User ID:" + Convert.ToString(HttpContext.Current.Session["Username"]) + "</font>");
            sb.Append("</td><td style='width:13%'></td><td>");
            sb.Append("<font style='font-size:13.0pt; font-family:Times New Roman;'>Receiver's Signature</font>");

            sb.Append("</td></tr></table>");

            sb.Append("<footer style='margin-down:0px'>");
            sb.Append("<table>");
            sb.Append("<tr><td height='50px' colspan='3'></td></tr>");

            sb.Append("</table>");
            sb.Append("</footer>");

            sb.Append("</div>");
            sb.Append("</div>");
            sb.Append("</div>");
            sb.Append("</Table>");

            //FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/Admin/" + FileName + ".html"));
            //if (ff1.Exists)
            //    ff1.Delete();
            //using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/Admin/" + FileName + ".html"), false))
            //{
            //    sw.Write(sb);
            //    sw.Close();
            //}


            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + FileName + ".html"));
            if (ff1.Exists)
                ff1.Delete();
            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/" + FileName + ".html"), false))
            {
                sw.Write(sb);
                sw.Close();
            }
        }
        catch (Exception acc)
        {
        }
    }

}