using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.HtmlControls;
using System.Web.Services;

public partial class Master_HandicapMaster : System.Web.UI.Page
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
    public static string InserUpdate(List<string> ilist)
    {
        OperationClass operation = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operation.AcadmicYear();

        string strresult = "", str = "";
        try
        {
            if (ilist[1] == "1")
            {
                strresult = string.Format(@"if not exists(select HandicapType from tblhandicap where HandicapType='{0}')begin Insert into tblHandicap(HandicapType) Values('{0}') 
                        select 10 end else select '-10'", ilist[0]);
                str = operation.ExecuteScalar4Command(strresult);
            }
            else
            {
                strresult = string.Format(@"if exists(select HandicapType from tblhandicap where HandicapId={1})begin Update tblHandicap set HandicapType='{0}' where HandicapId={1} 
                                    select 20 end else select -20", ilist[0], ilist[2]);
                str = operation.ExecuteScalar4Command(strresult);
            }

        }
        catch (Exception ed)
        {
            ed.Message.ToString();
        }
        return str;
    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingDetails(string Id)
    {
        string strresult = "", str = "";
        DataTable dts = new DataTable();

        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            if (Id == "0")
            {
                strresult = string.Format("Select * from tblhandicap");
            }
            else
            {
                strresult = string.Format("Select * from tblhandicap where HandicapId={0}", Id);
            }
            dts = operation.GetTable4Command(strresult);
            if (dts.Rows.Count > 0)
            {
                foreach (DataRow dr in dts.Rows)
                {
                    BusinessEntities busines = new BusinessEntities();
                    busines.ID = Convert.ToInt32(dr["HandicapId"]);
                    busines.HelperName = Convert.ToString(dr["HandicapType"]).ToUpper();
                    ilist.Add(busines);
                }
            }

            else
            {


            }
        }
        catch (Exception ed)
        {
            ed.Message.ToString();
        }
        return ilist;
    }

    [WebMethod]
    public static string Deletehandicapmoti(string ID)
    {
        string strresult = "0";
        try
        {
            OperationClass opration = new OperationClass();
            //strresult = opration.ExecuteScalar4Command(string.Format(@"delete from tblhandicap where  HandicapId={0}", ID));
            strresult = opration.ExecuteScalar4Command(string.Format(@"if not exists(select HandicapId from tblstudentmaster  where HandicapId=(select HandicapType from tblhandicap where HandicapId={0}))begin 
            delete from tblhandicap where  HandicapId={0}
 select '' end else select '50'", ID));
        }
        catch (Exception)
        {
            return "-1";
        }
        return strresult;
    }
}