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

public partial class ENQUIRY_EnquiryRegistration : System.Web.UI.Page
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
    }

    [WebMethod]
    public static string InsertEnquiryData(List<string> ilist)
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

            string confirm = ilist[20] == "1" ? "1" : "0";
            string userId = HttpContext.Current.Session["UserID"].ToString();
            string acadYear = HttpContext.Current.Session["Year"].ToString();

            string enqId = ilist.Count > 21 ? ilist[21] : "0";

            if (string.IsNullOrEmpty(enqId) || enqId == "0")
            {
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
                            Stu_AlternateNo, Stu_Address, Stu_Comment, AdmissionConfirm,Acadmic_year, Created_By,
                            Created_On, IsUpdate, form_fee,reference, Form_Number, UserId,
                            Stu_AadharNo, Addharcard,Stu_AddressProof,Stu_BirthCertificate, Stu_LastScoolMarkSheet,  StuOccupation,EmailID,
                            PreSchoolLocated,schoolState,Hous_FlatNo,Stu_Address2,Aria,PinCode,Stu_Undertaking
                            ,Class_id
                        )
                        VALUES
                        (
                            '{2}', '{0}', '{3}', '{4}', '{5}', '{18}',
                            '{6}', '{8}', '{7}', '{10}', '{9}', '{1}',
                            '{13}', '{12}', '{15}', '{19}', {20}, '{21}',
                            GETDATE(), 1, '{16}', '{14}', '{17}', '{22}',
                            '{11}','{23}', '{24}', '{25}', '{26}', '{27}', '{28}',
                            '{29}','{30}', '{31}', '{32}', '{33}', '{34}','{35}',
                            '{36}'
                        )
                        SELECT @@IDENTITY
                    END
                    ELSE
                    BEGIN
                        SELECT -2
                    END",
                    ilist[1], ilist[12], date1, ilist[2], ilist[3], ilist[4]   //5
                    , ilist[7],dob1, ilist[6], ilist[8], ilist[9], ilist[11]   //11
                    , ilist[13],ilist[14], ilist[15], ilist[16], ilist[17], ilist[18]   //17
                    , ilist[19],confirm, acadYear, userId, userId, ilist[22],   //23
                    ilist[23], ilist[24], ilist[25], ilist[10], ilist[26],  //28
                    ilist[27], ilist[28], ilist[29], ilist[30], ilist[31], ilist[32], ilist[33], //35
                    ilist[34] //36
                );
            }
            else
            {
                // UPDATE EXISTING
                qry = string.Format(@"
                    IF EXISTS (SELECT 1 FROM EnquiryRegistration WHERE Enq_Id = '{0}')
                    BEGIN
                        UPDATE EnquiryRegistration
                        SET Date = '{1}', Stu_Name = '{2}', Father_Name = '{3}',
                            Stu_Surname = '{4}', Mother_Name = '{5}', EnquryFrom = '{6}',
                            gender = '{7}', Stu_Standard = '{8}', Stu_DOB = '{9}',
                            Stu_School = '{10}', Stu_Age = '{11}', Stu_ContactNo = '{12}',
                            Stu_AlternateNo = '{13}', Stu_Address = '{14}', Stu_Comment = '{15}',
                            AdmissionConfirm = '{16}', form_fee = '{17}', reference = '{18}',
                            Form_Number = '{19}', Stu_AadharNo = '{20}', 
                            Addharcard = '{22}', Stu_BirthCertificate = '{24}', 
                            Stu_LastScoolMarkSheet = '{25}',   Stu_AddressProof= '{23}', StuOccupation = '{26}',
                            IsUpdate = 1, Modified_On = GETDATE(), Modified_By = '{21}', EmailID='{27}',
                            PreSchoolLocated='{28}',schoolState='{29}',Hous_FlatNo='{30}',Stu_Address2='{31}',Aria='{32}',PinCode='{33}',Stu_Undertaking='{34}',
                            Class_id='{35}'
                        WHERE Enq_Id = '{0}'
                        SELECT 2
                    END
                    ELSE
                    BEGIN
                        SELECT -2
                    END",
                    enqId, date1, ilist[1], ilist[2], ilist[3], ilist[4], ilist[19],    //6
                    ilist[7], ilist[6], dob1, ilist[9], ilist[8], ilist[12],    //12
                    ilist[14], ilist[13], ilist[16], confirm, ilist[17], ilist[15], //18
                    ilist[18], ilist[11], userId, ilist[22], ilist[23], ilist[24], ilist[25], ilist[10], ilist[26], //27
                    ilist[27], ilist[28], ilist[29], ilist[30], ilist[31], ilist[32], ilist[33],//34
                    ilist[34] //35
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
    public static List<BusinessEntities> DisplayFeesRegistration()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format("select Enq_Id,convert(varchar,Date,103) as Date,Stu_Name,gender,Stu_Standard,Convert(varchar,Stu_DOB,103)as Stu_DOB,Stu_School,Stu_Age,Father_Name as Parent_Name,Stu_ContactNo,Stu_Address,Stu_Comment,AdmissionConfirm,Stu_AadharNo,Addharcard,StuOccupation,Stu_AddressProof,Stu_BirthCertificate,Stu_LastScoolMarkSheet,EmailID,Aria from EnquiryRegistration where Acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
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
                    business.StuAddress = Convert.ToString(row["Stu_Address"]).ToUpper();
                    business.StuComment = Convert.ToString(row["Stu_Comment"]).ToUpper();
                    business.StuAadharNo = Convert.ToString(row["Stu_AadharNo"]);
                    business.Addharcard_Proof = Convert.ToString(row["Addharcard"]);
                    business.StuOccupation = Convert.ToString(row["StuOccupation"]);
                    business.Stu_AddressProof = Convert.ToString(row["Stu_AddressProof"]);
                    business.Stu_BirthCertificate = Convert.ToString(row["Stu_BirthCertificate"]);
                    business.Stu_LastScoolMarkSheet = Convert.ToString(row["Stu_LastScoolMarkSheet"]);
                    business.Unifomrsize = Convert.ToString(row["Stu_Undertaking"]);

                    business.Email = Convert.ToString(row["EmailID"]);
                    business.Answer = Convert.ToString(row["Aria"]);

                    if (Convert.ToString(row["AdmissionConfirm"]) == "1")
                    {
                        business.Confirm = "Yes";
                    }
                    else
                    {
                        business.Confirm = "No";
                    }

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
    public static List<BusinessEntities> GetExistingExpencesDetailsUpdate(int Enq_Id)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();

        try
        {
            string sql = string.Format(@"select Enq_Id, convert(varchar,Date,103) as Date, Stu_Name, Father_Name as Parent_Name, 
                Stu_Surname, Mother_Name, EnquryFrom, gender, Stu_Standard, convert(varchar,Stu_DOB,103) as Stu_DOB, 
                Stu_School, Stu_Age, Stu_ContactNo, Stu_AlternateNo, Stu_Address, Stu_Comment, AdmissionConfirm, 
                form_fee as form_fee, reference, Form_Number, Stu_AadharNo, Addharcard, StuOccupation,
                Stu_AddressProof, Stu_BirthCertificate, Stu_LastScoolMarkSheet ,EmailID ,
                PreSchoolLocated,schoolState,Hous_FlatNo,Stu_Address2,Aria,PinCode,Stu_Undertaking,
                Class_id
                from EnquiryRegistration  where Acadmic_year={0} and Enq_Id={1}", 
                Convert.ToInt32(HttpContext.Current.Session["Year"]), Enq_Id);

            DataTable dt = opration.GetTable4Command(sql);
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
                    business.StuComment = Convert.ToString(row["Stu_Comment"]).ToUpper();
                    business.StuAddmissionConfirm = string.IsNullOrEmpty(Convert.ToString(row["AdmissionConfirm"])) ? 0 : Convert.ToInt32(row["AdmissionConfirm"]);
                    business.StuAadharNo = Convert.ToString(row["Stu_AadharNo"]);
                    business.Addharcard_Proof = Convert.ToString(row["Addharcard"]);
                    business.StuOccupation = Convert.ToString(row["StuOccupation"]);
                    business.Stu_AddressProof = Convert.ToString(row["Stu_AddressProof"]);
                    business.Stu_BirthCertificate = Convert.ToString(row["Stu_BirthCertificate"]);
                    business.Stu_LastScoolMarkSheet = Convert.ToString(row["Stu_LastScoolMarkSheet"]);
                    business.Unifomrsize= Convert.ToString(row["Stu_Undertaking"]);

                    business.MotherMobile = Convert.ToString(row["Stu_AlternateNo"]);
                    business.Reference = Convert.ToString(row["reference"]);

                    business.Email = Convert.ToString(row["EmailID"]);
                    business.studPerAddress = Convert.ToString(row["Stu_Address2"]);
                    business.Answer = Convert.ToString(row["Aria"]);
                    business.Pincode = Convert.ToString(row["PinCode"]);
                    business.LocalAddress = Convert.ToString(row["PreSchoolLocated"]);
                    business.state = Convert.ToString(row["schoolState"]);
                    business.HandicapId = Convert.ToString(row["Hous_FlatNo"]);
                    business.ClassFor= Convert.ToString(row["Class_id"]);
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

    //    string selectedClass = "";
    //    string selectedClassId = "";

    //    string sqlSelected = string.Format(@"
    //    SELECT TOP 1 class, class_id
    //    FROM tblDOBMaster
    //    WHERE StartDate <= CONVERT(datetime, '{0}', 103)
    //      AND EndDate >= CONVERT(datetime, '{0}', 103)
    //    ORDER BY ID DESC", Date);

    //    DataTable dtSelected = operation.GetTable4Command(sqlSelected);

    //    if (dtSelected.Rows.Count > 0)
    //    {
    //        selectedClass = dtSelected.Rows[0]["class"].ToString();
    //        selectedClassId = dtSelected.Rows[0]["class_id"].ToString();
    //    }

    //    string sqlAll = "SELECT DISTINCT class, class_id,ID FROM tblDOBMaster ORDER BY ID";
    //    DataTable dtAll = operation.GetTable4Command(sqlAll);

    //    foreach (DataRow row in dtAll.Rows)
    //    {
    //        var obj = new Dictionary<string, object>();
    //        obj["ClassFor"] = row["class"].ToString();
    //        obj["Classid"] = row["class_id"].ToString();
    //        obj["SelectedClass"] = selectedClass;
    //        obj["SelectedClassId"] = selectedClassId;
    //        ilist.Add(obj);
    //    }

    //    return ilist;
    //}

    [WebMethod]
    public static List<Dictionary<string, object>> getstandardbyDate(string Date)
    {
        List<Dictionary<string, object>> ilist = new List<Dictionary<string, object>>();
        OperationClass operation = new OperationClass();

        string selectedClass = "Class Not Assign";
        string selectedClassId = "";

        string sqlSelected = string.Format(@"
        SELECT TOP 1 Class, Class_ID
        FROM tblDOBMaster
        WHERE CONVERT(datetime, '{0}', 103) BETWEEN StartDate AND EndDate
        ORDER BY ID DESC", Date);

        DataTable dtSelected = operation.GetTable4Command(sqlSelected);

        if (dtSelected.Rows.Count > 0)
        {
            selectedClass = dtSelected.Rows[0]["Class"].ToString();
            selectedClassId = dtSelected.Rows[0]["Class_ID"].ToString();
        }

        string sqlAll = "SELECT DISTINCT Class, Class_ID, ID FROM tblDOBMaster ORDER BY ID";
        DataTable dtAll = operation.GetTable4Command(sqlAll);

        foreach (DataRow row in dtAll.Rows)
        {
            var obj = new Dictionary<string, object>();
            obj["ClassFor"] = row["Class"].ToString();
            obj["Classid"] = row["Class_ID"].ToString();
            obj["SelectedClass"] = selectedClass;
            obj["SelectedClassId"] = selectedClassId;
            ilist.Add(obj);
        }

        return ilist;
    }

    [WebMethod]
    public static string DisplayOccupation()
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        DataTable State = operation.GetTable4Command(string.Format(@"Select Service FROM tbl_Occupation where id in (1,2,3,9,10)"));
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

    [WebMethod]
    public static string GetDataSchoolName()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        System.Data.DataTable dt = new System.Data.DataTable();
        string qry = string.Format(@"select schoolCode,SchoolName from tblschoolmaster");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }
}