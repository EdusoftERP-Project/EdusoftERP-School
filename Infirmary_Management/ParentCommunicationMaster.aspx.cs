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

public partial class ParentCommunicationMaster : System.Web.UI.Page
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
                strresult = string.Format(@"if not exists(select parentcommunication_type from tblparentcommunication where parentcommunication_type='{0}')begin Insert into tblparentcommunication(parentcommunication_type) Values('{0}') 
                        select 10 end else select '-10'", ilist[0].Replace("'", "''").Trim());
                str = operation.ExecuteScalar4Command(strresult);
            }
            else
            {
                strresult = string.Format(@"if exists(select parentcommunication_type from tblparentcommunication where Id={1})begin Update tblparentcommunication set parentcommunication_type='{0}' where Id={1} 
                                    select 20 end else select -20", ilist[0].Replace("'", "''").Trim(), ilist[2].Replace("'", "''").Trim());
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
                strresult = string.Format("Select * from tblparentcommunication where sts=0");
            }
            else
            {
                strresult = string.Format("Select * from tblparentcommunication where Id={0} and sts=0 ", Id);
            }
            dts = operation.GetTable4Command(strresult);
            if (dts.Rows.Count > 0)
            {
                foreach (DataRow dr in dts.Rows)
                {
                    BusinessEntities busines = new BusinessEntities();
                    busines.ID = Convert.ToInt32(dr["Id"]);
                    busines.HelperName = Convert.ToString(dr["parentcommunication_type"]).ToUpper();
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
    public static string DeleteBloodgroupmoti(string ID)
    {
        string strresult = "0";
        try
        {            
            OperationClass opration = new OperationClass();
            strresult = opration.ExecuteScalar4Command(string.Format(@"update tblparentcommunication set sts=1 where id=" + ID));
        }
        catch (Exception)
        {
            return " - 1";
        }
        return strresult;
    }
}