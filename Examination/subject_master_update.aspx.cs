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


public partial class Master_subject_master_update : System.Web.UI.Page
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
       
            string Year = myCookie["Year"].ToString();
            string Sname = myCookie["Sname"].ToString();
            string trust = myCookie["trust"].ToString();
            string Access = myCookie["Access"].ToString();


            //Yes userId is found. Mission accomplished.
            HttpContext.Current.Session["UserName"] = UName;
            HttpContext.Current.Session["acadmicyear"] = AC;

            HttpContext.Current.Session["UserID"] = UI;
            HttpContext.Current.Session["Name"] = Name;

            HttpContext.Current.Session["Year"] = Year;
            HttpContext.Current.Session["Sname"] = Sname;
            HttpContext.Current.Session["trust"] = trust;
            HttpContext.Current.Session["Access"] = Access;
        }
    }
    [WebMethod]
    public static List<BusinessEntities> getdata(string ClassID, Int32 Semester, string SubjectCode, string Division,string studentcode)
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        System.Data.DataTable dt = new System.Data.DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        BusinessEntities bussinesss = new BusinessEntities();
        string con="";
        if (studentcode.ToUpper()!="YYY")
        {
            con = "and a.Applicant_type='" + studentcode + "'";
        }
        string s1 = "", s2 = "", s3 = "", s4 = "", s5 = "", finalquery = "";
        string qry = string.Format(@"select Other_Type,ID,Acadmic_Year,other_type_id from  tblothertypemaster where acadmic_year=3");
        dt = operation.GetTable4Command(qry);
        string sql1 = string.Format(@"select DISTINCT a.test_name[Name],a.id[ID],b.MaxMarks  from tbl_test_type a ,  tblcoursemaster b
where a.acadmic_year={4} and a.acadmic_year=b.acadmic_year
and b.class_name='{0}'
and b.Semester={1}
 and maxmarks!='naa' 
 and subjectCode= {2} 
 and a.id=b.exam
and a.class_id=b.class_name ", ClassID, Semester, SubjectCode, Division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
       DataTable dt_exam_id = operation.GetTable4Command(sql1);



       s1 += string.Format(@"select * from (select Roll_Number,Applicant_type [student code],NAME ");
       s3 += string.Format(@")as final where [student code]!='new'{0} order by Roll_Number  ", "");

        s2 += string.Format(@"  from (select  b.Name+' ' + b.Father_Name +' '+b.Surname AS NAME, a.Applicant_type, a.Roll_Number
from tbladmissionfeemaster  a,tblstudentmaster b where a.acadmic_year={4}   and a.Applicant_type!='new' and b.Student_Code=a.Applicant_type and a.IsCancelled !=1
and Class_Name='{0}' and division='{3}' {5}

) as xx

 




", ClassID, Semester, SubjectCode, Division, Convert.ToInt32(HttpContext.Current.Session["Year"]), con);

        if (dt_exam_id.Columns.Count > 0)
        {
            foreach (DataRow dr in dt_exam_id.Rows)
            {
                s1 += ",[" + dr["NAME"] + "].[" + dr["NAME"] + "]";
                s2 += string.Format(@"  left join 
(

select StudentCode ,Marks {0} from tblstudentmarksdetails where acadmic_year={6} and class_id='{2}'  and subjectcode={4} and semester='{3}' and exam='{1}'
) {0} 
on xx.Applicant_type={0}.StudentCode ", "[" + dr["NAME"] + "]", dr["ID"],  ClassID, Semester, SubjectCode, Division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            }
        }


        finalquery = s1 + "  " + s2 + " " + s3;
        dt = operation.GetTable4Command(finalquery);
        int ColumnNo = dt.Columns.Count;
        string data = Convert.ToString(dt_exam_id.Rows[0]["maxmarks"]);
        strResult += ("<TR >");
        for (int i = 0; i < ColumnNo; i++)
        {


            if (i == 0 || i == 1)
            {
                strResult += ("<Td  style='width:20px;' align='center'>");
                strResult += ("<B>");
                strResult += (dt.Columns[i].ColumnName.ToUpper());
                strResult += ("</B>");
                strResult += ("</Td>");

            }
            else if (i == 2)
            {
                strResult += ("<Td  style='width:300px;'align='center'>");
                strResult += ("<B>");
                strResult += (dt.Columns[i].ColumnName.ToUpper());
                strResult += ("</B>");
                strResult += ("</Td>");
            }
            else
            {
                strResult += ("<Td  style='width:20px;'align='center'>");
                strResult += ("<B>");
                strResult += (dt.Columns[i].ColumnName.ToUpper());
                  strResult += ("/");
                  strResult += Convert.ToString(dt_exam_id.Rows[i - 3]["maxmarks"]);
                strResult += ("</B>");
                strResult += ("</Td>");
            }
        }
        strResult += ("</TR>");
        foreach (DataRow row in dt.Rows)
        {
             



            strResult += ("<TR>");
            for (int i = 0; i < ColumnNo; i++)
            {
                if (i > 2)
                {
                    strResult += ("<Td style='width:20px;'>  ");

                    if (string.IsNullOrEmpty(row[i].ToString()))
                    {

                        strResult += "<input onkeypress=fn_insertmarks(event,this.id,this.value," + Convert.ToString(dt_exam_id.Rows[i - 3]["maxmarks"]) + "," + Convert.ToString(dt_exam_id.Rows[i - 3]["ID"]) + "," + row[1].ToString() + "," + row[0].ToString() + ") class='standard_seq' name='standard_seq' style='width:100%;' id='" + row["student code"].ToString() + "_" + Convert.ToString(dt_exam_id.Rows[i - 3]["ID"]) + "' value='" + row[i].ToString() + "' >";
                    }
                    else
                    {
                        strResult += "<input onkeypress=fn_insertmarks(event,this.id,this.value," + Convert.ToString(dt_exam_id.Rows[i - 3]["maxmarks"]) + "," + Convert.ToString(dt_exam_id.Rows[i - 3]["ID"]) + "," + row[1].ToString() + "," + row[0].ToString() + ") class='standard_seq' name='standard_seq' style='width:100%; background-color: rgb(214, 229, 245);' id='" + row["student code"].ToString() + "_" + Convert.ToString(dt_exam_id.Rows[i - 3]["ID"]) + "' value='" + row[i].ToString() + "' >";
                    }
                   
                
                    strResult += ("</Td>");

                }
                else {
                    strResult += ("<Td>");
                    strResult += (row[i].ToString());
                    strResult += ("</Td>");
                }
                
               
            }
            strResult += ("</TR>");
         

        }
      
        bussinesss.Name = strResult;
        ilist.Add(bussinesss);
        return ilist;
    }
    [WebMethod]
    public static List<BusinessEntities> GetSubjectType(string strclass, string sem)
    {

        int year = Convert.ToInt32(HttpContext.Current.Session["Year"]);
        DataTable dt_exam_id = new DataTable();

        List<BusinessEntities> ilist = new List<BusinessEntities>();
            OperationClass opration = new OperationClass();
            ///int count = Convert.ToInt32(subject_count);
            int count = 0;
        dt_exam_id = opration.GetTable4Command("  SELECT unit, sem FROM tbl_exam_master  where EXAM_ID = "+ sem + "");
      
            string cond = "";
        cond = " semester in ("+ Convert.ToString(dt_exam_id.Rows[0]["sem"]) + ","+ Convert.ToString(dt_exam_id.Rows[0]["unit"]) + ") ";
        #region test_001
        //if (sem == "1")
        //    {
        //        cond = "and semester in (1,3) ";
        //    }
        //    if (sem == "2")
        //    { 
        //        cond="and semester in (2,4) ";
        //    }
        //    if (sem == "6")
        //    {
        //        cond = "and semester in (5,6) ";
        //    }
        //    if (sem == "8")
        //    {
        //        cond = "and semester in (7,8) ";
        //    }
        //    if (sem == "10")
        //    {
        //        cond = "and semester in (9,10) ";
        //    }
        #endregion test_001
        try
        {
            string exist =  opration.ExecuteScalar4Command(string.Format(@"IF EXISTS (SELECT * FROM TBLSTUDENTMARKSDETAILS WHERE ACADMIC_YEAR={1}  AND  class_ID='{0}' and {2})
BEGIN 
SELECT '1'
END
ELSE
BEGIN 
SELECT '0'
END", strclass.Trim(), Convert.ToInt32(HttpContext.Current.Session["Year"]), cond));
            if (exist == "0")
            {
                string s1 = "", s2 = "", s3 = "", s4 = "", s5 = "", finalquery = "";
                string strResult = "";
                string selectstatment = string.Format(@"select   A.*,B.test_name,b.test_description from (
SELECT * FROM examid_master  xx where {2}
) as A
left join  

(
select distinct id,test_name,semester,test_description from tbl_test_type where acadmic_year={1} and class_id='{0}'  --and semester in(3,1) 
and  {2}

)
 as B 
 on a.id=b.id
 ", strclass.Trim(), Convert.ToInt32(HttpContext.Current.Session["Year"]), cond);


                DataTable dt = opration.GetTable4Command(selectstatment);
 
                if (sem == "2")
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow paid = dt.NewRow();
                        paid = dt.Rows[i];

                        for (int k = 0; k < dt.Columns.Count; k++)
                        {
                            if (k == 1)
                            {
                                if (paid[k].ToString() == null || paid[k].ToString() == "3")
                                {
                                    paid[k] = Convert.ToString("4");
                                }
                                if (paid[k].ToString() == null || paid[k].ToString() == "1")
                                {
                                    paid[k] = Convert.ToString("2");
                                }

                            }

                        }

                    }
                }

                DataTable dt_for_formative = new DataTable();
                DataTable dt_for_summetive = new DataTable();
                for (int w = 0; w < dt.Columns.Count; w++)
                {
                    string col_name = dt.Columns[w].ColumnName.ToUpper();
                    dt_for_formative.Columns.Add(col_name, typeof(string));
                    dt_for_summetive.Columns.Add(col_name, typeof(string));

                }

                for (int w = 0; w < dt.Rows.Count; w++)
                {
                    DataRow formative = dt_for_formative.NewRow();
                    DataRow summetive = dt_for_summetive.NewRow();
                    DataRow main = dt.NewRow();
                    main = dt.Rows[w];

                  
                     if (Convert.ToString(main["semester"]) == Convert.ToString(dt_exam_id.Rows[0]["unit"]))
                    {
                        for (int k = 0; k < dt.Columns.Count; k++)
                        {
                            formative[k] = Convert.ToString(main[k]);

                        }
                        dt_for_formative.Rows.Add(formative);
                    }
                    else
                    {
                        for (int k = 0; k < dt.Columns.Count; k++)
                        {
                            summetive[k] = Convert.ToString(main[k]);

                        }
                        dt_for_summetive.Rows.Add(summetive);

                    }

                }


                s1 += string.Format(@"select A.* ");


                s2 += string.Format(@"  from (
select subjectCode,title  from tblcoursemaster where acadmic_year={0} and  class_name='{1}'    
       
group by subjectCode,title  

) as A

", Convert.ToInt32(HttpContext.Current.Session["Year"]), strclass);





                foreach (DataRow dr in dt_for_formative.Rows)
                {
                    s1 += ",[" + dr["test_name"] + "].[" + dr["test_name"] + "]";
                    s2 += string.Format(@"  left join 
(

 select subjectcode, maxmarks  {0}  from tblcoursemaster where  class_name='{3}'and Acadmic_year={2}  and exam={1}   and    semester={4}
) {0} 
on a.subjectcode={0}.subjectcode ", "[" + dr["test_name"] + "]", dr["id"], Convert.ToInt32(HttpContext.Current.Session["Year"]), strclass, dr["semester"]);
                }

                s1 += ",[Min Marks].[Min Marks] ";
                s2 += string.Format(@"left join
(
 select subjectcode, MinMarks  [Min Marks]  from tblcoursemaster where  class_name='{1}'and Acadmic_year={0}     and    semester ={2}
 group by  subjectcode, MinMarks
) [Min Marks] 
on a.subjectcode=[Min Marks].subjectcode
             ", Convert.ToInt32(HttpContext.Current.Session["Year"]), strclass, dt_for_formative.Rows[0][1]);
                finalquery = s1 + "  " + s2 + " " + s3;
                DataTable dt_formative_final = opration.GetTable4Command(finalquery);
                ///=============================================================
                s1 = ""; s2 = ""; s3 = "";
                s1 += string.Format(@"select A.* ");


                s2 += string.Format(@"  from (
select subjectCode,title  from tblcoursemaster where acadmic_year={0} and  class_name='{1}'    
       
group by subjectCode,title  

) as A

", Convert.ToInt32(HttpContext.Current.Session["Year"]), strclass);



                foreach (DataRow dr in dt_for_summetive.Rows)
                {
                    s1 += ",[" + dr["test_name"] + "].[" + dr["test_name"] + "]";
                    s2 += string.Format(@"  left join 
(

 select subjectcode, maxmarks  {0}  from tblcoursemaster where  class_name='{3}'and Acadmic_year={2}  and exam={1}   and    semester={4}
) {0} 
on a.subjectcode={0}.subjectcode ", "[" + dr["test_name"] + "]", dr["id"], Convert.ToInt32(HttpContext.Current.Session["Year"]), strclass, dr["semester"]);
                }


                s1 += ",[Min Marks].[Min Marks] ";
                s2 += string.Format(@"left join
(
 select subjectcode, MinMarks  [Min Marks]  from tblcoursemaster where  class_name='{1}'and Acadmic_year={0}     and    semester ={2}
 group by  subjectcode, MinMarks
) [Min Marks] 
on a.subjectcode=[Min Marks].subjectcode
             ", Convert.ToInt32(HttpContext.Current.Session["Year"]), strclass, dt_for_summetive.Rows[0][1]);
                finalquery = s1 + "  " + s2 + " " + s3;
                DataTable dt_summative_final = opration.GetTable4Command(finalquery);
                DataTable dtfinal = new DataTable();
                strResult += ("<TR>");
                strResult += ("<TD></TD>");
                strResult += ("<TD></TD>");
                strResult += ("<TD style='text-align: center;BACKGROUND-COLOR: #7EDFA8;' colspan='" + (dt_for_formative.Rows.Count + 2) + "' align='center'><B>FORMATIVE EVALUATION</B></TD>");
                strResult += ("<TD style='text-align: center;BACKGROUND-COLOR: #7EA8DF;' colspan='" + (dt_for_summetive.Rows.Count + 2) + "'align='center' ><B>SUMMETIVE EVALUATION</B></TD>");
                strResult += ("<TD style='text-align: center;BACKGROUND-COLOR: GREY;'  align='center'><B>TOTAL</B></TD>");
                strResult += ("</TR>");
                strResult += ("<TR >");
                strResult += ("<TD style='width:70px;'  align='center'><B>SUBJECT CODE</B></TD>");
                strResult += ("<TD style='width:250px;'  align='center'><B>SUBJECT</B></TD>");
                foreach (DataRow rows in dt_for_formative.Rows)
                {
                    strResult += ("<TD style='text-align: center;BACKGROUND-COLOR: #7EDFA8;' align='center' ><B>" + Convert.ToString(rows["test_name"]).ToUpper() + "</B></TD>");
                }
                strResult += ("<TD style='text-align: center;BACKGROUND-COLOR: #7EDFA8;' align='center'><B>TOTAL (A)</B></TD>");
                strResult += ("<TD style='text-align: center;BACKGROUND-COLOR: #7EDFA8;' align='center' ><B>MIN MARKS</B></TD>");
                foreach (DataRow rows in dt_for_summetive.Rows)
                {
                    strResult += ("<TD style='text-align: center;BACKGROUND-COLOR: #7EA8DF;'  align='center'><B>" + Convert.ToString(rows["test_name"]).ToUpper() + "</B></TD>");
                }
                strResult += ("<TD style='text-align: center;BACKGROUND-COLOR: #7EA8DF;'  align='center'><B>TOTAL (B)</B></TD>");
                strResult += ("<TD style='text-align: center;BACKGROUND-COLOR: #7EA8DF;' align='center'><B>MIN MARKS</B></TD>");
                strResult += ("<TD style='text-align: center;BACKGROUND-COLOR: GREY;'  align='center'><B> (A+B)</B></TD>");
                strResult += ("</TR >");



                DataRow drformative = dt_formative_final.NewRow();
                DataRow drsummative = dt_summative_final.NewRow();
                string strResult1 = "";
                for (int i = 0; i < dt_summative_final.Rows.Count; i++)
                {
                    int totalsum = 0;
                 
                    int totalAB = 0;
                    drformative = dt_formative_final.Rows[i];
                    drsummative = dt_summative_final.Rows[i];
                    strResult += ("<TR class='subjectrow' value='" + (drformative["subjectCode"]) + "'>");
                    for (int j = 0; j < dt_formative_final.Columns.Count; j++)
                    {
                        if (j < 2)
                        {
                            strResult += ("<TD >");
                            strResult += ("<input  readonly type='text' class='exam test_headrname' value='" + (String.IsNullOrEmpty(Convert.ToString(drformative[j])) ? "-" : Convert.ToString(drformative[j])) + "' style='width: 100%;text-align: center;  text-transform: uppercase;'>");



                            strResult += ("</TD >");
                        }
                        else if (j == 10)
                        {
                            strResult1 += ("<TD >");
                            strResult1 += ("<input  id='MinMarks_A_" + (drformative["subjectCode"]) + "'  type='text' class='test_MinMarks ' value='" + Convert.ToInt32(drformative[j]) + "' style='width: 100%;text-align: center;BACKGROUND-COLOR: #7EDFA8;' oninput ='validateInput(this,total_A_" + (drformative["subjectCode"]) + ")'>");
                            strResult1 += ("</TD >");
                        }
                        else
                        {
                            strResult += ("<TD >");
                            if (Convert.ToString(drformative[j]).ToUpper() == "NAA" || String.IsNullOrEmpty(Convert.ToString(drformative[j])))
                            {

                            }
                            else
                            {
                                totalsum += Convert.ToInt32(drformative[j]);

                            }
                            strResult += ("<input ID=" + Convert.ToString(dt_for_formative.Rows[j - 2][0]).ToUpper() + "_" + (drformative["subjectCode"]) + " name=" + Convert.ToString(dt_for_formative.Rows[j - 2][0]).ToUpper() + "  onkeyup=markscount(" + Convert.ToString(dt_for_formative.Rows[j - 2][0]).ToUpper() + ",'" + (drformative["subjectCode"]) + "',this.value,'total_AB_" + (drformative["subjectCode"]) + "','total_A_" + (drformative["subjectCode"]) + "','total_B_" + (drformative["subjectCode"]) + "','A',this.id) id=exam_" + Convert.ToString(dt_for_formative.Rows[j - 2][0]).ToUpper() + "  type='text' class='exam test_headrname_A" + (drformative["subjectCode"]) + " ' value=" + (String.IsNullOrEmpty(Convert.ToString(drformative[j])) ? "-" : Convert.ToString(drformative[j])) + " style='width: 100%;text-align: center;BACKGROUND-COLOR: #7EDFA8;'>");


                            strResult += ("</TD >");
                        }


                    }
                    strResult += ("<TD >");
                    strResult += ("<input readonly id='total_A_" + (drformative["subjectCode"]) + "'  type='text' class='test_headrname ' value=" + totalsum + " style='width: 100%;text-align: center;BACKGROUND-COLOR: #7EDFA8;'>");
                    
                    //strResult += ("<input readonly id='total_A_" + (drformative["subjectCode"]) + "'  type='text' class='test_headrname ' value=" + totalsum + " style='width: 100%;text-align: center;'>");

                    strResult += ("</TD >");
                    strResult += strResult1;
                    strResult1 = "";
                    totalAB += totalsum;
                    totalsum = 0;
                    for (int j = 0; j < dt_summative_final.Columns.Count; j++)
                    {
                        if (j < 2)
                        {

                        }
                        else if (j == 5)
                        {
                            strResult1 += ("<TD >");
                            strResult1 += ("<input  id='MinMarks_B_" + (drsummative["subjectCode"]) + "'  type='text' class='test_MinMarks ' value='" + Convert.ToInt32(drsummative[j]) + "' style='width: 100%;text-align: center;BACKGROUND-COLOR: #7EA8DF;' oninput ='validateInput(this,total_B_" + (drsummative["subjectCode"]) + ")'>");
                            strResult1 += ("</TD >");
                        }
                        else
                        {
                            if (Convert.ToString(drsummative[j]).ToUpper() == "NAA" || String.IsNullOrEmpty(Convert.ToString(drsummative[j])))
                            {

                            }
                            else
                            {
                                totalsum += Convert.ToInt32(drsummative[j]);

                            }
                            strResult += ("<TD >");
                            strResult += ("<input  ID=" + Convert.ToString(dt_for_summetive.Rows[j - 2][0]).ToUpper() + "_" + (drformative["subjectCode"]) + "  name=" + Convert.ToString(dt_for_summetive.Rows[j - 2][0]).ToUpper() + "  onkeyup=markscount(" + Convert.ToString(dt_for_summetive.Rows[j - 2][0]).ToUpper() + ",'" + (drsummative["subjectCode"]) + "',this.value,'total_AB_" + (drsummative["subjectCode"]) + "','total_A_" + (drsummative["subjectCode"]) + "','total_B_" + (drsummative["subjectCode"]) + "','B',this.id) id=exam_" + Convert.ToString(dt_for_summetive.Rows[j - 2][0]).ToUpper() + "  type='text' class='exam test_headrname_B" + (drsummative["subjectCode"]) + " ' value=" + (String.IsNullOrEmpty(Convert.ToString(drsummative[j])) ? "-" : Convert.ToString(drsummative[j])) + " style='width: 100%;text-align: center;BACKGROUND-COLOR: #7EA8DF;'>");


                            strResult += ("</TD >");
                        }


                    }
                    strResult += ("<TD >");
                    //strResult += ("<input readonly id='total_B_" + (drsummative["subjectCode"]) + "'  type='text' class='test_headrname ' value=" + totalsum + " style='width: 100%;text-align: center;'>");
                    strResult += ("<input readonly id='total_B_" + (drsummative["subjectCode"]) + "'  type='text' class='test_headrname ' value=" + totalsum + " style='width: 100%;text-align: center;BACKGROUND-COLOR: #7EA8DF;'>");
                    /// strResult += ("<input   type='text' class='test_headrname' value=" + totalsum + " style='width: 100%;text-align: center;BACKGROUND-COLOR: #7EA8DF;'>");
                    strResult += ("</TD >");
                    strResult += strResult1;
                    strResult1 = "";
                    totalAB += totalsum;
                    totalsum = 0;
                    strResult += ("<TD >");
                    strResult += ("<input  readonly id='total_AB_" + (drsummative["subjectCode"]) + "'   type='text' class='test_headrname'  value=" + totalAB + " style='width: 100%;text-align: center; BACKGROUND-COLOR: grey;'>");
                    /// strResult += ("<input   type='text' class='test_headrname' value=" + totalAB + " style='width: 100%;text-align: center;BACKGROUND-COLOR:grey;'>");
                    strResult += ("</TD >");
                    strResult += ("</TR >");
                    totalAB = 0;

                }
                foreach (DataRow rows in dtfinal.Rows)
                {
                    strResult += ("<TR>");
                    for (int i = 0; i < dtfinal.Columns.Count; i++)
                    {

                        strResult += ("<TD >");
                        strResult += ("<input readonly  type='text' class='test_headrname' value=" + (String.IsNullOrEmpty(Convert.ToString(rows[i])) ? "-" : Convert.ToString(rows[i])) + " style='width: 100%;text-align: center;BACKGROUND-COLOR: #7EA8DF;'>");
                        strResult += ("</TD >");



                    }


                    strResult += ("</TR >");

                }


                strResult += ("<TR ID='submit_tr'>");

                strResult += ("<Td  style='width:10px;' align='center' colspan='19'>");
                strResult += ("<a href='#' onclick=submitdata('" + year + "') class='btn btn-info btn-xs'><b>SUBMIT</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a> ");

                strResult += ("</Td>");
                strResult += ("</TR>");
                BusinessEntities business = new BusinessEntities();
                business.Name = strResult;
                ilist.Add(business);

            }
            else {

                string s1 = "", s2 = "", s3 = "", s4 = "", s5 = "", finalquery = "";
                string strResult = "";
                string strResult1 = "";
                string selectstatment = string.Format(@"select   A.*,B.test_name,b.test_description from (
SELECT * FROM examid_master  xx where {2}
) as A
left join  

(
select distinct id,test_name,semester,test_description from tbl_test_type where acadmic_year={1} and class_id='{0}'  --and semester in(3,1) 
and {2}

)
 as B
 on a.id=b.id
 ", strclass.Trim(), Convert.ToInt32(HttpContext.Current.Session["Year"]), cond);


                DataTable dt = opration.GetTable4Command(selectstatment);

                if (sem == "2")
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow paid = dt.NewRow();
                        paid = dt.Rows[i];

                        for (int k = 0; k < dt.Columns.Count; k++)
                        {
                            if (k == 1)
                            {
                                if (paid[k].ToString() == null || paid[k].ToString() == "3")
                                {
                                    paid[k] = Convert.ToString("4");
                                }
                                if (paid[k].ToString() == null || paid[k].ToString() == "1")
                                {
                                    paid[k] = Convert.ToString("2");
                                }

                            }

                        }

                    }
                }

                DataTable dt_for_formative = new DataTable();
                DataTable dt_for_summetive = new DataTable();
                for (int w = 0; w < dt.Columns.Count; w++)
                {
                    string col_name = dt.Columns[w].ColumnName.ToUpper();
                    dt_for_formative.Columns.Add(col_name, typeof(string));
                    dt_for_summetive.Columns.Add(col_name, typeof(string));

                }

                for (int w = 0; w < dt.Rows.Count; w++)
                {
                    DataRow formative = dt_for_formative.NewRow();
                    DataRow summetive = dt_for_summetive.NewRow();
                    DataRow main = dt.NewRow();
                    main = dt.Rows[w];

                    //string s = Convert.ToString(main["only_For_grade"]);

                    //if (Convert.ToString(main["semester"]) == "3" || Convert.ToString(main["semester"]) == "4")
                        if (Convert.ToString(main["semester"]) == Convert.ToString(dt_exam_id.Rows[0]["unit"]))
                        {
                        for (int k = 0; k < dt.Columns.Count; k++)
                        {
                            formative[k] = Convert.ToString(main[k]);

                        }
                        dt_for_formative.Rows.Add(formative);
                    }
                    else
                    {
                        for (int k = 0; k < dt.Columns.Count; k++)
                        {
                            summetive[k] = Convert.ToString(main[k]);

                        }
                        dt_for_summetive.Rows.Add(summetive);

                    }

                }


                s1 += string.Format(@"select A.* ");


                s2 += string.Format(@"  from (
select subjectCode,title  from tblcoursemaster where acadmic_year={0} and  class_name='{1}'    
       
group by subjectCode,title  

) as A

", Convert.ToInt32(HttpContext.Current.Session["Year"]), strclass);





                foreach (DataRow dr in dt_for_formative.Rows)
                {
                    s1 += ",[" + dr["test_name"] + "].[" + dr["test_name"] + "]";
                    s2 += string.Format(@"  left join 
(

 select subjectcode, maxmarks  {0}  from tblcoursemaster where  class_name='{3}'and Acadmic_year={2}  and exam={1}   and    semester={4}
) {0} 
on a.subjectcode={0}.subjectcode ", "[" + dr["test_name"] + "]", dr["id"], Convert.ToInt32(HttpContext.Current.Session["Year"]), strclass, dr["semester"]);
                }

                s1 += ",[Min Marks].[Min Marks] ";
                s2 += string.Format(@"left join
(
 select subjectcode, MinMarks  [Min Marks]  from tblcoursemaster where  class_name='{1}'and Acadmic_year={0}     and    semester ={2}
 group by  subjectcode, MinMarks
) [Min Marks] 
on a.subjectcode=[Min Marks].subjectcode
             ", Convert.ToInt32(HttpContext.Current.Session["Year"]), strclass, dt_for_formative.Rows[0][1]);
                finalquery = s1 + "  " + s2 + " " + s3;
                DataTable dt_formative_final = opration.GetTable4Command(finalquery);
                ///=============================================================
                s1 = ""; s2 = ""; s3 = "";
                s1 += string.Format(@"select A.* ");


                s2 += string.Format(@"  from (
select subjectCode,title  from tblcoursemaster where acadmic_year={0} and  class_name='{1}'    
       
group by subjectCode,title  

) as A

", Convert.ToInt32(HttpContext.Current.Session["Year"]), strclass);



                foreach (DataRow dr in dt_for_summetive.Rows)
                {
                    s1 += ",[" + dr["test_name"] + "].[" + dr["test_name"] + "]";
                    s2 += string.Format(@"  left join 
(

 select subjectcode, maxmarks  {0}  from tblcoursemaster where  class_name='{3}'and Acadmic_year={2}  and exam={1}   and    semester={4}
) {0} 
on a.subjectcode={0}.subjectcode ", "[" + dr["test_name"] + "]", dr["id"], Convert.ToInt32(HttpContext.Current.Session["Year"]), strclass, dr["semester"]);
                }

                s1 += ",[Min Marks].[Min Marks] ";
                s2 += string.Format(@"left join
(
 select subjectcode, MinMarks  [Min Marks]  from tblcoursemaster where  class_name='{1}'and Acadmic_year={0}     and    semester ={2}
 group by  subjectcode, MinMarks
) [Min Marks] 
on a.subjectcode=[Min Marks].subjectcode
             ", Convert.ToInt32(HttpContext.Current.Session["Year"]), strclass, dt_for_summetive.Rows[0][1]);
                finalquery = s1 + "  " + s2 + " " + s3;
                DataTable dt_summative_final = opration.GetTable4Command(finalquery);
                DataTable dtfinal = new DataTable();
                strResult += ("<TR>");
                strResult += ("<TD></TD>");
                strResult += ("<TD></TD>");
                strResult += ("<TD style='text-align: center;BACKGROUND-COLOR: #7EDFA8;' colspan='" + (dt_for_formative.Rows.Count + 2) + "' align='center'><B>FORMATIVE EVALUATION</B></TD>");
                strResult += ("<TD style='text-align: center;BACKGROUND-COLOR: #7EA8DF;' colspan='" + (dt_for_summetive.Rows.Count + 2) + "'align='center' ><B>SUMMETIVE EVALUATION</B></TD>");                
                strResult += ("<TD style='text-align: center;BACKGROUND-COLOR: GREY;'  align='center'><B>TOTAL</B></TD>");
                strResult += ("</TR>");
                strResult += ("<TR >");
                strResult += ("<TD style='width:70px;'  align='center'><B>SUBJECT CODE</B></TD>");
                strResult += ("<TD style='width:250px;'  align='center'><B>SUBJECT</B></TD>");
                foreach (DataRow rows in dt_for_formative.Rows)
                {
                    strResult += ("<TD style='text-align: center;BACKGROUND-COLOR: #7EDFA8;' align='center' ><B>" + Convert.ToString(rows["test_name"]).ToUpper() + "</B></TD>");
                }
                strResult += ("<TD style='text-align: center;BACKGROUND-COLOR: #7EDFA8;' align='center'><B>TOTAL (A)</B></TD>");
                strResult += ("<TD style='text-align: center;BACKGROUND-COLOR: #7EDFA8;' align='center' ><B>MIN MARKS</B></TD>");
                foreach (DataRow rows in dt_for_summetive.Rows)
                {
                    strResult += ("<TD style='text-align: center;BACKGROUND-COLOR: #7EA8DF;'  align='center'><B>" + Convert.ToString(rows["test_name"]).ToUpper() + "</B></TD>");
                }
                strResult += ("<TD style='text-align: center;BACKGROUND-COLOR: #7EA8DF;'  align='center'><B>TOTAL (B)</B></TD>");
                strResult += ("<TD style='text-align: center;BACKGROUND-COLOR: #7EA8DF;' align='center'><B>MIN MARKS</B></TD>");
                strResult += ("<TD style='text-align: center;BACKGROUND-COLOR: GREY;'  align='center'><B> (A+B)</B></TD>");
                strResult += ("</TR >");



                DataRow drformative = dt_formative_final.NewRow();
                DataRow drsummative = dt_summative_final.NewRow();

                for (int i = 0; i < dt_summative_final.Rows.Count; i++)
                {
                    int totalsum = 0;
                    int totalAB = 0;
                    drformative = dt_formative_final.Rows[i];
                    drsummative = dt_summative_final.Rows[i];
                    strResult += ("<TR class='subjectrow' value='" + (drformative["subjectCode"]) + "'>");
                    for (int j = 0; j < dt_formative_final.Columns.Count; j++)
                    {

                        if (j < 2)
                        {
                            strResult += ("<TD >");
                            strResult += ("<input  readonly type='text' class='exam test_headrname' value='" + (String.IsNullOrEmpty(Convert.ToString(drformative[j])) ? "-" : Convert.ToString(drformative[j])) + "' style='width: 100%;text-align: center;  text-transform: uppercase;'>");



                            strResult += ("</TD >");
                        }
                        else if (j == 10)
                        {
                            strResult1 += ("<TD >");
                            strResult1 += ("<input  id='MinMarks_A_" + (drformative["subjectCode"]) + "'  type='text' class='test_MinMarks ' value='"+ Convert.ToInt32(drformative[j]) + "' style='width: 100%;text-align: center;BACKGROUND-COLOR: #7EDFA8;' oninput ='validateInput(this,total_A_" + (drformative["subjectCode"]) + ")'>");
                            strResult1 += ("</TD >");
                        }
                        else
                        {
                            strResult += ("<TD >");
                            if (Convert.ToString(drformative[j]).ToUpper() == "NAA" || String.IsNullOrEmpty(Convert.ToString(drformative[j])))
                            {

                            }
                            else
                            {
                                totalsum += Convert.ToInt32(drformative[j]);

                            }
                            strResult += ("<input readonly ID=" + Convert.ToString(dt_for_formative.Rows[j - 2][0]).ToUpper() + "_" + (drformative["subjectCode"]) + " name=" + Convert.ToString(dt_for_formative.Rows[j - 2][0]).ToUpper() + "  onkeyup=markscount(" + Convert.ToString(dt_for_formative.Rows[j - 2][0]).ToUpper() + ",'" + (drformative["subjectCode"]) + "',this.value,'total_AB_" + (drformative["subjectCode"]) + "','total_A_" + (drformative["subjectCode"]) + "','total_B_" + (drformative["subjectCode"]) + "','A',this.id) id=exam_" + Convert.ToString(dt_for_formative.Rows[j - 2][0]).ToUpper() + "  type='text' class='exam test_headrname_A" + (drformative["subjectCode"]) + " ' value=" + (String.IsNullOrEmpty(Convert.ToString(drformative[j])) ? "-" : Convert.ToString(drformative[j])) + " style='width: 100%;text-align: center;BACKGROUND-COLOR: #7EDFA8;'>");


                            strResult += ("</TD >");
                        }


                    }
                    strResult += ("<TD >");
                    strResult += ("<input readonly id='total_A_" + (drformative["subjectCode"]) + "'  type='text' class='test_headrname ' value=" + totalsum + " style='width: 100%;text-align: center;BACKGROUND-COLOR: #7EDFA8;'>");

                    strResult += ("</TD >");
                    strResult += strResult1;
                    strResult1 = "";
                    totalAB += totalsum;
                    totalsum = 0;
                    for (int j = 0; j < dt_summative_final.Columns.Count; j++)
                    {
                        if (j < 2)
                        {

                        }
                        else if (j == 5)
                        {
                            strResult1 += ("<TD >");
                            strResult1 += ("<input  id='MinMarks_B_" + (drsummative["subjectCode"]) + "'  type='text' class='test_MinMarks ' value='" + Convert.ToInt32(drsummative[j]) + "' style='width: 100%;text-align: center;BACKGROUND-COLOR: #7EA8DF;' oninput ='validateInput(this,total_B_" + (drsummative["subjectCode"]) + ")'>");
                            strResult1 += ("</TD >");
                        }
                        else
                        {
                            if (Convert.ToString(drsummative[j]).ToUpper() == "NAA" || String.IsNullOrEmpty(Convert.ToString(drsummative[j])))
                            {

                            }
                            else
                            {
                                totalsum += Convert.ToInt32(drsummative[j]);

                            }
                            strResult += ("<TD >");
                            strResult += ("<input readonly  ID=" + Convert.ToString(dt_for_summetive.Rows[j - 2][0]).ToUpper() + "_" + (drformative["subjectCode"]) + "  name=" + Convert.ToString(dt_for_summetive.Rows[j - 2][0]).ToUpper() + "  onkeyup=markscount(" + Convert.ToString(dt_for_summetive.Rows[j - 2][0]).ToUpper() + ",'" + (drsummative["subjectCode"]) + "',this.value,'total_AB_" + (drsummative["subjectCode"]) + "','total_A_" + (drsummative["subjectCode"]) + "','total_B_" + (drsummative["subjectCode"]) + "','B',this.id) id=exam_" + Convert.ToString(dt_for_summetive.Rows[j - 2][0]).ToUpper() + "  type='text' class='exam test_headrname_B" + (drsummative["subjectCode"]) + " ' value=" + (String.IsNullOrEmpty(Convert.ToString(drsummative[j])) ? "-" : Convert.ToString(drsummative[j])) + " style='width: 100%;text-align: center;BACKGROUND-COLOR: #7EA8DF;'>");


                            strResult += ("</TD >");
                            
                        }


                    }
                    strResult += ("<TD >");
                    strResult += ("<input readonly id='total_B_" + (drsummative["subjectCode"]) + "'  type='text' class='test_headrname ' value=" + totalsum + " style='width: 100%;text-align: center;BACKGROUND-COLOR: #7EA8DF;'>");
                    /// strResult += ("<input   type='text' class='test_headrname' value=" + totalsum + " style='width: 100%;text-align: center;BACKGROUND-COLOR: #7EA8DF;'>");
                    strResult += ("</TD >");
                    strResult += strResult1;
                    strResult1 = "";
                    totalAB += totalsum;
                    totalsum = 0;
                    strResult += ("<TD >");
                    strResult += ("<input  readonly id='total_AB_" + (drsummative["subjectCode"]) + "'   type='text' class='test_headrname'  value=" + totalAB + " style='width: 100%;text-align: center; BACKGROUND-COLOR: grey;'>");
                    /// strResult += ("<input   type='text' class='test_headrname' value=" + totalAB + " style='width: 100%;text-align: center;BACKGROUND-COLOR:grey;'>");
                    strResult += ("</TD >");
                    strResult += ("</TR >");
                    totalAB = 0;

                }
                foreach (DataRow rows in dtfinal.Rows)
                {
                    strResult += ("<TR>");
                    for (int i = 0; i < dtfinal.Columns.Count; i++)
                    {

                        strResult += ("<TD >");
                        strResult += ("<input readonly  type='text' class='test_headrname' value=" + (String.IsNullOrEmpty(Convert.ToString(rows[i])) ? "-" : Convert.ToString(rows[i])) + " style='width: 100%;text-align: center;BACKGROUND-COLOR: #7EA8DF;'>");
                        strResult += ("</TD >");



                    }


                    strResult += ("</TR >");

                }


                //strResult += ("<TR ID='submit_tr'>");

                //strResult += ("<Td  style='width:10px;' align='center' colspan='19'>");
                //strResult += ("<a href='#' onclick=submitdata('" + year + "') class='btn btn-info btn-xs'><b>SUBMIT</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a> ");

                //strResult += ("</Td>");
                //strResult += ("</TR>");
                BusinessEntities business = new BusinessEntities();
                business.Name = strResult;
                ilist.Add(business);
            }

            



            

        }
        catch (Exception ec)
        {
            return null;
        }
        return ilist;
    }
    [WebMethod]
    public static List<BusinessEntities> fngetsem_(string BatchCode,string strclass)
    {
        OperationClass opration = new OperationClass();
        //DataRow rowb = new DataRow();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string select = string.Format(@"select A.EXAM_ID,A.EXAM_NAME,A.ID from (select * from  TBL_EXAM_MASTER WHERE EXAM_ID IN (1,2,6,8,10)) A
JOIN
(select Semester from tblcoursemaster where Acadmic_year={0} and BatchCode='{1}' and Class_Name='{2}' ) B
on A.EXAM_ID=B.Semester GROUP BY A.EXAM_ID,A.EXAM_NAME,A.ID ORDER BY A.ID", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCode, strclass);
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
    public static List<BusinessEntities> fnget_standard_for_coursemaster(string batchcode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();

        try
        {
            string abc = string.Format(@"select seqence_no,Batch_for from tblbatchmaster 
where Acadmic_Year={0} and BatchCode='{1}' and Batch_for 
 in (SELECT class_name FROM tblcoursemaster WHERE Acadmic_Year={0}) order by seqence_no", Convert.ToInt32(HttpContext.Current.Session["Year"]), batchcode);
            DataTable dt = opration.GetTable4Command(abc);
            foreach (DataRow dr in dt.Rows)
            {
                BusinessEntities bussiness = new BusinessEntities();

                bussiness.Name = Convert.ToString(dr["Batch_for"]).ToUpper();



                ilist.Add(bussiness);




            }
        }
        catch (Exception rt)
        {

        }
        return ilist;
    }
         [WebMethod]
    public static List<BusinessEntities> insertmarks(List<Course> Course)

    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();
        foreach (var item in Course)
        {
            string batchcode = item.batchcode, strclass = item.strclass, subjectcode = item.subjectcode, subjectname = item.subjectname, examid = item.examid, marks = item.marks, year = item.year, MinMarks = item.MinMarks,sem=item.sem;

            string insertstatement = "", selectstatment = "";
            int SUBCODE = Convert.ToInt32(subjectcode);
            string con = "";
            con = string.Format(@"select 'and semester in('+ convert (varchar ,unit)+','+  convert (varchar ,sem)+')'  as sem  from tbl_exam_master where EXAM_ID='{0}'", sem);
            con = opration.ExecuteScalar4Command(con);
           
            if (examid == "16")
            {

            }
            DataTable dt = new DataTable();
            selectstatment = string.Format(@"select semester from tbl_test_type where acadmic_year={0} and class_id='{1}' and id={2} {3}", Convert.ToInt32(HttpContext.Current.Session["Year"]), strclass, examid, con);
            dt = opration.GetTable4Command(selectstatment);
            foreach (DataRow row in dt.Rows)
            {

                //BatchCode,class_name,Semester,subjectCode,Title,Exam,MinMarks,MaxMarks,acadmic_year,created_by
                insertstatement = string.Format(@" if exists ( select * from tblcoursemaster  where class_name='{1}' and Semester={2} and subjectCode='{3}' and Exam={5}  and acadmic_year={8})

begin 
update tblcoursemaster set MaxMarks='{7}',Title='{4}',MinMarks='{6}' where class_name='{1}' and Semester={2} and subjectCode='{3}' and Exam={5}  and acadmic_year={8} 
end
else
begin 
insert into tblcoursemaster (BatchCode,class_name,Semester,subjectCode,Title,Exam,MinMarks,MaxMarks,acadmic_year,created_by,created_on)values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}',GETDATE())

end ", batchcode,
        strclass,
        row["semester"],
        subjectcode,
        subjectname,
        examid,
        MinMarks,
        marks,

        Convert.ToInt32(year),
        Convert.ToInt32(HttpContext.Current.Session["UserID"]));
                string strResult = opration.ExecuteScalar4Command(insertstatement);
            }


           
        }
        BusinessEntities bs = new BusinessEntities();

        bs.Name = "100";
        ilist.Add(bs);

        return ilist;
    }


    public class Course
    {
        public string batchcode { get; set; }
        public string strclass { get; set; }
        public string subjectcode { get; set; }
        public string subjectname { get; set; }
        public string examid { get; set; }
        public string marks { get; set; }
        public string year { get; set; }
        public string MinMarks { get; set; }
        public string sem { get; set; }
    }




}
