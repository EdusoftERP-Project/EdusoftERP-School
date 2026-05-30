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
using System.Windows.Forms;


public partial class ParentsLogin_holidaylistforparent : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["StudentCode"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
        if (Session["Acadmicyear"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
        HttpContext.Current.Session["StudentCode"] = Session["StudentCode"];

    }

    [WebMethod]
    public static List<BusinessEntities> existholydetail(string ID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string sql = "";
            if (ID == "0")
            {
                sql = string.Format(@"select  id,convert(varchar(10),date,103)as 'date',today,subject,active  from tblholidaylist where active=1 ", HttpContext.Current.Session["year"]);
            }
            else
            {
                sql = string.Format(@"select id,convert(varchar(10),date,103)as 'date',today,subject,active from tblholidaylist where id={0} ", ID,HttpContext.Current.Session["year"]);

            }
            DataTable dt = operation.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Class = Convert.ToInt32(row["id"]);
                    bussiness.BatchFor = Convert.ToString(row["date"]);
                    bussiness.ClassFor = Convert.ToString(row["today"]);
                    bussiness.ClassGroup = Convert.ToString(row["subject"]);
                    bussiness.Name = Convert.ToString(row["active"]);

                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }
}