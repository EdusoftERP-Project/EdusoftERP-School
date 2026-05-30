<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="SchoolAndEndDateMaster.aspx.cs" Inherits="Master_frmclassmaster"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">


	<script type="text/javascript">
    $(document).ready(function() {
        // Apply datepicker to TextBox fields in the GridView
        $('.date-picker').datepicker({
            dateFormat: 'dd/mm/yy',  // This sets the format to dd/MM/yyyy
            changeMonth: true,       // Allows selecting month from a dropdown
            changeYear: true,        // Allows selecting year from a dropdown
            showButtonPanel: true    // Optional: shows a button panel in the calendar
        });
    });
</script>



    <style>

       .vigbutton{

		   border-color: transparent;
		   
		   border-radius: 8px;

		       margin-top: 5px;
    margin-left: 10%;
	margin-bottom: 5px;
       }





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
    <script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/jquery/1.9.1/jquery.min.js"></script> 	
    <script type="text/javascript" src="../Javascript/jquery.maskedinput.min.js"></script>    
    <script type="text/javascript" language="javascipt">
    var key="";
    $(document).ready(function () {

        fngetteachername();
        $("#txtstartdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
        $("#txtenddate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
        $("#txtstartdate")[0].value = fngetDate();
        $("#txtenddate")[0].value = fngetDate();    
        
        $('#txtromankey').val("0");
        //$('#table2').hide();
        $('#table2').show();
        $('#table1').hide();
        $('#btnsubmit').hide();
        //fnGetExistingDetails("0");
        $('#btnsubmit')[0].value = "Update";

        fngetbatchcode($('input[name=radiobutton]:checked').val());
        $('#ddlbatch').focus();
        var Controlarr = new Array("#btnsubmit", "#rbtexisting", "#rbtdeletion", "", "");
        fnAccessApply(Controlarr);
        //		$('#txtromankey').blur(function()
        //		{
        //			if($('#txtromankey')[0].value !="")
        //			{
        //				var hjg=key[$('#txtromankey')[0].value];
        //				if($('#txtromankey')[0].value != array[hjg])
        //				{
        //					jAlert('Please Select proper Roman Key', 'Information Message', function(r) {
        //					$('#txtromankey').focus();
        //					$('#txtromankey')[0].value="";
        //					});
        //					return;
        //				}
        //			}
        //		});
//        $('#ddlbatch').bind('change', function () {
//            $('#ddlclass').val("0");
//            deleteRow('autocompleteTable');
//            if ($(this).val() != "0") {
//                fngetStandard($('#ddlbatch option:selected').text());
//            }
        //        });
        $('#ddlclass').bind("change", function () {
            debugger;
            val1 = $('#ddlclass')[0].value;
            if ($('#ddlclass').val() != "0") {
                $('#txtromankey').children('option').remove();
                //  $('#txtromankey option:selected').text() = val1 + " ";
                $("#txtromankey").append("<option value=" + val1 + ">" + val1 + "</option>");
            }
		});
        //fnGetExistingDetails("0");
        var CheckSection = '<%= Session["AssignedSectionStatus"] %>';
        debugger;
        if (CheckSection == "0" || CheckSection == null || $('#ddlbatchcode').val() == "undefined") {
            fnGetExistingDetails("0");
        }
        $('#ddlbatchcode').bind('change', function () {
            deleteRow('autocompleteTable');
            if ($(this).val() != "0") {
                fnGetExistingDetails("0");
            }
            else
            {
                fnGetExistingDetails("0");
            }
        });
        //       

        $('#ddlbatch').bind('change', function () {
            if ($(this).val() != "0") {
                fngetStandard($('#ddlbatch option:selected').text());
            }
        });
        $('#ddlclass').bind("change", function () {
            if ($(this).val() != "0") {
                fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
            }
        });

        array = new Array("PG", "NR", "JR", "SR", "I", "II", "III", "IV", "V", "VI", "VII", "VIII", "IX", "X", "XI-COMMERCE", "XI-SCIENCE", "XI-ARTS", "XII-COMMMERCE", "XII-SCIENCE", "XII-ARTS");
        autocomplete($('#txtromankey'), array);
        key = [];
        key["PG"] = "0"; key["NR"] = "1";
        key["JR"] = "2"; key["SR"] = "3";
        key["I"] = "4"; key["II"] = "5";
        key["III"] = "6"; key["IV"] = "7";
        key["V"] = "8"; key["VI"] = "9";
        key["VII"] = "10"; key["VIII"] = "11";
        key["IX"] = "12"; key["X"] = "13";
        key["XI-COMMMERCE"] = "14"; key["XI-SCIENCE"] = "15";
        key["XI-ARTS"] = "16"; key["XII-COMMMERCE"] = "17";
        key["XII-SCIENCE"] = "18"; key["XII-ARTS"] = "19";
        $('#ddlclass').bind('change', function () {
            if ($('input[name=radiobutton]:checked').val() == "2") {
                if ($('#ddlbatch option:selected').val() != "0") {
                    onblurcalculation();

                }
            }

        });
    });
    function OnRadioClick(ratio) {
        debugger;
	    $('#ddlbatch').val("0");
	    $('#txtromankey').val("0");
		$('#ddlclass').val("0");
		$('#table1 input:text').each(function(index) {
			$('#txtreamining')[0].innerHTML = "";
			var textbox = $(this)[0];
			if (textbox.alt == "")
				textbox.value = "";
			else
				textbox.value = "0.00";
		});
		$('#btnsubmit').show();
		$('#table2').hide();
		var Access = '<%= Session["Access"] %>';
		if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
			$('#btnsubmit').prop('disabled', null);
		deleteRow('autocompleteTable');
		if (ratio.value == "2") 
		{
			$('#ddlbatchcode').val("0");
			$('#ddlclass').children('option').remove();
			$("#table1").hide();
			$('#ddlbatchcode').val("0");
			fngetbatchcode($('input[name=radiobutton]:checked').val());
			$("#table2").show();
			$('#ddlbatchcode').focus();
		    $('#btnsubmit').hide();
			$('#rbtexisting').attr('checked', 'checked');
			$('#rbtnew').prop('checked', null);
			$('#btnsubmit')[0].value = "Update";
			$('#ddlclass').prop('disabled', 'disabled');
			$('#ddlbatch').prop('disabled', 'disabled');
		}
		else {
		    fngetbatchcode($('input[name=radiobutton]:checked').val());
		    $('#ddlbatch').focus();
            //window.location.reload();
			$('#ddlclass').children('option').remove();
			$("#table1").show();
			$("#autocompleteTable").hide();
			$('#txtorgid').focus();
			$('#btnsubmit').show();
			$('#ddlclass').prop('disabled',null);
			$('#ddlbatch').prop('disabled',null);
			$('#btnsubmit')[0].value = "Submit";
			$('#rbtnew').attr('checked', 'checked');
			$('#rbtexisting').prop('checked', null);
			$("#txtstartdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
			$("#txtenddate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
			$("#txtstartdate")[0].value = fngetDate();
			$("#txtenddate")[0].value = fngetDate();			
			$('#txtromankey').children('option').remove();
		}
	}
	function fngetClassCodeOnKeyPress(control) 
	{
		if ($(control)[0].value != "") 
		{
			$.ajax({
				type: "POST",
				url: "../MasterPage/Default.aspx/GetClassCodeOnKeyEnter",
				data: "{ClassCode:'" + $(control)[0].value + "'}",
				contentType: "application/json; charset=utf-8",
				dataType: "json",
				success: function(msg) 
				{
					$(control).autocomplete({ source: msg.d, selectFirst: true,
						select: function(event, ui) 
						{
							var loc_array = ui.item.value.split('|');
							$(control)[0].value = LTrim(RTrim(loc_array[0]));
							$('#ddlbatch')[0].value = LTrim(RTrim(loc_array[1]));
							$('#txtreamining')[0].innerHTML = "";
							$('#hiddenBatchID')[0].value = LTrim(RTrim(loc_array[3]));
							$('#hiddenClassID')[0].value = LTrim(RTrim(loc_array[4]));
//							$('#txtromankey')[0].value = LTrim(RTrim(loc_array[6]));
							$('#txtclassnumber')[0].value = LTrim(RTrim(loc_array[7]));
							$('#txtdivision')[0].value = LTrim(RTrim(loc_array[8]));


							return false;
						}
					});
				},
				error: function(msg) {
					jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
						control.focus();
					});
					return;
				}
			});
		}
	}
	function fnkeypress(control) 
	{
		if (event.keyCode == 13) {
			if ($('input[name=radiobutton]:checked').val() == "2") {
				if ($('#ddlbatch option:selected').val() == "0") {
				    jAlert('Please enter Section', 'Information Message', 'theme:error', function (r) {
						control.focus();
					});
					return;
				}
				else {
					fnGetExistingDetails("0");
				}
			}
			else {
				keypress(control);
			}
		}
}


function fngetteachername() {
    debugger;
    $.ajax({
        type: "POST",
        url: "frmclassmaster.aspx/Getteacher",
        data: "{}",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (msg) {
//            if (parseInt(radio) == "1") {
                if (msg.d.length > 0 || msg.d[0] != "") {
                    $('#ddlclassteacher').children('option').remove();
                    $("#ddlclassteacher").append('<option value="0">Select</option>');
                    for (var i = 0; i < msg.d.length; i++) {
                        //$("#ddlclassteacher").append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
                        $("#ddlclassteacher").append("<option>" + msg.d[i].BatchCode + "</option>");
                    }
                }
         //   }
            
       
        },
        error: function (msg) {
            jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

            });
            return;
        }
    });
}
	function fninsertBatch() {
	    debugger;
	    if ($('#txtromankey option:selected').val() == "0" || $('#txtromankey option:selected').text().toLowerCase() == "select")
		{
			jAlert('Please Select Roman Key', 'Information Message', function(r) {
			$('#txtromankey').focus();
			});
			return;
		}
		if ($('#ddlbatch option:selected').val() == "0") {
		    jAlert('Please select Section', 'Information Message', function (r) {
				$('#ddlbatch').focus();
			});
			return;
		}
		if ($('#ddlclass option:selected').text() == "") {
			jAlert('Please select class', 'Information Message', function(r) {
				$('#ddlclass').focus();
			});
			return;
		}
		if ($('input[name=radiobutton]:checked').val() == "1") 
		{
			if (parseInt($('#hiddenmaxstudent')[0].value) < 0 || parseInt($('#hiddenmaxstudent')[0].value) == 0) {
			    jAlert("No Sufficient  student available Or Section Full!");
				return;
			}
			if (parseInt($('#txtstrength')[0].value) > parseInt($('#hiddenmaxstudent')[0].value) || parseInt($('#txtstrength')[0].value) < 0) {
				jAlert("Plz select proper student streangth!");
				return;
			}
		}
		else 
		{
			var totalStudents = parseInt($('#hiddenmaxstudent')[0].value) + parseInt($("#hiddenstudb4update")[0].value);
			$('#hiddenmaxStudUpdate')[0].value = parseInt(totalStudents) - parseInt($('#txtstrength')[0].value);
			if ($('#txtstrength')[0].value > (totalStudents) || $('#txtstrength')[0].value < 0) {
				jAlert("Plz select proper student strength!", function(r) {
					$('#txtstrength')[0].value = "";
				});
				return;

			}
		}
		$('#btnsubmit').attr('disabled', 'disabled');
		var ListDetails =
		 [
		   $('#ddlbatch option:selected').val(), //0
		   $('#ddlclass option:selected')[0].value,
		   $('#txtromankey option:selected').text(),
		   $('input[name=radiobutton]:checked').val(),
		   $('#hiddenClassID')[0].value,
		   $('#txtstrength')[0].value,
		   $('#txtdivision')[0].value,
		   $('#hiddenmaxStudUpdate')[0].value,
          // $('#ddlclassteacher option:selected')[0].value,
           $('#txtstartdate')[0].value,
           $('#txtenddate')[0].value  //9
           ];
		
		$('#btnsubmit').prop('disabled', 'disabled');
		var jsonText = JSON.stringify({ ilist: ListDetails });
		$.ajax
		({
			type: "POST",
			data: jsonText,
			url: "frmclassmaster.aspx/InsertupdateBatchDetails",
			contentType: "application/json; charset=utf-8",
			dataType: "json",
			success: function(msg) 
			{
				if (msg.d != "") 
				{
					if (msg.d != "Error") {
						switch (msg.d) {
							case "150":
								jAlert('Division details already exists.', 'Information Message', function(r) {
									$('#btnsubmit').prop('disabled', null);
									$('#ddlbatch').focus();
									window.location.reload()
								});
								break;
							case "100":
								jAlert('Division details inserted.', 'Information Message', function(r) {
								    onblurcalculation();
								    window.location.reload()
								});
								break;
							case "50":
							    jAlert('Division details updated.', 'Information Message', function (r) {
							        window.location.reload()
								});
								break;
							case "456":
							    jAlert('&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Division cannot be updated.\nAdmission had taken in that division', 'Information Message', function (r) {
							        window.location.reload()
								});
								break;
							case "10":
								jAlert('Division details already Existed.', 'Information Message', function(r) {
								    $('#btnsubmit').prop('disabled', null);
								    window.location.reload()
								});
								break;
							default:
							    jAlert('Division details not updated.', 'Information Message', function (r) {
							        window.location.reload()
								});
								break;
						}
					}
					else {
					    jAlert('Error occured while inserting Division Details', 'Error Message', function (r) {
					        window.location.reload()
						});
						return;
					}
				}
				else {
				    jAlert('Operation not executed, contact to administrator..', 'Error Message', function (r) {
				        window.location.reload()
					});
					return;
				}
			},
			error: function(msg) {
			    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
			        window.location.reload()
				});
				return;
			}
		});
	}
	var totalstudent = "";
	$('#wait').show();
	function fnGetExistingDetails(CLASS_ID) 
	{

		$.ajax({
			type: "POST",
			url: "frmclassmaster.aspx/GetExistingBatchDetails",
			data: "{CLASS_ID:'" + CLASS_ID + "',batchcode:'" + $('#ddlbatchcode option:selected').val() + "'}",
			contentType: "application/json; charset=utf-8",
			dataType: "json",
			success: function(msg) 
			{
				if (msg.d.length > 0) 
				{
					if (CLASS_ID == "0") 
					{
						deleteRow('autocompleteTable');
						$('#autocompleteTable').show();
						addTableRow('#autocompleteTable', msg);
						$('#autocompleteTable').show();
						$('#btnsubmit').hide();
						$('#wait').hide();
					}
					else {
						deleteRow('autocompleteTable');
						$('#autocompleteTable').hide();
						AssignvalueTextBoxes(msg.d[0]);
						$('#wait').hide();
					}
				}
				else {
					jAlert('Record not found', 'Information Message', function(r) { $('#txtorgid').focus(); });
				}
			},
			error: function() {
				jAlert('Loading Error', 'Error Message', function(r) { $('#txtorgid').focus(); });
			}
		});

}
function fnRomanKey(RomanKey) {
    debugger;
                        $('#txtromankey').children('option').remove();
                        $('#txtromankey').get(0).options[0] = new Option("Select", "0");
                        $("#txtromankey").append("<option value='PG'>PG</option>");
                        $("#txtromankey").append("<option value='NR'>NR</option>");
                        $("#txtromankey").append("<option value='JR'>JR</option>");
                        $("#txtromankey").append("<option value='SR'>SR</option>");   
                        $("#txtromankey").append("<option value='I'>I</option>");
                        $("#txtromankey").append("<option value='II'>II</option>");
                        $("#txtromankey").append("<option value='III'>III</option>");
                        $("#txtromankey").append("<option value='IV'>IV</option>");
                        $("#txtromankey").append("<option value='V'>V</option>");
                        $("#txtromankey").append("<option value='VI'>VI</option>");
                        $("#txtromankey").append("<option value='VII'>VII</option>");
                        $("#txtromankey").append("<option value='VIII'>VIII</option>");
                        $("#txtromankey").append("<option value='IX'>IX</option>");
                        $("#txtromankey").append("<option value='X'>X</option>");
                        $("#txtromankey").append("<option value='XI'>XI-COMMMERCE</option>");
                        $("#txtromankey").append("<option value='XI'>XI-SCIENCE</option>");
                        $("#txtromankey").append("<option value='XI'>XI-ARTS</option>");
                        $("#txtromankey").append("<option value='XII'>XII-COMMMERCE</option>");
                        $("#txtromankey").append("<option value='XII'>XII-SCIENCE</option>");
                        $("#txtromankey").append("<option value='XII'>XII-ARTS</option>");
                        if (RomanKey != "select") {
                            $('#txtromankey')[0].value = RomanKey;
                            document.getElementById('txtromankey').value = RomanKey;
                        }
}
	function AssignvalueTextBoxes(item) {
	    $('#txtstartdate')[0].value = item.Datenew;
	    $('#txtenddate')[0].value = item.subject1;
		$('#hiddenClassID')[0].value = item.ID;

		$('#ddlbatch').children('option').remove();
		$("#ddlbatch").append("<option value='" + item.BatchCode + "'>" + (item.BatchCode) + "</option>");
		//$('#ddlbatch')[0].value = item.BatchCode;
		$('#txtreamining')[0].innerHTML = item.num;
		$('#ddlclass').children('option').remove();
		$("#ddlclass").append("<option>" + (item.strClass) + "</option>");
//		$('#txtromankey')[0].value = item.Publication;
		$('#hiddenmaxstudent')[0].value = item.MaxstudentClass;
		$('#txtstrength')[0].value = item.ClassStrength;
		$('#txtdivision')[0].value = item.Division;
		$("#hiddenstudb4update")[0].value = item.ClassStrength;
		$('#hiddenmaxStudUpdate')[0].value = item.ClassStrength;
		fnRomanKey(item.Publication);
		$('#txtromankey').children('option').remove();
		$("#txtromankey").append("<option>" + (item.Publication) + "</option>");
		
		$('#btnsubmit').show();
		$("#table2").hide();
		$('#txtclass').focus();

		if (item.Address != "") {
		    $('#ddlclassteacher').empty();
		    $('#ddlclassteacher').get(0).options[0] = new Option(item.Address, item.Address);
		}
		else {
		    fngetteachername();
		}

	}
	function fngetdatafordelete() 
	{
		$('#autocompleteTable').show();
		deleteRow('autocompleteTable');	   
		$.ajax({
			type: "POST",
			url: "frmclassmaster.aspx/GetExistingBatchDetailsOnEnter",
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
								$('#txtclass').focus();
							});
						}
					}
				}
			},
			error: function(msg) {
				alert(msg.d);
				$('#autocompleteTable').hide();
				$('#ddlclass').focus();
			}
		});
	}
	function fngetdataOnBatchCodeEnter(control)
	{
		$('#autocompleteTable').show();
		deleteRow('autocompleteTable');
		var loc_array = $(control)[0].value.split('|');
		$(control)[0].value = loc_array[0];
		$.ajax({
			type: "POST",
			url: "frmclassmaster.aspx/GetExistingBatchDetailsOnEnter",
			data: "{BatchCode:'" + $(control)[0].value + "'}",
			contentType: "application/json; charset=utf-8",
			dataType: "json",
			success: function(msg) 
			{
				if (msg != "null" && msg != null) 
				{
					if (msg.d != "null" && msg.d != null) {
						if (msg.d.length > 0) {
							addTableRow('#autocompleteTable', msg);
						} else {
							jAlert('Record not found.', 'Information Message', function(r) {
								$(control).focus();
							});
						}
					}
				}
			},
			error: function(msg) {
				alert(msg.d);
				$('#autocompleteTable').hide();
				$(control).focus();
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
					switch (i) {
						case 0:
						    tds += "<td style='width:5%;'align='center'>";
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
							tds += msg.d[z].strClass; //$("#ddlclass")[0].value;
							tds += "</td>";
							break;
						case 3:
							tds += "<td style='width:5%;' >";
							tds += msg.d[z].Division;
							tds += "</td>";
							break;
						case 4:
							tds += "<td style='width:5%;'align='center' >";
							var Access = '<%= Session["Access"] %>';
							var username = '<%= Session["UserName"] %>'
							if ($('input[name=radiobutton]:checked').val() == "2") {
								if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
								    tds += "<a href='#' onclick='Update(" + msg.d[z].ID + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
							}
							break;
						case 5:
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
	function PromptAlert(strClassID) {
		jConfirm('Are u sure, wants to delete this details', 'Prompt for deletion', function(r) {
			if (r) {
				fndeleteClass(strClassID);
			}
		});
	}
	function fndeleteClass(strClassID) 
	{
		var loc_array = strClassID.split("|");
		$.ajax
		({
			type: "POST",
			url: "frmclassmaster.aspx/DeleteClass",
			data: "{Class_ID:'" + loc_array[0] + "',Div:'" + loc_array[1] + "'}",
			contentType: "application/json; charset=utf-8",
			dataType: "json",
			success: function(msg) 
			{
			   switch (msg.d) {
				   case "100":
					   jAlert('Division Details Deleted Successfully', 'Record Deteted', function(r) {
						   fnGetExistingDetails("");
					   });
					   break;
				   case "50":
					   jAlert('Division Details not deleted, Section have students.', 'Record not deteted', function(r) { $('#ddlbatchcode').focus() });
					   break;
				   case "0":
				   case "-1":
					   jAlert('Division Details not deleted.', 'Record not deteted', function(r) { });
					   break;
			   }
			},
		   error: function() {
			   jAlert('Error occured while deleting record.' + msg, 'Error occured', function(r) { });
			}
	   });
	}
	function Update(CLASS_ID) 
	{
		$.ajax({
			type: "POST",
			url: "frmclassmaster.aspx/GetExistingBatchDetails",
			data: "{CLASS_ID:'" + CLASS_ID + "',batchcode:'" + $('#ddlbatchcode option:selected').val() + "'}",
			contentType: "application/json; charset=utf-8",
			dataType: "json",
			success: function(msg) 
			{
				if (msg.d.length > 0) {
					$('#table1').show();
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
	function GetMaxStudent() 
	{
		$.ajax
		({
			type: "POST",
			url: "frmclassmaster.aspx/getmaxstudent",
			data: "{Batchcode:'" + $('#ddlbatch option:selected').val() + "',Std:'" + $('#ddlclass option:selected')[0].value + "'}",
			contentType: "application/json;charset-8",
			dataType: "json",
			success: function(msg) 
			{
				if (msg.d != 'null' || msg.d != null || msg.d != "") {
					$('#hiddenmaxstudent')[0].value = msg.d[0].NO;
					$('#txtreamining')[0].innerHTML = msg.d[0].Source;
					$('#hiddenmaxstudnet')[0].value = msg.d[0].Source;
				}
			},
			error: function() {
				jAlert("You are not deleting ");
			}
		});
}
function DoBlur1(ratiosss) {
    debugger;
    var totasdfsa = parseInt($('#txtreamining')[0].innerHTML);
//    var totalStudents = parseInt($('#hiddenmaxstudent')[0].value) + parseInt($("#hiddenstudb4update")[0].value);
//    $('#hiddenmaxStudUpdate')[0].value = parseInt(totalStudents) - parseInt($('#txtstrength')[0].value);
  
    if ($('#txtstrength')[0].value <= (totasdfsa) || $('#txtstrength')[0].value < 0) {

        $('#hiddenmaxstudent')[0].value = $('#txtstrength')[0].value;
        $('#btnsubmit').prop('disabled', null);

    } else {
       
         jAlert("Plz select proper student strength!", function (r) {
             $('#txtstrength')[0].value = "0";
             $('#btnsubmit').prop('disabled', 'disabled');
        });
        return;

 
        
    }
     
    

   
}
function onblurcalculation() {
    debugger;

		totalstudent = $('#hiddenmaxstudent')[0].value;
		$.ajax
		({
		    type: "POST",
		    url: "frmclassmaster.aspx/gettotalcount",
		    data: "{MaxStudentPerClas:'" + $('#txtstrength')[0].value + "', hiddenmaxstudent:'" + totalstudent + "',Batchcode:'" + $('#ddlbatch option:selected').val() + "',Std:'" + $('#ddlclass option:selected')[0].value + "',MAX:'" + $('#hiddenmaxstudnet')[0].value + "'}",
		    contentType: "application/json;charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        debugger;
		        var maxtotal = $('#hiddenmaxstudnet')[0].value;
		        if (totalstudent >= 0) {

		            totalstudent = maxtotal - totalstudent;
		            jAlert("Total Student Remaining:" + totalstudent, function (r) {
		                $('#txtreamining')[0].innerHTML = parseInt(totalstudent);
		            });
		        }
		        else {
		            jAlert("Student Distribution are full:" + totalstudent, function (r) {
		            });
		        }

		    },
		    error: function (msg) {
		        jAlert('Error Description:' + maxtotal, 'Error Message', function (r) {
		        });
		        return;
		    }
		});
	}
    </script>
    <input type="hidden" id="hiddenmaxstudnet" enableviewstate="true" />
    <input type="hidden" id="hiddenstudb4update" enableviewstate="true" />
    <input type="hidden" id="hiddenmaxstudent" enableviewstate="true" />
    <input type="hidden" id="hiddeStandard" enableviewstate="true" />
    <input type="hidden" id="hiddenClassID" enableviewstate="true" />
    <input type="hidden" id="hiddenCode" enableviewstate="true" />
    <input type="hidden" id="hiddenmaxStudUpdate" enableviewstate="true" />
   <%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
       Masters >> Start Date & End Date Master </span>--%>
         <div class="header" style="padding-left:0%;background-color:LIGHTSEAGREEN">
            <table align="center" style="font-size: 16px; font-family:Book Antiqua">
        <tr>
            <td id="g32" <%--style="display:none;"--%>>
            <a href="BatchCodeMaster.aspx" > <input type="radio" value="9" id="rbtmonth" class="inputRadio"
                name="menu" onclick="window.open('BatchCodeMaster.aspx','_self');" />&nbsp;&nbsp;SECTION&nbsp;&nbsp;</a>&nbsp;&nbsp;
            </td>
            <td id="g33" <%--style="display:none;"--%>>
            <a href="BatchMaster.aspx"><input type="radio" value="3"  id="rbtcomputer" class="inputRadio" 
               name="menu" onclick="window.open('BatchMaster.aspx','_self');" />&nbsp;&nbsp;STANDARD</a>&nbsp;&nbsp;
           </td>
           <td id="g34" <%--style="display:none;"--%>>
            <a href="frmclassmaster.aspx"><input type="radio"  value="3"  id="Radio1" class="inputRadio" 
               name="menu" onclick="window.open('frmclassmaster.aspx','_self');" />&nbsp;&nbsp;DIVISION</a>&nbsp;&nbsp;
            </td>

			 <td id="g35" <%--style="display:none;"--%>>
            <a href="SchoolAndEndDateMaster.aspx"><input type="radio" checked="checked" value="3"  id="SchoolStartEnd" class="inputRadio" 
               name="menu" onclick="window.open('SchoolAndEndDateMaster.aspx','_self');" />&nbsp;&nbsp;START & END DATE</a>&nbsp;&nbsp;
            </td>
       </tr>
       </table>
        </div>

	<br />
	<div>


	


		<%--<asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" CellPadding="4" HorizontalAlign="Center" Font-Size="15px"  Width="99%" ShowHeaderWhenEmpty="True" EmptyDataRowStyle-ForeColor="Red" EmptyDataRowStyle-Font-Size="Large" EmptyDataRowStyle-CssClass="text-center"  EmptyDataText="No records Found"  ShowFooter="True"
    OnRowEditing="GridView1_RowEditing"
    OnRowUpdating="GridView1_RowUpdating"
    OnRowCancelingEdit="GridView1_RowCancelingEdit" BackColor="White" BorderColor="#333333" BorderWidth="1px" BorderStyle="None">			                                        --%>

			<asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" DataKeyNames="CLASS_ID" 
				OnRowEditing="GridView1_RowEditing"
    OnRowUpdating="GridView1_RowUpdating"
    OnRowCancelingEdit="GridView1_RowCancelingEdit" ForeColor="#333333" CellPadding="4" HorizontalAlign="Center" GridLines="None" Font-Size="12px" AllowPaging="True"  OnPageIndexChanging="OnPageIndexChanging" ShowHeaderWhenEmpty="true" EmptyDataRowStyle-ForeColor="Red" EmptyDataRowStyle-Font-Size="Large" EmptyDataRowStyle-CssClass="text-center"  EmptyDataText="No records Found" PageSize="10" Width="99%" ShowFooter="true">
                                        <AlternatingRowStyle BackColor="White" />

    <Columns>
       
    

      <%-- <asp:TemplateField HeaderText="SR NO">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblRowNumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server"/>
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    <asp:Label ID="lblGrandTotal" runat="server" Text="PAGE" Font-Size="10px" style="margin-left:5px"></asp:Label>
                                                </FooterTemplate>
                                            </asp:TemplateField>  --%>
		 <asp:TemplateField HeaderText="SR.No">
           <%-- <ItemTemplate>
                <asp:Label ID="Label3" runat="server" Text='<%# Bind("CLASS_ID") %>'></asp:Label>
            </ItemTemplate>--%>
			   <ItemTemplate>
                  <asp:Label ID="lblRowNumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server"/>
                </ItemTemplate>                                                
            <EditItemTemplate>
                <asp:Label ID="Label4" runat="server"  Text='<%# Bind("CLASS_ID") %>'></asp:Label>
            </EditItemTemplate>
			 <FooterTemplate>
                      <asp:Label ID="lblGrandTotal" runat="server" Text="PAGE" Font-Size="10px" style="margin-left:5px"></asp:Label>
                  </FooterTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Section">
            <ItemTemplate>
                <asp:Label ID="Label5" runat="server" Text='<%# Bind("BatchCode") %>'></asp:Label>
            </ItemTemplate>
            <EditItemTemplate>
                <asp:Label ID="Label6" runat="server" Text='<%# Bind("BatchCode") %>'></asp:Label>
            </EditItemTemplate>
        </asp:TemplateField>

       
        <asp:TemplateField HeaderText="Standard">
            <ItemTemplate>
                <asp:Label ID="Label7" runat="server" Text='<%# Bind("Class_Name") %>'></asp:Label>
            </ItemTemplate>
            <EditItemTemplate>
                <asp:Label ID="Label8" runat="server" Text='<%# Bind("Class_Name") %>'></asp:Label>
            </EditItemTemplate>
        </asp:TemplateField>

       
        <asp:TemplateField HeaderText="Division">
            <ItemTemplate>
                <asp:Label ID="Label9" runat="server" Text='<%# Bind("Division") %>'></asp:Label>
            </ItemTemplate>
            <EditItemTemplate>
                <asp:Label ID="Label10" runat="server" Text='<%# Bind("Division") %>'></asp:Label>
            </EditItemTemplate>
        </asp:TemplateField>

    <asp:TemplateField HeaderText="Start Date">
    <ItemTemplate>
        <asp:Label ID="Label11" runat="server" Text='<%# Eval("start_school", "{0:dd/MM/yyyy}") %>'></asp:Label>
    </ItemTemplate>
    <EditItemTemplate>       
		<asp:TextBox ID="TextBox1" runat="server" CssClass="form-control Datim date-picker" Text='<%# Bind("start_school", "{0:dd/MM/yyyy}") %>' autocomplete="off" placeholder="DD/MM/YYYY" OnBlur="validateDateFormat(this);" OnKeyUp="formatDateInput(this);" Width="150"></asp:TextBox>
    </EditItemTemplate>
</asp:TemplateField>

<asp:TemplateField HeaderText="End Date">
    <ItemTemplate>
        <asp:Label ID="Label12" runat="server" Text='<%# Eval("end_school", "{0:dd/MM/yyyy}") %>'></asp:Label>
    </ItemTemplate>
    <EditItemTemplate>        
		<asp:TextBox ID="TextBox2" runat="server" CssClass="form-control Datim date-picker" Text='<%# Bind("end_school", "{0:dd/MM/yyyy}") %>' autocomplete="off" placeholder="DD/MM/YYYY" OnBlur="validateDateFormat(this);" OnKeyUp="formatDateInput(this);" Width="150"></asp:TextBox>
    </EditItemTemplate>
</asp:TemplateField>


      
        <asp:TemplateField HeaderText="Action">
            <ItemTemplate>
                <asp:Button ID="Button16" runat="server" CssClass="bg-primary vigbutton"  CommandName="Edit" Text="Edit"  />
            </ItemTemplate>
            <EditItemTemplate>
                <asp:Button ID="Button17" runat="server" CssClass="bg-success vigbutton" CommandName="Update" Text="Update" />
                <asp:Button ID="Button18" CssClass="bg-dange vigbuttonr" runat="server" CommandName="Cancel" Text="Cancel" />
            </EditItemTemplate>
        </asp:TemplateField>
    </Columns>

<EditRowStyle BackColor="White" />
                                        <FooterStyle BackColor="#214072" Font-Bold="True" ForeColor="White" />
                                        <HeaderStyle BackColor="#214072" Font-Bold="True" ForeColor="White" Font-Italic="False" Font-Size="12px" Height="50px" />
                                        <PagerStyle CssClass="cssPager" />
                                        <RowStyle BackColor="#f5f4f9" Height="32px" />				
                                        <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#60ef07" />				
                                        <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                        <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                        <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                        <SortedDescendingHeaderStyle BackColor="#4870BE" />
</asp:GridView>








	</div>
	

	 <%--=========================Date========================--%>
      <%--<link href='https://ajax.googleapis.com/ajax/libs/jqueryui/1.12.1/themes/ui-lightness/jquery-ui.css'rel='stylesheet'>--%>
    <script src="https://ajax.googleapis.com/ajax/libs/jqueryui/1.12.1/jquery-ui.min.js"></script>
    <%--=========================Date===End=====================--%>
 <script src="https://code.jquery.com/jquery-1.9.1.js"></script>
<script src="https://code.jquery.com/ui/1.11.0/jquery-ui.js"></script>
<script src="https://cdnjs.cloudflare.com/ajax/libs/jquery.mask/1.14.10/jquery.mask.js"></script>
	<script type="text/javascript">
        $(document).ready(function () {
            debugger;
            $('.Datim').datepicker({
                dateFormat: 'dd/mm/yy',
                defaultDate: "getDate"
            });
            $('.Datim').keypress(function () {
                debugger;
                if ($(this).val().length == 2) {
                    $(this).val($(this).val() + "/");
                } else if ($(this).val().length == 5) {
                    $(this).val($(this).val() + "/");
                }
                else if ($(this).val().length === 10) { return false; }
            });
        })
    function formatDateInput(inputElement) {
        var value = inputElement.value.replace(/\D/g, ''); // Remove non-numeric characters
        if (value.length >= 3) {
            value = value.slice(0, 2) + '/' + value.slice(2);
        }
        if (value.length >= 6) {
            value = value.slice(0, 5) + '/' + value.slice(5, 9);
        }
        inputElement.value = value;
    }

    function validateDateFormat(inputElement) {
        var datePattern = /^(0[1-9]|[12][0-9]|3[01])\/(0[1-9]|1[0-2])\/\d{4}$/; // Pattern for dd/MM/yyyy
        var dateValue = inputElement.value.trim();

        if (dateValue && !datePattern.test(dateValue)) {
            alert("Please enter the date in the format dd/MM/yyyy.");
            inputElement.focus(); // Focus back on the field
        }
    }
    </script>


 
     
      
</asp:Content>
