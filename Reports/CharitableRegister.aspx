<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" 
CodeFile="CharitableRegister.aspx.cs" Inherits="Reports_CharitableRegister"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <script type="text/javascript" language="javascript">
    $(document).ready(function()
	{
		$("#txtstartdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
		$("#txtenddate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
		$('#btnaddemail').hide();
		$('#btnaddmobile').hide();
		fngetbatchcode("3");
		$('#ddlbatch').val("0");
		$('#ddlbatch').bind('change', function() 
		{
			deleteRow('autocompleteTable');
			if ($(this).val() != "0") 
			{
				fngetStandard($('#ddlbatch option:selected').text());
			}
		});
		$('#txtstudent').bind('keyup', function(e) 
		{
			if($('#txtstudent')[0].value!="")
			{
			   if($('#txtstudent')[0].value.length>=1)
			   {
					fngetStudentCode($('#txtstudent'));
			   }    
			}
});

$('#ddlclass').bind("change", function () {
    if ($(this).val() != "0") {
        fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
    }
});
		$("#txtstartdate")[0].value = fngetDate();
		$("#txtenddate")[0].value = fngetDate();
		$('#txtstudent').bind('keydown', function(e) 
		{
			var key = e.which;
			if (key == 13) 
			{
				e.preventDefault();
				if ($('#txtstudent')[0].value != "" && $('#txtstudent')[0].value != "YYY") 
				{
					if($('#txtstudent')[0].value.length < 4)
					{
						fngetdataOnStudentCodeEnter();
						$('#btnsubmit').focus();
					}    
				}
			}
		});
		$("#txtstartdate").blur(function() 
		{
			return validateDate($("#txtstartdate")[0].value, $("#txtstartdate"));
		});
		$("#txtenddate").blur(function() 
		{
			if ($("#txtenddate")[0].value != "") 
			{
				if ($("#txtstartdate")[0].value == "") 
				{
					jAlert('Please Enter start date', 'Enter Start Date', function(r) 
					{
						$("#txtstartdate").focus();
					});
				}
				else 
				{
					return validateDate($("#txtenddate")[0].value, $("#txtenddate"));
				}
			}
		});
		$("#txtstartdate").focus();
	});
   
	function validateDate(FromDate, FieldName)
	{
		if (FromDate != "")
		{
			var filter = new RegExp("(0[123456789]|10|11|12|13|14|15|16|17|18|19|20|21|22|23|24|25|26|27|28|29|30|31)([/])(0[123456789]|10|11|12)([/])([1-2][0-9][0-9][0-9])");
			if (filter.test(FromDate)) 
			{
			}
			else 
			{
				jAlert('Please Enter valid date', 'Enter Valid Date', function(r) {
					$(FieldName).focus();
				});
			}
		}
	}
	function fngetStudentCode(control) 
	{
		$.ajax
		({
			type: "POST",
			url: "../MasterPage/Default.aspx/GetStudentCode_Newwithstudencode",
			data: "{isCondition:16,surname:'"+$(control)[0].value+"',fee_type:'"+''+"'}",
			contentType: "application/json; charset=utf-8",
			dataType: "json",
			success: function(msg) 
			{
				$(control).autocomplete
				({
					source: msg.d,
					select: function(event, ui) 
					{
						var loc_array = ui.item.value.split('|');
						$(control)[0].value = LTrim(RTrim(loc_array[5]));
						return false;
					}
				});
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
	function ClearForm() 
	{
		$('#txtstartdate')[0].value = fngetDate();
		$('#txtenddate')[0].value = fngetDate();
		$('#txtstudent')[0].value = "YYY";
		$('#txtnewonly')[0].value = "N";
		fngetbatchcode("3");
		$('#ddldivision ').get(0).options.length=0
		$('#ddldivision').get(0).options[0] = new Option("Select", "0"); 
		$('#ddlclass').get(0).options.length=0
		$('#ddlclass').get(0).options[0] = new Option("Select", "0");          
		deleteRow('autocompleteTable');
		$('#btndownload').attr('disabled', 'disabled');
		$('#btnview').attr('disabled', 'disabled');
		$('#txtstartdate').focus();
	}
	function ShowmodaldialogueBox() 
	{   
		 $.ajax({
			type: "POST",
			data: "{}",
			url: "CharitableRegister.aspx/ViewFile",
			contentType: "application/json;charset=utf-8",
			dataType: "json",
			success: function() 
			{
				window.open('../reports/ReportViewer.aspx?FileName=CharitableFeeRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
			},
			error: function() 
			{
				$('#btndownload').attr('disabled', 'disabled');
				$('#btnview').attr('disabled', 'disabled');
			}
		});
	}
	function fngetdata() 
	{
		deleteRow('autocompleteTable');
		$.ajax({
			type: "POST",
			data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',student:'" + $('#txtstudent')[0].value + "',batchcode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'"+$('#ddlclass option:selected').val()+"',Division:'"+$('#ddldivision option:selected').text()+"'}",
			url: "CharitableRegister.aspx/GetAdmissionReceipt",
			contentType: "application/json;charset=utf-8",
			dataType: "json",
			success: function(msg) 
			{
				if (msg != "null" && msg != null) 
				{
					if (msg.d != "null" && msg.d != null)
					{
						if (msg.d.length > 0)                        
						{   
							addTableRow('#autocompleteTable',msg);
							$('#btndownload').attr('disabled', null);
							$('#btnsubmit').attr('disabled', true);
							$('#btnview').attr('disabled', null);
						} 
						else 
						{
							$('#btndownload').attr('disabled', 'disabled');
							$('#btnview').attr('disabled', 'disabled');
							jAlert('Record not found.', 'Information Message', function(r)
							{
								$('#txtstartdate').focus();
							});
						}
					}
				}
			},
			error: function(msg) 
			{
				alert(msg.d);
				$('#btndownload').attr('disabled', 'disabled');
				$('#btnview').attr('disabled', 'disabled');
			}
		});
	}
	function fngetdataOnStudentCodeEnter() 
	{
		deleteRow('autocompleteTable');
		$.ajax({
			type: "POST",
			data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',student:'" + $('#txtstudent')[0].value + "',batchcode:'" + $('#ddlbatch option:selected').val() + "',onlynew:'" + $('#txtnewonly')[0].value + "'}",
			url: "CharitableRegister.aspx/GetAdmissionReceiptOnStudentEnter",
			contentType: "application/json;charset=utf-8",
			dataType: "json",
			success: function(msg) 
			{
				if (msg != "null" && msg != null) 
				{
					if (msg.d != "null" && msg.d != null) 
					{
						
						if (msg.d.length > 0) 
						{
							addTableRow('#autocompleteTable',msg); 
							$('#btndownload').attr('disabled', null);
							$('#btnview').attr('disabled', null);
						} 
						else 
						{
							$('#btndownload').attr('disabled', 'disabled');
							$('#btnview').attr('disabled', 'disabled');
							jAlert('Record not found.', 'Information Message', function(r)
							{
								$('#txtstartdate').focus();
							});
						}
					}
				}
			},
			error: function(msg) 
			{
				alert(msg.d);
				$('#btndownload').attr('disabled', 'disabled');
				$('#btnview').attr('disabled', 'disabled');
			}
		});
	}        
	function addTableRow(jQtable, msg) 
	{
	    $('#btnaddemail').show();
		$('#btnaddmobile').show();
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
							tds += "<td style='width:5%;'align='center'>";
							tds += count;
							tds += "</td>";
							break;
						case 1:
							tds += "<td style='width:20%;'align='left' >";
							tds += msg.d[z].Name
							tds += "</td>";
							break;
						 case 2:
							tds += "<td style='width:5%;'align='left' >";
							tds += msg.d[z].strClass;
							tds += "</td>";
							break; 
						case 3:
							tds += "<td style='width:2%;'align='right' >";
							tds += msg.d[z].NetFee + ".00";
							tds += "</td>";
							break;  
						case 4:
							tds += "<td style='width:2%;'align='right' >";
							tds += msg.d[z].PaidFee + ".00";
							tds += "</td>";
							break;
						case 5:
							tds += "<td style='width:3%;'align='left' >";
							tds += msg.d[z].Date;
							tds += "</td>";
							break;
						case 6:
							tds += "<td style='width:2%;'align='right' >";
							tds += msg.d[z].Schoolfund + ".00";
							tds += "</td>";
							break;  
						case 7:
							tds += "<td style='width:2%;'align='right' >";
							tds += msg.d[z].TermFee + ".00";
							tds += "</td>";
							break;   
						case 8:
							tds += "<td style='width:2%;'align='right' >";
							tds += msg.d[z].ComputerFee + ".00";
							tds += "</td>";
							break;
						case 9:
							tds += "<td style='width:2%;'align='right' >";
							tds += msg.d[z].OtherFee + ".00";
							tds += "</td>";
							break;
						case 10:
							tds += "<td style='width:2%;'align='right' >";
							tds += msg.d[z].monthfee + ".00";
							tds += "</td>";
							break;
						case 11:
							tds += "<td style='width:2%;'align='right' >";
							tds += msg.d[z].calenderfee + ".00";
							tds += "</td>";
							break; 
						case 12:
							tds += "<td style='width:2%;'align='right' >";
							tds += msg.d[z].schoolactivity + ".00";
							tds += "</td>";
							break;
						case 13:
							tds += "<td style='width:2%;'align='right' >";
							tds += msg.d[z].bookfees + ".00";
							tds += "</td>";
							break;     
					   case 14:
							tds += "<td style='width:2%;'align='right' >";
							tds += msg.d[z].sports + ".00";
							tds += "</td>";
							break;                                    																																									  
					}
				}
				tds += '</tr>';
				if ($('tbody', this).length > 0)
				{
					$('tbody', this).append(tds);
				}
				else {
					$(this).append(tds);
				}
			});
		}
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
						 case 3:
							tds += "<td colspan='3' align='center'><b>TOTAL</b>";
							tds += "</td>";
							break;
						case 4:
							tds += "<td style='width:5%;' align='right' >";
							tds += "<b>" + msg.d[msg.d.length-1].PaidFeeNEW + ".00</b>";
							tds += "</td>";
							break;    
						case 5:
							tds += "<td style='width:5%;' align='right' >";
							tds += "<b>" + msg.d[msg.d.length-1].GrandTotalPaidFee + ".00</b>";
							tds += "</td>";
							break;
						case 6:
							tds += "<td style='width:5%;'align='right' >";
							tds += "</td>";
							break;
						case 7:
							tds += "<td style='width:5%;'align='right' >";
							tds += "<b>" + msg.d[msg.d.length-1].GrandSchoolfund + ".00</b>";
							tds += "</td>";
							break;
						case 8:
							tds += "<td style='width:5%;'align='right' >";
							tds += "<b>" + msg.d[msg.d.length-1].GrandTermI + ".00</b>";
							tds += "</td>";
							break;    
						case 9:
							tds += "<td style='width:5%;'align='right' >";
							tds += "<b>" + msg.d[msg.d.length-1].GrandComputer + ".00";
							tds += "</td>";
							break;
						case 10:
							tds += "<td style='width:5%;'align='right' >";
							tds += "<b>" + msg.d[msg.d.length-1].GrandOther + ".00</b>";
							tds += "</td>";
							break;
						case 11:
							tds += "<td style='width:5%;'align='right' >";
							tds += "<b>" + msg.d[msg.d.length-1].GrandMonth + ".00</b>";
							tds += "</td>";
							break;
						case 12:
							tds += "<td style='width:5%;'align='right' >";
							tds += "<b>" + msg.d[msg.d.length-1].GrandCalender + ".00</b>";
							tds += "</td>";
							break; 
						case 13:
							tds += "<td style='width:5%;'align='right' >";
							tds += "<b>" + msg.d[msg.d.length-1].Grandschoolactivity + ".00</b>";
							tds += "</td>";
							break;
						case 14:
							tds += "<td style='width:5%;'align='right' >";
							tds += "<b>" + msg.d[msg.d.length-1].GrandBook + ".00</b>";
							tds += "</td>";
							break;     
					   case 15:
							tds += "<td style='width:5%;'align='right' >";
							tds += "<b>" + msg.d[msg.d.length-1].Grandsport + ".00</b>";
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
	function OnRadioClick()
	{
		$('#table1 input:text').each(function(index) 
		{
			var textbox = $(this)[0];
			if (textbox.alt == "")
				textbox.value = "";
			else
				textbox.value = "0.00";
		});
		fngetbatchcode("3");
		$('#txtstartdate')[0].value = fngetDate();
		$('#txtenddate')[0].value = fngetDate();
		$('#txtstudent')[0].value = "YYY";
		$('#ddlbatch').val("0");
		deleteRow('autocompleteTable');
		$('#ddldivision').val("0");
		$('#ddlclass').val("0");
		$('#btnsubmit').attr('disabled', false);
	}
	function fndownload()
	{
	        window.location='Downloadfile.aspx?Heading=Charitable Fee Register';
	}
	</script>

<span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
       Reports >> Charitable Fee Register </span>
    <div class="header" style="background-color:#060613;color:FloralWhite;">
       
    </div>
    <div class="form">
        <table width="100%" id="table1" class="data-table">
            <tr>
                <td class="Label" align="right">
                    Start Date&nbsp;&nbsp;
                </td>
                <td style="width: 10%;">
                    <input id="txtstartdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" style="width: 133px"/>
                </td>
                <td class="Label" align="right" style="width: 20%;">
                    End Date&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtenddate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" style="width: 130px"/>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Section&nbsp;&nbsp;
                </td>
                <td>
                    <select id="ddlbatch" style="width: 134px;">
                        <option value="0">YYY</option>
                    </select>
                </td>
                <td align="left" colspan="2" class="notes">
                    ENTER &nbsp;&nbsp;YYY&nbsp;&nbsp; FOR&nbsp;&nbsp;ALL&nbsp;&nbsp;SECTION
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                    <select id="ddlclass" style="width: 133px;">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="Label" align="right">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                    <select id="ddldivision" style="width: 130px;">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="height: 33px">
                    Student&nbsp;&nbsp;
                </td>
                <td style="height: 33px">
                    <input id="txtstudent" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        value="YYY" style="width: 133px"/>
                </td>
                <td align="left" colspan="2" style="height: 33px" class="notes">
                    ENTER &nbsp;&nbsp;YYY&nbsp;&nbsp; FOR&nbsp;&nbsp;ALL&nbsp;&nbsp;STUDENT
                </td>
            </tr>
            <tr>
                <td>
                </td>
                <td colspan="3" align="left">
                
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                    <input class="button" id="btnview" value="Display" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                    <input class="button" id="btndownload" value="DownLoad" type="button" onclick="fndownload();"
                        disabled="disabled" />
                    <input class="button" id="btnclear" value="Clear" type="button" onclick="OnRadioClick();" />
                </td>
            </tr>
            <tr>
                <td colspan="4">
                </td>
            </tr>
        </table>
        <div style="font-size:13px;overflow:auto">
        <table id="autocompleteTable" class="data-table" style="width: 100%;">
            <tr>
                <td style="width: 3%;">
                    <b>Sr No</b>
                </td>
                <td style="width: 20%;">
                   <b> Name</b>
                </td>
                <td style="width: 5%;">
                    <b>STD</b>
                </td>
                <td style="width:5%" align="right">
                    <b>Total</b>
                </td>
                <td style="width: 5%;" align="right">
                    <b>Paid</b>
                </td>
                <td style="width: 5%;">
                    <b>Date</b>
                </td>
                <td style="width: 5%;" align="right">
                    <b>School Fund</b>
                </td>
                <td style="width: 5%;" align="right">
                   <b> Karate</b>
                </td>
                <td style="width: 5%;" align="right">
                   <b> LAB</b>
                </td>
                <td style="width: 5%;" align="right">
                    <b>Other</b>
                </td>
                <td style="width: 5%;" align="right">
                    <b>Other Charges</b>
                </td>
                <td style="width: 5%;" align="right">
                   <b> Material</b>
                </td>
                <td style="width: 5%;" align="right">
                   <b> School Ativities</b>
                </td>
                <td style="width:5%" align="right">
                   <b> Book</b>
                </td>
                <td style="width: 5%;" align="right">
                   <b> Sports</b>
                </td>
                
            </tr>
        </table>
        </div>
</asp:Content>

