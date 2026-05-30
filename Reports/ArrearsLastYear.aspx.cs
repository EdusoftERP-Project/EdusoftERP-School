using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Data;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Globalization;
using System.Text;
using System.IO;
using System.Data.SqlClient;
using System.Web.Configuration;
using iTextSharp.text;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.pdf;

public partial class Reports_ArrearsLastYear : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        // if (Session["UserName"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}
        // if (Session["Acadmicyear"] == null)
        // {
        //     Response.Redirect("~/Master/CompanyMaster.aspx", false);
        //     return;
        // }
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


        if (Request.QueryString["Name"] == "Arrears Report")
            normalexcelfileSummaryReport1( "Arrears Report", "Arrears Report","0");
    
    }    
    private void normalexcelfileSummaryReport1(string FileName, string HearderName,string MinusColumn)
    {
        try
        {
            DataTable dt = (DataTable)HttpContext.Current.Session["motidt"];
            if (dt.Rows.Count > 0)
            {
                HttpContext context = HttpContext.Current;
                context.Response.Clear();
                context.Response.ClearContent();
                context.Response.ClearHeaders();
                context.Response.Buffer = true;
                context.Response.ContentType = "application/vnd.ms-excel";
                context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                context.Response.AddHeader("content-disposition", "attachment;filename=Report_" + DateTime.Now + ".xls");
                context.Response.ContentEncoding = Encoding.UTF8;
                context.Response.Charset = "";
                context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
                context.Response.Write("<BR><BR><BR>");
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                context.Response.Write("<div align='center'  style='width:100%;font-weight:bold;  font-family:algerian;color:blue'><font size='14.0pt'>" + SchoolName.ToUpper() + "</font></div>");
                context.Response.Write("<div align='center'  style='width:100%; color:red;font-weight:bold'><font size='12.0pt'>" + Convert.ToString(Request.QueryString["Heading"]) + "-" + DateTime.Today.ToString("dd/MM/yyyy") + "</font></div>");
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
                int total = 0;
                if (dt.Rows.Count <= 65536)
                {                    
                    int ColumnNo = dt.Columns.Count;
                    if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                        ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);                  
                        context.Response.Write("<td><b>Sr.No</b></td>");
                        context.Response.Write("<td><b>Student Code</b></td>");
                        context.Response.Write("<td><b>Student Name</b></td>");
                        context.Response.Write("<td><b>Contact No.</b></td>");
                        context.Response.Write("<td><b>Standard/Div</b></td>");
                        context.Response.Write("<td><b>Roll No.</b></td>");
                        context.Response.Write("<td><b> Total Pending</b></td>");
                        context.Response.Write("</TR>");                  
                    int count = 1;
                    
                    foreach (DataRow row in dt.Rows)
                    {
                        if (Convert.ToInt32(row["Pending Fees"]) != 0.00 && Convert.ToInt32(row["Pending Fees"]) != 0)
                        {
                            context.Response.Write("<TR>");
                            context.Response.Write("<Td align='center'>" + count + "</td>");
                            string std = row["class"].ToString() + "/" + row["division"].ToString();
                            for (int i = 0; i < ColumnNo; i++)
                            {
                                if(i == 6)
                                {
                                    total += Convert.ToInt32(row[i]);
                                }
                                if (i == 3)
                                {
                                    context.Response.Write("<Td>");
                                    context.Response.Write(row["class"].ToString() + "/" + row["division"].ToString());
                                    context.Response.Write("</Td>");
                                }
                                else if (i != 3 && i != 4)
                                {
                                    context.Response.Write("<Td>");
                                    context.Response.Write(row[i].ToString());
                                    context.Response.Write("</Td>");
                                }
                            }
                            count++;
                            context.Response.Write("</TR>");
                        }
                    }
                }
                context.Response.Write("<TR>");
                context.Response.Write("<Td align='center' colspan='6'><b>Total</b></Td>");
                context.Response.Write("<Td align='right'><b>" + total + "</b></Td>");
                context.Response.Write("</TR>");
                context.Response.Write("</Table>");
                context.Response.Write("</font>");
                context.Response.Flush();
                context.Response.End();
            }
        }
        catch (Exception e)
        {

        }
    }

    private void normalexcelfileSummaryReport( string FileName, string HearderName)
    {
        try
        {
            DataTable dt = new System.Data.DataTable();
            // DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            dt = (DataTable)HttpContext.Current.Session["motidt"];

            decimal Total = 0, Paid = 0, Discount = 0, Balance = 0, latefee = 0;

            if (dt.Rows.Count > 0)
            {
                HttpContext context = HttpContext.Current;
                context.Response.Clear();
                context.Response.ClearContent();
                context.Response.ClearHeaders();
                context.Response.Buffer = true;
                context.Response.ContentType = "application/vnd.ms-excel";
                context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                context.Response.AddHeader("content-disposition", "attachment;filename=Report_" + DateTime.Now + ".xls");
                context.Response.ContentEncoding = Encoding.UTF8;
                context.Response.Charset = "";
                context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
                context.Response.Write("<BR><BR><BR>");
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                context.Response.Write("<div align='center'  style='width:100%;font-weight:bold;  font-family:book antiqua;'><font size='14.0pt'>" + SchoolName.ToUpper() + "</font></div>");
                //  context.Response.Write("<div align='center'  style='width:100%;font-weight:bold'><font size='12.0pt'>" + Convert.ToString(Request.QueryString["Heading"]) + " for " + Convert.ToString(dt.Rows[0]["Standard"]) + " - " + DateTime.Today.ToString("dd/MM/yyyy") + "</font></div>");
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
                if (dt.Rows.Count <= 65536)
                {
                    int ColumnNo = dt.Columns.Count;
                
                    context.Response.Write("<td><b>Sr.No</b></td>");
                    context.Response.Write("<td><b>Student Code</b></td>");
                    context.Response.Write("<td><b>Student Name</b></td>");
                    context.Response.Write("<td><b>Contact No.</b></td>");
                    context.Response.Write("<td><b>Standard/Div</b></td>");
                    context.Response.Write("<td><b>Roll No.</b></td>");
                    context.Response.Write("<td><b> Total Pending</b></td>");
                  

                    context.Response.Write("</TR>");

                    int count = 1;
                    //foreach (DataRow row in dt.Rows)

//                         string NextAcadmic = operation.ExecuteScalar4Command(string.Format(@"select   top 1* from tblcompanymaster 
//where CompanyCode >= {0} order by CompanyCode desc", Convert.ToInt32(HttpContext.Current.Session["year"])));

//            int year = Convert.ToInt32(NextAcadmic);
//            Int32 previoieyear = year;

            //for (int j = 0; j < dt.Rows.Count; j++)
            //{

                foreach (DataRow row in dt.Rows)
                {
//                    string discountpercent = "0"; decimal discountamount = 0; decimal totalpaidsd = 0;

//                    string totalpaid = operation.ExecuteScalar4Command(string.Format(@"select
//(select (Fee_Paid - (isnull(uniform_fee,0)) + (isnull(book_fee,0)*ISNULL(noofbookset,0))) from tbladmissionfeemaster where applicant_type='{1}' and acadmic_year={0})
//+
//(select isnull(sum(receipt_amount),0)- isnull(sum(penalty_amount),0)-isnull(sum(latefee),0) + isnull(sum(discount),0) from tblfeemaster   
//where convert(varchar,applicant_no)={1} and acadmic_year={0} and fee_type in (9,3) and isnull(isbounced,0)=0)",
//                         previoieyear, Convert.ToInt32(row["student_code"])));

//                    totalpaidsd = Convert.ToDecimal(totalpaid == "" ? "0" : totalpaid);

//                    if (Convert.ToInt32(row["TrustDiscount"]) == 2)
//                    {
//                        discountamount = (Convert.ToDecimal(row["discount"]) / 100) * Convert.ToDecimal(row["Total"]);
//                        discountpercent = Convert.ToInt32(row["discount"]).ToString() + "%";
//                    }
//                    else if (Convert.ToInt32(row["TrustDiscount"]) == 1)
//                        discountamount = Convert.ToDecimal(row["discount"] == "" ? "0.00" : row["discount"]);
//                    else
//                        discountamount = 0;
//                    decimal finalsds = 0;
//                    if (Convert.ToString(row["isdiscount"]) == "True")
//                    {
//                        finalsds = Convert.ToDecimal(row["Total"]) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaidsd)) - Convert.ToDecimal(row["Total"]);
//                    }
//                    else
//                    {
//                        finalsds = Convert.ToDecimal(decimal.Round(Convert.ToDecimal(row["Total"]) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaidsd)), 2, MidpointRounding.AwayFromZero));
//                    }
//                    string s = Convert.ToString(row["contact"]); 
//                    string[] q=s.Split(',');
                    //if (finalsds > 0)
                    int GrandTotal = 0;
                    if (Convert.ToInt32(row["Pending Fees"]) != 0.00 && Convert.ToInt32(row["Pending Fees"]) != 0)
                    {

                        context.Response.Write("<TR>");
                        context.Response.Write("<Td> " + count + "</td>");
                      
                        context.Response.Write("<td style='text-align:left;width:5%;' class='righttopborder'>" + row["Student Code"].ToString() + "</td>");
                        context.Response.Write("<td style='text-align:center;width:10%;' class='righttopborder'>" + row["Student Name"].ToString() + "</td>");
                        //context.Response.Write("<td style='text-align:center;width:10%;' class='righttopborder'>" + q[0] + "</td>");
                        context.Response.Write("<td style='text-align:center;width:10%;' class='righttopborder'>" + row["Contact"].ToString() + "</td>");
                        context.Response.Write("<td style='text-align:center;width:5%;' class='righttopborder'>" +row["class"].ToString() + "/" + row["division"].ToString() + "</td>");
                        context.Response.Write("<td style='text-align:left;width:20%;' class='righttopborder'>" + row["Roll No"].ToString() + "</td>");
                        context.Response.Write("<td style='text-align:left;width:20%;' class='righttopborder'>" + row["Pending Fees"].ToString() + "</td>");
                        Int32 PendingFees = Convert.ToInt32(row["Pending Fees"]);
                        //latefee += Convert.ToDecimal(finalsds.ToString());
                        context.Response.Write(PendingFees);
                        context.Response.Write("</Td>");
                        //context.Response.Write("<td style='text-align:right;width:10%;' class='righttopborder'>" + finalsds.ToString() + "</td>");
                      
                   

                        //context.Response.Write("</TR>");
                        Total += PendingFees;
                        count++;
                    }
                    context.Response.Write("<TR>");
                    context.Response.Write("<Td align='center' colspan='6'><b>Total</b></Td>");


                    context.Response.Write("<Td align='right'><b>" + Total + "</b></Td>");


                    context.Response.Write("</TR>");

                    context.Response.Write("</Table>");
                    context.Response.Write("</font>");
                    context.Response.Flush();
                    context.Response.End();
                }
              
            }
             //   }

              

               
            }
        }
        catch (Exception e)
        {

        }
    }



//    [WebMethod]
//    public static List<BusinessEntities> GetPendingfees(string batchcode, string ClassID, string Division)
//    {
//        OperationClass operation = new OperationClass();
//        List<BusinessEntities> ilist = new List<BusinessEntities>();
//        DataTable dtmain = new DataTable();
//        //string year = "1";
//        try
//        {

//            string condition = "", sqlstatement = "";

//            if (batchcode != "" && batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select")
//                condition += " and a.batch_code in (select distinct Batchcode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
//            if (ClassID != "" && ClassID != "0" && ClassID.Trim() != "select")
//                condition += " and a.class_name='" + ClassID + "'";
//            if (Division != "" && Division != "0" && Division.ToLower() != "select")
//                condition += " and lower(a.division)='" + Division + "'";
//            Int32 y = Convert.ToInt32(HttpContext.Current.Session["year"]);
//            Int32 YEARs = y-1;

//            sqlstatement = string.Format(@"select distinct Applicant_type Code,UPPER(a.Surname+' '+a.Name+' '+a.Father_Name) Name,a.Division,a.Roll_Number 'Roll No',isbounced,
//Batch_Code,b.Term_FeeI,b.Term_FeeII,a.Class_name,isnull(Fee_Paid,0)-(ISNULL(uniform_fee,0)+(ISNULL(Book_fee,0)*isnull(noofbookset,0))) Fee_Paid,isnull(a.Net_Fee,0)-(ISNULL(uniform_fee,0)+(ISNULL(Book_fee,0)*isnull(noofbookset,0))) Net_Fee,a.Term_Fee_I,a.Term_Fee_II,a.Exam,a.noofcomputermonth ,a.No_Month_Fees,Isdiscount,b.Noofcomputermonth Duration,
//TrustDiscount,ISNULL(b.month_fee,0) month_fee,ISNULL(b.ITLabfee,0) ITLabfee,ISNULL(b.Bookfee,0) ExamFee,ISNULL(b.Total_Fee,0) Total_Fee,
//ISNULL(a.Discount_Fee,0) Discount_Fee,Roman_Keyword+'/'+a.Division Std,d.Father_Mobile_number,d.Mother_Mobile_Number,d.Self_Moblie_Number
//from tbladmissionfeemaster a,tblbatchmaster b ,tblclassmaster c,tblstudentmaster d  
//where a.batch_code=b.batchcode and a.Class_name=b.Batch_for and a.Division=c.division and b.batchcode=c.batchcode and b.Batch_for=c.Class_Name and a.Acadmic_Year=b.acadmic_year and b.acadmic_year=c.acadmic_year 
//and lower(Applicant_type)!='new' and iscancelled=0 and isnull(isdiscount,0)!=1 and
//a.applicant_type=convert(varchar,d.student_code) and a.Acadmic_Year={0} {1}
//order by a.Batch_Code,a.Class_name,a.Roll_Number", YEARs, condition);


////            sqlstatement = string.format(@"select upper(a.surname+' '+a.name+' '+a.father_name) student_name,a.roll_number 'roll no',a.division std,
////isnull(b.total_fee,0) total_pending_fee
////from tbladmissionfeemaster a,tblbatchmaster b ,tblclassmaster c,tblstudentmaster d  
////where a.batch_code=b.batchcode and a.class_name=b.batch_for and a.division=c.division and b.batchcode=c.batchcode and b.batch_for=c.class_name and a.acadmic_year=b.acadmic_year and b.acadmic_year=c.acadmic_year 
////and lower(applicant_type)!='new' and iscancelled=0 and isnull(isdiscount,0)!=1 and
////a.applicant_type=convert(varchar,d.student_code) and a.acadmic_year={1}  and a.batch_code in (select distinct batchcode from tblbatchmaster where rtrim(ltrim(lower(batchcode)))={2} and acadmic_year={1}) and a.class_name={3} and lower(a.division)={4}
////order by a.roll_number", condition, condition, condition, convert.toint32(httpcontext.current.session["year"]));

//           // sqlstatement = string.Format(@"");

//            dtmain = operation.GetTable4Command(sqlstatement);
     

//        }  
//        catch (Exception es)
//        {
//            throw es;
//        }
//        return ilist;
//    }


//    [WebMethod]
//    public static List<BusinessEntities> GetPendingfees(string batchcode, string ClassID, string Division, Int32 DropMonth)
//    {
//        string Applicant = "YYY";
//        OperationClass operation = new OperationClass();
//        List<BusinessEntities> ilist = new List<BusinessEntities>();
//        DataTable dtmain = new DataTable(); DataTable dtmains = new DataTable();
//        DataTable dtadmission = new DataTable();
//        DataTable dtBus = new DataTable(); DataTable dtDance = new DataTable();
//        try
//        {
//            Int32 y = Convert.ToInt32(HttpContext.Current.Session["year"]);
//            Int32 YEARs = y - 1;
//            int ii = 0, zx = 0, zb = 0, busm = 0;

//            if (DropMonth == 6)
//                zx = 1;
//            else if (DropMonth == 7)
//                zx = 2;
//            else if (DropMonth == 8)
//                zx = 3;
//            else if (DropMonth == 9)
//                zx = 4;
//            else if (DropMonth == 10)
//                zx = 5;
//            else if (DropMonth == 11)
//                zx = 6;
//            else if (DropMonth == 12)
//                zx = 7;
//            else if (DropMonth == 1)
//                zx = 8;
//            else if (DropMonth == 2)
//                zx = 9;
//            else if (DropMonth == 3)
//                zx = 10;
//            else if (DropMonth == 4)
//                zx = 11;
//            else if (DropMonth == 5)
//                zx = 12;

//            string condition = "", sqlstatement = "";

//            if (batchcode != "" && batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select")
//                condition += " and a.batch_code in (select distinct Batchcode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
//            if (ClassID != "" && ClassID != "0" && ClassID.Trim() != "select")
//                condition += " and a.class_name='" + ClassID + "'";
//            if (Division != "" && Division != "0" && Division.ToLower() != "select")
//                condition += " and lower(a.division)='" + Division + "'";
//            if (Applicant != "" && Applicant.ToLower() != "yyy")
//                condition = condition + " and applicant_type='" + Applicant.Trim() + "'";

//            sqlstatement = string.Format(@"select distinct Applicant_type Code,UPPER(a.Surname+' '+a.Name+' '+a.Father_Name) Name,a.Division,a.Roll_Number 'Roll No',isbounced,
//Batch_Code,b.Term_FeeI,b.Term_FeeII,a.Class_name,isnull(Fee_Paid,0)-(ISNULL(uniform_fee,0)+(ISNULL(Book_fee,0)*isnull(noofbookset,0))) Fee_Paid,isnull(a.Net_Fee,0)-(ISNULL(uniform_fee,0)+(ISNULL(Book_fee,0)*isnull(noofbookset,0))) Net_Fee,a.Term_Fee_I,a.Term_Fee_II,a.Exam,a.noofcomputermonth ,a.No_Month_Fees,Isdiscount,b.Noofcomputermonth Duration,
//TrustDiscount,ISNULL(b.month_fee,0) month_fee,ISNULL(b.ITLabfee,0) ITLabfee,ISNULL(b.Bookfee,0) ExamFee,ISNULL(b.Total_Fee,0) Total_Fee,
//ISNULL(a.Discount_Fee,0) Discount_Fee,Roman_Keyword+'/'+a.Division Std,d.Father_Mobile_number,d.Mother_Mobile_Number,d.Self_Moblie_Number
//from tbladmissionfeemaster a,tblbatchmaster b ,tblclassmaster c,tblstudentmaster d  
//where a.batch_code=b.batchcode and a.Class_name=b.Batch_for and a.Division=c.division and b.batchcode=c.batchcode and b.Batch_for=c.Class_Name and a.Acadmic_Year=b.acadmic_year and b.acadmic_year=c.acadmic_year 
//and lower(Applicant_type)!='new' and iscancelled=0 and isnull(isdiscount,0)!=1 and
//a.applicant_type=convert(varchar,d.student_code) and a.Acadmic_Year={0} {1}
//order by a.Batch_Code,a.Class_name,a.Roll_Number", YEARs, condition);

//            dtadmission = operation.GetTable4Command(sqlstatement);

//            if (dtadmission.Rows.Count > 0)
//            {
//                dtmain.Columns.AddRange(new DataColumn[]
//                                {
//                                    new DataColumn("Sr No"),
//                                new DataColumn("Code"),         new DataColumn("Name"),
//                                new DataColumn("Roll No"),   new DataColumn("Std"),    //4   
//                                new DataColumn("Tuition"),                    
//                                new DataColumn("Tuition Fee"),      new DataColumn("Computer"),     //7        
//                                new DataColumn("Computer Fee"),         
                               
//                                new DataColumn("Term-II"),//9
//                                new DataColumn("Exam"),             new DataColumn("Exam Fee"),//11
//                                new DataColumn("Installment"),              new DataColumn("Total Pending"),//13
//                                new DataColumn("Bus"),             new DataColumn("Bus Fee"),//15
//                                new DataColumn("Dance"),             new DataColumn("Dance Fee"),//17
//                                new DataColumn("TuitionMon"),      new DataColumn("ComputerMon"),//19
//                                new DataColumn("BusMon"),      new DataColumn("DanceMon"),//21
//                                 new DataColumn("Term-I"),
//                                 new DataColumn("Total"),
//                                 new DataColumn("Father_Mobile_number"),//24
//                                 new DataColumn("Mother_Mobile_Number"),       new DataColumn("Self_Moblie_Number"),//26
//                                });
//                DataView dvfilter = new DataView(dtadmission);
//                DataTable dttr = new DataTable();
//                DataTable dt = dvfilter.ToTable(true, "Code", "Name", "Roll No", "Std");

//                foreach (DataRow rows in dt.Rows)
//                {
//                    ii++;
//                    decimal Tuitionrowfe = 0, Computerrowfe = 0, Dancerowfe = 0, Busrowfe = 0, Examrowfe = 0, Termrowfe = 0, Installrowfe = 0, Term1rowfe = 0,
//                        TotalTuition = 0, TotalComputer = 0, TotalTerm = 0, TotalInstallmnt = 0, TotalExam = 0, TotalTerm1 = 0;
//                    Int32 Tuitionrowmn = 0, Computerrowmn = 0, Dancerowmn = 0, Busrowmn = 0, RegBus = 0, RegDance = 0, counts = 0;
//                    string Tuitionrowty = "", Computerrowty = "", Dancerowty = "", Busrowty = "", Examrowty = "";


//                    decimal TuitionMonth = 0, ComputerMonth = 0, TermII = 0, Installment = 0, Duration = 0, TermI = 0;
//                    string ExamType = ""; string[] Exm12;

//                    Int32 CalMonth = 0;

//                    DataView dvstudentwise = new DataView();
//                    if (ClassID != "0" && ClassID != "Select")
//                        dvstudentwise = new DataView(dtadmission, " Code='" + Convert.ToString(rows["Code"]) + "' and Batch_Code='" + batchcode + "' and Class_name='" + ClassID + "' ", "Roll No", DataViewRowState.OriginalRows);
//                    else
//                        dvstudentwise = new DataView(dtadmission, " Code='" + Convert.ToString(rows["Code"]) + "'  ", "Roll No", DataViewRowState.OriginalRows);
//                    DataRow row = dtmain.NewRow();
//                    dtDance = operation.GetTable4Command(string.Format(@"select distinct duration,a.dancefee,convert(varchar(12),c.created_on,103),
//                            month(c.registrationdate) 'date' ,noofmonth=(select isnull(sum(no_month_fees),0) from tblfeemaster 
//                            where fee_type=10 and applicant_no={0} and isnull(isbounced,0)!=1 and acadmic_year={1}) 
//                            from tbldancefeemaster a,tblStudentRegisterforDance c where ltrim(rtrim(a.Code))=ltrim(rtrim(c.dancetype))  
//                            and applicant_type='{0}' and c.acadmic_year={1} group by duration,a.dancefee,c.created_on,registrationdate",
//                                         Convert.ToString(rows["code"]), Convert.ToInt32(HttpContext.Current.Session["year"])));

//                    dtBus = operation.GetTable4Command(string.Format(@"select distinct c.busfee,convert(varchar(12),c.created_on,103),
//                                    Dmonth=(select isnull(sum(no_month_fees),0) 'Dmonth' from tblfeemaster where fee_type=11 and isnull(isbounced,0)!=1 and applicant_no={0} and 
//                                    acadmic_year={1}),month(c.registrationdate) 'date'from tblbusmaster a,tblStudentRegisterforbus c 
//                                    where applicant_type='{0}' and c.acadmic_year={1} group by c.busfee,c.created_on,applicant_type,registrationdate,
//                                    c.acadmic_year", Convert.ToString(rows["code"]), Convert.ToInt32(HttpContext.Current.Session["year"])));

//                    if (dtDance.Rows.Count > 0)
//                        RegDance = Convert.ToInt32(dtDance.Rows[0]["date"]);
//                    if (dtBus.Rows.Count > 0)
//                        RegBus = Convert.ToInt32(dtBus.Rows[0]["date"]);

//                    DataTable DtFeemaster = operation.GetTable4Command(string.Format(@"select distinct applicant_no,
//(select ISNULL(SUM(No_month_fees),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) NoofMonthT,
//(select ISNULL(SUM(Nofocompmonth),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type in (9,3)  and ISNULL(IsBounced,0)=0) NoofMonthC,
//(select ISNULL(SUM(term_fee_I),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) Termi,
//(select ISNULL(SUM(term_fee_II),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) Termii,
//(select ISNULL(SUM(Receipt_Amount),0) from tblfeemaster where Acadmic_Year=1 and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) Receipt_Amount,
//(select ISNULL(SUM(installmentfee),0) from tblfeemaster where Acadmic_Year={0} and Applicant_No={1} and Fee_Type=9  and ISNULL(IsBounced,0)=0) Installment
//from tblfeemaster where Acadmic_Year={0} and Applicant_No={1}", Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(rows["Code"])));

//                    #region

//                    if (RegBus == 6 || RegDance == 6)
//                        zb = 1;
//                    else if (RegBus == 7 || RegDance == 7)
//                        zb = 2;
//                    else if (RegBus == 8 || RegDance == 8)
//                        zb = 3;
//                    else if (RegBus == 9 || RegDance == 9)
//                        zb = 4;
//                    else if (RegBus == 10 || RegDance == 10)
//                        zb = 5;
//                    else if (RegBus == 11 || RegDance == 11)
//                        zb = 6;
//                    else if (RegBus == 12 || RegDance == 12)
//                        zb = 7;
//                    else if (RegBus == 1 || RegDance == 1)
//                        zb = 8;
//                    else if (RegBus == 2 || RegDance == 2)
//                        zb = 9;
//                    else if (RegBus == 3 || RegDance == 3)
//                        zb = 10;
//                    else if (RegBus == 4 || RegDance == 4)
//                        zb = 11;
//                    else if (RegBus == 5 || RegDance == 5)
//                        zb = 12;

//                    busm = 12 - (zb - 1);

//                    #endregion

//                    if (DtFeemaster.Rows.Count > 0)
//                    {
//                        foreach (DataRow rows1 in DtFeemaster.Rows)
//                        {
//                            TuitionMonth = Convert.ToDecimal(rows1["NoofMonthT"]);
//                            ComputerMonth = Convert.ToDecimal(rows1["NoofMonthC"]);
//                            TermII = Convert.ToDecimal(rows1["Termii"]);
//                            TermI = Convert.ToDecimal(rows1["Termi"]);
//                            if (Convert.ToString(dtadmission.Rows[0]["isbounced"]) == "True")
//                            {
//                                Installment = 0;
//                            }
//                            else
//                                Installment = Convert.ToDecimal(rows1["Installment"]);
//                            ExamType = operation.ExecuteScalar4Command(string.Format(@"SELECT distinct Stuff(
//  (SELECT N', ' + Exams FROM tblfeemaster where Applicant_No={1} and Fee_Type=9 and 
//isnull(convert(varchar,Exams),0)!='0' and ISNULL(IsBounced,0)=0 and Acadmic_Year={0} FOR XML PATH(''),TYPE)
//  .value('text()[1]','nvarchar(max)'),1,2,N'') 'Exam'
// from tblfeemaster",
//                                  Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(rows["Code"])));
//                        }
//                    }
//                    else
//                    {
//                        TuitionMonth = 0; ComputerMonth = 0; TermII = 0; TermI = 0; Installment = 0; ExamType = "0";
//                    }

//                    row[6] = 0; row[8] = 0; row[11] = 0; row[12] = 0; row[13] = 0; row[14] = 0; row[15] = 0; row[16] = 0; row[17] = 0; row[20] = 0; row[21] = 0; row[23] = 0;
//                    foreach (DataRow rr in dvstudentwise.ToTable().Rows)
//                    {
//                        decimal GrandPending = 0;
//                        decimal totalindividualpending = 0;
//                        row[0] = Convert.ToInt32(ii);

//                        #region Tuition

//                        Int32 strmon21 = 0;
//                        Int32 MonthT = Convert.ToInt32(Convert.ToInt32(TuitionMonth) + Convert.ToInt32(rr["No_Month_Fees"]));
//                        if (Convert.ToInt32(MonthT) < Convert.ToInt32(zx))
//                            counts = Convert.ToInt32(zx) - Convert.ToInt32(MonthT);
//                        else
//                            counts = 0;

//                        if (counts > 0)
//                        {
//                            CalMonth = Convert.ToInt32(12 - Convert.ToInt32(MonthT.ToString() == "" ? "0" : MonthT.ToString()));

//                            strmon21 = 12 - CalMonth + 1;
//                            if (strmon21 > 0 && strmon21 < 13)
//                            {
//                                string b2 = Convert.ToString(operation.GetMMonth(strmon21.ToString()));
//                                string c2 = Convert.ToString(operation.GetMonthDan(DropMonth.ToString()));
//                                if (b2 == c2)
//                                    Tuitionrowty = Convert.ToString(b2) + " | " + counts;
//                                else
//                                    Tuitionrowty = Convert.ToString(b2 + "-" + c2) + " | " + counts;
//                                Tuitionrowfe = Convert.ToDecimal(Convert.ToDecimal(rr["month_fee"]) * Convert.ToInt32(counts.ToString() == "" ? "0" : counts.ToString()));
//                                GrandPending += Tuitionrowfe;
//                                Tuitionrowmn = counts;
//                            }
//                        }
//                        #endregion

//                        #region Computer

//                        Int32 strmon2 = 0, compmonth1 = 0;
//                        if (Convert.ToInt32(rr["Duration"]) != 0 && Convert.ToInt32(rr["Duration"]).ToString() != "")
//                        {
//                            Duration = (Convert.ToInt32(rr["noofcomputermonth"]) + Convert.ToInt32(ComputerMonth));

//                            if (Convert.ToInt32(rr["Duration"]) == 1)
//                            {
//                                strmon2 = 12 - Convert.ToInt32(Duration.ToString() == "" ? "0" : Duration.ToString());
//                                compmonth1 = Convert.ToInt32(Duration.ToString() == "" ? "0" : Duration.ToString());
//                            }
//                            else if (Convert.ToInt32(rr["Duration"]) == 2)
//                            {
//                                strmon2 = 4 - Convert.ToInt32(Duration);
//                                compmonth1 = Convert.ToInt32(Duration * 3);
//                            }
//                            else if (Convert.ToInt32(rr["Duration"]) == 3)
//                            {
//                                strmon2 = 2 - Convert.ToInt32(Duration);
//                                compmonth1 = Convert.ToInt32(Duration * 6);
//                            }
//                            else if (Convert.ToInt32(rr["Duration"]) == 4)
//                            {
//                                strmon2 = 1 - Convert.ToInt32(Duration);
//                                compmonth1 = Convert.ToInt32(Duration * 12);
//                            }
//                            Int32 a11 = Convert.ToInt32(compmonth1) + 1;
//                            if (a11 > 0 && a11 < 13)
//                            {
//                                int a11value = 0, a11i = 0;
//                                int DropMonthvalue = 0, dmv = 0;
//                                int newcomp = 0;
//                                string b1 = Convert.ToString(operation.GetMMonth(a11.ToString()));
//                                string c1 = Convert.ToString(operation.GetMonthDan(DropMonth.ToString()));
//                                if (a11 > 0)
//                                {
//                                    for (a11i = a11; a11i <= 7; a11i++)
//                                    {
//                                        a11value++;
//                                    }
//                                }
//                                if (DropMonth > 0)
//                                {
//                                    if (DropMonth != 1)
//                                    {
//                                        for (dmv = 1; dmv <= DropMonth; dmv++)
//                                        {
//                                            DropMonthvalue++;
//                                        }
//                                    }
//                                    else
//                                    {
//                                        DropMonthvalue++;
//                                    }
//                                }
//                                if (DropMonth <= 5)
//                                {
//                                    newcomp = Convert.ToInt32(a11value) + Convert.ToInt32(DropMonthvalue);
//                                }
//                                else
//                                {
//                                    newcomp = Convert.ToInt32(DropMonthvalue) - Convert.ToInt32(a11value) + 2;
//                                }
//                                Computerrowty = Convert.ToString(b1 + "-" + c1) + " | " + newcomp;
//                                Computerrowfe = Convert.ToDecimal(Convert.ToInt32(strmon2) * Convert.ToDecimal(rr["ITLabfee"]));
//                                GrandPending += Computerrowfe;
//                                Computerrowmn = compmonth1;
//                            }

//                        }

//                        #endregion

//                        #region terms

//                        if (DropMonth >= 6 && DropMonth <= 10)
//                        {
//                            decimal Term1 = Convert.ToDecimal(Convert.ToDecimal(rr["Term_FeeI"]) - Convert.ToDecimal(Convert.ToDecimal(rr["Term_Fee_I"] == DBNull.Value ? "0" : rr["Term_Fee_I"]) + Convert.ToDecimal(TermI.ToString() == "" ? 0 : TermI)));
//                            Term1rowfe = Convert.ToDecimal(Term1.ToString() == "" ? "0" : Term1.ToString() == null ? "0" : Term1.ToString());
//                            GrandPending += Convert.ToDecimal(Term1rowfe.ToString() == "" ? "0" : Term1rowfe.ToString());
//                        }

//                        else
//                        {

//                            decimal Term1 = Convert.ToDecimal(Convert.ToDecimal(rr["Term_FeeI"]) - Convert.ToDecimal(Convert.ToDecimal(rr["Term_Fee_I"] == DBNull.Value ? "0" : rr["Term_Fee_I"]) + Convert.ToDecimal(TermI.ToString() == "" ? 0 : TermI)));
//                            Term1rowfe = Convert.ToDecimal(Term1.ToString() == "" ? "0" : Term1.ToString() == null ? "0" : Term1.ToString());
//                            GrandPending += Convert.ToDecimal(Term1rowfe.ToString() == "" ? "0" : Term1rowfe.ToString());

//                            decimal Term = Convert.ToDecimal(Convert.ToDecimal(rr["Term_FeeII"]) - Convert.ToDecimal(Convert.ToDecimal(rr["Term_Fee_II"] == DBNull.Value ? "0" : rr["Term_Fee_II"]) + Convert.ToDecimal(TermII.ToString() == "" ? 0 : TermII)));
//                            Termrowfe = Convert.ToDecimal(Term.ToString() == "" ? "0" : Term.ToString() == null ? "0" : Term.ToString());
//                            GrandPending += Convert.ToDecimal(Termrowfe.ToString() == "" ? "0" : Termrowfe.ToString());

//                        }

//                        #endregion

//                        #region Installment

//                        //decimal discountamt = 0;
//                        //if (Convert.ToDecimal(rr["TrustDiscount"]) == 2)
//                        //    discountamt = (Convert.ToDecimal(rr["Discount_Fee"]) / 100) * Convert.ToDecimal(rr["Total_Fee"]);
//                        //else if (Convert.ToDecimal(rr["TrustDiscount"]) == 1)
//                        //    discountamt = Convert.ToDecimal(rr["Discount_Fee"]);

//                        //Installrowfe = Convert.ToDecimal(rr["Net_Fee"]) - Convert.ToDecimal(Convert.ToDecimal(rr["Fee_Paid"]) + Convert.ToDecimal(discountamt) + Convert.ToDecimal(Installment));
//                        //GrandPending += Convert.ToDecimal(Installrowfe.ToString() == "" ? "0" : Installrowfe.ToString());
//                        //int isbounce = 0;
//                        //isbounce = Convert.ToInt16(dtadmission.Rows[0]["isbounced"] == DBNull.Value ? 0 : dtadmission.Rows[0]["isbounced"]);
//                        //int Isbounced = 0;
//                        //Isbounced = isbounce;


//                        string Isbounced = operation.ExecuteScalar4Command(string.Format(@"select isbounced from tbladmissionfeemaster where acadmic_year={0}and applicant_type='{1}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), dvstudentwise.ToTable().Rows[0]["Code"]));

//                        decimal discountamt = 0;
//                        if (Convert.ToDecimal(rr["TrustDiscount"] == DBNull.Value ? 0 : rr["TrustDiscount"]) == 2)
//                            discountamt = (Convert.ToDecimal(rr["Discount_Fee"]) / 100) * Convert.ToDecimal(rr["Total_Fee"]);
//                        else if (Convert.ToDecimal(rr["TrustDiscount"] == DBNull.Value ? 0 : rr["TrustDiscount"]) == 1)
//                            discountamt = Convert.ToDecimal(rr["Discount_Fee"]);

//                        string str = string.Format(@"select top 1(convert(varchar,created_on,103))date from tblfeemaster  
//                        where convert(varchar,applicant_no)='{0}' and acadmic_year={1}", dvstudentwise.ToTable().Rows[0]["Code"], Convert.ToInt32(HttpContext.Current.Session["Year"]));
//                        string str1 = operation.ExecuteScalar4Command(str);
//                        if (Isbounced.ToUpper() == "TRUE" && str1 == "")
//                        {
//                            //Installrowfe = Convert.ToDecimal(rr["Net_Fee"]) - Convert.ToDecimal(Convert.ToDecimal(rr["Fee_Paid"]) + Convert.ToDecimal(discountamt) + Convert.ToDecimal(Installment));
//                            Installrowfe = Convert.ToDecimal(Convert.ToDecimal(rr["Fee_Paid"])) + 200;

//                        }

//                        else if (Isbounced.ToUpper() == "TRUE" && str1 != "")
//                        {
//                            Installrowfe = Convert.ToDecimal(rr["Net_Fee"]) - Convert.ToDecimal(Convert.ToDecimal(rr["Fee_Paid"]) + Convert.ToDecimal(discountamt));

//                        }

//                        else
//                            Installrowfe = Convert.ToDecimal(rr["Net_Fee"]) - Convert.ToDecimal(Convert.ToDecimal(rr["Fee_Paid"]) + Convert.ToDecimal(discountamt) + Convert.ToDecimal(Installment));
//                        GrandPending += Convert.ToDecimal(Installrowfe.ToString() == "" ? "0" : Installrowfe.ToString());

//                        #endregion

//                        #region Exam

//                        int Exax = 0, a = 0, b11 = 0, b22 = 0;
//                        string ExamA = Convert.ToString(rr["Exam"]);
//                        string[] Exm2 = ExamType.Split(',');
//                        string[] Exm1 = ExamA.Split(',');
//                        Exm12 = Exm2.Concat(Exm1).ToArray();
//                        foreach (string pqr in Exm12)
//                        {
//                            if (pqr.Trim() == "" || pqr.Trim() == "0")
//                                a = 1;
//                            else if (pqr.Trim() == "1")
//                                b11 = 1;
//                            else if (pqr.Trim() == "2")
//                                b22 = 2;
//                        }
//                        Examrowty = Convert.ToString(b11.ToString() != "1" && b22.ToString() != "2" ? "Sem-I & Sem-II" : b11.ToString() == "1" && b22.ToString() == "2" ? "--" : (b11.ToString() == "1" && b22.ToString() != "2") ? "Sem=II" : b11.ToString());
//                        Examrowfe = Convert.ToDecimal(b11.ToString() != "1" && b22.ToString() != "2" ? (Convert.ToDecimal(rr["ExamFee"]) * 2).ToString() : b11.ToString() == "1" && b22.ToString() == "2" ? "0" : (b11.ToString() == "1" && b22.ToString() != "2") ? Convert.ToDecimal(rr["ExamFee"]).ToString() : b11.ToString());
//                        GrandPending += Examrowfe;

//                        #endregion

//                        #region Bus

//                        Int32 count = 0;

//                        string GetBusdetails = operation.ExecuteScalar4Command(string.Format(@"if exists(select * from tblstudentregisterforbus
//                            where acadmic_year={1} and applicant_type='{0}')begin select 2 end else begin select  0 end",
//                            Convert.ToString(rr["code"]), Convert.ToInt32(HttpContext.Current.Session["year"])));

//                        if (Convert.ToInt32(GetBusdetails) == 2)
//                        {
//                            if (dtBus.Rows.Count > 0)
//                            {
//                                Int32 danc = Convert.ToInt32(dtBus.Rows[0]["date"]);
//                                //int asd = Convert.ToInt32(zx - zb - Convert.ToInt32(dtBus.Rows[0]["Dmonth"]) + 1);
//                                Busrowmn = (busm) - Convert.ToInt32(dtBus.Rows[0]["Dmonth"] == "" ? "0" : dtBus.Rows[0]["Dmonth"] == null ? "0" : dtBus.Rows[0]["Dmonth"]);

//                                Busrowfe = Busrowmn * Convert.ToDecimal(dtBus.Rows[0]["busfee"]);
//                                Int32 aa1 = Convert.ToInt32(dtBus.Rows[0]["Dmonth"]) + danc;
//                                if (Convert.ToString(aa1) != "0")
//                                {
//                                    for (Int32 i = Convert.ToInt32(danc); i <= aa1; i++)
//                                    {
//                                        if (i > 12)
//                                            count = i - 12;
//                                        else
//                                            count = i;
//                                    }
//                                    string b = Convert.ToString(operation.GetMonthDan(count.ToString()));
//                                    string c = Convert.ToString(operation.GetMonthDan("5"));
//                                    // string c=  Convert.ToString(operation.GetMonthDan(DropMonth.ToString()));
//                                    if (b == c)
//                                        Busrowty = Convert.ToString(b) + " | " + Busrowmn;
//                                    else
//                                        Busrowty = Convert.ToString(b + "-" + c) + " | " + Busrowmn;
//                                }
//                                GrandPending += Busrowfe;
//                            }
//                        }

//                        #endregion

//                        #region Dance

//                        string GetDancedetails = operation.ExecuteScalar4Command(string.Format(@"if exists(select * from tblstudentregisterfordance
//                            where acadmic_year={1} and applicant_type='{0}')begin select 2 end else begin select  0 end",
//                            Convert.ToString(rr["code"]), Convert.ToInt32(HttpContext.Current.Session["year"])));

//                        if (Convert.ToInt32(GetDancedetails) == 2)
//                        {

//                            if (dtDance.Rows.Count > 0)
//                            {
//                                Dancerowmn = Convert.ToInt32(dtDance.Rows[0]["duration"] == "" ? "0" : dtDance.Rows[0]["duration"] == null ? "0" : dtDance.Rows[0]["duration"]) - Convert.ToInt32(dtDance.Rows[0]["noofmonth"].ToString() == "" ? "0" : dtDance.Rows[0]["noofmonth"].ToString());
//                                string paidmonth = Convert.ToString(dtDance.Rows[0]["noofmonth"].ToString() == "" ? "0" : dtDance.Rows[0]["noofmonth"].ToString());
//                                Int32 danc = Convert.ToInt32(dtDance.Rows[0]["date"]) + Convert.ToInt32(paidmonth);
//                                Int32 danc1 = Convert.ToInt32(dtDance.Rows[0]["duration"]);

//                                Int32 total = Convert.ToInt32(danc) + Convert.ToInt32(danc1) - Convert.ToInt32(paidmonth);
//                                if (Dancerowmn != 0)
//                                {
//                                    if (Convert.ToInt32(danc) > 12)
//                                        danc = Convert.ToInt32(danc) - 12;
//                                    for (Int32 i = danc; i < total; i++)
//                                    {
//                                        if (i > 12)
//                                            a = i - 12;
//                                        else
//                                            a = i;
//                                    }
//                                    string getmonth = Convert.ToString(operation.GetMonthDan(danc.ToString()));
//                                    string getmonth1 = Convert.ToString(operation.GetMonthDan(a.ToString()));
//                                    if (getmonth == getmonth1)
//                                        Dancerowty = Convert.ToString(getmonth) + " | " + Dancerowmn;
//                                    else
//                                        Dancerowty = Convert.ToString(getmonth + "-" + Convert.ToString(getmonth1)) + " | " + Dancerowmn;
//                                    Dancerowfe = Convert.ToDecimal(dtDance.Rows[0]["dancefee"]) * Convert.ToInt32(Dancerowmn == null ? 0 : Dancerowmn);
//                                }
//                                GrandPending += Dancerowfe;
//                            }
//                        }
//                        #endregion

//                        if (Tuitionrowmn <= zx || Computerrowmn < zx || Installrowfe != 0 || Termrowfe != 0 || Term1rowfe != 0)
//                        {
//                            row[1] = rr["Code"]; row[2] = rr["Name"];
//                            row[3] = rr["Roll No"]; row[4] = rr["Std"];
//                            if (Tuitionrowmn <= zx)
//                            {
//                                row[5] = Tuitionrowty;
//                                row[6] = Tuitionrowfe;
//                                row[18] = Tuitionrowmn;
//                                totalindividualpending += Tuitionrowfe;
//                            }
//                            if (Computerrowmn < zx)
//                            {
//                                row[7] = Computerrowty;
//                                row[8] = Computerrowfe;
//                                row[19] = Computerrowmn;
//                                totalindividualpending += Computerrowfe;
//                            }
//                            if (Examrowty != "--")
//                            {
//                                row[10] = Examrowty;
//                                row[11] = Examrowfe;
//                                totalindividualpending += Examrowfe;
//                            }
//                            if (Installrowfe != 0)
//                                row[12] = Installrowfe;
//                            totalindividualpending += Installrowfe;

//                            if (DropMonth >= 6 && DropMonth <= 10)
//                            {
//                                if (Term1rowfe != 0)
//                                {
//                                    row[22] = Term1rowfe;
//                                    totalindividualpending += Termrowfe;
//                                }
//                            }

//                            else
//                            {
//                                if (Termrowfe != 0 || Term1rowfe != 0)
//                                {
//                                    row[22] = Term1rowfe;
//                                    totalindividualpending += Termrowfe;
//                                    row[9] = Termrowfe;
//                                    totalindividualpending += Term1rowfe;
//                                }
//                            }
//                            if (RegBus != 0)
//                            {
//                                if (dtBus.Rows[0]["Dmonth"] != DBNull.Value)
//                                {
//                                    if (Convert.ToInt32(zb + Convert.ToInt32(dtBus.Rows[0]["Dmonth"]) - 1) < zx)
//                                    {
//                                        row[14] = Busrowty;
//                                        row[15] = Busrowfe;
//                                        totalindividualpending += Busrowfe;
//                                    }
//                                }
//                            }
//                            if (RegDance != 0)
//                            {
//                                if (dtDance.Rows[0]["noofmonth"] != DBNull.Value)
//                                {
//                                    if (Convert.ToInt32(zb + Convert.ToInt32(dtDance.Rows[0]["noofmonth"]) - 1) <= zx)
//                                    {
//                                        row[16] = Dancerowty;
//                                        row[17] = Dancerowfe;
//                                        totalindividualpending += Dancerowfe;
//                                    }
//                                }
//                            }
//                            row[13] = GrandPending;
//                            row[23] = totalindividualpending;


//                        }
//                    }
//                    if (Convert.ToDecimal(row[13]) != 0)
//                    {
//                        if (Convert.ToDouble(row[23]) != 0.00)
//                            dtmain.Rows.Add(row);
//                    }

//                }
//                if (DropMonth >= 6 && DropMonth <= 10)
//                {
//                    HttpContext.Current.Session["dt"] = dtmain.DefaultView.ToTable(true, "Code", "Name", "Roll No", "Std", "Tuition", "Tuition Fee", "Computer", "Computer Fee", "Term-I", "Installment", "Exam", "Exam Fee", "Bus", "Bus Fee", "Dance", "Dance Fee", "Total");

//                }
//                else
//                {
//                    HttpContext.Current.Session["dt"] = dtmain.DefaultView.ToTable(true, "Code", "Name", "Roll No", "Std", "Tuition", "Tuition Fee", "Computer", "Computer Fee", "Term-I", "Term-II", "Installment", "Exam", "Exam Fee", "Bus", "Bus Fee", "Dance", "Dance Fee", "Total");

//                }
//                decimal TotalPending = 0, Tuition = 0, Computer = 0, Termii = 0, Installmnt = 0, Exam = 0, Bus = 0, Dance = 0, Termi = 0;
//                foreach (DataRow row in dtmain.Rows)
//                {
//                    BusinessEntities business = new BusinessEntities();

//                    TotalPending = 0;

//                    business.StudentCode = Convert.ToString(row["Code"]);
//                    business.Name = Convert.ToString(row["Name"]);
//                    business.strClass = Convert.ToString(row["Std"]);
//                    business.RollNumber = Convert.ToInt32(row["Roll No"]);
//                    business.SelfMobile = Convert.ToString(row["Self_Moblie_Number"] == DBNull.Value ? "0" : row["Self_Moblie_Number"]);
//                    business.FatherMobile = Convert.ToString(row["Father_Mobile_number"] == DBNull.Value ? "0" : row["Father_Mobile_number"]);
//                    business.MotherMobile = Convert.ToString(row["Mother_Mobile_Number"] == DBNull.Value ? "0" : row["Mother_Mobile_Number"]);
//                    business.uniform = Convert.ToString(row["Tuition"]);
//                    business.TutionFee = Convert.ToDecimal(row["Tuition Fee"]);
//                    TotalPending += Convert.ToDecimal(row["Tuition Fee"]);
//                    Tuition += Convert.ToDecimal(row["Tuition Fee"]);
//                    business.monthfee = Tuition;

//                    if (DropMonth >= 6 && DropMonth <= 10)
//                    {
//                        business.TermFee1 = Convert.ToDecimal(row["Term-I"] == "" ? "0" : row["Term-I"] == DBNull.Value ? "0" : row["Term-I"]);
//                        TotalPending += Convert.ToDecimal(row["Term-I"] == "" ? "0" : row["Term-I"] == DBNull.Value ? "0" : row["Term-I"]);
//                        Termi += Convert.ToDecimal(row["Term-I"] == "" ? "0" : row["Term-I"] == DBNull.Value ? "0" : row["Term-I"]);
//                        business.GrandTermI = Termi;
//                    }
//                    else
//                    {
//                        business.TermFee1 = Convert.ToDecimal(row["Term-I"] == "" ? "0" : row["Term-I"] == DBNull.Value ? "0" : row["Term-I"]);
//                        TotalPending += Convert.ToDecimal(row["Term-I"] == "" ? "0" : row["Term-I"] == DBNull.Value ? "0" : row["Term-I"]);
//                        Termi += Convert.ToDecimal(row["Term-I"] == "" ? "0" : row["Term-I"] == DBNull.Value ? "0" : row["Term-I"]);
//                        business.GrandTermI = Termi;

//                        business.TermFee2 = Convert.ToDecimal(row["Term-II"] == "" ? "0" : row["Term-II"] == DBNull.Value ? "0" : row["Term-II"]);
//                        TotalPending += Convert.ToDecimal(row["Term-II"] == "" ? "0" : row["Term-II"] == DBNull.Value ? "0" : row["Term-II"]);
//                        Termii += Convert.ToDecimal(row["Term-II"] == "" ? "0" : row["Term-II"] == DBNull.Value ? "0" : row["Term-II"]);
//                        business.GrandTermII = Termii;
//                    }


//                    business.InstallmentFee = Convert.ToDecimal(row["Installment"]);
//                    TotalPending += Convert.ToDecimal(row["Installment"]);
//                    Installmnt += Convert.ToDecimal(row["Installment"]);
//                    business.GrandSchoolfund = Installmnt;

//                    business.ExamType = Convert.ToString(row["Exam"] == "" ? "--" : row["Exam"] == DBNull.Value ? "0" : row["Exam"]);

//                    business.ExamFee = Convert.ToDecimal(row["Exam Fee"]);
//                    TotalPending += Convert.ToDecimal(row["Exam Fee"]);
//                    Exam += Convert.ToDecimal(row["Exam Fee"]);
//                    business.Grandsport = Exam;

//                    if (Convert.ToString(row["Computer"]) == "0" || Convert.ToString(row["Computer"]) == "")
//                    {
//                        row["Computer"] = "0.00";
//                    }

//                    business.BookName = Convert.ToString(row["Computer"]);
//                    business.ComputerFee = Convert.ToDecimal(row["Computer Fee"]);
//                    TotalPending += Convert.ToDecimal(row["Computer Fee"]);
//                    Computer += Convert.ToDecimal(row["Computer Fee"]);
//                    business.GrandComputer = Computer;

//                    if (Convert.ToString(row["Dance"]) == "0" || Convert.ToString(row["Dance"]) == "")
//                    {
//                        row["Dance"] = "0.00";
//                    }
//                    business.Source = Convert.ToString(row["Dance"]);
//                    business.DanceFee = Convert.ToDecimal(row["Dance Fee"]);
//                    TotalPending += Convert.ToDecimal(row["Dance Fee"]);
//                    Dance += Convert.ToDecimal(row["Dance Fee"]);
//                    business.GrandDance = Dance;

//                    if (Convert.ToString(row["Bus"]) == "0" || Convert.ToString(row["Bus"]) == "")
//                    {
//                        row["Bus"] = "0.00";
//                    }
//                    business.Destination = Convert.ToString(row["Bus"]);
//                    business.Busfee = Convert.ToDecimal(row["Bus Fee"]);
//                    TotalPending += Convert.ToDecimal(row["Bus Fee"]);
//                    Bus += Convert.ToDecimal(row["Bus Fee"]);
//                    business.GrandBus = Bus;



//                    string str = operation.ExecuteScalar4Command(string.Format(@"select isbounced from tblfeemaster where acadmic_year={0} and 
//applicant_no='{1}' order by created_on desc", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(row["Code"])));
//                    if (str.ToUpper() == "TRUE")
//                    {
//                        business.GrandTotal = TotalPending + 200;
//                    }
//                    else
//                        business.GrandTotal = TotalPending;

//                    ilist.Add(business);

//                }


//            }
//        }
//        catch (Exception es)
//        {
//            throw es;
//        }
//        return ilist;
//    }


    
            [WebMethod]
    public static List<BusinessEntities> dhjsdhfdsfdsfdgdfghsdfsgdfhgfhgfjgffdgdrtdrfgf()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            Int32 y = Convert.ToInt32(HttpContext.Current.Session["year"]);
            Int32 YEARs = y - 1;
            string yearssdsd = string.Format("select distinct acadmicyear from tblcompanymaster where CompanyCode={0} order by acadmicyear asc", YEARs);
            DataTable ACADMIC_YEAR = operation.GetTable4Command(yearssdsd);

            HttpContext.Current.Session["YEAR1"] = ACADMIC_YEAR.Rows[0]["acadmicyear"].ToString();

            for (int i = 0; i < ACADMIC_YEAR.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();
                business.Acadmicyear = Convert.ToString(ACADMIC_YEAR.Rows[i]["acadmicyear"]);
                business.PublishYear = Convert.ToString(HttpContext.Current.Session["YEAR1"]);
                ilist.Add(business);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;


    }

    [WebMethod]
    public static List<BusinessEntities> GetPendingfees(string BatchCode, string ClassID, string Division, string student)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        decimal NewAmount = 0;
        decimal total = 0;
        try
        { 
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();            
            string BatchCodeList = string.Join(",", batchCodes);
            SqlConnection con = new SqlConnection(WebConfigurationManager.ConnectionStrings["SqlCon"].ToString());
            con.Open();
            SqlCommand cmd = new SqlCommand("Arvind_GetStudentPendingFeesNew", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@section", BatchCodeList);
            cmd.Parameters.AddWithValue("@std", ClassID.Trim());
            cmd.Parameters.AddWithValue("@div", Division.Trim());
            cmd.Parameters.AddWithValue("@studentcode", student.Trim());
            cmd.Parameters.AddWithValue("@acadmic_year", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            SqlDataAdapter moi = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            moi.Fill(dt);
            con.Close();
            DataView dvfilter = new DataView(dt);
            DataTable dt1 = dvfilter.ToTable(true, "Student Code", "Student Name", "Contact", "Division", "Class", "Roll No", "Pending Fees");
            HttpContext.Current.Session["motidt"] = dt1;              
            if (dt1.Rows.Count > 0)
            {
                int totalfee = 0;
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    if (Convert.ToInt32(row["Pending Fees"]) != 0.00 && Convert.ToInt32(row["Pending Fees"]) != 0)
                    {
                        bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                        bussiness.Name = Convert.ToString(row["Student Name"]);
                        bussiness.strClass = Convert.ToString(row["Division"]).ToUpper() == "NULL" ? Convert.ToString(row["Class"]) : Convert.ToString(row["Class"]) + "/" + Convert.ToString(row["Division"]).ToUpper();
                        bussiness.StudentCode = Convert.ToString(row["Student Code"]);
                        bussiness.RollNumber = Convert.ToInt32(row["Roll No"]);
                        bussiness.BalanceFee = Convert.ToInt32(row["Pending Fees"]);
                        totalfee+=  Convert.ToInt32(row["Pending Fees"]);
                        bussiness.GrandTotal += totalfee;
                        bussiness.AdditionalFeeTypeStr = Convert.ToString(row["Contact"]);
                        ilist.Add(bussiness);
                        
                       
                    }
                }
            }
        }
        catch (Exception)
        {

        }
        return ilist;
    }


    [WebMethod]
    public static void ViewFile()
    {
        try
        {
            DataTable dt = new System.Data.DataTable();
            // DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            dt = (DataTable)HttpContext.Current.Session["motidt"];

            //DataTable dt = (DataTable)HttpContext.Current.Session["motidt"];
            Reports_ArrearsLastYear st = new Reports_ArrearsLastYear();   //if we need to create method of html on same page then it should be necessary to create page name object....
            st.CastwiseReportHTML(dt, "ArrearsReports", "Arrears Reports", 3);
   

        }
        catch (Exception ex)
        {
            throw;
        }
    }


    public void CastwiseReportHTML(DataTable dt, string FileName, string HearderName, Int32 MinusColumn)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            string date = (string)HttpContext.Current.Session["date"];
            decimal Balance = 0, NewAmount = 0, GrandTotal=0;
            int year = Convert.ToInt32(HttpContext.Current.Session["Year"]);
            Int32 previoieyear = year - 1;
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:10.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            //Sets the table border, cell spacing, border color, font of the text, background, 
            //foreground, font height 

            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white; width:100%;'> <TR style='border:1px solid black;'>");

            // Check not to increase number of records more than 65k according to excel,03 
            if (dt != null)
            {
                Int32 columncount = dt.Columns.Count;
                if (dt.Rows.Count <= 65536)
                {
                    int count = 1;
                    sb.Append("<TD style='border:1px solid black;' colspan='" + columncount + "'>");
                    OperationClass operation = new OperationClass();
                    string CollegeName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");

                    //sb.Append("<div align='center' style='colour:#ffffff; border:1px solid black;'><font size='5px'>" + CollegeName + "</font></div>");
                    //sb.Append("<span style='color:blue;font-size:29pt; font-family:algerian;'><center>The Public School</center></span><br/>");
                    sb.Append("<span style='color:black;font-size:29pt; font-weight:bold;font-family:book antiqua;'><center>" + CollegeName.ToUpper() + "</center></span><br/>");
                    sb.Append("<div align='center' style='color:red;width:100%; color:black; border:1px solid black;'><font size='5px'>" + HearderName.ToUpper() + "</font></div>");



                    sb.Append("</td></TR>");


                    Hashtable htEmpInformaiton = (Hashtable)HttpContext.Current.Session["Batchcode"];
                    if (HttpContext.Current.Session["Batchcode"] != null)
                    {

                        sb.Append("<tr style='border:1px solid black'><td colspan='26'style='border-right:0px;'>");

                        sb.Append("<div align='left' style='width:4  0%;'><font size='3px'><b>" + htEmpInformaiton["Batchcode"].ToString() + "</b><b> Div:" + htEmpInformaiton["Category"].ToString() + "</b> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<b>" + htEmpInformaiton["Gender"].ToString() + "</b></font></div>");
                     }

                    sb.Append("<tr style='border:1px solid black;'><Td style='border:1px solid black;' align='center'><B>Sr No.</B></Td>");
                          //  sb.Append("<Td style='border:1px solid black;'><B>Section</B></Td>");
                  
                    
                    sb.Append("<Td style='border:1px solid black;' align='center'><B>Student Code</B></Td>");
                    sb.Append("<Td style='border:1px solid black;' align='center'><B>Student Name</B></Td>");
                    sb.Append("<Td style='border:1px solid black;' align='center'><B>Contact No.</B></Td>");
                    sb.Append("<Td style='border:1px solid black;' align='center'><B>Standard/Division</B></Td>");
                    sb.Append("<Td style='border:1px solid black;' align='center'><B>Roll No</B></Td>");

                    sb.Append("<Td style='border:1px solid black;' align='center'><B>Total Pending</B></Td>");
                          //  sb.Append("<Td style='border:1px solid black;'><B>Contact No</B></Td></TR>");


                            foreach (DataRow row in dt.Rows)
                            {
                                #region
//                                string discountpercent = "0"; decimal discountamount = 0; decimal totalpaidsd = 0;

//                                string totalpaid = operation.ExecuteScalar4Command(string.Format(@"select
//(select (Fee_Paid - (isnull(uniform_fee,0)) + (isnull(book_fee,0)*ISNULL(noofbookset,0))) from tbladmissionfeemaster where applicant_type='{1}' and acadmic_year={0})
//+
//(select isnull(sum(receipt_amount),0)- isnull(sum(penalty_amount),0)-isnull(sum(latefee),0)+ isnull(sum(discount),0) from tblfeemaster   
//where convert(varchar,applicant_no)={1} and acadmic_year={0} and fee_type in (9,3) and isnull(isbounced,0)=0)",
//                                     previoieyear, Convert.ToInt32(row["student_code"])));

//                                totalpaidsd = Convert.ToDecimal(totalpaid == "" ? "0" : totalpaid);
//                                if (Convert.ToInt32(row["TrustDiscount"]) == 2)
//                                {
//                                    discountamount = (Convert.ToDecimal(row["discount"]) / 100) * Convert.ToDecimal(row["Total"]);
//                                    discountpercent = Convert.ToInt32(row["discount"]).ToString() + "%";
//                                }
//                                else if (Convert.ToInt32(row["TrustDiscount"]) == 1)
//                                    discountamount = Convert.ToDecimal(row["discount"] == "" ? "0.00" : row["discount"]);
//                                else
//                                    discountamount = 0;

//                                decimal finalsds = 0;

//                                if (Convert.ToString(row["isdiscount"]) == "True")
//                                {
//                                    finalsds = Convert.ToDecimal(row["Total"]) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaidsd)) - Convert.ToDecimal(row["Total"]);
//                                }
//                                else
//                                {
//                                    finalsds = Convert.ToDecimal(decimal.Round(Convert.ToDecimal(row["Total"]) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaidsd)), 2, MidpointRounding.AwayFromZero));
//                                }
//                                if (finalsds > 0)
//                                {
//                                    if (Convert.ToString(row["isdiscount"]) == "True")
//                                    {
//                                        Balance = Convert.ToDecimal(row["Total"]) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaidsd)) - Convert.ToDecimal(row["Total"]);
//                                        NewAmount += Convert.ToDecimal(row["Total"]) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaidsd)) - Convert.ToDecimal(row["Total"]);
//                                        GrandTotal = NewAmount;
//                                        //bussiness.BalanceFee = Convert.ToDecimal(row["Total"]) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaidsd)) - Convert.ToDecimal(row["Total"]);
//                                    }
//                                    else
//                                    {
//                                        Balance = Convert.ToDecimal(decimal.Round(Convert.ToDecimal(row["Total"]) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaidsd)), 2, MidpointRounding.AwayFromZero));
//                                        NewAmount += Convert.ToDecimal(decimal.Round(Convert.ToDecimal(row["Total"]) - (Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaidsd)), 2, MidpointRounding.AwayFromZero));
//                                        GrandTotal = NewAmount;
//                                        //bussiness.BalanceFee = Convert.ToDecimal(row["Total"]) - Convert.ToDecimal(Convert.ToDecimal(discountamount) + Convert.ToDecimal(totalpaidsd));
//                                    }
                                #endregion
                                if (Convert.ToInt32(row["Pending Fees"]) != 0.00 && Convert.ToInt32(row["Pending Fees"]) != 0)
                                {
                                    sb.Append("<TR style='border:1px solid black;'>");
                                    // for (int i = 0; i <= columncount - 1; i++)
                                    // {

                                    sb.Append("<Td style='border:1px solid black;' align='center'>");
                                    sb.Append(count);
                                    sb.Append("</Td>");
                                                                   
                                    sb.Append("<Td style='border:1px solid black;'>");
                                    string Studnetcode = Convert.ToString(row["Student Code"]);
                                    sb.Append(Studnetcode);
                                    sb.Append("</Td>");

                                    sb.Append("<Td style='border:1px solid black;'>");
                                    string Name = Convert.ToString(row["Student Name"]);
                                    sb.Append(Name);
                                    sb.Append("</Td>");
                                    sb.Append("<Td style='border:1px solid black;'>");
                                    string no = Convert.ToString(row["Contact"]);
                                    sb.Append(no);
                                    sb.Append("</Td>");

                                    sb.Append("<Td style='border:1px solid black;'>");
                                    string Division = Convert.ToString(row["Division"]).ToUpper() == "NULL" ? Convert.ToString(row["Class"]) : Convert.ToString(row["Class"]) + "/" + Convert.ToString(row["Division"]).ToUpper();
                                    sb.Append(Division);
                                    sb.Append("</Td>");

                                    sb.Append("<Td style='border:1px solid black;' align='center'>");
                                    Int32 RollNumber = Convert.ToInt32(row["Roll No"]);
                                    sb.Append(RollNumber);
                                    sb.Append("</Td>");


                                    sb.Append("<Td style='border:1px solid black;' align='right'>");
                                     Int32 PendingFees = Convert.ToInt32(row["Pending Fees"]);
                                    sb.Append(PendingFees);
                                    sb.Append("</Td>");



                                   //string contact= Convert.ToString(row["contact"]);

                                   //sb.Append("<Td style='border:1px solid black;'>");
                                   //sb.Append(contact);
                                   //sb.Append("</Td>");
                                   // // }
                                   // sb.Append("</TR>");
                                    GrandTotal += PendingFees;
                                    count += 1;

                                }
                            }
                   
                }
                sb.Append("<TR>");
                sb.Append("<Td align='right' colspan='6'><b>Total</b></Td>");
                sb.Append("<Td align='right'><b>" + GrandTotal + "</b></Td>");
               
                sb.Append("</TR>");

                sb.Append("</Table>");
                sb.Append("</font>");
            }

            sb.Append("<font style='font-size:10.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            //Sets the table border, cell spacing, border color, font of the text, background, 
            //foreground, font height 


            sb.Append("</font>");


            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls");
            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html");
            if (ff.Exists)
                ff.Delete();
            if (ff1.Exists)
                ff1.Delete();

            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
            StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
            sw.WriteLine(sb);
            sw.Close();

            sw1.WriteLine(sb);
            sw1.Close();
            sb = null;


        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    }
