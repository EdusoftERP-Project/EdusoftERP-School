<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="Additionalfeemaster.aspx.cs" Inherits="Master_Additionalfeemaster" %>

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
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            $('#ddlbatch').focus();
//            GetMenuSubmDetails("43");

            var Controlarr = new Array("#btnsubmit", "#rbtexisting", "#rbtdeletion", "", "");
            fnAccessApply(Controlarr);
            fngetbatchcode($('input[name=radiobutton]:checked').val());
            $('#ddlbatch').bind('change', function () {
                deleteRow('autocompleteTable');
                if ($(this).val() != "0") {
                    fngetStandard($('#ddlbatch option:selected').text());
                }
            });
            $('#ddlbatchcode').bind('change', function () {
                deleteRow('autocompleteTable');
                if ($(this).val() != "0") {
                    fngetdatafordelete();
                }
            });
            $('#ddlclass').bind("change", function () {
                if ($(this).val() != "0") {
                    GetAdditionalType(0);
                }
            });
        });
        function OnRadioClick(ratio) {
            $('#ddlbatch').val("0");
            var textbox = $(this)[0];
            if (textbox.alt == "")
                textbox.value = "";
            else
                textbox.value = "000";
            $('#btnsubmit').show();
            $('#txtamount')[0].value = "";
            var Access = '<%= Session["Access"] %>';
            if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                $('#btnsubmit').prop('disabled', null);
            $('#ddlbooktype').val("0");
            if (ratio.value == "2") {
                $('#table1').hide();
                $('#table2').show();
                $('#ddlbatchcode').val("0");
                fngetbatchcode($('input[name=radiobutton]:checked').val());
                $('#btnsubmit').hide();
                $('#ddlbatchcode').focus();
                $('#rbtexisting').attr('checked', 'checked');
                $('#rbtnew').prop('checked', null);
                $('#btnsubmit')[0].value = "Update";
                $('#autocompleteTable').show();
                deleteRow('autocompleteTable');
            }
            else {
                $('#table1').show();
                $('#table2').hide();
                $('#autocompleteTable').hide();
                $('#rbtnew').attr('checked', 'checked');
                $('#rbtexisting').prop('checked', null);
                $('#btnsubmit')[0].value = "Submit";
                $('#ddlbatch').val("0");
                $('#btnsubmit').show();
                $('#hiddenID')[0].value = "";
                $('#ddlclass').get(0).options.length = 0
                $('#ddlclass').get(0).options[0] = new Option("Select", "0");
                $('#ddltype').get(0).options.length = 0
                $('#ddltype').get(0).options[0] = new Option("Select", "0");
                $('#ddlbatch').focus();
            }
        }
        function fninsertBatch() {
            if ($('#ddlbatch option:selected').val() == "0") {
                jAlert('Please select Section', 'Information Message', function (r) {
                    $('#ddlbatch').focus();
                });
                return;
            }
            if ($('#ddlclass option:selected').val() == "0") {
                jAlert('Please select standard', 'Information Message', function (r) {
                    $('#ddlclass').focus();
                });
                return;
            }
            if ($('#ddltype option:selected').val() == "0") {
                jAlert('Please select Additional type', 'Information Message', function (r) {
                    $('#ddltype').focus();
                });
                return;
            }
            if ($('#txtamount')[0].value == "") {
                jAlert('Please enter amount', 'Information Message', function (r) {
                    $('#txtnewamount').focus();
                });
                return;
            }
            var ListDetails = [
		   $('#ddlbatch option:selected').val(),
		   $('#ddlclass option:selected').text(),
		   $('#ddltype option:selected').val(),
		   $('#txtamount')[0].value,
            //$('#txtrenewamount')[0].value,
		   $('input[name=radiobutton]:checked').val(),
		   $('#hiddenID')[0].value
		   ];
            $('#btnsubmit').prop('disabled', 'disabled');
            var jsonText = JSON.stringify({ ilist: ListDetails });

            $.ajax({
                type: "POST",
                data: jsonText,
                url: "Additionalfeemaster.aspx/InsertupdateOtherFeeDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            switch (msg.d) {
                                case "333":
                                    jAlert('Additional fee details already existed.', 'Information Message', function (r) {
                                        $('#btnsubmit').prop('disabled', null);
                                        $('#txtfeetype').focus();
                                    });
                                    break;
                                case "100":
                                    jAlert('Addtional Fee details inserted.', 'Information Message', function (r) {
                                    });
                                    break;
                                case "50":
                                    jAlert('Addtional Fee details updated.', 'Information Message', function (r) {
                                    });
                                    break;
                                case "150":
                                    jAlert('Additional fee details already existed.', 'Information Message', function (r) {
                                    });
                                    break;
                                default:
                                    jAlert('Addtional Fee details not updated.', 'Information Message', function (r) {
                                    });
                                    break;
                            }
                        }
                        else {
                            jAlert('Error occured while inserting Addtional Fee Details', 'Error Message', function (r) {
                            });
                            return;
                        }
                    }
                    else {
                        jAlert('Operation not executed, contact to administrator..', 'Error Message', function (r) {
                        });
                        return;
                    }
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;
                    return;
                }
            });
        }
        function fnGetExistingotherDetails(ID) {
            $.ajax({
                type: "POST",
                url: "Additionalfeemaster.aspx/GetExistingotherpefeetyDetails",
                data: "{ID:'" + ID + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        $('#table1').show();
                        $('#table2').hide();
                        $('#autocompleteTable').hide();
                        AssignvalueTextBoxes(msg.d[0]);
                    } else {
                        jAlert('Record not found', 'Information Message', function (r) { $('#ddlbatch').focus(); });
                    }
                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) { $('#ddlbatch').focus(); });
                }
            });
        }
        function AssignvalueTextBoxes(item) {
            $('#hiddenID')[0].value = item.ID;
            $('#ddlbatch')[0].value = item.BatchCode;
            $('#ddlclass').children('option').remove();
            $("#ddlclass").append("<option>" + (item.strClass) + "</option>");
            GetAdditionalType(item.NO);
            $('#btnsubmit').show();
            $('#txtamount')[0].value = item.PaidFee;
        }
        function fngetdatafordelete() {
            $.ajax({
                type: "POST",
                url: "Additionalfeemaster.aspx/GetExistingotherDetails",
                data: "{BatchCode:'" + $('#ddlbatchcode option:selected').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                addTableRow('#autocompleteTable', msg);
                            } else {
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    $('#ddlbatchcode').focus();
                                });
                            }
                        }
                    }
                },
                error: function (msg) {
                    alert(msg.d);
                    $('#autocompleteTable').hide();
                    $('#ddlbatchcode').focus();
                }
            });
        }
        function fngetdataOnBatchCodeEnter() {

            $.ajax({
                type: "POST",
                url: "Additionalfeemaster.aspx/GetExistingOtherDetailsOnEnter",
                data: "{BatchCode:'" + $('#ddlbatchcode option:selected').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                addTableRow('#autocompleteTable', msg);
                                $('#autocompleteTable').show();
                            } else {
                                $('#autocompleteTable').hide();
                                $('#ddlbatchcode').focus();

                            }
                        }
                    }
                },
                error: function (msg) {
                    alert(msg.d);
                    $('#autocompleteTable').hide();
                    $('#ddlbatchcode').focus();
                }
            });
        }
        function addTableRow(jQtable, msg) {
            deleteRow('autocompleteTable');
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
                            //						case 1: 
                            //							tds += "<td style='width:5%;'align='left' >"; 
                            //							tds += msg.d[z].BatchCode; 
                            //							tds += "</td>"; 
                            //							break; 
                            case 1:
                                $('#ddlclass').children('option').remove();
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:30%;'align='left' >";
                                tds += msg.d[z].Remarks;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:10%;'align='right' >";
                                tds += msg.d[z].PaidFee + ".00";
                                tds += "</td>";
                                break;
                            case 4:
                                var Access = '<%= Session["Access"] %>';
                                tds += "<td style='width:5%;' align='center' >";
                                if ($('input[name=radiobutton]:checked').val() == "2") {
                                    if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                                        tds += "<a href='#' onclick='fnGetExistingotherDetails(" + msg.d[z].ID + "," + msg.d[z].Class + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
                                }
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
        function PromptAlert(strClass, ID) {
            jConfirm('Are you sure, you want to delete this receipt', 'Prompt for deletion', function (r) {
                if (r) {
                    fndeletebatch(strClass, ID);
                }
            });
        }
        function fndeletebatch(strClass, ID) {
            $.ajax
		({
		    type: "POST",
		    url: "Additionalfeemaster.aspx/Deletebatch",
		    data: "{ID:'" + ID + "',Class_name:'" + strClass + "'}",
		    contentType: "application/json; charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        switch (msg.d) {
		            case "100":
		                jAlert('Additional fee receipt deleted', 'Information Message', function (r) {
		                    if ($('#ddlbatch option:selected').val() != "0")

		                        fngetdataOnBatchCodeEnter($('#ddlbatchcode option:selected').text());
		                    else
		                        fngetdatafordelete($('#ddlbatchcode option:selected').text());
		                });
		                break;
		            case "50":
		                jAlert('Additional fee receipt not deleted.', 'Information Message', function (r) { $('#ddlbatchcode').focus() });
		                break;
		            case "0":
		            case "-1":
		                jAlert('Additional fee receipt not deleted.', 'Information Message', function (r) { });
		                break;
		        }
		    },
		    error: function () {
		        jAlert('Error occured while deleting record.' + msg, 'Error occured', function (r) { });
		    }
		});
        }
        function GetAdditionalType(selectedval) {
            $.ajax({
                type: "POST",
                url: "Additionalfeemaster.aspx/GetAdditionalType",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        $('#ddltype').get(0).options.length = 0
                        $('#ddltype').get(0).options[0] = new Option("Select", "0");
                        $.each(msg.d, function (index, item) {
                            $('#ddltype').get(0).options[$('#ddltype').get(0).options.length] = new Option(item.strClass, item.Class);
                        });
                        $('#ddltype').bind("change", function () {
                            if ($(this).val() != "0") {
                                $('#txtamount').focus();
                            }
                        });
                        $('#ddltype').val(selectedval);
                        $('#ddltype').focus();
                    }
                    else {
                        jAlert('Please create additional type master', 'Information Message', function (r) {
                            $('#ddltype').focus();

                        });
                    }
                },
                error: function (msg) {
                    jAlert('Loading Error' + msg.d, 'Error Message', function (r) {
                        $('#ddltype').focus();
                    });
                    return;
                }
            });
        }                  
    </script>
    <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
    <input type="hidden" id="hiddenID" enableviewstate="true" />
    <input type="hidden" id="hiddenCode" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
          Master >> Miscellaneous Fee Type </span>
    <div class="header" style="padding-left: 38%; background-color: #060613">
        <table style="font-size: 16px;">
            <tr>
                <td id="g43" <%--style="display: none;"--%>>
                    <a href="Additionaltypemaster.aspx">
                        <input type="radio" value="9" id="rbtmonth" class="inputRadio" name="menu" onclick="window.open('Additionaltypemaster.aspx','_self');" />&nbsp;&nbsp;ADDITIONAL
                        TYPE&nbsp;&nbsp;</a>&nbsp;&nbsp;
                </td>
                <td id="g44" style="display: none;">
                    <a href="Additionalfeemaster.aspx">
                        <input type="radio" checked="checked" value="3" id="rbtcomputer" class="inputRadio"
                            name="menu" onclick="window.open('Additionalfeemaster.aspx','_self');" />&nbsp;&nbsp;ADDITIONAL
                        FEE</a>
                </td>
            </tr>
        </table>
    </div>
    <div class="header" style="background-color: #D6E5F5; color: #050D14;">
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
            onclick="OnRadioClick(this);" />&nbsp;&nbsp;ADDITION&nbsp;&nbsp;<input type="radio"
                value="2" id="rbtdelelation" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp;UPDATION
    </div>
    <div class="form">
        <table class="table table-striped table-condensed" width="100%" id="table1">
            <tr>
                <td colspan="4" style="height: 5px;">
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 43%;">
                    Section&nbsp;&nbsp;
                </td>
                <td>
                    <select id="ddlbatch" style="width: 134px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="Label" align="left" colspan="2">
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
            <tr>
                <td class="col-sm-2" align="right" style="width: 43%;">
                    Additional&nbsp; Type&nbsp;&nbsp;
                </td>
                <td colspan="3">
                    <select style="width: 134px;" id="ddltype" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 43%;">
                    &nbsp;Amount&nbsp;&nbsp;
                </td>
                <td colspan="3">
                    <input id="txtamount" class="form-control input-sm" onkeydown="fnNumericvalidation(this);"
                        style="width: 133px" placeholder="0.00" />
                </td>
            </tr>
            <%--<tr>
                <td class="Label" align="right">
                    Fee For ReNew Admission&nbsp;&nbsp;
                </td>
                <td colspan="3">
                    <input id="txtrenewamount" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />
                </td>
            </tr>--%>
            <tr>
                <td colspan="4" style="height: 5px;">
                </td>
            </tr>
        </table>
        <table class="data-table" style="width: 100%; display: none;" id="table2">
            <tr>
                <td class="col-sm-2" align="right" style="width: 43%;">
                    Section&nbsp;&nbsp;
                </td>
                <td>
                    <select id="ddlbatchcode" style="width: 134px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
        </table>
        <table align="center" style="width: 100%">
            <tr>
                <td colspan="4" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fninsertBatch();" />
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(rbtnew);" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="table table-condensed table-bordered data-table"
            align="center" style="width: 80%; display: none;">
            <tr>
                <td align="center" style="width: 5%;">
                    <b>Sr No</b>
                </td>
                <%-- <td style="width: 10%;">
                   <b> Batch</b>
                </td>--%>
                <td align="center" style="width: 10%;">
                    <b>Standard</b>
                </td>
                <td align="center" style="width: 30%">
                    <b>Additional Type</b>
                </td>
                <td align="center" style="width: 10%;">
                    <b>Amount</b>
                </td>
                <td style="width: 5%;" align="center">
                    <b>Update</b>
                </td>
                <%--<td style="width: 5%;">
                    Delete
                </td>--%>
            </tr>
        </table>
    </div>
</asp:Content>
