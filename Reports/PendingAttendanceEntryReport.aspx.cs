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
using System.Data.Common;
using System.IO;
using System.Text;
using System.Reflection;
using Microsoft.Office.Interop.Word;
using PdfToImage;
public partial class Reports_PendingAttendanceEntryReport : System.Web.UI.Page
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
    public static List<BusinessEntities> GetFeeReceipt(string BatchCode,string ClassID,string Division)
    {
        OperationClass operation = new OperationClass();
        System.Data.DataTable data = new System.Data.DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();

        

        try
        {
            string condition = "", orderClause = "";

            if (BatchCode != "Select" && BatchCode != "0")
            {
                if (BatchCode.ToLower() != "yyy")
                {
                    condition = " and a.batch_code = '" + BatchCode + "'";
                }
            }
            if (ClassID != "" && ClassID != "0")
            {
                condition += " and a.class_name=ltrim(rtrim('" + ClassID + "'))";
            }
            if (Division != "" && Division != "0" && Division != "null" && Division != "Select")
            {
                condition += " and lower(a.division)='" + Division + "'";
            }


            string sqsladmission =
                string.Format(@"select distinct a.Teacher,c.batchcode,d.contactno, convert(varchar(12),a.AttendenceDate+1) 'AttendenceDate', a.batch_id,d.contactno,convert(varchar(12),GetDate()) 'TillDate'
from tblstudentattendance a,
tbl_professormaster b, tblbatchmaster c, tbl_hrinterviewmaster d where a.acadmic_year={0} and c.batch_id=a.batch_id
and b.professor_id = d.id and b.name = d.name and a.teacher=b.name", Convert.ToInt32(HttpContext.Current.Session["Year"]) );

            //convert(varchar(12),a.cheque_date,103) 'Cheque Date'
            System.Data.DataTable dtadmission = operation.GetTable4Command(sqsladmission);

            if (dtadmission.Rows.Count > 0)
            {   
                HttpContext.Current.Session["dt"] = dtadmission;

               

                foreach (DataRow row in dtadmission.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.BatchCode = Convert.ToString(row["batchcode"]);
                    bussiness.Name = Convert.ToString(row["Teacher"]);
                    bussiness.SelfMobile = Convert.ToString(row["contactno"]);
                   // bussiness.Date = Convert.ToString(row["AttendenceDate"]);

                    bussiness.Date = Convert.ToString(row["AttendenceDate"]) == "01/01/1900" ? "--/--/----" : Convert.ToString(row["AttendenceDate"]) == "" ? "--/--/----" : Convert.ToString(row["AttendenceDate"]);



                    bussiness.StuAddress = Convert.ToString(row["TillDate"]) == "01/01/1900" ? "--/--/----" : Convert.ToString(row["TillDate"]) == "" ? "--/--/----" : Convert.ToString(row["TillDate"]);
                    
                    //bussiness.Bill_date = Convert.ToString(row["AttendenceDate"])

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
    public static void ViewFile()
    {
        try
        {
            System.Data.DataTable dtadmission = (System.Data.DataTable)HttpContext.Current.Session["dt"];
            createhtmlFeePending(dtadmission, "PendingAttendanceRegister", "Pending Attendance Register", 3);
        }
        catch (Exception ex)
        {

            throw;
        }

    }

    private static void createhtmlFeePending(System.Data.DataTable dt, string FileName, string HearderName, Int32 MinusColumn)
    {
        try
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:10.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            //Sets the table border, cell spacing, border color, font of the text, background, 
            //foreground, font height 

            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR style='border:1px solid black;'>");
            // Check not to increase number of records more than 65k according to excel,03 
            Int32 columncount = dt.Columns.Count - MinusColumn;
            if (dt.Rows.Count <= 65536)
            {
                sb.Append("<TD style='border:1px solid black;' colspan='" + columncount + "'>");
                sb.Append("<header valign='top'>");
                sb.Append("<Table border='0' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");
                sb.Append("<Tr><Td align='right' style='margin-top:0px;' rowspan='3' colspan='3'>");
                //sb.Append("<img style='width:115px;margin-top:0px;height:110px;' src=\"" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/gks_logo10.jpg")) + "\"/></td>");
                OperationClass operation = new OperationClass();


                //if (Convert.ToString(dt.Rows[0]["class"]) == "11" || Convert.ToString(dt.Rows[0]["class"]) == "12")
                //{
                sb.Append("<Td align='left'>");
                sb.Append("<span style='font-size:12.0pt; font-family:algerian;'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;SMT SHYAMPATIDEVI MISHRA EDUCATIONAL TRUST</span><br/>");
                sb.Append("<span style='font-size:14.0pt; font-family:Cooper Black;'>SHRI G.P.M. DEGREE COLLEGE OF SCIENCE & COMMERCE</span><br/>");
                // sb.Append("<span style='font-size:14.0pt; font-family:Cooper Black;'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;SCIENCE & COMMERCE</span>");
                //sb.Append("<Tr><Td align='center'>" + Convert.ToString(dt.Rows[0]["Address"]) + "</Td></Tr>");
                sb.Append("<tr><td align='left'><span style='font-size:11.0pt; font-family:Calibri;'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;RAJARSHI SHAHU MAHARAJ ROAD,BMC SCHOOL BLDG.,<br/>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;TELLI GALLI,ANDHERI(E),MUMBAI- 400069.");
                sb.Append("&nbsp;&nbsp;&nbsp;TEL NO.: 02226833455/02226840822</span></Td></Tr>");
                sb.Append("</Td></Tr></TABLE>");
                sb.Append("</header>");
                // sb.Append("<tr><Td align='center'><font style='font-size:12.0pt; font-family:algerian;'><font style='font-size:14.0pt; font-family:Cooper Black;'>" + Convert.ToString(dt.Rows[0]["Collegename"]) + "</font></br><font>" + Convert.ToString(dt.Rows[0]["Address"]) + "</font></td></tr>");
                //}
                //else
                //{
                //    sb.Append("<Td align='left'>");
                //    sb.Append("<span style='font-size:14.0pt; font-family:algerian;'>NAVNEET EDUCATION SOCIETY's</span><br/>");
                //    sb.Append("<span style='font-size:16.0pt; font-family:Cooper Black;'>NIGHT DEGREE COLLEGE</span>");
                //    //sb.Append("<Tr><Td align='center'>" + Convert.ToString(dt.Rows[0]["Address"]) + "</Td></Tr>");
                //    sb.Append("<tr><td align='left'><span style='font-size:11.0pt; font-family:Calibri;'>GILDERLANE MUN. SCHOOL BLDG., BELASIS BRIDGE, OPP. RLY. STN.,<br/>MUMBAI CENTRAL, MUMBAI - 400008.");
                //    sb.Append("&nbsp;&nbsp;&nbsp;TEL NO.: 23088333</span></Td>");
                //    sb.Append("</Td></Tr></TABLE>");
                //    sb.Append("</header>");
                //}
                //else
                //{
                //    sb.Append("<Td align='center'>");
                //    sb.Append("<span style='font-size:12pt; font-family:algerian; align='center'>NAVNEET EDUCATION SOCIETY's</span><br/>");
                //    sb.Append("<span style='font-size:16pt; font-family:Cooper Black; align='center'>NIGHT DEGREE COLLEGE</span>");
                //    //sb.Append("<Tr><Td align='center'>" + Convert.ToString(dt.Rows[0]["Address"]) + "</Td></Tr>");
                //    sb.Append("<tr><td align='center'><span style='font-size:11.0pt; font-family:Calibri; div align='center'>GILDERLANE MUN. SCHOOL BLDG., BELASIS BRIDGE, OPP. RLY. STN.,<br/>MUMBAI CENTRAL, MUMBAI - 400008.");
                //    sb.Append("&nbsp;&nbsp;&nbsp;TEL NO.: 23088333</span></Td>");
                //    sb.Append("</Td></Tr></TABLE>");
                //    sb.Append("</header>");
                //}
                Hashtable htEmpInformaiton = (Hashtable)HttpContext.Current.Session["BatchFor"];
                if (HttpContext.Current.Session["BatchFor"] != null)
                {

                    sb.Append("<tr style='border:1px solid black'><td colspan='26'style='border-right:0px;'>"); 
                    //sb.Append("<div align='left' style='width:4  0%;'><font size='3px'><b>" + htEmpInformaiton["BatchFor"].ToString() + "</b><b> Div:" + htEmpInformaiton["div"].ToString() + "</b> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<b>" + htEmpInformaiton["Teacher"].ToString() + "</b></font></div>");
                    //sb.Append("</td><td align='right'style='border-left:0px; border-right:0px;'><div align='left' style='width:70%;'><font size='3px'><b>" + htEmpInformaiton["MONTH"].ToString() +" </b></font></div></td></tr>");

                }
                sb.Append("<tr style='border:1px solid black;'>");
                // Get DataTable Column's Header 
                //foreach (DataColumn column in dt.Columns)
                for (Int32 z = 0; z < columncount; z++)
                {
                    //Write in new column 
                    sb.Append("<Td style='border:1px solid black;'>");
                    //Get column headers  and make it as bold in excel columns 
                    sb.Append("<B>");
                    sb.Append(dt.Columns[z].ColumnName);
                    sb.Append("</B>");
                    sb.Append("</Td>");
                }
                sb.Append("</TR>");
                // Get DataTable Column's Row 
                foreach (DataRow row in dt.Rows)
                {
                    //Write in new row 
                    sb.Append("<TR style='border:1px solid black;'>");
                    for (int i = 0; i <= columncount - 1; i++)
                    {
                        sb.Append("<Td style='border:1px solid black;'>");
                        sb.Append(row[i].ToString());
                        sb.Append("</Td>");
                    }
                    sb.Append("</TR>");
                }
            }
            sb.Append("</Table>");
            sb.Append("</font>");
            //context.Response.TransmitFile(Server.MapPath(".")+"\\Report_"+DateTime.Now+".xls");

            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/"));

            //FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/Admin/") + FileName + ".xls");
            //if (ff.Exists)
            //    ff.Delete();
            //StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/Admin/") + "/" + FileName + ".xls", false);
            //sw1.WriteLine(sb);
            //sw1.Close();
            //sb = null;


            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/") + FileName + ".html");
            if (ff1.Exists)
                ff1.Delete();
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/") + FileName + ".html", false);
            sw.WriteLine(sb);
            sw.Close();
            sb = null;


        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

//    [WebMethod]
//    public static List<BusinessEntities> GetFeeReceiptOnBatchcodeEnter(string Year, string student, string batchcode)
//    {
//        OperationClass operation = new OperationClass();
//        List<BusinessEntities> ilist = new List<BusinessEntities>();
//        try
//        {
//            string condition = "", orderClause = "";
//            if (student != "")
//            {
//                if (student.ToLower() != "yyy")
//                {
//                    condition = condition + " and applicant_type='" + student.Trim() + "'";
//                }
//                orderClause = "  order by a.batch_id asc";
//            }
//            if (batchcode != "")
//            {
//                if (batchcode.Length != 2)
//                {
//                    if (batchcode.ToLower() != "yyy")
//                    {
//                        condition = condition + " and  rtrim(ltrim(lower(batchcode))) like '" + batchcode.ToLower().Trim() + "%'";
//                    }
//                    //orderClause = " order by a.created_on asc";
//                    orderClause = " order by a.batch_id asc";
//                }
//                else
//                {
//                    if (batchcode.ToLower() != "yyy")
//                    {
//                        condition = condition + " and  rtrim(ltrim(lower(batchcode)))='" + batchcode.ToLower().Trim() + "%'";
//                    }
//                    //orderClause = " order by a.created_on asc";
//                    orderClause = " order by a.batch_id asc";
//                }
//            }
//            string sqsladmission =
//                    string.Format(@"select  BatchCode,c.Surname+' '+c.Name +' '+ c.Father_Name as 'Name',isnull(a.Roll_Number,0) RN,
//convert(varchar,Applicant_type) as 'Student Code',a.GR_Number as GR,Balance_Fee 'Balance Fees',convert(varchar,a.Due_Date,103) 'Due Date',
//isnull(a.IsBounced,0) IsBounced,a.batch_id,
//Self_Moblie_Number 'Self Mobile',isnull(Mother_Mobile_Number,0) 'Mother_Mobile',isnull(Father_Mobile_number,0) 'Father Mobile',isnull(Student_Email,0) 'Student_Email',isnull(Mother_Email,0) 'Mother_Email',isnull(Father_Email,0) 'Father_Email','{3}' 'Acadmic Year',Receipt_No,0 Fee_Paid   from tbladmissionfeemaster a
// left outer join tblstudentmaster c on Applicant_type=convert(varchar,student_code) inner join tblbatchmaster b on  a.batch_id = b.batch_id 
//where  a.acadmic_year={0} and a.Ispending=1 and a.applicant_type!='new' and isnull(iscancelled,0) = 0 {1} {2}", Convert.ToInt32(Year), condition, orderClause,
// Convert.ToString(HttpContext.Current.Session["acadmicyear"]));
//            System.Data.DataTable dtadmission = operation.GetTable4Command(sqsladmission);
//            if (dtadmission.Rows.Count > 0)
//            {
//                HttpContext.Current.Session["dt"] = dtadmission;
//                decimal GrandBalanceFee = 0;
//                foreach (DataRow row in dtadmission.Rows)
//                {
//                    BusinessEntities bussiness = new BusinessEntities();
//                    string chk_bounce_admi = string.Format(@"select count(isbounced) from tbladmissionfeemaster where applicant_type='{0}' 
//and roll_number={1} and batch_id={2} and acadmic_year={3} and isbounced=1",
//row["Student Code"], row["RN"], row["batch_id"], Convert.ToInt32(Year));
//                    string chk_bounce_feemaster = string.Format(@"select count(isbounced) from tblfeemaster where applicant_no='{0}' and roll_number={1}
//and batch_id={2} and acadmic_year={3} and isbounced=1",
//row["Student Code"], row["RN"], row["batch_id"], Convert.ToInt32(Year));
//                    string chkbounc_admi = operation.ExecuteScalar4Command(chk_bounce_admi);
//                    string chkbounc_feemast = operation.ExecuteScalar4Command(chk_bounce_feemaster);
//                    bussiness.ReceiptNo = Convert.ToInt32(row["Receipt_No"]);
                    
//                    bussiness.Name = Convert.ToString(row["Name"]);
//                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                    
//                    bussiness.Date = Convert.ToString(row["Due Date"]) == "01/01/1900" ? "" : Convert.ToString(row["Due Date"]);
//                    bussiness.SelfMobile = Convert.ToInt64(row["Father Mobile"]) != 0 ? Convert.ToString(row["Self Mobile"]) + " " + Convert.ToString(row["Father Mobile"]) : Convert.ToString(row["Self Mobile"]);
//                    string sm = "", fm = "", mm = "";
//                    if (row["Student_Email"] != null || row["Student_Email"] != "0")
//                        if (Convert.ToString(row["Student_Email"]).Length > 5)
//                            sm = Convert.ToString(row["Student_Email"]);
//                    if (row["Father_Email"] != null || row["Father_Email"] != "0")
//                        if (Convert.ToString(row["Father_Email"]).Length > 5)
//                            fm = Convert.ToString(row["Father_Email"]);
//                    if (row["Mother_Email"] != null || row["Mother_Email"] != "0")
//                        if (Convert.ToString(row["Mother_Email"]).Length > 5)
//                            mm = Convert.ToString(row["Mother_Email"]);

//                    bussiness.SelfMail = (sm + " " + fm + " " + mm).Trim();

//                    string sph = "", fph = "", mph = "";
//                    if (row["Self Mobile"] != null || row["Self Mobile"] != "0")
//                        if (Convert.ToString(row["Self Mobile"]).Length > 9)
//                            sph = Convert.ToString(row["Self Mobile"]);
//                    if (row["Father Mobile"] != null || row["Father Mobile"] != "0")
//                        if (Convert.ToString(row["Father Mobile"]).Length > 9)
//                            fph = Convert.ToString(row["Father Mobile"]);
//                    if (row["Mother_Mobile"] != null || row["Mother_Mobile"] != "0")
//                        if (Convert.ToString(row["Mother_Mobile"]).Length > 9)
//                            mph = Convert.ToString(row["Mother_Mobile"]);

//                    bussiness.FatherMobile = (sph + " " + fph + " " + mph).Trim();
//                    if (Convert.ToString(row["Balance Fees"]) != "0.00" && Convert.ToInt32(row["Balance Fees"]) > 0.00)
//                    {
//                        ilist.Add(bussiness);
//                    }
//                }
//            }
//        }
//        catch (Exception ex)
//        {
//            return null;
//        }
//        return ilist;
//    }

//    [WebMethod]
//    public static List<BusinessEntities> GetFeeReceiptOnBatchcodeEnterClass(string Year, string student, string batchcode)
//    {
//        OperationClass operation = new OperationClass();
//        List<BusinessEntities> ilist = new List<BusinessEntities>();
//        try
//        {
//            string condition = "", orderClause = "";
//            if (student != "")
//            {
//                if (student.ToLower() != "yyy")
//                {
//                    condition = condition + " and applicant_type='" + student.Trim() + "'";
//                }
//                orderClause = "  order by a.batch_id asc";
//            }
//            if (batchcode != "")
//            {
//                if (batchcode.Length != 2)
//                {
//                    if (batchcode.ToLower() != "yyy")
//                    {
//                        condition = condition + " and  rtrim(ltrim(lower(batchcode)))='" + batchcode.ToLower().Trim() + "'";
//                    }
//                    //orderClause = " order by a.created_on asc";
//                    orderClause = " order by a.batch_id asc";
//                }
//                else
//                {
//                    if (batchcode.ToLower() != "yyy")
//                    {
//                        condition = condition + " and  rtrim(ltrim(lower(class)))='" + batchcode.ToLower().Trim() + "'";
//                    }
//                    //orderClause = " order by a.created_on asc";
//                    orderClause = " order by a.batch_id asc";
//                }
//            }
//            string sqsladmission =
//                    string.Format(@"select  BatchCode,c.Surname+' '+c.Name +' '+ c.Father_Name as 'Name',isnull(a.Roll_Number,0) RN,
//convert(varchar,Applicant_type) as 'Student Code',a.GR_Number as GR,Balance_Fee 'Balance Fees',convert(varchar,a.Due_Date,103) 'Due Date',
//isnull(a.IsBounced,0) IsBounced,b.batch_id,
//Self_Moblie_Number 'Self Mobile',isnull(Mother_Mobile_Number,0) 'Mother_Mobile',isnull(Father_Mobile_number,0) 'Father Mobile',isnull(Student_Email,0) 'Student_Email',isnull(Mother_Email,0) 'Mother_Email',isnull(Father_Email,0) 'Father_Email','{3}' 'Acadmic Year',Receipt_No,0 Fee_Paid   from tbladmissionfeemaster a
// left outer join tblstudentmaster c on Applicant_type=convert(varchar,student_code) inner join tblbatchmaster b on  a.batch_id = b.batch_id 
//where  a.acadmic_year={0} and a.Ispending=1 and a.applicant_type!='new' and isnull(iscancelled,0) = 0 {1} {2}", Convert.ToInt32(Year), condition, orderClause,
// Convert.ToString(HttpContext.Current.Session["acadmicyear"]));
//            System.Data.DataTable dtadmission = operation.GetTable4Command(sqsladmission);
//            if (dtadmission.Rows.Count > 0)
//            {
//                HttpContext.Current.Session["dt"] = dtadmission;
//                decimal GrandBalanceFee = 0;
//                foreach (DataRow row in dtadmission.Rows)
//                {
//                    BusinessEntities bussiness = new BusinessEntities();
//                    string chk_bounce_admi = string.Format(@"select count(isbounced) from tbladmissionfeemaster where applicant_type='{0}' 
//and roll_number={1} and batch_id={2} and acadmic_year={3} and isbounced=1",
//row["Student Code"], row["RN"], row["batch_id"], Convert.ToInt32(Year));
//                    string chk_bounce_feemaster = string.Format(@"select count(isbounced) from tblfeemaster where applicant_no='{0}' and roll_number={1}
//and batch_id={2} and acadmic_year={3} and isbounced=1",
//row["Student Code"], row["RN"], row["batch_id"], Convert.ToInt32(Year));
//                    string chkbounc_admi = operation.ExecuteScalar4Command(chk_bounce_admi);
//                    string chkbounc_feemast = operation.ExecuteScalar4Command(chk_bounce_feemaster);
//                    bussiness.ReceiptNo = Convert.ToInt32(row["Receipt_No"]);
                    
//                    bussiness.Name = Convert.ToString(row["Name"]);
//                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
//                    //bussiness.GRNumber = Convert.ToString(row["GR"]);
//                    //bussiness.BalanceFee = Convert.ToDecimal(row["Balance Fees"]);
//                    //GrandBalanceFee += Convert.ToDecimal(row["Balance Fees"]);
//                    //bussiness.GrandTotalBalanceFee = GrandBalanceFee;
//                    bussiness.Date = Convert.ToString(row["Due Date"]) == "01/01/1900" ? "" : Convert.ToString(row["Due Date"]);
//                    bussiness.SelfMobile = Convert.ToInt64(row["Father Mobile"]) != 0 ? Convert.ToString(row["Self Mobile"]) + " " + Convert.ToString(row["Father Mobile"]) : Convert.ToString(row["Self Mobile"]);
//                    bussiness.SelfMail = Convert.ToInt64(row["Father Mobile"]) != 0 ? Convert.ToString(row["Self Mobile"]) + " " + Convert.ToString(row["Father Mobile"]) : Convert.ToString(row["Self Mobile"]);
//                    string sm = "", fm = "", mm = "";
//                    if (row["Student_Email"] != null || row["Student_Email"] != "0")
//                        if (Convert.ToString(row["Student_Email"]).Length > 5)
//                            sm = Convert.ToString(row["Student_Email"]);
//                    if (row["Father_Email"] != null || row["Father_Email"] != "0")
//                        if (Convert.ToString(row["Father_Email"]).Length > 5)
//                            fm = Convert.ToString(row["Father_Email"]);
//                    if (row["Mother_Email"] != null || row["Mother_Email"] != "0")
//                        if (Convert.ToString(row["Mother_Email"]).Length > 5)
//                            mm = Convert.ToString(row["Mother_Email"]);



//                    bussiness.SelfMail = (sm + " " + fm + " " + mm).Trim();

//                    string sph = "", fph = "", mph = "";
//                    if (row["Self Mobile"] != null || row["Self Mobile"] != "0")
//                        if (Convert.ToString(row["Self Mobile"]).Length > 9)
//                            sph = Convert.ToString(row["Self Mobile"]);
//                    if (row["Father Mobile"] != null || row["Father Mobile"] != "0")
//                        if (Convert.ToString(row["Father Mobile"]).Length > 9)
//                            fph = Convert.ToString(row["Father Mobile"]);
//                    if (row["Mother_Mobile"] != null || row["Mother_Mobile"] != "0")
//                        if (Convert.ToString(row["Mother_Mobile"]).Length > 9)
//                            mph = Convert.ToString(row["Mother_Mobile"]);

//                    bussiness.FatherMobile = (sph + " " + fph + " " + mph).Trim();

//                    if (Convert.ToString(row["Balance Fees"]) != "0.00" && Convert.ToInt32(row["Balance Fees"]) > 0.00)
//                    {
//                        ilist.Add(bussiness);
//                    }


//                }
//            }
//        }
//        catch (Exception ex)
//        {
//            return null;
//        }
//        return ilist;
//    }

    #region Commenetd NK
    //    [WebMethod]
//    public static List<string> GetBatchCodeOnKeyEnter(Int32 Year, string BatchCode)
//    {
//        List<string> ilist = new List<string>();
//        OperationClass opration = new OperationClass();
//        try
//        {
//            string selectstatment = string.Format(@"SELECT distinct UPPER(BatchCode) BatchCode,UPPER(Batch_for) Batch_for,
//class,upper(Divison) Divison,isnull(Current_Strength,0) Current_Strength,Max_student_Class,batch_Id,
//acadmic_year FROM tblbatchmaster where acadmic_year={0} and batchCode like '{1}%' order by class",
//Year, BatchCode.Trim());
//            System.Data.DataTable dt = opration.GetTable4Command(selectstatment);

//            if (dt.Rows.Count > 0)
//            {
//                foreach (DataRow rows in dt.Rows)
//                    ilist.Add(Convert.ToString(rows["BatchCode"]) + "|" +
//                        Convert.ToString(rows["Batch_for"]) + "|" +
//                        Convert.ToString(rows["class"]) + "|" +
//                        Convert.ToString(rows["divison"]) + "|" +
//                        //  Convert.ToString(rows["total_fee"]) + "|" +
//                        Convert.ToString(rows["Current_Strength"]) + "|" +
//                        Convert.ToString(rows["Max_student_Class"]) + "|" +
//                        Convert.ToString(rows["batch_id"]) + " | " +
//                        Convert.ToString(rows["acadmic_year"]).ToUpper());

//            }

//        }
//        catch (Exception ex)
//        {
//        }
//        return ilist;
//    }
    #endregion Commented NK


    #region Code NK
   
    [WebMethod]
    public static List<string> GetBatchCodeOnKeyEnter(string BatchCode)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"SELECT distinct UPPER(BatchCode) BatchCode,UPPER(Batch_for) Batch_for,
class,upper(Divison) Divison,isnull(Current_Strength,0) Current_Strength,Max_student_Class,batch_Id,
acadmic_year FROM tblbatchmaster where acadmic_year={0} and batchCode like '{1}%' order by class",
HttpContext.Current.Session["Year"], BatchCode.Trim());
            System.Data.DataTable dt = opration.GetTable4Command(selectstatment);

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["BatchCode"]) + "|" +
                        Convert.ToString(rows["Batch_for"]) + "|" +
                        Convert.ToString(rows["class"]) + "|" +
                        Convert.ToString(rows["divison"]) + "|" +
                        //  Convert.ToString(rows["total_fee"]) + "|" +
                        Convert.ToString(rows["Current_Strength"]) + "|" +
                        Convert.ToString(rows["Max_student_Class"]) + "|" +
                        Convert.ToString(rows["batch_id"]) + " | ");
                        //Convert.ToString(rows["acadmic_year"]).ToUpper());

            }

        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    #endregion Code NK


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

            string data2 = data.Replace(" ", ",");

            string data1 = data2.Replace(",,", ",");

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