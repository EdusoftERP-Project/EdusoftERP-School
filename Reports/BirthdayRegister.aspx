<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="BirthdayRegister.aspx.cs" Inherits="Reports_BirthdayRegister"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
<script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../fancyapps/lib/jquery.mousewheel-3.0.6.pack.js" type="text/javascript"></script>
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5"
        media="screen" />
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <style type="text/css">
        .fancybox-custom .fancybox-skin
        {
            -box-shadow: 0 0 50px #222;
        }
    </style>
<script type="text/javascript">
    $(document).ready(function () {
        //fngetdataToday();
        $('#wait').hide();
        $("#txtstartdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
        $("#txtenddate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
        $("#txtstartdate")[0].value = fngetDate();
        $("#txtenddate")[0].value = fngetDate();
        
        //$("#txtdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
        //$("#txtdate")[0].value = fngetDate();
        $("#txtyear").mask("9999", { placeholder: 'yyyy' });
        //$("#txtyear")[0].value = fngetYear();
        $("#txtdate").mask("99", { placeholder: 'yyyy' });
        $("#txtdate")[0].value = fngetDate1();
        $("#txtyear")[0].value = "";
        $('#ddlclass').val("0");
        fngetbatchcode("4");
        $('#ddlbatch').bind('change', function () {
            deleteRow('autocompleteTable');
            if ($(this).val() != "0") {
                fngetStandard($('#ddlbatch option:selected').text());
            }
        });
        $('#ddlclass').bind("change", function () {
            if ($(this).val() != "0") {
                fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
            }
        });
        $('#ddlbatch').val("0");
        $('#ddldivision').get(0).options.length = 0
        $('#ddldivision').get(0).options[0] = new Option("Select", "0");

        $("#txtstartdate").blur(function () {
            if ($("#txtstartdate")[0].value == "") {
                jAlert('Please Enter start date', 'Enter Start Date', function (r) {
                    $("#txtstartdate").focus();
                });
            }
            else {
                return validateDate($("#txtstartdate")[0].value, $("#txtstartdate"));
            }
        });
        $("#txtenddate").blur(function () {
            if ($("#txtenddate")[0].value != "") {
                if ($("#txtenddate")[0].value == "") {
                    jAlert('Please Enter end date', 'Enter Start Date', function (r) {
                        $("#txtenddate").focus();
                    });
                }
                else {
                    return validateDate($("#txtenddate")[0].value, $("#txtenddate"));
                }
            }
        });
        //$("#txtdate").blur(function () {
        //    if ($("#txtdate")[0].value != "") {
        //        if ($("#txtdate")[0].value == "") {
        //            jAlert('Please Enter date', 'Enter Date', function (r) {
        //                $("#txtdate").focus();
        //            });
        //        }
        //        else {
        //            return validateDate($("#txtdate")[0].value, $("#txtdate"));
        //        }
        //    }
        //});
        //$("#txtyear").blur(function () {
        //    if ($("#txtyear")[0].value != "") {
        //        if ($("#txtyear")[0].value == "") {
        //            jAlert('Please Enter year', 'Enter year', function (r) {
        //                $("#txtyear").focus();
        //            });
        //        }
        //        else {
        //            return validateYear($("#txtyear")[0].value, $("#txtyear"));
        //        }
        //    }
        //});
        
        $("#txtstartdate").focus();


        $('#chkselectall').bind('change', function (e) {

            var a;

            var cnt = $('input[class="checkbox1"]:checked').length;
            if ($("#chkselectall").is(':checked')) {
                $('input[class="checkbox1"]').attr("checked", "checked");

            }
            else {
                $('input[class="checkbox1"]').attr("checked", false);
            }
        });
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
				jAlert('Please Enter valid date', 'Enter Valid Date', function(r) 
				{
				   
					$(FieldName).focus();
				});
			}
		}
	}
    //function validateYear(FromDate, FieldName) {
    //    if (FromDate != "") {
    //        var filter = new RegExp("/^(19[5-9]\d|20[0-4]\d|9999)$/");
    //        if (filter.test(FromDate)) {
    //        }
    //        else {
    //            jAlert('Please Enter valid year', 'Enter Valid year', function (r) {
    //                $(FieldName).focus();
    //            });
    //        }
    //    }
    //}
	   
	function fngetBatchCodeOnKeyPressed(control) 
	{
		if($(control)[0].value!="")
		{
			$.ajax({
				type: "POST",
				url: "../MasterPage/Default.aspx/GetBatchCodeOnKeyEnter",
				data: "{BatchCode:'"+$(control)[0].value+"'}",
				contentType: "application/json; charset=utf-8",
				dataType: "json",
				success: function(msg) 
				{
					$(control).autocomplete
					({ 
						source: msg.d, 
						selectFirst: true,
						select: function(event, ui) 
						{
							   var loc_array = ui.item.value.split('|');
							   $(control)[0].value = LTrim(RTrim(loc_array[0])); 
							   $('#hiddenbatchid')[0].value = LTrim(RTrim(loc_array[5]));  
							   fnGetClass(0);                          
								return false;
						}
					});
				},
				error: function(msg) 
				{
					jAlert('Error Description:'+msg.d, 'Error Message', function(r) 
					{
						control.focus();
					});
					return;
				}
			});
		}
	}
	function ShowmodaldialogueBox() {
	    $('#wait').show();
		if($('input[name="Chkdatemonth"]:checked').val()==1)
		{
			if($('#txtstartdate')[0].value=="")
			{
				jAlert('Please select start date', 'Information Message', function(r)
				{
					$('#txtstartdate').focus();
				});
				return;
			}  
			if($('#txtenddate')[0].value=="")
			{
				jAlert('Please select end date', 'Information Message', function(r)
				{
					$('#txtenddate').focus();
				});
				return;
			}  
		}
		else  if($('input[name="Chkdatemonth"]:checked').val()==2)
		{
			if ($('#ddlmonth option:selected').val() == "0" || $('#ddlmonth option:selected').text == "Select")
			{
				jAlert('Please select month', 'Information Message', function(r)
				 {
					$('#ddlmonth').focus();
				});
				return;
			}
		}
//            if($('#hiddenbatchid')[0].value=="")
//            {
//                jAlert('Please select batch', 'Information Message', function(r)
//                {
//                    $('#ddlbatch').focus();
//                });
//                return;
//            }  
	   var ListDetails = 
	   [ 
		   $('#hiddenbatchid')[0].value,
		   $('#ddlmonth option:selected').val(),
		   $('#txtstartdate')[0].value,
		   $('#txtenddate')[0].value,
		   $('#ddlclass option:selected').val(),
		   $('#ddldivision option:selected').text(),
		   $('input[name="Chkdatemonth"]:checked').val(),
		   $('#ddlbatch option:selected').val()
	   ];
		var jsonText = JSON.stringify({ ilist: ListDetails });            
		$.ajax({
			type: "POST",
			url: "BirthdayRegister.aspx/ViewFile",
			data:jsonText,
			contentType: "application/json;charset=utf-8",
			dataType: "json",
			success: function()
			{
					window.open('../reports/ReportViewer.aspx?FileName=birthdayRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:620px;dialogHide:true;help:no;scroll:yes');
					$('#wait').hide();
            },
			error: function() 
			{
				$('#btndownload').attr('disabled', 'disabled');
				$('#btnview').attr('disabled', 'disabled');
				$('#wait').hide();
            }
		});
	}
    function DownLoaddialogueBox() {
        $('#wait').show();
	  if($('input[name="Chkdatemonth"]:checked').val()==1)
		{
			if($('#txtstartdate')[0].value=="")
			{
				jAlert('Please select start date', 'Information Message', function(r)
				{
					$('#txtstartdate').focus();
				});
				return;
			}  
			if($('#txtenddate')[0].value=="")
			{
				jAlert('Please select end date', 'Information Message', function(r)
				{
					$('#txtenddate').focus();
				});
				return;
			}  
		}
		else if($('input[name="Chkdatemonth"]:checked').val()==2)
		{
			if ($('#ddlmonth option:selected').val() == "0" || $('#ddlmonth option:selected').text == "Select")
			{
				jAlert('Please select month', 'Information Message', function(r)
				 {
					$('#ddlmonth').focus();
				});
				return;
			}
		}
//            if($('#hiddenbatchid')[0].value=="")
//            {
//                jAlert('Please select batch', 'Information Message', function(r)
//                {
//                    $('#ddlbatch').focus();
//                });
//                return;
//            }  
	   var ListDetails = [ 
	   $('#hiddenbatchid')[0].value,
	   $('#ddlmonth option:selected').val(),
	   $('#txtstartdate')[0].value,
	   $('#txtenddate')[0].value,
	   $('#ddlclass option:selected').val(),
	   $('#ddldivision option:selected').text(),
	   $('input[name="Chkdatemonth"]:checked').val(),
	   $('#ddlbatch option:selected').val()
		   ];
		var jsonText = JSON.stringify({ ilist: ListDetails });
		$.ajax({
			type: "POST",
			url: "BirthdayRegister.aspx/DownLoadFile",
			data:jsonText,
			contentType: "application/json;charset=utf-8",
			dataType: "json",
			success: function() 
			{
					window.location='Downloadfile.aspx/NormalExcelFile?Heading=Birthday Register&Name=Birthday';
					$('#wait').hide();
            },
			error: function() 
			{
			   // alert(msg.d);
				$('#btndownload').attr('disabled', 'disabled');
				$('#btnview').attr('disabled', 'disabled');
				$('#wait').hide();
			}
		});
}


function fngetdataexcel() {
    $('#wait').show();
    debugger;

    window.location = 'BirthdayRegister.aspx?Heading=Birthday Register&Name=Birthday'; // For ALL Batches
        $('#wait').hide();
    
}

    function fngetdataToday() {
        $('#wait').show();
  
    var ListDetails =
	   [
		   $('#hiddenbatchid')[0].value,
		   $('#ddlmonth option:selected').val(),
		   $('#txtstartdate')[0].value,
		   $('#txtenddate')[0].value,
		   $('#ddlclass option:selected').val(),
		   $('#ddldivision option:selected').text(),
		   $('input[name="Chkdatemonth"]:checked').val(),
		   $('#ddlbatch option:selected').text(),
           $('#txtdate')[0].value,
		   $('#txtyear')[0].value
	   ];
  //  $('#btnsubmit').attr('disabled', true);
    var jsonText = JSON.stringify({ ilist: ListDetails });
    deleteRow('autocompleteTable');
    $.ajax({
        type: "POST",
        data: jsonText,
        url: "BirthdayRegister.aspx/GetBirthdaytoday",
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        success: function (msg) {
            if (msg != "null" && msg != null) {
                if (msg.d.length > 0) {
                    debugger;
                    deleteRow('autocompleteTable');
                    addTableRow('#autocompleteTable', msg);
                    $('#btndownload').attr('disabled', null);
                    $('#btnview').attr('disabled', null);
                    $('#wait').hide();
                }
                else {
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                    $('#wait').hide();
                    jAlert('Today there is no Birthday.', 'Information Message', function (r) {
                        $('#txtstartdate').focus();

                    });
                }
            }
        },
        error: function (msg) {
            alert(msg.d);
            $('#btndownload').attr('disabled', 'disabled');
            $('#btnview').attr('disabled', 'disabled');
            $('#wait').hide();
        }
    });
}

    function fngetdata() {
        if ($('#ddlmonth option:selected').val() == "0" || $('#ddlmonth option:selected').text == "Select") {
            jAlert('Please select month', 'Information Message', function (r) {
                $('#ddlmonth').focus();
            });
            return;
        }
        $('#wait').show();
//		if($('input[name="Chkdatemonth"]:checked').val()==1)
//		{
//			if($('#txtstartdate')[0].value=="")
//			{
//				jAlert('Please select start date', 'Information Message', function(r)
//				{
//					$('#txtstartdate').focus();
//				});
//	return;
//                BYDATE();
//			}  
//			if($('#txtenddate')[0].value=="")
//			{
//				jAlert('Please select end date', 'Information Message', function(r)
//				{
//					$('#txtenddate').focus();
//				});
//				return;
//			}  
//		}
//		else if($('input[name="Chkdatemonth"]:checked').val()==2)
//		{
//			if ($('#ddlmonth option:selected').val() == "0" || $('#ddlmonth option:selected').text == "Select")
//			{
//				jAlert('Please select month', 'Information Message', function(r)
//				 {
//					$('#ddlmonth').focus();
//				});
//				return;
//			}
//		}
	   var ListDetails = 
	   [ 
		   $('#hiddenbatchid')[0].value,
		   $('#ddlmonth option:selected').val(),
		   $('#txtstartdate')[0].value,
		   $('#txtenddate')[0].value,
		   $('#ddlclass option:selected').val(),
		   $('#ddldivision option:selected').text(),
		   $('input[name="Chkdatemonth"]:checked').val(),
		   $('#ddlbatch option:selected').text(),
           $('#txtdate')[0].value,
		   $('#txtyear')[0].value
	   ];
	   //$('#btnsubmit').attr('disabled',true);
		var jsonText = JSON.stringify({ ilist: ListDetails });
		deleteRow('autocompleteTable');
		$.ajax({
		    type: "POST",
		    data: jsonText,
		    url: "BirthdayRegister.aspx/GetBirthday",
		    contentType: "application/json;charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        if (msg != "null" && msg != null) {
		            if (msg.d.length > 0) {
		                debugger;
		                deleteRow('autocompleteTable');
		                addTableRow('#autocompleteTable', msg);
		                $('#btndownload').attr('disabled', null);
		                $('#btnview').attr('disabled', null);
		                $('#wait').hide();
		            }
		            else {
		                $('#btndownload').attr('disabled', 'disabled');
		                $('#btnview').attr('disabled', 'disabled');
		                $('#wait').hide();
                        jAlert('Record is not there.', 'Information Message', function (r) {
		                    $('#txtstartdate').focus();
		              
		                });
		            }
		        }
		    },
		    error: function (msg) {
		        alert(msg.d);
		        $('#btndownload').attr('disabled', 'disabled');
		        $('#btnview').attr('disabled', 'disabled');
		        $('#wait').hide();
		    }
		});
	}
	function addTableRow(jQtable, msg, item) {
	    debugger;
        $('#btnaddmobile').show();
        $('#btnaddemail').show();
        $('#btnmoti').show();
		var table = document.getElementById(jQtable.replace('#', ''));
		jQtable = $(jQtable);
		for(var z=0;z< msg.d.length;z++)
		{                          
			var count = table.rows.length;
			jQtable.each(function () {
			    var $table = $(this);
			    var n = $('tr:last td', this).length + 1;
			    var tds;
			    if (((count) % 2) === 0)
			        tds = "<tr class='odd'>";
			    else
			        tds = "<tr class='even'>";
			    for (var i = 0; i < 7; i++) {
			        if (i == 0) {
			            tds += "<td style='width:5%;'align='center'>";
			            tds += "<input type='checkbox'  class='checkbox1' name=checkbox" + count + " id='chk_" + count + "' value='' /> ";
			            tds += "<input type='hidden' id='hiddenphn_" + count + "' value='" + msg.d[z].FatherMobile + "' enableviewstate='true' />"
                        tds += "<input type='hidden' id='hiddeemail_" + count + "' value='" + msg.d[z].SelfMail + "' enableviewstate='true' />"
                        tds += "<input type='hidden' id='hiddenchat_" + count + "' value='" + msg.d[z].StudentCode + "' enableviewstate='true' />"
			            tds += "</td>";
                        }
			           if (i == 1) {
			                tds += "<td style='width:5%;'align='center' >";
			                tds += count;
			                tds += "</td>";
			            }
			        
			        else if (i == 2) {
			            tds += "<td style='width:25%;' align='left' >";
			            tds += msg.d[z].Name;
			            tds += "</td>";
			        }
			        
			        else if (i == 3) {
			            tds += "<td style='width:10%;'align='left' >";
			            tds += msg.d[z].strClass;
			            tds += "</td>";
			        }
			        else if (i == 4) {
			            tds += "<td style='width:5%;'>";
			            tds += msg.d[z].RollNumber
			            tds += "</td>";
			        }
			        else if (i == 5) {
			            tds += "<td style='width:15%;' >";
			            tds += msg.d[z].BirthDate;
			            tds += "</td>";
			        }
			        else if (i == 6) {
			            tds += "<td style='width:15%;'>";
			            tds += msg.d[z].AC;
			            tds += "</td>";
			        }
			    }
			    tds += '</tr>';
			    //total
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
	function DownloadFile()
	{
		$("#Button1").click(function(e) 
		{
			 window.open('data:application/vnd.ms-excel,' + $('#name').html());
		});            
	}
	function OnRadioClick(ratio) {
	    $('#chkselectall').prop('checked', false);
        $('#btnaddmobile').css('display', 'none');
        $('#btnaddemail').css('display', 'none');
		$('#ddlmonth').val("0");
		fngetbatchcode("4");
		$('#btnsubmit').attr('disabled',false);
		$('#ddlbatch').val("0");
		$('#ddldivision').val("0");
		$('#ddlclass').val("0");
		$('#txtstartdate')[0].value="";
		$('#txtenddate')[0].value="";
		$("#txtstartdate")[0].value=fngetDate();
		$("#txtenddate")[0].value=fngetDate();
		deleteRow('autocompleteTable');
		if (ratio.value == "1")
		{
			$('#rbtdate').prop('checked', 'checked');                   
			$('#rbtmonth').prop('checked', null); 
			$('#trdate').show();  
			$('#trmonth').hide();   
			$('#ddlclass').val("0"); 
			$('#txtstartdate').focus();    
			$('#ddldivision').get(0).options.length=0
			$('#ddldivision').get(0).options[0] = new Option("Select", "0");     
		}
		else if (ratio.value == "2")
		{
			$('#rbtmonth').prop('checked', 'checked');
			$('#rbtdate').prop('checked', null);
			$('#trmonth').show(); 
			$('#trdate').hide(); 
			$('#ddlclass').val("0");
			$('#ddlmonth').focus();       
			$('#ddldivision').get(0).options.length=0
			$('#ddldivision').get(0).options[0] = new Option("Select", "0");  
		}
}
function fnGetPage() {
    myfunction($("#myfancy"));
}
function fnGetMailPage() {
    myfunction($("#myfancymail"));
}
function myfunction(me) {
    // $(me)[0].click();
    $(me).fancybox({
        'autoScale': false,
        'width': '1000',
        'transitionIn': 'elastic',
        'transitionOut': 'elastic',
        'speedIn': 500,
        'speedOut': 300,
        'autoDimensions': true,
        'centerOnScroll': true // remove the trailing comma!!
    }).click();
}

function addmobile(tableID, isCheck) {
    try {
        debugger;
        var table = document.getElementById(tableID);
        var rowCount = table.rows.length;
        var phn = "";
        for (var i = 1; i < rowCount; i++) {
            var row = table.rows[i];
            if (isCheck == 1) {
                var chkbox = row.cells[0].childNodes[0];
                if (null != chkbox && true == chkbox.checked) {
                    var array = chkbox.id.split("_");
                    var phnid = "#hiddenphn_" + array[1];
                    var phoneno = $(phnid)[0].value;
                    if (phn == "")
                        phn = phoneno;
                    else {
                        if (phoneno != "0")
                            phn = phn + "," + phoneno;
                    }
                    //  phn=phn+"|"+
                    //  table.addmobile(i);
                    // rowCount--;
                    // i--;
                }
            }
            //else {
            //    table.addmobile(i);
            //rowCount--;
            //  i--;
            // }
        }
        if (phn == "" || phn == "0") {
            jAlert('PLEASE SELECT STUDENT', 'Information MESSAGE', function (r) {
            });
        }
        else {
            debugger;
            $.ajax({
                type: "POST",
                url: "BirthdayRegister.aspx/addTOSessionMobile",
                data: "{data:'" + phn + "'}", //"{batchid:'" + $('#hiddenBatchID')[0].value + "',semester:'" + $('#ddlsemester option:selected').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d[0] == "100")
                        jAlert('PLEASE SELECT VALID Phone', 'Information MESSAGE', function (r) {
                        });
                    else
                        fnGetPage();

                    //window.open("../SMS/Send_SMS.aspx");
                },
                error: function () {
                    debugger;
                    jAlert('Loading Error', 'Error Message', function (r) {
                    });
                }
            });
            //replace text
            // CheckCellValue(tableID);
        }

    } catch (e) {
        alert(e);
    }
}
function addemail(tableID, isCheck) {
    try {
        var table = document.getElementById(tableID);
        var rowCount = table.rows.length;
        var email = "";
        for (var i = 1; i < rowCount; i++) {
            var row = table.rows[i];
            if (isCheck == 1) {
                var chkbox = row.cells[0].childNodes[0];
                if (null != chkbox && true == chkbox.checked) {
                    var array = chkbox.id.split("_");
                    var eid = "#hiddeemail_" + array[1];
                    var eno = $(eid)[0].value;
                    if (eno.length > 5) {
                        if (email == "")
                            email = eno;
                        else {

                            email = email + "," + eno;
                        }
                    }
                    //  phn=phn+"|"+
                    //  table.addmobile(i);
                    // rowCount--;
                    // i--;
                }
            }
            //else {
            //    table.addmobile(i);
            //rowCount--;
            //  i--;
            // }
        }
        email = LTrim(RTrim(email));
        if (email == "" || email == "0") {
            jAlert('PLEASE SELECT STUDENT', 'Information MESSAGE', function (r) {
            });
        }
        else {
            $.ajax({
                type: "POST",
                url: "BirthdayRegister.aspx/addTOSession",
                data: "{data:'" + email + "'}", //"{batchid:'" + $('#hiddenBatchID')[0].value + "',semester:'" + $('#ddlsemester option:selected').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d[0] == "100") {
                        jAlert('PLEASE SELECT VALID EMAIL', 'Information MESSAGE', function (r) {
                        });
                    }
                    else
                        fnGetMailPage();
                    //window.open("../EMAIL/Send_MAIL.aspx");

                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) {
                    });
                }
            });
            //replace text
            // CheckCellValue(tableID);
        }

    } catch (e) {
        alert(e);
    }
}

    function SendMsg(tableID, isCheck) {
        $('#wait').show();
        try {
            debugger;
            var table = document.getElementById(tableID);
            var rowCount = table.rows.length;
            var moti_l = "";
            for (var i = 1; i < rowCount; i++) {
                var spflt = table.rows[i];
                if (isCheck == 1) {
                    var chkbox = spflt.cells[0].childNodes[0];
                    if (null != chkbox && true == chkbox.checked) {
                        var chal_be = chkbox.id.split("_");
                        var oohoo = "#hiddenchat_" + chal_be[1];
                        var love = $(oohoo)[0].value;
                        if (love.length > 0) {
                            if (moti_l == "")
                                moti_l = love;
                            else {

                                moti_l = moti_l + "," + love;
                            }
                        }
                    }
                }
            }
            moti_l = LTrim(RTrim(moti_l));
            if (moti_l == "" || moti_l == "0") {
                jAlert('Please Select Student', 'Alert', function (r) {
                    $('#wait').hide();
                });
            }
            else {
                $.ajax({
                    type: "POST",
                    url: "BirthdayRegister.aspx/SendPending",
                    //  data: "{data:'" + code + "'}", 
                    data: "{Studentcode:'" + moti_l + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        if (msg.d == 143) {
                            jAlert('Send Successfully', 'Information Message', function (r) {
                                $('#' + love).css({
                                    "background-color": "#D6E5F5"
                                });
                                $('#wait').hide();
                            });
                        }
                        else if (msg.d == -1) {
                            jAlert('Something is missing', 'Alert', function (r) {
                                $('#wait').hide();
                            });
                        }
                        else {
                            jAlert('Sorry Techincal Issue Please contact administrator', 'Alert', function (r) {
                                $('#wait').hide();
                            });
                        }
                    },
                    error: function () {
                        jAlert('Loading Error', 'Error Message', function (r) {
                            $('#wait').hide();
                        });
                    }
                });
            }

        } catch (e) {
            $('#wait').hide();
            alert(e);
        }
    }
    
                  
</script>
    <a data-fancybox-type="iframe" id="myfancy" class="fancybox" style="display: none;"
        href="../SMS/Single_SMS.aspx"></a>
        <a  id="myfancymail"
            style="display: none;" href="../SMS/Single_MAIL.aspx">
        </a>
    <input type="hidden" id="hiddenbatchid" enableviewstate="true" />
<%--    <span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
        Reports >> Student's Birthday Report </span>--%>
    <div class="header" style="padding-left:38%;color:FloralWhite; display:none;">
        <input type="radio" value="1" id="rbtdate" class="inputRadio" onclick="OnRadioClick(this);" style=" display:none"
            name="Chkdatemonth" />&nbsp;&nbsp;BY DATE&nbsp;&nbsp;<input type="radio" value="2" id="rbtmonth"
                class="inputRadio" checked="checked" onclick="OnRadioClick(this);" name="Chkdatemonth" style=" display:none"/>&nbsp;&nbsp;BY MONTH
    </div>
    <div class="form">
        <table class="data-table" width="100%" id="table1">
            <tr id="trdate" style="display:none">
                <td class="Label col-sm-1" align="right">
                    Start Date&nbsp;&nbsp;
                </td>
                <td class="col-sm-1">
                    <input id="txtstartdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" style="width: 150px"/>
                </td>
                <td class="Label col-sm-1" align="right">
                    End Date&nbsp;&nbsp;
                </td>
                <td class="col-sm-1">
                    <input id="txtenddate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" style="width: 150px;"/>
                </td>
            </tr> 
            <tr id="trdate">
                <td class="Label col-sm-1" align="right">
                    Date&nbsp;&nbsp;
                </td>
                <td class="col-sm-1">
                    <input id="txtdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" autocomplete="off" class="form-control input-sm" style="width:150px;" maxlength="2"/>
                </td>
                <td class="Label col-sm-1" align="right">
                    Month&nbsp;&nbsp;
                </td>
                <td class="col-sm-1">
                <select id="ddlmonth" style="width: 150px;" class="form-control input-sm">
                        <option value="0">Select</option>
                        <option value="1">January</option>
                        <option value="2">February</option>
                        <option value="3">March</option>
                        <option value="4">April</option>
                        <option value="5">May</option>
                        <option value="6">June</option>
                        <option value="7">July</option>
                        <option value="8">August</option>
                        <option value="9">September</option>
                        <option value="10">October</option>
                        <option value="11">November</option>
                        <option value="12">December</option>
                    </select>
                    </td>
            </tr>
            <tr id="tryear">
                <td class="Label col-sm-1" align="right">
                    Year&nbsp;&nbsp;
                </td>
                <td class="col-sm-1">
                    <input id="txtyear" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" style="width:150px;" maxlength="4"/>
                </td>
                <td class="Label col-sm-1" align="right">
                    Section&nbsp;&nbsp;
                </td>
                <td class="col-sm-1">
                    <select id="ddlbatch" style="width: 150px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="Label col-sm-1" align="right">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label col-sm-1" align="left">
                    <select id="ddlclass" style="width: 150px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="Label col-sm-1" align="right">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label col-sm-1" align="left">
                    <select id="ddldivision" style="width: 150px;" class="form-control input-sm">
                        <option>Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td colspan="4" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                    <input class="button" id="btnview" value="Display" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                    <input class="button" id="btndownload" value="Excel" type="button" onclick="fngetdataexcel();"
                        disabled="disabled" />
                    <input class="button" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
            <tr>
                <td colspan="4">
                </td>
            </tr>
        </table>
        <%--<div id="name" style="width: 100%; height: 100%; overflow: scroll;">--%>
            <table id="autocompleteTable" align="center" style="width: 80%;" class="data-table">
                <tr>
                <td style="width: 5%; text-align:center;">
                    <input id="chkselectall" type="checkbox" />
                </td>
                    <td style="width: 5%; color:#2A11CB; font-weight:bold;" align="center">
                        <b>Sr. No</b>
                    </td>
                    <td style="width: 20%; color:#2A11CB; font-weight:bold;" align="left">
                        <b>Student Name</b>
                    </td>

                    <td style="width: 10%; color:#2A11CB; font-weight:bold;" align="left">
                        <b>Standard/Div</b>
                    </td>
                    <td style="width: 5%; color:#2A11CB; font-weight:bold;" align="left">
                       <b> Roll No</b>
                    </td>
                    <td style="width: 15%; color:#2A11CB; font-weight:bold;" align="left">
                        <b>Date of Birth </b>
                    </td>
                    <td style="width:15%; color:#2A11CB; font-weight:bold;" align="left">
                    <b>Contact No</b>
                    </td>
                </tr>
            </table>
        <%--</div>--%>
    </div>
   <div id="spcbutton" style="float: left; margin-top: -5px; margin-left: 30px; width: 100%; 
        z-index: 9;">
        <table style="width: 100%;">
            <tr style="display:none;">
                <td class="Label" align="right" style="width: 40%;">
                    <input class="button" style="display: none;" id="btnaddmobile" value="SEND SMS" type="button"
                        onclick="addmobile('autocompleteTable',1);" />
                </td>
                <td>
                    <input class="button" style="display: none;" id="btnaddemail" value="SEND E-MAIL"
                        type="button" onclick="addemail('autocompleteTable',1);" />
                </td>
            </tr>
            <tr>
                 <td class="Label" align="center" style="width: 40%;">
                    <input class="button btn btn-success glow-on-hover" style="display: none;" id="btnmoti"  value="Send Birthday Notice" type="button"
                        onclick="SendMsg('autocompleteTable', 1);" />
                      <%--<button type="button" class="btn btn-success glow-on-hover" data-toggle="modal" id="Arvind" data-target="#Myheart">(CLICK HERE)</button> --%>
                </td>
            </tr>
        </table>
    </div>

          <div align="center" id="wait" style="display: none;"> 
           <div id="ChaleKy" style="width: 100vw;height: 100vh;position: fixed;top: 0px;left: 0px;z-index: 1000;display: flex;justify-content: center;align-items: center;background-color: rgba(0, 0, 0, 0.5);">
        <img src="../img/loader.gif" style="width: 80px; height: 80px;"></div>  
        </div>
</asp:Content>
