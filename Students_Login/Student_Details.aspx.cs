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
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Web.Services;
using System.Text;
using System.IO;
using System.Globalization;

public partial class Students_Login_StudentDetails : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    [WebMethod]
    public static List<BusinessEntities> GetPersonal(string StudentCode, string AcadmicYearCode)
    {
        HttpContext.Current.Session["SelectedAY"] = AcadmicYearCode;
        HttpContext.Current.Session["SelectedStudent"] = StudentCode;

        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass oc = new OperationClass();
        try
        {
            string select = @"SELECT DISTINCT Student_Code, a.Name + ' ' + a.Father_Name + ' ' + a.SurName AS 'Name', Res_Address, Per_Address, Caste, Sub_Caste, Category, CONVERT(VARCHAR, Birth_date, 103) AS 'Birth_date', Birth_Place, Gender, Self_Moblie_Number, Father_Mobile_number, Mother_Mobile_Number, Student_Email, Father_Email, Mother_Email, a.Gr_Number, PRN_No, a.Stream, Mother_Name,convert(varchar,b.Admission_Date,103)as Admission_Date,b.Roll_Number,c.BatchCode, Board_Code, School_Name, ISNULL(b.IsCancelled,0) AS 'Status'
FROM tblstudentmaster a, tbladmissionfeemaster b, tblbatchmaster c WHERE Student_Code = '" + StudentCode + "' AND CONVERT(VARCHAR, a.Student_Code) = b.Applicant_type AND b.Acadmic_Year = (SELECT MAX(Acadmic_Year) FROM tbladmissionfeemaster WHERE b.Batch_ID=c.Batch_ID and Applicant_type = '" + StudentCode + "')";
            DataTable dtpersonal = oc.GetTable4Command(select);

            DataSet ds = new DataSet();
            ds = new dsPersonal();

            if (dtpersonal.Rows.Count > 0)
            {
                foreach (DataRow rows in dtpersonal.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.StudentCode = Convert.ToString(rows["Student_Code"]).Trim();
                    business.Name = Convert.ToString(rows["Name"]).Trim();
                    business.MotherName = Convert.ToString(rows["Mother_Name"]) == string.Empty ? "-" : Convert.ToString(rows["Mother_Name"]) == "null" ? "-" : Convert.ToString(rows["Mother_Name"]).Trim();
                    business.LocalAddress = Convert.ToString(rows["Res_Address"]) == string.Empty ? "-" : Convert.ToString(rows["Res_Address"]) == "null" ? "-" : Convert.ToString(rows["Res_Address"]).Trim();
                    business.Address = Convert.ToString(rows["Per_Address"]) == string.Empty ? "-" : Convert.ToString(rows["Per_Address"]) == "null" ? "-" : Convert.ToString(rows["Per_Address"]).Trim();
                    business.Caste = Convert.ToString(rows["Caste"]) == string.Empty ? "-" : Convert.ToString(rows["Caste"]) == "N/A" ? "-" : Convert.ToString(rows["Caste"]) == "0" ? "-" : Convert.ToString(rows["Caste"]).Trim();
                    business.SubCaste = Convert.ToString(rows["Sub_Caste"]) == string.Empty ? "-" : Convert.ToString(rows["Sub_Caste"]) == "null" ? "-" : Convert.ToString(rows["Sub_Caste"]) == "0" ? "-" : Convert.ToString(rows["Sub_Caste"]).Trim();
                    business.Category = Convert.ToString(rows["Category"]) == string.Empty ? "-" : Convert.ToString(rows["Category"]) == "null" ? "-" : Convert.ToString(rows["Category"]).Trim();
                    business.BirthDate = Convert.ToString(rows["Birth_date"]) == string.Empty ? "-" : Convert.ToString(rows["Birth_date"]) == "01/01/1990" ? "-" : Convert.ToString(rows["Birth_date"]).Trim();
                    business.BirthPlace = Convert.ToString(rows["Birth_Place"]) == string.Empty ? "-" : Convert.ToString(rows["Birth_Place"]) == "null" ? "-" : Convert.ToString(rows["Birth_Place"]).Trim();
                    business.Gender = Convert.ToString(rows["Gender"]) == string.Empty ? "-" : Convert.ToString(rows["Gender"]) == "N/A" ? "-" : Convert.ToString(rows["Gender"]).Trim();
                    business.SelfMobile = Convert.ToString(rows["Self_Moblie_Number"]) == string.Empty ? "-" : Convert.ToString(rows["Self_Moblie_Number"]) == "0" ? "-" : Convert.ToString(rows["Self_Moblie_Number"]).Trim();
                    business.FatherMobile = Convert.ToString(rows["Father_Mobile_number"]) == string.Empty ? "-" : Convert.ToString(rows["Father_Mobile_number"]) == "0" ? "-" : Convert.ToString(rows["Father_Mobile_number"]).Trim();
                    business.MotherMobile = Convert.ToString(rows["Mother_Mobile_Number"]) == string.Empty ? "-" : Convert.ToString(rows["Mother_Mobile_Number"]) == "0" ? "-" : Convert.ToString(rows["Mother_Mobile_Number"]).Trim();
                    business.SelfMail = Convert.ToString(rows["Student_Email"]) == string.Empty ? "-" : Convert.ToString(rows["Student_Email"]) == "null" ? "-" : Convert.ToString(rows["Student_Email"]) == "0" ? "-" : Convert.ToString(rows["Student_Email"]).Trim().ToLower();
                    business.FatherMail = Convert.ToString(rows["Father_Email"]) == string.Empty ? "-" : Convert.ToString(rows["Father_Email"]) == "null" ? "-" : Convert.ToString(rows["Father_Email"]) == "0" ? "-" : Convert.ToString(rows["Father_Email"]).Trim().ToLower();
                    business.MotherMail = Convert.ToString(rows["Mother_Email"]) == string.Empty ? "-" : Convert.ToString(rows["Mother_Email"]) == "null" ? "-" : Convert.ToString(rows["Mother_Email"]) == "0" ? "-" : Convert.ToString(rows["Mother_Email"]).Trim().ToLower();
                    business.gr_number = Convert.ToString(rows["Gr_Number"]) == string.Empty ? "-" : Convert.ToString(rows["Gr_Number"]) == "0" ? "-" : Convert.ToString(rows["Gr_Number"]).Trim();
                    business.PRNNumber = Convert.ToString(rows["PRN_No"]) == string.Empty ? "-" : Convert.ToString(rows["PRN_No"]) == "0" ? "-" : Convert.ToString(rows["PRN_No"]).Trim();
                    business.Stream = Convert.ToString(rows["Stream"]) == string.Empty ? "-" : Convert.ToString(rows["Stream"]).Trim();


                    business.Remarks = Convert.ToString(rows["BatchCode"]) == string.Empty ? "-" : Convert.ToString(rows["BatchCode"]) == "null" ? "-" : Convert.ToString(rows["BatchCode"]).Trim();
                    business.LeaveReason = Convert.ToString(rows["Roll_Number"]) == string.Empty ? "-" : Convert.ToString(rows["Roll_Number"]) == "null" ? "-" : Convert.ToString(rows["Roll_Number"]);
                    business.MSTDate = Convert.ToString(rows["Admission_Date"]) == string.Empty ? "-" : Convert.ToString(rows["Admission_Date"]) == "null" ? "-" : Convert.ToString(rows["Admission_Date"]);



                    business.Board = Convert.ToString(rows["Board_Code"]) == string.Empty ? "-" : Convert.ToString(rows["Board_Code"]) == "null" ? "-" : Convert.ToString(rows["Board_Code"]).Trim();
                    business.School = Convert.ToString(rows["School_Name"]) == string.Empty ? "-" : Convert.ToString(rows["School_Name"]) == "null" ? "-" : Convert.ToString(rows["School_Name"]).Trim();
                    business.Status = Convert.ToInt32(rows["Status"]) == 0 ? "ACTIVE" : "INACTIVE";
                    business.YY = AcadmicYearCode.ToString();

                    ilist.Add(business);

                    DataRow dr1 = ds.Tables["StudentPersonal"].NewRow();
                    dr1["Student Code"] = Convert.ToString(rows["Student_Code"]).Trim().ToUpper();
                    dr1["Name"] = Convert.ToString(rows["Name"]).Trim().ToUpper();
                    dr1["Mother Name"] = Convert.ToString(rows["Mother_Name"]) == string.Empty ? "-" : Convert.ToString(rows["Mother_Name"]) == "null" ? "-" : Convert.ToString(rows["Mother_Name"]).Trim().ToUpper();
                    dr1["Local Address"] = Convert.ToString(rows["Res_Address"]) == string.Empty ? "-" : Convert.ToString(rows["Res_Address"]) == "null" ? "-" : Convert.ToString(rows["Res_Address"]).Trim().ToUpper();
                    dr1["Native Address"] = Convert.ToString(rows["Per_Address"]) == string.Empty ? "-" : Convert.ToString(rows["Per_Address"]) == "null" ? "-" : Convert.ToString(rows["Per_Address"]).Trim().ToUpper();
                    dr1["Caste"] = Convert.ToString(rows["Caste"]) == string.Empty ? "-" : Convert.ToString(rows["Caste"]) == "N/A" ? "-" : Convert.ToString(rows["Caste"]) == "0" ? "-" : Convert.ToString(rows["Caste"]).Trim().ToUpper();
                    dr1["Sub Caste"] = Convert.ToString(rows["Sub_Caste"]) == string.Empty ? "-" : Convert.ToString(rows["Sub_Caste"]) == "null" ? "-" : Convert.ToString(rows["Sub_Caste"]) == "0" ? "-" : Convert.ToString(rows["Sub_Caste"]).Trim().ToUpper();
                    dr1["Category"] = Convert.ToString(rows["Category"]) == string.Empty ? "-" : Convert.ToString(rows["Category"]) == "null" ? "-" : Convert.ToString(rows["Category"]).Trim().ToUpper();
                    dr1["Date of Birth"] = Convert.ToString(rows["Birth_date"]) == string.Empty ? "-" : Convert.ToString(rows["Birth_date"]) == "01/01/1990" ? "-" : Convert.ToString(rows["Birth_date"]).Trim().ToUpper();
                    dr1["Place of Birth"] = Convert.ToString(rows["Birth_Place"]) == string.Empty ? "-" : Convert.ToString(rows["Birth_Place"]) == "null" ? "-" : Convert.ToString(rows["Birth_Place"]).Trim().ToUpper();
                    dr1["Gender"] = Convert.ToString(rows["Gender"]) == string.Empty ? "-" : Convert.ToString(rows["Gender"]) == "N/A" ? "-" : Convert.ToString(rows["Gender"]).Trim().ToUpper();
                    dr1["Student Mobile"] = Convert.ToString(rows["Self_Moblie_Number"]) == string.Empty ? "-" : Convert.ToString(rows["Self_Moblie_Number"]) == "0" ? "-" : Convert.ToString(rows["Self_Moblie_Number"]).Trim().ToUpper();
                    dr1["Father Mobile"] = Convert.ToString(rows["Father_Mobile_number"]) == string.Empty ? "-" : Convert.ToString(rows["Father_Mobile_number"]) == "0" ? "-" : Convert.ToString(rows["Father_Mobile_number"]).Trim().ToUpper();
                    dr1["Residence Mobile"] = Convert.ToString(rows["Mother_Mobile_Number"]) == string.Empty ? "-" : Convert.ToString(rows["Mother_Mobile_Number"]) == "0" ? "-" : Convert.ToString(rows["Mother_Mobile_Number"]).Trim().ToUpper();
                    dr1["Student Email"] = Convert.ToString(rows["Student_Email"]) == string.Empty ? "-" : Convert.ToString(rows["Student_Email"]) == "null" ? "-" : Convert.ToString(rows["Student_Email"]) == "0" ? "-" : Convert.ToString(rows["Student_Email"]).Trim().ToLower();
                    dr1["Father Email"] = Convert.ToString(rows["Father_Email"]) == string.Empty ? "-" : Convert.ToString(rows["Father_Email"]) == "null" ? "-" : Convert.ToString(rows["Father_Email"]) == "0" ? "-" : Convert.ToString(rows["Father_Email"]).Trim().ToLower();
                    dr1["Mother Email"] = Convert.ToString(rows["Mother_Email"]) == string.Empty ? "-" : Convert.ToString(rows["Mother_Email"]) == "null" ? "-" : Convert.ToString(rows["Mother_Email"]) == "0" ? "-" : Convert.ToString(rows["Mother_Email"]).Trim().ToLower();
                    dr1["GR Number"] = Convert.ToString(rows["Gr_Number"]) == string.Empty ? "-" : Convert.ToString(rows["Gr_Number"]) == "0" ? "-" : Convert.ToString(rows["Gr_Number"]).Trim().ToUpper();
                    dr1["PRN Number"] = Convert.ToString(rows["PRN_No"]) == string.Empty ? "-" : Convert.ToString(rows["PRN_No"]) == "0" ? "-" : Convert.ToString(rows["PRN_No"]).Trim().ToUpper();
                    dr1["Stream"] = Convert.ToString(rows["Stream"]) == string.Empty ? "-" : Convert.ToString(rows["Stream"]).Trim().ToUpper();

                    dr1["BatchCode"] = Convert.ToString(rows["BatchCode"]) == string.Empty ? "-" : Convert.ToString(rows["BatchCode"]) == "null" ? "-" : Convert.ToString(rows["BatchCode"]).Trim().ToUpper();
                    dr1["Roll_Number"] = Convert.ToString(rows["Roll_Number"]) == string.Empty ? "-" : Convert.ToString(rows["Roll_Number"]) == "null" ? "-" : Convert.ToString(rows["Roll_Number"]);
                    dr1["Admission_Date"] = Convert.ToString(rows["Admission_Date"]) == string.Empty ? "-" : Convert.ToString(rows["Admission_Date"]) == "null" ? "-" : Convert.ToString(rows["Admission_Date"]);


                    dr1["Board"] = Convert.ToString(rows["Board_Code"]) == string.Empty ? "-" : Convert.ToString(rows["Board_Code"]) == "null" ? "-" : Convert.ToString(rows["Board_Code"]).Trim().ToUpper();
                    dr1["School"] = Convert.ToString(rows["School_Name"]) == string.Empty ? "-" : Convert.ToString(rows["School_Name"]) == "null" ? "-" : Convert.ToString(rows["School_Name"]).Trim().ToUpper();
                    dr1["Status"] = Convert.ToInt32(rows["Status"]) == 0 ? "ACTIVE" : "INACTIVE";
                    ds.Tables["StudentPersonal"].Rows.Add(dr1);
                }
            }
            HttpContext.Current.Session["StudentPersonal"] = ds;
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

}