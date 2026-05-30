using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;

public partial class HR_StaffAppliedLeave : System.Web.UI.Page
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
    public static IList<BusinessEntities> GetData(string Radioval)
    {
        //ISActive 0==Granted 1==Applied && 2==Canceled

        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string selectStatement = "";
        string leaveStatus="";

        OperationClass operation=new OperationClass();
        try
        {



            if (Radioval == "1")
            {
                leaveStatus = "Pending";
                //            selectStatement = string.Format(@"Select a.*,Convert(varchar(10),a.CreatedOn,103) as AppliedDate,Name from tbl_HRAppliedLeave a,tbl_HRInterviewMaster b
                //where a.StaffID=b.id and a.IsActive='1'");

                selectStatement = string.Format(@"Select distinct a.*,Convert(varchar(10),a.CreatedOn,103) as AppliedDate,
Name from tbl_HRAppliedLeave a,tbl_hrstaffnew b
where a.StaffID=b.Staff_ID and a.acadmic_year=b.acadmic_year and a.IsActive='1'");
            }
            else if (Radioval == "2")
            {
                leaveStatus = "Granted";
                //            selectStatement = string.Format(@"Select a.*,Convert(varchar(10),a.CreatedOn,103) as AppliedDate,Name from tbl_HRAppliedLeave a,tbl_HRInterviewMaster b
                //where a.StaffID=b.id and a.IsActive='0'");

                selectStatement = string.Format(@"Select distinct a.*,Convert(varchar(10),a.CreatedOn,103) as AppliedDate,Name from tbl_HRAppliedLeave a,tbl_hrstaffnew b
where a.StaffID=b.Staff_ID and a.acadmic_year=b.acadmic_year and a.IsActive='0'");
            }

            DataTable dt = operation.GetTable4Command(selectStatement);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.StudentCode = Convert.ToString(row["StaffID"]);
                    business.Name = Convert.ToString(row["Name"]);
                    business.CreatedDate = Convert.ToString(row["AppliedDate"]);
                    business.Date = Convert.ToString(row["LeaveFrom"]);
                    business.Datenew = Convert.ToString(row["LeaveTill"]);
                    business.MotherName = Convert.ToString(row["LeaveType"]);
                    business.FatherName = leaveStatus;
                    business.Applicant = Convert.ToString(row["ID"]);
                    ilist.Add(business);
                }
            }
        }
        catch (Exception Exp)
        {
            Console.WriteLine(Exp.Message);
        }
        return ilist;
    }


    [WebMethod]
    public static string UpdateData(string Type,string ID)
    {
        //ISActive 0==Granted 1==Applied && 2==Canceled

        string strResult = "";
        OperationClass operation = new OperationClass();
        DataTable dt = new DataTable();

        string SelectStatement="";
        string SelectStatement1 = "";

        if (Type == "Grant")
        {
            SelectStatement = string.Format(@"Select StaffID,Days,LeaveType from tbl_HRAppliedLeave where ID='{0}'",ID);
            dt = operation.GetTable4Command(SelectStatement);

            string LeaveType = "Bal"+dt.Rows[0]["LeaveType"].ToString();

            SelectStatement1 = string.Format(@"Select StaffID,"+LeaveType+",BalTotalLEave from tbl_HRLeave where StaffID='{0}'", dt.Rows[0]["StaffID"].ToString());
            DataTable dt1 = operation.GetTable4Command(SelectStatement1);

            int BalLeave = Convert.ToInt32(dt1.Rows[0][1]) - Convert.ToInt32(dt.Rows[0][1]);
            int TotalBalLeave = Convert.ToInt32(dt1.Rows[0][2]) - Convert.ToInt32(dt.Rows[0][1]);

            if (BalLeave >= 0)
            {
                string UpdateStatement = string.Format(@"if exists(Select * from tbl_HRLeave where StaffID='{0}') begin Update tbl_HRLeave set " + LeaveType + "='{1}',BalTotalLEave='{2}' where StaffID='{0}' select 100 end else begin select -100 end", dt.Rows[0]["StaffID"].ToString(), BalLeave, TotalBalLeave);
                strResult = operation.ExecuteScalar4Command(UpdateStatement);
            }
            else
            {
                strResult = "-10";
            }

            if (strResult == "100")
            {
                string Update = string.Format(@"if exists(Select * from tbl_HRAppliedLeave where ID='{0}')begin Update tbl_HRAppliedLeave set IsActive=0,ModifiedBy='{1}',
ModifiedOn=getDate(),ApprovedBy='{1}' where ID='{0}' Select 100 end else begin select -100 end", ID, HttpContext.Current.Session["UserID"].ToString());

                strResult = operation.ExecuteScalar4Command(Update);
            }

        }
        else if (Type == "Revoke")
        {
            SelectStatement = string.Format(@"Select StaffID,Days,LeaveType from tbl_HRAppliedLeave where ID='{0}'", ID);
            dt = operation.GetTable4Command(SelectStatement);

            string LeaveType = "Bal" + dt.Rows[0]["LeaveType"].ToString();

            SelectStatement1 = string.Format(@"Select StaffID," + LeaveType + ",BalTotalLEave from tbl_HRLeave where StaffID='{0}'", dt.Rows[0]["StaffID"].ToString());
            DataTable dt1 = operation.GetTable4Command(SelectStatement1);

            int BalLeave = Convert.ToInt32(dt1.Rows[0][1]) + Convert.ToInt32(dt.Rows[0][1]);
            int TotalBalLeave = Convert.ToInt32(dt1.Rows[0][2]) + Convert.ToInt32(dt.Rows[0][1]);

            string UpdateStatement = string.Format(@"if exists(Select * from tbl_HRLeave where StaffID='{0}') begin Update tbl_HRLeave set " + LeaveType + "='{1}',BalTotalLEave='{2}' where StaffID='{0}' select 200 end else begin select -200 end", dt.Rows[0]["StaffID"].ToString(), BalLeave, TotalBalLeave);
            strResult = operation.ExecuteScalar4Command(UpdateStatement);
            
            if (strResult == "200")
            {
                string Update = string.Format(@"if exists(Select * from tbl_HRAppliedLeave where ID='{0}')begin Update tbl_HRAppliedLeave set IsActive=2,ModifiedBy='{1}',
ModifiedOn=getDate(),ApprovedBy='{1}' where ID='{0}' Select 200 end else begin select -200 end", ID, HttpContext.Current.Session["UserID"].ToString());

                strResult = operation.ExecuteScalar4Command(Update);
            }

        }

        return strResult;
    }


}