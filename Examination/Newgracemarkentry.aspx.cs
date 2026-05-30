using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Entry_Newgracemarkentry : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    [WebMethod]
    public static List<BusinessEntities> fngetsem_(string BatchCode, string strclass, string Div)
    {
        OperationClass opration = new OperationClass();
        //DataRow rowb = new DataRow();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string select = string.Format(@"select A.EXAM_ID,A.EXAM_NAME,A.ID from TBL_EXAM_MASTER A
JOIN
(select Semester from tblstudentmarksdetails where Acadmic_year={0} and Batch_Code='{1}' and Class_Id='{2}' and Division='{3}') B
on A.EXAM_ID=B.Semester GROUP BY A.EXAM_ID,A.EXAM_NAME,A.ID ORDER BY A.ID", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCode, strclass, Div);
        DataTable dt25 = opration.GetTable4Command(select);
        if (dt25.Rows.Count > 0)
        {
            foreach (DataRow row in dt25.Rows)
            {
                BusinessEntities bussiness = new BusinessEntities();

                bussiness.ID = Convert.ToInt32(row["EXAM_ID"]);

                bussiness.Exam = Convert.ToString(row["EXAM_NAME"]);



                ilist.Add(bussiness);

            }
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetBatchcodemaster()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        string sql = "";
 
        try
        {
        
                sql = string.Format(@"select A.BatchCode, A.batchId from tblbatchcodemaster A
JOIN
tblstudentmarksdetails B
on A.BatchCode=B.Batch_Code AND A.acadmic_year=B.Acadmic_year
WHERE A.acadmic_year={0}  GROUP BY A.BatchCode, A.batchId,A.seqence_no ORDER BY A.seqence_no", Convert.ToInt32(HttpContext.Current.Session["Year"]));
 

            DataTable dtstandard = operation.GetTable4Command(sql);
            for (int i = 0; i < dtstandard.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();

                business.BatchCode = Convert.ToString(dtstandard.Rows[i]["batchcode"]);
                ilist.Add(business);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }
    [WebMethod]
    public static string GetMaxMarksone(string SubjectCode, Int32 Exam, Int32 Semester, string BatchCode, string strclass)

    {
        OperationClass opration = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();

        string MaxMarks = "0";
        try
        {

            MaxMarks = opration.ExecuteScalar4Command(string.Format(@"select MaxMarks from tblCourseMaster where title='{0}' and exam={1} and semester={2} and BatchCode='{3}' and class_name='{4}' and acadmic_year={5}", SubjectCode, Exam, Semester, BatchCode, strclass, Convert.ToInt32(HttpContext.Current.Session["Year"])));
            if (MaxMarks == "")
                MaxMarks = "0";
        }
        catch (Exception)
        {
            return "0";
        }
        return MaxMarks;
    }

    [WebMethod]
    public static List<BusinessEntities> getdata(string ClassID, Int32 Semester, string SubjectCode, string Division, string studentcode)
    
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        System.Data.DataTable dt = new System.Data.DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        BusinessEntities bussinesss = new BusinessEntities();
        string con = "";
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operation.AcadmicYear();
        int year = Convert.ToInt32(HttpContext.Current.Session["Year"]);
        if (studentcode.ToUpper() != "YYY")
        {
            con = "and a.Applicant_type='" + studentcode + "'";
        }
        string s1 = "", s2 = "", s3 = "", s4 = "", s5 = "", finalquery = "";
        string qry = string.Format(@"select Other_Type,ID,Acadmic_Year,other_type_id from  tblothertypemaster where acadmic_year=3");
        dt = operation.GetTable4Command(qry);
        string sql1 = string.Format(@"select DISTINCT a.test_name[Name],a.id[ID],b.MaxMarks,b.MinMarks   from tbl_test_type a ,  tblcoursemaster b
where a.acadmic_year={4} and a.acadmic_year=b.acadmic_year
and b.class_name='{0}'
and b.Semester={1}
 and maxmarks!='naa' 
 and subjectCode= {2} 
 and a.id=b.exam
and a.class_id COLLATE DATABASE_DEFAULT =b.class_name order by a.id", ClassID, Semester, SubjectCode, Division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
        DataTable dt_exam_id = operation.GetTable4Command(sql1);



        s1 += string.Format(@"select * from (select Roll_Number,Applicant_type [student code],NAME ");
      

        s2 += string.Format(@"  from (select  b.Name+' ' + b.Father_Name +' '+b.Surname AS NAME, a.Applicant_type, a.Roll_Number
from tbladmissionfeemaster  a,tblstudentmaster b where a.acadmic_year={4}   and a.Applicant_type!='new' and b.Student_Code=a.Applicant_type and a.IsCancelled !=1
and Class_Name='{0}' and division='{3}' {5}

) as xx

 




", ClassID, Semester, SubjectCode, Division, Convert.ToInt32(HttpContext.Current.Session["Year"]), con);

        if (dt_exam_id.Columns.Count > 0)
        {
            int ss4 = 0;
            foreach (DataRow dr in dt_exam_id.Rows)
            { 
                s1 += ",[" + dr["NAME"] + "].[" + dr["NAME"] + "],[" + dr["NAME"] + " GRACE].[" + dr["NAME"] + " GRACE]";
                if(ss4==0)
                s4 += "convert(int,CASE WHEN [" + dr["NAME"] + "] ='A' THEN '0' ELSE [" + dr["NAME"] + "] END )";
                else                    
                    s4 += "+convert(int,CASE WHEN [" + dr["NAME"] + "] ='A' THEN '0' ELSE [" + dr["NAME"] + "] END )";
                ss4++;
                s2 += string.Format(@"   join 
(

select StudentCode ,Marks {0} from tblstudentmarksdetails where acadmic_year={6} and class_id='{2}'  and subjectcode={4} and semester='{3}' and exam='{1}' 
) {0} 
on xx.Applicant_type={0}.StudentCode
 left join 
(

select StudentCode ,Marks {7} from tblstudentGrace_Details where acadmic_year={6} and class_id='{2}'  and subjectcode={4} and semester='{3}' and exam='{1}'
) {7} 
on xx.Applicant_type={7}.StudentCode", "[" + dr["NAME"] + "]", dr["ID"], ClassID, Semester, SubjectCode, Division, Convert.ToInt32(HttpContext.Current.Session["Year"]), "[" + dr["NAME"] + " GRACE]");
            }
        }

        s3 += string.Format(@")as final where [student code]!='new' and "+s4+" < "+ dt_exam_id.Rows[0]["MinMarks"] + " {0} order by Roll_Number  ", "");

        finalquery = s1 + "  " + s2 + " " + s3;
        dt = operation.GetTable4Command(finalquery);
        
        int ColumnNo = dt.Columns.Count;
        string data = Convert.ToString(dt_exam_id.Rows[0]["maxmarks"]);
        strResult += ("<TR style='width: 80%; background-color: #109f97; color: white; font-weight: bold;font-size: 14px; text-transform: uppercase;'>");
              
        int xx = 0,Totalmaxmarks = 0, lm = 0; 

        string str = "<TR>";
        for (int i = 0; i < ColumnNo; i++)
        {


            if (i == 0 || i == 1)
            {
                strResult += ("<Td rowspan='2' style='width:20px;' align='center'>");
                strResult += ("<B>");
                strResult += (dt.Columns[i].ColumnName.ToUpper());
                strResult += ("</B>");
                strResult += ("</Td>");

            }
            else if (i == 2)
            {
                strResult += ("<Td  rowspan='2' style='width:300px;'align='center'>");
                strResult += ("<B>");
                strResult += (dt.Columns[i].ColumnName.ToUpper());
                strResult += ("</B>");
                strResult += ("</Td>");
            }
            else
            {
                if (xx == 0)
                {
                   
                    strResult += ("<Td   colspan='2' style='width:20px;'align='center'>");
                    strResult += ("<B>");
                    strResult += (dt.Columns[i].ColumnName.ToUpper());
                    strResult += ("/");
                    strResult += Convert.ToString(dt_exam_id.Rows[lm]["maxmarks"]);
                    strResult += ("</B>");
                    strResult += ("</Td>");
                    Totalmaxmarks +=Convert.ToInt32(dt_exam_id.Rows[lm]["maxmarks"]);
                    xx = 1;
                    lm++;
                }
                else
                {
                    xx = 0;
                    string[] colName = dt.Columns[i].ColumnName.Split(' ');
                    str += ("<Td   style='width:20px;'align='center'><B>" + colName[0].ToUpper() + "</B></Td>");
                    str += ("<Td  style='width:20px;'align='center'><B>" + colName[1].ToUpper() + "</B></Td>");
                }

            }
        }
        strResult += ("<Td   style='width:20px;background-color: gray;'align='center'><B>TOTAL(" + Totalmaxmarks + ")</B></Td>");
        str += ("<Td  style='width:20px;background-color: gray;color: white;' align='center'><B>MIN(" + Convert.ToString(dt_exam_id.Rows[0]["MinMarks"]) + ")</B></Td>");
        strResult += ("</TR>");
        str += "</TR>";
        strResult += str;
        int idtxt = 0;
        foreach (DataRow row in dt.Rows)
        {

            idtxt++;


            strResult += ("<TR>");
            int kk = 0, totalgrace = 0, l = 0;
            for (int i = 0; i < ColumnNo; i++)
            {
                if (i > 2)
                {
                    if (kk == 0)
                    {


                        strResult += ("<Td colspan='2'style='width:140px;text-align: center;'>  ");
                        string value = row[i].ToString();
                        if (string.IsNullOrEmpty(value))
                        {
                            value = "0";
                        }
                        if (string.IsNullOrEmpty(row[i+1].ToString()))
                        {
                            if (value.ToUpper() == "A")
                            {
                                strResult += "<input readonly  id='text" + dt_exam_id.Rows[l]["Name"] + "_" + dt_exam_id.Rows[l]["ID"] + "_" + idtxt + "'  value='" + value.ToUpper() + "' class='standard_seq1' name='standard_seq' style='flex: 1; background-color: #ffafab;width: 58px; text-align: center;' >";
                            }
                            else
                            {
                                totalgrace += Convert.ToInt32(value);
                                // strResult += "<input onkeydown=fn_insertmarks(event,this.id,this.value," + Convert.ToString(dt_exam_id.Rows[i - 3]["maxmarks"]) + "," + Convert.ToString(dt_exam_id.Rows[i - 3]["ID"]) + "," + row[1].ToString() + "," + row[0].ToString() + "," + year + ") class='standard_seq' name='standard_seq' style='width:100%;' id='" + row["student code"].ToString() + "_" + Convert.ToString(dt_exam_id.Rows[i - 3]["ID"]) + "' value='" + row[i].ToString() + "' oninput ='validateInput(this," + Convert.ToString(dt_exam_id.Rows[i - 3]["maxmarks"]) + ")' >";
                                strResult += "<input readonly  id='text" + dt_exam_id.Rows[l]["Name"] + "_" + dt_exam_id.Rows[l]["ID"] + "_" + idtxt + "'  value='" + value + "' class='standard_seq' name='standard_seq' style='flex: 1; background-color: #abffd0;width: 35px' ><b> + </b><input onkeydown=fn_insertmarks(event,this.id,this.value," + Convert.ToString(dt_exam_id.Rows[l]["maxmarks"]) + "," + Convert.ToString(dt_exam_id.Rows[l]["ID"]) + "," + row[1].ToString() + "," + row[0].ToString() + "," + year + ") id='textgrace" + dt_exam_id.Rows[l]["Name"] + "_" + dt_exam_id.Rows[l]["ID"] + "_" + idtxt + "' value='0' class='standard_seq' name='standard_seq' style='flex: 1; width: 35px' oninput ='validateInput(this," + Convert.ToString(dt_exam_id.Rows[l]["maxmarks"]) + "," + value + " ) '>";
                            }
                           
                        }
                        else 
                        {
                            totalgrace += Convert.ToInt32(value) + Convert.ToInt32(row[i + 1]);
                            strResult += "<input readonly   id='text" + dt_exam_id.Rows[l]["Name"] + "_" + dt_exam_id.Rows[l]["ID"] + "_" + idtxt + "' value='" + value + "' class='standard_seq' name='standard_seq' style='flex: 1; background-color: #abffd0;width: 35px' ><b> + </b><input onkeydown=fn_insertmarks(event,this.id,this.value," + Convert.ToString(dt_exam_id.Rows[l]["maxmarks"]) + "," + Convert.ToString(dt_exam_id.Rows[l]["ID"]) + "," + row[1].ToString() + "," + row[0].ToString() + "," + year + ") id='textgrace" + dt_exam_id.Rows[l]["Name"] + "_" + dt_exam_id.Rows[l]["ID"] + "_" + idtxt + "' value='" + row[i+1].ToString() + "' class='standard_seq' name='standard_seq' style='flex: 1; background-color: #abffd0;width: 35px'   oninput ='validateInput(this," + Convert.ToString(dt_exam_id.Rows[l]["maxmarks"]) + ","+ value + ") ' >";
                            //  strResult += "<input onkeydown=fn_insertmarks(event,this.id,this.value," + Convert.ToString(dt_exam_id.Rows[i - 3]["maxmarks"]) + "," + Convert.ToString(dt_exam_id.Rows[i - 3]["ID"]) + "," + row[1].ToString() + "," + row[0].ToString() + "," + year + ") class='standard_seq' name='standard_seq' style='width:100%; background-color: #abffd0;' id='" + row["student code"].ToString() + "_" + Convert.ToString(dt_exam_id.Rows[i - 3]["ID"]) + "' value='" + row[i].ToString() + "' oninput ='validateInput(this," + Convert.ToString(dt_exam_id.Rows[i - 3]["maxmarks"]) + ")' >";
                        }


                        strResult += ("</Td>");
                        kk = 1;
                        l++;
                    
                    }
                    else
                    {
                        kk = 0;

                    }

                }
                else
                {
                    strResult += ("<Td>");
                    strResult += (row[i].ToString());
                    strResult += ("</Td>");
                }


            }
            strResult += "<Td  style='width:20px;'align='center'><input readonly id='txttotal_" + idtxt + "'value='" + totalgrace + "' class='standard_seq1' name='standard_seq' style='width: 53px' ></Td>";
            strResult += ("</TR>");


        }

        bussinesss.Name = strResult;
        ilist.Add(bussinesss);
        return ilist;
    }


    [WebMethod]
    public static List<BusinessEntities> insertmarks(string BatchCode, string SubjectCode, Int32 Semester, string ExamID, string studentCode, string ClassID, string Division, string marks, string roll, string year)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        string insertstatement = "";
        insertstatement = string.Format(@"if exists (select * from tblstudentGrace_Details  where  Acadmic_year={9} and StudentCode={3} and subjectcode={7} and Semester={6} and Exam={5})
begin 
update tblstudentGrace_Details set Marks='{8}',Modified_on=getdate(),Modified_by={10} where  Acadmic_year={9} and StudentCode={3} and subjectcode={7} and Semester={6} and Exam={5}
end
else
begin
insert into tblstudentGrace_Details (Batch_Code,Class_Id,Division,StudentCode,Roll_Number,Exam,Semester,subjectcode,Marks,Acadmic_year,Created_by,Created_on)
values ('{0}','{1}','{2}',{3},{4},'{5}',{6},
'{7}','{8}',{9},{10},getdate())
end", BatchCode,
    ClassID,
    Division,
    studentCode,
    roll,
    ExamID,
    Semester,
    SubjectCode,
    marks,
    year,
    Convert.ToInt32(HttpContext.Current.Session["UserID"]));

        string strResult = opration.ExecuteScalar4Command(insertstatement);

        return ilist;
    }
}