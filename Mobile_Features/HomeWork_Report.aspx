<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="HomeWork_Report.aspx.cs" Inherits="Reports_HomeWork_Report" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<%--<script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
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
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>--%>

    <script type="text/javascript" language="javascript">

        $(document).ready(function () {
            $('#txtdate').mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $('#txtdate')[0].value = fngetDate();
            $('#txtend').mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $('#txtend')[0].value = fngetDate();
            fngetbatchcodes1('2');
            $('#wait').hide();
            $('#ddlclass1').bind("change", function () {
                if ($(this).val() != "0") {
                    // GetSubject();
                    fngetDivison1($('#ddlbatch1 option:selected').text(), $('#ddlclass1 option:selected')[0].text);
                }
            });
            $('#ddlbatch1').bind('change', function () {
                if ($(this).val() != "0") {

                    fngetStandard1($('#ddlbatch1 option:selected').text());

                }
            });
            $('#ddlclass1').bind("change", function () {
                if ($(this).val() != "0") {
                    // GetSubject();
                    fngetDivison1($('#ddlbatch1 option:selected').text(), $('#ddlclass1 option:selected')[0].text);
                }
            });
            $('#ddldivision1').bind("change", function () {
                debugger;
                if ($(this).val() != "0") {
                    // GetSubject();
                    GetTeacherList1($('#ddlbatch1 option:selected').text(), $('#ddlclass1 option:selected')[0].text, $('#ddldivision1 option:selected')[0].text);
                }
            });
            $('#ddlbatch1').bind('change', function () {
                debugger;
                if ($(this).val() != "0") {
                    if ($(this).val() == "PRIMARY" || $(this).val() == "SECONDARY" || $(this).val() == "PRE-PRIMARY") {
                       // $("#Td1").show();
                       // $("#Td2").show();
                    }
                    else {
                        $("#Td1").hide();
                        $("#Td2").hide();

                    }

                    fngetStandard($('#ddlbatch1 option:selected').text());
                    if ($(this).val() == "PRIMARY" || $(this).val() == "SECONDARY") {
                        $("#ddlsem1").empty();
                        $("#ddlsem1").append("<option>YYY</option>");
                        $("#ddlsem1").append("<option value='3'>FIRST UNIT TEST</option>");
                        $("#ddlsem1").append("<option value='1'>FIRST SEMESTER</option>");
                        $("#ddlsem1").append("<option value='4'>SECOND UNIT TEST</option>");
                        $("#ddlsem1").append("<option value='2'>SECOND SEMESTER</option>");

                    }
                    else {
                        $("#ddlsem1").empty();
                        $("#ddlsem1").append("<option value='3'>FIRST UNIT TEST</option>");
                        $("#ddlsem1").append("<option value='1'>SECOND UNIT TEST</option>");
                    }

                }
            });
            $("#txtteacher1").on("change", function () {
                $.ajax({
                    type: "POST",
                    data: "{BankId: '" + $("#ddlbatch1").val() + "', BatchCode:'" + $("#ddlclass1")[0].value + "',semester:'" + $("#ddlsem1")[0].value + "'}",
                    url: "HomeWork_Report.aspx/GetSubjectCodewithbatchidsemester",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        $("#txtSub1").find("option").empty();
                        $("#txtSub1").find("option").append("<option value='0'>YYY</option>");
                        //                    var branch = JSON.parse(msg.d);
                        //                    $.each(branch, function (index, obj) {
                        for (var i = 0; i < msg.d.length; i++) {
                            $("#txtSub1").append("<option value='" + msg.d[i] + "'>" + msg.d[i] + "</option>");
                        }

                    },
                    error: function (msg) {
                        console.log(msg);
                    }
                });
            });
            $("#txtSub1").on("change", function () {
                $.ajax({
                    type: "POST",
                    data: "{BankId: '" + $("#ddlbatch1").val() + "', BatchCode:'" + $("#ddlclass1")[0].value + "',semester:'" + $("#ddlsem1")[0].value + "',Sub:'" + $("#txtSub1")[0].value + "'}",
                    url: "HomeWork_Report.aspx/GetTopicName",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        $("#txttopic1").find("option").empty();
                        $("#txttopic1").find("option").append("<option value='0'>YYY</option>");
                        var branch = JSON.parse(msg.d);
                        $.each(branch, function (index, obj) {
                            $("#txttopic1").append("<option value='" + obj.ModuleName + "'>" + obj.ModuleName + "</option>");
                        });
                    },
                    error: function (msg) {
                        console.log(msg);
                    }
                });
            });

            $("#txttopic1").on("change", function () {
                debugger;
                if ($("#txttopic1").val() != "0") {
                    $.ajax({
                        type: "POST",
                        data: "{BankId: '" + $("#ddlbatch1").val() + "', BatchCode:'" + $("#ddlclass1")[0].value + "',semester:'" + $("#ddlsem1")[0].value + "',Sub:'" + $("#txtSub1")[0].value + "',topic:'" + $("#txttopic1 ")[0].value + "' }",
                        url: "HomeWorkStatus_Entry.aspx/GetBranchList11",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {

                            $("#txtchapter").find("option").empty();
                            $("#txtchapter").find("option").append("<option value='0'>YYY</option>");
                            var branch = JSON.parse(msg.d);
                            $.each(branch, function (index, obj) {
                                $("#txtchapter").append("<option value='" + obj.Chapter_Name + "'>" + obj.Chapter_Name + '|' + obj.Date + '|' + obj.SUBMISSIONDATE + "</option>");
                            });
                        },
                        error: function (msg) {
                            console.log(msg);
                        }
                    });
                }
            });


        });

        function fngetStandard1(BatchCode) {
            debugger;
            $.ajax({
                type: "POST",
                url: "HomeWork_Report.aspx/GetStandard",
                data: "{BatchCode:'" + BatchCode + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0 || msg.d[0] != "") {
                        $('#ddlclass1').children('option').remove();
                        $("#ddlclass1").append('<option value="0">YYY</option>');
                        for (var i = 0; i < msg.d.length; i++) {
                            $("#ddlclass1").append("<option>" + (msg.d[i].ClassFor).toUpperCase() + "</option>");
                        }
                        fngetDivison1($('#ddlbatch1 option:selected').text(), $('#ddlclass1 option:selected')[0].text)
                        //GetTeacherList1();
                    }
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                    });
                    return;
                }
            });
        }

        function GetTeacherList1(BatchCode, standard) {
            $.ajax({
                type: "POST",
                data: "{batch:'" + BatchCode + "',std:'" + standard + "'}",
                url: "HomeWork_Report.aspx/GetTeacherList",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $("#txtteacher1").empty();
                    $("#txtteacher1").append("<option value='0'>YYY</option>");
                    var banks = JSON.parse(msg.d);
                    $.each(banks, function (index, obj) {
                        $("#txtteacher1").append("<option value='" + obj.Teacher_name + "'>" + obj.Teacher_name + "</option>");
                    });
                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        }

        function close1() {
            debugger;
            $('#viky').hide();

        }

        function existhlydetail() {
            $('#wait').hide();
            debugger;
            $.ajax({
                type: "POST",
                url: "HomeWork_Report.aspx/existholydetail",
                data: "{StartDate:'" + $("#txtdate")[0].value + "',EndDate:'" + $("#txtend")[0].value + "',section:'" + $('#ddlbatch1 option:selected').text() + "',class1:'" + $('#ddlclass1 option:selected').text() + "',div:'" + $('#ddldivision1 option:selected').text() + "', teacher: '" + $('#txtteacher1 option:selected').text() + "', semestertext: '" + $('#ddlsem1 option:selected').text() + "', sub: '" + $('#txtSub1 option:selected').text() + "',topic: '" + $('#txttopic1 option:selected').text() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        jAlert("SuccessFully Generate", "Information Message", function () {
                            ShowmodaldialogueBox();
                            return false;
                        });
                        
                        //$('#wait').hide();

                    }
                    else {
                        jAlert("Record not found", "Information Message", function () {
                            // window.location.reload();
                            $('#wait').hide();
                            return false;
                        });
                    }
                },
                error: function () {
                    jAlert("Error Occured.Please try again", "Error Message", function () {
                        // window.location.reload();
                        $('#wait').hide();
                        return false;
                    });
                }
            }); 
        }



        function ShowmodaldialogueBox() {
            debugger;
            $.ajax({
                type: "POST",
                url: "HomeWork_Report.aspx/ViewFile",
                data: JSON.stringify({
                    section: $('#ddlbatch1 option:selected').text(),
                    class1: $('#ddlclass1 option:selected').text(),
                    div: $('#ddldivision1 option:selected').text(),
                    teacher: $('#txtteacher1 option:selected').text(),
                    start: $("#txtdate").val(),
                    end: $("#txtend").val()
                }),
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../reports/ReportViewer.aspx?FileName=HomeWorkReport.html&Form=HTML', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                },
                error: function () {

                }
            });
        }


        function fngetDivison1(batch, standard) {
            debugger;

            $.ajax
            ({
                type: "POST",
                url: "HomeWork_Report.aspx/GetDivision",
                data: "{batchcode:'" + batch + "',classname:'" + standard + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    if (msg.d.length > 0) {
                        $('#ddldivision1').get(0).options.length = 0
                        $('#ddldivision1').get(0).options[0] = new Option("YYY", "0");
                        $.each(msg.d, function (index, item) {
                            $('#ddldivision1').get(0).options[$('#ddldivision1').get(0).options.length] = new Option(item.Division, item.strClass);
                        });


                    }
                },
                error: function (msg) {
                    jAlert('Loading Error', 'Error Message', function (r) {
                        $('#ddldivision1').focus();
                    });
                    return;
                }
            });
        }

        function fngetbatchcodes1(cnt) {
            $.ajax({
                type: "POST",
                url: "HomeWork_Report.aspx/GetBatchcodemastercourse",
                data: "{ID: '" + cnt + "' }",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0 || msg.d[0] != "") {
                        $('#ddlbatch1').children('option').remove();
                        $("#ddlbatch1").append('<option value="0">YYY</option>');
                        for (var i = 0; i < msg.d.length; i++) {
                            $("#ddlbatch1").append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
                        }
                        fngetStandard1(msg.d[0].BatchCode);
                    }


                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                    });
                    return;
                }
            });

        }













    </script>

<input type="hidden" id="hiddenBatchId" enableviewstate="true" />  
<input type="hidden" id="hiddenSubjectCode" enableviewstate="true" />  
<input type="hidden" id="hiddenNotesPath" enableviewstate="true" />  
<input type="hidden" id="hiddenFileName" enableviewstate="true" /> 

<br />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Mobile App >> View Homework-Report  </span>
<div class="header" style=" display:none; background-color:#060613;color:FloralWhite; font-family:Book Antiqua">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
    <input id="Radio1" class="radioButton" checked="checked" name="rd" style="display:none"; value="1"  type="radio" onclick="rdoclick(this);"/><span style=" font-family:Book Antiqua;"></span>
       <input id="Radio2" class="radioButton" name="rd" value="2"  style="display:none"; type="radio" onclick="rdoclick(this);"/><span style=" font-family:Book Antiqua;"></span>
</div>

<table style="width: 70%;color:Black;font-weight:bold;margin-top:25px; font-family:Book Antiqua" class="data-table" id="inputTbl" align="center"
border="0">
<tr>

<td style="display:none;">ID</td>
<td style="display:none;"><input type="text" class="form-control input-sm" style="width: 250px;" id="Text3" /></td>
<td style="width:168" align="right">
 Start Date
</td>
<td width="40%">
<input type="text" class="input-sm form-control inputText" style="width: 140px;"
                    id="txtdate" placeholder="DD/MM/YYYY" onblur="GetDayName();"  />
</td>
<td align="right">
  End  Date
</td>
<td>
<input id="txtend"  class="input-sm form-control inputText" placeholder="DD/MM/YYYY" class="inputText" type="text" />
</td>
</tr>
<tr>
               <td style="height: 5px; display:none; width:218px" align="right" colspan="1" >
                    <label id="Label2">
                        Date&nbsp;&nbsp;
                    </label>
                </td>
                  <td style="width: 215px;display:none; ">
                        <input id="Text1" style="width:200px;" onfocus="DoFocus(this);" onblur="GetDayName();" class="form-control input-sm"  disabled="disabled"/>
                    </td>
                 <td style="height: 5px; display:none;" align="right" colspan="1" >
                    <label id="Label3">
                        Day&nbsp;&nbsp;
                    </label>
                </td>
                   <td colspan=2; style="width: 200px;display:none;" >
                   <input  id="Text2" class="form-control input-sm" type="text" style="width:200px" disabled="disabled"/>
           
                    </td>
                    
                 
                </tr>
                <tr>
               <td style="height: 5px; width:218px" align="right" colspan="1">
                    Section &nbsp;&nbsp;
                </td>
                <td style="width: 403px">
                    <select id="ddlbatch1" class="form-control input-sm" style="width: 200px;">
                        <option value="0">YYY</option>
                   
                    </select>
                </td>
                
               <td style="height: 5px; width:171px" align="right" colspan="1">
                    Standard&nbsp;&nbsp;
                </td>
                <td colspan=2; class="Label" align="left">
                    <select id="ddlclass1" class="form-control input-sm" style="width: 200px;">
                        <option value="0">YYY</option>
                    </select>
                </td>
              
            </tr>
            <tr>
             <td style="height: 5px;" align="right" colspan="1">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" >
                    <select id="ddldivision1" class="form-control input-sm" style="width: 200px;">
                        <option>YYY</option>
                    </select>
                </td>
                <td style="height: 5px; width:332px" align="right" colspan="1">
                    Class Teacher&nbsp;&nbsp;
                </td>
                <td colspan=2; class="Label" align="left" >
                    <select id="txtteacher1" class="form-control input-sm" style="width: 200px;">
                        <option>YYY</option>
                    </select>
                </td>
                </tr>
                <tr>

                 <td id="Td1" align="right" style="display:none" > For Semester </td>
<td id="Td2" style="display:none">
<%--<input id="txtsubjectname" class="form-control input-sm" style="width: 150px;"/>--%>
  <select class="form-control input-sm" id="ddlsem1" style="width: 200px" >
         <option value="0" selected>YYY</option>
          <option value="1">First UNIT TEST</option>
            <option value="2">Second UNIT TEST</option>           
</select>

 </td>
                <td align="right" style="display:none" > Book Name </td>
<td>
<%--<input id="txtsubjectname" class="form-control input-sm" style="width: 150px;"/>--%>
  <select class="form-control input-sm" id="txtSub1" style="width: 200px; display:none" >
                        <option value="0">YYY</option>
                    </select>

 </td>
 <td align="right" style="display:none" >Topic Name </td>
<td >
<%--<input id="txtsubjectname" class="form-control input-sm" style="width: 150px;"/>--%>
  <select class="form-control input-sm" id="txttopic1" style="width: 200px;display:none" >
                        <option value="0">YYY</option>
                    </select>

 </td>

            </tr>
            <tr>
        
            
 <td><TD></TD>
 </td>

            </tr>
           
           <tr>


 <td colspan="5" align="center">
     <input class="btn btn-primary" id="btnupdtion" type="button" value="Submit" onclick="existhlydetail();" />
    <%--<input class="btn btn-denger" id="Button2" value="Clear" type="button" <%--onclick="window.location='TextStudentAssignmentUpload.aspx'"
        onclick="location.reload();" />--%>
  <input class="button" id="btnclear" value="Clear" type="button" onclick="location.reload();" />                                         
      <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location = '../Home/HomPg.aspx'" />
 

 </td>
 </tr>

</table>
     <div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Book Antiqua; color: #000000;
            position: absolute; top: 45%; left: 38%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="420" height="200" alt="Processing" />

        </div>
    </div>

</asp:Content>

