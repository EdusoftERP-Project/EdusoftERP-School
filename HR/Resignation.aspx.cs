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

public partial class HR_Resignation : System.Web.UI.Page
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
    public static string InserUpdateResignation(List<string> ilist)
    {
        string strResult = "";
        string insertSatement="";
        OperationClass operation=new OperationClass();
        try
        {
            if (ilist[0] == "1")
            {
                insertSatement = string.Format(@"if not exists(Select * from tbl_HRresignation where StaffID='{0}')begin insert into tbl_HRresignation
(StaffID,Resignation_Date,Last_Date,Reason,Approved_By,Remark,Created_On,Created_By,IsResigned) values ('{0}','{1}','{2}','{3}','{4}','{5}',getDate(),'{6}',{7}) 
select 10 end else begin select -10 end", ilist[1],ilist[6],ilist[2],ilist[3],ilist[4],ilist[5],HttpContext.Current.Session["UserID"],ilist[7]);
                strResult = operation.ExecuteScalar4Command(insertSatement);

                if (strResult == "10")
                {
                    insertSatement = string.Format(@"if exists(Select * from tbl_HRStaff where Staff_ID='{0}')begin update tbl_HRStaff set IsActive={1}
where Staff_ID='{0}' select 10 end else begin select -10 end", ilist[1], ilist[7]);
                    strResult = operation.ExecuteScalar4Command(insertSatement);
                }
            }
            if (ilist[0] == "2")
            {
                insertSatement = string.Format(@"if exists(Select * from tbl_HRresignation where StaffID='{0}')begin update tbl_HRresignation set 
Resignation_Date='{1}',Last_Date='{2}',Reason='{3}',Approved_By='{4}',Remark='{5}',Modified_On=getDate(),Modified_By='{6}',IsResigned={7} where StaffID='{0}' select 100
end else begin select -100 end", ilist[1], ilist[6], ilist[2], ilist[3], ilist[4], ilist[5], HttpContext.Current.Session["UserID"],ilist[7]);
                strResult = operation.ExecuteScalar4Command(insertSatement);

                if (strResult == "100")
                {
                    insertSatement = string.Format(@"if exists(Select * from tbl_HRStaff where Staff_ID='{0}')begin update tbl_HRStaff set IsActive={1}
where Staff_ID='{0}' select 100 end else begin select -100 end", ilist[1], ilist[7]);
                    strResult = operation.ExecuteScalar4Command(insertSatement);
                }
            }
            
        }
        catch (Exception acc)
        {
        }

        return strResult;
    }

    [WebMethod]
    public static string GetEditData(string ID)
    {
        string strResult = "";
        OperationClass operation=new OperationClass();
        string SelectStatement = string.Format(@"Select * from tbl_HRresignation where StaffID='{0}'",ID);
        DataTable dt = operation.GetTable4Command(SelectStatement);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }


    [WebMethod]
    public static List<string> GetStaffName(string Name)
    {
        List<string> ilist = new List<string>();
        OperationClass op = new OperationClass();
        string FullName = string.Empty;
        string sql = string.Empty;
        DataTable dt;
        try
        {
            sql = string.Format(@"SELECT a.Name, a.Gender, a.MarritalStatus,a.Email,a.ContactNo,a.Address,a.Education,a.Id as 'Staff_Id',a.Experience,a.Post
FROM tbl_HRInterviewMasternew a,tbl_HRSTaffnew b where a.Name like '%{0}%' and a.ID=b.Staff_ID  ", Name);
            dt = op.GetTable4Command(sql);

            foreach (DataRow row in dt.Rows)
            {

                if (row["Gender"].ToString() == "1")
                {
                    // Male 
                    FullName = "MR. " + row["Name"].ToString().ToUpper();
                    ilist.Add(FullName + " | " + row["Address"].ToString() + " | " + row["ContactNo"].ToString() + " | "
                    + row["Email"].ToString() + " | " + row["Gender"].ToString() + " | " + row["MarritalStatus"].ToString() + " | " + row["Education"].ToString() + " | " + row["Staff_Id"].ToString() + " | " + row["Post"].ToString());
                }
                else
                {
                    // Female
                    if (row["MarritalStatus"].ToString() == "1")
                    {
                        // Married
                        FullName = "MRS. " + row["Name"].ToString().ToUpper();
                        ilist.Add(FullName + " | " + row["Address"].ToString() + " | " + row["ContactNo"].ToString() + " | "
                           + row["Email"].ToString() + " | " + row["Gender"].ToString() + " | " + row["MarritalStatus"].ToString() + " | " + row["Education"].ToString() + " | " + row["Staff_Id"].ToString() + " | " + row["Post"].ToString());
                    }
                    else
                    {
                        // Unmarried
                        FullName = "MISS. " + row["Name"].ToString().ToUpper();
                        ilist.Add(FullName + " | " + row["Address"].ToString() + " | " + row["ContactNo"].ToString() + " | "
                     + row["Email"].ToString() + " | " + row["Gender"].ToString() + " | " + row["MarritalStatus"].ToString() + " | " + row["Education"].ToString() + " | " + row["Staff_Id"].ToString() + " | " + row["Post"].ToString());
                    }
                }

            }
        }


        catch (Exception ex)
        {

        }
        return ilist;
    }

    
}