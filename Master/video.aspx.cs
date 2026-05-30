using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;

public partial class Master_video : System.Web.UI.Page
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

        if (!IsPostBack)
        {

            BindGrid();
         
            string constring = ConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString;
            OperationClass op=new OperationClass ();
              using (SqlConnection con = new SqlConnection(constring))
              {
                   using (SqlCommand cmd = new SqlCommand())
            {

                string str =op.ExecuteScalar4Command (string.Format(@"select companycode from tblcompanymaster where isselected=1"));

                Session["Year"] = str;
            }
              }
              binddata();
              BindDropDownList2("0");
        }

    }

    protected void Upload(object sender, EventArgs e)
    {
        using (BinaryReader br = new BinaryReader(FileUpload2.PostedFile.InputStream))
        {
            byte[] bytes = br.ReadBytes((int)FileUpload2.PostedFile.InputStream.Length);
            string StudentName = DropDownList1.SelectedItem.Text.ToString();
             string classname = DropDownList2.SelectedItem.Text.ToString();
            string n = String.Format("{0}", Request.Form["ddlclass"]);
            string strConnString = ConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString;
            using (SqlConnection con = new SqlConnection(strConnString))
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.CommandText = "insert into tblFiles(Name, ContentType, Data,batch,classname,book_name) values (@Name, @ContentType, @Data,@DropDownList1,@DropDownList2,@text)";
                    cmd.Parameters.AddWithValue("@Name", Path.GetFileName(FileUpload2.PostedFile.FileName));
                    cmd.Parameters.AddWithValue("@ContentType", "video/mp4");
                    cmd.Parameters.AddWithValue("@Data", bytes);
                    cmd.Parameters.AddWithValue("@DropDownList1", StudentName);
                    cmd.Parameters.AddWithValue("@DropDownList2", classname);
                    cmd.Parameters.AddWithValue("@text",TextBox1.Text);
      
                    cmd.Connection = con;
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
        }
        Response.Redirect(Request.Url.AbsoluteUri);
    }



    private void binddata()
    {
        string constring = ConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString;
        using (SqlConnection con = new SqlConnection(constring))
        {
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "select batchid,BatchCode from tblbatchcodemaster where acadmic_year=" +Session["Year"]+ "order by batchid asc";
                cmd.Connection = con;
                con.Open();
                DropDownList1.DataSource = cmd.ExecuteReader();
                DropDownList1.DataTextField = "BatchCode";
                DropDownList1.DataValueField = "batchid";
                DropDownList1.DataBind();
                con.Close();
            }
        }
        DropDownList1.Items.Insert(0, new ListItem("Select Section", "0"));
    }



    private void BindDropDownList2(string field)
    {
        string GetConnectionString=ConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString;
         DataTable dt = new DataTable();
        SqlConnection connection = new SqlConnection((GetConnectionString));





        try
        {
            connection.Open();
            string sqlStatement = "select distinct class_name from tblclassmaster WHERE batchcode ='" + field + "'and acadmic_year=" + Session["Year"];
            SqlCommand sqlCmd = new SqlCommand(sqlStatement, connection);
            sqlCmd .Parameters.AddWithValue("@Value1", field);
            SqlDataAdapter sqlDa = new SqlDataAdapter(sqlCmd);
            sqlDa.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                DropDownList2.DataSource =dt;
                DropDownList2.DataTextField = "class_name";
                DropDownList2.DataValueField = "class_name";       
                DropDownList2.DataBind();
            }
        }
        catch (System.Data.SqlClient.SqlException ex)
        {
            string msg = "Fetch Error:";
            msg += ex.Message;
            throw new Exception(msg);
        }
        finally
        {
            connection.Close();
        }
    }



    protected void changeevent(object sender, EventArgs e)
    {

        BindDropDownList2(DropDownList1.SelectedItem.Text);
  
    }





    protected void DownloadFile(object sender, EventArgs e)
    {
        int id = int.Parse((sender as LinkButton).CommandArgument);
        byte[] bytes;
        string fileName, contentType;
        string constr = ConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString;
        using (SqlConnection con = new SqlConnection(constr))
        {
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "select Name, Data, ContentType from tblFiles where Id=@Id";
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Connection = con;
                con.Open();
                using (SqlDataReader sdr = cmd.ExecuteReader())
                {
                    sdr.Read();
                    bytes = (byte[])sdr["Data"];
                    contentType = sdr["ContentType"].ToString();
                    fileName = sdr["Name"].ToString();
                }
                con.Close();
            }
        }
        Response.Clear();
        Response.Buffer = true;
        Response.Charset = "";
        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        Response.ContentType = contentType;
        Response.AppendHeader("Content-Disposition", "attachment; filename=" + fileName);
        Response.BinaryWrite(bytes);
        Response.Flush();
        Response.End();
    }


    private void BindGrid()
    {
        string constr = ConfigurationManager.ConnectionStrings["SqlCon"].ConnectionString;
        using (SqlConnection con = new SqlConnection(constr))
        {
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "select Id, Name, batch, classname,upper(book_name) book_name from tblFiles";
                cmd.Connection = con;
                con.Open();
                GridView1.DataSource = cmd.ExecuteReader();
                GridView1.DataBind();
                con.Close();
            }
        }
    }
}