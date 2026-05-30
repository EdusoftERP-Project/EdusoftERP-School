using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;

public partial class NonTeacherLogin_PersonalDetails : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    [WebMethod]
    public static string GetDetails()
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
//        string selectstatement = string.Format(@"Select a.Name,a.Address,ContactNo,case when Gender=1 then 'Male' when Gender=2 then 'Female'  when Gender=3 then 'Other' end as Gender,
//a.Email,Reference,Post,Experience,Education,case when MarritalStatus=1 then 'Married' when MarritalStatus=2 then 'UnMarried' end as MarritalStatus,Appointmentmode,
//b.bloodgroup,Convert(varchar(10),b.DOB,103) as DOB from  tbl_HRinterviewmaster a,tbl_HRStaff b where a.id=b.staff_id and a.id='{0}' ", HttpContext.Current.Session["StaffID"]);

        string selectstatement = string.Format(@"Select a.Name,a.Address,a.ContactNo,case when a.Gender=1 then 'Male' when a.Gender=2 then 'Female'  when a.Gender=3 then 'Other' end as Gender,
a.Email,a.Reference,a.Post,a.Experience,a.Education,case when a.MarritalStatus=1 then 'Married' when a.MarritalStatus=2 then 'UnMarried' end as MarritalStatus,
a.Appointmentmode,
b.bloodgroup,Convert(varchar(10),b.DOB,103) as DOB from  tbl_HRinterviewmasternew a,tbl_HRStaffnew b where a.id=b.staff_id and a.id='{0}' ", HttpContext.Current.Session["StaffID"]);


        DataTable dt = operation.GetTable4Command(selectstatement);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

}