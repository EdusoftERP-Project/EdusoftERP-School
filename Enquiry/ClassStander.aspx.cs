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

public partial class Enquiry_ClassStander : System.Web.UI.Page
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
        //if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
        //    operation.AcadmicYear();

        string strresult = "", str = "";
        try
        {
            if (ilist[1] == "1")
            {
                strresult = string.Format(@"if not exists(select * from Enquiryclass where class_name='{0}' and Acadmic_year={1})begin Insert into Enquiryclass (class_name,Acadmic_year,Created_By,Created_On) Values('{0}',{1},{2},Getdate()) 
                        select 10 end else select '-10'", ilist[0].Replace("'","''").ToUpper().Trim(), HttpContext.Current.Session["year"], Convert.ToInt32(HttpContext.Current.Session["UserID"]));
                str = operation.ExecuteScalar4Command(strresult);
            }
            else
            {
                strresult = string.Format(@"if exists(select * from Enquiryclass where id='{1}')begin Update Enquiryclass set class_name='{0}',Modified_By={2},Modified_On=getdate()
                                    where Id={1} 
                                    select 20 end else select -20", ilist[0].Replace("'", "''").ToUpper().Trim(), ilist[2], Convert.ToInt32(HttpContext.Current.Session["UserID"]));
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
                strresult = string.Format("Select * from Enquiryclass  where Acadmic_year={0}", HttpContext.Current.Session["year"]);
            }
            else
            {
                strresult = string.Format("Select * from Enquiryclass where Id={0}", Id);
            }
            dts = operation.GetTable4Command(strresult);
            if (dts.Rows.Count > 0)
            {
                foreach (DataRow dr in dts.Rows)
                {
                    BusinessEntities busines = new BusinessEntities();
                    busines.ID = Convert.ToInt32(dr["Id"]);
                    busines.HelperName = Convert.ToString(dr["class_name"]).ToUpper();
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
    public static string DeleteMssg(string ID)
    {
        OperationClass operation = new OperationClass();
        string strResult = "";
        string query = string.Format(@"if exists(Select * from Enquiryclass where id='{0}')
begin delete from Enquiryclass where id='{0}'
 Select 100
end else begin select -100 end
 ", ID);
        strResult = operation.ExecuteScalar4Command(query);
        return strResult;
    }

}