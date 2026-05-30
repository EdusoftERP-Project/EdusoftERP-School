<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" 
CodeFile="CharitableMaster.aspx.cs" Inherits="Master_CharitableMaster"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

 <script type="text/javascript" language="javascript">
 
    $(document).ready(function()
    {
        $('#ddlbatch').bind('change', function() 
		{
			deleteRow('autocompleteTable');
			if ($(this).val() != "0") 
			{
				fngetStandard($('#ddlbatch option:selected').text());
			}
		});
		fngetbatchcode($('input[name=radiobutton]:checked').val());
		$('#ddlbatchcode').bind('change', function()
		{   
			deleteRow('autocompleteTable');
			if ($(this).val() != "0") 
			{
			   fnGetExistingDetails("0");
			}
		});
        $('#ddlbatch').focus();
    });
	function OnRadioClick(ratio)
	{
		deleteRow('autocompleteTable');
		var Access = '<%= Session["Access"] %>';
		if(Access.toLowerCase()=="f" || Access.toLowerCase()=="m")
		$('#btnsubmit').prop('disabled',null);                    
		$('#txttotalfee')[0].innerHTML="";    
		$('#ddlclass').get(0).options.length=0;
		$('#ddlbatch').val("0");
        $('#ddlclass').get(0).options[0] = new Option("Select", "0");
		$('#table1 input:text').each(function(index)
		{
			var textbox = $(this)[0];
			if (textbox.alt == "")
				textbox.value = "";
			else
				textbox.value = "0.00";
		});
		$('#btnsubmit').show();
		if (ratio.value == "2")
		{
			$('#table1').hide();
			$('#table2').show();
			$('#btnsubmit').hide();
			$('#ddlbatchcode').focus();
			$('#ddlbatchcode').val("0");
			$('#rbtexisting').attr('checked','checked');
			$('#rbtnew').prop('checked',null);         
			$('#btnsubmit')[0].value="Update";           
			fngetbatchcode($('input[name=radiobutton]:checked').val());
		}
		else
		{           
			$('#btnsubmit')[0].value="Submit";
			$('#rbtnew').attr('checked','checked');
			$('#rbtexisting').prop('checked',null);  
			$('#table1').show();
			$('#btnsubmit').show();
			$('#ddlbatch').val("0");
			$('#table2').hide();
			$('#autocompleteTable').hide();
			$('#btnsubmit').prop('disabled',null);
			clear();
		}  
	}
	function clear()
	{
	    $('#txtcomputerfee')[0].value ="0.00";
        $('#txtcalenderfee')[0].value ="0.00";
        $('#txtsports')[0].value ="0.00";
        $('#txtactivities')[0].value ="0.00";
        $('#txtotherfee')[0].value ="0.00";
        $('#txtdevelopment')[0].value ="0.00";
        $('#txtbook')[0].value ="0.00";
        $('#txtkarate')[0].value ="0.00";
        $('#txtcharges')[0].value ="0.00";
	}
	function fninsertBatch() 
	{
		if($('#ddlbatch option:selected').val() =="0")
		{
		    jAlert('Please select Section', 'Information Message', function (r) 
			{
				$('#ddlbatch').focus();
			});
			return;
		}
		if($('#ddlclass option:selected').text() =="")
		{
			jAlert('Please select standard', 'Information Message', function(r)
			{
				$('#txtClass').focus();
			});
			return;
		}
		var ListDetails = [
			LTrim(RTrim($('#ddlbatch option:selected').val())),
			$('#ddlclass option:selected').text(), 
			$('#txtcomputerfee')[0].value,//2
			$('#txtcalenderfee')[0].value, 
			$('#txtsports')[0].value,
			$('input[name=radiobutton]:checked').val(),//5
			$('#txtactivities')[0].value,  
			$('#txtotherfee')[0].value,
			$('#txtdevelopment')[0].value,//8
			$('#txtbook')[0].value,
			$('#txtkarate')[0].value,//10
			$('#hiddenBatchID')[0].value,
			$('#txttotalfee')[0].innerHTML,
			$('#txtcharges')[0].value
		   ];
		$('#btnsubmit').prop('disabled','disabled');  
		var jsonText = JSON.stringify({ ilist: ListDetails });
		$.ajax({
			type: "POST",
			data: jsonText,
			url: "CharitableMaster.aspx/InsertupdateBatchDetails",
			contentType: "application/json; charset=utf-8",
			dataType: "json",
			success: function(msg) 
			{
				if (msg.d != "") 
				{
					if (msg.d != "Error") 
					{
						switch (msg.d) 
						{
							case "150":
								jAlert('Charitable fee details already exists.','Information Message', function(r)
								{
									$('#btnsubmit').prop('disabled',null);
									$('#ddlbatch').focus();
								});
								break;
							case "100":
								jAlert('Charitable fee details inserted.', 'Information Message', function(r) 
								{
									$('#btnsubmit').prop('disabled','disabled');
								});
								break;
							case "456":
								jAlert('&nbsp;Charitable fee cannot be updated.\n&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Admission had taken', 'Information Message', function(r)
								{                                    
									$('#btnsubmit').prop('disabled','disabled');
								});
								break;   
							case "50":
								jAlert('Charitable fee details updated.', 'Information Message', function(r)
								{                                    
									$('#btnsubmit').prop('disabled','disabled');
								});
								break;
							case "80":
								jAlert('Charitable fee details not updated.', 'Information Message', function(r)
								{                                    
									$('#btnsubmit').prop('disabled',null);
								});
								break;
						}
					}
					else 
					{
						jAlert('Error occured while inserting Charitable fee details ', 'Error Message', function(r) 
						{
						});
						return;
					}
				}
				else 
				{
					jAlert('Operation not executed, contact to administrator..', 'Error Message', function(r) 
					{
					});
					return;
				}
			},
			error: function(msg) 
			{
				jAlert('Error Description:' + msg.d, 'Error Message', function(r) 
				{
				});                    
				return;
			}
		});
		
	}
	function fnGetExistingDetails(ID) 
	{
		$.ajax({
			type: "POST",
			url: "CharitableMaster.aspx/GetExistingBatchDetails",
			data: "{ID:'" + ID+ "',batchcode:'" + $('#ddlbatchcode option:selected').val() + "'}",
			contentType: "application/json; charset=utf-8",
			dataType: "json",
			success: function(msg) 
			{
				if (msg.d.length > 0)
				{
					if(ID=="0")
					{
						deleteRow('autocompleteTable');
					   $('#autocompleteTable').show();   
					   addTableRow('#autocompleteTable',msg);
					   $('#btnsubmit').hide();
					}
					else
					{
						 deleteRow('autocompleteTable');
						$('#autocompleteTable').hide();
						AssignvalueTextBoxes(msg.d[0]);
						
					} 
				} 
				else 
				{
					jAlert('Record not found', 'Information Message', function(r) { $('#ddlbatch').focus(); });
				}
			},
			error: function()
			{
				jAlert('Loading Error', 'Error Message', function(r) { $('#ddlbatch').focus(); }); 
			}
		});
	}
	function AssignvalueTextBoxes(item) 
	{
		$('#hiddenBatchID')[0].value=item.ID;
		$('#ddlbatch')[0].value=item.BatchCode;
		$('#txtcomputerfee')[0].value=item.ComputerFee;
		$('#txtcalenderfee')[0].value=item.calenderfee;
		$('#txtsports')[0].value=item.sports;
		$('#txtactivities')[0].value=item.AdditionalFee;
		$('#txtotherfee')[0].value = item.OtherFee;           
		$('#txttotalfee')[0].innerHTML  =item.TotalFee;
		$('#txtdevelopment')[0].value=item.Schoolfund;  
		$('#txtbook')[0].value=item.bookfees;
		$('#txtkarate')[0].value=item.IDCardFee;
		$('#txtcharges')[0].value = item.TermFee;
		$('#txtcomputerfee').focus();        
		$('#ddlclass').children('option').remove();
        $("#ddlclass").append("<option>" + (item.BatchFor) + "</option>");
		$('#btnsubmit').show(); 
	}
	function addTableRow(jQtable, msg)
	{
		var table = document.getElementById(jQtable.replace('#', ''));
		jQtable = $(jQtable);

		for(var z=0;z< msg.d.length;z++)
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
							tds += "<td style='width:5%;'align='left'>";
							tds += count;
							tds += "</td>";
							break;
						case 1:
							tds += "<td style='width:5%;'align='left' >";
							tds += msg.d[z].BatchCode;
							tds += "</td>";
							break;
						case 2:
							tds += "<td style='width:20%;'align='left' >";
							tds += msg.d[z].BatchFor;
							tds += "</td>";
							break;
						case 3:
							tds += "<td style='width:5%;'align='center' >";
							var Access = '<%= Session["Access"] %>';
							if (Access.toLowerCase() == "f")
								tds += "<a href='#' onclick='Update(" + msg.d[z].ID + ")' class='table-edit'></a>"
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
	function Update(ID) 
	{
		$.ajax({
			type: "POST",
			url: "CharitableMaster.aspx/GetExistingBatchDetails",
			data: "{ID:'" + ID + "',batchcode:'" + $('#ddlbatchcode option:selected').val() + "'}",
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
				}
				else
					jAlert('Record not found', 'Information Message', function(r) {
					});
			},
			error: function() {
				jAlert('Loading Error', 'Error Message', function(r) { $('#ddlbatchcode').focus(); });
			}
		});
	}
	function deleteRow(tableID) 
	{
		try 
		{
			var table = document.getElementById(tableID);
			var rowCount = table.rows.length;
			for (var i = 1; i < rowCount; i++)
			{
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
	function ValidateAlpha(evt)
	{
		var keyCode = (evt.which) ? evt.which : evt.keyCode
		if ((keyCode < 65 || keyCode > 90) && (keyCode < 97 || keyCode > 123) && keyCode != 32)
		 
		return false;
			return true;
	}
	function onblurCalculation(fld) 
	{
//		fld.className = 'normalfld';
		var totalamount;
		totalamount = parseFloat($('#txtcomputerfee')[0].value) + parseFloat($('#txtcalenderfee')[0].value) +
					   parseFloat($('#txtsports')[0].value) +parseFloat($('#txtactivities')[0].value) +
						parseFloat($('#txtotherfee')[0].value) +parseFloat($('#txtdevelopment')[0].value) +
					   parseFloat($('#txtbook')[0].value)  + parseFloat($('#txtkarate')[0].value) +
					   parseFloat($('#txtcharges')[0].value);

		$('#txttotalfee')[0].innerHTML = parseFloat(totalamount);
		if ($('#txttotalfee')[0].innerHTML.indexOf('.') == -1) 
		{
			$('#txttotalfee')[0].innerHTML = totalamount + ".00";
		}
	}
 </script>

    <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
       Master >> Charitable Master </span>
    <div class="header" style="background-color:#D6E5F5;color:#050D14;">
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
            onclick="OnRadioClick(this);" />&nbsp;&nbsp;ADDITION&nbsp;&nbsp;<input type="radio" value="2"
                id="rbtexisting" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp;UPDATION
    </div>
    <div class="form">
        <table class="table table-striped table-condensed" width="100%" id="table1">
            <%--<tr>
                <td colspan="5">
                </td>
            </tr>--%>
            <tr>
                <td align="right" class="col-sm-2" style="width:30%">
                    Section
                </td>
                <td colspan="3">
                    <select id="ddlbatch" style="width: 150px;text-align:right;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td align="right" class="col-sm-2" style="width:30%">
                    Class Name
                </td>
                <td colspan="3">
                    <select id="ddlclass" style="width: 150px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
            <td align="right" class="col-sm-2" style="width:30%">
                    I.T(L.B.F)
                </td>
                <td>
                    <input id="txtcomputerfee" value="0.00"  onblur="onblurCalculation(this);"
                        class="form-control input-sm" style="text-align:left;width: 150px;" onkeydown="fnNumericvalidation(this);"/>
                </td>
                <td class="col-sm-2" align="right" style="width: 213px">
                    Material Charge </td>
                <td>
                    <input id="txtcalenderfee" value="0.00"  onblur="onblurCalculation(this);"
                        class="form-control input-sm" style="text-align:left;width: 150px;" onkeydown="fnNumericvalidation(this);"/>
                </td>
            </tr>
            <tr>
            <td align="right" class="col-sm-2" style="width:30%">
                    Sports
                </td>
                <td>
                    <input id="txtsports" value="0.00"  onblur="onblurCalculation(this);"
                        class="form-control input-sm" style="text-align:left;width: 150px;" onkeydown="fnNumericvalidation(this);"/>
                </td>
                <td class="col-sm-2" align="right" style="width: 213px">
                    School Activities</td>
                <td>
                    <input id="txtactivities" value="0.00"  onblur="onblurCalculation(this);"
                        class="form-control input-sm" style="text-align:left;width: 150px;" onkeydown="fnNumericvalidation(this);"/>
                </td>
            </tr>
            
            <tr>
                <td align="right" class="col-sm-2" style="width:30%">
                    Other Fee
                </td>
                <td>
                    <input id="txtotherfee" value="0.00"  onblur="onblurCalculation(this);"
                        class="form-control input-sm" style="text-align:left;width: 150px;" onkeydown="fnNumericvalidation(this);"/>
                </td>
                <td class="col-sm-2" align="right" style="width: 213px">
                    School Development Fund
                </td>
                <td>
                    <input id="txtdevelopment" value="0.00"  onblur="onblurCalculation(this);"
                        class="form-control input-sm" style="text-align:left;width: 150px;" onkeydown="fnNumericvalidation(this);"/>
                </td>
            </tr>
            <tr>
                <td align="right" class="col-sm-2" style="width:30%">
                    Book Fee</td>
                <td>
                    <input id="txtbook" value="0.00"  onblur="onblurCalculation(this);"
                        class="form-control input-sm" style="text-align:left;width: 150px;" onkeydown="fnNumericvalidation(this);"/>
                </td>
                <td class="col-sm-2" align="right" style="width: 213px">
                    Karate
                </td>
                <td>
                    <input id="txtkarate" value="0.00"  onblur="onblurCalculation(this);"
                        class="form-control input-sm" style="text-align:left;width: 150px;" onkeydown="fnNumericvalidation(this);"/>
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" style="width:30%" align="right">
                    Other Charges</td>
                <td colspan="3">
                    <input id="txtcharges" value="0.00"  onblur="onblurCalculation(this);"
                        class="form-control input-sm" style="text-align:left;width: 150px;" onkeydown="fnNumericvalidation(this);"/>
                </td>
            </tr>
             <tr>
             <td align="right" class="col-sm-2" style="width:30%" font-size:large">TOTAL AMOUNT</td>
             <td id="txttotalfee" class="Label" 
                     style="color:Black;font-size:large; width: 225px;"></td>
             </tr>
           </table>
           <table class="table table-striped table-condensed" style="width: 100%; display: none;" id="table2">
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    Section&nbsp;&nbsp;
                </td>
                <td>
                   <select id="ddlbatchcode" style="width: 150px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
        </table>
           <table style="width: 100%;" class="table table-striped table-condensed" id="tblbutton">
            <tr>
                <td colspan="4" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fninsertBatch();" />
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(rbtnew);" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
                
            </tr>
        </table>
        <table id="autocompleteTable" class="table table-condensed table-bordered data-table" align="center" style="width:80%; display: none;">
            <tr>
                <td style="width: 5%;" align="center">
                    <b>Sr No</b>
                </td>
                <td style="width: 10%;" align="center">
                    <b>Section </b>
                </td>
                <td style="width: 25%;" align="center">
                    <b>Standard</b>
                </td>
                <td style="width: 5%;" align="center">
                    <b>Update</b>
                </td>
            </tr>
        </table>
    </div>
</asp:Content>

