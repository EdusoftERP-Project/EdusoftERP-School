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
public partial class Master_DancefeeMaster : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["UserName"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}
        //if (Session["Acadmicyear"] == null)
        //{
        //    Response.Redirect("~/Master/CompanyMaster.aspx", false);
        //    return;
        //}
        //if (Session["Sname"] == null)
        //{
        //    Response.Redirect("~/Master/OrganisationMaster.aspx", false);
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
    public static string InsertupdateDancedetails(List<string> ilist)
    {
        string strResult = "";
        OperationClass operationclass = new OperationClass();

        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            string insertstatement = "";
            if (ilist[4] == "1")
            {
                insertstatement = string.Format(@"if not exists(select * from tbldancefeemaster where 
lower(rtrim(ltrim(Dance_Type)))=lower(rtrim(ltrim('{0}')))  and acadmic_year={4}) begin insert into tbldancefeemaster(
Dance_Type,MinimumStudent,MaximumStudent,DanceFee,acadmic_year,CreatedBy,CreatedOn,Duration)
values('{0}',{1},{2},{3},{4},{5},GETDATE(),{6}) select @@IDENTITY end else begin select 333 end ",
ilist[0], ilist[1].ToUpper(), ilist[2], ilist[3], Convert.ToInt32(HttpContext.Current.Session["Year"]),
HttpContext.Current.Session["UserID"], ilist[6]);
            }
            else
            {
                #region old
                //                insertstatement = string.Format(@"if not  exists(select distinct isnull(b.Dance_Type,0) from tbldancefeemaster a,tblfeemaster b
                //where code='{6}' and a.acadmic_year={4} and a.acadmic_year=b.Acadmic_Year and ISNULL(b.Dance_Type,0)!=0 and ISNULL(b.Dance_Type,0)='{6}' )  begin update tbldancefeemaster set
                //Dance_Type='{0}',MinimumStudent={1},MaximumStudent={2},DanceFee={3},
                //acadmic_year={4},modifiedBy='{5}',modifiedon=GETDATE(),Duration={7} where  code={6} select {6} end else begin select 150 
                //end ", ilist[0], ilist[1], ilist[2], ilist[3], Convert.ToInt32(HttpContext.Current.Session["Year"]),
                //HttpContext.Current.Session["UserID"], ilist[5], ilist[6]);
                #endregion
                insertstatement = string.Format(@"if not  exists(select distinct isnull(b.DanceType,0) from tbldancefeemaster a,tblStudentRegisterforDance b
where code='{6}' and a.acadmic_year={4} and a.acadmic_year=b.Acadmic_Year and ISNULL(b.DanceType,0)!=0 and ISNULL(b.DanceType,0)='{6}' )  begin update tbldancefeemaster set
Dance_Type='{0}',MinimumStudent={1},MaximumStudent={2},DanceFee={3},
acadmic_year={4},modifiedBy='{5}',modifiedon=GETDATE(),Duration={7} where  code={6} select {6} end else begin select 150 
end ", ilist[0], ilist[1], ilist[2], ilist[3], Convert.ToInt32(HttpContext.Current.Session["Year"]),
HttpContext.Current.Session["UserID"], ilist[5], ilist[6]);
            }
            strResult = operationclass.ExecuteScalar4Command(insertstatement);

        }
        catch (Exception ex)
        {
            return null;
        }
        return strResult;
    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingDancefeeDetails(string DanceType)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();

        try
        {
            string sql = "";
            if (DanceType == "0")
                sql = string.Format(@"select *,isnull(duration,0) 'DanceDuration' from tbldancefeemaster where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            else
                sql = string.Format(@"select *,isnull(duration,0) 'DanceDuration' from tbldancefeemaster where 
Code={0} and acadmic_year={1}",
     DanceType, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.DanceCode = Convert.ToInt32(row["Code"]);
                    bussiness.MinimumStudent = Convert.ToInt32(row["MinimumStudent"]);
                    bussiness.April = Convert.ToInt32(row["MaximumStudent"]);
                    bussiness.Duration = Convert.ToInt32(row["DanceDuration"]);
                    bussiness.DanceType = Convert.ToString(row["Dance_Type"]).ToUpper();
                    bussiness.DanceFee = Convert.ToDecimal(row["DanceFee"]);
                    bussiness.TotalAmount = bussiness.DanceFee * bussiness.Duration;

                    ilist.Add(bussiness);

                }
            }
        }
        catch (Exception m)
        {
        }
        return ilist;
    }


    [WebMethod]
    public static string DeleteDance(int DanceType)
    {
        string strresult = "0";
        try
        {
            OperationClass opration = new OperationClass();
            strresult = opration.ExecuteScalar4Command(
            string.Format("delete from tbldancefeemaster where Code={0} select 100", DanceType));
        }
        catch (Exception)
        {
            return "-1";
        }
        return strresult;
    }

    [WebMethod]
    public static List<string> GetDancefeeMaster(string DanceType)
    {
        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();
        try
        {
            string selectstatement = string.Format(@"select  code,dance_type,
minimumstudent,maximumstudent,dancefee,acadmic_year from tbldancefeemaster where dance_type like '%{0}%' and acadmic_year={1}", DanceType,
Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = operation.GetTable4Command(selectstatement);

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["code"]).ToUpper() + " | " + Convert.ToString(rows["dance_type"]).ToUpper() + " | " +
                    Convert.ToInt32(rows["minimumstudent"]) + " | " + Convert.ToInt32(rows["maximumstudent"]) + " | " + Convert.ToDecimal(rows["dancefee"]) + " | " + Convert.ToInt64(rows["acadmic_year"]));
            }


        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }



    public class abc
    {
        public decimal TotalAmount { get; set; }
    }
}
