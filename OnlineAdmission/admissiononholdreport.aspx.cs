using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Web.Services;
using System.Text;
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
using System.Collections.Generic;
using System.Web.Services;
using System.Globalization;
using System.Text;
using System.IO;

public partial class OnlineAdmission_admissiononholdreport : System.Web.UI.Page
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
        if (Session["UserName"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }

        if (Request.QueryString["Name"] == "AdmissionForm")
        {
            string Type = Request.QueryString["Type"];
            string Category = Request.QueryString["Category"];
            string Class = Request.QueryString["Class"];
            ExcelFileForOnline(Type, Category, Class);
        }
    }

    [WebMethod]
    public static List<BusinessEntities> GetStudents(string Type, string startdate, string enddate, string Class, string Gender, string Religion, string Category, string Area)
    {
        string strResult = "", strQuery = "", condition = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();

        DateTime datestart = new DateTime();
        DateTime dateend = new DateTime();

        HttpContext.Current.Session["sessstartdate"] = startdate;
        HttpContext.Current.Session["sessenddate"] = enddate;

        if (startdate != "" && enddate == "")
        {
            datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            startdate = datestart.ToString("MM/dd/yyyy");
            condition = condition + " and  DATEDIFF(d,convert(varchar,a.CreatedOn,101),'" + startdate + "')=0";
        }
        if (startdate != "" && enddate != "")
        {
            datestart = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            startdate = datestart.ToString("MM/dd/yyyy");

            dateend = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            enddate = dateend.ToString("MM/dd/yyyy");

            condition = condition + " and  DATEDIFF(d,convert(varchar,a.CreatedOn,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,a.CreatedOn,101), ' " + enddate + "')>=0";
        }

        if (Class.ToUpper() != "YYY")
        {
            condition = condition + " and  Class='" + Class + "'";
        }
        if (Gender.ToUpper() != "YYY")
        {
            condition = condition + " and  Gender='" + Gender + "'";
        }
        if (Religion.ToUpper() != "YYY")
        {
            condition = condition + " and  Religion='" + Religion + "'";
        }
        if (Category.ToUpper() != "YYY")
        {
            condition = condition + " and  Category='" + Category + "'";
        }

        if (Area.ToUpper() != "")
        {
            condition = condition + " and  CurArea like ('%" + Area + "%')";
        }



        //        strQuery = string.Format(@"Select a.StudentUserID,a.LastName+' '+FirstName+' '+FatherName Name,c.Email,Category,c.Mobile from tbl_ApplicantDetails a,tblStudentUser b,tbl_FatherDetails c 
        //where b.UserID=a.StudentUserID and b.UserID=c.StudentUserID and ProfileStatus=5 and Class='{0}' and Admission='{1}' {2} ", Class, Type, condition);

        strQuery = string.Format(@" select convert(varchar, a.CreatedOn, 103) CreatedOn, a.StudentUserID
,case  when a.Class='1' then 'I'
when a.Class='2' then 'II'
when a.Class='3' then 'III'
when a.Class='4' then 'IV'
when a.Class='5' then 'V'
when a.Class='6' then 'VI'
when a.Class='7' then 'VII'
when a.Class='8' then 'VIII'
when a.Class='9' then 'IX'
when a.Class='10' then 'X'
when a.Class='11' then 'XI- SCIENCE'
when a.Class='12' then 'XII- SCIENCE'
when a.Class='13' then 'PG'
when a.Class='14' then 'NURSERY'
when a.Class='15' then 'JR.KG'
when a.Class='16' then 'SR.KG'
when a.Class='17' then 'XI- COMMERCE'
when a.Class='18' then 'XII-COMMERCE'
end  as class
,
a.FirstName,a.LastName,a.Gender,convert(varchar, a.DOB, 103) DOB,
a.fatherName fatherName,a.Religion,a.Category,a.CurArea, telino,startingamount as 'Amount Receive'
from tbl_ApplicantDetails a,tblStudentUser b--,tbl_FatherDetails c 
where b.UserID=a.StudentUserID --and b.UserID=c.StudentUserID
and ProfileStatus=4 and isinterviewd=0 {0} order by userid", condition);

        DataTable dt = operation.GetTable4Command(strQuery);

        HttpContext.Current.Session["dtp"] = dt;
        decimal totalp = 0;
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow rr in dt.Rows)
            {
                BusinessEntities bs = new BusinessEntities();
                bs.Date = Convert.ToString(rr["CreatedOn"]);
                bs.ID = Convert.ToInt32(rr["StudentUserID"]);
                bs.ClassFor = Convert.ToString(rr["Class"]);
                bs.Name = Convert.ToString(rr["FirstName"]);
                bs.SurName = Convert.ToString(rr["LastName"]);

                bs.Gender = Convert.ToString(rr["Gender"]);
                bs.StuDob = Convert.ToString(rr["DOB"]);
                bs.FatherName = Convert.ToString(rr["fatherName"]);
                //bs.MotherName = Convert.ToString(rr["mothername"]);

                bs.MotherMail = Convert.ToString(rr["Religion"]);
                bs.Category = Convert.ToString(rr["Category"]);
                bs.Address = Convert.ToString(rr["CurArea"]);
                //bs.FatherMail = Convert.ToString(rr["stream"]);
                //bs.SelfMail = Convert.ToString(rr["newcoursename"]);
                bs.K = Convert.ToString(rr["telino"]);
                bs.Amount = Convert.ToDecimal(Convert.ToString(rr["Amount Receive"]) == "" ? 0 : rr["Amount Receive"]);

                totalp += Convert.ToDecimal(Convert.ToString(rr["Amount Receive"]) == "" ? 0 : rr["Amount Receive"]);

                bs.BankName = Convert.ToString(totalp);

                ilist.Add(bs);
            }
        }

        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetStudents1(string Type, string Class, string Gender, string Religion, string Category, string Area)
    {
        string strResult = "", strQuery = "", condition = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();

        DateTime datestart = new DateTime();
        DateTime dateend = new DateTime();

        if (Class.ToUpper() != "YYY")
        {
            condition = condition + " and  Class='" + Class + "'";
        }
        if (Gender.ToUpper() != "YYY")
        {
            condition = condition + " and  Gender='" + Gender + "'";
        }
        if (Religion.ToUpper() != "YYY")
        {
            condition = condition + " and  Religion='" + Religion + "'";
        }
        if (Category.ToUpper() != "YYY")
        {
            condition = condition + " and  Category='" + Category + "'";
        }

        if (Area.ToUpper() != "")
        {
            condition = condition + " and  CurArea like ('%" + Area + "%')";
        }

        strQuery = string.Format(@" select convert(varchar, a.CreatedOn, 103) CreatedOn, a.StudentUserID,
case  when a.Class='1' then 'I'
when a.Class='2' then 'II'
when a.Class='3' then 'III'
when a.Class='4' then 'IV'
when a.Class='5' then 'V'
when a.Class='6' then 'VI'
when a.Class='7' then 'VII'
when a.Class='8' then 'VIII'
when a.Class='9' then 'IX'
when a.Class='10' then 'X'
when a.Class='11' then 'XI- SCIENCE'
when a.Class='12' then 'XII- SCIENCE'
when a.Class='13' then 'PG'
when a.Class='14' then 'NURSERY'
when a.Class='15' then 'JR.KG'
when a.Class='16' then 'SR.KG'
when a.Class='17' then 'XI- COMMERCE'
when a.Class='18' then 'XII-COMMERCE'
end  as class,
a.FirstName,a.LastName,a.Gender,convert(varchar, a.DOB, 103) DOB,
a.fatherName fatherName,a.Religion,a.Category,a.CurArea, telino,startingamount as 'Amount Receive'
from tbl_ApplicantDetails a,tblStudentUser b--,tbl_FatherDetails c 
where b.UserID=a.StudentUserID --and b.UserID=c.StudentUserID
and ProfileStatus=4 and isinterviewd=0 {0} order by userid", condition);

        DataTable dt = operation.GetTable4Command(strQuery);

        HttpContext.Current.Session["dtp"] = dt;
        decimal totalp = 0;
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow rr in dt.Rows)
            {
                BusinessEntities bs = new BusinessEntities();
                bs.Date = Convert.ToString(rr["CreatedOn"]);
                bs.ID = Convert.ToInt32(rr["StudentUserID"]);
                bs.ClassFor = Convert.ToString(rr["Class"]);
                bs.Name = Convert.ToString(rr["FirstName"]);
                bs.SurName = Convert.ToString(rr["LastName"]);

                bs.Gender = Convert.ToString(rr["Gender"]);
                bs.StuDob = Convert.ToString(rr["DOB"]);
                bs.FatherName = Convert.ToString(rr["fatherName"]);
                //bs.MotherName = Convert.ToString(rr["mothername"]);

                bs.MotherMail = Convert.ToString(rr["Religion"]);
                bs.Category = Convert.ToString(rr["Category"]);
                bs.Address = Convert.ToString(rr["CurArea"]);
                //bs.FatherMail = Convert.ToString(rr["stream"]);
                //bs.SelfMail = Convert.ToString(rr["newcoursename"]);
                bs.K = Convert.ToString(rr["telino"]);
                bs.Amount = Convert.ToDecimal(Convert.ToString(rr["Amount Receive"]) == "" ? 0 : rr["Amount Receive"]);

                totalp += Convert.ToDecimal(Convert.ToString(rr["Amount Receive"]) == "" ? 0 : rr["Amount Receive"]);

                bs.BankName = Convert.ToString(totalp);

                ilist.Add(bs);
            }
        }

        return ilist;
    }

    private void ExcelFileForOnline(string Type, string Category, string Class)
    {
        try
        {
            OperationClass operation = new OperationClass();
            string condition = "";
            if (Category.ToUpper() != "YYY")
                condition += " and Category='" + Category + "' ";

            //            string Query = string.Format(@"Select 'OA'+cast(a.USerID as varchar)'Application No',
            //b.FirstName 'First Name',b.FatherName 'Father Name',b.LastName 'Last Name',Gender,Category,case When Nationality='1' then 'Indian' else 'Other' end Nationality,
            //Convert(varchar,DOB,103)'Birth Date',case When ISSpecial='1' then 'YES' else 'NO' end Special,
            //Upper(PerFlat+' '+PerStreet+' '+PerLocality+' '+PerArea+' '+PerCity+' '+cast(PerCode as varchar)+' '+PerState)'Permanent Address',
            //Upper(CurFlat+' '+CurStreet+' '+CurLocality+' '+CurArea+' '+CurCity+' '+cast(CurCode as varchar)+' '+CurState)'Current Address',
            //TeliNo,Religion,Caste,Language,BloodGroup,
            //
            //c.Qualification 'Father Qualification',c.Occupation 'Father Occupation',c.Income 'Father Income',Dependent 'Dependent On Father',c.Mobile 'Father No',
            //c.Email 'Father Mail',c.AadharCardNo 'Father Aadhar NO',case when c.Decesed='1' then 'NO' else 'YES' end 'Father Decesed',
            //case when c.relation='1' then 'Father' else 'Guardian' end 'Father/Guardian',
            //case when c.Married='1' then 'Married' else 'Single' end 'Father Martial Status',
            //
            //d.Qualification 'Mother Qualification',d.Occupation 'Mother Occupation',d.Income 'Mother Income',d.Mobile 'Mother No',
            //d.Email 'Mother Mail',d.AadharCardNo 'Mother Aadhar NO',case when d.Decesed='1' then 'NO' else 'YES' end 'Mother Decesed',
            //case when d.relation='1' then 'Father' else 'Guardian' end 'Mother/Guardian',
            //case when d.Married='1' then 'Married' else 'Single' end 'Mother Martial Status'
            //
            //
            //from tblStudentUser a,tbl_ApplicantDetails b,tbl_FatherDetails c,tbl_MotherDetails d
            //where a.USerID=b.StudentUSerID and a.USerID=c.StudentUSerID and a.USerID=d.StudentUSerID
            //and ProfileStatus=5 and Class='{0}' and Admission='{1}' {2}  ", Class, Type, condition);

            //            DataTable dt = operation.GetTable4Command(Query);

            DataTable dt = new System.Data.DataTable();
            dt = (DataTable)HttpContext.Current.Session["dtp"];
            decimal totalp = 0;
            if (dt.Rows.Count > 0)
            {
                HttpContext context = HttpContext.Current;
                context.Response.Clear();
                context.Response.ClearContent();
                context.Response.ClearHeaders();
                context.Response.Buffer = true;
                string sessstartdate = "", sessenddate = "";

                sessstartdate = (string)HttpContext.Current.Session["sessstartdate"];
                sessenddate = (string)HttpContext.Current.Session["sessenddate"];

                context.Response.ContentType = "application/vnd.ms-excel";
                context.Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                context.Response.AddHeader("content-disposition", "attachment;filename=AdmissiononHold_" + DateTime.Now + ".xls");
                context.Response.ContentEncoding = Encoding.UTF8;
                context.Response.Charset = "";
                context.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
                context.Response.Write("<BR><BR><BR>");
                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                context.Response.Write("<div align='center'  style='width:100%;font-weight:bold;  font-family:algerian;color:black;'><font size='14.0pt'>" + SchoolName.ToUpper() + "</font></div>");

                context.Response.Write("<div align='center'  style='width:100%;font-weight:bold;  font-family:book antiqua;color:black;'><font size='14.0pt'>Admission on Hold</font></div>");

                context.Response.Write("<div align='center'  style='width:100%;font-weight:bold;  font-family:book antiqua;color:black;'><font size='14.0pt'>Start date :" + sessstartdate + " &emsp;&emsp;&emsp; To Date : " + sessenddate + "</font></div>");

                context.Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
                if (dt.Rows.Count <= 65536)
                {
                    int ColumnNo = dt.Columns.Count;


                    context.Response.Write("<TR style='font-weight:bold;text-align:center;'>");

                    context.Response.Write("<td style='color:blue;'><b> Sr No </b></td>");
                    context.Response.Write("<td style='color:blue;'><b>Application Date</b></td>");
                    context.Response.Write("<td style='color:blue;'> <b> Admission No. </b></td>");
                    context.Response.Write("<td style='color:blue;'><b>Class  </b></td>");
                    //context.Response.Write("<td style='color:blue;'><b>Stream  </b></td>");
                    //context.Response.Write("<td style='color:blue;'><b>Course  </b></td>");
                    context.Response.Write("<td style='color:blue;'><b> Student Name </b></td>");
                    context.Response.Write("<td style='color:blue;'><b>  SurName</b></td>");
                    context.Response.Write("<td style='color:blue;'><b>  Gender</b></td>");
                    context.Response.Write("<td style='color:blue;'><b> Date Of Birth </b></td>");
                    context.Response.Write("<td style='color:blue;'><b> Father Name </b></td>");
                    //context.Response.Write("<td style='color:blue;'><b>Mother Name  </b></td>");
                    context.Response.Write("<td style='color:blue;'><b> Religion </b></td>");
                    context.Response.Write("<td style='color:blue;'><b> Category </b></td>");
                    context.Response.Write("<td style='color:blue;'><b>Area  </b></td>");
                    context.Response.Write("<td style='color:blue;'><b>Contact No.</b></td>");
                    //context.Response.Write("<td style='color:blue;' ><b>Amount Receive </b></td>");


                    context.Response.Write("</TR>");
                    int count = 1;
                    foreach (DataRow row in dt.Rows)
                    {
                        context.Response.Write("<TR>");
                        context.Response.Write("<td><b> " + count + " </b></td>");
                        for (int i = 0; i < ColumnNo; i++)
                        {
                            context.Response.Write("<Td align='center'>");

                            if (i != 14)
                            {
                                context.Response.Write(row[i].ToString().ToUpper());
                            }
                            else
                            {

                                totalp += Convert.ToDecimal(Convert.ToString(row[i]) == "" ? 0 : row[i]);


                            }


                            context.Response.Write("</Td>");
                        }
                        count++;
                        context.Response.Write("</TR>");
                    }
                }
                //context.Response.Write("<TR><td align='right' colspan='12'>Total Received</td>" + totalp + "</TR>");

                context.Response.Write("</Table>");
                context.Response.Write("</font>");
                context.Response.Flush();
                context.Response.End();
            }
        }
        catch (Exception e)
        {

        }
    }


    [WebMethod]
    public static string GetCategory()
    {
        string strREsult = "";
        OperationClass operation = new OperationClass();
        DataTable dt = operation.GetTable4Command(string.Format(@"Select distinct Category from tbl_Applicantdetails where Category is not null"));
        strREsult = operation.ConvertDataTableTojSonString(dt);
        return strREsult;
    }

    [WebMethod]
    public static string GetReligion()
    {
        string strREsult = "";
        OperationClass operation = new OperationClass();
        DataTable dt = operation.GetTable4Command(string.Format(@"Select distinct Religion from tbl_Applicantdetails where Religion is not null"));
        strREsult = operation.ConvertDataTableTojSonString(dt);
        return strREsult;
    }

    [WebMethod]
    public static string getsystemdate()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        string selectstatment = "";

        try
        {
            selectstatment = opration.ExecuteScalar4Command(string.Format(@"select convert(varchar, getdate(), 103)"));

        }
        catch (Exception ex)
        {
        }
        return selectstatment;
    }
}