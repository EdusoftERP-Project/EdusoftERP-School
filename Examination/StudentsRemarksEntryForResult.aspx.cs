using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Web;
using System.Data;

public partial class Entry_StudentsRemarksEntryForResult : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {


        HttpCookie myCookie = Request.Cookies["myCookie"];
        if (myCookie == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
        if (!string.IsNullOrEmpty(myCookie.Values["UName"]))
        {
            string UName = myCookie.Values["UName"].ToString();
            string Ay = myCookie.Values["AC"].ToString();
            string UI = myCookie.Values["UI"].ToString();
            string Yr = myCookie.Values["Year"].ToString();
            string tr = myCookie.Values["trust"].ToString();
            string Ac = myCookie.Values["Access"].ToString();
            string sn = myCookie.Values["Sname"].ToString();
            string GI = myCookie.Values["GroupID"].ToString();
            string Name = myCookie.Values["Name"].ToString();
            string GN = myCookie.Values["GroupName"].ToString();


            HttpContext.Current.Session["UserName"] = UName;
            HttpContext.Current.Session["acadmicyear"] = Ay;
            myCookie.Values["Year"] = Yr;
            myCookie.Values["UI"] = UI;
            HttpContext.Current.Session["trust"] = tr;
            HttpContext.Current.Session["Access"] = Ac;
            HttpContext.Current.Session["Sname"] = sn;
            HttpContext.Current.Session["Name"] = Name;
            HttpContext.Current.Session["GroupID"] = GI;
            HttpContext.Current.Session["GroupName"] = GN;

        }
    }




    [WebMethod]
    public static List<BusinessEntities> datainformation(string batch, string standard, string division, string studentcode, string update, string Semester)
    {
        string querystring;
        string condition = "";
        DataTable dt = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            if (batch != "" && batch.ToLower() != "yyy" && batch != "Select")

                condition += "and a.batch_code='" + batch + "'";

            if (standard != "" && standard != "Select")

                condition += "and a.class_name= '" + standard + "'";

            if (division != "" && division != "Select")

                condition += "and a.division='" + division + "'";

            if (studentcode != "" && studentcode.ToLower() != "yyy" && studentcode != "0")

                condition += "and applicant_type='" + studentcode + "'";

            if (update == "1")
            {
                querystring = string.Format(@"select distinct a.applicant_type AS 'studentcode',a.roll_number AS 'roll_no' ,upper(Name + '  ' + Father_Name + '  ' + Surname)Name, Roman_Keyword +'/'+a.division 'Std',AdmissionForm,LeavingCertificate,
BirthCertificate,AadharCardPhoto,AddressProofPhoto
                                       from tbladmissionfeemaster a,tblclassmaster b where a.Class_name=b.Class_Name and a.Acadmic_Year=b.Acadmic_year
                                       and a.Acadmic_Year={0} and isnull(upper(applicant_type),0)!='NEW' {1} 
and a.applicant_type not in (select studentcode from tblStudentsRemarksDetailsForResult where Acadmic_Year={0} and semester='{2}' )
order by a.roll_number ", HttpContext.Current.Session["year"], condition, Semester);
            }
            else
            {
                querystring = string.Format(@"select distinct studentcode,roll_no,upper(student_name)Name, specialProgress,interestHobbies,improvement

from tblStudentsRemarksDetailsForResult where batch_code='{1}'and standard= '{2}'and division='{3}'  And acadmic_year={0}  and semester='{4}'"
                    , HttpContext.Current.Session["year"], batch, standard, division, Semester);
            }

            dt = opration.GetTable4Command(querystring);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.AC = Convert.ToString(row["roll_no"]);
                    business.StudentCode = Convert.ToString(row["studentcode"]);
                    business.Name = Convert.ToString(row["Name"]);

                    if (update == "2")
                    {
                        business.BookName = Convert.ToString(row["specialProgress"]);
                        business.CompanyExpense_Name = Convert.ToString(row["interestHobbies"]);
                        business.CompanyAddress = Convert.ToString(row["improvement"]);

                    }
                    ilist.Add(business);
                }

            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }


    [WebMethod]
    public static string insertremark(string code, string pro, string intrest, string improvement, string batchcode, string standard, string division, string Semester)
    {
        OperationClass oc = new OperationClass();
        string strResult = "";
        string insertstatement = "";
        string strResult1 = "";
        string insertstatement1 = "";
        string strResult2 = "";
        string insertstatement2 = "";
        pro = pro.ToUpper() == "SELECT" ? "" : pro;
        intrest = intrest.ToUpper() == "SELECT" ? "" : intrest;
        improvement = improvement.ToUpper() == "SELECT" ? "" : improvement;
        try {
            insertstatement1 = string.Format(@"select 
name+' '+father_name+' '+surname as 'Name' 
                from tbladmissionfeemaster where applicant_type='{1}' and  acadmic_year={0} and iscancelled=0 ", Convert.ToInt32(HttpContext.Current.Session["Year"]), code);

            strResult1 = oc.ExecuteScalar4Command(insertstatement1);

            insertstatement2 = string.Format(@"select roll_number
                from tbladmissionfeemaster where applicant_type='{1}' and  acadmic_year={0} and iscancelled=0 ", Convert.ToInt32(HttpContext.Current.Session["Year"]), code);

            strResult2 = oc.ExecuteScalar4Command(insertstatement2);


//  insertstatement = string.Format(@"
//
//if not exists(select * from tblStudentsRemarksDetailsForResult where lower(rtrim(ltrim(studentcode)))=lower(rtrim(ltrim('{2}'))) and Acadmic_Year={0}) 
//begin insert into tblStudentsRemarksDetailsForResult
//               (student_name,studentcode,Batch_code,Standard,division,specialProgress,interestHobbies,improvement,
//                Created_On,Created_By,modified_by,modified_on,Acadmic_Year)
//                values(
//                '{9}','{2}','{6}','{7}','{8}','{3}','{4}','{5}',GETDATE(),{1},null,null,{0} ) 
//                  select 10 end else begin select 33 end ",

//                  Convert.ToInt32(HttpContext.Current.Session["Year"]),
//                  HttpContext.Current.Session["UserID"], code, pro, intrest, improvement, batchcode, standard, division, strResult1);

//            strResult = oc.ExecuteScalar4Command(insertstatement);


            insertstatement = string.Format(@"

if not exists(select * from tblStudentsRemarksDetailsForResult where lower(rtrim(ltrim(studentcode)))=lower(rtrim(ltrim('{2}'))) and Acadmic_Year={0} and semester='{11}') 
begin insert into tblStudentsRemarksDetailsForResult
               (student_name,studentcode,Batch_code,Standard,division,specialProgress,interestHobbies,improvement,
                Created_On,Created_By,modified_by,modified_on,Acadmic_Year,roll_no,semester)
                values(
                '{9}','{2}','{6}','{7}','{8}','{3}','{4}','{5}',GETDATE(),{1},null,null,{0} ,'{10}','{11}') 
                   select 10 end else begin   
update tblStudentsRemarksDetailsForResult set   student_name='{9}',studentcode='{2}',Batch_code='{6}',Standard='{7}',division='{8}',specialProgress='{3}',interestHobbies='{4}', 
improvement='{5}',Created_On=GETDATE(),Created_By='{1}',modified_by=null,modified_on=null,Acadmic_Year ='{0}'  where Acadmic_Year={0} and studentcode={2} and roll_no='{10}' and semester='{11}' end  begin select -45 end   ",
  Convert.ToInt32(HttpContext.Current.Session["Year"]),
                            HttpContext.Current.Session["UserID"], code, pro, intrest, improvement, batchcode, standard, division, strResult1, strResult2, Semester);

            strResult = oc.ExecuteScalar4Command(insertstatement);

        
        }
       
        
        
        
        


        catch (Exception e)
        {}

        return strResult;
    }
    



    [WebMethod]
    public static string InsertupdateDetails(List<string> ilist)
    {
        string strResult = ""; string strupdate = ""; string strResult1 = "";
        OperationClass operationclass = new OperationClass();

        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            string insertstatement = "";
            if (ilist[2] == "1")
            {
                insertstatement = string.Format(@"if exists(select distinct applicant_type from tbladmissionfeemaster where Acadmic_Year={2} and 
            Applicant_type='{0}' and IsCancelled=0) begin update tbladmissionfeemaster set AdmissionForm='{1}' where Acadmic_Year={2} and 
            Applicant_type='{0}' and IsCancelled=0 select 100 end else begin select 50 end", ilist[0], ilist[1], Convert.ToInt32(HttpContext.Current.Session["year"]));
            }
            if (ilist[2] == "2")
            {
                insertstatement = string.Format(@"if exists(select distinct applicant_type from tbladmissionfeemaster where Acadmic_Year={2} and 
             Applicant_type='{0}' and IsCancelled=0) begin update tbladmissionfeemaster set LeavingCertificate='{1}' where Acadmic_Year={2} and 
             Applicant_type='{0}' and IsCancelled=0 select 100 end else begin select 50 end", ilist[0], ilist[1], Convert.ToInt32(HttpContext.Current.Session["year"]));
            }

            if (ilist[2] == "3")
            {
                insertstatement = string.Format(@"if exists(select distinct applicant_type from tbladmissionfeemaster where Acadmic_Year={2} and 
             Applicant_type='{0}' and IsCancelled=0) begin update tbladmissionfeemaster set BirthCertificate='{1}' where Acadmic_Year={2} and 
             Applicant_type='{0}' and IsCancelled=0 select 100 end else begin select 50 end", ilist[0], ilist[1], Convert.ToInt32(HttpContext.Current.Session["year"]));
            }

            if (ilist[2] == "4")
            {
                insertstatement = string.Format(@"if exists(select distinct applicant_type from tbladmissionfeemaster where Acadmic_Year={2} and 
             Applicant_type='{0}' and IsCancelled=0) begin update tbladmissionfeemaster set AadharCardPhoto='{1}' where Acadmic_Year={2} and 
             Applicant_type='{0}' and IsCancelled=0 select 100 end else begin select 50 end", ilist[0], ilist[1], Convert.ToInt32(HttpContext.Current.Session["year"]));
            }


            if (ilist[2] == "5")
            {
                insertstatement = string.Format(@"if exists(select distinct applicant_type from tbladmissionfeemaster where Acadmic_Year={2} and 
             Applicant_type='{0}' and IsCancelled=0) begin update tbladmissionfeemaster set AddressProofPhoto='{1}' where Acadmic_Year={2} and 
             Applicant_type='{0}' and IsCancelled=0 select 100 end else begin select 50 end", ilist[0], ilist[1], Convert.ToInt32(HttpContext.Current.Session["year"]));
            }
            strResult = operationclass.ExecuteScalar4Command(insertstatement);

        }
        catch (Exception es)
        {

        }
        return strResult;
    }



    [WebMethod]
    public static string GetGroupNames(string Category)
    {
        string strResult = "";
        //int x = 0;
        //x = Convert.ToInt32( HttpContext.Current.Session["count"]);
        OperationClass operation = new OperationClass();
        System.Data.DataTable dt = new System.Data.DataTable();

        //if (x == 0)
        //{
            string qry = string.Format(@"SELECT distinct remark FROM tblStudentsRemarksForResult where remark_type='11' and acadmic_year={0} ORDER BY remark", Convert.ToInt32(HttpContext.Current.Session["Year"]));
      
            dt = operation.GetTable4Command(qry);
            //x++;
            //HttpContext.Current.Session["count"] = x;
        //}
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static string GetGroupNames1(string Category)
    {
        string strResult = "";
        //int x = 0;
        //x = Convert.ToInt32( HttpContext.Current.Session["count"]);
        OperationClass operation = new OperationClass();
        System.Data.DataTable dt = new System.Data.DataTable();

        //if (x == 0)
        //{
        string qry = string.Format(@"SELECT distinct remark FROM tblStudentsRemarksForResult where remark_type='22' and acadmic_year={0} ORDER BY remark", Convert.ToInt32(HttpContext.Current.Session["Year"]));

        dt = operation.GetTable4Command(qry);
        //x++;
        //HttpContext.Current.Session["count"] = x;
        //}
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }


    [WebMethod]
    public static string GetGroupNames2(string Category)
    {
        string strResult = "";
        //int x = 0;
        //x = Convert.ToInt32( HttpContext.Current.Session["count"]);
        OperationClass operation = new OperationClass();
        System.Data.DataTable dt = new System.Data.DataTable();

        //if (x == 0)
        //{
        string qry = string.Format(@"SELECT distinct remark FROM tblStudentsRemarksForResult where remark_type='33' and acadmic_year={0} ORDER BY remark", Convert.ToInt32(HttpContext.Current.Session["Year"]));

        dt = operation.GetTable4Command(qry);
        //x++;
        //HttpContext.Current.Session["count"] = x;
        //}
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }
     
}