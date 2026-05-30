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
using System.Globalization;

public partial class Enquiry_OAPClassStander : System.Web.UI.Page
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
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operation.AcadmicYear();
        string strresult = "", str = "";
        try
        {
            DateTime date = new DateTime();
            if (ilist[0] != "null" && ilist[0] != "" && ilist[0] != "dd/MM/yyyy" && ilist[0] != null)
            {
                date = DateTime.ParseExact(ilist[0], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[0] = date.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[0] = null;
            }            
            if (ilist[1] != "null" && ilist[1] != "" && ilist[1] != "dd/MM/yyyy" && ilist[1] != null)
            {
                date = DateTime.ParseExact(ilist[1], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[1] = date.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[1] = null;
            }

            string registrationFee = ilist.Count > 6 ? ilist[6] : "0";

            if (ilist[4] == "1")
            {
                strresult = string.Format(@"if not exists(select * from OAPClassSetting
where class_name='{2}' and Acadmic_year={4})begin Insert into OAPClassSetting (StartDate_OAP,TillDate_OAP,class_name,Status_For_Live,Acadmic_year,Created_By,Created_On,Registration_Fee) Values('{0}','{1}','{2}','{3}',{4},{5},Getdate(),{6}) 
                        select 10 end else select '-10'", ilist[0], ilist[1], ilist[2], ilist[3], HttpContext.Current.Session["year"], Convert.ToInt32(HttpContext.Current.Session["UserID"]), registrationFee);
                str = operation.ExecuteScalar4Command(strresult);
            }
            else
            {
                strresult = string.Format(@"if exists(select * from OAPClassSetting where id='{5}')
begin Update OAPClassSetting set StartDate_OAP='{0}',TillDate_OAP='{1}',class_name='{2}',Status_For_Live={3},Modified_By={4},Modified_On=getdate(),Registration_Fee='{6}'
                                    where Id={5} 
                                    select 20 end else select -20", ilist[0], ilist[1], ilist[2], ilist[3], Convert.ToInt32(HttpContext.Current.Session["UserID"]),ilist[5], registrationFee);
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
                strresult = string.Format("Select Convert(varchar,StartDate_OAP,103)StartDate_OAP,Convert(varchar,TillDate_OAP,103)TillDate_OAP,* from OAPClassSetting  where Acadmic_year={0} ", HttpContext.Current.Session["year"]);
            }
            else
            {
                strresult = string.Format("Select Convert(varchar,StartDate_OAP,103)StartDate_OAP,Convert(varchar,TillDate_OAP,103)TillDate_OAP,* from OAPClassSetting where Id={0}", Id);
            }
            dts = operation.GetTable4Command(strresult);
            if (dts.Rows.Count > 0)
            {
                foreach (DataRow dr in dts.Rows)
                {
                    BusinessEntities busines = new BusinessEntities();
                    busines.ID = Convert.ToInt32(dr["Id"]);
                    busines.HelperName = Convert.ToString(dr["class_name"]).ToUpper();
                    busines.StartTime = Convert.ToString(dr["StartDate_OAP"]).ToUpper();
                    busines.EndTime = Convert.ToString(dr["TillDate_OAP"]).ToUpper();
                    busines.Isrule = Convert.ToBoolean(dr["Status_For_Live"]);
                    busines.RegistrationFee = dr["Registration_Fee"] != DBNull.Value ? Convert.ToString(dr["Registration_Fee"]) : "0";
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
        string query = string.Format(@"if exists(Select * from OAPClassSetting where id='{0}')
begin update OAPClassSetting set sts=1 where id='{0}'
 Select 100
end else begin select -100 end
 ", ID);
        strResult = operation.ExecuteScalar4Command(query);
        return strResult;
    }
    [WebMethod]
    public static List<BusinessEntities> GetStandard()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {            
            string sql = string.Format(@"select Batch_for from tblBatchmaster as a inner join tblbatchcodemaster as b on a.Acadmic_Year=b.Acadmic_year and a.BatchCode=b.BatchCode where isnull(isactive,0)=1 and  a.acadmic_year={0}   order by a.seqence_no",  Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dtstandard = operation.GetTable4Command(sql);
            for (int i = 0; i < dtstandard.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();
                business.ClassFor = Convert.ToString(dtstandard.Rows[i]["Batch_for"]);
                ilist.Add(business);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;


    }
}

