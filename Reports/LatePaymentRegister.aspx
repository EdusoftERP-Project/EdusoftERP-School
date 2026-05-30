<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="LatePaymentRegister.aspx.cs" 
Inherits="Document_LatePaymentRegister" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script type="text/javascript">
        $(document).ready(function () {
            $('#wait').hide();
            //            onclickMenu(32);
            $("#txtstartdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtenddate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtstartdate")[0].value = fngetDate();
            $("#txtenddate")[0].value = fngetDate();
            $("#txtstartdate").blur(function () {
                if ($("#txtstartdate")[0].value == "") {
                    jAlert('Please Enter start date', 'Enter Start Date', function (r) {
                        $("#txtstartdate").focus();
                    });
                }
                else {
                    return validateDate($("#txtstartdate")[0].value, $("#txtstartdate"));
                }
            });
            $("#txtenddate").blur(function () {
                if ($("#txtenddate")[0].value != "") {
                    if ($("#txtstartdate")[0].value == "") {
                        jAlert('Please Enter start date', 'Enter Start Date', function (r) {
                            $("#txtstartdate").focus();
                        });
                    }
                    else {
                        return validateDate($("#txtenddate")[0].value, $("#txtenddate"));
                    }
                }
            });
            $("#txtstartdate").focus();
            var array;
            array = new Array("A", "B", "C", "D");
            ClearForm();
            $('#ddlclass').bind("change", function () {
                if ($(this).val() != "0") {
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                }
            });
            $('#ddlbatch').val("0");
            fngetbatchcode("4");
            $('#ddlbatch').bind('change', function () {
                deleteRow('autocompleteTable');
                if ($(this).val() != "0") {
                    fngetStandard($('#ddlbatch option:selected').text());
                }
            });
            autocomplete($('#txtdivision'), array);
            $('#ddldivision').get(0).options.length = 0
            $('#ddldivision').get(0).options[0] = new Option("Select", "0");
            $('#txtstudent').bind('keyup', function (e) {
                if ($('#txtstudent')[0].value != "") {
                    if ($('#txtstudent')[0].value.length >= 1) {
                        fngetStudentCode($('#txtstudent'));
                    }
                }
            });
        });
        function validateDate(FromDate, FieldName) {
            if (FromDate != "") {
                var filter = new RegExp("(0[123456789]|10|11|12|13|14|15|16|17|18|19|20|21|22|23|24|25|26|27|28|29|30|31)([/])(0[123456789]|10|11|12)([/])([1-2][0-9][0-9][0-9])");
                if (filter.test(FromDate)) {
                }
                else {
                    jAlert('Please Enter valid date', 'Enter Valid Date', function (r) {
                        $(FieldName).focus();
                    });
                }
            }
        }
        function fngetStudentCode(control) {
            debugger;
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetStudentCode_Newwithstudencode",
                data: "{isCondition:10,surname:'" + $(control)[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $(control).autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $('#tdstudent')[0].innerHTML = LTrim(RTrim(loc_array[0])) + ' ' + LTrim(RTrim(loc_array[1]));
                            $(control)[0].value = LTrim(RTrim(loc_array[5]));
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
        function ClearForm() {
            $('#txtstartdate')[0].value = fngetDate();
            $('#txtenddate')[0].value = fngetDate();
            $('#txtstudent')[0].value = "YYY";
            $('#tdstudent')[0].innerHTML = "";
            $('#ddlbatch').val("0");
            $('#btnaddmobile').hide();
            $('#btnaddemail').hide();
            deleteRow('autocompleteTable');
            $('#btndownload').attr('disabled', 'disabled');
            $('#btnview').attr('disabled', 'disabled');
            $('#ddlclass').get(0).options.length = 0
            $('#ddlclass').get(0).options[0] = new Option("Select", "0");
            $('#ddldivision').get(0).options.length = 0
            $('#ddldivision').get(0).options[0] = new Option("Select", "0");
            $('#txtstartdate').focus();
        }
        function ShowmodaldialogueBox() {
            $('#wait').show();
            debugger;
            $.ajax({
                type: "POST",
                url: "LatePaymentRegister.aspx/ViewFile",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../reports/ReportViewer.aspx?FileName=LateFeeReport.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    $('#wait').hide();
                },
                error: function () {
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                    $('#wait').hide();
                }
            });
        }
        
        function fngetdata() {
            $('#wait').show();
            debugger;
            deleteRow('autocompleteTable');
            $.ajax
            ({
                type: "POST",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',student:'" + $('#txtstudent')[0].value + "',batchcode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "'}",
                url: "LatePaymentRegister.aspx/GetFeeReceipt",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                deleteRow('autocompleteTable');
                                addTableRow('#autocompleteTable', msg);
                                $('#btndownload').attr('disabled', null);
                                $('#btnview').attr('disabled', null);
                                $('#btnbtndownload').attr('disabled', null);
                                
                                //                                $('#btnview').attr('disabled', null);
                                $('#wait').hide();
                            }
                            else {
                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                                $('#wait').hide();
                                jAlert('Record is not there..', 'Information Message', function (r) {
                                    $('#wait').hide();
                                    $('#txtstartdate').focus();
                                  
                                });
                            }
                        }
                    }
                },
                error: function (msg) {
                    alert(msg.d);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                    $('#wait').hide();
                }
            });
        }



        

        function addTableRow(jQtable, msg) {
            debugger;
            //            $('#btnaddmobile').css('display', 'inline');
            //            $('#btnaddemail').css('display', 'inline');
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    var $table = $(this);
                    var n = $('tr:last td', this).length + 1;
                    var tds;
                    if (msg.d[z].BranchName == "True") {
                        if (((count) % 2) === 0)
                            tds = "<tr class='odd'  style='color:red;'>";
                        else
                            tds = "<tr class='even'  style='color:red;'>";
                    }
                    else {
                        if (((count) % 2) === 0)
                            tds = "<tr class='odd'>";
                        else
                            tds = "<tr class='even'>";
                    }

                    for (var i = 0; i < n; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;

                            case 3:
                                if (msg.d[z].BranchName == "True") {
                                    tds += "<td style='width:20%;'align='left' >";
                                    if (z == 0) {
                                        tds += msg.d[z].Name + " (AC)";
                                    }
                                    else if (msg.d[z].Name != msg.d[z - 1].Name) {
                                        tds += msg.d[z].Name + " (AC)";
                                    }
                                    else
                                        tds += "-";
                                    tds += "</td>";
                                }
                                else {
                                    tds += "<td style='width:20%;'align='left' >";
                                    if (z == 0) {
                                        tds += msg.d[z].Name
                                    }
                                    else if (msg.d[z].Name != msg.d[z - 1].Name) {
                                        tds += msg.d[z].Name
                                    }
                                    else
                                        tds += "-";
                                    tds += "</td>";
                                }
                                break;

                            case 4:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].strClass1;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;'align='center' >";
                                if (z == 0) {
                                    tds += msg.d[z].RollNumber;
                                }
                                else if (msg.d[z].Name != msg.d[z - 1].Name) {
                                    tds += msg.d[z].RollNumber
                                }
                                else
                                    tds += "-";
                                tds += "</td>";
                                break;


                            case 6:
                                tds += "<td style='width:5%;' align='right' >";
                                tds += parseFloat(msg.d[z].LateFee) + ".00";
                                tds += "</td>";
                                break;


                        }
                    }
                    tds += '</tr>';
                    if ($('tbody', this).length > 0) {
                        $('tbody', this).append(tds);
                    }
                    else {
                        $(this).append(tds);
                    }
                });
            }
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
                            tds += "<td colspan='6' align='right'><b>TOTAL</b>";
                            tds += "</td>";
                            break;

                        case 1:
                            tds += "<td style='width:5%;'align='right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandTotalFee) + ".00</b>";
                            tds += "</td>";
                            break;
                       
                    }
                }
                tds += '</tr>';
                if ($('tbody', this).length > 0) {
                    $('tbody', this).append(tds);
                }
                else {
                    $(this).append(tds);
                }
            });
        }
        function deleteRow(tableID) {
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


        function fngetexcel() {
            debugger;

            window.location = 'LatePaymentRegister.aspx?Heading=LatePaymentRegister&Name=Late Payment Register';

        }  


    </script>
    <input type="hidden" id="hiddenbatchid" enableviewstate="true" />
  <%--  <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
         Reports >>Late Fee Report </span>--%>
   <%-- <div class="header" style="padding-left: 38%; background-color: #060613">
    <tr>
                <td align="center" class="pageheader" colspan="6" valign="middle">
                    <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
                        name="Chknewupdate" />&nbsp;&nbsp;SCHOOL&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<input type="radio" value="2" id="rbtexisting"
                            class="inputRadio" onclick="OnRadioClick(this);" name="Chknewupdate" />&nbsp;&nbsp;COLLAGE
                </td>
            </tr>
    </div>--%>

    <div class="form">
        <table class="data-table" width="100%" id="table1">
         
            <%--<tr>
                <td class="Label" align="right">
                    Start Date&nbsp;&nbsp;
                </td>
                <td style="width: 10%;">
                    <input id="txtstartdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" style="display:none;" />
                </td>
                <td class="Label" align="right" style="width: 20%;display:none;">
                    End Date&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtenddate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" style="display:none;"/>
                </td>
            </tr>--%>
            <%--<tr>
                <td class="Label" align="right" style="width: 359px">
                    Section&nbsp;&nbsp;
                </td>
                <td style="width: 66px">
                    <select id="ddlbatch" style="width: 140px;" name="D1" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td align="left" colspan="2">
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 359px">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 66px">
                    <select id="ddlclass" style="width: 140px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 359px">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 66px">
                    <select id="ddldivision" style="width: 140px;" class="form-control input-sm">
                        <option>Select</option>
                    </select>
                </td>
            </tr>--%>
            <tr style="display:none">
                <td class="Label" align="right" style="width: 30%;">
                    Start Date&nbsp;&nbsp;
                </td>
                <td style="width: 10%;">
                    <input id="txtstartdate" onfocus="DoFocus(this);" style="width: 140px;" onblur="DoBlur(this);"
                        class="form-control input-sm" />
                </td>
                <td class="Label" align="right" style="width: 20%;">
                    End Date&nbsp;&nbsp;
                </td>
                <td align="left">
                    <input id="txtenddate" onfocus="DoFocus(this);" style="width: 140px;" onblur="DoBlur(this);"
                        class="form-control input-sm" />
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 30%;">
                    Section
                </td>
                <td style="width: 10%;">
                    <select id="ddlbatch" style="width: 140px;" name="D1" class="form-control input-sm">
                     <%--   <option value="0">Select</option>--%>
                    </select>
                </td>
                <td class="Label" align="right" style="width: 20%;">
                    Standard
                </td>
                <td align="left">
                    <select id="ddlclass" style="width: 140px;" class="form-control input-sm">
                      <%--  <option value="0">Select</option>--%>
                    </select>
                </td>
            </tr>
            <tr>
                <td align="right" class="Label" style="width: 30%;">
                    Division
                </td>
                <td>
                    <select id="ddldivision" style="width: 140px;" class="form-control input-sm">
                     <%--   <option value="0">Select</option>--%>
                    </select>
                </td><td class="Label" align="right" style="width: 20%;">
                    For Student
                </td>
                <td align="left">
                    <input id="txtstudent" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        value="YYY" style="width: 140px" />
                </td>
            </tr>
            <tr>
                <td align="right" class="Label" style="width: 30%;">
                   
                </td>
                <td>
                    
                </td><td class="Label" id="tdstudent" align="right" style="width: 20%;">
                    
                </td>
                <td align="left">
                   
                </td>
            </tr>
            <tr>
               
                <td colspan="4" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                      <input class="button" id="btnview" value="Display" style=" background:green;" type="button" disabled="disabled"  onclick="ShowmodaldialogueBox();" />

                        <input class="button" id="btnbtndownload" value="Excel" type="button" disabled="disabled" onclick="fngetexcel();" />
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="ClearForm();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                  
                    

                </td>
            </tr>
            <tr>
                <table id="autocompleteTable" class="data-table" align="center" style="width: 90%;">
                    <tr>
                        <td align="center" style="color:#2A11CB ;width:5%;">
                            <b>Sr No</b>
                        </td>
                        <td align="center" style="color:#2A11CB ;">
                            <b>Date</b>
                        </td>
                              <td align="center" style="color:#2A11CB ;">
                            <b>Student Code</b>
                        </td>
                        <td align="left" style="color:#2A11CB ;">
                            <b>Student Name</b>
                        </td>
                        
                  <td align="center" style="color:#2A11CB ;">
                            <b>Standard/Div</b>
                        </td>
                        <%--<td>
                                Code
                            </td>--%>
                        <td align="center" style="color:#2A11CB ;">
                            <b>Roll No</b>
                        </td>
                        <%--<td>
                                Contact
                            </td>--%>
                  
                       <td align="right" style="color:#2A11CB ;">
                       <b>Late Fees Paid</b>
                       </td> 
                    </tr>
                </table>
            </tr>
        </table>
    </div>
    <div style="float: left; margin-top: -5px; margin-left: 30px; width: 100%; z-index: 9;">
        <table style="width: 100%;">
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    <input class="button" style="display: none;" id="btnaddmobile" value="SEND SMS" type="button"
                        onclick="addmobile('autocompleteTable',1);" />
                </td>
                <td>
                    &nbsp;&nbsp;
                    <input class="button" style="display: none;" id="btnaddemail" value="SEND E-MAIL"
                        type="button" onclick="addemail('autocompleteTable',1);" />
                </td>
            </tr>
        </table>
    </div>
    <div align="center" id="wait" style="display: none;"> 
           <div id="ChaleKy" style="width: 100vw;height: 100vh;position: fixed;top: 0px;left: 0px;z-index: 1000;display: flex;justify-content: center;align-items: center;background-color: rgba(0, 0, 0, 0.5);">
        <img src="../img/loader.gif" style="width: 80px; height: 80px;"></div>  
        </div>
</asp:Content>

