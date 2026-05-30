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

public partial class Entry_HoldingStudent : System.Web.UI.Page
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
            string Access = myCookie["Access"].ToString();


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
            HttpContext.Current.Session["Access"] = Access;
        }

    }

    [WebMethod]
    public static string GetStudentCodeFromRef(string RefNO)
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        string selectStatement = string.Format(@"If Exists(Select * from tblstudentmaster where Ref_No='{0}')
begin Select Student_Code from tblstudentmaster where Ref_No='{0}' end else begin select -10 end", RefNO);

        strResult = operation.ExecuteScalar4Command(selectStatement);

        return strResult;
    }


    [WebMethod]
    public static string InsertupdateAdmissionCancellation(List<string> ilist)
    {

        string strResult = "Error";
        OperationClass operationclass = new OperationClass();
        if (ilist[6] != "null" && ilist[6] != "" && ilist[6] != "dd/MM/yyyy")
        {
            DateTime date = DateTime.ParseExact(ilist[6], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            ilist[6] = date.ToString("MM/dd/yyyy");
        }
        else
        {
            ilist[6] = null;
        }

        if (ilist[13] != "null" && ilist[13] != "" && ilist[13] != "dd/MM/yyyy")
        {
            if(ilist[10] == "1")
            {
            DateTime date = DateTime.ParseExact(ilist[13], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            ilist[13] = date.ToString("MM/dd/yyyy");
            }
            else
            {
                DateTime date = DateTime.ParseExact(ilist[13], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            ilist[13] = date.ToString("dd/MM/yyyy");
            }
        }
        else
        {
            ilist[13] = null;
        }
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            // string insertstatement = "";
            if (ilist[10] == "1")
            {
                strResult =
                          operationclass.ExecuteScalar4Command(
                          string.Format(@"if not exists(select * from tbladmissioncancellationdetails where Applicant_type='{0}' and Acadmic_Year={11} and IsCancelled=1 and long_AB=1)
begin insert into tbladmissioncancellationdetails(
applicant_type,Fee_Paid,Fee_Deduct,IsCashCheque,
Cheque_DD_No,Cheque_date,Bank_Name,Branch,
Reason_Cancellation,Created_By,Fee_Refund,Acadmic_Year,canceldate,IsCancelled,long_AB,Created_On)
values('{0}',{1},{2},{3},'{4}','{5}','{6}','{7}','{8}',{9},{10},{11},'{12}',1,1,Getdate())  select 100 end else begin select 50 end", 
  ilist[1] == "" ? "0" : ilist[1] == "null" ? "0" : ilist[1],
  ilist[2] == "" ? "0" : ilist[2] == "null" ? "0" : ilist[2],
  ilist[3] == "" ? "0" : ilist[3] == "null" ? "0" : ilist[3],
  ilist[4] == "" ? "0" : ilist[4] == "null" ? "0" : ilist[4],
  ilist[5] == "" ? "0" : ilist[5] == "null" ? "0" : ilist[5],
  ilist[6],
  ilist[7],
  ilist[8].ToUpper(),
  ilist[9].ToUpper(),
  Convert.ToInt32(HttpContext.Current.Session["UserID"]),
  ilist[11] == "" ? "0" : ilist[11] == "null" ? "0" : ilist[11],
  Convert.ToInt32(HttpContext.Current.Session["Year"]),ilist[13].ToString()));

                strResult = operationclass.ExecuteScalar4Command(
          string.Format(@"update tbladmissionfeemaster set Modified_By={0} ,Modified_On=getdate(),long_AB=1 ,IsCancelled=1
where applicant_type = '{1}' and acadmic_year={2} select {1}", Convert.ToInt32(HttpContext.Current.Session["UserID"]),
                  ilist[1] == "" ? "0" : ilist[1] == "null" ? "0" : ilist[1], Convert.ToInt32(HttpContext.Current.Session["Year"])));
            }
            else
            {
                strResult = operationclass.ExecuteScalar4Command(
                string.Format(@"update tbladmissioncancellationdetails set
Fee_Paid ={1},
Fee_Deduct={2},
IsCashCheque={3},
Cheque_DD_No='{4}',
Cheque_date='{5}',
Bank_Name='{6}',
Branch='{7}',
Reason_Cancellation='{8}',
Modified_By={9},
Fee_Refund={11},
Modified_On=getdate(),
long_AB=0 ,IsCancelled=0
where applicant_type = '{0}' and Acadmic_Year={10} select {0}",
                                             ilist[1] == "" ? "0" : ilist[1] == "null" ? "0" : ilist[1],
                                             ilist[2] == "" ? "0" : ilist[2] == "null" ? "0" : ilist[2],
                                             ilist[3] == "" ? "0" : ilist[3] == "null" ? "0" : ilist[3],
                                             ilist[4] == "" ? "0" : ilist[4] == "null" ? "0" : ilist[4],
                                             ilist[5] == "" ? "0" : ilist[5] == "null" ? "0" : ilist[5],
                                             ilist[6],
                                             ilist[7],
                                             ilist[8].ToUpper(),
                                             ilist[9].ToUpper(),
                                             Convert.ToInt32(HttpContext.Current.Session["UserID"]),
                                             Convert.ToInt32(HttpContext.Current.Session["Year"]),
                                             ilist[11] == "" ? "0" : ilist[11] == "null" ? "0" : ilist[11]));


                strResult = operationclass.ExecuteScalar4Command(
         string.Format(@"update tbladmissionfeemaster set Modified_By={0} ,Modified_On=getdate(),long_AB=0 ,IsCancelled=0
where applicant_type = '{1}' and acadmic_year={2} select {1}", Convert.ToInt32(HttpContext.Current.Session["UserID"]),
                 ilist[1] == "" ? "0" : ilist[1] == "null" ? "0" : ilist[1], Convert.ToInt32(HttpContext.Current.Session["Year"])));

            }

            //strResult = operationclass.ExecuteScalar4Command(insertstatement);
            if (strResult != "null" && strResult != "-2" && strResult != "")
            {
                if (ilist[10] == "1")
                {
                    //minus count from batch strength
                    operationclass.ExecuteScalar4Command(string.Format(@"update tblbatchmaster set Current_Strength=(isnull(Current_Strength,0)-1) where batchcode='{0}' and Acadmic_Year={1}", ilist[0], Convert.ToInt32(HttpContext.Current.Session["Year"])));
                }
                if(ilist[10] != "1")
                {
                    //plus count from batch strength
                    operationclass.ExecuteScalar4Command(string.Format(@"update tblbatchmaster set Current_Strength=(isnull(Current_Strength,0)+1) where batchcode='{0}' and Acadmic_Year={1}", ilist[0], Convert.ToInt32(HttpContext.Current.Session["Year"])));
                }
            }
        }
        catch (Exception ex)
        {
            return ex.Message;
        }
        return strResult;
    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingadmissionFormDetails(Int32 ReceiptNumber, Int32 IsUpdation)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
      
        OperationClass opration = new OperationClass();

        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();

        DataTable dt = new DataTable();
        try
        
        {
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code => !string.IsNullOrWhiteSpace(code)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
            string sql = ""; string sqlPreviousTotalPaidFee = "" ; string PreviousTotalPaidFee;
            if (IsUpdation == 2)
            {
                sql = string.Format(@"select distinct a.Receipt_No,a.Acadmic_Year,isnull(Roll_Number,0) Roll_Number,a.Applicant_type,isnull(Surname,'')Surname,
isnull(Name,'') Name,a.division,isnull(Father_Name,'') Father_Name,a.Batch_Code,isnull(GR_Number,0) GR_Number,c.Fee_Paid,Fee_Deduct,Fee_Refund,isnull(c.Cheque_DD_No,0) Cheque_DD_No,
isnull(c.Bank_Name,'') Bank_Name,isnull(c.Branch,'') Branch,upper(BatchCode) BatchCode,upper(Batch_for) Batch_for,Form_Number,convert(varchar,c.Cheque_date,103) Chequedate,
convert(varchar,c.Created_On,106) CreatedOn,convert(varchar,c.Created_On,101) Created_On,Reason_Cancellation,IsCashCheque ,convert(varchar,canceldate,103)canceldate,paymentmode
from tbladmissionfeemaster a,tblbatchmaster b,tbladmissioncancellationdetails c where a.batch_code =b.Batchcode  and a.class_name=b.batch_for and 
a.Applicant_type = c.Applicant_type and a.acadmic_year=c.acadmic_year and a.Applicant_type='{0}' and a.Acadmic_Year={1} and a.Batch_Code in ({2})", ReceiptNumber, 
                                             Convert.ToInt32(HttpContext.Current.Session["Year"]),BatchCodeList);
            }
            else
            {

                sql = string.Format(@"select distinct Receipt_No,
a.Acadmic_Year,isnull(Roll_Number,0) Roll_Number,a.Applicant_type,isnull(Surname,'')Surname,isnull(Name,'') Name,isnull(Father_Name,'') Father_Name,a.Batch_code,a.division,
isnull(GR_Number,0) GR_Number,Fee_Paid,0 Fee_Deduct,0 Fee_Refund,isnull(Cheque_DD_No,0) Cheque_DD_No,isnull(Bank_Name,'') Bank_Name,isnull(Branch,'') Branch
,upper(BatchCode) BatchCode,upper(Batch_for) Batch_for,Form_Number,convert(varchar,Cheque_date,103) Chequedate,convert(varchar,a.Created_On,106) CreatedOn,
convert(varchar,a.Created_On,101) Created_On,'' Reason_Cancellation,0 IsCashCheque,paymentmode,a.long_AB 
from tbladmissionfeemaster a,tblbatchmaster b where a.batch_code =b.Batchcode and a.class_name=b.batch_for
 and Applicant_type='{0}' and a.Acadmic_Year={1} and isnull(IsCancelled,0)=0 and isnull(long_AB,0)=0 and a.Batch_Code in ({2})", ReceiptNumber, Convert.ToInt32(HttpContext.Current.Session["Year"]),BatchCodeList);

                sqlPreviousTotalPaidFee = string.Format(@"select (select isnull((select isnull(sum(receipt_amount),0) from tblfeemaster where 
acadmic_year={1} and fee_type in (9,3) and 
convert(varchar,applicant_no) in(select convert(varchar,applicant_type) from tbladmissionfeemaster where applicant_type='{0}' and acadmic_year={1}) and 
isnull(isbounced,0) != 1  and receipt_amount is not null and receipt_amount>0),0))
+(select isnull((select isnull(fee_paid,0) from tbladmissionfeemaster where acadmic_year={1} and isnull(isbounced,0) != 1 and applicant_type='{0}' and 
isnull(long_AB,0)!=1 and isnull(iscancelled,0)!=1),0))
", ReceiptNumber, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                 
                 BusinessEntities bussiness = new BusinessEntities();
                
            }
            PreviousTotalPaidFee = opration.ExecuteScalar4Command(sqlPreviousTotalPaidFee);
            dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    //bussiness.ID = Convert.ToInt32(row["paymentmode"]);
                    
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]).ToUpper();
                    bussiness.BatchFor = Convert.ToString(row["Batch_for"]).ToUpper();
                    bussiness.Division = Convert.ToString(row["division"]).ToUpper();

                    bussiness.Name = Convert.ToString(row["Name"]) == "NULL" ? "" : Convert.ToString(row["Name"]).ToUpper();
                    bussiness.FatherName = Convert.ToString(row["Father_Name"]) == "NULL" ? "" : Convert.ToString(row["Father_Name"]).ToUpper();
                    bussiness.SurName = Convert.ToString(row["SurName"]) == "NULL" ? "" : Convert.ToString(row["SurName"]).ToUpper();
                    //bussiness.PaidFee = Convert.ToDecimal(row["Fee_Paid"]);
                    bussiness.cheque = Convert.ToString(row["Cheque_DD_No"]);
                    bussiness.BankName = Convert.ToString(row["Bank_Name"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Bank_Name"]).ToUpper();
                    bussiness.BranchName = Convert.ToString(row["Branch"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Branch"]).ToUpper();
                    bussiness.ChequeDate = Convert.ToString(row["Chequedate"]) == "01/01/1900" ? "" : Convert.ToString(row["Chequedate"]);
                    if (IsUpdation == 2)
                    {
                        bussiness.DueDate = Convert.ToString(row["canceldate"]);
                    }
                    bussiness.CreatedDate = Convert.ToString(row["CreatedOn"]);
                    bussiness.Applicant = Convert.ToString(row["applicant_type"]);
                    bussiness.GRNumber = Convert.ToString(row["Gr_Number"]);
                    bussiness.FormNumber = Convert.ToString(row["Form_Number"]);
                    bussiness.Date = Convert.ToString(row["Created_On"]);

                    bussiness.RollNumber = Convert.ToInt32(row["Roll_Number"].ToString());
                    bussiness.DiscountFee = Convert.ToDecimal(row["Fee_Deduct"]);
                    bussiness.BalanceFee = Convert.ToDecimal(row["Fee_Refund"]);
                    bussiness.Remarks = Convert.ToString(row["Reason_Cancellation"]) == "NULL" ? "" : Convert.ToString(row["Reason_Cancellation"]).ToUpper();
                    bussiness.num = Convert.ToInt32(row["IsCashCheque"]);
                    if (IsUpdation == 1)
                        bussiness.SingleMonthFee = Convert.ToDecimal(PreviousTotalPaidFee);
                    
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
    public static void ViewFile(string ReceiptNo)
    {
        try
        {
            OperationClass operationclass = new OperationClass();
            Entry_HoldingStudent pr = new Entry_HoldingStudent();
            //Create Text File 
            //get data from tbladdminsion
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code => !string.IsNullOrWhiteSpace(code)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
            DataTable dt = operationclass.GetTable4Command(string.Format(@"select distinct a.Applicant_type,a.Receipt_no Receiptno,a.Roll_Number RollNumber,upper(a.Name+' '+a.Father_Name+' '+a.SurName) as 'Name',
case when isnull(a.Gr_Number,0)=0 then 'N.A' else a.Gr_Number end 'GRNumber',Rtrim(ltrim(upper(Form_Number))) 'FormNumber',
upper(a.Applicant_type) 'code', convert(varchar,a.created_on,103) date,Batch_for 'Class',a.class_name, 
isnull(upper(Division),'') division,c.Fee_Paid,c.Fee_Deduct,c.Fee_Refund ,a.batch_code,
case when IsCashCheque = '0' then 'Cash' else 'Cheque' end 'CashCheque',BatchCode,upper(Companyname) Collegename,Address
from tbladmissionfeemaster a,tblbatchmaster b, tbladmissioncancellationdetails c,tblcompanymaster d where a.batch_code=b.batchcode and
a.class_name=b.batch_for and a.applicant_type='{0}' and a.Applicant_type = convert(varchar,c.Applicant_type) 
and a.acadmic_year={1} and companycode={1} and a.Batch_Code in ({2})", ReceiptNo, HttpContext.Current.Session["Year"],BatchCodeList));

            HttpContext.Current.Session["FileName"] = pr.createTextFileCancellation(dt, "AdmissionCancel", "Admission Cancellation Receipt");
        }
        catch (Exception ex)
        {

            throw;
        }

    }

    public string createTextFileCancellation(DataTable dt, string FileName, string HeaderName)
    {
        try
        {
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/Admin/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/Admin/"));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/Admin/" + FileName + ".html"));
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
                sb.Append("<img style='width:95px;margin-top:0px;height:85px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                sb.Append("<Td align='left'><font style='font-size:10.0pt; font-family:algerian;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;</font><br/><font style='font-size:12.0pt; font-family:Cooper Black;'>" + Convert.ToString(dt.Rows[0]["Collegename"]) + "</font></td>");
                sb.Append("<Tr><Td align='center'>" + Convert.ToString(dt.Rows[0]["Address"]) + "</Td></Tr>");
                sb.Append("</Td></Tr></TABLE>");
                sb.Append("</header>");
                sb.Append("<table align='center'><tr><td align='center'><font style='font-size:12.0pt; font-family:Times New Roman;'> RECEIPT(" + HeaderName.ToUpper() + ")</font></td></tr></table>");

                sb.Append("<br>");
                sb.Append("<table align='center' cellSpacing='0' cellPadding='0'><tr><td colspan='3'>_____________________________________________________________________</td></tr><tr><td colspan='2'>");
                sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;'>Academic Year&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(HttpContext.Current.Session["acadmicyear"]) + "</font></td>");

                sb.Append("<td style='width:30%;'><font style='font-size:10.0pt; font-family:Times New Roman;' align='left'>Date&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["Date"]) + "</font></td></tr><tr><td style='width:30%'>");
                sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;'>Receipt No&nbsp;&nbsp&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["ReceiptNo"]) + " - Cancel " + "</font>");
                sb.Append("</td><td style='width:30%'></td><td style='width:30%' >");

                sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;' align='left'>Code&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["Code"]).ToUpper() + "</font>");
                sb.Append("</td></tr><tr><td colspan='3'>");
                sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;' >Student's Name&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["Name"]).ToUpper() + "</font>");
                sb.Append("</td></tr>");

                sb.Append("<tr><td style='width:30%'>");
                sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;' >Class&nbsp;&nbsp&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["Class_name"]).ToUpper() + "</font>");
                sb.Append("</td><td style='width:30%'></td>");

                sb.Append("<td style='width:30%'><font style='font-size:10.0pt; font-family:Times New Roman;' align='left'>Div&emsp;&nbsp;&nbsp;&nbsp;&nbsp;:&nbsp;&nbsp;A</font></td></tr>");

                sb.Append("<tr class=''><td style='width:30%'><font style='font-size:10.0pt; font-family:Times New Roman;' align='left'>Roll No&emsp;&emsp;&emsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["RollNumber"]).ToUpper() + "</font></td><td style='width:30%'></td><td style='width:30%'></td></tr>");


                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr><tr><td style='width:30%'>");

                sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;'>Sr No. </font>");
                sb.Append("<span style='width:15px;'></span>");
                sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;'>&emsp;Particulars </font>");
                sb.Append("</td><td colspan='2' align='center'>");
                sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;'>&emsp;Amount(Rs.)</font>");
                sb.Append("</td></tr><tr><td colspan='3'>_____________________________________________________________________</td></tr><tr><td style='width:30%'>");

                sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;'>1.&emsp;&nbsp;</font>");
                sb.Append("<span style='width:15px;'></span>");
                sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;'>1st Receipt Fee </font>");
                sb.Append("</td><td colspan='2' align='center'>");
                sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman; '>&emsp;" + Convert.ToString(dt.Rows[0]["Fee_Paid"]) + "</font>");
                sb.Append("<span width='20px'></span></td></tr><tr><td style='width:30%'>");
                sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;'>2.&emsp;&nbsp;</font>");
                sb.Append("<span style='width:15px;'></span>");
                sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;'>Cancellation Fee  </font>");
                sb.Append("</td><td colspan='2' align='center'>");
                sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman; '>&emsp;" + Convert.ToString(dt.Rows[0]["Fee_Deduct"]) + "</font>");
                sb.Append("<span width='20px'></td></tr><tr><td style='width:30%'>");
                sb.Append("</td></tr><tr><td colspan='3'>_____________________________________________________________________</td></tr><tr><td align='left' style='width:30%'>");
                sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;'>&emsp;&emsp;TOTAL REFUND Fee</font>");
                sb.Append("</td><td colspan='2' align='center'>");
                sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;'>&emsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Fee_Refund"])) + "</font>");
                sb.Append("</td></tr><tr><td align='left' style='width:30%'>");
                sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;'>&emsp;&emsp;RECEIVED</font>");
                sb.Append("</td><td colspan='2 ' align='center'>");
                sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;'>&emsp;" + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Fee_Deduct"])) + "</font>");
                sb.Append("</td></tr>");
                //sb.Append ("<tr><td align='left' style='width:30%'>");
                //sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;'>&emsp;&emsp;REFUNDED AMOUNT BY" + Convert.ToString(dt.Rows[0]["CashCheque"]).ToUpper() + "</font>");
                //sb.Append("</td><td style='width:30%'></td><td>");
                //    sb.Append("<font style='font-size:12.0pt; font-family:arial;'>" + Convert.ToString(dt.Rows[0]["CashCheque"]).ToUpper() + "</font>");
                //    sb.Append("</td></tr><tr><td align='right' style='width:30%'>");
                //sb.Append("</td></tr>");
                sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr><tr><td align='right' style='width:30%'>");


                sb.Append("</td></tr><tr><td height='40px' colspan='3'></td></tr><tr><td style='width:30%'>");
                sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;'>Student Signature</font>");
                sb.Append("</td><td style='width:10%'></td><td>");
                sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;'>Parent's Signature</font>");
                sb.Append("</td></tr><tr><td colspan='3'>");
                sb.Append("<footer>");
                sb.Append("</td></tr><tr><td height='25px' colspan='3'></td></tr><tr><td colspan='3'>");
                sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman;'>Note: After admission, total Fee/ part of Fee, once paid will not be refunded or transferable or adjustable to the Fee of the other student for cancellation of admission under any circumstances.</font>");
                sb.Append("</footer>");
                sb.Append("</td></tr></table>");

            }
            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false))
            {
                sw.WriteLine(sb);
                sw.Close();
                sb = null;
            }
        }
        catch (Exception ex)
        {

        }
        return FileName + ".html";
    }


    [WebMethod]
    public static string getbankname()
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select bankid,bankname from tblbankname ");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }


}
