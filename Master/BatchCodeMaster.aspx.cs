using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.Configuration;
using System.Web.Services;

public partial class Master_BatchCodeMaster : System.Web.UI.Page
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
    public static string GetCategory()
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        System.Data.DataTable dt = new System.Data.DataTable();
        #region MyRegion
        //        string qry = string.Format(@"select tblUserDetail.FirstName,tblusermaster.username,tblUserDetail.contactNo,GroupName from tblUserDetail
        // inner join tblusermaster
        //on tbluserdetail.userid = tblusermaster.userid inner join tblWorkGroupMaster on  
        //tblUserDetail.GroupId = tblWorkGroupMaster.GroupId where tbluserdetail.GroupId=1  
        //and tblusermaster.status = 1  and  tblUserDetail.FirstName not in ('admin','superadmin')");
        #endregion
        string qry = string.Format(@"select Name as FirstName,tblusermaster.username,contactNo,Department as GroupName from tbl_HRStaffNew left join  tblusermaster on StaffUser=UserName
where tbl_HRStaffNew.acadmic_year={0} and Department='admin'
order by FirstName",Convert.ToInt32(HttpContext.Current.Session["Year"]));
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }   
    
    [WebMethod]
    public static string InsertupdateBatchDetails(List<string> ilist)
    {
        string strResult = ""; string strupdate = ""; string strResult1 = "";
        OperationClass operationclass = new OperationClass();

        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            string insertstatement = ""; string updateStatement = "";
            if (ilist[1] == "1")
            {
                insertstatement = string.Format(@"if not exists(select * from tblbatchcodemaster where 
lower(rtrim(ltrim(batchCode)))=lower(rtrim(ltrim('{0}')))  and Acadmic_Year={1}) begin insert into tblbatchcodemaster
                (BatchCode,Acadmic_Year,Created_By,Created_On)
                values('{0}',{1},{2},GETDATE()) select 100 end else begin select 150 end ", ilist[0].ToUpper(),
    Convert.ToInt32(HttpContext.Current.Session["Year"]), HttpContext.Current.Session["UserID"]);

                strResult = operationclass.ExecuteScalar4Command(insertstatement);
            }

            else
            {
                insertstatement = operationclass.ExecuteScalar4Command(string.Format(@"if exists(select * from tbladmissionfeemaster where acadmic_year={0} and Batch_Code='{1}')
begin select 456 end else begin select 250 end", Convert.ToInt32(HttpContext.Current.Session["year"]), ilist[3]));
                if (Convert.ToString(insertstatement) != "456")
                {
                    insertstatement = string.Format(@"if exists(select * from tblbatchcodemaster where 
batchId={0} and Acadmic_Year={2}) begin update tblbatchcodemaster set batchCode='{1}',
modified_by={3}, modified_on=getdate()
where batchId={0} and acadmic_year={2}  select 50 end else begin select 150 end ", ilist[2], ilist[0].ToUpper(),
        Convert.ToInt32(HttpContext.Current.Session["Year"]), HttpContext.Current.Session["UserID"]);
                    strResult = operationclass.ExecuteScalar4Command(insertstatement);

                    if (Convert.ToString(strResult) == "50")
                    {
                        operationclass.ExecuteScalar4Command(string.Format(@"if exists(select * from tblbatchmaster where acadmic_year={2} and BatchCode='{1}')
begin update tblbatchmaster set BatchCode='{0}' where BatchCode='{1}' and Acadmic_Year={2} 
select 250 end begin if exists(select * from tblclassmaster where acadmic_year={2} and BatchCode='{1}')
begin update tblclassmaster set BatchCode='{0}' where BatchCode='{1}' and Acadmic_year={2} end end", ilist[0], ilist[3], Convert.ToInt32(HttpContext.Current.Session["year"])));

                    }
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
    public static List<BusinessEntities> GetExistingBatchDetails(string CLASS_ID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();
        try
        {
            string sql = "";
            if (CLASS_ID == "0")
                sql = string.Format(@"select  BatchCode, batchId,isnull(seqence_no,0)seqence_no,isnull(isactive,0)isactive,isnull(IsAssignedSection,'')IsAssignedSection from 
tblbatchcodemaster where acadmic_year={0} and (lower('{2}') = 'superadmin'  OR  (lower('{2}') != 'superadmin' and isnull(isactive,0) = 1))
order by seqence_no",
                    Convert.ToInt32(HttpContext.Current.Session["Year"]),CLASS_ID, Convert.ToString(HttpContext.Current.Session["UserName"]));
            else
                sql = string.Format(@"select  BatchCode, batchId,isnull(seqence_no,0)seqence_no,isnull(isactive,0)isactive,isnull(IsAssignedSection,'')IsAssignedSection from tblbatchcodemaster where acadmic_year={0}
and batchId={1} and (lower('{2}') = 'superadmin'  OR  (lower('{2}') != 'superadmin' and isnull(isactive,0) = 1))
order by seqence_no", Convert.ToInt32(HttpContext.Current.Session["Year"]), CLASS_ID, Convert.ToString(HttpContext.Current.Session["UserName"]));
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.BatchID = Convert.ToInt32(row["batchId"]);
                    bussiness.Alternateno = Convert.ToInt32(row["seqence_no"] == DBNull.Value ? 0 : row["seqence_no"]);
                    bussiness.IDCardFee = Convert.ToInt32(row["isactive"] == DBNull.Value ? 0 : row["isactive"]);
                    bussiness.BatchCode = Convert.ToString(row["batchcode"]);
                    bussiness.AccountType = Convert.ToString(row["IsAssignedSection"]);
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
    [WebMethod]
    public static string InsertupdateSequenceDetails(List<string> ilist)
    {
        string strResult = "";
        OperationClass operationclass = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();

        try
        {

            SqlConnection rahul = new SqlConnection(WebConfigurationManager.ConnectionStrings["SqlCon"].ToString());
            SqlCommand aarti = new SqlCommand("Arvind_UpdateBatchCodeMasterSeqence", rahul);
            rahul.Open();
            aarti.CommandType = CommandType.StoredProcedure;
            aarti.Parameters.AddWithValue("@seqence_no", ilist[0].Trim());
            aarti.Parameters.AddWithValue("@batchid", ilist[1].Trim());
            aarti.Parameters.AddWithValue("@batchcode", ilist[2].ToUpper().Trim().Replace("'", "''"));
            aarti.Parameters.AddWithValue("@Acadmic_year", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            aarti.Parameters.AddWithValue("@userid", Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            SqlDataAdapter da = new SqlDataAdapter(aarti);
            DataTable dt = new DataTable();
            da.Fill(dt);
            rahul.Close();
            if (Convert.ToString(dt.Rows[0]["Msg"]) == "Success")
            {
                strResult = "143";
            }

        }
        catch (Exception)
        {
            return null;
        }
        return strResult;
    }
    [WebMethod]
    public static string InsertupdateSectionDetails(List<string> ilist)
    {
        string strResult = "";
        OperationClass operationclass = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();

        try
        {
            string[] paramName = { "@UptSection", "@batchid", "@batchcode", "@Acadmic_year", "@userid" };
            object[] paramVal = { ilist[0].Trim().Replace("'", "''").ToUpper() , ilist[1].Trim(), ilist[2].ToUpper().Trim().Replace("'", "''").ToUpper(),
                Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]) };

            DataTable dt = operationclass.Arvind_Returndt("Arvind_UpdateBatchCodeMasterSection", paramName, paramVal);
            if (Convert.ToString(dt.Rows[0]["Msg"]) == "Success")
            {
                strResult = "143";
            }

        }
        catch (Exception)
        {
            return null;
        }
        return strResult;
    }
    [WebMethod]
    public static void UpdateVisibilityToggelSection(string ID, string Status)
    {
        OperationClass operation = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operation.AcadmicYear();
        operation.ExecuteScalar4Command(string.Format(@" update tblbatchcodemaster set isactive='{0}' where batchId='{1}' and acadmic_year={2}", Status, ID, Convert.ToInt32(HttpContext.Current.Session["Year"])));
    }
    [WebMethod]
    public static void UpdateVisibilitySection(string ID, string Status)
    {
        OperationClass operation = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operation.AcadmicYear();
        operation.ExecuteScalar4Command(string.Format(@"update tblbatchcodemaster set IsAssignedSection='{0}' where batchId='{1}' and acadmic_year={2}", Status, ID, Convert.ToInt32(HttpContext.Current.Session["Year"])));        
        operation.ExecuteScalar4Command(string.Format(@"update tbl_hrstaffnew set Class='{1}' where StaffUser='{0}' and acadmic_year={2}", Status, ID, Convert.ToInt32(HttpContext.Current.Session["Year"])));
    }
    
}
