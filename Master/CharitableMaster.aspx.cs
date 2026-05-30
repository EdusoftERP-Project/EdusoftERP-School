using System;
using System.Collections;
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

public partial class Master_CharitableMaster : System.Web.UI.Page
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
    public static string InsertupdateBatchDetails(List<string> ilist)
    {
        string strResult = "";
        OperationClass operationclass = new OperationClass();

        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            string insertstatement = "";
            if (ilist[5] == "1")
            {
                insertstatement = string.Format(@"if not exists(select * from tblCharitablemaster where Classname='{1}'
and lower(rtrim(ltrim(Batchcode)))=lower(rtrim(ltrim('{0}')))  and AcadmicYear={12}) begin insert into tblCharitablemaster(BatchCode,Classname,
Schoolfunds,Sports,Material,Activity,Lab,Karate,Other,Book,Created_on,Created_by,Total,Acadmicyear,charges)values(
'{0}','{1}',{2},{3},{4},{5},{6},{7},{8},{9},GETDATE(),{10},{11},{12},{13}) select 100 end else begin select 150 end ",
ilist[0].ToUpper(), ilist[1].ToUpper(), ilist[8], ilist[4], ilist[3], ilist[6], ilist[2], ilist[10], ilist[7], ilist[9],
 HttpContext.Current.Session["UserID"], ilist[12], Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[13]);

                strResult = operationclass.ExecuteScalar4Command(insertstatement);
            }
            else
            {
                insertstatement = operationclass.ExecuteScalar4Command(string.Format(@"if exists(select * from tbladmissionfeemaster where acadmic_year={0} and class_name='{1}')
begin select 456 end else begin select 250  end", Convert.ToInt32(HttpContext.Current.Session["year"]), ilist[1]));

                if (Convert.ToInt32(insertstatement) == 250)
                {
                    insertstatement = string.Format(@"if exists(select * from tblCharitablemaster where ID={0}  and AcadmicYear={11})  
begin update tblCharitablemaster set
Schoolfunds={1},Sports={2},Material={3},Activity={4},Lab={5},Karate={6},Other={7},Book={8},Total={9},Modified_on= GETDATE(),
Modified_by={10},charges={12} where ID={0} select 50 end else begin select 80 end ",
             ilist[11], ilist[8], ilist[4], ilist[3], ilist[6], ilist[2], ilist[10], ilist[7], ilist[9], ilist[12],
HttpContext.Current.Session["UserID"], Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[13]);

                    strResult = operationclass.ExecuteScalar4Command(insertstatement);
                }
                else
                    return "456";
            }
        }
        catch (Exception ex)
        {
            return null;
        }
        return strResult;
    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingBatchDetails(string ID, string batchcode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        string sql;
        try
        {
            if (ID == "0")

                sql = string.Format(@"select * from tblCharitablemaster where batchcode='{0}' and acadmicyear={1}", batchcode,
                    Convert.ToInt32(HttpContext.Current.Session["Year"]));
            else
                sql = string.Format(@"select distinct  ID,Batchcode,Classname,isnull(Schoolfunds,0) Schoolfunds,isnull(Sports,0) Sports,isnull(Material,0) Material,
                isnull(Activity,0) Activity,isnull(Lab,0) Lab,isnull(Karate,0) Karate,isnull(Other,0) Other,isnull(Book,0) Book,Total,isnull(charges,0) charges from 
                tblCharitablemaster where acadmicyear={1} and lower(ltrim(rtrim(ID)))={0}",
                    ID, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.ID = Convert.ToInt32(row["ID"]);
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]).ToUpper();
                    bussiness.BatchFor = Convert.ToString(row["Classname"]).ToUpper();
                    bussiness.Schoolfund = Convert.ToDecimal(row["Schoolfunds"] == "" ? "0" : row["Schoolfunds"] == DBNull.Value ? "0" : row["Schoolfunds"]);
                    bussiness.ComputerFee = Convert.ToDecimal(row["Lab"] == "" ? "0" : row["Lab"] == DBNull.Value ? "0" : row["Lab"]);
                    bussiness.sports = Convert.ToDecimal(row["Sports"] == "" ? "0" : row["Sports"] == DBNull.Value ? "0" : row["Sports"]);
                    bussiness.calenderfee = Convert.ToDecimal(row["Material"] == "" ? "0" : row["Material"] == DBNull.Value ? "0" : row["Material"]);
                    bussiness.AdditionalFee = Convert.ToDecimal(row["Activity"] == "" ? "0" : row["Activity"] == DBNull.Value ? "0" : row["Activity"]);
                    bussiness.bookfees = Convert.ToDecimal(row["Book"] == "" ? "0" : row["Book"] == DBNull.Value ? "0" : row["Book"]);
                    bussiness.IDCardFee = Convert.ToDecimal(row["Karate"] == "" ? "0" : row["Karate"] == DBNull.Value ? "0" : row["Karate"]);
                    bussiness.OtherFee = Convert.ToDecimal(row["Other"] == "" ? "0" : row["Other"] == DBNull.Value ? "0" : row["Other"]);
                    bussiness.TotalFee = Convert.ToDecimal(row["Total"]);
                    bussiness.TermFee = Convert.ToDecimal(row["charges"]);
                    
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
