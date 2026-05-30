<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="ApparIDandPEN.aspx.cs" Inherits="Entry_ApparIDandPEN"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script>
		$(document).ready(function () {
			$('#wait').hide();
            $("#txtdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtdate")[0].value = fngetDate();
            fngetbatchcode("4");
            $('#ddlbatch').val("0");
            $('#ddlbatch').bind('change', function () {
                deleteRow('ContactDetailsTable');
                if ($(this).val() != "0") {
                    fngetStandard($('#ddlbatch option:selected').text());
                }
            });
            $('#ddlclass').bind("change", function () {
                if ($(this).val() != "0") {
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                }
            });
            //            $('#txtstudentcode').bind('keyup', function(e) {
            //                if ($('#txtstudentcode')[0].value != "") {
            //                    if ($('#txtstudentcode')[0].value.length >= 1) {
            //                        fngetStudentCode($('#txtstudentcode'));
            //                    }
            //                }
            //            });
            $('#ddlbatch').focus();            
        });
	function fngetStudentCode(control) 
	{
		$.ajax({
			type: "POST",
            url: "ApparIDandPEN.aspx/GetStudentCodeAutocomplete",
			data: "{name:'" + $(control)[0].value + "'}",
			contentType: "application/json; charset=utf-8",
			dataType: "json",
			success: function(msg) 
			{
				$(control).autocomplete
				({
					source: msg.d,
					select: function(event, ui) {
						var loc_array = ui.item.value.split('|');
						$(control)[0].value = LTrim(RTrim(loc_array[4]));
						return false;
					}
				});
			},
			error: function(msg) {
				jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
				});
				return;
			}
		});
	}

	function GetStudentDetail() {
	    deleteRow('ContactDetailsTable');
	    if (LTrim(RTrim($('#txtstudentcode')[0].value)).toLowerCase() == "yyy" && (LTrim(RTrim($('#ddlbatch option:selected').val())).toLowerCase() == "yyy" || LTrim(RTrim($('#ddlbatch option:selected').val())).toLowerCase() == "0")) {
		    jAlert('Please enter Section', 'Information Message', function (r) {
				$('#ddlbatch').focus();
			});
			return;
        } 
        else {
            $('#wait').show();
			$.ajax({
				type: "POST",
                url: "ApparIDandPEN.aspx/GetStudents",
				data: "{batchcode:'" + $('#ddlbatch option:selected').val() + "',studentcode:'" + $("#txtstudentcode")[0].value + "',batchid:'" + $("#hiddenBatchID")[0].value + "',ClassID:'" + $('#ddlclass option:selected').val() + "',division:'"+$('#ddldivision option:selected').text() +"'}",
				contentType: "application/json; charset=utf-8",
				dataType: "json",
				success: function (msg) {
					$('#wait').hide();
					if (msg.d.length > 0 && msg.d[0] != "") {
						addTableRowwithvalue($("#ContactDetailsTable"), msg);
					}
				},
				error: function (msg) {
					$('#wait').hide();
					jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
					});
					return;
				}
			});
		}
}


	function fnphonekeypress(obj, event) {
	    debugger;
		var phonno = $(obj)[0].value;
		var firstchar = phonno.charAt(0)
		if (firstchar == 0) {
			if (phonno.length == 1)
				$(obj)[0].value = "";
			else
				$(obj)[0].value = phonno.substring(1);
		}
		if ($(obj)[0].value.length > 9) 
		{
			var key = event.charCode ? event.charCode : event.keyCode ? event.keyCode : 0;
			if (key == 13) {

			  
				var id1 = obj.id.split("_");
				var id = "#studentcode_" + id1[1];
				var studentcode = $(id)[0].value;
				var chk = fnphonenumbervalidate(obj);
				if (chk) {
				    $.ajax({
				        type: "POST",
                        url: "ApparIDandPEN.aspx/UpdateStudentMobile",
				        data: "{studentcode:'" + studentcode + "',mobileno:'" + $(obj)[0].value + "',category:'" + id1[0] + "'}",
				        contentType: "application/json; charset=utf-8",
				        dataType: "json",
				        success: function (msg) {
                           debugger;
				            if (msg.d == "100") {
				            
				                var x = document.getElementById("ContactDetailsTable").rows.length;
				                var id2 = obj.id.split("_");
								if (LTrim(RTrim(id2[0])) == "txtstudentno") {
									$('#' + obj.id).focusNextInputField();
                                    $(obj).css('background-color', 'Aqua');
									$("#txtfatherno_" + id2[1]).focus();

								}
								else if (LTrim(RTrim(id2[0])) == "txtfatherno") {
									$('#' + obj.id).focusNextInputField();
                                    $(obj).css('background-color', 'Aqua');
									$("#txtmotherno_" + id2[1]).focus();
								}
								else if (LTrim(RTrim(id2[0])) == "txtmotherno") {
									$('#' + obj.id).focusNextInputField();
                                    $(obj).css('background-color', 'Aqua');
									$("#txtemailid_" + id2[1]).focus();
								}
								else if (LTrim(RTrim(id2[0])) == "txtemailid") {
									$('#' + obj.id).focusNextInputField();
                                    $(obj).css('background-color', 'Aqua');
									if (parseInt(id2[1]) < parseInt(x))

										$("#txtstudentno_" + (parseInt(id2[1]) + 1)).focus();
									else
										$('#' + obj.id).focusNextInputField();
                                    $(obj).css('background-color', 'Aqua');

									$("#txtemailid_" + id2[1]).blur();
								}
                                else if (LTrim(RTrim(id2[0])) == "txtMOemailid") {
                                    $('#' + obj.id).focusNextInputField();
                                    $(obj).css('background-color', 'Aqua');
                                    if (parseInt(id2[1]) < parseInt(x))

                                        $("#txtstudentno_" + (parseInt(id2[1]) + 1)).focus();
                                    else
                                        $('#' + obj.id).focusNextInputField();
                                    $(obj).css('background-color', 'Aqua');
                                    $("#txtMOemailid_" + id2[1]).blur();
				                }
				            }
				            else {
				                jAlert('Error while Updating contact details', 'Error Message', function (r) {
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
				}
			}
		}
	}
	function fnemailkeypress(obj, event) 
	{
		var key = event.charCode ? event.charCode : event.keyCode ? event.keyCode : 0;
		if (key == 13) {
			var id1 = obj.id.split("_");
			var id = "#studentcode_" + id1[1];
			var studentcode = $(id)[0].value;
			var chk = fnemailvalidation_contact(obj);
			if ($(obj)[0].value.length < 5)
				chk = false;
			if (chk) {
				$.ajax({
					type: "POST",
                    url: "ApparIDandPEN.aspx/UpdateStudentMobile",
					data: "{studentcode:'" + studentcode + "',mobileno:'" + $(obj)[0].value + "',category:'" + id1[0] + "'}",
					contentType: "application/json; charset=utf-8",
					dataType: "json",
					success: function(msg) 
					{
						if (msg.d == "100") 
						{
							var x = document.getElementById("ContactDetailsTable").rows.length;
							var id2 = obj.id.split("_");
							if (LTrim(RTrim(id2[0])) == "txtemailid")

							$('#' + obj.id).focusNextInputField();
							    $(obj).css('background-color', 'pink');
								if (parseInt(id2[1]) < parseInt(x))
								$("#txtstudentno_" + (parseInt(id2[1]) + 1)).focus();
							else
								$("#txtemailid_" + id2[1]).blur();
						}
						else {
							jAlert('Error while Updating contact details', 'Error Message', function(r) {
							});
							return;
						}

					},
					error: function(msg) {
						jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
						});
						return;
					}
				});
			}
		}
	}
	function fnemailvalidation_contact(obj) 
	{            
		var reg = /^([a-zA-Z0-9_.+-])+\@(([a-zA-Z0-9-])+\.)+([a-zA-Z0-9]{2,4})+$/;
		if (reg.test($(obj)[0].value)) {
			return true;
		}
		else {
            jAlert('Enter a valid Number', 'Information Message', function(r) {
				$(obj)[0].value = "";
			});
			return false;
		}
	}
	function fnphonenumbervalidate(obj) 
	{
		if ($(obj)[0].value.length < 10) {
            jAlert('Enter a valid Number', 'Information Message', function(r) {
				$(obj)[0].value = "";
			});
			return false;
		}
		return true;
	}
	function fnphonekeydownvalidation(event) 
	{
		if (event.shiftKey || (event.keyCode < 48 || event.keyCode > 57)) {
			event.preventDefault();
		}
	}
	function addTableRowwithvalue(jQtable, msg) 
	{
		deleteRow('ContactDetailsTable');
		jQtable.each(function() {
			var $table = $(this);
			var n = $('tr:last td', this).length + 1;
			for (var z = 0; z < msg.d.length; z++) 
			{
				var data = msg.d[z].split("|");
				var tds;
				if (((z + 1) % 2) === 0)
					tds = "<tr class='odd'>";
				else
					tds = "<tr class='even'>";
				for (var i = 0; i < n; i++) {
					switch (i) {
						case 0:
							tds += "<td style='width:5%;'align='center' >";
							tds += (z + 1);
							tds += "</td>";
							break;
						case 1:
							tds += "<td style='width:5%;'align='left' >";
							tds += "<input type='hidden' name='studentcode' id='studentcode_" + z + "' value=" + data[2] + ">"
							tds += data[2];
							tds += "</td>";
							break;
						case 2:
							tds += "<td style='width:15%;'align='left' >";
							tds += data[1];
							tds += "</td>";
							break;
						case 3:
							tds += "<td style='width:5%;'align='left' >";
							tds += data[3];
							tds += "</td>";
							break;
						case 4:
							var a = z + 1;
							tds += "<td style='width:5%;'align='left' >";
							tds += data[4];
							tds += "</td>";
							break;
						case 5: //  status
							tds += "<td style='width:15%;'align='center' >";
							var studentno = LTrim(RTrim(data[5])) == "" || LTrim(RTrim(data[5])) == "0" ? "" : LTrim(RTrim(data[5]));
							tds += "<input style='width:200px' type='text' maxlength='12'   onblur='fnphonenumbervalidate(this)' class='form-control input-sm' onkeypress='fnphonekeypress(this,event)' name='studentno' id='txtstudentno_" + z + "' value='" + studentno + "'>";
							tds += "</td>";
							break;
						case 6:
                            tds += "<td style='width:15%;'align='center';'>";
							var fatherno = LTrim(RTrim(data[6])) == "" || LTrim(RTrim(data[6])) == "0" ? "" : LTrim(RTrim(data[6]));
							tds += "<input style='width:200px' type='text' maxlength='11'   onblur='fnphonenumbervalidate(this)' class='form-control input-sm' onkeypress='fnphonekeypress(this,event)' name='fatherno' id='txtfatherno_" + z + "' value='" + fatherno + "'>";
							tds += "</td>";
							break;
//						case 6:
//							tds += "<td style='width:13%;'align='left';'>";
//							var fatherno = LTrim(RTrim(data[5])) == "" || LTrim(RTrim(data[5])) == "0" ? "" : LTrim(RTrim(data[5]));
//							tds += "<input style='width:120px'  type='text' maxlength='10'   onblur='fnphonenumbervalidate(this)' class='form-control input-sm' onkeypress='fnphonekeypress(this,event)' name='motherno' id='txtmotherno_" + z + "' value='" + fatherno + "'>";
//							tds += "</td>";
//							break;
//						case 7:
//							tds += "<td style='width:20%;'align='left';'>";
//							tds += "<input maxlength='50' style='width:235px;text-transform: lowercase;' onblur='fnemailvalidation_contact(this)' onkeypress='fnemailkeypress(this,event)' class='form-control input-sm' type='text' name='email' id='txtemailid_" + z + "' value='" + data[8] + "'>";
//							tds += "</td>";
//							break;
//                        case 8:
//                            tds += "<td style='width:20%;'align='left';'>";
//                            tds += "<input maxlength='50' style='width:235px;text-transform: lowercase;' onblur='fnemailvalidation_contact(this)' onkeypress='fnemailkeypress(this,event)' class='form-control input-sm' type='text' name='email' id='txtMOemailid_" + z + "' value='" + data[9] + "'>";
//                            tds += "</td>";
//                            break;
					}
				}
				tds += '</tr>';
				if ($('tbody', this).length > 0) {
					$('tbody', this).append(tds);
				}
				else {
					$(this).append(tds);
				}
			}
		});
		$('#ContactDetailsTable input:text').each(function(index) {
			var textbox = $(this)[0];
		});
	}
	function clearform() 
	{
		deleteRow('ContactDetailsTable');
		$("#txtdate")[0].value = fngetDate();
		$('#ddlclass').val("0");
//		$('#txtbatchfor')[0].innerHTML = "";
		$('#ddlbatch').val("0");
		fngetbatchcode("4");
		$('#txtstudentcode')[0].value = "YYY";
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
		} catch (e) {
			alert(e);
		}
	}
    </script>
    <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
    <input type="hidden" id="hiddenSubjectCode" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
        Entry >> Update Appar ID and PEN </span>

    <div class="form">
        <table id="table1" class="data-table" style="width: 100%">
            <tr>
                <td class="col-sm-2" align="right" style="width: 35%;">
                    Date&nbsp;&nbsp;
                </td>
                <td style="width: 15%;">
                    <input id="txtdate" onfocus="DoFocus(this);" style="width: 150px;" class="form-control input-sm" readonly />
                </td>
            
                <td style="width: 15%;" align="right">
                    Section
                </td>
                <td style="width: 35%;" >
                    <select id="ddlbatch" style="width: 150px;" class="form-control input-sm">                        
                    </select>
                </td>
                <%--<td class="col-sm-2" id="txtbatchfor">
                </td>
                <td align="left">
                    &nbsp;</td>--%>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 35%;">
                    Standard&nbsp;&nbsp;
                </td>
                <td style="width: 15%;">
                    <select id="ddlclass" style="width: 150px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
           
                <td class="col-sm-2" align="right" style="width: 15%;">
                    Division&nbsp;&nbsp;
                </td>
                <td style="width: 35%;">
                    <select id="ddldivision" style="width: 150px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
           
                <tr>
                <td colspan="4" align="center">
                    <input class="button" id="btnsubmit" value="Get Students" type="button" onclick="GetStudentDetail(0);" />
                    <input class="button" id="btnclear" value="Clear" type="button" onclick="location.reload();"/>                    
					<input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
            <tr>
            <td colspan="4" align="center">
            <Span style="color:Red">Note:-press Enter Key for Save The Record</Span></td>
            </tr>
             <tr style="display:none;">
                <td class="col-sm-2" align="right">
                    Student Code&nbsp;&nbsp;
                </td>
                <td class="Label" style="width: 10%;">
                    <input id="txtstudentcode" style="width: 150px;" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        value="YYY" />
                </td>
                <td>
                    &nbsp;
                </td>
                <td align="left">
                    ENTER &nbsp;&nbsp;YYY&nbsp;&nbsp; FOR&nbsp;&nbsp;ALL&nbsp;&nbsp;STUDENT
                </td>
                </tr>
        </table>
        <table class="data-table" id="ContactDetailsTable" style="width:100%;font-size: 13px;">
            <tr>
                <td class="Label" style="width:5%; font-weight:bold; color:Blue;" id="tdSr">
                  <b>  Sr No</b>
                </td>
                <td class="Label" style="width:5%; font-weight:bold; color:Blue;">
                   <b> Student Code</b>
                </td>
                <td class="Label" style="width:15%; font-weight:bold; color:Blue;">
                   <b> Student Name</b>
                </td>
                <%--<td class="Label" style="width:3%">
                    Class
                </td>--%>
                <td class="Label" align="center" style="width:5%; font-weight:bold; color:Blue;">
                   <b> Stander/Division</b>
                </td>
				<td class="Label" align="center" style="width:5%; font-weight:bold; color:Blue;">
                   <b> RollNo.</b>
                </td>
                <td class="Label" style="width:15%; font-weight:bold; color:Blue; text-align: center"> 
                     <b>Apaar-ID</b>
                </td>
                <td class="Label" style="width:15%; font-weight:bold; color:Blue; text-align: center">
                   <b>PEN</b>
                </td>
                <%--<td class="Label" style="width:13%; font-weight:bold; color:Blue;">
                    <b>Student Mob. No.</b>
                </td>
                <td class="Label" style="width:20%; font-weight:bold; color:Blue;" align="center">
                   <b> Father Email ID</b>
                </td>
				<td class="Label" style="width:20%; font-weight:bold; color:Blue;" align="center">
                   <b> Mother Email ID</b>--%>
                <%--</td>--%>
            </tr>
        </table>
    </div>
	 <div align="center" id="wait" style="display: none;">     
           <div id="ChaleKy" style="width: 100vw;height: 100vh;position: fixed;top: 0px;left: 0px;z-index: 1000;display: flex;justify-content: center;align-items: center;background-color: rgba(0, 0, 0, 0.5);">
        <img src="../img/loader.gif" style="width: 80px; height: 80px;"></div>
    </div>
</asp:Content>
