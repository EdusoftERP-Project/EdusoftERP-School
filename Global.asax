<%@ Application Language="C#" %>
<%@ Import Namespace="System.Web.Routing" %>
<%@ Import Namespace="System.Configuration" %>
<%@ Import Namespace="System.Data.SqlClient" %>
<%@ Import Namespace="System.Net.Http" %>
<%@ Import Namespace="System.Threading.Tasks" %>
<%@ Import Namespace="System.Threading" %>
<%@ Import Namespace="System.Data" %>
<%@ Import Namespace="System.Collections.Generic" %>
<%@ Import Namespace="System.Web" %>

<script runat="server">
    private static bool _warmUpCompleted = false;
    private static readonly object _warmUpLock = new object();
        private static System.Timers.Timer _reminderTimer = null;
    void Application_Start(object sender, EventArgs e)
    {
        RegisterRoutes(RouteTable.Routes);
        InitializeReminderDaemon();
    }

    void Application_BeginRequest(object sender, EventArgs e)
    {
        if (HttpContext.Current.Request.RawUrl == "/")
        {
            HttpContext.Current.Response.Redirect("~/ERPLoginScreen", true);
            HttpContext.Current.Response.Redirect("~/splashscreen.aspx", true);
            try
            {
                if (!_warmUpCompleted)
                {
                    lock (_warmUpLock)
                    {
                        if (!_warmUpCompleted)
                        {
                            _warmUpCompleted = true;
                            string baseUrl = string.Empty;
                            if (HttpContext.Current.Request.Url != null)
                            {
                                baseUrl = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority);
                                WarmUpAsync(baseUrl); // Start async call safely
                            }


                        }
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
    }

    static void RegisterRoutes(RouteCollection AruAccess)
    {
        OperationClass aru = new OperationClass();
        string[] aruName = { };
        object[] aruValue = { };
        DataTable Dt = aru.Arvind_Returndt("Arvind_GetAllMenuData", aruName, aruValue);
        for (int i = 0; i < Dt.Rows.Count; i++)
        {
            try
            {
                string urlWithTilde = Convert.ToString(Dt.Rows[i]["url"]).Trim();
                if (string.IsNullOrEmpty(urlWithTilde) || !urlWithTilde.StartsWith("~/"))
                {
                    urlWithTilde = "~/Home";
                }
                AruAccess.MapPageRoute(Convert.ToString(Dt.Rows[i]["menu_name"]), Convert.ToString(Dt.Rows[i]["Showurl"]), urlWithTilde);
            }
            catch (Exception Aru)
            {
                Console.WriteLine("Come Back Aru 2026", Aru.Message.ToString());
                continue;
            }
        }
    }

    private async Task WarmUpAsync(string baseUrl)
    {
        await Task.Delay(1000);
        List<string> pageUrls = new List<string>();
        try
        {
            foreach (RouteBase routeBase in RouteTable.Routes)
            {
                Route route = routeBase as Route;
                if (route != null)
                {
                    string relativeUrl = route.Url;
                    if (!string.IsNullOrWhiteSpace(relativeUrl))
                    {
                        string safeUrl = System.Text.RegularExpressions.Regex.Replace(relativeUrl, @"\{[^}]+\}", "");
                        string fullUrl = baseUrl.TrimEnd('/') + "/" + safeUrl.TrimStart('/');
                        if (!fullUrl.Contains("NULL"))
                        {
                            pageUrls.Add(fullUrl);
                        }
                        else
                        {
                            string aru=(fullUrl);
                        }
                    }
                }
            }
        }
        catch (Exception)
        {

            throw;
        }


        using (HttpClient client = new HttpClient())
        {
            foreach (string url in pageUrls)
            {
                try
                {
                    await client.GetStringAsync(url);
                }
                catch
                {
                    // Log error
                }
            }
        }
    }
    protected void Application_AcquireRequestState(object sender, EventArgs e)
    {
        if (HttpContext.Current.Session != null && HttpContext.Current.Session["UserName"] != null)
        {
            OperationClass aru = new OperationClass();
            string[] aruName = { "@UserName" };
            object[] aruValue = { HttpContext.Current.Session["UserName"].ToString() };
            DataTable Dt = aru.Arvind_Returndt("Arvind_CheckHostingExpired", aruName, aruValue);
            if (Dt == null)
                Dt = aru.GetTable4Command(string.Format(@"if( lower('{0}')!='superadmin') begin select case when cast(hostingExpiryDate as date)< cast(getdate() as date) then 1 else 0  end Msg from tblorgmaster end else begin select 0 Msg end ", HttpContext.Current.Session["UserName"].ToString()));
            string currentPage = HttpContext.Current.Request.Url.AbsolutePath.ToLower();
            if (!currentPage.Contains("frmlogin.aspx"))
            {
                if (Convert.ToBoolean(Dt.Rows[0]["Msg"]))
                {
                    HttpContext.Current.Session.Clear();
                    HttpContext.Current.Session.Abandon();
                    Response.Redirect("~/frmLogin.aspx?HostingVerify=1", true);
                }
            }
        }
    }

        private void InitializeReminderDaemon()
        {
            try
            {
                if (_reminderTimer != null) return;
                
                _reminderTimer = new System.Timers.Timer();
                _reminderTimer.Interval = 120000;
                _reminderTimer.AutoReset = true;
                _reminderTimer.Elapsed += (sender, e) =>
                {
                    try
                    {
                    
                        var service = new TeacherReplacementService();
                        service.ProcessUpcomingLectureReminders();
                        service.ProcessPeriodByPeriodReplacements();
                        service.ProcessUpcomingLectureReminders();
                    }
                    catch (Exception)
                    {
                       
                    }
                };
                _reminderTimer.Start();
            }
            catch (Exception)
            {
                
            }
        }
</script>




