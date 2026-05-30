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
using System.Data.SqlClient;
using System.Web.Configuration;
public partial class Master_BoardMaster : System.Web.UI.Page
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
            string Access = myCookie["Access"].ToString();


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
            HttpContext.Current.Session["Access"] = Access;
        }

    }
    
    
    [WebMethod]
    public static string InsertupdateBoardDetails(List<string> ilist)
    {
        string strResult = "";

        OperationClass operationclass = new OperationClass();
        try
        {
            string insertstatement = "";

            ilist[0] = ilist[0].Trim().Replace("'", "''");
            #region
            //            if (ilist[1] == "1" && ilist[0] != "" && ilist[2] != "")
//            {
//                insertstatement = string.Format(@"if not exists(select * from tblPrincipleMsg   ) begin 
//                insert into tblPrincipleMsg(Message,PhotoPath,created_on,created_by)
//                values('{0}','{1}',GETDATE(),{2}) select 1 end else begin select -2 end",
//                ilist[0], ilist[2], Convert.ToInt32(HttpContext.Current.Session["UserID"])
//                );
//            }
//            else
//            {
//                insertstatement = string.Format(@"if not exists(select * from tblPrincipleMsg 
//                 where lower(rtrim(ltrim(Message)))=lower(rtrim(ltrim('{0}')))) begin 
//                 update tblPrincipleMsg set Message='{0}',  PhotoPath='{1}' ,Modified_on=GETDATE(), modified_by={2}
//                 select 2 end else begin select -2 end",
//                ilist[0], ilist[2], Convert.ToInt32(HttpContext.Current.Session["UserID"])
//                );
//            }


            //            strResult = operationclass.ExecuteScalar4Command(insertstatement);
            #endregion
            SqlConnection con = new SqlConnection(WebConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString);
            SqlCommand cmd = new SqlCommand("Arvind_InsertUpdatePrincipalmsg", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Message", ilist[0]);
            cmd.Parameters.AddWithValue("@PhotoPath", ilist[2]);
            cmd.Parameters.AddWithValue("@UserID", Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            SqlDataAdapter sajh = new SqlDataAdapter(cmd);
            DataTable vt = new DataTable();
            sajh.Fill(vt);
            strResult = Convert.ToString(vt.Rows[0]["Msg"]);
        }
        catch (Exception)
        {
            return null;
        }
        return strResult;
    }
    

    [WebMethod]
    public static List<BusinessEntities> GetExistingBoardDetails()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            //string sql = string.Format("select Message,PhotoPath from tblPrincipleMsg");
            string sql = string.Format("select Message,PhotoPath from tblPrincipleMsg where ID=1");
            
            
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0 )
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Code = Convert.ToString(row["Message"]);
                    bussiness.Imagepath = Convert.ToString(row["PhotoPath"]);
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

}
