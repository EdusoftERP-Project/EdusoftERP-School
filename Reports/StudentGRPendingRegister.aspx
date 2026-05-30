<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="StudentGRPendingRegister.aspx.cs" Inherits="Reports_StudentGRPendingRegister"
     %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script src="../Javascript/json2.js" type="text/javascript"></script>

    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>

    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>

    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>

    <script type="text/javascript" src="../Javascript/dateInputmask.js"></script>

    <script type="text/javascript">
        $(document).ready(function () {
            $('#wait').hide();
            $('#ddlbatch').val("0");
            $('#autocompleteTable').hide();
            $('#autocompleteTable1').hide();
            fngetbatchcode("4");
            $('#ddlclass').bind("change", function () {
                if ($(this).val() != "0") {
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                }
            });

            $('#ddlbatch').bind('change', function () {
                deleteRow('autocompleteTable');
                if ($(this).val() != "0") {
                    fngetStandard($('#ddlbatch option:selected').text());
                }
            });
           
            $('#ddldivision').get(0).options.length = 0
            $('#ddldivision').get(0).options[0] = new Option("Select", "0");
            $('#txtstudent').bind('keyup', function (e) {
                if ($('#txtstudent')[0].value != "" && $('#txtstudent')[0].value.toLowerCase() != "yyy") {
                    if ($('#ddlbatch option:selected').val() != "0") {
                        if ($('#txtstudent')[0].value.length >= 1) {
                            fngetStudentCode($('#txtstudent'));
                        }
                    }
                }
            });
            $('#txtstudent').bind('keydown', function (e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtstudent')[0].value != "" && $('#txtstudent')[0].value.toLowerCase() != "yyy") {
                        fngetStudentCodeOnEnter($('#txtstudent'));
                    }
                }
            }); 
       
            $('#chkselectall').bind('change', function (e) {

                var cnt = $('input[class="checkbox1"]:checked').length;
                if ($("#chkselectall").is(':checked')) {
                    $('input[class="checkbox1"]').attr("checked", "checked");

                }
                else {
                    $('input[class="checkbox1"]').attr("checked", false);
                }


            });

            $('#txtbatchcode').bind('keyup', function (e) {
                if ($('#txtbatchcode')[0].value != "") {
                    if ($('#txtbatchcode')[0].value.length >= 1) {
                        fngetBatchCodeOnKeyPress($('#txtbatchcode'));
                    }
                }
            });


        });

        function fngetStudentCode(control) {
            $.ajax({
                type: "POST",
                url: "StudentGRPendingRegister.aspx/GetstudentCodeByBatch",
                data: "{surname:'" + $(control)[0].value + "',Batch:''}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $(control).autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $(control)[0].value = LTrim(RTrim(loc_array[0]));
                            $('#txtname')[0].innerHTML = LTrim(RTrim(loc_array[2])) + ' ' + LTrim(RTrim(loc_array[3])) + ' ' + LTrim(RTrim(loc_array[1]));
                            $('#ddlbatch')[0].value = LTrim(RTrim(loc_array[4]));
                
                          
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
        function fngetStudentCodeOnEnter(control) {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetstudentCodeByClassOnEnter",
                data: "{surname:'" + $(control)[0].value + "',Class:''}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != null)
                        if (msg.d != "" && msg.d != null) {
                            if (msg.d.length > 0) {
                                $(control)[0].value = msg.d[0].StudentCode;
                                $('#txtname')[0].innerHTML = msg.d[0].Name + ' ' + msg.d[0].FatherName + ' ' + msg.d[0].SurName;
                                $('#ddlbatch')[0].value = msg.d[0].BatchCode;
                           
                                //                                fnGetClass(msg.d[0].Class);
                                //                                $('#txtdivision')[0].value=msg.d[0].Division;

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
        function ClearForm() {
            $('#txtbatchcode')[0].value = "YYY";
            $('#autocompleteTable').hide();
        }
        function validateDate(FromDate, FieldName) {
            if (FromDate != "") {
                var filter = new RegExp("(0[123456789]|10|11|12|13|14|15|16|17|18|19|20|21|22|23|24|25|26|27|28|29|30|31)([/])(0[123456789]|10|11|12)([/])([1-2][0-9][0-9][0-9])");
                if (filter.test(FromDate)) {
                }
                else {
                    jAlert('Please Enter valid date', 'Enter Valid Date', function(r) {
                        //$(FieldName)[0].value = "";
                        $(FieldName).focus();
                    });
                }
            }
        }

        function fngetBatchCodeOnKeyPress(control) {
            if ($(control)[0].value != "") {
                $.ajax
                ({
                    type: "POST",
                    url: "StudentGRPendingRegister.aspx/GetBatchCodeOnKeyEnter",
                    data: "{BatchCode:'" + $(control)[0].value + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        $(control).autocomplete
                        ({
                            source: msg.d,
                            selectFirst: true,
                            select: function (event, ui) {
                                var loc_array = ui.item.value.split('|');
                                $(control)[0].value = LTrim(RTrim(loc_array[0]));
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
        }
        
        function fngetdata() {
            debugger;
            $('#wait').show();
            deleteRow('autocompleteTable');
            $.ajax({
                type: "POST",
                data: "{batchcode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "',radio:'" + $('input[name=radiobutton]:checked').val() + "'}",
                url: "StudentGRPendingRegister.aspx/Getstudentstatus",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    // $('#autocompleteTable').dataTable().fnClearTable();
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                debugger;
                                var sank = $('input[name=radiobutton]:checked').val();
                                if (sank != 1)
                                {
                                    $('#autocompleteTable1').show();
                                    $('#autocompleteTable').hide();
                                    addTableRow('#autocompleteTable1', msg);
                                }
                                else
                                {
                                    $('#autocompleteTable').show();
                                    $('#autocompleteTable1').hide();
                                    addTableRow('#autocompleteTable', msg);
                                }
                                
                                
                                

                                //enable download button
                                $('#btndownload').prop('disabled', null);
                                $('#btnview').prop('disabled', null);
                                $('#wait').hide();

                            } else {

                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                                deleteRow('autocompleteTable');
                                jAlert('Record not found.', 'Information Message', function(r) {
                                    $('#txtbatchcode').focus();
                                });
                                    $('#wait').hide();
                            }
                        }
                        else {

                            $('#btndownload').attr('disabled', 'disabled');
                            $('#btnview').attr('disabled', 'disabled');
                            deleteRow('autocompleteTable');
                            jAlert('Record not found.', 'Information Message', function(r) {
                                $('#txtbatchcode').focus();
                            });
                            $('#wait').hide();
                        }
                    }
                },
                error: function(msg) {
                    alert(msg.d);
                    deleteRow('autocompleteTable');
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');

                }
              
            });
        }
        //add /del col in table
        function addTableRow(jQtable, msg) {
           // $('#btnaddmobile').css('display', 'inline');
           // $('#btnaddemail').css('display', 'inline');
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            // alert(strcheck);
          //  var array = strcheck.split(",");
            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function() {
                    var $table = $(this);
                    // Number of td's in the last table row         
                    var n = $('tr:last td', this).length + 1;
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";
                        for (var i = 0; i < n; i++) {
                            switch (i) {
                                case 0:
                                    tds += "<td style='width:5%;'align='center'>";
                                    tds += count;
                                    tds += "</td>";
                                    break;
                                case 1:
                                    tds += "<td style='width:5%;'align='left' >";
                                    tds += msg.d[z].strClass + "/" + msg.d[z].Division;
                                    tds += "</td>";
                                    break;
                                case 2:
                                    tds += "<td style='width:5%;'align='center' >";
                                    tds += msg.d[z].RollNumber;
                                    tds += "</td>";
                                    break;

                                case 3:
                                    tds += "<td style='width:5%;'align='left' >";
                                    tds += msg.d[z].StudentCode;
                                    tds += "</td>";
                                    break;

                                case 4:
                                    tds += "<td style='width:20%;'align='left' >";
                                    tds += msg.d[z].Name;
                                    tds += "</td>";
                                    break;

                                case 5:
                                    tds += "<td style='width:5%;'align='left' >";
                                    tds += msg.d[z].GRNumber;
                                    tds += "</td>";
                                    break;
                                    //                            case 1:
                                    //                                tds += "<td style='width:15%;'align='left' >";
                                    //                                tds += msg.d[z].BatchCode
                                    //                                tds += "</td>";
                                    //                                break;
                                    //                        
                                    //                        
                                    //                     
                                    //                           
                                    //                          
                                    //                            case 6:
                                    //                                tds += "<td style='width:5%;'align='center' >";
                                    //                                tds += msg.d[z].ColContactNo;
                                    //                                tds += "</td>";
                                    //                                break;
                                //case 6:
                                //    tds += "<td style='width:5%;'align='left' >";
                                //    tds += "<input type='button' class='btn btn-success glow-on-hover' data-toggle='modal' id='sank' data-target='#location' value='Add' onclick='sank()'/>";
                                //    tds += "</td>";
                                //    break;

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
        }
        //function sank()
        //{
        //    windows.location= "../Entry/frmgrassignment.aspx";
        //}


        function ShowmodaldialogueBox() {
            $('#wait').show();
            $.ajax
            ({
                type: "POST",
                url: "StudentGRPendingRegister.aspx/ViewFile",
                data: "{batchcode:'" + $('#ddlbatch option:selected').val() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "',radio:'" + $('input[name=radiobutton]:checked').val() + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../reports/ReportViewer.aspx?FileName=PENDINGGRUID.html', null, 'status:no;dialogWidth:1024px;dialogHeight:620px;dialogHide:true;help:no;scroll:yes');
                    $('#wait').hide();
                },
                error: function () {
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                    $('#wait').hide();
                }
            });
        }


        function fndownload() {
            $('#wait').show();
            debugger;
            if ($('#ddlbatch option:selected').text() == "YYY" || $('#ddlbatch option:selected').text() == "Select") {
                window.location = 'StudentGRPendingRegister.aspx?Heading=Pending GR and UID Register&Name=Student List For ALL Batches';

                $('#wait').hide();
            }
            else {

                window.location = 'StudentGRPendingRegister.aspx?Heading=Pending GR and UID Register &Name=Student List';
                $('#wait').hide();
            }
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

       
    </script>

    <input type="hidden" id="hiddenbatchid" enableviewstate="true" />
<%--    <div id="breadcrumb">
        <ul class="crumbs">
            <li class="first"><a href="#" style="z-index: 9;"><span></span>REPORT</a></li>
            <li><a href="#" style="z-index: 8;">STUDENT PENDING GR REGISTER</a></li>
            <li><a href="#" style="z-index: 7;">*</a></li>
        </ul>
    </div>--%>
  <%--  <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">  
        <b> Report >> Pending GR & UID Report</b></span>--%>
    <div class="RightColumn">
        <table width="100%" id="table1" class="data-table">
       <%--     <tr>
                <td align="center" class="pageheader" colspan="5" valign="middle" style="height: 10px;">
                </td>
            </tr>--%>
            <tr style="display:none;">
                <td style="height: 1px;" colspan="4">
                </td>
                <td rowspan="2" align="left" style="width: 31%;">
                    <table class="notes" id="tablecheckbox" style="display: none;">
                        <tr>
                            <td class="Label">
                                Roll Number
                            </td>
                            <td>
                                <input type="checkbox" id="chkrn" class="inputCheckbox" checked="checked" value="1"
                                    disabled="disabled" />
                            </td>
                        </tr>
                        <tr>
                            <td class="Label">
                                Name
                            </td>
                            <td>
                                <input type="checkbox" id="chkname" class="inputCheckbox" checked="checked" value="2"
                                    disabled="disabled" />
                            </td>
                        </tr>
                        <tr>
                            <td class="Label">
                                Code
                            </td>
                            <td>
                                <input type="checkbox" id="chkcode" class="inputCheckbox" checked="checked" value="3" />
                            </td>
                        </tr>
                        <tr>
                            <td class="Label">
                                Code
                            </td>
                            <td>
                                <input type="checkbox" id="chkno" class="inputCheckbox" checked="checked" value="4" />
                            </td>
                        </tr>
                        <%--<tr>
                            <td class="Label">
                                GR Number
                            </td>
                            <td align="left">
                                <input type="checkbox" id="chkgrnumber" class="inputCheckbox" checked="checked" value="4" />
                            </td>
                        </tr>--%>
                        <%-- <tr>
                            <td class="Label">
                                Address
                            </td>
                            <td>
                                <input type="checkbox" id="chkaddress" class="inputCheckbox" checked="checked" value="5" />
                            </td>
                        </tr>
                        <tr>
                            <td class="Label">
                                Contact No
                            </td>
                            <td>
                                <input type="checkbox" id="chkcontact" class="inputCheckbox" checked="checked" value="6" />
                            </td>
                        </tr>
                        <tr>
                            <td class="Label">
                                School
                            </td>
                            <td>
                                <input type="checkbox" id="chkschoolname" class="inputCheckbox" checked="checked"
                                    value="7" />
                            </td>
                        </tr>
                        <tr>
                            <td class="Label">
                                Birth Date
                            </td>
                            <td>
                                <input type="checkbox" id="chkbirthdate" class="inputCheckbox" checked="checked"
                                    value="8" />
                            </td>
                        </tr>--%>
                    </table>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width:160px;">
                    Section&nbsp;&nbsp;
                </td>
                <td style="width: 66px">
                    <select id="ddlbatch" style="width: 140px;" name="D1" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
          <td  class="Label" align="right" style="width: 66px">
                    Standard&nbsp;&nbsp;
                </td>
                <td  class="Label" align="left" style="width: 66px">
                    <select id="ddlclass" style="width: 140px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>          
            <tr>
                <td class="Label" align="right" style="width: 35%;">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 66px">
                    <select id="ddldivision" style="width: 140px;" class="form-control input-sm">
                        <option>Select</option>
                    </select>
                </td>
                 <td class="Label" align="right" style="width: 66px">
                   <input type="radio" value="1" id="rbtgr" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
            name="radiobutton" />&nbsp;&nbsp;GR
               
                <td  class="Label" align="left" style="width: 41%">
                 <input type="radio" value="2" id="rbtuid"
                class="inputRadio" onclick="OnRadioClick(this);" name="radiobutton" />&nbsp;&nbsp;UID
                </td>  
                     </td>              
            </tr>           
            <tr>
               
                <td colspan="5" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                   <input class="button" id="btnview" value="Display" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                    <input class="button" id="btndownload" value="Excel" type="button" onclick="fndownload();"
                        disabled="disabled" />
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="data-table" style="width: 85%;">
            <tr>
                <td style="width: 3%;color:#2A11CB ;  font-weight:bold;" align="center">
                    Sr No
                </td>
                    
                  <td style="width: 7%;color:#2A11CB ; font-weight:bold;">
                    Standard/Div
                </td>
                  <td style="width: 10%;color:#2A11CB ; font-weight:bold;" id="1" align="center">
                    Roll No
                </td>
                <td style="width: 10%;color:#2A11CB ; font-weight:bold;" id="2">
                    Student Code
                </td>
                   <td style="width: 20%;color:#2A11CB ; font-weight:bold;" id="4">
                    Student Name
                </td>
                   <td style="width: 10%;color:#2A11CB ; font-weight:bold;" id="5">
                   G.R. Number 
                </td>


            <%--    <td style="width: 10%;color:#2A11CB ;">
                    Section
                </td>
                
              
            
             
                <td style="width: 10%;color:#2A11CB ;" id="3">
                    Contact Number
                </td>--%>
            </tr>
        </table>
        <table id="autocompleteTable1" class="data-table" style="width: 85%;">
            <tr>
                <td style="width: 3%;color:#2A11CB ;  font-weight:bold;" align="center">
                    Sr No
                </td>
                    
                  <td style="width: 7%;color:#2A11CB ; font-weight:bold;">
                    Standard/Div
                </td>
                  <td style="width: 10%;color:#2A11CB ; font-weight:bold;" id="1" align="center">
                    Roll No
                </td>
                <td style="width: 10%;color:#2A11CB ; font-weight:bold;" id="2">
                    Student Code
                </td>
                   <td style="width: 20%;color:#2A11CB ; font-weight:bold;" id="4">
                    Student Name
                </td>
                   <td style="width: 10%;color:#2A11CB ; font-weight:bold;" id="5">
                   Student UID Number 
                </td>
            </tr>
        </table>
        <div id="test">
        </div>
    </div>
    <div style="float: left; margin-top: -5px; margin-left: 30px; width: 100%; z-index: 9;">
        <table style="width: 100%;">
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    <input class="button" style="display: none;" id="btnaddmobile" value="SEND SMS" type="button"
                        onclick="addmobile('autocompleteTable',1);" />
                </td>
                <td>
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
