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

public partial class Reports_BusStudentListReport : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    [WebMethod]
    public static List<BusinessEntities> getlist(string Serialno, string month)
    {

        List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
        List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
        string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
        List<BusinessEntities> iList = new List<BusinessEntities>();
        try{

            string condition = "";
         OperationClass op = new OperationClass();
         DataTable dt = new DataTable();
         DataTable dt1=new DataTable();
         DataTable dtmnthstud = new DataTable();
         dtmnthstud.Columns.Add("applicant_type",typeof(string));
         dtmnthstud.Columns.Add("Name", typeof(string));
         dtmnthstud.Columns.Add("classname", typeof(string));
         dtmnthstud.Columns.Add("Destination", typeof(string));
         dtmnthstud.Columns.Add("Serialno", typeof(string));
         dtmnthstud.Columns.Add("contactno", typeof(string));
        // dtmnthstud.Columns.Add("startmonth", typeof(string));
         dtmnthstud.Columns.Add("Distance_From_School", typeof(string));
         dtmnthstud.Columns.Add("BusFee", typeof(string));
             
         DateTime d = DateTime.Now;
       //  int m = d.Month;
         //int m = Convert.ToInt16(month);
         //int totalmonth = 0, currentmonth=0;

         //int[] mn = new int[12] { 4, 5, 6, 7, 8, 9, 10, 11, 12, 1, 2, 3 };
         //for (int i = 0; i < mn.Length; i++)
         //{
         //    if (m == mn[i])
         //    {
         //       currentmonth = i + 1;
         //        break;
         //    }
         //}

         if (Serialno != "0") {
             condition += "and a.Serialno=" + Serialno;
         }
         if (month != "0") 
         { condition += "and startmonth<=" + month; }
         if (month != "0")
         {
             string sql = string.Format(@"select a.applicant_type,upper(Name)+' '+upper(Father_Name)+' '+upper(SurName) as Name,upper(a.class_name)+'/'+upper(a.division)+'/'+upper(a.roll_number) as classname,
a.Destination,a.Serialno,upper(Self_Moblie_Number)+'/'+upper(Father_Mobile_number)+'/'+upper(Mother_Mobile_Number) as contactno,startmonth,c.distance,a.BusFee from tblStudentRegisterforBus a,tblstudentmaster b,tblbusdetailsinfo c
where a.Acadmic_year={0} and a.applicant_type=b.Student_Code and  c.Acadmic_year=a.Acadmic_year and a.batch_code in ({2}) and a.Serialno collate Database_default=c.Serialno collate Database_default and a.Destination=c.stopname  and  endmonth<=12 {1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, BatchCodeList);
             dt = op.GetTable4Command(sql);
             //  HttpContext.Current.Session["busstudentlist"]=dt;
             if (dt.Rows.Count > 0)
             {

                 int tlmnth = 0;
                 foreach (DataRow dr in dt.Rows)
                 {
                     DataRow row = dtmnthstud.NewRow();
                     string sql1 = string.Format(@"select isnull(Applicant_No,0)Applicant_No,isnull(sum(No_month_fees),0) No_month_fees from tblfeemaster where Acadmic_Year={0} and Applicant_No={1}  and Fee_Type=11 group by Applicant_No", HttpContext.Current.Session["Year"], dr["applicant_type"]);
                     dt1 = op.GetTable4Command(sql1);
                     if (dt1.Rows.Count > 0)
                     {
                         tlmnth = (Convert.ToInt16(dr["startmonth"]) + Convert.ToInt16(dt1.Rows[0]["No_month_fees"]) - 1);

                         if (tlmnth >= Convert.ToInt16(month))
                         {
                             BusinessEntities business = new BusinessEntities();
                             business.Applicant = Convert.ToString(dr["applicant_type"]);
                             row[0] = Convert.ToString(dr["applicant_type"]);
                             business.Name = Convert.ToString(dr["Name"]);
                             row[1] = Convert.ToString(dr["Name"]);
                             business.ContactNo = Convert.ToString(dr["contactno"]);
                             row[5] = Convert.ToString(dr["contactno"]);
                             business.Classname = Convert.ToString(dr["classname"]);
                             row[2] = Convert.ToString(dr["classname"]);
                             business.Destination = Convert.ToString(dr["Destination"]);
                             row[3] = Convert.ToString(dr["Destination"]);
                             business.BusNo = Convert.ToString(dr["Serialno"]);
                             row[4] = Convert.ToString(dr["Serialno"]);
                             business.DDO = Convert.ToString(dr["distance"]);
                             row[6] = Convert.ToString(dr["distance"]);
                             business.FeeType = Convert.ToString(dr["BusFee"]);
                             row[7] = Convert.ToString(dr["BusFee"]);
                             iList.Add(business);
                             dtmnthstud.Rows.Add(row);

                         }
                     }
                 }
                 HttpContext.Current.Session["busstudentlist"] = dtmnthstud;
             }
         }
        }
        catch(exception ex){
        }
      return iList;
    }
    //[WebMethod]
    //public static List<BusinessEntities> getmonth(string date)
    //{
    //    List<BusinessEntities> iList = new List<BusinessEntities>();
    //    try
    //    {
    //        DateTime d = Convert.ToDateTime(date);
    //        int m = d.Month;
    //        int currentmonth = 0;
    //        int[] mn = new int[12] { 4, 5, 6, 7, 8, 9, 10, 11, 12, 1, 2, 3 };
    //        for (int i = 0; i < mn.Length; i++)
    //        {
    //            if (m == mn[i])
    //            {
    //                currentmonth = i + 1;
    //                break;
    //            }
    //        }

    //    }
    //    catch (exception ex)
    //    {
    //    }
    //    return iList;
    //}
    [WebMethod]
    public static void ViewFile(string busno)
    {
        try
        {
            OperationClass operation = new OperationClass();
            Reports_BusStudentListReport busreport = new Reports_BusStudentListReport();
            DataTable dtadmission = (DataTable)HttpContext.Current.Session["busstudentlist"];
            //-= operation.createhtmlFeecol(dtadmission, "FeeCollectionRegister", "Fee Collection Register", 0);
           
            busreport.createhtmlFeecol(dtadmission, "Studentbusregister", "MONTHWISE BUS STUDENT LIST", busno, 0);
        }
        catch (Exception)
        {
            throw;
        }

    }
    public void createhtmlFeecol(DataTable dt, string FileName, string HearderName,string busno, Int32 MinusColumn)
    {
        try
        {
            string date = (string)HttpContext.Current.Session["date"];
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<div style='width:100%'>");
            Int32 columncount = dt.Columns.Count - MinusColumn;
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; margin:0px auto; width:100%; font-family:Calibri; background:white;'> <TR>");
            decimal TotalPaid = 0, amount = 0, Tuition = 0, Term = 0, Cheque = 0, Cash = 0, Totalpaid = 0, TotalFee = 0;
            if (dt.Rows.Count <= 65536)
            {
                Int32 count = 1;
                int m = 28;
                int ma = 1;
                string year = Convert.ToString(HttpContext.Current.Session["acadmicyear"]);
                string[] y= year.Split('-');
                string yr = y[1].Substring(2);
                sb.Append("<TD colspan='" + dt.Columns.Count+1 + "'>");
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                sb.Append("<div align='center' style='width:100%; font-family:algerian;'><font size='4px'>" + SchoolName + "</font></div>");
               //-=-sb.Append("<div align='center' style='width:900px;'><font size='3px'><b>" + HearderName + "-" + date + "</b></font></div>");
                sb.Append("<div align='center' style='width:100%;font-weight:bold;font-size:11pt; font-family:calibri;'>" + HearderName + "</div>");
                if (busno == "0") { busno = "All"; }
                sb.Append("<div align='center' style='width:100%;font-weight:bold;font-size:11pt; font-family:calibri;'>Bus Serial No:-" + busno + "    Month:-March-" + yr + "  Date:-" + DateTime.Today.ToString("dd/MM/yyyy") + "</div>");
                //sb.Append("<div align='center' style='width:900px;'><font size='4px'>" + date + "</font></div>");
                sb.Append("</td></TR><TR>");

                sb.Append("<Td align='center'><B>Sr.No</B></Td>");
                sb.Append("<Td align='center'><B>Student Code</B></Td>");
                sb.Append("<Td align='center'><B>STD/DIV/RN</B></Td>");
                sb.Append("<Td align='center'><B>STUDENT'S NAME</B></Td>");
                //   sb.Append("<Td align='center'><B>Roll Number</B></Td>");

                sb.Append("<Td align='center'><B>CONTACT DETAILS</B></Td>");
                sb.Append("<Td align='center'><B>STOP NAME</B></Td>");
              //  sb.Append("<Td align='center'><B>Bus Amount</B></Td>");
                sb.Append("<Td align='center'><B>BUS SERIAL NO.</B></Td>");
                sb.Append("<Td align='center'><B>DISTANCE FROM SCHOOL</B></Td>");
                sb.Append("<Td align='center'><B>BUS FEE</B></Td>");
                sb.Append("</TR>");

                foreach (DataRow row in dt.Rows)
                {
                    sb.Append("<TR>");
                    //sb.Append("<Td align='center'><b>" + row["Sr.No"] + "</b>");
                    sb.Append("<Td align='left'><b>" + count + "</b>");
                    sb.Append("<Td align='left'><b>" + row["applicant_type"] + "</b>");
                    sb.Append("<Td align='left'><b>" + row["classname"] + "</b>");
                    sb.Append("<Td align='center'><b>" + row["Name"] + "</b>");
                    //  sb.Append("<Td align='center'><b>" + row["roll_number"] + "</b>");

                    sb.Append("<Td align='center'><b>" + row["contactno"] + "</b>");
                    sb.Append("<Td align='left'><b>" + row["Destination"] + "</b>");

                    sb.Append("<Td align='center'><b>" + row["Serialno"] + "</b>");
                    sb.Append("<Td align='left'><b>" + row["Distance_From_School"] + "</b>");

                    sb.Append("<Td align='right'><b>" + row["BusFee"] + "</b>");

                    TotalPaid += Convert.ToDecimal(row["BusFee"]);

                    //TotalFee += Convert.ToDecimal(Convert.ToString(row["Busfee"]) == "" ? "0.00" : row["Busfee"]);

                    sb.Append("</TR>");
                    count++;
                }
               // sb.Append("<TR><TD ALIGN='RIGHT' COLSPAN='8'></TD></TR>");
                sb.Append("<TR>");
                sb.Append("<Td align='center' colspan='8'><b>Total</b></Td>");
               // sb.Append("<Td align='right'><b>" + count + "</b></Td>");
                sb.Append("<Td align='right'><b>" + TotalPaid + "</b></Td>");
                sb.Append("<Td align='right'></Td>");

                sb.Append("</TR>");
                sb.Append("</TR>");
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
}