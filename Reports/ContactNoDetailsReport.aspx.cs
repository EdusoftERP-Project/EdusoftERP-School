using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Linq;

public partial class Reports_ContactNoDetailsReport : System.Web.UI.Page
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

        if (Request.QueryString["Name"] == "Contact No Details Report")
            normalexcelfileSummaryReport("ContactNoDetailsReport", "Contact No Details Report");


    }



    private void normalexcelfileSummaryReport( string FileName, string HearderName)
    {
        try
        {
            // DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            DataTable dt = (DataTable)HttpContext.Current.Session["ContactDetails"];
            //dt.Columns.Remove("Sr.");
            //dt.Columns.Remove("Student Code");         
            //dt.Columns.Remove("ChkCounter");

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
                    int count = 1;
                    int ColumnNo = dt.Columns.Count;
                    context.Response.Write("<td><b>Sr.No</b></td>");
                    for (int i = 0; i < ColumnNo; i++)
                    {
                        context.Response.Write("<Td>");
                        context.Response.Write("<B>");
                        context.Response.Write(dt.Columns[i].ColumnName.ToUpper());
                        context.Response.Write("</B>");
                        context.Response.Write("</Td>");
                    }
                    foreach (DataRow row in dt.Rows)
                    {
                        context.Response.Write("<TR>");
                        context.Response.Write("<Td> " + count + "</td>");
                        for (int i = 0; i < ColumnNo; i++)
                        {
                            context.Response.Write("<Td>");
                            context.Response.Write(row[i].ToString());
                            context.Response.Write("</Td>");
                        }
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
where (CONVERT(varchar,Student_Code)='{0}')  and Applicant_type=CONVERT(varchar,Student_Code) and b.acadmic_year={1} order by b.roll_number", name.ToLower(), Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    ilist.Add(Convert.ToString(rows["SurName"]).ToUpper() + "|" + Convert.ToString(rows["Name"]).ToUpper() + "|" + Convert.ToString(rows["Father_Name"]).ToUpper() + "|" + Convert.ToString(rows["Roll_number"]).ToUpper() + "|" + Convert.ToString(rows["Student_Code"]) + "|" + Convert.ToString(rows["Batch_Code"]));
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
            string BatchCode;
            string selectstatment = ""; DataTable dta = new DataTable();
            string condition = "", condition1 = "";
            string orderclause = "";

            
            if (batchcode != "YYY" && batchcode.ToLower() != "select" && batchcode.ToUpper() != "YYY")
                {
                    condition = condition + " and b.batch_code in (select distinct batch_code from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + HttpContext.Current.Session["Year"] + ")";
                }
                if (batchcode.Length == 2 || batchcode.Length == 1 || batchcode.ToUpper() != "YYY")
                {
                    condition = condition + " and b.batch_code in (select distinct batch_code from tblbatchmaster where batchcode like '" + batchcode.ToLower().Trim() + "%'  and acadmic_year=" + HttpContext.Current.Session["Year"] + ")";
                }
                if (batchcode != "YYY" && batchcode.Length == 3 || batchcode.ToUpper() != "YYY")
                {
                    condition = condition + " and b.batch_code in (select distinct batch_code from tblbatchmaster where batchcode like '" + batchcode.ToLower().Trim() + "%'  and acadmic_year=" + HttpContext.Current.Session["Year"] + ")";
                }
                if (standard != "0" && standard != "Select" && standard != "null" && standard != null && standard.ToUpper() != "YYY" && standard.ToLower() != "select")
                {
                    condition = condition + " and b.class_name='" + standard + "'";
                }
                if (division != "0" && division != "Select" && division != "null" && division != null && division != "" && division.ToUpper() != "YYY" && division.ToLower() != "select")
                {
                    condition += "and b.division='" + division + "'";
                }

           
            if (studentcode != "YYY")
            {
                condition1 = " and a.student_code='" + studentcode + "'";
            }
            List<BusinessEntities> sectionBatchListfsdf = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodessfsf = sectionBatchListfsdf.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeListsdd = "'" + string.Join("','", batchCodessfsf) + "'";

            selectstatment = string.Format(@"select row_number()over(order by Student_Code) as sr,Student_Code as 'Student Code',UPPER(ISNULL(a.name,'')+' '+ISNULL(a.father_name,'')+' '+ISNULL(a.SurName,'')) as 'Student Name',
roman_keyword +'-'+ upper(b.Division) 'Standard',b.Roll_Number,c.BatchCode,c.Batch_For,b.GR_Number,
a.Father_Mobile_number,a.Mother_Mobile_Number,a.Self_Moblie_Number,replace(a.Res_Address,'NULL','') as Res_Address
from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c,tblclassmaster k
where CONVERT(varchar,Student_Code)=b.Applicant_type and b.Acadmic_Year=c.Acadmic_Year and isnull(b.iscancelled,0)!=1 and b.Class_Name=c.Batch_for and 
b.Acadmic_Year=k.Acadmic_year and b.Class_Name=k.Class_Name and b.Division=k.Division and b.Batch_Code=c.BatchCode 
and b.batch_code in ({5})
and b.acadmic_year={1} {2} {3} {4} 
order by seqence_no,b.batch_code,b.class_name,b.Division,b.Roll_Number asc",
                                        studentcode, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, condition1, orderclause, BatchCodeListsdd);

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    ilist.Add(Convert.ToString(rows["BatchCode"]).ToUpper() + "|" + Convert.ToString(rows["Student Name"]).ToUpper()
                       + "|" + Convert.ToString(rows["Student Code"]).ToUpper() + "|" + Convert.ToString(rows["Standard"]).ToUpper()
                       + "|" + Convert.ToString(rows["Roll_Number"])
                       + "|" + Convert.ToString(rows["GR_Number"])
                       + "|" + Convert.ToString(rows["Self_Moblie_Number"]) + "|" + Convert.ToString(rows["Father_Mobile_number"])
                       + "|" + Convert.ToString(rows["Mother_Mobile_Number"]) + "|" +
                       (Convert.ToString(rows["Res_Address"]) == "NULL" ? "" : Convert.ToString(rows["Res_Address"]) == null ? "" : Convert.ToString(rows["Res_Address"]) == "0" ? "" : Convert.ToString(rows["Res_Address"]).Trim().ToLower()));
                }
                DataTable dispalaytable = dt;
                //chnage column name
                dispalaytable.Columns["sr"].ColumnName = "Sr.";
                dispalaytable.Columns["Student Code"].ColumnName = "Student Code";         
                dispalaytable.Columns["Student Name"].ColumnName = "Student Name";
                dispalaytable.Columns["Standard"].ColumnName = "Standard / Div"; 
                dispalaytable.Columns["Roll_Number"].ColumnName = "Roll NO";
                dispalaytable.Columns["GR_Number"].ColumnName = "Gr No";
                dispalaytable.Columns["Self_Moblie_Number"].ColumnName = "Student Mobile";
                dispalaytable.Columns["Father_Mobile_number"].ColumnName = "Father Mobile";
                dispalaytable.Columns["Mother_Mobile_Number"].ColumnName = "Mother Mobile";
                dispalaytable.Columns["Res_Address"].ColumnName = "Student Address";
               
                //condition
                //  dispalaytable.Columns.Remove("BatchCode");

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
                if (studentemail == "0")
                    dispalaytable.Columns.Remove("Student Address");             
                HttpContext.Current.Session["ContactDetails"] = dispalaytable;
            }
        }
        catch (Exception ex)
        {

        }
        return ilist;
    }

    protected void ExportToWord(object sender, EventArgs e)
    {
        DataTable dt = (DataTable)HttpContext.Current.Session["ContactDetails"];

        for (int j = 0; j < dt.Rows.Count; j++)
        {
            dt.Rows[j]["sr."] = (j + 1);
        }
        int ChkCounter = 0;
        string batchcode = "";
        //if (Convert.ToString(dt.Rows[0]["ChkCounter"]) == "1")
        //{
        //    batchcode = Convert.ToString(dt.Rows[0]["BatchCode"]);
        //    dt.Columns.Remove("BatchCode");
        //    ChkCounter = 1;
        //}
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
            Response.AddHeader("content-disposition",
                "attachment;filename=ContactNo_" + System.DateTime.Now + ".doc");
            Response.Charset = "";
            Response.ContentType = "application/vnd.ms-word ";
            StringWriter sw = new StringWriter();

            OperationClass operation = new OperationClass();
            string trustname = operation.ExecuteScalar4Command("select upper(trust) from tblorgmaster ");
            string CollegeName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            string address = operation.ExecuteScalar4Command("select upper(address) from tblcompanymaster where Isselected=1");

            sw.WriteLine("<Table border='0' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");
            sw.WriteLine("<tr>");
            //sw.WriteLine("<Tr><Td align='right' style='margin-top:0px;' rowspan='3'>");
            //   sw.WriteLine("<img style='width:85px;margin-top:0px;height:95px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/logo.gif")) + "\"/></td>");
            sw.WriteLine("<Td align='center'><font style='color:blue;font-size:10.0pt; font-family:algerian;'>" + trustname + "</font><br/><font style='color:blue;font-size:12.0pt; font-family:Cooper Black;'>" + CollegeName + "</font></td>");
            sw.WriteLine("<Tr><Td align='center' style='color:red;'>" + address + "</Td></Tr>");
            sw.WriteLine("</Td></Tr></TABLE>");
            sw.WriteLine("<table width='100%'><tr>");
            if (ChkCounter == 1)
                sw.WriteLine("<td  align='center'>Batch Code : " + batchcode + "</td>");

            sw.WriteLine("<td align='center'>Date : " + System.DateTime.Now.Date.ToString("dd/MM/yyyy") + "&emsp;&emsp;</td></tr></table>");

            HtmlTextWriter hw = new HtmlTextWriter(sw);
            GridView1.RenderControl(hw);
            Response.Output.Write(sw.ToString());
            Response.Flush();
            Response.End();
        }
        catch (Exception)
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

    [WebMethod]
    public static void createhtml(string dtsb, string FileName, string HearderName)
    {
        try
        {
            OperationClass operation = new OperationClass();
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;'> <TR>");
            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
            sb.Append("<div align='center' style='width:100%; font-size:21px; font-weight:bold; font-family:book-antiqua;'>" + SchoolName + "</div>");
            sb.Append("<div align='center' style='width:100%; font-size:15px; font-weight:bold; font-family:book-antiqua;'>" + Address + "</div>");
            sb.Append("<div align='center' style='width:100%;font-weight:bold; font-family:book-antiqua; color:red'><font size='3px'>" + HearderName + " : " + DateTime.Now.ToString("dd/MM/yyyy") + "</font></div>");
            sb.Append("<tr>");
            sb.Append(dtsb);
            sb.Append("</tr>");
            sb.Append("</Table>");
            sb.Append("</font>");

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
}
