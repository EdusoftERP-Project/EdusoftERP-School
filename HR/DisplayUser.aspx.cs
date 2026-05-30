using System;
using System.Data;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Groupanduser_DisplayUser : System.Web.UI.Page
{


    #region [Page_Load]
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
        if (!Page.IsPostBack)
        {
            HiddenGroupID.Value = Convert.ToString(Request.QueryString["GroupID"]);

            if (HiddenGroupID.Value != "")
            {
                if (ClientScript.IsStartupScriptRegistered("Ispostback") == false)
                    ClientScript.RegisterStartupScript(GetType(), "Ispostback", "javascript:Getuserdetails(" + HiddenGroupID.Value + ");", true);
            }
        }

    }
    #endregion


    [WebMethod]
    public static List<BusinessEntities> Getuserdetails(string strGroupId)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            DataTable dtuserdetails = new DataTable();
            if (strGroupId == "1")
            {
                dtuserdetails = operation.GetTable4Command(string.Format(@"select distinct tblusermaster.Status, tblUserDetail.userid, tblUserDetail.FirstName,tblUserDetail.lastname,
tblusermaster.username,tblusermaster.AndroidPassword,tblUserDetail.highestqualification,
tblUserDetail.address,tblUserDetail.contactNo,tblUserDetail.emailid,GroupName, 'ADMIN' Designation  from tblUserDetail
 inner join tblusermaster
on tbluserdetail.userid = tblusermaster.userid 
inner join tblWorkGroupMaster on  tblUserDetail.GroupId = tblWorkGroupMaster.GroupId 
where tbluserdetail.GroupId= {0} and tblusermaster.username not in ('superadmin') and tblusermaster.username  in ('admin')
union all
select distinct tblusermaster.Status, tblUserDetail.userid, tblUserDetail.FirstName,tblUserDetail.lastname,
tblusermaster.username,tblusermaster.AndroidPassword,tblUserDetail.highestqualification,
tblUserDetail.address,tblUserDetail.contactNo,tblUserDetail.emailid,GroupName,tbl_HRStaffNew.Designation  from tblUserDetail
 inner join tblusermaster
on tbluserdetail.userid = tblusermaster.userid inner join tbl_HRStaffNew on tbl_HRStaffNew.staffuser= tblusermaster.UserName 
inner join tblWorkGroupMaster on  tblUserDetail.GroupId = tblWorkGroupMaster.GroupId 
where tbluserdetail.GroupId= {0} and tblusermaster.username not in ('superadmin') and tblusermaster.username not in ('admin')
", strGroupId));
            }
            else
            {
                dtuserdetails = operation.GetTable4Command(string.Format(@"select distinct tblusermaster.Status, tblUserDetail.userid, tblUserDetail.FirstName,tblUserDetail.lastname,
tblusermaster.username,tblusermaster.AndroidPassword,tblUserDetail.highestqualification,
tblUserDetail.address,tblUserDetail.contactNo,tblUserDetail.emailid,GroupName,tbl_HRStaffNew.Designation  from tblUserDetail
 inner join tblusermaster
on tbluserdetail.userid = tblusermaster.userid inner join tbl_HRStaffNew on tbl_HRStaffNew.staffuser= tblusermaster.UserName 
inner join tblWorkGroupMaster on  tblUserDetail.GroupId = tblWorkGroupMaster.GroupId 
where tbluserdetail.GroupId= {0} and tblusermaster.username not in ('superadmin')", strGroupId));
            }
            if (dtuserdetails.Rows.Count > 0)
            {
                //Add values to list
                foreach (DataRow rows in dtuserdetails.Rows)
                {
                    BusinessEntities userBE = new BusinessEntities();
                    userBE.Name = (string)rows["FirstName"].ToString().ToUpper();
                    userBE.Destination = (string)rows["Designation"].ToString().ToUpper();
                    userBE.Address = (string)rows["Address"].ToString().ToUpper();
                    userBE.ContactNo = (string)rows["ContactNo"];
                    userBE.Email = (string)rows["EmailId"];
                    userBE.UserName = (string)rows["username"].ToString().ToUpper();
                    userBE.Password = (string)rows["AndroidPassword"].ToString().ToUpper();

                    userBE.UserId = (Int64)rows["UserId"];
                    userBE.SurName = (string)rows["LastName"].ToString().ToUpper();
                    userBE.HighestQualification = (string)rows["HighestQualification"];
                    userBE.GroupId = Convert.ToInt64(strGroupId);
                    userBE.GroupName = (string)rows["GroupName"].ToString().ToUpper();
                    
                    //define column name.
                    //userBE.ColFirstName = "First Name";
                    //userBE.ColLastName = "Last Name";
                    //userBE.ColHighestQualification = "Education";
                    //userBE.ColAddress = "Address";
                    //userBE.ColContactNo = "Contact No";
                    //userBE.ColEmail = "Email ID";
                    //userBE.ColUserName = "User Name";
                    //userBE.Name1 = "Edit";
                    //userBE.MotherTongue = "Update";

                    userBE.ColFirstName = "Staff Name";
                    userBE.ColLastName = "Designation";
                    
                    userBE.ColAddress = "Address";
                    userBE.ColContactNo = "Contact No";
                    userBE.ColEmail = "Email ID";
                    userBE.ColUserName = "User";
                    userBE.ColHighestQualification = "Password";

                    userBE.Name1 = "Edit";
                    userBE.MotherTongue = "Update";


                    userBE.Rownum = dtuserdetails.Rows.Count;
                    userBE.Colnum = dtuserdetails.Columns.Count;
                    //add to list
                    ilist.Add(userBE);
                }
            }
            else
            {
                //HttpContext.Current.Response.Redirect("CreateUser.aspx?GroupID=" + strGroupId);
                BusinessEntities userBE = new BusinessEntities();
                userBE.UserId = 0;
                userBE.GroupId = Convert.ToInt64(strGroupId);
                ilist.Add(userBE);
            }
        }
        catch (Exception)
        {
            return ilist;
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> Deleteuser(string strGroupId, string strUserId)
    {
        OperationClass operationClass = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string intResult = "0";
        try
        {
            BusinessEntities userBE = new BusinessEntities();
            intResult = operationClass.ExecuteScalar4Command(string.Format(@"delete from tblUserDetail where userid={1} 
                                                                             select 100", Convert.ToInt32(strGroupId), Convert.ToInt32(strUserId)));

            userBE.UserCount = Convert.ToInt32(intResult);
            ilist.Add(userBE);
        }
        catch (Exception)
        {
            return ilist;
        }
        return ilist;
    }
}
