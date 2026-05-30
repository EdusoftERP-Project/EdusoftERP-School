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

public partial class Reports_StudentregistrationforBus_Dayboarding : System.Web.UI.Page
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
            HttpContext.Current.Session["Access"] = Access;
        }

    }

    [WebMethod]
    public static List<BusinessEntities> Getbusregistration(string Academic_year, string Serialno, string ClassID, string Division)
    {


        List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
        List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
        string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        string sql = "", condition = "";
        DataTable dtbusreg = new DataTable();
        decimal GrandTotal = 0, grandbusmonthly=0;
        try 
        {
            //if (BatchCode != "Select" && BatchCode != "0")
            //{
            //    if (BatchCode.ToLower() != "yyy")
            //    {
            //        condition = " and a.batch_code = '" + BatchCode + "'";
            //    }
            //}
            if (Serialno != "YYY" && Serialno != "0")
            {
                if (Serialno.ToLower() != "yyy")
                {
                    condition += " and e.Serialno = '" + Serialno + "'";
                }
            }
            if (ClassID != "" && ClassID != "0")
            {
                condition += " and a.class_name=ltrim(rtrim('" + ClassID + "'))";
            }
            if (Division != "" && Division != "0" && Division != "null" && Division != "Select" && Division!="YYY")
            {
                condition += " and lower(a.division)='" + Division + "'";
            }

            if (Serialno != "" || Serialno != "0" || Serialno != "select")
            {
              //  if (ClassID == "yyy" || ClassID == "YYY" || ClassID == "0" || ClassID == "Select")
                if (condition!="")
                {
//                    sql = string.Format(@"select distinct convert(varchar,applicant_type) 'Code',a.gr_number,d.Admission_Date,
//upper(surname)+' '+upper(name)+' '+upper(Father_Name) as 'Name',Roman_Keyword+'/'+upper(a.Division)+'/'+upper(a.roll_number) 'Std',b.batchcode 'Batch',
//Source,Destination,Busfee,startmonth,endmonth ,convert(varchar,a.registrationdate,103)registrationdate ,c.Self_Moblie_Number
//from tblStudentRegisterforBus a,tblclassmaster b ,tblstudentmaster c
//where a.class_name=b.class_name and a.applicant_type=student_code and a.division=b.division and a.batch_code=b.BatchCode and a.acadmic_year={0} {1} and  d.Applicant_type!='New' and
// student_code=convert(int,d.Applicant_type) and d.Applicant_type=a.applicant_type and a.class_name=d.Class_Name
//order by  b.batchcode asc", Academic_year, condition);
                    sql = string.Format(@"select distinct convert(varchar,a.applicant_type) 'Code',a.gr_number,Convert(varchar,d.Admission_Date,103) Admission_Date,
upper(c.name) +' '+upper(c.father_name) +' '+upper(c.surname) as 'Name',Roman_Keyword+'/'+upper(a.Division) +'/'+upper(a.roll_number) 'Std',b.batchcode 'Batch',
Source,Destination,Busfee,startmonth,endmonth ,convert(varchar,a.registrationdate,103)registrationdate ,c.Self_Moblie_Number,upper(c.Mother_Mobile_Number)Mother_Mobile_Number,c.Father_Mobile_number,Convert(varchar,a.ServiceStart,103) ServiceStart,a.Totalmonth,
a.Smonth,a.emonth,upper(e.stopname) stopname,a.BFees as 'Totalbusfare',a.BusFee as 'MontlyFare',upper(e.distance)distance,a.Serialno,IsCanceled
from tblStudentRegisterforBus a,tblclassmaster b ,tblstudentmaster c,tbladmissionfeemaster d,tblbusdetailsinfo e
where a.class_name=b.class_name and a.applicant_type=student_code and a.division=b.division and a.batch_code=b.BatchCode and a.acadmic_year={0} {1} and a.batch_code in ({2})
and d.Applicant_type!='New' and a.Serialno=e.Serialno  and
 student_code=convert(int,d.Applicant_type) and d.Applicant_type=a.applicant_type and a.class_name=d.Class_Name and a.Destination=e.stopname and (IsCanceled=0 or IsCanceled is null)   and d.acadmic_year=a.acadmic_year
    and e.acadmic_year=a.acadmic_year
order by  distance asc", Academic_year, condition, BatchCodeList);
                    
                }
                else
                {
                    sql = string.Format(@"select distinct convert(varchar,a.applicant_type) 'Code',a.gr_number,Convert(varchar,d.Admission_Date,103) as Admission_Date,
upper(c.name) +' '+upper(c.father_name) +' '+upper(c.surname) as 'Name',Roman_Keyword+'/'+upper(a.Division) +'/'+upper(a.roll_number) 'Std',b.batchcode 'Batch',
Source,Destination,Busfee,startmonth,endmonth ,convert(varchar,a.registrationdate,103)registrationdate ,c.Self_Moblie_Number,upper(c.Mother_Mobile_Number)Mother_Mobile_Number,c.Father_Mobile_number,Convert(varchar,a.ServiceStart,103) ServiceStart,a.Totalmonth,
a.Smonth,a.emonth,upper(e.stopname) stopname,a.BFees as 'Totalbusfare',a.BusFee  as 'MontlyFare',Upper(e.distance)distance,e.Serialno,IsCanceled
from tblStudentRegisterforBus a,tblclassmaster b ,tblstudentmaster c,tbladmissionfeemaster d,tblbusdetailsinfo e
where a.class_name=b.class_name and a.applicant_type=student_code and a.division=b.division and a.batch_code=b.BatchCode and a.acadmic_year={0}{4} and a.batch_code in ({5})
 and d.Applicant_type!='New' and a.Serialno COLLATE DATABASE_DEFAULT =e.Serialno COLLATE DATABASE_DEFAULT and 
 student_code=convert(int,d.Applicant_type) and d.Applicant_type=a.applicant_type and a.class_name=d.Class_Name and a.Destination=e.stopname and (IsCanceled=0 or IsCanceled is null)
order by  distance asc", Academic_year, Serialno, ClassID, Division,condition, BatchCodeList);
                }
                dtbusreg = opration.GetTable4Command(sql);

                HttpContext.Current.Session["dtbusregistration"] = dtbusreg;
                if (dtbusreg.Rows.Count > 0)
                {
                    Int32 count = 1;
                    foreach (DataRow row in dtbusreg.Rows)
                    {
                        BusinessEntities bussiness = new BusinessEntities();
                        bussiness.UserCount = count ;
                        bussiness.strClass = Convert.ToString(row["STD"]);
                        bussiness.BatchCode = Convert.ToString(row["Batch"]);
                        bussiness.Date = Convert.ToString(row["Admission_Date"]);
                        bussiness.Name = Convert.ToString(row["Name"]);
                        bussiness.StudentCode = Convert.ToString(row["Code"]).Trim();
                        bussiness.Date = Convert.ToString(row["Admission_Date"]).Trim();
                        bussiness.Destination = Convert.ToString(row["stopname"]);
                        bussiness.TotalBatchFee = Convert.ToDecimal(row["Totalbusfare"]);
                        bussiness.TotalFeeNEW = Convert.ToDecimal(row["MontlyFare"]);
                        grandbusmonthly += Convert.ToDecimal(row["MontlyFare"] == DBNull.Value ? 0 : row["MontlyFare"]);
                        bussiness.monthfee = grandbusmonthly;
                        bussiness.CreditPoint = Convert.ToString(row["distance"] == DBNull.Value ? 0 : row["distance"]);
                        bussiness.Remark1 = Convert.ToString(row["emonth"] == DBNull.Value ? 0 : row["emonth"]);
                        bussiness.Remarks = Convert.ToString(row["Smonth"] == DBNull.Value ? 0 : row["Smonth"]);
                        bussiness.Present = Convert.ToString(row["Serialno"] == DBNull.Value ? 0 : row["Serialno"]);
                        bussiness.School = Convert.ToString(row["ServiceStart"] == DBNull.Value ? 0 : row["ServiceStart"]);
                          bussiness.tablename = Convert.ToString(row["Totalmonth"]==DBNull.Value  ?  0 :row["Totalmonth"]);
                       // bussiness.MenuName = Convert.ToString(row["Totalmonth"] == DBNull.Value ? 0 : row["Totalmonth"] == null ? 0 : row["Totalmonth"] == "Select" ? 0 : row["Totalmonth"]);
                        GrandTotal += Convert.ToDecimal(row["Totalbusfare"] == DBNull.Value ? 0 : row["Totalbusfare"]);
                        bussiness.GrandTotal = GrandTotal;
                        //bussiness.Source = Convert.ToString(row["source"]);
                        bussiness.ContactNo = Convert.ToString(Convert.ToString(row["Self_Moblie_Number"]) );
                        bussiness.FatherMobile = Convert.ToString(Convert.ToString(row["Mother_Mobile_Number"]) );
                        bussiness.MotherMobile = Convert.ToString(Convert.ToString(row["Father_Mobile_number"]) );
                        count++;
                        bussiness.IsCencelled = Convert.ToBoolean(row["IsCanceled"]);
                        ilist.Add(bussiness);
                    
                    }
                }
            }

        }
        catch (Exception ex )
        {
        }


        return ilist;
    }

    [WebMethod]
    public static void ViewFile()
    {
        try
        {
            OperationClass operation = new OperationClass();
            Reports_StudentregistrationforBus_Dayboarding busreport = new Reports_StudentregistrationforBus_Dayboarding();
            DataTable dtadmission = (DataTable)HttpContext.Current.Session["dtbusregistration"];
            //-= operation.createhtmlFeecol(dtadmission, "FeeCollectionRegister", "Fee Collection Register", 0);
            busreport.createhtmlFeecol(dtadmission, "Studentbusregister", "Student Bus Register", 0);
        }
        catch (Exception)
        {
            throw;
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
            decimal TotalPaid = 0, amount = 0, Tuition = 0, Term = 0, Cheque = 0, Cash = 0,   TotalFee=0;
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
                sb.Append("<Td align='center'><B>Student Code</B></Td>");
                sb.Append("<Td align='center'><B>Standard/Division</B></Td>");
                sb.Append("<Td align='center'><B>Student Name</B></Td>");
                sb.Append("<Td align='center'><B>Contact No.</B></Td>");
                sb.Append("<Td align='center'><B>Date Of Admission</B></Td>");
                sb.Append("<Td align='center'><B>BUS SERVICE START DATE</B></Td>");
                sb.Append("<Td align='center'><B>BUS SERVICE PERIOD</B></Td>");
                sb.Append("<Td align='center'><B>TOTAL MONTH</B></Td>");
                sb.Append("<Td align='center'><B>STOP NAME</B></Td>");
                sb.Append("<Td align='center'><B>DISTANCE FROM SCHOOL</B></Td>");
                sb.Append("<Td align='center'><B>MONTHLY BUS FARE</B></Td>");
                sb.Append("<Td align='center'><B>TOTAL BUS FARE</B></Td>");
                sb.Append("<Td align='center'><B>BUS SERIAL NO.</B></Td>");
                
               
                sb.Append("</TR>");

                foreach (DataRow row in dt.Rows)
                {
                    sb.Append("<TR>");
                    //sb.Append("<Td align='center'><b>" + row["Sr.No"] + "</b>");
                    sb.Append("<Td align='left'>" + count + "</b>");
                    sb.Append("<Td align='left'>" + row["Code"] );
                    sb.Append("<Td align='center'>" + row["Std"] );
                    sb.Append("<Td align='left'>" + row["Name"] );
                    sb.Append("<Td align='right'>" + row["Self_Moblie_Number"] );
                    sb.Append("<Td align='center'>" + row["Admission_Date"] );
                    sb.Append("<Td align='center'>" + row["ServiceStart"] );
                    sb.Append("<Td align='center'>" + row["Smonth"] + "-" + row["emonth"] );
                    sb.Append("<Td align='center'>" + row["Totalmonth"] );
                    sb.Append("<Td align='center'>" + row["Destination"] );

                    sb.Append("<Td align='center'>" + row["distance"] );
                    sb.Append("<Td align='left'>" + row["MontlyFare"] );
                    sb.Append("<Td align='right'>" + row["Totalbusfare"] );
                    sb.Append("<Td align='right'>" + row["Serialno"] );



                    TotalFee += Convert.ToDecimal(row["MontlyFare"]);
                    TotalPaid += Convert.ToDecimal(row["Totalbusfare"]);
                    sb.Append("</TR>");
                    count++;
                }

                sb.Append("<TR>");
                sb.Append("<Td align='center' colspan='11'><b>Total</b></Td>");
                //sb.Append("<Td align='right'><b>" + count + "</b></Td>");
                sb.Append("<Td align='right'><b>" + TotalFee + "</b></Td>");
                sb.Append("<Td align='right'><b>" + TotalPaid + "</b></Td>");
                
                sb.Append("</TR>");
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
    public static string GetAcadmicyear()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        DataTable dt = new DataTable();

        string qry = string.Format(@"select CompanyCode,acadmicyear,Isselected from tblcompanymaster ORDER BY CompanyCode desc;");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }
    [WebMethod]
    public static List<BusinessEntities> GetStandard()
    {
        List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
        List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
        string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string sql = string.Format("select Batch_for from tblBatchmaster where acadmic_year={0} and BatchCode in ({1})", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCodeList);
            DataTable dtstandard = operation.GetTable4Command(sql);
            for (int i = 0; i < dtstandard.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();
                business.ClassFor = Convert.ToString(dtstandard.Rows[i]["Batch_for"]);
                ilist.Add(business);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;


    }

    [WebMethod]
    public static List<BusinessEntities> GetDivision(string classname)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select distinct batchcode,Class_Name,division,class_id from tblclassmaster where  Class_Name='{0}' and acadmic_year={1}",  classname, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    business.strClass = Convert.ToString(rows["Class_Name"]).ToUpper();
                    business.Class = Convert.ToInt32(rows["class_id"]);
                    business.Division = Convert.ToString(rows["division"]).ToUpper();
                    business.BatchCode = Convert.ToString(rows["batchcode"]).ToUpper();
                    ilist.Add(business);
                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }
    [WebMethod]
    public static List<BusinessEntities> getbus(string year)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string sql = string.Format("select distinct RTORegistrationNo,Serialno from tblbusdetailsinfo where Acadmic_year={0} order by Serialno ",Convert.ToInt16(year));
            DataTable dtstandard = operation.GetTable4Command(sql);
            for (int i = 0; i < dtstandard.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();
                business.ClassFor = Convert.ToString(dtstandard.Rows[i]["Serialno"]);
                ilist.Add(business);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;


    }


}