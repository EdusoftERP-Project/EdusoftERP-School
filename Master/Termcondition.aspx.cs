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
public partial class Master_Termcondition : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["UserName"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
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
    public static string InsertupdateBoardDetails(List<string> ilist)
    {
        string strResult = "";
        OperationClass operationclass = new OperationClass();
        try
        {
            ilist[0] = ilist[0].Trim().Replace("'", "''");

            string insertstatement = "";
            if (ilist[1] == "1" && ilist[0] != "")
            {


                insertstatement = string.Format(@"if not exists(select * from tbltermcondition) begin 
                insert tbltermcondition(Message,created_on,created_by)
                values('{0}',GETDATE(),{1}) select 2 end else begin select -2 end",
                ilist[0], Convert.ToInt32(HttpContext.Current.Session["UserID"])
                );

              
            }
            else
            {
                insertstatement = string.Format(@"if not exists(select * from tbltermcondition 
                 where lower(rtrim(ltrim(Message)))=lower(rtrim(ltrim('{0}')))) begin update tbltermcondition set Message='{0}',Modified_on=GETDATE(), modified_by={1}
                 select 2 end else begin select -2 end",
                 ilist[0], Convert.ToInt32(HttpContext.Current.Session["UserID"])
                 );

             
  
            }
            strResult = operationclass.ExecuteScalar4Command(insertstatement);
        }
        catch (Exception)
        {
            return null;
        }
        return strResult;
    }


    [WebMethod]
    public static List<BusinessEntities> GetDetails()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format("select Message from tbltermcondition");
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                   
                    bussiness.Code = Convert.ToString(row["Message"]);
                   
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }
 

}
