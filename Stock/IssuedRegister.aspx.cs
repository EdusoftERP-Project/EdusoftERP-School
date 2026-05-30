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

public partial class Reports_IssuedRegister : System.Web.UI.Page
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
    public static List<BusinessEntities> GetIssuedStockDetails(string startdate, string enddate)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass op = new OperationClass();

        try
        {
            string condition = "", orderClause = "";
            DataTable dta = new DataTable();
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();
            string date = startdate + "-" + enddate;
            HttpContext.Current.Session["date"] = date;

            if (startdate != "" && enddate == "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                condition = condition + " and  DATEDIFF(d,convert(varchar,b.date,101),'" + startdate + "')=0";

            }
            if (startdate != "" && enddate != "")
            {
                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");

                condition = condition + " and  DATEDIFF(d,convert(varchar,b.date,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,b.date,101),'" + enddate + "')>=0";

            }


            string sql = string.Format(@"select distinct ROW_NUMBER() OVER(ORDER BY a.Given_to) as 'SrNo', b.Type, CONVERT(varchar,a.Date,103) 'Date', a.Given_to, a.Quantity , a.Purpose from tblIssuedMaster a, tblstocktypemaster b where  b.ID=a.Type  {0}", condition);


            System.Data.DataTable dt = op.GetTable4Command(sql);

            HttpContext.Current.Session["studentlist"] = dt;



            foreach (DataRow row in dt.Rows)
            {

                BusinessEntities bussiness = new BusinessEntities();
                // bussiness.ID = Convert.ToInt32(row["ID"]);    
                bussiness.ClassGroup = Convert.ToString(row["Type"]);
                bussiness.BatchCode = Convert.ToString(row["Date"]);
                bussiness.AdditionalFeeTypeStr = Convert.ToString(row["Given_to"]);
                bussiness.NoofUniformSet = Convert.ToInt32(row["Quantity"]);
                bussiness.Unifomrsize = Convert.ToString(row["Purpose"]);
                ilist.Add(bussiness);


            }
        }


        catch (Exception ex)
        {
            return null;
        }
        return ilist;

    }

}