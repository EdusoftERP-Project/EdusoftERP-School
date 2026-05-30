using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Web.Services;
using System.Data;
using System.Globalization;

public partial class HR_EmployeeBioID : System.Web.UI.Page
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
    public static string GetPostList()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        System.Data.DataTable dt = new System.Data.DataTable();

        string qry = string.Format(@"SELECT distinct  Post FROM tbl_HRInterviewMasternew ORDER BY Post;");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }


    [WebMethod]
    public static List<BusinessEntities> GetStaffDetailsDeatils(Int32 radioval, string post)
    {   
        string condition = "";
        OperationClass opration = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string selectstatment = "";
        try
        {
            if (radioval == 1)
            {
                if (post != "YYY")
                {

                    selectstatment = string.Format(@"select distinct Staff_ID,b.Name,BIO_ID,RegistrationDate from tbl_HRstaffnew a,tbl_HRInterviewMasternew b where
a.Staff_ID=b.Id and --b.Post='{0}'
b.department='{0}' and  isnull(iscancelled,0)!=1 and BIO_ID is null and RegistrationDate is null order by Staff_ID", post);
                }
                else
                    selectstatment = string.Format(@"select distinct Staff_ID,b.Name,BIO_ID,RegistrationDate from tbl_HRstaffnew a,tbl_HRInterviewMasternew b where
a.Staff_ID=b.Id  and BIO_ID is null and  isnull(iscancelled,0)!=1 and RegistrationDate is null order by Staff_ID");

                    DataTable dt = opration.GetTable4Command(selectstatment);
                    if (dt.Rows.Count > 0)
                    {
                        foreach (DataRow rows in dt.Rows)
                        {
                            BusinessEntities business = new BusinessEntities();
                            business.StudentCode = Convert.ToString(rows["Staff_ID"]);
                            business.Name = Convert.ToString(rows["Name"]).ToUpper();
                            business.Subject = Convert.ToString(rows["BIO_ID"]);
                            business.BirthDate = Convert.ToString(rows["RegistrationDate"]);

                            ilist.Add(business);
                        }
                    }

                }
                else
                {
                    if (post != "YYY")
                    {

                        selectstatment = string.Format(@"select distinct Staff_ID,b.Name,BIO_ID,Iris_MachineID,CONVERT(VARCHAR(10), cast(RegistrationDate as date), 101) as RegistrationDate from tbl_HRstaffnew a,tbl_HRInterviewMasternew b where
a.Staff_ID=b.Id and --b.Post='{0}'
b.department='{0}' and  isnull(iscancelled,0)!=1 and (BIO_ID is not null or RegistrationDate is not null) order by Staff_ID", post);
                    }
                    else
                        selectstatment = string.Format(@"select distinct Staff_ID,b.Name,BIO_ID,Iris_MachineID,CONVERT(VARCHAR(10), cast(RegistrationDate as date), 101) as RegistrationDate from tbl_HRstaffnew a,tbl_HRInterviewMasternew b where
a.Staff_ID=b.Id  and  isnull(iscancelled,0)!=1 and (BIO_ID is not null or RegistrationDate is not null) order by Staff_ID");
                    DataTable dt = opration.GetTable4Command(selectstatment);
                    if (dt.Rows.Count > 0)
                    {
                        foreach (DataRow rows in dt.Rows)
                        {
                            BusinessEntities business = new BusinessEntities();
                            business.StudentCode = Convert.ToString(rows["Staff_ID"]);
                            business.Name = Convert.ToString(rows["Name"]).ToUpper();
                            business.Subject = Convert.ToString(rows["BIO_ID"]);
                            business.AccountNo = Convert.ToString(rows["Iris_MachineID"]);
                            business.BirthDate = Convert.ToString(rows["RegistrationDate"]);

                            ilist.Add(business);
                        }
                    }
                }
            }
       
        catch (Exception acc)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static string updatebioid(string name, Int32 id, string text, Int32 radioval)
    {
        OperationClass opration = new OperationClass();
        string strresult = ""; string insertupdate = "";

        
        
        if (name.Equals("txtbioid"))
        {
            insertupdate = string.Format(@"if exists(select * from tbl_HRstaffnew where Staff_ID={1})
begin update tbl_HRstaffnew set BIO_ID={0} where Staff_ID={1}
select 1 end else begin select -1 end", text, id);
        }
        else if (name.Equals("txtmachineid"))
        {
            insertupdate = string.Format(@"if exists(select * from tbl_HRstaffnew where Staff_ID={1})
begin update tbl_HRstaffnew set Iris_MachineID={0} where Staff_ID={1}
select 1 end else begin select -1 end", text, id);
        }
        else
        {
            DateTime DateofBirth = DateTime.Now;
            DateTime date = new DateTime();

            if (text != "null" && text != "" && text != "dd/MM/yyyy" && text != null)
            {
                DateofBirth = DateTime.ParseExact(text, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                text = DateofBirth.ToString("MM/dd/yyyy");
            }

          //  DateofBirth = DateTime.ParseExact(text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            insertupdate = string.Format(@"if exists(select * from tbl_HRstaffnew where Staff_ID={1})
begin update tbl_HRstaffnew set RegistrationDate='{0}' where Staff_ID={1}
select 10 end else begin select -2 end", text, id);
        }
        strresult = opration.ExecuteScalar4Command(insertupdate);
        return strresult;
    }
}