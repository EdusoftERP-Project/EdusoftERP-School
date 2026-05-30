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
public partial class Boarding_CollectedFeesDetails : System.Web.UI.Page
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
    public static List<BusinessEntities> DisplayData(string StartDate, string EndDate)
    {
        string qry = "";
        string result = "";
        string condition = "";
        OperationClass op = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        DataTable dt = new DataTable();
        decimal total = 0;
        Boarding_CollectedFeesDetails bc=new Boarding_CollectedFeesDetails ();
        DateTime datestart = new DateTime();
        DateTime dateend = new DateTime();
        string date = StartDate + "-" + EndDate;
        HttpContext.Current.Session["date"] = date;
        decimal cash = 0, cheque = 0;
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

        qry = string.Format(@"select distinct ROW_NUMBER() OVER (ORDER BY a.name)as 'Sr.No',CONVERT(varchar,e.date,103)as Date,e.ReceiptNo, c.StudentCode as 'Student_Code',
a.Name +'  '+ a.Father_Name +'  '+ a.Surname as 'Name',b.RoomNo,e.AmountPay,case when e.PaymentMode=1 then 'CASH' ELSE'CHEQUE' END AS 'PaymentMode'
from tbladmissionfeemaster a,tblBoarding_HostelRegister c ,tblstudentmaster d ,tblBoarding_RoomMaster b,tblBoarding_FeeEntry e  where 
 lower(applicant_type)!='new' and isnull(iscancelled,0)=0 and a.Applicant_type=c.StudentCode and c.StudentCode=d.Student_Code and c.StudentCode=e.StudentCode  and c.roomno=e.RoomNo and b.roomno=c.RoomNo
and a.acadmic_year={1} {0}", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]));
        dt = op.GetTable4Command(qry);
        //dt.Columns.Add("Total", typeof(System.Int64));

        //foreach (DataRow row in dt.Rows)
        //{
        //    Decimal Total1 = 0;
        //    Total1 += Convert.ToDecimal(row["AmountPay"]);
        //    //need to set value to NewColumn column
        //    row["Total"] = Total1;   // or set it to some other value
        //}


        //result = bc.ConvertDataTableTojSonString(dt);

        HttpContext.Current.Session["dt1"] = dt;
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow dr in dt.Rows)
            {
                BusinessEntities bs = new BusinessEntities();
                bs.Date = Convert.ToString(dr["Date"]);
                bs.ReceiptNo = Convert.ToInt32(dr["ReceiptNo"]);
                bs.StudentCode = Convert.ToString(dr["Student_Code"]);
                bs.Name = Convert.ToString(dr["Name"]);
                bs.RollNumber = Convert.ToInt32(dr["RoomNo"]);

                bs.Amount = Convert.ToDecimal(dr["AmountPay"]);
                total += Convert.ToDecimal(dr["AmountPay"]);
                bs.GrandTotal = total;

                if (Convert.ToString(dr["PaymentMode"]).ToUpper() == "CASH")
                {
                    cash += Convert.ToDecimal(dr["AmountPay"]);
                }
                if (Convert.ToString(dr["PaymentMode"]).ToUpper() == "CHEQUE")
                {
                    cheque += Convert.ToDecimal(dr["AmountPay"]);
                }
                bs.calenderfee = cash;
                bs.ComputerFee = cheque;

                bs.TransMode = Convert.ToString(dr["PaymentMode"]);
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
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();
            if (StartDate != "" && EndDate == "")
            {

                datestart = DateTime.ParseExact(StartDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                StartDate = datestart.ToString("dd/MM/yyyy");
            }
            if (StartDate != "" && EndDate != "")
            {
                datestart = DateTime.ParseExact(StartDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                StartDate = datestart.ToString("dd/MM/yyyy");

                dateend = DateTime.ParseExact(EndDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                EndDate = dateend.ToString("dd/MM/yyyy");
            }
            OperationClass operation = new OperationClass();
            DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt1"];
            createhtmlCollectedFeeDetails(dtadmission, "CollectedFeeList", "Collected Fee List", 0, StartDate,  EndDate);

        }
        catch (Exception ex)
        {

            throw;
        }
        return "success";
    }

    public static string createhtmlCollectedFeeDetails(DataTable dt, string FileName, string HearderName, Int32 MinusColumn,string StartDate, string EndDate)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            decimal Total = 0, Totalpaid = 0;
            decimal cash = 0, cheque = 0, totalpaid1 = 0;
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:10.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            sb.Append("<center><Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white; width:80%'> <TR style='border:1px solid black;'>");
            Int32 columncount = dt.Columns.Count - MinusColumn;
            if (dt.Rows.Count <= 65536)
            {
                sb.Append("<TD style='border:1px solid black;' colspan='" + columncount + "'>");
                OperationClass operation = new OperationClass();
                string CollegeName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");

                sb.Append("<div align='center' style='colour:#ffffff; border:1px solid black;'><font size='5px'>" + CollegeName + "</font></div>");

                sb.Append("<div align='center' style='width:100%; color:black; border:1px solid black;'><font size='5px'>" + HearderName + "</font></div>");



                sb.Append("</td></TR>");
                sb.Append("<tr><td align='center' style='colour:#ffffff; border:1px solid black; font size:16px' colspan='8'>From&nbsp;:&emsp;"+StartDate+"&emsp;&emsp;To&nbsp;:&emsp;"+EndDate+"</td></tr>");
                sb.Append("<tr style='border:1px solid black;'>");
                for (Int32 z = 0; z < columncount; z++)
                {
                    sb.Append("<Td style='border:1px solid black;'>");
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
                        sb.Append("<Td style='border:1px solid black;'>");
                        sb.Append(row[i].ToString());
                        sb.Append("</Td>");
                        if (i == 6)
                        {
                            Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                            totalpaid1 = Convert.ToDecimal(row[i]==DBNull.Value?"0":row[i]);
                        }
                    
                            if (Convert.ToString(Convert.ToString(row[i]).ToUpper()) == "CASH")
                            {
                                cash += Convert.ToDecimal(totalpaid1);
                            }
                            
                            else   if (Convert.ToString(Convert.ToString(row[i]).ToUpper()) == "CHEQUE")
                                {
                                    cheque += Convert.ToDecimal(totalpaid1);
                                }
                        
                    }
                    sb.Append("</TR>");
                }
            }
                Total = Totalpaid;
                sb.Append("<TR><td colspan='6' style='border:1px solid black; text-align:center;'>");
                sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman; text-align='center'>Total Amount" + "</font> </td>");
                sb.Append("<td>" + decimal.Round(Total, 2) + "</td><td></td></tr>");
                sb.Append("<tr>");
                sb.Append("<td colspan='3'>Cheque&emsp;&emsp;"+cheque+"</td>");
                sb.Append("<td colspan='3'>Cash&emsp;&emsp;" + cash + "</td>");
                sb.Append("<td>Total&emsp;&emsp;"+decimal.Round(Total,2)+"</td>");
                sb.Append("<td></td>");
                sb.Append("</tr>");
           
                //sb.Append("<td colspan='3'>" + Convert.ToString(dt.Rows[0]["Total1"]).ToUpper() + "</td>");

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
}