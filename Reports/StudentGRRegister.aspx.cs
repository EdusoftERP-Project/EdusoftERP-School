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

public partial class Document_StudentGRRegister : System.Web.UI.Page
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
            HttpContext.Current.Session["GI"] = GroupID;
            HttpContext.Current.Session["GN"] = GroupName;
            HttpContext.Current.Session["Year"] = Year;
            HttpContext.Current.Session["Sname"] = Sname;
            HttpContext.Current.Session["trust"] = trust;
            HttpContext.Current.Session["Access"] = Access;
        }

        if (Request.QueryString["Name"] == "GRRegister")
        {
            NormalExcelFileGr("0");
        }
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


    [WebMethod]
    public static List<BusinessEntities> Getstudentstatus(string batchcode, string gender, string birthdate, string checkbox, string ClassID, string Division)
    {
        OperationClass operation = new OperationClass();
        DataTable dtmain = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        DataTable dtmain1 = new DataTable();
        try
        {
            string condition = "";
            if (batchcode != "")
            {

                if (batchcode.Trim().ToUpper() != "SELECT" && batchcode.Trim().ToUpper() != "YYY")
                {
                    condition += " and a.class_name in(select distinct batch_for from tblbatchmaster where rtrim(ltrim(lower(batchcode)))='" + batchcode.ToLower().Trim() + "'  and acadmic_year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                }
                else
                {
                    condition += " and a.class_name in(select distinct batch_for from tblbatchmaster where  acadmic_year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
                }
            }
            if (ClassID != "" && ClassID != "0" && ClassID.ToUpper() != "YYY")
            {
                condition += " and a.class_name=ltrim(rtrim('" + ClassID+"'))";
            }

            if (Division != "" && Division != "0" && Division != "null" && Division.ToLower() != "select" && Division.ToUpper() != "YYY" )
            {
                condition += " and lower(a.division)='" + Division + "'";
            }
            if (gender != "")
            {
                if (gender.Trim().ToUpper() != "YYY")
                {
                    condition += " and lower(b.Gender) = '" + gender.ToLower() + "'";
                }
            }
            DateTime datestart = new DateTime();
            if (birthdate != "" && birthdate != "dd/mm/yyyy" && birthdate != "null")
            {

                datestart = DateTime.ParseExact(birthdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                birthdate = datestart.ToString("MM/dd/yyyy");

                condition += " and  DATEDIFF(d,convert(varchar,b.Birth_date,101),'" + birthdate + "')>=0";


            }
            string columnname = "";
            if (checkbox != "")
            {
                string[] val = checkbox.Split(',');
                if (val.Length > 0)
                    foreach (string ss in val)
                        switch (ss)
                        {
                            case "1":
                                if (columnname == "")
                                  //  columnname += " d.Roman_Keyword+'/'+d.division AS BatchCode,d.Roman_Keyword+'/'+d.division AS Standard, a.roll_number RN,a.applicant_type as code";
                                    columnname += "a.roll_number RN";
                                
                                else
                                    columnname += "a.roll_number RN";
                                break;
                            case "2":
                                if (columnname == "")
                                    columnname += " d.Roman_Keyword+'/'+d.division AS BatchCode,Convert(int,replace(ltrim(replace(a.GR_Number,'0',' ')),' ','0')) as GR_Numbers ";
                                else
                                    columnname += ",Convert(int,replace(ltrim(replace(b.GR_Number,'0',' ')),' ','0') )as GR_Numbers ";
                                break;
                            case "3":
                                if (columnname == "")
                                    columnname += " d.Roman_Keyword+'/'+d.division AS BatchCode, upper(b.Name) +' '+upper(b.Father_Name)+' '+ upper(b.Surname) as 'Name'";
                                else
                                    columnname += ", upper(b.Name) +' '+upper(b.Father_Name)+' '+ upper(b.Surname) as 'Full Name'";
                                break;
                            case "4":
                                if (columnname == "")
                                    columnname += " d.Roman_Keyword+'/'+d.division AS BatchCode, upper(b.Mother_Name) 'Mother Name'";
                                else
                                    columnname += ", upper(b.Mother_Name) 'Mother Name'";
                                break;
                            case "5":
                                if (columnname == "")
                                    columnname += " d.Roman_Keyword+'/'+d.division AS BatchCode,case when isnull(Sub_Caste,'')='' then upper(isnull(Caste,'')) else upper(isnull(Caste,''))+'-'+upper(isnull(Sub_Caste,'')) end 'Caste'";
                                else
                                    columnname += ",case when isnull(Sub_Caste,'')='' or upper(isnull(Sub_Caste,''))='NULL' then ltrim(upper(isnull(Caste,''))) else ltrim(upper(isnull(Caste,'')))+'-'+ltrim(upper(isnull(Sub_Caste,''))) end 'Caste'";
                                break;
                            case "6":
                                if (columnname == "")
                                    columnname += " d.Roman_Keyword+'/'+d.division AS BatchCode, upper(Birth_Place) 'Birth Place'";
                                else
                                    columnname += ", upper(Birth_Place) 'Birth Place'";
                                break;
                            case "7":
                                if (columnname == "")
                                    columnname += " d.Roman_Keyword+'/'+d.division AS BatchCode, convert(varchar,b.Birth_date,103) 'Birth Date'";
                                else
                                    columnname += ", convert(varchar,b.Birth_date,103) 'Birth Date'";
                                break;
                            case "8":
                                if (columnname == "")
                                    columnname += " d.Roman_Keyword+'/'+d.division AS BatchCode, upper(School_Name) 'Last Attended School'";
                                else
                                    columnname += ", upper(School_Name) 'Last Attended School'";
                                break;
                            case "9":
                                if (columnname == "")
                                    columnname += " d.Roman_Keyword+'/'+d.division AS BatchCode, upper(Board_Code) 'Last Attended Board'";
                                else
                                    columnname += ", upper(Board_Code) 'Last Attended Board'";
                                break;
                            case "10":
                                if (columnname == "")
                                    columnname += " d.Roman_Keyword+'/'+d.division AS BatchCode, convert(varchar,a.admission_date,106) 'Admission Date'";
                                else
                                    columnname += ", convert(varchar,a.admission_date,106) 'Admission Date'";
                                break;
                            case "11":
                                if (columnname == "")
                                    columnname += " d.Roman_Keyword+'/'+d.division AS BatchCode, d.Roman_Keyword+'/'+d.division 'Std-Div'";
                                else
                                    columnname += ", d.Roman_Keyword+'/'+d.division 'Std-Div'";
                                break;
//                            case "11":
//                                if (columnname == "")
//                                    columnname += " d.Roman_Keyword+'/'+d.division AS BatchCode, upper(Std)+'-'+upper(c.Stream) 'Stream'";
//                                else
//                                {
//                                    columnname += @",Std =(
//select s1.batch_for from tblbatchmaster s1
//where s1.batch_for=(select distinct a1.class_name from tbladmissionfeemaster a1
//where isnull(a1.iscancelled,0)=0
//group by a1.applicant_type,a1.class_name,a1.acadmic_year
//having a1.acadmic_year=(select distinct min(a2.acadmic_year) from tbladmissionfeemaster a2 where 
//a2.applicant_type=a.applicant_type) and a1.applicant_type=a.applicant_type))";
//                                    //columnname += ", upper(Batch_for)+'-'+upper(c.Stream) 'Std'";
//                                }
//                                break;
                            case "12":
                                if (columnname == "")
                                    columnname += " d.Roman_Keyword+'/'+d.division AS BatchCode, student_code 'Student Code'";
                                else
                                    columnname += ", student_code 'Student Code'";
                                break;

                            case "13":
                                if (columnname == "")
                                    columnname += " BatchCode, Res_Address 'Res Address'";
                                else
                                    columnname += ", upper(Res_Address) 'Res Address'";
                                break;
                            case "14":
                                if (columnname == "")
                                    columnname += "  d.Roman_Keyword+'/'+d.division AS BatchCode,Self_Moblie_Number 'Contact No'";
                                else
                                    columnname += ", Self_Moblie_Number 'Contact No'";
                                break;
                            case "15":
                                if (columnname == "")
                                    columnname += "  d.Roman_Keyword+'/'+d.division AS BatchCode, isnull(NameAsPerAdhaarCard,'') 'Name As Per Adhaar Card' ";
                                else
                                    columnname += ", case when  isnull(NameAsPerAdhaarCard,'')='' then '-' when NameAsPerAdhaarCard='NULL' then '-' else upper(NameAsPerAdhaarCard) end  'Name As Per Adhaar Card' ";
                                break;
                            case "16":
                                if (columnname == "")
                                    columnname += "  d.Roman_Keyword+'/'+d.division AS BatchCode, isnull(aadharcard,'') 'Adhaar No' ";
                                else
                                    columnname += ", case when  isnull(aadharcard,'')='' then '-' when aadharcard='NULL' then '-' else aadharcard end  'Adhaar No' ";
                                break;
                            case "17":
                                if (columnname == "")
                                    columnname += "  d.Roman_Keyword+'/'+d.division AS BatchCode, isnull(uid,'') 'Saral ID No' ";
                                else
                                    columnname += ", case when  isnull(uid,'')='' then '-' when uid='NULL' then '-' else uid end  'Saral ID No' ";
                                break;
                            case "18":
                                if (columnname == "")
                                    columnname += " d.Roman_Keyword+'/'+d.division AS BatchCode, upper(Nationality) 'Nationality'";
                                else
                                    columnname += ", upper(Nationality) 'Nationality'";
                                break;
                            case "19":
                                if (columnname == "")
                                    columnname += " d.Roman_Keyword+'/'+d.division AS BatchCode, upper(District) 'District'";
                                else
                                    columnname += ", upper(District) 'District'";
                                break;
                            case "20":
                                if (columnname == "")
                                    columnname += " d.Roman_Keyword+'/'+d.division AS BatchCode, upper(Religion) 'Religion'";
                                else
                                    columnname += ", upper(Religion) 'Religion'";
                                break;
                            case "21":
                                if (columnname == "")
                                    columnname += " d.Roman_Keyword+'/'+d.division AS BatchCode, 'INDIA' 'Country'";
                                else
                                    columnname += ", 'INDIA' 'Country'";
                                break;
                            case "22":
                                if (columnname == "")
                                    columnname += " d.Roman_Keyword+'/'+d.division AS BatchCode, upper(Taluka) 'Taluka'";
                                else
                                    columnname += ", upper(Taluka) 'Taluka'";
                                break;
                            case "23":
                                if (columnname == "")
                                    columnname += " d.Roman_Keyword+'/'+d.division AS BatchCode, upper(State) 'State'";
                                else
                                    columnname += ", upper(State) 'State'";
                                break;
                            case "24":
                                if (columnname == "")
                                    columnname += " d.Roman_Keyword+'/'+d.division AS BatchCode, upper(APAAR_ID_NO) 'Aapar'";
                                else
                                    columnname += ", upper(APAAR_ID_NO) 'Aapar'";
                                break;
                            case "25":
                                if (columnname == "")
                                    columnname += " d.Roman_Keyword+'/'+d.division AS BatchCode, upper(PEN) 'PAN'";
                                else
                                    columnname += ", upper(PEN) 'PAN'";
                                break;
                        }
            }
            else
                columnname = @" BatchCode,Roman_Keyword+'/'+division class,a.roll_number RN,student_code Code,
b.name+' '+b.father_name+' '+b.surname as 'Name',b.GR_Number 'GR',convert(varchar,b.Birth_date,103) 'Birth Date' ,Self_Moblie_Number 'Mobile No',Res_Address 'Res Address',School_Name 'School Name' ";

            //DataTable dtadmission = operation.GetTable4Command(
            //         string.Format(@"select distinct a.batch_code,{2} from tblstudentmaster b,tbladmissionfeemaster a,tblbatchmaster c,tblclassmaster d where ltrim(rtrim(a.class_name))=ltrim(rtrim(d.class_name)) and a.batch_code=c.batchcode and  a.batch_code=d.batchcode and  a.Applicant_type = convert(varchar,b.student_code) and lower(Applicant_type)!='new' and isnull(iscancelled,0)=0 and a.division=d.division and a.acadmic_year={0}  {1} order by a.roll_number", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, columnname));
            List<BusinessEntities> sectionBatchListfsdf = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodessfsf = sectionBatchListfsdf.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeListsdd = "'" + string.Join("','", batchCodessfsf) + "'";

            DataTable dtadmission = operation.GetTable4Command(                    
            string.Format(@"select distinct a.batch_code,{2} from tblstudentmaster b,tbladmissionfeemaster a,tblbatchmaster c,tblclassmaster d where ltrim(rtrim(a.class_name))=ltrim(rtrim(d.class_name)) and a.batch_code=c.batchcode and  a.batch_code=d.batchcode and  a.Applicant_type = convert(varchar,b.student_code) and lower(Applicant_type)!='new' and isnull(iscancelled,0)!=1 and a.division=d.division and a.acadmic_year={0} and a.batch_code in ({3})  {1} order by a.roll_number", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, columnname, BatchCodeListsdd));


            DataTable dtdetail = operation.GetTable4Command(string.Format(@"select distinct applicant_type, upper(ltrim(rtrim(b.name))+' '+ltrim(rtrim(b.father_name))+' '+ltrim(rtrim(b.surname))) 'Name' ,upper(isnull(ltrim(rtrim(a.mother_name)),'')) 'Mother Name',
c.Roman_Keyword+'/'+a.division std, a.class_name,a.roll_number RN ,convert(varchar,a.admission_date,106) 'Admission Date',a.gr_number GR_Numbers,Batch_Code,
case when isnull(Sub_Caste,'')='' then upper(isnull(Caste,'')) else upper(isnull(Caste,''))+'-'+upper(isnull(Sub_Caste,'')) end 'Caste',
isnull(convert(varchar,Mother_Mobile_Number),'')+' / '+isnull(convert(varchar,Father_Mobile_number),'')+ ' / ' + isnull(convert(varchar,Self_Moblie_Number),'') Contact,upper(b.Birth_Place) Birth_Place,convert(varchar,b.Birth_date,106) Birth_date,isnull(NameAsPerAdhaarCard,'-') NameAsPerAdhaarCard
from tbladmissionfeemaster a,tblstudentmaster b,tblclassmaster c
where a.applicant_type=convert(varchar,b.student_code) and a.acadmic_year=c.acadmic_year and isnull(iscancelled,0)=0 and a.batch_code=c.batchcode and 
a.class_name=c.class_name and a.division=c.division and lower(Applicant_type)!='new' and ISNULL(IsCancelled,0)!=1 and a.acadmic_year={0} and a.batch_code in ({2}) {1} order by a.Batch_Code,a.roll_number",
                                                Convert.ToInt32(HttpContext.Current.Session["year"]),condition, BatchCodeListsdd));
            if (dtadmission.Rows.Count > 0)
            {
                dtmain.Columns.AddRange(new DataColumn[]
                    {
                    new DataColumn("SR NO"),         new DataColumn("Name"),
                    new DataColumn("Mother Name"),       new DataColumn("Standard"),    //3    
                    new DataColumn("Roll No"),      new DataColumn("GR No"),//5
                    new DataColumn("Admission") ,new DataColumn("Caste"),    //7
                    new DataColumn("Place of Birth"),      new DataColumn("Date of Birth"),//9
                    new DataColumn("Contact No") ,new DataColumn("NameAsPerAdhaarCard"),
                    });
                DataView dvstudentwise = new DataView();
                DataView dvfilter = new DataView(dtdetail);
                int counts = 1;
                DataTable dt = dvfilter.ToTable(true, "applicant_type", "Batch_Code", "class_name");
                foreach (DataRow rows in dt.Rows)
                {
                    if (Convert.ToString(batchcode).ToUpper() != "YYY" && Convert.ToString(ClassID) != "0")
                        dvstudentwise = new DataView(dtdetail, " applicant_type='" + Convert.ToString(rows["applicant_type"]) + "' and Batch_Code='" + batchcode + "' and class_name='" + ClassID + "' ", "RN", DataViewRowState.OriginalRows);
                    else
                        dvstudentwise = new DataView(dtdetail, " applicant_type='" + Convert.ToString(rows["applicant_type"]) + "' ", "RN", DataViewRowState.OriginalRows);
                    DataRow row = dtmain.NewRow();
                    
                    foreach (DataRow rr in dvstudentwise.ToTable().Rows)
                    {
                        row[0] = counts++; row[1] = rr["Name"];
                        row[2] = rr["Mother Name"]; row[3] = rr["std"]; row[4] = rr["RN"];
                        row[5] = rr["GR_Numbers"]; row[6] = rr["Admission Date"]; row[7] = rr["Caste"];
                        row[8] = rr["Birth_Place"]; row[9] = rr["Birth_date"]; row[10] = rr["Contact"]; row[11] = rr["NameAsPerAdhaarCard"];
                    }
                    dtmain.Rows.Add(row);
                }

                DataTable data = new DataTable();
                data = dtadmission.Clone();
                int cnt = 0;
                foreach (DataRow row in dtadmission.Rows)
                {

                    BusinessEntities bussiness = new BusinessEntities();
                    //bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                    bussiness.strClass = Convert.ToString(ClassID).ToUpper();
                    if (checkbox != "")
                    {
                        string[] val = checkbox.Split(',');
                        if (val.Length > 0)
                            foreach (string ss in val)
                                switch (ss)
                                {
                                    case "1":
                                        bussiness.RollNumber = Convert.ToInt32(row["RN"]);
                                        break;
                                    case "2":
                                        bussiness.GRNumber = Convert.ToString(row["GR_Numbers"]);
                                        break;
                                    case "3":
                                        bussiness.Name = Convert.ToString(row["Full Name"]);
                                        break;
                                    case "4":
                                        bussiness.MotherName = Convert.ToString(row["Mother Name"]);
                                        break;
                                    case "5":
                                        bussiness.Caste = Convert.ToString(row["Caste"]);
                                        break;
                                    case "6":
                                        bussiness.BirthPlace = Convert.ToString(row["Birth Place"]);
                                        break;
                                    case "7":
                                        bussiness.BirthDate = Convert.ToString(row["Birth Date"]);
                                        break;
                                    case "8":
                                        //bussiness.School = Convert.ToString(row["School Name"] == "" ? "-" : row["School Name"] == "null" ? "-" : row["School Name"]);
                                        bussiness.School = Convert.ToString(row["Last Attended School"]);
                                        break;
                                    case "9":
                                        bussiness.Board = Convert.ToString(row["Last Attended Board"]);
                                        break;
                                    case "10":
                                        bussiness.Date = Convert.ToString(row["Admission Date"]);
                                        break;
                                    case "11":
                                        bussiness.strClass = Convert.ToString(row["Std-Div"]);
                                        break;

                                    case "12":
                                        bussiness.StudentCode = Convert.ToString(row["Student Code"]);
                                        break;
                                    case "13":
                                        bussiness.Address = Convert.ToString(row["Res Address"]);
                                        break;
                                    case "14":
                                        bussiness.SelfMobile = Convert.ToString(row["Contact No"]);
                                        break;
                                    case "15":
                                        if (Convert.ToString(row["Name As Per Adhaar Card"]) == "NULL")
                                        {
                                            bussiness.Name1 = "-";
                                        }
                                        else
                                        {
                                            bussiness.Name1 = Convert.ToString(row["Name As Per Adhaar Card"]);
                                        }
                                        break;
                                    case "16":
                                        if (Convert.ToString(row["Adhaar No"]) == "NULL")
                                        {
                                            bussiness.TOBMinMarks = "-";
                                        }
                                        else
                                        {
                                            bussiness.TOBMinMarks = Convert.ToString(row["Adhaar No"]);
                                        }
                                        break;

                                    case "17":
                                        if (Convert.ToString(row["Saral ID No"]) == "NULL")
                                        {
                                            bussiness.Uid = "-";
                                        }
                                        else
                                        {
                                            bussiness.Uid = Convert.ToString(row["Saral ID No"]);
                                        }
                                        break;


                                    case "18":
                                        if (Convert.ToString(row["Nationality"]) == "NULL")
                                        {
                                            
                                            bussiness.NativeAddress = "-";
                                        }
                                        else
                                        {
                                            bussiness.NativeAddress = Convert.ToString(row["Nationality"]);
                                        }
                                        break;
                                    case "19":
                                        if (Convert.ToString(row["District"]) == "NULL")
                                        {
                                            bussiness.DriverName = "-";
                                        }
                                        else
                                        {
                                            bussiness.DriverName = Convert.ToString(row["District"]);
                                        }
                                        break;
                                    case "20":
                                        if (Convert.ToString(row["Religion"]) == "NULL")
                                        {
                                            bussiness.RailNative = "-";
                                        }
                                        else
                                        {
                                            bussiness.RailNative = Convert.ToString(row["Religion"]);
                                        }
                                        break;
                                    case "21":
                                        if (Convert.ToString(row["Country"]) == "NULL")
                                        {
                                            bussiness.LocalAddress= "-";
                                        }
                                        else
                                        {
                                            bussiness.LocalAddress = Convert.ToString(row["Country"]);
                                        }
                                        break;
                                    case "22":
                                        if (Convert.ToString(row["Taluka"]) == "NULL")
                                        {
                                            bussiness.NoteBookName = "-";
                                        }
                                        else
                                        {
                                            bussiness.NoteBookName = Convert.ToString(row["Taluka"]);
                                        }
                                        break;
                                    case "23":
                                        if (Convert.ToString(row["State"]) == "NULL")
                                        {
                                            bussiness.Other_G_Name= "-";
                                        }
                                        else
                                        {
                                            bussiness.Other_G_Name = Convert.ToString(row["State"]);
                                        }
                                        break;
                                    case "24":
                                        if (Convert.ToString(row["Aapar"]) == "NULL")
                                        {
                                            bussiness.Other_G_Tele = "-";
                                        }
                                        else
                                        {
                                            bussiness.Other_G_Tele = Convert.ToString(row["Aapar"]);
                                        }
                                        break;
                                    case "25":
                                        if (Convert.ToString(row["PAN"]) == "NULL")
                                        {
                                            bussiness.AdditionalFeeTypeStr = "-";
                                        }
                                        else
                                        {
                                            bussiness.AdditionalFeeTypeStr = Convert.ToString(row["PAN"]);
                                        }
                                        break;
                                }
                    }
                    else
                    {
                        bussiness.GRNumber = Convert.ToString(row["GR"]);
                        bussiness.StudentCode = Convert.ToString(row["code"]);
                        bussiness.Name = Convert.ToString(row["Name"]);
                        bussiness.Address = Convert.ToString(row["Res Address"]);
                        bussiness.SelfMobile = Convert.ToString(row["Contact No"]);
                        //bussiness.School = Convert.ToString(row["School Name"] == "" ? "-" : row["School Name"] == "null" ? "-" : row["School Name"]);
                        bussiness.BirthDate = Convert.ToString(row["Birth Date"]);
                        bussiness.RollNumber = Convert.ToInt32(row["RN"]);
                        //bussiness.strClass = Convert.ToString(row[""]);
                        bussiness.Date = Convert.ToString(row["Admission Date"]);
                        bussiness.Board = Convert.ToString(row["Last Attended Board"]);
                        bussiness.Caste = Convert.ToString(row["Caste"]);
                        bussiness.MotherName = Convert.ToString(row["Mother Name"]);
                        bussiness.BirthPlace = Convert.ToString(row["Birth Place"]);
                        //  bussiness.strClass = Convert.ToString(row["std"]);
                    }
                    data.ImportRow(row);
                    ilist.Add(bussiness);
                   
                }
                DataTable dtview = data;

               // data = dtview.DefaultView.ToTable(true, "RN", "Name", "Mother Name", "Standard", "GR_Numbers", "Admission Date");

                DataTable dta = dtmain.DefaultView.ToTable(true, "SR NO", "Name", "Mother Name", "Caste", "Place of Birth", "Date of Birth", "Contact No", "Standard", "Roll No", "GR No", "Admission", "NameAsPerAdhaarCard");

                    //dtmain1.DefaultView.ToTable(true, "RN", "Name", "Mother Name", "GR_Numbers", "Admission Date", "Contact No");
                //save datatable for download
               // HttpContext.Current.Session["dt"] = dta;
                HttpContext.Current.Session["dt"] = dtadmission;
            }

        }
        catch (Exception)
        {
            return null;
        }
        return ilist;
    }

    public static string CreateWordFile(DataTable dt,string batchcode)
    {
        OperationClass operation = new OperationClass();
        try
        {

            string dataLogo = "";
            string path = HttpContext.Current.Server.MapPath("../Images/Picture3.png");
            using (FileStream fs = new FileStream(path, FileMode.Open))
            {
                byte[] byt = new byte[fs.Length];
                fs.Read(byt, 0, (int)fs.Length);
                dataLogo = HexEncoding.ToString(byt);
            }

            StringBuilder strmomreport = new StringBuilder();
            strmomreport.Append(@"{\rtf1");
            strmomreport.Append(@"{\fonttbl{\fswiss verdana;}}{\colortbl;\red0\green0\blue0;\red0\green0\blue255;");
            strmomreport.Append(@"\red0\green255\blue255;\red0\green255\blue0;");
            strmomreport.Append(@"\red255\green0\blue255;\red255\green0\blue0;");
            strmomreport.Append(@"\red255\green255\blue0;\red255\green255\blue255;}");
            strmomreport.Append(@"{\info{\title Sample RTF Document}{\author Microsoft Developer Support}}");

            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            strmomreport.Append(@"{\pict\wmetafile8\picw170\pich60\picscalex60\picscaley40\picwgoal1979\pichgoal2399\brdrs " + dataLogo + @" }\tab");
            if (dt.Columns.Count < 6)
                strmomreport.Append(@"\fs28  \b " + SchoolName.ToUpper() + @"\b0 \cf0\qj");
            else
                strmomreport.Append(@"\fs28\tab \b " + SchoolName.ToUpper() + @"\b0 \cf0\qj");
            string Address = operation.ExecuteScalar4Command("select upper(address) from tblcompanymaster where Isselected=1");
            strmomreport.Append(@"\par \fs18 \b " + Address + @"\b0 \cf0\qc");
            if (dt.Columns.Count < 6)
                strmomreport.Append(@"\par \fs18 \b ________________________________________________________________\cf0\ql");
            else
                strmomreport.Append(@"\par \fs18 \b _________________________________________________________________\cf0\ql");

            strmomreport.Append(@"\par");

            strmomreport.Append(@"\par\fs18\ul \b STUDENT GR REGISTER \b0 \ul0\cf0\qc");
            strmomreport.Append("");

            if (Convert.ToString(batchcode).ToUpper() != "YYY")
            {
                strmomreport.Append(@"\par\par\fs18 STANDARD: " + dt.Rows[0]["Standard"].ToString() + @"\tab\tab");
            }
            strmomreport.Append(@"\par");
            strmomreport.Append(@"\par");

            strmomreport.Append(@"{");

            strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");

            int width = 0;
            for (int o = 0; o < dt.Columns.Count; o++)
            {
                switch (dt.Columns[o].ColumnName.ToLower())
                {
                    case "GR_Numbers":
                        width = 600;
                        break;
                    //case "code":
                    case "rn":
                        width = 400;
                        break;
                    case "contact no":
                    case "birth date":
                    case "admission date":
                    case "Standard":
                        width = 1300;
                        break;
                    //case "res address":
                    case "Name":
                        width = 25000;
                        break;
                    //case "last attended school":
                    //    width = 2500;
                    //    break;
                    //case "last attended board":
                    //case "birth place":
                    //    width = 1450;
                    //    break;
                    case "mother name":
                    //case "caste":
                        width = 1200;
                        break;
                }
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth" + width + @"\clshdrawnil\trowd\trautofit1\cellx" + (o) + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            }

            strmomreport.Append(@"}");
            strmomreport.Append(@"{");

            for (int o = 0; o < dt.Columns.Count; o++)
                strmomreport.Append(@"\fs18 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1 " + dt.Columns[o].ColumnName + @"\b0\cell\qc");

            strmomreport.Append(@"}");

            for (int k = 0; k < dt.Rows.Count; k++)
            {
                strmomreport.Append(@"{");
                strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                for (int o = 0; o < dt.Columns.Count; o++)
                {
                    switch (dt.Columns[o].ColumnName.ToLower())
                    {
                        case "GR_Numbers":
                            width = 600;
                            break;
                        //case "code":
                        case "rn":
                            width = 400;
                            break;
                        case "contact no":
                        case "birth date":
                        case "admission date":
                        case "Standard":
                            width = 1300;
                            break;
                        //case "res address":
                        case "Name":
                            width = 25000;
                            break;
                        //case "last attended school":
                        //    width = 2500;
                        //    break;
                        //case "last attended board":
                        //case "birth place":
                        //    width = 1450;
                        //    break;
                        case "mother name":
                            //case "caste":
                            width = 1200;
                            break;
                    }
                    strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth" + width + @"\clshdrawnil\cellx" + (o) + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                }

                strmomreport.Append(@"\row }");

                strmomreport.Append(@"{");
                strmomreport.Append(@"\trowd\intbl\clvertalt\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");

                for (int o = 0; o < dt.Columns.Count; o++)
                {
                    switch (dt.Columns[o].ColumnName.ToLower())
                    {
                        case "GR_Numbers":
                            width = 600;
                            break;
                        //case "code":
                        case "rn":
                            width = 400;
                            break;
                        case "contact no":
                        case "birth date":
                        case "admission date":
                        case "Standard":
                            width = 1300;
                            break;
                        //case "res address":
                        case "Name":
                            width = 25000;
                            break;
                        //case "last attended school":
                        //    width = 2500;
                        //    break;
                        //case "last attended board":
                        //case "birth place":
                        //    width = 1450;
                        //    break;
                        case "mother name":
                            //case "caste":
                            width = 1200;
                            break;
                    }
                    strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth" + width + @"\clshdrawnil\trowd\trautofit1\cellx" + (o) + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                }
                strmomreport.Append(@"{");
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    string value = dt.Rows[k][dt.Columns[i].ColumnName].ToString().Trim() == "0" ? "" : dt.Rows[k][dt.Columns[i].ColumnName].ToString().Trim();
                    strmomreport.Append(@"\fs18  " + value + @"\cf0\ql \cell\qc");
                }

                strmomreport.Append(@"}");
                strmomreport.Append(@"}");
            }
            strmomreport.Append(@"{");
            strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");

            for (int o = 0; o < dt.Columns.Count; o++)
            {
                switch (dt.Columns[o].ColumnName.ToLower())
                {
                    case "GR_Numbers":
                        width = 600;
                        break;
                    //case "code":
                    case "rn":
                        width = 400;
                        break;
                    case "contact no":
                    case "birth date":
                    case "admission date":
                    case "Standard":
                        width = 1300;
                        break;
                    //case "res address":
                    case "Name":
                        width = 25000;
                        break;
                    //case "last attended school":
                    //    width = 2500;
                    //    break;
                    //case "last attended board":
                    //case "birth place":
                    //    width = 1450;
                    //    break;
                    case "mother name":
                        //case "caste":
                        width = 1200;
                        break;
                }
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth" + width + @"\clshdrawnil\cellx" + (o) + @"\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
            }

            strmomreport.Append(@"\row }");
            strmomreport.Append(@"}");
            strmomreport.Append("}");

            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/studentgrreport.doc"), false))
            {
                sw.Write(strmomreport);
                sw.Close();
                strmomreport = null;
            }
        }
        catch (Exception)
        {
            return "Error";
        } 
        return "Success";
    }

    [WebMethod]
    public static string CreateReport(string batchcode)
    {
        string strmsg = "Error";
        try
        {
            DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            strmsg = CreateWordFile(dt,batchcode);
            //strmsg = "Success";
        }
        catch (Exception)
        {
            strmsg = "Error";
        }
        return strmsg;
    }

    [WebMethod]
    public static void ViewFile()
    {
        try
        {
            OperationClass operation = new OperationClass();
            Document_StudentGRRegister pr = new Document_StudentGRRegister();

            DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt"];
            pr.createhtml1(dtadmission, "StudentGRReport", " Student GR Report", 0);
        }
        catch (Exception m)
        {
            throw;
        }
    }

    public void createhtml1(DataTable dt, string FileName, string HearderName, Int32 MinusColumn)
    {
        try
        {
            OperationClass operation = new OperationClass();
            decimal amount = 0;
            decimal total = 0;
            string moti = "Student GR Report";
            StringBuilder sb = new StringBuilder();
            string date = (string)HttpContext.Current.Session["date"];
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            Int32 columncount = dt.Columns.Count - MinusColumn;
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;'> <TR>");
            if (dt.Rows.Count <= 65536)
            {
                sb.Append("<TD colspan='" + (dt.Columns.Count + 1) + "'>");

                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");

                sb.Append("<div align='center' style='width:100%; font-size:21px; font-weight:bold; font-family:algerian;'>" + SchoolName + "</div>");
                sb.Append("<div align='center' style='width:100%; font-size:15px; font-weight:bold; font-family:calibri;'>" + Address + "</div>");
                sb.Append("<div align='center' style='width:100%;font-weight:bold; font-family:calibri;'><font size='3px'>" + moti + " :- " + DateTime.Today.ToString("MM/dd/yyyy") + "</font></div>");

                sb.Append("</td></TR><TR>");
                sb.Append("<Td align='center' style='font-weight:bold;'><B>Sr. No.</B></Td>");
                for (Int32 z = 0; z < columncount; z++)
                {

                    sb.Append("<Td align='center' style='font-weight:bold;'>");
                    sb.Append("<B>");

                    sb.Append(dt.Columns[z].ColumnName);
                    sb.Append("</B>");
                    sb.Append("</Td>");
                }
                sb.Append("</TR>");
                // Get DataTable Column's Row 
                int count = 1;
                foreach (DataRow row in dt.Rows)
                {
                    //Write in new row 
                    sb.Append("<TR>");
                    sb.Append("<Td align='center'>" + count + "</td>");
                    for (int i = 0; i <= columncount - 1; i++)
                    {
                        sb.Append("<Td align='left'>");
                        sb.Append(row[i].ToString() == "" ? " " : row[i].ToString());
                        sb.Append("</Td>");
                        
                    }
                    count++;
                    sb.Append("</TR>");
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

    private void NormalExcelFileGr(string MinusColumn)
    {
        try
        {
            string moti = "Student GR Report";
            OperationClass operation = new OperationClass();
            DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            if (dt.Rows.Count > 0)
            {
                HttpContext context = HttpContext.Current;
                context.Response.Clear();
                context.Response.ClearContent();
                context.Response.ClearHeaders();
                string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
                context.Response.Buffer = true;
                context.Response.ContentType = "application/vnd.ms-excel";
                context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                context.Response.AddHeader("content-disposition", "attachment;filename=" + moti + "" + DateTime.Today.ToString("MM/dd/yyyy") + ".xls");
                context.Response.ContentEncoding = Encoding.UTF8;
                context.Response.Charset = "";
                context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
                context.Response.Write("<BR><BR><BR>");
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");

                context.Response.Write("<div align='center'  style='color:blue;width:100%; font-family:algerian;font-size:20px;font-weight:bold;'>" + SchoolName.ToUpper() + "</div>");
                context.Response.Write("<div align='center'  style='width:100%;font-family:Calibri;font-size:13px;font-weight:bold;'>" + Address.ToUpper() + "</div>");
                context.Response.Write("<div align='center'  style='color:red;width:100%;font-family:Arial;font-size:14px;font-weight:bold;'>" + moti + " :- " + DateTime.Today.ToString("MM/dd/yyyy") + "</div>");

                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");

                int count = 1;
                if (dt.Rows.Count <= 65536)
                {
                    int ColumnNo = dt.Columns.Count;
                    if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                        ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);

                    context.Response.Write("<Td align='center' style='font-weight:bold;'><B>Sr. No.</B></Td>");
                    for (int i = 0; i < ColumnNo; i++)
                    {
                        context.Response.Write("<Td align='center' style='font-weight:bold;'>");
                        context.Response.Write("<B>");
                        context.Response.Write(dt.Columns[i].ColumnName.ToUpper());
                        context.Response.Write("</B>");
                        context.Response.Write("</Td>");
                    }
                    context.Response.Write("</TR>");
                    foreach (DataRow row in dt.Rows)
                    {
                        context.Response.Write("<TR>");
                        context.Response.Write("<Td align='center'>" + count + "</Td>");
                        for (int i = 0; i < ColumnNo; i++)
                        {
                            context.Response.Write("<Td align='left'>");
                            if (dt.Columns[i].ColumnName == "Saral ID No")
                            {
                                if (row[i].ToString() == "-" || row[i].ToString() == "0")
                                {
                                    context.Response.Write(" ");
                                }
                                else
                                {
                                    context.Response.Write("'" + row[i].ToString() + "'");
                                }
                            }


                            else
                            {
                                context.Response.Write(row[i].ToString());
                            }
                            context.Response.Write("</Td>");
                        }
                        count++;
                        context.Response.Write("</TR>");
                    }
                }
                context.Response.Write("</Table>");
                context.Response.Write("</font>");
                context.Response.Flush();
                context.Response.End();
            }
        }
        catch (Exception ex)
        {

        }
    }

}
