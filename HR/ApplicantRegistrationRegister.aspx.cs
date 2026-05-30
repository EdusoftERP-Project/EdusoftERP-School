using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Data;

public partial class HR_ApplicantRegistrationRegister : System.Web.UI.Page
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
    public static IList<BusinessEntities> getStaffData(string ID, string Post, string Department)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        string condition = "";
        string selectStatement="";
        if (ID != "")
        {
            condition += "and a.ID='" + ID + "'";
        }       
        if (Department.ToUpper() != "YYY")
        {
            condition += "Post='" + Department + "'";
        }
        if (Post.ToUpper() != "YYY")
        {
            if (condition!="")
                condition += "and Department='" + Post + "'";
            else
                condition += " Department='" + Post + "'";
        }

        if (Department.ToUpper() == "YYY" && Post.ToUpper() == "YYY")
        {
            //selectStatement = string.Format(@"Select ID,isnull(convert(varchar,Interview_Date,103),'')Interview_Date,Name,Post,ContactNo,Department,GRADUATION,isnull(CAST(GRADPER AS varchar(10)),'')GRADPER,POSRGRADUATION,isnull(CAST(GRADPOSTGRAD AS varchar(10)),'')GRADPOSTGRAD,SPECIALIZATION,isnull(CAST(GRADSPEC AS varchar(10)),'')GRADSPEC,station,ContactNo1,ContactNo2,isselected from tbl_HRInterviewMasternew");
            selectStatement = string.Format(@"Select ID,isnull(convert(varchar,Interview_Date,103),'')Interview_Date,
Name,ContactNo,Post,
case when gender='1' then 'MALE' else 'FEMALE' END gender,station,ContactNo1,ContactNo2,
isnull(convert(varchar,DOB,103),'')DOB,Appointmentmode,StaffType,isselected from tbl_HRInterviewMasternew");
        }
        else
        {
//            selectStatement = string.Format(@"Select ID,isnull(convert(varchar,Interview_Date,103),'')Interview_Date,Name,Post,ContactNo,Department,GRADUATION,isnull(CAST(GRADPER AS varchar(10)),'')GRADPER,POSRGRADUATION,isnull(CAST(GRADPOSTGRAD AS varchar(10)),'')GRADPOSTGRAD,SPECIALIZATION,isnull(CAST(GRADSPEC AS varchar(10)),'')GRADSPEC,station,ContactNo1,ContactNo2,isselected from tbl_HRInterviewMasternew
//where {0}", condition);
            selectStatement = string.Format(@"Select ID,isnull(convert(varchar,Interview_Date,103),'')Interview_Date,
Name,ContactNo,Post,
case when gender='1' then 'MALE' else 'FEMALE' END gender,station,ContactNo1,ContactNo2,
isnull(convert(varchar,DOB,103),'')DOB,Appointmentmode,StaffType,isselected from tbl_HRInterviewMasternew
where {0}", condition);
        }

        DataTable dt = operation.GetTable4Command(selectStatement);

        if (dt.Rows.Count > 0)
        {
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();
                business.Applicant = Convert.ToString(dt.Rows[i]["ID"]);
                business.Date = Convert.ToString(dt.Rows[i]["Interview_Date"]);
                business.Name = Convert.ToString(dt.Rows[i]["Name"]);
                business.GroupName = Convert.ToString(dt.Rows[i]["Post"]);
              //  business.GroupDescription = Convert.ToString(dt.Rows[i]["Department"]);
                business.GroupId = Convert.ToInt32(dt.Rows[i]["ID"]);
              //  business.GroupDescription1 = Convert.ToString(dt.Rows[i]["GRADUATION"]);
              //  business.GrandComputer = Convert.ToDecimal(dt.Rows[i]["GRADPER"]);
              //  business.ColGroupName = Convert.ToString(dt.Rows[i]["POSRGRADUATION"]);
              //  business.GrandTuition = Convert.ToDecimal(dt.Rows[i]["GRADPOSTGRAD"]);
              //  business.ColGrouDescription = Convert.ToString(dt.Rows[i]["SPECIALIZATION"]);
              //  business.GrandTermII = Convert.ToDecimal(dt.Rows[i]["GRADSPEC"]);
                business.Gender = Convert.ToString(dt.Rows[i]["gender"]).ToUpper();
                business.Station = Convert.ToString(dt.Rows[i]["station"]).ToUpper();
                business._StuDob = Convert.ToString(dt.Rows[i]["DOB"]).ToUpper();
                business.CreatedDate = Convert.ToString(dt.Rows[i]["Appointmentmode"]).ToUpper();
                business.SC2 = Convert.ToString(dt.Rows[i]["StaffType"]).ToUpper();
                if (business.SC2 =="")
                {
                    business.SC2 = "-";
                }
                business.EnyStuName = Convert.ToString(dt.Rows[i]["isselected"]);
                //if (business.EnyStuName == "1")
                //{
                //    business.EnyStuName="Appointed";
                //}
                //else
                //{
                //    business.EnyStuName = "";
                //}


                business.ContactNo = Convert.ToString(dt.Rows[i]["ContactNo"]);
                business.Paper1 = Convert.ToString(dt.Rows[i]["ContactNo1"]);
                business.Paper2 = Convert.ToString(dt.Rows[i]["ContactNo2"]);

                ilist.Add(business);
            }
        }

        return ilist;
    }

    [WebMethod]
    public static string GetDepartment()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        System.Data.DataTable dt = new System.Data.DataTable();

        string qry = string.Format(@"SELECT DISTINCT Designation FROM tbldesignationmaster;");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static string GetPostList()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        System.Data.DataTable dt = new System.Data.DataTable();

        string qry = string.Format(@"SELECT distinct Department FROM tbl_departmentmaster;");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }
}