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
using System.Globalization;
using System.Text;
using System.IO;

public partial class Reports_StudentGRPendingRegister : System.Web.UI.Page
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

        if (Request.QueryString["Name"] == "Student List For ALL Batches")
            normalexcelfilestudentlist("0");
        else if (Request.QueryString["Name"] == "Student List")
            normalexcelfilestudentlist("0");
    }

    [WebMethod]
    public static List<BusinessEntities> Getstudentstatus( string batchcode, string ClassID, string Division,string radio)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        DataTable dtadmission = new DataTable();
        try
        {
            string condition = "";
            if (batchcode != "" && batchcode != "0" && batchcode.ToUpper() != "YYY")
                condition += " and convert(varchar,a.batch_code) in (select distinct batchCode from tblbatchmaster where lower(batchCode)=lower('" + batchcode + "') and acadmic_year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
            if (ClassID != "" && ClassID != "0")
                condition += " and lower(c.class_Name) ='" + ClassID.Trim().ToLower() + "'";
            if (Division.Trim() != "" && Division != "0" && Division.ToLower() != "null" && Division != null && Division.ToLower() != "select")
                condition += " and lower(c.division)='" + Division.Trim().ToLower() + "'";
            
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
            if (radio == "1")
            {
                if (batchcode != "" && batchcode != "0" && batchcode.ToUpper() != "YYY")
                {


                    string sql = string.Format(@"select distinct isnull(a.Roll_Number,0) RollNo,Receipt_No 'Receipt No',acadmicyear 'Year',upper(Applicant_type) as StudentCode,a.name+' '+a.father_name+' '+a.surname as 'Student Name',
upper(a.Batch_Code) BatchCode,upper(a.GR_Number) GR,convert(varchar,a.Admission_Date,103) Date,Roman_Keyword 'Standard',a.class_Name,
a.Division,a.batch_code,e.Self_Moblie_Number as 'Mobile Number' from tbladmissionfeemaster a,tblbatchmaster b,tblclassmaster c,tblcompanymaster d,tblstudentmaster e
where a.acadmic_year=d.CompanyCode and ltrim(rtrim(a.class_name))=ltrim(rtrim(c.class_name)) and ltrim(rtrim(a.class_name))=ltrim(rtrim(b.batch_for)) and
a.division=c.division and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) and a.acadmic_year={0} and convert(varchar,e.student_code)=a.applicant_type  and 
isnull(iscancelled,0)=0 {1} and c.acadmic_year={0} and a.batch_code in ({3}) and isnull(a.GR_Number,'0')='0'  order by Roman_Keyword, RollNo asc", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, ClassID,BatchCodeList);

                    dtadmission = operation.GetTable4Command(sql);
                }
                else 
                {
                    string sql = string.Format(@"select distinct isnull(a.Roll_Number,0) RollNo,Receipt_No 'Receipt No',acadmicyear 'Year',upper(Applicant_type) as StudentCode,a.name+' '+a.father_name+' '+a.surname as 'Student Name',
upper(a.Batch_Code) BatchCode,upper(a.GR_Number) GR,convert(varchar,a.Admission_Date,103) Date,Roman_Keyword 'Standard',a.class_Name,
a.Division,a.batch_code,e.Self_Moblie_Number as 'Mobile Number' from tbladmissionfeemaster a,tblbatchmaster b,tblclassmaster c,tblcompanymaster d,tblstudentmaster e
where a.acadmic_year=d.CompanyCode and ltrim(rtrim(a.class_name))=ltrim(rtrim(c.class_name)) and ltrim(rtrim(a.class_name))=ltrim(rtrim(b.batch_for)) and
a.division=c.division and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) and a.acadmic_year={0} and convert(varchar(50),e.student_code)=a.applicant_type  and 
isnull(iscancelled,0)=0 {1} and c.acadmic_year={0} and a.batch_code in ({3}) and isnull(a.GR_Number,'0')='0'  order by  Roman_Keyword, BatchCode desc", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, ClassID,BatchCodeList);

                    dtadmission = operation.GetTable4Command(sql);

                }
            }
            else 
            
            {
                string sql = string.Format(@"select distinct isnull(a.Roll_Number,0) RollNo,Receipt_No 'Receipt No',acadmicyear 'Year',upper(Applicant_type) as StudentCode,a.name+' '+a.father_name+' '+a.surname as 'Student Name',
upper(a.Batch_Code) BatchCode,upper(e.Uid) GR,convert(varchar,a.Admission_Date,103) Date,Roman_Keyword 'Standard',a.class_Name,
a.Division,a.batch_code,e.Self_Moblie_Number as 'Mobile Number' from tbladmissionfeemaster a,tblbatchmaster b,tblclassmaster c,tblcompanymaster d,tblstudentmaster e
where a.acadmic_year=d.CompanyCode and ltrim(rtrim(a.class_name))=ltrim(rtrim(c.class_name)) and ltrim(rtrim(a.class_name))=ltrim(rtrim(b.batch_for)) and
a.division=c.division and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) and a.acadmic_year={0} and convert(varchar,e.student_code)=a.applicant_type  and 
isnull(iscancelled,0)=0 {1} and c.acadmic_year={0} and a.batch_code in ({3}) and isnull(e.UID,'0')='0'
union
select distinct isnull(a.Roll_Number,0) RollNo,Receipt_No 'Receipt No',acadmicyear 'Year',upper(Applicant_type) as StudentCode,a.name+' '+a.father_name+' '+a.surname as 'Student Name',
upper(a.Batch_Code) BatchCode,upper(e.Uid) GR,convert(varchar,a.Admission_Date,103) Date,Roman_Keyword 'Standard',a.class_Name,
a.Division,a.batch_code,e.Self_Moblie_Number as 'Mobile Number' from tbladmissionfeemaster a,tblbatchmaster b,tblclassmaster c,tblcompanymaster d,tblstudentmaster e
where a.acadmic_year=d.CompanyCode and ltrim(rtrim(a.class_name))=ltrim(rtrim(c.class_name)) and ltrim(rtrim(a.class_name))=ltrim(rtrim(b.batch_for)) and
a.division=c.division and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) and a.acadmic_year={0} and  convert(varchar,e.student_code)=a.applicant_type  and 
isnull(iscancelled,0)=0 {1} and c.acadmic_year={0} and a.batch_code in ({3}) and isnull(e.UID,'0')=''
union
select distinct isnull(a.Roll_Number,0) RollNo,Receipt_No 'Receipt No',acadmicyear 'Year',upper(Applicant_type) as StudentCode,a.name+' '+a.father_name+' '+a.surname as 'Student Name',
upper(a.Batch_Code) BatchCode,upper(e.Uid) GR,convert(varchar,a.Admission_Date,103) Date,Roman_Keyword 'Standard',a.class_Name,
a.Division,a.batch_code,e.Self_Moblie_Number as 'Mobile Number' from tbladmissionfeemaster a,tblbatchmaster b,tblclassmaster c,tblcompanymaster d,tblstudentmaster e
where a.acadmic_year=d.CompanyCode and ltrim(rtrim(a.class_name))=ltrim(rtrim(c.class_name)) and ltrim(rtrim(a.class_name))=ltrim(rtrim(b.batch_for)) and
a.division=c.division and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) and a.acadmic_year={0} and  convert(varchar,e.student_code)=a.applicant_type  and 
isnull(iscancelled,0)=0 {1} and c.acadmic_year={0} and a.batch_code in ({3}) and e.UID=NULL order by Roman_Keyword, RollNo asc", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, ClassID, BatchCodeList);

                dtadmission = operation.GetTable4Command(sql);

            }
            if (dtadmission.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = null;
                HttpContext.Current.Session["dt"] = dtadmission.DefaultView.ToTable(true,  "StudentCode", "Standard", "Division", "RollNo" , "Student Name");
                foreach (DataRow row in dtadmission.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    //bussiness.ID = Convert.ToInt32(row["batch_id"]);
                    bussiness.ColContactNo = Convert.ToString(row["Mobile Number"]).ToUpper();
                    bussiness.ReceiptNo = Convert.ToInt32(row["Receipt No"]);
                    bussiness.RollNumber = Convert.ToInt32(row["RollNo"]);
                    bussiness.StudentCode = Convert.ToString(row["StudentCode"]).ToUpper();
                    bussiness.Name = Convert.ToString(row["Student Name"]).ToUpper();
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                    bussiness.GRNumber = Convert.ToString(row["GR"]);
                    bussiness.strClass = Convert.ToString(row["class_Name"]);
                    bussiness.Date = Convert.ToString(row["date"]);
                    bussiness.strClass = Convert.ToString(row["Standard"]);
                    bussiness.Division = Convert.ToString(row["Division"]);
                    ilist.Add(bussiness);
                }
            }

        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }

    [WebMethod]
    public static string ViewFile(string batchcode, string ClassID, string Division,string radio)
    {
        OperationClass operation = new OperationClass();
        Reports_StudentGRPendingRegister dr = new Reports_StudentGRPendingRegister();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            DataTable dtview = (DataTable)HttpContext.Current.Session["dt"];
            if (radio == "1")
            {
                dr.createhtmlActivity(dtview, "PENDINGGRUID", "Pending GR Report");
            }
            else
            {
                dr.createhtmlActivity(dtview, "PENDINGGRUID", "Pending UID Report");
            }
        }
        catch (Exception)
        {
            return null;
        }
        return "success";
    }

    public void createhtmlActivity(DataTable dt1, string FileName, string HeaderName)
    {

        try
        {
            StringBuilder sb = new StringBuilder();
            // string date1 = (string)HttpContext.Current.Session["date"];
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            Int32 columncount = dt1.Columns.Count;
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white;'> <TR>");
            if (dt1.Rows.Count <= 65536)
            {
                sb.Append("<TD colspan='" + dt1.Columns.Count + "'>");
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                sb.Append("<div align='center' style='width:1200px;'><font size='4px'><b>" + SchoolName + "</b></font></div>");
                sb.Append("<div align='center' style='width:1200px;'><font size='3px'><b>" + HeaderName + "</b></font></div>");

                sb.Append("</td></TR><TR>");

                sb.Append("<Td align='center'><B>Sr No</B></Td>");
                sb.Append("<Td align='center'><B>Student Code</B></Td>");
                sb.Append("<Td align='center'><B>Standard/Div</B></Td>");
                sb.Append("<Td align='center'><B>Roll No</B></Td>");
                sb.Append("<Td align='center'><B>Student Name</B></Td>");
                sb.Append("</TR>");

                //for (Int32 z = 0; z < columncount; z++)
                //{
                //    sb.Append("<Td align='center'>");
                //    sb.Append("<B>");
                //    sb.Append(dt1.Columns[z].ColumnName);
                //    sb.Append("</B>");
                //    sb.Append("</Td>");
                //}
                
                // Get DataTable Column's Row 
                int count = 1;
                //foreach (DataRow row in dt1.Rows)
                //{
                    //Write in new row 
                  //  sb.Append("<Td align='center'>"+count+"</Td>");
                sb.Append("<TR style='border:1px solid black;'>");
                    for (int i = 0; i <= dt1.Rows.Count-1; i++)
                    {
                        
                        sb.Append("<td style=' width:10%;text-align:center;' class='righttopborder'>" + count + "</td>");
                        sb.Append("<td style=' width:10%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt1.Rows[i]["StudentCode"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:10%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt1.Rows[i]["Standard"]).ToUpper() + "/" + Convert.ToString(dt1.Rows[i]["Division"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:10%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt1.Rows[i]["RollNo"]).ToUpper() + "</td>");
                        sb.Append("<td style=' width:30%;text-align:left;' class='righttopborder'>" + Convert.ToString(dt1.Rows[i]["Student Name"]).ToUpper() + "</td>");


                        sb.Append("</TR>");
                        count++;
                    }
                    
                //}
            }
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
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".xls", false);
            sw.WriteLine(sb);
            sw.Close();
            //sb = null;

            StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
            sw1.WriteLine(sb);
            sw1.Close();
            sb = null;
        }
        catch (Exception m)
        {

        }
       
    }

    private void normalexcelfilestudentlist(string MinusColumn)
    {
        try
        {
           
            // DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            DataTable dt1 = (DataTable)HttpContext.Current.Session["dt"];
            Int32 columncount = dt1.Columns.Count;
            if (dt1.Rows.Count > 0)
            {
                HttpContext context = HttpContext.Current;
                context.Response.Clear();
                context.Response.ClearContent();
                context.Response.ClearHeaders();
                context.Response.Buffer = true;
                context.Response.ContentType = "application/vnd.ms-excel";
                context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                context.Response.AddHeader("content-disposition", "attachment;filename=PendingGR&UIDReport_" + DateTime.Now + ".xls");
                context.Response.ContentEncoding = Encoding.UTF8;
                context.Response.Charset = "";
                context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
                context.Response.Write("<BR><BR><BR>");
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
               // context.Response.Write("<div align='center'  style='width:100%;font-weight:bold;  font-family:algerian;color:blue;'><font size='14.0pt'>" + SchoolName.ToUpper() + "</font></div>");
                //context.Response.Write("<div align='center'  style='width:100%; color:red;font-weight:bold'><font size='12.0pt'>" + Convert.ToString(Request.QueryString["Heading"]) + " for " + Convert.ToString(dt.Rows[0]["Standard"]) + " - " + DateTime.Today.ToString("dd/MM/yyyy") + "</font></div>");
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
                if (dt1.Rows.Count <= 65536)
                {
                    context.Response.Write("<TD colspan='" + dt1.Columns.Count + "'>");
                   // string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                    context.Response.Write("<div align='center' style='width:1200px;'><font size='4px'><b>" + SchoolName + "</b></font></div>");
                    context.Response.Write("<div align='center' style='width:1200px;color:red;'><font size='3px'><b>Pending GR and UID  Report</b></font></div>");

                    context.Response.Write("</td></TR><TR>");
                    context.Response.Write("<Td align='center'><B>Sr No</B></Td>");
                    context.Response.Write("<Td align='center'><B>Student Code</B></Td>");
                    context.Response.Write("<Td align='center'><B>Standard/Div</B></Td>");
                    context.Response.Write("<Td align='center'><B>Roll No</B></Td>");
                    context.Response.Write("<Td align='center'><B>Student Name</B></Td>");


                    //for (Int32 z = 0; z < columncount; z++)
                    //{
                    //    context.Response.Write("<Td align='center'>");
                    //    context.Response.Write("<B>");
                    //    context.Response.Write(dt1.Columns[z].ColumnName);
                    //    context.Response.Write("</B>");
                    //    context.Response.Write("</Td>");
                    //}
                    context.Response.Write("</TR>");
                    // Get DataTable Column's Row 
                    //foreach (DataRow row in dt1.Rows)
                    //{
                        //Write in new row 
                        int count = 1;
                        context.Response.Write("<TR>");
                        for (int i = 0; i < dt1.Rows.Count ; i++)
                        {
                            //    context.Response.Write("<Td style='border:1px solid black;'>");
                            //    context.Response.Write(row[i].ToString());
                            //    context.Response.Write("</Td>");
                            //}

                            context.Response.Write("<td style=' width:10%;text-align:center;' class='righttopborder'>" + count + "</td>");
                            context.Response.Write("<td style=' width:10%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt1.Rows[i]["StudentCode"]).ToUpper() + "</td>");
                            context.Response.Write("<td style=' width:10%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt1.Rows[i]["Standard"]).ToUpper() + "/" + Convert.ToString(dt1.Rows[i]["Division"]).ToUpper() + "</td>");
                            context.Response.Write("<td style=' width:20%;text-align:center;' class='righttopborder'>" + Convert.ToString(dt1.Rows[i]["RollNo"]).ToUpper() + "</td>");
                            context.Response.Write("<td style=' width:10%;text-align:left;' class='righttopborder'>" + Convert.ToString(dt1.Rows[i]["Student Name"]).ToUpper() + "</td>");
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

 
  
   
}
