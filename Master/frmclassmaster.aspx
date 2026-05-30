<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="frmclassmaster.aspx.cs" Inherits="Master_frmclassmaster"  %>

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

        //GetMenuSubmDetails("32");
        $('#txtromankey').val("0");
        //$('#table2').hide();
        $('#table2').show();
        $('#table1').hide();
        $('#btnsubmit').hide();
		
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
                //fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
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
		$('#txtav').hide();
        $('#txtaddrow').hide();
        $('#txtdivrow').show();
        $('#txtschooldate').show();
        if (ratio.value == '1') {
            $('#txtdivrow').hide();
            $('#txtschooldate').hide();
			$('#tblbutton').hide();
            $('#txtaddrow').show();
        }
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
			if ($('input[name=radiobutton]:checked').val() == "1") {
				fninsertBatch2();
			}
			else {
				fninsertBatch1();
            }
		}
        function fninsertBatch2() {
			debugger;
			$('#wait').show();
            if ($('#txtromankey option:selected').val() == "0" || $('#txtromankey option:selected').text().toLowerCase() == "select") {
                jAlert('Please Select Roman Key', 'Information Message', function (r) {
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
                jAlert('Please select class', 'Information Message', function (r) {
                    $('#ddlclass').focus();
                });
                return;
            }
			$('#btnsubmit').attr('disabled', 'disabled');
            var table = document.getElementById("txtav");

            var rowCount = table.rows.length;
			var colCount = table.rows[0].cells.length;
			var newrowcount = 0;
			var currentcount = 0;
            var arrronumber = [];

			for (var i = 1; i < rowCount; i++) {
				if (table.rows[i].cells[1].getElementsByTagName("input")[0].value != '') {
                    arrronumber.push(i);
                    newrowcount++;

                    var ListDetails =
                        [
                            $('#ddlbatch option:selected').val(), //0
                            $('#ddlclass option:selected')[0].value,
                            $('#txtromankey option:selected').text(),
                            $('input[name=radiobutton]:checked').val(),
                            $('#hiddenClassID')[0].value,
                            table.rows[i].cells[2].getElementsByTagName("input")[0].value,
                            table.rows[i].cells[1].getElementsByTagName("input")[0].value,
                            $('#hiddenmaxStudUpdate')[0].value,
                            // $('#ddlclassteacher option:selected')[0].value,
                            table.rows[i].cells[3].getElementsByTagName("input")[0].value,
                            table.rows[i].cells[4].getElementsByTagName("input")[0].value //9
                        ];

                    var jsonText = JSON.stringify({ ilist: ListDetails });
                    $.ajax
                        ({
                            type: "POST",
                            data: jsonText,
                            url: "frmclassmaster.aspx/InsertupdateBatchDetails",
                            contentType: "application/json; charset=utf-8",
                            dataType: "json",
							success: function (msg) {
								debugger;
								if (msg.d != "") {
									debugger;
									currentcount++;
									if (msg.d == '10') {
                                        jAlert('Division details already Existed.', 'Information Message', function (r) {
										});
                                        arrronumber
									}
                                    if (msg.d == '100') {
										var columnNo = arrronumber[currentcount-1];
										$('#hiddenmaxstudent')[0].value = table.rows[columnNo].cells[2].getElementsByTagName("input")[0].value;
                                          parseInt($('#txtreamining')[0].innerHTML);
										$('#hiddenmaxstudnet')[0].value = 0;
										$('#hiddenmaxstudnet')[0].value = parseInt($('#txtreamining')[0].innerHTML);
                                        onblurcalculation();
                                    }
									if (currentcount == newrowcount) {
                                        $('#wait').hide();
                                        jAlert('Division details inserted.', 'Information Message', function (r) {
                                      
                                            window.location.reload()
                                        });
                                    }

                                }
                                else {
                                    jAlert('Operation not executed, contact to administrator..', 'Error Message', function (r) {
                                        window.location.reload()
                                    });
                                    return;
                                }
                            },
                            error: function (msg) {
                                jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                                    window.location.reload()
                                });
                                return;
                            }
                        });
                }
				
            }
           
        }
	function fninsertBatch1() {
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
        debugger;
        var selectedValue = $('#ddlbatchcode').val();
        var gvdlgdlk = $('#ddlbatchcode option:selected').val();
        if (selectedValue == "-1" || selectedValue == "undefined") {
            jAlert('Please select Section', 'Information Message', function () {
                $('#ddlbatchcode').focus();
            });
            return;
        }
		$.ajax({
			type: "POST",
			url: "frmclassmaster.aspx/GetExistingBatchDetails",
			data: "{CLASS_ID:'" + CLASS_ID + "',batchcode:'" + $('#ddlbatchcode option:selected').val() + "'}",
			contentType: "application/json; charset=utf-8",
			dataType: "json",
			success: function(msg) 
            {
				if (msg != "null" && msg != null) {
					if (msg.d != "null" && msg.d != null) {
						if (msg.d.length > 0) {
							if (CLASS_ID == "0") {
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
						} else {
							jAlert('Record not found', 'Information Message', function (r) { $('#txtorgid').focus(); });
						}
					} else {
						jAlert('Record not found', 'Information Message', function (r) { $('#txtorgid').focus(); });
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

        // Function to add a new row with textboxes
		function AddRow() {
			debugger
			$('#txtav').show();
  
            var table = document.getElementById("txtav").getElementsByTagName('tbody')[0];
            var newRow = table.insertRow();
			var count = table.rows.length + 1;
            var cell1 = newRow.insertCell(0);
            var cell2 = newRow.insertCell(1);
            var cell3 = newRow.insertCell(2);
            var cell4 = newRow.insertCell(3);
            var cell5 = newRow.insertCell(4);
            var cell6 = newRow.insertCell(5);

            // Adding textboxes to each cell
			cell1.innerHTML = table.rows.length;
            cell2.innerHTML = '<input id="txtdivision' + count+'" class="form-control input-sm" maxlength="5" onKeyPress="return ValidateAlpha(event);" style="width: 133px;" />';
            cell3.innerHTML = '<input id="txtstrength' + count +'" class="form-control input-sm" style="width: 134px" value="0" onkeydown="fnNumericvalidation(this);" onblur="DoBlur1(this);" onkeyup="OnRadioClick1(this);" />';
            cell4.innerHTML = '<input id="txtstartdate' + count +'" onfocus="DoFocus(this);" style="width: 140px;" onblur="DoBlur(this);" class="form-control input-sm" />';
			cell5.innerHTML = '<input id="txtenddate' + count + '" onfocus="DoFocus(this);" style="width: 140px;" onblur="DoBlur(this);" class="form-control input-sm" />';
            $("#txtstartdate" + count).mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtenddate" + count).mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtstartdate" + count)[0].value = fngetDate();
            $("#txtenddate" + count)[0].value = fngetDate();
			cell6.innerHTML = '<button class="btn btn-danger" onclick="RemoveRow(this);">Remove</button>';

            newRow.querySelectorAll('input').forEach(function (input) {
                input.addEventListener('keydown', function (event) {
                    if (event.key === "Enter") {
                        event.preventDefault();
                    }
                });
            });
        }

      
		function RemoveRow(button) {
			debugger;
            var row = button.closest('tr');
            row.remove();
		}

        //document.getElementById('btclear').addEventListener('keydown', function (event) {
        //    if (event.key === "Enter") {
        //        event.preventDefault();
        //    }
        //});

        function OnRadioClick1(ratio) {
            debugger;
            var totasdfsa = parseInt($('#txtreamining')[0].innerHTML);
            if (ratio.value != '' ) {
                var total = 0;

                var table = document.getElementById("txtav");
                var rowCount = table.rows.length;
                var colCount = table.rows[0].cells.length;

                for (var i = 1; i < rowCount; i++) {
                    var cellValue = parseFloat(table.rows[i].cells[2].getElementsByTagName("input")[0].value) || 0;
                    total += cellValue;

                }
				if (total > totasdfsa) {
					jAlert("⚠ Remaining students exceeded the maximum allowed limit!", function (r) {
                        $('#tblbutton').hide();
					});
					return;

				}
				else {
					$('#tblbutton').show();
                }

                }

        }
    </script>
    <input type="hidden" id="hiddenmaxstudnet" enableviewstate="true" />
    <input type="hidden" id="hiddenstudb4update" enableviewstate="true" />
    <input type="hidden" id="hiddenmaxstudent" enableviewstate="true" />
    <input type="hidden" id="hiddeStandard" enableviewstate="true" />
    <input type="hidden" id="hiddenClassID" enableviewstate="true" />
    <input type="hidden" id="hiddenCode" enableviewstate="true" />
    <input type="hidden" id="hiddenmaxStudUpdate" enableviewstate="true" />
    <%--<span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
       Masters >> Division Master </span>--%>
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
            <a href="frmclassmaster.aspx"><input type="radio" checked="checked" value="3"  id="Radio1" class="inputRadio" 
               name="menu" onclick="window.open('frmclassmaster.aspx','_self');" />&nbsp;&nbsp;DIVISION</a>&nbsp;&nbsp;
            </td>
			<td id="g35" <%--style="display:none;"--%>>
            <a href="SchoolAndEndDateMaster.aspx"><input type="radio" value="3"  id="SchoolStartEnd" class="inputRadio" 
               name="menu" onclick="window.open('SchoolAndEndDateMaster.aspx','_self');" />&nbsp;&nbsp;START & END DATE</a>&nbsp;&nbsp;
            </td>
       </tr>
       </table>
        </div>
    <div class="header" style="background-color:#D6E5F5;color:#050D14; font-family:Book Antiqua;padding-left:0px;">
    <center>
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
            onclick="OnRadioClick(this);" />&nbsp;&nbsp;+CREATE&nbsp;&nbsp;<input type="radio" value="2"
                id="rbtexisting" class="inputRadio" checked="checked" name="radiobutton" onclick="OnRadioClick(this);" style="display:none;"/><%--&nbsp;&nbsp;UPDATE--%>
                </center>
    </div>
    <div class="form">
        <table width="100%" class="data-table" id="table1" style="font-family:Book Antiqua;width:60%;">
            <%--<tr>
                <td colspan="4" style="height: 5px;">
                </td>
            </tr>--%>
            <tr>
                <td class="col-sm-2" style="width: 30%;"  align="right" top: 0px; left: 0px;">
                    Section
                </td>
                <td class="col-sm-2">
                    <select id="ddlbatch" style="width: 134px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="col-sm-2" align="right" >
                    Remaining Student
                </td>
                <td class="Label" style="width: 134px" align="left" id="txtreamining" >
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right">
                   Standard
                </td>
                <td class="col-sm-2">
                    <select id="ddlclass" style="width: 134px" 
                        class="form-control input-sm" onchange="GetMaxStudent(this);">
                    </select>
                </td>
                <td class="col-sm-2" align="right">
                    Roman Keyword
                </td>
                <td>
                    <%--<input id="txtromankey" style="width: 134px" class="form-control input-sm"
                        maxlength="5" onKeyPress="return ValidateAlpha(event);" />--%>
                        <select id="txtromankey" style="width: 134px; font-family:Book Antiqua" class="form-control input-sm"  disabled="disabled">
                       <%-- <option value="0">Select</option>
                        <option value="1">PG</option>
                        <option value="2">NR</option>
                        <option value="3">JR</option>
                        <option value="4">SR</option>
                        <option value="5">I</option>
                        <option value="6">II</option>
                        <option value="7">III</option>
                        <option value="8">IV</option>
                        <option value="9">V</option>
                        <option value="10">VI</option>
                        <option value="11">VII</option>
                        <option value="12">VIII</option>
                        <option value="13">IX</option>
                        <option value="14">X</option>--%>
                       <%-- <option value="14">XI-COMMMERCE</option>
                        <option value="14">XI-SCIENCE</option>
                        <option value="14">XI-ARTS</option>
                        <option value="14">XII-COMMMERCE</option>
                        <option value="14">XII-SCIENCE</option>
                        <option value="14">XII-ARTS</option>--%>
                    </select>
                </td>
            </tr>
            <tr>
                <%-- <td class="Label" align="right">
                    Class &nbsp;
                </td>
                <td>
                    <input id="txtclassnumber"  onblur="DoBlur(this);" class="form-control input-sm"
                        maxlength="2" />
                </td>--%>
            </tr>
            <tr id="txtdivrow">
                <td class="col-sm-2" align="right">
                    Division
                </td>
<%--                   <td style="width: 10%;">
                    <select id="ddldivision" style="width: 145px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>--%>
                <td class="col-sm-2">
                    <input id="txtdivision" class="form-control input-sm"
                        maxlength="5" onKeyPress="return ValidateAlpha(event);" style="width: 133px;" />
                </td>
                <td class="col-sm-2" align="right">
                    Max Student's in Division
                </td>
                <td>
                    <input id="txtstrength"  class="form-control input-sm" style="width: 134px"
                        value="0" onkeydown="fnNumericvalidation(this);"  onblur="DoBlur1(this);" />
                </td>
            </tr>

             <tr id="txtschooldate">
                <td class="Label" align="right" style="width: 30%;">
                    School Start&nbsp;&nbsp;
                </td>
                <td style="width: 10%;">
                    <input id="txtstartdate" onfocus="DoFocus(this);" style="width: 140px;" onblur="DoBlur(this);"
                        class="form-control input-sm" />
                </td>

                 <td class="Label" align="right" style="width: 30%;">
                    School End&nbsp;&nbsp;
                </td>
                <td style="width: 10%;">
                    <input id="txtenddate" onfocus="DoFocus(this);" style="width: 140px;" onblur="DoBlur(this);"
                        class="form-control input-sm" />
                </td>
               
            </tr>
			 <tr id="txtaddrow" style="display:none;"> <td colspan="4">
				     <input class="btn btn-primary" id="btadd" value="+" type="button" onclick="AddRow();" />
			                     </td></tr>
 <%--              <tr>
                <td class="col-sm-2" style="width: 30%;"  align="right" top: 0px; left: 0px;">
                    Class Teachers
                </td>
                <td class="col-sm-2">
                    <select id="ddlclassteacher" style="width: 134px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                </tr>--%>

        </table>
		<table class="table table-condensed table-bordered data-table" style="width: 60%; display: none; font-family:Book Antiqua;text-align:center;" id="txtav">
			 <thead> <tr><th style="background-color: rgb(32, 178, 170);text-align: center;">Sr No</th>
				<th style="background-color: rgb(32, 178, 170);text-align: center;">Division</th>
				 <th style="background-color: rgb(32, 178, 170);text-align: center;">Max Student</th>
				 <th style="background-color: rgb(32, 178, 170);text-align: center;">School Start Date</th>
				 <th style="background-color: rgb(32, 178, 170);text-align: center;">School End Date</th>
				 <th style="background-color: rgb(32, 178, 170);text-align: center;">Actions</th></tr> </thead><tbody></tbody></table>

       <table class="table table-condensed table-bordered data-table" style="width: 100%; display: none; font-family:Book Antiqua" id="table2">
            <tr>
                <td class="Label" align="right" style="width: 45%;">
                    Section
                </td>
                <td>
                   <select id="ddlbatchcode" style="width: 134px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td id="remainingstdent">
                </td>
            </tr>
        </table>
        <table style="width:100%; font-family:Book Antiqua" id="tblbutton" class="table table-striped">
        <tr>
            <td colspan="4" align="center" style="border: none;">
                <input class="btn btn-primary" id="btnsubmit" value="Submit" type="button" onclick="fninsertBatch();" />
                <input class="btn btn-danger" id="btnclear" value="Refresh" type="button" onclick="location.reload();" />
                <input class="btn btn-primary" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
            </td>
            </tr>
        </table>
        
        <table id="autocompleteTable" class="table table-condensed table-bordered data-table" align="center" style="width:80%;display: none; font-family:Book Antiqua">
            <tr style="font-family:Book Antiqua; color:Blue">
                <td style="width: 5%; color:Blue; font-weight:bold;" align="center">
                    <b>Sr No</b>
                </td>
                <td style="width: 15%; color:Blue; font-weight:bold;" align="left">
                    <b>Section</b>
                </td>
                <td style="width: 25%; color:Blue; font-weight:bold;" align="left">
                    <b>Standard</b>
                </td>
                <td style="width: 25%; color:Blue; font-weight:bold;" align="left">
                    <b>Division</b>
                </td>
                <td style="width: 5%; color:Blue; font-weight:bold;" align="center">
                    <b>Update</b>
                </td>
                <%--<td>
                    Delete
                </td>--%>
            </tr>
        </table>
    </div>
     <div align="center" id="wait" style="display: none;">
            <%--<div style="text-align: center; vertical-align: middle; font-family: Verdana; color: Blue;
                position: absolute; top: 50%; left: 56%; margin-left: -88px; font-size: small;
                background-color: Gray" id="dvProgress" runat="server">
                Please Wait ...<img src="../images/load.gif" style="vertical-align: middle" alt="Processing" />
            </div>--%>
        </div>
</asp:Content>
