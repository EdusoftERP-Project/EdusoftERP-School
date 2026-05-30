<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="otherfeemaster.aspx.cs" Inherits="Master_otherfeemaster"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <style>
      a
      {
      	color:#E8FAFA;
      }
      a:hover 
      {
      	color:#ABD5DA;
      	text-decoration:none;
      }
    </style>
    <script type="text/javascript" language="javascript">
    $(document).ready(function() 
	{
        $('#ddlbatch').focus()
        fngetbatchcode($('input[name=radiobutton]:checked').val());
        var Controlarr = new Array("#btnsubmit", "#rbtexisting", "#rbtdeletion", "", "");
        fnAccessApply(Controlarr);
		$('#ddlclass').bind("change", function() //avnish
		{
            if ($(this).val() != "0") {
                debugger;
                if ($('#rbtnew').prop('checked')) {
                    GetAdditionalType1();
                } else {
                    GetAdditionalType(0);
                }
	
			}
		});
		$('#ddlbatch').bind('change', function() 
		{
			deleteRow('autocompleteTable');
			if ($(this).val() != "0") 
			{
				fngetStandard($('#ddlbatch option:selected').text());
			}
		});
		$('#ddlbatchcode').bind('change', function()
		{   
			deleteRow('autocompleteTable');
			//if ($(this).val() != "0") 
			//{
			   fngetdatafordelete();
			//}
        });
        //Add new
        $('#table1').hide();
        $('#table2').show();
        $('#ddlbatchcode').val("0");
        fngetbatchcode($('input[name=radiobutton]:checked').val());
        $('#ddlbatchcode').focus();
        $('#rbtexisting').attr('checked', 'checked');
        $('#rbtnew').prop('checked', null);
        $('#btnsubmit').hide();
        $('#btnsubmit')[0].value = "Update";
        $('#autocompleteTable').show();
        deleteRow('autocompleteTable');
        fngetdatafordelete();
        //end
    });
    function OnRadioClick(ratio) 
    {
        debugger;
        if (ratio.value == '1') {
            $('#txtav').hide();
        }

        $('#ddlbatch').val("0");
        $('#ddldivision').val("0");
        $('#ddltype').val("0");
        fngetbatchcode($('input[name=radiobutton]:checked').val());
        var textbox = $(this)[0];
        if (textbox.alt == "")
            textbox.value = "";
        else
            textbox.value = "000";
        var Access = '<%= Session["Access"] %>';
        if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
            $('#btnsubmit').prop('disabled', null);
            $('#btnsubmit').show();
        if (ratio.value == "2") 
        {
            $('#table1').hide();
            $('#table2').show();
            $('#ddlbatchcode').val("0");
            fngetbatchcode($('input[name=radiobutton]:checked').val());
            $('#ddlbatchcode').focus();
            $('#rbtexisting').attr('checked', 'checked');
            $('#rbtnew').prop('checked', null);
            $('#btnsubmit').hide();
            $('#btnsubmit')[0].value = "Update";
            $('#autocompleteTable').show();
            deleteRow('autocompleteTable');
        }
        else {
            fngetbatchcode($('input[name=radiobutton]:checked').val());
            $('#table1').show();
            $('#table2').hide();
            $('#autocompleteTable').hide();
            $('#rbtnew').attr('checked', 'checked');
            $('#rbtexisting').prop('checked', null);
            $('#btnsubmit')[0].value = "Submit";
            $('#ddlbatch').val("0");
            $('#hiddenID')[0].value = "";
            $('#btnsubmit').show();
            $('#ddlclass').get(0).options.length = 0
            $('#ddlclass').get(0).options[0] = new Option("Select", "0");
            $('#ddltype').get(0).options.length = 0
            $('#ddltype').get(0).options[0] = new Option("Select", "0");
            $('#table1 input:text').each(function(index) {
                var textbox = $(this)[0];
                if (textbox.alt == "")
                    textbox.value = "";
                else
                    textbox.value = "000";
            });
            $('#ddlbatch').focus();
        }
        }


    function fninsertBatch() 
    {
        debugger;
        if ($('#rbtnew').prop('checked')) {
            fninsertBatch2()
        }
        else {
            fninsertBatch1()
        }
    }

        function fninsertBatch2() {
            debugger;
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
            $('#wait').show();
            var table = document.getElementById("getvalueav");
            var rowCount = table.rows.length-1;
            var newrowcount = 0;
            var pricount = 0;
            var colCount = table.rows[0].cells.length;

            for (var i = 1; i < rowCount + 1; i++) {
                debugger;
                var cellValue = table.rows[i].cells[2].getElementsByTagName("input")[0].value;
                var cellValueid = table.rows[i].cells[0].innerHTML;
                if (cellValue != '') {
                    pricount++;
                    var ListDetails = [
                        $('#ddlbatch option:selected').val(),
                        $('#ddlclass option:selected').val(),
                        cellValueid,
                        cellValue,

                        $('input[name=radiobutton]:checked').val(),
                        $('#hiddenID')[0].value
                    ];
                    $('#btnsubmit').prop('disabled', 'disabled');
                    var jsonText = JSON.stringify({ ilist: ListDetails });

                    $.ajax({
                        type: "POST",
                        data: jsonText,
                        url: "otherfeemaster.aspx/InsertupdateOtherFeeDetails",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            debugger;
                            newrowcount++;
                            if (newrowcount == pricount) {
                                $('#wait').hide();
                                jAlert('Other Fee details inserted.', 'Information Message', function (r) {
                                    window.location.reload();
                                });
                            }
                        },
                        error: function (msg) {
                            jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                                window.location.reload();
                            });
                            return;
                        }
                    });
                }
               

            }
            
        }


        function fninsertBatch1()
        {
            if ($('#ddlbatch option:selected').val() == "0") {
                jAlert('Please select Section', 'Information Message', function (r) {
                    $('#ddlbatch').focus();
                });
                return;
            }
            if ($('#ddltype option:selected').val() == "0") {
                jAlert('Please select Other type', 'Information Message', function (r) {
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
            if ($('#ddlclass option:selected').val() == "0") {
                jAlert('Please select standard', 'Information Message', function (r) {
                    $('#ddlclass').focus();
                });
                return;
            }
            var ListDetails = [
                $('#ddlbatch option:selected').val(),
                $('#ddlclass option:selected').val(),
                $('#ddltype option:selected').val(),
                $('#txtamount')[0].value,

                $('input[name=radiobutton]:checked').val(),
                $('#hiddenID')[0].value
            ];
            $('#btnsubmit').prop('disabled', 'disabled');
            var jsonText = JSON.stringify({ ilist: ListDetails });

            $.ajax({
                type: "POST",
                data: jsonText,
                url: "otherfeemaster.aspx/InsertupdateOtherFeeDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            switch (msg.d) {
                                case "150":
                                    jAlert('Other Fee details already exists.', 'Information Message', function (r) {
                                        $('#btnsubmit').prop('disabled', null);
                                        $('#ddlbatch').focus();
                                        window.location.reload();
                                    });
                                    break;
                                case "100":
                                    jAlert('Other Fee details inserted.', 'Information Message', function (r) {
                                        window.location.reload();
                                    });
                                    break;
                                case "50":
                                    jAlert('Other Fee details updated.', 'Information Message', function (r) {
                                        window.location.reload();
                                    });
                                    break;
                                default:
                                    jAlert('Other Fee details not updated.', 'Information Message', function (r) {
                                        window.location.reload();
                                    });
                                    break;
                            }
                        }
                        else {
                            jAlert('Error occured while inserting Other Fee details', 'Error Message', function (r) {
                                window.location.reload();
                            });
                            return;
                        }
                    }
                    else {
                        jAlert('Operation not executed, contact to administrator..', 'Error Message', function (r) {
                            window.location.reload();
                        });
                        return;
                    }
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                        window.location.reload();
                    });
                    return;
                    return;
                }
            });
        }

    function fnGetExistingotherDetails(ID) 
    {
        $.ajax({
            type: "POST",
            url: "otherfeemaster.aspx/GetExistingotherpefeetyDetails",
            data: "{ID:'" + ID + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function(msg) 
            {
				if (msg.d.length > 0) 
				{
					$('#table1').show();
					$('#table2').hide();
					$('#autocompleteTable').hide();
					AssignvalueTextBoxes(msg.d[0]);
				} else {
					jAlert('Record not found', 'Information Message', function(r) { $('#ddlbatch').focus(); });
				}
			},
            error: function() {
                jAlert('Loading Error', 'Error Message', function(r) { $('#ddlbatch').focus(); });
            }
        });
    }
    function AssignvalueTextBoxes(item) 
    {
        $('#hiddenID')[0].value = item.ID;
       // $('#ddlbatch')[0].value = item.BatchCode;
        $('#ddlbatch').children('option').remove();
        $("#ddlbatch").append("<option>" + (item.BatchCode) + "</option>");

        $('#ddlclass').children('option').remove();
        $("#ddlclass").append("<option>" + (item.strClass) + "</option>");
        GetAdditionalType(item.NO);
        $('#btnsubmit').show();
        $('#txtamount')[0].value = item.PaidFee;
    }
    function fngetdatafordelete() 
    {
        $.ajax({
            type: "POST",
            url: "otherfeemaster.aspx/GetExistingotherDetails",
            data: "{BatchCode:'" + $('#ddlbatchcode option:selected').val() + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function(msg) 
			{
                if (msg != "null" && msg != null) {
                    if (msg.d != "null" && msg.d != null) {
                        if (msg.d.length > 0) {
                            addTableRow('#autocompleteTable', msg);
                        } else {
                            jAlert('Record not found.', 'Information Message', function(r) {
                                $('#ddlbatchcode').focus();
                            });
                        }
                    }
                }
            },
            error: function(msg) {
                alert(msg.d);
                $('#autocompleteTable').hide();
                $('#ddlbatchcode').focus();
            }
        });
    }
    function fngetdataOnBatchCodeEnter() 
    {
		$.ajax({
			type: "POST",
			url: "otherfeemaster.aspx/GetExistingOtherDetailsOnEnter",
			data: "{BatchCode:'" + $('#ddlbatchcode option:selected').val() + "'}",
			contentType: "application/json; charset=utf-8",
			dataType: "json",
			success: function(msg) 
			{
				if (msg != "null" && msg != null) 
				{
					if (msg.d != "null" && msg.d != null) 
					{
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
			error: function(msg) {
				alert(msg.d);
				$('#autocompleteTable').hide();
				$('#ddlbatchcode').focus();
			}
		});
    }
    function addTableRow(jQtable, msg) 
	{
		deleteRow('autocompleteTable');
        var table = document.getElementById(jQtable.replace('#', ''));
        jQtable = $(jQtable);

        for (var z = 0; z < msg.d.length; z++) 
		{
            var count = table.rows.length;
            jQtable.each(function() {
                var $table = $(this);
                var n = $('tr:last td', this).length + 1;
                var tds;
                if (((count) % 2) === 0)
                    tds = "<tr class='odd'>";
                else
                    tds = "<tr class='even'>";

                for (var i = 0; i < n; i++) 
				{
                    switch (i) {
                        case 0:
                            tds += "<td style='width:5%;'align='left'>";
                            tds += count;
                            tds += "</td>";
                            break;
//                        case 1:
//                            tds += "<td style='width:5%;'align='left' >";
//                            tds += msg.d[z].BatchCode;
//                            tds += "</td>";
//                            break;
                        case 1:
                            $('#ddlclass').children('option').remove();
                            tds += "<td style='width:10%;'align='left' >";
                            tds += msg.d[z].strClass ;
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
                        case 5:
                            var AruGroupID = '<%= Session["GroupID"] %>';
                            tds += "<td style='width:3%;'align='left' >";
                            if ($('input[name=radiobutton]:checked').val() == "2" && AruGroupID.toString() == "1") {                              
                                tds += "<a href='#' onclick=\"PromptAlert(" + msg.d[z].ID + ", '" + msg.d[z].strClass.toString().replace(/'/g, "\\'") + "')\" class='btn btn-danger btn-xs'><b>Delete</b>&emsp;<span class='glyphicon glyphicon-trash'></span></a>";

                            }
                            else {
                                tds += "<a href='#' onclick='PromptAlert(" + msg.d[z].ID + "," + msg.d[z].Class + ")' class='table-delete'></a>"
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
    function deleteRow(tableID) 
	{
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
        function PromptAlert(ID, strClass) {
            debugger;
        jConfirm('Are you sure, you want to delete this fee', 'Prompt for deletion', function(r) {
            if (r) {
                fndeletebatch(ID, strClass);
            }
        });
    }
        function fndeletebatch(ID, strClass)
	{
        $.ajax
		({
		    type: "POST",
		    url: "otherfeemaster.aspx/Deletebatch",
		    data: "{ID:'" + ID + "',Class_name:'" + strClass + "'}",
		    contentType: "application/json; charset=utf-8",
		    dataType: "json",
		    success: function(msg) 
			{
			   switch (msg.d) 
			    {
				    case "100":
					    jAlert('Other fee deleted successfully', 'Record Deleted', function(r) 
					    {
						    if ($('#ddlbatchcode')[0].value != "0") 
								  fngetdataOnBatchCodeEnter('#ddlbatchcode');
							   else
								   fngetdatafordelete('#ddlbatchcode');
						    
					    });
					   break;
				    case "50":
					    jAlert('Other fee not deleted, Section have students.', 'Record not Deleted', function(r) { $('#ddlbatchcode').focus() });
					    break;
				    case "0":
				    case "-1":
					    jAlert('Other fee not deleted.', 'Record not Deleted', function(r) { });
					    break;
			   }
		   },
		   error: function() 
		    {
			   jAlert('Error occured while deleting record.' + msg, 'Error occured', function(r) { });
		    }
	   });
    }
    function GetAdditionalType(selectedval) 
	{
        $.ajax({
            type: "POST",
            url: "otherfeemaster.aspx/GetAdditionalType",
            data: "{}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function(msg) {
                if (msg.d.length > 0) {
                    $('#ddltype').get(0).options.length = 0
                    $('#ddltype').get(0).options[0] = new Option("Select", "0");
                    $.each(msg.d, function(index, item) {
                        $('#ddltype').get(0).options[$('#ddltype').get(0).options.length] = new Option(item.strClass, item.Class);
                    });
                    $('#ddltype').bind("change", function() {
                        if ($(this).val() != "0") {
                            $('#txtamount').focus();
                        }
                    });
                    $('#ddltype').val(selectedval);
                    $('#ddltype').focus();
                }
                else {
                    jAlert('Please create other type master', 'Information Message', function(r) {
                        $('#ddltype').focus();

                    });
                }
            },
            error: function(msg) {
                jAlert('Loading Error' + msg.d, 'Error Message', function(r) {
                    $('#ddltype').focus();
                });
                return;
            }
        });
        }

        function GetAdditionalType1() {
            $.ajax({
                type: "POST",
                url: "otherfeemaster.aspx/GetAdditionalType1",
                data: "{batchcode:'" + $('#ddlbatch option:selected').text() + "',std:'" + $('#ddlclass option:selected').text() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        $('#getvalueav').show();
                        $('#getvalueav').empty();
                        $('#getvalueav').append(msg.d[0].ClassGroup);
                    }
                    else {
                        jAlert('Please create other type master', 'Information Message', function (r) {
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
  <%--  <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
         Master >> Other Fee Master </span>--%>
        <div class="header" style="padding-left:0%; font-family:Book Antiqua">
        <center>
            <table style="font-size: 16px;">
            <tr>
              <td id="g41" <%--style="display:none;"--%>>
                <a href="Othertypemaster.aspx" > <input type="radio" value="9" id="rbtmonth"  class="inputRadio" 
                name="menu" onclick="window.open('Othertypemaster.aspx','_self');" />&nbsp;&nbsp;OTHER TYPE&nbsp;&nbsp;</a>&nbsp;&nbsp;
              </td>
              <td id="g42" <%--style="display:none;"--%>>
                <a href="otherfeemaster.aspx"><input type="radio" value="3" checked="checked" id="rbtcomputer" class="inputRadio" 
               name="menu" onclick="window.open('otherfeemaster.aspx','_self');" />&nbsp;&nbsp;OTHER FEE</a>
              </td>
             </tr>
          </table>
          </center>
           </div>
           
    <div class="header" style="background-color:#D6E5F5;color:FloralWhite; padding-left:0px; font-family:Book Antiqua">
    <center>
        <input type="radio" value="1" id="rbtnew"  class="inputRadio" name="radiobutton"
            onclick="OnRadioClick(this);" />&nbsp;&nbsp;+CREATE&nbsp;&nbsp;<input type="radio" value="2"
                id="rbtdelelation" checked="checked" style="display:none;" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" /><%--&nbsp;&nbsp;UPDATE--%>
                </center>
    </div>
    <div class="form">
        <table class=" data-table " align="center" width="100%" id="table1" style=" font-family:Book Antiqua">
            <tr>
                <td colspan="4" style="height: 5px;">
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 40%;">
                    Section &nbsp;&nbsp;
                </td>
                <td style="width: 10%;">
                    <select id="ddlbatch" style="width: 134px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                <%--<td class="col-sm-2" align="left" colspan="2">
                </td>
            </tr>
            <tr>--%>
                <td class="col-sm-2" align="right" style="width: 10%;">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" colspan="1" style="width: 40%;">
                    <select id="ddlclass" style="width: 134px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr id="txtav">
                <td class="col-sm-2" align="right" style="width: 40%;">
                    Other Type&nbsp;&nbsp;
                </td>
                <td colspan="1" style="width: 10%;">
                    <select style="width: 134px;" id="ddltype" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
           <%-- </tr>
            <tr>--%>
                <td class="col-sm-2" align="right" style="width: 10%;">
                    &nbsp;Amount&nbsp;&nbsp;
                </td>
                <td colspan="1" style="width: 40%;">
                    <input id="txtamount" class="form-control input-sm"
                        onkeydown="fnNumericvalidation(this);" style="width: 133px;" placeholder="0.00"/>
                </td>
            </tr>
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
        <table align="center" id="getvalueav" class=" data-table "  style="display:none;width: auto;"></table>
        <table id="tblbutton" align="center" style="width:100%">
             <tr>
                <td colspan="4" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fninsertBatch();" />
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="location.reload();<%--OnRadioClick(rbtnew);--%>" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
        
        <table id="autocompleteTable" class="table table-condensed table-bordered data-table" align="center" style="width:90%;display: none; font-family:Book Antiqua">
            <tr style="color:Blue">
                <td align="left"  style="width: 5%; color:Blue; font-weight:bold;">
                    <b>Sr No</b>
                </td>
                <%--<td style="width: 10%;">
                    <b>Batch</b>
                </td>--%>
                <td align="left"  style="width: 10%; color:Blue; font-weight:bold;">
                    <b>Standard</b>
                </td>
                <td align="left"  style="width: 30%; color:Blue; font-weight:bold;">
                    <b>Other Type</b>
                </td>
                <td align="right" style="width: 10%; color:Blue; font-weight:bold;">
                    <b>Amount</b>
                </td>
                <td style="width: 5%; color:Blue; font-weight:bold;">
                    <b>Update</b>
                </td>
                <td style="width: 5%; color:Blue; font-weight:bold;">
                    Delete
                </td>
            </tr>
        </table>
    </div>
    </asp:Content>
