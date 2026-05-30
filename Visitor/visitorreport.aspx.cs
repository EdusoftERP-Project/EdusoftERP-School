using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using System.Web.Services;
using System.Data;

public partial class Visitor_visitorreport : System.Web.UI.Page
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
    public static List<BusinessEntities> GetExistingDetails(string startdate, string enddate)
    {
        string condition = "";
        string insert="";
        string order = "";
              DateTime datefrom = new DateTime();
        DateTime dateto = new DateTime();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        DataTable dt = new DataTable();
        OperationClass op = new OperationClass();
        try
        {
            if (startdate != "" && enddate == "")
            {
                datefrom = DateTime.ParseExact(startdate ,"dd/MM/yyyy",DateTimeFormatInfo.InvariantInfo,DateTimeStyles.None);
                startdate = datefrom.ToString();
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

            insert = string.Format(@"select  Visitor_ID, isnull(CONVERT(varchar,Date1,103),'')Date,upper(Name) Name, upper(Visitor_In_Time) Visitor_In_Time, upper(Visitor_Out_Time) Visitor_Out_Time  from tblVisitorEntry where {1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);
            dt = op.GetTable4Command(insert);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {

                    BusinessEntities bs = new BusinessEntities();
                    bs.ID = Convert.ToInt32(dr["Visitor_ID"]);
                    bs.Date = Convert.ToString(dr["Date"]);
                    bs.Name = Convert.ToString(dr["Name"]);
                    bs.StartTime = Convert.ToString(dr["Visitor_In_Time"]);
                    bs.EndTime = Convert.ToString(dr["Visitor_Out_Time"]);
                    ilist.Add(bs);
                }
                HttpContext.Current.Session["visitorreport"] = dt;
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
            DataTable data1 = (DataTable)HttpContext.Current.Session["visitorreport"];
            op.createvisitorreport(data1, "visitorreport", "Visitor Report", 0);

        }
        catch (Exception ex)
        {
            throw;
        }
        return "success";
    }

}