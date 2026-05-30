using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Web.Services;
using System.Collections.Generic;
using System.Globalization;

public partial class Entry_StudentTransferEntry : System.Web.UI.Page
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
    }

    [WebMethod]
    public static string GetStudentCodeFromRef(string RefNO)
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        string selectStatement = string.Format(@"If Exists(Select * from tblstudentmaster where Ref_No='{0}')
begin Select Student_Code from tblstudentmaster where Ref_No='{0}' end else begin select -10 end", RefNO);

        strResult = operation.ExecuteScalar4Command(selectStatement);

        return strResult;
    }

    [WebMethod]
    public static List<BusinessEntities> GetdetailsOnStudentEnter(string Applicant, Int32 Radio)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "", sqlTution = "";
            if (Applicant.Trim() != "")
            {
                if (Applicant.ToLower() != "new")
                {
                    condition = condition + " and a.applicant_type ='" + Applicant.ToLower().Trim() + "'";
                }

                if (Convert.ToInt32(Radio) == 1)
                    sqlTution = string.Format(@"select distinct a.applicant_type ,upper(a.Name) Name ,upper(a.Father_Name) Father_Name, 
upper(a.Surname) Surname,upper(a.GR_Number) GR_Number,a.Class_Name,a.batch_code,a.division,a.Roll_Number
from tbladmissionfeemaster a,tblbatchmaster b,tblstudentmaster d
where convert(varchar,a.applicant_type)=convert(varchar,d.student_code)  and a.class_name=b.batch_for  
and a.acadmic_year=b.acadmic_year  and a.acadmic_year={1}  and isnull(iscancelled,0)=0 and
receipt_no not in(select distinct receipt_no from tblstudenttransferdetails where acadmic_year={1}) {0}",
                          condition, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                else
                    sqlTution = string.Format(@"select distinct a.applicant_type ,upper(a.Name) Name ,upper(a.Father_Name) Father_Name, 
upper(a.Surname) Surname,upper(a.GR_Number) GR_Number,a.Class_Name,a.batch_code,a.division,c.division 'Adivision',a.Roll_Number
from tblstudenttransferdetails a,tblbatchmaster b,tblstudentmaster d,tbladmissionfeemaster c
where convert(varchar,a.applicant_type)=convert(varchar,d.student_code)  and a.class_name=b.batch_for  
and a.acadmic_year=b.acadmic_year  and a.acadmic_year={1}  and a.acadmic_year=c.acadmic_year  and
a.receipt_no = c.receipt_no {0}",
                          condition, Convert.ToInt32(HttpContext.Current.Session["Year"]));

                DataTable dtadmission = operation.GetTable4Command(sqlTution);
                if (dtadmission.Rows.Count > 0)
                {
                    foreach (DataRow row in dtadmission.Rows)
                    {
                        BusinessEntities bussiness = new BusinessEntities();
                        bussiness.StudentCode = Convert.ToString(row["applicant_type"]).ToLower();
                        bussiness.Name = Convert.ToString(row["Name"]);
                        bussiness.FatherName = Convert.ToString(row["Father_name"]);
                        bussiness.SurName = Convert.ToString(row["surname"]);
                        bussiness.GRNumber = Convert.ToString(row["GR_Number"]);
                        bussiness.strClass = Convert.ToString(row["class_Name"]);
                        if (Convert.ToInt32(Radio) == 2)
                            bussiness.strClass1 = Convert.ToString(row["Adivision"]);
                        bussiness.BatchCode = Convert.ToString(row["batch_code"]);
                        bussiness.Division = Convert.ToString(row["division"]);
                        bussiness.RollNumber = Convert.ToInt32(row["Roll_Number"]);

                        ilist.Add(bussiness);
                    }
                }
            }
        }
        catch (Exception)
        {
            return null;
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> GetStudentCode(string surname)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"SELECT distinct  applicant_type,surname+' '+name+' '+father_name as 'Name',class_name,division 
FROM tblStudentRegisterforDance a,tblstudentmaster b where a.applicant_type=b.student_code and (ltrim(rtrim(surname)) like '{0}%' 
or ltrim(rtrim(applicant_type)) like '{0}%') and  a.acadmic_year={1}", surname, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["applicant_type"]) + " | " + Convert.ToString(rows["Name"]) + " | " + Convert.ToString(rows["class_name"]) + " | " + Convert.ToString(rows["division"]));

            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static string InsertupdateAdmissionForm(List<string> ilist)
    {
        string strResult = "Error";
        OperationClass operationclass = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            DateTime date = new DateTime();
            if (ilist[8] != "null" && ilist[8] != "" && ilist[8] != "dd/MM/yyyy" && ilist[8] != null)
            {
                date = DateTime.ParseExact(ilist[8], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[8] = date.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[8] = null;
            }
            if (ilist[7] == "1")
            {
                string result_sql = string.Format(@"insert into tblstudenttransferdetails
Select Receipt_No, Acadmic_Year, Applicant_type, Surname, Name, Father_Name, Batch_Code, class_name, division, GR_Number, 
Roll_Number, Created_On, Created_By,null,null from tbladmissionfeemaster where Applicant_type = '{0}' and acadmic_year={1} 
select {0}", ilist[0] == "" ? "0" : ilist[0] == "null" ? "0" : ilist[0], System.Convert.ToInt32(HttpContext.Current.Session["Year"]));

                strResult = operationclass.ExecuteScalar4Command(result_sql);

                string ss_sql = string.Format(@"update tbladmissionfeemaster set division='{0}',Modified_By={1} ,
                    Modified_On=getdate() where Applicant_type = '{3}' and acadmic_year={2} select {3}",
                    ilist[6].ToUpper(), Convert.ToInt32(HttpContext.Current.Session["UserID"]),
                    System.Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0]);

                strResult = operationclass.ExecuteScalar4Command(ss_sql);


                if (strResult == ilist[0])
                {
                    operationclass.ExecuteScalar4Command(string.Format(@"update tblfeemaster set Division='{2}' where Applicant_No='{1}' and Acadmic_Year={0}", System.Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0], ilist[6].ToUpper()));
                    operationclass.ExecuteScalar4Command(string.Format(@"update tblStudentRegisterforBus set Division='{2}' where applicant_type='{1}' and Acadmic_year={0}", System.Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0], ilist[6].ToUpper()));
                    operationclass.ExecuteScalar4Command(string.Format(@"update tblStudentRegisterforDance set Division='{2}' where applicant_type='{1}' and Acadmic_year={0}", System.Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0], ilist[6].ToUpper()));
                    operationclass.ExecuteScalar4Command(string.Format(@"update tblstudentMarksDetails set Division='{2}' where StudentCode='{1}' and Acadmic_year={0}", System.Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0], ilist[6].ToUpper()));
                }


                if (strResult != "null" && strResult != "")
                {
                    if (ilist[6] != ilist[10])
                    {
                        operationclass.ExecuteScalar4Command(string.Format(@"update tblclassmaster set 
MaxStudentPerClas=(isnull(MaxStudentPerClas,0)-1) where batchcode='{0}' and class_name='{1}' and division='{2}' and Acadmic_Year={3} ",
     ilist[1], ilist[2], ilist[6], Convert.ToInt32(HttpContext.Current.Session["Year"])));

                        operationclass.ExecuteScalar4Command(string.Format(@"update tblclassmaster set 
MaxStudentPerClas=(isnull(MaxStudentPerClas,0)+1) where batchcode='{0}' and class_name='{1}' and division='{2}' and Acadmic_Year={3} ",
      ilist[1], ilist[2], ilist[10], Convert.ToInt32(HttpContext.Current.Session["Year"])));

                    }
                }
            }
            else
            {
                string update = string.Format(@"update tblstudenttransferdetails set division=d.division
							  from tblstudenttransferdetails  as a join tbladmissionfeemaster as d
							  on convert(varchar,a.applicant_type)=convert(varchar,d.applicant_type)
							  where a.acadmic_year=d.acadmic_year and d.receipt_no='{0}' and d.acadmic_year={1}
					select {1}", ilist[9], System.Convert.ToInt32(HttpContext.Current.Session["Year"]));

                strResult = operationclass.ExecuteScalar4Command(update);

                string update1 = string.Format(@"update tbladmissionfeemaster set division='{0}',Modified_By={1} ,
                    Modified_On=getdate() where applicant_type='{4}' and acadmic_year={2} select {3}  ",
                                 ilist[6].ToUpper(), Convert.ToInt32(HttpContext.Current.Session["UserID"]),
                     System.Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[9], ilist[0]);

                strResult = operationclass.ExecuteScalar4Command(update1);

                if (strResult != "null" && strResult != "")
                {
                    operationclass.ExecuteScalar4Command(string.Format(@"update tblclassmaster set 
MaxStudentPerClas=(isnull(MaxStudentPerClas,0)-1) where batchcode='{0}' and class_name='{1}' and division='{2}' and Acadmic_Year={3} ",
 ilist[1], ilist[2], ilist[6], Convert.ToInt32(HttpContext.Current.Session["Year"])));

                    operationclass.ExecuteScalar4Command(string.Format(@"update tblclassmaster set 
MaxStudentPerClas=(isnull(MaxStudentPerClas,0)+1) where batchcode='{0}' and class_name='{1}' and division='{2}' and Acadmic_Year={3} ",
  ilist[1], ilist[2], ilist[10], Convert.ToInt32(HttpContext.Current.Session["Year"])));
                }
            }

        }
        catch (Exception ex)
        {
            return ex.Message;
        }
        return strResult;
    }

}
