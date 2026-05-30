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
using System.Web.Services;
using System.Collections.Generic;
using System.IO;
using System;
using System.Collections;
using System.Collections.Generic;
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
using System.Web.Services;
using System.Text;
using System.IO;

public partial class Reports_ContactNoPendingReport : System.Web.UI.Page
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


        if (Request.QueryString["Name"] == "Contact No Pending Report")
            normalexcelfileSummaryReport("ContactNoPendingReport", "Contact No Pending Report");




    }


    private void normalexcelfileSummaryReport(string FileName, string HearderName)
    {
        try
        {
            // DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            DataTable dt = (DataTable)HttpContext.Current.Session["ContactDetails12"];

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
                context.Response.Write("<div align='center'  style='width:100%;font-weight:bold;  font-family:algerian;'><font size='14.0pt'>" + SchoolName.ToUpper() + "</font></div>");
                //  context.Response.Write("<div align='center'  style='width:100%;font-weight:bold'><font size='12.0pt'>" + Convert.ToString(Request.QueryString["Heading"]) + " for " + Convert.ToString(dt.Rows[0]["Standard"]) + " - " + DateTime.Today.ToString("dd/MM/yyyy") + "</font></div>");
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
                if (dt.Rows.Count <= 65536)
                {
                    int ColumnNo = dt.Columns.Count;

                    context.Response.Write("<td><b>Sr.No</b></td>");
                    context.Response.Write("<td><b>Student Name</b></td>");
                    context.Response.Write("<td><b>Standard/Div</b></td>");
                    context.Response.Write("<td><b>Roll No.</b></td>");

                    context.Response.Write("<td><b>Mother Mobile</b></td>");
                    context.Response.Write("<td><b>Student Mobile</b></td>");
                    context.Response.Write("<td><b>Father Mobile</b></td>");
                    context.Response.Write("<td><b>Student Address</b></td>");


                    context.Response.Write("</TR>");

                    int count = 1;
                    //foreach (DataRow row in dt.Rows)


                    DataView dvfilter = new DataView(dt);
                    dt = dvfilter.ToTable(true, "Student Name", "std", "Roll NO", "Father Mobile", "Mother Mobile",  "Res_Address");


                    for (int j = 0; j < dt.Rows.Count; j++)
                    {
                        context.Response.Write("<TR>");
                        context.Response.Write("<Td> " + count + "</td>");

                        context.Response.Write("<td style='text-align:left;width:5%;' class='righttopborder'>" + dt.Rows[j]["Student Name"].ToString() + "</td>");
                        context.Response.Write("<td style='text-align:center;width:10%;' class='righttopborder'>" + dt.Rows[j]["std"].ToString() + "</td>");
                        context.Response.Write("<td style='text-align:center;width:5%;' class='righttopborder'>" + dt.Rows[j]["Roll NO"].ToString() + "</td>");
                        context.Response.Write("<td style='text-align:left;width:20%;' class='righttopborder'>" + dt.Rows[j]["Father Mobile"].ToString() + "</td>");
                        context.Response.Write("<td style='text-align:right;width:10%;' class='righttopborder'>" + dt.Rows[j]["Mother Mobile"].ToString() + "</td>");
                        context.Response.Write("<td style='text-align:right;width:10%;' class='righttopborder'>" + dt.Rows[j]["Father Mobile"].ToString() + "</td>");
                        context.Response.Write("<td style='text-align:right;width:10%;' class='righttopborder'>" + dt.Rows[j]["Res_Address"].ToString() + "</td>");
                    //    context.Response.Write("<td style='text-align:right;width:10%;' class='righttopborder'>" + dt.Rows[j]["Student EmailID"].ToString() + "</td>");


                        context.Response.Write("</TR>");
                        count++;
                    }
                }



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



    public void createhtmlFeecol(DataTable dt, string FileName, string HearderName, Int32 MinusColumn)
    {
        try
        {
            string date = (string)HttpContext.Current.Session["date"];
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<div style='width:100%'>");
            Int32 columncount = dt.Columns.Count - MinusColumn;
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; margin:0px auto; width:80%; font-family:Calibri; background:white;'> <TR>");
            decimal TotalPaid = 0, amount = 0, Tuition = 0, Term = 0, Cheque = 0, Cash = 0, Totalpaid = 0, TotalFee = 0;
            if (dt.Rows.Count <= 65536)
            {
                Int32 count = 1;
                int m = 28;
                int ma = 1;
                sb.Append("<TD colspan='" + dt.Columns.Count + "'>");
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                sb.Append("<div align='center' style='width:100%; font-family:algerian;'><font size='4px'>" + SchoolName + "</font></div>");
                //-=-sb.Append("<div align='center' style='width:900px;'><font size='3px'><b>" + HearderName + "-" + date + "</b></font></div>");
                sb.Append("<div align='center' style='width:100%;font-weight:bold;font-size:11pt; font-family:calibri;'>" + HearderName + ":-" + DateTime.Today.ToString("dd/MM/yyyy") + "</div>");
                //sb.Append("<div align='center' style='width:900px;'><font size='4px'>" + date + "</font></div>");
                sb.Append("</td></TR><TR>");

                sb.Append("<Td align='center'><B>Sr.No</B></Td>");

                sb.Append("<Td align='center'><B>Student Name</B></Td>");
                sb.Append("<Td align='center'><B>Standard/Div</B></Td>");
                sb.Append("<Td align='center'><B>Roll No</B></Td>");

               
                sb.Append("<Td align='center'><B>Mother Mobile</B></Td>");
                sb.Append("<Td align='center'><B>Student Mobile</B></Td>");
                sb.Append("<Td align='center'><B>Father Mobile</B></Td>");
                sb.Append("<Td align='center'><B>Student Address</B></Td>");
                sb.Append("</TR>");


                DataView dvfilter = new DataView(dt);
                dt = dvfilter.ToTable(true, "Student Name", "std", "Roll NO", "Father Mobile", "Mother Mobile",  "Res_Address");
               

                foreach (DataRow row in dt.Rows)
                {
                    sb.Append("<TR>");

                    sb.Append("<Td align='left'><b>" + count + "</b>");
                    sb.Append("<Td align='left'><b>" + row["Student Name"] + "</b>");
                    sb.Append("<Td align='left'><b>" + row["std"] + "</b>");
                    sb.Append("<Td align='center'><b>" + row["Roll NO"] + "</b>");
                    sb.Append("<Td align='center'><b>" + row["Father Mobile"] + "</b>");

                    sb.Append("<Td align='center'><b>" + row["Mother Mobile"] + "</b>");
                    sb.Append("<Td align='left'><b>" + row["Father Mobile"] + "</b>");
                    sb.Append("<Td align='right'><b>" + row["Res_Address"] + "</b>");
                



                    sb.Append("</TR>");
                    count++;
                }

                //sb.Append("<TR>");
                //sb.Append("<Td align='center' colspan='7'><b>Total</b></Td>");
                ////sb.Append("<Td align='right'><b>" + count + "</b></Td>");
                //sb.Append("<Td align='right'><b>" + TotalFee + "</b></Td>");
                //sb.Append("<Td align='right'></Td>");

                //sb.Append("</TR>");
                //sb.Append("</TR>");
                sb.Append("</Table>");

            }

            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls");
            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html");
            if (ff.Exists)
                ff.Delete();
            if (ff1.Exists)
                ff1.Delete();

            //StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls", false);
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
            StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
            sw.WriteLine(sb);
            sw.Close();

            sw1.WriteLine(sb);
            sw1.Close();
            sb = null;
        }
        catch (Exception m)
        {

        }
    }


    [WebMethod]
    public static void ViewFile()
    {
        try
        {
            OperationClass operation = new OperationClass();
            Reports_ContactNoPendingReport busreport = new Reports_ContactNoPendingReport();
            DataTable dtadmission = (DataTable)HttpContext.Current.Session["ContactDetails12"];
            //-= operation.createhtmlFeecol(dtadmission, "FeeCollectionRegister", "Fee Collection Register", 0);
            busreport.createhtmlFeecol(dtadmission, "ContactNoPendingReportnew", "Contact No Pending Report", 0);
        }
        catch (Exception)
        {
            throw;
        }

    }


    [WebMethod]
    public static List<string> GetStudentCodeAutocomplete(string name)
   {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = "";
            selectstatment = string.Format(@"select Student_Code,a.SurName,a.Name,a.Father_Name,a.Gr_Number,b.roll_number,b.batch_code,
Self_Moblie_Number,Father_Mobile_number,Mother_Mobile_Number from tblstudentmaster a ,tbladmissionfeemaster b
where (CONVERT(varchar,Student_Code)='{0}')  and Applicant_type=CONVERT(varchar,Student_Code) and b.acadmic_year={1} order by Student_Code", name.ToLower(), Convert.ToInt32(HttpContext.Current.Session["Year"]));


            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {

                    ilist.Add(Convert.ToString(rows["SurName"]).ToUpper() + "|" +
                        Convert.ToString(rows["Name"]).ToUpper() + "|" +
                        Convert.ToString(rows["Father_Name"]).ToUpper() + "|" +
                        Convert.ToString(rows["Roll_number"]).ToUpper() + "|" +
                        Convert.ToString(rows["Student_Code"]) + "|" +
                        Convert.ToString(rows["Batch_Code"]));

                }
            }


        }
        catch (Exception ex)
        {

        }


        return ilist;
    }

    [WebMethod]
    public static List<string> GetStudents(string batchcode, string studentcode, string batchid, string studentm, string fatherm, string motherm, string studentemail, string standard, string division)
    {

        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();

        try
        {
            string studentmobsql = "", fathermobsql = "", mothermobsql = "", studentemailsql = "", condition = "", condition1 = "", orderclause = "", selectstatment = "";

            if (batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select" && batchcode.ToUpper() != "YYY")
                condition = condition + " and b.batch_code in (select batch_code from tblbatchmaster where batchcode like '" + batchcode.ToLower().Trim() + "%'  and acadmic_year=" + HttpContext.Current.Session["Year"] + ")";
            if (studentcode.ToLower() != "yyy" && studentcode.ToUpper() != "YYY")
                condition1 = " and a.student_code='" + studentcode + "'";
            if (division != "" && division.ToLower() != "select" && division.ToUpper() != "YYY")
                condition += "and b.division= '" +division +"'";
            if (studentm == "1")
                studentmobsql = "(a.Self_Moblie_Number is null or len(a.Self_Moblie_Number) < 5)";
            if (standard != "null" && standard.ToLower() != "select" && standard != "0" && standard.ToUpper() != "YYY")
                condition += " and b.class_name='" + standard +"'";

            if (fatherm == "1")
            {
                if (studentmobsql == "")
                    fathermobsql = "  a.Father_Mobile_number is null or len(a.Father_Mobile_number) < 5";
                else
                    fathermobsql = " (a.Father_Mobile_number is null or len(a.Father_Mobile_number) < 5)";
            }
            else
            {
                if (studentmobsql == "")
                    fathermobsql = "  a.Father_Mobile_number is null or len(a.Father_Mobile_number) < 5";
                else
                    fathermobsql = " (a.Father_Mobile_number is null or len(a.Father_Mobile_number) < 5)";
            }

            if (motherm == "1")
            {
                if (studentmobsql == "" || fathermobsql == "")
                    mothermobsql = "a.Mother_Mobile_Number is null or len(a.Mother_Mobile_Number) < 5";
                else
                    mothermobsql = "(a.Mother_Mobile_Number is null or len(a.Mother_Mobile_Number) < 5)";
            }
            else
            {
                if (studentmobsql == "" || fathermobsql == "")
                    mothermobsql = "a.Mother_Mobile_Number is null or len(a.Mother_Mobile_Number) < 5";
                else
                    mothermobsql = "(a.Mother_Mobile_Number is null or len(a.Mother_Mobile_Number) < 5)";
            }
            if (studentemail == "1")
            {
                if (studentmobsql == "" || fathermobsql == "" || mothermobsql == "")
                    studentemailsql = " a.Father_Email_Address is null or len(a.Father_Email_Address) < 5";
                else
                    studentemailsql = " and (a.Father_Email_Address is null or len(a.Father_Email_Address) < 5)";
            }
            else 
            {
                if (studentmobsql == "" || fathermobsql == "" || mothermobsql == "")
                    studentemailsql = " a.Father_Email_Address is null or len(a.Father_Email_Address) < 5";
                else
                    studentemailsql = " and (a.Father_Email_Address is null or len(a.Father_Email_Address) < 5)";
            }
            //            selectstatment = string.Format(@"select row_number()over(order by Student_Code) as sr, Student_Code,UPPER(ISNULL(a.SurName,'')+' '+ISNULL(a.name,'')+' '+ISNULL(a.Father_Name,'')) as name,
            //roman_keyword+'/'+b.Division 'std',b.Roll_Number,c.BatchCode,c.Batch_for,b.class_name,replace(a.Self_Moblie_Number,0,'') as Self_Moblie_Number,replace(a.Father_Mobile_number,0,'') as Father_Mobile_number,
            //replace(a.Mother_Mobile_Number,0,'') as Mother_Mobile_Number,replace(a.Res_Address,'NULL','') as Res_Address
            //from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c,tblclassmaster d
            //where CONVERT(varchar,Student_Code)=b.Applicant_type and b.Acadmic_Year=c.Acadmic_Year 
            //and b.Class_name=d.Class_Name and b.Acadmic_Year=d.Acadmic_year and isnull(b.iscancelled,0)=0 and b.Class_Name=c.Batch_for 
            //and b.Batch_Code=c.BatchCode {6} and b.acadmic_year={1} and ({2}{3}{4}{5}) {7} {8} and Res_Address =''
            //order by b.Batch_Code,b.class_name,b.Division,Roll_Number", 
            //          studentcode,Convert.ToInt32(HttpContext.Current.Session["Year"]),studentmobsql, fathermobsql, mothermobsql, 
            //          studentemailsql, condition, condition1, orderclause);

            List<BusinessEntities> sectionBatchListfsdf = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodessfsf = sectionBatchListfsdf.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeListsdd = "'" + string.Join("','", batchCodessfsf) + "'";
            selectstatment = string.Format(@" select distinct  '' as'sr',Student_Code,UPPER(ISNULL(a.name,'')+' '+ISNULL(a.father_name,'')+' '+ISNULL(a.SurName,'')) as name,
            roman_keyword+'-'+b.Division 'std',b.Roll_Number,c.BatchCode,c.Batch_for,b.class_name,replace(a.Self_Moblie_Number,0,'') as Self_Moblie_Number,Father_Mobile_number,
            replace(a.Mother_Mobile_Number,0,'') as Mother_Mobile_Number,replace(a.Res_Address,'NULL','') as Res_Address
            from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c,tblclassmaster d
            where CONVERT(varchar,Student_Code)=b.Applicant_type and b.Acadmic_Year=c.Acadmic_Year 
            and b.Class_name=d.Class_Name and b.Acadmic_Year=d.Acadmic_year and isnull(b.iscancelled,0)=0 and b.Class_Name=c.Batch_for 
            and b.Batch_Code=c.BatchCode {6} and b.acadmic_year={1} and b.batch_code in ({9}) and ({2}  {3}and {4} and {5}) {7} {8} and Res_Address =''",
          studentcode, Convert.ToInt32(HttpContext.Current.Session["Year"]), studentmobsql, fathermobsql, mothermobsql,
          studentemailsql, condition, condition1, orderclause,BatchCodeListsdd);


//            selectstatment = string.Format(@" select distinct Student_Code,UPPER(ISNULL(a.SurName,'')+' '+ISNULL(a.name,'')+' '+ISNULL(a.Father_Name,'')) as name,
//roman_keyword+'/'+b.Division 'std',b.Roll_Number,c.BatchCode,c.Batch_for,b.class_name,replace(a.Self_Moblie_Number,0,'') as Self_Moblie_Number,as Father_Mobile_number,
//replace(a.Mother_Mobile_Number,0,'') as Mother_Mobile_Number,replace(a.Res_Address,'NULL','') as Res_Address
//from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c,tblclassmaster d
//where CONVERT(varchar,Student_Code)=b.Applicant_type and b.Acadmic_Year=c.Acadmic_Year 
//and b.Class_name=d.Class_Name and b.Acadmic_Year=d.Acadmic_year and isnull(b.iscancelled,0)=0 and b.Class_Name=c.Batch_for 
//and b.Batch_Code=c.BatchCode {6} and b.acadmic_year={1} and ({2}  {3}and {4} and {5}) {7} {8} and Res_Address =''",
//          studentcode, Convert.ToInt32(HttpContext.Current.Session["Year"]), studentmobsql, fathermobsql, mothermobsql,
//          studentemailsql, condition, condition1, orderclause);

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                HttpContext.Current.Session["ContactDetails12"] = dt;
                foreach (DataRow rows in dt.Rows)
                {
                    ilist.Add(Convert.ToString(rows["BatchCode"]).ToUpper() + "|" + Convert.ToString(rows["Name"]).ToUpper()
                       + "|" + Convert.ToString(rows["Student_Code"]).ToUpper() + "|" + Convert.ToString(rows["std"]).ToUpper()
                       + "|" +  Convert.ToString(rows["Roll_Number"])  + "|" + Convert.ToString(rows["Self_Moblie_Number"])
                       + "|" + Convert.ToString(rows["Father_Mobile_number"]) + "|" +
                       Convert.ToString(rows["Mother_Mobile_Number"]).ToUpper() + "|" + (Convert.ToString(rows["Res_Address"]) == "NULL" ? "" : Convert.ToString(rows["Res_Address"]) == null ? "" : Convert.ToString(rows["Res_Address"]) == "0" ? "" : Convert.ToString(rows["Res_Address"]).Trim().ToLower()));
                }
                DataTable dispalaytable = dt;
                //chnage column name
                dispalaytable.Columns["sr"].ColumnName = "Sr.";
                dispalaytable.Columns["Student_Code"].ColumnName = "StudentCode";
                dispalaytable.Columns["Roll_Number"].ColumnName = "Roll NO";
                dispalaytable.Columns["name"].ColumnName = "Student Name";
                dispalaytable.Columns["Self_Moblie_Number"].ColumnName = "Student Mobile";
                dispalaytable.Columns["Father_Mobile_number"].ColumnName = "Father Mobile";
                dispalaytable.Columns["Mother_Mobile_Number"].ColumnName = "Mother Mobile";
               // dispalaytable.Columns["Father_Email_Address"].ColumnName = "Student EmailID";
                //condition

                dispalaytable.Columns.Add("ChkCounter");
                for (int i = 0; i < dispalaytable.Rows.Count; i++)
                    dispalaytable.Rows[i]["ChkCounter"] = 0;
                dispalaytable.Columns.Remove("BatchCode");
                dispalaytable.Columns.Remove("Batch_For");
                if (studentm == "0")
                    dispalaytable.Columns.Remove("Student Mobile");
                if (fatherm == "0")
                    dispalaytable.Columns.Remove("Father Mobile");
                if (motherm == "0")
                    dispalaytable.Columns.Remove("Mother Mobile");
                //if (studentemail == "0")
                //    dispalaytable.Columns.Remove("Student EmailID");

              
            }
        }
        catch (Exception ex)
        {

        }
        return ilist;
    }

    protected void ExportToWord(object sender, EventArgs e)
    {
       
        DataTable dt = (DataTable)HttpContext.Current.Session["ContactDetails1"];

        for (int j = 0; j < dt.Rows.Count; j++)
        {
            dt.Rows[j]["sr."] = (j + 1);
        }
        int ChkCounter = 0;
        string batchcode = "";
        if (Convert.ToString(dt.Rows[0]["ChkCounter"]) == "1")
        {
            batchcode = Convert.ToString(dt.Rows[0]["BatchCode"]);
            dt.Columns.Remove("BatchCode");
            ChkCounter = 1;
        }
        dt.Columns.Remove("ChkCounter");

        //Create a dummy GridView
        try
        {
            GridView GridView1 = new GridView();
            GridView1.AllowPaging = false;
            GridView1.DataSource = dt;
            GridView1.CellPadding = 5;
            GridView1.DataBind();

            // GridView1.CaptionAlign = "TOP";
            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment;filename=ContactNo_" + System.DateTime.Now + ".doc");
            Response.Charset = "";
            Response.ContentType = "application/vnd.ms-word ";
            StringWriter sw = new StringWriter();

            OperationClass operation = new OperationClass();
            string trustname = operation.ExecuteScalar4Command("select upper(trust) from tblorgmaster ");
            string CollegeName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            string address = operation.ExecuteScalar4Command("select upper(address) from tblcompanymaster where Isselected=1");
     
            sw.WriteLine("<Table border='0' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");
            sw.WriteLine("<tr>");

            sw.WriteLine("<Td align='center'><font style='font-size:10.0pt; font-family:algerian;'>" + trustname + "</font><br/><font style='color:blue;font-size:12.0pt; font-family:Cooper Black;'>" + CollegeName + "</font></td>");
            sw.WriteLine("<Tr><Td align='center' style='color:blue;'>" + address + "</Td></Tr>");
            sw.WriteLine("</Td></Tr></TABLE>");
            sw.WriteLine("<table width='100%'><tr>");
            if (ChkCounter == 1)
                sw.WriteLine("<td  align='center'>Batch Code : " + batchcode + "</td>");

            sw.WriteLine("<td align='center'>Date : " + System.DateTime.Now.Date.ToString("dd/MM/yyyy") + "</td></tr></table>");

            HtmlTextWriter hw = new HtmlTextWriter(sw);
            //   Response.Output.WriteLine("<p style='color:red;'>suhas</p>");
            GridView1.RenderControl(hw);

            Response.Output.Write(sw.ToString());
            Response.Flush();
            Response.End();
        }
        catch (Exception ex)
        {

        }
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        ExportToWord(sender, e);
    }

    [WebMethod]
    public static string addTOSession(string data)
    {
        string returnStr = "a";
        try
        {

            string data1 = data.Replace(" ", ",");
            // data1 = data1.Replace(",,", ",");
            //string[] array=data.Split();
            if (data1.Trim() == "")
            {
                returnStr = "100";
            }
            else
                HttpContext.Current.Session["phonedata"] = data1;
        }
        catch (Exception ex)
        { }
        return returnStr;
    }

    [WebMethod]
    public static string addTOSessionMobile(string data)
    {
        string returnStr = "a";
        try
        {

            string data1 = data.Replace(" ", ",");
            // data1 = data1.Replace(",,", ",");
            //string[] array=data.Split();
            if (data1.Trim() == "")
            {
                returnStr = "100";
            }
            else
                HttpContext.Current.Session["phonedata"] = data1;
        }
        catch (Exception ex)
        { }
        return returnStr;
    }
}
