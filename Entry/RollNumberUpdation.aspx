<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="RollNumberUpdation.aspx.cs" Inherits="Entry_RollNumberUpdation" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            $('#wait').hide();
            var $jq = jQuery.noConflict();
            var array;
            
            $('#ddlbatch').bind('change', function () {
                deleteRow('autocompleteTable');
                if ($(this).val() != "0") {
                    fngetStandard($('#ddlbatch option:selected').text());
                }
            });
            fngetbatchcode("1");
            var Controlarr = new Array("", "#rbtexisting", "", "", "");
            fnAccessApply(Controlarr);

            $('#ddlclass').bind("change", function () {
                if ($(this).val() != "0") {
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                }
            });
            $('#txtapplicant').bind('keyup', function (e) {
                if (($('#txtapplicant')[0].value).toLowerCase() != "yyy") {
                    fngetStudentCode($('#txtapplicant')[0].value);
                }
            });
            $('#ddlbatch').focus();
        });
        function fngetStudentCode(control) {
            $.ajax({
                type: "POST",
                //                url: "../MasterPage/Default.aspx/GetStudentCode",
                //                data: "{isCondition:1}",
                url: "../MasterPage/Default.aspx/GetStudentCode_Newwithstudencode",
                data: "{isCondition:4,surname:'" + control + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $($('#txtapplicant')).autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $('#txtname')[0].innerHTML = LTrim(RTrim(loc_array[0])) + ' ' + LTrim(RTrim(loc_array[1]));
                            $('#txtapplicant')[0].value = LTrim(RTrim(loc_array[5]));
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
        function OnRadioClick(ratio) {
            $('#hiddenBatchID')[0].value = "";
            $('#table1 input:text,checkbox').each(function (index) {
                var textbox = $(this)[0];
                textbox.value = "";
            });
            $('#ddlbatch').val("0");
            $('#ddldivision').val("0");
            $('#ddlbatch').val("0");
            $('#ddlclass').get(0).options.length = 0
            $('#ddlclass').get(0).options[0] = new Option("Select", "0");
            deleteRow('autocompleteTable');
            $('#autocompleteTable').hide();
            fngetbatchcode("1");
            $('#btnSave').prop('disabled', null);
            if (ratio.value == "2") {
                $('#rbtexisting').prop('checked', 'checked');
                fngetbatchcode($('input[name=radiobutton]:checked').val());
                $('#rbtnew').prop('checked', null);
                $('#ddlbatch').val("0");
            }
            else {
                $('#rbtnew').prop('checked', 'checked');
                $('#rbtexisting').prop('checked', null);
            }
            $('#ddlbatch').focus();
        }
        function fngetdataforgrnumber() {
            
            debugger;
            var rbtdata = "", rbturl = "";
            if ($('#txtapplicant')[0].value == "YYY") {
                if ($('#ddlbatch option:selected').val() == "0") {
                    jAlert('Please enter Section', 'Information Message', function (r) {
                        $('#ddlbatch').focus();
                    });
                    return;
                }
                if ($('#ddlclass option:selected').text() == "0" || $('#ddlclass option:selected').text() == "Select" || $('#ddlclass option:selected').text() == "SELECT") {
                    jAlert('Please select class', 'Information Message', function (r) {
                        $('#ddlclass').focus();
                    });
                    return;
                }
                if ($('#ddldivision option:selected').text() == "0" || $('#ddldivision option:selected').text() == "Select" || $('#ddldivision option:selected').text() == "SELECT") {
                    jAlert('Please select division', 'Information Message', function (r) {
                        $('#ddldivision').focus();
                    });
                    return;
                }
            }
            $('#wait').show();
            deleteRow('autocompleteTable');
            $('#autocompleteTable').show();
            $.ajax
		({
		    type: "POST",
		    url: "RollNumberUpdation.aspx/Getdataforgrnumber",
		    data: "{BatchCode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').text() + "',Division:'" + $('#ddldivision option:selected').text() + "',Isupdate:" + $('input[name=radiobutton1]:checked').val() + ",student:'" + $('#txtapplicant')[0].value + "'}",

		    contentType: "application/json;charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        debugger;
		        if (msg != "") {
		            if (msg.d != "null" && msg.d != null) {
		                if (msg.d.length > 0) {
		                    addTableRowDetails('#autocompleteTable', msg);
		                    $('#ddlbatch').focus();
		                    $('#wait').hide();
		                }
		                else {
		                    $('#wait').hide();
		                    jAlert('Record Not Found', 'Information Message', function (r) {
		                    });
		                    return;
		                }
		            }
		        }
		    },
		    error: function (msg) {
		        $('#wait').hide();
		        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
		        });
		        return;
		    }
		});
        }

        function addTableRowDetails(jQtable, msg) {
            debugger;
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            var Access = '<%= Session["Access"] %>';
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
                                tds += "<td style='width:10%;' align='center' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:30%;' align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:10%;' align='center' >";
                                tds += msg.d[z].Gender;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:15%;' align='center' >";
                                tds += msg.d[z].strClass + "/" + msg.d[z].Division;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:10%;' align='center' >";
                                tds += msg.d[z].GRNumber;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:10%;' align='center' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:10%;' align='center' >";
                                debugger;
                                //							if (msg.d[z].RollNumber != null && msg.d[z].RollNumber.toLowerCase != "null" && msg.d[z].RollNumber != undefined)
                                //								msg.d[z].RollNumber = "0";
                                if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                                    //tds += "<input name='grnumer' id='txtrn_" + msg.d[z].StudentCode + "_" + msg.d[z].ReceiptNo + "_" + msg.d[z].RollNumber + "' type='text'  onfocus='DoFocus(this);' onblur='DoBlur(this);' class='inputText' style='width:55px;'   maxlength='6' value='" + msg.d[z].RollNumber + "'/></td>";
                                    //tds += "<input name='grnumer' id='txtrn_" + msg.d[z].StudentCode + "_" + msg.d[z].ReceiptNo + "_" + msg.d[z].RollNumber + "' type='text'   class='form-control input-sm' style='width:75px;'  maxlength='6' value='" + msg.d[z].RollNumber + "' /></td>";
                                    tds += "<input name='grnumer' id='txtrn_" + msg.d[z].StudentCode + "_" + msg.d[z].ReceiptNo + "_" + msg.d[z].RollNumber + "' type='text'   class='form-control input-sm' style='width:75px;'  maxlength='6' value='" + count + "' /></td>";
                                else
                                   // tds += "<input name='grnumer' id='txtrn_" + msg.d[z].StudentCode + "_" + msg.d[z].ReceiptNo + "_" + msg.d[z].RollNumber + "' type='text'  onfocus='DoFocus(this);' onblur='DoBlur(this);' class='inputText' style='width:55px;'   maxlength='6' value='" + msg.d[z].RollNumber + "'/></td>";
                                    //tds += "<input name='grnumer' id='txtrn_" + msg.d[z].StudentCode + "_" + msg.d[z].ReceiptNo + "_" + msg.d[z].RollNumber + "' type='text'   class='form-control input-sm' style='width:75px;'  maxlength='6' value='" + msg.d[z].RollNumber + "' /></td>";
                                    tds += "<input name='grnumer' id='txtrn_" + msg.d[z].StudentCode + "_" + msg.d[z].ReceiptNo + "_" + msg.d[z].RollNumber + "' type='text'   class='form-control input-sm' style='width:75px;'  maxlength='6' value='" + count + "' /></td>";
                                break;
                            case 8:
                                tds += "<td style='display: none;'>";
                                tds += msg.d[z].ReceiptNo;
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
                keypress(textbox);                
            });
        }
        function keypress(control) {
            $(control).bind('keydown', function (e) {
                var key = e.which;
                if (key != 13) {
                    if 
				    (
					    (key >= 48 && key <= 57) || (key >= 96 && key <= 105) ||
					    (key == 8) || (key == 9) || (key == 12) || (key == 27) ||
					    (key == 37) || (key == 39) || (key == 46)) {
                        return true;
                    }
                    else {
                        return false;
                    }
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
        function fninsertrollno() {
            var studentList = [];
            $("#autocompleteTable tr:gt(0)").each(function () {
                var row = $(this);
                var txtRoll = row.find("input[name='grnumer']");
                var rollNo = $.trim(txtRoll.val());
                if (rollNo == "") {return true;}
                var splitValue =txtRoll.attr("id").split('_');
                studentList.push({ApplicantType: splitValue[1],ReceiptNo: splitValue[2],OldRollNo: splitValue[3],NewRollNo: rollNo,Batch: $('#ddlbatch option:selected').text(),ClassID: $('#ddlclass').val(),Division:$('#ddldivision option:selected').text(),RadioValue:$('input[name=radiobutton1]:checked').val()});
            });
            if (studentList.length == 0) {
                jAlert('Please Enter Roll Number');
                return;
            }
            $('#wait').show();
            $.ajax({
                type: "POST",
                url:"RollNumberUpdation.aspx/InsertupdateMarkDetails",
                data: JSON.stringify({studentList: studentList}),
                contentType:"application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $('#wait').hide();
                    if (msg.d == "1") {
                        jAlert('Roll Number Updated Successfully','Information Message',function () {fngetdataforgrnumber();});
                    }
                    else {
                        jAlert(msg.d);
                    }
                },
                error: function () {
                    $('#wait').hide();
                    jAlert('Technical Error');
                }
            });
        }
        function fninsertrollno1() {
            debugger;
            var table = document.getElementById('autocompleteTable');

            var count = table.rows.length; var counter = 1;
            if ($('#txtapplicant')[0].value == "YYY") {
                if ($('#ddlbatch option:selected').val() == "0") {
                    jAlert('Please select Section', 'Information Message', function (r) {
                        $('#txtbatchCode').focus();
                    });
                }
            }            
            var result;
            var rows = $('#autocompleteTable tr:gt(0)');
            rows.each(function (index) {
                var ROLLNUMBER = "";
                $(this).children("td").each(function () {
                    if (this.childNodes.length > 0) {
                        if (this.childNodes[0].type == "text") {
                            if (this.childNodes[0].name == "grnumer") {
                                debugger;
                                ROLLNUMBER = this.childNodes[0].value;
                                var splitValue = this.childNodes[0].id.split('_');
                                if (ROLLNUMBER == "") {
                                    jAlert('PLEASE ENTER ROLL NUMBER:', 'Information Message', function (r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;
                                }
                            }
                            var ListDetails = [$('#ddlbatch option:selected').text(),
								splitValue[1],
								splitValue[2],
								splitValue[3],
								ROLLNUMBER,
								$('input[name=radiobutton1]:checked').val(),
								$('#ddlclass option:selected').val(),
								$('#ddldivision option:selected').text()
										];

                            $('#btnSave').prop('disabled', 'disabled');
                            $('#wait').show();
                            var jsonText = JSON.stringify({ ilist: ListDetails });
                            $.ajax
						({
						    type: "POST",
						    data: jsonText,
						    url: "RollNumberUpdation.aspx/InsertupdateMarkDetails",
						    contentType: "application/json; charset=utf-8",
						    dataType: "json",
						    success: function (msg) {
                                debugger; counter++
						        if (msg.d != "") {
						            if (msg.d != "Error") {
						                if (msg.d != "null" && msg.d != null) {
                                            if (msg.d == "1" && counter == count) {
						                        jAlert('Roll No. Details Inserted', 'Information Message', function (r) {
						                             window.location.href = "RollNumberUpdation.aspx";
						                            $('#wait').hide();
						                        });
						                    }
                                            if (msg.d == "-2" && counter == count) {
						                        jAlert('Roll number updated', 'Information Message', function (r) {
						                            window.location.href = "RollNumberUpdation.aspx";
						                            $('#wait').hide();
						                        });
						                    }
                                            if (msg.d == "-3" && counter == count) {
						                        jAlert('Roll Number already issued.', 'Information Message', function (r) {
						                            window.location.href = "RollNumberUpdation.aspx";
						                        });
						                    }
						                }
						            }
						        }
						    },
						    error: function (msg) {
						        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
						            //					   $(control).focus();
						            $('#wait').hide();
						        });
						        return;
						    }
						});
                        }
                    }
                });              
            });
           
        }    
    </script>
    <input type="hidden" id="hiddenReceiptNo" enableviewstate="true" />
    <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
 <%--   <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Entries >> Update Roll Number </span>--%>

    <div class="form">
        <table class="table table-striped table-condensed data-table" style="width: 100%;">
            <tr>
                <td class="col-sm-2" align="right" style="width: 35%;">
                    Section&nbsp;&nbsp;
                </td>
                <td style="width: 15%;">
                    <select id="ddlbatch" style="width: 145px; text-align: left;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                
           
                <td class="col-sm-2" align="right" style="width: 15%;">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" style="width: 35%;">
                    <select id="ddlclass" style="width: 145px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 35%;">
                    Division&nbsp;&nbsp;
                </td>
                <td style="width: 15%;">
                    <select id="ddldivision" style="width: 145px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
          
                <td class="col-sm-2" align="right" style="width: 15%;">
                    For Student&nbsp;&nbsp;
                </td>
                <td style="width: 35%;">
                    <input id="txtapplicant" onfocus="DoFocus(this);" onblur="DoBlur(this);" value="YYY"
                        class="form-control input-sm" class="inputText"style="width: 145px;" />
                </td>
                
            </tr>
            <tr>
            <td></td>
            <td colspan="3">
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <input type="radio" value="4" id="Radio4" name="radiobutton1" checked="checked" onclick="fngetdataforgrnumber()" />&nbsp;&nbsp;Roll Number
            <input type="radio" value="1" id="Radio1" name="radiobutton1" onclick="fngetdataforgrnumber()" />&nbsp;&nbsp;Surname
            <input type="radio" value="2" id="Radio2" name="radiobutton1" onclick="fngetdataforgrnumber()" />&nbsp;&nbsp;Name
            <input type="radio" value="3" id="Radio3" name="radiobutton1" onclick="fngetdataforgrnumber()" />&nbsp;&nbsp;Gender
            </td>
            </tr>
        </table>
        <table width="100%">
            <tr>
                <td align="center">       
                    <input class="button" id="btnsubmit" value="Get Students" type="button" onclick="fngetdataforgrnumber();" />
 <input class="button" id="btnclear" value="Refresh" type="button" onclick="location.reload();" />
 <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location = '../Home/HomPg.aspx'" />



                    <input class="button btn-success" id="btnSave" value="Save" type="button" onclick=" fninsertrollno();" />
                </td>
            </tr>
        </table>
        <div class="header" style="background-color: #D6E5F5; color: #050D14; display:none;">
           <%-- <input type="radio" value="5" id="radio5" name="radiobutton1" onclick="fngetdataforgrnumber()" /> &nbsp;&nbsp;Roll Number--%>
            
            <%--<input type="radio" value="4" id="Radio4" checked="checked" name="radiobutton1" style="display: none;" />--%>
        </div>
        <table id="autocompleteTable" align="center" class="table table-condensed table-bordered data-table"
            style="width: 100%;">
            <tr>
                <td class="Label" style="width: 5%;color:#2A11CB ;" align="center">
                    <b>Sr No</b>
                </td>
                <td class="Label" style="width: 10%;color:#2A11CB ;" align="center">
                    <b>Student Code</b>
                </td>
                <td class="Label" style="width: 30%;color:#2A11CB ;" align="left">
                    <b> Student Name</b>
                </td>
                <td class="Label" style="width: 10%;color:#2A11CB ;" align="center">
                    <b>Gender</b>
                </td>
                <td class="Label" style="width: 15%;color:#2A11CB ;" align="center">
                    <b>Standard/Division</b>
                </td>
                <td class="Label" style="width: 10%;color:#2A11CB ;" align="center">
                    <b>G.R No</b>
                </td>
                <td class="Label" style="width: 10%;color:#2A11CB ;" align="center">
                    <b>Current Roll No</b>
                </td>
                <td class="Label" style="width: 10%;color:#2A11CB ;" align="center">
                    <b>New Roll No</b>
                </td>
            </tr>
        </table>
    </div>

          <div align="center" id="wait" style="display: none;">
        <div id="ChaleKy" style="width: 100vw;height: 100vh;position: fixed;top: 0px;left: 0px;z-index: 1000;display: flex;justify-content: center;align-items: center;background-color: rgba(0, 0, 0, 0.5);">
        <img src="../img/loader.gif" style="width: 80px; height: 80px;"></div>
    </div>
</asp:Content>
