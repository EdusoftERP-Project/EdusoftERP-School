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

public partial class Boarding_Roommaster : System.Web.UI.Page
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
    public static string InsertData(string RoomNo, string Date, string MaxStd, string Fees, string Duration, string SecurityDeposite, string Total, string Val)
    {
        string strResult = string.Empty;
        string qry = "";
        DateTime Date1 = DateTime.Now;
        OperationClass operation = new OperationClass();
        try
        {
            if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
                operation.AcadmicYear();

            if (Val == "1")
            {
                Date1 = DateTime.ParseExact(Date, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                Date = Date1.ToString("MM/dd/yyyy");


                qry = string.Format(@"if not exists (select * from tblBoarding_RoomMaster where roomno='{0}' ) begin INSERT INTO tblBoarding_RoomMaster (RoomNo, Date, MaximumStudent, Fees,Duration, SecurityDeposite,Total, Created_On, Created_by,Academic_year)
VALUES('{0}', '{1}', {2}, '{3}', {4}, '{5}','{6}', GETDATE(), '{7}',{8});
SELECT @@IDENTITY end else begin select -2 end;",
                        RoomNo,
                        Date,
                        MaxStd,
                        Fees,
                        Duration,
                        SecurityDeposite,
                        Total,
                        Convert.ToInt32(HttpContext.Current.Session["UserId"]),
                        Convert.ToInt32(HttpContext.Current.Session["Year"])
                        );
            }

            strResult = operation.ExecuteScalar4Command(qry);
        }
        catch (Exception ex)
        {
        }
        return strResult;
    }


    [WebMethod]
    public static string DisplayRoomInformation()
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();
        Boarding_Roommaster br = new Boarding_Roommaster();

        qry = string.Format(@"select ID,isnull(convert(varchar,Date,103),'')Date,RoomNo,MaximumStudent,Fees,Duration,SecurityDeposite,Total from tblBoarding_RoomMaster");
        dt = operation.GetTable4Command(qry);
        strResult = br.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static string EditRoomInfo3(string ID)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();
        Boarding_Roommaster br = new Boarding_Roommaster();

        qry = string.Format(@"select ID,isnull(convert(varchar,Date,103),'')Date,RoomNo,MaximumStudent,Fees,Duration,SecurityDeposite,Total from tblBoarding_RoomMaster where ID='{0}';", ID);
        dt = operation.GetTable4Command(qry);
        strResult = br.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static string UpdateRoomInfo(string RoomNo, string Date, string MaxStd, string Fees, string Duration, string SecurityDeposite, string Total, string Val, string ID)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = "";
        DateTime Date1 = DateTime.Now;
        try
        {
            OperationClass operation = new OperationClass();
            Boarding_Roommaster br = new Boarding_Roommaster();
            if (Val == "2")
            {

                Date1 = DateTime.ParseExact(Date, "dd/MM/yyyy", CultureInfo.InvariantCulture);

                qry = string.Format(@"update tblBoarding_RoomMaster set Date='{0}',RoomNo='{1}',MaximumStudent={2},Fees='{3}',Duration={4},SecurityDeposite='{5}',Total='{6}',Academic_year='{7}',Modified_by={8},Modified_on=GETDATE() where ID='{9}';
	SELECT '200';", Date1, RoomNo, MaxStd, Fees, Duration, SecurityDeposite, Total, Convert.ToInt32(HttpContext.Current.Session["Year"]),
             Convert.ToInt32(HttpContext.Current.Session["UserID"]), ID);
                dt = operation.GetTable4Command(qry);
            }

            strResult = br.ConvertDataTableTojSonString(dt);
        }
        catch (Exception ex)
        {
        }
        return strResult;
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