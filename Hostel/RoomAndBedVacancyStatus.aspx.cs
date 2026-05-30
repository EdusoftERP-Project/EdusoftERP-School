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


public partial class Hostel_RoomAndBedVacancyStatus : System.Web.UI.Page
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
    public static string Roomstatus(string RoomNo)
    {

        string strResult = "";
        OperationClass operation = new OperationClass();
        try
        {
            DataTable dt = new DataTable();
            string qry = string.Format(@" select RoomNo,MaximumStudent,(select count(a.RoomNo) from tblBoarding_HostelRegister a,tblBoarding_RoomMaster b where a.RoomNo=b.RoomNo and b.RoomNo={0}
) as booked,((select (MaximumStudent) from tblBoarding_RoomMaster where RoomNo={0})-( select count(a.RoomNo) from tblBoarding_HostelRegister a,tblBoarding_RoomMaster b where a.RoomNo=b.RoomNo and b.RoomNo={0}
)) as vacancy from tblBoarding_RoomMaster
         where RoomNo={0}", RoomNo);
            dt = operation.GetTable4Command(qry);
            //dt = operation.GetTable4Command(qry);
            strResult = ConvertDataTableTojSonString(dt);
        }
        catch (Exception ex)
        {
        
        }
        return strResult;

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
                for (int i = 0; i < dt.Rows.Count; i++)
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

  public static String ConvertDataTableTojSonString(DataTable dataTable)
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