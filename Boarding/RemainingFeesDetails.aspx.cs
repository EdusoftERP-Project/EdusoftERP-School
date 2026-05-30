using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Globalization;
using System.IO;
using System.Text;


public partial class Boarding_RemainingFeesDetails : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserName"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
    }


//    public static List<BusinessEntities> DisplayData(string RoomNo, string StudentCode)
//    {
//        string qry = "";
//        string result = "";
//        string condition = "";
//        string condition1 = "";
//        List<BusinessEntities> ilist = new List<BusinessEntities>();
//        OperationClass op = new OperationClass();
//        DataTable dt = new DataTable();
//        Boarding_RemainingFeesDetails rf = new Boarding_RemainingFeesDetails();
//    //    DateTime datestart = new DateTime();
//    //    DateTime dateend = new DateTime();
//   //  string date = StartDate + "-" + EndDate;
//   //  HttpContext.Current.Session["date"] = date;
//        try
//        {
//            //if (StartDate != "" && EndDate == "")
//            //{

//            //    datestart = DateTime.ParseExact(StartDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
//            //    StartDate = datestart.ToString("MM/dd/yyyy");
//            //    condition = condition + " and  DATEDIFF(d,convert(varchar,c.date,101),'" + StartDate + "')=0";

//            //}
//            //if (StartDate != "" && EndDate != "")
//            //{
//            //    datestart = DateTime.ParseExact(StartDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
//            //    StartDate = datestart.ToString("MM/dd/yyyy");

//            //    dateend = DateTime.ParseExact(EndDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
//            //    EndDate = dateend.ToString("MM/dd/yyyy");

//            //    condition = condition + " and  DATEDIFF(d,convert(varchar,c.date,101),'" + StartDate + "')<=0 and DATEDIFF(d,convert(varchar,c.date,101),'" + EndDate + "')>=0";

//   //  }
//            if (StudentCode != "")
//            {
//                if (StudentCode.ToLower() != "yyy" && StudentCode.ToLower() != "new")
//                {
//                    condition = condition + " and  rtrim(ltrim(lower(applicant_type))) ='" + StudentCode.ToLower().Trim() + "'";
//                    condition1 += " and applicant_no=" + StudentCode.ToLower().Trim();
//                }

//            }




//            if (StudentCode.ToLower() != "yyy" && StudentCode != "0" && StudentCode != "null")
//            {

//                condition += " and c.studentcode='" + StudentCode + "'";

//            }
        

//   qry = string.Format(@"select distinct ROW_NUMBER() OVER (ORDER BY a.name)as 'Sr.No',CONVERT(varchar,e.date,103)'Date',e.ReceiptNo, c.StudentCode as
//'Student_Code',a.Name +'  '+ a.Father_Name +'  '+ a.Surname as 'Name',b.RoomNo,d.Roll_Number,isnull(d.Self_Moblie_Number,0)as'Contact_No',e.RemainingAmt,
//f.batchcode,Roman_Keyword 'STD',a.Division
//
//from tbladmissionfeemaster a,tblBoarding_HostelRegister c ,tblstudentmaster d ,tblBoarding_RoomMaster b,tblBoarding_FeeEntry e,
//tblbatchmaster f,tblclassmaster g ,tblcompanymaster h  
//
//where 
//
//a.Batch_Code=f.BatchCode and f.BatchCode=g.BatchCode and
//a.Class_name=f.Batch_for and f.Batch_for=g.Class_Name and a.Division=g.division and a.Acadmic_Year=CompanyCode and
//a.Acadmic_Year=g.Acadmic_Year and g.Acadmic_Year=f.Acadmic_year and
//
//lower(applicant_type)!='new' and isnull(iscancelled,0)=0 and a.Applicant_type=c.StudentCode and c.StudentCode=d.Student_Code 
//and c.StudentCode=e.StudentCode and c.roomno=e.RoomNo and b.roomno=c.RoomNo 
//and a.acadmic_year={1} {0} ", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]));
//            dt = op.GetTable4Command(qry);
//            result = rf.ConvertDataTableTojSonString(dt);
//            HttpContext.Current.Session["dt1"] = dt;
//            if (dt.Rows.Count > 0)
//            {
//                decimal totalpending = 0, remaining = 0, amountpay = 0, ramount = 0;
//                string remainamt = string.Format(@"select distinct studentcode ,RoomNo from tblBoarding_FeeEntry ");
//                DataTable dt1 = op.GetTable4Command(remainamt);

//                for (int i = 0; i < dt1.Rows.Count; i++)
//                {
//                    string amt = op.ExecuteScalar4Command(string.Format(@"select top 1 remainingamt
//  from tblBoarding_FeeEntry where studentcode={0} order by studentcode desc", Convert.ToInt32(dt1.Rows[i]["studentcode"])));
//                    ramount += Convert.ToDecimal(amt);


//                }

//                foreach (DataRow dr in dt.Rows)
//                {

//                    BusinessEntities bs = new BusinessEntities();
//                    bs.Date = Convert.ToString(dr["Date"]);
//                    bs.Name = Convert.ToString(dr["Name"]);
//                    bs.RollNumber = Convert.ToInt32(dr["Roll_Number"]);
//                    bs.ReceiptNo = Convert.ToInt32(dr["ReceiptNo"]);
//                    bs.RMNo = Convert.ToString(dr["RoomNo"]);


//                    bs.StdPassed = Convert.ToString(dr["STD"]);
//                    bs.Division = Convert.ToString(dr["Division"]);


//                    bs.TotalFeeNEW = Convert.ToDecimal(dr["RemainingAmt"]);

//                    remaining += Convert.ToDecimal(dr["RemainingAmt"]);
//                    bs.GrandTotalBalanceFee = remaining;

//                    bs.ContactNo = Convert.ToString(dr["Contact_No"]);
//                    bs.StudentCode = Convert.ToString(dr["Student_Code"]);
//                    bs.Amount = Convert.ToDecimal(ramount);

//                    ilist.Add(bs);

//                }
//            }
//        }
//        catch (Exception ex)
//        {
//            return null;
//        }
//        return ilist;
//    }
    [WebMethod]
    public static string ViewFile()
    {
        try
        {
            decimal ramount = 0;
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();
            OperationClass operation = new OperationClass();

            //if (StartDate != "" && EndDate == "")
            //{

            //    datestart = DateTime.ParseExact(StartDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //    StartDate = datestart.ToString("MM/dd/yyyy");


            //}
            //if (StartDate != "" && EndDate != "")
            //{
            //    datestart = DateTime.ParseExact(StartDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //    StartDate = datestart.ToString("MM/dd/yyyy");

            //    dateend = DateTime.ParseExact(EndDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            //    EndDate = dateend.ToString("MM/dd/yyyy");
            //}
       
            DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt1"];
            if (dtadmission.Rows.Count > 0)
            {
                createhtmlRemainingFeeList(dtadmission, "RemainingFeeList", "Remaining Fees List", 0, ramount);
            }
           

        }
        catch (Exception ex)
        {

            throw;
        }
        return "success";
    }

    public static string createhtmlRemainingFeeList(DataTable dt, string FileName, string HearderName, Int32 MinusColumn,decimal ramount)
    { 
        
        try
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:10.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            sb.Append("<center><Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;width:80%;'> <TR style='border:1px solid black;'>");
            Int32 columncount = dt.Columns.Count - MinusColumn;
            decimal TotalRemaining, ToalPaid = 0;
            if (dt.Rows.Count <= 65536)
            {
                sb.Append("<TD style='border:1px solid black;' colspan='" + columncount + "'>");
                OperationClass operation = new OperationClass();
                string CollegeName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");

                sb.Append("<div align='center' style='colour:#ffffff; border:1px solid black;'><font size='5px'>" + CollegeName + "</font></div>");

                sb.Append("<div align='center' style='width:100%; color:black; border:1px solid black;'><font size='5px'>" + HearderName + "</font></div>");



                sb.Append("</td></TR>");

                sb.Append("<tr style='border:1px solid black;'>");
                for (Int32 z = 0; z <= columncount - 1; z++)
                {
                    sb.Append("<Td style='border:1px solid black;' align='center'>");
                    sb.Append("<B>");
                    sb.Append(dt.Columns[z].ColumnName);
                    sb.Append("</B>");
                    sb.Append("</Td>");
                }
                sb.Append("</TR>");
                foreach (DataRow row in dt.Rows)
                {
                    sb.Append("<TR style='border:1px solid black;'>");
                    for (int i = 0; i <= columncount - 1; i++)
                    {
                        if (i != 6)
                        {
                            sb.Append("<Td style='border:1px solid black;' align='center'>");
                            sb.Append(row[i].ToString());
                            sb.Append("</Td>");
                        }
                        if (i == 6)
                        {
                            sb.Append("<Td style='border:1px solid black;' align='center'>");
                            sb.Append(row[i].ToString()+".00");
                            sb.Append("</Td>");
                        }
                       if (i == 6)
                         ToalPaid += Convert.ToDecimal(row[6]);
                    }
                    sb.Append("</TR>");
                }
                TotalRemaining = ToalPaid;
                sb.Append("<TR><td colspan='6' style='border:1px solid black; text-align:center;'>");
                sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman; text-align='center'>Total Amount" + "</font> </td>");
                sb.Append("<TD align='center' colspan='1'>" + TotalRemaining + ".00</TD></TR>");
            }
          
            sb.Append("</Table><center>");
            sb.Append("</font>");
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/"));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/" + FileName + ".html"));
            if (ff.Exists)
                ff.Delete();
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
        return FileName + ".html";
    }
    public String ConvertDataTableTojSonString(DataTable dataTable)
    {
        System.Web.Script.Serialization.JavaScriptSerializer serializer =
               new System.Web.Script.Serialization.JavaScriptSerializer();

        List<Dictionary<String, Object>> tableRows = new List<Dictionary<String, Object>>();

        Dictionary<String, Object> row;

        foreach (DataRow dr in dataTable.Rows)
        {
            row = new Dictionary<String, Object>();
            foreach (DataColumn col in dataTable.Columns)
            {
                row.Add(col.ColumnName, dr[col]);
            }
            tableRows.Add(row);
        }
        return serializer.Serialize(tableRows);
    }
    [WebMethod]
    public static List<BusinessEntities> GetDeatils(string RoomNo, string student)
    {
        OperationClass op = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        DataTable dt = new DataTable();
        string sql = "";
        decimal remining = 0;
        string condition = "";
        if (RoomNo != "")
        {
            if(RoomNo.ToUpper()!="--SELECT--")
            {
            condition += "and b.roomno="+RoomNo+"";
            }
        }
        if (student != "")
        {
            if (student.ToUpper() != "YYY")
            {
                condition += "and b.studentcode=" + student + "";
            }
        }
        try
        {
            sql = string.Format(@"select b.studentcode
StudentCode,(c.Class_name+'/'+c.division)'Class Name',c.roll_number'Roll Number',(c.name+' '+' '+c.father_name+' '+c.surname)Name,
b.RoomNo,d.Self_Moblie_Number'Contact Number',
(b.total-sum(isnull(amountpay,0)))'Remaining Amount'
from tblboarding_feeentry a,tblboarding_hostelregister b,tbladmissionfeemaster c,tblstudentmaster d
where a.Academic_year=b.Academic_year and a.Academic_year=c.acadmic_year and a.StudentCode=b.StudentCode
and a.StudentCode=c.Applicant_type and c.Applicant_type=CONVERT(varchar,d.student_code) {0}
group by  b.studentcode,c.Class_name,c.roll_number,c.name,c.father_name,c.surname,b.RoomNo,d.Self_Moblie_Number,
b.Total,amount_pay,c.Division", condition);

            dt = op.GetTable4Command(sql);
            HttpContext.Current.Session["dt1"] = dt;
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    BusinessEntities bs = new BusinessEntities();
                    bs.StudentCode = Convert.ToString(dr["StudentCode"] == DBNull.Value ? "0" : dr["StudentCode"]);
                    bs.Classname = Convert.ToString(dr["Class Name"] == DBNull.Value ? "0" : dr["Class Name"]);
                    bs.RollNumber = Convert.ToInt32(dr["Roll Number"] == DBNull.Value ? 0 : dr["Roll Number"]);
                    bs.Name = Convert.ToString(dr["Name"] == DBNull.Value ? "--" : dr["Name"]);
                    bs.RollNumber1 = Convert.ToInt32(dr["RoomNo"] == DBNull.Value ? 0 : dr["RoomNo"]);
                    bs.SelfMobile = Convert.ToString(dr["Contact Number"] == DBNull.Value ? 0 : dr["Contact Number"]);


                    bs.Total_Month_Fee = Convert.ToDecimal(dr["Remaining Amount"] == DBNull.Value ? 0 : dr["Remaining Amount"] == null ? 0 : dr["Remaining Amount"] == "" ? 0 : dr["Remaining Amount"]);
                    remining += Convert.ToDecimal(dr["Remaining Amount"] == DBNull.Value ? 0 : dr["Remaining Amount"] == null ? 0 : dr["Remaining Amount"] == "" ? 0 : dr["Remaining Amount"]);
                    bs.GrandTotal = remining;
                    ilist.Add(bs);
                }
            }
        }
        catch (Exception ex)
        {

        }
        return ilist;
    }
}