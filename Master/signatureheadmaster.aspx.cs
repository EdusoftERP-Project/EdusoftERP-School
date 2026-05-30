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

public partial class Master_signatureheadmaster : System.Web.UI.Page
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
            return;
        }
        if (!string.IsNullOrEmpty(myCookie.Values["UName"]))
        {
            string UName = myCookie["UName"].ToString();
            string AC = myCookie["AC"].ToString();

            string UI = myCookie["UI"].ToString();
            string Name = myCookie["Name"].ToString();
  
            string Year = myCookie["Year"].ToString();
            string Sname = myCookie["Sname"].ToString();
            string trust = myCookie["trust"].ToString();


            //Yes userId is found. Mission accomplished.
            HttpContext.Current.Session["UserName"] = UName;
            HttpContext.Current.Session["acadmicyear"] = AC;

            HttpContext.Current.Session["UserID"] = UI;
            HttpContext.Current.Session["Name"] = Name;

            HttpContext.Current.Session["Year"] = Year;
            HttpContext.Current.Session["Sname"] = Sname;
            HttpContext.Current.Session["trust"] = trust;
        }
    }

    [WebMethod]
    public static List<BusinessEntities> GetheaderData()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass moti = new OperationClass();

        try
        {
            string abc = string.Format(@"select A.*,ISNULL(B.HEADER_NAME,'')NAME from (
select BatchId,BatchCode,seqence_no from tblbatchcodeMaster WHERE isnull(isactive,0)!=0 and Acadmic_year={0} 
) as A
left join  

(
 SELECT *
  FROM  tblSignatureHeaderNameForAF 
 )
 as B
 on a.BatchId=b.BatchId order by seqence_no", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = moti.GetTable4Command(abc);
            foreach (DataRow dr in dt.Rows)
            {
                BusinessEntities bussiness = new BusinessEntities();
                bussiness.ID = Convert.ToInt32(dr["BatchId"]);
                bussiness.Name = Convert.ToString(dr["NAME"] == DBNull.Value ? "" : dr["NAME"] == "" ? "" : dr["NAME"]).ToUpper();               
                bussiness.BatchCode = Convert.ToString(dr["BatchCode"]);


                ilist.Add(bussiness);




            }
        }
        catch (Exception rt)
        {

        }
        return ilist;
    }
   
    [WebMethod]
    public static string InsertUpdateHead(List<string> ilist)
    {
        OperationClass opration = new OperationClass();
        ilist[1] = ilist[1].ToUpper().Replace("'", "''").Trim();               
        string insertstatement = string.Format(@"if exists (select * from tblSignatureHeaderNameForAF where  BatchId={0})
begin 
update [tblSignatureHeaderNameForAF]  set HEADER_NAME='{1}' where  BatchId={0}

end 
else
begin 
insert into tblSignatureHeaderNameForAF values ('{0}','{1}')
end

",
                         ilist[0], ilist[1],Convert.ToInt32(HttpContext.Current.Session["Year"]));
        string strResult = opration.ExecuteScalar4Command(insertstatement);    

        return "100";
    }
   
}