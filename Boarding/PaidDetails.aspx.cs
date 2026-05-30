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

public partial class Boarding_PaidDetails : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserName"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
    }
    [WebMethod]
    public static List<BusinessEntities> DisplayData(string StartDate, string EndDate, string RoomNo, string StudentCode)
    {
        string qry = "";
        string result = "";
        string condition = "";
        string condition1 = "";
        OperationClass op = new OperationClass();
        DataTable dt = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        Boarding_PaidDetails pb = new Boarding_PaidDetails();
        DateTime datestart = new DateTime();
        DateTime dateend = new DateTime();
        string date = StartDate + "-" + EndDate;
        HttpContext.Current.Session["date"] = date;

        if (StartDate != "" && EndDate == "")
        {

            datestart = DateTime.ParseExact(StartDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            StartDate = datestart.ToString("MM/dd/yyyy");
            condition = condition + " and  DATEDIFF(d,convert(varchar,c.date,101),'" + StartDate + "')=0";

        }
        if (StartDate != "" && EndDate != "")
        {
            datestart = DateTime.ParseExact(StartDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            StartDate = datestart.ToString("MM/dd/yyyy");

            dateend = DateTime.ParseExact(EndDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            EndDate = dateend.ToString("MM/dd/yyyy");

            condition = condition + " and  DATEDIFF(d,convert(varchar,e.date,101),'" + StartDate + "')<=0 and DATEDIFF(d,convert(varchar,e.date,101),'" + EndDate + "')>=0";

        }

        if (StudentCode != "")
        {
            if (StudentCode.ToLower() != "yyy" && StudentCode.ToLower() != "new")
            {
                condition = condition + " and  rtrim(ltrim(lower(applicant_type))) ='" + StudentCode.ToLower().Trim() + "'";
                condition1 += " and applicant_no=" + StudentCode.ToLower().Trim();
            }

        }




        if (StudentCode.ToLower() != "yyy" && StudentCode != "0" && StudentCode != "null")
        {

            condition += " and c.studentcode='" + StudentCode + "'";

        }
        if (RoomNo.ToUpper() != "--SELECT--")
        {
            condition += "and c.RoomNo='" + RoomNo + "'";
        }
        
        qry = string.Format(@"select distinct ROW_NUMBER() OVER (ORDER BY a.name)as 'Sr.No',CONVERT(varchar,e.date,103)'Date', c.StudentCode as 'Student_Code',
a.Name +'  '+ a.Father_Name +'  '+ a.Surname as 'Name',b.RoomNo,isnull(d.Self_Moblie_Number,0)as'Contact_No',case when ChequeNo!=0 then 'Cheque' when ChequeNo=0 then 'Cash' end 'Fee Type',e.Total,e.AmountPay,e.RemainingAmt
from tbladmissionfeemaster a,tblBoarding_HostelRegister c ,tblstudentmaster d ,tblBoarding_RoomMaster b,tblBoarding_FeeEntry e  where 
 lower(applicant_type)!='new' and isnull(iscancelled,0)=0 and a.Applicant_type=c.StudentCode and c.StudentCode=d.Student_Code and c.StudentCode=e.StudentCode and c.roomno=e.RoomNo and b.roomno=c.RoomNo 
 {0}", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]));
        decimal Cash = 0, Cheque = 0;
        dt = op.GetTable4Command(qry);
        result = pb.ConvertDataTableTojSonString(dt);
        HttpContext.Current.Session["dt1"] = dt;
        if (dt.Rows.Count > 0)
        {
            decimal totalpending = 0, remaining = 0, amountpay = 0, ramount = 0;
            string remainamt = string.Format(@"select distinct studentcode from tblBoarding_FeeEntry e where DATEDIFF(d,convert(varchar,e.date,101),'" + StartDate + "')<=0 and DATEDIFF(d,convert(varchar,e.date,101),'" + EndDate + "')>=0");
            DataTable dt1 = op.GetTable4Command(remainamt);

            for (int i = 0; i < dt1.Rows.Count; i++)
            {
                string amt = op.ExecuteScalar4Command(string.Format(@"select top 1 remainingamt
  from tblBoarding_FeeEntry where studentcode={0} order by date desc", Convert.ToInt32(dt1.Rows[i]["studentcode"])));
                ramount += Convert.ToDecimal(amt);


            }
  

            foreach (DataRow dr in dt.Rows)
            {

                BusinessEntities bs = new BusinessEntities();
                bs.Date = Convert.ToString(dr["Date"]);
                bs.Name = Convert.ToString(dr["Name"]);
                bs.RollNumber = Convert.ToInt32(dr["RoomNo"]);
                bs.Total1 = Convert.ToInt32(dr["Total"]);
                bs.FeeType1 = Convert.ToString(dr["Fee Type"]);

                bs.PaidFee = Convert.ToDecimal(dr["AmountPay"]);
                // totalpending += Convert.ToDecimal(dr["AmountPay"]);
                amountpay += Convert.ToDecimal(dr["AmountPay"]);
                bs.GrandPaid = amountpay;

                bs.TotalFeeNEW = Convert.ToDecimal(dr["RemainingAmt"]);
         
                        string str = op.ExecuteScalar4Command(string.Format(@"
select remainingamt from tblBoarding_FeeEntry where studentcode='{0}' and Academic_year={1}
order by Created_On desc", dr["Student_Code"], Convert.ToInt32(HttpContext.Current.Session["Year"])));

                        remaining += Convert.ToDecimal(str);
                        bs.GrandTotalBalanceFee = remaining;
              
          
                bs.ContactNo = Convert.ToString(dr["Contact_No"]);
                bs.StudentCode = Convert.ToString(dr["Student_Code"]);
                bs.Amount = Convert.ToDecimal(ramount);
                
                ilist.Add(bs);
            
            }
        

        }
        return ilist;
    }

    [WebMethod]
    public static string ViewFile(string StartDate, string EndDate)
    {
        try
        {
            decimal ramount = 0;
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();
            OperationClass operation = new OperationClass();

            if (StartDate != "" && EndDate == "")
            {

                datestart = DateTime.ParseExact(StartDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                StartDate = datestart.ToString("MM/dd/yyyy");


            }
            if (StartDate != "" && EndDate != "")
            {
                datestart = DateTime.ParseExact(StartDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                StartDate = datestart.ToString("MM/dd/yyyy");

                dateend = DateTime.ParseExact(EndDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                EndDate = dateend.ToString("MM/dd/yyyy");
            }
            DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt1"];
            if (dtadmission.Rows.Count > 0)
            {
                decimal totalpending = 0, remaining = 0, amountpay = 0;
                string remainamt = string.Format(@"select distinct studentcode from tblBoarding_FeeEntry e where DATEDIFF(d,convert(varchar,e.date,101),'" + StartDate + "')<=0 and DATEDIFF(d,convert(varchar,e.date,101),'" + EndDate + "')>=0");
                DataTable dt1 = operation.GetTable4Command(remainamt);

                for (int i = 0; i < dt1.Rows.Count; i++)
                {
                    string amt = operation.ExecuteScalar4Command(string.Format(@"select top 1 remainingamt
  from tblBoarding_FeeEntry where studentcode={0} order by date desc", Convert.ToInt32(dt1.Rows[i]["studentcode"])));
                    ramount += Convert.ToDecimal(amt);


                }
            }
            createhtmlPaidDetails(dtadmission, "FeePaidList", "Fee Paid List", 0, ramount);

        }
        catch (Exception ex)
        {

            throw;
        }
        return "success";
    }


    public static string createhtmlPaidDetails(DataTable dt, string FileName, string HearderName, Int32 MinusColumn, decimal ramount)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            decimal Total = 0, Totalpaid = 0, Totalamount = 0, Totalremaining = 0, TotalAmount = 0, TotalRemaining = 0,totalpaid1=0;
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:10.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            string str = "";
            sb.Append("<center><Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;width:80%;'> <TR style='border:1px solid black;'>");
            Int32 columncount = dt.Columns.Count - MinusColumn;
            Int32 rowscount = dt.Rows.Count;
            if (dt.Rows.Count <= 65536)
            {

                sb.Append("<TD style='border:1px solid black;' colspan='" + columncount + "'>");
                OperationClass operation = new OperationClass();
                string CollegeName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");

                sb.Append("<div align='center' style='colour:#ffffff; border:1px solid black;'><font size='5px'>" + CollegeName + "</font></div>");

                sb.Append("<div align='center' style='width:100%; color:black; border:1px solid black;'><font size='5px'>" + HearderName + "</font></div>");



                sb.Append("</td></TR>");

                sb.Append("<tr style='border:1px solid black;'>");
                for (Int32 z = 0; z < columncount-1; z++)
                {
                    sb.Append("<Td style='border:1px solid black;'>");
                    sb.Append("<B>");
                    sb.Append(dt.Columns[z].ColumnName);
                    sb.Append("</B>");
                    sb.Append("</Td>");
                }
                sb.Append("</TR>");
                int j = 0;
                foreach (DataRow row in dt.Rows)
                {
                    sb.Append("<TR style='border:1px solid black;'>");

                    for (int i = 0; i < columncount-1; i++)
                    {
                        sb.Append("<Td style='border:1px solid black;'>");
                        sb.Append(row[i].ToString());
                        sb.Append("</Td>");
                        if (i == 6)
                        {

                            if (j == 0)
                            {
                                int k = 1;
                                if (dt.Rows[j]["Student_Code"] != dt.Rows[k-1]["Student_Code"])
                                {
                                    Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                }

                            }
                            else
                            {
                                if (dt.Rows[j - 1]["Student_Code"].ToString() == dt.Rows[j]["Student_Code"].ToString())
                                {
                                    str = dt.Rows[j]["Total"].ToString().Replace(Convert.ToString(Totalpaid), "-");


                                }
                                else
                                {
                                    Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                                }
                            }

                            //else
                            //{
                            //    sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                            //}
                        }
                        if (i == 7)
                        {
                            Totalamount += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                        }

                        //if (i == 9)
                        //{ 
                        
                        //    Totalremaining += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);                        
                        //}
                        if (i == 8)
                        {
                            totalpaid1 += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);  
                        }
                    }

                  

                    j++;
                    sb.Append("</TR>");

                }
            }
            Total = Totalpaid;
            TotalAmount = Totalamount;
            TotalRemaining = Totalremaining;
            Decimal TOtalpaid1 = totalpaid1;
           
            sb.Append("<TR><td colspan='8' style='border:1px solid black; text-align:center;'>");
            sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman; text-align='center'>Total Amount" + "</font> </td>");
        sb.Append("<TD align='left' colspan='2'>" + decimal.Round(TOtalpaid1, 2) + "</TD>");
            
          // sb.Append("<TD align='left' colspan='1'>" + decimal.Round(TotalRemaining, 2) + "</TD>");


            //sb.Append("<TD align='left' colspan='1'>" + decimal.Round(remaining, 2) + "</TD>");
            //sb.Append("<TD align='left' colspan='1'>" + decimal.Round(TotalAmount, 2) + "</TD>");
            //sb.Append("<TD align='left' colspan='1'>" + decimal.Round(ramount, 2) + "</TD></TR>");
            

            sb.Append("</Table></center>");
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
    public static List<BusinessEntities> displayroom()
    {
        string strResult = string.Empty;
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        DataTable dt = new DataTable();
        try
        {
            string selectstatement = string.Format(@"select  distinct RoomNo from tblBoarding_RoomMaster order by RoomNo");
            dt = operation.GetTable4Command(selectstatement);
            if (dt.Rows.Count > 0)
            {
                for (int i=0; i < dt.Rows.Count;i++)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.RMNo = Convert.ToString(dt.Rows[i]["RoomNo"]);
                    ilist.Add(business);
                }

            }
            
        }
        catch (Exception ex)
        {
        }
        return ilist;
        

   }
    [WebMethod]
    public static List<string> GetstudentCodeByClass(string StudentCode)
{
       List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatement = string.Format(@"select distinct Applicant_type, a.SurName,a.Name,a.Father_Name,c.RoomNo ,b.Total,c.ID 
from tbladmissionfeemaster a ,tblBoarding_HostelRegister b,tblBoarding_RoomMaster c where RTRIM(LTRIM(lower(a.applicant_type)))!='new' and a.Applicant_type=b.StudentCode and b.RoomNo=c.RoomNo and 
(Ltrim(Rtrim(a.surname)) like '{0}%' or Ltrim(Rtrim(a.name)) like '{0}%' or Ltrim(Rtrim(a.Applicant_type)) like '{0}%') and a.Acadmic_Year={1};", StudentCode, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(selectstatement);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    ilist.Add(Convert.ToString(rows["Applicant_type"]) + "  |  " +
                        Convert.ToString(rows["SurName"]).ToUpper() + "  |  " +
                        Convert.ToString(rows["Name"]).ToUpper() + "  |  " +
                        Convert.ToString(rows["Father_Name"]).ToUpper() + " | " +
                        Convert.ToString(rows["RoomNo"]).ToUpper() + "|" +
                        Convert.ToString(rows["Total"]).ToUpper() + "|" +
                        Convert.ToString(rows["ID"]));
                }
               

          }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> getPreviousFee(string ID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
        opration.AcadmicYear();
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        //Boarding_feesentry fs = new Boarding_feesentry();
        string qry = ""; string qry1 = "";
        qry = string.Format(@" select distinct a.Applicant_Type,d.AmountPay,d.RemainingAmt,d.date from tbladmissionfeemaster a,
tblBoarding_HostelRegister b,tblBoarding_RoomMaster c ,tblBoarding_FeeEntry d where RTRIM(LTRIM(lower(a.applicant_type)))!='new' and a.Applicant_type=b.StudentCode and
 a.acadmic_year={0} and lower(a.Applicant_type)!='new' and applicant_type='{1}' and isnull(iscancelled,0)=0  and d.StudentCode=b.StudentCode  order by d.date desc  ",
Convert.ToInt32(HttpContext.Current.Session["Year"]), ID);

        DataTable dt = opration.GetTable4Command(qry);
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow dr in dt.Rows)
            {


                qry1 = string.Format(@"select ISNULL(SUM(AmountPay),0) from  tblBoarding_FeeEntry where Academic_year={0} and  StudentCode='{1}' and AmountPay is not null and AmountPay >0", Convert.ToInt32(HttpContext.Current.Session["Year"]), ID);

                string PreviousTotalPaidFee = opration.ExecuteScalar4Command(qry1);

                if (PreviousTotalPaidFee == "" || PreviousTotalPaidFee.ToUpper() == "NULL")
                    PreviousTotalPaidFee = "0";
                BusinessEntities bs = new BusinessEntities();
                bs.TotalFee = Convert.ToInt32(dr["RemainingAmt"]);
                bs.GrandPaid = Convert.ToDecimal(PreviousTotalPaidFee);
                ilist.Add(bs);

            }
        }

        return ilist;
    }
   
}


             





