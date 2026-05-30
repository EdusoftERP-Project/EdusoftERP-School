<%@ Page Title="" Language="C#" MasterPageFile="~/TeachersLogin/TeacherMaster.master" AutoEventWireup="true" CodeFile="StudentTimetableT.aspx.cs" Inherits="TeachersLogin_StudentTimetable" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<link href="../App_Themes/navmenu.css" rel="stylesheet" type="text/css" />
    <link href="../App_Themes/Theme1/datePickerCalender.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" type="text/css" href="../App_Themes/jquery-ui-1.8.9.custom.css" />
    <link href="../App_Themes/jquery.alerts.css" rel="stylesheet" type="text/css" />
    <link rel="SHORTCUT ICON" href="../signumlogo.ico" />
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css" />
    <link href="../css/jquery-ui-1.9.2.custom.min.css" rel="stylesheet" type="text/css">
    </link>
    <script src="../bower_components/jquery/jquery.min.js" type="text/javascript"></script>
    <script src="../bower_components/bootstrap/dist/js/bootstrap.min.js" type="text/javascript"></script>
    <script src="../bower_components/bootstrap/dist/js/bootstrap.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <link href="../css/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
    
<style type="text/css">
        .header
        {
            color: #ffffff;
            font-size: 27px;
            padding: 10px;
            text-align: center;
        }
        
        .bigicon
        {
            font-size: 35px;
            color: Black;
            text-align: center;
        }
    </style>
    
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            debugger;

            //            var studcode = <%=Session["StudentCode"]%>;
            //            var AcadmicCode = <%=Session["Year"]%>;
            //         GetPersonalInformation(studcode,AcadmicCode);
            GetPersonalInformation();

            //            var currentYear = '<%=Session["acadmicyear"] %>';
            //            var StudentCode = '<%=Session["StudentCode"] %>';
            //            var StudentName = '<%=Session["Studentname"] %>';
            //            fngetCandidate();
        });

        //function GetPersonalInformation(studcode,AcadmicCode) {
        //    debugger;
        //            //Code to get student personal information
        //            $.ajax({
        //                type: "POST",
        //                url: "StudentTimetable.aspx/GetPersonal",
        //                data: "{StudentCode:'" + studcode + "', AcadmicYearCode: '" + AcadmicCode + "'}",
        //                contentType: "application/json; charset=utf-8",
        //                dataType: "json",
        //                cache: true,
        //                success: function(msg) {
        //                    if (msg != null) {
        //                        if (msg.d != "null") {
        //                            if (msg.d.length > 0) {
        //                                $('#autoCompleteStudentPersonal').show();
        //                                 displayTimetable(msg);
        //                            }
        //                        }
        //                    }
        //                },
        //                error: function(msg) {
        //                    alert('Error: ' + msg);
        //                }
        //            });
        //        }

        function GetPersonalInformation() {
            debugger;
            //Code to get student personal information
            $.ajax({
                type: "POST",
                url: "StudentTimetableT.aspx/GetPersonal",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                cache: true,
                success: function (msg) {
                    if (msg != null) {
                        if (msg.d != "null") {
                            if (msg.d.length > 0) {
                                $('#autoCompleteStudentPersonal').show();
                                displayTimetable(msg);
                            }
                        }
                    }
                },
                error: function (msg) {
                    alert('Error: ' + msg);
                }
            });
        }

    </script>
   <div id="studtime"> 
    <form >

    </form>
   

   
   
   </div>

</asp:Content>



