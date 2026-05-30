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
using System.Text;
using System.IO;

public partial class Account_TDSPaymentReport : System.Web.UI.Page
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
    public static List<string> GetUsers(string startdate, string enddate)
    
    {
        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();
        try
        {
             string condition = "", orderClause = "";
            string userType = string.Empty;
            string selectstatement = string.Empty;
            DateTime datestart = new DateTime();
            DateTime dateend = new DateTime();

//            string qry = string.Format(@"declare @GroupId int = 5;
//declare @AdminGroup int = 1;
//declare @Result int = -1;
//select @GroupId = (select b.GroupId
//from tblusermaster a, tblUserDetail b
//where a.UserId = b.UserId and a.UserId = {0});
//--select @GroupId;
//if(@GroupId = @AdminGroup)
//begin
//	select @Result = 1;
//end	-- end if
//else
//begin
//	select @Result = 0;
//end		-- end else
//select @Result;
//", Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString()));
//            userType = operation.ExecuteScalar4Command(qry).ToString();

            if (startdate != "" && enddate == "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");

                condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')=0";

                orderClause = " order by a.created_on asc";
            }
            if (startdate != "" && enddate != "")
            {

                datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datestart.ToString("MM/dd/yyyy");


                dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateend.ToString("MM/dd/yyyy");

                condition = condition + " and  DATEDIFF(d,convert(varchar,a.created_on,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.created_on,101),'" + enddate + "')>=0";

                orderClause = " order by a.created_on asc";
            }

            if (userType == "")
            {
                selectstatement = string.Format(@"select CompanyExpense_Code,CompanyExpense_Name from tblCompanyExpenseMaster");
            }
            else if (userType == "0")
            {
                selectstatement = string.Format(@"select CompanyExpense_Code,CompanyExpense_Name from tblCompanyExpenseMaster");
            }

            DataTable dtadmission = operation.GetTable4Command(selectstatement);
            DataTable finaldata = new DataTable();
            //finaldata.Columns.Add("userid");
            //finaldata.Columns.Add("username");

            DataView view = new DataView(dtadmission);
            //DataTable distinctValues = view.ToTable(true, "created_by");
            //for (int i = 0; i < distinctValues.Rows.Count; i++)
            //{
            //    if (Convert.ToString(distinctValues.Rows[i][0]) != "")
            //    {
            //        string sql1 = string.Format("select UserName from tblUserMaster where UserId={0}", distinctValues.Rows[i][0]);
            //        DataTable usernametable = operation.GetTable4Command(sql1);
            //        if (usernametable.Rows.Count > 0 && Convert.ToString(distinctValues.Rows[i][0]) != "0")
            //        {

            //            DataRow dr = finaldata.NewRow();
            //            dr["userid"] = distinctValues.Rows[i][0];
            //            dr["username"] = usernametable.Rows[0][0];
            //            finaldata.Rows.Add(dr);
            //        }
            //    }
            //}

            DataView view1 = new DataView(dtadmission);
            //DataTable distinctValues1 = view.ToTable(true, "modified_by");
            //for (int i = 0; i < distinctValues1.Rows.Count; i++)
            //{
            //    if (Convert.ToString(distinctValues1.Rows[i][0]) != "")
            //    {
            //        string sql1 = string.Format("select UserName from tblUserMaster where UserId={0}", distinctValues1.Rows[i][0]);
            //        DataTable usernametable = operation.GetTable4Command(sql1);
            //        if (usernametable.Rows.Count > 0 && Convert.ToString(distinctValues1.Rows[i][0]) != "0")
            //        {

            //            DataRow dr = finaldata.NewRow();
            //            dr["userid"] = distinctValues1.Rows[i][0];
            //            dr["username"] = usernametable.Rows[0][0];

            //            finaldata.Rows.Add(dr);

            //        }
            //    }
            //}

            DataView view2 = new DataView(finaldata);
            DataTable distinctValues2 = view2.ToTable(true, "CompanyExpense_Code", "CompanyExpense_Name");
            for (int i = 0; i < distinctValues2.Rows.Count; i++)
            {
                // Comment: Denver
                //ilist.Add(Convert.ToString(distinctValues2.Rows[i]["userid"]).Trim() + "|" + Convert.ToString(distinctValues2.Rows[i]["username"]).Trim().ToUpper());
                ilist.Add(Convert.ToString(distinctValues2.Rows[i]["CompanyExpense_Code"]).Trim() + "|" + Convert.ToString(distinctValues2.Rows[i]["CompanyExpense_Name"]).Trim().ToUpper());

            }
            //DataTable temp1 = dtadmission.Select(true, "created_by");

        }
        catch (Exception ex)
        {

        }
        return ilist;

    }
}