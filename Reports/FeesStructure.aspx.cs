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
public partial class Reports_FeesStructure : System.Web.UI.Page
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

        DataTable dtview = (DataTable)HttpContext.Current.Session["Feestructure"];

        if (Request.QueryString["Name"] == "Yearly Fees Structure")
            normalexcelfileYearlyFeesStructure(dtview, "Yearly Fees Structure", "Yearly Fees Structure");

    }
    [WebMethod]
    public static List<BusinessEntities> GetFees(string batch, string standard)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass op = new OperationClass();
        DataTable dt = new DataTable();
        decimal Total = 0;
        decimal Totalfee = 0;
        try
        {
            string sql = "";
            string condition = "";
            if (standard != "" && standard != "0" && standard.ToLower() != "select" && standard.ToLower() != "yyy" && standard.ToLower() == "yyy")
            {
                condition += " and batch_for='" + standard + "'";

            }
            if (batch != "" && batch.ToLower() != "yyy" && batch.ToLower() != "select")
            {
                condition += " and batchcode='" + batch + "'";
            }

            sql = string.Format(@"select * from tblbatchmaster where acadmic_year={0} {1} order by Batch_id ", Convert.ToInt32(HttpContext.Current.Session["Year"]),
                condition);
            dt = op.GetTable4Command(sql);
            HttpContext.Current.Session["Feestructure"] = dt;
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    Total = 0;
                    BusinessEntities bs = new BusinessEntities();
                    bs.ClassFor = Convert.ToString(dr["Batch_for"]);
                    bs.AdmissionFee = Convert.ToDecimal(dr["Admission_Fee"]);
                    Total += Convert.ToDecimal(dr["Admission_Fee"]);

                    bs.TutionFee = Convert.ToDecimal(dr["month_fee"])*12;
                    Total += bs.TutionFee;

                    bs.TermFee1 = Convert.ToDecimal(dr["Term_FeeI"]);
                    Total += Convert.ToDecimal(dr["Term_FeeI"]);

                    bs.TermFee2 = Convert.ToDecimal(dr["Term_FeeII"]);
                    Total += Convert.ToDecimal(dr["Term_FeeII"]);

                    if (Convert.ToInt32(dr["Noofcomputermonth"]) == 1)
                    {
                        bs.ComputerFee = Convert.ToDecimal(dr["ITLabfee"]) * 12;
                        Total += bs.ComputerFee;
                    }
                    else if (Convert.ToInt32(dr["Noofcomputermonth"]) == 2)
                    {
                        bs.ComputerFee = Convert.ToDecimal(dr["ITLabfee"]) * 3;
                        Total += bs.ComputerFee;
                    }
                    else if (Convert.ToInt32(dr["Noofcomputermonth"]) == 3)
                    {
                        bs.ComputerFee = Convert.ToDecimal(dr["ITLabfee"]) * 6;
                        Total += bs.ComputerFee;
                    }
                    else if (Convert.ToInt32(dr["Noofcomputermonth"]) == 4)
                    {
                        bs.ComputerFee = Convert.ToDecimal(dr["ITLabfee"]) * 1;
                        Total += bs.ComputerFee;
                    }
                    bs.GrandMaterialCharge = Convert.ToDecimal(dr["MaterialCharge"] == DBNull.Value ? 0 : dr["MaterialCharge"]);
                    Total += bs.GrandMaterialCharge;

                    bs.IDCardFee = Convert.ToDecimal(dr["IDCard"] == DBNull.Value ? 0.00 : dr["IDCard"]) + Convert.ToDecimal(dr["CalenderFee"] == DBNull.Value ? 0.00 : dr["CalenderFee"]);
                    Total += bs.IDCardFee;

                    bs.schoolactivity = Convert.ToDecimal(dr["SchoolActivities"] == DBNull.Value ? 0 : dr["SchoolActivities"]);
                    Total += bs.schoolactivity;

                    bs.sports = Convert.ToDecimal(dr["Sportsfee"] == DBNull.Value ? 0 : dr["Sportsfee"]);
                    Total += bs.sports;

                    bs.OtherFee = Convert.ToDecimal(dr["other_fee"] == DBNull.Value ? 0 : dr["other_fee"]);
                    Total += bs.OtherFee;

                    bs.ExamFee = Convert.ToDecimal(dr["Bookfee"] == DBNull.Value ? 0 : dr["Bookfee"]) * 2;

                    Total += bs.ExamFee;

                    bs.Schoolfund = Convert.ToDecimal(dr["Schoolfund"] == DBNull.Value ? 0 : dr["Schoolfund"]);
                    Total += bs.Schoolfund;

                    bs.UniformFee = Convert.ToDecimal(dr["SecurityDeposit"] == DBNull.Value ? 0 : dr["SecurityDeposit"]);
                    Total += bs.UniformFee;

                    bs.TotalFee = Total;
                    if (Convert.ToString(bs.ClassFor).ToUpper() == "NURSERY" || Convert.ToString(bs.ClassFor).ToUpper() == "NR")
                    {
                        Totalfee = bs.TutionFee + bs.TermFee1 + bs.TermFee2 + bs.ComputerFee + bs.GrandMaterialCharge + bs.IDCardFee +
                            bs.schoolactivity + bs.sports + bs.OtherFee + bs.ExamFee+bs.AdmissionFee;
                        bs.Total_Month_Fee = Totalfee;
                    }
                    else if (Convert.ToString(bs.ClassFor).ToUpper() == "PG" || Convert.ToString(bs.ClassFor).ToUpper() == "PLAY GROUP")
                    {
                        Totalfee = bs.TutionFee + bs.TermFee1 + bs.TermFee2 + bs.ComputerFee + bs.GrandMaterialCharge + bs.IDCardFee +
                               bs.schoolactivity + bs.sports + bs.OtherFee + bs.ExamFee + bs.AdmissionFee;
                        bs.Total_Month_Fee = Totalfee;

                    }
                    else if (Convert.ToString(bs.ClassFor).ToUpper() == "FIRST" || Convert.ToString(bs.ClassFor).ToUpper() == "I")
                    {
                        Totalfee = bs.TutionFee + bs.TermFee1 + bs.TermFee2 + bs.ComputerFee + bs.GrandMaterialCharge + bs.IDCardFee +
                            bs.schoolactivity + bs.sports + bs.OtherFee + bs.ExamFee + bs.AdmissionFee;
                        bs.Total_Month_Fee = Totalfee;
                    }
                    else if (Convert.ToString(bs.ClassFor).ToUpper() == "FIFTH" || Convert.ToString(bs.ClassFor).ToUpper() == "V")
                    {
                        Totalfee = bs.TutionFee + bs.TermFee1 + bs.TermFee2 + bs.ComputerFee + bs.GrandMaterialCharge + bs.IDCardFee +
                            bs.schoolactivity + bs.sports + bs.OtherFee + bs.ExamFee + bs.AdmissionFee;
                        bs.Total_Month_Fee = Totalfee;
                    }
                    else
                    {
                        Totalfee = bs.TutionFee + bs.TermFee1 + bs.TermFee2 + bs.ComputerFee + bs.GrandMaterialCharge + bs.IDCardFee +
                               bs.schoolactivity + bs.sports + bs.OtherFee + bs.ExamFee;
                        bs.Total_Month_Fee = Totalfee;

                    }
                    ilist.Add(bs);
                }
            }
        }
        catch (Exception ex)
        {

        }
        return ilist;
    }
    [WebMethod]
    public static string view()
    {
        try
        {
            Reports_FeesStructure fs = new Reports_FeesStructure();
            DataTable dt = (DataTable)HttpContext.Current.Session["Feestructure"];
            createfeestructure(dt, "feestructre", " Yearly Fees Structure", 0);
        }
        catch (Exception ex)
        {
            throw;
        }
        return "success";
    }

    public static string  createfeestructure(DataTable dt, string Filename, string HeaderName, Int32 MinusColumn)
    {
        try
        {
              StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            Int32 columncount = dt.Columns.Count - MinusColumn;

            int str = 0;
            string totalold = "";
            
            if (dt.Rows.Count <= 65536)
            {
               // sb.Append("<TD style='border:1px solid black;' colspan='" + columncount + "'>");
                OperationClass operation = new OperationClass();
                string CollegeName = string.Format("select * from tblcompanymaster where Isselected=1");
                DataTable dt1 = new DataTable();
                int count = 1;
                dt1 = operation.GetTable4Command(CollegeName);
                sb.Append("<Table border='1'  cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white; width:100%;'>");
                sb.Append("<tr><td style='font:bold ;font-size:14.0pt' colspan='17'><center>" + dt1.Rows[0]["CompanyName"] + "</center></td></tr>");
                sb.Append("<tr><td colspan='17'  style='font-weight:bold;' ><center>Yearly Fees Structure</center></td></tr>");
                sb.Append("<tr><td colspan='17'  style='font-weight:bold;' ><center>Acadmic Year:" + Convert.ToString(HttpContext.Current.Session["acadmicyear"]) + "</center></td></tr>");

                sb.Append("<tr><td rowspan='1' class='leftborder' style='font-size:10.0pt; font-weight:bold;' align='center'>Sr.No.</td>");
                sb.Append("<td rowspan='1' class='leftborder' style='font-size:10.0pt; font-weight:bold;' align='center'>Standard</td>");

                //sb.Append("<td colspan='14' class='leftborder'><center><b>New Admission</b></center></td>");
                //sb.Append("<td colspan='1' class='leftborder' align='center'><b>Old Admission</b></td>");
                //sb.Append("</tr>");
                //sb.Append("<tr>");
                
                sb.Append("<td class='signborder' style='font-size:10.0pt; font-weight:bold;' align='center'>Admission</td>");
                sb.Append("<td class='signborder' style='font-size:10.0pt; font-weight:bold;' align='center'>Tuition</td>");
                sb.Append("<td class='signborder' style='font-size:10.0pt; font-weight:bold;' align='center'>Term I</td>");
                sb.Append("<td class='signborder' style='font-size:10.0pt; font-weight:bold;' align='center'>Term II</td>");
                sb.Append("<td class='signborder' style='font-size:10.0pt; font-weight:bold;' align='center'>Other</td>");
                sb.Append("<td class='signborder' style='font-size:10.0pt; font-weight:bold;' align='center'>Computer</td>");
                sb.Append("<td class='signborder' style='font-size:10.0pt; font-weight:bold;' align='center'>IDCard/Calender</td>");
                sb.Append("<td class='signborder' style='font-size:10.0pt; font-weight:bold;' align='center'>Material Charges</td>");
                sb.Append("<td class='signborder' style='font-size:10.0pt; font-weight:bold;' align='center'>Activity</td>");
                sb.Append("<td class='signborder' style='font-size:10.0pt; font-weight:bold;' align='center'>Sports</td>");

                sb.Append("<td class='signborder' style='font-size:10.0pt; font-weight:bold;' align='center'>Exam</td>");
                sb.Append("<td class='signborder' style='font-size:10.0pt; font-weight:bold;' align='center'>SD Fund</td>");
                sb.Append("<td class='signborder' style='font-size:10.0pt; font-weight:bold;' align='center'>SD</td>");
                sb.Append("<td class='signborder' style='font-size:10.0pt; font-weight:bold;' align='center'>	New Admission Total</td>");
                sb.Append("<td class='signborder' style='font-size:10.0pt; font-weight:bold;' align='center'>Old Admission Total</td>");
                sb.Append("</tr>");
                foreach (DataRow dr in dt.Rows)
                {
                   
                    sb.Append("<tr><td class='signborder' style='font-size:10.0pt' align='center'>" +count+ "</td>");
                    sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>" + dr["Batch_For"] + "</td>");
                    sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>" + Convert.ToInt32(dr["Admission_Fee"] == DBNull.Value ? 0 : dr["Admission_Fee"]) + ".00</td>");
                    sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>" + (Convert.ToInt32(dr["Tution_Fee"] == DBNull.Value ? 0 : dr["month_fee"]))*12 + ".00</td>");
                    sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>" + Convert.ToInt32(dr["Term_FeeI"] == DBNull.Value ? 0 : dr["Term_FeeI"]) + ".00</td>");
                    sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>" + Convert.ToInt32(dr["Term_FeeII"] == DBNull.Value ? 0 : dr["Term_FeeII"]) + ".00</td>");
                    sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>" + Convert.ToInt32(dr["other_fee"] == DBNull.Value ? 0 : dr["other_fee"]) + ".00</td>");
                    
                    if (Convert.ToInt32(dr["Noofcomputermonth"]) == 1)
                    {
                     
                        sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>" + (Convert.ToInt32(dr["ITLabfee"] == DBNull.Value ? 0 : dr["ITLabfee"])) * 12 + ".00</td>");
                    }
                    else if (Convert.ToInt32(dr["Noofcomputermonth"]) == 2)
                    {
                        sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>" + (Convert.ToInt32(dr["ITLabfee"] == DBNull.Value ? 0 : dr["ITLabfee"])) * 6 + ".00</td>");
                    }
                    else if (Convert.ToInt32(dr["Noofcomputermonth"]) == 3)
                    {
                        sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>" + (Convert.ToInt32(dr["ITLabfee"] == DBNull.Value ? 0 : dr["ITLabfee"])) * 4 + ".00</td>");
                    }
                    else if (Convert.ToInt32(dr["Noofcomputermonth"]) == 4)
                    {
                        sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>" + (Convert.ToInt32(dr["ITLabfee"] == DBNull.Value ? 0 : dr["ITLabfee"])) * 3 + ".00</td>");
                    }
                    else {
                        sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>" + (Convert.ToInt32(dr["ITLabfee"] == DBNull.Value ? 0 : dr["ITLabfee"])) + ".00</td>");
                    }

                    sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>" + Convert.ToInt32(dr["MaterialCharge"] == DBNull.Value ? 0 : dr["MaterialCharge"]) + ".00</td>");
                    string id = Convert.ToString(Convert.ToInt32(dr["IDCard"] == DBNull.Value ? 0 : dr["IDCard"]) + Convert.ToInt32(dr["CalenderFee"] == DBNull.Value ? 0 : dr["CalenderFee"]));
                    sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>" +id +".00</td>");
                    sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>" + Convert.ToInt32(dr["SchoolActivities"] == DBNull.Value ? 0 : dr["SchoolActivities"]) + ".00</td>");
                    sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>" + Convert.ToInt32(dr["Sportsfee"] == DBNull.Value ? 0 : dr["Sportsfee"]) + ".00</td>");
                    sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>" + (Convert.ToInt32(dr["Bookfee"] == DBNull.Value ? 0 : dr["Bookfee"])) * 2+ ".00</td>");
                    sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>" + Convert.ToInt32(dr["Schoolfund"] == DBNull.Value ? 0 : dr["Schoolfund"]) + ".00</td>");
                    sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>" + Convert.ToInt32(dr["SecurityDeposit"] == DBNull.Value ? 0 : dr["SecurityDeposit"]) + ".00</td>");
                    //sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>" + Convert.ToInt32(dr["Total_Fee"] == DBNull.Value ? 0 : dr["Total_Fee"]) + ".00</td>");
                    str = Convert.ToInt32(dr["Total_Fee"] == DBNull.Value ? 0 : dr["Total_Fee"]) + Convert.ToInt32(dr["SecurityDeposit"] == DBNull.Value ? 0 : dr["SecurityDeposit"]) - Convert.ToInt32(dr["FormFee"] == DBNull.Value ? 0 : dr["FormFee"]);
                    sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>" + str+ ".00</td>");
                    if (Convert.ToString(dr["Batch_for"]).ToUpper() == "NURSERY" || Convert.ToString(dr["Batch_for"]).ToUpper() == "NR")
                    {
                        totalold = Convert.ToString(Convert.ToInt32(dr["Total_Fee"]));
                        sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>" + totalold + ".00</td></tr>");
                    }
                    else if (Convert.ToString(dr["Batch_for"]).ToUpper() == "PLAY GROUP" || Convert.ToString(dr["Batch_for"]).ToUpper() == "PG")
                    {
                        totalold = Convert.ToString(Convert.ToInt32(dr["Total_Fee"]));
                        sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>" + totalold + ".00</td></tr>");

                    }
                    else if (Convert.ToString(dr["Batch_for"]).ToUpper() == "FIRST" || Convert.ToString(dr["Batch_for"]).ToUpper() == "I")
                    {
                        totalold = Convert.ToString(Convert.ToInt32(dr["Total_Fee"]) - Convert.ToInt32(dr["Schoolfund"] == DBNull.Value ? 0 : dr["Schoolfund"]));
                        sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>" + totalold + ".00</td></tr>");

                    }
                    else if (Convert.ToString(dr["Batch_for"]).ToUpper() == "FIFTH" || Convert.ToString(dr["Batch_for"]).ToUpper() == "V")
                    {
                        totalold = Convert.ToString(Convert.ToInt32(dr["Total_Fee"]) - Convert.ToInt32(dr["Schoolfund"] == DBNull.Value ? 0 : dr["Schoolfund"]));
                        sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>" + totalold + ".00</td></tr>");

                    }
                    else 
                    {
                        totalold = Convert.ToString(Convert.ToInt32(dr["Total_Fee"]) - Convert.ToInt32(dr["Schoolfund"] == DBNull.Value ? 0 : dr["Schoolfund"]) - Convert.ToInt32(dr["Admission_Fee"] == DBNull.Value ? 0 : dr["Admission_Fee"]) - Convert.ToInt32(dr["FormFee"] == DBNull.Value ? 0 : dr["FormFee"]));
                        sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>" + totalold + ".00</td></tr>");

                    }
                    //if (Convert.ToString(dr["Batch_for"]).ToUpper() == "NURSERY")
                    //{
                    //    sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>00</td></tr>");
                    //}
                    //else  if (Convert.ToString(dr["Batch_for"]).ToUpper() == "NR")
                    //{
                    //    sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>00</td></tr>");
                    //}
                    //else if (Convert.ToString(dr["Batch_for"]).ToUpper() == "PG")
                    //{
                    //    sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>00</td></tr>");
                    //}
                    //else
                    //{

                    //}
                    count++;
                }
             
               // sb.Append("</tr>");
                sb.Append("</table>");

            
            }
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/"));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/" + Filename + ".html"));
            if (ff.Exists)
                ff.Delete();
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Filename + ".html", false);
            StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + Filename + ".html", false);
            sw.WriteLine(sb);
            sw.Close();

            sw1.WriteLine(sb);
            sw1.Close();
            sb = null;
        }
        catch(Exception ex) 
        {
            throw ex;
        }
        return Filename + ".html";
    }


    private void normalexcelfileYearlyFeesStructure(DataTable dt, string FileName, string HearderName)
    {
        try
        {
            // DataTable dt = (DataTable)HttpContext.Current.Session["dt"];
            //  DataTable dt = (DataTable)HttpContext.Current.Session["dt"];

            decimal Total = 0, Paid = 0, Discount = 0, Balance = 0, latefee = 0;
            int str = 0;
            string totalold = "";
            

            if (dt.Rows.Count > 0)
            {
                HttpContext context = HttpContext.Current;
                context.Response.Clear();
                context.Response.ClearContent();
                context.Response.ClearHeaders();
                context.Response.Buffer = true;
                context.Response.ContentType = "application/vnd.ms-excel";
                context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                context.Response.AddHeader("content-disposition", "attachment;filename=Report_" + DateTime.Now + ".xls");
                context.Response.ContentEncoding = Encoding.UTF8;
                context.Response.Charset = "";
                context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
                context.Response.Write("<BR><BR><BR>");
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                DataTable dt1 = new DataTable();
                dt1 = operation.GetTable4Command(SchoolName);
                context.Response.Write("<div align='center'  style='width:100%;font-weight:bold;  font-family:algerian;'><font size='14.0pt'>" + SchoolName.ToUpper() + "</font></div>");
                context.Response.Write("<div align='center'  style='font-weight:bold;' ><center>Yearly Fees Structure</center></div>");
                context.Response.Write("<div align='center'  style='font-weight:bold;' ><center>Acadmic Year:" + Convert.ToString(HttpContext.Current.Session["acadmicyear"]) + "</center></div>");

                //  context.Response.Write("<div align='center'  style='width:100%;font-weight:bold'><font size='12.0pt'>" + Convert.ToString(Request.QueryString["Heading"]) + " for " + Convert.ToString(dt.Rows[0]["Standard"]) + " - " + DateTime.Today.ToString("dd/MM/yyyy") + "</font></div>");
                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
                if (dt.Rows.Count <= 65536)
                {
                    int ColumnNo = dt.Columns.Count;
                    //if (MinusColumn != "" && MinusColumn != null && MinusColumn.ToLower() != "null")
                    //    ColumnNo = ColumnNo - Convert.ToInt32(MinusColumn);
                    ////for (int i = 0; i < ColumnNo; i++)
                    //{
                    //    context.Response.Write("<Td>");
                    //    context.Response.Write("<B>");
                    //    context.Response.Write(dt.Columns[i].ColumnName.ToUpper());
                    //    context.Response.Write("</B>");
                    //    context.Response.Write("</Td>");
                    //}
                    context.Response.Write("<tr><td rowspan='1' class='leftborder' style='font-size:10.0pt; font-weight:bold;' align='center'>Sr.No.</td>");
                    context.Response.Write("<td rowspan='1' class='leftborder' style='font-size:10.0pt; font-weight:bold;' align='center'>Standard</td>");

                    context.Response.Write("<td class='signborder' style='font-size:10.0pt; font-weight:bold;' align='center'>Admission</td>");
                    context.Response.Write("<td class='signborder' style='font-size:10.0pt; font-weight:bold;' align='center'>Tuition</td>");
                    context.Response.Write("<td class='signborder' style='font-size:10.0pt; font-weight:bold;' align='center'>Term I</td>");
                    context.Response.Write("<td class='signborder' style='font-size:10.0pt; font-weight:bold;' align='center'>Term II</td>");
                    context.Response.Write("<td class='signborder' style='font-size:10.0pt; font-weight:bold;' align='center'>Other</td>");
                    context.Response.Write("<td class='signborder' style='font-size:10.0pt; font-weight:bold;' align='center'>Computer</td>");
                    context.Response.Write("<td class='signborder' style='font-size:10.0pt; font-weight:bold;' align='center'>IDCard/Calender</td>");
                    context.Response.Write("<td class='signborder' style='font-size:10.0pt; font-weight:bold;' align='center'>Material Charges</td>");
                    context.Response.Write("<td class='signborder' style='font-size:10.0pt; font-weight:bold;' align='center'>Activity</td>");
                    context.Response.Write("<td class='signborder' style='font-size:10.0pt; font-weight:bold;' align='center'>Sports</td>");

                    context.Response.Write("<td class='signborder' style='font-size:10.0pt; font-weight:bold;' align='center'>Exam</td>");
                    context.Response.Write("<td class='signborder' style='font-size:10.0pt; font-weight:bold;' align='center'>SD Fund</td>");
                    context.Response.Write("<td class='signborder' style='font-size:10.0pt; font-weight:bold;' align='center'>SD</td>");
                    context.Response.Write("<td class='signborder' style='font-size:10.0pt; font-weight:bold;' align='center'>	New Admission Total</td>");
                    context.Response.Write("<td class='signborder' style='font-size:10.0pt; font-weight:bold;' align='center'>Old Admission Total</td>");

                    context.Response.Write("</TR>");

                    int count = 1;
                    //foreach (DataRow row in dt.Rows)

                    foreach (DataRow dr in dt.Rows)
                    {

                        context.Response.Write("<tr><td class='signborder' style='font-size:10.0pt' align='center'>" + count + "</td>");
                        context.Response.Write("<td class='signborder' style='font-size:10.0pt' align='center'>" + dr["Batch_For"] + "</td>");
                        context.Response.Write("<td class='signborder' style='font-size:10.0pt' align='center'>" + Convert.ToInt32(dr["Admission_Fee"] == DBNull.Value ? 0 : dr["Admission_Fee"]) + ".00</td>");
                        context.Response.Write("<td class='signborder' style='font-size:10.0pt' align='center'>" + (Convert.ToInt32(dr["Tution_Fee"] == DBNull.Value ? 0 : dr["month_fee"])) * 12 + ".00</td>");
                        context.Response.Write("<td class='signborder' style='font-size:10.0pt' align='center'>" + Convert.ToInt32(dr["Term_FeeI"] == DBNull.Value ? 0 : dr["Term_FeeI"]) + ".00</td>");
                        context.Response.Write("<td class='signborder' style='font-size:10.0pt' align='center'>" + Convert.ToInt32(dr["Term_FeeII"] == DBNull.Value ? 0 : dr["Term_FeeII"]) + ".00</td>");
                        context.Response.Write("<td class='signborder' style='font-size:10.0pt' align='center'>" + Convert.ToInt32(dr["other_fee"] == DBNull.Value ? 0 : dr["other_fee"]) + ".00</td>");

                        if (Convert.ToInt32(dr["Noofcomputermonth"]) == 1)
                        {

                            context.Response.Write("<td class='signborder' style='font-size:10.0pt' align='center'>" + (Convert.ToInt32(dr["ITLabfee"] == DBNull.Value ? 0 : dr["ITLabfee"])) * 12 + ".00</td>");
                        }
                        else if (Convert.ToInt32(dr["Noofcomputermonth"]) == 2)
                        {
                            context.Response.Write("<td class='signborder' style='font-size:10.0pt' align='center'>" + (Convert.ToInt32(dr["ITLabfee"] == DBNull.Value ? 0 : dr["ITLabfee"])) * 6 + ".00</td>");
                        }
                        else if (Convert.ToInt32(dr["Noofcomputermonth"]) == 3)
                        {
                            context.Response.Write("<td class='signborder' style='font-size:10.0pt' align='center'>" + (Convert.ToInt32(dr["ITLabfee"] == DBNull.Value ? 0 : dr["ITLabfee"])) * 4 + ".00</td>");
                        }
                        else if (Convert.ToInt32(dr["Noofcomputermonth"]) == 4)
                        {
                            context.Response.Write("<td class='signborder' style='font-size:10.0pt' align='center'>" + (Convert.ToInt32(dr["ITLabfee"] == DBNull.Value ? 0 : dr["ITLabfee"])) * 3 + ".00</td>");
                        }
                        else
                        {
                            context.Response.Write("<td class='signborder' style='font-size:10.0pt' align='center'>" + (Convert.ToInt32(dr["ITLabfee"] == DBNull.Value ? 0 : dr["ITLabfee"])) + ".00</td>");
                        }

                        context.Response.Write("<td class='signborder' style='font-size:10.0pt' align='center'>" + Convert.ToInt32(dr["MaterialCharge"] == DBNull.Value ? 0 : dr["MaterialCharge"]) + ".00</td>");
                        string id = Convert.ToString(Convert.ToInt32(dr["IDCard"] == DBNull.Value ? 0 : dr["IDCard"]) + Convert.ToInt32(dr["CalenderFee"] == DBNull.Value ? 0 : dr["CalenderFee"]));
                        context.Response.Write("<td class='signborder' style='font-size:10.0pt' align='center'>" + id + ".00</td>");
                        context.Response.Write("<td class='signborder' style='font-size:10.0pt' align='center'>" + Convert.ToInt32(dr["SchoolActivities"] == DBNull.Value ? 0 : dr["SchoolActivities"]) + ".00</td>");
                        context.Response.Write("<td class='signborder' style='font-size:10.0pt' align='center'>" + Convert.ToInt32(dr["Sportsfee"] == DBNull.Value ? 0 : dr["Sportsfee"]) + ".00</td>");
                        context.Response.Write("<td class='signborder' style='font-size:10.0pt' align='center'>" + (Convert.ToInt32(dr["Bookfee"] == DBNull.Value ? 0 : dr["Bookfee"])) * 2 + ".00</td>");
                        context.Response.Write("<td class='signborder' style='font-size:10.0pt' align='center'>" + Convert.ToInt32(dr["Schoolfund"] == DBNull.Value ? 0 : dr["Schoolfund"]) + ".00</td>");
                        context.Response.Write("<td class='signborder' style='font-size:10.0pt' align='center'>" + Convert.ToInt32(dr["SecurityDeposit"] == DBNull.Value ? 0 : dr["SecurityDeposit"]) + ".00</td>");
                        //sb.Append("<td class='signborder' style='font-size:10.0pt' align='center'>" + Convert.ToInt32(dr["Total_Fee"] == DBNull.Value ? 0 : dr["Total_Fee"]) + ".00</td>");
                        str = Convert.ToInt32(dr["Total_Fee"] == DBNull.Value ? 0 : dr["Total_Fee"]) + Convert.ToInt32(dr["SecurityDeposit"] == DBNull.Value ? 0 : dr["SecurityDeposit"]) - Convert.ToInt32(dr["FormFee"] == DBNull.Value ? 0 : dr["FormFee"]);
                        context.Response.Write("<td class='signborder' style='font-size:10.0pt' align='center'>" + str + ".00</td>");
                        if (Convert.ToString(dr["Batch_for"]).ToUpper() == "NURSERY" || Convert.ToString(dr["Batch_for"]).ToUpper() == "NR")
                        {
                            totalold = Convert.ToString(Convert.ToInt32(dr["Total_Fee"]));
                            context.Response.Write("<td class='signborder' style='font-size:10.0pt' align='center'>" + totalold + ".00</td></tr>");
                        }
                        else if (Convert.ToString(dr["Batch_for"]).ToUpper() == "PLAY GROUP" || Convert.ToString(dr["Batch_for"]).ToUpper() == "PG")
                        {
                            totalold = Convert.ToString(Convert.ToInt32(dr["Total_Fee"]));
                            context.Response.Write("<td class='signborder' style='font-size:10.0pt' align='center'>" + totalold + ".00</td></tr>");

                        }
                        else if (Convert.ToString(dr["Batch_for"]).ToUpper() == "FIRST" || Convert.ToString(dr["Batch_for"]).ToUpper() == "I")
                        {
                            totalold = Convert.ToString(Convert.ToInt32(dr["Total_Fee"]) - Convert.ToInt32(dr["Schoolfund"] == DBNull.Value ? 0 : dr["Schoolfund"]));
                            context.Response.Write("<td class='signborder' style='font-size:10.0pt' align='center'>" + totalold + ".00</td></tr>");

                        }
                        else if (Convert.ToString(dr["Batch_for"]).ToUpper() == "FIFTH" || Convert.ToString(dr["Batch_for"]).ToUpper() == "V")
                        {
                            totalold = Convert.ToString(Convert.ToInt32(dr["Total_Fee"]) - Convert.ToInt32(dr["Schoolfund"] == DBNull.Value ? 0 : dr["Schoolfund"]));
                            context.Response.Write("<td class='signborder' style='font-size:10.0pt' align='center'>" + totalold + ".00</td></tr>");

                        }
                        else
                        {
                            totalold = Convert.ToString(Convert.ToInt32(dr["Total_Fee"]) - Convert.ToInt32(dr["Schoolfund"] == DBNull.Value ? 0 : dr["Schoolfund"]) - Convert.ToInt32(dr["Admission_Fee"] == DBNull.Value ? 0 : dr["Admission_Fee"]) - Convert.ToInt32(dr["FormFee"] == DBNull.Value ? 0 : dr["FormFee"]));
                            context.Response.Write("<td class='signborder' style='font-size:10.0pt' align='center'>" + totalold + ".00</td></tr>");

                        }
                        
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

        }
    }


}