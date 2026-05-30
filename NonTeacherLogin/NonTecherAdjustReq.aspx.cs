using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;

public partial class NonTeacherLogin_NonTecherAdjustReq : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }


    [WebMethod]
    public static IList<BusinessEntities> GetList(string IsUpdate)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();

        string condition = "";

        if (IsUpdate == "1")
        {
            condition = "and AdjustmentStatus=1";
        }
        else if (IsUpdate == "2")
        {
            condition = "and AdjustmentStatus !=1";
        }

        string selectStatement = string.Format(@"Select b.Name,a.ID,Convert(varchar(10),a.CreatedOn,103) RequestedOn,a.LeaveFrom,a.LeaveTill,a.Days 
from tbl_HRAppliedLeave a,tbl_HRInterviewMaster b where a.StaffID=b.ID and AdjustmentID='{0}'  and Acadmic_Year='{1}' {2}",
HttpContext.Current.Session["StaffID"], HttpContext.Current.Session["Year"], condition);

        DataTable dt = operation.GetTable4Command(selectStatement);

        if (dt.Rows.Count > 0)
        {
            foreach (DataRow row in dt.Rows)
            {
                BusinessEntities business = new BusinessEntities();
                business.Name = Convert.ToString(row["Name"]);
                business.StudentCode = Convert.ToString(row["ID"]);
                business.FatherMail = Convert.ToString(row["RequestedOn"]);
                business.MotherMail = Convert.ToString(row["LeaveFrom"]);
                business.SelfMail = Convert.ToString(row["LeaveTill"]);
                business.ContactNo = Convert.ToString(row["Days"]);
                ilist.Add(business);
            }
        }

        return ilist;

    }



    [WebMethod]
    public static string UpdateReq(int Type, string ID)
    {
        //if type=='2'tnen cancel For Type==1 Approve
        string strResult = Type.ToString();

        OperationClass operation = new OperationClass();

        string updateStaement = operation.ExecuteScalar4Command(string.Format(@"update tbl_HRAppliedLeave set AdjustmentStatus={0},AdjustModified=getDate() where ID={1}", Type, ID));


        return strResult;
    }



}