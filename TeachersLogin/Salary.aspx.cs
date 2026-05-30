using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;

public partial class TeachersLogin_Salary : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    [WebMethod]
    public static string GetSalary()
    {
        string strResult = "";
        OperationClass operation=new OperationClass();

        string selectStatement = string.Format(@"Select a.StaffID,c.Name,c.Post,EL,CL,ML,SL,DL,OL,TotalLeave,
AnumSalary,Basic,HRA,Conveyance,Special,Travel,Medical,Phone,AddOther,GrossSalary,PF,ESI,ProTax,TDSIT,LIC,SubOther,TotalLess,NetSal
from  tbl_HRLeave a,tbl_HRStaffSalary b,tbl_HRInterviewMasternew c where a.StaffID=b.StaffSalaryID and c.ID=b.StaffSalaryID and a.StaffID='{0}' and b.StaffSalaryID='{0}' ", HttpContext.Current.Session["StaffID"]);

        DataTable dt = operation.GetTable4Command(selectStatement);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }
}