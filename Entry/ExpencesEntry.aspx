<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="ExpencesEntry.aspx.cs" Inherits="Entry_ExpencesEntry" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" language="javascript">
    
    $(document).ready(function() {
        $('#txtDate')[0].value = fngetDate();
        $('#txtExpencesType').focus();
		$('#autocompleteTable').hide();
		$(document).bind('Keydown', function(e) 
		{
			if ($('input[name=radiobutton]:checked').val() == "2") 
			{
				if ($('#txtExpencesId')[0].value != "") {
					fnGetExistingExpencesDetails();
				}
			}
		});
		$("#trchkdetails2").hide();
		$("#trchkdetails1").hide();
		$('#txtExpencesType').bind('keydown', function(e) 
		{
			if ($('#txtExpencesType')[0].value != "") {
				if ($('#txtExpencesType')[0].value.length >= 1) {
					fnGetExistingExpenditureDetails($('#txtExpencesType'));
				}
			}
		});
		$("#txtDate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });

		$("#txtDate").click(function() 
		{
			return validateDate($("#txtdate")[0].value, "#txtdate");
		});
		$("#txtDate").blur(function() 
		{
			if ($("#txtDate")[0].value != "")
				return validateDate($("#txtDate")[0].value, "#txtDate");
			else
				$("#txtDate").focus();
		});

	});
function validateDate(FromDate, FieldName) {
    if (FromDate != "") {
        var filter = new RegExp("(0[123456789]|10|11|12|13|14|15|16|17|18|19|20|21|22|23|24|25|26|27|28|29|30|31)([/])(0[123456789]|10|11|12)([/])([1-2][0-9][0-9][0-9])");
        if (filter.test(FromDate)) {

        }
        else {
            jAlert('Please Enter valid date', 'Enter Valid Date', function (r) {
                $(FieldName)[0].value = "";
                $(FieldName).focus();
            });
        }
    }
}
	function fnGetExistingExpenditureDetails(control) 
	{
//		$('#autocompleteTable').show();
		$.ajax({
			type: "POST",
			url: "ExpencesEntry.aspx/GetExpenditureDetails",
			data: "{expences:'" + $('#txtExpencesType')[0].value + "'}",
			contentType: "application/json; charset=utf-8",
			dataType: "json",
			success: function(msg) 
			{
			$('#txtExpencesType').autocomplete({ source: msg.d, selectFirst: true,
				select: function(event, ui) {
				var loc_array = ui.item.value.split('|');
				   // $('#txtExpencesId')[0].value = LTrim(RTrim(loc_array[0]));
					$('#txtExpencesType')[0].value = LTrim(RTrim(loc_array[1]));
					return false;
				}
			});
			},
			error: function() 
			{
				jAlert('Loading Error', 'Error Message', function(r) { });
			}
		});
	}
	function fnInsertExpencesDetails() {
	    debugger;
	    $('#hiddennumber')[0].value = "";
	    NumberToWordsss($('#txtAmount')[0].value);
		var ExpenceVal;
		if (document.getElementById('RadioCash').checked == true) {
			ExpenceVal = "Cash";
			document.getElementById('RadioCheque').checked = false;
		}
		else {
			ExpenceVal = "Cheque";
			document.getElementById('RadioCash').checked = false;
		}

		var chk = 1;
		if ($('#txtExpencesType')[0].value == "") {
			jAlert('Please enter Expences Type', 'Information Message', function(r) {
			$('#txtExpencesType').focus();
			});
			return;
		}
		if ($('#txtAmount')[0].value == "" || parseFloat($('#txtAmount')[0].value) == "0.00") {
			jAlert('Please enter Amount', 'Information Message', function(r) {
			$('#txtAmount').focus();
			});
			return;

           }

            if ($('input[name=radiobuttonPaymentType]:checked').val() == "2") {
               if ($('#txtChequeNo')[0].value == "0" || $('#txtChequeNo')[0].value == "") {
                   jAlert('Please enter cheque No', 'Information Message', function (r) {
                       $('#txtChequeNo').focus();
                   });
                   return;
               }
           }

			var ListDetails = [
			 $('#txtExpencesId')[0].value,
			 $('#txtDate')[0].value,
			 $('#txtExpencesType')[0].value,
			 $('#txtAmount')[0].value,
			 $('input[name=radiobuttonPaymentType]:checked').val(),
			 $('#txtWho')[0].value,
			 $('#txtBankName')[0].value,
			 $('#txtBranchName')[0].value,
			 $('#txtChequeNo')[0].value,
			 chk,
			 $('input[name=radiobutton]:checked').val(),
			 $('#txtDescription')[0].value   
			];

            var jsonText = JSON.stringify({ ilist: ListDetails });

            $.ajax({
                type: "POST",
                data: jsonText,
                url: "ExpencesEntry.aspx/InsertupdateExpencesDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            switch (msg.d) {
                                case "150":
                                    jAlert('Expences details already exists.', 'Information Message', function (r) {
                                        $('#btnSubmit').prop('disabled', null);
                                        $('#txtExpencesType').focus();
                                    });
                                    break;

                                case "50":
                                    jAlert('Expences details updated.', 'Information Message', function (r) {
                                        $('#btnSubmit').prop('disabled', true);
                                        //                                   clear();
                                    });
                                    break;
                                default:
                                    jAlert('Operation Completed Successfully.', 'Information Message', function (r) {
                                        $('#btnSubmit').prop('disabled', true);


                                        //                                      clear();
                                    });
                                    break;
                            }
                        }
                        else {
                            jAlert('Error occured while inserting Expences details', 'Error Message', function (r) {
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
                }
            });
            $('#btnSubmit').prop('disabled', 'disabled');

        }
	function fnGetExistingExpencesDetails() 
	{
		$('#autocompleteTable').show();
		$.ajax({
			type: "POST",
			url: "ExpencesEntry.aspx/GetExistingExpencesDetailsForAddTables",
			data: "",
			contentType: "application/json; charset=utf-8",
			dataType: "json",
			success: function(msg) 
			{
				if (msg.d.length > 0) {
					$('#table1').hide();
					$('#autocompleteTable').show();
					addTableRow('#autocompleteTable', msg);
				}
				else
					jAlert('Record not found', 'Information Message', function(r) { $('#txtExpencesType').focus(); });
			},
			error: function() 
			{
				jAlert('Loading Error', 'Error Message', function(r) { });
			}
		});
	}
	function Update(expencesId) 
	{
		$.ajax({
			type: "POST",
			url: "ExpencesEntry.aspx/GetExistingExpencesDetails",
			data: "{expencesId:'" + expencesId + "'}",
			contentType: "application/json; charset=utf-8",
			dataType: "json",
			success: function(msg) 
			{   
			    if(msg.d != "" || msg.d !=null)
			    {
				    if (msg.d.length > 0) 
				    {
					    $('#table1').show();
					    $('#autocompleteTable').hide();
					    AssignvalueTextBoxes(msg.d[0]);
				    }
				}
				else
					jAlert('Record not found', 'Information Message', function(r) 
					{
						$('#txtExpencesType').focus();
					});
			},
			error: function() {
			jAlert('Loading Error', 'Error Message', function(r) { $('#txtExpencesType').focus(); });
			}
		});
	}
	function AssignvalueTextBoxes(item) 
	{
		$('#hiddenExpencesMasterCode')[0].value = item.ID;
		$('#txtExpencesId')[0].value = item.ID;
		$('#txtDate')[0].value = item.Date;
		$('#txtExpencesType')[0].value = item.DayStatus;
		$('#txtAmount')[0].value = item.Amount;
		
		$('#txtDescription')[0].value = item.Author;
		if (item.AmountToPay == 1)
		{
			$('#RadioCash').prop("checked", true);
			$("#trchkdetails2").hide();
		    $("#trchkdetails1").hide();
		}
		else
		{
			$('#RadioCheque').prop("checked", true);
			$("#trchkdetails2").show();
		    $("#trchkdetails1").show();
			$('#txtBankName')[0].value = item.BankName;
			$('#txtBranchName')[0].value = item.BranchName;
			$('#txtChequeNo')[0].value = item.cheque;
		}
		$('#txtWho')[0].value = item.Email;
		$('#cbIsActive')[0].value = item.isbounced;
		if (item.isbounced == 1) 
		{
			$('#cbIsActive')[0].checked = true;
		}
		else
		{
			$('#cbIsActive')[0].checked = false;
		}
$('#txtAmount').focus();

	}
	function addTableRow(jQtable, msg) 
	{
		var table = document.getElementById(jQtable.replace('#', ''));
		jQtable = $(jQtable);

		for (var z = 0; z < msg.d.length; z++) 
		{
			var count = table.rows.length;
			jQtable.each(function() 
			{
				var $table = $(this);
				var n = $('tr:last td', this).length + 1;
				var tds;
				if (((count) % 2) === 0)
					tds = "<tr class='odd'>";
				else
					tds = "<tr class='even'>";

				for (var i = 0; i < n; i++) 
				{
					switch (i) 
					{
						case 0:
							if (msg.d[z].Isselected == true)
								tds += "<td style='width:5%;font-weight:bold; color:Navy' align='center'>";
							else
								tds += "<td style='width:5%;' align='center'>";
							tds += count;
							tds += "</td>";
							break;
						case 1:
							if (msg.d[z].Isselected == true)
								tds += "<td style='width:5%;font-weight:bold; color:Navy' align='center'>";
							else
								tds += "<td style='width:5%;' align='center'>";
							tds += msg.d[z].Date; //business entities of ID
							tds += "</td>";
							break;
						case 2:
							if (msg.d[z].Isselected == true)
								tds += "<td style='width:20%;font-weight:bold; color:Navy' align='left'>";
							else
								tds += "<td style='width:20%;'>";
							tds += msg.d[z].DayStatus.toUpperCase();
							tds += "</td>";
							break;
						case 3:
							if (msg.d[z].Isselected == true)
								tds += "<td style='width:8%;font-weight:bold; color:Navy' align='center'>";
							else
								tds += "<td style='width:8%; 'align='center'>";
							tds += msg.d[z].Amount + ".00";
							tds += "</td>";
							break;
						case 4:
							if (msg.d[z].Isselected == true)
							    tds += "<td style='width:15%;font-weight:bold; color:Navy' align='left'>";
							else
								tds += "<td style='width:15%;'>";
							tds += msg.d[z].Email.toUpperCase();
							tds += "</td>";
							break;
						case 5:
							if (msg.d[z].Isselected == true)
							    tds += "<td style='width:15%;font-weight:bold; color:Navy' align='left'>";
							else
								tds += "<td style='width:15%;'>";
							tds += msg.d[z].Author.toUpperCase();
					 
							tds += "</td>";
							break;
						case 6:
							tds += "<td style='width:5%; 'align='center' >";
							var Access = '<%= Session["Access"] %>';
							tds += "<a href='#' onclick='Update(" + msg.d[z].ID + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"

							tds += "</td>";
							break;
					}
				}
				tds += '</tr>';

				if ($('tbody', this).length > 0) 
				{
					$('tbody', this).append(tds);
				}
				else 
				{
					$(this).append(tds);
				}
			});
		}
	}
	function deleteRow(tableID) 
	{
		try 
		{
			var table = document.getElementById(tableID);
			var rowCount = table.rows.length;

			for (var i = 1; i < rowCount; i++) {
				var row = table.rows[i];

				table.deleteRow(i);
				rowCount--;
				i--;
			}
		}
		catch (e) 
		{
			alert(e);
		}
	}
	function OnRadioClick(ratio) 
	{
		$("#trchkdetails2").hide();
		   $("#trchkdetails1").hide();
	    $('#txtDate')[0].value = fngetDate();
	    $('#autocompleteTable').hide();
	    $('#btnSubmit').prop('disabled', null);
		deleteRow("autocompleteTable");
		$('#hiddenExpencesMasterCode')[0].value = "";
		$('#table1 input:text').each(function(index)
		{
			var textbox = $(this)[0];
			textbox.value = "";
		});
		$('#table1 input:text').each(function(index) 
		{
			var textbox = $(this)[0];
			textbox.value = "";
		});
		$('#table1').show();
		$('#autocompleteTable').hide();
		$('#btnSubmit').prop('disabled', null);
		if (ratio.value == "2") 
		{
			$('#rbtexisting').attr('checked', 'checked');
			$('#rbtnew').prop('checked', null);
			$('#btnSubmit')[0].value = "Update";
			fnGetExistingExpencesDetails ("0");
		}
		else 
		{
			$('#btnSubmit')[0].value = "Submit";
			$('#rbtnew').attr('checked', 'checked');
			$('#rbtexisting').prop('checked', null);
			$('#autocompleteTable').hide();
			$('#txtExpencesType').focus();
		}
		clear();
	}
	function clear() 
	{
		$("#trchkdetails2").hide();
		$("#trchkdetails1").hide();
		$('#hiddenExpencesMasterCode')[0].value = "";
		$('#txtExpencesId')[0].value = "";
		$('#txtExpencesType')[0].value = "";
		$('#RadioCash').prop('checked', true);
		$('#txtAmount')[0].value = "0.00";
		$('#txtWho')[0].value = "";
		$('#txtBankName')[0].value = "";
		$('#txtBranchName')[0].value = "";
		$('#txtDescription')[0].value = "";
		$('#txtChequeNo')[0].value = "00";
		$('#cbIsActive').prop('checked', false);
		$('#txtExpencesType').focus();
		$('#txtDate')[0].value = fngetDate();
	}
	function fnPaymentMode(control)
	{
		if(control.value=="1")
		{
		    $("#trchkdetails2").hide();
		    $("#trchkdetails1").hide();
			$('#txtBankName')[0].value = "";
			$('#txtBranchName')[0].value = "";
			$('#txtChequeNo')[0].value = "0";
		}
		else
		{
		    $("#trchkdetails2").show();
		    $("#trchkdetails1").show();
			$('#txtBankName')[0].value = "";
			$('#txtBranchName')[0].value = "";
			$('#txtChequeNo')[0].value = "0";
		}
	}


	function display() {
	    debugger;
	  $.ajax({
			type: "POST",
			url: "ExpencesEntry.aspx/viewfile",
			data: "{number:'" + $('#hiddennumber')[0].value + "'}",
			contentType: "application/json; charset=utf-8",
			dataType: "json",
			success: function(msg){
			    window.open('../reports/ReportViewer.aspx?FileName=Expenceentry.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
	        },
	        error: function () {
	        }

	    });
	}


//	$('#txtAmount').focusout(function (e) 
//	{
//             debugger;
//			if ($('#txtAmount')[0].value != "") {
//				if ($('#txtAmount')[0].value.length >= 1) {
//					NumberToWordsss($('#txtAmount'));
//				}
//			}
//		});


		function NumberToWordsss(control) {
		    debugger;
		    $.ajax({
		        type: "POST",
		        url: "ExpencesEntry.aspx/NumberToWords",
		        data: "{number:'" + control.value + "'}",
		        contentType: "application/json; charset=utf-8",
		        dataType: "json",
		        success: function (msg) {
		            debugger;
		            $('#hiddennumber')[0].value = msg.d;
		        },
		        error: function () {
		        }
		    });
		}

    
    </script>
  <input type="text" id="hiddennumber" enableviewstate="true" />
    <input type="hidden" id="hiddenExpencesMasterCode" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
           Entry >> Expenses Entry </span>
    <div class="header" style="background-color: #060613; color: FloralWhite;">
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
            name="radiobutton" />&nbsp;&nbsp;ADDITION
        <input type="radio" value="2" id="rbtexisting" class="inputRadio" onclick="OnRadioClick(this);"
            name="radiobutton" />&nbsp;&nbsp;UPDATION
    </div>
    <table class="data-table" id="table1">
        <tr>
            <td class="col-sm-2" align="right" style="width: 28%;">
                Expences Id:
            </td>
            <td style="width: 30%; text-align: left;">
                <input id="txtExpencesId" onfocus="DoFocus(this);" class="form-control input-sm"
                    type="text" style="width: 145px;" readonly="readonly" disabled="disabled" />
            </td>
            <td class="col-sm-2" align="right" style="width: 15%;">
                Expences Date:
            </td>
            <td>
                <input id="txtDate" type="text" style="width: 145px; text-transform: uppercase;"
                    readonly="readonly" />
            </td>
        </tr>
        <tr>
            <td class="col-sm-2" align="right" style="width: 28%;">
                Expences Type:
            </td>
            <td style="width: 30%; text-align: left;">
                <input id="txtExpencesType" class="form-control input-sm" type="text" style="width: 250px;
                    text-transform: uppercase;" onkeypress="return ValidateAlpha(event);" />
            </td>
            <td class="col-sm-2" align="right" style="width: 15%;">
                Amount:
            </td>
            <td>
                <input id="txtAmount" value="0.00" type="text" style="width: 145px; 
                    class="form-control input-sm" onkeydown="fnNumericvalidation(this);" onblur="NumberToWordsss(this);" />
            </td>
        </tr>
        <tr>
            <td class="col-sm-2" align="right" style="width: 28%;">
                Description:
            </td>
            <td style="width: 22%; text-align: left;" colspan="3">
                <input id="txtDescription" class="form-control input-sm" type="text" style="width: 250px;
                    text-transform: uppercase;" onkeypress="return ValidateAlpha(event);" />
            </td>
        </tr>
        <tr>
            <td class="col-sm-2" align="right" style="width: 28%;">
                Payment Type:
            </td>
            <td style="width: 30%; text-align: left;">
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <input class="Label" type="radio" value="1" id="RadioCash" checked="checked" onclick="fnPaymentMode(this)"
                    name="radiobuttonPaymentType" />Cash &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <input class="Label" type="radio" value="2" id="RadioCheque" onclick="fnPaymentMode(this)"
                    name="radiobuttonPaymentType" />Cheque
            </td>
            <td style="width: 22%;" class="col-sm-2" align="right">
                Who?:
            </td>
            <td>
                <input id="txtWho" class="form-control input-sm" type="text" style="width: 145px;"
                    onkeypress="return ValidateAlpha(event);" />
            </td>
        </tr>
        <tr id="trchkdetails1">
            <td class="col-sm-2" align="right" style="width: 28%;">
                Bank Name:
            </td>
            <td style="width: 30%; text-align: left;">
                <input id="txtBankName" class="form-control input-sm" type="text" style="width: 145px;"
                    onkeypress="return ValidateAlpha(event);" />
            </td>
            <td class="col-sm-2" align="right" style="width: 22%;">
                Branch Name:
            </td>
            <td>
                <input id="txtBranchName" class="form-control input-sm" type="text" style="width: 145px;"
                    onkeypress="return ValidateAlpha(event);" />
            </td>
        </tr>
        <tr id="trchkdetails2">
            <td class="col-sm-2" align="right" style="width: 28%;">
                Cheque No:
            </td>
            <td style="width: 30%; text-align: left;">
                <input id="txtChequeNo" class="form-control input-sm" type="text" style="width: 145px;"
                    maxlength="6" value="00" onkeydown="fnNumericvalidation(this);" />
            </td>
            <td style="width: 22%; text-align: left;">
            </td>
            <td style="width: 22%; text-align: left;">
                <input type="checkbox" id="cbIsActive" name="chkStatus" value="1" style="display: none"
                    checked />
            </td>
        </tr>
        <tr>
            <td align="left" style="width: 28%;">
            </td>
            <td style="width: 30%;">
            </td>
            <td align="left" style="width: 24%;">
            </td>
            <td style="width: 52%;">
            </td>
        </tr>
        <tr>
            <td colspan="4" align="center">
                <input class="button btn-primary" id="btnSubmit" type="button" value="Submit" onclick="fnInsertExpencesDetails()" />&nbsp;
                <input class="button btn-danger" id="btnClear" type="button" value="Clear" onclick="OnRadioClick(rbtnew);" />&nbsp;
                <input class="button" id="btnUpdate" type="button"style="background-color:lightgrey" value="Exit" onclick="location.href='../Home/HomPg.aspx'" />
                <input class="button" id="btndisplay" type="button"style="background-color:blue" value="Generate" onclick="display();" />
            </td>
        </tr>
    </table>
    <table id="autocompleteTable" class="data-table" style="width: auto; display: none;">
        <tr>
            <td style="width: 5%;" align="center">
                Sr No
            </td>
            <td style="width: 5%;" align="center">
                Date
            </td>
            <td style="width: 10%;" align="center">
                EXPENCES TYPE
            </td>
            <td style="width: 8%;" align="center">
                AMOUNT
            </td>
            <td style="width: 15%;" align="center">
                WHO ?
            </td>
            <td style="width: 15%;" align="center">
                DESCRIPTION
            </td>
            <td style="width: 5%;" align="center">
                UPDATE
            </td>
        </tr>
    </table>
</asp:Content>
