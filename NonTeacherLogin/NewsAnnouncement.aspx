<%@ Page Title="" Language="C#" MasterPageFile="~/NonTeacherLogin/NonTeacherMaster.master" AutoEventWireup="true" CodeFile="NewsAnnouncement.aspx.cs" Inherits="NonTeacherLogin_NewsAnnouncement" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
 <style type="text/css">
        .form_label
        {
            text-transform: capitalize;
            text-align: right;
            color: #3773AF;
            font-family: Verdana;
            font-size: 0.95em;
            font-weight:bold;
        }
        .form_value
        {
            text-transform: uppercase;
            font-family: Verdana;
            font-size: 0.95em;
            color: black;
        }
        .table_value
        {
            text-transform: capitalize;
            text-align: center;
            font-family: Verdana;
            font-size: 0.95em;
            font-weight:bold;
            color: black;
        }
        .table_label
        {
            text-transform: uppercase;
            font-family: Verdana;
            font-size: 0.95em;
        }
        table
        {
            border-collapse: collapse;
        }
    </style>
 <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../fancyapps/lib/jquery.mousewheel-3.0.6.pack.js" type="text/javascript"></script>
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5"
        media="screen" />
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css" />
    <link href="../css/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
   
         
    
        <script type="text/javascript" language="javascript">
            $(document).ready(function () {
                debugger;
                getexistingnews();
            });
            function getexistingnews() {
                debugger;
                $.ajax({
                    type: "POST",
                    url: "NewsAnnouncement.aspx/getdetails",
                    data: "{}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg !== "") {
                            if (msg.d != "" && msg.d != null) {
                                $('#newsupdation').find("tr:gt(0)").remove();
                                $.each(msg.d, function (index, item) {
                                    $('#newsupdation').append("<tr><td align='center' class='table_value'>" + parseInt(parseInt(index) + 1) + "</td><td align='center' class='table_value'>" + item.FatherName + "</td><td align='center' class='table_value'>" + item.Date + "</td><td align='center' class='table_value'>" + item.Time + "</td><td align='center' class='table_value'>" + (item.Subject).toUpperCase() + "</td><td align='center' class='table_value'>" + item.School + "</td></tr>");
                                });
                            }
                        }
                        else {
                            jAlert('Record not found', 'Information Message');
                        }
                    },
                    error: function (msg) {
                        jAlert('Error Describe', 'Error Message');
                    }
                });
            }
        </script>    
    <form>
    <table style="width: 100%;">
            <tr align="left">
                <td align="left" class="header">
                   &emsp;&emsp; News and Announcement
                </td>
            </tr>
        </table>
        <table id="newsupdation" class="table table-bordered">
        <tr  style="text-align: center; background-color: Silver; color: #000000; height: 20px;"
                class="table_label">
            <td align="center">
                Sr.no
            </td>
            <td align="center">
                Announcement From
            </td>
            <td align="center">
                Date
            </td>
            <td align="center">
                Time
            </td>
            <td align="center">
                Subject
            </td>
            <td align="center" style="width:250px;">
                Description
            </td>          
        </tr>
    </table>
    </form> 
</asp:Content>





