<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="SSCStudentEntry.aspx.cs" Inherits="Entry_SSCStudentEntry" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <style>
        a
        {
            color: #E8FAFA;
        }
        a:hover
        {
            color: #ABD5DA;
            text-decoration: none;
        }
    </style>
    <script type="text/javascript">

        $(document).ready(function () {
            $('#ddldivision').focus();
            fngetDivison();
            GetSubject();
        });
        function fngetDivison() {

            $.ajax
            ({
                type: "POST",
                url: "SSCStudentEntry.aspx/GetDivision",
                data: "{standard:'" + $('#ddlclass option:selected').text() + "'}",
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
        function fngetdata() {
           
            $('#wait').show();
            $.ajax
            ({
                type: "POST",
                url: "SSCStudentEntry.aspx/Getdata",
                data: "{standard:'" + $('#ddlclass option:selected').text() + "',Division:'" + $('#ddldivision option:selected').text() + "',Isupdate:" + $('input[name=radiobutton]:checked').val() + ",Subject:'" + $('#ddlsubjectCode option:selected').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    if (msg.d.length > 0) {
                        deleteRow('autocompleteTable');
                        $('#autocompleteTable').show();
                        //                        $('#hiddenstudentid')[0].value = msg.d[0].ID;
                        addTableRowDetails('#autocompleteTable', msg);
                        $('#ddlclass').focus();
                        $('#btnsubmit').prop('disabled', true);
                        $('#wait').hide();
                    }
                    else {
                        jAlert('Record not found', 'Information Message', function (r) {
                            $('#ddldivision').focus();
                            $('#wait').hide();
                        });
                        return;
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
            $.ajax
		({
		    type: "POST",
		    url: "SSCStudentEntry.aspx/GetSubjectType",
		    data: "{standard:'" + $('#ddlclass option:selected').text() + "'}",
		    contentType: "application/json; charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        if (msg.d.length > 0) {
		            $('#ddlsubjectCode').get(0).options.length = 0
		            $('#ddlsubjectCode').get(0).options[0] = new Option("Select", "0");
		            $.each(msg.d, function (index, item) {
		                $('#ddlsubjectCode').get(0).options[$('#ddlsubjectCode').get(0).options.length] = new Option(item.Title, item.SubjectCode);
		            });
		            //		            $('#ddldivision').focus();
		        }
		        else {
		            jAlert('Subject Not Added', 'Information Message', function (r) {
		                $('#ddlsubjectCode').focus();
		            });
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
        function addTableRowDetails(jQtable, msg) {
            deleteRow('autocompleteTable');
            var Access = '<%= Session["Access"] %>';
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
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
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:25%;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 3:
//                                tds += "<td style='width:5%;'align='left' >";
//                                tds += msg.d[z].StudentCode;
//                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='center' >";
                                if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m") {
                                    //                                    if (parseFloat(msg.d[z].GRNumber) == "0")
                                    //                                        tds += "<input name='marksentry' id='txt_" + msg.d[z].StudentCode + "_" + msg.d[z].GRNumber + "' type='text'  class='form-control input-sm' style='width:55px;'  maxlength='1' value=''/></td>";
                                    //                                    else
                                    tds += "<input name='marksentry' id='txt_" + msg.d[z].StudentCode + "_" + msg.d[z].GRNumber + "' type='text'  class='form-control input-sm' style='width:55px;'  maxlength='1' value='" + msg.d[z].Remark1 + "'/></td>";
                                }
                                else
                                    tds += "<input name='marksentry' id='txt_" + msg.d[z].StudentCode + "_" + msg.d[z].GRNumber + "' type='text'   class='form-control input-sm' style='width:55px;'  maxlength='1' value='" + msg.d[z].Remark1 + "' disabled='disabled'/></td>";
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
            $('#autocompleteTable input:text').each(function (index) {
                var textbox = $(this)[0];
                keypress(textbox);
                fnkeydown(textbox);
            });
        }
        function keypress(control) {
            $(control).bind('keydown', function (e) {
                var key = e.which;
                if (key != 13) {
                    if
				    (
					    (key == 65) || (key == 80) ||
					    (key == 70)) {
                        return true;
                    }
                    else {
                        return false;
                    }
                }
            });
        }
        function fnkeydown(control) {
            $(control).bind('keydown', function (e) {
                var key = e.which;

                if (key == 13) {
                    var splitValue = control.id.split('_');
                    if (control.value != "") {
                        fninsertmarks(splitValue[1], splitValue[2], control.value, control);
                    }
                }
            });
        }
        function fninsertmarks(StudentCode, GrNumber, Remark, control) {
            if ($('#ddldivision option:selected').val() == "0") {
                jAlert('Please select division', 'Information Message', function (r) {
                    $('#ddlbatch').focus();
                });
                return;
            }
            if ($('#ddlsubjectCode option:selected').val() == "0") {
                jAlert('Please select subject', 'Information Message', function (r) {
                    $('#ddlsubjectCode').focus();
                });
                return;
            }
            var ListDetails = [$('#ddldivision option:selected').text(),
                                StudentCode, //1
                                GrNumber,
                                Remark, //3
                                $('input[name=radiobutton]:checked').val(),
                                $('#ddlclass option:selected').text(), //5
                                $('#ddlsubjectCode option:selected').val()];

            var jsonText = JSON.stringify({ ilist: ListDetails });
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "SSCStudentEntry.aspx/InsertupdateMarkDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "null" && msg.d != null && msg.d != "Error") {
                        if (msg.d == "-2") {
                            $('#' + control.id).focusNextInputField();
                        }
                        if (msg.d == "103") {
                            jAlert('Details Updated.', 'Information Message', function (r) {
                            });
                        }
                        else {
                            switch ($('input[name=radiobutton]:checked').val()) {
                                case "1":
                                    $('#' + control.id).focusNextInputField();
                                    $(control).css("background-color", "#ffffcc");
                                    break;
                                case "2":
                                    $('#' + control.id).focusNextInputField(); //$('#txtcode').focus();  
                                    $(control).css("background-color", "#ffffcc");
                                    break;
                                default:
                                    jAlert('Details not updated.', 'Information Message', function (r) {
                                    });
                                    break;
                            }
                        }
                    }
                    else {
                    }
                },
                error: function (msg) {
                    jAlert('Error Description: ' + msg.d, 'Error Message', function (r) {
                    });
                    return;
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


        $.fn.focusNextInputField = function () {
            return this.each(function () {
                var fields = $(this).parents('form:eq(0),body').find('input');
                var index = fields.index(this);
                if (index > -1 && (index + 1) < fields.length) {
                    if (fields.eq(index + 1)[0].disabled == false)
                        fields.eq(index + 1).focus();
                }
                return false;
            });
        };
        function OnRadioClick(ratio) {
            $('#ddlclass').val("0");
            $('#ddldivision').val("0");
            $('#ddlsubjectCode').val("0");
            deleteRow('autocompleteTable');
            $('#autocompleteTable').hide();
            $('#btnsubmit').prop('disabled', null);
            $('#rbtexisting').prop('checked', null);
            $('#rbtnew').prop('checked', 'checked');
            if (ratio.value == "2") {
                $('#rbtexisting').prop('checked', 'checked');
                $('#rbtnew').prop('checked', null);
            }
            $('#ddldivision').focus();
            fngetDivison();
            GetSubject();
        }
    </script>
    <input type="hidden" id="hiddenstudentid" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        EXAMINATION >>10TH BOARD RESULT MARKS ENTRY </span>
    <div class="header" style="padding-left: 0px;">
     <center>
        <table style="font-size: 16px;">
            <tr>
                <td id="g43">
                    <a href="SSCStudentEntry.aspx">
                        <input type="radio" value="9" checked="checked" id="rbtmonth" class="inputRadio"
                            name="menu" onclick="window.open('SSCStudentEntry.aspx','_self');" />&nbsp;&nbsp;STATUS
                        &nbsp;&nbsp;</a>&nbsp;&nbsp;
                </td>
                <td id="g44">
                    <a href="TopperEntry.aspx">
                        <input type="radio" value="3" id="rbtcomputer" class="inputRadio" name="menu" onclick="window.open('TopperEntry.aspx','_self');" />&nbsp;&nbsp;MARKS
                    </a>
                </td>
            </tr>
        </table>
     </center>
    </div>
    <div class="header" style="background-color: #D6E5F5; color: white;padding-left: 0px;">
    <center><input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
            name="radiobutton" />&nbsp;&nbsp;ADD&nbsp;&nbsp;<input type="radio" value="2"
                id="rbtexisting" class="inputRadio" onclick="OnRadioClick(this);" name="radiobutton" />&nbsp;&nbsp;UPDATE&nbsp;</center>
    </div>
    <div class="form">

      
        
        <table class="data-table" width="100%" id="table1">
        <tr style="display:none;">
                <td class="Label" align="right" style="width: 40%;">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 66px">
                    <select id="ddlclass" style="width: 140px;" disabled="disabled" class="form-control input-sm">
                        <option value="0">TENTH</option>
                    </select>
                </td>
            </tr>
             
             <tr>
                <td class="Label" align="right" style="width: 35%;">
                    Division &nbsp;&nbsp;
                </td>
                <td style="width: 15%;">
                    <select id="ddldivision" style="width: 140px;" class="form-control input-sm">
                        <option>Select</option>
                    </select>
                </td>
                <td class="Label" id="txtbatchfor" align="left" style="width: 15%; display:none;">
                </td>

                <td class="Label" align="right" style="width:09%;">
                    Subject&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 35px;">
                    <select id="ddlsubjectCode" style="width: 140px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
        <tr>
        <tr>
                <%--<td colspan="1" align="right">
                </td>--%>
                <td colspan="5" align="center" style="color:Red;">
                    <strong>&emsp;&emsp;&emsp;&emsp; Note:&emsp;Pass- P,&emsp;Fail- F,&emsp;Absent- A &emsp;&emsp; Press Enter Key After Remark Type.</strong>
                </td>
                </tr>
            </tr>
            <tr>
            <%--<td><span>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</span></td>--%>
                <td colspan="6" align="center">
                 
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                    <%-- <input class="button" id="btnview" value="Display File" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                    <input class="button" id="btndownload" value="DownLoad File" type="button" disabled="disabled"
                        onclick="window.location='Downloadfile.aspx?Heading=Fee Chart Register'" />--%>
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>

            <table id="autocompleteTable" class="data-table" align="center" style="width: 70%; font-family:Book Antiqua; font-weight:bold; color:Blue;">
                <tr>
                    <td align="center" style="font-family:Book Antiqua; font-weight:bold; color:Blue;">
                        <b>Sr No</b>
                    </td>
                    <td align="center" >
                        <b>Roll No </b>
                    </td>
                    <td align="center">
                        <b>Student Name</b>
                    </td>
                    <%--<td align="center">
                        <b>Student Code </b>
                    </td>--%>
                    <%--<td>
                            <b>Subject</b>
                        </td>--%>
                    <td align="center">
                        <b>Remark</b>
                    </td>
                </tr>
            </table>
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
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Book Antiqua; color: #000000;
            position: absolute; top: 45%; left: 38%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="420" height="200" alt="Processing" />

        </div>
    </div>
</asp:Content>
