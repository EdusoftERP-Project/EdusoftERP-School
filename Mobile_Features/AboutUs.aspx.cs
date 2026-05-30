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
    public static string InsertupdateBoardDetails(List<string> ilist)
    {
        string strResult = "";
        OperationClass operationclass = new OperationClass();
        try
        {
            ilist[0] = ilist[0].Trim().Replace("'", "''");
            #region
            //            string insertstatement = "";
//            if (ilist[1] == "1" && ilist[0] != "")
//            {


//                insertstatement = string.Format(@"if not exists(select * from tblPrincipleMsg) begin 
//                insert tblPrincipleMsg(AboutUs,created_on,created_by)
//                values('{0}',GETDATE(),{1}) select 2 end else begin select -2 end",
//                ilist[0], Convert.ToInt32(HttpContext.Current.Session["UserID"])
//                );                
//            }
//            else
//            {
//                 insertstatement = string.Format(@"if not exists(select * from tblPrincipleMsg 
//                 where lower(rtrim(ltrim(AboutUs)))=lower(rtrim(ltrim('{0}')))) begin update tblPrincipleMsg set AboutUs='{0}',Modified_on=GETDATE(), modified_by={1}
//                 select 2 end else begin select -2 end",
//                 ilist[0], Convert.ToInt32(HttpContext.Current.Session["UserID"])
//                 );
//            }
            //            strResult = operationclass.ExecuteScalar4Command(insertstatement);
            #endregion
            SqlConnection con = new SqlConnection(WebConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString);
            SqlCommand cmd = new SqlCommand("Arvind_InsertUpdateAboutUs", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@AboutUs", ilist[0]);
            cmd.Parameters.AddWithValue("@UserID",Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            cmd.Parameters.AddWithValue("@AboutUsPhoto", ilist[2].Trim().Replace("'", "''"));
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
            string sql = string.Format("select AboutUs,AboutUsPhoto from tblPrincipleMsg");
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    //bussiness.ID = Convert.ToInt32(row["ID"]);
                    bussiness.Code = Convert.ToString(row["AboutUs"]);
                    bussiness.Imagepath = Convert.ToString(row["AboutUsPhoto"]);
                    //bussiness.Address = Convert.ToString(row["Address"]);
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }

    //[WebMethod]
    //public static List<string> GetBoardCode(string BoardName)
    //{
    //    List<string> ilist = new List<string>();
    //    OperationClass opration = new OperationClass();
    //    try
    //    {
    //        string selectstatment = string.Format(@"SELECT BoardName,BoardCode,code,Address FROM tblboardmaster where lower(BoardName) like '%{0}%' order by BoardName", BoardName);
    //        DataTable dt = opration.GetTable4Command(selectstatment);
    //        if (dt.Rows.Count > 0)
    //        {
    //            foreach (DataRow rows in dt.Rows)
    //                ilist.Add(Convert.ToString(rows["BoardCode"]).ToUpper() + "  |  " + 
    //                    Convert.ToString(rows["BoardName"]).ToUpper() + "  |  " + 
    //                    Convert.ToString(rows["code"]) + "|" + 
    //                    Convert.ToString(rows["Address"]).ToUpper());

    //        }
    //    }
    //    catch (Exception)
    //    {
    //    }
    //    return ilist;
    //}

}
