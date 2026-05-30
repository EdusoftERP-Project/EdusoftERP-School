<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="StudentAssignmentUpload.aspx.cs" Inherits="Entry_StudentAssignmentUpload" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css" />
     <link href="../bower_components/bootstrap/dist/css/bootstrap.min.css" rel="stylesheet"
        type="text/css" />
    <script src="../bower_components/jquery/jquery.min.js" type="text/javascript"></script>
    <script src="../bower_components/bootstrap/dist/js/bootstrap.min.js" type="text/javascript"></script>
    <script src="../bower_components/bootstrap/dist/js/bootstrap.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
     <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5"
        media="screen" />
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>

    <%--============================================================For errror message=========================================================================--%>
      <link href="../App_Themes/navmenu.css" rel="stylesheet" type="text/css" />
    <link href="../App_Themes/Theme1/datePickerCalender.css" rel="stylesheet" type="text/css" />
   <link rel="stylesheet" type="text/css" href="../App_Themes/jquery-ui-1.8.9.custom.css" />
    <link href="../App_Themes/jquery.alerts.css" rel="stylesheet" type="text/css" />
    <link rel="SHORTCUT ICON" href="../signumlogo.ico" />

    <%--============================================================For errror message=========================================================================--%>

    <title></title>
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
<%--=================================================================JavaScript=================================================================================--%>

<script type="text/javascript" language="javascript">
    $(document).ready(function () {

        $('#txtdate').mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
        $('#txtdate')[0].value = fngetDate();
        $('#autocompleteTable').hide();
        GetDayName();

        fngetbatchcode("3");
        $('#ddlbatch').bind('change', function () {
            if ($(this).val() != "0") {
                fngetStandard($('#ddlbatch option:selected').text());
            }
        });
        $('#ddlclass').bind("change", function () {
            if ($(this).val() != "0") {
                fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
            }
        });

        $('#ddlclass').bind('change', function () {
            if ($(this).val() != "0") {

                GetSubject();
            }
        });


//        $('#txtSub').bind('keyup', function (e) {
//            debugger;
//            if ($('#txtSub')[0].value != "") {
//                if ($('#txtSub')[0].value.length >= 1) {
//                    fngetSubCode($('#txtSub'));
//                }
//            }
//        });

//        $("#ddlsem").on("change", function () {
//            if ($("#ddlsem").val() != "0") {
//                $.ajax({
//                    type: "POST",
//                    data: "{BankId: '" + $("#ddlsem").val() + "', BatchCode:'" + $("#txtbatch")[0].value + "'}",
//                    url: "StudentAssignmentUpload.aspx/GetBranchList",
//                    contentType: "application/json;charset=utf-8",
//                    dataType: "json",
//                    success: function (msg) {

//                        $("#txtSub").find("option").empty();
//                        $("#txtSub").find("option").append("<option value='0'>--SELECT--</option>");
//                        var branch = JSON.parse(msg.d);
//                        $.each(branch, function (index, obj) {
//                            $("#txtSub").append("<option value='" + obj.Title + "'>" + obj.Title + "</option>");
//                        });
//                    },
//                    error: function (msg) {
//                        console.log(msg);
//                    }
//                });
//            }
//        });

    });

    function fngetbatchcode(radio) {
        debugger;
        $.ajax({
            type: "POST",
            url: "../MasterPage/Default.aspx/GetBatchcodemaster",
            data: "{}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (parseInt(radio) == "1") {
                    if (msg.d.length > 0 || msg.d[0] != "") {
                        $('#ddlbatch').children('option').remove();
                        $("#ddlbatch").append('<option value="0">Select</option>');
                        for (var i = 0; i < msg.d.length; i++) {
                            $("#ddlbatch").append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
                        }
                    }
                }
                else if (parseInt(radio) == "2") {
                    if (msg.d.length > 0 || msg.d[0] != "") {
                        $('#ddlbatchcode').children('option').remove();
                        $("#ddlbatchcode").append('<option value="0">Select</option>');
                        for (var i = 0; i < msg.d.length; i++) {
                            $("#ddlbatchcode").append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
                        }
                    }
                }
                else if (parseInt(radio) == "3") {
                    if (msg.d.length > 0 || msg.d[0] != "") {
                        $('#ddlbatch').children('option').remove();
                        $("#ddlbatch").append('<option value="0">Select</option>');
                      //  $("#ddlbatch").append('<option value="1">YYY</option>');
                        for (var i = 0; i < msg.d.length; i++) {
                            $("#ddlbatch").append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
                        }
                    }
                }
            },
            error: function (msg) {
                jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                });
                return;
            }
        });
    }

    function fngetStandard(BatchCode) {
        debugger;
        $.ajax({
            type: "POST",
            url: "../MasterPage/Default.aspx/GetStandard",
            data: "{BatchCode:'" + BatchCode + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (msg.d.length > 0 || msg.d[0] != "") {
                    $('#ddlclass').children('option').remove();
                    $("#ddlclass").append('<option value="0">Select</option>');
                    for (var i = 0; i < msg.d.length; i++) {
                        $("#ddlclass").append("<option>" + (msg.d[i].ClassFor).toUpperCase() + "</option>");
                    }
                }
            },
            error: function (msg) {
                jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                });
                return;
            }
        });
    }
    function fngetDivison(batch, standard) {

        $.ajax
            ({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetDivision",
                data: "{batchcode:'" + batch + "',classname:'" + standard + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    if (msg.d.length > 0) {
                        $('#ddldivision').get(0).options.length = 0
                        $('#ddldivision').get(0).options[0] = new Option("Select", "0");
                        $.each(msg.d, function (index, item) {
                            $('#ddldivision').get(0).options[$('#ddldivision').get(0).options.length] = new Option(item.Division, item.strClass);
                        });
                        $('#ddldivision').focus();
                    }
                },
                error: function (msg) {
                    jAlert('Loading Error', 'Error Message', function (r) {
                        $('#ddldivision').focus();
                    });
                    return;
                }
            });
        }


        function GetSubject() {
            debugger;
            $.ajax
		({
		    type: "POST",
		    url: "StudentAssignmentUpload.aspx/GetSubjectType",
		    data: "{strclass:'" + $('#ddlclass option:selected').val() + "'}",
		    contentType: "application/json; charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        debugger;
		        if (msg.d.length > 0) {
		            $('#ddlsubjectCode').get(0).options.length = 0
		            $('#ddlsubjectCode').get(0).options[0] = new Option("Select", "0");
		            $.each(msg.d, function (index, item) {
		                $('#ddlsubjectCode').get(0).options[$('#ddlsubjectCode').get(0).options.length] = new Option(item.Title, item.Code);
		            });
		        }
		        else {

		            return;
		        }
		    },
		    error: function (msg) {
		        jAlert('Loading Error S' + msg.d, 'Error Message', function (r) {
		            $('#ddlsubjectCode').focus();
		        });
		        return;
		    }
		});
        }

    function fngetSubCode(control) {
        // //From ExamTimeTable
        //url: "../Entry/DegreeCollegeMarksEntry.aspx/GetSubjectCodewithbatchidsemester",
        //data: "{batch:'" + $('#hiddenBatchId')[0].value + "',semester:'" + $('#ddlsem option:selected').val() + "'}",

        debugger;
        $.ajax({
            type: "POST",
            url: "StudentAssignmentUpload.aspx/GetSubjectCodewithbatchidsemester",
            data: "{Batch:'" + $('#hiddenBatchId')[0].value + "',Semester:'" + $('#ddlsem option:selected').val() + "',Subject:'" + $(control)[0].value + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                $(control).autocomplete({ source: msg.d,
                    select: function (event, ui) {
                        var loc_array = ui.item.value.split('|');
                        $(control)[0].value = LTrim(RTrim(loc_array[0]));
                        $('#hiddenSubjectCode')[0].value = LTrim(RTrim(loc_array[1]));
                        return false;
                    }
                });
            },
            error: function (msg) {
                jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    control.focus();
                });
                return;
            }
        });
    }


    function fnUploadFile(file) {
        debugger;
        if ($("#ddlclass")[0].value == "") {
            jAlert("Please Enter Batch Name", "Eror Message", function () {
            });
            return false;
        }
        if ($("#ddlsubjectCode")[0].value == "") {
            jAlert("Please Enter Subject Name", "Eror Message", function () {
            });
            return false;
        }

        var fileUpload = $("#" + file.id).get(0);
        var imgpath = fileUpload;

        var files = fileUpload.files;
        var imags = files[0].name;
        var fileextension = imags.split('.');
        debugger;
        if (fileextension[1].toString() != "pdf" && fileextension[1].toString() != "txt" && fileextension[1].toString() != "html" && fileextension[1].toString() != "png" && fileextension[1].toString() != "jpeg" && fileextension[1].toString() != "jpg") {
            jAlert("Only pdf Files are allowed", "Warning Message", function () {
                window.location.reload();
            });
            return false;
        }

        var data = new FormData();
        for (var i = 0; i < files.length; i++) {
            data.append(files[i].name, files[i]);
        }
        $.ajax({
            url: "FileHandlerforpdf.ashx",
            type: "POST",
            data: data,
            contentType: false,
            processData: false,
            success: function (file, response) {
                debugger;
                if (response != "Error") {
                    $('#hiddenNotesPath')[0].value = "../TeacherAssigment/" + imags;
                    $("#hiddenFileName")[0].value = imags;
                    //fnInsertNotes();
                }
            },
            error: function (err) {
                alert(err.statusText)
            }
        });
    }

    function assigndetail() {
        $.ajax({
            type: "POST",
            url: "StudentAssignmentUpload.aspx/InsertNotes",
            data: "{batch:'" + $('#ddlbatch option:selected').text() + "',std:'" + $('#ddlclass option:selected').text() + "',div:'" + $('#ddldivision option:selected').text() + "',sub:'" + $('#ddlsubjectCode option:selected').text() + "',Path:'" + $('#hiddenNotesPath')[0].value + "',FileName:'" + $("#hiddenFileName")[0].value + "', Date:'" + $("#txtdate")[0].value + "', Day:'" + $("#txttodayday")[0].value + "', radio:'" + $('input[name=rd]:checked').val() + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (msg.d == "100") {
                    jAlert("File uploaded successfully ", "Information Message", function () {
                        window.location.reload();
                        return false;
                    });
                }
                else if (msg.d == "-100") {
                    jAlert("File Not Uploaded ", "Error Message", function () {
                        window.location.reload();
                        return false;
                    });
                }

                else if (msg.d == "50") {
                    jAlert("File Updated Successfully ", "Error Message", function () {
                        window.location.reload();
                        return false;
                    });
                }
            },
            error: function (msg) {
                jAlert("Error Occured.Please try again", "Error Message", function () {
                    window.location.reload();
                    return false;
                });
            }
        });
    }

    function GetDayName() {
        debugger;
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            data: "{Date:'" + $("#txtdate")[0].value + "'}",
            url: "StudentAssignmentUpload.aspx/GetDayName",
            success: function (msg) {
                $("#txttodayday")[0].value = msg.d;
            },
            error: function (msg) {
            }
        })
    }

    function rdoclick(ratio) {
        debugger;
        if (ratio.value == "1") {
            window.location.reload();
            $("#inputTbl").show();
            $("#autocompleteTable").hide();
            deleteRow('autocompleteTable');
        }
        else {
            debugger;
            $("#autocompleteTable").show();
            $("#inputTbl").hide();
            existhlydetail("0");
            deleteRow('autocompleteTable');

        }
    }

    function deleteRow(tableID) {
        debugger;
        try {
            var table = document.getElementById(tableID);
            var rowCount = table.rows.length;

            for (var i = 1; i < rowCount; i++) {
                var row = table.rows[i];

                table.deleteRow(i);
                rowCount--;
                i--;
            }
        }
        catch (e) {
            alert(e);
        }
    }

    function existhlydetail() {
        debugger;
        $.ajax({
            type: "POST",
            data: "{ID:'" + 0 + "'}",
            url: "StudentAssignmentUpload.aspx/existholydetail",
            contentType: "application/json; charset=utf-8",
            datatype: "json",
            success: function (msg) {

                if (msg.d.length > 0) {
                    deleteRow("autocompleteTable");
                    $('#autocompleteTable').show();
                    addTableRowDetails('#autocompleteTable', msg);
                }
            },
            error: function () {
                jAlert('Loading Error', 'Error Message', function (r) { $('#txtorgid').focus(); });
            }
        });
    }

    function existhlydetail1(id) {
        debugger;
        $.ajax({
            type: "POST",
            data: "{ID:'" + id + "'}",
            url: "StudentAssignmentUpload.aspx/existholydetail",
            contentType: "application/json; charset=utf-8",
            datatype: "json",
            success: function (msg) {

                if (msg.d.length > 0) {
                    deleteRow("autocompleteTable");
                    $('#autocompleteTable').hide();
                    AssignvalueTextBoxes(msg.d[0]);
                }
            },
            // 
            error: function () {
                jAlert('Loading Error', 'Error Message', function (r) { $('#txtorgid').focus(); });
            }
        });
    }

    function AssignvalueTextBoxes(item) {
        debugger;
        $('#inputTbl').show();

        $("#txtdate")[0].value = item.BatchFor;
        $('#txttodayday')[0].value = item.Access;
        $("#ddlbatch").empty();
        $("#ddlbatch").append("<option value='NA'>" + item.MotherMail + "</option>").attr("selected", "selected");
        $("#ddlclass").empty();
        $("#ddlclass").append("<option value='NA'>" + item.FatherMail + "</option>").attr("selected", "selected");
        $("#ddldivision").empty();
        $("#ddldivision").append("<option value='NA'>" + item.Division + "</option>").attr("selected", "selected");
        $("#ddlsubjectCode").empty();
        $("#ddlsubjectCode").append("<option value='NA'>" + item.ClassGroup + "</option>").attr("selected", "selected");


        $("#ddlbatch").attr("disabled", true);
        $("#ddlclass").attr("disabled", true);
        $("#ddldivision").attr("disabled", true);
        $("#ddlsubjectCode").attr("disabled", true);
    }

    function addTableRowDetails(jQtable, msg) {
        debugger;
        var table = document.getElementById(jQtable.replace('#', ''));
        jQtable = $(jQtable);
        //            var Access = '<%= Session["Access"] %>';
        for (var z = 0; z < msg.d.length; z++) {
            var count = table.rows.length;
            jQtable.each(function () {
                var $table = $(this);
                var n = $('tr:last td', this).length + 1;
                var tds;
                if (((count) % 2) === 0)
                    tds = "<tr class='odd'>";
                else
                    tds = "<tr class='even'>";

                for (var i = 0; i < n; i++) {
                    switch (i) {
                        case 0:
                            tds += "<td style='width:5%;' align='center'>";
                            tds += count;
                            tds += "</td>";
                            break;
                        
                        case 1:
                            tds += "<td style='width:5%;' align='center' >";
                            tds += msg.d[z].BatchFor;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:5%;' align='center' >";
                            tds += msg.d[z].Access;
                            tds += "</td>";
                            break;

                        case 3:
                            tds += "<td style='width:10%;' align='center' >";
                            tds += msg.d[z].MotherMail;
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:5%;' align='center' >";
                            tds += msg.d[z].FatherMail;
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:15%;' align='left' >";
                            tds += msg.d[z].Division;
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='width:5%;' align='left' >";
                            tds += msg.d[z].ClassGroup;
                            tds += "</td>";
                            break;
                        case 7:
                            tds += "<td style='width:5%;' align='left' >";
                            tds += msg.d[z].Name;
                            tds += "</td>";
                            break;
                       
//                        case 8:
//                            debugger;
//                            tds += "<td style='width:5%;' align='center'>";
//                            tds += "<a href='#'  onclick='existhlydetail1(" + msg.d[z].Class + ")' class='btn btn-info btn-xs'><b>EDIT</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
//                            tds += "</td>";
//                            break;

                        case 8:
                            debugger;
                            tds += "<td style='width:5%;' align='center'>";
                            //                      var Access = '<%= Session["Access"] %>';
                            //                    if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                            tds += "<a href='#'  onclick='ConfirmDelete(" + msg.d[z].Class + ")' class='btn btn-info btn-xs'><b>DELETE</b>&emsp;<span class='glyphicon glyphicon-delete'></span></a>"
                            tds += "</td>";
                            break;

                    }
                }
                tds += '</tr>';
                if ($('tbody', this).length > 0)
                    $('tbody', this).append(tds);
                else
                    $(this).append(tds);
            });
        }
        $('#autocompleteTable input:text').each(function (index) {
            var textbox = $(this)[0];
        });
    }

    function ConfirmDelete(control) {
        jConfirm("Are you sure you want to delete?", "Warning", function (r) {
            if (r) {
                fnDelete(control);
            }
        });
    }

    function fnDelete(control) {
        debugger;

        $.ajax({
            type: "POST",
            data: "{ID:" + control + "}",
            url: "StudentAssignmentUpload.aspx/DeleteMssg",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (msg.d == "100") {
                    jAlert("Record deleted Successfully", "Message", function () {
                        window.location.reload();
                        //getexistingnews();
                    });
                }
                else {
                    jAlert("Error Occured.Please try again", "Message", function () {
                        //getexistingnews();
                    });
                }
            },
            error: function (msg) {
                jAlert("Error Occured", "Message", function () {
                });
            }
        });
    }

</script>

<%--=================================================================HTML=================================================================================--%>
<input type="hidden" id="hiddenBatchId" enableviewstate="true" />  
<input type="hidden" id="hiddenSubjectCode" enableviewstate="true" />  
<input type="hidden" id="hiddenNotesPath" enableviewstate="true" />  
<input type="hidden" id="hiddenFileName" enableviewstate="true" />  
<br />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Mobile Apps >>  HomeWork - PDF  </span>
<div class="header" style="background-color:#060613;color:FloralWhite;">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
    <input id="Radio1" class="radioButton" checked="checked" name="rd" value="1"  type="radio" onclick="rdoclick(this);"/><span style=" font-family:Book Antiqua;">Addition</span>
       <input id="Radio2" class="radioButton" name="rd" value="2" type="radio" onclick="rdoclick(this);"/><span style=" font-family:Book Antiqua;">Updation</span>
</div>

<table style="width: 70%;color:Black;font-weight:bold;margin-top:25px;" class="data-table" id="inputTbl" align="center"
border="0">
<tr>

<td style="display:none;">ID</td>
<td style="display:none;"><input type="text"  style="width: 250px;" id="Text1" /></td>
<td>
Date
</td>
<td width="30%">
<input type="text"  style="width: 140px;"
                    id="txtdate" placeholder="DD/MM/YYYY" onblur="GetDayName();" />
</td>
<td>
    Day
</td>
<td>
<input id="txttodayday" class="inputText" type="text" disabled="disabled" />
</td>
</tr>

<tr>
<td>Section</td>
<td> <select id="ddlbatch" style="width: 150px;" name="D1" >
<%-- <option value="0">YYY</option>--%>
 </select></td>
<td>Standard</td>
<td> 
  <select id="ddlclass" style="width: 150px;" >
<%--  <option value="0">All</option>--%>
  </select>
</td>
</tr>
<tr>
<td>Division
</td>
<td><select id="ddldivision" style="width: 150px;">
<%--<option value="0">All</option>--%>
</select></td>
<td>Subject Name</td>
<td>  <select id="ddlsubjectCode" style="width: 135px;" >
                        <option value="0">Select</option>
                    </select></td>

</tr>
<tr>

<td>Select File</td>
<td><input type="file" id='notes' onchange = "fnUploadFile(this);" /></td>
<td colspan='2' style="color:Red;text-align:right;">NOTE:- FileName Should Not Contain Space</td>
</tr>


<tr>
 <td colspan="5" align="center">
     <input class="btn btn-primary" id="Submit1" type="button" value="Submit"onclick="assigndetail();" />
    <input class="btn btn-warning" id="Submit2" value="Clear" type="button" onclick="window.location='StudentAssignmentUpload.aspx'" />
    <input class="btn btn-github" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
 

 </td>
 </tr>

</table>

<table  align="center" class="table table-condensed table-bordered data-table" style="width: 100%;" id="autocompleteTable">
<tr>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
Sr No
</td>

<td style="width:5%;color:Blue; font-weight:bold;" align="center">
Date
</td>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
Day
</td>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
Section
</td>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
class
</td>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
Division
</td>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
Subject Name
</td>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
File Name
</td>
<%--<td style="width:5%;color:Blue; font-weight:bold;" align="center">
Update
</td>--%>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
Delete
</td>
</tr>
</table>

</asp:Content>

