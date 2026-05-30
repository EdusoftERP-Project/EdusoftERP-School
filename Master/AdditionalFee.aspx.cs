using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Globalization;
using System.Net;
using System.IO;
using System.Diagnostics;
using System.Xml;
using System.Text.RegularExpressions;
using System.Threading;
using System.Text;


public partial class Master_StudentsMaster : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserName"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
        if (Session["Acadmicyear"] == null)
        {
            Response.Redirect("~/Master/CompanyMaster.aspx", false);
            return;
        }
        if (Session["Sname"] == null)
        {
            Response.Redirect("~/Master/OrganisationMaster.aspx", false);
            return;
        }
        if (!IsPostBack)
        {
            if (Request.QueryString["Formno"] != null)
            {
                if (ClientScript.IsStartupScriptRegistered("Ispostback") == false)
                    ClientScript.RegisterStartupScript(GetType(), "Ispostback", "javascript:onLoadQuerystring('" + Convert.ToString(Request.QueryString["Formno"]) + "');", true);
            }
        }
    }


    [WebMethod]
    public static List<BusinessEntities> bindfilldown()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass op = new OperationClass();
        string result = "";
        try
        {
            result = string.Format(@"select * from tblhandicap");
            DataTable dt = op.GetTable4Command(result);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rr in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.ID = Convert.ToInt32(rr["HandicapId"]);
                    business.Name = Convert.ToString(rr["HandicapType"]);
                    ilist.Add(business);
                }

            }
        }
        catch
        {
        }
        return ilist;
    }


    [WebMethod]
    public static List<BusinessEntities> GetExistingFormDetails(string FormNumber)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format(@"if not exists(select * from tblstudentmaster where 
ltrim(rtrim(lower(form_number)))=ltrim(rtrim(lower('{0}'))) and acadmic_year={1})
begin
select distinct receipt_no,a.batch_code,a.contact_no,a.email_id,surname,name,father_name,BatchCode,Form_Number,isnull(roll_number,0) roll_number,Convert(varchar,a.admissiondate,103)admissiondate,
convert(varchar,a.admission_date,103) admission_date,c.SchoolName from tbladmissionfeemaster a,tblbatchmaster b,tblschoolmaster c where 
convert(varchar,a.batch_code)=convert(varchar,b.batchcode) and a.Acadmic_Year={1} and isnull(iscancelled,0)=0
and ltrim(rtrim(lower(form_number)))=ltrim(rtrim(lower('{0}')))
end
else
begin
select -2 
end", FormNumber, HttpContext.Current.Session["Year"]);
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.RollNumber = Convert.ToInt32(row["Roll_Number"]);
                    bussiness.SurName = Convert.ToString(row["surname"]).ToLower() == "null" ? "" : Convert.ToString(row["surname"]);
                    bussiness.Name = Convert.ToString(row["name"]).ToLower() == "null" ? "" : Convert.ToString(row["name"]);
                    bussiness.FatherName = Convert.ToString(row["father_name"]).ToLower() == "null" ? "" : Convert.ToString(row["father_name"]);
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                    bussiness.ContactNo = Convert.ToString(row["contact_no"]);
                    bussiness.EmailAddress = Convert.ToString(row["email_id"] == DBNull.Value ? "0" : row["email_id"] == "NULL" ? "" : row["email_id"]);
                    bussiness.FormNumber = Convert.ToString(row["Form_Number"]);
                    bussiness.ReceiptNo = Convert.ToInt32(row["receipt_no"]);
                    bussiness.CreatedDate = Convert.ToString(row["admission_date"]);
                    bussiness.School = Convert.ToString(row["schoolname"]);
                    if (Convert.ToString(row["admissiondate"]) == "01/01/1900")
                    {
                        bussiness.size = "NULL";
                    }
                    else
                    {
                        bussiness.size = Convert.ToString(row["admissiondate"]);
                    }
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]


    public static List<string> GetSchoolCode(string SchoolName)
    {
        OperationClass op = new OperationClass();
        List<string> ilist = new List<string>();
        DataTable dt = new DataTable();
        string sql = "";
        try
        {
            sql = string.Format(@"select * from tblschoolmaster ");
            dt = op.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    ilist.Add(Convert.ToString(dr["SchoolName"]).ToUpper());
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
    public static string InsertupdateAdmissionForm(List<string> ilist)
    {
        string strResult = "Error", sqlDuplicate_chk_formno = "", find_Duplicate_form_number = "";

        OperationClass operationclass = new OperationClass();
        try
        {

            #region date ddmmyy to mmddyy
            DateTime datebirth = new DateTime();
            DateTime dateleave = new DateTime();
            DateTime datelc = new DateTime();
            if (ilist[11] != "null" && ilist[11] != "" && ilist[11] != "dd/MM/yyyy")
            {
                datebirth = DateTime.ParseExact(ilist[11], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[11] = datebirth.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[11] = null;
            }

            if (ilist[25] != "null" && ilist[25] != "" && ilist[25] != "dd/MM/yyyy")
            {
                datelc = DateTime.ParseExact(ilist[25], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[25] = datelc.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[25] = null;
            }

            if (ilist[64] != "NULL" && ilist[64] != "null" && ilist[64] != "" && ilist[64] != "dd/MM/yyyy")
            {
                datelc = DateTime.ParseExact(ilist[64], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[64] = datelc.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[64] = null;
            }
            if (ilist[26] != "null" && ilist[26] != "")
            {
                dateleave = DateTime.ParseExact(ilist[26], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[26] = dateleave.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[26] = null;
            }
            #endregion

            string insertstatement = "";
            string call = "";
            call = ilist[14] != "0" && ilist[14] != "" && ilist[15] != "0" && ilist[15] != "" && ilist[16] != "0" && ilist[16] != "" ? call = ilist[14] + "," + ilist[15] + "," + ilist[16] :
                           ilist[14] != "0" && ilist[14] != "" && ilist[15] != "0" && ilist[15] != "" && (ilist[16] == "0" || ilist[16] == "") ? call = ilist[14] + "," + ilist[15] :
                           ilist[14] != "0" && ilist[14] != "" && (ilist[15] == "0" || ilist[15] == "") && ilist[16] != "0" && ilist[16] != "" ? call = ilist[14] + "," + ilist[16] : "";


            if (ilist[29] == "1")
            {
                if (ilist[2].ToString().ToUpper().Trim() != "")//form no. duplicate checks
                {
                    sqlDuplicate_chk_formno = string.Format(@"if not exists(select * from tblstudentmaster where form_number='{0}'
and acadmic_year={1}) begin select -2 end else begin select 0 end", ilist[2], System.Convert.ToInt32(HttpContext.Current.Session["Year"]));
                    find_Duplicate_form_number = operationclass.ExecuteScalar4Command(sqlDuplicate_chk_formno);
                }
                Int32 RollNumber = Convert.ToInt32(ilist[31] == null ? "0" : ilist[31] == "" ? "0" : ilist[31]);

                //code by vicky
                string studentlogin = operationclass.ExecuteScalar4Command(string.Format(@"select (SUBSTRING(Name,1,2) + +  CONVERT(VARCHAR, DATEPART(mi,GETDATE()))+ +CONVERT(varchar,DATEPART(S,GETDATE()))++SUBSTRING(SurName,1,2)) AS 'PASSWORD' from tbladmissionfeemaster where form_number='{0}'", ilist[2]));

                if (find_Duplicate_form_number == "-2")
                {
                    insertstatement = string.Format(@"if not exists(select * from tblstudentmaster where Acadmic_year={31} and form_number='{2}' 
and rtrim(ltrim(lower(isnull(surname,''))))=rtrim(ltrim(lower('{3}'))) and rtrim(ltrim(lower(isnull(name,''))))=rtrim(ltrim(lower('{4}'))) 
and rtrim(ltrim(lower(isnull(Father_Name,''))))=rtrim(ltrim(lower('{5}'))))
begin
insert into tblstudentmaster(Form_Number,SurName,Name,Father_Name,Res_Address,Per_Address,Caste,Sub_Caste,Category,Birth_date,
Birth_Place,Gender,Self_Moblie_Number,Father_Mobile_number,Mother_Mobile_Number,Gr_Number,Mother_Name,Mother_Tounge,School_Name,Pass_Year,
Seat_No,Marks,LC_No,LC_Date,Leave_Date,Reason_Leaving,Remarks,Created_On,Created_By,Roll_Number,
acadmic_year,AadharCard,Father_Occupation,Mother_Occupation,Height,Weight,Email_Address,Father_Qualification,Mother_Qualification,Father_Office_Address,Mother_Office_Address,
Father_Email_Address,Mother_Email_Address,Religion,Pincode,City,First_Sibling_Name,First_Sibling_Std,First_Sibling_Relation,Second_Sibling_Name,Second_Sibling_Std,
Second_Sibling_Relation,Board,Medium,Std_Passed,ActivityID,Blood_Group,Nationality,imagepathF,imagepathM,logincode,HandicapId,Uid,Age,AdmissionDate)values
('{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}',
'{12}','{13}',{14},{15},{16},'{17}','{18}','{19}','{20}','{21}',
'{22}',{23},'{24}','{25}','{26}','{27}','{28}',getdate(),{29},{30},
{31},'{32}','{33}','{34}','{35}','{36}','{37}','{38}','{39}','{40}',
'{41}','{42}','{43}','{44}',{45},'{46}','{47}','{48}','{49}','{50}',
'{51}','{52}','{53}','{54}','{55}','{56}','{57}','{58}','{59}','{59}','{60}',{61},'{62}',{63},'{64}')
select @@identity end else begin select -2 end", ilist[0], ilist[1], ilist[2], ilist[3].Replace("'", "''"), ilist[4].Replace("'", "''"), ilist[5], ilist[6].Replace("'", "''"), ilist[7].Replace("'", "''"), ilist[8].ToUpper(), ilist[9], ilist[10], ilist[11],
ilist[12], ilist[13], Convert.ToInt64(Convert.ToString(ilist[14]) == "" ? "0" : ilist[14]), Convert.ToString(ilist[15] == null ? "0" : ilist[15] == "" ? "0" : ilist[15]),
Convert.ToString(ilist[16] == null ? "0" : ilist[16] == "" ? "0" : ilist[16]), ilist[17], ilist[18].ToUpper(), ilist[19], ilist[20], ilist[21],
ilist[22], Convert.ToString(ilist[23] == null ? "0" : ilist[23] == "" ? "0" : ilist[23]), ilist[24], ilist[25], ilist[26], ilist[27], ilist[28], Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[31], System.Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[32], ilist[33],//aadhar
ilist[34], Convert.ToString(ilist[35] == null ? "0" : ilist[35] == "" ? "0" : ilist[35]), ilist[36], ilist[37], ilist[38], ilist[39], ilist[40], ilist[41], ilist[42], ilist[43],
ilist[44], ilist[45], ilist[46], ilist[47], ilist[48], ilist[49], ilist[50], ilist[51], ilist[52], ilist[53],
ilist[54], ilist[55], ilist[56], ilist[57], ilist[58], ilist[59], studentlogin, ilist[61], ilist[62], ilist[63], ilist[64]);


                }
                else
                {
                    return "-2";
                }
            }
            else
            {
                insertstatement = string.Format(@"if not exists(select * from tblstudentmaster where   
form_number='{2}' and rtrim(ltrim(lower(isnull(surname,''))))=rtrim(ltrim(lower('{3}'))) and 
rtrim(ltrim(lower(isnull(name,''))))=rtrim(ltrim(lower('{4}'))) and 
rtrim(ltrim(lower(isnull(Father_Name,''))))=rtrim(ltrim(lower('{5}'))) and convert(varchar,Birth_date,103)='{11}' and
Student_Code!={56})
begin
update tblstudentmaster set
form_number='{2}', SurName='{3}',Name='{4}',Father_Name='{5}',Res_Address='{6}',Per_Address='{7}',Caste='{8}',Sub_Caste='{9}',
Category='{10}',Birth_date='{11}',Birth_Place='{12}',Gender='{13}',Self_Moblie_Number='{14}',Father_Mobile_number='{15}',
Mother_Mobile_Number='{16}',Gr_Number='{17}',Mother_Name='{18}',Mother_Tounge='{19}',School_Name='{20}',Pass_Year='{21}',
Seat_No='{22}',Marks='{23}',LC_No='{24}',LC_Date='{25}', Leave_Date='{26}',Reason_Leaving='{27}',Remarks='{28}',Modified_By='{29}', 
Modified_On=getdate(),AadharCard='{31}',Father_Occupation='{32}',Mother_Occupation='{33}',Height='{34}',Weight='{35}',
Email_Address='{36}',Father_Qualification='{37}',Mother_Qualification='{38}',Father_Office_Address='{39}',Mother_Office_Address='{40}',
Father_Email_Address='{41}',Mother_Email_Address='{42}',Religion='{43}',Pincode={44},City='{45}',First_Sibling_Name='{46}',
First_Sibling_Std='{47}',First_Sibling_Relation='{48}',Second_Sibling_Name='{49}',Second_Sibling_Std='{50}',Blood_Group='{57}',Nationality='{58}',imagepathF='{59}',imagepathM='{59}',
Second_Sibling_Relation='{51}',Board='{52}',Medium='{53}',Std_Passed='{54}',ActivityID='{55}',Uid='{60}',AdmissionDate='{61}' where Student_Code={56}                    
select {56} end else begin select -2 end",
                                    ilist[0], ilist[1], ilist[2], ilist[3].ToUpper().Replace("'", "''"), ilist[4].ToUpper().Replace("'", "''"), ilist[5].ToUpper(),
ilist[6].Replace("'", "''"), ilist[7].Replace("'", "''"),
ilist[8], ilist[9], ilist[10], ilist[11], ilist[12], ilist[13], Convert.ToInt64(Convert.ToString(ilist[14]) == "" ? "0" : ilist[14]), ilist[15], ilist[16], ilist[17], ilist[18], ilist[19],
ilist[20].Replace("'","''"), ilist[21], ilist[22], ilist[23], ilist[24], ilist[25], ilist[26], ilist[27], ilist[28],
Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[31],
ilist[32].ToUpper(), ilist[33].ToUpper(), ilist[34], ilist[35], ilist[36].ToUpper(), ilist[37].ToUpper(), ilist[38].ToUpper(),
ilist[39].ToUpper(), ilist[40].ToUpper(), ilist[41].ToUpper(), ilist[42],
ilist[43],
ilist[44].ToUpper(), ilist[45].ToUpper(), ilist[46].ToUpper(), ilist[47].ToUpper(), ilist[48].ToUpper(), ilist[49].ToUpper(),
ilist[50].ToUpper(),
ilist[51].ToUpper(), ilist[52].ToUpper(), ilist[53], ilist[54].ToUpper(), ilist[55].ToUpper(), ilist[56], ilist[30], ilist[57], ilist[58], ilist[59], ilist[62],ilist[64]);
            }
            strResult = operationclass.ExecuteScalar4Command(insertstatement);
            if (strResult != "-2")
            {
                operationclass.ExecuteScalar4Command(string.Format(@"update tbladmissionfeemaster set Applicant_type={0},surname='{2}',
name='{3}',father_name='{4}',admissiondate='{7}' where receipt_no='{1}' and acadmic_year={6}", strResult, ilist[1], ilist[3], ilist[4],
 ilist[5], ilist[17], HttpContext.Current.Session["Year"],ilist[64]));
                operationclass.ExecuteScalar4Command(string.Format(@"update tblCharitableEntry set Applicanttype='{0}' 
where form_no='{1}' and Acadmicyear={2}", strResult, ilist[2], Convert.ToInt32(HttpContext.Current.Session["year"])));
                //if (Convert.ToInt32(ilist[21]) == 1)
                //    addTOSessionMobile(call);
                //else
                //    addTOSessionMobile(ilist[60]);

            }
            
            DataTable dt = new DataTable();
            dt = operationclass.GetTable4Command(string.Format(@"select *,convert(varchar,a.AdmissionDate,103) Date,b.class_name from tblstudentmaster a,tbladmissionfeemaster b 
  where a.student_code={0} and a.acadmic_year={1} and  a.Form_Number=b.Form_Number", strResult, Convert.ToInt32(HttpContext.Current.Session["Year"])));
            HttpContext.Current.Session["Admission_form"] = dt;
        }
        catch (Exception ex)
        {
            return null;
        }
        return strResult;
    }

    [WebMethod]
    public static string Getstudentlogindetails(string StudentCode)
    {
        string strresult = "";
        OperationClass operation = new OperationClass();
        try
        {
            strresult = operation.ExecuteScalar4Command(string.Format(@"select logincode from tblstudentmaster where Student_Code={0}", StudentCode));
        }
        catch (Exception ex)
        {
        }
        return strresult;
    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingStudentDetails(string StudentCode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format(@"select distinct Student_Code,Form_Number,isnull(SurName,'') SurName,isnull(Name,'') name,
isnull(Father_Name,'') father_name,isnull(Res_Address,'') Res_Address,isnull(Per_Address,'') Per_Address,receipt_no=(select distinct receipt_no from tbladmissionfeemaster
where applicant_type='{0}' and acadmic_year={1}),
isnull(Caste,'') Caste,isnull(Sub_Caste,'') Sub_Caste,isnull(Category,'') Category,
isnull(convert(varchar,Birth_date,103),'') Birth_date,isnull(Birth_Place,'') Birth_Place,isnull(Gender,'') Gender,
isnull(Self_Moblie_Number,'') Self_Moblie_Number,isnull(Father_Mobile_number,'') Father_Mobile_number,isnull(Blood_Group,'') Blood_Group,
isnull(Mother_Mobile_Number,'') Mother_Mobile_Number,isnull(Gr_Number,'') Gr_Number,
isnull(Mother_Name,'') Mother_Name,isnull(Mother_Tounge,'') Mother_Tounge,isnull(Nationality,'') Nationality,
isnull(School_Name,'') School_Name,isnull(Pass_Year,'') Pass_Year,isnull(Seat_No,'') Seat_No,isnull(Marks,'') Marks,isnull(LC_No,'') LC_No,
isnull(convert(varchar,LC_Date,103),'') LC_Date,isnull(convert(varchar,Leave_Date,103),'') Leave_Date,
isnull(Reason_Leaving,'') Reason_Leaving,isnull(Remarks,'') Remarks,convert(varchar,a.created_on,103) created_on,
isnull(AadharCard,'') AadharCard,isnull(Father_Occupation,'') Father_Occupation,isnull(Mother_Occupation,'') Mother_Occupation,
isnull(Height,'') Height,isnull(Weight,'') Weight,isnull(Email_Address,'') Email_Address,isnull(Father_Qualification,'') Father_Qualification,
isnull(Mother_Qualification,'') Mother_Qualification,isnull(Father_Office_Address,'') Father_Office_Address,
isnull(Mother_Office_Address,'') Mother_Office_Address,isnull(Father_Email_Address,'') Father_Email_Address,
isnull(Mother_Email_Address,'') Mother_Email_Address,isnull(Religion,'')  Religion,isnull(Pincode,'') Pincode,isnull(City,'') City,
isnull(First_Sibling_Name,'') First_Sibling_Name,isnull(First_Sibling_Std,'')  First_Sibling_Std,isnull(First_Sibling_Relation,'')   First_Sibling_Relation,
isnull(Second_Sibling_Name,'') Second_Sibling_Name,isnull(Second_Sibling_Std,'') Second_Sibling_Std,isnull(Second_Sibling_Relation,'')  Second_Sibling_Relation,
isnull(Board,'') Board,isnull(Medium,'')  Medium,isnull(Std_Passed,'') Std_Passed,isnull(ActivityID,'') ActivityID,Uid,
case when Father_Mobile_number>9  then Father_Mobile_number else '' end 'Fatherno',case	 when Mother_Mobile_Number>9 then Mother_Mobile_Number else '' end 'Motherno',
case	 when Self_Moblie_Number>9 then Self_Moblie_Number else '' end 'Selfno',isnull(convert(varchar,AdmissionDate,103),'') AdmissionDate,age 
from tblstudentmaster a where Student_Code={0}",
StudentCode, Convert.ToInt32(HttpContext.Current.Session["year"]));
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();


                    bussiness.SurName = Convert.ToString(row["surname"]).ToLower() == "null" ? "" : Convert.ToString(row["surname"]).ToUpper();
                    bussiness.Name = Convert.ToString(row["name"]).ToLower() == "null" ? "" : Convert.ToString(row["name"]).ToUpper();
                    bussiness.FatherName = Convert.ToString(row["father_name"]).ToLower() == "null" ? "" : Convert.ToString(row["father_name"]).ToUpper();
                    bussiness.FormNumber = Convert.ToString(row["Form_Number"]).ToUpper();
                    bussiness.CreatedDate = Convert.ToString(row["created_on"]);
                    bussiness.LocalAddress = Convert.ToString(row["Res_Address"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Res_Address"]).ToUpper();
                    bussiness.NativeAddress = Convert.ToString(row["Per_Address"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Per_Address"]).ToUpper();
                    bussiness.ReceiptNo = Convert.ToInt32(row["receipt_no"]);
                    bussiness.BloodGroup = Convert.ToString(row["Blood_Group"]);
                    bussiness.Caste = Convert.ToString(row["Caste"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Caste"]).ToUpper();
                    bussiness.SubCaste = Convert.ToString(row["Sub_Caste"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Sub_Caste"]).ToUpper();
                    bussiness.Category = Convert.ToString(row["Category"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Category"]).ToUpper();
                    bussiness.BirthDate = Convert.ToString(row["Birth_date"]);
                    bussiness.BirthPlace = Convert.ToString(row["Birth_Place"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Birth_Place"]).ToUpper();
                    bussiness.Gender = Convert.ToString(row["Gender"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Gender"]).ToUpper();
                    bussiness.SelfMobile = Convert.ToString(row["Self_Moblie_Number"] == "NULL" ? "" : row["Self_Moblie_Number"]);
                    bussiness.FatherMobile = Convert.ToString(row["Father_Mobile_number"] == "NULL" ? "" : row["Father_Mobile_number"]);
                    bussiness.MotherMobile = Convert.ToString(row["Mother_Mobile_Number"] == "NULL" ? "" : row["Mother_Mobile_Number"]);
                    bussiness.GRNumber = Convert.ToString(row["Gr_Number"]);

                    string sph = "", fph = "", mph = "", call = "";

                    sph = Convert.ToString(row["Selfno"] == "" ? "0" : row["Selfno"] == null ? "0" : row["Selfno"]);
                    fph = Convert.ToString(row["Fatherno"] == "" ? "0" : row["Fatherno"] == null ? "0" : row["Fatherno"]);
                    mph = Convert.ToString(row["Motherno"] == "" ? "0" : row["Motherno"] == null ? "0" : row["Motherno"]);

                    call = sph != "0" && fph != "0" && mph != "0" ? call = sph + "," + fph + "," + mph :
                           sph != "0" && fph != "0" && mph == "0" ? call = sph + "," + fph :
                           sph != "0" && fph == "0" && mph != "0" ? call = sph + "," + mph :
                           sph == "0" && fph != "0" && mph != "0" ? call = fph + "," + mph : sph;
                    bussiness.Source = call;
                    bussiness.MotherName = Convert.ToString(row["Mother_Name"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Mother_Name"]).ToUpper();
                    bussiness.MotherTongue = Convert.ToString(row["Mother_Tounge"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Mother_Tounge"]).ToUpper();
                    bussiness.strClass1 = Convert.ToString(row["Nationality"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Nationality"]).ToUpper();

                    bussiness.School = Convert.ToString(row["School_Name"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["School_Name"]).ToUpper();
                    bussiness.PassYear = Convert.ToString(row["Pass_Year"] == "NULL" ? "" : row["Pass_Year"]);
                    bussiness.SeatNumber = Convert.ToString(row["Seat_No"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Seat_No"]).ToUpper();
                    bussiness.Marks = Convert.ToString(row["Marks"] == "NULL" ? "" : row["Marks"]);
                    bussiness.LCNumber = Convert.ToString(row["LC_No"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["LC_No"]).ToUpper();
                    bussiness.LCDate = Convert.ToString(row["LC_Date"]) == "01/01/1900" ? "" : Convert.ToString(row["LC_Date"]);
                    bussiness.LeaveDate = Convert.ToString(row["Leave_Date"]) == "01/01/1900" ? "" : Convert.ToString(row["Leave_Date"]);
                    bussiness.LeaveReason = Convert.ToString(row["Reason_Leaving"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Reason_Leaving"]).ToUpper();
                    bussiness.Remarks = Convert.ToString(row["Remarks"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Remarks"]).ToUpper();

                    bussiness.Remark1 = Convert.ToString(row["AadharCard"]) == "NULL" ? "" : Convert.ToString(row["AadharCard"]) == "null" ? "" : Convert.ToString(row["AadharCard"]);
                    bussiness.FatherOccupation = Convert.ToString(row["Father_Occupation"]) == "null" ? "" : Convert.ToString(row["Father_Occupation"]) == "NULL" ? "" : Convert.ToString(row["Father_Occupation"]);
                    bussiness.MotherOccupation = Convert.ToString(row["Mother_Occupation"]) == "null" ? "" : Convert.ToString(row["Mother_Occupation"]);
                    //bussiness.Height = Convert.ToString(row["Height"] == "NULL" ? "" : row["Height"] == "null" ? "" : row["Height"]);
                    bussiness.Height = Convert.ToString(row["Height"]) == "null" ? "" : Convert.ToString(row["Height"]);
                    bussiness.Weight = Convert.ToString(row["Weight"]) == "null" ? "" : Convert.ToString(row["Weight"]) == "NULL" ? "" : Convert.ToString(row["Weight"]);
                    bussiness.EmailAddress = Convert.ToString(row["Email_Address"]) == "NULL" ? "" : Convert.ToString(row["Email_Address"]) == "null" ? "" : Convert.ToString(row["Email_Address"]);

                    bussiness.Father_Qualification = Convert.ToString(row["Father_Qualification"] == "NULL" ? "" : row["Father_Qualification"] == "null" ? "" : row["Father_Qualification"]).ToUpper();
                    bussiness.Mother_Qualification = Convert.ToString(row["Mother_Qualification"] == "NULL" ? "" : row["Mother_Qualification"] == "null" ? "" : row["Mother_Qualification"]).ToUpper();
                    bussiness.Father_Office_Address = Convert.ToString(row["Father_Office_Address"] == "NULL" ? "" : row["Father_Office_Address"] == "null" ? "" : row["Father_Office_Address"]).ToUpper();
                    bussiness.Mother_Office_Address = Convert.ToString(row["Mother_Office_Address"] == "NULL" ? "" : row["Mother_Office_Address"] == "null" ? "" : row["Mother_Office_Address"]).ToUpper();
                    bussiness.Father_Email_Address = Convert.ToString(row["Father_Email_Address"] == "NULL" ? "" : row["Father_Email_Address"] == "null" ? "" : row["Father_Email_Address"]).ToUpper();
                    bussiness.Mother_Email_Address = Convert.ToString(row["Mother_Email_Address"] == "NULL" ? "" : row["Mother_Email_Address"] == "null" ? "" : row["Mother_Email_Address"]).ToUpper();
                    bussiness.Religion = Convert.ToString(row["Religion"]) == "null" ? "" : Convert.ToString(row["Religion"]);
                    bussiness.City = Convert.ToString(row["City"]) == "null" ? "" : Convert.ToString(row["City"]);
                    bussiness.Pincode = Convert.ToString(row["Pincode"]) == "null" ? "" : Convert.ToString(row["Pincode"]);

                    bussiness.First_Sibling_Name = Convert.ToString(row["First_Sibling_Name"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["First_Sibling_Name"]).ToUpper();
                    bussiness.First_Sibling_Std = Convert.ToString(row["First_Sibling_Std"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["First_Sibling_Std"]).ToUpper();
                    bussiness.First_Sibling_Relation = Convert.ToString(row["First_Sibling_Relation"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["First_Sibling_Relation"]).ToUpper();
                    bussiness.Second_Sibling_Name = Convert.ToString(row["Second_Sibling_Name"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Second_Sibling_Name"]).ToUpper();
                    bussiness.Second_Sibling_Std = Convert.ToString(row["Second_Sibling_Std"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Second_Sibling_Std"]).ToUpper();
                    bussiness.Second_Sibling_Relation = Convert.ToString(row["Second_Sibling_Relation"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Second_Sibling_Relation"]).ToUpper();

                    bussiness.Board = Convert.ToString(row["Board"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Board"]).ToUpper();
                    bussiness.Medium = Convert.ToString(row["Medium"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Medium"]).ToUpper();
                    bussiness.StdPassed = Convert.ToString(row["Std_Passed"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Std_Passed"]).ToUpper();
                    bussiness.ActivityID = Convert.ToString(row["ActivityID"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["ActivityID"]).ToUpper();
                    bussiness.Uid = Convert.ToString(row["Uid"] == DBNull.Value ? "0" : row["Uid"]);
                    bussiness.StuAge = Convert.ToInt32(row["age"] == DBNull.Value ? 0 : row["age"]);
                    bussiness.Date = Convert.ToString(row["AdmissionDate"]);
                    ilist.Add(bussiness);


                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> Getstudent(string Name)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = "";
            if (Name != "" && Name != "null")
                sql = string.Format(@"select distinct student_code, a.student_code,a.name,a.father_name,a.surname,a.form_number,c.BatchCode,b.class_name,roman_keyword+'/'+b.division 'std'
from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c, tblclassmaster d where b.class_name = c.batch_for and 
b.division=d.division and 
convert(varchar,a.student_Code)=applicant_type and b.acadmic_year=c.acadmic_year and b.acadmic_year={1} and c.batch_for=d.class_name and b.class_name=d.class_name
and b.class_name=d.class_name and isnull(iscancelled,0)=0 and (a.surname like '{0}%' or a.name like '{0}%' or student_code like '{0}%') order by a.name,batchCode", Name,
Convert.ToInt32(HttpContext.Current.Session["Year"]));
            else
                sql = string.Format("select * from tblstudentmaster order by surName asc");
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.ID = Convert.ToInt32(row["student_code"]);
                    bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
                    bussiness.FatherName = Convert.ToString(row["Father_Name"]).ToUpper();
                    bussiness.SurName = Convert.ToString(row["surName"]).ToUpper();
                    bussiness.FormNumber = Convert.ToString(row["Form_Number"]).ToUpper();
                    bussiness.BatchCode = Convert.ToString(row["std"]).ToUpper();
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static string GetDateinWords(string Dates)
    {

        OperationClass opration = new OperationClass();
        string words = "";
        try
        {
            Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
            DateTime dt4 = DateTime.Parse(Dates);
            words = DateToText(dt4, true);
        }
        catch (Exception ex)
        {
        }
        return words;
    }

    public static string DateToText(DateTime dt, bool isUK)
    {
        string[] ordinals =
        {
           "First","Second","Third","Fourth","Fifth","Sixth","Seventh","Eighth","Ninth","Tenth","Eleventh","Twelfth","Thirteenth","Fourteenth","Fifteenth",
           "Sixteenth","Seventeenth","Eighteenth","Nineteenth","Twentieth","Twenty First","Twenty Second","Twenty Third","Twenty Fourth", 
           "Twenty Fifth","Twenty Sixth","Twenty Seventh","Twenty Eighth","Twenty Ninth","Thirtieth","Thirty First"
        };
        int day = dt.Day;
        int month = dt.Month;
        int year = dt.Year;
        DateTime dtm = new DateTime(1, month, 1);
        string date;
        if (isUK)
        {
            date = ordinals[day - 1] + " of " + dtm.ToString("MMMM") + " " + NumberToText(year, true);
        }
        else
        {
            date = dtm.ToString("MMMM") + " " + ordinals[day - 1] + " " + NumberToText(year, false);
        }

        return date;
    }

    public static string NumberToText(int number, bool isUK)
    {
        if (number == 0) return "Zero";
        string and = isUK ? "and " : ""; // deals with UK or US numbering
        if (number == -2147483648) return "Minus Two Billion One Hundred " + and +
        "Forty Seven Million Four Hundred " + and + "Eighty Three Thousand " +
        "Six Hundred " + and + "Forty Eight";
        int[] num = new int[4];
        int first = 0;
        int u, h, t;
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        if (number < 0)
        {
            sb.Append("Minus ");
            number = -number;
        }
        string[] words0 = { "", "One ", "Two ", "Three ", "Four ", "Five ", "Six ", "Seven ", "Eight ", "Nine " };
        string[] words1 = { "Ten ", "Eleven ", "Twelve ", "Thirteen ", "Fourteen ", "Fifteen ", "Sixteen ", "Seventeen ", "Eighteen ", "Nineteen " };
        string[] words2 = { "Twenty ", "Thirty ", "Forty ", "Fifty ", "Sixty ", "Seventy ", "Eighty ", "Ninety " };
        string[] words3 = { "Thousand ", "Million ", "Billion " };
        num[0] = number % 1000;           // units
        num[1] = number / 1000;
        num[2] = number / 1000000;
        num[1] = num[1] - 1000 * num[2];  // thousands
        num[3] = number / 1000000000;     // billions
        num[2] = num[2] - 1000 * num[3];  // millions
        for (int i = 3; i > 0; i--)
        {
            if (num[i] != 0)
            {
                first = i;
                break;
            }
        }
        for (int i = first; i >= 0; i--)
        {
            if (num[i] == 0) continue;
            u = num[i] % 10;              // ones
            t = num[i] / 10;
            h = num[i] / 100;             // hundreds
            t = t - 10 * h;               // tens
            if (h > 0) sb.Append(words0[h] + "Hundred ");
            if (u > 0 || t > 0)
            {
                if (h > 0 || i < first) sb.Append(and);
                if (t == 0)
                    sb.Append(words0[u]);
                else if (t == 1)
                    sb.Append(words1[u]);
                else
                    sb.Append(words2[t - 2] + words0[u]);
            }
            if (i != 0) sb.Append(words3[i - 1]);
        }
        return sb.ToString().TrimEnd();
    }

    [WebMethod]
    public static string newaddTOSessionMobile(string AdmissionFormNo, string StudentCode)
    {
        string result = "";
        OperationClass operation = new OperationClass();
        try
        {
            string SMSUSER = ConfigurationManager.AppSettings["SMSUSER"].ToString();//"signumitechnology123@gmail.com";// use sender’s email id here..

            string SMSPWD = ConfigurationManager.AppSettings["SMSPWD"].ToString(); //"signum123"; // sender password here…

            string username = ConfigurationManager.AppSettings["SMSID"].ToString();

            DataTable dtadmissiondetail = operation.GetTable4Command(string.Format(@"select (Name+' '+ Father_Name+' '+Surname) as Name,Class_Name,Total_Fee, Fee_Paid
from tbladmissionfeemaster where Applicant_type='{0}'", StudentCode));
            string studentfatherno = operation.ExecuteScalar4Command(string.Format(@"select Father_Mobile_number from tblstudentmaster where Student_Code={0}", StudentCode));
            if (studentfatherno != "0")
            {
                result = "100";
            }
            else
            {
                result = "101";
            }
            //string url = string.Format(@"http://mainadmin.dove-sms.com/sendsms.jsp?user=" + username + "&password=" + password + "&mobiles={0}&sms={1}&senderid=" + userid + "", txtContactNo.Text, txtmessage.Text);
            string msg1 = "Your Admission has been done in standard " + dtadmissiondetail.Rows[0]["Class_Name"] + ",Your Name " + dtadmissiondetail.Rows[0]["Name"] + " and You have paid " + dtadmissiondetail.Rows[0]["Fee_Paid"] + " from Total Amount " + dtadmissiondetail.Rows[0]["Total_Fee"] + " .";
            //msg1 = Regex.Replace(msg1, @"\r\n", @"%0A");
            string msg2 = studentfatherno;
            msg2 = Regex.Replace(msg2, @"\r\n", @"%0A");
            msg2 = Regex.Replace(msg2, @" ", @"");
            string url = string.Format(@"http://sms1.businesslead.co.in:/sendSMS?username=Signum&message=" + msg1 + "&sendername=" + SMSUSER + "&smstype=TRANS&numbers=" + msg2 + "&apikey=f59a7478-c64e-4c16-b00e-8f156db38d39");

            //     string url = string.Format(@"http://mainadmin.dove-sms.com/sendsms.jsp?&username=" + SMSUSER + "&password=" + SMSPWD + "&sendername=" + username + "&mobileno=" + msg2 + "&message=" + msg1);
            //Response.Redirect(url);
            string msg;

            //if ((!(string.IsNullOrEmpty(data))))
            //{
            //    MakeRequest(url, out msg);

            //    if (msg == "")
            //    {

            //        msg = "Message Send Sucessfully!!";
            //    }
            //}
        }
        catch (Exception ex)
        {
            Console.WriteLine("StartSending0", ex.Message);
        }
        return result;
    }
    public static void MakeRequest(string url, out string msg)
    {
        // Stopwatch timer = new Stopwatch();
        msg = "";
        System.IO.StreamReader respBody = default(System.IO.StreamReader);
        System.Net.HttpWebRequest fr = default(System.Net.HttpWebRequest);
        string str = "";

        Xml xml = new Xml();

        fr = (System.Net.HttpWebRequest)System.Net.HttpWebRequest.Create(url);


        try
        {
            if ((fr.GetResponse().ContentLength > 0))
            {
                respBody = new System.IO.StreamReader(fr.GetResponse().GetResponseStream());
                while (!respBody.EndOfStream)
                {
                    str = respBody.ReadToEnd();

                }

                XmlDocument xdoc = new XmlDocument();
                xdoc.LoadXml(str);

                XmlNode MyNode = xdoc.SelectSingleNode("smslist/error/error-description");
                msg = MyNode.InnerXml;
                respBody.Close();
            }
            else
            {
                msg = "Error Please Enter Valid Phone number and Message";
            }


        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);

        }
    }





    [WebMethod]
    public static string AdmissionForm()
    {
        try
        {
            OperationClass op = new OperationClass();
            Master_StudentsMaster ms = new Master_StudentsMaster();
            DataTable dt = (DataTable)HttpContext.Current.Session["Admission_form"];
            ms.createAdmissionForminHtml(dt, "Admissionform", "Admission Form", 0);
        }
        catch (Exception ex)
        {
            throw;
        }
        return "success";
    }
    public void createAdmissionForminHtml(DataTable dt, string Filename, string HeaderName, Int32 MinusColumn)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            string ctr = "";
            string words = "";
            if (Convert.ToString(dt.Rows[0]["Category"]).ToUpper() != "OPEN")
            {
                ctr = "YES";
            }
            else
            {
                ctr = "NO";
            }

            Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
            DateTime dt4 = DateTime.Parse(Convert.ToString(dt.Rows[0]["Birth_date"]));
            words = DateToText(dt4, true);
            OperationClass operation = new OperationClass();
            DataTable dtimage = operation.GetTable4Command(string.Format(@"select imagepath from tbladmissionfeemaster where acadmic_year={0} and applicant_type='{1}'", Convert.ToInt32(HttpContext.Current.Session["Year"]), dt.Rows[0]["Student_code"]));
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11px; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            string schoolname = string.Format("select * from tblcompanymaster where Isselected=1");
            DataTable dtschool = new DataTable();
            dtschool = operation.GetTable4Command(schoolname);
            string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");
            sb.Append("<Table border='0' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='width:100%; font-family:Calibri; background:white;'>");
            sb.Append("<Tr><Td align='right' rowspan='4' style='margin:0px;width:160px;'>");
            sb.Append("<center><img style='width:160px; margin:0px; height:120px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></center></td>");
            sb.Append("<td><table style='width:100%'><tr><td align='left'style='font-size:30pt'><strong>&emsp;" + dtschool.Rows[0]["CompanyName"] + "</strong></td></tr>");
            sb.Append("<tr><td align='left' style='font-size:12pt;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + Address + "</td></tr>");
            sb.Append("<tr><td align='left' style='font-size:12pt;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;Phone:" + dtschool.Rows[0]["phonenumber"] + "</td></tr>");
            sb.Append("<tr><td align='left'style='font-size:16pt;'><span style='background-color: '>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;<b>Application For Admission</b></td></tr></table></td>");
            sb.Append("</tr></table>");
            sb.Append("<Table border='0' style='width:100%'>");
            sb.Append(@"<tr><td><table style='width:100%;' border='0'><tr><td style='width:20%; font-size:18pt'>Form No.</td><td style='width:25%; font-size:18pt'>: " + dt.Rows[0]["Form_Number"] + "</td><td style='width:10%;font-size:18pt'>G.R. No.</td><td style='width:25%;font-size:18pt'>: " + dt.Rows[0]["Gr_Number"] + "</td></tr><tr><td style='font-size:18pt;'>Surname</td><td colspan='3' style='width:25%;font-size:18pt'>: " + dt.Rows[0]["SurName"] + "</td></tr><tr><td style='font-size:18pt;'>Name Of pupil</td><td style='width:25%; font-size:18pt'>: " + dt.Rows[0]["Name"] + "</td></tr><tr><td style='font-size:18pt;'>Father's Name </td><td style='width:25%; font-size:18pt'>: " + dt.Rows[0]["Father_Name"] + "</td></tr><tr><td style='font-size:18pt;'>Mother's Name </td><td style='width:25%; font-size:18pt'>: " + dt.Rows[0]["Mother_name"] + "</td></tr><tr><td style='font-size:18pt;'>Religion</td><td style='width:25%; font-size:18pt'>: " + dt.Rows[0]["Religion"] + "</td><td style='font-size:18pt;'>Caste</td><td style='width:25%; font-size:18pt'>: " + dt.Rows[0]["Caste"] + "</td></tr></table></td><td align='right'><center><img style='width:120px; margin:0px; height:150px;'src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath(Convert.ToString(dtimage.Rows[0]["imagepath"]))) + "\"/></center></td>");
            sb.Append("</tr>");
            sb.Append("<tr><td  COLSPAN='5' style='height:10px'></td></tr><tr><th COLSPAN='5' style='font-size:18pt;border: 1px solid black;border-radius: 5px'><center>BIRTH CERTIFICATE OR LEAVING IS COMPULSORY AT THE TIME OF ADMISSION</center></th></tr>");
            sb.Append(@"<tr><td colspan='5' style='width:12pt;'><center>(Are you a member of the Scheduled Caste or Tribe of Classified as backward Class by the State Government?)</center></td></tr>");
            sb.Append("</table>");
            sb.Append("<table  style='width:100%; border='0''>");
            sb.Append("<tr><td style='width:40%;font-size:18pt'>Answer 'Yes' or 'No'<td><td style='font-size:18pt;'>: " + ctr + "</td></tr>");

            sb.Append("<tr><td style='font-size:18pt;'>If 'Yes' State Particulars</td>");
            if (ctr == "YES")
            {
                sb.Append("<td><td style='font-size:18pt;'>: " + dt.Rows[0]["Category"] + "</td></tr>");
            }
            else
            {
                sb.Append("<td><td style='font-size:18pt;'>:Open</td></tr>");
            }
            sb.Append("<tr><td style='font-size:18pt;'>Date Of Birth in words<td><td style='font-size:18pt;'>: " + words + "</td></tr>");
            sb.Append("<tr><td style='font-size:18pt;'>Place of Birth<td><td style='font-size:18pt;'>: " + Convert.ToString(dt.Rows[0]["Birth_Place"]).ToUpper() + "</td></tr>");
            sb.Append("<tr><td style='font-size:18pt;'>Age as on the date of Admission<td><td style='font-size:18pt;'>: " + dt.Rows[0]["Age"] + "</td></tr>");
            sb.Append("<tr><td style='font-size:18pt;'>Last School attended<td><td style='font-size:18pt;'>: " + Convert.ToString(dt.Rows[0]["School_Name"]).ToUpper() + "</td></tr>");
            sb.Append("<tr><td style='font-size:18pt;'>Name and local address of the Parent or Guardian<td><td style='font-size:18pt;'>: " + Convert.ToString(dt.Rows[0]["Res_Address"]).ToUpper() + "</td></tr>");
            sb.Append("<tr><td style='font-size:18pt;'><td><td style='font-size:18pt;'>: " + Convert.ToString(dt.Rows[0]["City"]).ToUpper() + ", Pincode:" + dt.Rows[0]["Pincode"] + "</td></tr>");
            //sb.Append("<tr><td style='font-size:16pt;'><td><td>: __________________________________________________________________________</td></tr>");
            //sb.Append("<tr><td style='font-size:16pt;'><td><td>: __________________________________________________________________________</td></tr>");
            //sb.Append("<tr><td style='font-size:16pt;'><td><td>: __________________________________________________________________________</td></tr>");
            sb.Append("<tr><td style='font-size:18pt;'>Occupation of the Parents or Guardian<td><td style='font-size:18pt;'>: " + Convert.ToString(dt.Rows[0]["Father_Occupation"]).ToUpper() + "</td></tr>");
            sb.Append("<tr><td style='font-size:18pt;'>Qualification of Parent or Guardian<td><td style='font-size:18pt;'>: " + Convert.ToString(dt.Rows[0]["Father_Qualification"]).ToUpper() + "</td></tr>");
            sb.Append("<tr><td style='font-size:18pt;'>Permanent address of the parent or guardian<td><td style='font-size:18pt;'>:" + Convert.ToString(dt.Rows[0]["Per_Address"]).ToUpper() + "</td></tr>");
            //sb.Append("<tr><td style='font-size:16pt;'><td><td>: __________________________________________________________________________</td></tr>");
            //sb.Append("<tr><td><td><td>: __________________________________________________________________________</td></tr>");
            sb.Append("<tr><td></td></tr>");
            sb.Append("<tr><td style='font-size:18pt;'>Contact Numbers<td><td style='font-size:18pt;'>:(Res.) " + dt.Rows[0]["Self_Moblie_Number"] + "&emsp;(Mob) " + dt.Rows[0]["Father_Mobile_Number"] + "</td></tr>");

            sb.Append("</table>");

            sb.Append("___________________________________________________________________________________________________________________________________________________________________________________________________");
            sb.Append("</br>");
            sb.Append("</br>");
            sb.Append("</br>");

            if (dt.Rows[0]["class_name"] == "")
            {
                sb.Append(@"<div style='font-size:18pt'>Please admit my son/daughter/wards in Std.___________of your School 
I heare by certify that the above mentioned particulars are true and I agree to abide by the rules of the school as contained
in the School calender.</div>");
            }
            else {
                sb.Append(@"<div style='font-size:18pt'>Please admit my son/daughter/wards in Std. '"+dt.Rows[0]["class_name"] +"'of your School I heare by certify that the above mentioned particulars are true and I agree to abide by the rules of the school as contained in the School calender.</div>");
            }
            sb.Append("</br>");
            sb.Append("</br>");
            sb.Append("</br>");
            sb.Append("</br>");
            sb.Append("</br>");
            sb.Append("</br>");
            sb.Append("</br>");
            sb.Append("</br>");
            sb.Append("</br>");
           

           // string DATE = dt.Rows[0]["AdmissionDate"].ToString();
           //string  date2 = DateTime.ParseExact(DATE, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
           // if (DATE != null)
           // {
           //     string date1 = DATE.d
           // }


            sb.Append(@"<table><tr><td style='font-size:14pt'>Date:" + dt.Rows[0]["Date"] + "&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;Signature of the Parent/Guardian</td></tr></table>");
            sb.Append("</br>");
            sb.Append("</br>");
            sb.Append("</br>");
            sb.Append("</br>");
            sb.Append("</br>");
            sb.Append("</br>");
            sb.Append("</br>");
            sb.Append("</br>");
            sb.Append("</br>");
            sb.Append("</br>");
            sb.Append("</br>");
            sb.Append("</br>");
            sb.Append("</br>");

            sb.Append("<p style='text-align:right;padding-right:5px;font-size:14pt'><strong>" + dtschool.Rows[0]["CompanyName"] + "</strong></p>");


            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + Filename + ".xls");
            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Filename + ".html");
            if (ff.Exists)
                ff.Delete();
            if (ff1.Exists)
                ff1.Delete();

            //StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls", false);
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Filename + ".html", false);
            StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + Filename + ".html", false);
            sw.WriteLine(sb);
            sw.Close();

            sw1.WriteLine(sb);
            sw1.Close();
            sb = null;


        }
        catch (Exception ex)
        {

        }
    }
}