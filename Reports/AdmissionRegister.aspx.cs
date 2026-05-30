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
using System.IO;
using System.Text;

public partial class Reports_AdmissionRegister : System.Web.UI.Page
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

        if (Request.QueryString["Name"] == "AdmissionReport")
        {
            NormalExcelFileAdmissionReg("0");
        }

     //   HttpContext.Current.Session["UserName"] = Session["UserName"];
    }

    [WebMethod]
    public static List<BusinessEntities> GetAdmissionReceipt(string startdate, string enddate, string student, string batchcode, string onlynew, string ClassID, string Division, int AdminType, int BonafiedType)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "", condom = "", orderClause = "";
            DataTable dta = new DataTable();
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();
            string date = startdate + "-" + enddate;
            HttpContext.Current.Session["date"] = date;

            if (batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select" && batchcode != "" && batchcode != "0" && batchcode != "null" && batchcode != "Select" && batchcode.ToLower() != "yyy")
            {
                condom += " rtrim(ltrim(lower(Batch_Code)))='" + batchcode + "'";
            }
            if (ClassID != "" && ClassID != "0" && ClassID != "" && ClassID != "0" && ClassID != "null" && ClassID != "Select" && ClassID.ToLower() != "yyy")
            {
                condom += " and class_name='" + ClassID + "'";
            }

            if (Division != "" && Division != "0" && Division != "null" && Division != "Select" && Division.ToLower() != "yyy" && Division.ToUpper() != "SELECT")
            {
                condom += " and lower(division)='" + Division + "'";
            }

            if (startdate != "" && enddate == "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                condition = condition + " and  DATEDIFF(d,convert(varchar,a.Admission_Date,101),'" + startdate + "')=0";
                orderClause = " order by aconvert(varchar,a.Admission_Date,103) asc";
            }
            if (startdate != "" && enddate != "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");

                condition = condition + " and  DATEDIFF(d,convert(varchar,a.Admission_Date,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.Admission_Date,101),'" + enddate + "')>=0";
                orderClause = " order by convert(varchar,a.Admission_Date,103) asc";
            }
            if (student != "")
            {
                if (student.ToLower() != "yyy")
                {
                    condition = condition + " and  rtrim(ltrim(lower(applicant_type))) ='" + student.ToLower().Trim() + "'";
                }
                orderClause = "  order by a.batch_id asc";

            }
            if (batchcode != "")
            {
                if (batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select")
                {
                    condition = condition + " and convert(varchar,a.batch_code) in (select BatchCode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                }
                orderClause = " order by convert(varchar,a.Admission_Date,103) asc";
            }


            //if (onlynew != "" && onlynew.ToLower().Trim() == "y")
            //{
            //    condition = condition + " and  rtrim(ltrim(lower(applicant_type)))='new'";
            //    orderClause = "  order by a.batch_code asc";
            //}


            if (ClassID != "" && ClassID != "0")
            {
                condition += " and a.class_name='" + ClassID + "'";
            }

            if (Division != "" && Division != "0" && Division != "null" && Division != "Select" && Division.ToLower() != "yyy" && Division.ToUpper() != "SELECT")
            {
                condition += " and lower(a.division)='" + Division + "'";
            }


            if (AdminType == 1)
            {
               // condition +=" and a.applicant_type!='new' and a.admission_type='new' ";
               condition += " and a.admission_type='New'";
            }
            else if (AdminType == 2)
            {
                //  condition += " and a.applicant_type!='new' and a.admission_type='Renew'";
               condition += " and a.admission_type='Renew'";
            }

            if (BonafiedType == 0)
            {
                
               // condition += "  and convert(varchar,a.applicant_type) in (select studentCode from tblbonafieddetails where " + condom + "  and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";

                condition += "and ISNULL(IsCancelled,0)=0";
                condition += "";

            }
            else if (BonafiedType == 1)
            {
              //  condition += "  and convert(varchar,a.applicant_type) not in (select studentCode from tblbonafieddetails where " + condom + " and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                condition += "";
              
            }

            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";

            DataTable dtadmission = operation.GetTable4Command(
                    string.Format(@"select distinct Receipt_No 'Receipt_No',acadmicyear 'Year',isnull(Roll_Number,0) Roll,upper(Applicant_type) as ID,a.admission_type,(net_fee+ISNULL(charityfee,0)) 'Total',isnull(a.sportsfee,0) Sports,
            Upper( Name+' '+ Father_Name+' '+Surname) as 'Name',upper(a.Batch_Code) BatchCode,upper(GR_Number) GR,(isnull(Fee_Paid,0)+ISNULL(charityfee,0)) 'Paid',(a.Total_Fee-a.Fee_Paid-Discount_Fee) 'Balance',isnull(a.formfee,0) Form,
            convert(varchar,a.Admission_Date,103) Date,a.Total_Fee 'TotalFee',(ISNULL(charityfee,0)+a.net_fee-Discount_Fee) 'Total',a.Addmission_Fee 'Admission',(a.month_fee ) 'Tuition',
            a.Term_Fee_I 'Term I',isnull(a.Term_Fee_II,0) 'Term II',a.ITLabfee 'IT(L.B.F)',isnull(a.Other_Fee,0) 'Other' 
             ,roman_keyword 'STD',a.division ,isnull(a.schoolfund,0) 'schoolfund',
            a.Tuition_Fees Tuition,isnull(a.materialcharge,0) materialcharge,isnull(a.IDCard,0) ICard,a.bookfee 'Exam',a.schoolactivities 'Activities',Roman_Keyword 'STD',a.Division,Discount_Fee 'Concession',isnull(a.month_fee,0) month_fee_single,uniform_fee 'Uniform Fee',(Book_fee*noofbookset) 'Book Fee',isnull(SecurityDeposit,0) as 'Security Deposite',ISNULL(charityfee,0) as 'Charity',ISNULL(IsCancelled,0) IsCancelled
            from tbladmissionfeemaster a,tblbatchmaster b,tblclassmaster c,tblcompanymaster d where a.acadmic_year=d.CompanyCode and a.acadmic_year=b.acadmic_year and  
            a.class_name=c.class_name and a.division=c.division --and ISNULL(IsCancelled,0)=0  
            and ltrim(rtrim(a.batch_code)) = ltrim(rtrim(b.batchcode))  --and  isnull(iscancelled,0)=0 
            and a.acadmic_year=c.acadmic_year  and a.class_name=b.batch_for {1} and a.Acadmic_Year={0} and a.batch_code in ({3}) order by Receipt_No asc", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, orderClause,BatchCodeList));
            if (dtadmission.Rows.Count > 0)

//            DataTable dtadmission = operation.GetTable4Command(
//                  string.Format(@"select distinct Receipt_No 'Receipt_No',acadmicyear 'Year',isnull(Roll_Number,0) Roll,upper(Applicant_type) as ID,a.admission_type,(net_fee+ISNULL(charityfee,0)) 'Total',isnull(a.sportsfee,0) Sports,
//            Upper(Surname +' '+Name+' '+ Father_Name) as 'Name',upper(a.Batch_Code) BatchCode,upper(GR_Number) GR,(isnull(Fee_Paid,0)+ISNULL(charityfee,0)) 'Paid',(a.Total_Fee-a.Fee_Paid-Discount_Fee) 'Balance',isnull(a.formfee,0) Form,
//            convert(varchar,a.Admission_Date,103) Date,a.Total_Fee 'TotalFee',(ISNULL(charityfee,0)+a.net_fee-Discount_Fee) 'Total',a.Addmission_Fee 'Admission',(a.month_fee ) 'Tuition',
//            a.Term_Fee_I 'Term I',isnull(a.Term_Fee_II,0) 'Term II',a.ITLabfee 'IT(L.B.F)',isnull(a.Other_Fee,0) 'Other' 
//             ,roman_keyword 'STD',a.division ,isnull(a.schoolfund,0) 'schoolfund',
//            a.Tuition_Fees Tuition,isnull(a.materialcharge,0) materialcharge,isnull(a.IDCard,0) ICard,a.bookfee 'Exam',a.schoolactivities 'Activities',Roman_Keyword 'STD',a.Division,Discount_Fee 'Concession',isnull(a.month_fee,0) month_fee_single,uniform_fee 'Uniform Fee',(Book_fee*noofbookset) 'Book Fee',isnull(SecurityDeposit,0) as 'Security Deposite',ISNULL(charityfee,0) as 'Charity',ISNULL(IsCancelled,0) IsCancelled
//            from tbladmissionfeemaster a,tblbatchmaster b,tblclassmaster c,tblcompanymaster d where a.acadmic_year=d.CompanyCode and a.acadmic_year=b.acadmic_year and  
//            a.class_name=c.class_name and a.division=c.division --and ISNULL(IsCancelled,0)=0  
//            and ltrim(rtrim(a.batch_code)) = ltrim(rtrim(b.batchcode))  --and  isnull(iscancelled,0)=0 
//            and a.acadmic_year=c.acadmic_year  and a.class_name=b.batch_for {1} and a.Acadmic_Year={0} order by Receipt_No asc", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, orderClause));
            
            {
               // dta = dtadmission.DefaultView.ToTable(true,"Batchcode", "Name", "Admission_type","STD", "Date", "Receipt_No", "Admission", "Form", "Term I", "Term II", "IT(L.B.F)", "Tuition", "Exam", "materialcharge", "ICard", "Other", "Sports", "Activities", "schoolfund", "Total", "Concession", "Paid","Balance");
                //dta = dtadmission.DefaultView.ToTable(true, "Date", "Batchcode", "STD", "Admission_type", "Name", "Receipt_No", "Form", "Admission", "Tuition", "Term I", "Term II", "materialcharge", "ICard", "Activities", "Sports", "Other", "Exam", "schoolfund","Total", "Concession", "Paid", "Balance");
                dta = dtadmission.DefaultView.ToTable(true, "Date", "Batchcode", "STD", "division", "Admission_type", "Name", "Receipt_No", "TotalFee", "Total", "Concession", "Paid", "Balance");
                HttpContext.Current.Session["dt"] = dta;
                HttpContext.Current.Session["Reportid"] = "5";

                int cnt = 0;
                decimal GrandPaidFee = 0, GrandAdmission = 0, GrandTuition = 0, GrandTermI = 0, GrandTermII = 0,
                  GrandtotalfeesforAdmission=0,  GrandComputer = 0, GrandOther = 0, GrandMonth = 0, GrandCalender = 0, GrandIDCard = 0, Grandsport = 0,
                    GrandUniform = 0, Grandschoolactivity = 0, GrandBook = 0, GrandSchoolfund = 0, GrandNet = 0, GrandSports = 0, GrandUniforms = 0, GrandBooks = 0, GrandBalance = 0;
                foreach (DataRow row in dtadmission.Rows)
                {
                    cnt += 1;
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.SrNo = cnt;
                    bussiness.ReceiptNo = Convert.ToInt32(row["Receipt_No"]);
                    bussiness.RollNumber = Convert.ToInt32(row["Roll"]);
                    bussiness.StudentCode = Convert.ToString(row["ID"]).ToLower() == "new" ? "NEW" : Convert.ToString(row["ID"]).ToUpper();
                    bussiness.Name = Convert.ToString(row["Name"]);
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                    bussiness.ChequeDate = Convert.ToString(row["Admission_type"]);
                    bussiness.GRNumber = Convert.ToString(row["GR"] == DBNull.Value ? "0" : row["GR"]);

                    bussiness.PaidFee = Convert.ToDecimal(row["Paid"]);
                    GrandPaidFee += Convert.ToDecimal(row["Paid"] == DBNull.Value ? 0 : row["Paid"]);
                    bussiness.GrandTotalPaidFee = GrandPaidFee;

                    bussiness.BalanceFee = Convert.ToDecimal(row["Balance"]);
                    GrandBalance += Convert.ToDecimal(row["Balance"] == DBNull.Value ? 0 : row["Balance"]);
                    bussiness.GrandBalance = GrandBalance;


                    bussiness.Date = Convert.ToString(row["date"]);

                    bussiness.strClass = Convert.ToString(row["STD"]);
                    bussiness.Division = Convert.ToString(row["division"]);

                    bussiness.AdmissionFee = Convert.ToDecimal(row["Admission"] == DBNull.Value ? "0" : row["Admission"]);
                    GrandAdmission += Convert.ToDecimal(row["Admission"] == DBNull.Value ? "0" : row["Admission"]);
                    bussiness.GrandAdmission = GrandAdmission;

                    bussiness.NetFee = Convert.ToDecimal(row["Total"]);
                    GrandNet += Convert.ToDecimal(row["Total"]);

                    bussiness.OtherFee = GrandNet;
                  
                    bussiness.LibraryFee = Convert.ToDecimal(row["TotalFee"]);
                    GrandtotalfeesforAdmission += Convert.ToDecimal(row["TotalFee"]);
                    bussiness.RefundFee = GrandtotalfeesforAdmission;

                    bussiness.TutionFee = Convert.ToDecimal(row["Form"]);
                    GrandTuition += Convert.ToDecimal(row["Form"]);
                    bussiness.GrandTuition = GrandTuition;



                    bussiness.TermFee = Convert.ToDecimal(row["Term I"] == DBNull.Value ? "0" : row["Term I"]);
                    GrandTermI += Convert.ToDecimal(row["Term I"] == DBNull.Value ? "0" : row["Term I"]);
                    bussiness.GrandTermI = GrandTermI;

                    bussiness.TermFee2 = Convert.ToDecimal(row["Term II"] == DBNull.Value ? "0" : row["Term II"]);
                    GrandTermII += Convert.ToDecimal(row["Term II"] == DBNull.Value ? "0" : row["Term II"]);
                    bussiness.GrandTermII = GrandTermII;

                    bussiness.ComputerFee = Convert.ToDecimal(row["IT(L.B.F)"] == DBNull.Value ? "0" : row["IT(L.B.F)"]);
                    GrandComputer += Convert.ToDecimal(row["IT(L.B.F)"] == DBNull.Value ? "0" : row["IT(L.B.F)"]);
                    bussiness.GrandComputer = GrandComputer;


                    bussiness.Month = Convert.ToInt32(row["Concession"] == DBNull.Value ? "0" : row["Concession"]);
                    Grandsport += Convert.ToDecimal(row["Concession"] == DBNull.Value ? "0" : row["Concession"]);
                    bussiness.GrandTotal = Grandsport;

                    bussiness.Total_Month_Fee = Convert.ToInt32(row["IsCancelled"] == DBNull.Value ? "0" : row["IsCancelled"]);
                    bussiness.Caste = Convert.ToString(row["IsCancelled"] == DBNull.Value ? "0" : row["IsCancelled"]);
    

                    bussiness.monthfee = Convert.ToDecimal(row["Tuition"] == DBNull.Value ? "0" : row["Tuition"]);
                    GrandMonth += Convert.ToDecimal(row["Tuition"] == DBNull.Value ? "0" : row["Tuition"]);
                    bussiness.GrandMonth = GrandMonth;

                    bussiness.calenderfee = Convert.ToDecimal(row["materialcharge"] == DBNull.Value ? "0" : row["materialcharge"]);
                    GrandCalender += Convert.ToDecimal(row["materialcharge"] == DBNull.Value ? 0 : row["materialcharge"]);
                    bussiness.GrandCalender = GrandCalender;

                    bussiness.IDCardFee = Convert.ToDecimal(row["ICard"] == DBNull.Value ? "0" : row["ICard"]);
                    GrandIDCard += Convert.ToDecimal(row["ICard"] == DBNull.Value ? 0 : row["ICard"]);
                    bussiness.GrandIDCard = GrandIDCard;

                    bussiness.schoolactivity = Convert.ToDecimal(row["Activities"] == DBNull.Value ? "0" : row["Activities"]);
                    Grandschoolactivity += Convert.ToDecimal(row["Activities"] == DBNull.Value ? "0" : row["Activities"]);
                    bussiness.Grandschoolactivity = Grandschoolactivity;

                    bussiness.bookfees = Convert.ToDecimal(row["Exam"] == DBNull.Value ? "0" : row["Exam"]);
                    GrandBook += Convert.ToDecimal(row["Exam"] == DBNull.Value ? "0" : row["Exam"]);
                    bussiness.GrandBook = GrandBook;

                    bussiness.sports = Convert.ToDecimal(row["Sports"] == DBNull.Value ? "0" : row["Sports"]);
                    GrandSports += Convert.ToDecimal(row["Sports"] == DBNull.Value ? "0" : row["Sports"]);
                    bussiness.Grandsport = GrandSports;

                    string sqlsmsquery = string.Format(@"select isnull(Self_Moblie_Number,'0') 'Self_Moblie_Number',isnull(Father_Mobile_number,'0') 'Father_Mobile_number',
isnull(Mother_Mobile_Number,'0') 'Mother_Mobile_Number',isnull(Father_Email_Address,'') Father_Email_Address,isnull(Mother_Email_Address,'')Mother_Email_Address
from tblstudentmaster where Convert(varchar,student_code)='{0}'", Convert.ToString(row["ID"]));
                    DataTable dt1 = operation.GetTable4Command(sqlsmsquery);
                    if (dt1.Rows.Count > 0)
                    {
                        string sm = "", fm = "", mm = "";
                        if (dt1.Rows[0]["Father_Email_Address"] != null || dt1.Rows[0]["Father_Email_Address"] != "0")
                            if (Convert.ToString(dt1.Rows[0]["Father_Email_Address"]).Length > 5)
                                fm = Convert.ToString(dt1.Rows[0]["Father_Email_Address"]);
                        if (dt1.Rows[0]["Mother_Email_Address"] != null || dt1.Rows[0]["Mother_Email_Address"] != "0")
                            if (Convert.ToString(dt1.Rows[0]["Mother_Email_Address"]).Length > 5)
                                mm = Convert.ToString(dt1.Rows[0]["Mother_Email_Address"]);
                        string sph = "", fph = "", mph = "";
                        if (dt1.Rows[0]["Self_Moblie_Number"] != null || dt1.Rows[0]["Self_Moblie_Number"] != "0")
                            if (Convert.ToString(dt1.Rows[0]["Self_Moblie_Number"]).Length > 9)
                                sph = Convert.ToString(dt1.Rows[0]["Self_Moblie_Number"]);
                        if (dt1.Rows[0]["Father_Mobile_number"] != null || dt1.Rows[0]["Father_Mobile_number"] != "0")
                            if (Convert.ToString(dt1.Rows[0]["Father_Mobile_number"]).Length > 9)
                                fph = Convert.ToString(dt1.Rows[0]["Father_Mobile_number"]);
                        if (dt1.Rows[0]["Mother_Mobile_Number"] != null || dt1.Rows[0]["Mother_Mobile_Number"] != "0")
                            if (Convert.ToString(dt1.Rows[0]["Mother_Mobile_Number"]).Length > 9)
                                mph = Convert.ToString(dt1.Rows[0]["Mother_Mobile_Number"]);
                        bussiness.FatherMobile = (sph + " " + fph + " " + mph).Trim();
                    }
                    else
                    {
                        bussiness.FatherMobile = "";
                    }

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
    public static void ViewFile(Int32 radio)
    {
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt"];
            if (Convert.ToInt32(radio) == 1)
                //operation.createhtmlAdmissionReg(dtadmission, "AdmissionRegister", "Admission Register", 0);
                //createhtmlAdmissionReg(dtadmission, "AdmissionRegister", "Admission Register", 0);
                 createhtmlAdmissionReg(dtadmission, "AdmissionRegister", "Admission Report", 0);
            else
                operation.createhtml(dtadmission, "AdmissionCancellationRegister", "Admission Cancellation Register", 0);

        }
        catch (Exception ex)
        {

            throw;
        }

    }

    public static void createhtmlAdmissionReg(DataTable dt, string FileName, string HearderName, Int32 MinusColumn)
    {
        try
        {
            int count = 1;
            OperationClass operation = new OperationClass();
            StringBuilder sb = new StringBuilder();
            string date = (string)HttpContext.Current.Session["date"];
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            Int32 columncount = dt.Columns.Count - MinusColumn;
            string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
            decimal Totalfee = 0, Paidfee = 0, Admission = 0, Termi = 0, Termii = 0, Form = 0, Exam = 0, Other = 0, Lab = 0, Activity = 0,
                sports = 0, material = 0, Totalnet=0,
                Icard = 0, Fund = 0, Tuition = 0, concession = 0, Balance = 0;
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11px;width:100%; font-family:Calibri; background:white;'> <TR>");
            if (dt.Rows.Count <= 65536)
            {
                sb.Append("<TD colspan='" + (dt.Columns.Count + 1) + "'>");

                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");

                sb.Append("<div align='center' style='width:100%; font-size:21px; font-weight:bold; font-family:algerian;color:blue;'>" + SchoolName + "</div>");
                sb.Append("<div align='center' style='width:100%; font-size:15px; font-weight:bold; font-family:calibri;'>" + Address + "</div>");
                sb.Append("<div align='center' style='width:100%;font-weight:bold; color:red; font-family:calibri;'><font size='3px'>" + HearderName + ":-" + date + "</font></div>");

                sb.Append("</td></TR><TR>");
                sb.Append("<td>Sr.No</td>");
                sb.Append("<td>Date</td>");
                sb.Append("<td>Section</td>");
                sb.Append("<td>Standard</td>");
                sb.Append("<td>Division</td>");
                sb.Append("<td>Admission Type</td>");
                sb.Append("<td>Student Name</td>");
                sb.Append("<td>Receipt No</td>");

                sb.Append("<td>Yearly Fees </td>");
                sb.Append("<td>Starting Amount </td>");
                sb.Append("<td>Concession</td>");
                sb.Append("<td>Paid</td>");
                sb.Append("<td>Balance</td>");
                
               
                sb.Append("</TR>");
                foreach (DataRow row in dt.Rows)
                {
                    sb.Append("<TR>");
                    sb.Append("<td>" + count + "</td>");
                    for (int i = 0; i <= columncount - 1; i++)
                    {

                        if (i == 1 || i == 4)
                            sb.Append("<Td align='left'>");
                        else if (i == 2 || i == 0 || i == 3)
                            sb.Append("<Td align='left'>");
                        else if (i == 5)
                            sb.Append("<Td align='left'>");
                        else
                            sb.Append("<Td align='right'>");

                        sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                        sb.Append("</Td>");


                        if (i == 7)
                            Totalfee += Convert.ToDecimal(row[7] == DBNull.Value ? 0.00 : row[7]);
                        else if (i == 8)
                            Totalnet += Convert.ToDecimal(row[8]);
                        else if (i == 9)
                            concession += Convert.ToDecimal(row[9]);
                        else if (i == 10)
                            Paidfee += Convert.ToDecimal(row[10] == DBNull.Value ? 0.00 : row[10]);
                        else if (i == 11)
                            Balance += Convert.ToDecimal(row[11]);
                       
                

                        //if (i == 7)
                        //    Admission += Convert.ToDecimal(row[7] == DBNull.Value ? 0.00 : row[7]);
                        //else if (i == 6)
                        //    Form += Convert.ToDecimal(row[6]);
                        //else if (i == 8)
                        //    Tuition += Convert.ToDecimal(row[8]);
                        //else if (i == 9)
                        //    Termi += Convert.ToDecimal(row[9] == DBNull.Value ? 0.00 : row[9]);
                        //else if (i == 10)
                        //    Termii += Convert.ToDecimal(row[10]);
                        ////else if (i == 10)
                        ////    Lab += Convert.ToDecimal(row[8] == DBNull.Value ? 0.00 : row[8]);
                        //else if (i == 15)
                        //    Other += Convert.ToDecimal(row[15]);
                        //else if (i == 11)
                        //    material += Convert.ToDecimal(row[11]);
                        //else if (i == 12)
                        //    Icard += Convert.ToDecimal(row[12]);
                        //else if (i == 16)
                        //    Exam += Convert.ToDecimal(row[16]);
                        //else if (i == 13)
                        //    Activity += Convert.ToDecimal(row[13]);
                        //else if (i == 14)
                        //    sports += Convert.ToDecimal(row[14]);
                        //else if (i == 19)
                        //    concession += Convert.ToDecimal(row[19]);
                        //else if (i == 17)
                        //    Fund += Convert.ToDecimal(row[17]);
                        ////else if (i == 17)
                        ////    security += Convert.ToDecimal(row[17]);
                        ////else if (i == 18)
                        ////charity += Convert.ToDecimal(row[18]);
                        //else if (i == 18)
                        //    Totalfee += Convert.ToDecimal(row[18]);
                        //else if (i == 20)
                        //    Paidfee += Convert.ToDecimal(row[20]);
                        //else if (i == 21)
                        //    Balance += Convert.ToDecimal(row[21]);
                    }

                    count++;
                    sb.Append("</TR>");
                }
            }
            sb.Append("<TR>");
            sb.Append("<Td align='center' colspan='8'><b>Total</b></Td>");
            //sb.Append("<Td align='right'><b>" + count + "</b></Td>");
            sb.Append("<Td align='right'><b>" + Totalfee + "</b></Td>");
            sb.Append("<Td align='right'><b>" + Totalnet + "</b></Td>");
            sb.Append("<Td align='right'><b>" + concession + "</b></Td>");
            sb.Append("<Td align='right'><b>" + Paidfee + "</b></Td>");
            sb.Append("<Td align='right'><b>" + Balance + "</b></Td>");
            sb.Append("</TR>");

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
            throw m;
        }
         
    }

    [WebMethod]
    public static List<BusinessEntities> GetAdmissionReceiptcancel(string startdate, string enddate, string student, string batchcode, string ClassID, string Division)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "", orderClause = "";
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();
            HttpContext.Current.Session["date"] = startdate + " - " + enddate;
            if (startdate != "" && enddate == "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");
                condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')=0";
                orderClause = " order by a.created_on asc";
            }
            if (startdate != "" && enddate != "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");
                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");
                condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101),'" + enddate + "')>=0";
                orderClause = " order by a.created_on asc";
            }
            if (student != "")
            {
                if (student.ToLower() != "yyy")
                {
                    condition = condition + " and  rtrim(ltrim(lower(applicant_type))) ='" + student.ToLower().Trim() + "'";
                }
                orderClause = "  order by c.batch_code asc";

            }
            if (batchcode != "")
            {
                if (batchcode.ToLower() != "yyy")
                {
                    condition = condition + " and c.batch_Code in (select BatchCode from tblbatchmaster where rtrim(ltrim(lower(BatchCode)))='" + batchcode.ToLower().Trim() + "' and Acadmic_Year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                }
                orderClause = " order by Date asc";
            }
            if (ClassID != "" && ClassID != "0")
            {
                condition += " and c.class_name='" + ClassID + "'";
            }

            if (Division != "" && Division != "0" && Division != "null" && Division != "Select")
            {
                condition += " and lower(c.division)='" + Division + "'";
            }
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
            DataTable dtadmission = operation.GetTable4Command(
                    string.Format(@"select distinct a.Cancelled_ID as 'Srno' , c.Receipt_No 'Receipt No',isnull(Roll_Number,0) [Roll No],roman_keyword+'/'+c.division STD,
upper(c.Applicant_type) as 'Student Code',Name +' '+Father_Name+' '+ Surname as 'Name',upper(c.Batch_Code) BatchCode,
upper(c.class_name) class,upper(GR_Number) GR,a.Fee_Paid 'Paid Fees',a.fee_refund 'Refund Fee',fee_deduct 'Balance Fees',
convert(varchar,a.created_on,103) Date,'{3}' 'Acadmic Year',a.Reason_Cancellation 'Reason For Cancellation'
from tbladmissioncancellationdetails a,tblbatchmaster b,tbladmissionfeemaster c,tblclassmaster d
where c.batch_code = b.batchcode and a.acadmic_year=b.acadmic_year and d.Acadmic_Year=c.Acadmic_Year
and c.class_name=b.batch_for and c.class_name=d.class_name and c.acadmic_year={0}  and c.batch_code in ({4})
and a.Applicant_type=c.Applicant_type {1} {2}",
              Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, orderClause, Convert.ToString(HttpContext.Current.Session["acadmicyear"]),BatchCodeList));

            if (dtadmission.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dtadmission.DefaultView.ToTable(true, "SrNo", "Student Code", "Receipt No", "Name", "STD", "Roll No", "Paid Fees", "Refund Fee", "Date", "Reason For Cancellation");
                int cnt = 0;
                decimal GrandTotal = 0, GrandPaidFee = 0, GrandBalanceFee = 0;
                foreach (DataRow row in dtadmission.Rows)
                {
                    cnt += 1;
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.SrNo = cnt;
                    bussiness.ReceiptNo = Convert.ToInt32(row["Receipt No"]);
                    bussiness.LeaveReason = Convert.ToString(row["Reason For Cancellation"]);
                    bussiness.RollNumber = Convert.ToInt32(row["Roll No"]);
                    bussiness.StudentCode = Convert.ToString(row["Student Code"]).ToLower() != "new" ? Convert.ToString(row["Roll No"]) : Convert.ToString(row["Student Code"]).ToUpper();
                    bussiness.Name = Convert.ToString(row["Name"]);
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                    bussiness.ClassFor = Convert.ToString(row["Class"]);
                    bussiness.strClass = Convert.ToString(row["STD"]);
                    bussiness.GRNumber = Convert.ToString(row["GR"]);
                    bussiness.AdditionalFee = Convert.ToDecimal(row["Refund Fee"]);
                    bussiness.PaidFee = Convert.ToDecimal(row["Paid Fees"]);
                    GrandPaidFee += Convert.ToDecimal(row["Paid Fees"]);
                    bussiness.GrandTotalPaidFee = GrandPaidFee;
                    GrandBalanceFee += Convert.ToDecimal(row["Refund Fee"]);
                    bussiness.GrandTotalBalanceFee = GrandBalanceFee;
                    bussiness.Date = Convert.ToString(row["Date"]);
                    string sqlsmsquery = string.Format(@"select isnull(Self_Moblie_Number,'0') 'Self_Moblie_Number',isnull(Father_Mobile_number,'0') 'Father_Mobile_number',
isnull(Mother_Mobile_Number,'0') 'Mother_Mobile_Number',isnull(Father_Email_Address,'') Father_Email_Address,isnull(Mother_Email_Address,'')Mother_Email_Address
from tblstudentmaster where Convert(varchar,student_code)='{0}'", Convert.ToString(row["Student Code"]));
                    DataTable dt1 = operation.GetTable4Command(sqlsmsquery);
                    if (dt1.Rows.Count > 0)
                    {
                        string sm = "", fm = "", mm = "";
                        if (dt1.Rows[0]["Father_Email_Address"] != null || dt1.Rows[0]["Father_Email_Address"] != "0")
                            if (Convert.ToString(dt1.Rows[0]["Father_Email_Address"]).Length > 5)
                                fm = Convert.ToString(dt1.Rows[0]["Father_Email_Address"]);
                        if (dt1.Rows[0]["Mother_Email_Address"] != null || dt1.Rows[0]["Mother_Email_Address"] != "0")
                            if (Convert.ToString(dt1.Rows[0]["Mother_Email_Address"]).Length > 5)
                                mm = Convert.ToString(dt1.Rows[0]["Mother_Email_Address"]);
                        string sph = "", fph = "", mph = "";
                        if (dt1.Rows[0]["Self_Moblie_Number"] != null || dt1.Rows[0]["Self_Moblie_Number"] != "0")
                            if (Convert.ToString(dt1.Rows[0]["Self_Moblie_Number"]).Length > 9)
                                sph = Convert.ToString(dt1.Rows[0]["Self_Moblie_Number"]);
                        if (dt1.Rows[0]["Father_Mobile_number"] != null || dt1.Rows[0]["Father_Mobile_number"] != "0")
                            if (Convert.ToString(dt1.Rows[0]["Father_Mobile_number"]).Length > 9)
                                fph = Convert.ToString(dt1.Rows[0]["Father_Mobile_number"]);
                        if (dt1.Rows[0]["Mother_Mobile_Number"] != null || dt1.Rows[0]["Mother_Mobile_Number"] != "0")
                            if (Convert.ToString(dt1.Rows[0]["Mother_Mobile_Number"]).Length > 9)
                                mph = Convert.ToString(dt1.Rows[0]["Mother_Mobile_Number"]);
                        bussiness.FatherMobile = (sph + " " + fph + " " + mph).Trim();
                    }
                    else
                    {
                        //bussiness.SelfMail = "";
                        bussiness.FatherMobile = "";
                    }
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


    private void NormalExcelFileAdmissionReg(string MinusColumn)
    {
        try
        {
            DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            OperationClass opera = new OperationClass();
            // DataTable dt = (DataTable)HttpContext.Current.Session["feechat"];
            if (dt.Rows.Count > 0)
            {
                HttpContext context = HttpContext.Current;
                context.Response.Clear();
                string date = (string)HttpContext.Current.Session["date"];
                context.Response.ClearContent();
                context.Response.ClearHeaders();
                context.Response.Buffer = true;

                // Retrieve additional data
                string address = opera.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
                string academicYear = opera.ExecuteScalar4Command("select acadmicyear from tblcompanymaster where Isselected=1");

                context.Response.ContentType = "application/vnd.ms-excel";
                context.Response.AddHeader("content-disposition", "attachment;filename=AdmissionReport_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xls");
                context.Response.ContentEncoding = Encoding.UTF8;
                context.Response.Charset = "";

                // Write the HTML header for the Excel file
                context.Response.Write("<!DOCTYPE html>");
                context.Response.Write("<html><head><meta charset='utf-8'></head><body>");

                // School Name and Address
                OperationClass operation = new OperationClass();
                string schoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                context.Response.Write("<div align='center' style='font-family:algerian;font-size:20px;font-weight:bold;color:blue;'>" + schoolName.ToUpper() + "</div>");
                context.Response.Write("<div align='center' style='font-family:Calibri;font-size:13px;font-weight:bold;'>" + address.ToUpper() + "</div>");
                context.Response.Write("<div align='center' style='font-family:Arial;font-size:14px;font-weight:bold;color:red;'>" + Convert.ToString(Request.QueryString["Heading"]) + " :- " + date + "</div>");

                // Start the table
                context.Response.Write("<table border='1' cellpadding='5' cellspacing='0' style='font-size:10pt; font-family:Calibri; background:white;'>");

                // Table headers
                context.Response.Write("<tr>");
                context.Response.Write("<th>Sr.No</th>");
                context.Response.Write("<th>Date</th>");
                context.Response.Write("<th>Section</th>");
                context.Response.Write("<th>Standard</th>");
                context.Response.Write("<th>Division</th>");
                context.Response.Write("<th>Admission type</th>");
                context.Response.Write("<th>Student Name</th>");
                context.Response.Write("<th>Receipt No</th>");
                context.Response.Write("<th>Yearly Fees</th>");
                context.Response.Write("<th>Starting Amount</th>");
                context.Response.Write("<th>Concession</th>");
                context.Response.Write("<th>Paid</th>");
                context.Response.Write("<th>Balance</th>");
                context.Response.Write("</tr>");

                // Write table rows
                int count = 1;
                decimal totalFee = 0, paidFee = 0, concession = 0, balance = 0, totalNet = 0;

                foreach (DataRow row in dt.Rows)
                {
                    context.Response.Write("<tr>");
                    context.Response.Write("<td align='center'>" + count + "</td>");
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        string cellValue = row[i].ToString() == "" ? "-" : row[i].ToString();
                        context.Response.Write("<td align='center'>" + cellValue + "</td>");

                        // Accumulate totals for specific columns
                        if (i == 7) totalFee += Convert.ToDecimal(row[i] == DBNull.Value ? 0.00 : row[i]);
                        else if (i == 8) totalNet += Convert.ToDecimal(row[i] == DBNull.Value ? 0.00 : row[i]);
                        else if (i == 9) concession += Convert.ToDecimal(row[i] == DBNull.Value ? 0.00 : row[i]);
                        else if (i == 10) paidFee += Convert.ToDecimal(row[i] == DBNull.Value ? 0.00 : row[i]);
                        else if (i == 11) balance += Convert.ToDecimal(row[i] == DBNull.Value ? 0.00 : row[i]);
                    }
                    context.Response.Write("</tr>");
                    count++;
                }

                // Optionally write totals at the end
                context.Response.Write("<tr>");
                context.Response.Write("<td colspan='8' align='right'><strong>Total:</strong></td>");
                context.Response.Write("<td align='center'>" + totalFee.ToString("0.00") + "</td>");
                context.Response.Write("<Td align='center'>" + totalNet.ToString("0.00") + "</Td>");
                context.Response.Write("<td align='center'>" + concession.ToString("0.00") + "</td>");
                context.Response.Write("<td align='center'>" + paidFee.ToString("0.00") + "</td>");
                context.Response.Write("<td align='center'>" + balance.ToString("0.00") + "</td>");
                context.Response.Write("</tr>");

                // End the table and HTML document
                context.Response.Write("</table>");
                context.Response.Write("</body></html>");

                // End the response
                context.Response.End();
            }

        }
        catch (Exception e)
        {
            throw;
        }
    }
   
}