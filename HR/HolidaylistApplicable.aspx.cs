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
using System.Text;
using System.IO;

public partial class HR_HolidaylistApplicable : System.Web.UI.Page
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
    public static string DisplayHRInformation()
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select Name, isnull(convert(varchar,Date,103),'')Date from tblholidayhr order by CONVERT(DateTime, Date,101) asc");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;

    }

      [WebMethod]
      public static string GetGroupNames2(string Category)
      {
          string strResult = "";
          
          OperationClass operation = new OperationClass();
          System.Data.DataTable dt = new System.Data.DataTable();

          string qry = string.Format(@"SELECT applicable FROM tblholidayapplicable");

          dt = operation.GetTable4Command(qry);
          
          strResult = operation.ConvertDataTableTojSonString(dt);

          return strResult;
      }

      [WebMethod]
      public static string insertremark(string code, string pro, string Date, string Name, string Radioval)
      {
          OperationClass oc = new OperationClass();
          string strResult = "";
          string insertstatement = "";
          string strResult1 = "";
          string insertstatement1 = "";
          string strResult2 = "";
          string insertstatement2 = "";
          OperationClass operation = new OperationClass();

          strResult1 = operation.ExecuteScalar4Command(string.Format(@"select name from tbl_HRStaffnew where staff_id='{0}'", code));

          strResult2 = operation.ExecuteScalar4Command(string.Format(@"select designation from tbl_HRStaffnew where staff_id='{0}'", code));

          try
          {
              if (Radioval == "1")
              {
                  insertstatement = string.Format(@"
if not exists(select * from tblholidayApplicableHR where staffid='{2}' and HolidayDate='{4}') 
begin insert into tblholidayApplicableHR
               (HolidayDate,Holidayname,Staffid,Applicable,
                Created_On,Created_By,Staffname,Degisnation)
                values(
                '{4}','{5}','{2}','{3}',GETDATE(),{1},'{6}','{7}') 
                   select 10 end else begin select -45 end",
        Convert.ToInt32(HttpContext.Current.Session["Year"]),
                                  HttpContext.Current.Session["UserID"], code, pro, Date, Name, strResult1, strResult2);

                  strResult = oc.ExecuteScalar4Command(insertstatement);

              }

              else 
              {
                  insertstatement = string.Format(@"
if exists(select * from tblholidayApplicableHR where staffid='{2}' and HolidayDate='{4}') 
begin update tblholidayApplicableHR set applicable='{3}' where staffid='{2}' and HolidayDate='{4}' select 10 end else begin select -45 end",
            Convert.ToInt32(HttpContext.Current.Session["Year"]),
                                      HttpContext.Current.Session["UserID"], code, pro, Date, Name, strResult1, strResult2);

                  strResult = oc.ExecuteScalar4Command(insertstatement);
              }
          }

          catch (Exception e)
          {
          }

          return strResult;
      }
    

      [WebMethod]
      public static string EditHR2(string Id)
      {
          DateTime date = new DateTime();

          string strResult = string.Empty;
          DataTable dt = new DataTable();
          string qry = string.Empty;
          OperationClass operation = new OperationClass();

          string holidayname = operation.ExecuteScalar4Command(string.Format(@"select Name from tblholidayhr where Date='{0}'", Id));

          date = DateTime.ParseExact(Id, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
          Id = date.ToString("MM/dd/yyyy");

          qry = string.Format(@"select Name,isnull(convert(varchar,Date,103),'')Date from tblholidayhr where Date='{0}'", Id, holidayname);
          dt = operation.GetTable4Command(qry);
          strResult = operation.ConvertDataTableTojSonString(dt);

          return strResult;
      }

      [WebMethod]
      public static IList<BusinessEntities> getStaffData(string Date, string Radioval)
      {
          List<BusinessEntities> ilist = new List<BusinessEntities>();
          OperationClass operation = new OperationClass();
          string condition = "";
          string selectStatement = "";

          
              selectStatement = string.Format(@"select holidaydate,count(*) 'sanket' from tblholidayapplicablehr where 
HolidayDate='{0}' group by holidaydate having count(*) >0", Date);

              //selectStatement = string.Format(@"Select Staff_ID,Name,Designation from tbl_HRStaffnew");

              DataTable dt = operation.GetTable4Command(selectStatement);

              if (dt.Rows.Count == 0)
              {
                  string selectstatement1 = string.Format(@"select Staff_ID,Name,Designation from tbl_HRStaffnew where appointmentOut>getDate() and acadmic_year='{0}'", Convert.ToInt32(HttpContext.Current.Session["Year"]));

                  DataTable dt1 = operation.GetTable4Command(selectstatement1);

                  HttpContext.Current.Session["dt1"] = dt1;

                  if (dt1.Rows.Count > 0)
                  {
                      for (int i = 0; i < dt1.Rows.Count; i++)
                      {
                          BusinessEntities business = new BusinessEntities();
                          business.Applicant = Convert.ToString(dt1.Rows[i]["Staff_ID"]);
                          business.Name = Convert.ToString(dt1.Rows[i]["Name"]);
                          business.GroupDescription = Convert.ToString(dt1.Rows[i]["Designation"]);

                          ilist.Add(business);
                      }
                  }

              }

              else
              {
                  string selectstatement2 = string.Format(@"select distinct a.staff_id,a.Name,a.Designation from tbl_HRStaffnew a, tblholidayapplicablehr b where appointmentOut>getDate() and a.staff_id not in (select staffid from tblholidayapplicablehr) and holidaydate='{0}' and acadmic_year='{1}'", Date, Convert.ToInt32(HttpContext.Current.Session["Year"]));

                  DataTable dt2 = operation.GetTable4Command(selectstatement2);

                  HttpContext.Current.Session["dt2"] = dt2;

                  if (dt2.Rows.Count > 0)
                  {
                      for (int i = 0; i < dt2.Rows.Count; i++)
                      {
                          BusinessEntities business = new BusinessEntities();
                          business.Applicant = Convert.ToString(dt2.Rows[i]["Staff_ID"]);
                          business.Name = Convert.ToString(dt2.Rows[i]["Name"]);
                          business.GroupDescription = Convert.ToString(dt2.Rows[i]["Designation"]);

                          ilist.Add(business);
                      }
                  }
              }

          return ilist;
      }

      [WebMethod]
      public static IList<BusinessEntities> getexistingholiday(string Date, string Radioval)
      {
          List<BusinessEntities> ilist = new List<BusinessEntities>();
          OperationClass operation = new OperationClass();
          string condition = "";
          string selectStatement = "";

          selectStatement = string.Format(@"select holidaydate,holidayname, staffid, Applicable,Staffname,Degisnation from tblholidayapplicablehr where 
HolidayDate='{0}'", Date);

              //selectStatement = string.Format(@"Select Staff_ID,Name,Designation from tbl_HRStaffnew");

              DataTable dt = operation.GetTable4Command(selectStatement);

             

                  if (dt.Rows.Count > 0)
                  {
                      for (int i = 0; i < dt.Rows.Count; i++)
                      {
                          BusinessEntities business = new BusinessEntities();
                          business.Applicant = Convert.ToString(dt.Rows[i]["StaffID"]);
                          business.Name = Convert.ToString(dt.Rows[i]["Staffname"]);
                          business.GroupDescription = Convert.ToString(dt.Rows[i]["Degisnation"]);

                          ilist.Add(business);
                      }
                  }
              



          return ilist;
      }


      [WebMethod]
      public static string SaveRecord(string Date, string Name, string chk, string Radioval)
      {

          string a = "machayenge";


          DataTable dttt = new DataTable();
          dttt = (DataTable)HttpContext.Current.Session["dt"];

          string insert = "";
          OperationClass operation = new OperationClass();

          List<BusinessEntities> ilist = new List<BusinessEntities>();


          DataTable dt = new DataTable();
          DataTable dtadmissions = new DataTable();
          OperationClass op = new OperationClass();

          try
          {
              if (Radioval == "1")
              {

                  for (int i = 0; i <= dttt.Rows.Count; i++)
                  {
                      dtadmissions = operation.GetTable4Command(insert = string.Format(@"if not exists (Select * from tblholidayapplicablehr where HolidayDate='{0}' and staffid='{2}')begin 
insert into tblholidayapplicablehr (HolidayDate,Holidayname,Staffid,Staffname,Degisnation,Applicable ,created_on,created_by)
values('{0}','{1}','{2}','{3}','{4}','{5}',Getdate(),'{6}' ) select 100 end else begin select -100 end", Date, Name, dttt.Rows[i]["Staff_id"].ToString(), dttt.Rows[i]["Name"].ToString(),
          dttt.Rows[i]["Designation"].ToString(), chk, HttpContext.Current.Session["UserID"]));

                  }
              }

              string strResult = operation.ExecuteScalar4Command(insert);

          }

          catch (Exception ex)
          {
              return null;
          }
          return a;
      }

      [WebMethod]
      public static List<BusinessEntities> InsertUpdate(string Radioval)
      {
          string insert = "";
          OperationClass operation = new OperationClass();

          List<BusinessEntities> ilist = new List<BusinessEntities>();
          DataTable dt = new DataTable();
          DataTable dtadmission = new DataTable();
          OperationClass op = new OperationClass();
          try
          {
              if (Radioval == "1")
              {
                  dtadmission = operation.GetTable4Command(insert = string.Format(@" select staff_id,NAme,Designation from tbl_HRStaffnew"));
              }


              if (dtadmission.Rows.Count > 0)
              {
                  HttpContext.Current.Session["dt"] = dtadmission;
                  foreach (DataRow row in dtadmission.Rows)
                  {
                      BusinessEntities bussiness = new BusinessEntities();
                      bussiness.ID = Convert.ToInt32(row["staff_id"]);
                      bussiness.Name = Convert.ToString(row["NAme"]).ToString().ToUpper();
                      bussiness.Classname = Convert.ToString(row["Designation"]).ToString().ToUpper();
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

   
}