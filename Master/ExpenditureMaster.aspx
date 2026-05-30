<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" 
CodeFile="ExpenditureMaster.aspx.cs" Inherits="Master_ExpenditureMaster"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <script type="text/javascript" language="javascript">
    
    $(document).ready(function()
	{
		$('#txtexpenditurename').focus();
		$('#txtexpenditurecode').bind('keydown', function(e)
		{
			if($('input[name=radiobutton]:checked').val()=="2")
			{
			    if ($('#txtexpenditurecode')[0].value != "") 
				{
					   fnGetExistingExpenditureDetails();
				}
			}
		});
    });
    function fninsertexpendituredetails() 
	{
		var chk=0;
		if($('#chkisselected')[0].checked==true)
		{
			chk=1;
		}
		else
		{
			chk=0;
		}
		if ($('#txtexpenditurename')[0].value == "") 
		{
			jAlert('Please enter expenditure name', 'Information Message', function(r) {
				$('#txtexpenditurename').focus();
			});
			return;
		}
		var ListDetails = [
		//$('#txtcompanyexpensecode')[0].value,
		   $('#txtexpenditurename')[0].value,
		   chk,
		   $('input[name=radiobutton]:checked').val(),
		   $('#hiddenExpenditureCode')[0].value
		   ];
			   
			var jsonText = JSON.stringify({ ilist: ListDetails });
			$.ajax({
				type: "POST",
				data: jsonText,
				url: "ExpenditureMaster.aspx/InsertupdateExpenditureDetails",
				contentType: "application/json; charset=utf-8",
				dataType: "json",
				success: function(msg) 
				{
					if (msg.d != "") {
						if (msg.d != "Error") 
						{
							switch (msg.d) {
								case "150":
									jAlert('Expenditure details already exists.', 'Information Message', function(r) {
									});
									break;
								case "100":
									jAlert('Expenditure details inserted.', 'Information Message', function(r) {
										$('#btnsubmit').prop('disabled', 'disabled');
									});
									break;
								case "50":
									jAlert('Expenditure details updated.', 'Information Message', function(r) {
									});
									break;
								default:
									jAlert('Expenditure details not updated.', 'Information Message', function(r) {
									});
									break;
							}
						}
						else {
							jAlert('Error occured while inserting expenditure details', 'Error Message', function(r) {
							});
							return;
						}
					}
					else {
						jAlert('Operation not executed, contact to administrator..', 'Error Message', function(r) {
						});
						return;
					}
				},
			error: function(msg) 
			{
				jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
				});
				return;
			}
		});
			$('#btnsubmit').prop('disabled', 'disabled');
	}
	function fngetExpenditureName(control) 
	{
		$.ajax({
			type: "POST",
			url: "../MasterPage/Default.aspx/GetExpenditure_NamewithDetails",
			data: "{}",
			contentType: "application/json; charset=utf-8",
			dataType: "json",
			success: function(msg) 
			{
			   $(control).autocomplete({ source: msg.d,
				select: function(event, ui) {
						var loc_array = ui.item.value.split('|');
						$(control)[0].value = LTrim(RTrim(loc_array[1]));
						  $("#txtexpenditurecode")[0].value = LTrim(RTrim(loc_array[0]));                            
						return false;
					}
				 });
			},
			error: function(msg) 
			{
				jAlert('Error Description:'+msg.d, 'Error Message', function(r) {control.focus();
				});
				return;
			}
		});
	}
	function addTableRow(jQtable, msg) 
	{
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
							tds += msg.d[z].ID;
							tds += "</td>";
							break;
						case 2:
							if (msg.d[z].Isselected == true)
								tds += "<td style='width:30%;font-weight:bold; color:Navy' align='center'>";
							else
								tds += "<td style='width:30%;' align='center'>";
							tds += msg.d[z].Name;
							tds += "</td>";
							break;
						case 3:
							tds += "<td style='width:5%; 'align='center' >";
							var Access = '<%= Session["Access"] %>';
							tds += "<a href='#' onclick='Update(" + msg.d[z].ID + ")' class='table-edit'></a>"
							tds += "</td>";
							break;
						case 4:
							if (msg.d[z].Isselected == true)
								tds += "<td style='width:15%;font-weight:bold; color:Navy' align='center'>";
							else
								tds += "<td style='width:15%;' align='center' >";
							if (msg.d[z].ISBN == "1")
								tds += "<p style='color:red'>In-Active</p>"
							else
								tds += "<p style='color:green'>Active</p>"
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
		catch (e) {
			alert(e);
		}
	}
	function fnGetExistingExpenditureDetails() 
	{
		$('#autocompleteTable').show();
		deleteRow('autocompleteTable');
		$.ajax({
			type: "POST",
			url: "ExpenditureMaster.aspx/GetExistingExpenditureDetailsforAddtable",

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
					jAlert('Record not found', 'Information Message', function(r) { $('#txtname').focus(); });
			},
			error: function() {
				jAlert('Loading Error', 'Error Message', function(r) { });
			}
		});
	}
	function Update(Expenditure_Code) 
	{
		$.ajax({
			type: "POST",
			url: "ExpenditureMaster.aspx/GetExistingExpenditureDetails",
			data: "{Expenditure_Code:'" + Expenditure_Code + "'}",
			contentType: "application/json; charset=utf-8",
			dataType: "json",
			success: function(msg) 
			{
				if (msg.d.length > 0) 
				{
					$('#table1').show();
					$('#autocompleteTable').hide();
					AssignvalueTextBoxes(msg.d[0]);
				}
				else
					jAlert('Record not found', 'Information Message', function(r) {
						$('#txtname').focus();
					});
			},
			error: function() 
			{
				jAlert('Loading Error', 'Error Message', function(r) { $('#txtname').focus(); });
			}
		});
	}
	function AssignvalueTextBoxes(item) 
	{
		$('#hiddenExpenditureCode')[0].value = item.ID;
		$('#txtexpenditurecode')[0].value = item.ID;
		$('#txtexpenditurename')[0].value=item.Name;
		$('#chkisselected')[0].value = item.ISBN;
		if (item.ISBN == 1) 
		{
			$('#chkisselected')[0].checked = true;
		}
		else 
		{
			$('#chkisselected')[0].checked = false;
		}
	}
	function OnRadioClick(ratio) 
	{
		$('#hiddenExpenditureCode')[0].value = "";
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
		$('#btnsubmit').prop('disabled', null);           
		if (ratio.value == "2") 
		{
			$('#rbtexisting').attr('checked','checked');
			$('#rbtnew').prop('checked',null);

			$('#btnsubmit')[0].value = "UPDATE";
			fnGetExistingExpenditureDetails("0");
		}
		else
		{
			$('#btnsubmit')[0].value="SUBMIT";
			$('#rbtnew').attr('checked','checked');
			$('#rbtexisting').prop('checked',null);
			
		}
		$('#hiddenExpenditureCode')[0].value = "";
		$('#txtexpenditurecode')[0].value = "";
		$('#txtexpenditurename')[0].value="";
		$('#chkisselected').prop('checked', null);
		$('#txtexpenditurename').focus();
	}
    
    </script>
    <input type="hidden" id="hiddenExpenditureCode" enableviewstate="true" />
<span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
         Master >>Expenditure Master </span>
    <div class="header" style="background-color:#060613;color:FloralWhite;">
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
            name="radiobutton" />&nbsp;&nbsp;ADDITION&nbsp;&nbsp;
        <input type="radio" value="2" id="rbtexisting"
                class="inputRadio" onclick="OnRadioClick(this);" name="radiobutton" />&nbsp;&nbsp;UPDATION
    </div>
    <div class="RightColumn">
        <%--<table class="data-table">
            <tr>
                <td align="center" class="pageheader" colspan="5" valign="middle">
                    <input type="radio" value="1" id="Radio1" checked="checked" class="inputRadio" name="radiobutton"
                        onclick="OnRadioClick(this);" />&nbsp;&nbsp;ADDITION&nbsp&nbsp<input type="radio"
                            value="2" id="Radio2" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp;UPDATION
                </td>
            </tr>
        </table>--%>
        <table class="table table-striped table-condensed" id="table1" style="width:100%">
            <%--<tr>
                <td colspan="2" class="pageheader">
                    Expenditure Details
                </td>
            </tr>--%>
            <tr>
                <td class="col-sm-2" align="right" style="width: 25%;">
                      Code
                </td>
                <td style="width: 40%;">
                    <input id="txtexpenditurecode"  
                        class="form-control input-sm" style="width: 20%;" value="00" disabled="disabled" readonly="readonly" />
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 25%;">
                     Name
                </td>
                <td>
                    <input id="txtexpenditurename" class="form-control input-sm"  
                        style="width: 40%; text-transform:uppercase;" onKeyPress="return ValidateAlpha(event);"/>
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 25%;">
                    Is Cancel Expenditure 
                </td>
                <td align="left">
                    <input type="checkbox" id="chkisselected" name="cancelexpenditure" value="0" />
                </td>
            </tr>
           <%-- </table>
            <table class="data-table">--%>
            <tr>
                <td align="center" colspan="4">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fninsertexpendituredetails();" /> 
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(rbtnew);" /> 
                    <input class="button" id="Button1" value="Exit" type="button"style="background-color:lightgrey" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="table table-condensed table-bordered data-table" style="width: 100%; font-size:15px; text-transform:uppercase; display: none;">
            <tr>
                <td style="width: 5%;" align="center">
                    Sr No
                </td>
                <td style="width: 5%;" align="center">
                    Code
                </td>
                <td style="width: 30%;" align="center">
                    Expenditure Name
                </td>
                <td style="width: 5%;" align="center">
                    Update
                </td>
                <td style="width: 10%;" align="center">
                    Status
                </td>
            </tr>
        </table>
     </div>
</asp:Content>

