<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="StudentTransferMaster.aspx.cs" Inherits="Master_StudentTransferMaster" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            $("#txtdate")[0].innerHTML = fngetDate();
            fngetbatchcode($('input[name=radiobutton]:checked').val());
            var Controlarr = new Array("#btnsubmit", "#rbtexisting", "", "", "");
            fnAccessApply(Controlarr);
            $('#btncheck').hide();
            $('#tdclass').hide();
            $('#minus').hide();
            $('#ddlbatch').bind('change', function () {
                deleteRow('autocompleteTable');
                if ($(this).val() != "0") {
                    fngetStandard($('#ddlbatch option:selected').text());
                }
            });
            addTableRow('#autocompleteTable', 0);
            $('#ddlbatch').focus();
            $('input[name=radiobutton]:checked').val()
            if ($('input[name=radiobutton]:checked').val() == "2") {
                $('#btnsubmit').hide();
            }
            $('#chkselectall').bind('change', function (e) {
                var cnt = $('input[class="checkbox1"]:checked').length;
                if ($("#chkselectall").is(':checked')) {
                    $('input[class="checkbox1"]').attr("checked", "checked");
                }
                else {
                    $('input[class="checkbox1"]').attr("checked", false);
                }
            });
           
        });
        var roman = "";
        function fngetBatchCodeOnKeyPress(control) {
            if (control != "") {
                $.ajax
			({
			    type: "POST",
			    url: "StudentTransferMaster.aspx/GetBatchCodeOnKeyEnter",
			    data: "{BatchCode:'" + control + "'}",
			    contentType: "application/json; charset=utf-8",
			    dataType: "json",
			    success: function (msg) {
			        $('#txtbatchno').autocomplete
					({
					    source: msg.d,
					    selectFirst: true,
					    select: function (event, ui) {
					        var loc_array = ui.item.value.split('|');
					        $('#txtbatchno')[0].value = LTrim(RTrim(loc_array[1]));
					        $('#btnsubmit').prop('disabled', null);
					        fnAuthenticationadm();
					        $('#btncheck').attr('disabled', null);
					        $('#minus').attr('disabled', null);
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
        function fnAuthenticationadm() {
            var username = '<%= Session["UserName"] %>'
            var Access = '<%= Session["Access"] %>';
            if ((Access.toLowerCase() == "f" || Access.toLowerCase() == "m") && username.toLowerCase() == "admin") {
                fnGetExistingDetails();
            }
            else {
                jAlert('You Dont Have Permission To Transfer', 'Information Message', function (r) {
                    $('#btnDelete').prop('disabled', 'disabled');
                });
            }
        }
        var a = "", array = "", STcode = "", STcode1 = "", phn = "";

        function fnInsertStudentDetail(isCheck) {
            var table = document.getElementById('autocompleteTable');
            var count = table.rows.length
            for (var i = 1; i < count; i++) {
                var row = table.rows[i];
                if (isCheck == 1) {
                    var chkbox = row.cells[0].childNodes[0];
                    if (null != chkbox && true == chkbox.checked) {
                        var array = chkbox.id.split("_");
                        var phnid = "#hiddenphn_" + array[1];
                        var phoneno = $(phnid)[0].value;
                        if (phn == "")
                            phn = phoneno;
                        else {
                            if (phoneno != "0")
                                phn = phn + "," + phoneno;
                        }

                    }
                }

            }
            array = ["NR", "JR", "SR", "I", "II", "III", "IV", "V", "VI", "VII", "VIII", "IX", "X"];

            var key = [];
            key["NR"] = "0";
            key["JR"] = "1"; key["SR"] = "2";
            key["I"] = "3"; key["II"] = "4";
            key["III"] = "5"; key["IV"] = "6";
            key["V"] = "7"; key["VI"] = "8";
            key["VII"] = "9"; key["VIII"] = "10";
            key["IX"] = "11"; key["X"] = "12";
            STcode1 = $('#HiddenCheckedCheckbox')[0].value;
            if (count == 1) {
                alert('Please Add Student Details.');
                return;
            }
            if ($('#ddlbatch option:selected').val() == "0") {
                jAlert('Please select Section.', 'Error Message', function (r) {
                });
                return;
            }

            var result;
            var words = phn.split(',');
            var rows = $('#autocompleteTable tr:gt(0)');
            rows.each(function (index) {
                var STName = "", Batch = "", Class = "", GRNo = "", RollNo = "";

                $(this).children("td").each(function () {
                    if (this.childNodes.length > 0) {
                        if (this.childNodes[0].type == "text") {
                            if (this.childNodes[0].name == "code") {
                                STcode = this.childNodes[0].value;
                                if (STcode == "") {
                                    jAlert('Please Enter code', 'Information Message', function (r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;
                                }
                            }
                            else if (this.childNodes[0].name == "Name") {
                                STName = this.childNodes[0].value;
                                if (STName == "") {
                                    jAlert('Please Enter Name', 'Information Message', function (r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;
                                }
                            }
                            else if (this.childNodes[0].name == "BatchCode") {
                                Batch = this.childNodes[0].value;
                                if (Batch == "") {
                                    jAlert('Please Enter Section', 'Information Message', function (r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;
                                }
                            }
                            else if (this.childNodes[0].name == "Class") {
                                Class = this.childNodes[0].value;
                                if (Class == "") {
                                    jAlert('Please Enter Class', 'Information Message', function (r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;
                                }
                            }
                            else if (this.childNodes[0].name == "GRNumber") {
                                GRNo = this.childNodes[0].value;
                                if (GRNo == "") {
                                    jAlert('Please Enter GR No', 'Information Message', function (r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;
                                }
                            }

                            else if (this.childNodes[0].name == "RollNumber") {
                                RollNo = this.childNodes[0].value;
                                if (RollNo == "") {
                                    jAlert('Please Enter Roll Number', 'Information Message', function (r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;
                                }
                            }
                            array = ["PG", "NR", "JR", "SR", "I", "II", "III", "IV", "V", "VI", "VII", "VIII", "IX", "X"];

                            var key = [];
                            key["PG"] = "0"; key["NR"] = "1";
                            key["JR"] = "2"; key["SR"] = "3";
                            key["I"] = "4"; key["II"] = "5";
                            key["III"] = "6"; key["IV"] = "7";
                            key["V"] = "8"; key["VI"] = "9";
                            key["VII"] = "10"; key["VIII"] = "11";
                            key["IX"] = "12"; key["X"] = "13";

                            if (STcode != "" && STName != "" && Batch != "" && Class != "" && GRNo != "" && RollNo != "") {
                                var rom = key[Class];
                                a = parseInt(rom) + 1;
                                var insertrom = array[a];
                                $('#btnsubmit').prop('disabled', 'disabled');
                                $('#btncheck').attr('disabled', 'disabled');
                                $('#minus').attr('disabled', 'disabled');
                                for (var i = 0; i < words.length; i++) {
                                    if (STcode == words[i]) {
                                        var ListDetails = [STcode, STName, Batch, insertrom, GRNo, RollNo, $('#txtdate')[0].innerHTML];
                                        var jsonText = JSON.stringify({ ilist: ListDetails });
                                        $.ajax
									({
									    type: "POST",
									    data: jsonText,
									    url: "StudentTransferMaster.aspx/InsertupdateDetails",
									    contentType: "application/json; charset=utf-8",
									    dataType: "json",
									    async: false,
									    success: function (msg) {
									        result = msg.d;
									    },
									    error: function (msg) {
									        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
									        });
									        return;
									    }
									});
                                    }
                                }
                            }
                        }
                    }
                });
            });
            //message
            if (result != "") {
                if (result != "Error") {
                    if (result != "null" && result != null) {
                        if (result == "-2") {
                            jAlert('Student Details already exists.', 'Information Message', function (r) {
                                $('#btnsubmit').prop('disabled', null);
                                $('#txtcode').focus();
                            });
                        }
                        else {
                            switch (result) {
                                case "100":
                                    jAlert('Student Details inserted.', 'Information Message', function (r) {
                                    });
                                    break;
                                case "50":
                                    jAlert('Student Details updated.', 'Information Message', function (r) {
                                    });
                                    break;
                                default:
                                    jAlert('Student Details  not updated.', 'Information Message', function (r) {
                                    });
                                    break;
                            }
                        }
                    }
                    else {
                        jAlert('Error occured while inserting Student Details', 'Error Message', function (r) {
                        });
                        return;
                    }
                }
                else {
                    jAlert('Error occured while inserting Student Details', 'Error Message', function (r) {
                    });
                    return;
                }
            }
            else {
                jAlert('Operation not executed, contact to administrator..', 'Error Message', function (r) {
                });
                return;
            }
        }
        function addTableRow(jQtable, count) {
            deleteRow('autocompleteTable', 0);
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            count = table.rows.length;
            jQtable.each(function () {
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
                            tds += "<input type='checkbox'  class='checkbox1' name=checkbox" + count + " id='chk_" + count + "' value='' /> ";
                            // tds += createcheckBox(count, "_" + count);
                            tds += "</td>";

                            tds += "<td style='width:5%;'align='center'>";
                            tds += count;
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:10%;'align='center'>";
                            tds += createTextboxwithvalue(count, "code", "30px", '');
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:30%;'align='left' >";
                            tds += createTextboxwithvalue(count, "Name", "300px", '');
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:20%;'align='center' >";
                            tds += createTextboxwithvalue(count, "BatchCode", "90px", 2);
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:10%;'align='left' >";
                            tds += createTextboxwithvalue(count, "Class", "60px", 2);
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:5%;'align='left' >";
                            tds += createTextboxwithvalue(count, "GRNumber", "60px", 2);
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='width:20%;'align='left' >";
                            tds += createTextboxwithvalue(count, "RollNumber", "60px", 2);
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
            $('#autocompleteTable tr:last input:text').each(function (index) {
                var textbox = $(this)[0];
                keypress(textbox);
            });
        }
        function tallyValues() {
            //		var values = $('input:checked').map(function() 
            //		            {
            //                        return this.value;
            //                    }).get();
            //        $('#HiddenCheckedCheckbox')[0].value=values;

        }
        function addTableRowwithvalue(jQtable, msg) {
            deleteRow('autocompleteTable', 0);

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
                                tds += "<input type='checkbox'  class='checkbox1' name=checkbox" + count + " id='chk_" + count + "' value='' /> ";
                                tds += "</td>";
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:10%;'align='center' disabled='disabled' >";
                                tds += "<input type='text' onFocus='DoFocus(this);' onBlur='DoBlur(this);' name='code' id=txtcode_" + count + " style='width:30px;text-transform:uppercase;'   value='" + msg.d[z].StudentCode + "' readonly/>";
                                tds += "<input type='hidden' id='hiddenphn_" + count + "' value='" + msg.d[z].StudentCode + "' enableviewstate='true' />"
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td readonly='readonly' style='width:30%;'align='left'>";
                                tds += "<input type='text' onFocus='DoFocus(this);' onBlur='DoBlur(this);' name='Name' id=txtName_" + count + " style='width:300px;text-transform:uppercase;'   value='" + msg.d[z].Name + "' readonly/>";
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td readonly='readonly' style='width:20%;'align='center' >";
                                tds += "<input type='text' onFocus='DoFocus(this);' onBlur='DoBlur(this);' name='BatchCode' id=txtBatchCode_" + count + " style='width:90px;text-transform:uppercase;'   value='" + msg.d[z].BatchCode + "' readonly/>";
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td readonly='readonly' style='width:10%;'align='left' >";
                                tds += "<input type='text' onFocus='DoFocus(this);' onBlur='DoBlur(this);' name='Class' id=txtClass_" + count + " style='width:60px;text-transform:uppercase;'   value='" + msg.d[z].strClass + "' readonly/>";
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td readonly='readonly' style='width:5%;'align='left'>";
                                tds += "<input type='text' onFocus='DoFocus(this);' onBlur='DoBlur(this);' name='GRNumber' id=txtGRNumber_" + count + " style='width:60px;text-transform:uppercase;'   value='" + msg.d[z].GRNumber + "' readonly/>";
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td readonly='readonly' style='width:20%;'align='left'  >";
                                tds += "<input type='text' onFocus='DoFocus(this);' onBlur='DoBlur(this);' name='RollNumber' id=txtRollNumber_" + count + " style='width:60px;text-transform:uppercase;'   value='" + msg.d[z].RollNumber + "' readonly/>";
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
            $('#autocompleteTable input:text').each(function (index) {
                var textbox = $(this)[0];
                keypress(textbox);
            });
        }
        function keypress(control) {
            $(control).bind('keydown', function (e) {
                var key = e.which;
                if (control.id.indexOf('txtNumeric') != -1) {
                    if (key != 13) {
                        if (
						(key >= 48 && key <= 57) || (key >= 96 && key <= 105) ||
						(key == 8) || (key == 9) || (key == 12) || (key == 27) ||
						(key == 37) || (key == 39) || (key == 46) || (key == 65) || (key == 78)) {
                            return true;
                        }
                        else {
                            return false;
                        }
                    }
                    else if (key == 13) {
                        if (control.value != "") {
                            $('#' + control.id).focusNextInputField();
                        }
                    }
                }
                else {
                    if (key == 13) {
                        if (control.value != "") {
                            $('#' + control.id).focusNextInputField();
                        }
                    }
                }
            });
        }
        $.fn.focusNextInputField = function () {
            return this.each(function () {
                var fields = $(this).parents('form:eq(0),body').find('input');
                var index = fields.index(this);
                if (index > -1 && (index + 1) < fields.length) {
                    if (fields.eq(index + 1)[0].disabled == false)
                        fields.eq(index + 1).focus();
                    else if (fields.eq(index + 2)[0].disabled == false)
                        fields.eq(index + 2).focus();
                }
                return false;
            });
        };
        function deleteRow(tableID, isCheck) {
            try {
                var table = document.getElementById(tableID);
                var rowCount = table.rows.length;
                for (var i = 1; i < rowCount; i++) {
                    var row = table.rows[i];
                    if (isCheck == 1) {
                        var chkbox = row.cells[0].childNodes[0];
                        if (null != chkbox && true == chkbox.checked) {
                            table.deleteRow(i);
                            rowCount--;
                            i--;
                        }
                    }
                    else {
                        table.deleteRow(i);
                        rowCount--;
                        i--;
                    }
                }
            }
            catch (e) {
                alert(e);
            }
        }
        function CheckAll() {
            $('#btncheck').click(function () {
                $("input:checkbox").attr('checked', true);
            });

            $('#btncheck').dblclick(function () {
                $("input:checkbox").attr('checked', false);
            });

        }
        function fnGetExistingDetails() {
            $('#autocompleteTable').show();
            $.ajax({
                type: "POST",
                url: "StudentTransferMaster.aspx/GetExistingStudentDetails",
                data: "{BatchCode:'" + $('#ddlbatch option:selected').val() + "',ratio: '" + $('input[name=radiobutton]:checked').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "") {
                        if (msg != "null" && msg != null) {
                            if (msg.d != "null" && msg.d != null) {
                                if (msg.d.length > 0) {
                                    $('#autocompleteTable').show();
                                    addTableRowwithvalue('#autocompleteTable', msg);
                                }
                            }
                        }
                    }
                    else {
                        jAlert('Record not found', 'Information Message', function (r) {
                            deleteRow('autocompleteTable', 0);
                            $('#btnsubmit').prop('disabled', 'disabled');
                            $('#btncheck').attr('disabled', 'disabled');
                            $('#minus').attr('disabled', 'disabled');
                        });
                    }
                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) { });
                }
            });
        }
        function fnclear() {
            deleteRow('autocompleteTable', 0);
            $('#ddlbatch').val("0");
            $('#ddlbatch').focus();
            $('#btnsubmit').show();

            $('#rbtnew').prop('checked', true);
        }
        function OnRadioClick(ratio) {
            $('#minus').hide();
            deleteRow('autocompleteTable');
            $('#btncheck').hide();
            $('#table2 input:text,textarea').each(function (index) {
                var textbox = $(this)[0];
                textbox.value = "";
            });
            $('#rbtnew').prop('checked', true);
            $('#btnsubmit').show();
            $('#btnsubmit').prop('disabled', null);
            $('#ddlbatch').val("0");
            if (ratio.value == "2") {
                $('#ddlbatch').val("0");
                $('#ddlbatch').focus();
                $('#btnsubmit').hide();
                deleteRow('autocompleteTable');
                $('#minus').hide();
                $('#btncheck').hide();
            }
            else {
                $('#ddlbatch').val("0");
                $('#btncheck').hide();
                $('#minus').hide();
                $('#ddlbatch').focus();
                deleteRow('autocompleteTable');
                $('#btnsubmit').prop('disabled', null);
                $('#btncheck').attr('disabled', 'disabled');
            }
        }
    </script>
    <input type="hidden" id="HiddenCheckedCheckbox" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Master Creation >> Student Transfer Master</span>
    <div class="header" style="background-color: #060613; color: FloralWhite;">
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
            name="radiobutton" />&nbsp;&nbsp;ADDITION&nbsp;&nbsp;<input type="radio" value="2"
                id="rbtexisting" class="inputRadio" onclick="OnRadioClick(this);" name="radiobutton" />&nbsp;&nbsp;UPDATION
    </div>
    <table id="table1" class="data-table" style="width: 100%;">
        <tr>
            <td align="right" class="Label">
                Date&nbsp;&nbsp;
            </td>
            <td class="Label" id="txtdate" style="height: 25px;">
            </td>
        </tr>
        <tr>
            <td align="right" class="Label">
                Section&nbsp;&nbsp;
            </td>
            <td>
                <select id="ddlbatch" style="width: 134px;" class="form-control input-sm">
                    <option value="0">Select</option>
                </select>
            </td>
        </tr>
         <tr>
                <td class="col-sm-2" align="right" style="width: 43%;">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" colspan="2">
                    <select id="ddlclass" style="width: 134px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
    </table>
    <div id="dif">
        <tr>
            <td colspan="3">
                <input type="button" id="btncheck" value="Check/Uncheck" onclick="CheckAll(this),tallyValues(this);"
                    disabled="disabled" style="width: 105px" />
                <input id="minus" type="button" value="Remove" onclick="deleteRow('autocompleteTable',1)"
                    style="width: 97px; text-align: center;" title='Remove checked enter details'
                    disabled="disabled" onmouseover='this.tiltle' />
            </td>
        </tr>
    </div>
    <table id="autocompleteTable" class="data-table" style="width: auto; display: none;">
        <tr>
            <td style="width: 5%;">
                <input id="chkselectall" type="checkbox" />
            </td>
            <td style="width: 5%;" align="center">
                Sr No
            </td>
            <td style="width: 5%;" align="center">
                CODE
            </td>
            <td style="width: 25%;" align="center">
                NAME
            </td>
            <td style="width: 15%;" align="center">
                SECTION
            </td>
            <td style="width: 15%;" align="center">
                STD
            </td>
            <td style="width: 3%;" align="center">
                GR NO
            </td>
            <td style="width: 5%;" align="center">
                ROLL NO
            </td>
            <td id="tdclass" style="width: 5%;" align="center">
                CLASS
            </td>
        </tr>
    </table>
    <table style="width: 90%">
        <tr>
            <td align="center">
                <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fnInsertStudentDetail(1);" />
                <input class="button" id="btnclear" value="Clear" value="1" type="button" onclick="OnRadioClick(this);" />
                <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
            </td>
        </tr>
    </table>
</asp:Content>
