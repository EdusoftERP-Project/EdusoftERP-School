using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Globalization;

public partial class ParentsLogin_Contacttoschool : System.Web.UI.Page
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
    }

    [WebMethod]
    public static List<BusinessEntities> GetContactDetails()
    {
        string strResult = string.Empty;
        string qry = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            DataTable dt = new DataTable();
            
            //Commented NK
            //qry = string.Format("select * from tblorgmaster where Orgid={0}", HttpContext.Current.Session["Year"]);

            //Code NK
            qry = string.Format("select * from tblorgmaster");

            dt = operation.GetTable4Command(qry);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities buss = new BusinessEntities();
                    buss.Address = Convert.ToString(rows["address"]);
                    buss.Tele_No = Convert.ToString(rows["telephoneno"]);
                    buss.Name = Convert.ToString(rows["alternateno"]);
                    buss.Email = Convert.ToString(rows["Emailid"]);
                    buss.FaxNo = Convert.ToString(rows["faxno"]);
                    ilist.Add(buss);
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }    
}