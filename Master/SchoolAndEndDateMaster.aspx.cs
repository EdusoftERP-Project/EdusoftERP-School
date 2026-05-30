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
using System.Globalization;
using System.Data.SqlClient;

public partial class Master_frmclassmaster : System.Web.UI.Page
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
        //if (Session["Sname"] == null)
        //{
        //    Response.Redirect("~/Master/OrganisationMaster.aspx", false);
        //    return;
        //}
        if (!IsPostBack)
        {
            LoadGridData();
        }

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
            HttpContext.Current.Session["Access"] = Access;
        }

    }

    protected void OnPageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GridView1.PageIndex = e.NewPageIndex;
        this.LoadGridData();
    }
    
    private void LoadGridData()
    {
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["SqlCon"].ToString();
        string query = string.Format(@"SELECT DISTINCT 
                            c.*, 
                            b.batch_for, 
                            b.batchcode, 
                            b.maxstudent, 
                            c.AssigneTeacher, 
                            CONVERT(VARCHAR, c.start_school, 103) AS start_school, 
                            CONVERT(VARCHAR, c.end_school, 103) AS end_school
                         FROM 
                            tblclassmaster c
                         INNER JOIN 
                            tblbatchmaster b 
                            ON CONVERT(VARCHAR, c.class_name) = CONVERT(VARCHAR, b.batch_for) 
                            AND c.BatchCode = b.BatchCode
                         WHERE 
                            c.acadmic_year = {0} 
                            AND c.acadmic_year = b.acadmic_year", Convert.ToInt32(HttpContext.Current.Session["Year"]));

        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                GridView1.DataSource = dt;
                GridView1.DataBind();
            }
        }
    }

    protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        // Exit edit mode
        GridView1.EditIndex = -1;

        // Rebind the data to reset the view
        LoadGridData();
    }

    protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
    {
        // Set the index of the row to be edited
        GridView1.EditIndex = e.NewEditIndex;

        // Rebind data to refresh GridView with edit controls (e.g., TextBox)
        LoadGridData();
    }




    protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        // Retrieve the new values from the TextBox controls
        string classId = (GridView1.Rows[e.RowIndex].FindControl("Label4") as Label).Text;
        string startSchoolStr = (GridView1.Rows[e.RowIndex].FindControl("TextBox1") as TextBox).Text;
        string endSchoolStr = (GridView1.Rows[e.RowIndex].FindControl("TextBox2") as TextBox).Text;

        DateTime startSchool, endSchool;
        bool isStartDateValid = DateTime.TryParse(startSchoolStr, out startSchool);
        bool isEndDateValid = DateTime.TryParse(endSchoolStr, out endSchool);

        if (!isStartDateValid || !isEndDateValid)
        {
            // If the dates are not valid, show an error and exit the method
            Response.Write("Error: Invalid date format.");
            return;
        }

        // Your SQL UPDATE query to update the data in the database
        string updateQuery = @"
    UPDATE tblclassmaster
    SET start_school = @startSchool, end_school = @endSchool
    WHERE class_id = @classId";

        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["SqlCon"].ToString();

        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            SqlCommand cmd = new SqlCommand(updateQuery, conn);
            cmd.Parameters.AddWithValue("@startSchool", startSchool);  // Pass DateTime directly
            cmd.Parameters.AddWithValue("@endSchool", endSchool);  // Pass DateTime directly
            cmd.Parameters.AddWithValue("@classId", classId);

            try
            {
                conn.Open();
                cmd.ExecuteNonQuery();
                GridView1.EditIndex = -1;  // Exit edit mode
                LoadGridData();  // Refresh the GridView with updated data
            }
            catch (Exception ex)
            {
                // Handle exceptions
                Response.Write("Error: " + ex.Message);
            }
        }
    }


    protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        // Perform delete operation here
        LoadGridData();
    }

    [WebMethod]
    public static List<BusinessEntities> Getteacher()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        string sql = "";
        try
        {

            //sql = string.Format(@"select Teacher_Name from tblTeacherMaster where Acadamic_Year={0} and IsAssign=0",Convert.ToInt32(HttpContext.Current.Session["Year"]));
            sql = string.Format(@"select Teacher_Name from tblTeacherMaster where  IsAssign=0
and  Teacher_Name Not in (select DISTINCT AssigneTeacher from tblclassmaster where Acadmic_year={0} and AssigneTeacher Is not null)", 
Convert.ToInt32(HttpContext.Current.Session["Year"]));


            DataTable dtstandard = operation.GetTable4Command(sql);
            for (int i = 0; i < dtstandard.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();

                business.BatchCode = Convert.ToString(dtstandard.Rows[i]["Teacher_Name"]);
                ilist.Add(business);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }


    //insert batchdetails





    [WebMethod]
    public static string InsertupdateBatchDetails(List<string> ilist)
    {
        string strResult = ""; string strupdate = ""; string strResult1 = "";
        string sqlDuplicate_chk_div = "";
        OperationClass operationclass = new OperationClass();

        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {

            DateTime date = new DateTime();
            if (ilist[8] != "null" && ilist[8] != "" && ilist[8] != "dd/MM/yyyy" && ilist[8] != null)
            {
                date = DateTime.ParseExact(ilist[8], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[8] = date.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[8] = null;
            }

            if (ilist[9] != "null" && ilist[9] != "" && ilist[9] != "dd/MM/yyyy" && ilist[9] != null)
            {
                date = DateTime.ParseExact(ilist[9], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[9] = date.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[9] = null;
            }



            //string techrup = string.Format(@"update tblTeacherMaster set IsAssign=1 where Teacher_Name='{0}' and Acadamic_Year={1}", ilist[8], Convert.ToInt32(HttpContext.Current.Session["Year"]));

            string insertstatement = ""; string updateStatement = "";
            if (ilist[3] == "1")
            {
                if (ilist[6].ToString().ToUpper().Trim() != "")//Division duplicate checks
                {
                    sqlDuplicate_chk_div = string.Format(@"if exists(select * from tblclassmaster where division='{0}' and BatchCode='{3}' and class_name=ltrim(rtrim('{1}'))
and acadmic_year={2}) begin select 10 end else begin select 0 end", ilist[6], ilist[1], System.Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0]);
                    strResult = operationclass.ExecuteScalar4Command(sqlDuplicate_chk_div);
                }
                if (strResult != "10")
                {
                    insertstatement = string.Format(@"if not exists(select * from tblclassmaster where 
lower(rtrim(ltrim(Class_Name)))=lower(rtrim(ltrim('{1}'))) and BatchCode='{0}'  and Acadmic_Year={3} and 
lower(rtrim(ltrim(Division)))=lower(rtrim(ltrim('{6}')))) 
begin insert into tblclassmaster
                (BatchCode,Class_Name,Roman_Keyword,Acadmic_Year,Created_By,Created_On,MaxStudentPerClas,Division,hiddenmaxstudent,AssigneTeacher,Start_school,End_school)
                values('{0}','{1}','{2}',{3},'{4}',GETDATE(),{5},'{6}',{5},'0','{7}','{8}') select 100 end else begin select 150 end ",
              ilist[0].ToUpper(), ilist[1].ToUpper(), ilist[2].ToUpper(),
    Convert.ToInt32(HttpContext.Current.Session["Year"]), HttpContext.Current.Session["UserID"],
    ilist[5].Trim(), ilist[6].ToUpper(),ilist[8],ilist[9]);
                    strResult1 = operationclass.ExecuteScalar4Command(insertstatement);

                    if (strResult1 == "100")
                    {
                        updateStatement = string.Format(@"update tblbatchmaster set maxstudent=maxstudent-{0} where
                batchcode='{1}' and batch_for=ltrim(rtrim('{2}')) select 50", ilist[5], ilist[0], ilist[1]);
                        strupdate = operationclass.ExecuteScalar4Command(updateStatement);
                    }
                    else
                        strResult = "150";
                }
                else
                {
                    return strResult;
                }
            }
            else
            {
                insertstatement = operationclass.ExecuteScalar4Command(string.Format(@"if exists(select * from tbladmissionfeemaster where acadmic_year={0} and class_name='{1}')
begin select 456 end else begin select 250  end", Convert.ToInt32(HttpContext.Current.Session["year"]), ilist[1]));

                insertstatement = operationclass.ExecuteScalar4Command(string.Format(@"if exists(select * from tblclassmaster where acadmic_year={0} and class_id={1} and class_name='{2}' and division='{3}')
begin select 250 end else begin select 456  end", Convert.ToInt16(HttpContext.Current.Session["year"]), ilist[4], ilist[1].Trim(), ilist[6]));

                if (Convert.ToInt32(insertstatement) == 250)
                {
                    insertstatement = string.Format(@"if exists(select * from tblclassmaster where 
lower(rtrim(ltrim(Class_Name)))=lower(rtrim(ltrim('{1}'))) and class_ID={5}  and Acadmic_Year={3}) begin
update tblclassmaster set
                BatchCode='{0}',Class_Name=upper('{1}'),Roman_Keyword=upper('{2}'),Acadmic_Year={3},
                Modified_By= '{4}',modified_on= GETDATE(),MaxStudentPerClas={6},hiddenmaxstudent={6},Division='{7}',start_school='{8}',end_school='{9}'
                where class_ID=ltrim(rtrim('{5}')) select 50 end else begin select 150 end ", ilist[0], ilist[1].Trim(), ilist[2],
     Convert.ToInt32(HttpContext.Current.Session["Year"]), HttpContext.Current.Session["UserID"],
     ilist[4], ilist[5], ilist[6].ToUpper(),ilist[8],ilist[9]);
                    strResult1 = operationclass.ExecuteScalar4Command(insertstatement);
                }
                else
                    return "456";

                if (strResult1 == "50")
                {
                    updateStatement = string.Format(@"update tblbatchmaster set maxstudent={0} where
                batchcode='{1}' and batch_for=ltrim(rtrim('{2}')) select 50", ilist[7], ilist[0], ilist[1]);
                    strupdate = operationclass.ExecuteScalar4Command(updateStatement);
                }
                else
                    strResult = "150";
            }

        }
        catch (Exception ex)
        {
            return null;
        }
        return strResult1;
    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingBatchDetails(string CLASS_ID, string batchcode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();
        string moti = "";  
        if (batchcode.ToUpper() != "" && batchcode.ToUpper() != "0" && batchcode.ToUpper() != "null" && batchcode.ToUpper() != "SELECT" && batchcode.ToUpper() != "YYY")
        {
            moti += "and upper(c.batchcode)='" + batchcode.ToUpper() + "'";
        }
        try
        {
            string sql = "";
            if (CLASS_ID == "0")
            {
                #region
                //                sql = string.Format(@"select distinct  c.*,b.batch_for,b.batchcode,b.maxstudent,c.AssigneTeacher,c.start_school,c.end_school from tblclassmaster c,tblbatchmaster b
//where convert(varchar,c.class_name)=convert(varchar,b.batch_for) and c.BatchCode=b.BatchCode and c.batchcode='{1}'
                //and c.acadmic_year={0} and c.acadmic_year=b.acadmic_year", Convert.ToInt32(HttpContext.Current.Session["Year"]), batchcode);
                #endregion
                sql = string.Format(@"select distinct  c.*,b.batch_for,b.batchcode,b.maxstudent,c.AssigneTeacher,c.start_school,c.end_school from tblclassmaster c,tblbatchmaster b
where convert(varchar,c.class_name)=convert(varchar,b.batch_for) and c.BatchCode=b.BatchCode {1}
and c.acadmic_year={0} and c.acadmic_year=b.acadmic_year", Convert.ToInt32(HttpContext.Current.Session["Year"]), moti);
            }
               
            else
            {
                sql = string.Format(@"select a.*,b.batch_for,b.batchcode,b.maxstudent,a.AssigneTeacher,a.start_school,a.end_school  from tblclassmaster a,tblbatchmaster b 
where convert(varchar,a.class_name)  =convert(varchar,b.batch_for) and a.BatchCode=b.BatchCode 
and lower(ltrim(rtrim(Class_id)))=lower(ltrim(rtrim('{0}'))) and a.Acadmic_Year={1} and a.acadmic_year=b.acadmic_year", CLASS_ID, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            }
              
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.ID = Convert.ToInt32(row["CLASS_ID"]);

                    if (CLASS_ID != "0")
                    {
                        if (row["start_school"] is DBNull)
                        {
                            bussiness.Datenew = "";
                            
                        }
                        else
                        {
                            string startschool = Convert.ToDateTime(row["start_school"]).ToString("dd/MM/yyyy");
                            bussiness.Datenew = startschool;
                        }

                        if (row["end_school"] is DBNull)
                        {
                            bussiness.subject1 = "";
                            
                        }
                        else
                        {
                            string endschool = Convert.ToDateTime(row["end_school"]).ToString("dd/MM/yyyy");
                            bussiness.subject1 = endschool;
                        }
                    }
                   
                    bussiness.strClass = Convert.ToString(row["Class_Name"]);
                    bussiness.Publication = Convert.ToString(row["Roman_Keyword"]).ToUpper();
                    bussiness.BatchFor = Convert.ToString(row["maxstudent"]).ToUpper();
                    bussiness.BatchCode = Convert.ToString(row["batchcode"]);
                    bussiness.MaxstudentClass = Convert.ToInt16(row["maxstudent"]);
                    bussiness.Address = Convert.ToString(row["AssigneTeacher"]);

                    string noofstudent = opration.ExecuteScalar4Command(string.Format(@"select (isnull(current_strength,0) - isnull(sum(maxstudentperclas),0) ) 'Student'
from tblclassmaster a,tblbatchmaster b where batch_for='{0}' and a.BatchCode='{2}' and a.Acadmic_Year={1}  and a.acadmic_year=b.acadmic_year
and convert(varchar,a.class_name)=convert(varchar,b.batch_for) and a.BatchCode=b.BatchCode 
group by current_strength", Convert.ToString(row["Class_Name"]), Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(row["batchcode"])));
                    
                    bussiness.num = Convert.ToInt32(noofstudent == "" ? "0" : noofstudent == "null" ? "0" : noofstudent);
                    bussiness.Division = Convert.ToString(row["Division"]).ToUpper();
                    bussiness.Year = Convert.ToInt32(row["Acadmic_Year"]);
                    bussiness.ClassStrength = Convert.ToInt64(Convert.ToString(row["MaxStudentPerClas"]).ToUpper() == "NULL" ? "0" : Convert.ToString(row["MaxStudentPerClas"]).ToUpper() == null ? "0" : Convert.ToString(row["MaxStudentPerClas"]).ToUpper() == "" ? "0" : Convert.ToString(row["MaxStudentPerClas"]));

                    //bussiness.ClassStrength = Convert.ToInt64(Convert.ToString(row["ClassStrength"]).ToUpper()=="NULL");
                    ilist.Add(bussiness);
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
    public static List<BusinessEntities> GetExistingBatchDetailsOnEnter(string BatchCode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format(@"select Batch_ID,Class_ID,BatchCode,isnull(Class_Name,0) Class_Name,isnull(Roman_Keyword,0) Roman_Keyword
from tblclassmaster a,tblbatchmaster b where a.batch_id=b.batch_id and lower(ltrim(rtrim(BatchCode))) like 
lower(ltrim(rtrim('{0}%'))) and a.Acadmic_Year={1}", BatchCode, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.BatchID = Convert.ToInt32(row["Batch_ID"]);
                    bussiness.ID = Convert.ToInt32(row["Class_ID"]);
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]).ToUpper();
                    bussiness.BatchFor = Convert.ToString(row["Batch_for"]).ToUpper();
                    bussiness.strClass = Convert.ToString(row["Class_Name"]);
                    bussiness.Publication = Convert.ToString(row["Roman_Keyword"]).ToUpper();
                    ilist.Add(bussiness);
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
    public static string DeleteClass(string Class_name, string Batchcode)
    {
        string strresult = "0";
        try
        {
            OperationClass opration = new OperationClass();
            strresult = opration.ExecuteScalar4Command(
            string.Format(@"if  exists(select * from tbladmissionfeemaster where batchcode='{0}' or class_name=ltrim(rtrim('{1}'))) 
                            begin 
                                delete from tblclassmaster where Batchcode='{0}' or class_name=ltrim(rtrim('{1}')
                                select 100 
                            end 
                            else 
                            begin 
                                select 50 
                            end ", Batchcode, Class_name));
        }
        catch (Exception ex)
        {
            return "-1";
        }
        return strresult;
    }

    [WebMethod]
    public static List<BusinessEntities> getmaxstudent(string Batchcode, string Std)
    {
        string strresult = "", maxstudupdate = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
            OperationClass operation = new OperationClass();
        try
        {
            
           DataTable strresult1 = operation.GetTable4Command(
                string.Format(@"select distinct isnull(maxstudent,0) 'maxstudent',(select (isnull(current_strength,0) - isnull(sum(maxstudentperclas),0)) 
from tblclassmaster a,tblbatchmaster b where b.batchcode='{0}' and batch_for='{1}'  and a.batchcode=b.batchcode and 
a.Acadmic_Year={2} and a.class_name=b.batch_for and a.acadmic_year=b.acadmic_year group by current_strength) 'Student' 
from tblbatchmaster where batch_for='{1}' and acadmic_year={2} and BatchCode='{0}'", Batchcode, Std, Convert.ToInt16(HttpContext.Current.Session["YEAR"])));

           if (strresult1.Rows.Count > 0)
           {
               foreach (DataRow row in strresult1.Rows)
               {
                   BusinessEntities bussiness = new BusinessEntities();

                   bussiness.NO = Convert.ToInt32(row["maxstudent"]);
                   string RemainingStud = Convert.ToString(row["Student"] == "" ? "0" : row["Student"] == "null" ? "0" : row["Student"]);
                   if (RemainingStud == "")
                   {
                       bussiness.Source = Convert.ToString(bussiness.NO);
                   }
                   else
                   {
                       bussiness.Source = Convert.ToString(RemainingStud);
                   }
                   ilist.Add(bussiness);
               }
           }
        }
        catch (Exception a)
        {
            return null;
        }
        return ilist;

    }

    [WebMethod]
    public static string gettotalcount(string MaxStudentPerClas, int hiddenmaxstudent, string Batchcode, string Std, int MAX)
    {
        string strresult = "0", maxstudupdate = "0";
        try
        {
            OperationClass operation = new OperationClass();
            strresult = operation.ExecuteScalar4Command(
//                string.Format(@"if not exists(select a.maxstudent,b.division from tblbatchmaster a, tblclassmaster b where a.maxstudent={0} and a.acadmic_year={1} and a.batchcode=b.BatchCode and a.batch_for=b.class_name)
//begin insert into tblclassmaster (MaxStudentPerClas) values ('{2}') end", hiddenmaxstudent, Convert.ToInt32(HttpContext.Current.Session["YEAR"]), MaxStudentPerClas));

   string.Format(@"if not exists(select a.maxstudent,b.division from tblbatchmaster a, tblclassmaster b where a.maxstudent={0}
and a.acadmic_year={1} and a.batchcode=b.BatchCode and a.batch_for=b.class_name)
begin update tblclassmaster set MaxStudentPerClas ='{2}' where acadmic_year={1} 
and BatchCode='{3}' and Division='{4}' end", hiddenmaxstudent, Convert.ToInt32(HttpContext.Current.Session["YEAR"]), MaxStudentPerClas, Batchcode, Std));

            maxstudupdate = string.Format(@"update tblbatchmaster set maxstudent={1}-{2} where Batchcode='{0}'and batch_for='{3}'", Batchcode, MAX, MaxStudentPerClas, Std);
            operation.ExecuteScalar4Command(maxstudupdate);
        }
        catch (Exception ex)
        {
            return null;
        }
        return MaxStudentPerClas;

    }
  
    [WebMethod]
    public static List<string> GetBatchCodeOnKeyEnter(string BatchCode)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"SELECT distinct UPPER(BatchCode) BatchCode,UPPER(Batch_for) Batch_for,Total_Fee,isnull(Current_Strength,0) Current_Strength,Max_student_Class,batch_Id,acadmic_year,maxstudent FROM tblbatchmaster where acadmic_year={0} and batchCode like '{1}%' order by batch_id", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCode.Trim());
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["BatchCode"]) + "|" + Convert.ToString(rows["Batch_for"]) + "|"
                        + Convert.ToString(rows["total_fee"]) + "|" + Convert.ToString(rows["Current_Strength"]) + "|"
                        + Convert.ToString(rows["Max_student_Class"]) + "|" + Convert.ToString(rows["batch_id"]) + " | "
                        + Convert.ToString(rows["acadmic_year"]).ToUpper() + "|" + Convert.ToInt32(rows["maxstudent"]));

            }

        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }

}
