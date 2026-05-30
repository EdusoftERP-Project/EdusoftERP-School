using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using System.Web.Security;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Web.Services;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.IO;

public partial class Document_MhbReceipt : System.Web.UI.Page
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
    public static List<BusinessEntities> GetExistingadmissionFormDetails(Int32 ReceiptNumber, Int32 IsUpdation)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();

        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();

        DataTable dt = new DataTable();
        try
        {
           string sql = ""; string sqlPreviousTotalPaidFee = ""; string PreviousTotalPaidFee;
           #region
           //            if (IsUpdation == 2)
//            {

//                sql = string.Format(@"select a.Receipt_No,
//a.Acadmic_Year,
//isnull(Roll_Number,0) Roll_Number,
//Applicant_type,
//isnull(Surname,'')Surname,
//isnull(Name,'') Name,a.division,
//isnull(Father_Name,'') Father_Name,
//a.Batch_Code,
//isnull(GR_Number,0) GR_Number,
//c.Fee_Paid,Fee_Deduct,Fee_Refund,
//isnull(c.Cheque_DD_No,0) Cheque_DD_No,
//isnull(c.Bank_Name,'') Bank_Name,
//isnull(c.Branch,'') Branch
//,upper(BatchCode) BatchCode,upper(Batch_for) Batch_for,
//Form_Number,convert(varchar,c.Cheque_date,103) Chequedate,
//convert(varchar,c.Created_On,106) CreatedOn,
//convert(varchar,c.Created_On,101) Created_On,Reason_Cancellation,IsCashCheque 
//from tbladmissionfeemaster a,tblbatchmaster b,tbladmissioncancellationdetails c where a.batch_code =b.Batchcode  and a.class_name=b.batch_for and 
//a.Receipt_No = c.Receipt_No and a.acadmic_year=c.acadmic_year
// and a.Receipt_No={0} and a.Acadmic_Year={1}", ReceiptNumber,
//                                             Convert.ToInt32(HttpContext.Current.Session["Year"]));
//            }
//            else
           //            {
           #endregion
           sql = string.Format(@"select d.CompanyName,d.Address, Receipt_No,
a.Acadmic_Year,
isnull(a.Roll_Number,0) Roll_Number,
Applicant_type,
isnull(a.Surname,'')Surname,
isnull(a.Name,'') Name,
isnull(a.Father_Name,'') Father_Name,
a.Batch_code,a.division,
c.Birth_date
,upper(BatchCode) BatchCode,upper(Batch_for) Batch_for,
a.Form_Number,
convert(varchar,a.Created_On,106) CreatedOn,
convert(varchar,a.Created_On,101) Created_On from tbladmissionfeemaster a,tblbatchmaster b,tblstudentmaster c,tblcompanymaster d where a.batch_code =b.Batchcode and a.class_name=b.batch_for
 and Receipt_No={0} and a.Acadmic_Year={1} and a.Acadmic_Year=b.Acadmic_Year and a.Acadmic_Year=d.CompanyCode and a.Applicant_type=convert(varchar, Student_Code)", ReceiptNumber, Convert.ToInt32(HttpContext.Current.Session["Year"]));

           #region
           //BusinessEntities bussiness = new BusinessEntities();

           // }
           // PreviousTotalPaidFee = opration.ExecuteScalar4Command(sqlPreviousTotalPaidFee);
           #endregion
           dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dt;
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.AgencyName = Convert.ToString(row["CompanyName"])== "NULL" ? "" : Convert.ToString(row["CompanyName"]).ToUpper();
                    bussiness.Address = Convert.ToString(row["Address"]);
                    bussiness.ID = Convert.ToInt32(row["Receipt_No"]);
                    bussiness.tablename = Convert.ToString(row["Applicant_type"]);
                    
                    bussiness.SurName = Convert.ToString(row["SurName"]) == "NULL" ? "" : Convert.ToString(row["SurName"]).ToUpper();
                    bussiness.Name = Convert.ToString(row["Name"]) == "NULL" ? "" : Convert.ToString(row["Name"]).ToUpper();
                    bussiness.FatherName = Convert.ToString(row["Father_Name"]) == "NULL" ? "" : Convert.ToString(row["Father_Name"]).ToUpper();
                 
                    bussiness.BatchCode = Convert.ToString(row["Batch_Code"]).ToUpper();
                    bussiness.Division = Convert.ToString(row["division"]).ToUpper();
                    bussiness.BatchFor = Convert.ToString(row["Batch_for"]).ToUpper();
                    bussiness.FormNumber = Convert.ToString(row["Form_Number"]);

                    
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
    public static void ViewFile(string ReceiptNo, string currentmonth, string val, string radio)
    {
        try
        {
            OperationClass operationclass = new OperationClass();
            //Create Text File 
            string Month = "";
            val = "1";
            Int32 intMonth = Convert.ToInt32(currentmonth == "" ? "0" : currentmonth);
            Month = operationclass.GetMonth(6);
            for (int i = 0; i < intMonth; i++)
            {
                if (i == intMonth - 1)
                    if (intMonth <= 6)
                        Month = Month + "-" + operationclass.GetMonth(i + 6);
                    else
                        Month = Month + "-" + operationclass.GetMonth(i - 6);
            }
            //            DataTable dt = operationclass.GetTable4Command(string.Format(@"select Receipt_no Receiptno,Roll_Number RollNumber,upper(SurName+' '+Name+' '+Father_Name) as 'Name',case when isnull(Gr_Number,0)=0 then 'N.A' else Gr_Number end 'GRNumber',Rtrim(ltrim(upper(Form_Number))) 'FormNumber',upper(Applicant_type) 'code', Net_Fee 'TotalFee',Fee_Paid 'PaidFee',Balance_fee 'Balance',convert(varchar,a.Admission_Date,103) date,Roman_Keyword 'Class',a.Addmission_Fee ,a.Tuition_Fees,a.Term_Fee_I,a.Term_Fee_II,a.ITLabfee,a.Other_Fee,isnull(upper(Division),'') division,No_Month_Fees,a.batch_Id,isnull(uniform_type,0) uniform_type,isnull(uniform_fee,0) uniform_fee,isnull(noofuniformset,0) noofuniformset,isnull(Book_type,0) Book_type,isnull(Book_fee,0) Book_fee,isnull(noofbookset,0) noofbookset,case when ltrim(rtrim(Cheque_DD_No))='null' then 0 else isnull(Cheque_DD_No,0) end cno,convert(varchar(12),Cheque_date,103) cdate,isnull(Bank_Name,'') bank,isnull(Branch,'') Branch from tbladmissionfeemaster a,tblbatchmaster b,tblclassmaster c where a.batch_id=b.batch_Id and a.Class_ID=c.Class_ID and receipt_no={0} and a.acadmic_year={1}", ReceiptNo, Convert.ToInt32(HttpContext.Current.Session["Year"])));
            DataTable dt = operationclass.GetTable4Command(string.Format(@"select distinct upper(companyname) SchoolName,Receipt_no Receiptno,Roll_Number RollNumber,card,
upper(SurName+' '+Name+' '+Father_Name) as 'Name',case when isnull(Gr_Number,0)=0 then 'N.A' else Gr_Number end 'GRNumber',SecurityDeposite,
Rtrim(ltrim(upper(Form_Number))) 'FormNumber',upper(Applicant_type) 'code', Net_Fee 'TotalFee',Fee_Paid 'PaidFee',Balance_fee 'Balance',a.uniform_type,
convert(varchar,a.Admission_Date,103) date,a.class_name  'Class',a.Addmission_Fee ,a.Tuition_Fees,a.Term_Fee_I,isnull(a.ITLabfee1,0),a.Currency,a.latefees,
a.Term_Fee_II,a.ITLabfee,a.Month_Fee,a.materialcharge,a.IDCard,g.address,Discount_fee,isnull(a.SchoolActivities,0) SchoolActivities,isnull(a.Sportsfee,0) Sportsfee,isnull(a.Bookfee,0) Bookfee,
a.Other_Fee,isnull(upper(c.Division),'') division,No_Month_Fees,a.batch_code,a.size,ISNULL(Isdiscount,0) Isdiscount,isnull(b.noofcomputermonth,0) computerduration,
isnull(uniform_fee,0) uniform_fee,isnull(noofuniformset,0) noofuniformset,isnull(Book_type,0) Book_type,isnull(Book_fee,0) Book_fee,
isnull(noofbookset,0) noofbookset,case when ltrim(rtrim(Cheque_DD_No))='null' then '0' else isnull(Cheque_DD_No,0) end cno,convert(varchar(12),Cheque_date,103) cdate,isnull(Bank_Name,'') bank,isnull(Branch,'') Branch , isnull(a.formfee,0) formfee,isnull(a.noofcomputermonth,0) noofcomputermonth,
isnull(a.total_fee,0) 'batchtotal',isnull(a.Schoolfund,0) 'Schoolfund',isnull(exam,0) Exam,
(select distinct isnull(f.Booktype,'') from tblBookTypeMaster f where acadmic_year={1} and f.Category_ID=a.Book_type) Book ,phonenumber, paymentmode
from tbladmissionfeemaster a,tblbatchmaster b,tblclassmaster c,tblcompanymaster g
where convert(varchar,a.batch_code)=convert(varchar,c.batchcode) and a.Class_name=b.Batch_for and ltrim(rtrim(a.division))=ltrim(rtrim(c.division))
and a.acadmic_year=g.companycode and a.acadmic_year=b.acadmic_year and 
ltrim(rtrim(a.Class_Name))=ltrim(rtrim(c.Class_Name))  and receipt_no={0} and a.acadmic_year={1}",
                      ReceiptNo, Convert.ToInt32(HttpContext.Current.Session["Year"])));
            if (val == "1")
            {
                Document_MhbReceipt ssdsdsds = new Document_MhbReceipt();
                HttpContext.Current.Session["FileName"] = ssdsdsds.createTextFileNewRenew_inHtml(dt, "admissionreceipt1", "Student Admission", Month, 0, radio);
            }
          
        }
        catch (Exception)
        {
            throw;
        }
    }


    public string MakeImageSrcData(string filename)
    {
        FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);
        byte[] filebytes = new byte[fs.Length];
        fs.Read(filebytes, 0, Convert.ToInt32(fs.Length));
        return "data:image/png;base64," +
          Convert.ToBase64String(filebytes, Base64FormattingOptions.None);
    }


    public object createTextFileNewRenew_inHtml(DataTable dt, string FileName, string HeaderName, string Month, Int32 IsDuplicate, string radio)
    {
        try
        {
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["UserName"]))))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["Username"])));
            decimal discount = 0; string sem = "", strResult = "";
            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles") + Convert.ToString(HttpContext.Current.Session["Username"]) + "/" + FileName + ".html");
            if (ff.Exists)
                ff.Delete();

            StringBuilder sb = new StringBuilder();



            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            //sb.Append("<BR>");
            if (dt.Rows.Count < 65536)
            {
                OperationClass operation = new OperationClass();
                DataTable orgdt = operation.GetTable4Command("Select * from tblOrgMaster");
                string address = Convert.ToString(dt.Rows[0]["address"]);
                var str = address.Split(','); string a = "", b = "";

                for (int ie = 0; ie < str.Length; ie++)
                {
                    if (ie > 2)
                    {
                        if (ie == 3)
                        {
                            b = b + " " + str[ie];
                        }
                        else
                        {
                            b = b + "," + str[ie];
                        }
                    }
                    else if (ie < 3)
                    {
                        if (ie != 0)
                        {
                            a = a + "" + str[ie].Trim() + "," + " ";
                        }
                        else
                        {
                            a = a + "" + str[ie] + "," + " ";
                        }
                    }
                }
                sb.Append("<header valign='top'>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:Book Antiqua; width:100%;background:white;'>");
                sb.Append("<Tr><Td align='right' rowspan='4' style='margin:0px;'>");
                sb.Append("<img style='width:85px; margin:0px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                //sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>




                //                sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; color:red; marin:0px;'>&emsp;&emsp;&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
                //                <font style='font-size:16.0pt;text-align:center; font-family:cooper black; marin:0px;color:blue'>&emsp;&emsp;" + Convert.ToString(dt.Rows[0]["SchoolName"]) + "</font></Td>");

                sb.Append("<Td align='left' style='padding-left: 50px;'>");
                // sb.Append("<span style='font-size:13px;'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;SHREE SANATAN DHARAM EDUCATION SOCIETY (REGD.)</span><br/>");
                sb.Append("<span style='font-size:18px; font-family:Book Antiqua;color:#03789c;'><b>" + Convert.ToString(orgdt.Rows[0]["orgname"]) + " </b></span></td>");
                // sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c;  padding-left: 50px;'>" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c;  padding-left: 50px;'>" + Convert.ToString(orgdt.Rows[0]["address"]) + "</Td></Tr>");

                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c; padding-left: 50px;'>Tel: " + Convert.ToString(orgdt.Rows[0]["telephoneno"]) + "  " + Convert.ToString(orgdt.Rows[0]["alternateno"]) + "</Td></Tr>");
                sb.Append("</td></tr></Table>");

                sb.Append("</header>");

                //sb.Append("<Table align='center'><tr><td align='center'><font style='color:red;font-size:23px; font-family:calibri;'> <b>FEE-RECEIPT</b></font></td></tr><tr><td>&emsp;<b>" + Convert.ToString(dt.Rows[0]["batch_code"]) + " ENGLISH MEDIUM</b></td></tr></Table>");

                if (Convert.ToString(dt.Rows[0]["batch_code"]) == "JR.COLLEGE")
                {
                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>RECEIPT - ADMISSION</b></font></td></tr><tr><td align='center'><b>JUNIOR COLLEGE</b></td></tr></Table>");
                }
                else
                {
                    sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>RECEIPT - ADMISSION</b></font></td></tr><tr><td align='center'><b>" + Convert.ToString(dt.Rows[0]["batch_code"]) + "</b></td></tr></Table>");
                }

                //sb.Append("<Table align='center'><tr><td align='center'><font style='color:red;font-size:23px; font-family:calibri;'> <b>ADMISSION-RECEIPT</b></font></td></tr><tr><td>&emsp;" + Convert.ToString(dt.Rows[0]["batch_code"]) + "(SECTION)</td></tr>");
                //sb.Append("<tr><td>Phone No: " + Convert.ToString(orgdt.Rows[0]["telephoneno"]) + " / " + Convert.ToString(orgdt.Rows[0]["alternateno"]) + "</td></tr></table>");


                sb.Append("<table align='center' cellSpacing='0' cellPadding='0'>");

                if (Convert.ToString(dt.Rows[0]["batch_code"]) == "JR.COLLEGE")
                {
                    sb.AppendFormat(@"<tr><td colspan='4' style='border-top:solid 1px black'>
  <table style='width:100%;font-size:14.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0'>
    <tbody>
      <tr>
      <td style='width:25%;'>Academic Year </td>
      <td style='width:25%;'>:&nbsp;{0} </td>
      <td style='width:25%;'>Date</td>
      <td style='width:25%;'>:&nbsp;{1} </td>
    </tr>
      <tr>
      <td style='width:25%;'>Student Code</td>
      <td style='width:25%;'>:&nbsp;{3} </td>
      <td style='width:25%;'>Receipt No</td>
      <td style='width:25%;'>:&nbsp;{2} </td>
    </tr>
       
      <tr>
      <td style='width:25%;'>Student's Name </td>
      <td  colspan='3'>:&nbsp;{4} </td>
    </tr>
       <tr>
      <td style='width:25%;'>Class </td>
      <td  colspan='3'>:&nbsp;{5} </td>
    </tr>
      <tr>
      <td style='width:25%;'>Form No </td>
      <td  colspan='3'>:&nbsp;{6} </td>
    </tr>
  </tbody></table>
  </td>
</tr>", Convert.ToString(HttpContext.Current.Session["acadmicyear"]), Convert.ToString(dt.Rows[0]["date"]), Convert.ToString(dt.Rows[0]["ReceiptNo"]), Convert.ToString(dt.Rows[0]["code"]), Convert.ToString(dt.Rows[0]["Name"]), Convert.ToString(dt.Rows[0]["class"]), Convert.ToString(dt.Rows[0]["FormNumber"]));
                }
                else
                {

                    sb.AppendFormat(@"<tr><td colspan='4' style='border-top:solid 1px black'>
  <table style='width:100%;font-size:14.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0'>
    <tbody>
      <tr>
      <td style='width:25%;'>Academic Year </td>
      <td style='width:25%;'>:&nbsp;{0} </td>
      <td style='width:25%;'>Date</td>
      <td style='width:25%;'>:&nbsp;{1} </td>
    </tr>
      <tr>
      <td style='width:15%;'>Student Code</td>
      <td style='width:20%;'>:&nbsp;{3} </td>
      <td style='width:20%;'>Receipt No</td>
      <td style='width:32%;'>:&nbsp;{2} </td>
    </tr>
       
      <tr>
      <td style='width:15%;'>Student's Name </td>
      <td style='width:30%;' colspan='3'>:&nbsp;{4} </td>
    </tr>
       <tr>
      <td style='width:11%;'>Class </td>
      <td style='width:20%;'>:&nbsp;{5} </td>
      <td style='width:18%;'>Form No </td>
      <td style='width:32%;'>:&nbsp;{6} </td>
    </tr>
  </tbody></table>
  </td>
</tr>", Convert.ToString(HttpContext.Current.Session["acadmicyear"]), Convert.ToString(dt.Rows[0]["date"]), Convert.ToString(dt.Rows[0]["ReceiptNo"]), Convert.ToString(dt.Rows[0]["code"]), Convert.ToString(dt.Rows[0]["Name"]), Convert.ToString(dt.Rows[0]["class"]), Convert.ToString(dt.Rows[0]["FormNumber"]));
                }

                //sb.Append("<tr><td><font style='font-size:11.0pt; font-family:Times New Roman'>Academic Year&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(HttpContext.Current.Session["acadmicyear"]) + "</font></td>");
                //sb.Append("<td style='width:30%'><font style='font-size:11.0pt; font-family:Times New Roman;' align='left'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Date&nbsp;&nbsp&nbsp;&nbsp;&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["date"]) + "</font></td></tr>");

                //sb.Append("<td width='30%'><font style='font-size:11.0pt; font-family:Times New Roman';>Receipt No&nbsp;&nbsp&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["ReceiptNo"]) + "</font></td><td style='width:30%'><font style='font-size:11.0pt; font-family:Times New Roman' align='left'>&emsp;&emsp;&emsp;&emsp;Student Code&nbsp;&nbsp;&nbsp;&nbsp;:&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["code"]) + "</font></td>");
                //sb.Append("<tr><td colspan='3'><font style='font-size:11.0pt; font-family:Times New Roman';>Student's Name&nbsp;&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["Name"]) + "</font></td></tr>");

                //sb.Append("<tr><td style='width:30%'><font style='font-size:11.0pt; font-family:Times New Roman'>Class&emsp;&emsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:" + "&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["class"]) + "</font></td>");
                //sb.Append("<td style='width:30%'><font style='font-size:11.0pt' font-family:Times New Roman' align='left'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Division &nbsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["division"]) + "</font></td></tr>");



                //sb.Append("<tr><td colspan='3'>_________________________________________________________________</td></tr>");
                sb.AppendFormat(@"<td colspan='4' style='border-top:solid 1px black; border-bottom:solid 1px black'>
  <table style='width:100%;font-size:14.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0'>
    <tbody><tr>
      <td style='width:10%;'>Sr No.</td>
      <td style='width:40%;'>Description's</td>
      <td style='width:35%; padding-right:20px;' align='right'>Amount(Rs.)</td>
    </tr>
    </tbody></table>
  </td>");
                //sb.Append("<tr><td><font style='font-size:11.0pt; font-family:Times New Roman;'>Sr No.&nbsp;&nbsp;</font>");
                //sb.Append("<span style='width:15px;'></span>");
                //sb.Append("<span style='width:15px;'></span>");
                //sb.Append("<span style='width:15px;'></span>");
                //sb.Append("<font style='font-size:11.0pt; font-family:Times New Roman;'>Particulars </font>");
                //sb.Append("</td><td style='width:30%'>");
                //sb.Append("<font style='font-size:11.0pt; font-family:Times New Roman;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Amount(Rs.)</font></td></tr>");

                //sb.Append("<tr><td colspan='3'>_________________________________________________________________</td></tr>");
                sb.Append(@"<tr><td colspan='4'>
  <table style='width:100%;font-size:14.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0' border='0'>");
                Int32 i = 1, Computerdur = 0;
                if (Convert.ToInt32(dt.Rows[0]["computerduration"]) == 1)
                    Computerdur = 1;
                else if (Convert.ToInt32(dt.Rows[0]["computerduration"]) == 2)
                    Computerdur = 3;
                else if (Convert.ToInt32(dt.Rows[0]["computerduration"]) == 3)
                    Computerdur = 6;
                else if (Convert.ToInt32(dt.Rows[0]["computerduration"]) == 4)
                    Computerdur = 12;

                Int32 intCMonth = Convert.ToInt32(Convert.ToString(dt.Rows[0]["noofcomputermonth"]) == "" ? "0" : Convert.ToString(dt.Rows[0]["noofcomputermonth"])) * Convert.ToInt32(Computerdur);
                string MonthCst = operation.GetMonth(6);
                for (int ipr = 0; ipr < intCMonth; ipr++)
                {
                    if (ipr == intCMonth - 1)
                        if (intCMonth < 6)
                        {
                            if ((ipr + 6) != 6)
                                MonthCst = MonthCst + "-" + operation.GetMonth(ipr + 6);
                        }
                        else
                            MonthCst = MonthCst + "-" + operation.GetMonth(ipr - 6);
                }

                Int32 intMonth = Convert.ToInt32(Convert.ToString(dt.Rows[0]["No_Month_Fees"]) == "" ? "0" : Convert.ToString(dt.Rows[0]["No_Month_Fees"]));
                string Monthst = operation.GetMonth(6);
                for (int ip = 0; ip < intMonth; ip++)
                {
                    if (ip == intMonth - 1)
                    {
                        if (intMonth <= 6)
                        {
                            if ((ip + 6) != 6)
                                Monthst = Monthst + "-" + operation.GetMonth(ip + 6);
                        }
                        else
                        {
                            if (intMonth > 6 && intMonth < 8)
                            {
                                Monthst = Monthst + "-" + operation.GetMonth(ip + 6);
                            }
                            else
                            {
                                Monthst = Monthst + "-" + operation.GetMonth(ip - 6);
                            }
                        }

                    }
                }
                string acti = Convert.ToString(Convert.ToString(dt.Rows[0]["Exam"]));
                string[] id = acti.Split(',');
                string amount = "0"; decimal amt = 0;
                for (int j = 0; j < id.Length; j++)
                {
                    if (id[j] == "1")
                        strResult = "Sem-I";
                    else if (id[j] == "2")
                        strResult = "Sem-II";
                    if (sem != "")
                        sem = sem + "&" + strResult;
                    else
                        sem = strResult;
                }
                string charity = operation.ExecuteScalar4Command(string.Format(@"select ISNULL(Total,0) from tblCharitableEntry where form_no='{1}' and Receiptno={2} and acadmicyear={0}",
                    Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(dt.Rows[0]["FormNumber"]), Convert.ToInt32(dt.Rows[0]["Receiptno"])));

                amount = operation.ExecuteScalar4Command(string.Format(@"select isnull(fee_paid,0) - ((ISNULL(Book_fee,0)*ISNULL(noofbookset,0))+
(isnull(uniform_fee,0))) from tbladmissionfeemaster a where Receipt_No={0} and roll_number= {1} and a.acadmic_year={2} ",
                  Convert.ToString(dt.Rows[0]["Receiptno"]), Convert.ToInt32(dt.Rows[0]["Rollnumber"]), Convert.ToInt32(HttpContext.Current.Session["year"])));

                if (Convert.ToDecimal(amount) > 0)
                    amt = Convert.ToDecimal(amount);
                //- Convert.ToDecimal(charity == "" ? "0" : charity == null ? "0" : charity);
                decimal totalAmount = 0;
                if (Convert.ToString(dt.Rows[0]["Addmission_Fee"]) != "" && Convert.ToString(dt.Rows[0]["Addmission_Fee"]) != "" && Convert.ToString(dt.Rows[0]["Addmission_Fee"]) != "0" && Convert.ToString(dt.Rows[0]["Addmission_Fee"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>Admission Fee</td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>{1}</td>
                                     </tr>", i, Convert.ToString(dt.Rows[0]["Addmission_Fee"]).PadRight(10, ' '));

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Addmission_Fee"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["formfee"]) != "" && Convert.ToString(dt.Rows[0]["formfee"]) != "" && Convert.ToString(dt.Rows[0]["formfee"]) != "0" && Convert.ToString(dt.Rows[0]["formfee"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>Registration Fee</td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>{1}</td>
                                     </tr>", i, Convert.ToString(dt.Rows[0]["formfee"]).PadRight(10, ' '));

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["formfee"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["Month_Fee"]) != "" && Convert.ToString(dt.Rows[0]["Month_Fee"]) != "" && Convert.ToString(dt.Rows[0]["Month_Fee"]) != "0" && Convert.ToString(dt.Rows[0]["Month_Fee"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:27%;'>Tuition Fee</td>
	                                      <td style='width:32%;'>{2}</td><td style='width:33%;padding-right:40px;text-align:right;'>{1}</td>
                                     </tr>", i, Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["Month_Fee"])), Monthst);

                    totalAmount += Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["Month_Fee"]));
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "0" && Convert.ToString(dt.Rows[0]["Term_Fee_I"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>Term I Fee</td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>{1}</td>
                                     </tr>", i, Convert.ToString(dt.Rows[0]["Term_Fee_I"]).PadLeft(10, ' '));

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_I"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "0" && Convert.ToString(dt.Rows[0]["Term_Fee_II"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>Term II Fee</td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>{1}</td>
                                     </tr>", i, Convert.ToString(dt.Rows[0]["Term_Fee_II"]).PadLeft(10, ' '));

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Term_Fee_II"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["Tuition_Fees"]) != "" && Convert.ToString(dt.Rows[0]["Tuition_Fees"]) != "" && Convert.ToString(dt.Rows[0]["Tuition_Fees"]) != "0" && Convert.ToString(dt.Rows[0]["Tuition_Fees"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>Monthly Fee</td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>{1}</td>
                                     </tr>", i, Convert.ToString(dt.Rows[0]["Tuition_Fees"]).PadLeft(10, ' '));

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Tuition_Fees"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["ITLabfee"]) != "" && Convert.ToString(dt.Rows[0]["ITLabfee"]) != "" && Convert.ToString(dt.Rows[0]["ITLabfee"]) != "0" && Convert.ToString(dt.Rows[0]["ITLabfee"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>I.T </td>
	                                      <td style='width:32%;'>{2}</td><td style='width:33%;padding-right:40px;text-align:right;'>{1}</td>
                                     </tr>", i, Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["ITLabfee"])), MonthCst);

                    totalAmount += Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["ITLabfee"]) * Convert.ToInt32(dt.Rows[0]["noofcomputermonth"]));
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["other_fee"]) != "" && Convert.ToString(dt.Rows[0]["other_fee"]) != "" && Convert.ToString(dt.Rows[0]["other_fee"]) != "0" && Convert.ToString(dt.Rows[0]["other_fee"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>I.T Fee</td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>&nbsp;&nbsp;{1}</td>
                                     </tr>", i, Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["other_fee"])), Monthst);

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["other_fee"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["MaterialCharge"]) != "" && Convert.ToString(dt.Rows[0]["MaterialCharge"]) != "" && Convert.ToString(dt.Rows[0]["MaterialCharge"]) != "0" && Convert.ToString(dt.Rows[0]["MaterialCharge"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>Lab Fee</td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>&nbsp;&nbsp;{1}</td>
                                     </tr>", i, Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["MaterialCharge"])), Monthst);

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["MaterialCharge"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["IDCard"]) != "" && Convert.ToString(dt.Rows[0]["IDCard"]) != "" && Convert.ToString(dt.Rows[0]["IDCard"]) != "0" && Convert.ToString(dt.Rows[0]["IDCard"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>I-Card & Class Photo </td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>&nbsp;&nbsp;{1}</td>
                                     </tr>", i, Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["IDCard"])), Monthst);

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["IDCard"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["SchoolActivities"]) != "" && Convert.ToString(dt.Rows[0]["SchoolActivities"]) != "" && Convert.ToString(dt.Rows[0]["SchoolActivities"]) != "0" && Convert.ToString(dt.Rows[0]["SchoolActivities"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>Activity Fee</td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>&nbsp;&nbsp;{1}</td>
                                     </tr>", i, Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["SchoolActivities"])), Monthst);

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["SchoolActivities"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["Sportsfee"]) != "" && Convert.ToString(dt.Rows[0]["Sportsfee"]) != "" && Convert.ToString(dt.Rows[0]["Sportsfee"]) != "0" && Convert.ToString(dt.Rows[0]["Sportsfee"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>Smart Class Fee</td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>&nbsp;&nbsp;{1}</td>
                                     </tr>", i, Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["Sportsfee"])), Monthst);

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Sportsfee"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["Bookfee"]) != "" && Convert.ToString(dt.Rows[0]["Bookfee"]) != "" && Convert.ToString(dt.Rows[0]["Bookfee"]) != "0" && Convert.ToString(dt.Rows[0]["Bookfee"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>Exam Fee</td>
	                                      <td style='width:32%;'>[ {2} ]</td><td style='width:33%;padding-right:40px;text-align:right;'>&nbsp;&nbsp;{1}</td>
                                     </tr>", i, Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["Bookfee"])), sem);

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Bookfee"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["Schoolfund"]) != "" && Convert.ToString(dt.Rows[0]["Schoolfund"]) != "" && Convert.ToString(dt.Rows[0]["Schoolfund"]) != "0" && Convert.ToString(dt.Rows[0]["Schoolfund"]) != "0.00")
                {
                    sb.AppendFormat(@"<tr>
                                          <td style='width:12%;'>{0}.</td><td style='width:40%;'>Student Welfare Fund</td>
	                                      <td style='width:32%;'></td><td style='width:33%;padding-right:40px;text-align:right;'>{1}</td>
                                     </tr>", i, Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["Schoolfund"])));

                    totalAmount += Convert.ToDecimal(dt.Rows[0]["Schoolfund"]);
                    i++;
                }
                if (Convert.ToInt32(dt.Rows[0]["Isdiscount"]) == 1 && Convert.ToString(dt.Rows[0]["Isdiscount"]) != "" && Convert.ToInt32(dt.Rows[0]["Isdiscount"]) != 0 && Convert.ToString(dt.Rows[0]["Isdiscount"]) != "null")
                {
                    sb.AppendFormat(@"<tr><td colspan='4'>RTE STUDENT</td></tr>");
                }
                sb.Append("</table></td></tr>");

                string netfee = operation.ExecuteScalar4Command(string.Format(@"select ISNULL(Net_Fee,0)-((ISNULL(Book_fee,0)*ISNULL(noofbookset,0))+
(isnull(uniform_fee,0))) from tbladmissionfeemaster where Receipt_No='{0}' and Acadmic_Year={1}",
                       Convert.ToString(dt.Rows[0]["Receiptno"]), Convert.ToInt32(HttpContext.Current.Session["year"])));
                //sb.Append("<tr><td colspan='2'>_________________________________________________________________</td></tr>");

                //sb.Append("<tr><td style='width:30%'><font style='font-size:11.0pt; font-family:Times New Roman'>TOTAL FEE:</font></td>");
                //sb.Append("<td  style='width:30%; text-align:right;'><font style='font-size:11.0pt; font-family:Times New Roman; margin-right:120; '>" + Convert.ToDecimal(dt.Rows[0]["batchtotal"]) + "</font></td></tr>");
                //sb.Append("<tr><td style='width:30%'><font style='font-size:11.0pt; font-family:Times New Roman'>NET FEE:</font></td>");
                //sb.Append("<td  style='width:30%; text-align:right;'><font style='font-size:11.0pt; font-family:Times New Roman; margin-right:120; '>" + Convert.ToDecimal(netfee) + "</font></td></tr>");
                sb.AppendFormat(@"<tr>
                                  <td colspan='4' style='border-top:solid 1px black'>
                                  <table border='0' style='width:100%;font-size:11.0pt; font-family:Book Antiqua;' align='center' cellspacing='0' cellpadding='0'>
                                    <tr>
                                          <td style='width:25%;font-size:14.0pt;'><b>Total Amount</b></td>
                                          <td style='width:20%;font-size:14.0pt;'> {0}</td>
                                          <td style='width:35%;font-size:14.0pt;'><b>Selected Amount</b></td>
                                          <td style='width:15%;font-size:14.0pt; padding-right:40px;' align='right'> {1}</td>
                                            
                                    </tr>
                                ", Convert.ToDecimal(dt.Rows[0]["batchtotal"]), Convert.ToDecimal(netfee));

                if (radio == "1")
                {
                    if (Convert.ToDecimal(dt.Rows[0]["Discount_fee"]) > 0)
                    {
                        sb.AppendFormat(@"<tr>
                                              <td style='width:25%;font-size:14.0pt;'><b>Concession</b></td>
                                              <td style='width:25%;font-size:14.0pt;'>{0}</td>
                                              <td style='width:15%;font-size:14.0pt;'><b>Received Amount</b></td>
                                              <td style='width:31%;font-size:14.0pt; padding-right:40px;' align='right'>{1}</td>
                                          </tr>", decimal.Round(Convert.ToDecimal(dt.Rows[0]["Discount_fee"]), 2, MidpointRounding.AwayFromZero), decimal.Round(Convert.ToDecimal(amt), 2, MidpointRounding.AwayFromZero));

                    }
                    discount = Convert.ToDecimal(dt.Rows[0]["Discount_fee"]);
                }
                else if (radio == "2")
                {
                    if (Convert.ToDecimal(dt.Rows[0]["Discount_fee"]) > 0)
                    {
                        sb.AppendFormat(@"<tr>
      <td style='width:20%;font-size:14.0pt;'><b>Concession</b></td>
      <td style='width:15%;font-size:14.0pt;'>{0}</td>
      <td style='width:25%;font-size:14.0pt;'><b>Received Amount</b></td>
      <td style='width:40%;font-size:14.0pt; padding-right:40px;' align='right'>  {1} %</td>
    </tr>", Convert.ToInt32(dt.Rows[0]["Discount_fee"]), decimal.Round(Convert.ToDecimal(amt), 2, MidpointRounding.AwayFromZero));

                    }
                    discount = ((Convert.ToDecimal(dt.Rows[0]["Discount_fee"]) / 100) * Convert.ToDecimal(dt.Rows[0]["batchtotal"]));
                }
//                sb.AppendFormat(@"<tr>
//      <td style='width:25%;'></td>
//      <td style='width:20%;'></td>
//      <td style='width:30%;font-size:14.0pt;'><b>Received Amount</b></td>
//      <td style='width:25%;font-size:14.0pt; padding-right:40px;' align='right'>{0}</td>
//    </tr>", decimal.Round(Convert.ToDecimal(amt), 2, MidpointRounding.AwayFromZero));


                sb.Append("<tr><td colspan='4'>__________________________________________________________________________</td></tr>");

                if (Convert.ToInt32(dt.Rows[0]["Isdiscount"]) != 1)
                {
                    //                    sb.AppendFormat(@"<tr>
                    //		  <td style='width:32%;font-size:14.0pt;'><b>Balance Amount</b></td>
                    //		  <td style='width:15%;font-size:14.0pt;'> {0}</td>
                    //          <td style='width:35%;font-size:14.0pt;'><b>Net Balance</b> </td>
                    //          <td style='width:15%;font-size:14.0pt; padding-right:40px;' align='right'> {1}</td>
                    //      </tr>
                    //      </tr>",
                    //          decimal.Round(Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["batchtotal"]) - Convert.ToDecimal(discount) - Convert.ToDecimal(amt)), 2, MidpointRounding.AwayFromZero), decimal.Round(Convert.ToDecimal(Convert.ToDecimal(netfee) - Convert.ToDecimal(discount) - Convert.ToDecimal(amt)), 2, MidpointRounding.AwayFromZero),
                    //           decimal.Round((Convert.ToDecimal(netfee))-(Convert.ToDecimal(amt))));

                    sb.AppendFormat(@"<tr>
		  <td style='width:32%;font-size:14.0pt;'><b></b></td>
		  <td style='width:15%;font-size:14.0pt;'> </td>
          <td style='width:35%;font-size:14.0pt;'><b>Balance Amount</b> </td>
          <td style='width:15%;font-size:14.0pt; padding-right:40px;' align='right'> {0}</td>
      </tr>
      </tr>",
          decimal.Round(Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["batchtotal"]) - Convert.ToDecimal(discount) - Convert.ToDecimal(amt)), 2, MidpointRounding.AwayFromZero), decimal.Round(Convert.ToDecimal(Convert.ToDecimal(netfee) - Convert.ToDecimal(discount) - Convert.ToDecimal(amt)), 2, MidpointRounding.AwayFromZero),
           decimal.Round((Convert.ToDecimal(netfee)) - (Convert.ToDecimal(amt))));

                }
                if (Convert.ToString(dt.Rows[0]["Currency"]).Length > 0)
                {
                    //sb.Append("<tr><td colspan='4'>__________________________________________________________________________</td></tr>");
                    sb.AppendFormat(@"<tr>
		  <td style='width:35%;font-size:14.0pt;'><b>Currency</b></td>
		  <td style='font-size:14.0pt;' colspan='3'> {0}</td>
		
	</tr>", Convert.ToString(dt.Rows[0]["Currency"]).ToUpper().PadLeft(10, ' '));
                }


//                if (Convert.ToString(dt.Rows[0]["Latefees"]).Length > 0)
                //                {
                //                    //sb.Append("<tr><td colspan='4'>__________________________________________________________________________</td></tr>");
                //                    sb.AppendFormat(@"<tr>
                //		  <td style='width:35%;font-size:14.0pt;'>LateFee: </td>
                //		  <td style='font-size:14.0pt;' colspan='3'> {0}</td>
                //		
                //	</tr>", Convert.ToString(dt.Rows[0]["latefees"]).ToUpper().PadLeft(10, ' '));
                //                }
                else if (Convert.ToInt32(dt.Rows[0]["Isdiscount"]) == 1)
                {
                    //                    sb.AppendFormat(@"<tr>
                    //		  <td style='width:32%;font-size:14.0pt;'><b>Balance Amount</b></td>
                    //		  <td style='width:15%;font-size:14.0pt;'> 0.00</td>
                    //		 <td style='width:35%;font-size:14.0pt;'><b>Net Balance</b> </td>
                    //          <td style='width:15%;font-size:14.0pt; padding-right:40px;' align='right'> {1}</td>
                    //	</tr>", decimal.Round((Convert.ToDecimal(netfee))-(Convert.ToDecimal(amt))));

                    sb.AppendFormat(@"<tr>
		  <td style='width:32%;font-size:14.0pt;'><b> </b></td>
		  <td style='width:15%;font-size:14.0pt;'> </td>
		 <td style='width:35%;font-size:14.0pt;'><b>Balance Amount</b> </td>
          <td style='width:15%;font-size:14.0pt; padding-right:40px;' align='right'> 0.00</td>
	</tr>", decimal.Round((Convert.ToDecimal(netfee)) - (Convert.ToDecimal(amt))));

                }
                //                if (Convert.ToInt32(dt.Rows[0]["SecurityDeposite"] == DBNull.Value ? "0" : dt.Rows[0]["SecurityDeposite"]) != 0)
                //                {
                //                    sb.Append("<tr><td colspan='4'>__________________________________________________________________________</td></tr>");
                //                    sb.AppendFormat(@"<tr>
                //		  <td style='width:35%;font-size:14.0pt;'>Security Deposit</td>
                //		  <td style='font-size:14.0pt;'> {0}.00</td>
                //		
                //	</tr>", Convert.ToInt32(dt.Rows[0]["SecurityDeposite"] == DBNull.Value ? "0" : dt.Rows[0]["SecurityDeposite"]));
                //                }


                sb.Append(@"</table></td></tr>");

                //  sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                sb.Append("<tr><td colspan='3' style='height:30px;'></td></tr>");


                if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "1")
                {
                    if (Convert.ToString(dt.Rows[0]["Isdiscount"]).ToLower() == "true" || dt.Rows[0]["Isdiscount"] == "1")
                    {
                        sb.Append("<tr><td style='width:30%; text-align: center;'><font style='font-size:14.0pt; font-family:Book Antiqua; color: red; font-weight: bold;'>THIS STUDENT IS RTE STUDENT</font></td></tr>");
                    }
                    else
                        sb.Append("<tr><td style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp;CASH</font></td></tr>");
                }
                else if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
                {
                    sb.Append("<tr><td style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp;CHEQUE</font></td></tr>");
                    // sb.Append("<tr><td colspan='3' style='width:30%;border-top:solid 1px black;'><font style='font-size:14.0pt; font-family:Book Antiqua'>Cheque No&nbsp; :" + Convert.ToString(dt.Rows[0]["cno"]).PadLeft(10, ' ') + "</font></td></tr>");
                    sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                    sb.Append("<tr><td colspan='3'><table>");
                    // card
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Cheque No. &nbsp; </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</font></td></tr>");
                    //if (Convert.ToString(dt.Rows[0]["bank"]).Length < 10)
                    //{
                    //    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper().PadLeft(10, ' ') + "</font></td>");
                    //}
                    //else
                    //{
                    //    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper().Substring(0, 10).PadLeft(10, ' ') + "</font></td>");
                    //}
                    //if (Convert.ToString(dt.Rows[0]["Branch"]).Length < 10)
                    //{
                    //    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Branch </td><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper().PadLeft(10, ' ') + "</font></td>");
                    //}
                    //else
                    //{
                    //    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Branch </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper().Substring(0, 10).PadLeft(10, ' ') + "</font></td>");
                    //}
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</font></td>");
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Branch </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() + "</font></td>");

                    sb.Append("</table></td></tr>");
                    //  sb.Append("<tr><td style='font-size:14.0pt;' colspan='3'>Branch&emsp;&emsp;&emsp;:&emsp;" + Convert.ToString(dt.Rows[0]["Branch"]).PadLeft(10, ' ').ToUpper() + "</td></tr>");
                }
                else if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "4")
                {
                    sb.Append("<tr><td style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp;DD</font></td></tr>");
                    //  sb.Append("<tr><td colspan='3' style='width:30%;border-top:solid 1px black;'><font style='font-size:14.0pt; font-family:Book Antiqua'>PAYORDER&nbsp; :" + Convert.ToString(dt.Rows[0]["cno"]).PadLeft(10, ' ') + "</font></td></tr>");

                    sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                    sb.Append("<tr><td colspan='3'><table>");
                    // card
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>DD No &nbsp; </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</font></td></tr>");
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</font></td>");
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Branch </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["Branch"]).ToUpper() + "</font></td>");

                    sb.Append("</table></td></tr>");
                }
                else if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "3")
                {
                    sb.Append("<tr><td colspan='3' style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp;ONLINE</font></td></tr>");

                    // card
                    sb.Append("<tr><td style='width:30%;border-top:solid 1px black;' colspan='3'><font style='font-size:14.0pt; font-family:Book Antiqua'>Reference No. &nbsp; :" + Convert.ToString(dt.Rows[0]["cno"]) + "</font></td></tr>");

                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</font></td>");

                }

                else if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "5")
                {
                    sb.Append("<tr><td style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode : UPI</font></td></tr>");
                    sb.Append("<tr><td colspan='3'>_____________________________________________________________________</td></tr>");
                    sb.Append("<tr><td colspan='3'><table>");
                    // card
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Reference No. &nbsp; </td><td colspan='1'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["cno"]) + "</font></td></tr>");
                    sb.Append("<tr><td  colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>Bank Name </td><td colspan='2'><font style='font-size:14.0pt; font-family:Book Antiqua'>:&nbsp;" + Convert.ToString(dt.Rows[0]["bank"]).ToUpper() + "</font></td>");
                    sb.Append("</table></td></tr>");
                }

                if (Convert.ToString(dt.Rows[0]["paymentmode"]) == "2")
                {
                    sb.Append("<tr><td colspan='3' style='width:30%'><font style='font-size:14.0pt; font-family:Book Antiqua; color: #0de88d;'>Note:If Cheque Bounced,Penalty will be Rs.500/-</font></td></tr>");
                }

                sb.Append("<tr><td style='width:30%; height:90px;'></td></tr>");
                sb.Append("<tr><td style='width:55%'>");
                sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman;'>Generated By:" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</font>");
                sb.Append("</td><td>");
                sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman;margin-right:0;'>Receiver's Signature </font>");

                sb.Append("</td></tr></table>");

                sb.Append("<Table border='0' cellSpacing='0' cellPadding='0' style=' font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");
                sb.Append("<tr><td height='20px'></td></tr>");
                sb.Append("<td>");
                //sb.Append("<tr style='color:red' ><td colspan='3' <font style='font-size:10.5pt;   font-family:Times New Roman; '>NOTE:" + Convert.ToString(dt.Rows[0]["Note"]) + "</font>");
                sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman; color:red;'>Note: After admission, total fees/ part of fees, once paid will not be refunded or transferable or adjustable for cancellation of admission under any circumstances.</font>");
                sb.Append("</td></tr>");
                sb.Append("</table>");

                using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false))
                {
                    sw.WriteLine(sb);
                    sw.Close();
                    sb = null;
                }
            }

        }
        catch (Exception d)
        {

        }

        return FileName + ".html";
    }

    protected void ExportToWord1(object sender, EventArgs e)
    {
        OperationClass operation = new OperationClass();
       
        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        HttpContext.Current.Request.Cookies.Clear();
        DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
        if (dt.Rows.Count > 0)
        {
            HttpContext context = HttpContext.Current;
            context.Response.Clear();
            context.Response.ClearContent();
            context.Response.Buffer = true;
            context.Response.ContentType = "application/vnd.ms-excel";
            context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            context.Response.AddHeader("content-disposition", "attachment;filename=Report_" + DateTime.Now + ".html");
            context.Response.Charset = "";
            string SendDate = String.Format(" {0:dd/MM/yyyy}", DateTime.Now);
            context.Response.Write("<html>");
            context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
            context.Response.Write("<BR><BR><BR>");
            context.Response.Write("<br><br><br><img style='float: left; margin-left: 40px;padding: 0px; width: 130px; height: 80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/BaratMata_hs1.png")) + "\"/><br>");
            context.Response.Write("<center><span style='text-align:center;font-size:25'><b>" + dt.Rows[0]["CompanyName"] + "</b></span></center>");
            context.Response.Write("<center><span style='text-align:center;font-size:12'>" + dt.Rows[0]["Address"] + "</center><br>");
            context.Response.Write("Receipt No: <b>"+dt.Rows[0]["Receipt_No"]+"</b><br>");
            //context.Response.Write("&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<img src='http://localhost:3477/BhratMata High School/Images/BaratMata_hs1.png' height='150' width='150'><br>");
            context.Response.Write("<span>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + SendDate + "");
            //context.Response.Write("<span>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;Date: " + SendDate + "");
            context.Response.Write("<table width='750px' align='center' style='border:2px solid; border-radius: 30px; padding:20px;' >");
            context.Response.Write("<Td align='left'>");
            context.Response.Write("<span style='font-size:11.0pt; text-align:center; font-family:Calibri;'>Admitted Master / Miss&emsp;&emsp;&emsp;&emsp;<b>  " + dt.Rows[0]["SurName"] + " " + dt.Rows[0]["Name"] + " " + dt.Rows[0]["Father_Name"] + "</b><br><br>In Standard&emsp;&emsp;&emsp;&emsp;<b>" + dt.Rows[0]["Batch_for"] + "</b>&emsp;&emsp;&emsp;&emsp;Div&emsp;&emsp;&emsp;&emsp;<b>" + dt.Rows[0]["division"] + "</b>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;From   June<br><br>His / Her date of birth is&emsp;&emsp;&emsp;&emsp;<b>" + dt.Rows[0]["Birth_date"] + "</b><br><br>Admission Form No&emsp;&emsp;&emsp;&emsp;<b>" + dt.Rows[0]["Form_Number"] + "</b></span><br><br><span>School Leaving Certificate-YES/NO</span><br><span>Birth Certificate Submitted-YES/NO</span><br>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<span>PRINCIPAL</span></Td></Tr>");
            context.Response.Write("</header>");
            context.Response.Write("</Table>");
            context.Response.Write("</Table>");
            context.Response.Write("</font>");
           // context.Response.Write("<br><br><html>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<button onclick='window.print();' color='blue'>Print</button><script type='text/javascript' language='javascript'>function myFunction() {window.print();}<script>");
            context.Response.Flush();
            context.Response.End();

        }

    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        ExportToWord1(sender,e);
    }
}