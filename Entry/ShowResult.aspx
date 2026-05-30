<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="ShowResult.aspx.cs" Inherits="Entry_ShowResult" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<%--=============================================================javascript=================================================================================--%>
<script type="text/javascript">
    $(document).ready(function () {
        $('#txtdate')[0].value = fngetDate();
        $('#wait').hide();
        $("#txtdate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

        $("#txtdate").click(function () {
            return validateDate($("#txtdate")[0].value, "#txtdate");
        });
        $("#txtdate").blur(function () {

            if ($("#txtdate")[0].value != "")
                return validateDate($("#txtdate")[0].value, "#txtdate");
            else
                $("#txtdate").focus();
        });
        fngetbatchcode("3");
        $('#ddlbatch').bind('change', function () {
            if ($(this).val() != "0") {
                fngetStandard($('#ddlbatch option:selected').text());
            }
        });
        $('#ddlclass').bind("change", function () {
            if ($(this).val() != "0") {
                //fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
            }
        });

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

    function fngetStudentCode(control) {
        $.ajax({
            type: "POST",
            url: "../Home/Announcement.aspx/GetStudentCode_Newwithstudencode",
            data: "{isCondition:24,surname:'" + control + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
             
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');

                            $('#ddlbatch').children('option').remove();
                            $("#ddlbatch").append("<option>" + (LTrim(RTrim(loc_array[7]))).toUpperCase() + "</option>");

                            $('#ddlclass').children('option').remove();
                            $("#ddlclass").append("<option>" + (LTrim(RTrim(loc_array[6]))).toUpperCase() + "</option>");

                            $('#ddldivision').children('option').remove();
                            $("#ddldivision").append("<option>" + (LTrim(RTrim(loc_array[8]))).toUpperCase() + "</option>");
                            return false;
                        }
                    });
            },
            error: function (msg) {
                jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                });
                return;
            }
        });
    }

    function fninsert() {
        debugger;
        $('#wait').show();
        $.ajax({
            type: "POST",
            data: "{Section:'" + $('#ddlbatch option:selected')[0].value + "',Standard:'" + $('#ddlclass option:selected')[0].value + "',Semester:'" + $('#ddlsem option:selected')[0].value + "',SHOW:'" + $('#ddlshow option:selected')[0].value + "',date:'" + $('#txtdate')[0].value + "'}",
            url: "ShowResult.aspx/InsertUpdate",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                if (msg != "null" && msg != null) {
                    if (msg.d != "null" && msg.d != null) {
                        if (msg.d.length > 0) {
                            jAlert('Record inserted successfully.', 'Information Message', function (r) {
                                $('#wait').hide();
                            }); 
                        }
                        else {
                            
                            jAlert('RECORD UPDATED.', 'Information Message', function (r) {
                                $('#wait').hide();
                            });
                        }
                    }
                }
            },
            error: function (msg) {
                alert(msg.d);
                $("#wait").hide();
            }
        });
    }

    function OnRadioClick(radio) {
        debugger;
        if (radio.value == 1) {
            $('#table1').show();
            $('#table5').show();
            $('#tblnoticeupdate').hide();
            
            //   $('#btnsubmit')[0].value = "Submit";
        }
        else {
            debugger;
            $('#tblnoticeupdate').show();
            //    $('#btnsubmit')[0].value = "Update";
            $('#table1').hide();
            $('#table5').hide();
            getexistin();
        }
    }


    function getexistin() {
        debugger;
        $.ajax({
            type: "POST",
            url: "ShowResult.aspx/getexistin",
            data: "{}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (msg !== "") {
                    if (msg.d != "" && msg.d != null) {
                        $('#tblnoticeupdate').find("tr:gt(0)").remove();
                        $.each(msg.d, function (index, item) {
                            $('#tblnoticeupdate').append("<tr><td align='center'>" + parseInt(parseInt(index) + 1) + "</td><td align='center'>" + (item.Date).toUpperCase() + "</td><td align='center'>" + (item.Time).toUpperCase() + "</td><td align='center'>" + (item.Subject).toUpperCase() + "</td><td>" + (item.GRNumber).toUpperCase() + "</td><td>" + (item.Name1).toUpperCase() + "</td><td align='center'><button type='button' class='btn btn-primary' style='width:70px' onclick='updateannouncenews('" + item.Subject + "')'>Update</button></td></tr>");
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


    function updateannouncenews(code) {
        debugger;
//        $('#tblnoticeupdate').hide();
//        $('#inputTbl').show();
     //   $('#rbtexisting').attr('checked', 'checked');
        $.ajax({
            type: "POST",
            url: "ShowResult.aspx/fetchdetails",
            data: "{Id:" + code + "}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (msg.d.length > 0) {
                    debugger;

                    //                    $('#ddlbatch')[0].text = msg.d[0].Time;
                    //                    $('#ddlclass')[0].text = msg.d[0].Subject;
                    //                    $('#ddldivision')[0].text = msg.d[0].School;

                    $('#text')[0].value = msg.d[0].GRNumber;


                    $("#ddlbatch").empty();
                    $("#ddlclass").empty();
                    $("#ddldivision").empty();

                    $("#ddlbatch").append("<option value='NA'>" + (msg.d[0].Time) + "</option>").attr("selected", "selected");
                    $("#ddlclass").append("<option value='NA'>" + (msg.d[0].Subject) + "</option>").attr("selected", "selected");
                    $("#ddldivision").append("<option value='NA'>" + (msg.d[0].School) + "</option>").attr("selected", "selected");

                }
            },
            error: function () {
                jAlert('Error Description', 'Information Message');
            }
        });
    }


</script>
<%--=============================================================html=================================================================================--%>
 <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
             Mobile App >> Hide Show Result Assign</span>

                <div class="header"  style="padding-left:0px;color:White;" >
                <center>
  <input type="radio" value="1" id="Radio1"  class="inputRadio" checked="checked" onclick="window.open(../Entry/ShowResult.aspx','_self');" />
  &nbsp;&nbsp;ASSIGN&nbsp;&nbsp;&nbsp;&nbsp;
 
         <input type="radio" value="2"
                id="Radio5" class="inputRadio"  onclick="window.open('../Reports/SHOWREPORT.aspx','_self');" />&nbsp;&nbsp; 
        REPORT &nbsp;&nbsp;&nbsp;&nbsp;</center>
        </div>
<%--
             <div class="header" style="background-color: #060613; color: FloralWhite;">
        <label for="rbtnew">
            <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
                name="Chknewupdate" />&nbsp;&nbsp;Addition&nbsp;&nbsp;</label><label for="rbtexisting"><input
                    type="radio" value="2" id="rbtexisting" class="inputRadio" onclick="OnRadioClick(this);"
                    name="Chknewupdate" />&nbsp;&nbsp;Updation</label>
    </div>
--%>

              <table class="data-table" style=" font-family: Book Antiqua;" id="table1">
              <tr>    <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Date
                <label style="color: Red; font-size: small; vertical-align: middle;">
                    *</label>
            </td>
            <td>
                <input type="text" class="input-sm form-control inputText" style="width: 140px;"
                    id="txtdate" placeholder="DD/MM/YYYY" />
            </td>
            </tr>



            <tr>
               <td class="Label" align="right" style="width: 35%;">
                  <b> Section</b>&nbsp;&nbsp;<br />
                  </td>
                <td style="width: 15%;">
                    <select id="ddlbatch" class="form-control input-sm" style="width: 140px;">
                     <option value="select">Select</option>
                    </select>
                </td>
              <td  align="right" style="width: 15%;"> 
              <b> Standard</b>
                 </td>
                <td  style="width: 35%;">
                    <select id="ddlclass" class="form-control input-sm" style="width: 140px;">
                     <option value="select">Select</option>
                    </select>
                </td>
                </tr>
                  <tr>
               <td class="Label" align="right" style="width: 35%; ">
                  <b> Semester</b>&nbsp;&nbsp;<br />              
                </td>
                <td style="width: 15%; ">
                    <select id="ddlsem" class="form-control input-sm" style="width: 140px;">
              <option>Select</option>
                  <option value="3">I UNIT TEST</option>
                   <option value="1">I TERM</option>
                    <option value="4"> II UNIT TEST</option>
                     <option value="2">II TERM</option>
                  </select>
              
                </td>
                
               <td class="Label" align="right" style="width: 15%; ">
                  <b> Show Marks</b>&nbsp;&nbsp;<br />              
                </td>
                <td style="width: 35%; ">
                    <select id="ddlshow" class="form-control input-sm" style="width: 140px; display:inline;">
              <option>Select</option>
                  <option value="1">YES</option>
                   <option value="0">NO</option>
                   
                  </select>
            <span style=" color:Red;">Yes/No</span>  
                </td>
                </tr>
                </table>
                    <table class="data-table" id="table5">
                    <tr id="trbutton">
                    <td colspan="4" align="center">
                    <input type="button" id="btnSubmit" class="btn btn-primary" value="Submit" onclick="fninsert();"/>
                    <input type="button" id="btnclear" class="btn btn-info" value="Clear" onclick="window.location.reload();"/>
                    <input type="button" id="btnexit" class="btn btn-danger" value="Exit" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>

         <table id="tblnoticeupdate" class="table table-bordered" style="display: none;">
        <tr style=" color:Blue;  font-weight:bold;">
            <td align="center">
                Sr No
            </td>
           
            <td align="center">
                Date
            </td>
            <td align="center">
                Section
            </td>
                 <td align="center">
                Class
            </td>
        
             <td align="center">
                Semester
            </td>
             <td align="center">
               Show Marks
            </td>
      
            <td align="center">
                Update
            </td>
           
        </tr>
    </table>

</asp:Content>

