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
using System.Collections.Generic;
using System.Drawing;
using System.Web.Script.Serialization;
using System.IO;

public partial class Master_GalleryPhotoUpload : System.Web.UI.Page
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
    public static List<BusinessEntities> GetDrop()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string sql = string.Format("select subject from tblalbumnamemaster ");
            DataTable dtstandard = operation.GetTable4Command(sql);
            for (int i = 0; i < dtstandard.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();
                business.ClassFor = Convert.ToString(dtstandard.Rows[i]["subject"]);
                ilist.Add(business);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;


    }


    [WebMethod]
    public static List<BusinessEntities> Getdetails(string ImgType, string Radio)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();
       
        try
        {

            //string sqlstatement = string.Format(@"select  '../Images/Student/NoPhoto.jpg'  as 'imagepath'");

            string sqlstatement = string.Format(@"select top 1 id+1 as id, '../Images/Student/NoPhoto.jpg'  as 'imagepath'  from tblalbummaster order by id desc");


            DataTable dta = opration.GetTable4Command(sqlstatement);

            if (dta.Rows.Count > 0)
            {
                foreach (DataRow row in dta.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    business.StudentCode = Convert.ToString(row["id"]);
                    business.Imagepath = Convert.ToString(row["imagepath"]);

                    ilist.Add(business);
                }
            }
            else {
                BusinessEntities business = new BusinessEntities();
                business.StudentCode = "1";
                business.Imagepath = "../Images/Student/NoPhoto.jpg";
                ilist.Add(business);
            }

        }
        catch (Exception es)
        {

        }
        return ilist;
    }

    [WebMethod]
    public static string InsertupdateDetails(List<string> ilist)
    {
        System.Threading.Thread.Sleep(300);
        string strResult = ""; string strupdate = ""; string strResult1 = "";
        OperationClass operationclass = new OperationClass();

        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            string insertstatement = "";

            insertstatement = string.Format(@"insert into tblalbummaster(imgtype,imagepath,created_on,created_by) values
('{0}','{1}',getdate(),{2}) select 100", ilist[2], ilist[1], Convert.ToInt32(HttpContext.Current.Session["UserID"]));

            strResult = operationclass.ExecuteScalar4Command(insertstatement);

        }
        catch (Exception es)
        {

        }
        return strResult;
    }

}