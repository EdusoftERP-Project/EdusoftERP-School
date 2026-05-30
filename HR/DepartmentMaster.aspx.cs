using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Data;

public partial class HR_DepartmentMaster : System.Web.UI.Page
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
    public static string InsertupdateCasteDetails(List<string> ilist)
    {
        string strResult = "";
        OperationClass operationclass = new OperationClass();
        try
        {
            #region
//            string insertstatement = "";
//            if (ilist[2] == "1")
//            {
//                insertstatement = string.Format(@"if not exists(select * from tbl_departmentmaster
//where Department='{0}')
//begin
//insert into tbl_departmentmaster(
//Department,
//CreatedOn,
//CreatedBy
//)
//values('{0}',GETDATE(),{1}) select @@IDENTITY
//end else begin select -2 end", ilist[0].ToUpper(), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
//            }
//            else
//            {
//                string Schoolname = operationclass.ExecuteScalar4Command(string.Format(@"select Department from tbl_departmentmaster where DepartmentCode={0}", ilist[1]));

//                insertstatement = string.Format(@"if not exists(select * from tbl_departmentmaster where department='{0}'  and DepartmentCode !={2})
//begin
//update tbl_departmentmaster
//set Department=upper('{0}'),
//
//ModifiedOn=GETDATE(),
//ModifiedBy={1}
//where DepartmentCode={2} 
//
//select {2}
//end else begin select -2 end", ilist[0], Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[1]);

//            }
//            strResult = operationclass.ExecuteScalar4Command(insertstatement);
            #endregion
            #region new
            string insertstatement = "";
            if (ilist[2] == "1")
            {
                insertstatement = operationclass.ExecuteScalar4Command(string.Format(@"if not exists(select * from tbl_departmentmaster
where Department='{0}')
begin
insert into tbl_departmentmaster(
Department,
CreatedOn,
CreatedBy
)
values('{0}',GETDATE(),{1}) select 100
end else begin select -2 end", ilist[0].ToUpper(), Convert.ToInt32(HttpContext.Current.Session["UserID"])));
                string checkadmin = operationclass.ExecuteScalar4Command(string.Format(@"if not exists(select GroupName from tblWorkGroupMaster where --GroupId='{0}' and
GroupName!='{1}') begin select '10'
end else 
begin 
select -1
end ", ilist[1], ilist[0].ToUpper()));
                if (insertstatement == "100" && checkadmin=="-1")
                {
                    insertstatement = operationclass.ExecuteScalar4Command(string.Format(@"if  exists(select * from tblWorkGroupMaster
where --GroupId='{0}' and
GroupName!='Admin' )
begin
insert into tblWorkGroupMaster(
GroupName,
[Description],
status,
CreatedOn,
CreatedBy
)
values('{0}','{0}',1,GETDATE(),{1}) select 100
end else begin select -2 end", ilist[0].ToUpper(), Convert.ToInt32(HttpContext.Current.Session["UserID"])));
                }

            }
            else
            {
                string Schoolname = operationclass.ExecuteScalar4Command(string.Format(@"select Department from tbl_departmentmaster where DepartmentCode={0}", ilist[1]));

                insertstatement = operationclass.ExecuteScalar4Command(string.Format(@"if not exists(select * from tbl_departmentmaster where department='{0}'  and DepartmentCode !={2})
begin
update tbl_departmentmaster
set Department=upper('{0}'),

ModifiedOn=GETDATE(),
ModifiedBy={1}
where DepartmentCode={2} 

select 200
end else begin select -2 end", ilist[0], Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[1]));
                if (insertstatement == "200")
                {
                    insertstatement = operationclass.ExecuteScalar4Command(string.Format(@"if not exists(select * from tblWorkGroupMaster where GroupName='{0}'  and GroupId !={2})
begin
update tblWorkGroupMaster
set GroupName=upper('{0}'),
[Description]=upper('{0}'),
ModifiedOn=GETDATE(),
ModifiedBy={1}
where GroupId={2} 

select 200
end else begin select -2 end", ilist[0], Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[1]));
                }
            }
            strResult = insertstatement;
            #endregion
        }
        catch (Exception ex)
        {
            return null;
        }
        return strResult;
    }

    [WebMethod]
    public static List<string> GetDesignationCode(string Designation)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"SELECT distinct DepartmentCode,Department FROM tbl_departmentmaster where lower(Department) like '{0}%' order by Department", Designation);
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["Department"]).ToUpper() + "  |  " +
                        Convert.ToString(rows["DepartmentCode"]).ToUpper());


            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }



    [WebMethod]
    public static List<BusinessEntities> GetDesignationDetails(string Designation)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = "";
            if (Designation != "" && Designation != "null")
                sql = string.Format("select * from tbl_departmentmaster where Department like '{0}%'", Designation);
            else
                sql = string.Format("select * from tbl_departmentmaster ");
                //sql = string.Format("select * from tbl_departmentmaster order by Department asc");
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.ID = Convert.ToInt32(row["DepartmentCode"]);
                    bussiness.School = Convert.ToString(row["Department"]);


                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }




    [WebMethod]
    public static List<BusinessEntities> GetExistingDetails(string DesignationCode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format("select * from tbl_departmentmaster where DepartmentCode={0}", DesignationCode);
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.ID = Convert.ToInt32(row["DepartmentCode"]);
                    bussiness.School = Convert.ToString(row["Department"]);


                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static string Deletebatch(string CompCode)
    {
        string strresult = "0";
        try
        {
            OperationClass opration = new OperationClass();
            strresult = opration.ExecuteScalar4Command(
            string.Format(@"delete from tbl_departmentmaster where DepartmentCode={0} and Department!='admin'
                                 ", CompCode));

            strresult = opration.ExecuteScalar4Command(
            string.Format(@"delete from tblWorkGroupMaster where GroupId={0} and Description!='admin'
                                 ", CompCode));
        }
        catch (Exception ex)
        {
            return "-1";
        }
        return strresult;
    }
}