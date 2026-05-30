using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;
using System.Globalization;
using System.Text;
using System.IO;
using System.Web.UI.HtmlControls;
using System.Web.Configuration;
using System.Data.SqlClient;

public partial class Reports_LoginDetails : System.Web.UI.Page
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
    public static List<string> Getmotiname()
    {
        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();
        try
        {
            DataTable AG_ = new DataTable();
            SqlConnection jaanu = new SqlConnection(WebConfigurationManager.ConnectionStrings["SqlCon"].ToString());
            SqlCommand love = new SqlCommand("[Arvind_GetUserLoginAccess]", jaanu);
            love.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter meri_AM = new SqlDataAdapter(love);
            meri_AM.Fill(AG_);
            for (int i = 0; i < AG_.Rows.Count; i++)
            {

                ilist.Add(Convert.ToString(AG_.Rows[i]["userid"]).Trim() + "|" + Convert.ToString(AG_.Rows[i]["username"]).Trim().ToUpper());

            }

        }
        catch (Exception ex)
        {

        }
        return ilist;

    }

    [WebMethod]
    public static List<BusinessEntities> getLogindetails(string startdate, string enddate, string userid)
    {
        string condition = "";
        string logdetails = "";
        string order = "";
        DateTime datefrom = new DateTime();
        DateTime dateto = new DateTime();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        DataTable dt = new DataTable();
        OperationClass op = new OperationClass();
        try
        { 
            #region //old

//            if (startdate != "" && enddate == "")
//            {
//                datefrom = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
//                startdate = datefrom.ToString();
//                condition = condition + "DATEDIFF(d,convert(varchar,created_on,101),'" + startdate + "')=0";
//                order = " order by aconvert(varchar,created_on,103) asc";
//            }
//            if (startdate != "" && enddate != "")
//            {
//                datefrom = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
//                startdate = datefrom.ToString("MM/dd/yyyy");
//                dateto = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
//                enddate = dateto.ToString("MM/dd/yyyy");
//                condition = condition + "DATEDIFF(d,convert(varchar,createdon,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,createdon,101),'" + enddate + "')>=0";
//                order = " order by aconvert(varchar,b.createdon,103) asc";
//            }
//            if (userid.ToUpper().Trim() != "0")
//            {

//                condition = condition + string.Format(" and (userid={0})  ", userid);
//            }
//            logdetails = string.Format(@"select username,groupname,ipaddress,logintime,isnull(logouttime,'-')logouttime,isnull(MinuteDiff,'-')MinuteDiff
// from tblLogindetails where {1}  and username!='superadmin' ", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);
            //            dt = op.GetTable4Command(logdetails);
            #endregion
            datefrom = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            startdate = datefrom.ToString("MM/dd/yyyy");
            dateto = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            enddate = dateto.ToString("MM/dd/yyyy");
            SqlConnection love = new SqlConnection(WebConfigurationManager.ConnectionStrings["SqlCon"].ToString());
            love.Open();
            SqlCommand you = new SqlCommand("Arvind_GetLogindetailsData", love);
            you.CommandType = CommandType.StoredProcedure;
            you.Parameters.AddWithValue("@Startdate", startdate);
            you.Parameters.AddWithValue("@enddate", enddate);
            you.Parameters.AddWithValue("@userid", userid);
            SqlDataAdapter AM = new SqlDataAdapter(you);
            AM.Fill(dt);
            love.Close();
           
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {

                    BusinessEntities bs = new BusinessEntities();
                    bs.Date = Convert.ToString(dr["username"]).ToUpper();
                    bs.Name = Convert.ToString(dr["groupname"]).ToUpper();
                    bs.Status = Convert.ToString(dr["ipaddress"]);
                    bs.StartTime = Convert.ToString(dr["logintime"]);
                    bs.EndTime = Convert.ToString(dr["logouttime"]);
                    bs.DanceType = Convert.ToString(dr["MinuteDiff"]);
                    bs.Unifomrsize = Convert.ToString(dr["pageurl"]);
                    ilist.Add(bs);
                }
                HttpContext.Current.Session["Logindetails"] = dt;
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
            Reports_LoginDetails RLogDet = new Reports_LoginDetails();
            DataTable data1 = (DataTable)HttpContext.Current.Session["Logindetails"];
            RLogDet.createvisitorreport(data1, "Logindetails", "Login Details", 0);

        }
        catch (Exception ex)
        {
            throw;
        }
        return "success";
    }

    public void createvisitorreport(DataTable dt, string FileName, string HearderName, Int32 MinusColumn)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            decimal Tuitionfee = 0, Computerfee = 0, Termii = 0, Examfee = 0;
            Int32 columncount = dt.Columns.Count - MinusColumn;
            int srno = 1;
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white;'> <TR>");
            if (dt.Rows.Count <= 65536)
            {
                sb.Append("<TD colspan='" + dt.Columns.Count + "'>");
                OperationClass operation = new OperationClass();
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                sb.Append("<div align='center' style='width:1000px;'><font size='4px'>" + SchoolName + "</font></div>");
                sb.Append("<div align='center' style='width:1000px;'><font size='3px'>" + HearderName + "-" + DateTime.Today.ToString("MM/dd/yyyy") + "</font></div>");

                sb.Append("</td></TR><TR>");
                //for (Int32 z = 0; z < columncount-2; z++)
                //{
                //    sb.Append("<Td align='center'>");
                //    sb.Append("<B>");
                //    sb.Append(dt.Columns[z].ColumnName.ToString().ToUpper());
                //    sb.Append("</B>");
                //    sb.Append("</Td>");
                //}
                sb.Append("<Td align='center'><B>Sr. No.</B></Td>");
                sb.Append("<Td align='center'><B>User Name</B></Td>");
                sb.Append("<Td align='center'><B>IP Address</B></Td>");
                sb.Append("<Td align='center'><B>Login Time</B></Td>");

                sb.Append("</TR>");
                //Get DataTable Column's Row 
                //foreach (DataRow row in dt.Rows)
                //{
                //    sb.Append("<TR>");
                //    for (int i = 0; i <= columncount - 3; i++)
                //    {
                //        if (i == 0 || i == 2 || i == 3)
                //            sb.Append("<Td align='center'>");
                //        else if (i == 1 || i == 4 || i == 6 || i == 9)
                //            sb.Append("<Td align='center'>");
                //        else
                //            sb.Append("<Td align='center'>");

                //        sb.Append(row[i].ToString() == "" ? "-" : row[i].ToString());
                //        sb.Append("</Td>");



                //    }
                //    sb.Append("</TR>");
                //}
                
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    sb.Append("<TR>");
                    sb.Append("<Td align='center'>" + srno + "</Td>");
                    sb.Append("<Td align='center'>" + dt.Rows[i]["username"].ToString().ToUpper() + "</Td>");
                    sb.Append("<Td align='center'>" + dt.Rows[i]["ipaddress"] + "</Td>");
                    sb.Append("<Td align='center'>" + dt.Rows[i]["logintime"] + "</Td>");
                    sb.Append("</TR>");
                    srno++;
                }
               
            }

            //sb.Append("<TR>");
            //sb.Append("</TR>");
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