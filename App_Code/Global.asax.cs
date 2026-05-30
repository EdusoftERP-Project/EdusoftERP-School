using System;
using System.Web;
using System.Web.Routing;


namespace DemoSchoolProject
{
    public class Global : System.Web.HttpApplication
    {
        private static System.Timers.Timer _reminderTimer = null;

        void Application_Start(object sender, EventArgs e)
        {
            RoutePage(RouteTable.Routes);
            
            
            InitializeReminderDaemon();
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
                    }
                    catch (Exception)
                    {
                       
                    }
                };
                _reminderTimer.Start();
            }
            catch (Exception)
            {
                // Silent boot fail protection
            }
        }

        static void RoutePage(RouteCollection route)
        {
            route.MapPageRoute("P2", "xyz", "~/weblogin/Registration.aspx");
        }
    }
}
