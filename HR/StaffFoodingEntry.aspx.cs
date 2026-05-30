using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web;
using System.Text;
using System.Globalization;
using System.Web.Services;
using System.Data;
using System.IO;

public partial class HR_StaffFoodingEntry : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }


    [WebMethod]
    public static List<BusinessEntities> getformfee(string startdate)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        string condition = "", orderClause = "";
        string statement = "";
        DateTime datestart;
        DateTime dateend;
        string usernamecondition = "";
        try
        {
           

            statement = string.Format(@"select  teacher_code,teacher_name from tblteachermaster
             where teacher_name='{0}' ", startdate);
            DataTable dtt = operation.GetTable4Command(statement);
            if (dtt.Rows.Count > 0)
            {
                foreach (DataRow row in dtt.Rows)
                {
                    int balance = 0;
                    BusinessEntities business = new BusinessEntities();
                    //business.Name = Convert.ToString(row["USERNAME"]);
                    //business.Date = Convert.ToString(row["DATE"]);
                    ////business.Name = Convert.ToString(row["Student Name"]);
                    //business.Station = Convert.ToString(row["logintime"]);
                    business.Total1 = Convert.ToInt32(row["teacher_code"]);
                    business.FormNumber = Convert.ToString(row["teacher_name"]);
                    ilist.Add(business);
                }
            }
            //HttpContext.Current.Session["FormFeecollectionReport"] = dtt;
            //HttpContext.Current.Session["FormFeestartdate"] = startdate;
            //HttpContext.Current.Session["FormFeeenddate"] = EndDate;

        }
        catch (Exception ex)
        {
            throw ex;
        }
        return ilist;
    }



    [WebMethod]
    public static List<BusinessEntities> GetbookFees()
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {

            DataTable dtadmission = operation.GetTable4Command(
                    string.Format(@"select breakfast,lunch,dinner from tblstafffooding"));
            if (dtadmission.Rows.Count > 0)
            {
                foreach (DataRow row in dtadmission.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Access = Convert.ToString(row["breakfast"]);
                    bussiness.AccountType = Convert.ToString(row["lunch"]);
                    bussiness.Acadmicyear = Convert.ToString(row["dinner"]);

                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception ex)
        {
            return ilist;
        }
        return ilist;
    }


     [WebMethod]
    public static string InsertupdateMarkDetails(List<string> ilist)
    {
        string strResult = "";
          string strResult1 = "";
          string strResult2 = "";
          string strResult3 = "";
        string condition = "";
        string breakfast = "";
        string dinner = "";
        string lunch = "";
        OperationClass operationclass = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
         if(ilist[3]!=null)
         {
             if (ilist[3] == "")
             {
                 strResult1 = "0";
             }

             else
             {
              
                 strResult1 = operationclass.ExecuteScalar4Command(string.Format(@"select breakfast from tblstafffooding"));
             }
         }
         if(ilist[4]!=null)
         {
             if (ilist[4] == "")
             {
                 strResult2 = "0";
             }

             else
             {

                 strResult2 = operationclass.ExecuteScalar4Command(string.Format(@"select lunch from tblstafffooding"));
             }
         }
         if(ilist[5]!=null)
         {
             if (ilist[5] == "")
             {
                 strResult3 = "0";
             }

             else
             {

                 strResult3 = operationclass.ExecuteScalar4Command(string.Format(@"select dinner from tblstafffooding"));
             }
         }

        try
        {
           
            string insertstatement = "";

            insertstatement = string.Format(@"insert into tblfoodentry values({0},'{1}',{2},{3},{4},{5},getdate(),{6},'{7}') select 100", ilist[1], ilist[2], strResult1, strResult2, strResult3, ilist[0], HttpContext.Current.Session["UserID"],ilist[6]);

            strResult = operationclass.ExecuteScalar4Command(insertstatement);

        }
        catch (Exception)
        {
            return null;
        }
        return strResult;
    }


     [WebMethod]
     public static List<string> GetUsersName(string UserId)
     {
         List<string> ilist = new List<string>();
         OperationClass operation = new OperationClass();
         try
         {
             DataTable dt = operation.GetTable4Command(string.Format(@"select teacher_code UserId, teacher_name UserName from tblteachermaster where teacher_name like ('{0}%') or teacher_code like ('{0}%') order by teacher_code", UserId));
             if (dt.Rows.Count > 0)
             {
                 foreach (DataRow dr in dt.Rows)
                 {

                     ilist.Add(Convert.ToInt32(dr["UserId"]) + "|" + Convert.ToString(dr["UserName"]));
                 }
             }
         }
         catch (Exception ex)
         {
             throw ex;
         }
         return ilist;
     }

}