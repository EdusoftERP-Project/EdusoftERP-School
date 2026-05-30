using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Data;
using System.Globalization;
using System.Threading;
using System.IO;
using System.Text;

public partial class HR_ResignationLetter : System.Web.UI.Page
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
    public static List<string> GenerateLetter(string ProfessorName)
   {
        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();
        try
        {
            //and ISNULL(iscancel,0)=0
           // string selectstatment = string.Format(@"select teacher_code,teacher_name,post from tblteachermaster where acadamic_year='{1}' and teacher_name like '{0}%'  order by Teacher_Name", ProfessorName, HttpContext.Current.Session["year"]);

            string selectstatment = string.Format(@"select a.staff_id,b.name,b.post from tbl_HRstaffnew a,tbl_HRInterviewMasternew b where a.staff_id=b.id 
                                  and  isnull(iscancelled,0)!=1   and b.name like '{0}%' order by b.name", ProfessorName);

            DataTable dt = operation.GetTable4Command(selectstatment);

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    ilist.Add(Convert.ToString(rows["name"]).ToUpper() + "|" +
                        Convert.ToInt32(rows["staff_id"]) + "|" +
                        Convert.ToString(rows["post"])
                        );
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;

    }

    [WebMethod]

    public static string insertrecords(List<string> ilist)
    {
        string insertstring = "", strresult = "";
        OperationClass operation = new OperationClass();
        try
        {

            if (ilist[0] != "null" && ilist[0] != "" && ilist[1] != "DD/MM/YYYY")
            {
                DateTime date = DateTime.ParseExact(ilist[0], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[0] = date.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[0] = null;
            }

            if (ilist[4] != "null" && ilist[4] != "" && ilist[4] != "DD/MM/YYYY")
            {
                DateTime date = DateTime.ParseExact(ilist[4], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[4] = date.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[4] = null;
            }


            if (ilist[7] == "1")
            {
//                insertstring = string.Format(@"if not exists(select * from tblResignationLetter where name='{1}'and Teacher_Code={2}) 
//begin                   
//insert into tblresignationletter(date,name,Teacher_Code,post,lastdate,Reason,ApprovedBy,created_On,created_By,acadmicyear)
//values('{0}','{1}',{2},'{3}','{4}','{5}','{6}',GETDATE(),{7},{8}) select 100
//end else begin select -2 end", ilist[0], ilist[1], ilist[2], ilist[3],ilist[4],ilist[5],ilist[6], HttpContext.Current.Session["UserID"], HttpContext.Current.Session["Year"]);

                insertstring = string.Format(@"if not exists(select * from tblResignationLetter where name='{1}'and Teacher_Code='{2}') 
begin                   
insert into tblresignationletter(date,name,Teacher_Code,post,lastdate,Reason,ApprovedBy,created_On,created_By)
values('{0}','{1}','{2}','{3}','{4}','{5}','{6}',GETDATE(),{7}) select 100
end else begin select -2 end", ilist[0], ilist[1], ilist[2], ilist[3], ilist[4], ilist[5], ilist[6], HttpContext.Current.Session["UserID"], HttpContext.Current.Session["Year"]); 
            }
            else
            {
//                insertstring = string.Format(@"if exists(select * from tblresignationletter where ResignationID={9})
//begin update tblresignationletter set date='{0}',Name='{1}',Teacher_Code={2},post='{3}',lastdate={4},Reason='{5}',ApprovedBy='{6}',Modified_On=GETDATE(),Modified_By={7},acadmicyear={8} where ResignationID={9} 
//select 50 end else begin select 10 end",

                insertstring = string.Format(@"if exists(select * from tblresignationletter where ResignationID={9})
begin update tblresignationletter set date='{0}',Name='{1}',Teacher_Code={2},post='{3}',lastdate='{4}',Reason='{5}',ApprovedBy='{6}',Modified_On=GETDATE(),Modified_By={7} where ResignationID={9} 
select 50 end else begin select 10 end",
                       ilist[0], ilist[1], ilist[2], ilist[3], ilist[4], ilist[5], ilist[6], HttpContext.Current.Session["UserID"], HttpContext.Current.Session["Year"], ilist[8]
                                    );

            }
            strresult = operation.ExecuteScalar4Command(insertstring);

//            string finaldatabase = string.Format(@"select ResignationID,Convert(varchar(11),date,103)TodayDate,convert(varchar(11),joining_date,103)JoiningDate,
//                                   name,r.Teacher_Code,Convert(varchar(11),Lastdate,103)LastDate,reason,r.approvedby,r.post,acadmicyear from tblresignationletter r, 
//                                   tblteachermaster t where  r.Teacher_Code={0} and name='{2}'and r.teacher_code=t.teacher_code", ilist[2], ilist[1]);

            string finaldatabase = string.Format(@"select ResignationID,Convert(varchar(11),date,103)TodayDate,convert(varchar(11),t.Application_Date,103)JoiningDate,
t.name,r.Teacher_Code,Convert(varchar(11),Lastdate,103)LastDate,reason,r.approvedby,r.post
from tblresignationletter r, tbl_HRstaffnew t 
where r.teacher_code={0}  and  isnull(iscancelled,0)!=1 and r.name='{1}'and r.teacher_code=t.staff_id ", ilist[2], ilist[1]);


            DataTable dt = operation.GetTable4Command(finaldatabase);
            HttpContext.Current.Session["Relieving"] = dt;
        }




        catch (Exception e)
        {
            insertstring = "error";
        }

        return strresult;

    }



    public void ExportToWord(object sender, EventArgs e)
    {
        OperationClass operation = new OperationClass();
        try
        {
            CultureInfo cultureInfo = Thread.CurrentThread.CurrentCulture;
            TextInfo textInfo = cultureInfo.TextInfo;
            DataTable dt = (DataTable)HttpContext.Current.Session["Relieving"];
            string dataLogo = "";
            string path = HttpContext.Current.Server.MapPath("../Images/Picture3.png");
            using (FileStream fs = new FileStream(path, FileMode.Open))
            {
                byte[] byt = new byte[fs.Length];
                fs.Read(byt, 0, (int)fs.Length);
                dataLogo = HexEncoding.ToString(byt);
            }

            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment;filename=ResignationLetter_" + System.DateTime.Now.ToString("ddMMyyyyHHmmss") + ".html");
            Response.Charset = "";
            Response.ContentType = "application/vnd.ms-word ";
            StringWriter sw = new StringWriter();


            string CollegeName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            string address = operation.ExecuteScalar4Command("select upper(address) from tblcompanymaster where Isselected=1");
            //string prefix = Convert.ToString(dt.Rows[0]["name_prefix"].ToString() == "0" ? "Mr." : dt.Rows[0]["name_prefix"].ToString() == "1" ? "Ms." : dt.Rows[0]["name_prefix"].ToString() == "2" ? "Mrs." : dt.Rows[0]["name_prefix"].ToString());
            sw.WriteLine("<!DOCTYPE html>");
            sw.WriteLine("<html>");
            sw.WriteLine("<head>");
            sw.WriteLine("<style type='text/style'>");
            sw.WriteLine(@"	.abc	{	 font-size:18px;	 font-weight:bold;	 	}");
            sw.WriteLine("</style>");
            sw.WriteLine("</head>");
            sw.WriteLine("<body>");
            sw.WriteLine("<Table border='0' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; width:100%; background:white;'>");
            sw.WriteLine("<tr>");
            sw.WriteLine("<Td align='center'><font style='font-size:11.0pt; font-family:Times New Roman;font-weight:bold;'>&nbsp;&nbsp;&nbsp;</font><br/><font style='font-size:14.0pt; font-family:Times New Roman;font-weight:bold;'>" + CollegeName + "</font></td>");
            var str = address.Split(','); string a = "", b = "";
            for (int i = 0; i < str.Length; i++)
            {
                if (i > 2)
                    b = b + " " + str[i];
                else if (i < 3)
                    a = a + " " + str[i];
            }
            sw.WriteLine("<Tr><Td align='center' style='font-family:Times New Roman;'>" + a + "</Td></Tr>");
            sw.WriteLine("<Tr><Td align='center' style='font-family:Times New Roman;'>" + b + "</Td></Tr>");
            sw.WriteLine("</table>");
            sw.WriteLine("<br/><br/><br/><br/>");

            sw.WriteLine(@"<div style='width:700px; border:0px solid black; font-family:arial; padding:10'>

         <div style='text-align:center;'>
	Resignation Lettter
	</br>
	</br>
	
</br>
</br>
<div style='text-align:right'>
  Date:{0}
</div>
</br>
</br>
<div style='text-align:center;'>
Subject:Resignation Lettter

</div>
</br>
<div style='text-align:left;'>
Respected Sir/Madam

 </div>
 </br>
 <div style='text-align:left'>
 I {6} working as  {4} with employee_number {5} 
 herewith tender my resignation from the services of the company 
 due to {3}. 


 <div>
 </br>
 <div style='text-align:left'> 
I may kindly be relived with from {2} date/Immediately (as per rules of the company).

 <div>
 <br>
 <div>
 I thank the management for all the support and encouragement it extended to me during my tenure
 in this organisation from {1} to {2} for which I shall be ever grateful.
 </div>
 <br>
 <div style='text-align:left'>
I kindly request that the management would continue to extend the same co-operation in future too.
Thanking you</br>
yours faithfully
</div>

</div>
	</body>
	</html>
", Convert.ToString(dt.Rows[0]["TodayDate"]), Convert.ToString(dt.Rows[0]["JoiningDate"]), Convert.ToString(dt.Rows[0]["LastDate"]), Convert.ToString(dt.Rows[0]["reason"]), Convert.ToString(dt.Rows[0]["post"]), Convert.ToString(dt.Rows[0]["Teacher_Code"]), Convert.ToString(dt.Rows[0]["name"]));
            Response.Output.Write(sw.ToString());
            Response.Flush();
            Response.End();
        }
        catch (Exception ex)
        {
        }

    }






    protected void btndownload_Click(object sender, EventArgs e)
    {
        ExportToWord(sender, e);
    }





    [WebMethod]
    public static List<BusinessEntities> GetExistingDetails(string code)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();

        try
        {
            string sql = "";
            if (code == "0")
//                sql = string.Format(@"select Resignationid,date,name,teacher_code,post,lastdate,reason,approvedby from tblresignationletter where acadmicyear={0}
//", Convert.ToInt32(HttpContext.Current.Session["year"]));

                sql = string.Format(@"select Resignationid,date,name,teacher_code,post,lastdate,reason,approvedby from tblresignationletter 
", Convert.ToInt32(HttpContext.Current.Session["year"]));
            else
                sql = string.Format(@"select Resignationid,Convert(varchar(11),date,103)date,name,teacher_code,post,Convert(varchar(11),lastdate,103)lastdate,reason,approvedby from tblresignationletter where Resignationid={1} ", Convert.ToInt32(HttpContext.Current.Session["year"]), code);

            DataTable dt = opration.GetTable4Command(sql);

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.ID = Convert.ToInt32(row["Resignationid"]);
                    bussiness.Name = Convert.ToString(row["name"]).ToUpper();

                    bussiness.Date = Convert.ToString(row["date"]);

                    bussiness.LCDate = Convert.ToString(row["lastdate"]);

                    bussiness.Applicant = Convert.ToString(row["post"]);

                    bussiness.Alternateno = Convert.ToInt32(row["teacher_code"]);
                    bussiness.LeaveReason = Convert.ToString(row["reason"]);
                    bussiness.BankName = Convert.ToString(row["approvedby"]).ToUpper();

                    ilist.Add(bussiness);

                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }
}