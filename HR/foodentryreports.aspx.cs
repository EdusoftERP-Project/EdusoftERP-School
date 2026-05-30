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

public partial class HR_foodentryreports : System.Web.UI.Page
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
    public static List<BusinessEntities> Getbookdetails(string START, string END)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "", orderClause = "";
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();
            if (START != "" && END == "")
            {

                datestart = DateTime.ParseExact(START, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                START = datestart.ToString("MM/dd/yyyy");

                condition = condition + "   DATEDIFF(d,convert(varchar,a.created_on,101),'" + START + "')=0";
                orderClause = " order by convert(varchar,a.created_on,103) asc";
            }
            if (START != "" && END != "")
            {

                datestart = DateTime.ParseExact(START, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                START = datestart.ToString("MM/dd/yyyy");
                dateend = DateTime.ParseExact(END, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                END = dateend.ToString("MM/dd/yyyy");
                condition = condition + "  DATEDIFF(d,convert(varchar,a.created_on,101),'" + START + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101),'" + END + "')>=0";
                orderClause = " order by convert(varchar,a.created_on,103) asc";
            }



            string sqlstock = (string.Format(@"select staffid,name,breakfast,lunch,dinner,[total amount] from tblfoodentry a where {0}{1}", condition, orderClause));

            DataTable dtadmission = operation.GetTable4Command(sqlstock);
            if (dtadmission.Rows.Count > 0)
            {
                //save datatable for download
                HttpContext.Current.Session["dt"] = dtadmission;
                foreach (DataRow row in dtadmission.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.ID = Convert.ToInt32(row["staffid"]);
                    bussiness.Name = Convert.ToString(row["name"]);
                    bussiness.balanceamount = Convert.ToDecimal(row["breakfast"]);
                    bussiness.BalanceFee = Convert.ToDecimal(row["lunch"]);
                    bussiness.BalanceFeeNEW = Convert.ToDecimal(row["dinner"]);
                    bussiness.audiovisualfee = Convert.ToDecimal(row["total amount"]);
                    ilist.Add(bussiness);
                }
            }

        }
        catch (Exception)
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
            DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt"];
            userentry abc = new userentry();
            abc.createhtmluser(dtadmission, "FOODREPORT", "food report Register", 0);

        }
        catch (Exception)
        {

            throw;
        }

    }


    class userentry
    {
        public void createhtmluser(DataTable dt, string FileName, string HearderName, Int32 MinusColumn)
        {
            try
            {
                OperationClass operation = new OperationClass();
                decimal amount = 0;
                decimal total = 0;
                StringBuilder sb = new StringBuilder();
                string date = (string)HttpContext.Current.Session["date"];
                sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
                sb.Append("<BR><BR><BR>");
                Int32 columncount = dt.Columns.Count - MinusColumn;
                sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;'> <TR>");
                if (dt.Rows.Count <= 65536)
                {
                    sb.Append("<TD colspan='" + dt.Columns.Count + "'>");

                    string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                    string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");

                    sb.Append("<div align='center' style='width:900px; font-size:21px; font-weight:bold; font-family:algerian;'>" + SchoolName + "</div>");
                    sb.Append("<div align='center' style='width:900px; font-size:15px; font-weight:bold; font-family:calibri;'>" + Address + "</div>");
                    sb.Append("<div align='center' style='width:900px;font-weight:bold; font-family:calibri;'><font size='3px'>" + HearderName + " :- " + date + "</font></div>");

                    sb.Append("</td></TR><TR>");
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
                        for (int i = 0; i <= columncount - 1; i++)
                        {


                            sb.Append("<Td align='left'>");
                            if (i == 0)
                            {
                                sb.Append(count++);
                            }
                            else
                            {
                                sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                            }
                            sb.Append("</Td>");

                            if (i == 8 && FileName != "FOODREPORT")
                            {
                                amount += Convert.ToDecimal(row[8]);
                            }
                        }
                        sb.Append("</TR>");
                    }
                }

                //total = amount;
                //if (FileName != "birthdayRegister")
                //{
                //    sb.Append("<tr>");
                //    sb.Append("<td colspan='8' align='center'>Total</td>");
                //    sb.Append("<td>" + total + "</td><td></td></tr>");
                //}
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
    }
}