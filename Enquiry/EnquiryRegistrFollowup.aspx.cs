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
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Xml.Linq;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;
using System.Net.Mail;
using System.Data.SqlClient;
using System.Text.RegularExpressions;

public partial class ENQUIRY_EnquiryRegistrFollowup : System.Web.UI.Page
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

        if (Request.Files.Count > 0 && Request.Form["action"] != null && Request.Form["action"] == "uploadDocument")
        {

            HttpPostedFile file = Request.Files[0];

            string fileName = Path.GetFileName(file.FileName);

            string newDriveUrl = OperationClass.UploadFileToGoogleDriveFromStream(
                file.InputStream,
                fileName,
                "EdusoftERP/Enquiry"
            );

            string json = "{ \"msg\":\"Success\", \"url\":\"" + newDriveUrl + "\", \"fileName\":\"" + fileName + "\" }";

            Response.Clear();
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();

        }

        if (!IsPostBack)
        {
            int AdStatus = 5;//for all data 

            if (!string.IsNullOrEmpty(Request.QueryString["value"]))
            {
                int.TryParse(Request.QueryString["value"], out AdStatus);
            }

            ScriptManager.RegisterStartupScript(this,this.GetType(),"LoadExistingDetails","fnGetExistingdetails('" + AdStatus.ToString() + "');",true);
        }
    }

    [WebMethod]
    public static string InsertEnquiryData(List<string> ilist,List<Dictionary<string,object>> follouplist)
    {
        string strResult = string.Empty;
        string qry = "";
        string date1 = "";
        string dob1 = "";
        DateTime dtDate, dtDob;
        OperationClass operation = new OperationClass();

        try
        {
            ilist = ilist.Select(x => x == null ? "" : x.Replace("'", "''")).ToList();

            if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
                operation.AcadmicYear();

            if (!string.IsNullOrWhiteSpace(ilist[0]))
            {
                dtDate = DateTime.ParseExact(ilist[0], "dd/MM/yyyy", CultureInfo.InvariantCulture);
                date1 = dtDate.ToString("MM/dd/yyyy");
            }

            if (!string.IsNullOrWhiteSpace(ilist[5]))
            {
                dtDob = DateTime.ParseExact(ilist[5], "dd/MM/yyyy", CultureInfo.InvariantCulture);
                dob1 = dtDob.ToString("MM/dd/yyyy");
            }

            //string confirm = ilist[26] == "1" ? "1" : "0";
            string confirm = string.IsNullOrEmpty(ilist.ElementAtOrDefault(26))? "0": ilist[26];
            string userId = HttpContext.Current.Session["UserID"].ToString();
            string acadYear = HttpContext.Current.Session["Year"].ToString();

            string enqId = ilist.Count > 21 ? ilist[21] : "0";

            string classId = ilist[41];

            if (string.IsNullOrEmpty(enqId) || enqId == "0")
            {

                string followupColumn = "", followupvalue = "";
                for (int i = 0; i < follouplist.Count; i++)
                {
                    var folloup = follouplist[i];
                   
                        followupColumn += string.Format(@",FollowUPDate{0},Stu_Comment{0}",i==0?"":(1+i).ToString()); followupvalue += string.Format(@",'{0}','{1}'", folloup["followDate"], folloup["comment"]);
                   
                }
                // NEW INSERT
                qry = string.Format(@"
                    IF NOT EXISTS (
                        SELECT 1 FROM EnquiryRegistration 
                        WHERE Stu_Name = '{0}' AND Stu_ContactNo = '{1}'
                    )
                    BEGIN
                        INSERT INTO EnquiryRegistration
                        (
                            Date, Stu_Name, Father_Name, Stu_Surname, Mother_Name, EnquryFrom,
                            gender, Stu_Standard, Stu_DOB, Stu_School, Stu_Age, Stu_ContactNo,
                            Stu_AlternateNo, Stu_Address, AdmissionConfirm,Acadmic_year, Created_By,
                            Created_On, IsUpdate, form_fee,reference, Form_Number, UserId,
                            Stu_AadharNo, Addharcard,Stu_AddressProof,Stu_BirthCertificate, Stu_LastScoolMarkSheet,  StuOccupation,EmailID,
                            FeeExplain , AgeCriteria , DocExplain , FollowUpExplain ,Teacher_id ,CLASS_ID {37},
                            PreSchoolLocated,schoolState,Hous_FlatNo,Stu_Address2,Aria,PinCode,Stu_Undertaking,Class_id
                        )
                        VALUES
                        (
                            '{2}', '{0}', '{3}', '{4}', '{5}', '{18}',
                            '{6}', '{8}', '{7}', '{10}', '{9}', '{1}',
                            '{13}', '{12}', '{19}', {20}, '{21}',
                            GETDATE(), 1, '{16}', '{14}', '{17}', '{22}',
                            '{11}','{23}', '{24}', '{25}', '{26}', '{27}', '{28}',
                            '{29}', '{30}', '{31}', '{32}', '{34}','{35}' {36},
                            '{38}','{39}', '{40}', '{41}', '{42}', '{43}', '{44}'
                        )
                        SELECT @@IDENTITY
                    END
                    ELSE
                    BEGIN
                        SELECT -2
                    END",
                    ilist[1], ilist[12], date1, ilist[2], ilist[3], ilist[4]   //5
                    , ilist[7], dob1, ilist[6], ilist[8], ilist[9], ilist[11]   //11
                    , ilist[13], ilist[14], ilist[15], ilist[16], ilist[17], ilist[18]   //17
                    , ilist[19], confirm, acadYear, userId, userId, ilist[22],   //23
                    ilist[23], ilist[24], ilist[25], ilist[10], ilist[27],  //28
                    ilist[28], ilist[29], ilist[30], ilist[31], ilist[32], ilist[33] ?? "0", classId  //35
                    , followupvalue, followupColumn,
                    ilist[34], ilist[35], ilist[36], ilist[37], ilist[38], ilist[39], ilist[40]  //44
                );
            }
            else
            {

                string followupColumn = "";
                for (int i = 0; i < follouplist.Count; i++)
                {
                    var folloup = follouplist[i];

                    followupColumn += string.Format(@",FollowUPDate{0}='{1}',Stu_Comment{0}='{2}'", i == 0 ? "" : (1 + i).ToString(), folloup["followDate"], folloup["comment"]); 

                }
                // UPDATE EXISTING
                qry = string.Format(@"
                    IF EXISTS (SELECT 1 FROM EnquiryRegistration WHERE Enq_Id = '{0}')
                    BEGIN
                        UPDATE EnquiryRegistration
                        SET Date = '{1}', Stu_Name = '{2}', Father_Name = '{3}',
                            Stu_Surname = '{4}', Mother_Name = '{5}', EnquryFrom = '{6}',
                            gender = '{7}', Stu_Standard = '{8}', Stu_DOB = '{9}',
                            Stu_School = '{10}', Stu_Age = '{11}', Stu_ContactNo = '{12}',
                            Stu_AlternateNo = '{13}', Stu_Address = '{14}', 
                            AdmissionConfirm = '{16}', form_fee = '{17}', reference = '{18}',
                            Form_Number = '{19}', Stu_AadharNo = '{20}', 
                            Addharcard = '{22}', Stu_BirthCertificate = '{24}', 
                            Stu_LastScoolMarkSheet = '{25}',   Stu_AddressProof= '{23}', StuOccupation = '{26}',
                            IsUpdate = 1, Modified_On = GETDATE(), Modified_By = '{21}',EmailID='{27}',
                            FeeExplain='{28}' , AgeCriteria='{29}' , DocExplain='{30}' , FollowUpExplain='{31}' , Teacher_id='{33}' ,CLASS_ID='{34}' {35},
                            PreSchoolLocated='{36}',schoolState='{37}',Hous_FlatNo='{38}',Stu_Address2='{39}',Aria='{40}',PinCode='{41}',Stu_Undertaking='{42}'
                        WHERE Enq_Id = '{0}'
                        SELECT '{0}'
                    END
                    ELSE
                    BEGIN
                        SELECT -2
                    END",
                    enqId, date1, ilist[1], ilist[2], ilist[3], ilist[4], ilist[19],    //6
                    ilist[7], ilist[6], dob1, ilist[9], ilist[8], ilist[12],    //12
                    ilist[14], ilist[13], ilist[16], confirm, ilist[17], ilist[15], //18
                    ilist[18], ilist[11], userId, ilist[22], ilist[23], ilist[24], ilist[25], ilist[10], ilist[27], //27
                    ilist[28], ilist[29], ilist[30], ilist[31], ilist[32], ilist[33]??"0" , classId, followupColumn, //35
                    ilist[34], ilist[35], ilist[36], ilist[37], ilist[38], ilist[39], ilist[40] //42
                );
            }

            strResult = operation.ExecuteScalar4Command(qry);

            if (!string.IsNullOrEmpty(strResult) && strResult != "-2")
            {
                qry = string.Format("select * from EnquiryRegistration where Enq_Id={0}", strResult);
                DataTable dt = operation.GetTable4Command(qry);
                HttpContext.Current.Session["save"] = dt;
            }
        }
        catch (Exception ex)
        {
            strResult = "error: " + ex.Message;
        }

        return strResult;
    }

    [WebMethod]
    public static string getdestionation()
    {
        string strresult = string.Empty;
        OperationClass op = new OperationClass();

        //string result = string.Format(@"select distinct Class_Name , id AS ID from Enquiryclass 
        //    where Acadmic_Year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
        string result = string.Format(@"select distinct Class as Class_Name , Class_id AS ID,ID as IDs from tblDOBMaster 
            where AcademicYear={0} order by IDs", Convert.ToInt32(HttpContext.Current.Session["Year"]));
        DataTable dt = op.GetTable4Command(result);

        JavaScriptSerializer serializer = new JavaScriptSerializer();
        List<Dictionary<string, object>> tableRows = new List<Dictionary<string, object>>();

        Dictionary<string, object> row;
        foreach (DataRow dr in dt.Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn col in dt.Columns)
            {
                row.Add(col.ColumnName, dr[col]);
            }
            tableRows.Add(row);
        }
        strresult = serializer.Serialize(tableRows);
        return strresult;
    }

    [WebMethod]
    public static List<BusinessEntities> DisplayFeesRegistration(int ID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        string con = "";
        if(ID==0 || ID == 1 || ID == 2)
        {
            con = "and AdmissionConfirm="+ ID +"";
        }
        //CROSS APPLY (SELECT TOP 1 v.Stu_Comment FROM(VALUES(1, a.Stu_Comment), (2, a.Stu_Comment2), (3, a.Stu_Comment3), (4, a.Stu_Comment4), (5, a.Stu_Comment5)) v(SeqNo, Stu_Comment) WHERE ISNULL(v.Stu_Comment, '') <> '' ORDER BY v.SeqNo DESC) x  
        try
        {
            string sql = string.Format(@"select Enq_Id,convert(varchar,Date,103) as Date,Stu_Name,gender,Stu_Standard,Convert(varchar,Stu_DOB,103)as Stu_DOB,Stu_School,Stu_Age,Father_Name as Parent_Name,Stu_ContactNo,Stu_Address,CASE WHEN ISNULL(Stu_Comment5 COLLATE SQL_Latin1_General_CP1_CI_AS, '') <> '' THEN Stu_Comment5 COLLATE SQL_Latin1_General_CP1_CI_AS WHEN ISNULL(Stu_Comment4 COLLATE SQL_Latin1_General_CP1_CI_AS, '') <> '' THEN Stu_Comment4 COLLATE SQL_Latin1_General_CP1_CI_AS
WHEN ISNULL(Stu_Comment3 COLLATE SQL_Latin1_General_CP1_CI_AS, '') <> '' THEN Stu_Comment3 COLLATE SQL_Latin1_General_CP1_CI_AS
WHEN ISNULL(Stu_Comment2 COLLATE SQL_Latin1_General_CP1_CI_AS, '') <> '' THEN Stu_Comment2 COLLATE SQL_Latin1_General_CP1_CI_AS
WHEN ISNULL(Stu_Comment  COLLATE SQL_Latin1_General_CP1_CI_AS, '') <> '' THEN Stu_Comment  COLLATE SQL_Latin1_General_CP1_CI_AS ELSE ''END AS Stu_Comment, AdmissionConfirm,Stu_AadharNo,Addharcard,StuOccupation,Stu_AddressProof,Stu_BirthCertificate,Stu_LastScoolMarkSheet,case when isnull(AdmissionConfirm,0)=1 then 'Admission' when isnull(AdmissionConfirm,0)=2 then 'Rejected' when isnull(AdmissionConfirm,0)=0 then 'Open' end as AdmissionConfirm,isnull(AdmissionConfirm,0) as Advalue,EmailID,Aria from EnquiryRegistration a " +
                "where Acadmic_year ={0} {1} order by Enq_id desc", Convert.ToInt32(HttpContext.Current.Session["Year"]), con);

            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.Enqid = Convert.ToInt32(row["Enq_Id"]);
                    business.EnqDate = Convert.ToString(row["Date"]);
                    business.EnyStuName = Convert.ToString(row["Stu_Name"]).ToUpper();
                    if (string.IsNullOrEmpty(Convert.ToString(row["gender"])))
                    {
                        business.Access = "UNKNOWN";
                    }
                    else if (Convert.ToString(row["gender"]) == "1")
                    {
                        business.Access = "BOY";
                    }
                    else
                    {
                        business.Access = "GIRL";
                    }
                    business.Stdand = Convert.ToString(row["Stu_Standard"]);
                    business.StuDob = Convert.ToString(row["Stu_DOB"]);
                    business.StuSchool = Convert.ToString(row["Stu_School"]).ToUpper();
                    business.StuAge = string.IsNullOrEmpty(Convert.ToString(row["Stu_Age"])) ? 0 : Convert.ToInt32(row["Stu_Age"]);
                    business.ParentName = Convert.ToString(row["Parent_Name"]).ToUpper();
                    business.ContactNo = Convert.ToString(row["Stu_ContactNo"]);
                    business.StuAddress = Convert.ToString(row["Aria"]).ToUpper();
                    business.StuComment = Convert.ToString(row["Stu_Comment"]).ToUpper();
                    business.StuAadharNo = Convert.ToString(row["Stu_AadharNo"]);
                    business.Addharcard_Proof = Convert.ToString(row["Addharcard"]);
                    business.StuOccupation = Convert.ToString(row["StuOccupation"]);
                    business.Stu_AddressProof = Convert.ToString(row["Stu_AddressProof"]);
                    business.Stu_BirthCertificate = Convert.ToString(row["Stu_BirthCertificate"]);
                    business.Stu_LastScoolMarkSheet = Convert.ToString(row["Stu_LastScoolMarkSheet"]);
                    business.Confirm = Convert.ToString(row["AdmissionConfirm"]);

                    business.StuAddmissionConfirm = Convert.ToInt32(row["Advalue"]);
                    business.Email = Convert.ToString(row["EmailID"]);
                    //if (Convert.ToInt32(row["Advalue"]) == 1)
                    //{
                    //    business.Confirm = "Yes";
                    //}
                    //else
                    //{
                    //    business.Confirm = "No";
                    //}

                    ilist.Add(business);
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
    public static object GetExistingExpencesDetailsUpdate(int Enq_Id)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        List<object> folowup = new List<object>();
        OperationClass opration = new OperationClass();
        string AY = Convert.ToString(HttpContext.Current.Session["Year"]);
        try
        {
            string[] para = { "@E_ID", "@AY"};
            string[] value = {Enq_Id.ToString(), AY };
            DataTable dt = opration.GetTable("sk_ExistingFolloRPData", para, value);

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.Enqid = Convert.ToInt32(row["Enq_Id"]);
                    business.EnqDate = Convert.ToString(row["Date"]);
                    business.EnyStuName = Convert.ToString(row["Stu_Name"]).ToUpper();
                    business.SurName = Convert.ToString(row["Stu_Surname"]).ToUpper();
                    business.MotherName = Convert.ToString(row["Mother_Name"]).ToUpper();
                    business.EnquiryFor = Convert.ToString(row["EnquryFrom"]);
                    business.FormNumber = Convert.ToString(row["Form_Number"]);
                    business.StuGender = string.IsNullOrEmpty(Convert.ToString(row["gender"])) ? 0 : Convert.ToDecimal(row["gender"]);
                    business.Stdand = Convert.ToString(row["Stu_Standard"]);
                    business.StuDob = Convert.ToString(row["Stu_DOB"]);
                    business.StuSchool = Convert.ToString(row["Stu_School"]).ToUpper();
                    business.StuAge = string.IsNullOrEmpty(Convert.ToString(row["Stu_Age"])) ? 0 : Convert.ToInt32(row["Stu_Age"]);
                    business.ParentName = Convert.ToString(row["Parent_Name"]).ToUpper();
                    business.ContactNo = Convert.ToString(row["Stu_ContactNo"]);
                    business.StuAddress = Convert.ToString(row["Stu_Address"]).ToUpper();
                    
                    business.StuAddmissionConfirm = string.IsNullOrEmpty(Convert.ToString(row["AdmissionConfirm"])) ? 0 : Convert.ToInt32(row["AdmissionConfirm"]);
                    business.StuAadharNo = Convert.ToString(row["Stu_AadharNo"]);
                    business.Addharcard_Proof = Convert.ToString(row["Addharcard"]);
                    business.StuOccupation = Convert.ToString(row["StuOccupation"]);
                    business.Stu_AddressProof = Convert.ToString(row["Stu_AddressProof"]);
                    business.Stu_BirthCertificate = Convert.ToString(row["Stu_BirthCertificate"]);
                    business.Stu_LastScoolMarkSheet = Convert.ToString(row["Stu_LastScoolMarkSheet"]);
                    business.Unifomrsize = Convert.ToString(row["Stu_Undertaking"]);

                    business.MotherMobile = Convert.ToString(row["Stu_AlternateNo"]);
                    business.Reference = Convert.ToString(row["reference"]);
                    business.Confirm = Convert.ToString(row["AdmissionConfirm"]);

                    business.StuAddmissionConfirm = Convert.ToInt32(row["Advalue"]);
                    business.Email = row["EmailID"] == DBNull.Value ? "" : Convert.ToString(row["EmailID"]);

                    business.Phone= Convert.ToInt32(row["FeeExplain"]);
                    business.PhoneData = Convert.ToInt32(row["AgeCriteria"]);
                    business.FaxData = Convert.ToInt32(row["DocExplain"]);
                    business.Fax = Convert.ToInt32(row["FollowUpExplain"]);
                    
                    business.SrNo= Convert.ToInt32(row["Teacher_id"]);

                    business.studPerAddress = Convert.ToString(row["Stu_Address2"]);
                    business.Answer = Convert.ToString(row["Aria"]);
                    business.Pincode = Convert.ToString(row["PinCode"]);
                    business.LocalAddress = Convert.ToString(row["PreSchoolLocated"]);
                    business.state = Convert.ToString(row["schoolState"]);
                    business.HandicapId = Convert.ToString(row["Hous_FlatNo"]);
                    business.ClassFor = Convert.ToString(row["Class_id"]);


                    //business.N= Convert.ToString(row["FollowUPDate2"]);
                    //business.P= Convert.ToString(row["FollowUPDate3"]);
                    //business.Q= Convert.ToString(row["FollowUPDate4"]);
                    //business.R= Convert.ToString(row["FollowUPDate5"]);

                    //business.StuComment = Convert.ToString(row["Stu_Comment"]).ToUpper();
                    //business.Date = Convert.ToString(row["FollowUPDate"]);
                    //business.option_A= Convert.ToString(row["Stu_Comment2"]);
                    //business.option_B= Convert.ToString(row["FollowUPDate5"]);
                    //business.option_c= Convert.ToString(row["FollowUPDate5"]);
                    //business.option_D= Convert.ToString(row["FollowUPDate5"]);


                    ilist.Add(business);
                }

                
                for (int i = 0; i < 5; i++)
                {
                    if(dt.Rows[0]["FollowUPDate" + (i == 0 ? "" : (1 + i).ToString()) + ""].ToString()!="")
                    folowup.Add(new { FollowUPDate= dt.Rows[0]["FollowUPDate"+ (i == 0 ? "" : (1 + i).ToString()) + ""].ToString(),
                    Stu_Comment = dt.Rows[0]["Stu_Comment" + (i == 0 ? "" : (1 + i).ToString()) + ""].ToString()
                    });
                }
            }
        }
        catch (Exception ex)
        {
            return null;
        }
        return new { ilist = ilist, folowup= folowup };
    }

    [WebMethod]
    public static List<BusinessEntities> getformfee(string batch)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass op = new OperationClass();
        try
        {
            string statement = string.Format(@"select * from tblformfee where standard='{0}'", batch);
            DataTable dt = op.GetTable4Command(statement);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.AccountId = Convert.ToInt32(row["form_fee"]);
                    ilist.Add(business);
                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static void viewfile()
    {
        DataTable dtto = (DataTable)(HttpContext.Current.Session["save"]);
        string FileName = "Enquiry";
        string HearderName = "Enquiry Registration";
        Int32 MinusColumn = 0;
        StringBuilder sb = new StringBuilder();
        OperationClass operation = new OperationClass();
        string school = string.Format(@"select * from tblcompanymaster where isselected=1");
        DataTable dt = operation.GetTable4Command(school);

        sb.Append(string.Format(@"<html>
<table border='0' style='text-align:center;' align='center'>
<tr><td>&nbsp;</td></tr>
<tr><td align='center'>{0}</td></tr>
<tr><td align='center'>{1}</td></tr>
<tr><td>&nbsp;</td></tr>
</table>
</br>
<table border='0' style='text-align:center;' align='center'>
<tr>
<td align='left'>Receipt No</td><td>:</td><td></td><td style='width:150px;' align='left'>{2}</td>
<td align='left'>Date</td><td>:</td><td></td><td align='left'>{3}</td>
</tr>
<tr>
<td align='left'>Name</td><td>:</td><td></td><td align='left'>{4}</td>
<td align='left'>Parent Name</td><td>:</td><td></td><td align='left'>{5}</td>
</tr>
<tr><td>&nbsp;</td></tr>
<tr><td>&nbsp;</td></tr>
<tr><td>&nbsp;</td></tr>
<tr>
<td align='left'>Admin</td><td></td><td></td><td align='left'></td>
<td align='left'></td><td></td><td></td><td align='left'>Signature</td>
</tr>
</table>
</html>",
            Convert.ToString(dt.Rows[0]["companyname"]),
            Convert.ToString(dt.Rows[0]["Address"]),
            Convert.ToInt32(dtto.Rows[0]["Enq_Id"]),
            Convert.ToString(dtto.Rows[0]["date"]),
            Convert.ToString(dtto.Rows[0]["Stu_Name"]),
            Convert.ToString(dtto.Rows[0]["Father_Name"]),
            HttpContext.Current.Session["UserID"]));

        string userFolder = HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]);
        if (!Directory.Exists(userFolder))
            Directory.CreateDirectory(userFolder);

        string filePath = HttpContext.Current.Server.MapPath("../reportfiles/") + "/" + FileName + ".html";
        FileInfo ff1 = new FileInfo(filePath);
        if (ff1.Exists)
            ff1.Delete();

        StreamWriter sw = new StreamWriter(filePath, false);
        sw.WriteLine(sb.ToString());
        sw.Close();
    }

    //[WebMethod]
    //public static List<Dictionary<string, object>> getstandardbyDate(string Date)
    //{
    //    List<Dictionary<string, object>> ilist = new List<Dictionary<string, object>>();
    //    OperationClass operation = new OperationClass();

    //    try
    //    {
    //        string sql = string.Format(@"
    //        SELECT class 
    //        FROM tblDOBMaster 
    //        WHERE StartDate <= CONVERT(datetime, '{0}', 103) 
    //        AND EndDate >= CONVERT(datetime, '{0}', 103)",Date);

    //        DataTable dt = operation.GetTable4Command(sql);

    //        foreach (DataRow row in dt.Rows)
    //        {
    //            var obj = new Dictionary<string, object>();

    //            obj["ClassFor"] = Convert.ToString(row["class"]);

    //            ilist.Add(obj);
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        throw; // DEBUG ke liye
    //    }

    //    return ilist;
    //}

    [WebMethod]
    public static List<Dictionary<string, object>> getstandardbyDate(string Date)
    {
        List<Dictionary<string, object>> ilist = new List<Dictionary<string, object>>();
        OperationClass operation = new OperationClass();

        string selectedClass = "";
        string selectedClassId = "";

        string sqlSelected = string.Format(@"
        SELECT TOP 1 class, class_id
        FROM tblDOBMaster
        WHERE StartDate <= CONVERT(datetime, '{0}', 103)
          AND EndDate >= CONVERT(datetime, '{0}', 103)
        ORDER BY ID DESC", Date);

        DataTable dtSelected = operation.GetTable4Command(sqlSelected);

        if (dtSelected.Rows.Count > 0)
        {
            selectedClass = dtSelected.Rows[0]["class"].ToString();
            selectedClassId = dtSelected.Rows[0]["class_id"].ToString();
        }

        string sqlAll = "SELECT DISTINCT class, class_id,id FROM tblDOBMaster ORDER BY id";
        DataTable dtAll = operation.GetTable4Command(sqlAll);

        foreach (DataRow row in dtAll.Rows)
        {
            var obj = new Dictionary<string, object>();
            obj["ClassFor"] = row["class"].ToString();
            obj["Classid"] = row["class_id"].ToString();
            obj["SelectedClass"] = selectedClass;
            obj["SelectedClassId"] = selectedClassId;
            ilist.Add(obj);
        }

        return ilist;
    }

    [WebMethod]
    public static int SendAdmissionLinkOnEmail(string emailId)
    {
        try
        {
            OperationClass OP = new OperationClass();
            string AY = Convert.ToString(HttpContext.Current.Session["Year"]);

            string[] para = { "@EmailID", "@AY" };
            string[] value = { emailId, AY };
            DataTable dt = OP.Arvind_Returndt("sk_SendedEmail", para, value);

            if (dt == null || dt.Rows.Count == 0)
                return 0;

            string senderID = Convert.ToString(dt.Rows[0]["SenderID"]);
            string senderPassword = Convert.ToString(dt.Rows[0]["NetworkCredPassword"]);
            int smtpPort = Convert.ToInt32(dt.Rows[0]["smtpPort"]);
            string smtpHost = Convert.ToString(dt.Rows[0]["smtpHost"]);
            string to = emailId.Trim();
            string subj = Convert.ToString(dt.Rows[0]["subject"]);
            string body = Convert.ToString(dt.Rows[0]["BodyMsg"]);

            using (SmtpClient smtp = new SmtpClient())
            {
                smtp.Host = smtpHost;
                smtp.Port = smtpPort;
                smtp.EnableSsl = true;
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new System.Net.NetworkCredential(senderID, senderPassword);
                smtp.Timeout = 30000;

                using (MailMessage message = new MailMessage(senderID, to, subj, body))
                {
                    MailAddress bcc = new MailAddress(Convert.ToString(dt.Rows[0]["Bcc"]).Trim());
                    message.Bcc.Add(bcc);
                    smtp.Send(message);
                }
            }

            return 1;
        }
        catch (Exception)
        {
            return 0;
        }
    }

    [WebMethod]
    public static string getsee(string whatsappno)
    {
        string sendMessage = "";
        string sql = "";
        string enqId = "";

        OperationClass OP = new OperationClass();

        try
        {
            string stuWhatsappNo = Convert.ToString(whatsappno ?? "").Trim();
            stuWhatsappNo = stuWhatsappNo.Replace("\r\n", "").Replace(" ", "");

            if (!string.IsNullOrEmpty(stuWhatsappNo) && !stuWhatsappNo.StartsWith("+91"))
            {
                stuWhatsappNo = "+91" + stuWhatsappNo;
            }

            object yearObj = HttpContext.Current.Session["Year"];
            object academicYearObj = HttpContext.Current.Session["acadmicyear"];
            object schoolNameObj = HttpContext.Current.Session["Sname"];

            if (yearObj == null)
                return "";

            sql = OP.ExecuteScalar4Command(string.Format(
                "SELECT Enq_id FROM EnquiryRegistration WHERE Stu_ContactNo = '{0}' and Acadmic_year={1} ",
                whatsappno.Trim(), yearObj
            ));
            enqId = Convert.ToString(sql);

            DataTable dt = OP.GetTable4Command(string.Format(
                @"SELECT TOP 1 UserName, UserID, Mobile, class_name AS ClassName, class_ID AS ClassID, EmailID
              FROM tblstudentuser
              WHERE Mobile = '{0}' AND acadmic_year = {1}
              ORDER BY UserID DESC",
                whatsappno, yearObj
            ));

            if (dt == null || dt.Rows.Count == 0)
                return "";

            string url = "demo1.edusofterp.co.in/StudentDetails/Onlineadmission.aspx?UserID=" + HttpUtility.UrlEncode(dt.Rows[0]["UserName"].ToString().ToUpper()) +
                         "&Mobile=" + HttpUtility.UrlEncode(stuWhatsappNo) +
                         "&EmailID=" + HttpUtility.UrlEncode(dt.Rows[0]["EmailID"].ToString()) +
                         "&ClassName=" + HttpUtility.UrlEncode(dt.Rows[0]["ClassName"].ToString()) +
                         "&ClassID=" + HttpUtility.UrlEncode(dt.Rows[0]["ClassID"].ToString()) +
                         "&Enq_id=" + HttpUtility.UrlEncode(enqId);

            string msgToParent = "Dear User,\n" +
                     "You are approved to take admission in academic year " + Convert.ToString(academicYearObj) + ".\n" +
                     "Please complete your admission using the link below:\n" +
                     url + "\n" +
                     "Regards,\n" +
                     Convert.ToString(schoolNameObj).ToUpper();

            string encodedMessage = HttpUtility.UrlEncode(msgToParent);
            string whatsappAPI = ConfigurationManager.AppSettings["sona"].ToString();
            sendMessage = whatsappAPI + stuWhatsappNo + "&text=" + encodedMessage + "&source=&data=&app_absent&target=_blank";
        }
        catch (Exception ex)
        {
            return ex.Message;
        }

        return sendMessage;
    }

    [WebMethod]
    public static object AutoRegisterAndGetResult(string email, string mobile)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(mobile))
            return new { Status = "InvalidInput" };

        try
        {
            Encryption encryption = new Encryption();
            string sql = "", Enq_id = "";
            string studentPassword = "123";
            string saltValue = encryption.CreateSalt(5);
            string hashedPassword = encryption.CreatePasswordHash(studentPassword, saltValue);

            string userId = Convert.ToString(HttpContext.Current.Session["UserID"]);
            string acadYear = Convert.ToString(HttpContext.Current.Session["Year"]);

            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(acadYear))
                return new { Status = "SessionExpired" };

            OperationClass op = new OperationClass();

            string[] Parameters = { "@Email", "@SaltValue", "@Pass", "@UI", "@AY", "@mobile" };
            string[] Values = { email.Trim(), saltValue, hashedPassword, userId, acadYear, mobile };

            string result = op.Arvind_SpReturnValue("sk_AutoRegisterStudent", Parameters, Values);

            if (result == "1")
            {
                DataTable dt = GetTableSK(
                    @"SELECT TOP 1 UserName,UserID,Mobile,class_name as ClassName,class_ID as ClassID,EmailID
                  FROM tblstudentuser
                  WHERE EmailID=@Email AND Mobile=@Mobile AND acadmic_year=@AY
                  ORDER BY UserID DESC",
                    new SqlParameter[]
                    {
                    new SqlParameter("@Email", email),
                    new SqlParameter("@Mobile", mobile),
                    new SqlParameter("@AY", acadYear)
                    });

                sql = op.ExecuteScalar4Command(string.Format(
                    @"SELECT Enq_id FROM EnquiryRegistration where EmailID = '{0}' and Stu_ContactNo = '{1}'",
                    email.Replace("'", "''"), mobile.Replace("'", "''")));

                Enq_id = sql;

                if (dt != null && dt.Rows.Count > 0)
                {
                    string studentName = dt.Rows[0]["UserName"].ToString().ToUpper();
                    string studentId = dt.Rows[0]["UserID"].ToString();
                    string studentMobile = dt.Rows[0]["Mobile"].ToString();
                    string className = dt.Rows[0]["ClassName"].ToString();
                    string classId = dt.Rows[0]["ClassID"].ToString();
                    string emailId = dt.Rows[0]["EmailID"].ToString();

                    HttpContext.Current.Session["Studentname"] = studentName;
                    HttpContext.Current.Session["StudentID"] = studentId;
                    HttpContext.Current.Session["Mobile"] = studentMobile;
                    HttpContext.Current.Session["ClassName"] = className;
                    HttpContext.Current.Session["ClassID"] = classId;
                    HttpContext.Current.Session["EmailID"] = emailId;
                    HttpContext.Current.Session["Enq_id"] = Enq_id;

                    HttpCookie myCookieOA = new HttpCookie("motitp");
                    myCookieOA.Values["StudentnameOA"] = studentName;
                    myCookieOA.Values["StudentIDOA"] = studentId;
                    myCookieOA.Values["Mobile"] = studentMobile;
                    myCookieOA.Values["ClassName"] = className;
                    myCookieOA.Values["ClassID"] = classId;
                    myCookieOA.Values["EmailID"] = emailId;
                    myCookieOA.Values["Enq_id"] = Enq_id;
                    myCookieOA.Expires = DateTime.Now.AddDays(1);
                    HttpContext.Current.Response.Cookies.Add(myCookieOA);

                    return new
                    {
                        Status = "1",
                        StudentID = studentId,
                        Mobile = studentMobile,
                        EmailID = emailId,
                        ClassName = className,
                        ClassID = classId,
                        Enq_id = Enq_id
                    };
                }

                return new { Status = "0" };
            }
            else if (result == "20")
            {
                return new { Status = "20" };
            }
            else if (result == "0")
            {
                return new { Status = "0" };
            }
            else
            {
                return new { Status = "Unknown" };
            }
        }
        catch
        {
            return new { Status = "Error" };
        }
    }


    public static DataTable GetTableSK(string query, SqlParameter[] parameters)
    {
        DataTable dt = new DataTable();

        string connStr = ConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString;

        using (SqlConnection con = new SqlConnection(connStr))
        using (SqlCommand cmd = new SqlCommand(query, con))
        {
            cmd.CommandType = CommandType.Text;

            if (parameters != null && parameters.Length > 0)
            {
                cmd.Parameters.AddRange(parameters);
            }

            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                da.Fill(dt);
            }
        }

        return dt;
    }

    //private void AutoRegisterStudent(string email)
    //{
    //    OperationClass op = new OperationClass();

    //    string sql = string.Format(@"select top 1 Stu_Name as username, Stu_ContactNo as Mobile, EmailID, '123' as StudentPassword,'123' as RePassword, Stu_Standard as ClassName, ClassID
    //    from EnquiryRegistration where EmailID='{0}'", email);

    //    DataTable dt = op.GetTable4Command(sql);

    //    if (dt != null && dt.Rows.Count > 0)
    //    {
    //        string result = registernew(
    //            dt.Rows[0]["username"].ToString(),
    //            dt.Rows[0]["Mobile"].ToString(),
    //            dt.Rows[0]["EmailID"].ToString(),
    //            dt.Rows[0]["StudentPassword"].ToString(),
    //            dt.Rows[0]["RePassword"].ToString(),
    //            dt.Rows[0]["ClassName"].ToString(),
    //            dt.Rows[0]["ClassID"].ToString()
    //        );
    //    }
    //}

    //public static string registernew(string UserName, string mobile, string EmailID, string StudentPassword, string RePassword, string ClassName, string ClassID)
    //{
    //    string Returnvalue = "";
    //    OperationClass opration = new OperationClass();
    //    Encryption encryption = new Encryption();
    //    try
    //    {
    //        string password = "", pass1 = "", mobi = "";
    //        string ChangeEnPassword = "", NewSaltValue = "";

    //        pass1 = UserName.Substring(1, 3);
    //        mobi = mobile.Substring(mobile.Length - 4, 4);
    //        password = "" + StudentPassword + "";

    //        if (password != "")
    //        {
    //            NewSaltValue = encryption.CreateSalt(5);
    //            ChangeEnPassword = encryption.CreatePasswordHash(password, NewSaltValue);
    //        }

    //        string academicyear = opration.ExecuteScalar4Command(string.Format(@"select MAX(CompanyCode)as academicyear from tblcompanymaster"));

    //        string insert = opration.ExecuteScalar4Command(string.Format(@"IF NOT EXISTS( SELECT Username,mobile FROM tblstudentuser
    //        WHERE Username= '{0}' and PasswordOG= '{2}')
    //          BEGIN
    //          insert into tblstudentuser(UserName,Mobile,PasswordOG,Password,Createdon,Createdby,Status,SaltValue,LoginStatus,ProfileStatus,IsInterviewd,Admission,Password1,RePassword,EmailID,class_name,class_id,acadmic_year) 
    //          values ('{0}','{1}','{2}','{3}',getdate(),1,1,'{4}',1,1,0,0,'{5}','{6}','{8}','{9}','{10}','{7}')   select @@identity
    //            end else 
    //            begin 
    //            select 20
    //            end", UserName, mobile, password, ChangeEnPassword, NewSaltValue, StudentPassword, RePassword, academicyear, EmailID, ClassName, ClassID));

    //        Returnvalue = insert;
    //    }
    //    catch (Exception ex)
    //    {

    //    }


    //    return Returnvalue;
    //}

    [WebMethod]
    public static string GetTeacherName(string stander)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"SELECT 
CASE WHEN cm.AssigneTeacher <> '0' THEN tm.Teacher_Code ELSE '0' END AS Teacher_Code,
CASE WHEN cm.AssigneTeacher <> '0' THEN tm.Teacher_Name ELSE '0' END AS Teacher_Name
FROM tblclassmaster cm
LEFT JOIN tblTeacherMaster tm ON tm.Teacher_Name = cm.AssigneTeacher and cm.Acadmic_year=tm.Acadamic_Year
WHERE cm.Acadmic_Year = {0} AND cm.Class_Name = '{1}'; ", HttpContext.Current.Session["year"], stander);
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static string DisplayOccupation()
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        DataTable State = operation.GetTable4Command(string.Format(@"Select Service FROM tbl_Occupation where id in (1,2,9,10)"));
        strResult = operation.ConvertDataTableTojSonString(State);
        return strResult;
    }

    [WebMethod]
    public static string GetLocation()
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        DataTable State = operation.GetTable4Command(string.Format(@"Select Location_Name FROM tbl_LocationMaster"));
        strResult = operation.ConvertDataTableTojSonString(State);
        return strResult;
    }



}

