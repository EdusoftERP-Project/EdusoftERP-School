using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
//using MySql.Data.MySqlClient;
using System.Data.SqlClient;
using System.Web.Configuration;
public partial class Website : System.Web.UI.Page
{   
    protected void Page_Load(object sender, EventArgs e)
    {
        Response.Redirect("../website/index.aspx", false);        
    }
   
}