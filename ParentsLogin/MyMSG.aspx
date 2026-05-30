<%@ Page Title="" Language="C#" MasterPageFile="~/ParentsLogin/Student.master" AutoEventWireup="true" CodeFile="MyMSG.aspx.cs" Inherits="ParentsLogin_MyMSG" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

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
    <style type="text/css">
    </style>
        <script type="text/javascript" language="javascript">
            $(document).ready(function () {
                debugger;
                getexistingnews();
            });
            function getexistingnews() {
                debugger;
                $.ajax({
                    type: "POST",
                    url: "MyMSG.aspx/getdetails",
                    data: "{}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg !== "") {
                            if (msg.d != "" && msg.d != null) {
                                $('#newsupdation').find("tr:gt(0)").remove();
                                $.each(msg.d, function (index, item) {
                                    $('#newsupdation').append("<tr><td align='center'>" + parseInt(parseInt(index) + 1) + "</td><td align='center'>" + item.Date + "</td><td align='center'>" + (item.Subject).toUpperCase() + "</td><td align='center'>" + (item.School).toUpperCase() + "</td></tr>");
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
        <br />
            <tr align="left">
                <td align="left" class="header">
                   &emsp;&emsp;My Messages
                </td>
            </tr>
        </table>
        <table id="newsupdation" class="table table-striped table-bordered">
        <tr align="center" style=" color:Blue;">
            <td style="width: 5%; font-weight: bold;" >                
             Sr No.
            </td>
            <td style="width: 5%; font-weight: bold;">
               Date
            </td>
           
            <td style="width: 5%; font-weight: bold;">
                Subject
            </td>
            <td style="width: 10%; font-weight: bold;">
                Message
            </td>          
        </tr>
    </table>
    </form> 

</asp:Content>

