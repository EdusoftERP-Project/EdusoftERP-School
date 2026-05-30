using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Web.Services;
using System.IO;
using System.Text;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Data.SqlClient;
using System.Globalization;

public partial class IDCard_EmployeeIDCard : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["UserName"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}
        //if (Session["Acadmicyear"] == null)
        //{
        //    Response.Redirect("~/Master/CompanyMaster.aspx", false);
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
    public static List<string> getemployeename(string name)
    {
        OperationClass op = new OperationClass();
        List<string> ilist = new List<string>();
        DataTable dt = new DataTable();
        string sql = "";
        try
        {
            sql = string.Format(@"select Teacher_Code,Teacher_Name from tblTeacherMaster where Acadamic_Year={0} and
isnull(iscancel,0)=0 ", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            dt = op.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    ilist.Add(Convert.ToInt32(dr["Teacher_Code"]) + "|" + Convert.ToString(dr["Teacher_Name"]).ToUpper());
                }
            }

        }
        catch (Exception ex)
        {
            return null;
        }


        return ilist;
    }
    [WebMethod]
    public static List<BusinessEntities> getdetails(string name, string id)
    {
        OperationClass op = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        DataTable dt = new DataTable();
        string str = "";
        string condition = "";
        if (name.ToUpper() != "" && name!="YYY" && name !="yyy")
        {
            condition += "and rtrim(ltrim(teacher_name)) like '%" + name + "%'";
        }
        if (id != "")
        {
            condition += "and Teacher_Code=" + id + "";
        }
        try
        {
            str = string.Format(@"
select Teacher_Code,teacher_name,convert(varchar,Joining_Date,103)Joining_Date,post ,replace(imagepath,'null','')imagepath
from tblTeacherMaster where isnull(iscancel,0)=0 {0}", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), name, id);
            dt = op.GetTable4Command(str);
            dt.Columns.Add("ImageByte", System.Type.GetType("System.Byte[]"));
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    BusinessEntities bs = new BusinessEntities();
                    bs.ID = Convert.ToInt32(dr["Teacher_Code"]);
                    bs.Name = Convert.ToString(dr["Teacher_name"]).ToUpper();
                    bs.Date = Convert.ToString(dr["Joining_Date"]);
                    bs.Destination = Convert.ToString(dr["post"]).ToUpper();

                    if (Convert.ToString(dr["imagepath"]) == "" || Convert.ToString(dr["imagepath"]) == "../Images/Student/NoPhoto.jpg" || Convert.ToString(dr["imagepath"]) == "../Images/Student/boy_100x100.jpg")
                    {
                        bs.StuAge = 0;
                    }
                    else
                    {
                        bs.StuAge = 1;
                    }
                    // bs.Imagepath = Convert.ToString(dr["imagepath"]);
                    ilist.Add(bs);
                }
            }

        }
        catch (Exception es)
        {
            return null;
        }
        return ilist;
    }
    [WebMethod]
    public static string print(string ID,string istype)
    {
        OperationClass op = new OperationClass();
        DataTable dt = new DataTable();
        string str = "";
        string condition = "";
        string sql = "";
        if (ID != "")
        {
            condition = "and teacher_code="+ID+"";
        }
        try
        {
            if (istype == "1")
            {
                str = string.Format(@"
select Teacher_Code,teacher_name,convert(varchar,Joining_Date,103)Joining_Date,post ,replace(imagepath,'null','')imagepath,convert(varchar,birth_date,103)birth_date,mobile_no
from tblTeacherMaster where  isnull(iscancel,0)=0 {1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);

                

            }
            else
            {
                str = string.Format(@"
select Teacher_Code,teacher_name,convert(varchar,Joining_Date,103)Joining_Date,post ,replace(imagepath,'null','')imagepath,convert(varchar,birth_date,103)birth_date,mobile_no
from tblTeacherMaster where isnull(iscancel,0)=0 {1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);
            }

            dt = op.GetTable4Command(str);
            string str2 = op.ExecuteScalar4Command(string.Format(@"update tblteachermaster set isduplicate=1 where isnull(iscancel,0)=0 {1} and isduplicate=0", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition));
            HttpContext.Current.Session["employeeid"] = dt;

            if (dt.Rows.Count > 0)
            {
               
                CreateEmployee_idCard(dt, "EmployeeIDCard", "Employee IDCard", 0);
                sql = "success";
            }
        }
        catch (Exception ex)
        {
            return null;
        }
    
            return sql;
       
    }
    public static string CreateEmployee_idCard(DataTable dt, string FileName, string HeaderName, Int32 Minuscolumn)
    {
        Int32 i = 0;
        //2238
        OperationClass operation = new OperationClass();
        try
        {

            StringBuilder sb = new StringBuilder();
            string dataLogo = "", Relation = "";
            string semesters = "";
            string path = HttpContext.Current.Server.MapPath("../Images/1.png");
            using (FileStream fs = new FileStream(path, FileMode.Open))
            {
                byte[] byt = new byte[fs.Length];
                fs.Read(byt, 0, (int)fs.Length);
                dataLogo = HexEncoding.ToString(byt);
            }
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));
            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + FileName + ".html"));
            if (ff.Exists)
                ff.Delete();
            DataTable dtmain = operation.GetTable4Command(string.Format(@"select distinct companycode,companyname,address,acadmicyear from tblcompanymaster where companycode={0}",Convert.ToInt32(HttpContext.Current.Session["year"])));
            DataView dvV = new DataView(dt);
            DataTable dtfiler = dvV.ToTable(true, "Teacher_Code", "Teacher_Name", "birth_date");
            string school = Convert.ToString(dtmain.Rows[0]["CompanyName"]);
            string date = System.DateTime.Today.ToString("dd/MM/yyyy");
            string address = Convert.ToString(dtmain.Rows[0]["Address"]);
            var str = address.Split(','); string a = "", b = "";
            for (int ie = 0; ie < str.Length; ie++)
            {
                if (ie > 2)
                    b = b + " " + str[ie];
                else if (ie < 3)
                    a = a + " " + str[ie];
            }
             int rt = 4, rx = 0, rp = 0, vs = 10;
             for (int xy = 0; xy < dtfiler.Rows.Count; xy++)
             {
                 DataView dvdetails = new DataView(dt, "Teacher_Code=" + Convert.ToString(dtfiler.Rows[xy][0]), "", DataViewRowState.CurrentRows);
                DataTable dtnew = dvdetails.ToTable();
                if (xy == rp)
                {
                    sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
                    sb.Append("<head>");
                    sb.Append("<style type='text/css'>");
                    sb.Append(".divs {background-color: white;width:100%; border: 1px solid navy; }");
                    sb.Append(".tdclass {text-align:left;font-family:verdana;font-size:11px;font-weight:bold; }");
                    sb.Append("</style>");
                    sb.Append("</head>");
                    sb.Append("<div style='vertical-align: middle; display:inline-block; margin: 0 auto;'>");
                    //sb.Append("<div class='' style='border: solid 1px;'>");
                    sb.Append("<Table border='0' cellspacing='1' cellpadding='0' style='padding-left:0px; background:white;'>");
                    rp = rp + 10;
                }
                if (xy == rx)
                {
                    sb.Append("<tr>");
                    rx = rx + 5;
                }
                sb.Append("<td style='width:226px; padding:0.1em; padding-top:10px;'>");
                //string Addrss = Convert.ToString(dtnew.Rows[0]["Address"]);
                //string sub = "", sub1 = "", sub2 = "";
                //string a1 = "0";
                //if (Addrss.Length >= 22)
                //{
                //    if (Addrss.Length < 23)
                //    {
                //        sub = Addrss.Substring(0, 22);
                //    }
                //    else if (Addrss.Length > 22 && Addrss.Length < 45)
                //    {
                //        sub = Addrss.Substring(0, 22);
                //        sub1 = Addrss.Substring(23);
                //    }
                //    else if (Addrss.Length > 22 && Addrss.Length < 75)
                //    {
                //        sub = Addrss.Substring(0, 22);
                //        sub1 = Addrss.Substring(23, 22);
                //        sub2 = Addrss.Substring(45);
                //    }
                //}
                //else
                //{
                //    sub = Addrss;
                //}

//                string[] Addr = Addrss.Split(new Char[] { ' ' });
//                string Addr1 = "", Addr2 = "";
//                string subAddr = sub != "" && sub1 == "" && sub2 == "" ? sub : sub != "" && sub1 != "" && sub2 == "" ? sub + "<br/>" + sub1 :
//sub != "" && sub1 != "" && sub2 != "" ? sub + "<br/>" + sub1 + "<br/>" + sub2 : sub;
                sb.AppendFormat(@"<table style='width:222px;height:343px; border: 1px dotted black;padding:1px;' border='0'>
				<tr>
					<td colspan='1'>
						<img style='width:50px;height:43px;' src='{0}'/>
					</td>
					<td colspan='2' style='text-align:left;'>
<span style='font-size:12px;font-family:arial; font-weight:bolder; text-transform:uppercase'><b>IRIS INTERNATIONAL SCHOOL & JR.COLLEGE</b> 
</span><br/>
<span style='display: inline-block;font-size:0.53em; font-family:arial; font-weight:bold;'>
DHANIV BAUG, NALLASOPARA EAST, PALGHAR</span>
<span style='display: inline-block;font-size:0.55em; font-family:arial; font-weight:bold;'>
&#9742;&nbsp;:&nbsp;022-8087015008</span>
					</td>
				</tr>
			
				<tr>
					<td align='center' colspan='3'>
						<img style='width:75px;height:80px;' src='{1}'/>
				    </td>
				</tr>
				<tr>
					<td colspan='3' class='tdclass' style='height: 0px; vertical-align: middle; text-align: center;'>
						{2}
					</td>
				</tr>
				<tr>
					<td colspan='1' class='tdclass'>&emsp;Employee<br/>&emsp;Code</td>
					<td colspan='1' class='tdclass'>: {3}</td>
				</tr>
				<tr>
					<td colspan='1' class='tdclass'style='padding-bottom:10px;'>&emsp;Designation </td>
					<td colspan='1' class='tdclass'>: {4}</td>
				</tr>

        
				<tr>
					<td colspan='1' class='tdclass'>&emsp;DOB</td>
					<td colspan='1' class='tdclass'>: {5}</td>
				</tr>
                <tr>
  
                <td colspan='1' class='tdclass'>&emsp;Ph No</td>
                <td colspan='1' class='tdclass'>: {6}</td>
                </tr>
				</table>
", operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")),
MakeImageSrcData1(HttpContext.Current.Server.MapPath(Convert.ToString(dtnew.Rows[0]["imagepath"]))),
Convert.ToString(dtnew.Rows[0]["Teacher_Name"]).ToUpper(),
Convert.ToInt32(dtnew.Rows[0]["Teacher_Code"]),
Convert.ToString(dtnew.Rows[0]["post"]).ToUpper(),

Convert.ToString(dtnew.Rows[0]["birth_date"]),
Convert.ToString(dtnew.Rows[0]["Mobile_no"]));
                sb.Append("</td>");
                if (xy == rt)
                {
                    sb.Append("</tr>");
                    rt = rt + 5;
                }
                if ((rp - 1) == xy)
                {
                    sb.Append("</Table>");
                    sb.Append("</div>");
                    //     sb.Append("</div>");
                    if (Convert.ToInt32(dtfiler.Rows.Count) > vs)
                    {
                        sb.Append("<p style='page-break-after:always; font-size: 0em;'></p>");
                        vs += 10;
                    }
                }
             }
              using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false))
            {
                sw.WriteLine(sb);
                sw.Close();
                sb = null;
            }
        }


        
        catch (Exception ex)
        {
            return null;
        }
        return FileName + ".html";

    }
    public static string MakeImageSrcData1(string filename)
    {
        if (Path.GetExtension(filename) != "")
        {
            FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);
            byte[] filebytes = new byte[fs.Length];
            fs.Read(filebytes, 0, Convert.ToInt32(fs.Length));//Path.GetExtension(filename).Split('.')[1] 
            return "data:image/jpg;base64," +
              Convert.ToBase64String(filebytes, Base64FormattingOptions.None);
        }
        else
        {
            return "";
        }
    }
}