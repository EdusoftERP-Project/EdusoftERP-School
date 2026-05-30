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

public partial class HR_EmployeeIDCard : System.Web.UI.Page
{
    static DataTable IdTable;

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
    {   OperationClass op = new OperationClass();
        List<string> ilist = new List<string>();
        DataTable dt = new DataTable();
        string sql = "";
        try
        {
            sql = string.Format(@"select Id,Name from tbl_HRInterviewMasternew", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            dt = op.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    ilist.Add(Convert.ToInt32(dr["Id"]) + "|" + Convert.ToString(dr["Name"]).ToUpper());
                }
            }
        }
        catch (Exception ex)
        {
            return null;
        }


        return ilist;
    }


    //Previous Method Sanket Sir
//    [WebMethod]
//    public static List<BusinessEntities> getdetails(string name, string id)
//    {
//        OperationClass op = new OperationClass();
//        List<BusinessEntities> ilist = new List<BusinessEntities>();
//        DataTable dt = new DataTable();
//        string str = "";
//        string condition = "";
//        if (name.ToUpper() != "" && name != "YYY" && name != "yyy")
//        {
//            condition += "and rtrim(ltrim(a.Name)) like '%" + name + "%'";
//        }
//        if (id != "")
//        {
//            condition += "and Id=" + id + "";
//        }
//        try
//        {
//            str = string.Format(@"
//select a.Id,a.Name,replace(b.imagepath,'null','')imagepath,convert(varchar,b.DOB,103)DOB,a.Post,a.ContactNo,convert(varchar,c.Joining_Date,103)Joining_Date,d.Created_on
//from tbl_HRInterviewMasternewnew a,tbl_HRstaffnewnew b, tbl_HROfferLatter c, tbl_empIDCard d
// where a.Id=b.Staff_ID and c.Candidate_Id=b.Staff_Id ", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), name, id);
//            dt = op.GetTable4Command(str);
//            dt.Columns.Add("ImageByte", System.Type.GetType("System.Byte[]"));
//            if (dt.Rows.Count > 0)
//            {
//                foreach (DataRow dr in dt.Rows)
//                {
//                    BusinessEntities bs = new BusinessEntities();
//                    bs.ID = Convert.ToInt32(dr["Id"]);
//                    bs.Name = Convert.ToString(dr["Name"]).ToUpper();
//                    bs.Date = Convert.ToString(dr["DOB"]);
//                    bs.SelfMobile = Convert.ToString(dr["ContactNo"]);
//                    bs.status1 = Convert.ToString(dr["post"]).ToUpper();

//                    if (Convert.ToString(dr["imagepath"]) == "" || Convert.ToString(dr["imagepath"]) == "../Images/Student/NoPhoto.jpg" || Convert.ToString(dr["imagepath"]) == "../Images/Student/boy_100x100.jpg")
//                    {
//                        bs.Alternateno = 0;
//                    }
//                    else
//                    {
//                        bs.Alternateno = 1;
//                    }
//                    bs.Imagepath = Convert.ToString(dr["imagepath"]);
//                    ilist.Add(bs);
//                }
//            }

//        }
//        catch (Exception ex)
//        {
//            return null;
//        }
//        return ilist;
//    }


    [WebMethod]
    public static List<BusinessEntities> getdetails(string name, string id, Int32 istype)
    {
        OperationClass op = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        DataTable dt = new DataTable();
        string str = "";
        string condition = "";
        if (name.ToUpper() != "" && name != "YYY" && name != "yyy")
        {
            condition += "and rtrim(ltrim(a.Name)) like '%" + name + "%'";
        }
        if (id != "" && id !="YYY" && id!="yyy")
        {
            condition += "and a.Id=" + id + "";
        }
        try
        {
            if (istype == 1)
            {
//                str = string.Format(@"select a.Id,a.Name,replace(b.imagepath,'null','')imagepath,convert(varchar,b.DOB,103)DOB,
//a.Post,a.ContactNo,convert(varchar,b.application_date,103)Joining_Date
//from tbl_HRInterviewMasternewnew a,tbl_HRstaffnewnew b, tbl_HROfferLatter c
// where a.Id=b.Staff_ID and c.Candidate_Id=b.Staff_Id and isnull(a.isduplicate,0)=0 --and b.Isissue=0
//{0} ", condition);

                str = string.Format(@"select distinct a.Id,a.Name,replace(b.imagepath,'null','')imagepath,convert(varchar,b.DOB,103)DOB,
a.Post,a.ContactNo,convert(varchar,b.application_date,103)Joining_Date
from tbl_HRInterviewMasternew a,tbl_HRstaffnew b
 where a.Id=b.Staff_ID  and isnull(a.isduplicate,0)=0 and  isnull(iscancelled,0)!=1 and b.acadmic_year={1}
{0} ", condition,Convert.ToInt32(HttpContext.Current.Session["Year"]));
            }
            else
            {
                //            str = string.Format(@"
                //select a.Id,a.Name,replace(b.imagepath,'null','')imagepath,convert(varchar,b.DOB,103)DOB,a.Post,a.ContactNo,convert(varchar,c.Joining_Date,103)Joining_Date
                //from tbl_HRInterviewMasternewnew a,tbl_HRstaffnewnew b, tbl_HROfferLatter c
                // where a.Id=b.Staff_ID and c.Candidate_Id=b.Staff_Id ", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]), name, id);

                str = string.Format(@"
select distinct a.Id,a.Name,replace(b.imagepath,'null','')imagepath,convert(varchar,b.DOB,103)DOB,a.Post,a.ContactNo,convert(varchar,b.Application_Date,103)Joining_Date
from tbl_HRInterviewMasternew a,tbl_HRstaffnew b
 where a.Id=b.Staff_ID  and isnull(a.isduplicate,0)=1 and  isnull(iscancelled,0)!=1 and b.acadmic_year={1}
{0}", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            }
            
            dt = op.GetTable4Command(str);
            dt.Columns.Add("ImageByte", System.Type.GetType("System.Byte[]"));
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    BusinessEntities bs = new BusinessEntities();
                    bs.ID = Convert.ToInt32(dr["Id"]);
                    bs.Name = Convert.ToString(dr["Name"]).ToUpper();
                    if (Convert.ToString(dr["DOB"]) == "01/01/1900")
                    {
                        bs.Date = "-";
                    }
                    else {
                        bs.Date = Convert.ToString(dr["DOB"]);
                    }

                   
                    bs.SelfMobile = Convert.ToString(dr["ContactNo"]);
                    bs.status1 = Convert.ToString(dr["post"]).ToUpper();

                    if (Convert.ToString(dr["imagepath"]) == "" || Convert.ToString(dr["imagepath"]) == "../Images/Student/NoPhoto.jpg" || Convert.ToString(dr["imagepath"]) == "../Images/Student/boy_100x100.jpg")
                    {
                        bs.Alternateno = 0;
                    }
                    else
                    {
                        bs.Alternateno = 1;
                    }
                    bs.Imagepath = Convert.ToString(dr["imagepath"]);
                    ilist.Add(bs);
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
    public static string print(string ID, string istype)
    {
        OperationClass op = new OperationClass();
        DataTable dt = new DataTable();
        string str = "";
        string condition = "";
        string sql = "";

        if (ID != "" && ID!= "YYY" && ID!="yyy")
        {
            condition = "and a.Id=" + ID + "";
        }
        try
        {
          
            if (istype == "1")
            {
//                str = string.Format(@"
//select a.Id,a.Name,convert(varchar,b.DOB,103)DOB,replace(b.imagepath,'null','')imagepath,a.Post,a.ContactNo,a.Address,convert(varchar,b.application_date,103)Joining_Date,a.Email
//from tbl_HRInterviewMasternewnew a,tbl_HRstaffnewnew b, tbl_HROfferLatter c  where a.Id=b.Staff_ID  and  c.Candidate_Id=b.Staff_Id  {0}",
// condition, Convert.ToInt32(HttpContext.Current.Session["Year"]));

                str = string.Format(@"
select a.Id,a.Name,convert(varchar,b.DOB,103)DOB,replace(b.imagepath,'null','')imagepath,a.Post,a.ContactNo,a.Address,convert(varchar,b.Application_Date,103)Joining_Date,a.Email
from tbl_HRInterviewMasternew a,tbl_HRstaffnew b,tblteachermaster c  where a.Id=b.Staff_ID and  isnull(iscancelled,0)!=1 {0}",
condition, Convert.ToInt32(HttpContext.Current.Session["Year"]));

               
            }
            else
            {
                str = string.Format(@"
select a.Id,a.Name,convert(varchar,b.DOB,103)DOB,replace(b.imagepath,'null','')imagepath,a.Post,a.ContactNo,a.Address,convert(varchar,b.Application_Date,103)Joining_Date,a.Email,b.BLoodGroup
from tbl_HRInterviewMasternew a,tbl_HRstaffnew b where a.Id=b.Staff_ID and a.Id=b.Staff_ID and  isnull(iscancelled,0)!=1
and isnull(a.isduplicate,0)!=0 {0}", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            }

            dt = op.GetTable4Command(str);
            for (int s = 0; s < dt.Rows.Count; s++)
            {

                string str22 = op.ExecuteScalar4Command(string.Format(@"update tbl_HRstaffnew set Isissue=0 where  Id=" + dt.Rows[s]["Id"] + "", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition));
                string str2 = op.ExecuteScalar4Command(string.Format(@"update tbl_HRInterviewMasternew set isduplicate=1 where isnull(iscancel,0)=0 and Id={2} and isnull(isduplicate,0)=0", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, dt.Rows[s]["Id"]));
            }
           // string str222 = op.ExecuteScalar4Command(string.Format(@"update tbl_HRstaffnewnew set Isissue=1 where  Isissue=0  and Id=" + ID + "", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition));
            HttpContext.Current.Session["employeeid"] = dt;

            if (dt.Rows.Count > 0)
            {

                CreateEmployee_idCard(dt, "EmployeeIDCard1", "Employee IDCard", 0);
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
            //using (FileStream fs = new FileStream(path, FileMode.Open))
            //{
            //    byte[] byt = new byte[fs.Length];
            //    fs.Read(byt, 0, (int)fs.Length);
            //    dataLogo = HexEncoding.ToString(byt);
            //}
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/"));
            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + FileName + ".html"));
            if (ff.Exists)
                ff.Delete();
            DataTable dtmain = operation.GetTable4Command(string.Format(@"select distinct companycode,companyname,address,acadmicyear from tblcompanymaster where companycode={0}", Convert.ToInt32(HttpContext.Current.Session["year"])));
            DataView dvV = new DataView(dt);
            DataTable dtfiler = dvV.ToTable(true, "Id", "Name", "Post", "Address", "ContactNo", "DOB");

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
            int rt = 5, rx = 0, rp = 0, vs = 2;
            for (int xy = 0; xy < dtfiler.Rows.Count; xy++)
            {
                DataView dvdetails = new DataView(dt, "Id=" + Convert.ToString(dtfiler.Rows[xy][0]), "", DataViewRowState.CurrentRows);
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
                    rp = rp + 2;
                }
                if (xy == rx)
                {
                    sb.Append("<tr>");
                    rx = rx + 1;
                }

                string dobnew = "";
                if (Convert.ToString(dtnew.Rows[0]["DOB"]) == "01/01/1900")
                {
                    dobnew = "-";
                }
                else {
                    dobnew = Convert.ToString(dtnew.Rows[0]["DOB"]);
                }
            
            


                //<tr><td class='tdclass' colspan='1' style='width: 79px;'>&nbsp;&nbsp;E-Mail</td> <td class='tdclass' colspan='3' style='width: 106px;'>: {10}</td></tr>   email id commented
                sb.Append("<td style='padding:0.1em; padding-top:40px;'>");
                string studenturl = "../Images/Student/NoPhoto.jpg";
                if (System.IO.File.Exists(HttpContext.Current.Server.MapPath(Convert.ToString(dtnew.Rows[0]["imagepath"]))))
                {
                    studenturl = Convert.ToString(dtnew.Rows[0]["imagepath"]);
                }                
                sb.AppendFormat(@"<table style='width:236px;height:353px; border: 1px dotted black;padding:1px;' border='0'>
<tr> <td colspan='4'>&nbsp;&nbsp;<img style='width: 226px;height: 85px;' src='{0}'></td></tr>
<tr><td colspan='4' style='text-align:center;font-family:verdana;font-size:0.7em;font-weight:bold;'>STAFF ID</td></tr>
<tr><td align='center' colspan='4'><img style='width:75px;height:71px;' src='{1}'/></td></tr>
<tr><td class='tdclass' colspan='1' style='width: 79px;'>&nbsp;&nbsp;Name</td> <td class='tdclass' colspan='3' style='width: 117px;'>: {2}</td></tr>
<tr><td class='tdclass' colspan='1' style='width: 88px;'>&nbsp;&nbsp;Designation</td> <td class='tdclass' colspan='3' style='width: 150px;'>: {6}</td></tr>


<tr><td class='tdclass' colspan='1' style=' width: 103px;'>&nbsp;&nbsp;D.O.B</td> <td class='tdclass' colspan='2' style='width: 77px;'>:{4}</td>
 <td colspan='3' rowspan='3' style=''> <img style='width: 68px;height: 30px;padding-left:0px;margin-top: 17px;' src='{11}'> </td> </tr>

<tr><td rowspan='1' class='tdclass' style=''>&nbsp;&nbsp;D.O.J</td><td rowspan='1' class='tdclass' style='width: 71px;'>:{8}</td></tr>
<tr><td class='tdclass' colspan='1' style='width: 79px;'>&nbsp;&nbsp;Contact</td> <td class='tdclass' colspan='2' style='width: 71px;'>:{5}</td></tr>
<tr><td class='tdclass' style='text-align:  right;padding-right: 17px;' colspan='4'>Principal</td></tr>
<tr><td colspan='4' style='height: 37px;text-align: center;'><table style='width: 100%;' border='0' cellspacing='0' cellpadding='0'></table>
<table><table>
<tr><td valign='top' style='text-align: center;font-family: Arial;text-transform:uppercase;font-size: 0.55em;font-weight: bold;/* padding-left: 3px; */height: auto;width: 231px;'>
<b style='color:  red;'>{7}</b></td></tr>
 </table></table>
", operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/LOGO.jpg")),
 MakeImageSrcData1(HttpContext.Current.Server.MapPath(studenturl)),  
Convert.ToString(dtnew.Rows[0]["Name"]).ToUpper(),
Convert.ToInt32(dtnew.Rows[0]["Id"]),

//Convert.ToString(dtnew.Rows[0]["DOB"]),
dobnew,
Convert.ToString(dtnew.Rows[0]["ContactNo"]),

Convert.ToString(dtnew.Rows[0]["post"]).ToUpper(),
Convert.ToString(dtnew.Rows[0]["Address"]),
Convert.ToString(dtnew.Rows[0]["Joining_Date"]),
DateTime.Now.ToString("dd/mm/yyyy"),
                    //Convert.ToString(dtnew.Rows[0]["Created_on"]),
Convert.ToString(dtnew.Rows[0]["Email"]),
operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Principal.jpg")));
                sb.Append("</td>");

                //previous method
//                sb.AppendFormat(@"<table style='width:222px;height:343px; border: 1px dotted black;padding:1px;' border='0'>
//                				<tr>
//                					
//                					<td style='text-align:left;'>
//                 <img style='width:180px;height:80px;' src='{12}'/>
//                					</td>
//                                        <td colspan='2' rowspan='7'><td colspan='2' rowspan='7'><td colspan='2' rowspan='7'><td colspan='2' rowspan='7'><td colspan='2' rowspan='7'></td><td style='font-size:70%;'> ADDRESS: </td><td colspan='2' style='font-size:70%;'>{7}</td>
//                				</tr>
//                			
//                				<tr>
//                					<td align='center' colspan='3'>
//                						<img style='width:65px;height:70px;' src='{1}'/>
//                				    </td>
//                				 <td colspan='2' style='font-size:70%;'>  Date Of Birth: <br />
//                                    
//                                    <br />  Tel. No: <br />
//                                    
//                                    <br /> Date Of Joining: </td><td style='font-size:70%;'> {4} <br /><br />
//                {5} 
//                
//                <br /><br /> {8}
//                </td>
//                </tr>
//                
//                <tr>
//                                                        <td colspan='2' align='center' style='font-size:70%;'>{2}</td>
//                                                         <td colspan='2' style='font-size:70%;'>  Date Of issue:</td>
//                                                </tr>
//                			
//                                <tr>
//                                    <td colspan='2' align='center' style='font-size:60%;'>DESIGNATION</td>
//                                        <td colspan='3' style='font-size:70%;'>  Valid Till: <br /></td><td></td>
//                                </tr>
//                
//                                        <tr>
//                                              <td colspan='2' align='center' style='font-size:70%;'>{6}</td>
//                
//                                                                                                                           
//                                                    </tr>
//                
//                                <tr></tr>
//                
//                                <tr><td colspan='3' style='text-align:center;'>
//                 <img style='width:200px;height:70px;' src='{11}'/></td>
//                
//                <td colspan='2' style='font-size:70%;'>  Blood Group:   <br /><br /> Email-id: <br /><br />
//                
//                Signature: <br /><br />Authorized Signatory:</td><td> {10}  <br /><br /> <br /><br /></td></tr>
//                				</table>
//                
//                ", operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/IRISHEADERICARD.jpg")),
//MakeImageSrcData1(HttpContext.Current.Server.MapPath(Convert.ToString(dtnew.Rows[0]["imagepath"]))),
//Convert.ToString(dtnew.Rows[0]["Name"]).ToUpper(),
//Convert.ToInt32(dtnew.Rows[0]["Id"]),

//Convert.ToString(dtnew.Rows[0]["DOB"]),
//Convert.ToString(dtnew.Rows[0]["ContactNo"]),

//Convert.ToString(dtnew.Rows[0]["post"]).ToUpper(),
//Convert.ToString(dtnew.Rows[0]["Address"]),
//Convert.ToString(dtnew.Rows[0]["Joining_Date"]),
//DateTime.Now.ToString("dd/mm/yyyy"),
//                    //Convert.ToString(dtnew.Rows[0]["Created_on"]),
//Convert.ToString(dtnew.Rows[0]["Email"]),

//operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Principal.jpg")),

//                operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/IRISHEADERICARD.jpg")));

//                sb.Append("</td>");
                if (xy == rt)
                {
                    sb.Append("</tr>");
                    rt = rt + 4;
                }
                if ((rp - 1) == xy)
                {
                    sb.Append("</Table>");
                    sb.Append("</div>");
                    //     sb.Append("</div>");
                    if (Convert.ToInt32(dtfiler.Rows.Count) > vs)
                    {
                        sb.Append("<p style='page-break-after:always; font-size: 0em;'></p>");
                        vs += 2;
                    }
                }
            }
            //using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/Admin/") + FileName + ".html", false))
            //{
            //    sw.WriteLine(sb);
            //    sw2.WriteLine(sb);

            //    sw.Close();
            //    sw2.Close();
            //    sb = null;

            //}

            using (StreamWriter sw2 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false))
            {
                //sw.WriteLine(sb);
                sw2.WriteLine(sb);

                //sw.Close();
                sw2.Close();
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