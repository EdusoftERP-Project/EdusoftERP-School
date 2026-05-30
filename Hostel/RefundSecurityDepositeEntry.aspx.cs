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

public partial class HOSTEL_RefundSecurityDepositeEntry : System.Web.UI.Page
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
    public static List<string> GetDetailsOnStudentCode(string ID, string RadioVal)
    {
        string selectStatement = "";
        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();

        if (RadioVal == "1")
        {
            selectStatement = string.Format(@"select distinct a.StudentCode , a.Surname, a.Name, FatherName , a.SecurityFees ,a.RoomNo,a.batchcode,a.class_name,a.division
from tblhostelregistration a,tblBoarding_RoomMaster b , tbladmissionfeemaster c
where RTRIM(LTRIM(lower(a.StudentCode)))!='new' and a.StudentCode=c.Applicant_type and
a.RoomNo=b.RoomNo and a.Acadmic_Year={0} and StudentCode={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), ID);
        }

        DataTable dt = operation.GetTable4Command(selectStatement);
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow row in dt.Rows)
            {
                ilist.Add(row["StudentCode"].ToString() + " | " + row["Surname"].ToString() + " | " + row["Name"].ToString() + " | "
                    + row["FatherName"].ToString() + " | " + row["RoomNo"].ToString() + " | " + row["SecurityFees"].ToString()+"|"+row["batchcode"].ToString()+"|"+row["class_name"].ToString()+"|"+row["division"].ToString());
            }
        }

        return ilist;
    }

    [WebMethod]
    public static string chkforbalance(string ID, string RadioVal)
    {
        string totalfee = "",remaining="",remaining2="";

        string strResult = string.Empty;

        int total = 0, balance = 0,balance2=0;   List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();

        if (RadioVal == "1")
        {
            totalfee = string.Format(@"select hostelfees from tblhostelregistration where studentcode={1} and year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]), ID);

            remaining = string.Format(@"select min (remaining) from tbl_HostelFeeEntry where studentcode={1} and acadmicyear={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]), ID);

            remaining2 = string.Format(@"select min (remaining) from tbl_MessFeeEntry where studentcode={1} and acadmicyear={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]), ID);
        }

        DataTable dt = operation.GetTable4Command(totalfee);
        DataTable dt1 = operation.GetTable4Command(remaining);
        DataTable dt12 = operation.GetTable4Command(remaining2);

        total = Convert.ToInt32(dt.Rows[0][0]);
        balance = Convert.ToInt32(dt1.Rows[0][0]);
        balance2 = Convert.ToInt32(dt12.Rows[0][0]);

        if (balance != 0 || balance2!=0)
        {
            strResult = "1";
        }
        else {
            strResult = "0";
        }
     

        return strResult;
    }

    [WebMethod]
    public static List<string> GetstudentCodeByClass(string StudentCode)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatement = string.Format(@"select distinct Applicant_type, a.SurName,a.Name,a.Father_Name,c.RoomNo ,c.ID,c.SecurityDeposite from tbladmissionfeemaster a ,tblBoarding_HostelRegister b,tblBoarding_RoomMaster c where RTRIM(LTRIM(lower(a.applicant_type)))!='new' and a.Applicant_type=b.StudentCode and b.RoomNo=c.ID and 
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

    //    [WebMethod]
    //    public static string GetDetailsOnStudentCode(string ID)

    //    {
    //        OperationClass opration = new OperationClass();
    //        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
    //            opration.AcadmicYear();
    //        string strResult = string.Empty;
    //        OperationClass operation = new OperationClass();
    //        string qry = "";
    //        qry = string.Format(@"select distinct a.StudentCode , a.Surname, a.Name, FatherName , a.SecurityFees ,a.RoomNo
    //from tblhostelregistration a,tblBoarding_RoomMaster b , tbladmissionfeemaster c
    //where RTRIM(LTRIM(lower(a.StudentCode)))!='new' and a.StudentCode=c.Applicant_type and
    //a.RoomNo=b.RoomNo and a.Acadmic_Year={0} and StudentCode={1}",Convert.ToInt32(HttpContext.Current.Session["Year"]), ID);
    //        DataTable dt = opration.GetTable4Command(qry);
    //        strResult = operation.ConvertDataTableTojSonString(dt);
    //        return strResult;
    //    }

    [WebMethod]
    //                                      Date        ,StudentCode        ,RoomNo         ReturnAmt        ,DeductionAmt       ,Val        , IsSelected         ,Remark,     
    public static string InsertData(string Date, string StudentCode, string RoomNo, string ReturnAmt, string DeductionAmt, string Val, string IsSelected, string Remark,string batch,string Class,string division)
    {
        string strResult = string.Empty;
        string qry = ""; string qry1 = "";
        DateTime Date1 = DateTime.Now;
        OperationClass operation = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operation.AcadmicYear();

        if (Val == "1")
        {
            Date1 = DateTime.ParseExact(Date, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            Date = Date1.ToString("MM/dd/yyyy");

            qry = string.Format(@"insert into tblBoarding_RefundSecurityDeposite(date,StudentCode,RoomNo,ReturnAmt,Deduction,Academic_year,Created_by,Created_On,Remark,In_Active,class_name,division,batch)
VALUES('{0}', '{1}', '{2}', '{3}', {4}, '{5}',{6},GETDATE(),'{7}','{8}','{9}','{10}','{11}');
SELECT @@IDENTITY;",

                    Date,
                    StudentCode,
                    RoomNo,
                    ReturnAmt,
                    DeductionAmt,
                    Convert.ToInt32(HttpContext.Current.Session["Year"]),
                    Convert.ToInt32(HttpContext.Current.Session["UserId"]),
                    Remark,
                    IsSelected,
                    Class,division,batch
                    );
            strResult = operation.ExecuteScalar4Command(qry);

            qry1 = operation.ExecuteScalar4Command(string.Format(@" update tblhostelregistration set SecurityFees={0} , In_Active=1 where StudentCode='{1}'", ReturnAmt, StudentCode));

        }


        return strResult;
    }

    [WebMethod]
    public static string DisplayRefundSecurityAmt()
    {

        List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
        List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
        string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

//        qry = string.Format(@"select distinct c.ReceiptNo,isnull(convert(varchar,c.date,103),'')Date,c.StudentCode,d.RoomNo,d.SecurityDeposite,c.ReturnAmt,c.Deduction 
//from tblhostelregistration a,tbl_MessFeeEntry b,tblBoarding_RefundSecurityDeposite c,tblBoarding_RoomMaster d 
//where a.StudentCode=b.StudentCode  and a.RoomNo=d.RoomNo and a.RoomNo=c.RoomNo and c.RoomNo=d.RoomNo and c.Academic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
//        dt = operation.GetTable4Command(qry);

        qry = string.Format(@"select distinct c.ReceiptNo,isnull(convert(varchar,c.date,103),'')Date,c.StudentCode,d.RoomNo,d.SecurityDeposite,c.ReturnAmt,c.Deduction
from tblhostelregistration a,tbl_MessFeeEntry b,tblBoarding_RefundSecurityDeposite c,tblBoarding_RoomMaster d 
where a.StudentCode=b.StudentCode  and c.RoomNo=d.RoomNo and c.Academic_year={0} and BatchCode in ({1})", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCodeList);
        dt = operation.GetTable4Command(qry);

        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static string EditRefundAmt3(string ID)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select distinct c.ReceiptNo,isnull(convert(varchar,c.date,103),'')Date,c.StudentCode,e.SurName,e.Name,c.class_name,c.division,c.batch,
e.Father_Name,c.RoomNo,d.SecurityDeposite,c.ReturnAmt,c.Deduction,d.RoomNo as 'RoomNo1' ,c.Remark
from tblBoarding_RefundSecurityDeposite c,tblBoarding_RoomMaster d,tbladmissionfeemaster e 
where c.StudentCode=e.Applicant_type and c.RoomNo=d.RoomNo and c.Academic_year={1} and c.ReceiptNo={0};",
 ID, Convert.ToInt32(HttpContext.Current.Session["Year"]));
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static string UpdateRefundInfo(string Date, string StudentCode, string RoomNo, string ReturnAmt, string DeductionAmt, string Val, string ID, string Remark)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = ""; string newDate = "";
        DateTime Date1 = DateTime.Now;
        OperationClass operation = new OperationClass();
        if (Val == "2")
        {

            Date1 = DateTime.ParseExact(Date, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            newDate = Date1.ToString("MM/dd/yyyy");

            qry = string.Format(@"update tblBoarding_RefundSecurityDeposite set date='{0}',StudentCode='{1}',RoomNo='{2}',ReturnAmt='{3}',Deduction='{4}', Remark='{5}' ,Academic_year='{6}',Modified_by={7},Modified_on= GETDATE() where ReceiptNo={8};
	SELECT '200';", newDate,
                    StudentCode,
                    RoomNo,
                    ReturnAmt,
                    DeductionAmt,
                    Remark,
                    Convert.ToInt32(HttpContext.Current.Session["Year"]),
                    Convert.ToInt32(HttpContext.Current.Session["UserId"]), ID);
            dt = operation.GetTable4Command(qry);
        }

        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }


    [WebMethod]
    public static void ViewFile(string ReceiptNo)
    {
        try
        {

            OperationClass operationclass = new OperationClass();

//            DataTable dt = operationclass.GetTable4Command(string.Format(@"select distinct e.ReceiptNo as Receiptno,a.Roll_Number as RollNumber,upper(a.Surname+' '+a.Name+' '+a.Father_Name) as 'Name',
//upper(Applicant_type) 'code',
//e.ReturnAmt, e.Deduction, convert(varchar,e.date,103) Date,
//b.Batch_for 'Class',b.Stream,b.Class_Group, 
//isnull(upper(b.Divison),'') division,upper(Companyname)Collegename,
//Address,convert(varchar,due_date,103) 'DueDate',Note
//from tbladmissionfeemaster a,tblbatchmaster_new b,tblcompanymaster c,tblBoarding_RefundSecurityDeposite e,tblBoarding_RoomMaster f 
//where a.batch_id=b.batch_Id and a.Applicant_type=e.StudentCode and e.RoomNo=f.RoomNo and  e.ReceiptNo={0} and 
//e.Academic_year={1} and companycode={1} ", ReceiptNo, Convert.ToInt32(HttpContext.Current.Session["Year"]),
// Convert.ToInt32(HttpContext.Current.Session["UserID"])));

            DataTable dt = operationclass.GetTable4Command(string.Format(@"select distinct e.ReceiptNo as Receiptno,a.Roll_Number as RollNumber,upper(a.Surname+' '+a.Name+' '+a.Father_Name) as 'Name',
upper(Applicant_type) 'code',
e.ReturnAmt, e.Deduction, convert(varchar,e.date,103) Date,f.securitydeposite SD,
b.Batch_for 'Class', a.Division as  division,upper(Companyname)Collegename,
Address,convert(varchar,due_date,103) 'DueDate'
from tbladmissionfeemaster a,tblbatchmaster b,tblcompanymaster c,tblBoarding_RefundSecurityDeposite e,tblBoarding_RoomMaster f 
where a.Batch_Code=b.BatchCode and a.Class_Name=b.Batch_for and a.Batch_Code=e.batch and a.Class_Name=e.class_name and a.Division=e.division and a.Applicant_type=e.StudentCode and e.RoomNo=f.RoomNo and  e.ReceiptNo={0} and 
e.Academic_year={1} and companycode={1}", ReceiptNo, Convert.ToInt32(HttpContext.Current.Session["Year"]),
Convert.ToInt32(HttpContext.Current.Session["UserID"])));

            createHtmlSecurityRefundAmt(dt, "RefundSecurityDepositeReceipt", "Refund Security Deposite Receipt");
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public static void  createHtmlSecurityRefundAmt(DataTable dt, string FileName, string HeaderName)
    {

        StringBuilder sb = new StringBuilder();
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

        try
        {
 sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<BR>");
            if (dt.Rows.Count <= 65536)
            {
               // OperationClass operation = new OperationClass();
                sb.Append("<header valign='top'>");
                sb.Append("<Table border='0' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");
                sb.Append("<Tr><Td align='right' style='margin-top:0px;' rowspan='3'>");
                //sb.Append("<img style='width:50px;height:50ox;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../images/logo.gif")) + "\"/></td><td>");
                sb.Append("<td>");
                sb.Append("<Td align='left'><font style='Book antiqua;font-size:10.0pt;'><i>&nbsp;&nbsp;&nbsp;&nbsp;" + HttpContext.Current.Session["trust"].ToString() + "</i></font><br/><font style='font-size:12.0pt; font-family:Cooper Black;'>" + Convert.ToString(companyname) + "</font></td>");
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
              //  sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;' align='left'>Batch&nbsp;&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["batch"]).ToUpper() + "</font>");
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
                sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman; margin-right:120;'>" + Convert.ToString(dt.Rows[0]["SD"]).PadLeft(10, ' ') + "");
                sb.Append("</td></tr><tr><td align='center' style='width:30%'>");
                sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;'>RETURN AMT</font>");
                sb.Append("</td><td></td><td style='text-align:right;'>");
                sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman; margin-right:120;'>" + Convert.ToString(dt.Rows[0]["ReturnAmt"]).PadLeft(10, ' ') + "</font>");
                sb.Append("</td></tr><tr><td align='center' style='width:30%'>");
                sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;'>DEDUCTED AMT</font>");
                sb.Append("</td><td></td><td style='text-align:right;'>");
                sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman; margin-right:120;'>" + Convert.ToString(dt.Rows[0]["Deduction"]).PadLeft(10, ' ') + "</font>");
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

            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + FileName + ".html"));
            if (ff1.Exists)
                ff1.Delete();
            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/" + FileName + ".html"), false))
            {
                sw.Write(sb);
                sw.Close();
            }
        }

        }
        catch (Exception acc)
        {
        }

    }
           
                   
        
 












        //if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/")))
        //    Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/"));


        //FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/" + FileName + ".html"));
        //if (ff.Exists)
        //    ff.Delete();


    //    if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["UserName"])))) ;
    //    Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["Username"])));

    //    FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles") + Convert.ToString(HttpContext.Current.Session["Username"]) + "/" + FileName + ".html");
    //    if (ff.Exists)
    //        ff.Delete();
        
    //    StringBuilder sb = new StringBuilder();

       

    //        sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
    //        sb.Append("<BR>");
    //        if (dt.Rows.Count <= 65536)
    //        {
    //            OperationClass operation = new OperationClass();
    //            sb.Append("<header valign='top'>");
    //            sb.Append("<Table border='0' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");
    //            sb.Append("<Tr><Td align='right' style='margin-top:0px;' rowspan='3'>");
    //            //sb.Append("<img style='width:50px;height:50ox;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../images/logo.gif")) + "\"/></td><td>");
    //            sb.Append("<td>");
    //            sb.Append("<Td align='left'><font style='Book antiqua;font-size:10.0pt;'><i>&nbsp;&nbsp;&nbsp;&nbsp;SMT. SHYAMPATI DEVI MISHRA EDUCATIONAL TRUST'S</i></font><br/><font style='font-size:12.0pt; font-family:Cooper Black;'>IRIS INTERNATIONAL SCHOOL & JUNIOR COLLEGE</font></td>");
    //            sb.Append("</TABLE>");
    //            sb.Append("</header>");
    //            sb.Append("<table align='center'><tr><td align='center'><font style='font-size:12.0pt; font-family:Times New Roman; font-weight:bold;'> RECEIPT(" + HeaderName.ToUpper() + ")</font></td></tr></table>");

    //            sb.Append("<table align='center' cellSpacing='0' cellPadding='0'><tr><td colspan='3'>_____________________________________________________________________</td></tr><tr><td>");
    //            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;'>Acadmic Year&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(HttpContext.Current.Session["acadmicyear"]) + "</font>");
    //            sb.Append("</td></tr><tr><td style='width:30%'>");
    //            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;'>Receipt No&nbsp;&nbsp&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["ReceiptNo"]) + "</font>");
    //            sb.Append("</td><td style='width:30%'></td><td style='width:30%' >");

    //            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;' align='left'>Date&nbsp;&nbsp&nbsp;&nbsp;&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["Date"]) + "</font>");
    //            sb.Append("</td></tr><tr><td colspan='3'>");
    //            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;' >Student Name&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["Name"]).ToUpper() + "</font>");
    //            sb.Append("</td>");
    //            sb.Append("<tr><td style='width:30%'>");
    //            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;' align='left'>Code&nbsp&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["Code"]).ToUpper() + "</font>");
    //            sb.Append("</td><td style='width:30%'><td style='width:30%'>");
    //          //  sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;' align='left'>Batch&nbsp;&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["batch"]).ToUpper() + "</font>");
    //            sb.Append("</td></tr>");
    //            // sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;' >GR Number&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["GRNumber"]).ToUpper() + "</font>");

    //            sb.Append("<tr><td style='width:30%'>");
    //            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;' >Class&nbsp;&nbsp&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["Class"]).ToUpper() + "</font>");
    //            sb.Append("</td><td style='width:30%'><td style='width:30%'>");
    //            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;' align='left'>Roll No&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["RollNumber"]).ToUpper() + "</font>");
    //            sb.Append("</td></tr>");
    //            sb.Append("<tr><td style='width:30%'>");
    //            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;' >Division&nbsp;&nbsp&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["division"]).ToUpper() + "</font>");
    //            sb.Append("</td></tr>");
    //            sb.Append("<tr><td style='width:30%'>");
    //            sb.Append("</td></tr><tr><td colspan='3'>_____________________________________________________________________</td></tr><tr><td align='center' style='width:30%'>");
    //            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;'>SECURITY DEPOSITE AMT</font>");
    //            sb.Append("</td><td></td><td style='text-align:right;'>");
    //            //sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman; margin-right:120;'>" + Convert.ToString(dt.Rows[0]["SecurityDeposite"]).PadLeft(10, ' ') + "");
    //            sb.Append("</td></tr><tr><td align='center' style='width:30%'>");
    //            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;'>RETURN AMT</font>");
    //            sb.Append("</td><td></td><td style='text-align:right;'>");
    //            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman; margin-right:120;'>" + Convert.ToString(dt.Rows[0]["ReturnAmt"]).PadLeft(10, ' ') + "</font>");
    //            sb.Append("</td></tr><tr><td align='center' style='width:30%'>");
    //            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;'>BALANCE AMT</font>");
    //            sb.Append("</td><td></td><td style='text-align:right;'>");
    //            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman; margin-right:120;'>" + Convert.ToString(dt.Rows[0]["Deduction"]).PadLeft(10, ' ') + "</font>");
    //            sb.Append("</td></tr><tr><td align='right' style='width:30%'>");

    //            sb.Append("</td></tr><tr><td height='60px' colspan='3'></td></tr>");
    //            sb.Append("<tr><td style='width:30%'>");
    //            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;'>User ID:" + Convert.ToString(HttpContext.Current.Session["Username"]) + "</font>");
    //            sb.Append("</td><td style='width:10%'></td><td>");
    //            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;'>Receiver's Signature</font>");

    //            sb.Append("</td></tr></table>");

    //            sb.Append("<footer style='margin-down:0px'>");
    //            sb.Append("<table>");
    //            sb.Append("<tr><td height='40px' colspan='3'></td></tr>");
    //            sb.Append("</table>");
    //            sb.Append("</footer>");
    //        }
    //        using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/") + FileName + ".html", false))
    //        {
    //            sw.WriteLine(sb);
    //            sw.Close();
    //            sb = null;
    //        }
    //        return FileName + ".html";
     
        
      
    //}

    public string MakeImageSrcData(string filename)
    {
        FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);
        byte[] filebytes = new byte[fs.Length];
        fs.Read(filebytes, 0, Convert.ToInt32(fs.Length));
        return "data:image/png;base64," +
          Convert.ToBase64String(filebytes, Base64FormattingOptions.None);
    }

}