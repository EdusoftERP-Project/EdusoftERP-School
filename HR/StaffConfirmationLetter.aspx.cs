using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Data;
using System.Text;
using System.IO;
using System.Globalization;

public partial class HR_StaffConfirmationLetter : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["UserName"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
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
    public static string GetStaffDetails(string ID, string RadioVal)
    { 
        OperationClass operation = new OperationClass();
        string strResult = "";
        string sql = string.Empty;
        DataTable dt;
        try
        {
            if (RadioVal == "1")
            {
                sql = string.Format(@" Select a.*,b.* from tbl_HRStaffSalary a,tbl_HRLeave b where a.StaffSalaryID=b.StaffID and StaffSalaryID='{0}' 
and StaffSalaryID not in (Select distinct StaffID from tbl_HRStaffConfirmation)", ID);
            }
            else 
            {
                sql = string.Format(@"Select * from tbl_HRStaffConfirmation where StaffID='{0}'", ID);
                
            }
            dt = operation.GetTable4Command(sql);
            strResult = operation.ConvertDataTableTojSonString(dt);
        }
        catch (Exception acc) { 
        }
        return strResult;

    }


    [WebMethod]
    public static string InserUpdateConfirmation(List<string> ilist)
    {
        string strResult = "",insertStatement="",updatestatement="";
        OperationClass operation = new OperationClass();

        try
        {
            if (ilist[0] == "1")
            {

                insertStatement = string.Format(@"if not exists (Select * from tbl_HRStaffConfirmation where StaffId={26}) begin insert into tbl_HRStaffConfirmation
(StaffId,AnumSalary,Basic,HRA,Conveyance,Special,Travel,Medical,Phone,AddOther,GrossSalary,PF,ESI,ProTax,TDSIT,LIC,SubOther,TotalLess,NetSal,EL,
CL,ML,SL,DL,OL,TotalLeave,ConfirmationDate,
Con_AnumSalary,Con_Basic,Con_HRA,Con_Conveyance,Con_Special,Con_Travel,Con_Medical,Con_Phone,Con_AddOther,Con_GrossSalary,
Con_PF,Con_ESI,Con_ProTax,Con_TDSIT,Con_LIC,Con_SubOther,Con_TotalLess,Con_NetSal,Con_EL,Con_CL,Con_ML,Con_SL,Con_DL,Con_OL,Con_TotalLeave,CreatedOn,CreatedBy)
Select StaffId,AnumSalary,Basic,HRA,Conveyance,Special,Travel,Medical,Phone,AddOther,GrossSalary,PF,ESI,ProTax,TDSIT,LIC,SubOther,TotalLess,NetSal,EL,
CL,ML,SL,DL,OL,TotalLeave,'{28}',
{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},
{19},{20},{21},{22},{23},{24},{25},getDate(),{27}
from tbl_HRStaffSalary a,tbl_HRLeave b
where a.staffsalaryID=b.StaffID and StaffID={26} select 10 end else begin select -10 end", ilist[25],
ilist[17], ilist[1], ilist[2], ilist[3], ilist[4], ilist[5], ilist[6], ilist[7], ilist[8],//9
ilist[9], ilist[10], ilist[11], ilist[12], ilist[13], ilist[14], ilist[15], ilist[16], ilist[18], ilist[19], //19
ilist[20], ilist[21], ilist[22], ilist[23], ilist[24], ilist[25], ilist[26],HttpContext.Current.Session["UserID"],ilist[27]);//27


                strResult = operation.ExecuteScalar4Command(insertStatement);

                if (strResult == "10")
                {
                    //Updating tbl_HRStaffSalary
                    updatestatement = string.Format(@"if exists(Select * from tbl_HRStaffSalary where staffsalaryID={0})begin update tbl_HRStaffSalary
set AnumSalary={1},Basic={2},HRA={3},Conveyance={4},Special={5},Travel={6},Medical={7},Phone={8},AddOther={9},GrossSalary={10},PF={11},ESI={12},ProTax={13},TDSIT={14},
LIC={15},SubOther={16},TotalLess={17},NetSal={18},Modified_ON=getDate(),Modified_By={19} where staffsalaryID={0} select 10 end else begin select -10 end",
ilist[26], ilist[17], ilist[1], ilist[2], ilist[3], ilist[4], ilist[5], ilist[6], ilist[7], ilist[8], ilist[9], ilist[10], ilist[11], ilist[12], ilist[13], ilist[14],
ilist[15],ilist[16], ilist[18], HttpContext.Current.Session["UserID"]);

                    strResult = operation.ExecuteScalar4Command(updatestatement);

                    if (strResult == "10")
                    {
                        //Updating tbl_HRLeave
                        updatestatement = string.Format(@"if exists(Select * from tbl_HRLeave where StaffID={0})begin update tbl_HRLeave
set EL={1},CL={2},ML={3},SL={4},DL={5},OL={6},TotalLeave={7},Modified_ON=getDate(),Modified_By={8} where StaffID={0} select 10 end else begin select -10 end",
ilist[26], ilist[19], ilist[20], ilist[21], ilist[22], ilist[23], ilist[24], ilist[25],HttpContext.Current.Session["UserID"]);

                        strResult = operation.ExecuteScalar4Command(updatestatement);
                    }
                }

                
            }
            if (ilist[0] == "2")
            {
                //Updating tbl_HRStaffConfirmation
                updatestatement = string.Format(@"if exists(Select * from tbl_HRStaffConfirmation where 
StaffID={0} --and StaffID in (Select distinct StaffID from tbl_HRStaffIncrement)
)
begin update tbl_HRStaffConfirmation
set Con_AnumSalary={1},Con_Basic={2},Con_HRA={3},Con_Conveyance={4},Con_Special={5},Con_Travel={6},Con_Medical={7},Con_Phone={8},Con_AddOther={9},Con_GrossSalary={10},
Con_PF={11},Con_ESI={12},Con_ProTax={13},Con_TDSIT={14},Con_LIC={15},Con_SubOther={16},Con_TotalLess={17},Con_NetSal={18},Con_EL={19},Con_CL={20},Con_ML={21},
Con_SL={22},Con_DL={23},Con_OL={24},Con_TotalLeave={25},ModifiedON=getDate(),ModifiedBy={26} where StaffID={0} and 
StaffID not in (Select distinct StaffID from tbl_HRStaffIncrement) select 100 end else begin select -100 end",
ilist[26], ilist[17], ilist[1], ilist[2], ilist[3], ilist[4], ilist[5], ilist[6], ilist[7], ilist[8], ilist[9], ilist[10], ilist[11], ilist[12], ilist[13], ilist[14],
ilist[15], ilist[16], ilist[18], ilist[19], ilist[20], ilist[21], ilist[22], ilist[23], ilist[24], ilist[25],HttpContext.Current.Session["UserID"]);

                strResult = operation.ExecuteScalar4Command(updatestatement);

                if (strResult == "100")
                {
                    //Updating tbl_HRStaffSalary
                    updatestatement = string.Format(@"if exists(Select * from tbl_HRStaffSalary where staffsalaryID={0})begin update tbl_HRStaffSalary
set AnumSalary={1},Basic={2},HRA={3},Conveyance={4},Special={5},Travel={6},Medical={7},Phone={8},AddOther={9},GrossSalary={10},PF={11},ESI={12},ProTax={13},TDSIT={14},
LIC={15},SubOther={16},TotalLess={17},NetSal={18},Modified_ON=getDate(),Modified_By={19} where staffsalaryID={0} select 100 end else begin select -100 end",
ilist[26], ilist[17], ilist[1], ilist[2], ilist[3], ilist[4], ilist[5], ilist[6], ilist[7], ilist[8], ilist[9], ilist[10], ilist[11], ilist[12], ilist[13], ilist[14],
ilist[15], ilist[16], ilist[18], HttpContext.Current.Session["UserID"]);

                    strResult = operation.ExecuteScalar4Command(updatestatement);

                    if (strResult == "100")
                    {
                        //Updating tbl_HRLeave
                        updatestatement = string.Format(@"if exists(Select * from tbl_HRLeave where StaffID={0})begin update tbl_HRLeave
set EL={1},CL={2},ML={3},SL={4},DL={5},OL={6},TotalLeave={7},Modified_ON=getDate(),Modified_By={8} where StaffID={0} select 100 end else begin select -100 end",
ilist[26], ilist[19], ilist[20], ilist[21], ilist[22], ilist[23], ilist[24], ilist[25], HttpContext.Current.Session["UserID"]);

                        strResult = operation.ExecuteScalar4Command(updatestatement);
                    }
                }


            }

        }
        catch(Exception acc)
        {
        }
        return strResult;
    }


    [WebMethod]
    public static void CreateConfirmationLetter(string ID, string Date) 
    {
        StringBuilder sb = new StringBuilder();
        OperationClass operation = new OperationClass();
        try
        {
            DataTable orgdt = operation.GetTable4Command(string.Format(@"Select * from tblCompanyMaster where CompanyCode={0}", HttpContext.Current.Session["year"]));

            DataTable dt = operation.GetTable4Command(string.Format(@"Select Convert(varchar(10),b.Interview_Date,104) offer,b.*,a.* 
from tbl_HRStaffConfirmation a,tbl_HRInterviewMasternew b  where StaffID={0} and a.StaffID=b.ID ", ID));

            DateTime date1 = DateTime.ParseExact(Date, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            //string FormatedDate = date1.ToString("MMMM dd,yyyy");
            string FormatedDate = date1.ToString("dd/MM/yyyy");

            DateTime date11 = DateTime.ParseExact(dt.Rows[0]["ConfirmationDate"].ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
            string ConfirmationDate = date11.ToString("MMMM yyyy"); 

            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<Html><head>");
            sb.Append("<style type=\"text/css\">");
            sb.Append(".tdleft { border: solid 1px; border-left: none;}");
            sb.Append(".tdtop { border: solid 1px; border-top: none;}");
            sb.Append(".tdtopleft{border: solid 1px; border-left: none;border-top: none;}");
            sb.Append(".tdall{border: solid 1px;}");
            sb.Append(".tdbottomleft{border: solid 1px; border-bottom: none; border-left: none;}");

            sb.Append("</style>");
            sb.Append("</head>");

            sb.Append("<div style='font-size: 15.0px; font-family:Calibri; border: 0px; border-style: solid;' >");
            sb.Append("<div align='center' style='margin-bottom: 5px; margin-top: 5px; margin-right:10px;margin-left:10px;'>");
            sb.Append("<table border='0' cellSpacing='0' cellPadding='0' style='font-size:14.0pt;font-family:Book Antiqua;width:100%;background-image:url(" + MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/OECLOGOTrans1.png")) + ");background-repeat: no-repeat;background-position:center;'>");

            //sb.Append("<tr>");
            //sb.Append("<td style='align:left;text-align:left;' colspan='2'>" + orgdt.Rows[0]["trustname"] + "</td>");
            //sb.Append("</tr>");
            //sb.Append("<tr>");
            //sb.Append("<td style='align:left;text-align:left;' colspan='2'>" + orgdt.Rows[0]["CompanyName"] + "</td>");
            //sb.Append("</tr>");
            //sb.Append("<tr>");
            //sb.Append("<td style='align:left;text-align:left;'>" + orgdt.Rows[0]["Address"] + "</td>");
            //sb.Append("</tr>");

            //sb.Append("<tr>");
            //sb.Append("<td style='align:left;text-align:left;width:40%;'>" + orgdt.Rows[0]["Address"] + "</td>");
            //sb.Append("<td style='align:left;text-align:left;width:70%;'></td>");
            //sb.Append("</tr>");

            //sb.Append("<tr>");
            //sb.Append("<td style='align:left;text-align:left;' colspan='2'>Email: " + orgdt.Rows[0]["emailAddress"].ToString().ToLower() + "<br/>Phone: " + orgdt.Rows[0]["phonenumber"] + "</td>");
            //sb.Append("</tr>");
            sb.Append("</br>"); sb.Append("</br>"); sb.Append("</br>"); sb.Append("</br>"); sb.Append("</br>"); sb.Append("</br>"); sb.Append("</br>");
            sb.Append("<tr>");
            sb.Append("<td style='align:left;text-align:left;' colspan='2'>Date : " + FormatedDate + "<br/><br/></td>");
            sb.Append("</tr>");
            
            sb.Append("<tr>");
            string Names = operation.ExecuteScalar4Command(string.Format(@"select [dbo].[Arvind_InitCap]('{0}')", dt.Rows[0]["Name"]));
            sb.Append("<td style='align:left;text-align:left;' colspan='2'>" + Names + "</td>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            string Address = operation.ExecuteScalar4Command(string.Format(@"select [dbo].[Arvind_InitCap]('{0}')", dt.Rows[0]["Address"]));
            sb.Append("<td style='align:left;text-align:left;width:40%;''>" + Address + "</td>");
            sb.Append("<td style='align:left;text-align:left;width:70%;'></td>");
            sb.Append("</tr>");
            sb.Append("</br>");
            sb.Append("<tr>");
            sb.Append("<td style='align:center;text-align:center;font-weight:bold;' colspan='2'><u>LETTER OF CONFIRMATION</u></td>");
            sb.Append("</tr>");
            sb.Append("</br>");
            sb.Append("<tr>"); sb.Append("</br>");
            string[] StaffName = dt.Rows[0]["Name"].ToString().Split(' ');
            string Name = operation.ExecuteScalar4Command(string.Format(@"select [dbo].[Arvind_InitCap]('{0}')", StaffName[0]));
            sb.Append("<td style='align:left;text-align:left;text-transform:capitalize' colspan='2'>Dear " + Name + ",<br/><br/></td>");
            sb.Append("</tr>");
            sb.Append("</br>");
            sb.Append("<tr>");
            sb.Append("<td style='align:left;text-align:left;' colspan='2'><p>This has reference to your appointment letter dated " + dt.Rows[0]["offer"] + " appoint you as <span style='font-weight:bold;'>" + dt.Rows[0]["Post"] + "</span> effective " + dt.Rows[0]["offer"] + ".</p></td>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td style='align:left;text-align:left;' colspan='2'><br/></td>");
            sb.Append("</tr>");

            sb.Append("<tr>");
            sb.Append("<td style='align:left;text-align:left;' colspan='2'><p>We have reviewd your performance during the probation period and found you suitable and competent. We are pleased to confirm your services effective " + dt.Rows[0]["offer"] + " in the position of <span style='font-weight:bold;'>" + dt.Rows[0]["Post"] + "</span></p></td>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td style='align:left;text-align:left;' colspan='2'><br/></td>");
            sb.Append("</tr>");

            sb.Append("<tr>");
            sb.Append("<td style='align:left;text-align:left;' colspan='2'><p>Management is pleased to inform you that the recognition of your contribution, your anual CTC stands revised from Rs." + dt.Rows[0]["AnumSalary"] + "/- to Rs." + dt.Rows[0]["Con_AnumSalary"] + "/- with effect from 1<sup>st</sup>" + ConfirmationDate + ".</p><br/></td>");
            sb.Append("</tr>");

            sb.Append("<tr>");
            sb.Append("<td style='align:left;text-align:left;' colspan='2'><p>We are happy to have you as an integral part of our Institution</p><br/></td>");
            sb.Append("</tr>");

            sb.Append("<tr>");
            sb.Append("<td style='align:left;text-align:left;' colspan='2'><br/>Your sincerely<br>" + orgdt.Rows[0]["CompanyName"] + "<br/></td>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td style='align:left;text-align:left;' colspan='2'><br/><br/></td>");
            sb.Append("</tr>");

            sb.Append("<tr>");
            sb.Append("<td style='align:left;text-align:left;'><br/><br/><br/><br/>Authorised Signature </td>");
            //sb.Append("<td style='align:right;text-align:right;'>Authorised Signatory</td>");
            //sb.Append("</tr>");
            //sb.Append("<tr>");
            //sb.Append("<td style='align:left;text-align:left;' colspan='2'><br/><br/></td>");
            //sb.Append("</tr>");

            //sb.Append("<tr>");
            ////sb.Append("<td style='align:left;text-align:left;'>_______________________</td>");
            ////sb.Append("<td style='align:right;text-align:right;'>_______________________</td>");
            //sb.Append("</tr>");
            //sb.Append("<tr>");
            //sb.Append("<td style='align:left;text-align:left;' colspan='2'><br/></td>");
            //sb.Append("</tr>");

            sb.Append("</table>");
            sb.Append("</div>");
            sb.Append("</div>");

            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/ConfirmationLetter.html"));
            if (ff1.Exists)
                ff1.Delete();


            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/ConfirmationLetter.html"), false))
            {
                sw.Write(sb);
                sw.Close();
            }
        }
        catch (Exception acc)
        { 
        }
    }


    public static string MakeImageSrcData(string filename)
    {

        if (File.Exists(filename))
        {
            FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);
            byte[] filebytes = new byte[fs.Length];
            fs.Read(filebytes, 0, Convert.ToInt32(fs.Length));
            return "data:image/png;base64," +
              Convert.ToBase64String(filebytes, Base64FormattingOptions.None);
        }
        else
        {
            return null;
        }
    }



    [WebMethod]
    public static List<string> GetStaffName(string Name)
    {
        List<string> ilist = new List<string>();
        OperationClass op = new OperationClass();
        string FullName = string.Empty;
        string sql = string.Empty;
        DataTable dt;
        try
        {
            sql = string.Format(@"SELECT distinct a.Name, a.Gender, a.MarritalStatus,a.Email,a.ContactNo,a.Address,a.Education,a.Id as 'Staff_Id',a.Experience,a.Post
FROM tbl_HRInterviewMasternew a,tbl_HRSTaffnew b where a.Name like '{0}%' and a.ID=b.Staff_ID  and  isnull(iscancelled,0)!=1 ", Name);
            dt = op.GetTable4Command(sql);

            foreach (DataRow row in dt.Rows)
            {

                if (row["Gender"].ToString() == "1")
                {
                    // Male 
                    //FullName = "MR. " + row["Name"].ToString().ToUpper();
                    FullName = row["Name"].ToString().ToUpper();
                    ilist.Add(FullName + " | " + row["Address"].ToString() + " | " + row["ContactNo"].ToString() + " | "
                    + row["Email"].ToString() + " | " + row["Gender"].ToString() + " | " + row["MarritalStatus"].ToString() + " | " + row["Education"].ToString() + " | " + row["Staff_Id"].ToString() + " | " + row["Post"].ToString());
                }
                else
                {
                    // Female
                    if (row["MarritalStatus"].ToString() == "1")
                    {
                        // Married
                        //FullName = "MRS. " + row["Name"].ToString().ToUpper();
                        FullName = row["Name"].ToString().ToUpper();
                        ilist.Add(FullName + " | " + row["Address"].ToString() + " | " + row["ContactNo"].ToString() + " | "
                           + row["Email"].ToString() + " | " + row["Gender"].ToString() + " | " + row["MarritalStatus"].ToString() + " | " + row["Education"].ToString() + " | " + row["Staff_Id"].ToString() + " | " + row["Post"].ToString());
                    }
                    else
                    {
                        // Unmarried
                        //FullName = "MISS. " + row["Name"].ToString().ToUpper();
                        FullName = row["Name"].ToString().ToUpper();
                        ilist.Add(FullName + " | " + row["Address"].ToString() + " | " + row["ContactNo"].ToString() + " | "
                     + row["Email"].ToString() + " | " + row["Gender"].ToString() + " | " + row["MarritalStatus"].ToString() + " | " + row["Education"].ToString() + " | " + row["Staff_Id"].ToString() + " | " + row["Post"].ToString());
                    }
                }

            }
        }


        catch (Exception ex)
        {

        }
        return ilist;
    }



 

}