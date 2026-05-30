using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;
using System.Text;
using System.IO;
using System.Web.Configuration;
using System.Data.SqlClient;

public partial class Document_Detaisforidcard : System.Web.UI.Page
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

        if (Request.QueryString["Name"] == "Detailsforidcards")
        {
            NormalExcelFile123("0");
        }

    }

    [WebMethod]
    public static List<BusinessEntities> GetStudentDetailsBatchwise(string BatchCode, string ClassID, string Division,string StudentCode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass S_P_F_L_T = new OperationClass();
        DataTable data = new DataTable();
        string sql = "", condition = "", condition1 = "";
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            S_P_F_L_T.AcadmicYear();
        try
        {
           
            string heartconnected = WebConfigurationManager.ConnectionStrings["SqlCon"].ToString();
            SqlCommand di_running = null;
            SqlDataAdapter da = null;
            SqlConnection con = null;
            DataTable dt = new DataTable();
            using (con = new SqlConnection(heartconnected))
            {
                con.Open();
                List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
                List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
                string BatchCodeList = string.Join(",", batchCodes);

                di_running = new SqlCommand("Arvind_GetDetailsForIDCardPrint", con);
                di_running.CommandType = CommandType.StoredProcedure;
                //di_running.Parameters.AddWithValue("@Batch_Code", BatchCode);
                di_running.Parameters.AddWithValue("@Batch_Code", BatchCodeList);
                di_running.Parameters.AddWithValue("@status", BatchCode);//optional hai isko use karou ya nhi aapka sp chlega                
                di_running.Parameters.AddWithValue("@Standard", ClassID);
                di_running.Parameters.AddWithValue("@Division", Division);
                di_running.Parameters.AddWithValue("@StudentCode", StudentCode);
                di_running.Parameters.AddWithValue("@acadmic_year", Convert.ToInt32(HttpContext.Current.Session["Year"]));
                da = new SqlDataAdapter(di_running);
                da.Fill(dt);
                con.Close();
            }

            int cnt = 1;

            if (dt.Rows.Count > 0)
            {               
                HttpContext.Current.Session["SectionText"] = BatchCode; 
                HttpContext.Current.Session["ClassID"] = ClassID;
                HttpContext.Current.Session["DivisionText"] = Division;
                HttpContext.Current.Session["StudentCode"] = StudentCode;
                HttpContext.Current.Session["dt"] = dt;
                               
                foreach (DataRow row in dt.Rows)
                {
                    //string imagePath = Convert.ToString(row["imagepath"]);
                    //if (string.IsNullOrWhiteSpace(imagePath)) continue;
                    //string physicalPath = HttpContext.Current.Server.MapPath(imagePath);
                    //if (!System.IO.File.Exists(physicalPath)) continue;
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Imagepath = Convert.ToString(row["imagepath"]);
                    bussiness.Name = Convert.ToString(row["s_name"]);
                    bussiness.StudentCode = Convert.ToString(row["Applicant_type"]);
                    bussiness.Uid = Convert.ToString(row["Uid"]);
                    bussiness.RollNumber = Convert.ToInt32(row["roll_number"]);
                    bussiness.Stdand = Convert.ToString(row["class_name"]);
                    bussiness.Division = Convert.ToString(row["Division"]);
                    bussiness.ContactNo = Convert.ToString(row["contact"]);
                    bussiness.ContactNo1 = Convert.ToString(row["F-Contact"]);
                    bussiness.ContactNo2 = Convert.ToString(row["M-Contact"]);
                    bussiness.Handicap_Des = Convert.ToString(row["House_Name"]);
                    bussiness.Date = Convert.ToString(row["DOB"]);
                    bussiness._StuAddress = Convert.ToString(row["address"]);
                    bussiness.BloodGroup = Convert.ToString(row["Blood_Group"]);
                    ilist.Add(bussiness);

                    data = dt.DefaultView.ToTable(true, "s_name", "Applicant_type", "Uid", "class_name", "Division", "roll_number", "DOB", "contact", "address", "Blood_Group", "imagepath");
                    HttpContext.Current.Session["data"] = data;
                    cnt++;
                }
            }
            HttpContext.Current.Session["dt"] = dt;
        }
        catch (Exception)
        {
        }
        return ilist;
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
            sb.Append("<div align='center'  style='color:red;width:100%; '><font size='5.0pt'>" + HearderName.ToUpper() + "</font></div>");
            sb.Append("<div align='center'  style='width:100%;font-weight:bold; '><font size='4.0pt'>" + "Acadmic year : " + Convert.ToString(HttpContext.Current.Session["acadmicyear"]) + " &nbsp;&nbsp;&nbsp;&nbsp;" + "Date : " + DateTime.Today.ToString("dd/MM/yyyy") + "</font></div>");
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

    [WebMethod]
    public static object GetSessionValues()
    {
        return new
        {
            SectionText = HttpContext.Current.Session["SectionText"].ToString() ?? "",
            ClassID = HttpContext.Current.Session["ClassID"].ToString() ?? "",
            DivisionText = HttpContext.Current.Session["DivisionText"].ToString() ?? "",
            StudentCode = HttpContext.Current.Session["StudentCode"].ToString() ?? ""
        };
    }

    [WebMethod]
    public static void createExcel(string dtsb, string FileName, string HearderName)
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
            sb.Append("<div align='center'  style='color:red;width:100%; '><font size='5.0pt'>" + HearderName.ToUpper() + "</font></div>");
            sb.Append("<div align='center'  style='width:100%;font-weight:bold; '><font size='4.0pt'>" + "Acadmic year : " + Convert.ToString(HttpContext.Current.Session["acadmicyear"]) + " &nbsp;&nbsp;&nbsp;&nbsp;" + "Date : " + DateTime.Today.ToString("dd/MM/yyyy") + "</font></div>");
            //sb.Append("<tr>");
            sb.Append(dtsb);
            //sb.Append("</tr>");
            sb.Append("</table>");
            sb.Append("</font></body></html>");

            // Save to file
            string folderPath = HttpContext.Current.Server.MapPath("../reportfiles/");
            string fullPath = Path.Combine(folderPath, FileName + ".xls");

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            File.WriteAllText(fullPath, sb.ToString(), Encoding.UTF8);
        }
        catch (Exception ex)
        {
            File.WriteAllText(HttpContext.Current.Server.MapPath("~/reportfiles/error_excel_log.txt"), ex.ToString());
            throw new Exception("Error while generating Excel file.");
        }
    }
    [WebMethod]
    public static void ViewFile()
    {
        try
        {
            Document_Detaisforidcard op = new Document_Detaisforidcard();
            OperationClass operation = new OperationClass();
            DataTable dt = (DataTable)HttpContext.Current.Session["data"];
            DataTable dtnew = (DataTable)HttpContext.Current.Session["Cancel"];

            op.createhtmlDetaisforidcard(dt, "Detaisforidcard", " Details For ID Card", 0);
        }
        catch (Exception)
        {
            throw;
        }

    }

    public void createhtmlDetaisforidcard(DataTable dt, string FileName, string HearderName, Int32 MinusColumn)
    {
        try
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            Int32 columncount = dt.Columns.Count - MinusColumn;
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white;'> <TR>");
            if (dt.Rows.Count <= 65536)
            {
                sb.Append("<TD colspan=12>");
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                string Address = operation.ExecuteScalar4Command("select upper(address) from tblcompanymaster where Isselected=1");
                sb.Append("<div align='center'  style=' color:blue;width:100%;font-weight:bold; font-family:algerian;'><font size='6.0pt'>" + SchoolName.ToUpper() + "</font></div>");
                sb.Append("<div align='center'  style='color:red;width:100%;'><font size='4.0pt'>" + Address.ToUpper() + "</font></div>");



                //sb.Append("<div align='center' style='width:50%;'><font size='10px'>" + SchoolName + "</font></div>");
                sb.Append("<div align='center'  style='color:red;width:100%; '><font size='5.0pt'>" + HearderName.ToUpper() + "</font></div>");
                sb.Append("<div align='center'  style='width:100%; '><font size='4.0pt'>" + "Acadmic year:" + Convert.ToString(HttpContext.Current.Session["acadmicyear"]) + " &nbsp;&nbsp;&nbsp;&nbsp;" + "Date:" + DateTime.Today.ToString("dd/MM/yyyy") + "</font></div>");



                // sb.Append("<div align='center' style='width:20%;'><font size='10px'>" + HearderName + "-" + "</font></div>");
                sb.Append("</td></TR><TR>");
                sb.Append("<Td align='center'><B>Sr No</B></Td>");
                sb.Append("<Td align='left'><B>Student Name</B></Td>");
                sb.Append("<Td align='left'><B>Standard</B></Td>");
                sb.Append("<Td align='left'><B>Division</B></Td>");
                sb.Append("<Td align='left'><B>Roll No</B></Td>");
                sb.Append("<Td align='left'><B>Student Code</B></Td>");
                //sb.Append("<Td align='left'><B>Aadhar No</B></Td>");
                sb.Append("<Td align='left'><B>Blood Group</B></Td>");
                sb.Append("<Td align='left'><B>Contact</B></Td>");
                sb.Append("<Td align='left'><B>DOB</B></Td>");
                sb.Append("<Td align='left'><B>Address</B></Td>");
                sb.Append("<Td align='left'><B>Photo</B></Td>");
                sb.Append("</TR>");

                int count = 1;

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    sb.Append("<tr>");
                    sb.Append("<Td align='center'>" + count + "</Td>");
                    sb.Append("<Td align='left'>" + dt.Rows[i]["s_name"] + "</Td>");
                    sb.Append("<Td align='left'>" + dt.Rows[i]["class_name"] + "</Td>");
                    sb.Append("<Td align='left'>" + dt.Rows[i]["Division"] + "</Td>");
                    sb.Append("<Td align='left'>" + dt.Rows[i]["roll_number"] + "</Td>");
                    sb.Append("<Td align='left'>" + dt.Rows[i]["Applicant_type"] + "</Td>");
                    //sb.Append("<Td  align='left'>" + dt.Rows[i]["AadharCard"] + "</Td>");
                    sb.Append("<Td align='left'>" + dt.Rows[i]["Blood_Group"] + "</Td>");
                    sb.Append("<Td align='left'>" + dt.Rows[i]["contact"] + "</Td>");
                    sb.Append("<Td align='left'>" + dt.Rows[i]["DOB"] + "</Td>");
                    sb.Append("<Td align='left'>" + dt.Rows[i]["address"] + "</Td>");

                    sb.Append("<Td align='left'><img style=' width:100px; height:100px;'  src='" + dt.Rows[i]["imagepath"] + "' /></Td>");

                    sb.Append("</TR>");
                    count++;
                }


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

            //StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls", false);
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
            //StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
            sw.WriteLine(sb);
            sw.Close();

            // sw1.WriteLine(sb);
            // sw1.Close();
            sb = null;

        }
        catch (Exception)
        {

        }
    }



    

    private void NormalExcelFile123(string MinusColumn)
    {
        try
        {
            DataTable dt = (DataTable)HttpContext.Current.Session["data"];          
            if (dt != null && dt.Rows.Count > 0)
            {

                string section = Convert.ToString(HttpContext.Current.Session["SectionText"] ?? "").Trim();
                string standard = Convert.ToString(HttpContext.Current.Session["ClassID"] ?? "").Trim();
                string division = Convert.ToString(HttpContext.Current.Session["DivisionText"] ?? "").Trim();
                string studentCode = Convert.ToString(HttpContext.Current.Session["StudentCode"] ?? "").Trim();

                string fileName = "";

                
                bool isStudentCodeWise = !string.IsNullOrEmpty(studentCode) &&
                                         !studentCode.Equals("YYY", StringComparison.OrdinalIgnoreCase); 
                bool isAllSection = false;
                if (string.IsNullOrEmpty(section))
                {
                    fileName = "ALL_SECTIONS";
                    isAllSection = true;
                }
                else if (section.ToUpper() == "YYY")
                {
                    fileName = "ALL_SECTIONS";
                    isAllSection = true;
                }
                else
                {
                    fileName = section.ToUpper().Replace(" ", "_");
                }
                bool standardNotSelected =string.IsNullOrEmpty(standard) ||standard == "0" || standard.ToUpper() == "SELECT";
                if (!isAllSection)
                {if (standardNotSelected){fileName += "_ALL_STANDARDS";}else{fileName += "_" + standard.ToUpper().Replace(" ", "_");}}                
                if (!string.IsNullOrEmpty(division) && division.ToUpper() != "SELECT"){fileName += "_" + division.ToUpper().Replace(" ", "_");}
                if (isStudentCodeWise){ fileName += "_" + studentCode.ToUpper().Replace(" ", "_");}
                HttpContext context = HttpContext.Current;
                context.Response.Clear();
                context.Response.ClearContent();
                context.Response.ClearHeaders();
                context.Response.Buffer = true;
                context.Response.ContentType = "application/vnd.ms-excel";
                context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                //context.Response.AddHeader("content-disposition", "attachment;filename=" + classId + ".xls");
                // ✅ Final filename with .xlsx
                context.Response.AddHeader("content-disposition", "attachment;filename=\"" + fileName + ".xls\"");
                context.Response.ContentEncoding = Encoding.UTF8;
                context.Response.Charset = "";
                context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
                context.Response.Write("<BR><BR><BR>");

                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                string Address = operation.ExecuteScalar4Command("select upper(address) from tblcompanymaster where Isselected=1");

                context.Response.Write("<div align='center' style='width:100%;font-weight:bold; font-family:algerian;'><font size='14.0pt'>" + SchoolName.ToUpper() + "</font></div>");
                context.Response.Write("<div align='center' style='width:100%;font-weight:bold'><font size='12.0pt'>" + Address + "</font></div>");
                context.Response.Write("<div align='center' style='width:100%;font-weight:bold'><font size='12.0pt'>" + Convert.ToString(Request.QueryString["Heading"]) + "</font></div>");
               
                context.Response.Write("<div align='center' style='width:100%;font-weight:bold'><font size='12.0pt'>Acadmic year:" + Convert.ToString(HttpContext.Current.Session["acadmicyear"]) + "   Date:" + DateTime.Today.ToString("dd/MM/yyyy") + "</font></div>");

                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");

                if (dt.Rows.Count <= 65536)
                {
                    int ColumnNo = dt.Columns.Count;
                    if (!string.IsNullOrEmpty(MinusColumn) && MinusColumn.ToLower() != "null")
                        ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);

                    context.Response.Write("<Td align='center'><B>Sr No</B></Td>");
                    context.Response.Write("<Td align='left'><B>Student Name</B></Td>");
                    context.Response.Write("<Td align='left'><B>Standard</B></Td>");
                    context.Response.Write("<Td align='left'><B>Division</B></Td>");
                    context.Response.Write("<Td align='left'><B>Roll No</B></Td>");
                    context.Response.Write("<Td align='left'><B>Student Code</B></Td>");
                    //context.Response.Write("<Td align='left'><B>Aadhar No</B></Td>");
                    context.Response.Write("<Td align='left'><B>Blood Group</B></Td>");
                    context.Response.Write("<Td align='left'><B>Contact</B></Td>");
                    context.Response.Write("<Td align='left'><B>DOB</B></Td>");
                    context.Response.Write("<Td align='left'><B>Address</B></Td>");
                    context.Response.Write("</TR>");

                    int count = 1;

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        context.Response.Write("<tr>");
                        context.Response.Write("<Td align='center'>" + count + "</Td>");
                        context.Response.Write("<Td align='left'>" + dt.Rows[i]["s_name"] + "</Td>");
                        context.Response.Write("<Td align='left'>" + dt.Rows[i]["class_name"] + "</Td>");
                        context.Response.Write("<Td align='left'>" + dt.Rows[i]["Division"] + "</Td>");
                        context.Response.Write("<Td align='left'>" + dt.Rows[i]["roll_number"] + "</Td>");
                        context.Response.Write("<Td align='left'>" + dt.Rows[i]["Applicant_type"] + "</Td>");
                        //context.Response.Write("<Td  align='left'>" + dt.Rows[i]["AadharCard"] + "</Td>");
                        context.Response.Write("<Td align='left'>" + dt.Rows[i]["Blood_Group"] + "</Td>");
                        context.Response.Write("<Td align='left'>" + dt.Rows[i]["contact"] + "</Td>");
                        context.Response.Write("<Td align='left'>" + dt.Rows[i]["DOB"] + "</Td>");
                        context.Response.Write("<Td align='left'>" + dt.Rows[i]["address"] + "</Td>");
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
            // handle/log error
        }
    }






}