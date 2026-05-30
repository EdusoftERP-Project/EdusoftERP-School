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
using System.IO;
using System.Text;
using System.Web.Services;
using System.Globalization;
using System.Threading;
using System;

public partial class Visitor_visitorlist : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        //if (Session["UserName"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}
        //if (Session["Acadmicyear"] == null)
        //{
        //    Response.Redirect("~/Master/CompanyMaster.aspx", false);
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
    public static List<BusinessEntities> GetExistingDetails(string startdate ,string enddate)
    {
        string condition = "";
        string insert = "";
        string order = "";
        DateTime datefrom = new DateTime();
        DateTime dateto = new DateTime();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        DataTable dt = new DataTable();
        OperationClass op = new OperationClass();
        try
        {
        if( startdate !="" && enddate =="")
        {
            datefrom = DateTime.ParseExact(startdate, "dd/MM/yyyy",DateTimeFormatInfo.InvariantInfo,DateTimeStyles.None);
            startdate = datefrom.ToString("MM/dd/yyyy");
            condition = condition + "DATEDIFF(d,convert(varchar,created_on,101),'" + startdate + "')=0";
            order = " order by aconvert(varchar,created_on,103) asc";
        }
        if (startdate != "" && enddate != "")
        {
            datefrom = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            startdate = datefrom.ToString("MM/dd/yyyy");
            dateto = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            enddate = dateto.ToString("MM/dd/yyyy");
            condition = condition + "DATEDIFF(d,convert(varchar,created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,created_on,101),'" + enddate + "')>=0";
            order = " order by aconvert(varchar,b.created_on,103) asc";
        }
     
          //  if (code == "0")
        insert = string.Format(@"select  Visitor_ID, isnull(CONVERT(varchar,Date1,103),'')Date,upper(Name) Name,ContactNo,upper(FromWhere) FromWhere,upper(Regarding)Regarding,upper(ToWhomMeet)ToWhomMeet,CardNo,upper(Visitor_In_Time) Visitor_In_Time, upper(Visitor_Out_Time) Visitor_Out_Time from tblVisitorEntry where {1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);
            //else
            //    insert = string.Format(@"select Visitor_ID, isnull(CONVERT(varchar,Date1,103),'')Date1,Name,ContactNo,FromWhere,Regarding,ToWhomMeet,CardNo,imagepath,Remarks,Visitor_In_Time,Visitor_Out_Time from tblVisitorEntry where Visitor_ID={0} ", code);

            dt = op.GetTable4Command(insert);
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    BusinessEntities bs = new BusinessEntities();
                   
                    bs.Date = Convert.ToString(dr["Date"]);
                    bs.ID = Convert.ToInt32(dr["Visitor_ID"]);
                    bs.Name = Convert.ToString(dr["Name"]);
                    bs.ContactNo = Convert.ToString(dr["ContactNo"]);
                    bs.LocalAddress = Convert.ToString(dr["FromWhere"]);
                    bs.Publication = Convert.ToString(dr["Regarding"]);
                    bs.Quantity = Convert.ToString(dr["ToWhomMeet"]);
                    bs.admissionstd = Convert.ToString(dr["CardNo"]);
                    bs.StartTime = Convert.ToString(dr["Visitor_In_Time"]);
                    bs.EndTime = Convert.ToString(dr["Visitor_Out_Time"]);
                
                    ilist.Add(bs);

                }
                HttpContext.Current.Session["visitorlist"] = dt;
            }


        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }

    [WebMethod]
    public static string viewfile()
    {

        try
        {
            OperationClass op = new OperationClass();
            Visitor_visitorlist vl = new Visitor_visitorlist();
            DataTable data1 = (DataTable)HttpContext.Current.Session["visitorlist"];
            vl.createvisitorlist(data1,"visitorlist","visitor_list",0);

        }
        catch(Exception ex)
        {
            throw;
        }
        return "success";
    }


    public void createvisitorlist(DataTable dt, string FileName, string HearderName, Int32 MinusColumn)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            decimal Tuitionfee = 0, Computerfee = 0, Termii = 0, Examfee = 0;
            Int32 columncount = dt.Columns.Count - MinusColumn;
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white;'> <TR>");
            if (dt.Rows.Count <= 65536)
            {
                sb.Append("<TD colspan='" + dt.Columns.Count + "'>");
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                sb.Append("<div align='center' style='width:1000px;'><font size='4px'>" + SchoolName + "</font></div>");
                sb.Append("<div align='center' style='width:1000px;'><font size='3px'>" + HearderName + "-" + DateTime.Today.ToString("MM/dd/yyyy") + "</font></div>");

                sb.Append("</td></TR><TR>");
                for (Int32 z = 0; z < columncount; z++)
                {
                    sb.Append("<Td align='center'>");
                    sb.Append("<B>");
                    sb.Append(dt.Columns[z].ColumnName);
                    sb.Append("</B>");
                    sb.Append("</Td>");
                }
                sb.Append("</TR>");
                //Get DataTable Column's Row 
                foreach (DataRow row in dt.Rows)
                {
                    sb.Append("<TR>");
                    for (int i = 0; i <= columncount - 1; i++)
                    {
                        if (i == 0 || i == 2 || i == 3)
                            sb.Append("<Td align='center'>");
                        else if (i == 1 || i == 4 || i == 6 || i == 9)
                            sb.Append("<Td align='center'>");
                        else
                            sb.Append("<Td align='center'>");

                        sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                        sb.Append("</Td>");



                    }
                    sb.Append("</TR>");
                }
            }

            sb.Append("<TR>");
            sb.Append("</TR>");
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

        }
    }

}