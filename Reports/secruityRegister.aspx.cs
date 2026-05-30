using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web;
using System.Data;
using System.Web.Services;
using System.Globalization;
using System.Web.Security;
using System.Web.UI.WebControls.WebParts;
using System.Text;
using System.IO;

public partial class Reports_secruityRegister : System.Web.UI.Page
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
    }
    [WebMethod]
    public static string ViewFile()
    {
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt1"];
            createhtmlsecurity(dtadmission, "secruityRegister", "secruity Register", 0);

        }
        catch (Exception ex)
        {

            throw;
        }
        return "success";
    }
    public static string createhtmlsecurity(DataTable dt, string FileName, string HearderName, Int32 MinusColumn)
     {
        try
        {
            StringBuilder sb = new StringBuilder();
            decimal Total = 0, Totalpaid = 0;
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:10.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            sb.Append("<center><Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white; width:80%'> <TR style='border:1px solid black;'>");
            Int32 columncount = dt.Columns.Count - MinusColumn;
            if (dt.Rows.Count <= 65536)
            {
                sb.Append("<TD style='border:1px solid black;' colspan='" + columncount + 1 + "'>");
                OperationClass operation = new OperationClass();
                string CollegeName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");

                sb.Append("<div align='center' style='colour:#ffffff; border:1px solid black;'><font size='5px'>" + CollegeName + "</font></div>");

                sb.Append("<div align='center' style='width:100%; color:black; border:1px solid black;'><font size='5px'>" + HearderName + "</font></div>");



                sb.Append("</td></TR>");

                sb.Append("<tr style='border:1px solid black;'>");
                sb.Append("<Td style='border:1px solid black; text-align:center;'>Sr.No");
                sb.Append("</Td>");
                for (Int32 z = 0; z < columncount; z++)
                {
                    sb.Append("<Td style='border:1px solid black;'>");
                    sb.Append("<B>");
                    sb.Append(dt.Columns[z].ColumnName);
                    sb.Append("</B>");
                    sb.Append("</Td>");
                }
                sb.Append("</TR>");
                int count = 0;
                foreach (DataRow row in dt.Rows)
                {
                    count++;
                    sb.Append("<TR style='border:1px solid black;'>");
                    sb.Append("<Td style='border:1px solid black; text-align:center;'>" + count + "</Td>");
                    for (int i = 0; i <= columncount - 1; i++)
                    {
                        sb.Append("<Td style='border:1px solid black;'>");
                        sb.Append(row[i].ToString());
                        sb.Append("</Td>");
                        if (i == 13)
                        {
                            Totalpaid += Convert.ToDecimal(row[i] == DBNull.Value ? "0" : row[i]);
                        }
                    }
                    sb.Append("</TR>");
                }
            }
            // Total = Totalpaid;
            // sb.Append("<TR><td colspan='6' style='border:1px solid black; text-align:center;'>");
            // sb.Append("<font style='font-size:10.0pt; font-family:Times New Roman; text-align='center'>Total Amount" + "</font> </td>");
            // sb.Append("<td>" + decimal.Round(Total, 2) + "</td><td></td></tr>");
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



    [WebMethod]
    public static List<BusinessEntities> showdata(string startdate, string enddate, string batchcode, string classID, string Division, string studentcode, string IsUpdated)
    {
        string condition = "";
        decimal total = 0;
        DateTime datestart=new DateTime();
        DateTime dateend =new DateTime();
        DataTable dt = new DataTable(); 
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            if (startdate != "" && enddate == "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");
                condition = condition + " and  DATEDIFF(d,convert(varchar,created_on,101),'" + startdate + "')=0";
            }
            if (startdate != "" && enddate != "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");

                
                condition = condition + " and  DATEDIFF(d,convert(varchar,created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,created_on,101), ' " + enddate + "')>=0";
            }
            if (batchcode != "Select" && batchcode != "" && batchcode != "YYY")
            {
                condition += "and Batch_Code='" + batchcode + "'";
            }
            if (classID != "" && classID != "Select")
            {
                condition += "and Class_name='" + classID + "'";
            }
            if (Division != "Select" && Division != "")
            {
                condition += "and division='" + Division + "'";
            }
            if (studentcode != "YYY")
            {
                condition += " and applicant_type='" + studentcode + "'";
            }
            string insert = string.Format(@"select convert(varchar,admission_date,103) Date,Name,Class_name + '-' + Division Standard,Roll_Number RollNO,SecurityDeposite Amount from tbladmissionfeemaster where isnull(securitydeposite,0) !=0 {0}", condition);
               dt = operation.GetTable4Command(insert);
               HttpContext.Current.Session["dt1"] = dt;
            foreach(DataRow row in dt.Rows)
            {
                BusinessEntities business = new BusinessEntities();
                business.Date = Convert.ToString(row["Date"]);
                business.Name = Convert.ToString(row["Name"]);
                business.Station = Convert.ToString(row["Standard"]);
                business.RollNumber = Convert.ToInt32(row["RollNO"]);
                business.Amount = Convert.ToDecimal(row["Amount"]);
                total += Convert.ToDecimal(row["Amount"]);
                business.GrandTotal = total;
                ilist.Add(business);
            
}
}
        
        catch (Exception)
        {
        }
        return ilist;
    
    }
}

