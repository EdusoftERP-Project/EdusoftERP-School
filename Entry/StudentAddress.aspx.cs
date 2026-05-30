using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;
using System.Text;
using System.Data;
using System.Globalization;


public partial class Master_AadharCard : System.Web.UI.Page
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

        //if (Session["UserName"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}
    }


    [WebMethod]
    public static string GetStudentCodeFromRef(string RefNO)
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        string selectStatement = string.Format(@"If Exists(Select * from tblstudentmaster where Ref_No={0})
begin Select Student_Code from tblstudentmaster where Ref_No={0} end else begin select -10 end", RefNO);

        strResult = operation.ExecuteScalar4Command(selectStatement);

        return strResult;
    }
 [WebMethod]
 public static List<BusinessEntities> getstudent(string batch, string standard, string division, string studentcode)
{
    OperationClass operation =new OperationClass();
    string insertstatement=" ";
       
    List<BusinessEntities>ilist = new List<BusinessEntities>();
    string condition="";
    try
    {
        if (batch != "Select" && batch != "" && batch != "YYY")
        {
            condition += "and b.batch_code='" + batch + "'";
        }
        if (standard != "Select" && standard != "")
        {
            condition += "and b.Class_name='" + standard + "'";
        }
        if (division != "Select" && division != "")
        {
            condition += "and b.division='" + division + "'";
        }
        if(studentcode !="Select" && studentcode !="YYY")
        {
            condition += "and a.student_Code ='" + studentcode +"'";
        }
        if (division != "")
        {
            insertstatement = string.Format(@"select student_Code, (a.name + ' ' + a.SurName)name, (b.Class_name + '/' + Division)Standard,
b.Roll_Number,a.Gr_Number,isnull(a.AadharCard,'') AadharCard,isnull(a.Per_Address,'') Per_Address
from tblstudentmaster a,tbladmissionfeemaster b where  b.Acadmic_Year={0} {1}
 and convert(varchar,a.Student_Code)=b.Applicant_type and b.iscancelled=0  order by b.roll_number", HttpContext.Current.Session["year"], condition);
        }



        else
        {
            //                insertstatement = string.Format(@"select student_Code, (a.name + ' ' + a.Father_Name + ' ' + a.SurName)name, (b.Class_name + '/' + Division)Standard,b.Roll_Number,a.Gr_Number,AadharCard
            //from tblstudentmaster a,tbladmissionfeemaster b where b.Acadmic_Year={0} {1} and  convert(varchar,a.Student_Code)=b.Applicant_type  and (AadharCard !='null' and AadharCard!='') order by b.roll_number", HttpContext.Current.Session["year"], condition);
            //            }

          


//            insertstatement = string.Format(@"select student_Code, (a.name + ' ' + a.Father_Name + ' ' + a.SurName)name, (b.Class_name + '/' + Division)Standard,
//b.Roll_Number,a.Gr_Number,isnull(a.AadharCard,'') AadharCard,isnull(a.Per_Address,'') Per_Address
//from tblstudentmaster a,tbladmissionfeemaster b where  b.Acadmic_Year={0}{1}
// and convert(varchar,a.Student_Code)=b.Applicant_type and 
//   (Per_Address !='') order by b.roll_number", HttpContext.Current.Session["year"], condition);
        }

         DataTable datamission= operation.GetTable4Command(insertstatement);
        if(datamission.Rows.Count >0)
        {
        
         
          foreach (DataRow dt in datamission.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.Name = Convert.ToString(dt["name"]);
                    business.StudentCode = Convert.ToString(dt["student_Code"]);
                    business.Status = Convert.ToString(dt["Standard"]);
                    business.RollNumber = Convert.ToInt32(dt["Roll_Number"]);
                    business.studPerAddress = Convert.ToString(dt["Per_Address"]);
                  //  business.GRNumber = Convert.ToString(dt["Gr_Number"]);

            // business.Date= ((Convert.ToString(dt["AadharCard"])) == "NULL"? "": (Convert.ToString(dt["AadharCard"])));
                    business.Date = ((Convert.ToString(dt["Per_Address"])) == "NULL" ? "" : (Convert.ToString(dt["Per_Address"])));


            ilist.Add(business);
        }
        }
    }  
     

                


                
            catch(Exception ex)
              {

                  
                }
    return ilist;
}

     [WebMethod]
    public static string InsertupdateMarkDetails(List<string> ilist)
    {

        string strResult = "";
        string date = Convert.ToString(ilist[3]);
        DateTime datestart = new DateTime();

        OperationClass operationclass = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();

        try
        {
            if (date == " ")
            {
                date = "NULL";
            }
            else
            {
                date = Convert.ToString(ilist[3]);
                //    datestart = DateTime.ParseExact(date, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                //    date = datestart.ToString("MM/dd/yyyy");
                //    //dtt = DateTime.ParseExact(ilist[3],"dd/MM/yyyy",DateTimeFormatInfo.InvariantInfo,DateTimeStyles.None);
                //    //date = dtt.ToString("MM/dd/yyyy");
            }

            string updaterecords = string.Format(@"begin update tblstudentmaster set Per_Address='{0}' where student_Code={1}   select 1 end", date, ilist[5], HttpContext.Current.Session["Year"]);
            strResult = operationclass.ExecuteScalar4Command(updaterecords);
        }
        catch (Exception)
        {
        }
        return strResult;
    }





       
}