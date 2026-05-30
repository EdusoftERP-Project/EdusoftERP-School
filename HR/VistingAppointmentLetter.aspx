<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master"
 AutoEventWireup="true" CodeFile="VistingAppointmentLetter.aspx.cs" Inherits="HR_VistingAppointmentLetter" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
  <%--  <link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />--%>
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        .style1
        {
            width: 18%;
        }
        .style2
        {
            text-transform: uppercase;
            width: 10%;
        }
        .style3
        {
            position: relative;
            min-height: 1px;
            float: left;
            text-transform: uppercase;
            width: 18%;
            padding-left: 15px;
            padding-right: 15px;
            margin-left: 20px;
        }
        
        .ui-menu
        {
            list-style: none;
            padding: 2px;
            margin: 0;
            display: block;
            float: left;
        }
        .ui-menu .ui-menu
        {
            margin-top: -3px;
        }
        .ui-menu .ui-menu-item
        {
            margin: 0;
            padding: 0;
            zoom: 1;
            float: left;
            clear: left;
            width: 100%;
        }
        .ui-menu .ui-menu-item a
        {
            text-decoration: none;
            display: block;
            padding: .2em .4em;
            line-height: 1.5;
            zoom: 1;
        }
        .ui-menu .ui-menu-item a.ui-state-hover, .ui-menu .ui-menu-item a.ui-state-active
        {
            font-weight: normal;
            margin: -1px;
        }
    </style>
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript">
        $(document).ready(function () {
            debugger;
            $("#tblPost").hide();


            $('#ddlPost').on('change', function () {
                $('#tableNew').show();
                DisplayByPostInfo();
            });



            $('#txtcandidate').bind('keyup', function (e) {
                debugger;
                if (LTrim($('#txtcandidate')[0].value) != "") {
                    if ($('#txtcandidate')[0].value.length >= 1) {
                        fngetCandidate();
                    }
                }
            });

            $('#txtcandidate').bind('keydown', function (e) {
                debugger;
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if (LTrim($('#txtcandidate')[0].value) == "")
                        fngetCandidate();
                }
            });

            $("#rbtAddition").attr("selected", true);
            $("#rbtUpdation").attr("selected", false);
            $("#txtName").focus();

            if ($("#rbtAddition").is(":checked")) {
                debugger;
                $("#btnUpdate").hide();
                $("#btnSubmit").show();
                $("#txtbankname").focus();
                $("#tableUpdate").hide();
                $("#tableNew").show();
                $("#tblPost").hide();
                DisplayAppointmentLetter();
            }
            else {
                $("#btnUpdate").show();
                $("#btnSubmit").hide();
                $("#tblPost").show();
                $("#tableUpdate").show();
                $("#tableNew").hide();
            }


            $("#rbtAddition").on("click", function () {
                debugger;
                if ($("#rbtAddition").is(":checked")) {
                    $("#tblcandidate").show();
                    $("#tblPost").hide();
                    $("#tableUpdate").hide();
                    $("#tableNew").show();
                    $("#tblPost").hide();
                    DisplayAppointmentLetter();
                }

                else {
                    $("#btnUpdate").show();
                    $("#btnSubmit").hide();
                    $("#txtbankname").focus();
                    $("#tableUpdate").show();
                    $("#tableNew").hide();
                }
            });

            $("#rbtUpdation").on("click", function () {
                debugger;
                if ($("#rbtUpdation").is(":checked")) {
                    $("#tblcandidate").hide();
                    $("#tableNew").hide();
                    $("#tblPost").show();
                    UpdateAppointmentLetter();
                }
                else {
                    $("#btnUpdate").hide();
                    $("#btnSubmit").show();
                    $("#tableUpdate").hide();
                    $("#tableNew").show();
                }
            });
        });

        function fngetCandidate() {
            debugger;
            deleteRow('tableNew');
            $.ajax({
                type: "POST",
                url: "VistingAppointmentLetter.aspx/GetAppointmentLetter",
                data: "{Name:'" + $('#txtcandidate')[0].value + "',Post:'" + $("#ddlPost option:selected").text() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $("#tableNew").show();
                    $("#tableNew").find("tbody").empty();
                    var data = JSON.parse(msg.d);
                    $.each(data, function (index, obj) {

                        $("#tableNew").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.Post + "</td> <td>" + obj.Name + " </td><td>" + obj.Interview_Date + "</td><td>" + obj.Email + "</td> <td><a href='javascript:void(0);' style='text-decoration: none;' onclick=DownloadAppointmentLetter('" + obj.Id + "')>Download</a></td> </tr>");
                    });
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;
                }
            });
        }

        function DisplayByPostInfo() {
            deleteRow('tableNew', 0);
            debugger;
            $.ajax({
                type: "POST",
                url: "VistingAppointmentLetter.aspx/DisplayByPostInfo",
                data: "{Post:'" + $("#ddlPost option:selected").text() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        $("#tableNew").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.Post + "</td> <td>" + obj.Name + " </td><td>" + obj.Interview_Date + "</td><td>" + obj.Email + "</td><td><a href='javascript:void(0);' style='text-decoration: none;' onclick=DownloadAppointmentLetter('" + obj.Id + "')>Download</a></td></tr>");
                    });
                },
                error: function (result) {
                    alert("error"); DisplayByPostInfo
                }
            });
        }


        function DisplayAppointmentLetter() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "VistingAppointmentLetter.aspx/GetCandidateName",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    $("#tableNew").show();
                    $("#tableNew").find("tbody").empty();
                    var data = JSON.parse(msg.d);
                    $.each(data, function (index, obj) {

                        $("#tableNew").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.Post + "</td> <td>" + obj.Name + " </td><td>" + obj.Interview_Date + "</td><td>" + obj.Email + "</td> <td><a href='javascript:void(0);' style='text-decoration: none;' onclick=DownloadAppointmentLetter('" + obj.Id + "')>Download</a></td> </tr>");
                    });
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;

                }
            });
        }


        function UpdateAppointmentLetter() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "VistingAppointmentLetter.aspx/UpdateAppointmentLetter",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    $("#tableNew").show();
                    $("#tableNew").find("tbody").empty();
                    var data = JSON.parse(msg.d);
                    $.each(data, function (index, obj) {

                        // $("#tableNew").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.Post + "</td> <td>" + obj.Name + " </td><td>" + obj.Interview_Date + "</td><td>" + obj.Email + "</td> <td><a href='javascript:void(0);' style='text-decoration: none;' onclick=DownloadAppointmentLetter('" + obj.Id + "')>Download</a></td> </tr>");
                        $("#tableNew").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.Post + "</td> <td>" + obj.Name + " </td><td>" + obj.Interview_Date + "</td><td>" + obj.Email + "</td> <td><a href='#' onclick='DownloadAppointmentLetter(" + obj.Id + ")' class='btn btn-info btn-xs'><b>Download</b>&emsp;<span class='glyphicon glyphicon-Download'></span></a></td> </tr>");

                    });
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;

                }
            });
        }
        function DownloadAppointmentLetter(Id)
         {
            debugger;
            jConfirm('Download?', 'Confirm Action', function (r) {
                if (r) {
                    //fnAppointmentLetterForVisiting();
                    //window.open("GenerateAppointmentLetterForVisiting.aspx/CreateHTML?id=" + Id);
                    DownloadAppointmentLetter(Id);

                }
            });
        }

      
        //creating html//
        function DownloadAppointmentLetter(Id) {

            debugger;
            $.ajax({
                type: "POST",
                //data: "{}",
                url: "VistingAppointmentLetter.aspx/CreateAppointmentLetter",
                data: "{Id:'" +Id + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    jAlert('Success.', 'Information Message', function (r) {
                    });
                    window.open("../reportfiles/Appointment_Letter_Visiting.html");
                    //window.open("http://localhost:5420/kamlaRaheja%20-%20Copy/reportfiles/Appointment_Letter_Visiting.html");
                   // Appointment_Letter_Visiting
                   // $.each(JSON.parse(msg.d), function (index, obj) {
                     //   $("#ddlPost").append("<option value='" + obj.Id + "'>" + obj.Post + "</option>");
                   // });

                },
                error: function (msg) {
                    jAlert('ERRor. Try again.', 'Error Message', function (r) {
                    });
                }
            });
        }


        function GetPostList() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "VistingAppointmentLetter.aspx/GetPostList",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    $("#ddlPost").empty();
                    $("#ddlPost").append("<option value='0'>YYY</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        $("#ddlPost").append("<option value='" + obj.Id + "'>" + obj.Post + "</option>");
                    });
                },
                error: function (msg) {
                    jAlert('Post cannot be added. Try again.', 'Error Message', function (r) {
                    });
                }
            });
        }
        GetPostList();

    </script>
    <input type="hidden" value="HR" class="pageHead" />
   <%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        HR >> Visiting Appointmrnt Letter </span>--%>
    <table style="width: 70%;" class="table table-bordered" id="table2" align="center"
        border="0">
            <tr>
              <td id="g43" align="center">
                <a href="VistingAppointmentLetter.aspx" ><input type="radio" value="9" id="rbtmonth"  class="inputRadio"
                    name="menu" onclick="window.open('VistingAppointmentLetter.aspx','_self');" />TEACHER</a>&nbsp;&nbsp;
                <a href="VistingAppointmentLetter.aspx"><input type="radio" value="3"  id="rbtcomputer" checked="checked" class="inputRadio" 
                   name="menu" onclick="window.open('VistingAppointmentLetter.aspx','_self');" />VISITING FACULTY</a>
                </td>
            </tr>  
        <tr>
            <td colspan="4" align="center">
                <input type="radio" value="1" id="rbtAddition" checked="checked" class="inputRadio"
                    name="Chknewupdate" />
                NEW&nbsp;&nbsp;
                 <input type="radio" value="2" id="rbtUpdation" class="inputRadio" name="Chknewupdate" />DUPLICATE
               
            </td>
        </tr>
    </table>
         <table id="tblcandidate" class="data-table" style="width: 100%;">
          <tr>
                <td style="width:40%; padding-left:20%;">
                    Candidate Name
                </td>
                <td>
                    <input id="txtcandidate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" 
                    style="width:30%;"/>
                </td>
               <td colspan="2">
              </td>
            </tr>
            </table>
        <table id="tblPost" class="data-table" style="width: 100%;">
        <tr>
        <td style="width:40%; padding-left:20%;">
                 Post
                </td>
             <td style="width: 200px;">
                <select id="ddlPost" class="form-control input-sm" style="width: 200px;">
                <option>YYY</option>
                </select>
            </td>
            </tr>       
            </table>
   
     <table id="tableNew" class="data-table" style="width: 100%;">
     <thead>
        <tr>
            <td style="width:1%;">
                Sr.No
            </td>
            <td style="width:  2%;">
                Post
            </td>
            <td style="width: 4%;">
                Name
            </td>
            <td style="width: 3%;">
                Interview_Date
            </td>
            <td style="width: 3%;">
                Email
            </td>
            <td style="width: 2%;">
                Download
            </td>
        </tr>
        </thead>
        <tbody>
        </tbody>
    </table>
</asp:Content>

