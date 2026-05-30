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

public partial class Boarding_SecurityDepositeRegister : System.Web.UI.Page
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
        DataTable dt = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        DateTime datestart = new DateTime();
        DateTime dateend = new DateTime();
        string date = StartDate + "-" + EndDate;
        HttpContext.Current.Session["date"] = date;
        decimal Totol = 0, Totalpaid = 0, Totalbalance = 0;
        decimal totlreturn = 0;
        decimal receivedamount = 0, retrunamount = 0;
        try
        {
            if (StartDate != "" && EndDate == "")
            {

                datestart = DateTime.ParseExact(StartDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                StartDate = datestart.ToString("MM/dd/yyyy");
                condition = condition + " and  DATEDIFF(d,convert(varchar,a.date,101),'" + StartDate + "')=0";

            }
            if (StartDate != "" && EndDate != "")
            {
                datestart = DateTime.ParseExact(StartDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                StartDate = datestart.ToString("MM/dd/yyyy");

                dateend = DateTime.ParseExact(EndDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                EndDate = dateend.ToString("MM/dd/yyyy");

                condition = condition + " and  DATEDIFF(d,convert(varchar,a.date,101),'" + StartDate + "')<=0 and DATEDIFF(d,convert(varchar,a.date,101),'" + EndDate + "')>=0";

            }

            qry = string.Format(@"select convert(varchar,a.Created_On,103)Date, a.StudentCode as 'Student Code',c.Name +'  '+ c.Father_Name +'  '+ c.Surname as 'Name',a.RoomNo,a.SecurityDeposite,
a.SecurityDeposite 'Received Amount',b.returnamt 'Return Amount',(isnull(a.SecurityDeposite,0)-isnull(b.ReturnAmt,0))'Balance Amount'
from tblBoarding_HostelRegister a left join tblBoarding_RefundSecurityDeposite b
on a.studentcode=b.StudentCode
,tbladmissionfeemaster c
where a.StudentCode=c.Applicant_type
and a.Academic_year=c.Acadmic_Year and c.acadmic_year={1} {0}", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            dt = op.GetTable4Command(qry);
            // result = op.ConvertDataTableTojSonString(dt);

            HttpContext.Current.Session["dt1"] = dt;
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    BusinessEntities bs = new BusinessEntities();
                    bs.Name = Convert.ToString(dr["Name"]);
                    bs.RollNumber = Convert.ToInt32(dr["RoomNo"]);
                    bs.StudentCode = Convert.ToString(dr["Student Code"]);
                    bs.Date = Convert.ToString(dr["Date"]);

                    bs.Amount = Convert.ToDecimal(dr["SecurityDeposite"]);
                    Totol += Convert.ToDecimal(dr["SecurityDeposite"]);
                    bs.GrandTotal = Totol;

                    bs.PaidFee = Convert.ToDecimal(dr["Received Amount"] == "" ? "0" : dr["Received Amount"] == DBNull.Value ? "0" : dr["Received Amount"]);
                    Totalpaid += Convert.ToDecimal(dr["Received Amount"] == "" ? "0" : dr["Received Amount"] == DBNull.Value ? "0" : dr["Received Amount"]);
                    bs.GrandTotalFee = Totalpaid;

                    bs.balanceamount = Convert.ToDecimal(dr["Balance Amount"] == "" ? "0" : dr["Balance Amount"] == DBNull.Value ? "0" : dr["Balance Amount"]);
                    Totalbalance += Convert.ToDecimal(dr["Balance Amount"] == "" ? "0" : dr["Balance Amount"] == DBNull.Value ? "0" : dr["Balance Amount"]);
                    bs.GrandTuition = Totalbalance;

                    bs.Total_Month_Fee = Convert.ToDecimal(dr["Return Amount"] == "" ? "0" : dr["Return Amount"] == DBNull.Value ? "0" : dr["Return Amount"]);
                    totlreturn += Convert.ToDecimal(dr["Return Amount"] == "" ? "0" : dr["Return Amount"] == DBNull.Value ? "0" : dr["Return Amount"]);
                    bs.GrandTotalPaidFee = totlreturn;

                    //bs.balanceamount = Convert.ToDecimal(dr["Received Amount"] == "" ? "0" : dr["Received Amount"] == DBNull.Value ? "0" : dr["Received Amount"]) - Convert.ToDecimal(dr["Balance Amount"] == "" ? "0" : dr["Balance Amount"] == DBNull.Value ? "0" : dr["Balance Amount"]);
                    //Totalbalance += Convert.ToDecimal(dr["Received Amount"] == "" ? "0" : dr["Received Amount"] == DBNull.Value ? "0" : dr["Received Amount"]) - Convert.ToDecimal(dr["Balance Amount"] == "" ? "0" : dr["Balance Amount"] == DBNull.Value ? "0" : dr["Balance Amount"]);
                    //bs.GrandTuition = Totalbalance;
                    
                    ilist.Add(bs);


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
            OperationClass operation = new OperationClass();
            DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt1"];
            createhtmlSecurityDeposite(dtadmission, "SecurityDeposite", "Security Deposite List", 0);

        }
        catch (Exception ex)
        {

            throw;
        }

    }

    public static string createhtmlSecurityDeposite(DataTable dt, string FileName, string HearderName, Int32 MinusColumn)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            decimal totalamount = 0, totalpaid = 0, totalbalance = 0, TotalAmount = 0, TotalPaid = 0, TotalBalance = 0;
            decimal totaoreturn = 0, TOTAL = 0;
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:10.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            sb.Append("<center><Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white; width:100%'> <TR style='border:1px solid black;'>");
            Int32 columncount = dt.Columns.Count - MinusColumn;
            if (dt.Rows.Count <= 65536)
            {
                sb.Append("<TD style='border:1px solid black;' colspan='" + columncount + "'>");
                OperationClass operation = new OperationClass();
                string CollegeName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");

                sb.Append("<div align='center' style='colour:#ffffff; border:1px solid black;'><font size='5px'>" + CollegeName + "</font></div>");

                sb.Append("<div align='center' style='width:100%; color:black; border:1px solid black;'><font size='5px'>" + HearderName + "</font></div>");



                sb.Append("</td></TR>");

                sb.Append("<tr style='border:1px solid black;'>");
                for (Int32 z = 0; z < columncount; z++)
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
                        if (i==0 ||i==1)
                        {
                            sb.Append("<Td style='border:1px solid black;' align='center'>");
                            sb.Append(row[i].ToString());
                            sb.Append("</Td>");
                        }
                        if (i == 2)
                        {
                            sb.Append("<Td style='border:1px solid black; width:20%;' align='center'>");
                            sb.Append(row[i].ToString());
                            sb.Append("</Td>");
                        }
                        if (i == 3)
                        {
                            sb.Append("<Td style='border:1px solid black;' align='center'>");
                            sb.Append(row[i] == DBNull.Value ? 0 : row[i]);
                            sb.Append("</Td>");
                        }
                        if (i == 4)
                        {
                            sb.Append("<Td style='border:1px solid black;' align='center'>");
                            sb.Append(row[i] == DBNull.Value ? 0 : row[i]);
                            sb.Append("</Td>");
                        }
                        if (i == 5)
                        {
                            sb.Append("<Td style='border:1px solid black;' align='center'>");
                            sb.Append(row[i]==DBNull.Value?0:row[i]);
                            sb.Append("</Td>");
                        }
                        if (i == 6)
                        {
                            sb.Append("<Td style='border:1px solid black;' align='center'>");
                            sb.Append(row[i] == DBNull.Value ? 0 : row[i]);
                            sb.Append("</Td>");
                        }
                        if (i == 7)
                        {
                            sb.Append("<Td style='border:1px solid black;' align='center'>");
                            sb.Append(row[i] == DBNull.Value ? 0 : row[i]);
                            sb.Append("</Td>");
                        }

                        if (i == 4)
                        {
                           totalamount +=Convert.ToDecimal(row[i]==DBNull.Value?0:row[i]);
                        }
                        if (i == 5)
                        {
                            totalpaid += Convert.ToDecimal(row[i]==DBNull.Value?0:row[i]);
                        }
                        if (i == 6)
                        {
                            TotalBalance += Convert.ToDecimal(row[i]==DBNull.Value?0:row[i]);
                        }
                        if (i == 7)
                        {
                            totaoreturn += Convert.ToDecimal(row[i] == DBNull.Value ? 0 : row[i]);
                        }

                    }
                    sb.Append("</TR>");
                }
                TotalAmount = totalamount;
                TotalPaid = totalpaid;
                totalbalance = TotalBalance;
                TOTAL = totaoreturn;
                sb.Append("<TR><td colspan='4' style='border:1px solid black; text-align:center;'>");
                sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman; text-align='center'>Total Amount" + "</font> </td>");
                // sb.Append("<td colspan='3'>" + Convert.ToString(dt.Rows[0]["Total1"]).ToUpper() + "</td>");
                sb.Append("<td align='center'>" + TotalAmount + ".00</td>");
                sb.Append("<td align='center'>" + TotalPaid + ".00</td>");
                sb.Append("<td align='center'>" + totalbalance + ".00</td>");
                sb.Append("<td align='center'>" + TOTAL + ".00</td></TR>");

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
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return FileName + ".html";
    }
}
