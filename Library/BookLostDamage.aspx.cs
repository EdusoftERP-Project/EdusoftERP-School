using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Data;
using System.IO;
using System.Text;

public partial class Library_BookLostDamage : System.Web.UI.Page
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
    public static List<string> GetDetailsOnStudentCode(string studentCode)
    {
        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();

        List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
        List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
        string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";

        string sql = string.Format(@"Select distinct Applicant_type,Surname+' '+Name+' '+Father_Name as Name,b.BatchCode,b.Batch_ID  from tbladmissionfeemaster a,tblbatchmaster	b where a.Class_Name=b.Batch_for and applicant_type like '{0}%'
 and a.acadmic_year={1} and a.batch_code in ({2}) and a.acadmic_year=b.acadmic_year ", studentCode, HttpContext.Current.Session["year"], BatchCodeList);
        DataTable dt = operation.GetTable4Command(sql);
        
        foreach (DataRow row in dt.Rows)
        {
            ilist.Add(row["Applicant_type"].ToString() + " | " + row["Name"].ToString() + " | " + row["BatchCode"].ToString() + " | " + row["Batch_ID"].ToString());
        }
        return ilist;

    }
    [WebMethod]
    public static List<string> GetDetailsOnStudentCodeAru(string studentCode)
    {
        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();
        List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
        List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
        string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
        string sql = string.Format(@"Select distinct Applicant_type,Surname+' '+Name as Name,b.BatchCode,b.Batch_ID  from tbladmissionfeemaster a,tblbatchmaster	b where a.Class_Name=b.Batch_for and applicant_type='{0}'
 and a.acadmic_year={1}  and a.batch_code in ({2}) and a.acadmic_year=b.acadmic_year ", studentCode, HttpContext.Current.Session["year"], BatchCodeList);
        DataTable dt = operation.GetTable4Command(sql);

        foreach (DataRow row in dt.Rows)
        {
            ilist.Add(row["Applicant_type"].ToString() + " | " + row["Name"].ToString() + " | " + row["BatchCode"].ToString() + " | " + row["Batch_ID"].ToString());
        }
        return ilist;

    }
    [WebMethod]
    public static IList<BusinessEntities> GetBookAutotable(string ID, string RadioVal)
    {
        string strResult = "";
        string selectStatement = "";
        string confition = "";
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            if (RadioVal == "1")
            {
                confition += "and studentcode='"+ID+"'";
            }
            else if (RadioVal == "2")
            {
                confition += "and StaffId='" + ID + "'";
            }

            selectStatement = string.Format(@"Select   AccessionNo,Rate as noofbooktaken,Category_Name,BookTitle,Author,Convert(varchar(10),Issuedate,103)Issuedate,
Convert(varchar(10),DueDate,103)DueDate  from tbl_Libraryentry a,tblbookmaster b inner join tblbookcategorymaster on Book_category=BookCategoryID
where Active=1 and a.AccessionNo=b.BookCode {0}", confition);

            DataTable dt = operation.GetTable4Command(selectStatement);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.Applicant = Convert.ToString(row["AccessionNo"]);
                    business.StudentCode = Convert.ToString(row["noofbooktaken"]);
                    business.Name1 = Convert.ToString(row["Category_Name"]);
                    business.Name = Convert.ToString(row["BookTitle"]);
                    business.FatherName = Convert.ToString(row["Author"]);
                    business.Date = Convert.ToString(row["Issuedate"]);
                    business.DueDate = Convert.ToString(row["DueDate"]);
                    ilist.Add(business);
                }
            }
       
        }
        catch (Exception acc)
        { 
        }
        return ilist;
    }




    [WebMethod]
    public static string ReturnBooks(string ID, string RadioVal, string Fine, string Books, string BatchID,string TotalAmount)
    {
        string strResult = "200";
        string UpdateStatement = ""; 
        string confition = "";
        string BookAmount = "0";
        string cond = "null";
        OperationClass operation = new OperationClass();
        try
        {
            if (RadioVal == "1")
            {
                confition += "and studentcode='" + ID + "'";
            }
            else if (RadioVal == "2")
            {
                confition += "and StaffId='" + ID + "'";                
            }
            BookAmount = Convert.ToString(Convert.ToDecimal(TotalAmount) - Convert.ToDecimal(Fine));
            string[] booksarr = Books.Split(',');
            //int m = booksarr.Length();

            for (int i = 0; i < booksarr.Length; i++)
            {
                if (strResult == "200")
                {
                    UpdateStatement = string.Format(@"if not exists(select * from tbl_Libraryentry where AccessionNo='-10' )
begin Update tbl_Libraryentry set Active='0' where AccessionNo in ('{0}') {1}  Select '200'
End Else begin Select '-200' End", booksarr[i], confition);

                    strResult = operation.ExecuteScalar4Command(UpdateStatement);
                }
                else
                {
                    strResult = "-200";
                }

            }
            if (strResult == "200" && Fine!= "0" )
            {
                string InsertFine = string.Format(@"if not exists(Select * from tbl_LibraryBookLostDamage where FineAmount='-10') begin insert into tbl_LibraryBookLostDamage
(StudentCode,BatchID,AcadmicYear,FineAmount,Books,CreatedOn,CreatedBy,Staff_id,UserType,BookAmount,TotalAmount)values('{0}','{1}','{2}','{3}','{4}',getDate(),'{5}','{6}','{7}','{8}','{9}') select  @@identity  end else begin
select -200 end", RadioVal == "1" ? ID : "", BatchID, HttpContext.Current.Session["Year"], Fine, Books, HttpContext.Current.Session["UserID"], RadioVal == "2" ? ID : "", RadioVal, BookAmount, TotalAmount);

                strResult = operation.ExecuteScalar4Command(InsertFine);
            }
           
        }
        catch (Exception acc)
        { 
            strResult="-10";
        }


        return strResult;
    }

    [WebMethod]
    public static void ViewFile(string ReceiptNo)
    {
        try
        {
            OperationClass operationclass = new OperationClass();
            #region
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code => !string.IsNullOrWhiteSpace(code)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";

            DataTable dt = operationclass.GetTable4Command(string.Format(@"SELECT 
    cm.acadmicyear AS Ayear,
    CONVERT(VARCHAR, lf.CreatedOn, 103) AS Date,
    lf.StudentCode as code,
    lf.ID AS ReceiptNo,
    sm.Surname + ' ' + sm.Name AS Name,
    af.Class_Name AS class,
	af.division AS division, 
    af.Form_Number AS FormNO,  bm.BookCode,
    bm.BookTitle,
    lf.FineAmount,BookAmount
FROM tbl_LibraryBookLostDamage lf
JOIN tblcompanymaster cm 
    ON cm.CompanyCode = lf.AcadmicYear
LEFT JOIN tblstudentmaster sm 
    ON sm.Student_Code = lf.StudentCode
LEFT JOIN tbladmissionfeemaster af 
    ON af.Applicant_type = lf.StudentCode
   AND af.Acadmic_Year = lf.AcadmicYear
LEFT JOIN tblbookmaster bm
    ON bm.BookCode = lf.Books

   where lf.ID={0} and lf.AcadmicYear={1} and af.Applicant_type!='new'
 and af.Batch_Code in ({2})", ReceiptNo, Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCodeList));

            Library_BookLostDamage allse = new Library_BookLostDamage();
            HttpContext.Current.Session["FileName"] = allse.createTextFileFeeReceipt(dt, "LibraryBookDestroyedReceipt", "Library Book Destroyed <br> Payment Receipt");
            #endregion
        }
        catch (Exception)
        {

            throw;
        }
    }



    public object createTextFileFeeReceipt(DataTable dt, string FileName, string HeaderName)
    {
        try
        {
            OperationClass operation = new OperationClass();
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["UserName"]))))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["Username"])));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles") + Convert.ToString(HttpContext.Current.Session["Username"]) + "/" + FileName + ".html");
            if (ff.Exists)
                ff.Delete();
            StringBuilder sb = new StringBuilder();

            DataTable orgdt = operation.GetTable4Command("Select * from tblOrgMaster");


            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<BR>");
            if (dt.Rows.Count < 65536)
            {
                sb.Append("<header valign='top'>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:Book Antiqua; width:100%;background:white;'>");
                sb.Append("<Tr><Td align='right' rowspan='4' style='margin:0px;'>");
                sb.Append("<img style='width:85px; margin:0px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                //sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>




                //                sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; color:red; marin:0px;'>&emsp;&emsp;&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
                //                <font style='font-size:16.0pt;text-align:center; font-family:cooper black; marin:0px;color:blue'>&emsp;&emsp;" + Convert.ToString(dt.Rows[0]["SchoolName"]) + "</font></Td>");

                sb.Append("<Td align='left' style='padding-left: 20px;'>");
                // sb.Append("<span style='font-size:13px;'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;SHREE SANATAN DHARAM EDUCATION SOCIETY (REGD.)</span><br/>");
                sb.Append("<span style='font-size:18px; font-family:Book Antiqua;color:#03789c;'><b>" + Convert.ToString(orgdt.Rows[0]["orgname"]) + " </b></span></td>");
                // sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c;  padding-left: 50px;'>" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c;  padding-left: 20px;'>" + Convert.ToString(orgdt.Rows[0]["address"]) + "</Td></Tr>");

                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c; padding-left: 20px;'>Tel: " + Convert.ToString(orgdt.Rows[0]["telephoneno"]) + "  " + Convert.ToString(orgdt.Rows[0]["alternateno"]) + "</Td></Tr>");
                sb.Append("</td></tr></Table>");

                sb.Append("</header>");


                sb.Append("<Table align='center' style='margin-top:10px;'><tr><td align='center'><font style='font-size:20px; font-family:Book Antiqua;'> <b>Library Book Destroyed</b></font></td></tr><tr><td align='center'><font style='font-size:18px; font-family:Book Antiqua;'> <b>Payment Receipt</b></font></td></tr></Table>");


                sb.Append("<table align='center' cellSpacing='0' cellPadding='0'>");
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
      <td style='width:11%;'>Standard </td>
      <td style='width:20%;'>:&nbsp;{5} </td>
      <td style='width:18%;'>Division </td>
      <td style='width:32%;'>:&nbsp;{6} </td>
    </tr>
  </tbody></table>
  </td>
</tr>", Convert.ToString(HttpContext.Current.Session["acadmicyear"]), Convert.ToString(dt.Rows[0]["date"]), Convert.ToString(dt.Rows[0]["ReceiptNo"]), Convert.ToString(dt.Rows[0]["code"]), Convert.ToString(dt.Rows[0]["Name"]), Convert.ToString(dt.Rows[0]["class"]), Convert.ToString(dt.Rows[0]["Division"]));
                }

                //sb.Append("<tr><td style='font-size:11pt; ' >&nbsp;Division &emsp;&emsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["division"]) + "</td><td style='width:170px; '></td><td style='width:189px; '>Roll No &emsp;:&nbsp;" + Convert.ToString(dt.Rows[0]["Rollnumber"]) + "</td></tr>");
                sb.Append("<tr><td colspan='5'>____________________________________________________________________________________</td><tr>");
                sb.Append("<tr><td colspan='2' style='font-size:14.0pt;'>&nbsp;Sr No. &emsp;Description's</td><td style='font-size:14.0pt; width:200px; text-align:right; padding-right:10px;'>Amount(Rs.)</td></tr>");
                sb.Append("<tr><td colspan='5'>_____________________________________________________________________________________</td></tr>");
                Int32 i = 1;
                decimal totalAmount = 0;
                if (Convert.ToString(dt.Rows[0]["BookAmount"]) != "" && Convert.ToString(dt.Rows[0]["BookAmount"]) != "" && Convert.ToString(dt.Rows[0]["BookAmount"]) != "0" && Convert.ToString(dt.Rows[0]["BookAmount"]) != "0.00")
                {
                    sb.Append("<tr><td style='width:500px; font-size:14.0pt;'>&nbsp;" + i + "&emsp;&emsp;&emsp;Books Amount </td><td style=' width:150px;font-size:14.0pt; '></td>");
                    sb.Append("<td style='width:150px; font-size:14.0pt;  text-align:right; padding-right:20px;'>&emsp;" + Convert.ToString(dt.Rows[0]["BookAmount"].ToString().Contains(".") == false ? dt.Rows[0]["BookAmount"].ToString() + ".00" : dt.Rows[0]["BookAmount"].ToString()).PadLeft(10, ' ') + "</td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["BookAmount"]);
                    i++;
                }
                if (Convert.ToString(dt.Rows[0]["FineAmount"]) != "" && Convert.ToString(dt.Rows[0]["FineAmount"]) != "" && Convert.ToString(dt.Rows[0]["FineAmount"]) != "0" && Convert.ToString(dt.Rows[0]["FineAmount"]) != "0.00")
                {
                    sb.Append("<tr><td style='width:500px; font-size:14.0pt;'>&nbsp;" + i + "&emsp;&emsp;&emsp;Fine Amount </td><td style=' width:150px;font-size:14.0pt; '></td>");
                    sb.Append("<td style='width:150px; font-size:14.0pt;  text-align:right; padding-right:20px;'>&emsp;" + Convert.ToString(dt.Rows[0]["FineAmount"].ToString().Contains(".") == false ? dt.Rows[0]["FineAmount"].ToString() + ".00" : dt.Rows[0]["FineAmount"].ToString()).PadLeft(10, ' ') + "</td></tr>");
                    totalAmount += Convert.ToDecimal(dt.Rows[0]["FineAmount"]);
                    i++;
                }


                sb.Append("<tr><td colspan='4' style='height:10px;'></td></tr>");

                sb.Append("<tr>");
                sb.Append("<td style='width:500px; font-size:14.0pt; padding-left: 7px;'>&nbsp;&emsp;&emsp;&emsp;Accessment No. : "
                + Convert.ToString(dt.Rows[0]["BookCode"]) + "</td>");
                sb.Append("<td></td><td></td>");
                sb.Append("</tr>");

                sb.Append("<tr>");
                sb.Append("<td style='width:500px; font-size:14.0pt; padding-left: 7px;'>&nbsp;&emsp;&emsp;&emsp;Book Name : "
                + Convert.ToString(dt.Rows[0]["BookTitle"]) + "</td>");
                sb.Append("<td></td><td></td>");
                sb.Append("</tr>");


                sb.Append("<tr><td colspan='5'>___________________________________________________________________________________</td></tr>");
                sb.Append("<tr><td style='width:500px; font-size:14.0pt;'>&nbsp;&emsp;&emsp;&emsp;<b>Received Amount </b></td><td style=' width:150px;font-size:14.0pt; '></td>");
                sb.Append("<td style='width:150px; font-size:14.0pt;   padding-right:18px;'>&emsp;<b>" + Convert.ToString(totalAmount.ToString().Contains(".") == false ? totalAmount.ToString() + ".00" : totalAmount.ToString()).PadLeft(10, ' ') + "</b></td></tr>");
                sb.Append("<tr><td colspan='5'>____________________________________________________________________________________</td></tr>");
                sb.Append("<tr><td colspan='3' style='height:30px;'></td></tr>");

                sb.Append("<tr><td style='width:30%' colspan='3'><font style='font-size:14.0pt; font-family:Book Antiqua'>Payment Mode:&nbsp;&nbsp;&nbsp;CASH</font></td></tr>");
                sb.Append("<tr><td style='width:30%; height:90px;'></td>");
                sb.Append("<td style='width:30%; height:90px;'><img style='width:80px; margin:0px; height:69px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/RoundStamp.jpeg")) + "\"/></td></tr>");
                sb.Append("<tr><td style='width:55%'>");
                sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman;'>Generated By:" + Convert.ToString(HttpContext.Current.Session["UserName"]) + "</font>");
                sb.Append("</td><td colspan='3'>");
                sb.Append("<font style='font-size:14.0pt; font-family:Times New Roman;margin-right:0;'>Receiver's Signature </font>");

                sb.Append("</td></tr></table>");

                sb.Append("<Table border='0' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");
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


}