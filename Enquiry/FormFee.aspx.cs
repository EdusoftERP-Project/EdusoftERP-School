using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Text;
using System.Web.Services;
using System.Windows.Documents;


public partial class Enquiry_FormFee : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    [WebMethod]
    public static List<insertDetails> insert(string batch, string classid, string formfee, string updation, string hidden)
    {
        string result="";
        List<insertDetails> list = new List<insertDetails>();
        string insertstatement = "";
        string condition = "";
        if (batch != "YYY")
        {
            condition += " where batch='" + batch + "'";
        }
       
        OperationClass op = new OperationClass();
        try
        {
            if (updation == "1")
            {

                insertstatement = string.Format(@"if not exists(select * from tblformfee where batch='{0}' and Standard='{1}')
           begin insert into tblformfee(batch,Standard,Form_fee,Created_By,Created_On) values('{0}','{1}',{2},{3},getdate()) select 100 end else begin select 50 end", batch, classid, formfee, HttpContext.Current.Session["UserId"]);
                 result = op.ExecuteScalar4Command(insertstatement);
            }
            else
            {

                insertstatement = string.Format(@"select * from tblformfee {0}", condition);
                    DataTable dt = op.GetTable4Command(insertstatement);
                    if (dt.Rows.Count > 0)
                    foreach (DataRow row in dt.Rows)
                    {
                        list.Add(new insertDetails
                        {
                            ID = Convert.ToInt32(row["BatchID"]),
                            BatchCode = Convert.ToString(row["batch"]),
                            Classname = Convert.ToString(row["Standard"]),
                            ClassFor = Convert.ToString(row["Form_fee"])
                        });

                    }

                else
                {
                    insertstatement = string.Format(@"if exists(select * from tblformfee where batch='{0}' and Standard='{1}')
                   begin update tblformfee set batch='{0}',Standard='{1}',Form_fee={2} where batchID={3} select 10 end else begin select 200 end",batch,classid,formfee,hidden);
                    result = op.ExecuteScalar4Command(insertstatement);
                    
                }
            }
        }
        catch (Exception)
        {

        }
        return list;
    }

    public class insertDetails
    {
        public int ID { get; set; }
        public string BatchCode { get; set; }
        public string Classname { get; set; }
        public string ClassFor { get; set; }
        public string AadharNo { get; set; }
    }

    [WebMethod]
    public static List<updateDetails> update(string code)
    {
         List<updateDetails> list = new List<updateDetails>();

        OperationClass op=new OperationClass();
        try
        {
            string update = string.Format(@"select * from tblformfee where batchID={0}", code);
            DataTable dt = op.GetTable4Command(update);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new updateDetails
                    {
                        ID = Convert.ToInt32(row["batchID"]),
                        BatchFor = Convert.ToString(row["batch"]),
                        Classname = Convert.ToString(row["Standard"]),
                        ClassFor = Convert.ToString(row["Form_fee"])
                    });
                }
            }
        }
        catch (Exception)
        {
        }
        return list;
    }

    public class updateDetails
    {
        public int ID { get; set; }
        public string BatchFor { get; set; }
        public string Classname { get; set; }
        public string ClassFor { get; set; }
    }
}