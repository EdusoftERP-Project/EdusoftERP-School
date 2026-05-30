using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;
using System.Globalization;
using System.Threading;
using System.IO;
using System.Text;

public partial class HR_RelievingLetter : System.Web.UI.Page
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
            ////and ISNULL(iscancel,0)=0
            //string selectstatment = string.Format(@"select teacher_code,teacher_name,post from tblteachermaster where teacher_name like '{0}%'  order by Teacher_Name", ProfessorName, HttpContext.Current.Session["year"]);

            //DataTable dt = operation.GetTable4Command(selectstatment);

            string selectstatment = string.Format(@"select a.staff_id,Ltrim(Rtrim(a.name)) 'Name',c.post,
a.Address,a.Email,Upper(a.Education) Qualification,
convert(varchar(11),a.Application_Date,103)Joining_date from tbl_HRStaffnew a,tbl_HRInterviewMasternew c
where a.name=c.name  and  isnull(iscancelled,0)=1 and lower(a.name) like '{0}%'  order by a.name", ProfessorName);



            DataTable dt = operation.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    ilist.Add(Convert.ToString(rows["Name"]).ToUpper() + "|" +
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

            if (ilist[4] == "1")
            {
                insertstring = string.Format(@"if not exists(select * from tblRelievingLetter where name='{1}'and emp_id='{2}') 
begin                   
insert into tblRelievingLetter(date,name,emp_id,post,created_On,created_By)
values('{0}','{1}',{2},'{3}',GETDATE(),{4}) select 100
end else begin select -2 end", ilist[0], ilist[1], ilist[2], ilist[3], HttpContext.Current.Session["UserID"], HttpContext.Current.Session["Year"]);
            }
            else
            {
                insertstring = string.Format(@"if exists(select * from tblRelievingLetter where emp_id={2})
begin update tblRelievingLetter set date='{0}',Name='{1}',emp_id={2} where emp_id={2} 
select 50 end else begin select 10 end",
                                     ilist[0],

                       ilist[1], ilist[2], ilist[3]);
                                    

            }
            strresult = operation.ExecuteScalar4Command(insertstring);

           // string finaldatabase = string.Format(@"select relievingid,Convert(varchar(11),date,103)reg ,name,emp_id,post,acadmicyear from tblRelievingLetter where  name='{0}'", ilist[1], HttpContext.Current.Session["Year"]);

            string finaldatabase = string.Format(@"select relievingid,Convert(varchar(11),date,103)reg ,name,emp_id,post from tblRelievingLetter where  name='{0}'", ilist[1], HttpContext.Current.Session["Year"]);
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
            //string dataLogo = "";
            //string path = HttpContext.Current.Server.MapPath("../Images/Picture3.png");
            //using (FileStream fs = new FileStream(path, FileMode.Open))
            //{
            //    byte[] byt = new byte[fs.Length];
            //    fs.Read(byt, 0, (int)fs.Length);
            //    dataLogo = HexEncoding.ToString(byt);
            //}

            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment;filename=ReleivingLetter_" + System.DateTime.Now.ToString("ddMMyyyyHHmmss") + ".html");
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
            //sw.WriteLine("<tr>");
            //sw.WriteLine("<Td align='center'><font style='font-size:11.0pt; font-family:Times New Roman;font-weight:bold;'>&nbsp;&nbsp;&nbsp;Bharatmata Education Society</font><br/><font style='font-size:14.0pt; font-family:Times New Roman;font-weight:bold;'>" + CollegeName + "</font></td>");
            //sw.WriteLine("<Td align='center'><font style='font-size:11.0pt; font-family:Times New Roman;font-weight:bold;'>&nbsp;&nbsp;&nbsp;</font><br/><font style='font-size:14.0pt; font-family:Times New Roman;font-weight:bold;'>" + CollegeName + "</font></td>");
            //var str = address.Split(','); string a = "", b = "";
            //for (int i = 0; i < str.Length; i++)
            //{
            //    if (i > 2)
            //        b = b + " " + str[i];
            //    else if (i < 3)
            //        a = a + " " + str[i];
            //}
            //sw.WriteLine("<Tr><Td align='center' style='font-family:Times New Roman;'>" + a + "</Td></Tr>");
            //sw.WriteLine("<Tr><Td align='center' style='font-family:Times New Roman;'>" + b + "</Td></Tr>");
            sw.WriteLine("<br>"); sw.WriteLine("<br>"); sw.WriteLine("<br>"); sw.WriteLine("<br>"); sw.WriteLine("<br>");
            sw.WriteLine("</table>");
            sw.WriteLine("<br/><br/><br/><br/>");
            string[] dear = Convert.ToString(dt.Rows[0]["name"]).Split(' ');
            string staffaddress = operation.ExecuteScalar4Command(string.Format(@"select Address from tbl_HRInterviewMasternew where id={0}", Convert.ToString(dt.Rows[0]["emp_id"])));
            string JoiningDate = operation.ExecuteScalar4Command(string.Format(@"select distinct Convert(varchar,Application_Date,103)JD from tbl_HRStaffNew where staff_id={0}", Convert.ToString(dt.Rows[0]["emp_id"])));
            sw.WriteLine(@"<div style='width:700px; border:0px solid black;  font-family:arial; padding:10'>
<div style='text-align:left;'>
	Date: <span id='dateid class='abc'>{1}</span>
	</br>
	</br>	
	<div style='text-align:left;' colspan='2px'>
	</br>
	<span id='toid'>{0}</span>	<br> {4}
	</div>
	</br>
	</br></br>
	
	
<div style='text-align:center;'>
Subject: Relieving Letter
</div>
</br>
</br>
<div style='text-align:left;'>
	Dear  <span id='dearid' class='abc'>{3}</span>,

</div>
</br>
<div style='text-align:left;'>
This letter serves to formally confirm that you, {0}, who has been employed with {2} since {5}, have been relieved of your duties, effective {1}.
</div>
</br>
<div style='text-align:left;'>
During your tenure with us, you demonstrated a high level of diligence and responsibility in carrying out your duties. We appreciate the hard work and contributions you made during your time here.
 </div>
 </br>
 <div style='text-align:left'> 
 We wish you every success in your future professional endeavors and trust that your future will be filled with growth and achievement.
 <div>
 <br><br><br>
 <br>
 <div style='text-align:left'>
 <b>Sincerely,<br>
 Principal<br>
{2}</b>
</div>

</div>
	</body>
	</html>
", Convert.ToString(dt.Rows[0]["name"]), Convert.ToString(dt.Rows[0]["reg"]), CollegeName, dear[0], staffaddress, JoiningDate);
            Response.Output.Write(sw.ToString());
            Response.Flush();
            Response.End();
        }
        catch (Exception ew)
        {

        }
    }






    protected void btndownload_Click(object sender, EventArgs e)
    {
        ExportToWord(sender, e);
    }


    //update
    [WebMethod]
    public static List<BusinessEntities> GetExistingDetails(string code)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();

        try
        {
            string sql = "";
            if (code == "0")
//               sql = string.Format(@"select relievingid,Convert(varchar(11),date,103)date,name,emp_id,post from tblRelievingLetter where acadmicyear={0}
//", Convert.ToInt32(HttpContext.Current.Session["year"]));

                sql = string.Format(@"select relievingid,Convert(varchar(11),date,103)date,name,emp_id,post from tblRelievingLetter
", Convert.ToInt32(HttpContext.Current.Session["year"]));
            else
                sql = string.Format(@"select relievingid,Convert(varchar(11),date,103)date,name,emp_id,post from tblRelievingLetter where 
 relievingid={1} ", Convert.ToInt32(HttpContext.Current.Session["year"]), code);

            DataTable dt = opration.GetTable4Command(sql);

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.ID = Convert.ToInt32(row["relievingid"]);
                    bussiness.Name = Convert.ToString(row["name"]).ToUpper();

                    bussiness.Date = Convert.ToString(row["date"]);

                    bussiness.Applicant = Convert.ToString(row["post"]);

                    bussiness.Alternateno = Convert.ToInt32(row["emp_id"]);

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


}