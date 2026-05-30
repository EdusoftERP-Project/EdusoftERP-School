using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI.WebControls;
using System.Globalization;
using System.IO;

public partial class Enquiry_OnlineEnquiry : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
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
                    , ilist[7], dob1, ilist[6], ilist[8], ilist[9], ilist[11]   //11
                    , ilist[13], ilist[14], ilist[15], ilist[16], ilist[17], ilist[18]   //17
                    , ilist[19], confirm, acadYear, userId, userId, ilist[22],   //23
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

        string sqlAll = "SELECT DISTINCT class, class_id,ID FROM tblDOBMaster ORDER BY ID";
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
    public static string DisplayOccupation()
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        DataTable State = operation.GetTable4Command(string.Format(@"Select Service FROM tbl_Occupation where id in (1,2,3,10)"));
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