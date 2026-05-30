using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;


public partial class StudentDetails_FatherDetails : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        HttpCookie myCookieOA = Request.Cookies["myCookieOA"];
        if (myCookieOA == null)
        {
            Response.Redirect("~/login.aspx", false);
        }
        else
        {
            string StudentnameOA = myCookieOA["StudentnameOA"].ToString();
            string StudentIDOA = myCookieOA["StudentIDOA"].ToString();
            string mobilenumberOA = myCookieOA["mobilenumberOA"].ToString();



            //Yes userId is found. Mission accomplished.
            HttpContext.Current.Session["Studentname"] = StudentnameOA;
            HttpContext.Current.Session["StudentID"] = StudentIDOA;
            HttpContext.Current.Session["mobilenumber"] = mobilenumberOA;

        }
    }


    [WebMethod]
    public static string InsertFather(List<string> ilist)
    {
        HttpCookie myCookieOA1 = HttpContext.Current.Request.Cookies["myCookieOA"];
        string strREsult = "";
        OperationClass operation = new OperationClass();
        string strQuery = string.Format(@"if not exists (Select * from tbl_FatherDetails where StudentUserID='{0}') begin insert into tbl_FatherDetails
(StudentUserID,Name,LastName,Decesed,Relation,Married,Age,Qualification,Isntitute,City,School,Year,Occupation,OfficeAddress,Employer,Income,Dependent,Mobile,Email,AadharCard,
AadharCardNo,AddressProof,AddressPath,Created_On,fatherphoto) values ('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}','{16}','{17}','{18}', 
'{19}','{20}','{21}','{22}',getDate() ,'{23}') select 100 end else begin select -100 end ",
myCookieOA1["StudentIDOA"], ilist[3].ToUpper(), ilist[4].ToUpper(), ilist[0], ilist[1], ilist[2], ilist[5], ilist[6], ilist[7], ilist[8], ilist[9], ilist[10], 
ilist[11], ilist[12],
ilist[13],ilist[14],ilist[15],ilist[16],ilist[17],ilist[18],ilist[19],ilist[20],ilist[21],ilist[22]);

        strREsult = operation.ExecuteScalar4Command(strQuery);

        if (strREsult == "100"){
            operation.ExecuteScalar4Command(string.Format(@"Update tblStudentuser set ProfileStatus=3 where UserId='{0}' ", myCookieOA1["StudentIDOA"]));
        }

        return strREsult;
    }





}